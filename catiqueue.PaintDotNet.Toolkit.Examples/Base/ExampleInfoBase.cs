using System;

using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Base;

/// <summary>
/// Shared plugin metadata for the example effects. Concrete example info classes only
/// provide a display name; the remaining fields use simple placeholder values.
/// </summary>
public abstract class ExampleInfoBase(string name) : PluginInfoBase {
  /// <summary>The example author name shown in Paint.NET metadata.</summary>
  public sealed override string Author => "Examples";

  /// <summary>The display name supplied to the metadata base constructor.</summary>
  public sealed override string DisplayName => name;

  /// <summary>A simple generated description for the example.</summary>
  public sealed override string? Description => $"Description of {DisplayName}";

  /// <summary>The example version string.</summary>
  public sealed override string VersionString => "0.0.0";

  /// <summary>The example submenu category.</summary>
  public sealed override string? SubMenu => Author;

  /// <summary>The placeholder example website URL.</summary>
  public sealed override string? WebsiteUriString => "https://example.com";

  /// <summary>A small placeholder icon encoded as base64.</summary>
  public sealed override string Base64Image => "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAABVSURBVDhPfYpBDsAwCMP4/6fZJtSGhs4+RAQnXjJzZ0Efcgv/9N53hVvvJ2Snmyl4Vyl65/V3e+e1X7e1W++87vytewreVQpy03o/udu5pg+5hT4RD2PJHvDN2VqUAAAAAElFTkSuQmCC";
}
