using System;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public static class Extensions {
    public static Binder<TOptions, T> BindTo<T, TOptions>(this IBindSource<T> source, IBindTarget<T> target)
        => new(source, target);

    public static Binder<TOptions, T> BindFrom<T, TOptions>(this IBindTarget<T> target, IBindSource<T> source)
        => source.BindTo<T, TOptions>(target);

    public static IBindSource<TResult> Map<T, TResult>(
        this IBindSource<T> source,
        Func<T, TResult> map)
        => new BindSource<TResult>.Mapped((props) => map(source.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2) sources,
        Func<T1, T2, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3) sources,
        Func<T1, T2, T3, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4) sources,
        Func<T1, T2, T3, T4, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5) sources,
        Func<T1, T2, T3, T4, T5, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6) sources,
        Func<T1, T2, T3, T4, T5, T6, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11, IBindSource<T12> s12) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11, IBindSource<T12> s12, IBindSource<T13> s13) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11, IBindSource<T12> s12, IBindSource<T13> s13, IBindSource<T14> s14) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11, IBindSource<T12> s12, IBindSource<T13> s13, IBindSource<T14> s14, IBindSource<T15> s15) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props)));

    public static IBindSource<TResult> Map<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult>(
        this (IBindSource<T1> s1, IBindSource<T2> s2, IBindSource<T3> s3, IBindSource<T4> s4, IBindSource<T5> s5, IBindSource<T6> s6, IBindSource<T7> s7, IBindSource<T8> s8, IBindSource<T9> s9, IBindSource<T10> s10, IBindSource<T11> s11, IBindSource<T12> s12, IBindSource<T13> s13, IBindSource<T14> s14, IBindSource<T15> s15, IBindSource<T16> s16) sources,
        Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, TResult> map)
        => new BindSource<TResult>.Mapped(
            (props) => map(sources.s1.Execute(props), sources.s2.Execute(props), sources.s3.Execute(props), sources.s4.Execute(props), sources.s5.Execute(props), sources.s6.Execute(props), sources.s7.Execute(props), sources.s8.Execute(props), sources.s9.Execute(props), sources.s10.Execute(props), sources.s11.Execute(props), sources.s12.Execute(props), sources.s13.Execute(props), sources.s14.Execute(props), sources.s15.Execute(props), sources.s16.Execute(props)));
}