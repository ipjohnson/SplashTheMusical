# Layered engine benchmark results

The time and allocation of the layered engine of `src/SplashTheMusical.Layout/Layered` beside the dagre port's,
on the graphs of `LayoutCases` in `tests/SplashTheMusical.Benchmarks.Layouts`. `graph-N` is the seeded
flowchart-shaped graph of N nodes of `DagreGraphs.Flowchart`, the graphs of [dagre.md](dagre.md). `nodes-N` is
its nodes without its edges. `flowchart-small`, `flowchart-medium` and `flowchart-large` are the cases of the
benchmark set, laid out from the inputs mermaid.js gave dagre and ELK in their `.dagre.txt` and `.elk.txt`
recordings. The engine's `layout` is `LayeredEngine.Run`, and a case the engine refuses today has no `layout` row
for it. The other stages are those of `LayeredStages`, each run alone on the graph the stages before it left:
`build` is `LayeredGraph.Build`, `S0` to `S5` are the stages of
[the design](../layered-layout/design.md#stages), `edge-free` is `EdgeFreePlacement` and `output` is
`LayeredGraph.ToLayout`. `Scratch` is `none` for new buffers and `reused` for a `DagreScratch` the calls before
used, as a render with a pooled scratch runs it. `ns` is the mean time per call and `Bytes` the bytes allocated
per call. Written by `mise run bench-layered`.

The budget of [the design's cost section](../layered-layout/design.md#cost) is not judged from this file. `mise
run layered-budget` measures it in alternating rounds of one process.

| Property | Value |
|---|---|
| Date | 2026-12-01 |
| Machine | Apple M3 Pro, 11 logical cores |
| OS | macOS 27.0.1 (osx-arm64) |
| Runtime | .NET 10.0.15 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Whole layouts

The engine's time and bytes divided by the dagre port's, on the cases both lay out.

| Job | Case | Nodes | Edges | Scratch | dagre ns | layered ns | Time ratio | dagre Bytes | layered Bytes | Bytes ratio |
|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|
| AOT | graph-2 | 2 | 1 | none | 18646 | 13779 | 0.74 | 60824 | 47448 | 0.78 |
| AOT | graph-2 | 2 | 1 | reused | 13415 | 9236 | 0.69 | 6304 | 30096 | 4.77 |
| AOT | graph-3 | 3 | 2 | none | 128863 | 38358 | 0.30 | 78001 | 59136 | 0.76 |
| AOT | graph-3 | 3 | 2 | reused | 37911 | 31723 | 0.84 | 9168 | 39544 | 4.31 |
| AOT | graph-4 | 4 | 3 | none | 29428 | 71354 | 2.42 | 104640 | 71016 | 0.68 |
| AOT | graph-4 | 4 | 3 | reused | 33886 | 36071 | 1.06 | 12016 | 48752 | 4.06 |
| AOT | graph-5 | 5 | 5 | none | 44102 | 32795 | 0.74 | 147648 | 88160 | 0.60 |
| AOT | graph-5 | 5 | 5 | reused | 36579 | 21292 | 0.58 | 17608 | 62688 | 3.56 |
| AOT | graph-10 | 10 | 11 | none | 92559 | 45523 | 0.49 | 413121 | 176160 | 0.43 |
| AOT | graph-10 | 10 | 11 | reused | 59766 | 41831 | 0.70 | 44520 | 133528 | 3.00 |
| AOT | graph-100 | 100 | 130 | none | 1580362 | 1298109 | 0.82 | 3666370 | 1909394 | 0.52 |
| AOT | graph-100 | 100 | 130 | reused | 994399 | 1200066 | 1.21 | 434767 | 1407638 | 3.24 |
| AOT | graph-1000 | 1000 | 1305 | none | 36848312 | 17426346 | 0.47 | 41012728 | 25209552 | 0.61 |
| AOT | graph-1000 | 1000 | 1305 | reused | 23576836 | 15000347 | 0.64 | 8536728 | 20322696 | 2.38 |
| AOT | nodes-2 | 2 | 0 | none | 5141 | 2179 | 0.42 | 37776 | 3880 | 0.10 |
| AOT | nodes-2 | 2 | 0 | reused | 3119 | 5250 | 1.68 | 3928 | 3304 | 0.84 |
| AOT | nodes-3 | 3 | 0 | none | 50631 | 1938 | 0.04 | 42120 | 4960 | 0.12 |
| AOT | nodes-3 | 3 | 0 | reused | 24186 | 1791 | 0.07 | 5144 | 3944 | 0.77 |
| AOT | nodes-4 | 4 | 0 | none | 31479 | 4243 | 0.13 | 47200 | 6024 | 0.13 |
| AOT | nodes-4 | 4 | 0 | reused | 9678 | 1633 | 0.17 | 6216 | 5008 | 0.81 |
| AOT | nodes-5 | 5 | 0 | none | 71579 | 5105 | 0.07 | 53992 | 6808 | 0.13 |
| AOT | nodes-5 | 5 | 0 | reused | 17435 | 10230 | 0.59 | 7016 | 5640 | 0.80 |
| AOT | nodes-10 | 10 | 0 | none | 35465 | 3292 | 0.09 | 81616 | 11896 | 0.15 |
| AOT | nodes-10 | 10 | 0 | reused | 25953 | 3207 | 0.12 | 12440 | 9528 | 0.77 |
| AOT | nodes-100 | 100 | 0 | none | 284834 | 27274 | 0.10 | 862754 | 99784 | 0.12 |
| AOT | nodes-100 | 100 | 0 | reused | 181843 | 63727 | 0.35 | 106681 | 77944 | 0.73 |
| AOT | flowchart-small | 3 | 2 | none | 16460 | 11842 | 0.72 | 87800 | 59040 | 0.67 |
| AOT | flowchart-small | 3 | 2 | reused | 9870 | 10763 | 1.09 | 9784 | 38568 | 3.94 |
| AOT | flowchart-medium | 4 | 2 | none | 51623 | 26256 | 0.51 | 163712 | 60408 | 0.37 |
| AOT | flowchart-medium | 4 | 2 | reused | 40748 | 23156 | 0.57 | 18544 | 41352 | 2.23 |
| AOT | flowchart-large | 17 | 15 | none | 171319 | 68491 | 0.40 | 634825 | 251736 | 0.40 |
| AOT | flowchart-large | 17 | 15 | reused | 120676 | 63610 | 0.53 | 68617 | 196928 | 2.87 |
| JIT | graph-2 | 2 | 1 | none | 17732 | 8062 | 0.45 | 60680 | 45032 | 0.74 |
| JIT | graph-2 | 2 | 1 | reused | 8527 | 4964 | 0.58 | 6160 | 27680 | 4.49 |
| JIT | graph-3 | 3 | 2 | none | 72011 | 20051 | 0.28 | 77760 | 56648 | 0.73 |
| JIT | graph-3 | 3 | 2 | reused | 70877 | 18426 | 0.26 | 8928 | 37056 | 4.15 |
| JIT | graph-4 | 4 | 3 | none | 35476 | 17532 | 0.49 | 104304 | 67112 | 0.64 |
| JIT | graph-4 | 4 | 3 | reused | 23286 | 20086 | 0.86 | 11680 | 44848 | 3.84 |
| JIT | graph-5 | 5 | 5 | none | 34624 | 16713 | 0.48 | 147072 | 83872 | 0.57 |
| JIT | graph-5 | 5 | 5 | reused | 21648 | 13917 | 0.64 | 17032 | 58464 | 3.43 |
| JIT | graph-10 | 10 | 11 | none | 76020 | 31611 | 0.42 | 411440 | 157152 | 0.38 |
| JIT | graph-10 | 10 | 11 | reused | 41806 | 27428 | 0.66 | 42840 | 114744 | 2.68 |
| JIT | graph-100 | 100 | 130 | none | 1321133 | 788560 | 0.60 | 3651960 | 1731096 | 0.47 |
| JIT | graph-100 | 100 | 130 | reused | 874458 | 768662 | 0.88 | 420360 | 1230784 | 2.93 |
| JIT | graph-1000 | 1000 | 1305 | none | 27937908 | 14621177 | 0.52 | 40861576 | 23601824 | 0.58 |
| JIT | graph-1000 | 1000 | 1305 | reused | 17043796 | 15047995 | 0.88 | 8385408 | 18714088 | 2.23 |
| JIT | nodes-2 | 2 | 0 | none | 4622 | 807 | 0.17 | 37680 | 3776 | 0.10 |
| JIT | nodes-2 | 2 | 0 | reused | 2238 | 3496 | 1.56 | 3832 | 3200 | 0.84 |
| JIT | nodes-3 | 3 | 0 | none | 18383 | 2778 | 0.15 | 41976 | 4832 | 0.12 |
| JIT | nodes-3 | 3 | 0 | reused | 22039 | 1315 | 0.06 | 5000 | 3816 | 0.76 |
| JIT | nodes-4 | 4 | 0 | none | 30253 | 2127 | 0.07 | 47008 | 5864 | 0.12 |
| JIT | nodes-4 | 4 | 0 | reused | 5878 | 2569 | 0.44 | 6024 | 4848 | 0.80 |
| JIT | nodes-5 | 5 | 0 | none | 46349 | 7475 | 0.16 | 53752 | 6416 | 0.12 |
| JIT | nodes-5 | 5 | 0 | reused | 7549 | 6300 | 0.83 | 6776 | 5312 | 0.78 |
| JIT | nodes-10 | 10 | 0 | none | 20251 | 2416 | 0.12 | 81136 | 11120 | 0.14 |
| JIT | nodes-10 | 10 | 0 | reused | 17162 | 3057 | 0.18 | 11960 | 8816 | 0.74 |
| JIT | nodes-100 | 100 | 0 | none | 250267 | 21155 | 0.08 | 857952 | 93656 | 0.11 |
| JIT | nodes-100 | 100 | 0 | reused | 114640 | 39338 | 0.34 | 101880 | 71880 | 0.71 |
| JIT | flowchart-small | 3 | 2 | none | 13403 | 7505 | 0.56 | 87560 | 55264 | 0.63 |
| JIT | flowchart-small | 3 | 2 | reused | 6715 | 6080 | 0.91 | 9544 | 34792 | 3.65 |
| JIT | flowchart-medium | 4 | 2 | none | 43350 | 18524 | 0.43 | 162992 | 59560 | 0.37 |
| JIT | flowchart-medium | 4 | 2 | reused | 25398 | 19581 | 0.77 | 17824 | 40504 | 2.27 |
| JIT | flowchart-large | 17 | 15 | none | 140640 | 48536 | 0.35 | 632376 | 229200 | 0.36 |
| JIT | flowchart-large | 17 | 15 | reused | 88029 | 45287 | 0.51 | 66168 | 174680 | 2.64 |

## Results

| Job | Case | Nodes | Edges | Engine | Stage | Scratch | ns | Bytes |
|---|---|---:|---:|---|---|---|---:|---:|
| AOT | graph-2 | 2 | 1 | dagre | layout | none | 18646 | 60824 |
| AOT | graph-2 | 2 | 1 | dagre | layout | reused | 13415 | 6304 |
| AOT | graph-2 | 2 | 1 | layered | layout | none | 13779 | 47448 |
| AOT | graph-2 | 2 | 1 | layered | layout | reused | 9236 | 30096 |
| AOT | graph-2 | 2 | 1 | layered | build | reused | 531 | 880 |
| AOT | graph-2 | 2 | 1 | layered | S0 | reused | 503 | 1936 |
| AOT | graph-2 | 2 | 1 | layered | S1 | reused | 199 | 456 |
| AOT | graph-2 | 2 | 1 | layered | S2 | reused | 2217 | 3696 |
| AOT | graph-2 | 2 | 1 | layered | S3 | reused | 15139 | 10784 |
| AOT | graph-2 | 2 | 1 | layered | S5 | reused | 7018 | 12376 |
| AOT | graph-2 | 2 | 1 | layered | output | reused | 121 | 616 |
| AOT | graph-3 | 3 | 2 | dagre | layout | none | 128863 | 78001 |
| AOT | graph-3 | 3 | 2 | dagre | layout | reused | 37911 | 9168 |
| AOT | graph-3 | 3 | 2 | layered | layout | none | 38358 | 59136 |
| AOT | graph-3 | 3 | 2 | layered | layout | reused | 31723 | 39544 |
| AOT | graph-3 | 3 | 2 | layered | build | reused | 1636 | 1152 |
| AOT | graph-3 | 3 | 2 | layered | S0 | reused | 1252 | 2088 |
| AOT | graph-3 | 3 | 2 | layered | S1 | reused | 357 | 472 |
| AOT | graph-3 | 3 | 2 | layered | S2 | reused | 10614 | 4720 |
| AOT | graph-3 | 3 | 2 | layered | S3 | reused | 5038 | 11944 |
| AOT | graph-3 | 3 | 2 | layered | S5 | reused | 5041 | 18416 |
| AOT | graph-3 | 3 | 2 | layered | output | reused | 416 | 824 |
| AOT | graph-4 | 4 | 3 | dagre | layout | none | 29428 | 104640 |
| AOT | graph-4 | 4 | 3 | dagre | layout | reused | 33886 | 12016 |
| AOT | graph-4 | 4 | 3 | layered | layout | none | 71354 | 71016 |
| AOT | graph-4 | 4 | 3 | layered | layout | reused | 36071 | 48752 |
| AOT | graph-4 | 4 | 3 | layered | build | reused | 1041 | 1512 |
| AOT | graph-4 | 4 | 3 | layered | S0 | reused | 1139 | 2312 |
| AOT | graph-4 | 4 | 3 | layered | S1 | reused | 308 | 560 |
| AOT | graph-4 | 4 | 3 | layered | S2 | reused | 4370 | 6416 |
| AOT | graph-4 | 4 | 3 | layered | S3 | reused | 8436 | 13760 |
| AOT | graph-4 | 4 | 3 | layered | S5 | reused | 11129 | 22936 |
| AOT | graph-4 | 4 | 3 | layered | output | reused | 395 | 824 |
| AOT | graph-5 | 5 | 5 | dagre | layout | none | 44102 | 147648 |
| AOT | graph-5 | 5 | 5 | dagre | layout | reused | 36579 | 17608 |
| AOT | graph-5 | 5 | 5 | layered | layout | none | 32795 | 88160 |
| AOT | graph-5 | 5 | 5 | layered | layout | reused | 21292 | 62688 |
| AOT | graph-5 | 5 | 5 | layered | build | reused | 687 | 1984 |
| AOT | graph-5 | 5 | 5 | layered | S0 | reused | 754 | 2688 |
| AOT | graph-5 | 5 | 5 | layered | S1 | reused | 229 | 584 |
| AOT | graph-5 | 5 | 5 | layered | S2 | reused | 3612 | 8128 |
| AOT | graph-5 | 5 | 5 | layered | S3 | reused | 11059 | 16904 |
| AOT | graph-5 | 5 | 5 | layered | S5 | reused | 12879 | 30112 |
| AOT | graph-5 | 5 | 5 | layered | output | reused | 245 | 936 |
| AOT | graph-10 | 10 | 11 | dagre | layout | none | 92559 | 413121 |
| AOT | graph-10 | 10 | 11 | dagre | layout | reused | 59766 | 44520 |
| AOT | graph-10 | 10 | 11 | layered | layout | none | 45523 | 176160 |
| AOT | graph-10 | 10 | 11 | layered | layout | reused | 41831 | 133528 |
| AOT | graph-10 | 10 | 11 | layered | build | reused | 993 | 3728 |
| AOT | graph-10 | 10 | 11 | layered | S0 | reused | 1054 | 3920 |
| AOT | graph-10 | 10 | 11 | layered | S1 | reused | 397 | 1144 |
| AOT | graph-10 | 10 | 11 | layered | S2 | reused | 7030 | 15896 |
| AOT | graph-10 | 10 | 11 | layered | S3 | reused | 13799 | 27112 |
| AOT | graph-10 | 10 | 11 | layered | S5 | reused | 18621 | 74512 |
| AOT | graph-10 | 10 | 11 | layered | output | reused | 277 | 1256 |
| AOT | graph-100 | 100 | 130 | dagre | layout | none | 1580362 | 3666370 |
| AOT | graph-100 | 100 | 130 | dagre | layout | reused | 994399 | 434767 |
| AOT | graph-100 | 100 | 130 | layered | layout | none | 1298109 | 1909394 |
| AOT | graph-100 | 100 | 130 | layered | layout | reused | 1200066 | 1407638 |
| AOT | graph-100 | 100 | 130 | layered | build | reused | 19914 | 35216 |
| AOT | graph-100 | 100 | 130 | layered | S0 | reused | 23407 | 25464 |
| AOT | graph-100 | 100 | 130 | layered | S1 | reused | 4878 | 8208 |
| AOT | graph-100 | 100 | 130 | layered | S2 | reused | 171619 | 261297 |
| AOT | graph-100 | 100 | 130 | layered | S3 | reused | 114695 | 231969 |
| AOT | graph-100 | 100 | 130 | layered | S5 | reused | 201578 | 762041 |
| AOT | graph-100 | 100 | 130 | layered | output | reused | 5580 | 9608 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | none | 36848312 | 41012728 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 23576836 | 8536728 |
| AOT | graph-1000 | 1000 | 1305 | layered | layout | none | 17426346 | 25209552 |
| AOT | graph-1000 | 1000 | 1305 | layered | layout | reused | 15000347 | 20322696 |
| AOT | graph-1000 | 1000 | 1305 | layered | build | reused | 113167 | 341265 |
| AOT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 243070 | 238489 |
| AOT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 60848 | 80152 |
| AOT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 10536040 | 9664811 |
| AOT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 1182785 | 1936375 |
| AOT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 4930889 | 7260021 |
| AOT | graph-1000 | 1000 | 1305 | layered | output | reused | 75841 | 94888 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | none | 5141 | 37776 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | reused | 3119 | 3928 |
| AOT | nodes-2 | 2 | 0 | layered | layout | none | 2179 | 3880 |
| AOT | nodes-2 | 2 | 0 | layered | layout | reused | 5250 | 3304 |
| AOT | nodes-2 | 2 | 0 | layered | build | reused | 171 | 672 |
| AOT | nodes-2 | 2 | 0 | layered | S0 | reused | 1637 | 1880 |
| AOT | nodes-2 | 2 | 0 | layered | edge-free | reused | 571 | 2160 |
| AOT | nodes-2 | 2 | 0 | layered | output | reused | 342 | 440 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | none | 50631 | 42120 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | reused | 24186 | 5144 |
| AOT | nodes-3 | 3 | 0 | layered | layout | none | 1938 | 4960 |
| AOT | nodes-3 | 3 | 0 | layered | layout | reused | 1791 | 3944 |
| AOT | nodes-3 | 3 | 0 | layered | build | reused | 1162 | 800 |
| AOT | nodes-3 | 3 | 0 | layered | S0 | reused | 1598 | 2144 |
| AOT | nodes-3 | 3 | 0 | layered | edge-free | reused | 5326 | 2464 |
| AOT | nodes-3 | 3 | 0 | layered | output | reused | 166 | 648 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | none | 31479 | 47200 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | reused | 9678 | 6216 |
| AOT | nodes-4 | 4 | 0 | layered | layout | none | 4243 | 6024 |
| AOT | nodes-4 | 4 | 0 | layered | layout | reused | 1633 | 5008 |
| AOT | nodes-4 | 4 | 0 | layered | build | reused | 350 | 1016 |
| AOT | nodes-4 | 4 | 0 | layered | S0 | reused | 818 | 2952 |
| AOT | nodes-4 | 4 | 0 | layered | edge-free | reused | 2614 | 3312 |
| AOT | nodes-4 | 4 | 0 | layered | output | reused | 309 | 648 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | none | 71579 | 53992 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | reused | 17435 | 7016 |
| AOT | nodes-5 | 5 | 0 | layered | layout | none | 5105 | 6808 |
| AOT | nodes-5 | 5 | 0 | layered | layout | reused | 10230 | 5640 |
| AOT | nodes-5 | 5 | 0 | layered | build | reused | 379 | 1200 |
| AOT | nodes-5 | 5 | 0 | layered | S0 | reused | 1480 | 3304 |
| AOT | nodes-5 | 5 | 0 | layered | edge-free | reused | 4108 | 3760 |
| AOT | nodes-5 | 5 | 0 | layered | output | reused | 711 | 648 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | none | 35465 | 81616 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | reused | 25953 | 12440 |
| AOT | nodes-10 | 10 | 0 | layered | layout | none | 3292 | 11896 |
| AOT | nodes-10 | 10 | 0 | layered | layout | reused | 3207 | 9528 |
| AOT | nodes-10 | 10 | 0 | layered | build | reused | 1525 | 2080 |
| AOT | nodes-10 | 10 | 0 | layered | S0 | reused | 2234 | 5816 |
| AOT | nodes-10 | 10 | 0 | layered | edge-free | reused | 4084 | 6560 |
| AOT | nodes-10 | 10 | 0 | layered | output | reused | 331 | 856 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | none | 284834 | 862754 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | reused | 181843 | 106681 |
| AOT | nodes-100 | 100 | 0 | layered | layout | none | 27274 | 99784 |
| AOT | nodes-100 | 100 | 0 | layered | layout | reused | 63727 | 77944 |
| AOT | nodes-100 | 100 | 0 | layered | build | reused | 5857 | 16432 |
| AOT | nodes-100 | 100 | 0 | layered | S0 | reused | 12859 | 50320 |
| AOT | nodes-100 | 100 | 0 | layered | edge-free | reused | 48032 | 55632 |
| AOT | nodes-100 | 100 | 0 | layered | output | reused | 3883 | 5848 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | none | 16460 | 87800 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | reused | 9870 | 9784 |
| AOT | flowchart-small | 3 | 2 | layered | layout | none | 11842 | 59040 |
| AOT | flowchart-small | 3 | 2 | layered | layout | reused | 10763 | 38568 |
| AOT | flowchart-small | 3 | 2 | layered | build | reused | 307 | 1152 |
| AOT | flowchart-small | 3 | 2 | layered | S0 | reused | 445 | 2088 |
| AOT | flowchart-small | 3 | 2 | layered | S1 | reused | 128 | 544 |
| AOT | flowchart-small | 3 | 2 | layered | S2 | reused | 1609 | 4904 |
| AOT | flowchart-small | 3 | 2 | layered | S3 | reused | 4332 | 12512 |
| AOT | flowchart-small | 3 | 2 | layered | S5 | reused | 3356 | 16800 |
| AOT | flowchart-small | 3 | 2 | layered | output | reused | 135 | 824 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | none | 51623 | 163712 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | reused | 40748 | 18544 |
| AOT | flowchart-medium | 4 | 2 | layered | layout | none | 26256 | 60408 |
| AOT | flowchart-medium | 4 | 2 | layered | layout | reused | 23156 | 41352 |
| AOT | flowchart-medium | 4 | 2 | layered | build | reused | 717 | 1408 |
| AOT | flowchart-medium | 4 | 2 | layered | S0 | reused | 404 | 1936 |
| AOT | flowchart-medium | 4 | 2 | layered | S1 | reused | 132 | 480 |
| AOT | flowchart-medium | 4 | 2 | layered | S2 | reused | 1594 | 4672 |
| AOT | flowchart-medium | 4 | 2 | layered | S3 | reused | 3761 | 11824 |
| AOT | flowchart-medium | 4 | 2 | layered | S5 | reused | 3717 | 18824 |
| AOT | flowchart-medium | 4 | 2 | layered | output | reused | 264 | 824 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | none | 171319 | 634825 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | reused | 120676 | 68617 |
| AOT | flowchart-large | 17 | 15 | layered | layout | none | 68491 | 251736 |
| AOT | flowchart-large | 17 | 15 | layered | layout | reused | 63610 | 196928 |
| AOT | flowchart-large | 17 | 15 | layered | build | reused | 1517 | 5560 |
| AOT | flowchart-large | 17 | 15 | layered | S0 | reused | 1343 | 4488 |
| AOT | flowchart-large | 17 | 15 | layered | S1 | reused | 544 | 1536 |
| AOT | flowchart-large | 17 | 15 | layered | S2 | reused | 10062 | 20712 |
| AOT | flowchart-large | 17 | 15 | layered | S3 | reused | 16459 | 38864 |
| AOT | flowchart-large | 17 | 15 | layered | S5 | reused | 28214 | 99728 |
| AOT | flowchart-large | 17 | 15 | layered | output | reused | 392 | 2048 |
| JIT | graph-2 | 2 | 1 | dagre | layout | none | 17732 | 60680 |
| JIT | graph-2 | 2 | 1 | dagre | layout | reused | 8527 | 6160 |
| JIT | graph-2 | 2 | 1 | layered | layout | none | 8062 | 45032 |
| JIT | graph-2 | 2 | 1 | layered | layout | reused | 4964 | 27680 |
| JIT | graph-2 | 2 | 1 | layered | build | reused | 225 | 880 |
| JIT | graph-2 | 2 | 1 | layered | S0 | reused | 621 | 1944 |
| JIT | graph-2 | 2 | 1 | layered | S1 | reused | 189 | 488 |
| JIT | graph-2 | 2 | 1 | layered | S2 | reused | 3906 | 3624 |
| JIT | graph-2 | 2 | 1 | layered | S3 | reused | 2357 | 10016 |
| JIT | graph-2 | 2 | 1 | layered | S5 | reused | 11346 | 10840 |
| JIT | graph-2 | 2 | 1 | layered | output | reused | 146 | 576 |
| JIT | graph-3 | 3 | 2 | dagre | layout | none | 72011 | 77760 |
| JIT | graph-3 | 3 | 2 | dagre | layout | reused | 70877 | 8928 |
| JIT | graph-3 | 3 | 2 | layered | layout | none | 20051 | 56648 |
| JIT | graph-3 | 3 | 2 | layered | layout | reused | 18426 | 37056 |
| JIT | graph-3 | 3 | 2 | layered | build | reused | 503 | 1152 |
| JIT | graph-3 | 3 | 2 | layered | S0 | reused | 1275 | 2016 |
| JIT | graph-3 | 3 | 2 | layered | S1 | reused | 391 | 504 |
| JIT | graph-3 | 3 | 2 | layered | S2 | reused | 1936 | 4536 |
| JIT | graph-3 | 3 | 2 | layered | S3 | reused | 2910 | 11096 |
| JIT | graph-3 | 3 | 2 | layered | S5 | reused | 4567 | 16904 |
| JIT | graph-3 | 3 | 2 | layered | output | reused | 225 | 784 |
| JIT | graph-4 | 4 | 3 | dagre | layout | none | 35476 | 104304 |
| JIT | graph-4 | 4 | 3 | dagre | layout | reused | 23286 | 11680 |
| JIT | graph-4 | 4 | 3 | layered | layout | none | 17532 | 67112 |
| JIT | graph-4 | 4 | 3 | layered | layout | reused | 20086 | 44848 |
| JIT | graph-4 | 4 | 3 | layered | build | reused | 619 | 1512 |
| JIT | graph-4 | 4 | 3 | layered | S0 | reused | 1259 | 2176 |
| JIT | graph-4 | 4 | 3 | layered | S1 | reused | 208 | 592 |
| JIT | graph-4 | 4 | 3 | layered | S2 | reused | 3587 | 6200 |
| JIT | graph-4 | 4 | 3 | layered | S3 | reused | 3901 | 13008 |
| JIT | graph-4 | 4 | 3 | layered | S5 | reused | 4168 | 19880 |
| JIT | graph-4 | 4 | 3 | layered | output | reused | 185 | 784 |
| JIT | graph-5 | 5 | 5 | dagre | layout | none | 34624 | 147072 |
| JIT | graph-5 | 5 | 5 | dagre | layout | reused | 21648 | 17032 |
| JIT | graph-5 | 5 | 5 | layered | layout | none | 16713 | 83872 |
| JIT | graph-5 | 5 | 5 | layered | layout | reused | 13917 | 58464 |
| JIT | graph-5 | 5 | 5 | layered | build | reused | 481 | 1984 |
| JIT | graph-5 | 5 | 5 | layered | S0 | reused | 512 | 2552 |
| JIT | graph-5 | 5 | 5 | layered | S1 | reused | 161 | 616 |
| JIT | graph-5 | 5 | 5 | layered | S2 | reused | 2738 | 7848 |
| JIT | graph-5 | 5 | 5 | layered | S3 | reused | 5641 | 16152 |
| JIT | graph-5 | 5 | 5 | layered | S5 | reused | 10523 | 26832 |
| JIT | graph-5 | 5 | 5 | layered | output | reused | 187 | 896 |
| JIT | graph-10 | 10 | 11 | dagre | layout | none | 76020 | 411440 |
| JIT | graph-10 | 10 | 11 | dagre | layout | reused | 41806 | 42840 |
| JIT | graph-10 | 10 | 11 | layered | layout | none | 31611 | 157152 |
| JIT | graph-10 | 10 | 11 | layered | layout | reused | 27428 | 114744 |
| JIT | graph-10 | 10 | 11 | layered | build | reused | 749 | 3728 |
| JIT | graph-10 | 10 | 11 | layered | S0 | reused | 727 | 3784 |
| JIT | graph-10 | 10 | 11 | layered | S1 | reused | 272 | 1176 |
| JIT | graph-10 | 10 | 11 | layered | S2 | reused | 5163 | 15424 |
| JIT | graph-10 | 10 | 11 | layered | S3 | reused | 9083 | 25856 |
| JIT | graph-10 | 10 | 11 | layered | S5 | reused | 13528 | 57336 |
| JIT | graph-10 | 10 | 11 | layered | output | reused | 126 | 1216 |
| JIT | graph-100 | 100 | 130 | dagre | layout | none | 1321133 | 3651960 |
| JIT | graph-100 | 100 | 130 | dagre | layout | reused | 874458 | 420360 |
| JIT | graph-100 | 100 | 130 | layered | layout | none | 788560 | 1731096 |
| JIT | graph-100 | 100 | 130 | layered | layout | reused | 768662 | 1230784 |
| JIT | graph-100 | 100 | 130 | layered | build | reused | 12647 | 35216 |
| JIT | graph-100 | 100 | 130 | layered | S0 | reused | 28026 | 25328 |
| JIT | graph-100 | 100 | 130 | layered | S1 | reused | 2630 | 8240 |
| JIT | graph-100 | 100 | 130 | layered | S2 | reused | 137948 | 257096 |
| JIT | graph-100 | 100 | 130 | layered | S3 | reused | 85549 | 221144 |
| JIT | graph-100 | 100 | 130 | layered | S5 | reused | 129554 | 601072 |
| JIT | graph-100 | 100 | 130 | layered | output | reused | 2253 | 9568 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | none | 27937908 | 40861576 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 17043796 | 8385408 |
| JIT | graph-1000 | 1000 | 1305 | layered | layout | none | 14621177 | 23601824 |
| JIT | graph-1000 | 1000 | 1305 | layered | layout | reused | 15047995 | 18714088 |
| JIT | graph-1000 | 1000 | 1305 | layered | build | reused | 97392 | 341264 |
| JIT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 86191 | 238352 |
| JIT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 31254 | 80184 |
| JIT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 8302175 | 9622944 |
| JIT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 1173498 | 1856592 |
| JIT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 2799700 | 5791248 |
| JIT | graph-1000 | 1000 | 1305 | layered | output | reused | 24322 | 94888 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | none | 4622 | 37680 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | reused | 2238 | 3832 |
| JIT | nodes-2 | 2 | 0 | layered | layout | none | 807 | 3776 |
| JIT | nodes-2 | 2 | 0 | layered | layout | reused | 3496 | 3200 |
| JIT | nodes-2 | 2 | 0 | layered | build | reused | 151 | 672 |
| JIT | nodes-2 | 2 | 0 | layered | S0 | reused | 1175 | 1896 |
| JIT | nodes-2 | 2 | 0 | layered | edge-free | reused | 357 | 2088 |
| JIT | nodes-2 | 2 | 0 | layered | output | reused | 167 | 440 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | none | 18383 | 41976 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | reused | 22039 | 5000 |
| JIT | nodes-3 | 3 | 0 | layered | layout | none | 2778 | 4832 |
| JIT | nodes-3 | 3 | 0 | layered | layout | reused | 1315 | 3816 |
| JIT | nodes-3 | 3 | 0 | layered | build | reused | 1231 | 800 |
| JIT | nodes-3 | 3 | 0 | layered | S0 | reused | 1590 | 2168 |
| JIT | nodes-3 | 3 | 0 | layered | edge-free | reused | 500 | 2368 |
| JIT | nodes-3 | 3 | 0 | layered | output | reused | 431 | 648 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | none | 30253 | 47008 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | reused | 5878 | 6024 |
| JIT | nodes-4 | 4 | 0 | layered | layout | none | 2127 | 5864 |
| JIT | nodes-4 | 4 | 0 | layered | layout | reused | 2569 | 4848 |
| JIT | nodes-4 | 4 | 0 | layered | build | reused | 716 | 1016 |
| JIT | nodes-4 | 4 | 0 | layered | S0 | reused | 1944 | 2984 |
| JIT | nodes-4 | 4 | 0 | layered | edge-free | reused | 1521 | 3184 |
| JIT | nodes-4 | 4 | 0 | layered | output | reused | 86 | 648 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | none | 46349 | 53752 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | reused | 7549 | 6776 |
| JIT | nodes-5 | 5 | 0 | layered | layout | none | 7475 | 6416 |
| JIT | nodes-5 | 5 | 0 | layered | layout | reused | 6300 | 5312 |
| JIT | nodes-5 | 5 | 0 | layered | build | reused | 1356 | 1200 |
| JIT | nodes-5 | 5 | 0 | layered | S0 | reused | 835 | 3256 |
| JIT | nodes-5 | 5 | 0 | layered | edge-free | reused | 3609 | 3464 |
| JIT | nodes-5 | 5 | 0 | layered | output | reused | 160 | 648 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | none | 20251 | 81136 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | reused | 17162 | 11960 |
| JIT | nodes-10 | 10 | 0 | layered | layout | none | 2416 | 11120 |
| JIT | nodes-10 | 10 | 0 | layered | layout | reused | 3057 | 8816 |
| JIT | nodes-10 | 10 | 0 | layered | build | reused | 829 | 2080 |
| JIT | nodes-10 | 10 | 0 | layered | S0 | reused | 1345 | 5656 |
| JIT | nodes-10 | 10 | 0 | layered | edge-free | reused | 2369 | 5880 |
| JIT | nodes-10 | 10 | 0 | layered | output | reused | 200 | 856 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | none | 250267 | 857952 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | reused | 114640 | 101880 |
| JIT | nodes-100 | 100 | 0 | layered | layout | none | 21155 | 93656 |
| JIT | nodes-100 | 100 | 0 | layered | layout | reused | 39338 | 71880 |
| JIT | nodes-100 | 100 | 0 | layered | build | reused | 7892 | 16432 |
| JIT | nodes-100 | 100 | 0 | layered | S0 | reused | 9719 | 49016 |
| JIT | nodes-100 | 100 | 0 | layered | edge-free | reused | 11434 | 49600 |
| JIT | nodes-100 | 100 | 0 | layered | output | reused | 984 | 5848 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | none | 13403 | 87560 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | reused | 6715 | 9544 |
| JIT | flowchart-small | 3 | 2 | layered | layout | none | 7505 | 55264 |
| JIT | flowchart-small | 3 | 2 | layered | layout | reused | 6080 | 34792 |
| JIT | flowchart-small | 3 | 2 | layered | build | reused | 234 | 1152 |
| JIT | flowchart-small | 3 | 2 | layered | S0 | reused | 309 | 2016 |
| JIT | flowchart-small | 3 | 2 | layered | S1 | reused | 103 | 576 |
| JIT | flowchart-small | 3 | 2 | layered | S2 | reused | 1191 | 4784 |
| JIT | flowchart-small | 3 | 2 | layered | S3 | reused | 2136 | 11824 |
| JIT | flowchart-small | 3 | 2 | layered | S5 | reused | 1955 | 13720 |
| JIT | flowchart-small | 3 | 2 | layered | output | reused | 75 | 784 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | none | 43350 | 162992 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | reused | 25398 | 17824 |
| JIT | flowchart-medium | 4 | 2 | layered | layout | none | 18524 | 59560 |
| JIT | flowchart-medium | 4 | 2 | layered | layout | reused | 19581 | 40504 |
| JIT | flowchart-medium | 4 | 2 | layered | build | reused | 585 | 1408 |
| JIT | flowchart-medium | 4 | 2 | layered | S0 | reused | 300 | 1944 |
| JIT | flowchart-medium | 4 | 2 | layered | S1 | reused | 91 | 512 |
| JIT | flowchart-medium | 4 | 2 | layered | S2 | reused | 1212 | 4552 |
| JIT | flowchart-medium | 4 | 2 | layered | S3 | reused | 2155 | 11056 |
| JIT | flowchart-medium | 4 | 2 | layered | S5 | reused | 2740 | 17312 |
| JIT | flowchart-medium | 4 | 2 | layered | output | reused | 82 | 784 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | none | 140640 | 632376 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | reused | 88029 | 66168 |
| JIT | flowchart-large | 17 | 15 | layered | layout | none | 48536 | 229200 |
| JIT | flowchart-large | 17 | 15 | layered | layout | reused | 45287 | 174680 |
| JIT | flowchart-large | 17 | 15 | layered | build | reused | 1214 | 5560 |
| JIT | flowchart-large | 17 | 15 | layered | S0 | reused | 961 | 4352 |
| JIT | flowchart-large | 17 | 15 | layered | S1 | reused | 378 | 1568 |
| JIT | flowchart-large | 17 | 15 | layered | S2 | reused | 7263 | 20592 |
| JIT | flowchart-large | 17 | 15 | layered | S3 | reused | 11909 | 35840 |
| JIT | flowchart-large | 17 | 15 | layered | S5 | reused | 22117 | 79472 |
| JIT | flowchart-large | 17 | 15 | layered | output | reused | 219 | 2008 |
