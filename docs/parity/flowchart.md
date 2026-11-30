# Parity of flowchart

STM, as `stm`, against mermaid.js 12.3.0 on the flowchart cases of `corpus/`. `mise run parity` writes
this file, and `ParityReportTests` in `tests/SplashTheMusical.Conformance` fails when it is out of date.
[The README](README.md) describes the columns.

| Type | Cases | Refused by mermaid.js | L0 | L1 | L2 | L3 | L4 | bug | by-design | out-of-scope |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| flowchart | 935 | 28 | 98.8% (924 of 935) | 96.1% (882 of 918) | 98.5% (904 of 918) | 25.8% (237 of 918) | 20.9% (192 of 918) | 742 | 0 | 0 |
