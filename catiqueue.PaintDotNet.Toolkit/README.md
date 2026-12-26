# catiqueue.PaintDotNet.Toolkit

A small toolkit for building configurable Paint.NET effects: build the UI with a fluent builder
instead of hand-wired properties and string keys, bind controls to an options class, and render
pixels with helpers for coordinates, strides, and cancellation.

## Why this library exists

A Paint.NET effect is wired together from `Property` objects, `ControlInfo` controls, and string
property names. The usual pattern is an enum of property names converted to strings with
`ToString()` in several places: once to create the property, again in `OnSetToken`, and again
wherever the value is needed. Each lookup brings null-forgiving operators and casts, the UI layout
is built separately from the properties it refers to, and combining controls into an option or
object has to be repeated wherever it is used.

The toolkit removes that boilerplate:

- **No keys to name by hand.** Controls are added through a fluent UI builder that gives each one
  its Paint.NET property automatically: no name enum, no repeated `ToString()`, no casts, no
  null-forgiving lookups. Keys are generated under the hood, but you rarely see them.
- **Controls and options are one declaration.** A binding replaces the property reads in
  `OnSetToken`; an option can be derived from several controls, or built as an object (a filter,
  a painter, a generator) and rebuilt only when its inputs change. Values from outside the controls,
  such as document size, can be bound the same way and are refreshed between configuration
  changes and render tiles.
- **A validated UI tree** you can inspect and test without Paint.NET running.
- **A safer CPU render loop** that handles locking, strides, document coordinates on any tile, and
  cancellation checks, so effects use absolute coordinates and `ctx.Read`/`ctx.Draw`.
- **Early, descriptive validation** that names the offending control instead of failing later as a
  null reference or invalid cast. These are runtime checks thrown when the UI is built and when
  bindings are registered.

## Requirements

- Paint.NET 5.x (the matching `Paint.NET.Plugin.SDK` is referenced at compile time only; Paint.NET
  supplies the runtime assemblies)
- .NET 11 Windows SDK for building

## Installation

```powershell
dotnet add package catiqueue.PaintDotNet.Toolkit
```

## Quick start

Derive from `CpuPluginBase<TOptions>`, build a UI tree with `UiBuilder`, bind controls with
`PluginModelBuilder<TOptions>`, and implement `OnPixelRender` or `OnRowRender`. See the example
plugins in the repository for complete usage patterns: [XorPlugin](../catiqueue.PaintDotNet.Toolkit.Examples/XorPlugin/README.md),
[NoiseGeneratorPlugin](../catiqueue.PaintDotNet.Toolkit.Examples/NoiseGeneratorPlugin/README.md), and
[MathGenPlugin](../catiqueue.PaintDotNet.Toolkit.Examples/MathGenPlugin/README.md).

## UI nodes

Nodes are immutable, construct-only objects: they expose their key, the properties they
contribute, and how to build their control. Normally you create them through `UiBuilder`, which
allocates keys and materializes the tree once; raw node constructors are available for custom or
test code.

### Layout

- **`UiPanelNode`** - the root panel. It is the only node allowed as the root and just lays out
  its children; panels cannot be nested.
- **`UiTabPageNode`** - one page in a tab set or tool selector, with an optional tab label.
- **`UiPageNode<TEnum>`** - an enum-valued tab set where the selected tab index *is* an enum
  value, one tab per member. A "mode" switch that binds directly to an enum on the options class,
  with no index conversion. The enum must be contiguous and zero-based.
- **`UiToolSelectNode<TResult>`** - a tab container where each tab is a tool that produces a
  `TResult`. For choosing between tools (filters, painters, generators) whose result can be any
  type; the node exposes only the selected tab's value.
- **Tool tabs** - the two kinds of entries in a tool selector:
  - **`UiTabToolNode<TResult>`** - has child controls and computes its result from them, so a
    tool can carry its own settings.
  - **`UiConstantTabToolNode<TResult>`** - childless and always produces the same value, for
    choices like "no filter" that need no settings.

### Value controls

Each value control owns one Paint.NET property keyed by the node key and exposes it as a bind
source. These are the leaves the binding system reads.

- **`UiIntNode`** / **`UiDoubleNode`** - integer and floating-point sliders with a validated
  inclusive range that must contain the default.
- **`UiCheckboxNode`** - a boolean checkbox.
- **`UiChoiceListNode<TValue>`** - a dropdown built from arbitrary values or directly from an
  enum. Separate from an enum tab set because a dropdown only picks a value; it does not change
  which controls are visible.
- **`UiColorwheelNode`** - a color picker whose value is `ManagedColor` (a color plus the context
  to interpret it), so color-space conversion is explicit rather than assumed.
- **`UiSeedNode`** - an integer shown as an increment button rather than a slider. It is a
  "reseed" button: it hides a counter whose only purpose is that changing it triggers
  regeneration like any other option.

### Bind sources

Value nodes and tab containers produce values through a few small public types:

- **`IBindSourceProvider<TValue>`** / **`INamedBindSource<T>`** - something that produces a value
  from a property collection, under a diagnostic name.
- **`NamedBindSource<T>`** - an immutable name paired with a reader, used for custom or legacy
  sources.
- **`BindSource.From(name, getter)`** - a getter source for ambient values such as document size.
  It is read again on each configuration change and each render tile instead of being cached.
- **`BindSourceGroup.FromProviders(...)`** - combines several sources into one tuple source.

## Bindings and the model

- **`PluginModelBuilder<TOptions>`** - connects sources to properties on your options class:
  `Bind`, `BindDerived` (combine sources through a mapping function), and `BindReaction`.
- **`PluginModel<TOptions>`** - the compiled model: the validated UI, the bindings that copy
  provider outputs into options, and reactions. `Apply` evaluates the provider graph, writes
  options, and runs changed reactions.
- **`BindReaction`** - runs on configuration apply only (including the first one), receiving the
  new value and a fresh options snapshot. It is for "when this option changes, do something" in
  the dialog, and never runs during rendering.
- **Provider graph** - `Map`, tuple maps, and the `BindDerived`/`FromProviders` overloads build a
  graph of provider nodes that is evaluated at most once per pass. A derived node skips its
  mapping function when its inputs are unchanged. During a render tile, UI properties reuse their
  last applied values while getter sources (like document size) are refreshed, without running
  reactions.
- **`PluginOptions<TSelf>`** - optional base for the options class; supplies a shallow `Clone()`
  so options types only declare their properties.

## Rendering

- **`CpuPluginBase<TOptions>`** (and generic `CpuPluginBase<TOptions, TPixel>`) - base class for
  CPU effects. It builds the model, applies configuration, refreshes the options snapshot per
  render tile, and drives the render loop. Override `OnPixelRender` for per-pixel work or
  `OnRowRender` for span-based work; rows run in segments of at most 1024 pixels with cancellation
  checks between segments.
- **`IRenderingContext<TPixel>`** / **`CpuRenderingContext<TPixel>`** - absolute-coordinate
  `Read`, `Draw`, `DrawFromSource`, `DocumentSize`, and stride-aware row spans. Source coordinates
  start at the document origin and destination coordinates at the output tile's offset, so effect
  code always uses document coordinates and never works out buffer offsets itself.
- **`IReadonlyCanvas<T>`** / **`ICanvas<T>`** / **`RegionPtrWrapper<T>`** - the canvas views behind
  the context. `RegionPtrWrapper<T>` adapts Paint.NET's `RegionPtr<T>` with bounds validation and
  correct handling of non-contiguous rows.

## Plugin plumbing

- **`PluginInfoBase`** - plugin metadata (display name, author, version, help, submenu, icon) with
  construction-time validation and lazy icon decoding.
- **`IPluginOptions<TSelf>`** - constraint on options classes (cloneable, default constructible)
  so the model can work with snapshots.

## Source generator

The package bundles a Roslyn source generator so plugin authors get everything from one install:

- **Plugin support info:** for every partial class deriving from `CpuPluginBase<...>` (directly or
  through an intermediate base), it emits the `[PluginSupportInfo]` attribute Paint.NET uses to
  find the plugin's metadata class. You do not have to write that attribute yourself. Nested
  plugin classes cannot merge with a generated partial and produce warning `PDTGEN001`.
- **Arity overloads:** it generates the repetitive 1-to-5 source overloads used throughout the
  APIs, so `BindDerived`, `BindSourceGroup.FromProviders`, tuple `Map`, `ToolTabBuilder.Value`, and
  `UiTabToolNode.From` work with several controls without hand-written helpers.

## Notes

- Display labels (`Display(...)`) are independent of keys. Keys are generated from the UI layout;
  you rarely need to name a control yourself, and explicit local keys are optional readable
  overrides.
- Paint.NET runtime assemblies are host-provided; the package does not redistribute them.

See the repository's `CHANGELOG.md` for the toolkit versioning convention and release notes.
