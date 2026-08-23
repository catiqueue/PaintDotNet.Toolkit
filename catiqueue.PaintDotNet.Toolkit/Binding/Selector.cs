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

  public static BindTarget<TProperty>.ClassProperty<TClass> CreateSetter(Expression<Func<TClass, TProperty>> selector) {
    ValidateSelector(selector, out var propertyInfo);
    
    var instanceParam = Expression.Parameter(typeof(TClass), "instance");
    var valueParam = Expression.Parameter(typeof(TProperty), "value");
    var propertyAccess = Expression.Property(instanceParam, propertyInfo);
    var assignExpression = Expression.Assign(propertyAccess, valueParam);
    var setterExpression = Expression.Lambda<Action<TClass, TProperty>>(
      assignExpression,
      instanceParam,
      valueParam);
    
    return new(setterExpression.Compile());
  }
}

/*

public static partial class Extensions {
  extension<TModel, TProperty>(Expression<Func<TModel, TProperty>> expr) {
    public BindTarget<TModel, TProperty> ToSetter() => ClassPropertySelector<TModel, TProperty>.CreateSetter(expr);
  }
}

*/