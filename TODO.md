# TODO

This file stores active TODO items between machine-readable markers. Use `scripts/Todo.ps1`
to list, read, add, insert, delete, or get the first/last item by descriptive text ID.

<!-- todo:item id="builder-configuration-api" -->
## Add builder-owned configuration API

- **Priority:** High
- **Breaking:** Mostly non-breaking (additive overloads/config methods), but choice-list empty entry points need care because existing `params` overloads match zero arguments.
- **Context:** `UiValueBuilder` currently captures defaults and ranges in a factory when the control is added; builder entry points require defaults/ranges/choices up front.
- **Direction:** Move value configuration into builder-owned state and materialize immutable nodes once at `BuildNode()` with validation. Add `.Default(TValue)`, `.Range(InclusiveRange<T>)`/`.Range(min, max)` for int/double, and empty/low-argument entry points such as `root.Int()`, `root.Double()`, `root.Checkbox()`, `root.Colorwheel()`, `root.Seed()`, and choice-list variants. Keep existing overloads working.
- **Decisions:** Omitted `.Range()` on a ranged control is invalid state and must fail validation at materialization/build. Omitted `.Default()` on a ranged control uses the range start (`Range.Min`) as the default. Controls without ranges keep their natural defaults; choice lists keep their own default selection rules.
<!-- /todo:item -->

<!-- todo:item id="safe-control-configuration" -->
## Add safe control type and property configuration

- **Priority:** High
- **Breaking:** No (additive API).
- **Context:** Paint.NET properties only accept certain `PropertyControlType` values, and control settings such as `SliderLargeChange`, `SliderSmallChange`, `UpDownIncrement`, `ShowResetButton`, `ShowHeaderLine`, `DecimalPlaces`, descriptions, and `ButtonText` are not exposed by builders.
- **Direction:** Add explicit safe builder methods for each allowed control type and safe control property setting. Never expose raw `PropertyControlType` enums, raw property bags, or generic callbacks; configure internally, validate compatibility and value ranges, and apply control-type changes before type-specific settings.
<!-- /todo:item -->

<!-- todo:item id="choice-list-improvements" -->
## Add radio-button choice lists and default selection

- **Priority:** High
- **Breaking:** Non-breaking with new overloads/builder configuration; changing existing constructor signatures would be binary-breaking.
- **Context:** Choice lists currently render as dropdowns and always default to their first entry, forcing authors to reorder choices for a non-first default.
- **Direction:** Add a safe builder method to render a choice list as radio buttons, and add default value/index configuration to `UiChoiceListNode` and choice builders. Validate that the default exists and keep visible choice order independent from default selection.
<!-- /todo:item -->

<!-- todo:item id="angle-chooser-control" -->
## Add angle chooser control support

- **Priority:** High
- **Breaking:** No (additive API).
- **Context:** There is no built-in angle chooser; plugins currently need a custom `AngleNode` and manual control customization.
- **Direction:** Add first-class angle chooser support through a safe builder method or dedicated node, with degree semantics, decimal places, validation, and tests.
<!-- /todo:item -->

<!-- todo:item id="paintnet-control-coverage" -->
## Explore full Paint.NET property and control coverage

- **Priority:** High
- **Breaking:** No (research and documentation).
- **Context:** The toolkit currently wraps a subset of Paint.NET property and control types.
- **Direction:** Inventory Paint.NET property types and `PropertyControlType` values, map each to toolkit nodes/builders/configuration, identify unsupported or out-of-scope cases, and produce a coverage roadmap.
<!-- /todo:item -->

<!-- todo:item id="seed-node-random-offset" -->
## Offset UiSeedNode with a random seed value

- **Priority:** Medium
- **Breaking:** No (the previous `0, 1, 2, ...` sequence was incidental behavior, not a public contract).
- **Context:** `UiSeedNode` currently defaults to `0` and uses an increment button, so a fresh plugin instance/model starts at `0` and clicks increment deterministically (`1`, `2`, ...). The reseed button is meant to feel random, and users never see the numeric value behind the button.
- **Direction:** Offset `UiSeedNode` with a random initial seed value when the node/model is constructed, using a static RNG helper (`Random.Shared` or `RandomNumberGenerator` static functions) without storing a `Random` instance. Clicks continue incrementing from that random offset. With builder configuration, `root.Seed()` defaults to a random initial offset, while `root.Seed().Default(0)` (or an explicit initial-seed constructor) provides deterministic behavior. The random offset is chosen at node/model construction; per-click randomization would require a different control/rule and is out of scope.
<!-- /todo:item -->

<!-- todo:item id="plugininfo-window-customization" -->
## Expose window customization through PluginInfoBase

- **Priority:** Medium
- **Breaking:** No if new members are virtual/defaulted on `PluginInfoBase`; adding abstract members would break existing subclasses.
- **Context:** `CpuPluginBase` seals window customization and only exposes help text; custom window titles and related dialog properties are not available.
- **Direction:** Add safe window customization properties to `PluginInfoBase` (such as title, help/layout options) and apply them in `CpuPluginBase` with sensible defaults and validation.
<!-- /todo:item -->

<!-- todo:item id="property-rules-support" -->
## Explore limited property-rule support

- **Priority:** Very low
- **Breaking:** No (additive API).
- **Context:** Paint.NET property rules (read-only/enabled/dependent properties) are not modeled; tool selectors and derived bindings cover many cases but not all.
- **Direction:** Evaluate limited declarative rule support or a safe escape hatch; avoid exposing raw arbitrary rule mutation unless necessary and document the preferred composition-first approach.
<!-- /todo:item -->

<!-- todo:item id="constraints-doc-refresh" -->
## Refresh toolkit constraints and overcome docs

- **Priority:** Low
- **Breaking:** No (documentation only).
- **Context:** `TOOLKIT-CONSTRAINTS.md` and `TOOLKIT-SKILL-ISSUES-OVERCOME.md` mix genuine API gaps, design boundaries, and migration patterns.
- **Direction:** After API work, update both documents to separate missing capabilities from intentional boundaries, remove resolved gaps, and document recommended patterns.
<!-- /todo:item -->
