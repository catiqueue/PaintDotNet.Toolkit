using System;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

public interface IPluginOptions<TSelf> where TSelf : class, IPluginOptions<TSelf>, ICloneable, /* IEquatable<TSelf>, */ new();