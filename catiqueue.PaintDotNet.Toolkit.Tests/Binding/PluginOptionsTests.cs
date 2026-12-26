using System;
using catiqueue.PaintDotNet.Toolkit.Plugins;
using Xunit;

namespace catiqueue.PaintDotNet.Toolkit.Tests.Binding;

/// <summary>Tests the automatic shallow-clone behavior of <see cref="PluginOptions{TSelf}"/>.</summary>
public sealed class PluginOptionsTests {
  private sealed class SampleOptions : PluginOptions<SampleOptions> {
    private string? hidden;

    public int Count { get; set; }
    public string? Name { get; set; }
    public object Shared { get; set; } = new();
    public string? Hidden {
      get => hidden;
      set => hidden = value;
    }
  }

  private sealed class OverridingOptions : PluginOptions<OverridingOptions> {
    public int CloneCalls;

    public override OverridingOptions Clone() {
      var clone = base.Clone();
      clone.CloneCalls = CloneCalls + 1;
      return clone;
    }
  }

  /// <summary>Clone copies all instance fields shallowly, including private fields and null values.</summary>
  [Fact]
  public void CloneCopiesFieldsShallowly() {
    var shared = new object();
    var options = new SampleOptions {
      Count = 7,
      Name = null,
      Hidden = "secret",
      Shared = shared
    };

    var clone = options.Clone();
    Assert.NotSame(options, clone);
    Assert.Equal(7, clone.Count);
    Assert.Null(clone.Name);
    Assert.Equal("secret", clone.Hidden);
    Assert.Same(shared, clone.Shared);

    var viaInterface = Assert.IsType<SampleOptions>(((ICloneable) options).Clone());
    Assert.NotSame(options, viaInterface);
    Assert.Same(shared, viaInterface.Shared);

    clone.Count = 9;
    clone.Hidden = "changed";
    Assert.Equal(7, options.Count);
    Assert.Equal("secret", options.Hidden);
  }

  /// <summary>Explicit ICloneable dispatch calls an overridden Clone implementation.</summary>
  [Fact]
  public void InterfaceCloneUsesOverride() {
    var options = new OverridingOptions { CloneCalls = 2 };
    var clone = Assert.IsType<OverridingOptions>(((ICloneable) options).Clone());
    Assert.Equal(3, clone.CloneCalls);
  }
}
