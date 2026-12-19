using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.IO;
using PaintDotNet;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Base record for plugin metadata displayed by Paint.NET. Derived records only need to
/// supply the abstract display/author/version fields; the remaining metadata has defaults
/// and is converted to Paint.NET's runtime types on demand.
/// </summary>
public abstract record PluginInfoBase : IPluginSupportInfo {
  public abstract string DisplayName { get; }
  public abstract string Author { get; }
  public abstract string VersionString { get; }

  /// <summary>Optional longer help text shown in the plugin's configuration dialog.</summary>
  public virtual string? HelpString => null;

  /// <summary>Optional submenu path under which the plugin appears.</summary>
  public virtual string? SubMenu => null;

  /// <summary>Optional one-line description.</summary>
  public virtual string? Description => null;

  /// <summary>Optional website URL as a string (kept string-typed so metadata records stay simple).</summary>
  public virtual string? WebsiteUriString => null;

  /// <summary>Culture name used for formatting plugin UI text.</summary>
  public virtual string CultureString => "en-US";

  /// <summary>Optional copyright line; defaults to the author and current year.</summary>
  public virtual string? Copyright => $"Copyright © {Author} {DateTime.Now.Year}";

  /// <summary>Optional plugin icon as a base64-encoded image.</summary>
  public virtual string? Base64Image => null;

  /// <summary>Parses <see cref="VersionString"/> into a <see cref="Version"/>.</summary>
  public Version Version => Version.Parse(VersionString);

  /// <summary>Resolves <see cref="CultureString"/> into a <see cref="CultureInfo"/>.</summary>
  public CultureInfo Culture => CultureInfo.GetCultureInfo(CultureString);

  /// <summary>Creates the website URI, or null when no website string was supplied.</summary>
  [NotNullIfNotNull(nameof(WebsiteUriString))]
  public Uri? WebsiteUri => WebsiteUriString is null ? null : new Uri(WebsiteUriString);

  /// <summary>Decodes the base64 image into a GDI+ image, or returns null when none was supplied.</summary>
  [NotNullIfNotNull(nameof(Base64Image))]
  public Image? Image => Base64Image is null ? null
    : Image.FromStream(new MemoryStream(Convert.FromBase64String(Base64Image)), true);
};
