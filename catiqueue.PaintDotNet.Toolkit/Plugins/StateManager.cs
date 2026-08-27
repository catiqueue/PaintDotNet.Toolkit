using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;
using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class StateManager<TOptions>(IUiNode root)
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new() {
  private readonly static object _defaultObject = new();
  private const int _defaultCapacity = 20;
  private readonly IUiNode _root = root;
  // private readonly Dictionary<string, object> _internalStorage = new(_defaultCapacity / 4);
  private readonly List<IBinder<TOptions>> _binders = new(_defaultCapacity);
  private readonly HashSet<IBinder<TOptions>> _trackedBinders = new(_defaultCapacity / 4);
  private Dictionary<Index, object> _oldValues = new(_defaultCapacity / 4);
  private Dictionary<Index, object> _newValues = new(_defaultCapacity / 4);
  private readonly Dictionary<IBinder<TOptions>, Action> _callbacks = new(_defaultCapacity / 4);

  internal Property[] Properties = root.Properties.ToArray() ?? [];
  // not caching controls for a reason
  internal ControlInfo BuildControl(PropertyCollection props) => _root.BuildControl(props);

  public void Update(PropertyCollection props, TOptions settings) {
    (_oldValues, _newValues) = (_newValues, _oldValues);
    foreach(var binder in _binders) {
      binder.Execute(props, settings);
    }

    // life is hard
    foreach(var index in _trackedBinders.Select(b => new Index(_binders.FindIndex((match) => match.Equals(b)))).Where(i => !_newValues[i].Equals(_oldValues[i])))
      _callbacks[_binders[index]].Invoke();
  }
  
  private Binder<TOptions, T> AddConnection<T>(IBindSource<T> source, IBindTarget<T> target) {
    var binder = source.BindTo<T, TOptions>(target);
    _binders.Add(binder);
    return binder;
  }

  private Binder<TOptions, T> BindInternal<T>(IBindSource<T> source) {
    // var key = $"{typeof(T).Name}_{RandomNumberGenerator.GetHexString(4)}";
    // i'm never using the internal source (cause it's useless)
    return AddConnection(source, BindTarget<T>.None.Instance);
  }

  public Binder<TOptions, TResult> BindInternal<T, TResult>(IBindSource<T> s1, Func<T, TResult> transform) 
    => BindInternal(s1.Map(transform));

  public Binder<TOptions, TResult> BindInternal<T1, T2, TResult>(IBindSource<T1> s1, IBindSource<T2> s2, Func<T1, T2, TResult> transform)
    => BindInternal((s1, s2).Map(transform));

  public Binder<TOptions, TResult> BindInternal<T1, T2, T3, TResult>(IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, Func<T1, T2, T3, TResult> transform)
    => BindInternal((s1, s2, s3).Map(transform));


  public Binder<TOptions, T> BindParam<T>(IBindSource<T> source, Expression<Func<TOptions, T>> selector) {
    var target = ClassPropertySelector<TOptions, T>.CreateSetter(selector);
    return AddConnection(source, target);
  }

  public Binder<TOptions, TResult> BindParam<T, TResult>(IBindSource<T> source, Func<T, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(source.Map(transform), selector);

  public Binder<TOptions, TResult> BindParam<T1, T2, TResult>(IBindSource<T1> s1, IBindSource<T2> s2, Func<T1, T2, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam((s1, s2).Map(transform), selector);

  public Binder<TOptions, TResult> BindParam<T1, T2, T3, TResult>(IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, Func<T1, T2, T3, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam((s1, s2, s3).Map(transform), selector);

  public void SetBinderCallback<T>(Binder<TOptions, T> binder, Action callback) {
    var binderIndex = new Index(_binders.FindIndex((match) => match.Equals(binder)));
    var newTarget = binder.Target.Append<T, TOptions>(ValueTrackerTargetFor<T>(binderIndex));
    binder = binder with { Target = newTarget };
    _binders[binderIndex] = binder;
    _trackedBinders.Add(binder);
    _newValues.Remove(binderIndex); _newValues.Add(binderIndex, _defaultObject);
    _callbacks[binder] = callback;
  }

  // private BindSource<T> InternalSourceFor<T>(string key) => new BindSource<T>.Resolved(() => (T) _internalStorage[key]);
  // private BindTarget<T> InternalTargetFor<T>(string key) => new BindTarget<T>.Resolved(val => _internalStorage[key] = val!);
  private BindTarget<T> ValueTrackerTargetFor<T>(Index binderIndex) => new BindTarget<T>.Resolved(val => _newValues[binderIndex] = val!);
}

file static class Extensions {
  extension<T>(IBindTarget<T> t1) {
    public BindTarget<T> Append<TClass>(IBindTarget<T> t2) 
      => new BindTarget<T>.ClassProperty<TClass>((target, value) => { t1.Execute(target, value); t2.Execute(target, value); });
  }
}