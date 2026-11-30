# Render performance

The goal of [issue 158](https://github.com/ipjohnson/SplashTheMusical/issues/158) is that a host that renders a diagram
with STM waits no longer than it would with Mermaider, and STM allocates no more, on every benchmark case both engines
draw in full. This file records the decisions made towards it, with what each costs to reverse, and the measurements
that led to them.

## Buffer pool

With the config, the rules and the stylesheet cached, what a render still allocated was mostly buffers it threw away.
The dagre port allocated 151,000 bytes to lay out the 3 nodes and 2 edges of `flowchart-small`, and 1,055,560 bytes for
the 17 nodes and 15 edges of `flowchart-large`. Each `SvgWriter` made two arrays of 16 strings, and each string render
rented its output from `ArrayPool<byte>.Shared`.

### Decisions

1. **`MermaidBufferPool` is the one place buffers are kept between calls.** It is a public sealed class. `Mermaid`
   takes it as its last constructor argument, after `themes`, and makes a pool of its own when none is given, so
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
   the pool is an object a `Mermaid` is given or makes, and `MermaidBufferPool.None` holds an empty array. The pool is
   the only state calls of one `Mermaid` share, and it is safe on any thread, through `Interlocked` on its slots.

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
