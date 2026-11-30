# Dagre benchmark results

The time and allocation of the dagre port's whole layout, from `DagreLayout.BuildLayoutGraph` through
`RunPositionPhases`, on the seeded flowchart-shaped graphs of `DagreGraphs.Flowchart` in
`tests/SplashTheMusical.Benchmarks`. `Scratch` is `none` for a layout with new buffers and `reused` for one with
a `DagreScratch` the layouts before it used, as a render with a pooled scratch runs it. `ns` is the mean time
per layout and `Bytes` the bytes allocated per layout. Written by `mise run bench-dagre`.

| Property | Value |
|---|---|
| Date | 2026-11-30 |
| Machine | Apple M3 Pro, 11 logical cores |
| OS | macOS 27.0.1 (osx-arm64) |
| Runtime | .NET 10.0.15 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Results

| Job | Nodes | Edges | Scratch | ns | Bytes | ns/node | Bytes/node |
|---|---:|---:|---|---:|---:|---:|---:|
| AOT | 2 | 1 | none | 9097 | 60784 | 4548 | 30392 |
| AOT | 2 | 1 | reused | 5447 | 6272 | 2724 | 3136 |
| AOT | 3 | 2 | none | 13653 | 77960 | 4551 | 25987 |
| AOT | 3 | 2 | reused | 8538 | 9136 | 2846 | 3045 |
| AOT | 4 | 3 | none | 19381 | 104600 | 4845 | 26150 |
| AOT | 4 | 3 | reused | 11992 | 11984 | 2998 | 2996 |
| AOT | 5 | 5 | none | 30670 | 147608 | 6134 | 29522 |
| AOT | 5 | 5 | reused | 19998 | 17576 | 4000 | 3515 |
| AOT | 10 | 11 | none | 90511 | 413081 | 9051 | 41308 |
| AOT | 10 | 11 | reused | 58053 | 44488 | 5805 | 4449 |
| AOT | 100 | 130 | none | 1383193 | 3666328 | 13832 | 36663 |
| AOT | 100 | 130 | reused | 805952 | 434733 | 8060 | 4347 |
| AOT | 1000 | 1305 | none | 36115426 | 41012688 | 36115 | 41013 |
| AOT | 1000 | 1305 | reused | 20271827 | 8536696 | 20272 | 8537 |
| JIT | 2 | 1 | none | 7442 | 60600 | 3721 | 30300 |
| JIT | 2 | 1 | reused | 3732 | 6088 | 1866 | 3044 |
| JIT | 3 | 2 | none | 10997 | 77680 | 3666 | 25893 |
| JIT | 3 | 2 | reused | 5891 | 8856 | 1964 | 2952 |
| JIT | 4 | 3 | none | 15442 | 104224 | 3861 | 26056 |
| JIT | 4 | 3 | reused | 8290 | 11608 | 2073 | 2902 |
| JIT | 5 | 5 | none | 25081 | 146992 | 5016 | 29398 |
| JIT | 5 | 5 | reused | 14138 | 16960 | 2828 | 3392 |
| JIT | 10 | 11 | none | 74793 | 411360 | 7479 | 41136 |
| JIT | 10 | 11 | reused | 40651 | 42768 | 4065 | 4277 |
| JIT | 100 | 130 | none | 1074318 | 3651880 | 10743 | 36519 |
| JIT | 100 | 130 | reused | 643447 | 420288 | 6434 | 4203 |
| JIT | 1000 | 1305 | none | 23073812 | 40861536 | 23074 | 40862 |
| JIT | 1000 | 1305 | reused | 13673375 | 8385376 | 13673 | 8385 |
