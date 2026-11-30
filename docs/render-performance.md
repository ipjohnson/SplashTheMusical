# Render performance

The design for the fixed cost of a render, for ipjohnson/SplashTheMusical#158. Its [decisions](#decisions) are made,
each with what it costs to reverse. The first step is built: the resolved config is cached per diagram type and config.
The next step, `stp-style-cache-contents`, adds the type's CSS rules, the stylesheet bytes, the marker definitions and
layout settings to the same cache entry.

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

The 48 bytes are the `MermaidStyleKey` of the lookup. What is left that does not depend on the diagram is the next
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

`MermaidStyleKey` holds the inputs of the resolution: the diagram type, the site config with `MermaidOptions.LockedKeys`
applied, the `IThemeProvider`, and the config `PreambleConfig.Resolve` gives the document's front matter and
directives. The resolution is a pure function of them. The key compares the theme provider by reference and the two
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
| A document without config, after the first of its type | Makes a 48-byte key and finds it by reference comparisons |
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
| 3 | What the key compares | The diagram type by value, the site config and the document's config by value, the theme provider by reference | Comparing the configs by reference would make a new but equal `SiteConfig` miss every time. Comparing the theme provider by value is not possible, because a provider is code |
| 4 | Which entries `MermaidStyleCache` keeps without bound | Keys without `HasCallConfig`: one per diagram type for each site config and theme provider of the instances that share the cache | A host that shares one cache between instances with many site configs can use its own cache, or give each instance its own |
| 5 | The bound and the eviction of the other entries | `DefaultCapacity` is 64. Adding one more evicts the key used longest ago, found by a scan of the 64 entries under a lock on the add path | Changing the number or the policy changes no API. An entry holds one `MermaidConfig` now, and the next step adds the rules and stylesheet bytes, so the bound may need to fall then |
| 6 | Passed-in styles that do not fit | Ignored, and the render asks the cache | Throwing instead would break a host that passes the styles of one document to all its renders |
| 7 | A context made from a config | `DiagramRenderContext`'s public constructor keeps taking a `MermaidConfig`, and wraps it in styles whose key no render matches | A constructor that takes `MermaidStyles` can be added. Removing the config one breaks the tests and hosts that build a context |
| 8 | A site theme that does not parse | Throws when a diagram uses the site's theme. A diagram whose own theme replaces it, such as a flowchart's `redux-color`, draws | Computing the site's theme eagerly again costs the unused theme on the first render of each site config |
| 9 | The look of [looks-and-svg-writers.md](looks-and-svg-writers.md) | Not in the key yet. A look changes the config defaults and the theme, so it joins `MermaidStyleKey` as one more field compared by reference, and `ConfigSite` takes its config defaults | Nothing until a look ships. The key's constructor is internal, so adding a field breaks no host |

A host implements `IMermaidStyleCache` with these rules. It serves many threads at once. It returns, for a key, styles
`create` made for an equal key. It may call `create` more than once for one key, because `create` is pure. An
exception from `create` is the render's and is not kept.

## Tests

`StyleCacheTests` in `tests/SplashTheMusical.Tests` covers the cache: one resolution per type, shared entries for front
matter that differs only in its title, passed-in styles that fit and that do not, a cache that keeps nothing, an equal
`SiteConfig` on each call, eviction, `LockedKeys`, the theme provider in the key, a resolution that throws, many
threads, and the 48 bytes of a hit. `StyleCacheTests` in `tests/SplashTheMusical.Conformance` draws every corpus case
from a cache every case before it filled, from no cache, with its own styles passed in, with another case's styles
passed in, and with the site config passed on each call, and compares the SVG, also in the attribute output.
