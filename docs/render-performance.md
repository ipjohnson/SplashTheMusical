# Render performance

The design for the fixed cost of a render, for ipjohnson/SplashTheMusical#158. Its [decisions](#decisions) are made,
each with what it costs to reverse. Two steps are built. The first caches the resolved config per diagram type and
config. The second, `stp-style-cache-contents`, keeps the stylesheet text, the rules compiled for the attribute output,
the marker definitions and the flowchart's `FlowchartStyle` in the same entry, as
[the second step](#the-second-step-the-stylesheet-and-the-markers) describes. The [buffer pool](#buffer-pool) section
records how renders reuse their buffers, which is separate from the cache, and
[the fourth step](#the-fourth-step-work-per-node-edge-and-character) the work a render does per element and character.
[The render budget](#the-render-budget) describes how CI holds the `render` rows to Mermaider's from then on.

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
AGENTS.md allows this form of shared mutable state, besides the [buffer pool](#buffer-pool): a cache object that holds only results of pure functions of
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
| 9 | The look of [looks-and-svg-writers.md](looks-and-svg-writers.md) | Not a field of the key. `ResolvedLook` puts the look's config defaults under the site config of its `ConfigSite` and its themes in the site's theme provider, which the key compares. The look's options are not in the key: `LookOptions.CompactOutput` reads none of the cached parts it would change, as [its section](looks-and-svg-writers.md#the-style-cache) says, and the other options change no cached part | A look option that changes a cached part adds the option to the key, or a field of `MermaidStyles` of its own. The key's constructor is internal, so adding a field breaks no host |
| 10 | `StrictStyling` and the key | Not a field of the key. A strict render puts the document's config without the keys it drops into the key, so its key differs from a normal render's exactly when the resolved config differs. The statements it drops are taken from a copy of the document before the layout, and the rules they give, `FlowchartStyles.ElementRules` and the classes `MermaidStylesheet.AddUserRules` writes, are built per render as before. `ResolveStyles` drops the same keys, so styles it gives a strict render fit that render's key | Adding the policy to the key would split the entries of documents without styling config into two equal ones |

A host implements `IMermaidStyleCache` with these rules. It serves many threads at once. It returns, for a key, styles
`create` made for an equal key. It may call `create` more than once for one key, because `create` is pure. An
exception from `create` is the render's and is not kept.

## The second step: the stylesheet and the markers

A render no longer builds its type's CSS rules, the stylesheet's text or its marker definitions. `MermaidStyles` makes
each on first use, publishes it with `Interlocked.CompareExchange`, and keeps it for every render of its key:

| What | Held as | Made by |
|---|---|---|
| The rules of `MermaidStylesheet.Shared`: the shared rules before and after the type's own, which a module gives through `DiagramModuleBase.StyleRules` from the config alone, and the font rules | `MermaidStyles.Stylesheet`, a `ScopedStylesheet` of four `ScopedMarkup` parts, each the escaped UTF-8 of its rules with the SVG's id left out and the offsets where it goes. The parts before and after the type's are the theme's `ThemeStyles`, which `ConfigSite` keeps once per theme variables | `SvgWriter.ScopeStyle` from the typed rules |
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

Bringing it to the stylesheet output's cost needed the per-element storage reworked, which
[the third step](#the-third-step-the-attribute-outputs-cost) did.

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

## The third step: the attribute output's cost

The step `stp-attribute-output-cost` makes a render in `SvgOutput.Attributes` allocate no more than the same render
in the stylesheet output, on every case of `corpus/benchmarks/cases.txt`. Both outputs of every corpus case are the
same bytes as before.

### What it measured

Built on the buffer pool, which had cut the stylesheet output's renders, the attribute output allocated more on 36 of
the 39 cases. Flowchart-large took 645,848 bytes against 474,576. Sampled by type, the extra was almost all strings:
every attribute value copied into a `CssElement`, path data included. The rest was per element and per render: a
`CssElement` with its attribute list and children list, the `class` attribute split into an array, a new
`ComputedStyle` for each element the cascade styled, a new hex string each time a colour was parsed, the numbers
formatted for each written value, and a new `AttributeOutput` with its cascade arrays, dictionaries and lists for each
render. Markers were the smaller part. With the rest gone, recording them cost about 9 KB per flowchart render, of
which the content buffers were 3 KB, the `RecordedMarker`s and their parsed attributes 3 KB, and one leaked
`ComputedStyle` per marker the rest. Caching recorded markers in the `MermaidStyles` entry was not needed, so the
markers are still recorded on each render, into reused objects.

### What changed

- `RenderScratch.Attributes` keeps the attribute output's state, `SvgWriter.AttributeOutput`, from one render to the
  next. `Release` lets go of the document and keeps the buffers, and `Trim` drops it.
- `CssDocument` holds the characters of every attribute value in one buffer. A `CssElement`'s values, id and classes
  are ranges of it, and an element's children's values are dropped when it ends, so the buffer holds one path from the
  root and the earlier siblings along it. `CssDocument` also keeps the ended `CssElement`s and `ComputedStyle`s for the
  next elements. An element's style goes back when the element ends, and a recorded marker's when the markers are
  cleared. `CssDocument.Clear` puts the ended elements back in the order they were first taken in, `CssElement.Place`,
  so the next render of the same document gives each element the place it had. Without that a render left the stack in
  another order than it found it, each element took another place in the next render and grew its lists of children,
  attributes and classes for it again, and a render kept allocating a list now and then for 20 renders or more:
  `MermaidBufferPoolTests.ARenderAllocatesTheSameBytesAfterAGarbageCollection` needed up to 6 tries for a case to
  settle, and needs one now.
- The compiled rules look ids and classes up by span through `Dictionary.GetAlternateLookup`, and `CssCompound`
  matches them as spans, so the class attribute is never split.
- `ResolvedAttributes` lists the attributes of a start tag as ranges of the same buffer. An attribute written as the
  renderer wrote it is its element's own range. A value the cascade, `TextPlacement` or a marker adds is appended after
  the element's values and dropped once the tag is written. A marker's transform and clip id are appended there too.
- `AttributeStyles` keeps the presentation attribute values it reads as interned strings, and caches the numbers it
  formats, the paints it parses, the dash arrays and folded dashes, and the `url()` values with the SVG's id. The
  caches hold results of pure functions of their keys, and each is emptied past 4,096 entries.
- `RecordedMarker.Read` parses the marker's attributes as spans into a marker a render before used, whose content
  buffer it keeps.

### What it saved

The bytes of one render of each case through `Mermaid.Default`, which rents its scratch from its pool, after three
warm-up renders, JIT, measured with `GC.GetAllocatedBytesForCurrentThread`:

| Case | stylesheet | attributes before | attributes after |
|---|---:|---:|---:|
| block-small | 31,480 | 69,736 | 18,760 |
| block-medium | 104,016 | 172,208 | 94,216 |
| block-large | 249,616 | 391,504 | 243,840 |
| c4-small | 44,384 | 55,256 | 35,264 |
| c4-medium | 65,136 | 98,440 | 56,424 |
| c4-large | 284,712 | 476,296 | 271,520 |
| class-small | 63,064 | 119,264 | 42,080 |
| class-medium | 58,328 | 109,184 | 36,816 |
| class-large | 193,160 | 288,520 | 173,328 |
| er-small | 48,960 | 83,816 | 35,368 |
| er-medium | 78,408 | 134,248 | 66,472 |
| er-large | 133,200 | 230,960 | 123,480 |
| flowchart-small | 103,888 | 120,592 | 53,040 |
| flowchart-medium | 87,832 | 147,400 | 74,656 |
| flowchart-large | 474,616 | 645,848 | 434,864 |
| gantt-small | 18,024 | 14,112 | 6,888 |
| gantt-medium | 45,688 | 76,376 | 36,952 |
| gantt-large | 169,432 | 251,848 | 164,480 |
| pie-small | 8,552 | 8,672 | 3,792 |
| pie-medium | 14,072 | 22,392 | 10,016 |
| pie-large | 42,336 | 88,296 | 41,032 |
| quadrant-chart-small | 13,912 | 31,200 | 9,696 |
| quadrant-chart-medium | 14,056 | 31,344 | 9,840 |
| quadrant-chart-large | 27,816 | 61,928 | 22,928 |
| requirement-small | 58,968 | 81,040 | 47,976 |
| requirement-medium | 86,912 | 127,416 | 77,072 |
| requirement-large | 344,288 | 530,424 | 342,560 |
| sequence-small | 35,344 | 74,808 | 27,144 |
| sequence-medium | 53,152 | 122,624 | 47,600 |
| sequence-large | 111,640 | 270,520 | 108,472 |
| state-small | 52,256 | 38,992 | 23,272 |
| state-medium | 55,848 | 38,880 | 26,144 |
| state-large | 177,496 | 207,560 | 158,376 |
| xychart-small | 69,776 | 124,880 | 65,688 |
| xychart-medium | 46,160 | 75,952 | 42,200 |
| xychart-large | 102,960 | 203,488 | 99,536 |
| zenuml-small | 24,680 | 44,832 | 17,992 |
| zenuml-medium | 35,976 | 73,248 | 32,440 |
| zenuml-large | 47,152 | 100,304 | 43,592 |

The stylesheet column is after the step, within 40 bytes of the run before it. The `render` and `render-attributes`
rows of `docs/benchmarks/stm.md` hold the same comparison as BenchmarkDotNet measures it, from a run of those two
stages alone on an M3 Pro. On every case, under JIT and AOT, the `render-attributes` row allocates less than the
`render` row. The smallest margin is AOT pie-large's, 1,584 bytes. The machine ran other work, at a load average of 6
to 18, so the times of that run are noise. AOT block-large's `render` row, 30% slower in it, took 172,706 ns against the
committed 756,256 when run alone, and that is the row committed.

A render in the attribute output takes about 2 to 5 times the stylesheet output's time, before the step and after it,
timed in alternating loops on the same machine. The step did not change that ratio.

### What is left

- The attribute output still compiles a diagram's own rules, its `classDef`, `style` and `linkStyle`, on each render,
  up to 16 KB on state-large. The stylesheet output writes them as text on each render too, so the two stay close.
- The closest margins are pie-large and requirement-large, under 2 KB each.
- The attribute output's time, which no step has set a target for.

## The fourth step: work per node, edge and character

The step `stp-render-per-element` cuts what a render does for each element it draws and each character it measures.
Every corpus case's SVG is byte for byte what it was, in both outputs: `mise run stm-svg` and `mise run
stm-attribute-svg` wrote the same 6,408 files before and after.

### Where the bytes went

`render-split` in `tests/SplashTheMusical.Benchmarks` splits one render of each benchmark case into its parse, its
layout with a pooled scratch, its drawing into a buffer with room for the output in each output, and the whole render to
a string and to an `IBufferWriter<byte>`. Bytes per call under JIT, base `24299e882` then this step:

| Case | parse | layout | draw | draw, attribute output | render to a string | render to a buffer |
|---|---:|---:|---:|---:|---:|---:|
| block-small | 704 → 704 | 12,112 → 10,392 | 2,120 → 1,168 | 4,240 → 2,824 | 31,488 → 28,352 | 15,088 → 11,952 |
| block-medium | 2,240 → 2,240 | 69,472 → 54,880 | 8,864 → 2,832 | 12,056 → 5,264 | 104,000 → 82,616 | 80,728 → 59,344 |
| block-large | 7,376 → 7,376 | 187,432 → 148,040 | 16,328 → 1,664 | 18,128 → 3,000 | 249,656 → 195,136 | 211,288 → 156,768 |
| c4-small | 696 → 696 | 27,664 → 27,632 | 2,424 → 1,608 | 4,504 → 3,224 | 44,352 → 43,040 | 30,872 → 29,631 |
| c4-medium | 3,056 → 3,056 | 38,648 → 38,728 | 4,808 → 2,496 | 7,416 → 4,640 | 65,104 → 62,408 | 46,605 → 43,904 |
| c4-large | 36,584 → 36,584 | 163,688 → 163,432 | 24,192 → 14,472 | 30,552 → 20,368 | 285,256 → 274,816 | 224,552 → 214,112 |
| class-small | 769 → 768 | 28,472 → 27,379 | 3,048 → 1,040 | 7,008 → 4,536 | 63,048 → 59,472 | 32,440 → 28,864 |
| class-medium | 2,064 → 2,064 | 23,416 → 20,424 | 2,928 → 920 | 6,888 → 4,416 | 58,296 → 52,832 | 28,475 → 23,096 |
| class-large | 5,137 → 5,200 | 137,248 → 129,392 | 8,904 → 1,128 | 12,864 → 4,624 | 192,584 → 176,552 | 151,920 → 135,888 |
| er-small | 792 → 856 | 22,864 → 19,704 | 4,608 → 920 | 5,904 → 1,752 | 48,632 → 41,384 | 28,390 → 21,168 |
| er-medium | 2,952 → 3,018 | 41,896 → 36,016 | 7,552 → 1,080 | 8,848 → 1,912 | 77,640 → 64,888 | 53,032 → 40,216 |
| er-large | 4,544 → 4,544 | 75,864 → 62,952 | 16,328 → 1,248 | 17,624 → 2,080 | 131,840 → 103,384 | 97,368 → 68,912 |
| flowchart-small | 1,896 → 1,896 | 38,008 → 36,048 | 3,752 → 1,176 | 5,880 → 2,840 | 103,440 → 98,440 | 43,808 → 38,744 |
| flowchart-medium | 4,320 → 4,320 | 53,296 → 50,648 | 5,520 → 1,288 | 7,648 → 2,952 | 87,176 → 79,944 | 63,656 → 56,424 |
| flowchart-large | 10,754 → 10,414 | 327,960 → 315,296 | 25,328 → 2,632 | 27,456 → 4,238 | 472,183 → 435,120 | 364,936 → 327,936 |
| gantt-small | 704 → 704 | 3,552 → 3,552 | 848 → 680 | 976 → 416 | 17,896 → 17,264 | 5,192 → 4,560 |
| gantt-medium | 2,808 → 2,816 | 22,272 → 22,272 | 1,832 → 880 | 2,240 → 1,400 | 45,560 → 44,144 | 26,947 → 25,584 |
| gantt-large | 6,696 → 6,696 | 130,128 → 130,896 | 2,128 → 1,008 | 2,576 → 1,640 | 168,496 → 167,680 | 139,264 → 138,704 |
| pie-small | 344 → 344 | 1,408 → 1,408 | 760 → 680 | 848 → 304 | 8,357 → 7,880 | 2,464 → 2,056 |
| pie-medium | 584 → 584 | 4,672 → 4,952 | 944 → 864 | 1,032 → 488 | 13,664 → 13,400 | 6,288 → 6,024 |
| pie-large | 3,360 → 3,364 | 21,104 → 22,104 | 880 → 800 | 968 → 424 | 41,208 → 41,664 | 25,912 → 26,368 |
| quadrant-chart-small | 448 → 448 | 2,432 → 2,432 | 2,344 → 1,088 | 2,425 → 416 | 13,724 → 11,768 | 5,184 → 3,296 |
| quadrant-chart-medium | 496 → 496 | 2,392 → 2,480 | 2,304 → 1,088 | 2,392 → 416 | 13,800 → 11,912 | 5,280 → 3,392 |
| quadrant-chart-large | 4,176 → 4,176 | 5,040 → 5,128 | 4,816 → 1,128 | 4,904 → 456 | 27,560 → 23,200 | 14,120 → 9,760 |
| requirement-small | 2,164 → 2,171 | 33,788 → 28,114 | 4,248 → 880 | 4,672 → 840 | 58,264 → 48,759 | 40,828 → 31,323 |
| requirement-medium | 2,464 → 2,464 | 54,345 → 44,986 | 7,584 → 2,024 | 8,416 → 2,392 | 86,002 → 70,612 | 65,025 → 49,649 |
| requirement-large | 4,217 → 4,216 | 247,951 → 204,096 | 33,648 → 7,608 | 36,352 → 9,848 | 340,948 → 270,544 | 285,976 → 215,639 |
| sequence-small | 648 → 648 | 11,256 → 11,256 | 5,400 → 4,608 | 8,496 → 7,240 | 35,216 → 33,960 | 17,392 → 16,136 |
| sequence-medium | 1,241 → 1,240 | 18,296 → 18,296 | 9,416 → 7,064 | 12,672 → 9,856 | 53,024 → 50,208 | 29,037 → 26,224 |
| sequence-large | 8,560 → 8,560 | 36,272 → 36,328 | 23,344 → 14,040 | 25,608 → 14,712 | 111,456 → 100,616 | 68,722 → 57,904 |
| state-small | 552 → 552 | 18,408 → 18,304 | 1,704 → 848 | 2,080 → 760 | 51,976 → 50,552 | 20,816 → 19,392 |
| state-medium | 2,928 → 2,928 | 18,536 → 17,856 | 1,696 → 848 | 1,976 → 664 | 55,576 → 53,584 | 23,792 → 21,800 |
| state-large | 4,224 → 4,232 | 112,696 → 109,672 | 14,488 → 10,360 | 23,440 → 18,848 | 176,686 → 169,272 | 135,464 → 128,176 |
| xychart-small | 760 → 760 | 34,392 → 34,392 | 13,600 → 5,280 | 13,684 → 4,608 | 68,227 → 60,568 | 46,712 → 39,760 |
| xychart-medium | 3,720 → 3,720 | 18,552 → 19,544 | 8,640 → 5,040 | 8,728 → 4,368 | 44,588 → 41,632 | 31,800 → 28,864 |
| xychart-large | 5,008 → 5,008 | 46,664 → 49,456 | 15,664 → 5,528 | 15,766 → 4,878 | 100,000 → 91,896 | 68,280 → 60,176 |
| zenuml-small | 752 → 754 | 9,152 → 9,152 | 1,456 → 816 | 1,544 → 440 | 24,509 → 23,448 | 11,016 → 10,344 |
| zenuml-medium | 1,224 → 1,224 | 15,976 → 17,272 | 1,688 → 880 | 3,064 → 1,640 | 34,552 → 34,576 | 18,976 → 19,000 |
| zenuml-large | 1,649 → 1,648 | 21,224 → 22,376 | 3,576 → 1,112 | 3,744 → 520 | 45,872 → 43,800 | 26,536 → 24,464 |

The tool times each column for about 100 ms after 20 calls, so a few hundred bytes of one-off allocations are spread
over few calls: the layout rows of pie, the XY chart and ZenUML, which this step does not change, measured within 500
bytes of before when run for longer. The draw columns hold what is left after numbers and names: the diagram's own
`classDef` rules, ids and class strings joined from parts, and in the attribute output its cascade.

`render-types <case> <stage>` names the types the runtime's allocation ticks fall on. Before the step:

- **Drawing** allocated strings for numbers: each `translate(x, y)`, each polygon's `points`, the sequence diagram's
  paths and the root's `viewBox` were concatenations of `JsNumber.ToString`. They were 14 KB of flowchart-large's 25 KB
  and 17 KB of requirement-large's 34 KB. The rest was boxed enumerators over label lines and a LINQ closure per shape
  element.
- **Every writer** made two 16-slot stacks before it took the scratch's.
- **Block layout** built each block's `FlowNode` twice, once for `calculateBlockSizes` and once for `insertBlocks`,
  with its class string and style list.
- **Labels** computed the min-content words of every HTML label, which only a label that reaches its wrapping width
  reads, and copied its lines into a new list.
- **Measuring a node** made a delegate of the shape's draw method, an enumerator of `NodeShapes.All`, and split each
  style string to find `white-space`.
- **Text** cost an advance lookup and a binary search of the kerning pairs per character.

### What changed

- **`SvgName`.** The writer reads each element and attribute name as an `SvgName`, made once for each name of
  `SvgValues.Elements`, `SvgValues.Attributes` and the `data-*` and `aria-*` names the renderers write. It carries the
  name's UTF-8, whether each of `WriterElements`, `WriterAttributes`, the attribute output's lists and the folded lists
  holds it, and its value grammar. A write looks the name up once where it looked it up in three or four sets and
  encoded it a character at a time. A name outside the lists still throws, and the writer's stacks hold `SvgName`s.
- **Values of numbers.** A renderer writes such a value as an interpolated string, which `SvgValueHandler` formats into
  the writer's character buffer, or as an `ISvgValue` such as `SvgTranslate` or `SvgPoints`. Numbers go through
  `JsNumber.Format`, as `JsNumber.ToString` wrote them. The buffer is the scratch's `SvgValue`, so a pooled render
  reuses it.
- **The writer's stacks** come from the scratch alone when there is one.
- **`AsciiWidths`.** Each measurer builds a face's advances and kerning of printable ASCII on first use, about 9 KB with
  the kerning stored as byte indexes into the face's distinct values, and looks a pair up by index. A
  `FontFileTextMeasurer` keeps the glyph of each character too. Each table is held by its measurer and published with
  `Interlocked.CompareExchange`, the form AGENTS.md allows for a cache of pure results. `FontTableTextMeasurerTests`
  and `FontFileTextMeasurerTests` compare every printable ASCII pair with the face's own advances and kerning, and
  `TextMeasurementTests` holds the widths to the oracle.
- **Block layout** keeps each block's node from the sizing pass and draws it again at its place.
- **Labels.** `FlowchartLabelText.Measure` computes the min-content words only for a label that reaches its wrapping
  width, and a label that does not keeps its lines.
- **Smaller cuts.** `FlowchartMeasure.Node` calls the shape's draw method without a delegate, `NodeShapes.ForHandler`
  and the flowchart renderer walk their lists by index, `NoWrap` reads the styles as spans, the ER box sizes its lists,
  and the flowchart renderer makes its colored-marker set only when an edge has one.

### What it saved

`mise run bench` on one Apple M1 at load 20 to 40, base `24299e882` and this step, every `render` row, beside
Mermaider's `render` row where it has one. Mermaider does not draw ZenUML. Bytes are exact. The times say little at that
load, and the paired timing below judges them:

| Job | Case | ns before | ns after | Bytes before | Bytes after | Mermaider ns | Mermaider bytes |
|---|---|---:|---:|---:|---:|---:|---:|
| AOT | block-small | 120,076 | 56,972 | 31,273 | 28,200 | 61,787 | 80,395 |
| JIT | block-small | 205,969 | 15,614 | 31,392 | 28,120 | 48,491 | 79,331 |
| AOT | block-medium | 256,912 | 176,356 | 104,182 | 83,014 | 127,465 | 159,171 |
| JIT | block-medium | 97,809 | 287,052 | 102,063 | 82,064 | 146,150 | 157,473 |
| AOT | block-large | 558,699 | 163,958 | 250,560 | 196,958 | 191,835 | 214,896 |
| JIT | block-large | 564,595 | 100,478 | 242,512 | 193,280 | 174,904 | 210,682 |
| AOT | c4-small | 51,186 | 21,731 | 44,393 | 43,113 | 99,059 | 67,423 |
| JIT | c4-small | 40,546 | 17,277 | 44,256 | 42,872 | 74,350 | 67,183 |
| AOT | c4-medium | 82,311 | 58,546 | 65,283 | 62,474 | 145,318 | 109,922 |
| JIT | c4-medium | 45,955 | 42,642 | 64,784 | 62,032 | 255,504 | 110,568 |
| AOT | c4-large | 342,902 | 439,383 | 285,298 | 274,895 | 450,696 | 408,089 |
| JIT | c4-large | 241,838 | 214,484 | 282,544 | 272,608 | 653,315 | 409,058 |
| AOT | class-small | 228,264 | 34,328 | 63,067 | 59,553 | 87,534 | 112,860 |
| JIT | class-small | 221,885 | 28,060 | 62,520 | 59,128 | 87,363 | 110,282 |
| AOT | class-medium | 29,424 | 57,426 | 58,177 | 52,746 | 122,857 | 118,741 |
| JIT | class-medium | 83,414 | 36,898 | 57,752 | 52,696 | 141,089 | 117,191 |
| AOT | class-large | 169,474 | 200,437 | 195,652 | 179,125 | 1,114,107 | 356,279 |
| JIT | class-large | 122,583 | 142,463 | 192,096 | 176,056 | 1,703,606 | 353,822 |
| AOT | er-small | 29,174 | 27,199 | 48,785 | 41,337 | 19,866 | 42,324 |
| JIT | er-small | 19,948 | 18,812 | 48,480 | 41,280 | 21,226 | 41,843 |
| AOT | er-medium | 111,950 | 66,345 | 78,491 | 65,146 | 232,027 | 386,010 |
| JIT | er-medium | 62,423 | 75,594 | 77,552 | 64,632 | 314,210 | 388,240 |
| AOT | er-large | 851,451 | 476,387 | 133,436 | 104,017 | 464,744 | 687,969 |
| JIT | er-large | 141,932 | 119,302 | 131,792 | 103,160 | 497,887 | 691,768 |
| AOT | flowchart-small | 147,612 | 130,813 | 103,986 | 98,828 | 103,715 | 129,303 |
| JIT | flowchart-small | 129,505 | 70,354 | 103,224 | 98,440 | 187,374 | 126,384 |
| AOT | flowchart-medium | 81,306 | 80,363 | 88,435 | 80,819 | 126,410 | 180,479 |
| JIT | flowchart-medium | 71,218 | 67,321 | 86,944 | 79,664 | 272,714 | 178,710 |
| AOT | flowchart-large | 641,989 | 536,090 | 477,483 | 439,290 | 1,389,352 | 927,798 |
| JIT | flowchart-large | 1,889,302 | 414,784 | 471,744 | 434,713 | 3,125,274 | 927,835 |
| AOT | gantt-small | 36,999 | 28,797 | 17,832 | 17,200 | 33,335 | 50,547 |
| JIT | gantt-small | 50,311 | 7,483 | 17,960 | 17,328 | 20,181 | 50,113 |
| AOT | gantt-medium | 44,735 | 110,018 | 45,193 | 43,777 | 126,224 | 124,810 |
| JIT | gantt-medium | 31,162 | 78,269 | 45,112 | 43,632 | 129,002 | 124,955 |
| AOT | gantt-large | 239,212 | 200,726 | 169,026 | 167,397 | 322,653 | 253,838 |
| JIT | gantt-large | 145,065 | 516,984 | 168,368 | 166,744 | 257,448 | 254,812 |
| AOT | pie-small | 6,682 | 5,728 | 8,368 | 7,824 | 22,808 | 47,255 |
| JIT | pie-small | 4,852 | 4,207 | 8,352 | 7,808 | 18,221 | 46,820 |
| AOT | pie-medium | 35,676 | 13,684 | 13,784 | 13,240 | 79,186 | 88,114 |
| JIT | pie-medium | 21,588 | 10,339 | 13,728 | 13,184 | 105,695 | 87,742 |
| AOT | pie-large | 205,429 | 53,248 | 41,331 | 40,785 | 288,393 | 260,485 |
| JIT | pie-large | 66,154 | 37,349 | 41,096 | 40,544 | 225,384 | 261,611 |
| AOT | quadrant-chart-small | 31,946 | 24,168 | 13,761 | 11,745 | 40,779 | 61,790 |
| JIT | quadrant-chart-small | 15,503 | 15,587 | 13,760 | 11,744 | 28,277 | 61,472 |
| AOT | quadrant-chart-medium | 27,701 | 30,208 | 13,905 | 11,889 | 38,163 | 55,639 |
| JIT | quadrant-chart-medium | 88,308 | 14,389 | 13,864 | 11,888 | 42,226 | 55,280 |
| AOT | quadrant-chart-large | 134,390 | 122,144 | 27,665 | 23,178 | 82,586 | 103,040 |
| JIT | quadrant-chart-large | 43,349 | 104,329 | 27,784 | 23,120 | 58,143 | 102,878 |
| AOT | requirement-small | 503,724 | 54,826 | 59,133 | 49,095 | 96,534 | 140,304 |
| JIT | requirement-small | 835,758 | 50,717 | 58,643 | 48,842 | 112,265 | 139,836 |
| AOT | requirement-medium | 1,162,487 | 95,862 | 87,270 | 71,165 | 162,609 | 192,354 |
| JIT | requirement-medium | 328,207 | 97,496 | 86,183 | 70,750 | 166,194 | 190,157 |
| AOT | requirement-large | 717,932 | 442,403 | 346,768 | 273,358 | 638,931 | 629,125 |
| JIT | requirement-large | 924,763 | 452,728 | 342,214 | 270,622 | 590,589 | 621,224 |
| AOT | sequence-small | 93,050 | 52,762 | 35,284 | 34,025 | 87,493 | 105,539 |
| JIT | sequence-small | 119,274 | 46,712 | 35,312 | 34,024 | 61,872 | 104,518 |
| AOT | sequence-medium | 311,863 | 79,169 | 53,136 | 50,322 | 124,147 | 139,717 |
| JIT | sequence-medium | 450,994 | 66,694 | 53,120 | 50,272 | 116,336 | 139,086 |
| AOT | sequence-large | 819,702 | 682,646 | 111,792 | 100,904 | 98,700 | 119,663 |
| JIT | sequence-large | 182,687 | 176,928 | 111,432 | 100,624 | 85,703 | 119,522 |
| AOT | state-small | 27,772 | 32,162 | 52,145 | 50,689 | 45,432 | 80,644 |
| JIT | state-small | 24,660 | 23,570 | 51,768 | 50,568 | 58,101 | 79,347 |
| AOT | state-medium | 152,447 | 37,186 | 55,739 | 53,721 | 58,567 | 108,935 |
| JIT | state-medium | 142,203 | 44,326 | 55,600 | 53,664 | 71,552 | 106,915 |
| AOT | state-large | 611,487 | 233,703 | 178,470 | 170,991 | 146,147 | 236,778 |
| JIT | state-large | 752,339 | 223,802 | 176,824 | 169,296 | 177,600 | 230,742 |
| AOT | xychart-small | 97,967 | 167,746 | 67,781 | 58,696 | 87,082 | 92,353 |
| JIT | xychart-small | 209,717 | 207,279 | 67,160 | 58,080 | 64,944 | 92,230 |
| AOT | xychart-medium | 124,402 | 67,226 | 45,232 | 40,834 | 142,688 | 106,587 |
| JIT | xychart-medium | 91,408 | 33,260 | 45,120 | 40,232 | 78,894 | 106,568 |
| AOT | xychart-large | 1,385,261 | 190,238 | 101,080 | 90,117 | 256,799 | 181,976 |
| JIT | xychart-large | 499,704 | 124,759 | 100,648 | 89,136 | 214,110 | 182,435 |
| AOT | zenuml-small | 41,710 | 36,252 | 24,193 | 23,089 | | |
| JIT | zenuml-small | 32,029 | 29,673 | 24,216 | 23,080 | | |
| AOT | zenuml-medium | 309,741 | 51,675 | 34,638 | 33,354 | | |
| JIT | zenuml-medium | 176,203 | 41,859 | 34,648 | 33,344 | | |
| AOT | zenuml-large | 197,011 | 64,023 | 45,923 | 42,698 | | |
| JIT | zenuml-large | 357,668 | 55,503 | 45,968 | 42,712 | | |

No `render` row allocates more than Mermaider's. Before the step, er-small allocated 48,785 bytes under AOT against
Mermaider's 42,324, and block-large 250,560 against 214,896. They allocate 41,337 and 196,958 now.

The `layout` and `render-attributes` rows of the same two runs. Mermaider has no row of either stage: its `render` row
above is the budget of STM's `render`, and a `layout` row is part of it.

| Job | Case | Stage | ns before | ns after | Bytes before | Bytes after |
|---|---|---|---:|---:|---:|---:|
| AOT | block-large | layout | 94,408 | 86,196 | 189,555 | 150,883 |
| JIT | block-large | layout | 119,482 | 58,883 | 181,976 | 147,264 |
| AOT | block-medium | layout | 217,392 | 46,056 | 71,406 | 56,977 |
| JIT | block-medium | layout | 163,052 | 101,818 | 69,464 | 56,032 |
| AOT | block-small | layout | 4,951 | 9,116 | 12,232 | 10,544 |
| JIT | block-small | layout | 4,132 | 4,506 | 11,976 | 10,464 |
| AOT | c4-large | layout | 174,914 | 1,088,558 | 163,828 | 163,592 |
| JIT | c4-large | layout | 158,873 | 145,996 | 161,952 | 161,696 |
| AOT | c4-medium | layout | 46,273 | 15,284 | 38,929 | 38,864 |
| JIT | c4-medium | layout | 35,904 | 18,538 | 38,544 | 38,480 |
| AOT | c4-small | layout | 7,515 | 7,464 | 27,808 | 27,776 |
| JIT | c4-small | layout | 6,371 | 5,749 | 27,608 | 27,576 |
| AOT | class-large | layout | 171,829 | 301,405 | 506,827 | 498,488 |
| JIT | class-large | layout | 132,217 | 340,608 | 503,400 | 495,424 |
| AOT | class-medium | layout | 11,020 | 11,163 | 54,488 | 51,496 |
| JIT | class-medium | layout | 8,784 | 12,947 | 54,224 | 51,392 |
| AOT | class-small | layout | 121,494 | 26,712 | 84,489 | 83,385 |
| JIT | class-small | layout | 184,648 | 19,625 | 83,920 | 82,960 |
| AOT | er-large | layout | 143,865 | 50,498 | 158,582 | 144,761 |
| JIT | er-large | layout | 193,074 | 40,626 | 157,224 | 143,968 |
| AOT | er-medium | layout | 93,944 | 28,040 | 99,105 | 92,833 |
| JIT | er-medium | layout | 85,327 | 20,496 | 98,320 | 92,408 |
| AOT | er-small | layout | 25,935 | 9,288 | 54,176 | 50,816 |
| JIT | er-small | layout | 10,183 | 7,434 | 53,904 | 50,760 |
| AOT | flowchart-large | layout | 1,942,830 | 441,879 | 887,646 | 872,518 |
| JIT | flowchart-large | layout | 646,886 | 733,588 | 882,328 | 867,944 |
| AOT | flowchart-medium | layout | 76,362 | 89,949 | 202,994 | 200,234 |
| JIT | flowchart-medium | layout | 59,104 | 137,764 | 201,592 | 199,136 |
| AOT | flowchart-small | layout | 38,128 | 53,148 | 118,441 | 116,346 |
| JIT | flowchart-small | layout | 26,663 | 88,944 | 117,576 | 115,888 |
| AOT | gantt-large | layout | 129,477 | 110,547 | 130,619 | 130,619 |
| JIT | gantt-large | layout | 232,541 | 168,586 | 130,080 | 130,080 |
| AOT | gantt-medium | layout | 14,048 | 14,110 | 21,912 | 21,912 |
| JIT | gantt-medium | layout | 10,282 | 10,234 | 21,896 | 21,896 |
| AOT | gantt-small | layout | 5,324 | 1,516 | 3,496 | 3,496 |
| JIT | gantt-small | layout | 2,850 | 1,906 | 3,624 | 3,624 |
| AOT | pie-large | layout | 65,637 | 48,834 | 21,240 | 21,233 |
| JIT | pie-large | layout | 225,494 | 47,324 | 21,112 | 21,112 |
| AOT | pie-medium | layout | 7,641 | 4,664 | 4,800 | 4,800 |
| JIT | pie-medium | layout | 11,809 | 3,552 | 4,744 | 4,744 |
| AOT | pie-small | layout | 4,156 | 1,210 | 1,360 | 1,360 |
| JIT | pie-small | layout | 3,590 | 1,348 | 1,344 | 1,344 |
| AOT | quadrant-chart-large | layout | 1,981 | 2,187 | 5,112 | 5,112 |
| JIT | quadrant-chart-large | layout | 1,330 | 1,652 | 5,112 | 5,112 |
| AOT | quadrant-chart-medium | layout | 2,288 | 830 | 2,464 | 2,464 |
| JIT | quadrant-chart-medium | layout | 2,009 | 628 | 2,464 | 2,464 |
| AOT | quadrant-chart-small | layout | 2,825 | 731 | 2,416 | 2,416 |
| JIT | quadrant-chart-small | layout | 2,783 | 1,136 | 2,416 | 2,416 |
| AOT | requirement-large | layout | 637,852 | 279,450 | 476,892 | 430,641 |
| JIT | requirement-large | layout | 1,029,937 | 303,833 | 471,526 | 427,678 |
| AOT | requirement-medium | layout | 104,072 | 52,305 | 112,180 | 102,278 |
| JIT | requirement-medium | layout | 70,533 | 40,989 | 111,105 | 101,739 |
| AOT | requirement-small | layout | 82,259 | 78,712 | 68,874 | 62,876 |
| JIT | requirement-small | layout | 65,600 | 108,225 | 68,257 | 62,584 |
| AOT | sequence-large | layout | 88,128 | 39,693 | 36,645 | 36,641 |
| JIT | sequence-large | layout | 184,118 | 21,747 | 36,400 | 36,344 |
| AOT | sequence-medium | layout | 85,855 | 18,876 | 18,464 | 18,464 |
| JIT | sequence-medium | layout | 57,527 | 11,318 | 18,312 | 18,312 |
| AOT | sequence-small | layout | 49,142 | 8,128 | 11,376 | 11,376 |
| JIT | sequence-small | layout | 49,349 | 7,035 | 11,272 | 11,272 |
| AOT | state-large | layout | 666,891 | 197,688 | 289,876 | 286,812 |
| JIT | state-large | layout | 531,782 | 155,813 | 287,800 | 285,120 |
| AOT | state-medium | layout | 69,669 | 18,145 | 49,722 | 49,016 |
| JIT | state-medium | layout | 55,784 | 13,659 | 49,696 | 48,944 |
| AOT | state-small | layout | 18,042 | 18,125 | 49,601 | 49,464 |
| JIT | state-small | layout | 28,146 | 13,238 | 49,336 | 49,344 |
| AOT | xychart-large | layout | 208,973 | 49,016 | 47,680 | 47,681 |
| JIT | xychart-large | layout | 180,061 | 34,051 | 46,800 | 46,800 |
| AOT | xychart-medium | layout | 62,490 | 17,311 | 18,753 | 18,752 |
| JIT | xychart-medium | layout | 90,755 | 12,860 | 18,256 | 18,256 |
| AOT | xychart-small | layout | 78,146 | 137,146 | 32,530 | 32,532 |
| JIT | xychart-small | layout | 70,229 | 68,337 | 31,952 | 31,952 |
| AOT | zenuml-large | layout | 12,968 | 16,666 | 21,296 | 21,297 |
| JIT | zenuml-large | layout | 10,827 | 14,044 | 21,296 | 21,296 |
| AOT | zenuml-medium | layout | 50,099 | 12,366 | 16,073 | 16,072 |
| JIT | zenuml-medium | layout | 20,660 | 9,850 | 16,048 | 16,048 |
| AOT | zenuml-small | layout | 6,372 | 5,293 | 8,816 | 8,816 |
| JIT | zenuml-small | layout | 4,817 | 5,009 | 8,792 | 8,792 |
| AOT | block-large | render-attributes | 1,006,013 | 292,393 | 244,853 | 191,227 |
| JIT | block-large | render-attributes | 961,755 | 216,875 | 236,728 | 187,632 |
| AOT | block-medium | render-attributes | 768,235 | 406,602 | 94,069 | 72,894 |
| JIT | block-medium | render-attributes | 307,007 | 354,408 | 92,256 | 72,096 |
| AOT | block-small | render-attributes | 366,132 | 92,427 | 18,562 | 15,482 |
| JIT | block-small | render-attributes | 245,131 | 133,212 | 18,328 | 15,496 |
| AOT | c4-large | render-attributes | 719,446 | 947,125 | 271,371 | 260,961 |
| JIT | c4-large | render-attributes | 382,277 | 796,150 | 268,600 | 263,144 |
| AOT | c4-medium | render-attributes | 127,343 | 112,897 | 56,331 | 53,523 |
| JIT | c4-medium | render-attributes | 107,832 | 102,689 | 56,048 | 53,208 |
| AOT | c4-small | render-attributes | 152,014 | 33,688 | 35,226 | 33,945 |
| JIT | c4-small | render-attributes | 122,011 | 28,364 | 34,984 | 33,704 |
| AOT | class-large | render-attributes | 341,812 | 372,861 | 175,584 | 159,057 |
| JIT | class-large | render-attributes | 264,247 | 323,211 | 172,112 | 155,960 |
| AOT | class-medium | render-attributes | 314,690 | 324,115 | 36,712 | 31,278 |
| JIT | class-medium | render-attributes | 397,172 | 107,304 | 36,248 | 31,248 |
| AOT | class-small | render-attributes | 1,328,808 | 140,621 | 42,133 | 38,611 |
| JIT | class-small | render-attributes | 387,175 | 106,331 | 42,064 | 38,216 |
| AOT | er-large | render-attributes | 350,927 | 339,768 | 123,425 | 94,011 |
| JIT | er-large | render-attributes | 413,184 | 207,084 | 121,808 | 93,112 |
| AOT | er-medium | render-attributes | 174,715 | 281,096 | 66,445 | 53,107 |
| JIT | er-medium | render-attributes | 150,982 | 141,348 | 65,632 | 52,800 |
| AOT | er-small | render-attributes | 90,042 | 85,648 | 35,234 | 27,786 |
| JIT | er-small | render-attributes | 99,822 | 130,086 | 34,888 | 27,688 |
| AOT | flowchart-large | render-attributes | 3,781,984 | 820,304 | 437,742 | 399,482 |
| JIT | flowchart-large | render-attributes | 2,874,870 | 650,063 | 432,888 | 394,928 |
| AOT | flowchart-medium | render-attributes | 169,974 | 164,421 | 75,303 | 67,685 |
| JIT | flowchart-medium | render-attributes | 134,220 | 132,062 | 73,776 | 66,616 |
| AOT | flowchart-small | render-attributes | 439,097 | 214,937 | 53,189 | 48,021 |
| JIT | flowchart-small | render-attributes | 433,312 | 172,164 | 53,088 | 47,704 |
| AOT | gantt-large | render-attributes | 1,331,630 | 608,256 | 163,643 | 162,017 |
| JIT | gantt-large | render-attributes | 594,915 | 889,617 | 162,984 | 161,360 |
| AOT | gantt-medium | render-attributes | 98,644 | 266,859 | 36,371 | 34,955 |
| JIT | gantt-medium | render-attributes | 207,200 | 361,855 | 37,024 | 35,960 |
| AOT | gantt-small | render-attributes | 144,185 | 16,806 | 6,699 | 6,064 |
| JIT | gantt-small | render-attributes | 86,300 | 11,507 | 6,856 | 6,192 |
| AOT | pie-large | render-attributes | 163,897 | 150,459 | 39,750 | 39,203 |
| JIT | pie-large | render-attributes | 100,772 | 175,973 | 39,728 | 38,968 |
| AOT | pie-medium | render-attributes | 32,086 | 37,290 | 9,729 | 9,185 |
| JIT | pie-medium | render-attributes | 196,765 | 26,822 | 9,768 | 9,128 |
| AOT | pie-small | render-attributes | 32,707 | 19,818 | 3,608 | 3,064 |
| JIT | pie-small | render-attributes | 12,527 | 5,928 | 3,592 | 3,048 |
| AOT | quadrant-chart-large | render-attributes | 339,778 | 127,355 | 22,779 | 18,291 |
| JIT | quadrant-chart-large | render-attributes | 430,017 | 76,451 | 22,896 | 18,232 |
| AOT | quadrant-chart-medium | render-attributes | 140,404 | 50,787 | 9,694 | 7,673 |
| JIT | quadrant-chart-medium | render-attributes | 53,178 | 86,054 | 9,768 | 7,672 |
| AOT | quadrant-chart-small | render-attributes | 56,136 | 52,835 | 9,545 | 7,529 |
| JIT | quadrant-chart-small | render-attributes | 34,016 | 37,147 | 9,504 | 7,616 |
| AOT | requirement-large | render-attributes | 3,890,628 | 957,537 | 345,220 | 271,713 |
| JIT | requirement-large | render-attributes | 3,907,365 | 1,536,291 | 340,897 | 268,871 |
| AOT | requirement-medium | render-attributes | 560,020 | 238,830 | 77,421 | 61,266 |
| JIT | requirement-medium | render-attributes | 679,614 | 197,004 | 76,447 | 60,827 |
| AOT | requirement-small | render-attributes | 1,365,091 | 484,670 | 48,243 | 38,136 |
| JIT | requirement-small | render-attributes | 719,391 | 260,145 | 47,651 | 37,914 |
| AOT | sequence-large | render-attributes | 3,614,827 | 540,219 | 108,688 | 97,800 |
| JIT | sequence-large | render-attributes | 2,194,308 | 921,908 | 108,440 | 97,048 |
| AOT | sequence-medium | render-attributes | 1,695,643 | 222,287 | 47,624 | 44,814 |
| JIT | sequence-medium | render-attributes | 652,946 | 139,789 | 47,568 | 44,664 |
| AOT | sequence-small | render-attributes | 206,192 | 129,124 | 27,120 | 25,867 |
| JIT | sequence-small | render-attributes | 213,131 | 91,406 | 27,112 | 25,824 |
| AOT | state-large | render-attributes | 1,112,738 | 446,419 | 159,412 | 151,915 |
| JIT | state-large | render-attributes | 1,330,651 | 450,582 | 158,552 | 150,160 |
| AOT | state-medium | render-attributes | 119,282 | 64,926 | 26,073 | 24,058 |
| JIT | state-medium | render-attributes | 369,971 | 57,395 | 26,056 | 23,960 |
| AOT | state-small | render-attributes | 125,498 | 45,152 | 23,206 | 21,745 |
| JIT | state-small | render-attributes | 131,754 | 34,418 | 23,280 | 21,584 |
| AOT | xychart-large | render-attributes | 613,712 | 420,355 | 96,923 | 85,985 |
| JIT | xychart-large | render-attributes | 303,439 | 217,332 | 96,104 | 85,544 |
| AOT | xychart-medium | render-attributes | 223,694 | 110,187 | 41,277 | 36,875 |
| JIT | xychart-medium | render-attributes | 118,636 | 78,487 | 41,032 | 36,760 |
| AOT | xychart-small | render-attributes | 845,536 | 589,107 | 63,695 | 54,623 |
| JIT | xychart-small | render-attributes | 152,282 | 164,871 | 63,592 | 54,480 |
| AOT | zenuml-large | render-attributes | 926,611 | 175,067 | 42,370 | 39,140 |
| JIT | zenuml-large | render-attributes | 1,041,527 | 110,995 | 43,704 | 39,152 |
| AOT | zenuml-medium | render-attributes | 640,044 | 156,659 | 31,075 | 29,636 |
| JIT | zenuml-medium | render-attributes | 421,331 | 105,684 | 31,136 | 29,680 |
| AOT | zenuml-small | render-attributes | 253,400 | 85,980 | 17,506 | 16,402 |
| JIT | zenuml-small | render-attributes | 74,133 | 44,610 | 17,528 | 16,392 |

Every `layout` and `render-attributes` row allocates less than before or the same, except four `layout` rows that
allocate 1 to 8 bytes more: AOT xychart-large, xychart-small and zenuml-large by 1 or 2 bytes, and JIT state-small by
8 bytes. The step does not change those types' layouts, and BenchmarkDotNet's allocation count of a row moves by a few
bytes between runs.

The time is judged as CI's `budget --paired` judges it: `SplashTheMusical.Benchmarks.Paired` times STM and Mermaider
on a case in alternating rounds of one process, under JIT, and gives the median of the rounds' ratios of STM's time to
Mermaider's. A ratio over 1 is over the budget. Base and this step on the same machine, one after the other:

| Case | Base | This step |
|---|---:|---:|
| block-small | 0.52 | 0.54 |
| block-medium | 1.26 | 0.94 |
| block-large | 1.38, then 0.98 and 1.41 | 1.80, then 0.96 and 0.90 |
| c4-small | 0.61 | 0.87 |
| c4-medium | 0.57 | 0.66 |
| c4-large | 0.98 | 0.79 |
| class-small | 0.60 | 0.78 |
| class-medium | 0.45 | 0.43 |
| class-large | 0.37 | 0.41 |
| er-small | 0.69 | 0.68 |
| er-medium | 0.46 | 0.36 |
| er-large | 0.47 | 0.47 |
| flowchart-small | 0.81 | 0.81 |
| flowchart-medium | 0.79 | 0.77 |
| flowchart-large | 0.67 | 0.62 |
| gantt-small | 0.54 | 0.52 |
| gantt-medium | 0.48 | 0.48 |
| gantt-large | 0.87 | 0.82 |
| pie-small | 0.32 | 0.30 |
| pie-medium | 0.23 | 0.24 |
| pie-large | 0.23 | 0.23 |
| quadrant-chart-small | 0.57 | 0.52 |
| quadrant-chart-medium | 0.65 | 0.63 |
| quadrant-chart-large | 0.39 | 0.38 |
| requirement-small | 0.56 | 0.47 |
| requirement-medium | 0.61 | 0.50 |
| requirement-large | 0.71 | 0.58 |
| sequence-small | 0.49 | 0.42 |
| sequence-medium | 0.50 | 0.43 |
| sequence-large | 0.64 | 0.51 |
| state-small | 0.63 | 0.59 |
| state-medium | 0.78 | 0.78 |
| state-large | 1.08, then 1.08 and 1.06 | 1.03, then 1.07 and 1.08 |
| xychart-small | 1.11, then 1.14 and 1.14 | 1.10, then 1.00 and 1.08 |
| xychart-large | 0.76 | 0.73 |
| xychart-medium | 0.61 | 0.62 |

The rows that came out over 1 were run twice more on each side with rounds of 25 ms, which those are. The machine ran
other work at a load of 20 to 40 throughout, so a single ratio moves by 0.1 or more between runs, as block-large's
show. Two rows stay over the budget under JIT, as they were before the step:

- **state-large, 3% to 8% over.** Layout is about 70% of its render: the dagre port lays out each composite state as a
  graph of its own and the root around them, and `layout`'s 156 µs of the `render` row's 224 µs under JIT is mostly
  the rank, order and position phases. Drawing is about 12%. What it would take is time out of the dagre port's
  phases on clustered graphs, such as the order phase's sweeps and the cluster border nodes, or a layout through the
  layered engine once it draws state diagrams.
- **xychart-small, 0% to 8% over.** Its layout is about half the render: the d3 scale and format port makes each
  tick's value and label as strings, and each label is measured to place the axes. Drawing is about a quarter. What
  it would take is formatting the ticks into spans and measuring each distinct label once.

The paired run here is JIT only. CI's `benchmarks` job runs the same program under AOT.

### A render to a buffer

`Mermaid.RenderSvg(document, IBufferWriter<byte>)` returns no string. It draws into the render's own buffer, as the
string overload does, and writes the buffer to the destination each time the buffer is full and at the end. Its bytes
are the "render to a buffer" column above with the parse taken out: the string a render returns is two bytes per
character of the SVG, 20 KB of er-small's 41 KB and 107 KB of flowchart-large's 435 KB. Mermaider's `render` row returns a string, so the string overload is the
one held to it. A host that writes the SVG to a stream or a response saves the string's bytes and the time to decode it.

### What is left

- **Shape outlines and edge paths are still text between layout and output.** A path shape writes its `d` with
  `ShapePaths`, and `ShapeElement.Bounds` reads the text back through `PathBounds.Measure`; an edge's path goes from
  `EdgePath.Write` into the scratch's `StringBuilder`, then a `PathData` string the layout holds, then UTF-8. The
  classic look draws most shapes as polygons and rects, which hold numbers, so the text is mostly the hand-drawn look's,
  the cylinders', and the edges'. A path kept as commands and numbers would give the same box to the last digit,
  because `JsNumber` writes the shortest text that reads back as the same double, but it changes about 50 drawing
  functions and the edge writers, and this step did not do it.
- **A node is still drawn whole to be measured.** Block's sizing pass draws each outline it throws away. With paths as
  numbers, a shape could return its box alone.
- **The layout's strings and lists.** What layout still allocates is mostly the parts of a laid-out diagram: label runs
  and their lists, `FlowNode`s and `ShapeElement`s, dagre's graphs where the scratch does not reach, and the class and
  id strings each drawing holds.

## The render budget

Before this step only the `parse` rows were held, so nothing failed while a render took 5 to 15 times Mermaider's.
`Budget.Stages` now holds `render` too, by the rules AGENTS.md gives: the median ratio of STM's time to Mermaider's
over alternating rounds of one process is at most 1, and one call allocates no byte more than Mermaider's, or the row
is a line of `docs/benchmarks/over-budget.txt` and is held to it. CI's `budget` job measures every held row on each
pull request, one macOS runner for JIT and one for AOT, so it needs no BenchmarkDotNet run.

The paired program counts the bytes of one call of each side with `GC.GetAllocatedBytesForCurrentThread`, and the
budget reads them instead of the files' bytes. BenchmarkDotNet's allocation of an AOT row moves by a few bytes between
runs, as the fourth step's `layout` rows show, so a row held to the byte could fail on a change that touched nothing.

`BudgetTests` holds the bytes of the committed files, which come from one CI run, to the same rules. It judges no time,
because the files cannot judge a ratio. Their times come from separate processes. One run's files put JIT c4-medium's
`render` at 1.86 of Mermaider's and the run before at 0.57, where the paired measurement gave 0.58. One put AOT
class-medium's `render-attributes` at 7.2 times its `render`, where the paired measurement gave 4.8. CI's `budget` job
judges every row's time with the paired measurement on every pull request, which the parse rows did not have before.

The flowchart `render` rows of CI's run at `585d27417`, where flowcharts lay out with the layered engine. They come from
its `benchmarks` artifact, which `docs/benchmarks/stm.md` and `docs/benchmarks/mermaider-baseline.md` now hold:

| Job | Case | STM ns | Mermaider ns | Ratio | STM bytes | Mermaider bytes | Ratio |
|---|---|---:|---:|---:|---:|---:|---:|
| AOT | flowchart-small | 67,000 | 92,934 | 0.72 | 99,546 | 129,325 | 0.77 |
| AOT | flowchart-medium | 88,030 | 185,288 | 0.48 | 87,707 | 180,515 | 0.49 |
| AOT | flowchart-large | 709,143 | 2,298,223 | 0.31 | 483,158 | 928,192 | 0.52 |
| JIT | flowchart-small | 43,386 | 150,512 | 0.29 | 98,760 | 126,574 | 0.78 |
| JIT | flowchart-medium | 65,794 | 265,393 | 0.25 | 86,216 | 177,862 | 0.48 |
| JIT | flowchart-large | 660,393 | 2,854,560 | 0.23 | 470,757 | 929,027 | 0.51 |

No `render` row of that run allocates more than Mermaider's. A paired run of every held row on an Apple M3 Pro, at a
load of 26 to 60 and at `3eed2c6da`, gave no row over in bytes either. In time it put these rows over Mermaider's:

- block-large at 1.05 (AOT) and 1.42 (JIT);
- state-large at 1.07 and 1.27;
- xychart-small at 1.15 and 1.21;
- JIT flowchart-small and flowchart-medium at 1.05 and 1.11.

The runner gives other ratios. CI's `budget` jobs in run 46723960280, on this step's first commit, still laid out
flowcharts with the dagre port. They put every flowchart row at 0.84 or under. JIT xychart-small came out at 0.74 and
AOT block-large at 0.95. These rows were over or near 1:

| Job | Case | Ratio |
|---|---|---:|
| JIT | block-large | 1.494 |
| JIT | state-large | 1.248 |
| JIT | state-medium | 1.065 |
| JIT | gantt-large | 1.009 |
| AOT | xychart-small | 1.002 |
| AOT | state-large | 0.975 |
| JIT | state-small | 0.957 |
| JIT | c4-medium | 0.949 |
| AOT | block-large | 0.948 |
| JIT | c4-large | 0.914 |

The next run, 46734480676, on the same code, repeated the AOT ratios within 3% and moved the JIT ones by up to 0.49:
JIT xychart-small went from 0.742 to 1.232, xychart-large from 0.668 to 1.017, gantt-large from 1.009 to 0.595 and
class-large from 0.512 to 0.825. The parse rows moved by 0.05 at most. The JIT side was still compiling. The paired
program warmed each row up for a fixed 3 s, and in one row xychart-small's STM time per call was 5.6 times its time in
the other run, about the gap between tier-0 and tier-1 code. Measured with `JitInfo.GetCompiledMethodCount`, the JIT
went on compiling for 5 to 17 s on the M3 Pro at a load of 14 to 23. So `PairedTiming.Measure` now warms up for at
least the given time and on until the JIT has compiled nothing for `PairedTiming.JitQuiet`, 1 s, at most
`PairedTiming.MaxWarmup`, 20 s, and the program prints the warmup and the methods compiled during the rounds on its
error output. Under AOT the count stays at 0, so the warmup is 1 s.

Two passes of every JIT parse and render row on the M3 Pro, each row in a process of its own, then agreed within 0.07,
and the three rows closest to 1 within 0.02:

| Case | First pass | Second pass |
|---|---:|---:|
| state-large | 1.081 | 1.069 |
| xychart-small | 1.050 | 1.035 |
| block-large | 0.961 | 0.969 |
| state-medium parse | 0.846 | 0.811 |
| gantt-large | 0.781 | 0.781 |
| state-medium | 0.761 | 0.751 |
| state-small | 0.641 | 0.608 |

A listed row fails above its limit by more than `Budget.Noise`, 10%. When it is more than 10% under 1, below 0.909,
its line can go, and `budget` says so and passes. An unlisted row fails over 1. So a row under 1 is listed when it is
closer to 1 than to 0.909, and left out when it is closer to 0.909, which keeps the wider of its two margins.

### Only a regression fails

A pull request fails the `budget` job only on a row that got worse: a time over its limit and the noise, or a byte
over its line. A row under its line passes, and the log prints the line to set. Until December 2026 a bytes line of
`docs/benchmarks/own-budget.txt` also failed one byte under its limit, and a listed row failed once it came under the
budget. The exact bytes of a handDrawn render come only from CI's macOS runner, so every pull request that made such a
render allocate less failed once, and then committed the number CI printed.

Main owns the bytes lines of `docs/benchmarks/own-budget.txt`. After each push to main, CI's `own-budget-bytes` job
runs `mise run own-budget-bytes` on macos-latest. The task is `budget --bytes-only --write-own`, which counts the bytes
of each row with a bytes line through the paired program's `--bytes-only` and rewrites only those lines. Each row runs
in a process of its own and warms up as a timed row does, with `PairedTiming.WarmUp`, because tier-1 code can allocate
less than tier-0 code. The JIT rows run with `PairedRuns.WithoutDynamicPgo`, as the `budget` job's do. When the file
changed, the `own-budget-record` job commits it to main with `GITHUB_TOKEN`. main's ruleset requires no pull request,
and a push of `GITHUB_TOKEN` starts no workflow, so the commit runs no CI. When the file changed on main after the
measured commit, the run of that change sets the lines, and the job writes nothing. Time lines and the rows of `docs/benchmarks/over-budget.txt` have no such job, so their lines stay
until a pull request changes them.

CI's run 46743385882, the first with the new warmup, warmed the JIT rows up for 3 to 18 s. It put every JIT parse and
render row at 0.86 or under, so the runner's JIT is faster against Mermaider's than the M3 Pro's. JIT state-large
measured 0.776, block-large 0.791 and xychart-small 0.857. AOT state-large measured 0.791, AOT xychart-small 0.943 and
AOT block-large 1.009, where the two runs before had put it at 0.948. No row allocated more than Mermaider's. The list
holds the two AOT rows near or over 1, block-large at 1.009 and xychart-small at its first run's 1.002. Every JIT row is
off it and held to 1.

`render-attributes` is held to `Budget.AttributeTimeFactor`, 9.25, times its `render`, and to no more bytes. The same
paired run put the 78 rows at 1.2 to 4.8 times their render, with a median of 2.0. The slowest were AOT class-medium at
4.8, AOT block-small at 4.5 and JIT class-medium at 4.4, and the factor then, 6, added a quarter to the slowest. The
comment of `Budget.AttributeTimeFactor` says why it is 9.25 now.

ZenUML has no Mermaider row, so `mise run bench-compare` holds its rows to `docs/benchmarks/stm.md` alone.

### layout: dread

`layout: dread` is the engine built on mermaid 13's `layered`, which
[death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md) describes.

The stage `render-dread` of `StmBenchmarks` renders `flowchart-small`, `flowchart-medium` and `flowchart-large` of the
benchmark set with `layout: dread`. It renders through `DreadRender.Mermaid`, whose site config sets the layout and locks
it. Its rows sit beside the `render` rows of the same cases in `docs/benchmarks/stm.md`. `StmBenchmarks.Stm` has no
`IElkLayoutEngine`, so that engine lays out its `render` rows of the flowcharts too, as the stand-in for `elk`. The
`render-dread` rows measure the engine whatever the default layout and the host's engines are.

`docs/benchmarks/own-budget.txt` holds the `render-dread` rows. The paired program's stage `render-dread` times STM's
render with `layout: dread` against `MermaidLook.Mermaid`'s render of the same source and counts the bytes of each. A
row's time line is that ratio and its bytes line the bytes of one render, under the file's rules, and main's
`own-budget-bytes` job keeps the bytes lines. Each row starts with an `open` line under #824, because its numbers come
from CI's `budget` job and not from a local run. That job prints the bytes and the ratio of each open row, and a later
pull request sets the row's time and bytes lines from them.

The engine takes every array, route and level of a layout from its `DreadArena`, which hands each out again by its
place in the order a layout asks for them. The arena is part of the engine's `DreadScratch`, which a render keeps in its
pooled `DagreScratch` as `DreadLayoutEngine.DreadBuffers`, as [decision 6](#decisions-on-the-buffer-pool) keeps the
layered engine's. `DreadArenaTests` holds what the arena hands out, and
`MermaidBufferPoolTests.ASecondRenderWithLayoutDreadReusesTheEnginesBuffers` that a render keeps the buffers.

- A layout of the diagram that was laid out last allocates 1.4 KB on average and 9.1 KB at most, counted on the 1,205
  flowcharts of the corpus in a release build on 2026-12-26.
- `MermaidBufferPool` counts a slot of an engine's scratch as 64 bytes. `DreadScratch.Size` counts numbers of at most 8
  bytes, so `DreadBuffers.Size` is an eighth of it.

No benchmark runs the engine alone. [decisions/dread-on-pele.md](decisions/dread-on-pele.md#progress) has the times
measured while it was built.

### Types of STM's own

Mermaider draws no type of STM's own, such as the mockup, so no Mermaider row holds one. `StmBenchmarks.Own` holds
their cases, `mockup-small`, `mockup-large`, `figure-small` and `figure-large` of `corpus/benchmarks`, and
`docs/benchmarks/own-budget.txt` holds each render as the stage `render-own`. The paired program times it against
Mermaider's render of `flowchart-large`, `Budget.OwnTypeReference`, because the reference must be a fixed amount of work
in the same process and no change to STM moves Mermaider's. A row's time line is that ratio and its bytes line the bytes
of one render. Each row starts with an `open` line, a mockup's under #847 and a figure's under #1122.
[docs/mockup.md's Cost section](mockup.md#cost) gives the local measurements of the mockups.

### The enhanced layouts

Every row above renders in the look `mermaid`, which is what Mermaider draws too. The default look draws the types of
`EnhancedDiagrams.Types` in an enhanced layout, so none of those rows holds what a host gets by default for a gantt
chart, a sequence, an entity relationship diagram, an XY chart, a journey or a git graph.

`mise run bench-enhanced` holds them. `tests/SplashTheMusical.Benchmarks.Tests` is a test of
VerificationGlue.Tests.Benchmarks, which runs BenchmarkDotNet on the cases of those types and fails on a case over its
line of `docs/benchmarks/enhanced-budget.txt`. A line holds the bytes of one render in the default look, and the time of
that render divided by the time of the same source in the look `mermaid`. The bytes are the strict limit, 2% over what
CI's runner measured. The ratio is of the fastest iterations, because other work on the machine only adds time, and its
limit is twice what was measured and 1.50 at least, because a shared runner still moves it by half. So a layout that
becomes twice as slow fails, and a smaller loss of time shows only in the job summary. CI's `budget` job runs it on each
pull request after the JIT rows, and its job summary has the lines it measured. A case without a line fails, so a type
that joins `EnhancedDiagrams.Types` needs one. The treemap and the flowchart draw their enhanced layout only for a
source with `%% @view`, which no case of the benchmark set has, so `EnhancedBudget.ByView` leaves them out.

A change that makes a layout cheaper lowers its line to the one of the job summary, with the room the file's header
gives. A change that makes one dearer on purpose raises the line and says in the pull request what it buys.

An enhanced layout reads the theme's colours through `MermaidStyles.Tones` and its own through
`MermaidStyles.LayoutValue`, so both are computed once for each config and theme and not once for each render. A colour
that depends on the document, as a sequence's and an entity relationship diagram's do, is computed for each render.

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

## Buffer pool

With the config, the rules and the stylesheet cached, what a render still allocated was mostly buffers it threw away.
The dagre port allocated 151,000 bytes to lay out the 3 nodes and 2 edges of `flowchart-small`, and 1,055,560 bytes for
the 17 nodes and 15 edges of `flowchart-large`. Each `SvgWriter` made two arrays of 16 strings, and each string render
rented its output from `ArrayPool<byte>.Shared`.

### Decisions on the buffer pool

1. **`MermaidBufferPool` is the one place buffers are kept between calls.** It is a public sealed class. `Mermaid`
   takes it as its last constructor argument, after `styleCache`, and makes a pool of its own when none is given, so
   `Mermaid.Default` owns one. `Services.AddSplashTheMusical` registers a default with `TryAddSingleton`, which a host
   replaces by registering its own, `MermaidBufferPool.None` among them. The pool has two settings, `MaxRetained` and
   `MaxRetainedBytes`, and no virtual members: a host chooses limits, not an implementation. Cost to reverse: unsealing
   it, or adding an interface a host implements, adds API without breaking any caller. Removing it would break the
   hosts that pass one.
2. **A call rents one `RenderScratch` and returns it when it ends.** The scratch holds the output buffer of the
   overloads that return a string, `SvgWriter`'s element and attribute stacks, the `StringBuilder` edge paths are
   written in, and a `DagreScratch`. `RenderSvg(source)` rents one scratch for its parse and its render. `Parse` on its
   own rents none, because no parser keeps a buffer between calls yet: its scratch arrays come from
   `ArrayPool<T>.Shared` for the span of one method, as `PooledList` does. Numbers are formatted on the stack, so they
   need no scratch. `RenderScratch` is internal. Cost to reverse: a parser that wants a buffer adds it to
   `RenderScratch` and `Parse` rents one, a change inside the core. Making the scratch public would fix its shape in
   the API, so it stays internal until a host needs to see it.
3. **The layout project owns the dagre port's scratch.** The layout project has no reference to the core and no global
   mutable state, so `DagreScratch` is a type of the layout project that a caller passes to `DagreLayout`, and the
   core's `RenderScratch` owns one. A layout without one gets `DagreScratch.Unpooled()`, which reuses the order and
   position phases' objects within the layout and gives new graphs. `FlowchartDagre` uses the render's scratch, or one
   of its own when its context has none, such as a context a host made. Cost to reverse: low, everything is internal.
4. **Three rules keep the pool safe.**
   - Nothing rented outlives the call. The SVG string is decoded from the output buffer into a new string. A
     `DiagramLayout` holds lists and strings of exact size, such as each edge's points and path. A layout graph is only
     read inside `FlowchartDagre.Run`, before the next layout starts. A returned scratch is released: its output is
     emptied, its graphs are reset, which drops every label, and its stacks and path builder are cleared.
   - A scratch from a call that threw is dropped, not returned, because the call may have stopped half way through a
     graph or a stack.
   - A returned scratch that keeps more than `MaxRetainedBytes`, 1 MiB by default, is cut back to the size of a new
     one, and the pool keeps at most `MaxRetained`, `Environment.ProcessorCount` by default. A scratch over that number
     is left to the garbage collector. `RenderScratch.RetainedBytes` estimates the dagre graphs at 64 bytes a slot.

   `MermaidBufferPoolTests` holds each rule and renders 400 times from 16 threads through a pool of 3, comparing each
   SVG with what one thread draws. Cost to reverse: each rule is a few lines of `MermaidBufferPool.Return` and
   `Mermaid.RenderSvg`.
5. **The pool is explicit state, and the Rules of `AGENTS.md` say so.** The rule against global mutable state stands:
   the pool is an object a `Mermaid` is given or makes, and `MermaidBufferPool.None` holds an empty array. Besides the
   style cache, the pool is the only state calls of one `Mermaid` share, and it is safe on any thread, through
   `Interlocked` on its slots.
6. **The layered engine reuses the same `DagreScratch`.** `LayeredEngine.Run` takes an optional `DagreScratch`, and
   the scratch holds the engine's buffers in `DagreScratch.Rrk`, made when an engine layout first asks.
   `SplashTheMusical.Layout` cannot name `RrkBuffers`, which lives in `SplashTheMusical.ReindeerRenderingKernel`, so `DagreScratch`
   keeps it as an `IEngineScratch` in `DagreScratch.Engine`, and `Rrk` is an extension property of the engine. So a
   render's one `RenderScratch` serves whichever engine its diagram uses, and `Release`, `Clear` and `Size` cover both.
   The engine holds no state, and a layout gives the same values with and without a scratch, which
   `LayeredScratchTests` and `RrkRunTests` hold. The type keeps its name, because the core's glue already passes it.
   The core reaches the engine through `IElkLayoutEngine`, whose public method takes no scratch, so `RrkElkEngine` also
   has the internal `IElkScratchLayoutEngine` of `SplashTheMusical.Layout`, through which the core passes the render's
   `DagreScratch` and `LayoutCheck`. An engine from outside the repository gets the render's token and no scratch.
   Cost to reverse: low. The scratch is internal, the engine takes it as an optional argument, and a separate type
   would add one field to `RenderScratch` and move `RrkBuffers` out of `DagreScratch`.

### The dagre port

The port gives the same values. `DagreRankReplayTests`, `DagreOrderReplayTests` and `DagrePositionReplayTests` hold
it on every recorded layout, `DagreScratchReplayTests` requires the same values to the bit with new buffers and with a
scratch that every recording shares, and every corpus case's SVG is byte for byte what it was.

- **Graphs are reused.** `Graph.Reset` empties a graph and keeps its arrays, dictionaries and per-node `KeyOrder`
  sets, and `DagreScratch` gives the layout graph, its simplified and non-compound copies, the spanning tree, the
  layer graphs and the constraint graph out again to the next layout. `UniqueIds` keeps the dummy names it made,
  because each layout counts from 0 and asks for the same ones.
- **A list of handles is shared until the graph changes.** `KeyOrder.ToArray` returns one array until a key is added
  or removed. A change drops the array rather than writing over it, so a loop over it may change the graph. No caller
  writes to one: `Sources` and `InEdges(v, u)` copied in place before and now build their own. After a `Reset`, the
  last array is filled again when the same number of keys asks for it.
- **The order phase reuses its objects.** `SortSubgraph`'s entries and results, `ResolveConflicts`' merged entries,
  their lists, `mappedEntries`, the crossing count's positions and tree, and `initOrder`'s visited nodes come from
  `OrderScratch`, which each rank's sort gives out again. `mappedEntries` is an array by layer graph handle where dagre
  keys an object by name, and the sources are taken in the object's key order: array indexes in numeric order, then
  the other names in the order they were set. The best layering is kept as it was built, where dagre copies it,
  because nothing writes to a layer matrix once it is built.
- **The position phase reuses its arrays.** `BrandesKopf` reads the turned layering of each alignment in place through
  `Turned` rather than reversing copies, and its root, align, pos and x arrays, its conflicts and its block graph
  come from `PositionScratch`. `Position.Run` builds one layer matrix for the y and the x pass, as `positionY` changes
  no rank or order.
- **`FlowchartDagre` builds the layout graph itself.** It adds the graph's nodes and edges in the order
  `BuildLayoutGraph` took them from a `DagreInput`, keeps each node's handle, and reads the positions back by handle
  where it looked each name up. dagre removes only the nodes it adds, so an input node keeps its handle. It records
  the `DagreInput`s only when `DiagramRenderContext.RecordDagreInputs` asks, which the tests that read them set.

### Work skipped because it cannot change the result

- **The order phase ends once a sweep finds no crossings.** `order` keeps the layering with the fewest crossings and
  replaces it only for strictly fewer. A crossing count adds `weight * weightSum` over edges, so when no edge weight is
  below 0 no count is below 0, and once a sweep counts 0 no later sweep can replace it. A sweep changes only the order
  of each node on a rank: the constraint graph is new for each sweep, and the layer graphs and the ids are not
  touched. The phase ends with `assignOrder` from the best layering, which sets the order of every node a sweep set.
  So the loop ends there when every weight is at least 0, which `Order.WeightsAtLeastZero` checks once. A NaN weight
  counts NaN, which is not below 0 either.
- **One layer matrix serves both passes of `Position.Run`,** as above.

### Measurements

Measured on an Apple M3 Pro on 2026-11-30, the base being main at `cc3cfe753`. `mise run bench-dagre` and `mise run
bench` ran on both, and `dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- dagre-phases` printed the
phase bytes. Bytes are exact, times are means.

The bytes of each dagre phase group for one layout of the recorded graphs. "Reused" is a layout with a `DagreScratch`
the layouts before it used, as a render with a pooled scratch runs it, and "new" is one without.

| Graph | Before | After, new | After, reused |
|---|---:|---:|---:|
| `flowchart-small`, 3 nodes, 2 edges: build, rank, order, position | 6,976 + 26,184 + 97,424 + 20,416 = 151,000 | 87,512 | 968 + 4,304 + 3,864 + 368 = 9,504 |
| `flowchart-large`, 17 nodes, 15 edges | 25,656 + 166,856 + 680,584 + 182,464 = 1,055,560 | 632,328 | 4,664 + 25,152 + 34,688 + 1,624 = 66,128 |
| `state-small`, 1 node | 4,528 + 18,480 + 16,472 + 10,264 = 49,744 | 33,624 | 384 + 2,272 + 384 + 120 = 3,160 |

The dagre port on the graphs of `DagreGraphs.Flowchart`, AOT, ns and bytes per layout:

| Nodes | Before | After, new | After, reused |
|---:|---:|---:|---:|
| 2 | 15,120 ns, 101,424 B | 9,097 ns, 60,784 B | 5,447 ns, 6,272 B |
| 3 | 21,993 ns, 126,552 B | 13,653 ns, 77,960 B | 8,538 ns, 9,136 B |
| 4 | 32,766 ns, 179,296 B | 19,381 ns, 104,600 B | 11,992 ns, 11,984 B |
| 5 | 52,262 ns, 248,896 B | 30,670 ns, 147,608 B | 19,998 ns, 17,576 B |
| 10 | 152,738 ns, 695,338 B | 90,511 ns, 413,081 B | 58,053 ns, 44,488 B |
| 100 | 2,129,517 ns, 6,260,572 B | 1,383,193 ns, 3,666,328 B | 805,952 ns, 434,733 B |
| 1,000 | 46,197,150 ns, 72,420,644 B | 36,115,426 ns, 41,012,688 B | 20,271,827 ns, 8,536,696 B |

The JIT rows fall in the same proportions, and `docs/benchmarks/dagre.md` holds them.

`render` of the benchmark cases, AOT, bytes before and after. These renders do not cache the config, the rules or the
stylesheet, which other steps of issue 158 do, so most of what remains is theirs.

| Case | Before | After |
|---|---:|---:|
| flowchart-small | 1,006,503 | 858,556 |
| flowchart-medium | 889,063 | 611,636 |
| flowchart-large | 2,272,331 | 1,231,851 |
| state-large | 1,148,311 | 819,124 |
| class-large | 1,660,477 | 757,010 |
| er-small | 798,337 | 575,496 |
| requirement-large | 1,250,919 | 844,391 |

The `layout` rows of `StmBenchmarks` make a context without a scratch, so they show the "new" column: flowchart-large
went from 1,583,779 to 1,096,312 bytes. The types that do not call dagre, block, C4, sequence, ZenUML, pie and
quadrant, are within the run's noise in time and allocate the same, give or take a few bytes. `mise run bench-compare`
passed every row against `docs/benchmarks/stm.md`.

## Native AOT

Most AOT rows of `docs/benchmarks/stm.md` were 1.1 to 1.9 times their JIT rows. A render under native AOT runs the same
code without dynamic PGO, so ILC cannot devirtualize an interface call from a profile, inline a call the profile shows
hot, or lay out blocks by their counts. `sample` profiles of the AOT build, beside profiles of the JIT build read through
the runtime's perf map, showed where that cost the most:

- `PathBounds` read the numbers of each edge's path back with `double.Parse`, 12% of an AOT flowchart-large render
  against 6% under JIT. `JsNumberParse.TryExact` reads a number whose digits make an integer of at most 2^53 and whose
  power of ten is at most 22 as one multiplication or division of exact doubles, which rounds as `double.Parse` does.
  `JsNumberParseTests` holds it to `double.Parse`.
- `JsNumber.Format` went through .NET's `"R"` digits, Grisu3 and a parse of the exponent for every coordinate, about
  a fifth of a render under both. `JsNumber.TryFormatDecimal` writes a short decimal directly, and `JsNumberTests`
  holds it to `FormatShortest`, the `"R"` path.
- `span.StartsWith(text, StringComparison.Ordinal)` switches on the comparison, so ILC does not inline it and the
  comparison with a constant is never unrolled. Without the profile, the lexers of block diagrams spent 24% of a parse
  in `StartsWith` and `SequenceEqual`. The lexers call `MemoryExtensions.StartsWith<T>`, the same ordinal comparison.
  CA1310 is an error in `src`, so a `string` receiver cannot lose its comparison the same way.
- `RequirementLexer.FindDirections` called `StartsWith` at every character of a line, once per direction name. It now
  finds each `direction` with `LastIndexOfAny` and matches the four names in one pass.
- `SvgWriter` wrote through `IBufferWriter<byte>`, two interface calls per write. It calls a render's own
  `PooledBufferWriter`, which is sealed, directly, without a field more.
- `NodeShapes.ForHandler`, `LineJumps.FindEdgeIntersections` and the layered engine's edge labels read
  `IReadOnlyList<T>` in loops. They read an array or a span of the list.

The `stm` command and the paired benchmark program set `OptimizationPreference` to `Speed`, as BenchmarkDotNet's
`NativeAotToolchain` does for the AOT job of `docs/benchmarks/stm.md`. It made AOT renders 6 to 16% faster, 9% at the
median of 12 cases, and the AOT
`stm` 4% larger: 7,153,232 bytes with the default and 7,480,752 with `Speed` on macOS arm64. A host sets it in its own
project, because ILC's options belong to the application.

What is left is the profile itself. On the same machine Mermaider's AOT renders are about 1.3 times its JIT renders
too. ILC reads a static profile through `MibcFile` items, which a package can add to a host's build from its build
targets. STM has no such profile: it would be collected with `dotnet-pgo` from JIT runs of the benchmark set and kept
current with the code.
