using System;
using System.Linq.Expressions;
using System.Reflection;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public static class ClassPropertySelector<TClass, TProperty> {
  private static void ValidateSelector(Expression<Func<TClass, TProperty>> selector, out PropertyInfo propertyInfo) {
    if (selector.Body is not MemberExpression memberExpression)
      throw new ArgumentException("The expression must be a simple property access", nameof(selector)); 
    if (memberExpression.Member is not PropertyInfo { CanWrite: true } checkedPropertyInfo) 
      throw new ArgumentException("The member must be a property with a public setter", nameof(selector));    
    propertyInfo = checkedPropertyInfo;
  }

  internal static NamedBindTarget<TClass, TProperty> CreateSetter(Expression<Func<TClass, TProperty>> selector) {
    ValidateSelector(selector, out var propertyInfo);
    
    var instanceParam = Expression.Parameter(typeof(TClass), "instance");
    var valueParam = Expression.Parameter(typeof(TProperty), "value");
    var propertyAccess = Expression.Property(instanceParam, propertyInfo);
    var assignExpression = Expression.Assign(propertyAccess, valueParam);
    var setterExpression = Expression.Lambda<Action<TClass, TProperty>>(
      assignExpression,
      instanceParam,
      valueParam);
    
    return new NamedBindTarget<TClass, TProperty>(selector.ToString(), setterExpression.Compile());
  }
}