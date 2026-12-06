using System;

using catiqueue.PaintDotNet.Toolkit.Plugins;

namespace catiqueue.PaintDotNet.Toolkit.Examples.Base;

public abstract record ExampleInfoBase(string Name) : PluginInfoBase {
  public sealed override string Author => "Examples";
  public sealed override string DisplayName => Name;
  public sealed override string? Description => $"Description of {DisplayName}";
  public sealed override string VersionString => "0.0.0";
  public sealed override string? SubMenu => Author;
  public sealed override string? WebsiteUriString => "https://example.com";
  public sealed override string Base64Image => "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAABVSURBVDhPfYpBDsAwCMP4/6fZJtSGhs4+RAQnXjJzZ0Efcgv/9N53hVvvJ2Snmyl4Vyl65/V3e+e1X7e1W++87vytewreVQpy03o/udu5pg+5hT4RD2PJHvDN2VqUAAAAAElFTkSuQmCC";
}