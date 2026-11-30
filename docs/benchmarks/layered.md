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
| Date | 2026-11-30 |
| Machine | Apple M3 Pro, 11 logical cores |
| OS | macOS 27.0.1 (osx-arm64) |
| Runtime | .NET 10.0.14 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Whole layouts

The engine's time and bytes divided by the dagre port's, on the cases both lay out.

| Job | Case | Nodes | Edges | Scratch | dagre ns | layered ns | Time ratio | dagre Bytes | layered Bytes | Bytes ratio |
|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|
| AOT | nodes-2 | 2 | 0 | none | 12292 | 5954 | 0.48 | 37776 | 3832 | 0.10 |
| AOT | nodes-2 | 2 | 0 | reused | 16889 | 4380 | 0.26 | 3928 | 3256 | 0.83 |
| AOT | nodes-3 | 3 | 0 | none | 15126 | 1975 | 0.13 | 42120 | 4904 | 0.12 |
| AOT | nodes-3 | 3 | 0 | reused | 8272 | 4797 | 0.58 | 5144 | 3888 | 0.76 |
| AOT | nodes-4 | 4 | 0 | none | 14096 | 10032 | 0.71 | 47200 | 5960 | 0.13 |
| AOT | nodes-4 | 4 | 0 | reused | 9338 | 15270 | 1.64 | 6216 | 4944 | 0.80 |
| AOT | nodes-5 | 5 | 0 | none | 47695 | 9003 | 0.19 | 53992 | 6736 | 0.12 |
| AOT | nodes-5 | 5 | 0 | reused | 18956 | 15972 | 0.84 | 7016 | 5568 | 0.79 |
| AOT | nodes-10 | 10 | 0 | none | 42611 | 11885 | 0.28 | 81616 | 11784 | 0.14 |
| AOT | nodes-10 | 10 | 0 | reused | 18288 | 2986 | 0.16 | 12440 | 9416 | 0.76 |
| AOT | nodes-100 | 100 | 0 | none | 945602 | 74441 | 0.08 | 862754 | 98952 | 0.11 |
| AOT | nodes-100 | 100 | 0 | reused | 424127 | 35659 | 0.08 | 106680 | 77112 | 0.72 |
| JIT | nodes-2 | 2 | 0 | none | 16343 | 4598 | 0.28 | 37680 | 3728 | 0.10 |
| JIT | nodes-2 | 2 | 0 | reused | 13062 | 2772 | 0.21 | 3832 | 3152 | 0.82 |
| JIT | nodes-3 | 3 | 0 | none | 23479 | 3383 | 0.14 | 41976 | 4776 | 0.11 |
| JIT | nodes-3 | 3 | 0 | reused | 19503 | 1023 | 0.05 | 5000 | 3760 | 0.75 |
| JIT | nodes-4 | 4 | 0 | none | 13275 | 6716 | 0.51 | 47008 | 5800 | 0.12 |
| JIT | nodes-4 | 4 | 0 | reused | 7028 | 5272 | 0.75 | 6024 | 4784 | 0.79 |
| JIT | nodes-5 | 5 | 0 | none | 17229 | 7907 | 0.46 | 53752 | 6344 | 0.12 |
| JIT | nodes-5 | 5 | 0 | reused | 11513 | 2481 | 0.22 | 6776 | 5240 | 0.77 |
| JIT | nodes-10 | 10 | 0 | none | 22631 | 2153 | 0.10 | 81136 | 11008 | 0.14 |
| JIT | nodes-10 | 10 | 0 | reused | 14227 | 2788 | 0.20 | 11960 | 8704 | 0.73 |
| JIT | nodes-100 | 100 | 0 | none | 740798 | 47758 | 0.06 | 857952 | 92824 | 0.11 |
| JIT | nodes-100 | 100 | 0 | reused | 420189 | 45467 | 0.11 | 101880 | 71048 | 0.70 |

## Results

| Job | Case | Nodes | Edges | Engine | Stage | Scratch | ns | Bytes |
|---|---|---:|---:|---|---|---|---:|---:|
| AOT | graph-2 | 2 | 1 | dagre | layout | none | 11868 | 60824 |
| AOT | graph-2 | 2 | 1 | dagre | layout | reused | 7287 | 6304 |
| AOT | graph-2 | 2 | 1 | layered | build | reused | 1157 | 824 |
| AOT | graph-2 | 2 | 1 | layered | S0 | reused | 1453 | 1936 |
| AOT | graph-2 | 2 | 1 | layered | S1 | reused | 118 | 272 |
| AOT | graph-2 | 2 | 1 | layered | S2 | reused | 6576 | 3792 |
| AOT | graph-2 | 2 | 1 | layered | S3 | reused | 24952 | 10720 |
| AOT | graph-2 | 2 | 1 | layered | S5 | reused | 7206 | 10920 |
| AOT | graph-2 | 2 | 1 | layered | output | reused | 1094 | 616 |
| AOT | graph-3 | 3 | 2 | dagre | layout | none | 59193 | 78000 |
| AOT | graph-3 | 3 | 2 | dagre | layout | reused | 28314 | 9168 |
| AOT | graph-3 | 3 | 2 | layered | build | reused | 563 | 1056 |
| AOT | graph-3 | 3 | 2 | layered | S0 | reused | 1989 | 2088 |
| AOT | graph-3 | 3 | 2 | layered | S1 | reused | 130 | 280 |
| AOT | graph-3 | 3 | 2 | layered | S2 | reused | 4995 | 4736 |
| AOT | graph-3 | 3 | 2 | layered | S3 | reused | 21478 | 11880 |
| AOT | graph-3 | 3 | 2 | layered | S5 | reused | 18015 | 16904 |
| AOT | graph-3 | 3 | 2 | layered | output | reused | 224 | 824 |
| AOT | graph-4 | 4 | 3 | dagre | layout | none | 55512 | 104640 |
| AOT | graph-4 | 4 | 3 | dagre | layout | reused | 26710 | 12016 |
| AOT | graph-4 | 4 | 3 | layered | build | reused | 545 | 1376 |
| AOT | graph-4 | 4 | 3 | layered | S0 | reused | 780 | 2312 |
| AOT | graph-4 | 4 | 3 | layered | S1 | reused | 217 | 360 |
| AOT | graph-4 | 4 | 3 | layered | S2 | reused | 11948 | 6288 |
| AOT | graph-4 | 4 | 3 | layered | S3 | reused | 17224 | 13696 |
| AOT | graph-4 | 4 | 3 | layered | S5 | reused | 16292 | 21064 |
| AOT | graph-4 | 4 | 3 | layered | output | reused | 222 | 824 |
| AOT | graph-5 | 5 | 5 | dagre | layout | none | 59541 | 147649 |
| AOT | graph-5 | 5 | 5 | dagre | layout | reused | 45435 | 17608 |
| AOT | graph-5 | 5 | 5 | layered | build | reused | 2402 | 1776 |
| AOT | graph-5 | 5 | 5 | layered | S0 | reused | 2529 | 2688 |
| AOT | graph-5 | 5 | 5 | layered | S1 | reused | 679 | 368 |
| AOT | graph-5 | 5 | 5 | layered | S2 | reused | 15640 | 8088 |
| AOT | graph-5 | 5 | 5 | layered | S3 | reused | 16414 | 16840 |
| AOT | graph-5 | 5 | 5 | layered | S5 | reused | 11340 | 27984 |
| AOT | graph-5 | 5 | 5 | layered | output | reused | 596 | 936 |
| AOT | graph-10 | 10 | 11 | dagre | layout | none | 696250 | 413125 |
| AOT | graph-10 | 10 | 11 | dagre | layout | reused | 860769 | 44524 |
| AOT | graph-10 | 10 | 11 | layered | build | reused | 2461 | 3288 |
| AOT | graph-10 | 10 | 11 | layered | S0 | reused | 3340 | 3920 |
| AOT | graph-10 | 10 | 11 | layered | S1 | reused | 1117 | 872 |
| AOT | graph-10 | 10 | 11 | layered | S2 | reused | 17581 | 15416 |
| AOT | graph-10 | 10 | 11 | layered | S3 | reused | 23316 | 27048 |
| AOT | graph-10 | 10 | 11 | layered | S5 | reused | 31536 | 73568 |
| AOT | graph-10 | 10 | 11 | layered | output | reused | 1266 | 1256 |
| AOT | graph-100 | 100 | 130 | dagre | layout | none | 2948546 | 3666381 |
| AOT | graph-100 | 100 | 130 | dagre | layout | reused | 1385606 | 434768 |
| AOT | graph-100 | 100 | 130 | layered | build | reused | 19713 | 30248 |
| AOT | graph-100 | 100 | 130 | layered | S0 | reused | 13561 | 25464 |
| AOT | graph-100 | 100 | 130 | layered | S1 | reused | 5108 | 6864 |
| AOT | graph-100 | 100 | 130 | layered | S2 | reused | 301240 | 257554 |
| AOT | graph-100 | 100 | 130 | layered | S3 | reused | 163599 | 231905 |
| AOT | graph-100 | 100 | 130 | layered | S5 | reused | 330750 | 770498 |
| AOT | graph-100 | 100 | 130 | layered | output | reused | 4594 | 9608 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | none | 47066923 | 41012728 |
| AOT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 50169704 | 8536944 |
| AOT | graph-1000 | 1000 | 1305 | layered | build | reused | 154588 | 291497 |
| AOT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 551834 | 238491 |
| AOT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 193024 | 68232 |
| AOT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 27847281 | 9605880 |
| AOT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 3559509 | 1936312 |
| AOT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 3006345 | 7243676 |
| AOT | graph-1000 | 1000 | 1305 | layered | output | reused | 43074 | 94888 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | none | 12292 | 37776 |
| AOT | nodes-2 | 2 | 0 | dagre | layout | reused | 16889 | 3928 |
| AOT | nodes-2 | 2 | 0 | layered | layout | none | 5954 | 3832 |
| AOT | nodes-2 | 2 | 0 | layered | layout | reused | 4380 | 3256 |
| AOT | nodes-2 | 2 | 0 | layered | build | reused | 595 | 648 |
| AOT | nodes-2 | 2 | 0 | layered | S0 | reused | 1442 | 1880 |
| AOT | nodes-2 | 2 | 0 | layered | edge-free | reused | 4173 | 2136 |
| AOT | nodes-2 | 2 | 0 | layered | output | reused | 443 | 440 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | none | 15126 | 42120 |
| AOT | nodes-3 | 3 | 0 | dagre | layout | reused | 8272 | 5144 |
| AOT | nodes-3 | 3 | 0 | layered | layout | none | 1975 | 4904 |
| AOT | nodes-3 | 3 | 0 | layered | layout | reused | 4797 | 3888 |
| AOT | nodes-3 | 3 | 0 | layered | build | reused | 752 | 768 |
| AOT | nodes-3 | 3 | 0 | layered | S0 | reused | 828 | 2144 |
| AOT | nodes-3 | 3 | 0 | layered | edge-free | reused | 890 | 2440 |
| AOT | nodes-3 | 3 | 0 | layered | output | reused | 156 | 648 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | none | 14096 | 47200 |
| AOT | nodes-4 | 4 | 0 | dagre | layout | reused | 9338 | 6216 |
| AOT | nodes-4 | 4 | 0 | layered | layout | none | 10032 | 5960 |
| AOT | nodes-4 | 4 | 0 | layered | layout | reused | 15270 | 4944 |
| AOT | nodes-4 | 4 | 0 | layered | build | reused | 437 | 976 |
| AOT | nodes-4 | 4 | 0 | layered | S0 | reused | 1788 | 2952 |
| AOT | nodes-4 | 4 | 0 | layered | edge-free | reused | 1839 | 3288 |
| AOT | nodes-4 | 4 | 0 | layered | output | reused | 1333 | 648 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | none | 47695 | 53992 |
| AOT | nodes-5 | 5 | 0 | dagre | layout | reused | 18956 | 7016 |
| AOT | nodes-5 | 5 | 0 | layered | layout | none | 9003 | 6736 |
| AOT | nodes-5 | 5 | 0 | layered | layout | reused | 15972 | 5568 |
| AOT | nodes-5 | 5 | 0 | layered | build | reused | 2143 | 1152 |
| AOT | nodes-5 | 5 | 0 | layered | S0 | reused | 3472 | 3304 |
| AOT | nodes-5 | 5 | 0 | layered | edge-free | reused | 6627 | 3736 |
| AOT | nodes-5 | 5 | 0 | layered | output | reused | 932 | 648 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | none | 42611 | 81616 |
| AOT | nodes-10 | 10 | 0 | dagre | layout | reused | 18288 | 12440 |
| AOT | nodes-10 | 10 | 0 | layered | layout | none | 11885 | 11784 |
| AOT | nodes-10 | 10 | 0 | layered | layout | reused | 2986 | 9416 |
| AOT | nodes-10 | 10 | 0 | layered | build | reused | 1383 | 1992 |
| AOT | nodes-10 | 10 | 0 | layered | S0 | reused | 4360 | 5816 |
| AOT | nodes-10 | 10 | 0 | layered | edge-free | reused | 2672 | 6536 |
| AOT | nodes-10 | 10 | 0 | layered | output | reused | 583 | 856 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | none | 945602 | 862754 |
| AOT | nodes-100 | 100 | 0 | dagre | layout | reused | 424127 | 106680 |
| AOT | nodes-100 | 100 | 0 | layered | layout | none | 74441 | 98952 |
| AOT | nodes-100 | 100 | 0 | layered | layout | reused | 35659 | 77112 |
| AOT | nodes-100 | 100 | 0 | layered | build | reused | 14609 | 15624 |
| AOT | nodes-100 | 100 | 0 | layered | S0 | reused | 32952 | 50320 |
| AOT | nodes-100 | 100 | 0 | layered | edge-free | reused | 72246 | 55609 |
| AOT | nodes-100 | 100 | 0 | layered | output | reused | 5370 | 5848 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | none | 327709 | 87801 |
| AOT | flowchart-small | 3 | 2 | dagre | layout | reused | 64986 | 9785 |
| AOT | flowchart-small | 3 | 2 | layered | build | reused | 860 | 1056 |
| AOT | flowchart-small | 3 | 2 | layered | S0 | reused | 1192 | 2088 |
| AOT | flowchart-small | 3 | 2 | layered | S1 | reused | 200 | 352 |
| AOT | flowchart-small | 3 | 2 | layered | S2 | reused | 3663 | 4784 |
| AOT | flowchart-small | 3 | 2 | layered | S3 | reused | 12347 | 12448 |
| AOT | flowchart-small | 3 | 2 | layered | S5 | reused | 8478 | 14984 |
| AOT | flowchart-small | 3 | 2 | layered | output | reused | 476 | 824 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | none | 39721 | 163712 |
| AOT | flowchart-medium | 4 | 2 | dagre | layout | reused | 24842 | 18544 |
| AOT | flowchart-medium | 4 | 2 | layered | build | reused | 429 | 1304 |
| AOT | flowchart-medium | 4 | 2 | layered | S0 | reused | 978 | 1936 |
| AOT | flowchart-medium | 4 | 2 | layered | S1 | reused | 306 | 288 |
| AOT | flowchart-medium | 4 | 2 | layered | S2 | reused | 2840 | 4624 |
| AOT | flowchart-medium | 4 | 2 | layered | S3 | reused | 4531 | 11760 |
| AOT | flowchart-medium | 4 | 2 | layered | S5 | reused | 25925 | 17264 |
| AOT | flowchart-medium | 4 | 2 | layered | output | reused | 163 | 824 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | none | 214949 | 634826 |
| AOT | flowchart-large | 17 | 15 | dagre | layout | reused | 292863 | 68616 |
| AOT | flowchart-large | 17 | 15 | layered | build | reused | 3968 | 4936 |
| AOT | flowchart-large | 17 | 15 | layered | S0 | reused | 4842 | 4488 |
| AOT | flowchart-large | 17 | 15 | layered | S1 | reused | 798 | 1232 |
| AOT | flowchart-large | 17 | 15 | layered | S2 | reused | 14254 | 19280 |
| AOT | flowchart-large | 17 | 15 | layered | S3 | reused | 16825 | 38800 |
| AOT | flowchart-large | 17 | 15 | layered | S5 | reused | 34247 | 104416 |
| AOT | flowchart-large | 17 | 15 | layered | output | reused | 769 | 2048 |
| JIT | graph-2 | 2 | 1 | dagre | layout | none | 11834 | 60680 |
| JIT | graph-2 | 2 | 1 | dagre | layout | reused | 22668 | 6160 |
| JIT | graph-2 | 2 | 1 | layered | build | reused | 1121 | 824 |
| JIT | graph-2 | 2 | 1 | layered | S0 | reused | 849 | 1944 |
| JIT | graph-2 | 2 | 1 | layered | S1 | reused | 237 | 272 |
| JIT | graph-2 | 2 | 1 | layered | S2 | reused | 4940 | 3648 |
| JIT | graph-2 | 2 | 1 | layered | S3 | reused | 8883 | 9952 |
| JIT | graph-2 | 2 | 1 | layered | S5 | reused | 4175 | 9352 |
| JIT | graph-2 | 2 | 1 | layered | output | reused | 155 | 576 |
| JIT | graph-3 | 3 | 2 | dagre | layout | none | 68135 | 77760 |
| JIT | graph-3 | 3 | 2 | dagre | layout | reused | 11242 | 8928 |
| JIT | graph-3 | 3 | 2 | layered | build | reused | 375 | 1056 |
| JIT | graph-3 | 3 | 2 | layered | S0 | reused | 365 | 2016 |
| JIT | graph-3 | 3 | 2 | layered | S1 | reused | 193 | 280 |
| JIT | graph-3 | 3 | 2 | layered | S2 | reused | 5439 | 4544 |
| JIT | graph-3 | 3 | 2 | layered | S3 | reused | 14070 | 11032 |
| JIT | graph-3 | 3 | 2 | layered | S5 | reused | 3345 | 15360 |
| JIT | graph-3 | 3 | 2 | layered | output | reused | 552 | 784 |
| JIT | graph-4 | 4 | 3 | dagre | layout | none | 33711 | 104304 |
| JIT | graph-4 | 4 | 3 | dagre | layout | reused | 13872 | 11680 |
| JIT | graph-4 | 4 | 3 | layered | build | reused | 467 | 1376 |
| JIT | graph-4 | 4 | 3 | layered | S0 | reused | 1473 | 2176 |
| JIT | graph-4 | 4 | 3 | layered | S1 | reused | 309 | 360 |
| JIT | graph-4 | 4 | 3 | layered | S2 | reused | 4139 | 6048 |
| JIT | graph-4 | 4 | 3 | layered | S3 | reused | 6036 | 12944 |
| JIT | graph-4 | 4 | 3 | layered | S5 | reused | 3946 | 17976 |
| JIT | graph-4 | 4 | 3 | layered | output | reused | 142 | 784 |
| JIT | graph-5 | 5 | 5 | dagre | layout | none | 55956 | 147072 |
| JIT | graph-5 | 5 | 5 | dagre | layout | reused | 42779 | 17032 |
| JIT | graph-5 | 5 | 5 | layered | build | reused | 1434 | 1776 |
| JIT | graph-5 | 5 | 5 | layered | S0 | reused | 1004 | 2552 |
| JIT | graph-5 | 5 | 5 | layered | S1 | reused | 446 | 368 |
| JIT | graph-5 | 5 | 5 | layered | S2 | reused | 9220 | 7600 |
| JIT | graph-5 | 5 | 5 | layered | S3 | reused | 14752 | 16088 |
| JIT | graph-5 | 5 | 5 | layered | S5 | reused | 15670 | 24672 |
| JIT | graph-5 | 5 | 5 | layered | output | reused | 208 | 896 |
| JIT | graph-10 | 10 | 11 | dagre | layout | none | 352922 | 411482 |
| JIT | graph-10 | 10 | 11 | dagre | layout | reused | 113978 | 42840 |
| JIT | graph-10 | 10 | 11 | layered | build | reused | 2774 | 3288 |
| JIT | graph-10 | 10 | 11 | layered | S0 | reused | 2062 | 3784 |
| JIT | graph-10 | 10 | 11 | layered | S1 | reused | 518 | 872 |
| JIT | graph-10 | 10 | 11 | layered | S2 | reused | 12604 | 14360 |
| JIT | graph-10 | 10 | 11 | layered | S3 | reused | 14012 | 25792 |
| JIT | graph-10 | 10 | 11 | layered | S5 | reused | 19268 | 55528 |
| JIT | graph-10 | 10 | 11 | layered | output | reused | 366 | 1216 |
| JIT | graph-100 | 100 | 130 | dagre | layout | none | 2076111 | 3651960 |
| JIT | graph-100 | 100 | 130 | dagre | layout | reused | 1199722 | 420360 |
| JIT | graph-100 | 100 | 130 | layered | build | reused | 21960 | 30248 |
| JIT | graph-100 | 100 | 130 | layered | S0 | reused | 10063 | 25328 |
| JIT | graph-100 | 100 | 130 | layered | S1 | reused | 4817 | 6864 |
| JIT | graph-100 | 100 | 130 | layered | S2 | reused | 167259 | 243008 |
| JIT | graph-100 | 100 | 130 | layered | S3 | reused | 161738 | 221080 |
| JIT | graph-100 | 100 | 130 | layered | S5 | reused | 157573 | 598392 |
| JIT | graph-100 | 100 | 130 | layered | output | reused | 1831 | 9568 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | none | 45259442 | 40861576 |
| JIT | graph-1000 | 1000 | 1305 | dagre | layout | reused | 51897542 | 8385408 |
| JIT | graph-1000 | 1000 | 1305 | layered | build | reused | 178907 | 291496 |
| JIT | graph-1000 | 1000 | 1305 | layered | S0 | reused | 205243 | 238352 |
| JIT | graph-1000 | 1000 | 1305 | layered | S1 | reused | 110382 | 68232 |
| JIT | graph-1000 | 1000 | 1305 | layered | S2 | reused | 9962788 | 9477392 |
| JIT | graph-1000 | 1000 | 1305 | layered | S3 | reused | 1246903 | 1856464 |
| JIT | graph-1000 | 1000 | 1305 | layered | S5 | reused | 1953279 | 5713184 |
| JIT | graph-1000 | 1000 | 1305 | layered | output | reused | 94883 | 94888 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | none | 16343 | 37680 |
| JIT | nodes-2 | 2 | 0 | dagre | layout | reused | 13062 | 3832 |
| JIT | nodes-2 | 2 | 0 | layered | layout | none | 4598 | 3728 |
| JIT | nodes-2 | 2 | 0 | layered | layout | reused | 2772 | 3152 |
| JIT | nodes-2 | 2 | 0 | layered | build | reused | 659 | 648 |
| JIT | nodes-2 | 2 | 0 | layered | S0 | reused | 999 | 1896 |
| JIT | nodes-2 | 2 | 0 | layered | edge-free | reused | 3267 | 2064 |
| JIT | nodes-2 | 2 | 0 | layered | output | reused | 246 | 440 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | none | 23479 | 41976 |
| JIT | nodes-3 | 3 | 0 | dagre | layout | reused | 19503 | 5000 |
| JIT | nodes-3 | 3 | 0 | layered | layout | none | 3383 | 4776 |
| JIT | nodes-3 | 3 | 0 | layered | layout | reused | 1023 | 3760 |
| JIT | nodes-3 | 3 | 0 | layered | build | reused | 303 | 768 |
| JIT | nodes-3 | 3 | 0 | layered | S0 | reused | 559 | 2168 |
| JIT | nodes-3 | 3 | 0 | layered | edge-free | reused | 878 | 2344 |
| JIT | nodes-3 | 3 | 0 | layered | output | reused | 100 | 648 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | none | 13275 | 47008 |
| JIT | nodes-4 | 4 | 0 | dagre | layout | reused | 7028 | 6024 |
| JIT | nodes-4 | 4 | 0 | layered | layout | none | 6716 | 5800 |
| JIT | nodes-4 | 4 | 0 | layered | layout | reused | 5272 | 4784 |
| JIT | nodes-4 | 4 | 0 | layered | build | reused | 741 | 976 |
| JIT | nodes-4 | 4 | 0 | layered | S0 | reused | 2731 | 2984 |
| JIT | nodes-4 | 4 | 0 | layered | edge-free | reused | 6764 | 3160 |
| JIT | nodes-4 | 4 | 0 | layered | output | reused | 392 | 648 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | none | 17229 | 53752 |
| JIT | nodes-5 | 5 | 0 | dagre | layout | reused | 11513 | 6776 |
| JIT | nodes-5 | 5 | 0 | layered | layout | none | 7907 | 6344 |
| JIT | nodes-5 | 5 | 0 | layered | layout | reused | 2481 | 5240 |
| JIT | nodes-5 | 5 | 0 | layered | build | reused | 2440 | 1152 |
| JIT | nodes-5 | 5 | 0 | layered | S0 | reused | 1056 | 3256 |
| JIT | nodes-5 | 5 | 0 | layered | edge-free | reused | 3573 | 3440 |
| JIT | nodes-5 | 5 | 0 | layered | output | reused | 1024 | 648 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | none | 22631 | 81136 |
| JIT | nodes-10 | 10 | 0 | dagre | layout | reused | 14227 | 11960 |
| JIT | nodes-10 | 10 | 0 | layered | layout | none | 2153 | 11008 |
| JIT | nodes-10 | 10 | 0 | layered | layout | reused | 2788 | 8704 |
| JIT | nodes-10 | 10 | 0 | layered | build | reused | 645 | 1992 |
| JIT | nodes-10 | 10 | 0 | layered | S0 | reused | 1161 | 5656 |
| JIT | nodes-10 | 10 | 0 | layered | edge-free | reused | 4684 | 5856 |
| JIT | nodes-10 | 10 | 0 | layered | output | reused | 555 | 856 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | none | 740798 | 857952 |
| JIT | nodes-100 | 100 | 0 | dagre | layout | reused | 420189 | 101880 |
| JIT | nodes-100 | 100 | 0 | layered | layout | none | 47758 | 92824 |
| JIT | nodes-100 | 100 | 0 | layered | layout | reused | 45467 | 71048 |
| JIT | nodes-100 | 100 | 0 | layered | build | reused | 17003 | 15624 |
| JIT | nodes-100 | 100 | 0 | layered | S0 | reused | 25635 | 49016 |
| JIT | nodes-100 | 100 | 0 | layered | edge-free | reused | 49907 | 49576 |
| JIT | nodes-100 | 100 | 0 | layered | output | reused | 2346 | 5848 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | none | 176309 | 87560 |
| JIT | flowchart-small | 3 | 2 | dagre | layout | reused | 27451 | 9544 |
| JIT | flowchart-small | 3 | 2 | layered | build | reused | 589 | 1056 |
| JIT | flowchart-small | 3 | 2 | layered | S0 | reused | 1683 | 2016 |
| JIT | flowchart-small | 3 | 2 | layered | S1 | reused | 168 | 352 |
| JIT | flowchart-small | 3 | 2 | layered | S2 | reused | 2944 | 4720 |
| JIT | flowchart-small | 3 | 2 | layered | S3 | reused | 5850 | 11760 |
| JIT | flowchart-small | 3 | 2 | layered | S5 | reused | 5374 | 11872 |
| JIT | flowchart-small | 3 | 2 | layered | output | reused | 607 | 784 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | none | 39011 | 162992 |
| JIT | flowchart-medium | 4 | 2 | dagre | layout | reused | 19647 | 17824 |
| JIT | flowchart-medium | 4 | 2 | layered | build | reused | 316 | 1304 |
| JIT | flowchart-medium | 4 | 2 | layered | S0 | reused | 352 | 1944 |
| JIT | flowchart-medium | 4 | 2 | layered | S1 | reused | 331 | 288 |
| JIT | flowchart-medium | 4 | 2 | layered | S2 | reused | 1380 | 4560 |
| JIT | flowchart-medium | 4 | 2 | layered | S3 | reused | 13954 | 10992 |
| JIT | flowchart-medium | 4 | 2 | layered | S5 | reused | 20595 | 15720 |
| JIT | flowchart-medium | 4 | 2 | layered | output | reused | 97 | 784 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | none | 186070 | 632376 |
| JIT | flowchart-large | 17 | 15 | dagre | layout | reused | 274486 | 66168 |
| JIT | flowchart-large | 17 | 15 | layered | build | reused | 4106 | 4936 |
| JIT | flowchart-large | 17 | 15 | layered | S0 | reused | 1132 | 4352 |
| JIT | flowchart-large | 17 | 15 | layered | S1 | reused | 527 | 1232 |
| JIT | flowchart-large | 17 | 15 | layered | S2 | reused | 7529 | 18992 |
| JIT | flowchart-large | 17 | 15 | layered | S3 | reused | 12743 | 35776 |
| JIT | flowchart-large | 17 | 15 | layered | S5 | reused | 18945 | 80784 |
| JIT | flowchart-large | 17 | 15 | layered | output | reused | 551 | 2008 |
