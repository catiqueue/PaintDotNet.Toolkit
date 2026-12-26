using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.IO;
using PaintDotNet;

namespace catiqueue.PaintDotNet.Toolkit.Plugins;

/// <summary>
/// Base class for plugin metadata displayed by Paint.NET. Derived classes supply the
/// abstract display/author/version fields; the remaining metadata has defaults and is
/// validated/cached into Paint.NET runtime types. Derived metadata properties are evaluated
/// during base construction, so they must be initialized from constructor parameters or
/// property initializers. The decoded icon image is lazily cached and owns its backing
/// stream; callers must not dispose the returned image and should dispose the metadata
/// object when it is no longer needed (CpuPluginBase does this when the plugin is disposed).
/// </summary>
public abstract class PluginInfoBase : IPluginSupportInfo, IDisposable {
  /// <summary>Parsed version captured at construction so callers get stable metadata.</summary>
  private readonly Version _version;

  /// <summary>Resolved culture captured at construction so callers get stable metadata.</summary>
  private readonly CultureInfo _culture;

  /// <summary>Parsed website URI captured at construction, or null when absent.</summary>
  private readonly Uri? _websiteUri;

  /// <summary>Default copyright line captured at construction with a stable year.</summary>
  private readonly string _defaultCopyright;

  /// <summary>Lazily decodes the icon once and caches the result or failure.</summary>
  private readonly Lazy<Image?> _image;

  /// <summary>Backing stream retained for the lifetime of the decoded GDI+ image.</summary>
  private MemoryStream? _imageStream;

  /// <summary>True after this metadata object has been disposed.</summary>
  private bool _disposed;

  /// <summary>
  /// Validates and caches computed metadata immediately so malformed version, culture, or
  /// website values fail during construction instead of surfacing later as UI errors.
  /// </summary>
  protected PluginInfoBase() {
    _version = Version.Parse(VersionString);
    _culture = CultureInfo.GetCultureInfo(CultureString);
    _websiteUri = WebsiteUriString is null ? null : new Uri(WebsiteUriString);
    _defaultCopyright = $"Copyright (c) {Author} {DateTime.Now.Year}";
    _image = new Lazy<Image?>(LoadImage);
  }

  /// <summary>The plugin's display name shown by Paint.NET.</summary>
  public abstract string DisplayName { get; }

  /// <summary>The plugin's author name.</summary>
  public abstract string Author { get; }

  /// <summary>The plugin version as a parseable version string.</summary>
  public abstract string VersionString { get; }

  /// <summary>Optional longer help text shown in the plugin's configuration dialog.</summary>
  public virtual string? HelpString => null;

  /// <summary>Optional submenu path under which the plugin appears.</summary>
  public virtual string? SubMenu => null;

  /// <summary>Optional one-line description.</summary>
  public virtual string? Description => null;

  /// <summary>Optional website URL as a string (kept string-typed so metadata classes stay simple).</summary>
  public virtual string? WebsiteUriString => null;

  /// <summary>Culture name used for formatting plugin UI text.</summary>
  public virtual string CultureString => "en-US";

  /// <summary>Optional copyright line; defaults to the author and the construction year.</summary>
  public virtual string? Copyright => _defaultCopyright;

  /// <summary>Optional plugin icon as a base64-encoded image.</summary>
  public virtual string? Base64Image => null;

  /// <summary>Returns the version parsed once during construction.</summary>
  public Version Version => _version;

  /// <summary>Returns the culture resolved once during construction.</summary>
  public CultureInfo Culture => _culture;

  /// <summary>Returns the website URI parsed once during construction, or null when absent.</summary>
  [NotNullIfNotNull(nameof(WebsiteUriString))]
  public Uri? WebsiteUri => _websiteUri;

  /// <summary>
  /// Returns the lazily decoded and cached base64 image. The backing stream stays alive
  /// with the image because GDI+ requires it for the image lifetime. The returned image is
  /// owned by this instance; callers must not dispose it.
  /// </summary>
  [NotNullIfNotNull(nameof(Base64Image))]
  public Image? Image {
    get {
      if (_disposed)
        throw new ObjectDisposedException(GetType().FullName);
      return _image.Value;
    }
  }

  /// <summary>Releases the decoded icon image and its backing stream.</summary>
  public void Dispose() {
    Dispose(disposing: true);
    GC.SuppressFinalize(this);
  }

  /// <summary>Releases owned unmanaged image resources; idempotent and safe to override.</summary>
  protected virtual void Dispose(bool disposing) {
    if (_disposed)
      return;
    _disposed = true;
    if (!disposing)
      return;

    if (_image.IsValueCreated) {
      try {
        _image.Value?.Dispose();
      } catch {
        // A failed lazy decode has no image resource to release.
      }
    }
    _imageStream?.Dispose();
    _imageStream = null;
  }

  /// <summary>Decodes the base64 image and retains its stream for the image lifetime.</summary>
  private Image? LoadImage() {
    var base64 = Base64Image;
    if (base64 is null)
      return null;

    var bytes = Convert.FromBase64String(base64);
    // Keep the stream referenced for as long as the decoded image lives.
    var stream = new MemoryStream(bytes, writable: false);
    try {
      var image = Image.FromStream(stream, true);
      _imageStream = stream;
      return image;
    } catch {
      stream.Dispose();
      throw;
    }
  }
}
