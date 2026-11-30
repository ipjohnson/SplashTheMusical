# Parity of flowchart

STM, as `stm`, against mermaid.js 12.3.0 on the flowchart cases of `corpus/`. `mise run parity` writes
this file, and `ParityReportTests` in `tests/SplashTheMusical.Conformance` fails when it is out of date.
[The README](README.md) describes the columns.

| Type | Cases | Refused by mermaid.js | L0 | L1 | L2 | L3 | L4 | bug | by-design | out-of-scope |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| flowchart | 935 | 28 | 98.5% (921 of 935) | 95.8% (879 of 918) | 98.1% (901 of 918) | 25.5% (234 of 918) | 20.6% (189 of 918) | 754 | 0 | 0 |
