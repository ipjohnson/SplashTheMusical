# Site

The documentation site, built with VitePress and published to GitHub Pages by `.github/workflows/site.yml`.

```bash
mise run site-dev        # serve the site at http://localhost:5173/SplashTheMusical/
mise run site-build      # build it into site/.vitepress/dist
mise run site-playground # publish STM for the browser into site/public/playground
mise run site-snapshot   # add a snapshot of the local L4 rasters to site/public/data
```

`scripts/prepare.mjs` writes `parity.md` before each build. `tools/site/parity.mjs` builds it from the README and the
per-type reports `mise run parity` writes to `.artifacts/parity`, and adds their rows up in a totals row. No committed
file holds the reports. `mise run site-build` and `mise run site-dev` run `mise run parity` when the folder is missing,
so run it again after a change to see the current rates, and the site workflow runs it before each build. The compare section has one page per file of `corpus/l4`.

## Playground

`playground.md` is a page where a visitor types a source and STM and mermaid.js each draw it. STM runs in the browser:
`wasm/SplashTheMusical.Playground.csproj` is a `browser-wasm` project that exports `Playground.Render` to JavaScript,
and `scripts/playground.mjs` publishes it and copies its `_framework` folder to `public/playground`, which git ignores.
`mise run site-build` and the site workflow run the script before each build, and `mise run site-dev` runs it when the
folder is missing. The project needs no workload.

`public/playground/worker.js` loads STM in a worker, so a long render does not block the page, and the page stops a
render that takes over 10 seconds and starts the worker again. `Playground.vue` in the theme is the page.
`PlaygroundSvg.vue` shows each drawing in a shadow root and sizes it from its `viewBox`, so the two renderers' ids and
stylesheets stay apart and drawings of one `viewBox` cover each other in the overlay.

mermaid.js is the `mermaid` package of `package.json`, pinned to the oracle's version. `tools/site/playground.test.mjs`
fails when the two differ, and `tools/upstream/bump.sh` moves both. The script also copies the oracle's Liberation Sans
to `public/playground/fonts`. The page loads it and draws both renderers' text in it, as the oracle's page does,
because STM's width tables are that font's.

The page's address holds the source: `#z=` is the source deflated and base64url encoded, `#s=` is it without
compression, and `#case=<hash>` reads a source of the comparison data, which a comparison case's "Open in the
playground" button links to. "Report a difference" opens the comparison issue form with the case `playground`, which
`tools/site/label-issue.mjs` gives no type label because it names no corpus case.

## Comparison data

The comparison section reads the data `tools/site/snapshot.mjs` writes. The site workflow keeps it in the ref
`refs/site-data`, which is not a branch, so a clone of the repository does not fetch it. On each push to main, CI's
`l4` job uploads the rasters and scores as the `comparison` artifact. The site workflow adds them to the data as a
snapshot, pushes the ref, copies the data to `public/data` and deploys the site. CI runs on main can finish out of order, so the
workflow builds the site from main's latest commit and leaves out a snapshot of a commit older than the newest one.

| File | Holds |
|---|---|
| `snapshots.json` | One entry per snapshot: its id, commit, date, mermaid.js version and per type the outcome counts and mean score |
| `history/<type>.json` | The threshold of the type and per case its entries. A case gets an entry when its images, source, score or outcome change |
| `images/<hh>/<sha256>.png` | Each raster once, by the SHA-256 of its bytes |
| `sources/<hh>/<sha256>.txt` | Each case source once, by the SHA-256 of its bytes |
| `issues.json` | The open comparison issues per case, written at deploy time |

An entry holds `snapshot`, `outcome`, `score`, `oracle`, `stm` and `source`, the last three as hashes. A case that
leaves the corpus gets one entry with `removed`.
