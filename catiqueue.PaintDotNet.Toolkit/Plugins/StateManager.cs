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
  private readonly IUiNode _root = root;
  private readonly Dictionary<string, object> _internalStorage = new(5);
  private readonly List<Binder<TOptions, object>> _binders = new(24);

  internal Property[] Properties = root.Properties.ToArray() ?? [];
  // not caching controls for a reason
  internal ControlInfo BuildControl(PropertyCollection props) => _root.BuildControl(props);

  public void Update(PropertyCollection props, TOptions settings) {
    foreach(var binder in _binders) {
      binder.Invoke(props, settings);
    }
  }
  private void AddConnection<T>(BindSource<T> source, BindTarget<T> target) => _binders.Add(source.BindTo<T, TOptions>(target).Invoke);

  // why do i even need internal binding?
  // as far as i can understand, i can just return the map result

  private static BindSource<T> BindInternal<T>(BindSource<T> source) => source;

  // private BindSource<T> BindInternal<T>(BindSource<T> source) {
  //   var key = $"{typeof(T).Name}_{RandomNumberGenerator.GetHexString(4)}";
  //   AddConnection(source, InternalTargetFor<T>(key));
  //   return InternalSourceFor<T>(key);
  // }

  public void BindParam<T>(BindSource<T> source, Expression<Func<TOptions, T>> selector) {
    var target = ClassPropertySelector<TOptions, T>.CreateSetter(selector);
    AddConnection(source, target);
  }

  public BindSource<TResult> BindInternal<T, TResult>(BindSource<T> s1, Func<T, TResult> transform) 
    => BindInternal(s1.Map(transform));

  public BindSource<TResult> BindInternal<T1, T2, TResult>(BindSource<T1> s1, BindSource<T2> s2, Func<T1, T2, TResult> transform)
    => BindInternal((s1, s2).Map(transform));

  public BindSource<TResult> BindInternal<T1, T2, T3, TResult>(BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, Func<T1, T2, T3, TResult> transform)
    => BindInternal((s1, s2, s3).Map(transform));



  public void BindParam<T, TResult>(BindSource<T> source, Func<T, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam(source.Map(transform), selector);

  public void BindParam<T1, T2, TResult>(BindSource<T1> s1, BindSource<T2> s2, Func<T1, T2, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam((s1, s2).Map(transform), selector);

  public void BindParam<T1, T2, T3, TResult>(BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, Func<T1, T2, T3, TResult> transform, Expression<Func<TOptions, TResult>> selector)
    => BindParam((s1, s2, s3).Map(transform), selector);



  private BindSource<T> InternalSourceFor<T>(string key) => new BindSource<T>.Resolved(() => (T) _internalStorage[key]);
  private BindTarget<T> InternalTargetFor<T>(string key) => new BindTarget<T>.Resolved(val => _internalStorage[key] = val!);
}