using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public static class Extensions {
  extension<T>(IBindSourceProvider<T> provider) {
    public Binder<TOptions, T> BindTo<TOptions>(NamedBindTarget<TOptions, T> target)
      => new(provider.BindSource, target);

    public IBindSourceProvider<TResult> Map<TResult>(Func<T, TResult> map) {
      var resolved = provider.BindSource;
      return new NamedBindSource<TResult>($"({resolved.Name} to {typeof(TResult).Name})", new((props) => map(resolved.Get(props))));
    }
  }

  extension<TOptions, T>(NamedBindTarget<TOptions, T> target) {
    public Binder<TOptions, T> BindFrom(IBindSourceProvider<T> source)
      => source.BindTo(target);
  }

  extension<T1, T2>(IBindSourceProvider<T1, T2> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props))));
    }
  }

  extension<T1, T2, T3>(IBindSourceProvider<T1, T2, T3> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props))));
    }
  }

  extension<T1, T2, T3, T4>(IBindSourceProvider<T1, T2, T3, T4> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, T4, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      var r4 = sources.S4;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name, r4.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props), r4.Get(props))));
    }
  }

  extension<T1, T2, T3, T4, T5>(IBindSourceProvider<T1, T2, T3, T4, T5> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, T4, T5, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      var r4 = sources.S4;
      var r5 = sources.S5;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name, r4.Name, r5.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props), r4.Get(props), r5.Get(props))));
    }
  }

  extension<T1, T2, T3, T4, T5, T6>(IBindSourceProvider<T1, T2, T3, T4, T5, T6> sources) {

    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, T4, T5, T6, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      var r4 = sources.S4;
      var r5 = sources.S5;
      var r6 = sources.S6;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name, r4.Name, r5.Name, r6.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props), r4.Get(props), r5.Get(props), r6.Get(props))));
    }
  }

  extension<T1, T2, T3, T4, T5, T6, T7>(IBindSourceProvider<T1, T2, T3, T4, T5, T6, T7> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, T4, T5, T6, T7, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      var r4 = sources.S4;
      var r5 = sources.S5;
      var r6 = sources.S6;
      var r7 = sources.S7;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name, r4.Name, r5.Name, r6.Name, r7.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props), r4.Get(props), r5.Get(props), r6.Get(props), r7.Get(props))));
    }
  }

  extension<T1, T2, T3, T4, T5, T6, T7, T8>(IBindSourceProvider<T1, T2, T3, T4, T5, T6, T7, T8> sources) {
    public IBindSourceProvider<TResult> Map<TResult>(Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> map) {
      var r1 = sources.S1;
      var r2 = sources.S2;
      var r3 = sources.S3;
      var r4 = sources.S4;
      var r5 = sources.S5;
      var r6 = sources.S6;
      var r7 = sources.S7;
      var r8 = sources.S8;
      return new NamedBindSource<TResult>(
        MapString([r1.Name, r2.Name, r3.Name, r4.Name, r5.Name, r6.Name, r7.Name, r8.Name], typeof(TResult)),
        new((props) => map(r1.Get(props), r2.Get(props), r3.Get(props), r4.Get(props), r5.Get(props), r6.Get(props), r7.Get(props), r8.Get(props))));
    }
  }

  private static string MapString(string[] names, Type targetType) => $"({string.Join(", ", names)} to {targetType.Name})";
}