# Parity of requirement

STM, as `stm`, against mermaid.js 12.3.0 on the requirement cases of `corpus/`. `mise run parity` writes
this file, and `ParityReportTests` in `tests/SplashTheMusical.Conformance` fails when it is out of date.
[The README](README.md) describes the columns.

| Type | Cases | Refused by mermaid.js | L0 | L1 | L2 | L3 | L4 | bug | by-design | out-of-scope |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| requirement | 191 | 10 | 99.5% (190 of 191) | 99.5% (181 of 182) | 99.5% (181 of 182) | 18.7% (34 of 182) | 2.2% (4 of 182) | 151 | 0 | 0 |
