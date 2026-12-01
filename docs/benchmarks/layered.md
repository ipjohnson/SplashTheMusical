# Layered engine benchmark results

The time and allocation of the layered engine of `src/SplashTheMusical.Layout/Layered` beside the dagre port's,
on the graphs of `LayoutCases` in `tests/SplashTheMusical.Benchmarks.Layouts`. `graph-N` is the seeded
flowchart-shaped graph of N nodes of `DagreGraphs.Flowchart`, the graphs of [dagre.md](dagre.md). `nodes-N` is
its nodes without its edges. `flowchart-small`, `flowchart-medium` and `flowchart-large` are the cases of the
benchmark set, laid out from the inputs mermaid.js gave dagre and ELK in their `.dagre.txt` and `.elk.txt`
recordings. The engine's `layout` is `LayeredEngine.Run`, and a case the engine refuses today has no `layout` row
for it. The other stages are those of `LayeredStages`, each run alone on the graph the stages before it left:
`build` is `LayeredGraph.Build`, `S0` to `S9` are the stages of
[the design](../layered-layout/design.md#stages), `edge-free` is `EdgeFreePlacement` and `output` is
`LayeredGraph.ToLayout`. `S4` is `Ports.Run` alone, which `S5` also runs, and `S9` runs on a nested graph only. `Scratch` is `none` for new buffers and `reused` for a `DagreScratch` the calls before
used, as a render with a pooled scratch runs it. `ns` is the mean time per call and `Bytes` the bytes allocated
per call. Written by `mise run bench-layered`.

The budget of [the design's cost section](../layered-layout/design.md#cost) is not judged from this file. `mise
run layered-budget` measures it in alternating rounds of one process.

| Property | Value |
|---|---|
| Date | 2026-12-01 |
| Machine | Apple M3 Pro, 11 logical cores |
| OS | macOS 27.0.1 (osx-arm64) |
| Runtime | .NET 10.0.14 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, and 10 measured iterations, of about 100 ms each |

## Whole layouts

The engine's time and bytes divided by the dagre port's, on the cases both lay out.

| Job | Case | Nodes | Edges | Scratch | dagre ns | layered ns | Time ratio | dagre Bytes | layered Bytes | Bytes ratio |
|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|
| JIT | nodes-2 | 2 | 0 | none | 13712 | 1142 | 0.08 | 38256 | 4232 | 0.11 |
| JIT | nodes-2 | 2 | 0 | reused | 5980 | 676 | 0.11 | 3832 | 1264 | 0.33 |
| JIT | nodes-3 | 3 | 0 | none | 11833 | 1651 | 0.14 | 42720 | 5112 | 0.12 |
| JIT | nodes-3 | 3 | 0 | reused | 5299 | 393 | 0.07 | 5000 | 1600 | 0.32 |
| JIT | nodes-4 | 4 | 0 | none | 11800 | 889 | 0.08 | 47920 | 5408 | 0.11 |
| JIT | nodes-4 | 4 | 0 | reused | 8159 | 542 | 0.07 | 6024 | 1808 | 0.30 |
| JIT | nodes-5 | 5 | 0 | none | 16699 | 1201 | 0.07 | 54833 | 5960 | 0.11 |
| JIT | nodes-5 | 5 | 0 | reused | 15500 | 613 | 0.04 | 6776 | 1992 | 0.29 |
| JIT | nodes-10 | 10 | 0 | none | 96107 | 4819 | 0.05 | 83056 | 9008 | 0.11 |
| JIT | nodes-10 | 10 | 0 | reused | 69162 | 2332 | 0.03 | 11960 | 3056 | 0.26 |
| JIT | nodes-100 | 100 | 0 | none | 340020 | 14846 | 0.04 | 874992 | 59920 | 0.07 |
| JIT | nodes-100 | 100 | 0 | reused | 164015 | 10437 | 0.06 | 101880 | 22040 | 0.22 |

## Results

| Job | Case | Nodes | Edges | Engine | Stage | Scratch | ns | Bytes |
|---|---|---:|---:|---|---|---|---:|---:|
| JIT | graph-2 | 2 | 1 | dagre | layout | none | 7843 | 61904 |
| JIT | graph-2 | 2 | 1 | dagre | layout | reused | 3880 | 6160 |
| JIT | graph-2 | 2 | 1 | layered | build | reused | 172 | 832 |
| JIT | graph-2 | 2 | 1 | layered | S0 | reused | 236 | 2320 |
| JIT | graph-2 | 2 | 1 | layered | S1 | reused | 35 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S2 | reused | 855 | 1688 |
| JIT | graph-2 | 2 | 1 | layered | S3 | reused | 368 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S4 | reused | 12 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S5 | reused | 483 | 296 |
| JIT | graph-2 | 2 | 1 | layered | S6 | reused | 42 | 96 |
| JIT | graph-2 | 2 | 1 | layered | S7 | reused | 9 | 32 |
| JIT | graph-2 | 2 | 1 | layered | S8 | reused | 42 | 96 |
| JIT | graph-2 | 2 | 1 | layered | output | reused | 72 | 616 |
| JIT | graph-3 | 3 | 2 | dagre | layout | none | 25480 | 79464 |
| JIT | graph-3 | 3 | 2 | dagre | layout | reused | 8158 | 8928 |
| JIT | graph-3 | 3 | 2 | layered | build | reused | 572 | 1064 |
| JIT | graph-3 | 3 | 2 | layered | S0 | reused | 303 | 2344 |
| JIT | graph-3 | 3 | 2 | layered | S1 | reused | 57 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S2 | reused | 1231 | 2280 |
| JIT | graph-3 | 3 | 2 | layered | S3 | reused | 643 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S4 | reused | 20 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S5 | reused | 666 | 296 |
| JIT | graph-3 | 3 | 2 | layered | S6 | reused | 93 | 256 |
| JIT | graph-3 | 3 | 2 | layered | S7 | reused | 43 | 32 |
| JIT | graph-3 | 3 | 2 | layered | S8 | reused | 80 | 192 |
| JIT | graph-3 | 3 | 2 | layered | output | reused | 190 | 824 |
| JIT | graph-4 | 4 | 3 | dagre | layout | none | 31753 | 106824 |
| JIT | graph-4 | 4 | 3 | dagre | layout | reused | 16187 | 11680 |
| JIT | graph-4 | 4 | 3 | layered | build | reused | 432 | 1384 |
| JIT | graph-4 | 4 | 3 | layered | S0 | reused | 286 | 2360 |
| JIT | graph-4 | 4 | 3 | layered | S1 | reused | 127 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S2 | reused | 2935 | 3264 |
| JIT | graph-4 | 4 | 3 | layered | S3 | reused | 1966 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S4 | reused | 64 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S5 | reused | 1110 | 296 |
| JIT | graph-4 | 4 | 3 | layered | S6 | reused | 157 | 352 |
| JIT | graph-4 | 4 | 3 | layered | S7 | reused | 10 | 32 |
| JIT | graph-4 | 4 | 3 | layered | S8 | reused | 143 | 288 |
| JIT | graph-4 | 4 | 3 | layered | output | reused | 117 | 824 |
| JIT | graph-5 | 5 | 5 | dagre | layout | none | 58585 | 150808 |
| JIT | graph-5 | 5 | 5 | dagre | layout | reused | 22369 | 17032 |
| JIT | graph-5 | 5 | 5 | layered | build | reused | 653 | 1784 |
| JIT | graph-5 | 5 | 5 | layered | S0 | reused | 544 | 2440 |
| JIT | graph-5 | 5 | 5 | layered | S1 | reused | 253 | 0 |
| JIT | graph-5 | 5 | 5 | layered | S2 | reused | 5017 | 4176 |
| JIT | graph-5 | 5 | 5 | layered | S3 | reused | 8574 | 32 |
| JIT | graph-5 | 5 | 5 | layered | S4 | reused | 53 | 0 |
| JIT | graph-5 | 5 | 5 | layered | S5 | reused | 2634 | 296 |
| JIT | graph-5 | 5 | 5 | layered | S6 | reused | 1312 | 576 |
| JIT | graph-5 | 5 | 5 | layered | S7 | reused | 87 | 32 |
| JIT | graph-5 | 5 | 5 | layered | S8 | reused | 492 | 480 |
| JIT | graph-5 | 5 | 5 | layered | output | reused | 250 | 936 |
| JIT | graph-10 | 10 | 11 | dagre | layout | none | 79429 | 422096 |
| JIT | graph-10 | 10 | 11 | dagre | layout | reused | 42525 | 42840 |
| JIT | graph-10 | 10 | 11 | layered | build | reused | 760 | 3296 |
| JIT | graph-10 | 10 | 11 | layered | S0 | reused | 356 | 2632 |
| JIT | graph-10 | 10 | 11 | layered | S1 | reused | 135 | 0 |
| JIT | graph-10 | 10 | 11 | layered | S2 | reused | 4620 | 8192 |
| JIT | graph-10 | 10 | 11 | layered | S3 | reused | 5328 | 256 |
| JIT | graph-10 | 10 | 11 | layered | S4 | reused | 80 | 0 |
| JIT | graph-10 | 10 | 11 | layered | S5 | reused | 5384 | 296 |
| JIT | graph-10 | 10 | 11 | layered | S6 | reused | 1057 | 1312 |
| JIT | graph-10 | 10 | 11 | layered | S7 | reused | 38 | 32 |
| JIT | graph-10 | 10 | 11 | layered | S8 | reused | 487 | 1056 |
| JIT | graph-10 | 10 | 11 | layered | output | reused | 200 | 1256 |
| JIT | graph-100 | 100 | 130 | dagre | layout | none | 2468999 | 3737720 |
| JIT | graph-100 | 100 | 130 | dagre | layout | reused | 779278 | 420360 |
| JIT | graph-100 | 100 | 130 | layered | build | reused | 8083 | 30256 |
| JIT | graph-100 | 100 | 130 | layered | S0 | reused | 1569 | 5488 |
| JIT | graph-100 | 100 | 130 | layered | S1 | reused | 1525 | 0 |
| JIT | graph-100 | 100 | 130 | layered | S2 | reused | 129796 | 136808 |
| JIT | graph-100 | 100 | 130 | layered | S3 | reused | 56125 | 2464 |
| JIT | graph-100 | 100 | 130 | layered | S4 | reused | 845 | 0 |
| JIT | graph-100 | 100 | 130 | layered | S5 | reused | 33034 | 296 |
| JIT | graph-100 | 100 | 130 | layered | S6 | reused | 7065 | 16064 |
| JIT | graph-100 | 100 | 130 | layered | S7 | reused | 141 | 32 |
| JIT | graph-100 | 100 | 130 | layered | S8 | reused | 2778 | 12480 |
| JIT | graph-100 | 100 | 130 | layered | output | reused | 1780 | 9608 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | none | 25368113 | 41746728 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 15184683 | 8385408 |
| JIT | graph-1000 | 1000 | 1305 | layered | build | reused | 87075 | 291504 |
| JIT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 13772 | 31632 |
| JIT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 14555 | 0 |
| JIT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 9672758 | 4724400 |
| JIT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 544673 | 19584 |
| JIT | graph-1000 | 1000 | 1305 | layered | S4 | reused | 10204 | 0 |
| JIT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 309483 | 296 |
| JIT | graph-1000 | 1000 | 1305 | layered | S6 | reused | 72885 | 162144 |
| JIT | graph-1000 | 1000 | 1305 | layered | S7 | reused | 1514 | 32 |
| JIT | graph-1000 | 1000 | 1305 | layered | S8 | reused | 30985 | 125280 |
| JIT | graph-1000 | 1000 | 1305 | layered | output | reused | 23922 | 94888 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | none | 13712 | 38256 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | reused | 5980 | 3832 |
| JIT | nodes-2 | 2 | 0 | layered | layout | none | 1142 | 4232 |
| JIT | nodes-2 | 2 | 0 | layered | layout | reused | 676 | 1264 |
| JIT | nodes-2 | 2 | 0 | layered | build | reused | 325 | 656 |
| JIT | nodes-2 | 2 | 0 | layered | S0 | reused | 715 | 2392 |
| JIT | nodes-2 | 2 | 0 | layered | edge-free | reused | 232 | 168 |
| JIT | nodes-2 | 2 | 0 | layered | output | reused | 136 | 440 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | none | 11833 | 42720 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | reused | 5299 | 5000 |
| JIT | nodes-3 | 3 | 0 | layered | layout | none | 1651 | 5112 |
| JIT | nodes-3 | 3 | 0 | layered | layout | reused | 393 | 1600 |
| JIT | nodes-3 | 3 | 0 | layered | build | reused | 193 | 776 |
| JIT | nodes-3 | 3 | 0 | layered | S0 | reused | 326 | 2496 |
| JIT | nodes-3 | 3 | 0 | layered | edge-free | reused | 144 | 176 |
| JIT | nodes-3 | 3 | 0 | layered | output | reused | 74 | 648 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | none | 11800 | 47920 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | reused | 8159 | 6024 |
| JIT | nodes-4 | 4 | 0 | layered | layout | none | 889 | 5408 |
| JIT | nodes-4 | 4 | 0 | layered | layout | reused | 542 | 1808 |
| JIT | nodes-4 | 4 | 0 | layered | build | reused | 235 | 984 |
| JIT | nodes-4 | 4 | 0 | layered | S0 | reused | 690 | 2584 |
| JIT | nodes-4 | 4 | 0 | layered | edge-free | reused | 143 | 176 |
| JIT | nodes-4 | 4 | 0 | layered | output | reused | 196 | 648 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | none | 16699 | 54833 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | reused | 15500 | 6776 |
| JIT | nodes-5 | 5 | 0 | layered | layout | none | 1201 | 5960 |
| JIT | nodes-5 | 5 | 0 | layered | layout | reused | 613 | 1992 |
| JIT | nodes-5 | 5 | 0 | layered | build | reused | 559 | 1160 |
| JIT | nodes-5 | 5 | 0 | layered | S0 | reused | 682 | 2864 |
| JIT | nodes-5 | 5 | 0 | layered | edge-free | reused | 271 | 184 |
| JIT | nodes-5 | 5 | 0 | layered | output | reused | 441 | 648 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | none | 96107 | 83056 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | reused | 69162 | 11960 |
| JIT | nodes-10 | 10 | 0 | layered | layout | none | 4819 | 9008 |
| JIT | nodes-10 | 10 | 0 | layered | layout | reused | 2332 | 3056 |
| JIT | nodes-10 | 10 | 0 | layered | build | reused | 2291 | 2000 |
| JIT | nodes-10 | 10 | 0 | layered | S0 | reused | 1688 | 3648 |
| JIT | nodes-10 | 10 | 0 | layered | edge-free | reused | 477 | 200 |
| JIT | nodes-10 | 10 | 0 | layered | output | reused | 496 | 856 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | none | 340020 | 874992 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | reused | 164015 | 101880 |
| JIT | nodes-100 | 100 | 0 | layered | layout | none | 14846 | 59920 |
| JIT | nodes-100 | 100 | 0 | layered | layout | reused | 10437 | 22040 |
| JIT | nodes-100 | 100 | 0 | layered | build | reused | 35731 | 15632 |
| JIT | nodes-100 | 100 | 0 | layered | S0 | reused | 7187 | 16104 |
| JIT | nodes-100 | 100 | 0 | layered | edge-free | reused | 3609 | 560 |
| JIT | nodes-100 | 100 | 0 | layered | output | reused | 2834 | 5848 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | none | 38852 | 89600 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | reused | 33721 | 9544 |
| JIT | flowchart-small | 3 | 2 | layered | build | reused | 337 | 1064 |
| JIT | flowchart-small | 3 | 2 | layered | S0 | reused | 259 | 2344 |
| JIT | flowchart-small | 3 | 2 | layered | S1 | reused | 55 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S2 | reused | 1592 | 2312 |
| JIT | flowchart-small | 3 | 2 | layered | S3 | reused | 597 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S4 | reused | 12 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S5 | reused | 583 | 296 |
| JIT | flowchart-small | 3 | 2 | layered | S6 | reused | 73 | 192 |
| JIT | flowchart-small | 3 | 2 | layered | S7 | reused | 9 | 32 |
| JIT | flowchart-small | 3 | 2 | layered | S8 | reused | 51 | 192 |
| JIT | flowchart-small | 3 | 2 | layered | output | reused | 94 | 824 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | none | 29163 | 167344 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | reused | 16567 | 17824 |
| JIT | flowchart-medium | 4 | 2 | layered | build | reused | 346 | 1312 |
| JIT | flowchart-medium | 4 | 2 | layered | S0 | reused | 327 | 2328 |
| JIT | flowchart-medium | 4 | 2 | layered | S1 | reused | 53 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S2 | reused | 1370 | 2312 |
| JIT | flowchart-medium | 4 | 2 | layered | S3 | reused | 693 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S4 | reused | 16 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S5 | reused | 658 | 296 |
| JIT | flowchart-medium | 4 | 2 | layered | S6 | reused | 95 | 256 |
| JIT | flowchart-medium | 4 | 2 | layered | S7 | reused | 25 | 32 |
| JIT | flowchart-medium | 4 | 2 | layered | S8 | reused | 62 | 192 |
| JIT | flowchart-medium | 4 | 2 | layered | S9 | reused | 11153 | 33296 |
| JIT | flowchart-medium | 4 | 2 | layered | output | reused | 327 | 824 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | none | 160675 | 647672 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | reused | 95973 | 66168 |
| JIT | flowchart-large | 17 | 15 | layered | build | reused | 1176 | 4944 |
| JIT | flowchart-large | 17 | 15 | layered | S0 | reused | 438 | 2720 |
| JIT | flowchart-large | 17 | 15 | layered | S1 | reused | 185 | 0 |
| JIT | flowchart-large | 17 | 15 | layered | S2 | reused | 6757 | 11080 |
| JIT | flowchart-large | 17 | 15 | layered | S3 | reused | 7561 | 256 |
| JIT | flowchart-large | 17 | 15 | layered | S4 | reused | 108 | 0 |
| JIT | flowchart-large | 17 | 15 | layered | S5 | reused | 4303 | 296 |
| JIT | flowchart-large | 17 | 15 | layered | S6 | reused | 781 | 1888 |
| JIT | flowchart-large | 17 | 15 | layered | S7 | reused | 22 | 32 |
| JIT | flowchart-large | 17 | 15 | layered | S8 | reused | 349 | 1440 |
| JIT | flowchart-large | 17 | 15 | layered | S9 | reused | 47009 | 91824 |
| JIT | flowchart-large | 17 | 15 | layered | output | reused | 332 | 2048 |
