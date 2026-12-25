using System;
using System.Linq.Expressions;
using System.Reflection;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

/// <summary>
/// Converts a strongly typed property selector such as <c>x =&gt; x.SomeOption</c> into
/// a compiled setter used by the binding system. This keeps options binding type-safe at
/// the call site while still storing binders as non-generic objects internally.
/// </summary>
public static class ClassPropertySelector<TClass, TProperty> {
  /// <summary>Validates that the expression is a direct, writable property access.</summary>
  private static void ValidateSelector(Expression<Func<TClass, TProperty>> selector, out PropertyInfo propertyInfo) {
    Guard.ArgumentNull(selector);
    if (selector.Body is not MemberExpression memberExpression)
      throw new ArgumentException("The expression must be a simple property access", nameof(selector));
    if (memberExpression.Member is not PropertyInfo { CanWrite: true } checkedPropertyInfo)
      throw new ArgumentException("The member must be a property with a public setter", nameof(selector));
    propertyInfo = checkedPropertyInfo;
  }

  /// <summary>Builds a compiled <c>(target, value) =&gt; target.Property = value</c> setter.</summary>
  internal static NamedBindTarget<TClass, TProperty> CreateSetter(Expression<Func<TClass, TProperty>> selector) {
    ValidateSelector(selector, out var propertyInfo);

    // Build a small expression tree for the setter and compile it once.
    var instanceParam = Expression.Parameter(typeof(TClass), "instance");
    var valueParam = Expression.Parameter(typeof(TProperty), "value");
    var propertyAccess = Expression.Property(instanceParam, propertyInfo);
    var assignExpression = Expression.Assign(propertyAccess, valueParam);
    var setterExpression = Expression.Lambda<Action<TClass, TProperty>>(
      assignExpression,
      instanceParam,
      valueParam);

    // The property name is the stable diagnostic and duplicate-detection identity of the target.
    return new NamedBindTarget<TClass, TProperty>(new BindName(propertyInfo.Name), setterExpression.Compile());
  }
}
