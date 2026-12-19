using System;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Marker/constraint interface for a plugin's options class. The self-referencing generic
/// parameter (<c>Options : IPluginOptions&lt;Options&gt;</c>) lets builders and model types
/// stay strongly typed while requiring options to be cloneable and default-constructible.
/// </summary>
public interface IPluginOptions<TSelf> where TSelf : class, IPluginOptions<TSelf>, ICloneable, /* IEquatable<TSelf>, */ new();
