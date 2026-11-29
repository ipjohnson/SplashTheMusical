# Parity of flowchart

STM, as `stm`, against mermaid.js 12.3.0 on the flowchart cases of `corpus/`. `mise run parity` writes
this file, and `ParityReportTests` in `tests/SplashTheMusical.Conformance` fails when it is out of date.
[The README](README.md) describes the columns.

| Type | Cases | Refused by mermaid.js | L0 | L1 | L2 | L3 | L4 | bug | by-design | out-of-scope |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| flowchart | 892 | 17 | 100.0% (892 of 892) | 99.5% (871 of 875) | 100.0% (875 of 875) | 25.6% (224 of 875) | 20.6% (180 of 875) | 655 | 0 | 0 |
