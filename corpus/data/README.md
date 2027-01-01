# Data corpus

The cases of STM's own diagram type `data`, which [docs/data-documents.md](../../docs/data-documents.md) describes.
mermaid.js has no such type, so a case has no oracle files. Each case is a `.data` file: a keyword line, `json`, `yaml`
or `toml`, then the document, with front matter before it where the case needs config.

| Case | What it holds |
|---|---|
| `json-shop` | A JSON object of 9 values in two branches, which draws whole |
| `json-orders` | A JSON shop whose list of 24 orders is cut with `…` |
| `json-response` | A JSON API response with an object, an array, each scalar and a `$ref` string |
| `json-paging` | A JSON catalog of 20 items, drawn at the focus `items`, which pages |
| `yaml-settings` | A YAML document with mappings, sequences, a null and a block of text longer than a row |
| `yaml-alias` | A YAML compose file with an anchor and two aliases of it |
| `yaml-documents` | A YAML stream of three Kubernetes manifests |
| `yaml-drill` | A YAML document whose animation drills from the root through a branch to its hours, and back up |
| `yaml-deep` | A YAML document with rows three indents deep, which open no further in place |
| `yaml-open` | A YAML document whose `data` block lists its open rows |
| `toml-levels` | A TOML document with `view: levels`, drawn one level at a time |
| `toml-package` | A TOML manifest with a table, dotted keys, an inline table, dates and an array of tables |

`DataCorpusTests` in `tests/SplashTheMusical.Tests/Data` reads each case, writes it back and draws it in both outputs.
