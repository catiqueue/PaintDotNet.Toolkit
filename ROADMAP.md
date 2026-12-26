# Roadmap

This roadmap captures correctness fixes, architectural improvements, performance work, example
cleanups, and missing engineering infrastructure identified while reviewing the repository at
`main` (`e7f2577`).

Priorities: **P0** = correctness/data-loss/runtime crash risk, **P1** = important quality or
performance issue, **P2** = maintainability/ergonomics/documentation.

---

## 1. Correctness bugs and hardening

### 1.1 Fix `HashByteGenerator.Next()` so it actually advances state — P0
completed.

### 1.2 Fix equality implementations on `NamedBindSource<T>` and `NamedBindTarget<TClass,T>` — P0
completed.

### 1.3 Fix `PluginInfoBase` image decoding and caching — P0
completed.

### 1.4 Harden `PluginSupportInfoGenerator` — P0/P1
completed.

### 1.5 Cache the tab-state property and harden tab container casts — P0
completed.

### 1.6 Validate choice-list contents — P1
completed.

### 1.7 Guard `DivisibleFilter` against invalid divisors — P1
completed.

### 1.8 Fix numeric/helper edge cases — P1
completed.

### 1.9 Harden binding source property lookup errors — P1
completed.

### 1.10 Harden `ChangeTracker`/`ChangeSet` - P2
completed.

---

## 2. UI builders, nodes, and model architecture

### 2.1 Make key allocation and persistence semantics explicit — P1
completed.

### 2.2 Validate raw-node UI trees as strictly as builder trees - P1
completed.

### 2.3 Validate container child control types at build time - P1
completed.

### 2.4 Improve builder configuration guards and customizer determinism - P1
completed.

### 2.5 Expose a clear extension point for custom UI nodes/builders - P2
completed.

### 2.6 Resolve dynamic document-size invalidation — P0/P1 design issue
completed.

### 2.7 Clean up `OnRegenerationRequired`/token lifecycle documentation — P2
completed.

### 2.8 API consistency cleanup - P2
completed.

---

## 3. Binding and model runtime

### 3.1 Stop rebuilding expensive derived objects on every token apply - P0 performance/UX
completed.

### 3.2 Bound expression complexity before evaluating — P0/P1
completed.

### 3.3 Improve binding diagnostics and validation - P2
completed.

---

## 4. Rendering and performance

### 4.1 Expand `IRenderingContext` for row/span fast paths - P1
completed.

### 4.2 Add rendering benchmarks and correctness tests — P1
completed.

---

## 5. Examples cleanup and feature polish

### 5.1 Implement the pending camera default-value TODO — P1
completed.

### 5.2 Xor example improvements — P2
completed.

### 5.3 Noise example improvements — P2
completed.

### 5.4 MathGen improvements — P1/P2
completed.

---

## 6. Engineering infrastructure, tests, and build hygiene

### 6.1 Add a real test project — P0/P1
completed.

### 6.2 Build, package, and CI automation — P1
completed.

### 6.3 Documentation and cleanup — P2
completed.

---

## 7. Open questions to verify against Paint.NET runtime behavior

These assumptions could not be settled from static inspection alone and should be tested when
the test/integration harness exists:

- Does Paint.NET call `OnSetToken` with a non-null token on initial plugin activation and on
  document resize, or must plugins refresh document-size-dependent bindings themselves?
- Are `Property` instances from `CompiledUi.Properties` safe to reuse in multiple
  `PropertyCollection` instances, and does `TabContainerStateProperty` require a single
  canonical instance (assumed yes in §1.5)?
- What is the actual stream-lifetime requirement/behavior of Paint.NET's
  `Image.FromStream(..., true)` in the target runtime, and does the plugin loader dispose
  support-info images?
- Does `UiSeedNode`'s full-range `Int32Property` increment button handle overflow/wrapping at
  `int.MaxValue`/`int.MinValue` in Paint.NET's config UI?
- Does the Release ILLink/ILRepack pipeline preserve behavior for all reflection/expression
  tree/`typeof` usage after future refactors (especially generated attributes and source
  names)?

---

## 8. Mid-road issues

Items identified while implementing earlier roadmap work rather than from the initial review
pass.

### 8.1 Add shared validation guard helpers — P2
completed.

### 8.2 Validate node/builder keys once with public key types — P2
completed.

### 8.3 Simplify example Options models and cloning — P2
- **Context:** Example `Options` types are accumulating per-example machinery (manual
  `ICloneable` implementations, shallow-clone docs, setter validation, and explicit unbound
  state such as `Sampler`). Options were meant to be simple models.
- **Observation / questions:** Some values cannot be assigned at declaration, but nullable
  properties are ugly and `null` may be a legitimate value. Would a wrapper solve unbound /
  required state? If a wrapper is introduced, it might as well require the item to be
  cloneable. Could `ICloneable` be auto-implemented for options with a trick, or through a
  typed base with constructor inputs / auto-generated base options? Worth thinking through
  before adding more per-example Options infrastructure.

### 8.4 Keep key/bind-name APIs frictionless for plugin authors — P2
- **Context:** Public key and bind-name types (`UiKey`, `UiLocalKey`, `BindName`) currently
  require plugin authors to write object creation such as `new UiLocalKey("...")` and
  `new BindName("...")` at call sites. The toolkit's goal is to make plugin authoring as easy,
  enjoyable, and frictionless as possible: users should not have to type much, and internal code
  should handle object creation and validation for them.
- **Observation / decision direction:** Users should be able to supply plain strings where
  natural (builder root/local keys, `BindSource.From`, named sources/targets, and similar
  author-facing APIs) while internal code creates and validates the key/bind-name objects. Keep
  the public types for type safety and internal boundaries if useful, but hide explicit
  construction from normal plugin authoring. Revisit the §8.2 choice to omit implicit
  conversions in favor of string-friendly overloads/factories or another low-ceremony API,
  while preserving fail-fast validation, clear diagnostics, and explicit key/property-name
  compatibility.

### 8.5 Stop treating UI keys as a serialization/compatibility contract — P1/P2
- **Context:** Much of the current design, documentation, tests, and changelog guidance assumes
  UI keys become persisted Paint.NET property/token names, so changing a key layout or property
  name is treated as a breaking compatibility change. That assumption appears in positional-key
  warnings, explicit `UiLocalKey` override guidance, semver/changelog rules, exact implicit-key
  assertions in tests, and comments across the toolkit and examples.
- **Correction / direction:** UI keys are not a compatibility contract; changing them does not
  break compatibility. Discuss and redo everything built on the opposite assumption: revisit
  the key model and whether explicit local-key overrides are needed, revise XML docs, README,
  CONTRIBUTING, AGENTS, and CHANGELOG guidance, and remove compatibility-based key assertions
  from tests where they obscure intent. Tests may still use explicit keys when that improves
  readability. Agree on the intended key semantics before changing code.
