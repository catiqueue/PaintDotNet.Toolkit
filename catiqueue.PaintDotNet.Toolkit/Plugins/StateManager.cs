using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using catiqueue.PaintDotNet.Toolkit.Binding;
using catiqueue.PaintDotNet.Toolkit.UI.Nodes.Base;

using PaintDotNet.IndirectUI;
using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public sealed class StateManager<TOptions>(IUiNode root)
  where TOptions : class, IPluginOptions<TOptions>, ICloneable, /* IEquatable<TParams>, */ new() {
  private static readonly object DefaultObject = new();
  private const int DefaultCapacity = 20;
  private readonly IUiNode _root = root;
  // private readonly Dictionary<string, object> _internalStorage = new(_defaultCapacity / 4);
  private readonly List<IBinder<TOptions>> _binders = new(DefaultCapacity);
  // private readonly HashSet<IBinder<TOptions>> _trackedBinders = new(DefaultCapacity / 4);
  private Dictionary<Index, object> _oldValues = new(DefaultCapacity / 4);
  private Dictionary<Index, object> _newValues = new(DefaultCapacity / 4);
  // private readonly Dictionary<IBinder<TOptions>, Action> _callbacks = new(DefaultCapacity / 4);

  internal Property[] Properties = root.Properties.ToArray() ?? [];
  // not caching controls for a reason
  internal ControlInfo BuildControl(PropertyCollection props) => _root.BuildControl(props);

  public void Update(PropertyCollection props, TOptions settings) {
    (_oldValues, _newValues) = (_newValues, _oldValues);
    foreach(var binder in _binders) {
      binder.Invoke(props, settings);
    }

    // life is hard
    // foreach(var index in _trackedBinders.Select(b => new Index(_binders.FindIndex((match) => match.Equals(b)))).Where(i => !_newValues[i].Equals(_oldValues[i])))
      // _callbacks[_binders[index]].Invoke();
  }
  
  private Binder<TOptions, T> AddConnection<T>(IBindSourceProvider<T> source, NamedBindTarget<TOptions, T> target) {
    var binder = source.BindTo(target);
    _binders.Add(binder);
    return binder;
  }

  private Binder<TOptions, T> BindInternal<T>(IBindSourceProvider<T> source) {
    // var key = $"{typeof(T).Name}_{RandomNumberGenerator.GetHexString(4)}";
    // i'm never using the internal source (cause it's useless)
    return AddConnection(source, new NamedBindTarget<TOptions, T>("none", new(() => { })));
  }

  public IBindSourceProvider<TResult> BindInternal<T, TResult>(IBindSourceProvider<T> source, Func<T, TResult> transform) 
    => BindInternal(source.Map(transform));

  
  public IBindSourceProvider<TResult> BindInternal<T1, T2, TResult>((IBindSourceProvider<T1>, IBindSourceProvider<T2>) sources, Func<T1, T2, TResult> transform)
    => BindInternal(BindSourceGroup.FromProviders(sources.Item1, sources.Item2), transform);
  public IBindSourceProvider<TResult> BindInternal<T1, T2, TResult>(IBindSourceProvider<T1, T2> sources, Func<T1, T2, TResult> transform)
    => BindInternal(sources.Map(transform));

  public IBindSourceProvider<TResult> BindInternal<T1, T2, T3, TResult>((IBindSourceProvider<T1>, IBindSourceProvider<T2>, IBindSourceProvider<T3>) sources, Func<T1, T2, T3, TResult> transform)
    => BindInternal(BindSourceGroup.FromProviders(sources.Item1, sources.Item2, sources.Item3), transform);
  public IBindSourceProvider<TResult> BindInternal<T1, T2, T3, TResult>(IBindSourceProvider<T1, T2, T3> sources, Func<T1, T2, T3, TResult> transform)
    => BindInternal(sources.Map(transform));

  public IBindSourceProvider<T> BindParam<T>(IBindSourceProvider<T> source, Expression<Func<TOptions, T>> selector) {
    var target = ClassPropertySelector<TOptions, T>.CreateSetter(selector);
    return AddConnection(source, target);
  }

  public IBindSourceProvider<TResult> BindParam<T, TResult>(IBindSourceProvider<T> source, Func<T, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(source.Map(transform), selector);

  public IBindSourceProvider<TResult> BindParam<T1, T2, TResult>((IBindSourceProvider<T1>, IBindSourceProvider<T2>) sources, Func<T1, T2, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(BindSourceGroup.FromProviders(sources.Item1, sources.Item2), transform, selector); 
  public IBindSourceProvider<TResult> BindParam<T1, T2, TResult>(IBindSourceProvider<T1, T2> sources, Func<T1, T2, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(sources.Map(transform), selector);

  public IBindSourceProvider<TResult> BindParam<T1, T2, T3, TResult>((IBindSourceProvider<T1>, IBindSourceProvider<T2>, IBindSourceProvider<T3>) sources, Func<T1, T2, T3, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(BindSourceGroup.FromProviders(sources.Item1, sources.Item2, sources.Item3), transform, selector); 
  public IBindSourceProvider<TResult> BindParam<T1, T2, T3, TResult>(IBindSourceProvider<T1, T2, T3> sources, Func<T1, T2, T3, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(sources.Map(transform), selector);


  // what the actual fuck
 /* public void SetBinderCallback<T>(IBindSourceProvider<T> binder, Action callback) {
    var binderIndex = new Index(_binders.FindIndex((match) => match.Equals(binder)));
    var newTarget = binder.Target.Append<T, TOptions>(ValueTrackerTargetFor<T>(binderIndex));
    binder = binder with { Target = newTarget };
    _binders[binderIndex] = binder;
    _trackedBinders.Add(binder);
    _newValues.Remove(binderIndex); _newValues.Add(binderIndex, DefaultObject);
    _callbacks[binder] = callback;
  } */

  // private BindSource<T> InternalSourceFor<T>(string key) => new BindSource<T>.Resolved(() => (T) _internalStorage[key]);
  // private BindTarget<T> InternalTargetFor<T>(string key) => new BindTarget<T>.Resolved(val => _internalStorage[key] = val!);
  // private NamedBindTarget<TOptions, T> ValueTrackerTargetFor<T>(Index binderIndex) => new NamedBindTarget<TOptions, T>.Resolved(val => _newValues[binderIndex] = val!);
}

file static class Extensions {
  extension<TOptions, T>(NamedBindTarget<TOptions, T> t1) {
    public NamedBindTarget<TOptions, T> Append<TClass>(NamedBindTarget<TOptions, T> t2) 
      => new($"({t1.Name}, {t2.Name})", new((target, value) => { t1.Set(target, value); t2.Set(target, value); } ));
  }
}