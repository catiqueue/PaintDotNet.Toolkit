using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Examples;

/// <summary>Tests <see cref="PluginInfoBase"/> metadata caching, validation, image decoding, and disposal.</summary>
public sealed class PluginInfoTests {
  private sealed class TestInfo(
      string displayName = "Test Plugin",
      string author = "Test Author",
      string version = "1.2.3",
      string culture = "en-US",
      string? website = null,
      string? base64Image = null) : PluginInfoBase {
    public override string DisplayName => displayName;
    public override string Author => author;
    public override string VersionString => version;
    public override string CultureString => culture;
    public override string? WebsiteUriString => website;
    public override string? Base64Image => base64Image;
  }

  /// <summary>Metadata is validated at construction and computed values are cached.</summary>
  [Fact]
  public void MetadataValidationAndCaching() {
    var info = new TestInfo(website: "https://example.com");
    Assert.Equal(new Version(1, 2, 3), info.Version);
    Assert.Equal("en-US", info.Culture.Name);
    Assert.Equal(new Uri("https://example.com"), info.WebsiteUri);
    Assert.Same(info.Version, info.Version);
    Assert.Same(info.Culture, info.Culture);
    Assert.Same(info.WebsiteUri, info.WebsiteUri);
    Assert.Contains("Test Author", info.Copyright, StringComparison.Ordinal);
    Assert.Null(info.Image);

    Assert.Throws<ArgumentException>(() => new TestInfo(version: "not-a-version"));
    Assert.Throws<UriFormatException>(() => new TestInfo(website: "not a uri"));
    Assert.ThrowsAny<ArgumentException>(() => new TestInfo(culture: "not a valid culture!!"));
  }

  /// <summary>Images decode lazily, are cached, reject malformed data, and become inaccessible after dispose.</summary>
  [Fact]
  public void ImageDecodingCachingAndDisposal() {
    var png = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQCAIAAACQkWg2AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsEAAA7BAbiRa+0AAABVSURBVDhPfYpBDsAwCMP4/6fZJtSGhs4+RAQnXjJzZ0Efcgv/9N53hVvvJ2Snmyl4Vyl65/V3e+e1X7e1W++87vytewreVQpy03o/udu5pg+5hT4RD2PJHvDN2VqUAAAAAElFTkSuQmCC";
    var info = new TestInfo(base64Image: png);
    var imageA = info.Image ?? throw new InvalidOperationException("Expected decoded image.");
    var imageB = info.Image;
    Assert.Same(imageA, imageB);
    Assert.True(imageA.Width > 0 && imageA.Height > 0);
    info.Dispose();
    info.Dispose();
    Assert.Throws<ObjectDisposedException>(() => _ = info.Image);
    Assert.Throws<FormatException>(() => _ = new TestInfo(base64Image: "not-base64").Image);
  }
}
