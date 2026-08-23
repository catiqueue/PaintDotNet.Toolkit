using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public static class Extensions
{
    internal const string ReservedGroupName = "Jng8H9PmGj2LdMHy";
    // Single source binding
    public static Binder<TOptions, T> BindTo<T, TOptions>(this BindSource<T> source, BindTarget<T> target)
        => (props, settings) => target.Execute(settings, source.Execute(props));

    public static Binder<TOptions, T> BindFrom<T, TOptions>(this BindTarget<T> target, BindSource<T> source)
        => source.BindTo<T, TOptions>(target);

    // Transformation extensions - 2 parameters
    public static BindSource<TResult> Map<T1, T2, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2) sources,
        Func<T1, T2, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props)));

    // 3 parameters
    public static BindSource<TResult> Map<T1, T2, T3, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3) sources,
        Func<T1, T2, T3, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props)));

    // 4 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4) sources,
        Func<T1, T2, T3, T4, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props)));

    // 5 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5) sources,
        Func<T1, T2, T3, T4, T5, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props)));

    // 6 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6) sources,
        Func<T1, T2, T3, T4, T5, T6, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props)));

    // 7 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props)));

    // 8 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props)));

    // 9 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props)));

    // 10 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props)));

    // 11 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props)));

    // 12 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props)));

    // 13 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props)));

    // 14 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props)));

    // 15 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14, BindSource<T15> s15) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props)));

    // 16 parameters
    public static BindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(
        this (BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14, BindSource<T15> s15, BindSource<T16> s16) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> map)
        => new BindSource<TResult>.Property(ReservedGroupName, (props)
            => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props), sources.s16.Execute(props)));
}

// public static class Extensions {
//   extension<T>(BindSource<T> source) {
//     public Binder<TOptions, T> BindTo<TOptions>(BindTarget<T> target) 
//       => (props, settings) => target.Execute(settings, source.Execute(props));
//   }
//   extension<T>(BindTarget<T> target) {
//     public Binder<TOptions, T> BindFrom<TOptions>(BindSource<T> source)
//       => source.BindTo<T, TOptions>(target);
//   }

//   // transformation extensions

//   extension<T1, T2, TResult>((BindSource<T1> s1, BindSource<T2> s2) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props)));
//   }

//   extension<T1, T2, T3, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14, BindSource<T15> s15) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props)));
//   }

//   extension<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>((BindSource<T1> s1, BindSource<T2> s2, BindSource<T3> s3, BindSource<T4> s4, BindSource<T5> s5, BindSource<T6> s6, BindSource<T7> s7, BindSource<T8> s8, BindSource<T9> s9, BindSource<T10> s10, BindSource<T11> s11, BindSource<T12> s12, BindSource<T13> s13, BindSource<T14> s14, BindSource<T15> s15, BindSource<T16> s16) sources) {
//     public BindSource<TResult> Map(Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> map) => new BindSource<TResult>.Property(ReservedGroupName, (props) 
//       => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props), sources.s16.Execute(props)));
//   }
// }