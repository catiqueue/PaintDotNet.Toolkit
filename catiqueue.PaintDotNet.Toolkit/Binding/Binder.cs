using PaintDotNet.PropertySystem;

namespace catiqueue.PaintDotNet.Toolkit.Binding;

public delegate void Binder<in TOptions, in T>(PropertyCollection props, TOptions options);