# The research corpus

The cases the research in [../README.md](../README.md) draws and measures. `mise run research-corpus` writes this
folder from `corpus/`, and that README gives its rules, its split and its licences under "The corpus".

| File | Holds |
|---|---|
| `cases/<type>/<name>.mmd` | A case's source, a copy of `corpus/<type>/<name>.mmd` |
| `cases/<type>/<name>.declared.json` | A graph case's declared graph: direction, nodes in source order, groups and edges |
| `manifest.tsv` | Each case's origin, split, size, features, reason, licence, licence file, source and SHA-256 |
| `judged.txt` | The cases of the owner's picks of 2026-12-23, which are chosen first and stay in the working part |
| `SOURCE.txt` | The mermaid tag the `docs`, `e2e` and `parser` cases come from, with mermaid's MIT licence |
| `third-party/<owner>/<repo>` | The licence file of each repository a `gh` or `ms` case comes from, and its NOTICE |

Only `judged.txt` is edited by hand.
