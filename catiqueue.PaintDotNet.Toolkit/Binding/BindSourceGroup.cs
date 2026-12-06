namespace catiqueue.PaintDotNet.Toolkit.Binding;

public interface IBindSourceProvider<out T1, out T2> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
}
public sealed record BindSourceGroup<T1, T2>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2) 
: IBindSourceProvider<T1, T2>;



public interface IBindSourceProvider<out T1, out T2, out T3> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
}
public sealed record BindSourceGroup<T1, T2, T3>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3) 
: IBindSourceProvider<T1, T2, T3>;



public interface IBindSourceProvider<out T1, out T2, out T3, out T4> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
  public INamedBindSource<T4> S4 { get; } 
}
public sealed record BindSourceGroup<T1, T2, T3, T4>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3, INamedBindSource<T4> S4) 
: IBindSourceProvider<T1, T2, T3, T4>;



public interface IBindSourceProvider<out T1, out T2, out T3, out T4, out T5> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
  public INamedBindSource<T4> S4 { get; } 
  public INamedBindSource<T5> S5 { get; }
}
public sealed record BindSourceGroup<T1, T2, T3, T4, T5>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3, INamedBindSource<T4> S4, 
 INamedBindSource<T5> S5) 
 : IBindSourceProvider<T1, T2, T3, T4, T5>;



public interface IBindSourceProvider<out T1, out T2, out T3, out T4, out T5, out T6> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
  public INamedBindSource<T4> S4 { get; } 
  public INamedBindSource<T5> S5 { get; }
  public INamedBindSource<T6> S6 { get; } 
}
public sealed record BindSourceGroup<T1, T2, T3, T4, T5, T6>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3, INamedBindSource<T4> S4, 
 INamedBindSource<T5> S5, INamedBindSource<T6> S6) 
 : IBindSourceProvider<T1, T2, T3, T4, T5, T6>;



public interface IBindSourceProvider<out T1, out T2, out T3, out T4, out T5, out T6, out T7> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
  public INamedBindSource<T4> S4 { get; } 
  public INamedBindSource<T5> S5 { get; }
  public INamedBindSource<T6> S6 { get; } 
  public INamedBindSource<T7> S7 { get; } 
}
public sealed record BindSourceGroup<T1, T2, T3, T4, T5, T6, T7>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3, INamedBindSource<T4> S4, 
 INamedBindSource<T5> S5, INamedBindSource<T6> S6, INamedBindSource<T7> S7) 
 : IBindSourceProvider<T1, T2, T3, T4, T5, T6, T7>;



public interface IBindSourceProvider<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8> { 
  public INamedBindSource<T1> S1 { get; }
  public INamedBindSource<T2> S2 { get; } 
  public INamedBindSource<T3> S3 { get; } 
  public INamedBindSource<T4> S4 { get; } 
  public INamedBindSource<T5> S5 { get; }
  public INamedBindSource<T6> S6 { get; } 
  public INamedBindSource<T7> S7 { get; } 
  public INamedBindSource<T8> S8 { get; } 
}
public sealed record BindSourceGroup<T1, T2, T3, T4, T5, T6, T7, T8>
(INamedBindSource<T1> S1, INamedBindSource<T2> S2, INamedBindSource<T3> S3, INamedBindSource<T4> S4, 
 INamedBindSource<T5> S5, INamedBindSource<T6> S6, INamedBindSource<T7> S7, INamedBindSource<T8> S8) 
 : IBindSourceProvider<T1, T2, T3, T4, T5, T6, T7, T8>;

public static class BindSourceGroup {
  public static BindSourceGroup<T1, T2> FromProviders<T1, T2>
  (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2)
    => new(P1.BindSource, P2.BindSource);

  public static BindSourceGroup<T1, T2, T3> FromProviders<T1, T2, T3>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3)
    => new(P1.BindSource, P2.BindSource, P3.BindSource);
  
  public static BindSourceGroup<T1, T2, T3, T4> FromProviders<T1, T2, T3, T4>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3, IBindSourceProvider<T4> P4)
    => new(P1.BindSource, P2.BindSource, P3.BindSource, P4.BindSource);
    
  public static BindSourceGroup<T1, T2, T3, T4, T5> FromProviders<T1, T2, T3, T4, T5>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3, IBindSourceProvider<T4> P4,
    IBindSourceProvider<T5> P5)
    => new(P1.BindSource, P2.BindSource, P3.BindSource, P4.BindSource, P5.BindSource);

  public static BindSourceGroup<T1, T2, T3, T4, T5, T6> FromProviders<T1, T2, T3, T4, T5, T6>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3, IBindSourceProvider<T4> P4,
    IBindSourceProvider<T5> P5, IBindSourceProvider<T6> P6)
    => new(P1.BindSource, P2.BindSource, P3.BindSource, P4.BindSource, P5.BindSource, P6.BindSource);

  public static BindSourceGroup<T1, T2, T3, T4, T5, T6, T7> FromProviders<T1, T2, T3, T4, T5, T6, T7>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3, IBindSourceProvider<T4> P4,
    IBindSourceProvider<T5> P5, IBindSourceProvider<T6> P6, IBindSourceProvider<T7> P7)
    => new(P1.BindSource, P2.BindSource, P3.BindSource, P4.BindSource, P5.BindSource, P6.BindSource, P7.BindSource);
  
  public static BindSourceGroup<T1, T2, T3, T4, T5, T6, T7, T8> FromProviders<T1, T2, T3, T4, T5, T6, T7, T8>
    (IBindSourceProvider<T1> P1, IBindSourceProvider<T2> P2, IBindSourceProvider<T3> P3, IBindSourceProvider<T4> P4,
    IBindSourceProvider<T5> P5, IBindSourceProvider<T6> P6, IBindSourceProvider<T7> P7, IBindSourceProvider<T8> P8)
    => new(P1.BindSource, P2.BindSource, P3.BindSource, P4.BindSource, P5.BindSource, P6.BindSource, P7.BindSource, P8.BindSource);
}