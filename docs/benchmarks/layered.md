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
| Runtime | .NET 10.0.15 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Whole layouts

The engine's time and bytes divided by the dagre port's, on the cases both lay out.

| Job | Case | Nodes | Edges | Scratch | dagre ns | layered ns | Time ratio | dagre Bytes | layered Bytes | Bytes ratio |
|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|
| AOT | graph-2 | 2 | 1 | none | 13401 | 5421 | 0.40 | 62048 | 28376 | 0.46 |
| AOT | graph-2 | 2 | 1 | reused | 7232 | 3917 | 0.54 | 6304 | 4072 | 0.65 |
| AOT | graph-3 | 3 | 2 | none | 15024 | 7581 | 0.50 | 79704 | 33312 | 0.42 |
| AOT | graph-3 | 3 | 2 | reused | 12528 | 4765 | 0.38 | 9168 | 5448 | 0.59 |
| AOT | graph-4 | 4 | 3 | none | 59531 | 13844 | 0.23 | 107160 | 38896 | 0.36 |
| AOT | graph-4 | 4 | 3 | reused | 25371 | 7372 | 0.29 | 12016 | 7104 | 0.59 |
| AOT | graph-5 | 5 | 5 | none | 44006 | 15532 | 0.35 | 151384 | 46888 | 0.31 |
| AOT | graph-5 | 5 | 5 | reused | 31176 | 11634 | 0.37 | 17608 | 9240 | 0.52 |
| AOT | graph-10 | 10 | 11 | none | 378111 | 33890 | 0.09 | 423777 | 85624 | 0.20 |
| AOT | graph-10 | 10 | 11 | reused | 213798 | 27959 | 0.13 | 44521 | 17976 | 0.40 |
| AOT | graph-100 | 100 | 130 | none | 2268679 | 626760 | 0.28 | 3752134 | 945644 | 0.25 |
| AOT | graph-100 | 100 | 130 | reused | 2690781 | 485062 | 0.18 | 434770 | 229587 | 0.53 |
| AOT | graph-1000 | 1000 | 1305 | none | 101811234 | 36089486 | 0.35 | 41897880 | 12372656 | 0.30 |
| AOT | graph-1000 | 1000 | 1305 | reused | 57575735 | 18734581 | 0.33 | 8536728 | 5607672 | 0.66 |
| AOT | nodes-2 | 2 | 0 | none | 9652 | 1270 | 0.13 | 38352 | 4424 | 0.12 |
| AOT | nodes-2 | 2 | 0 | reused | 5258 | 769 | 0.15 | 3928 | 1432 | 0.36 |
| AOT | nodes-3 | 3 | 0 | none | 9417 | 1537 | 0.16 | 42864 | 5344 | 0.12 |
| AOT | nodes-3 | 3 | 0 | reused | 24816 | 2753 | 0.11 | 5144 | 1808 | 0.35 |
| AOT | nodes-4 | 4 | 0 | none | 14006 | 1597 | 0.11 | 48112 | 5688 | 0.12 |
| AOT | nodes-4 | 4 | 0 | reused | 7584 | 1242 | 0.16 | 6216 | 2064 | 0.33 |
| AOT | nodes-5 | 5 | 0 | none | 17509 | 2112 | 0.12 | 55072 | 6400 | 0.12 |
| AOT | nodes-5 | 5 | 0 | reused | 11272 | 1270 | 0.11 | 7016 | 2344 | 0.33 |
| AOT | nodes-10 | 10 | 0 | none | 25704 | 8830 | 0.34 | 83536 | 9760 | 0.12 |
| AOT | nodes-10 | 10 | 0 | reused | 15211 | 2757 | 0.18 | 12440 | 3720 | 0.30 |
| AOT | nodes-100 | 100 | 0 | none | 314441 | 24634 | 0.08 | 879794 | 65600 | 0.07 |
| AOT | nodes-100 | 100 | 0 | reused | 219019 | 17409 | 0.08 | 106681 | 27632 | 0.26 |
| AOT | flowchart-small | 3 | 2 | none | 141807 | 16599 | 0.12 | 89841 | 33848 | 0.38 |
| AOT | flowchart-small | 3 | 2 | reused | 53596 | 8792 | 0.16 | 9784 | 5496 | 0.56 |
| AOT | flowchart-medium | 4 | 2 | none | 156442 | 55913 | 0.36 | 168065 | 40872 | 0.24 |
| AOT | flowchart-medium | 4 | 2 | reused | 175911 | 64578 | 0.37 | 18546 | 11872 | 0.64 |
| AOT | flowchart-large | 17 | 15 | none | 2186047 | 333779 | 0.15 | 650120 | 133603 | 0.21 |
| AOT | flowchart-large | 17 | 15 | reused | 791121 | 216268 | 0.27 | 68617 | 43192 | 0.63 |
| JIT | graph-2 | 2 | 1 | none | 10957 | 4449 | 0.41 | 61904 | 28248 | 0.46 |
| JIT | graph-2 | 2 | 1 | reused | 4414 | 3491 | 0.79 | 6160 | 3944 | 0.64 |
| JIT | graph-3 | 3 | 2 | none | 19262 | 5899 | 0.31 | 79464 | 33136 | 0.42 |
| JIT | graph-3 | 3 | 2 | reused | 7119 | 4103 | 0.58 | 8928 | 5272 | 0.59 |
| JIT | graph-4 | 4 | 3 | none | 32584 | 9427 | 0.29 | 106824 | 38672 | 0.36 |
| JIT | graph-4 | 4 | 3 | reused | 18508 | 7037 | 0.38 | 11680 | 6880 | 0.59 |
| JIT | graph-5 | 5 | 5 | none | 44210 | 14288 | 0.32 | 150808 | 46504 | 0.31 |
| JIT | graph-5 | 5 | 5 | reused | 22525 | 8347 | 0.37 | 17032 | 8920 | 0.52 |
| JIT | graph-10 | 10 | 11 | none | 127875 | 70119 | 0.55 | 422096 | 84600 | 0.20 |
| JIT | graph-10 | 10 | 11 | reused | 120722 | 20132 | 0.17 | 42840 | 17080 | 0.40 |
| JIT | graph-100 | 100 | 130 | none | 3411831 | 603855 | 0.18 | 3737720 | 936984 | 0.25 |
| JIT | graph-100 | 100 | 130 | reused | 1279745 | 384355 | 0.30 | 420360 | 221056 | 0.53 |
| JIT | graph-1000 | 1000 | 1305 | none | 69324354 | 17164933 | 0.25 | 41746728 | 12295048 | 0.29 |
| JIT | graph-1000 | 1000 | 1305 | reused | 28111838 | 14052099 | 0.50 | 8385408 | 5530128 | 0.66 |
| JIT | nodes-2 | 2 | 0 | none | 7627 | 970 | 0.13 | 38256 | 4304 | 0.11 |
| JIT | nodes-2 | 2 | 0 | reused | 4096 | 1854 | 0.45 | 3832 | 1312 | 0.34 |
| JIT | nodes-3 | 3 | 0 | none | 15942 | 1033 | 0.06 | 42720 | 5192 | 0.12 |
| JIT | nodes-3 | 3 | 0 | reused | 5546 | 880 | 0.16 | 5000 | 1656 | 0.33 |
| JIT | nodes-4 | 4 | 0 | none | 9443 | 1346 | 0.14 | 47920 | 5496 | 0.11 |
| JIT | nodes-4 | 4 | 0 | reused | 5882 | 788 | 0.13 | 6024 | 1872 | 0.31 |
| JIT | nodes-5 | 5 | 0 | none | 14597 | 1565 | 0.11 | 54832 | 6056 | 0.11 |
| JIT | nodes-5 | 5 | 0 | reused | 10422 | 803 | 0.08 | 6776 | 2064 | 0.30 |
| JIT | nodes-10 | 10 | 0 | none | 17904 | 2053 | 0.11 | 83056 | 9144 | 0.11 |
| JIT | nodes-10 | 10 | 0 | reused | 11271 | 1119 | 0.10 | 11960 | 3168 | 0.26 |
| JIT | nodes-100 | 100 | 0 | none | 314077 | 18751 | 0.06 | 874992 | 60776 | 0.07 |
| JIT | nodes-100 | 100 | 0 | reused | 166124 | 12376 | 0.07 | 101880 | 22872 | 0.22 |
| JIT | flowchart-small | 3 | 2 | none | 63419 | 14258 | 0.22 | 89600 | 33664 | 0.38 |
| JIT | flowchart-small | 3 | 2 | reused | 16524 | 5754 | 0.35 | 9544 | 5312 | 0.56 |
| JIT | flowchart-medium | 4 | 2 | none | 94823 | 64752 | 0.68 | 167344 | 40568 | 0.24 |
| JIT | flowchart-medium | 4 | 2 | reused | 143349 | 36367 | 0.25 | 17824 | 11632 | 0.65 |
| JIT | flowchart-large | 17 | 15 | none | 529422 | 113047 | 0.21 | 647672 | 131856 | 0.20 |
| JIT | flowchart-large | 17 | 15 | reused | 331104 | 157884 | 0.48 | 66168 | 41704 | 0.63 |

## Results

| Job | Case | Nodes | Edges | Engine | Stage | Scratch | ns | Bytes |
|---|---|---:|---:|---|---|---|---:|---:|
| AOT | graph-2 | 2 | 1 | dagre | layout | none | 13401 | 62048 |
| AOT | graph-2 | 2 | 1 | dagre | layout | reused | 7232 | 6304 |
| AOT | graph-2 | 2 | 1 | layered | layout | none | 5421 | 28376 |
| AOT | graph-2 | 2 | 1 | layered | layout | reused | 3917 | 4072 |
| AOT | graph-2 | 2 | 1 | layered | build | reused | 256 | 888 |
| AOT | graph-2 | 2 | 1 | layered | S0 | reused | 255 | 2344 |
| AOT | graph-2 | 2 | 1 | layered | S1 | reused | 71 | 0 |
| AOT | graph-2 | 2 | 1 | layered | S2 | reused | 1125 | 1688 |
| AOT | graph-2 | 2 | 1 | layered | S3 | reused | 544 | 0 |
| AOT | graph-2 | 2 | 1 | layered | S4 | reused | 20 | 0 |
| AOT | graph-2 | 2 | 1 | layered | S5 | reused | 747 | 424 |
| AOT | graph-2 | 2 | 1 | layered | S6 | reused | 58 | 96 |
| AOT | graph-2 | 2 | 1 | layered | S7 | reused | 11 | 32 |
| AOT | graph-2 | 2 | 1 | layered | S8 | reused | 56 | 96 |
| AOT | graph-2 | 2 | 1 | layered | output | reused | 186 | 616 |
| AOT | graph-3 | 3 | 2 | dagre | layout | none | 15024 | 79704 |
| AOT | graph-3 | 3 | 2 | dagre | layout | reused | 12528 | 9168 |
| AOT | graph-3 | 3 | 2 | layered | layout | none | 7581 | 33312 |
| AOT | graph-3 | 3 | 2 | layered | layout | reused | 4765 | 5448 |
| AOT | graph-3 | 3 | 2 | layered | build | reused | 1322 | 1160 |
| AOT | graph-3 | 3 | 2 | layered | S0 | reused | 377 | 2368 |
| AOT | graph-3 | 3 | 2 | layered | S1 | reused | 162 | 0 |
| AOT | graph-3 | 3 | 2 | layered | S2 | reused | 2494 | 2280 |
| AOT | graph-3 | 3 | 2 | layered | S3 | reused | 1008 | 0 |
| AOT | graph-3 | 3 | 2 | layered | S4 | reused | 40 | 0 |
| AOT | graph-3 | 3 | 2 | layered | S5 | reused | 1094 | 472 |
| AOT | graph-3 | 3 | 2 | layered | S6 | reused | 620 | 256 |
| AOT | graph-3 | 3 | 2 | layered | S7 | reused | 36 | 32 |
| AOT | graph-3 | 3 | 2 | layered | S8 | reused | 95 | 192 |
| AOT | graph-3 | 3 | 2 | layered | output | reused | 162 | 824 |
| AOT | graph-4 | 4 | 3 | dagre | layout | none | 59531 | 107160 |
| AOT | graph-4 | 4 | 3 | dagre | layout | reused | 25371 | 12016 |
| AOT | graph-4 | 4 | 3 | layered | layout | none | 13844 | 38896 |
| AOT | graph-4 | 4 | 3 | layered | layout | reused | 7372 | 7104 |
| AOT | graph-4 | 4 | 3 | layered | build | reused | 520 | 1520 |
| AOT | graph-4 | 4 | 3 | layered | S0 | reused | 652 | 2384 |
| AOT | graph-4 | 4 | 3 | layered | S1 | reused | 138 | 0 |
| AOT | graph-4 | 4 | 3 | layered | S2 | reused | 2755 | 3264 |
| AOT | graph-4 | 4 | 3 | layered | S3 | reused | 3141 | 0 |
| AOT | graph-4 | 4 | 3 | layered | S4 | reused | 47 | 0 |
| AOT | graph-4 | 4 | 3 | layered | S5 | reused | 1433 | 520 |
| AOT | graph-4 | 4 | 3 | layered | S6 | reused | 689 | 352 |
| AOT | graph-4 | 4 | 3 | layered | S7 | reused | 38 | 32 |
| AOT | graph-4 | 4 | 3 | layered | S8 | reused | 150 | 288 |
| AOT | graph-4 | 4 | 3 | layered | output | reused | 266 | 824 |
| AOT | graph-5 | 5 | 5 | dagre | layout | none | 44006 | 151384 |
| AOT | graph-5 | 5 | 5 | dagre | layout | reused | 31176 | 17608 |
| AOT | graph-5 | 5 | 5 | layered | layout | none | 15532 | 46888 |
| AOT | graph-5 | 5 | 5 | layered | layout | reused | 11634 | 9240 |
| AOT | graph-5 | 5 | 5 | layered | build | reused | 797 | 1992 |
| AOT | graph-5 | 5 | 5 | layered | S0 | reused | 431 | 2464 |
| AOT | graph-5 | 5 | 5 | layered | S1 | reused | 180 | 0 |
| AOT | graph-5 | 5 | 5 | layered | S2 | reused | 4831 | 4176 |
| AOT | graph-5 | 5 | 5 | layered | S3 | reused | 2595 | 32 |
| AOT | graph-5 | 5 | 5 | layered | S4 | reused | 112 | 0 |
| AOT | graph-5 | 5 | 5 | layered | S5 | reused | 2244 | 616 |
| AOT | graph-5 | 5 | 5 | layered | S6 | reused | 401 | 576 |
| AOT | graph-5 | 5 | 5 | layered | S7 | reused | 42 | 32 |
| AOT | graph-5 | 5 | 5 | layered | S8 | reused | 254 | 480 |
| AOT | graph-5 | 5 | 5 | layered | output | reused | 300 | 936 |
| AOT | graph-10 | 10 | 11 | dagre | layout | none | 378111 | 423777 |
| AOT | graph-10 | 10 | 11 | dagre | layout | reused | 213798 | 44521 |
| AOT | graph-10 | 10 | 11 | layered | layout | none | 33890 | 85624 |
| AOT | graph-10 | 10 | 11 | layered | layout | reused | 27959 | 17976 |
| AOT | graph-10 | 10 | 11 | layered | build | reused | 5920 | 3736 |
| AOT | graph-10 | 10 | 11 | layered | S0 | reused | 737 | 2656 |
| AOT | graph-10 | 10 | 11 | layered | S1 | reused | 750 | 0 |
| AOT | graph-10 | 10 | 11 | layered | S2 | reused | 19608 | 8192 |
| AOT | graph-10 | 10 | 11 | layered | S3 | reused | 50729 | 256 |
| AOT | graph-10 | 10 | 11 | layered | S4 | reused | 292 | 0 |
| AOT | graph-10 | 10 | 11 | layered | S5 | reused | 8067 | 1192 |
| AOT | graph-10 | 10 | 11 | layered | S6 | reused | 1185 | 1312 |
| AOT | graph-10 | 10 | 11 | layered | S7 | reused | 70 | 32 |
| AOT | graph-10 | 10 | 11 | layered | S8 | reused | 640 | 1056 |
| AOT | graph-10 | 10 | 11 | layered | output | reused | 1446 | 1256 |
| AOT | graph-100 | 100 | 130 | dagre | layout | none | 2268679 | 3752134 |
| AOT | graph-100 | 100 | 130 | dagre | layout | reused | 2690781 | 434770 |
| AOT | graph-100 | 100 | 130 | layered | layout | none | 626760 | 945644 |
| AOT | graph-100 | 100 | 130 | layered | layout | reused | 485062 | 229587 |
| AOT | graph-100 | 100 | 130 | layered | build | reused | 16029 | 35224 |
| AOT | graph-100 | 100 | 130 | layered | S0 | reused | 3866 | 5512 |
| AOT | graph-100 | 100 | 130 | layered | S1 | reused | 2548 | 0 |
| AOT | graph-100 | 100 | 130 | layered | S2 | reused | 189340 | 136809 |
| AOT | graph-100 | 100 | 130 | layered | S3 | reused | 68145 | 2464 |
| AOT | graph-100 | 100 | 130 | layered | S4 | reused | 1795 | 0 |
| AOT | graph-100 | 100 | 130 | layered | S5 | reused | 49725 | 8824 |
| AOT | graph-100 | 100 | 130 | layered | S6 | reused | 18791 | 16064 |
| AOT | graph-100 | 100 | 130 | layered | S7 | reused | 1958 | 32 |
| AOT | graph-100 | 100 | 130 | layered | S8 | reused | 5590 | 12480 |
| AOT | graph-100 | 100 | 130 | layered | output | reused | 5957 | 9608 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | none | 101811234 | 41897880 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 57575735 | 8536728 |
| AOT | graph-1000 | 1000 | 1305 | layered | layout | none | 36089486 | 12372656 |
| AOT | graph-1000 | 1000 | 1305 | layered | layout | reused | 18734581 | 5607672 |
| AOT | graph-1000 | 1000 | 1305 | layered | build | reused | 392923 | 341273 |
| AOT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 47810 | 31656 |
| AOT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 27408 | 0 |
| AOT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 11032501 | 4724484 |
| AOT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 1034646 | 19594 |
| AOT | graph-1000 | 1000 | 1305 | layered | S4 | reused | 21271 | 0 |
| AOT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 840829 | 77708 |
| AOT | graph-1000 | 1000 | 1305 | layered | S6 | reused | 105210 | 162145 |
| AOT | graph-1000 | 1000 | 1305 | layered | S7 | reused | 4690 | 32 |
| AOT | graph-1000 | 1000 | 1305 | layered | S8 | reused | 56728 | 125280 |
| AOT | graph-1000 | 1000 | 1305 | layered | output | reused | 44095 | 94888 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | none | 9652 | 38352 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | reused | 5258 | 3928 |
| AOT | nodes-2 | 2 | 0 | layered | layout | none | 1270 | 4424 |
| AOT | nodes-2 | 2 | 0 | layered | layout | reused | 769 | 1432 |
| AOT | nodes-2 | 2 | 0 | layered | build | reused | 671 | 680 |
| AOT | nodes-2 | 2 | 0 | layered | S0 | reused | 386 | 2416 |
| AOT | nodes-2 | 2 | 0 | layered | edge-free | reused | 2150 | 280 |
| AOT | nodes-2 | 2 | 0 | layered | output | reused | 371 | 440 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | none | 9417 | 42864 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | reused | 24816 | 5144 |
| AOT | nodes-3 | 3 | 0 | layered | layout | none | 1537 | 5344 |
| AOT | nodes-3 | 3 | 0 | layered | layout | reused | 2753 | 1808 |
| AOT | nodes-3 | 3 | 0 | layered | build | reused | 783 | 808 |
| AOT | nodes-3 | 3 | 0 | layered | S0 | reused | 414 | 2520 |
| AOT | nodes-3 | 3 | 0 | layered | edge-free | reused | 394 | 320 |
| AOT | nodes-3 | 3 | 0 | layered | output | reused | 155 | 648 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | none | 14006 | 48112 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | reused | 7584 | 6216 |
| AOT | nodes-4 | 4 | 0 | layered | layout | none | 1597 | 5688 |
| AOT | nodes-4 | 4 | 0 | layered | layout | reused | 1242 | 2064 |
| AOT | nodes-4 | 4 | 0 | layered | build | reused | 422 | 1024 |
| AOT | nodes-4 | 4 | 0 | layered | S0 | reused | 514 | 2608 |
| AOT | nodes-4 | 4 | 0 | layered | edge-free | reused | 460 | 360 |
| AOT | nodes-4 | 4 | 0 | layered | output | reused | 182 | 648 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | none | 17509 | 55072 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | reused | 11272 | 7016 |
| AOT | nodes-5 | 5 | 0 | layered | layout | none | 2112 | 6400 |
| AOT | nodes-5 | 5 | 0 | layered | layout | reused | 1270 | 2344 |
| AOT | nodes-5 | 5 | 0 | layered | build | reused | 483 | 1208 |
| AOT | nodes-5 | 5 | 0 | layered | S0 | reused | 721 | 2888 |
| AOT | nodes-5 | 5 | 0 | layered | edge-free | reused | 568 | 456 |
| AOT | nodes-5 | 5 | 0 | layered | output | reused | 302 | 648 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | none | 25704 | 83536 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | reused | 15211 | 12440 |
| AOT | nodes-10 | 10 | 0 | layered | layout | none | 8830 | 9760 |
| AOT | nodes-10 | 10 | 0 | layered | layout | reused | 2757 | 3720 |
| AOT | nodes-10 | 10 | 0 | layered | build | reused | 962 | 2088 |
| AOT | nodes-10 | 10 | 0 | layered | S0 | reused | 1121 | 3672 |
| AOT | nodes-10 | 10 | 0 | layered | edge-free | reused | 827 | 744 |
| AOT | nodes-10 | 10 | 0 | layered | output | reused | 475 | 856 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | none | 314441 | 879794 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | reused | 219019 | 106681 |
| AOT | nodes-100 | 100 | 0 | layered | layout | none | 24634 | 65600 |
| AOT | nodes-100 | 100 | 0 | layered | layout | reused | 17409 | 27632 |
| AOT | nodes-100 | 100 | 0 | layered | build | reused | 7062 | 16440 |
| AOT | nodes-100 | 100 | 0 | layered | S0 | reused | 5718 | 16128 |
| AOT | nodes-100 | 100 | 0 | layered | edge-free | reused | 8428 | 5312 |
| AOT | nodes-100 | 100 | 0 | layered | output | reused | 3124 | 5848 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | none | 141807 | 89841 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | reused | 53596 | 9784 |
| AOT | flowchart-small | 3 | 2 | layered | layout | none | 16599 | 33848 |
| AOT | flowchart-small | 3 | 2 | layered | layout | reused | 8792 | 5496 |
| AOT | flowchart-small | 3 | 2 | layered | build | reused | 1270 | 1160 |
| AOT | flowchart-small | 3 | 2 | layered | S0 | reused | 881 | 2368 |
| AOT | flowchart-small | 3 | 2 | layered | S1 | reused | 173 | 0 |
| AOT | flowchart-small | 3 | 2 | layered | S2 | reused | 4330 | 2312 |
| AOT | flowchart-small | 3 | 2 | layered | S3 | reused | 4989 | 0 |
| AOT | flowchart-small | 3 | 2 | layered | S4 | reused | 69 | 0 |
| AOT | flowchart-small | 3 | 2 | layered | S5 | reused | 915 | 472 |
| AOT | flowchart-small | 3 | 2 | layered | S6 | reused | 108 | 192 |
| AOT | flowchart-small | 3 | 2 | layered | S7 | reused | 14 | 32 |
| AOT | flowchart-small | 3 | 2 | layered | S8 | reused | 80 | 192 |
| AOT | flowchart-small | 3 | 2 | layered | output | reused | 273 | 824 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | none | 156442 | 168065 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | reused | 175911 | 18546 |
| AOT | flowchart-medium | 4 | 2 | layered | layout | none | 55913 | 40872 |
| AOT | flowchart-medium | 4 | 2 | layered | layout | reused | 64578 | 11872 |
| AOT | flowchart-medium | 4 | 2 | layered | build | reused | 1832 | 1416 |
| AOT | flowchart-medium | 4 | 2 | layered | S0 | reused | 2019 | 2352 |
| AOT | flowchart-medium | 4 | 2 | layered | S1 | reused | 858 | 0 |
| AOT | flowchart-medium | 4 | 2 | layered | S2 | reused | 17211 | 2312 |
| AOT | flowchart-medium | 4 | 2 | layered | S3 | reused | 10176 | 0 |
| AOT | flowchart-medium | 4 | 2 | layered | S4 | reused | 214 | 0 |
| AOT | flowchart-medium | 4 | 2 | layered | S5 | reused | 10462 | 472 |
| AOT | flowchart-medium | 4 | 2 | layered | S6 | reused | 994 | 256 |
| AOT | flowchart-medium | 4 | 2 | layered | S7 | reused | 105 | 32 |
| AOT | flowchart-medium | 4 | 2 | layered | S8 | reused | 417 | 192 |
| AOT | flowchart-medium | 4 | 2 | layered | S9 | reused | 98831 | 34377 |
| AOT | flowchart-medium | 4 | 2 | layered | output | reused | 1593 | 824 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | none | 2186047 | 650120 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | reused | 791121 | 68617 |
| AOT | flowchart-large | 17 | 15 | layered | layout | none | 333779 | 133603 |
| AOT | flowchart-large | 17 | 15 | layered | layout | reused | 216268 | 43192 |
| AOT | flowchart-large | 17 | 15 | layered | build | reused | 9358 | 5568 |
| AOT | flowchart-large | 17 | 15 | layered | S0 | reused | 944 | 2744 |
| AOT | flowchart-large | 17 | 15 | layered | S1 | reused | 1473 | 0 |
| AOT | flowchart-large | 17 | 15 | layered | S2 | reused | 26385 | 11080 |
| AOT | flowchart-large | 17 | 15 | layered | S3 | reused | 43121 | 256 |
| AOT | flowchart-large | 17 | 15 | layered | S4 | reused | 974 | 0 |
| AOT | flowchart-large | 17 | 15 | layered | S5 | reused | 11964 | 1432 |
| AOT | flowchart-large | 17 | 15 | layered | S6 | reused | 2618 | 1888 |
| AOT | flowchart-large | 17 | 15 | layered | S7 | reused | 283 | 32 |
| AOT | flowchart-large | 17 | 15 | layered | S8 | reused | 2408 | 1440 |
| AOT | flowchart-large | 17 | 15 | layered | S9 | reused | 233458 | 93836 |
| AOT | flowchart-large | 17 | 15 | layered | output | reused | 5741 | 2048 |
| JIT | graph-2 | 2 | 1 | dagre | layout | none | 10957 | 61904 |
| JIT | graph-2 | 2 | 1 | dagre | layout | reused | 4414 | 6160 |
| JIT | graph-2 | 2 | 1 | layered | layout | none | 4449 | 28248 |
| JIT | graph-2 | 2 | 1 | layered | layout | reused | 3491 | 3944 |
| JIT | graph-2 | 2 | 1 | layered | build | reused | 196 | 888 |
| JIT | graph-2 | 2 | 1 | layered | S0 | reused | 281 | 2344 |
| JIT | graph-2 | 2 | 1 | layered | S1 | reused | 48 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S2 | reused | 869 | 1688 |
| JIT | graph-2 | 2 | 1 | layered | S3 | reused | 371 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S4 | reused | 10 | 0 |
| JIT | graph-2 | 2 | 1 | layered | S5 | reused | 503 | 328 |
| JIT | graph-2 | 2 | 1 | layered | S6 | reused | 44 | 96 |
| JIT | graph-2 | 2 | 1 | layered | S7 | reused | 8 | 32 |
| JIT | graph-2 | 2 | 1 | layered | S8 | reused | 31 | 96 |
| JIT | graph-2 | 2 | 1 | layered | output | reused | 84 | 616 |
| JIT | graph-3 | 3 | 2 | dagre | layout | none | 19262 | 79464 |
| JIT | graph-3 | 3 | 2 | dagre | layout | reused | 7119 | 8928 |
| JIT | graph-3 | 3 | 2 | layered | layout | none | 5899 | 33136 |
| JIT | graph-3 | 3 | 2 | layered | layout | reused | 4103 | 5272 |
| JIT | graph-3 | 3 | 2 | layered | build | reused | 267 | 1160 |
| JIT | graph-3 | 3 | 2 | layered | S0 | reused | 418 | 2368 |
| JIT | graph-3 | 3 | 2 | layered | S1 | reused | 71 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S2 | reused | 2664 | 2280 |
| JIT | graph-3 | 3 | 2 | layered | S3 | reused | 777 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S4 | reused | 32 | 0 |
| JIT | graph-3 | 3 | 2 | layered | S5 | reused | 1206 | 328 |
| JIT | graph-3 | 3 | 2 | layered | S6 | reused | 275 | 256 |
| JIT | graph-3 | 3 | 2 | layered | S7 | reused | 10 | 32 |
| JIT | graph-3 | 3 | 2 | layered | S8 | reused | 114 | 192 |
| JIT | graph-3 | 3 | 2 | layered | output | reused | 113 | 824 |
| JIT | graph-4 | 4 | 3 | dagre | layout | none | 32584 | 106824 |
| JIT | graph-4 | 4 | 3 | dagre | layout | reused | 18508 | 11680 |
| JIT | graph-4 | 4 | 3 | layered | layout | none | 9427 | 38672 |
| JIT | graph-4 | 4 | 3 | layered | layout | reused | 7037 | 6880 |
| JIT | graph-4 | 4 | 3 | layered | build | reused | 551 | 1520 |
| JIT | graph-4 | 4 | 3 | layered | S0 | reused | 344 | 2384 |
| JIT | graph-4 | 4 | 3 | layered | S1 | reused | 79 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S2 | reused | 2103 | 3264 |
| JIT | graph-4 | 4 | 3 | layered | S3 | reused | 1304 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S4 | reused | 37 | 0 |
| JIT | graph-4 | 4 | 3 | layered | S5 | reused | 2065 | 328 |
| JIT | graph-4 | 4 | 3 | layered | S6 | reused | 206 | 352 |
| JIT | graph-4 | 4 | 3 | layered | S7 | reused | 29 | 32 |
| JIT | graph-4 | 4 | 3 | layered | S8 | reused | 104 | 288 |
| JIT | graph-4 | 4 | 3 | layered | output | reused | 214 | 824 |
| JIT | graph-5 | 5 | 5 | dagre | layout | none | 44210 | 150808 |
| JIT | graph-5 | 5 | 5 | dagre | layout | reused | 22525 | 17032 |
| JIT | graph-5 | 5 | 5 | layered | layout | none | 14288 | 46504 |
| JIT | graph-5 | 5 | 5 | layered | layout | reused | 8347 | 8920 |
| JIT | graph-5 | 5 | 5 | layered | build | reused | 512 | 1992 |
| JIT | graph-5 | 5 | 5 | layered | S0 | reused | 414 | 2464 |
| JIT | graph-5 | 5 | 5 | layered | S1 | reused | 93 | 0 |
| JIT | graph-5 | 5 | 5 | layered | S2 | reused | 3483 | 4176 |
| JIT | graph-5 | 5 | 5 | layered | S3 | reused | 2078 | 32 |
| JIT | graph-5 | 5 | 5 | layered | S4 | reused | 62 | 0 |
| JIT | graph-5 | 5 | 5 | layered | S5 | reused | 2148 | 328 |
| JIT | graph-5 | 5 | 5 | layered | S6 | reused | 291 | 576 |
| JIT | graph-5 | 5 | 5 | layered | S7 | reused | 17 | 32 |
| JIT | graph-5 | 5 | 5 | layered | S8 | reused | 174 | 480 |
| JIT | graph-5 | 5 | 5 | layered | output | reused | 338 | 936 |
| JIT | graph-10 | 10 | 11 | dagre | layout | none | 127875 | 422096 |
| JIT | graph-10 | 10 | 11 | dagre | layout | reused | 120722 | 42840 |
| JIT | graph-10 | 10 | 11 | layered | layout | none | 70119 | 84600 |
| JIT | graph-10 | 10 | 11 | layered | layout | reused | 20132 | 17080 |
| JIT | graph-10 | 10 | 11 | layered | build | reused | 1546 | 3736 |
| JIT | graph-10 | 10 | 11 | layered | S0 | reused | 2042 | 2656 |
| JIT | graph-10 | 10 | 11 | layered | S1 | reused | 512 | 0 |
| JIT | graph-10 | 10 | 11 | layered | S2 | reused | 54042 | 8192 |
| JIT | graph-10 | 10 | 11 | layered | S3 | reused | 8039 | 256 |
| JIT | graph-10 | 10 | 11 | layered | S4 | reused | 212 | 0 |
| JIT | graph-10 | 10 | 11 | layered | S5 | reused | 9154 | 328 |
| JIT | graph-10 | 10 | 11 | layered | S6 | reused | 734 | 1312 |
| JIT | graph-10 | 10 | 11 | layered | S7 | reused | 52 | 32 |
| JIT | graph-10 | 10 | 11 | layered | S8 | reused | 337 | 1056 |
| JIT | graph-10 | 10 | 11 | layered | output | reused | 266 | 1256 |
| JIT | graph-100 | 100 | 130 | dagre | layout | none | 3411831 | 3737720 |
| JIT | graph-100 | 100 | 130 | dagre | layout | reused | 1279745 | 420360 |
| JIT | graph-100 | 100 | 130 | layered | layout | none | 603855 | 936984 |
| JIT | graph-100 | 100 | 130 | layered | layout | reused | 384355 | 221056 |
| JIT | graph-100 | 100 | 130 | layered | build | reused | 11483 | 35224 |
| JIT | graph-100 | 100 | 130 | layered | S0 | reused | 2389 | 5512 |
| JIT | graph-100 | 100 | 130 | layered | S1 | reused | 1799 | 0 |
| JIT | graph-100 | 100 | 130 | layered | S2 | reused | 133976 | 136808 |
| JIT | graph-100 | 100 | 130 | layered | S3 | reused | 57729 | 2464 |
| JIT | graph-100 | 100 | 130 | layered | S4 | reused | 1374 | 0 |
| JIT | graph-100 | 100 | 130 | layered | S5 | reused | 57276 | 328 |
| JIT | graph-100 | 100 | 130 | layered | S6 | reused | 23083 | 16064 |
| JIT | graph-100 | 100 | 130 | layered | S7 | reused | 157 | 32 |
| JIT | graph-100 | 100 | 130 | layered | S8 | reused | 10444 | 12480 |
| JIT | graph-100 | 100 | 130 | layered | output | reused | 2966 | 9608 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | none | 69324354 | 41746728 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 28111838 | 8385408 |
| JIT | graph-1000 | 1000 | 1305 | layered | layout | none | 17164933 | 12295048 |
| JIT | graph-1000 | 1000 | 1305 | layered | layout | reused | 14052099 | 5530128 |
| JIT | graph-1000 | 1000 | 1305 | layered | build | reused | 283289 | 341272 |
| JIT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 18457 | 31656 |
| JIT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 17009 | 0 |
| JIT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 10228055 | 4724400 |
| JIT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 574356 | 19584 |
| JIT | graph-1000 | 1000 | 1305 | layered | S4 | reused | 15845 | 0 |
| JIT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 1377952 | 328 |
| JIT | graph-1000 | 1000 | 1305 | layered | S6 | reused | 72082 | 162144 |
| JIT | graph-1000 | 1000 | 1305 | layered | S7 | reused | 1930 | 32 |
| JIT | graph-1000 | 1000 | 1305 | layered | S8 | reused | 52367 | 125280 |
| JIT | graph-1000 | 1000 | 1305 | layered | output | reused | 53074 | 94888 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | none | 7627 | 38256 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | reused | 4096 | 3832 |
| JIT | nodes-2 | 2 | 0 | layered | layout | none | 970 | 4304 |
| JIT | nodes-2 | 2 | 0 | layered | layout | reused | 1854 | 1312 |
| JIT | nodes-2 | 2 | 0 | layered | build | reused | 595 | 680 |
| JIT | nodes-2 | 2 | 0 | layered | S0 | reused | 316 | 2416 |
| JIT | nodes-2 | 2 | 0 | layered | edge-free | reused | 159 | 192 |
| JIT | nodes-2 | 2 | 0 | layered | output | reused | 81 | 440 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | none | 15942 | 42720 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | reused | 5546 | 5000 |
| JIT | nodes-3 | 3 | 0 | layered | layout | none | 1033 | 5192 |
| JIT | nodes-3 | 3 | 0 | layered | layout | reused | 880 | 1656 |
| JIT | nodes-3 | 3 | 0 | layered | build | reused | 268 | 808 |
| JIT | nodes-3 | 3 | 0 | layered | S0 | reused | 385 | 2520 |
| JIT | nodes-3 | 3 | 0 | layered | edge-free | reused | 212 | 200 |
| JIT | nodes-3 | 3 | 0 | layered | output | reused | 111 | 648 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | none | 9443 | 47920 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | reused | 5882 | 6024 |
| JIT | nodes-4 | 4 | 0 | layered | layout | none | 1346 | 5496 |
| JIT | nodes-4 | 4 | 0 | layered | layout | reused | 788 | 1872 |
| JIT | nodes-4 | 4 | 0 | layered | build | reused | 350 | 1024 |
| JIT | nodes-4 | 4 | 0 | layered | S0 | reused | 534 | 2608 |
| JIT | nodes-4 | 4 | 0 | layered | edge-free | reused | 228 | 200 |
| JIT | nodes-4 | 4 | 0 | layered | output | reused | 104 | 648 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | none | 14597 | 54832 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | reused | 10422 | 6776 |
| JIT | nodes-5 | 5 | 0 | layered | layout | none | 1565 | 6056 |
| JIT | nodes-5 | 5 | 0 | layered | layout | reused | 803 | 2064 |
| JIT | nodes-5 | 5 | 0 | layered | build | reused | 445 | 1208 |
| JIT | nodes-5 | 5 | 0 | layered | S0 | reused | 672 | 2888 |
| JIT | nodes-5 | 5 | 0 | layered | edge-free | reused | 242 | 208 |
| JIT | nodes-5 | 5 | 0 | layered | output | reused | 190 | 648 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | none | 17904 | 83056 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | reused | 11271 | 11960 |
| JIT | nodes-10 | 10 | 0 | layered | layout | none | 2053 | 9144 |
| JIT | nodes-10 | 10 | 0 | layered | layout | reused | 1119 | 3168 |
| JIT | nodes-10 | 10 | 0 | layered | build | reused | 567 | 2088 |
| JIT | nodes-10 | 10 | 0 | layered | S0 | reused | 744 | 3672 |
| JIT | nodes-10 | 10 | 0 | layered | edge-free | reused | 1094 | 224 |
| JIT | nodes-10 | 10 | 0 | layered | output | reused | 149 | 856 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | none | 314077 | 874992 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | reused | 166124 | 101880 |
| JIT | nodes-100 | 100 | 0 | layered | layout | none | 18751 | 60776 |
| JIT | nodes-100 | 100 | 0 | layered | layout | reused | 12376 | 22872 |
| JIT | nodes-100 | 100 | 0 | layered | build | reused | 5625 | 16440 |
| JIT | nodes-100 | 100 | 0 | layered | S0 | reused | 4596 | 16128 |
| JIT | nodes-100 | 100 | 0 | layered | edge-free | reused | 4395 | 584 |
| JIT | nodes-100 | 100 | 0 | layered | output | reused | 1301 | 5848 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | none | 63419 | 89600 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | reused | 16524 | 9544 |
| JIT | flowchart-small | 3 | 2 | layered | layout | none | 14258 | 33664 |
| JIT | flowchart-small | 3 | 2 | layered | layout | reused | 5754 | 5312 |
| JIT | flowchart-small | 3 | 2 | layered | build | reused | 563 | 1160 |
| JIT | flowchart-small | 3 | 2 | layered | S0 | reused | 523 | 2368 |
| JIT | flowchart-small | 3 | 2 | layered | S1 | reused | 150 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S2 | reused | 7546 | 2312 |
| JIT | flowchart-small | 3 | 2 | layered | S3 | reused | 1431 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S4 | reused | 19 | 0 |
| JIT | flowchart-small | 3 | 2 | layered | S5 | reused | 733 | 328 |
| JIT | flowchart-small | 3 | 2 | layered | S6 | reused | 84 | 192 |
| JIT | flowchart-small | 3 | 2 | layered | S7 | reused | 9 | 32 |
| JIT | flowchart-small | 3 | 2 | layered | S8 | reused | 87 | 192 |
| JIT | flowchart-small | 3 | 2 | layered | output | reused | 148 | 824 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | none | 94823 | 167344 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | reused | 143349 | 17824 |
| JIT | flowchart-medium | 4 | 2 | layered | layout | none | 64752 | 40568 |
| JIT | flowchart-medium | 4 | 2 | layered | layout | reused | 36367 | 11632 |
| JIT | flowchart-medium | 4 | 2 | layered | build | reused | 1130 | 1416 |
| JIT | flowchart-medium | 4 | 2 | layered | S0 | reused | 2367 | 2352 |
| JIT | flowchart-medium | 4 | 2 | layered | S1 | reused | 187 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S2 | reused | 9558 | 2312 |
| JIT | flowchart-medium | 4 | 2 | layered | S3 | reused | 4791 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S4 | reused | 247 | 0 |
| JIT | flowchart-medium | 4 | 2 | layered | S5 | reused | 4863 | 328 |
| JIT | flowchart-medium | 4 | 2 | layered | S6 | reused | 757 | 256 |
| JIT | flowchart-medium | 4 | 2 | layered | S7 | reused | 56 | 32 |
| JIT | flowchart-medium | 4 | 2 | layered | S8 | reused | 259 | 192 |
| JIT | flowchart-medium | 4 | 2 | layered | S9 | reused | 47758 | 33344 |
| JIT | flowchart-medium | 4 | 2 | layered | output | reused | 293 | 824 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | none | 529422 | 647672 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | reused | 331104 | 66168 |
| JIT | flowchart-large | 17 | 15 | layered | layout | none | 113047 | 131856 |
| JIT | flowchart-large | 17 | 15 | layered | layout | reused | 157884 | 41704 |
| JIT | flowchart-large | 17 | 15 | layered | build | reused | 13264 | 5568 |
| JIT | flowchart-large | 17 | 15 | layered | S0 | reused | 750 | 2744 |
| JIT | flowchart-large | 17 | 15 | layered | S1 | reused | 684 | 0 |
| JIT | flowchart-large | 17 | 15 | layered | S2 | reused | 64530 | 11080 |
| JIT | flowchart-large | 17 | 15 | layered | S3 | reused | 32142 | 256 |
| JIT | flowchart-large | 17 | 15 | layered | S4 | reused | 863 | 0 |
| JIT | flowchart-large | 17 | 15 | layered | S5 | reused | 15946 | 328 |
| JIT | flowchart-large | 17 | 15 | layered | S6 | reused | 1577 | 1888 |
| JIT | flowchart-large | 17 | 15 | layered | S7 | reused | 84 | 32 |
| JIT | flowchart-large | 17 | 15 | layered | S8 | reused | 1921 | 1440 |
| JIT | flowchart-large | 17 | 15 | layered | S9 | reused | 130280 | 91896 |
| JIT | flowchart-large | 17 | 15 | layered | output | reused | 668 | 2048 |
