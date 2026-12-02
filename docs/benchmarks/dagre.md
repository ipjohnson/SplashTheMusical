# Dagre benchmark results

The time and allocation of the dagre port's whole layout, from `DagreLayout.BuildLayoutGraph` through
`RunPositionPhases`, on the seeded flowchart-shaped graphs of `DagreGraphs.Flowchart` in
`tests/SplashTheMusical.Benchmarks`. `Scratch` is `none` for a layout with new buffers and `reused` for one with
a `DagreScratch` the layouts before it used, as a render with a pooled scratch runs it. `ns` is the mean time
per layout and `Bytes` the bytes allocated per layout. Written by `mise run bench-dagre`.

| Property | Value |
|---|---|
| Date | 2026-12-02 |
| Machine | Apple M3 Pro, 11 logical cores |
| OS | macOS 27.0.1 (osx-arm64) |
| Runtime | .NET 10.0.14 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Results

| Job | Nodes | Edges | Scratch | ns | Bytes | ns/node | Bytes/node |
|---|---:|---:|---|---:|---:|---:|---:|
| AOT | 2 | 1 | none | 10997 | 61832 | 5499 | 30916 |
| AOT | 2 | 1 | reused | 6314 | 5040 | 3157 | 2520 |
| AOT | 3 | 2 | none | 16707 | 78808 | 5569 | 26269 |
| AOT | 3 | 2 | reused | 15760 | 7288 | 5253 | 2429 |
| AOT | 4 | 3 | none | 23369 | 106480 | 5842 | 26620 |
| AOT | 4 | 3 | reused | 14750 | 9856 | 3687 | 2464 |
| AOT | 5 | 5 | none | 57337 | 150736 | 11467 | 30147 |
| AOT | 5 | 5 | reused | 33353 | 15000 | 6671 | 3000 |
| AOT | 10 | 11 | none | 103014 | 422177 | 10301 | 42218 |
| AOT | 10 | 11 | reused | 70698 | 39192 | 7070 | 3919 |
| AOT | 100 | 130 | none | 2513819 | 3646898 | 25138 | 36469 |
| AOT | 100 | 130 | reused | 980602 | 343512 | 9806 | 3435 |
| AOT | 1000 | 1305 | none | 39092816 | 36670480 | 39093 | 36670 |
| AOT | 1000 | 1305 | reused | 24222450 | 3489184 | 24222 | 3489 |
| JIT | 2 | 1 | none | 9642 | 61688 | 4821 | 30844 |
| JIT | 2 | 1 | reused | 4275 | 4896 | 2137 | 2448 |
| JIT | 3 | 2 | none | 15750 | 78568 | 5250 | 26189 |
| JIT | 3 | 2 | reused | 7134 | 7048 | 2378 | 2349 |
| JIT | 4 | 3 | none | 31410 | 106144 | 7853 | 26536 |
| JIT | 4 | 3 | reused | 15595 | 9520 | 3899 | 2380 |
| JIT | 5 | 5 | none | 37372 | 150160 | 7474 | 30032 |
| JIT | 5 | 5 | reused | 17267 | 14424 | 3453 | 2885 |
| JIT | 10 | 11 | none | 175557 | 420496 | 17556 | 42050 |
| JIT | 10 | 11 | reused | 60510 | 37512 | 6051 | 3751 |
| JIT | 100 | 130 | none | 2771785 | 3632488 | 27718 | 36325 |
| JIT | 100 | 130 | reused | 1739025 | 329112 | 17390 | 3291 |
| JIT | 1000 | 1305 | none | 30148271 | 36518656 | 30148 | 36519 |
| JIT | 1000 | 1305 | reused | 16726116 | 3337696 | 16726 | 3338 |
