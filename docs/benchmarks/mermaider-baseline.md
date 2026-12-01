# Mermaider baseline

The time and allocation of the Mermaider package on the benchmark set in `corpus/benchmarks/cases.txt`. STM's budget is to be
no slower and to allocate no more than these numbers. Section 6 of [the parity plan](../mermaid-parity-plan.md) sets it.
Written by `mise run bench-mermaider`.

Mermaider's public API has two entry points. `parse` is `MermaidRenderer.Parse`. `render` is `MermaidRenderer.RenderSvg`,
which parses, lays out and renders, so it is the budget for STM's parse, layout and render together. `Parse` handles only the
graph types, so the other types have no `parse` row. `ns` is the mean time per call and `Bytes` the bytes allocated per call.
The per-character columns divide them by `Chars`, the length of the source.

| Property | Value |
|---|---|
| Package | Mermaider 0.18.0 |
| Date | 2026-12-01 |
| Machine | Apple M1 (Virtual), 3 logical cores |
| OS | macOS 26.7.2 (osx-arm64) |
| Runtime | .NET 10.0.15 |
| BenchmarkDotNet | 0.15.8 |
| Jobs | JIT: 60 warmup, AOT: 3 warmup, and 10 measured iterations, of about 100 ms each |

## Results

| Job | Case | Stage | Chars | ns | Bytes | ns/char | Bytes/char |
|---|---|---|---:|---:|---:|---:|---:|
| AOT | architecture-large | render | 1305 | 625649.5 | 456436 | 479.42 | 349.76 |
| AOT | architecture-medium | render | 280 | 271853.9 | 203356 | 970.91 | 726.27 |
| AOT | architecture-small | render | 50 | 25951.9 | 48113 | 519.04 | 962.26 |
| AOT | block-large | render | 564 | 224785.2 | 214898 | 398.56 | 381.02 |
| AOT | block-medium | render | 220 | 200653.0 | 159210 | 912.06 | 723.68 |
| AOT | block-small | render | 36 | 61239.3 | 80423 | 1701.09 | 2233.97 |
| AOT | c4-large | render | 2178 | 475777.2 | 408112 | 218.45 | 187.38 |
| AOT | c4-medium | render | 351 | 90885.1 | 109926 | 258.93 | 313.18 |
| AOT | c4-small | render | 49 | 48536.7 | 67444 | 990.55 | 1376.41 |
| AOT | class-large | render | 663 | 709527.5 | 356295 | 1070.18 | 537.40 |
| AOT | class-medium | render | 272 | 95494.1 | 118779 | 351.08 | 436.69 |
| AOT | class-small | render | 53 | 80076.2 | 112889 | 1510.87 | 2129.98 |
| AOT | er-large | render | 585 | 373182.2 | 687960 | 637.92 | 1176.00 |
| AOT | er-medium | render | 330 | 194141.4 | 386054 | 588.31 | 1169.86 |
| AOT | er-small | render | 35 | 57612.9 | 85042 | 1646.08 | 2429.77 |
| AOT | flowchart-large | parse | 951 | 90069.1 | 56296 | 94.71 | 59.20 |
| AOT | flowchart-large | render | 951 | 1929168.2 | 928026 | 2028.57 | 975.84 |
| AOT | flowchart-medium | parse | 336 | 16138.8 | 11976 | 48.03 | 35.64 |
| AOT | flowchart-medium | render | 336 | 166409.1 | 180511 | 495.27 | 537.24 |
| AOT | flowchart-small | parse | 33 | 7304.3 | 5789 | 221.34 | 175.42 |
| AOT | flowchart-small | render | 33 | 134290.5 | 129334 | 4069.41 | 3919.21 |
| AOT | gantt-large | render | 1547 | 332009.7 | 253882 | 214.62 | 164.11 |
| AOT | gantt-medium | render | 422 | 137036.3 | 124841 | 324.73 | 295.83 |
| AOT | gantt-small | render | 109 | 29189.1 | 50579 | 267.79 | 464.03 |
| AOT | git-large | render | 987 | 410982.9 | 257949 | 416.40 | 261.35 |
| AOT | git-medium | render | 467 | 93057.2 | 101833 | 199.27 | 218.06 |
| AOT | git-small | render | 90 | 56679.9 | 75552 | 629.78 | 839.47 |
| AOT | kanban-large | render | 809 | 384488.4 | 345134 | 475.26 | 426.62 |
| AOT | kanban-medium | render | 77 | 75084.6 | 77284 | 975.13 | 1003.69 |
| AOT | kanban-small | render | 32 | 89863.7 | 73795 | 2808.24 | 2306.09 |
| AOT | mindmap-large | render | 950 | 667796.8 | 410894 | 702.94 | 432.52 |
| AOT | mindmap-medium | render | 130 | 104622.7 | 91323 | 804.79 | 702.48 |
| AOT | mindmap-small | render | 26 | 49632.2 | 59026 | 1908.93 | 2270.23 |
| AOT | packet-large | render | 690 | 277577.1 | 257153 | 402.29 | 372.69 |
| AOT | packet-medium | render | 115 | 54724.7 | 70449 | 475.87 | 612.60 |
| AOT | packet-small | render | 18 | 39820.4 | 61420 | 2212.25 | 3412.22 |
| AOT | pie-large | render | 449 | 303919.2 | 260523 | 676.88 | 580.23 |
| AOT | pie-medium | render | 90 | 81681.8 | 88154 | 907.58 | 979.49 |
| AOT | pie-small | render | 23 | 24754.7 | 47288 | 1076.29 | 2056.00 |
| AOT | quadrant-chart-large | render | 723 | 142644.8 | 141515 | 197.30 | 195.73 |
| AOT | quadrant-chart-medium | render | 88 | 37671.9 | 55672 | 428.09 | 632.64 |
| AOT | quadrant-chart-small | render | 31 | 64651.5 | 61826 | 2085.53 | 1994.39 |
| AOT | radar-large | render | 389 | 70490.3 | 77132 | 181.21 | 198.28 |
| AOT | radar-medium | render | 183 | 89775.8 | 85344 | 490.58 | 466.36 |
| AOT | radar-small | render | 59 | 73923.1 | 75345 | 1252.93 | 1277.03 |
| AOT | requirement-large | render | 1566 | 742456.5 | 629157 | 474.11 | 401.76 |
| AOT | requirement-medium | render | 494 | 220755.3 | 192406 | 446.87 | 389.49 |
| AOT | requirement-small | render | 323 | 134391.3 | 140338 | 416.07 | 434.48 |
| AOT | sankey-large | render | 1262 | 333037.7 | 267223 | 263.90 | 211.75 |
| AOT | sankey-medium | render | 227 | 57584.0 | 77167 | 253.67 | 339.94 |
| AOT | sankey-small | render | 110 | 95616.1 | 93453 | 869.24 | 849.57 |
| AOT | sequence-large | render | 1084 | 362630.9 | 279554 | 334.53 | 257.89 |
| AOT | sequence-medium | render | 247 | 168561.2 | 153938 | 682.43 | 623.23 |
| AOT | sequence-small | render | 84 | 112673.3 | 105580 | 1341.35 | 1256.90 |
| AOT | state-large | parse | 689 | 17615.3 | 20184 | 25.57 | 29.29 |
| AOT | state-large | render | 689 | 317867.5 | 236914 | 461.35 | 343.85 |
| AOT | state-medium | parse | 339 | 5759.2 | 4578 | 16.99 | 13.50 |
| AOT | state-medium | render | 339 | 72827.9 | 82365 | 214.83 | 242.96 |
| AOT | state-small | parse | 63 | 4040.7 | 2881 | 64.14 | 45.73 |
| AOT | state-small | render | 63 | 68117.2 | 80677 | 1081.23 | 1280.59 |
| AOT | timeline-large | render | 942 | 301591.6 | 234148 | 320.16 | 248.56 |
| AOT | timeline-medium | render | 463 | 258375.2 | 206886 | 558.05 | 446.84 |
| AOT | timeline-small | render | 77 | 99437.8 | 109091 | 1291.40 | 1416.77 |
| AOT | treeView-large | render | 491 | 145719.2 | 115114 | 296.78 | 234.45 |
| AOT | treeView-medium | render | 119 | 74065.4 | 81153 | 622.40 | 681.96 |
| AOT | treeView-small | render | 32 | 33502.4 | 51075 | 1046.95 | 1596.09 |
| AOT | treemap-large | render | 762 | 220142.7 | 202432 | 288.90 | 265.66 |
| AOT | treemap-medium | render | 405 | 109137.7 | 112748 | 269.48 | 278.39 |
| AOT | treemap-small | render | 147 | 137604.0 | 138212 | 936.08 | 940.22 |
| AOT | user-journey-large | render | 885 | 358159.1 | 296253 | 404.70 | 334.75 |
| AOT | user-journey-medium | render | 493 | 257695.3 | 205818 | 522.71 | 417.48 |
| AOT | user-journey-small | render | 116 | 30965.3 | 50436 | 266.94 | 434.79 |
| AOT | venn-large | render | 534 | 46512.6 | 60411 | 87.10 | 113.13 |
| AOT | venn-medium | render | 251 | 73562.8 | 77959 | 293.08 | 310.59 |
| AOT | venn-small | render | 76 | 39656.4 | 56427 | 521.79 | 742.46 |
| AOT | xychart-large | render | 707 | 266637.4 | 182007 | 377.14 | 257.44 |
| AOT | xychart-medium | render | 434 | 114444.4 | 102319 | 263.70 | 235.76 |
| AOT | xychart-small | render | 76 | 128800.3 | 92393 | 1694.74 | 1215.70 |
| JIT | architecture-large | render | 1305 | 558696.7 | 451999 | 428.12 | 346.36 |
| JIT | architecture-medium | render | 280 | 487030.0 | 204321 | 1739.39 | 729.72 |
| JIT | architecture-small | render | 50 | 17944.5 | 47749 | 358.89 | 954.98 |
| JIT | block-large | render | 564 | 194634.6 | 209123 | 345.10 | 370.79 |
| JIT | block-medium | render | 220 | 162608.0 | 156603 | 739.13 | 711.83 |
| JIT | block-small | render | 36 | 50268.9 | 79191 | 1396.36 | 2199.75 |
| JIT | c4-large | render | 2178 | 369293.9 | 408028 | 169.56 | 187.34 |
| JIT | c4-medium | render | 351 | 90444.0 | 109323 | 257.68 | 311.46 |
| JIT | c4-small | render | 49 | 45748.3 | 67207 | 933.64 | 1371.57 |
| JIT | class-large | render | 663 | 996438.9 | 353123 | 1502.92 | 532.61 |
| JIT | class-medium | render | 272 | 127020.2 | 117036 | 466.99 | 430.28 |
| JIT | class-small | render | 53 | 132593.2 | 110795 | 2501.76 | 2090.47 |
| JIT | er-large | render | 585 | 415672.4 | 691121 | 710.55 | 1181.40 |
| JIT | er-medium | render | 330 | 222532.1 | 388310 | 674.34 | 1176.70 |
| JIT | er-small | render | 35 | 85979.6 | 84465 | 2456.56 | 2413.29 |
| JIT | flowchart-large | parse | 951 | 76373.8 | 56271 | 80.31 | 59.17 |
| JIT | flowchart-large | render | 951 | 2072869.5 | 925745 | 2179.67 | 973.44 |
| JIT | flowchart-medium | parse | 336 | 15780.0 | 11982 | 46.96 | 35.66 |
| JIT | flowchart-medium | render | 336 | 160440.3 | 177441 | 477.50 | 528.10 |
| JIT | flowchart-small | parse | 33 | 5212.2 | 5784 | 157.95 | 175.27 |
| JIT | flowchart-small | render | 33 | 191388.4 | 126990 | 5799.65 | 3848.18 |
| JIT | gantt-large | render | 1547 | 243486.4 | 254844 | 157.39 | 164.73 |
| JIT | gantt-medium | render | 422 | 209961.5 | 125112 | 497.54 | 296.47 |
| JIT | gantt-small | render | 109 | 21788.6 | 50141 | 199.90 | 460.01 |
| JIT | git-large | render | 987 | 303156.3 | 256258 | 307.15 | 259.63 |
| JIT | git-medium | render | 467 | 63935.0 | 101068 | 136.91 | 216.42 |
| JIT | git-small | render | 90 | 42511.3 | 74891 | 472.35 | 832.12 |
| JIT | kanban-large | render | 809 | 480542.5 | 345956 | 594.00 | 427.63 |
| JIT | kanban-medium | render | 77 | 76195.5 | 76917 | 989.55 | 998.92 |
| JIT | kanban-small | render | 32 | 78025.5 | 73451 | 2438.30 | 2295.34 |
| JIT | mindmap-large | render | 950 | 661618.9 | 407509 | 696.44 | 428.96 |
| JIT | mindmap-medium | render | 130 | 81389.0 | 90983 | 626.07 | 699.87 |
| JIT | mindmap-small | render | 26 | 45438.5 | 58772 | 1747.63 | 2260.46 |
| JIT | packet-large | render | 690 | 252006.6 | 256651 | 365.23 | 371.96 |
| JIT | packet-medium | render | 115 | 41709.5 | 70074 | 362.69 | 609.34 |
| JIT | packet-small | render | 18 | 31600.0 | 61000 | 1755.55 | 3388.89 |
| JIT | pie-large | render | 449 | 348318.4 | 261640 | 775.76 | 582.72 |
| JIT | pie-medium | render | 90 | 97913.7 | 87776 | 1087.93 | 975.29 |
| JIT | pie-small | render | 23 | 17275.4 | 46853 | 751.11 | 2037.09 |
| JIT | quadrant-chart-large | render | 723 | 109919.6 | 141692 | 152.03 | 195.98 |
| JIT | quadrant-chart-medium | render | 88 | 28337.5 | 55311 | 322.02 | 628.53 |
| JIT | quadrant-chart-small | render | 31 | 39441.5 | 61505 | 1272.31 | 1984.03 |
| JIT | radar-large | render | 389 | 56091.2 | 76883 | 144.19 | 197.64 |
| JIT | radar-medium | render | 183 | 66260.0 | 85159 | 362.08 | 465.35 |
| JIT | radar-small | render | 59 | 51807.5 | 75106 | 878.09 | 1272.98 |
| JIT | requirement-large | render | 1566 | 660512.7 | 621376 | 421.78 | 396.79 |
| JIT | requirement-medium | render | 494 | 300507.7 | 190436 | 608.32 | 385.50 |
| JIT | requirement-small | render | 323 | 191217.5 | 139353 | 592.00 | 431.43 |
| JIT | sankey-large | render | 1262 | 221626.5 | 267594 | 175.62 | 212.04 |
| JIT | sankey-medium | render | 227 | 49679.6 | 76341 | 218.85 | 336.30 |
| JIT | sankey-small | render | 110 | 58781.6 | 92932 | 534.38 | 844.84 |
| JIT | sequence-large | render | 1084 | 318118.9 | 277256 | 293.47 | 255.77 |
| JIT | sequence-medium | render | 247 | 179632.2 | 152991 | 727.26 | 619.40 |
| JIT | sequence-small | render | 84 | 129923.0 | 104463 | 1546.70 | 1243.61 |
| JIT | state-large | parse | 689 | 12532.4 | 20184 | 18.19 | 29.29 |
| JIT | state-large | render | 689 | 733290.5 | 231434 | 1064.28 | 335.90 |
| JIT | state-medium | parse | 339 | 4132.3 | 4578 | 12.19 | 13.50 |
| JIT | state-medium | render | 339 | 78424.4 | 80891 | 231.34 | 238.62 |
| JIT | state-small | parse | 63 | 1923.6 | 2881 | 30.53 | 45.73 |
| JIT | state-small | render | 63 | 50550.7 | 80794 | 802.39 | 1282.44 |
| JIT | timeline-large | render | 942 | 261498.4 | 235198 | 277.60 | 249.68 |
| JIT | timeline-medium | render | 463 | 308389.2 | 206886 | 666.07 | 446.84 |
| JIT | timeline-small | render | 77 | 85948.6 | 108447 | 1116.22 | 1408.40 |
| JIT | treeView-large | render | 491 | 96253.1 | 115208 | 196.03 | 234.64 |
| JIT | treeView-medium | render | 119 | 55690.6 | 80936 | 467.99 | 680.13 |
| JIT | treeView-small | render | 32 | 23655.3 | 50622 | 739.23 | 1581.94 |
| JIT | treemap-large | render | 762 | 198414.3 | 199688 | 260.39 | 262.06 |
| JIT | treemap-medium | render | 405 | 103976.2 | 111674 | 256.73 | 275.74 |
| JIT | treemap-small | render | 147 | 113065.5 | 136868 | 769.15 | 931.07 |
| JIT | user-journey-large | render | 885 | 351823.9 | 296217 | 397.54 | 334.71 |
| JIT | user-journey-medium | render | 493 | 228021.2 | 205926 | 462.52 | 417.70 |
| JIT | user-journey-small | render | 116 | 26849.3 | 50022 | 231.46 | 431.22 |
| JIT | venn-large | render | 534 | 28755.2 | 59839 | 53.85 | 112.06 |
| JIT | venn-medium | render | 251 | 58398.1 | 77054 | 232.66 | 306.99 |
| JIT | venn-small | render | 76 | 27645.3 | 55844 | 363.75 | 734.79 |
| JIT | xychart-large | render | 707 | 212355.2 | 182487 | 300.36 | 258.11 |
| JIT | xychart-medium | render | 434 | 112575.7 | 102268 | 259.39 | 235.64 |
| JIT | xychart-small | render | 76 | 96395.9 | 92264 | 1268.37 | 1214.00 |

## Cases Mermaider does not render

Mermaider throws on these, so they have no baseline.

- agentflow-small (`agentflow/parser-agentflow-empty-metadata-001`)
- agentflow-medium (`agentflow/parser-agentflow-comments-013`)
- agentflow-large (`agentflow/e2e-agentflow-visual-check-11-redirect-cross-boundary-edges-to-the-collapsed-parent`)
- cynefin-small (`cynefin/parser-cynefin-integration-011`)
- cynefin-medium (`cynefin/parser-cynefin-integration-008`)
- cynefin-large (`cynefin/e2e-cynefin-pr-check-should-render-cynefin-with-many-items-per-domain`)
- eventmodeling-small (`eventmodeling/docs-eventmodeling-010`)
- eventmodeling-medium (`eventmodeling/parser-eventmodeling-010`)
- eventmodeling-large (`eventmodeling/docs-eventmodeling-005`)
- info-small (`info/parser-info-001`)
- info-medium (`info/parser-langium-info-001`)
- info-large (`info/e2e-state-diagram-v2-nightly-check-v2-should-render-a-simple-info`)
- ishikawa-small (`ishikawa/parser-ishikawa-003`)
- ishikawa-medium (`ishikawa/e2e-ishikawa-pr-check-9-should-render-with-custom-diagrampadding`)
- ishikawa-large (`ishikawa/e2e-ishikawa-pr-check-13-should-render-a-very-deep-nested-diagram`)
- railroad-small (`railroad/parser-pegdiagram-009`)
- railroad-medium (`railroad/parser-pegdiagram-011`)
- railroad-large (`railroad/e2e-railroad-pr-check-ir-optional-and-repetition-operators`)
- swimlanes-small (`swimlanes/parser-swimlanesdiagram-003`)
- swimlanes-medium (`swimlanes/e2e-swimlanes-pr-check-16-intake-cycle-lr`)
- swimlanes-large (`swimlanes/e2e-swimlanes-pr-check-5-car-fun-sales-wide-tb`)
- usecase-small (`usecase/parser-usecase-014`)
- usecase-medium (`usecase/docs-usecase-014`)
- usecase-large (`usecase/e2e-usecase-pr-check-themed-elements-dark-theme`)
- wardley-small (`wardley/docs-wardley-002`)
- wardley-medium (`wardley/docs-wardley-015`)
- wardley-large (`wardley/docs-wardley-019`)
- zenuml-small (`zenuml/mermaider-zenuml-divider`)
- zenuml-medium (`zenuml/mermaider-zenuml-else-if`)
- zenuml-large (`zenuml/docs-zenuml-008`)
