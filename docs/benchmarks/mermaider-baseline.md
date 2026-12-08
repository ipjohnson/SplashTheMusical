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
| AOT | architecture-large | render | 1305 | 560904.7 | 456388 | 429.81 | 349.72 |
| AOT | architecture-medium | render | 280 | 240605.8 | 203356 | 859.31 | 726.27 |
| AOT | architecture-small | render | 50 | 26160.8 | 48112 | 523.22 | 962.24 |
| AOT | block-large | render | 564 | 265831.4 | 214889 | 471.33 | 381.01 |
| AOT | block-medium | render | 220 | 146712.0 | 159211 | 666.87 | 723.69 |
| AOT | block-small | render | 36 | 60637.5 | 80422 | 1684.37 | 2233.94 |
| AOT | c4-large | render | 2178 | 452449.2 | 408121 | 207.74 | 187.38 |
| AOT | c4-medium | render | 351 | 88602.7 | 109931 | 252.43 | 313.19 |
| AOT | c4-small | render | 49 | 42637.8 | 67442 | 870.16 | 1376.37 |
| AOT | class-medium | render | 272 | 93368.8 | 118775 | 343.27 | 436.67 |
| AOT | class-small | render | 53 | 93225.9 | 112885 | 1758.98 | 2129.91 |
| AOT | er-large | render | 585 | 347095.7 | 688001 | 593.33 | 1176.07 |
| AOT | er-medium | render | 330 | 196845.2 | 386056 | 596.50 | 1169.87 |
| AOT | er-small | render | 35 | 69562.5 | 85043 | 1987.50 | 2429.80 |
| AOT | flowchart-large | parse | 951 | 96952.6 | 56298 | 101.95 | 59.20 |
| AOT | flowchart-large | render | 951 | 2298223.2 | 928192 | 2416.64 | 976.02 |
| AOT | flowchart-medium | parse | 336 | 16813.3 | 11975 | 50.04 | 35.64 |
| AOT | flowchart-medium | render | 336 | 185288.9 | 180515 | 551.46 | 537.25 |
| AOT | flowchart-small | parse | 33 | 7347.8 | 5789 | 222.66 | 175.42 |
| AOT | flowchart-small | render | 33 | 92934.8 | 129325 | 2816.20 | 3918.94 |
| AOT | gantt-large | render | 1547 | 336044.0 | 253879 | 217.22 | 164.11 |
| AOT | gantt-medium | render | 422 | 130108.9 | 124842 | 308.32 | 295.83 |
| AOT | gantt-small | render | 109 | 31934.5 | 50579 | 292.98 | 464.03 |
| AOT | git-large | render | 987 | 272562.8 | 257916 | 276.15 | 261.31 |
| AOT | git-medium | render | 467 | 101153.7 | 101832 | 216.60 | 218.06 |
| AOT | git-small | render | 90 | 75740.0 | 75548 | 841.56 | 839.42 |
| AOT | kanban-large | render | 809 | 465436.1 | 345134 | 575.32 | 426.62 |
| AOT | kanban-medium | render | 77 | 88958.1 | 77288 | 1155.30 | 1003.74 |
| AOT | kanban-small | render | 32 | 59526.3 | 73793 | 1860.20 | 2306.03 |
| AOT | mindmap-large | render | 950 | 476317.8 | 410890 | 501.39 | 432.52 |
| AOT | mindmap-medium | render | 130 | 80636.4 | 91320 | 620.28 | 702.46 |
| AOT | mindmap-small | render | 26 | 34133.2 | 59023 | 1312.82 | 2270.12 |
| AOT | packet-large | render | 690 | 279766.8 | 257144 | 405.46 | 372.67 |
| AOT | packet-medium | render | 115 | 50378.5 | 70447 | 438.07 | 612.58 |
| AOT | packet-small | render | 18 | 40673.1 | 61420 | 2259.62 | 3412.22 |
| AOT | pie-large | render | 449 | 380165.8 | 260538 | 846.69 | 580.26 |
| AOT | pie-medium | render | 90 | 78883.7 | 88149 | 876.49 | 979.43 |
| AOT | pie-small | render | 23 | 22881.4 | 47287 | 994.84 | 2055.96 |
| AOT | quadrant-chart-large | render | 723 | 135097.3 | 141517 | 186.86 | 195.74 |
| AOT | quadrant-chart-medium | render | 88 | 34749.3 | 55671 | 394.88 | 632.62 |
| AOT | quadrant-chart-small | render | 31 | 39414.7 | 61823 | 1271.44 | 1994.29 |
| AOT | radar-large | render | 389 | 57906.5 | 77130 | 148.86 | 198.28 |
| AOT | radar-medium | render | 183 | 89682.7 | 85340 | 490.07 | 466.34 |
| AOT | radar-small | render | 59 | 57394.9 | 75343 | 972.79 | 1277.00 |
| AOT | requirement-large | render | 1566 | 674889.7 | 629108 | 430.96 | 401.73 |
| AOT | requirement-medium | render | 494 | 207834.5 | 192396 | 420.72 | 389.47 |
| AOT | sankey-large | render | 1262 | 244283.0 | 267218 | 193.57 | 211.74 |
| AOT | sankey-medium | render | 227 | 46485.1 | 77166 | 204.78 | 339.94 |
| AOT | sankey-small | render | 110 | 76530.0 | 93444 | 695.73 | 849.49 |
| AOT | sequence-large | render | 1084 | 290453.1 | 279523 | 267.95 | 257.86 |
| AOT | sequence-medium | render | 247 | 171335.3 | 153944 | 693.67 | 623.26 |
| AOT | sequence-small | render | 84 | 102391.8 | 105571 | 1218.95 | 1256.80 |
| AOT | state-large | parse | 689 | 10463.8 | 20184 | 15.19 | 29.29 |
| AOT | state-large | render | 689 | 158046.3 | 236894 | 229.39 | 343.82 |
| AOT | state-medium | parse | 339 | 3539.6 | 4578 | 10.44 | 13.50 |
| AOT | state-small | parse | 63 | 1738.0 | 2881 | 27.59 | 45.73 |
| AOT | state-small | render | 63 | 42558.8 | 80677 | 675.54 | 1280.59 |
| AOT | timeline-large | render | 942 | 245295.1 | 234144 | 260.40 | 248.56 |
| AOT | timeline-medium | render | 463 | 190692.5 | 206882 | 411.86 | 446.83 |
| AOT | timeline-small | render | 77 | 106535.7 | 109090 | 1383.58 | 1416.75 |
| AOT | treeView-large | render | 491 | 103417.1 | 115116 | 210.63 | 234.45 |
| AOT | treeView-medium | render | 119 | 61797.5 | 81150 | 519.31 | 681.93 |
| AOT | treeView-small | render | 32 | 28889.9 | 51075 | 902.81 | 1596.09 |
| AOT | treemap-large | render | 762 | 183476.6 | 202439 | 240.78 | 265.67 |
| AOT | treemap-medium | render | 405 | 85837.2 | 112748 | 211.94 | 278.39 |
| AOT | treemap-small | render | 147 | 118456.6 | 138209 | 805.83 | 940.20 |
| AOT | user-journey-large | render | 885 | 341891.7 | 296254 | 386.32 | 334.75 |
| AOT | user-journey-medium | render | 493 | 224687.8 | 205814 | 455.76 | 417.47 |
| AOT | user-journey-small | render | 116 | 26824.2 | 50435 | 231.24 | 434.78 |
| AOT | venn-medium | render | 251 | 57576.8 | 77958 | 229.39 | 310.59 |
| AOT | venn-small | render | 76 | 32309.2 | 56425 | 425.12 | 742.43 |
| AOT | xychart-large | render | 707 | 192637.6 | 182003 | 272.47 | 257.43 |
| AOT | xychart-medium | render | 434 | 83457.5 | 102316 | 192.30 | 235.75 |
| AOT | xychart-small | render | 76 | 90816.8 | 92391 | 1194.96 | 1215.67 |
| JIT | architecture-large | render | 1305 | 553604.6 | 452303 | 424.22 | 346.59 |
| JIT | architecture-medium | render | 280 | 213422.1 | 201630 | 762.22 | 720.11 |
| JIT | architecture-small | render | 50 | 21902.5 | 47748 | 438.05 | 954.96 |
| JIT | block-large | render | 564 | 217361.3 | 209123 | 385.39 | 370.79 |
| JIT | block-medium | render | 220 | 148247.2 | 156600 | 673.85 | 711.82 |
| JIT | block-small | render | 36 | 57230.5 | 79279 | 1589.74 | 2202.19 |
| JIT | c4-large | render | 2178 | 419742.9 | 408004 | 192.72 | 187.33 |
| JIT | c4-medium | render | 351 | 96803.7 | 109334 | 275.79 | 311.49 |
| JIT | c4-small | render | 49 | 38720.4 | 66908 | 790.21 | 1365.47 |
| JIT | class-medium | render | 272 | 131412.4 | 116945 | 483.13 | 429.94 |
| JIT | class-small | render | 53 | 158326.5 | 110440 | 2987.29 | 2083.77 |
| JIT | er-large | render | 585 | 346196.1 | 690668 | 591.79 | 1180.63 |
| JIT | er-medium | render | 330 | 263237.3 | 388812 | 797.69 | 1178.22 |
| JIT | er-small | render | 35 | 69100.3 | 84696 | 1974.29 | 2419.89 |
| JIT | flowchart-large | parse | 951 | 101278.6 | 56265 | 106.50 | 59.16 |
| JIT | flowchart-large | render | 951 | 2854560.2 | 929027 | 3001.64 | 976.89 |
| JIT | flowchart-medium | parse | 336 | 14893.1 | 11982 | 44.32 | 35.66 |
| JIT | flowchart-medium | render | 336 | 265393.1 | 177862 | 789.86 | 529.35 |
| JIT | flowchart-small | parse | 33 | 6400.0 | 5784 | 193.94 | 175.27 |
| JIT | flowchart-small | render | 33 | 150512.0 | 126574 | 4560.97 | 3835.58 |
| JIT | gantt-large | render | 1547 | 264562.0 | 254964 | 171.02 | 164.81 |
| JIT | gantt-medium | render | 422 | 108029.0 | 124976 | 255.99 | 296.15 |
| JIT | gantt-small | render | 109 | 19057.6 | 50141 | 174.84 | 460.01 |
| JIT | git-large | render | 987 | 293143.3 | 256252 | 297.00 | 259.63 |
| JIT | git-medium | render | 467 | 76732.3 | 101070 | 164.31 | 216.42 |
| JIT | git-small | render | 90 | 63508.6 | 75293 | 705.65 | 836.59 |
| JIT | kanban-large | render | 809 | 398499.7 | 345974 | 492.58 | 427.66 |
| JIT | kanban-medium | render | 77 | 68123.8 | 77159 | 884.72 | 1002.06 |
| JIT | kanban-small | render | 32 | 63051.8 | 73449 | 1970.37 | 2295.28 |
| JIT | mindmap-large | render | 950 | 362378.8 | 407605 | 381.45 | 429.06 |
| JIT | mindmap-medium | render | 130 | 77632.0 | 90580 | 597.17 | 696.77 |
| JIT | mindmap-small | render | 26 | 37090.0 | 58655 | 1426.54 | 2255.96 |
| JIT | packet-large | render | 690 | 224579.9 | 256633 | 325.48 | 371.93 |
| JIT | packet-medium | render | 115 | 44526.0 | 70069 | 387.18 | 609.30 |
| JIT | packet-small | render | 18 | 56927.4 | 61208 | 3162.63 | 3400.44 |
| JIT | pie-large | render | 449 | 334773.6 | 262352 | 745.60 | 584.30 |
| JIT | pie-medium | render | 90 | 59173.3 | 88436 | 657.48 | 982.62 |
| JIT | pie-small | render | 23 | 19030.1 | 46965 | 827.39 | 2041.96 |
| JIT | quadrant-chart-large | render | 723 | 111555.8 | 141686 | 154.30 | 195.97 |
| JIT | quadrant-chart-medium | render | 88 | 24011.3 | 55312 | 272.86 | 628.55 |
| JIT | quadrant-chart-small | render | 31 | 28659.9 | 61503 | 924.51 | 1983.97 |
| JIT | radar-large | render | 389 | 44410.2 | 76903 | 114.16 | 197.69 |
| JIT | radar-medium | render | 183 | 64696.2 | 85314 | 353.53 | 466.20 |
| JIT | radar-small | render | 59 | 53878.7 | 75104 | 913.20 | 1272.95 |
| JIT | requirement-large | render | 1566 | 634084.1 | 621258 | 404.91 | 396.72 |
| JIT | requirement-medium | render | 494 | 193197.6 | 190884 | 391.09 | 386.40 |
| JIT | sankey-large | render | 1262 | 214096.8 | 267582 | 169.65 | 212.03 |
| JIT | sankey-medium | render | 227 | 44462.4 | 76268 | 195.87 | 335.98 |
| JIT | sankey-small | render | 110 | 72998.3 | 93054 | 663.62 | 845.95 |
| JIT | sequence-large | render | 1084 | 328085.5 | 277460 | 302.66 | 255.96 |
| JIT | sequence-medium | render | 247 | 131879.5 | 153050 | 533.92 | 619.64 |
| JIT | sequence-small | render | 84 | 68376.3 | 104217 | 814.00 | 1240.68 |
| JIT | state-large | parse | 689 | 9292.4 | 20184 | 13.49 | 29.29 |
| JIT | state-large | render | 689 | 213989.3 | 230931 | 310.58 | 335.17 |
| JIT | state-medium | parse | 339 | 3109.9 | 4578 | 9.17 | 13.50 |
| JIT | state-small | parse | 63 | 1484.8 | 2881 | 23.57 | 45.73 |
| JIT | state-small | render | 63 | 43116.3 | 79377 | 684.39 | 1259.95 |
| JIT | timeline-large | render | 942 | 224502.4 | 234312 | 238.33 | 248.74 |
| JIT | timeline-medium | render | 463 | 163238.9 | 206759 | 352.57 | 446.56 |
| JIT | timeline-small | render | 77 | 79705.6 | 108680 | 1035.14 | 1411.43 |
| JIT | treeView-large | render | 491 | 77641.1 | 115204 | 158.13 | 234.63 |
| JIT | treeView-medium | render | 119 | 55914.0 | 80942 | 469.87 | 680.18 |
| JIT | treeView-small | render | 32 | 20415.7 | 50622 | 637.99 | 1581.94 |
| JIT | treemap-large | render | 762 | 183018.7 | 199675 | 240.18 | 262.04 |
| JIT | treemap-medium | render | 405 | 67447.4 | 111589 | 166.54 | 275.53 |
| JIT | treemap-small | render | 147 | 88736.8 | 136868 | 603.65 | 931.07 |
| JIT | user-journey-large | render | 885 | 252344.7 | 295987 | 285.14 | 334.45 |
| JIT | user-journey-medium | render | 493 | 177868.3 | 205924 | 360.79 | 417.70 |
| JIT | user-journey-small | render | 116 | 16570.5 | 50022 | 142.85 | 431.22 |
| JIT | venn-medium | render | 251 | 46239.6 | 77053 | 184.22 | 306.98 |
| JIT | venn-small | render | 76 | 24575.4 | 55841 | 323.36 | 734.75 |
| JIT | xychart-large | render | 707 | 170815.6 | 182472 | 241.61 | 258.09 |
| JIT | xychart-medium | render | 434 | 64329.6 | 102264 | 148.22 | 235.63 |
| JIT | xychart-small | render | 76 | 69883.4 | 92264 | 919.52 | 1214.00 |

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

## Cases Mermaider draws unlike STM

Mermaider's drawing of these is not functionally equivalent to STM's, for the reason given, so they have no `render` row. `docs/benchmarks/own-budget.txt` holds STM's render of them instead. Parsing is the same, so their `parse` rows stay.

- class-large (`class/e2e-class-diagram-nightly-check-handdrawn-hd-should-render-nested-namespaces-with-dot-notation`): look handDrawn
- requirement-small (`requirement/e2e-requirement-nightly-check-requirements-and-elements-with-and-without-information-handdrawn-look`): look handDrawn
- state-medium (`state/e2e-state-diagram-v2-nightly-check-clickable-state-with-tooltip-handdrawn-look`): look handDrawn
- venn-large (`venn/e2e-venn-nightly-check-handdrawn-18-should-render-a-handdrawn-venn-with-custom-styles-and-text-nodes`): look handDrawn
