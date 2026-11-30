# Render performance

The design for the fixed cost of a render, for ipjohnson/SplashTheMusical#158. Its [decisions](#decisions) are made,
each with what it costs to reverse. Two steps are built. The first caches the resolved config per diagram type and
config. The second, `stp-style-cache-contents`, keeps the stylesheet text, the rules compiled for the attribute output,
the marker definitions and the flowchart's `FlowchartStyle` in the same entry, as
[the second step](#the-second-step-the-stylesheet-and-the-markers) describes.

## Where a small render's bytes went

Each row is one `Mermaid.Default.RenderSvg(source)` of a small benchmark case after a first call, measured with
`GC.GetAllocatedBytesForCurrentThread` under JIT in Release. Bytes are exact. `config` is the resolution of the config,
`layout` the module's layout step, `stylesheet` `MermaidStylesheet.Build`, `string` the returned string, and `rest` the
module's drawing and the writer.

Before, at `cc3cfe753`:

| Case | Total | Parse | Config | Layout | Stylesheet | String | Rest |
|---|---:|---:|---:|---:|---:|---:|---:|
| flowchart-small | 995,560 | 1,960 | 402,968 | 386,432 | 21,736 | 59,658 | 122,806 |
| sequence-small | 501,560 | 712 | 403,528 | 35,144 | 18,768 | 17,854 | 25,554 |
| c4-small | 487,888 | 696 | 341,232 | 80,976 | 18,928 | 13,510 | 32,546 |
| state-small | 730,104 | 616 | 403,136 | 201,752 | 21,688 | 31,188 | 71,724 |
| class-small | 711,640 | 768 | 402,688 | 192,352 | 20,272 | 30,640 | 64,920 |
| pie-small | 385,832 | 408 | 337,760 | 6,456 | 18,928 | 5,850 | 16,430 |

After this step:

| Case | Total | Parse | Config | Layout | Stylesheet | String | Rest |
|---|---:|---:|---:|---:|---:|---:|---:|
| flowchart-small | 592,640 | 1,960 | 48 | 386,432 | 21,736 | 59,658 | 122,806 |
| sequence-small | 98,080 | 712 | 48 | 35,144 | 18,768 | 17,854 | 25,554 |
| c4-small | 146,704 | 696 | 48 | 80,976 | 18,928 | 13,510 | 32,546 |
| state-small | 327,016 | 616 | 48 | 201,752 | 21,688 | 31,188 | 71,724 |
| class-small | 309,000 | 768 | 48 | 192,352 | 20,272 | 30,640 | 64,920 |
| pie-small | 48,120 | 408 | 48 | 6,456 | 18,928 | 5,850 | 16,430 |

The 48 bytes are the `MermaidStyleKey` of the lookup, 56 since the second step added the module to it. What is left that does not depend on the diagram is the next
step's: `FlowchartStyles.Rules` and the other modules' rules inside `layout`, the stylesheet, and its text in `rest`.
A flowchart's `layout` is still 386 KB, of which the spike measured about 204 KB as `FlowchartStyles.Rules`.

`mise run bench` on one local machine, JIT `render` rows of the small cases. Bytes are exact, times are proportions only:

| Case | ns before | ns after | Bytes before | Bytes after |
|---|---:|---:|---:|---:|
| block-small | 169,141 | 44,730 | 443,864 | 106,376 |
| c4-small | 162,684 | 39,801 | 487,464 | 146,344 |
| class-small | 249,772 | 79,508 | 710,208 | 307,568 |
| er-small | 249,912 | 86,240 | 788,416 | 385,568 |
| flowchart-small | 348,494 | 157,906 | 994,240 | 591,312 |
| pie-small | 139,326 | 11,810 | 385,544 | 47,832 |
| quadrant-chart-small | 142,400 | 19,920 | 384,416 | 46,336 |
| requirement-small | 235,961 | 64,551 | 610,540 | 207,414 |
| sequence-small | 206,916 | 47,436 | 501,000 | 97,688 |
| state-small | 244,638 | 80,248 | 729,056 | 325,960 |
| zenuml-small | 155,205 | 32,058 | 434,280 | 97,000 |

Every `render` and `render-attributes` row of the 33 benchmark cases allocates 337 KB to 425 KB less, also the 8 cases
that set config in front matter or a directive. The `layout` rows allocate 32 bytes more, the `MermaidStyles` that the
benchmark's `DiagramRenderContext` wraps its config in.

The first render of a type and config still resolves it. That got cheaper too: `MermaidConfig.Resolve` of a document
without config allocates 155,632 bytes for a flowchart, down from 402,968, and 256,136 for a pie chart, down from
337,760. It no longer computes the `default` theme for a diagram whose section names `redux-color`, copies the default
tree on each call, or initializes the site config again.

## The design

`MermaidStyles` is what a render needs that does not depend on the diagram, for one `MermaidStyleKey`. It holds the
resolved `MermaidConfig` now. A module reads it through `DiagramRenderContext.Styles`, and `DiagramRenderContext.Config`
is `Styles.Config`. Its public surface is the key, the diagram type and the config. The rule types stay internal, so
the next step adds its contents without public API.

`MermaidStyleKey` holds the inputs of the resolution: the diagram type, the module that draws it, the site config with
`MermaidOptions.LockedKeys` applied, the `IThemeProvider`, and the config `PreambleConfig.Resolve` gives the document's
front matter and directives. The resolution, and the rules and markers the styles make from it, are a pure function of
them. The key compares the module and the theme provider by reference and the two
configs by value, and hashes them once when it is made. A document without config of its own gets the shared empty
mapping `PreambleConfig.None`, and the instance's site config is held by one `ConfigSite`, so the common lookup
compares references only.

`IMermaidStyleCache` has one method, `GetOrAdd(key, create)`. `Mermaid` takes one as its last constructor argument, as
it takes `IThemeProvider`, and makes a `MermaidStyleCache` of its own when it is given none. `Services` registers a
`MermaidStyleCache` with `TryAddSingleton`, so a host's registration wins. `MermaidStyleCache.None` keeps nothing.

`Mermaid.ResolveStyles(document, options)` and `ResolveStyles(diagramType, options)` resolve through the cache. A
render with `RenderOptions.Styles` uses those styles without asking the cache when their key equals the document's,
and asks the cache when it does not. Styles of another type, another config or another theme provider never draw a
document.

`ConfigSite` holds a site config and its themes, and computes what `ConfigMerge.Initialize` gives them on first use.
It computes the site's theme variables only when a diagram uses them, so a flowchart, whose section names
`redux-color`, never computes the `default` theme.

`Mermaid` holds no state that a call changes besides the cache. The cache is explicit and serves many threads at once.
AGENTS.md allows this one form of shared mutable state: a cache object that holds only results of pure functions of
immutable inputs and publishes each entry atomically.

## What a call costs

| Call | What it does besides drawing |
|---|---|
| A document without config, after the first of its type | Makes a 56-byte key and finds it by reference comparisons |
| A document with front matter config or a directive, after the first | Merges its preamble config with `PreambleConfig.Resolve`, hashes it and compares it by value with the cached key's |
| The first of a type and config | Resolves the config, about 155 KB to 260 KB for a small diagram |
| A call with `RenderOptions.SiteConfig` | Copies the site config when `LockedKeys` is set, hashes it and compares it by value. On a hit nothing else, 624 bytes for a site config of two keys. On a miss the site is initialized and the config resolved |
| A call with fitting `RenderOptions.Styles` | Makes the key and compares it with the styles' key. No cache lookup |
| A call with `MermaidStyleCache.None` | Resolves the config every time, as every render did before this step |

A host that passes a new `SiteConfig` object of equal value on every call gets one entry and the hit cost above. A host
that passes a different value on every call gets a miss each time, and the cache keeps the most recent
`MermaidStyleCache.Capacity` of them.

## Decisions

Each can be reversed while the packages are alpha, at the cost its row gives.

| # | Question | Decision | What it costs to reverse |
|---:|---|---|---|
| 1 | The names | `MermaidStyles`, `MermaidStyleKey`, `IMermaidStyleCache`, `MermaidStyleCache`, `Mermaid.ResolveStyles`, `RenderOptions.Styles` and `DiagramRenderContext.Styles` | A rename in one pull request |
| 2 | Where `ResolveStyles` lives | On `IMermaidRenderer`, so a host that gets `IMermaid` from dependency injection can call it | A host's own `IMermaidRenderer` must add the two methods. Moving them to `Mermaid` alone breaks callers of the interface |
| 3 | What the key compares | The diagram type by value, the module that draws it by reference, the site config and the document's config by value, the theme provider by reference | Comparing the configs by reference would make a new but equal `SiteConfig` miss every time. Comparing the theme provider or the module by value is not possible, because each is code. Without the module in the key, two instances that share a cache or pass `RenderOptions.Styles` between them, with different modules for one type, would get each other's rules and markers. Instances with the core modules share entries, because `Mermaid.CoreModules` is one list |
| 4 | Which entries `MermaidStyleCache` keeps without bound | Keys without `HasCallConfig`: one per diagram type for each site config and theme provider of the instances that share the cache | A host that shares one cache between instances with many site configs can use its own cache, or give each instance its own |
| 5 | The bound and the eviction of the other entries | `DefaultCapacity` is 64. Adding one more evicts the key used longest ago, found by a scan of the 64 entries under a lock on the add path | Changing the number or the policy changes no API. An entry of the stylesheet output holds about 20 KB to 45 KB, so 64 entries hold about 3 MB |
| 6 | Passed-in styles that do not fit | Ignored, and the render asks the cache | Throwing instead would break a host that passes the styles of one document to all its renders |
| 7 | A context made from a config | `DiagramRenderContext`'s public constructor keeps taking a `MermaidConfig`, and wraps it in styles whose key no render matches | A constructor that takes `MermaidStyles` can be added. Removing the config one breaks the tests and hosts that build a context |
| 8 | A site theme that does not parse | Throws when a diagram uses the site's theme. A diagram whose own theme replaces it, such as a flowchart's `redux-color`, draws | Computing the site's theme eagerly again costs the unused theme on the first render of each site config |
| 9 | The look of [looks-and-svg-writers.md](looks-and-svg-writers.md) | Not in the key yet. A look changes the config defaults and the theme, so it joins `MermaidStyleKey` as one more field compared by reference, and `ConfigSite` takes its config defaults | Nothing until a look ships. The key's constructor is internal, so adding a field breaks no host |

A host implements `IMermaidStyleCache` with these rules. It serves many threads at once. It returns, for a key, styles
`create` made for an equal key. It may call `create` more than once for one key, because `create` is pure. An
exception from `create` is the render's and is not kept.

## The second step: the stylesheet and the markers

A render no longer builds its type's CSS rules, the stylesheet's text or its marker definitions. `MermaidStyles` makes
each on first use, publishes it with `Interlocked.CompareExchange`, and keeps it for every render of its key:

| What | Held as | Made by |
|---|---|---|
| The rules of `MermaidStylesheet.Shared`: the shared rules before and after the type's own, which a module gives through `IDiagramStyles` from the config alone, and the font rules | `MermaidStyles.Stylesheet`, a `ScopedStylesheet` of four `ScopedMarkup` parts, each the escaped UTF-8 of its rules with the SVG's id left out and the offsets where it goes. The parts before and after the type's are the theme's `ThemeStyles`, which `ConfigSite` keeps once per theme variables | `SvgWriter.ScopeStyle` from the typed rules |
| The same rules for the attribute output | `MermaidStyles.CompiledRules`, the buckets of `AttributeStyles` with each selector compiled, in the same four parts, the theme's from its `ThemeStyles` | `AttributeStyles.CompiledRules.Compile`, each part counting its order from an offset of `AttributeStyles.TypeOrder` |
| The marker definitions of the flowchart, state, class, ER, requirement, block, C4 and sequence renderers | `MermaidStyles.Markers`, a `ScopedMarkup` of the elements | `SvgWriter.RecordFragment`, which checks every element and attribute as the writer does |
| The flowchart's `FlowchartStyle`: its colours, font size, look and edge label background | `MermaidStyles.LayoutValue` | `FlowchartModule` |

The rule objects are not kept. Each lazy value builds them again from the config, so an entry of the stylesheet output
holds bytes only. A selector that names the SVG's id, such as the state diagram's `barbEnd` marker, writes
`CssSelector.SvgId` in its place, and `CompiledSelector` matches it against the root's id. A render writes its own id
into the holes, then the diagram's own rules: the `classDef` rules of `MermaidStylesheet.Own` and the layout's
`ElementRules`. `StyleText` writes one rule after another, so the text is the same text as before. Edge markers in a
colour of their own depend on the diagram and are still written per render, as are all markers in the attribute
output, which draws them at each end.

The cached bytes come only from what `SvgWriter` writes from typed rules and checked elements, so they pass
`SvgSanitizer.SanitizeRendererOutput` unchanged, as every test that writes a document checks.

### What it saved

`mise run bench` before, at `750df1928`, and after, on one local Apple M1, JIT `render` rows of the small cases. Bytes
are exact, times are proportions only. Mermaider's `render` row is the budget:

| Case | ns before | ns after | Bytes before | Bytes after | Mermaider ns | Mermaider bytes |
|---|---:|---:|---:|---:|---:|---:|
| block-small | 44,514 | 11,607 | 106,408 | 30,976 | 48,491 | 79,331 |
| c4-small | 41,553 | 15,097 | 146,344 | 44,120 | 74,350 | 67,183 |
| class-small | 80,655 | 33,842 | 307,568 | 156,600 | 87,363 | 110,282 |
| er-small | 84,323 | 52,669 | 385,528 | 281,192 | 21,226 | 41,843 |
| flowchart-small | 150,182 | 56,194 | 591,176 | 246,840 | 187,374 | 126,384 |
| pie-small | 31,326 | 2,733 | 47,968 | 8,360 | 18,221 | 46,820 |
| quadrant-chart-small | 17,453 | 11,009 | 46,256 | 13,768 | 28,277 | 61,472 |
| requirement-small | 61,739 | 36,683 | 207,374 | 111,845 | 112,265 | 139,836 |
| sequence-small | 46,952 | 20,744 | 97,560 | 35,232 | 61,872 | 104,518 |
| state-small | 79,506 | 26,469 | 326,000 | 98,752 | 58,101 | 79,347 |
| xychart-small | 74,753 | 43,062 | 99,696 | 67,168 | 64,944 | 92,230 |
| zenuml-small | 29,286 | 16,633 | 97,000 | 24,192 | | |

Every `render`, `render-attributes` and `layout` row of the 36 cases of the 12 measured types allocates less or the
same, under JIT and AOT, except the `layout` rows of the quadrant and XY charts, which allocate 40 bytes more: the five
new fields of the `MermaidStyles` the benchmark's context wraps its config in. A flowchart's `layout` row lost
`FlowchartStyles.Rules`: flowchart-small went from 385,448 to 181,584 bytes.

The table's times are from a run on a quiet machine at `1dd6ea26c`, the first commit of the step. The later commits
change only bytes the attribute output allocates, the key and the memory an entry holds. A full run at `7ec9cba32` was
made under a load average near 80, so its times say nothing. Its bytes are exact, and they are the ones below.

The attribute output still costs more than the stylesheet output. The JIT `render-attributes` bytes of the small cases,
before this step, at `7ec9cba32`, and the `render` bytes at `7ec9cba32`:

| Case | render-attributes before | render-attributes after | render after |
|---|---:|---:|---:|
| block-small | 172,168 | 67,992 | 30,984 |
| c4-small | 187,424 | 55,288 | 44,136 |
| class-small | 442,336 | 213,496 | 156,816 |
| er-small | 465,688 | 316,120 | 281,680 |
| flowchart-small | 831,544 | 263,064 | 246,752 |
| pie-small | 62,256 | 8,696 | 8,368 |
| quadrant-chart-small | 80,200 | 31,064 | 13,736 |
| requirement-small | 273,541 | 134,275 | 111,854 |
| sequence-small | 176,096 | 74,208 | 35,296 |
| state-small | 432,000 | 85,576 | 98,904 |
| xychart-small | 177,984 | 122,320 | 67,176 |
| zenuml-small | 141,744 | 44,424 | 24,200 |

The attribute output allocates more than the stylesheet output on 34 of the 36 cases. It no longer compiles the
rules. An element the cascade gives nothing shares its parent's computed style, and a written number is formatted
again only when it changed.

What is left is per element, and comes from what the attribute output must do:

- It keeps each element as a `CssElement`, with every attribute value as a string, a number included, so it can match
  selectors and fold styles into attributes.
- It splits the `class` attribute into strings.
- It records every marker and draws it at each end. The flowchart's markers alone are 65 KB of its 292 KB.

Bringing it to the stylesheet output's cost needs the per-element storage reworked. That means values kept as spans of
one buffer, classes matched without splitting, and the recorded markers cached per entry. Those changes reach every
reader of `CssElement`, and the done line's target for the attribute output is left to a later step.

The JIT `render` rows that still allocate more than Mermaider's are block-large, class-small and class-large,
er-small, the three flowcharts, requirement-large and the three state diagrams. er-small is also slower than
Mermaider's, and sequence-large is slower but allocates less. Most of what those rows allocate is the layout, which
this step did not change beyond the rules.

### What an entry holds

`StyleMemoryTests` in `tests/SplashTheMusical.Tests` resolves the styles of the 15 core types under each of the 11
themes, one `Mermaid` per theme, makes the stylesheet, the markers and the layout value of each, and keeps only the
`MermaidStyles`. `RetainedSize` walks the objects each one reaches by reflection and estimates their bytes: a 16-byte
header, the fields rounded to 8 bytes, at least 24 bytes. It leaves out the modules, the theme provider, types, delegates
and interned strings, which every render shares. An object only one entry reaches is that entry's. An object several
entries of one theme reach and no other theme's is the theme's. The test fails when an entry holds more than 30 KB, or
36 KB for a flowchart under a colour theme, or when a theme shares more than 75 KB. `STM_STYLE_MEMORY=<folder>` writes
its report there, with the bytes of the `redux-color` theme, its info entry and its flowchart entry by the type of each
object.

Bytes an entry holds alone, over the 11 themes:

| Type | Smallest | Mean | Largest | With the attribute output, mean |
|---|---:|---:|---:|---:|
| info | 9,304 | 9,304 | 9,304 | 10,184 |
| flowchart-v2 | 15,472 | 18,773 | 33,896 | 94,705 |
| flowchart-elk | 11,632 | 14,933 | 30,056 | 90,865 |
| stateDiagram | 12,248 | 13,831 | 21,504 | 73,088 |
| classDiagram | 17,584 | 18,209 | 20,024 | 70,458 |
| er | 12,544 | 13,020 | 14,704 | 34,487 |
| requirement | 10,832 | 11,262 | 13,016 | 30,117 |
| block | 14,360 | 14,730 | 15,776 | 42,855 |
| c4 | 12,928 | 12,943 | 12,968 | 46,940 |
| sequence | 12,840 | 13,076 | 13,456 | 41,635 |
| zenuml | 11,392 | 11,392 | 11,392 | 39,432 |
| pie | 9,728 | 9,788 | 9,808 | 16,185 |
| xychart | 9,304 | 9,304 | 9,304 | 10,184 |
| gantt | 12,696 | 12,929 | 13,136 | 72,137 |
| quadrantChart | 9,304 | 9,304 | 9,304 | 10,184 |

What an entry holds:

- **The typed config.** About 9.3 KB is the typed `MermaidConfig`, with one object per diagram section, which
  `MermaidConfig.FromValue` makes for each entry. Its `MermaidValue` tree is shared with the theme.
- **The stylesheet text.** The rest is the entry's own stylesheet text: the type's rules and the font rules. A
  flowchart under `redux-color` or `redux-dark-color` holds 23.5 KB of text and markers, because
  `FlowchartStyles.AddColorSlots` writes rules for 12 colour slots. That makes it 33.9 KB, and the test allows those
  two entries 36 KB.
- **No longer 100 KB for pie and quadrant.** The pie and quadrant entries are 9.8 KB and 9.3 KB. The 100 KB of the
  earlier heap measure was not theirs: it counted the growth of the whole heap around a render, which the shared array
  pool trims and fills between collections.
- **The compiled rules.** The rules compiled for the attribute output keep each selector's compounds and its rule. They
  are made only when a host uses that output. The flowchart's colour-slot rules compiled are about 260 KB under the
  colour themes.

What each theme shares, besides its entries' own bytes, is 38 KB to 57 KB, and 62 KB to 81 KB with the attribute
output's compiled shared rules:

- The theme variables, about 11 KB of `MermaidValue`s and their mappings, which every type of the theme reaches through
  one instance.
- The site's merged config.
- `ThemeStyles`: the text of the shared rules, and their compiled selectors once the attribute output is used.

Two changes brought it there:

- **The shared rules once per theme.** `MermaidStylesheet.Before` and `After`, the rules around a type's own, read the
  theme variables alone. `ConfigSite.ThemeStyles` keeps one `ThemeStyles` per instance of them, in a
  `ConditionalWeakTable`, so their text and compiled selectors are made once per theme. They were held once per type
  before.
- **No copy of the default tree.** `ConfigMerge.Assign` of a mapping into an empty one returns the mapping when copying
  it would drop nothing: a mapping whose values, at every depth, are mappings of the same kind or scalars that are not
  null. The values are immutable, so the copy is the same value. Before, `ConfigMerge.Initialize` copied the default
  tree for each site, which was 44 KB of the theme's 80 KB to 92 KB.

The attribute output's theme rows are over 75 KB for `forest`, `redux-color` and `redux-dark-color`, by up to 6 KB.
The test holds only the stylesheet output to the limit.

### What is left

- `FlowchartMeasure` still reads the theme variables by string key and parses the font size on each render, and the
  state, class, ER, requirement and block layouts still build their `FlowchartStyle` on each render. Each is one more
  `LayoutValue`, keyed on the config alone.
- The typed `MermaidConfig` of each entry, 9.3 KB, could share its section objects between the entries of a theme.
- The attribute output's per-element work, above.

## Tests

`StyleCacheTests` in `tests/SplashTheMusical.Tests` covers the cache: one resolution per type, shared entries for front
matter that differs only in its title, passed-in styles that fit and that do not, a cache that keeps nothing, an equal
`SiteConfig` on each call, eviction, `LockedKeys`, the theme provider in the key, a resolution that throws, many
threads, the 56 bytes of a hit, and a host module of a core type getting entries of its own. `StyleCacheTests` in `tests/SplashTheMusical.Conformance` draws every corpus case
from a cache every case before it filled, from no cache, with its own styles passed in, with another case's styles
passed in, and with the site config passed on each call, and compares the SVG, also in the attribute output.
`StyleContentsTests` in `tests/SplashTheMusical.Tests` renders a flowchart with `classDef`, `style` and `linkStyle`, a
state, a class, a sequence and a C4 diagram under two ids from one `Mermaid`, in both outputs, and checks that each
carries its own id in every rule and marker and equals a render without a cache.
