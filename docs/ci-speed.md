# CI speed

A pull request that changes what STM draws for a few cases should get its CI result in about 15 minutes. A pull
request that changes nothing STM draws should not wait on Chromium at all. Before #378 both took 45 to 90 minutes from
push to green, and the time grew with every corpus case.

This document records where the time went as of 2026-11-30, at `9396456c5`, and the changes in the order they pay off.
#378 made steps 1 to 5. [Results](#results) gives its measured times.

## Where the time goes

The numbers come from the jobs of 12 `ci.yml` runs between 2026-11-28 and 2026-11-30, read through the GitHub API.

| Job | Runner | Median run | Worst run | Median queue | Worst queue |
|---|---|---|---|---|---|
| `l4` (l4 and oracle freshness) | macOS | 24 min before #331, 34 to 44 min after | 44 min | 7 min | 29 min |
| `build (macos-latest)` | macOS | 11 min | 14 min | 7 min | 49 min |
| `build (windows-latest)` | Windows | 13 min | 13 min | 0 | 0 |
| `build (ubuntu-latest)` | Linux | 8 min | 9 min | 0 | 0 |
| `crash-fuzz` | Linux | 2.5 min | 3 min | 0 | 0 |
| `layered-budget` | Linux | 2 min | 2.4 min | 0 | 0 |
| `packages` | Linux | 1.6 min | 1.7 min | 0 | 0 |
| `benchmarks` (main only) | macOS | 54 min | 54 min | 23 min | 23 min |

The `l4` job is the critical path of every pull request. Its steps, from run 46455843018, the first with the
same-picture step of #331:

| Step | Minutes |
|---|---|
| Write STM's SVGs in both outputs (`StmSvgsTests`) | 2.0 |
| Rewrite the oracle output and write mermaid.js's SVGs (`facts.mjs`), only on a cache miss | 8 to 10 |
| Rasterize and score both SVGs of every case (`raster.mjs`) | 11.3 |
| Same-picture test (`same-picture.mjs`) | 16.8 |
| Oracle on STM's text (`facts.mjs` on `.artifacts/roundtrip`) | 7 to 11 |
| Everything else | about 3 |

Four facts explain these numbers.

1. Every Chromium script works through the corpus one case at a time. `openPage` in `tools/oracle/l4-page.mjs` and
   `openOracle` in `tools/oracle/oracle.mjs` each open one browser with one page, and `raster.mjs`, `same-picture.mjs`
   and `facts.mjs` await each case before the next. The macOS runner has 3 cores, and the scripts use one. The SSIM
   of `similarity` also runs in that page's JavaScript.
2. Most of the work redraws pictures that did not change. `raster.mjs` already caches mermaid.js's rasters: run
   46468911870 read 4,410 from the cache and drew 34. It still took 12 minutes, because STM's raster and the score of
   every case are redrawn. `same-picture.mjs` and the round trip cache nothing. STM's SVGs rarely change. Writing them at
   four merges of main gave these counts:

   | From | To | SVGs that differ |
   |---|---|---|
   | `1888e984b` (#317) | `3b91e1849` (#321) | 0 of 3,046 |
   | `3b91e1849` (#321) | `438e8030c` (#323) | 0 of 3,046 |
   | `438e8030c` (#323) | `9396456c5` (#355) | 43 of 3,089, all new flowchart cases |

3. The oracle cache is all or nothing. The key of the `oracle-key` step hashes every `corpus/**/*.mmd`, so a pull
   request that adds one case reruns mermaid.js on all 4,788. Every fuzz backfill pull request adds cases, and
   `fuzz-differential.yml` now opens one a day.
4. macOS runners are the scarce resource. GitHub's Free and Pro plans run at most 5 macOS jobs at once, and a pull request
   holds two of them for about 11 and 35 to 44 minutes. The repository ran 67 pull request runs and 29 main runs on
   2026-11-29. The queue times in the table above come from that, and they are often longer than the jobs.

All of `raster.mjs`, `same-picture.mjs` and the round trip grow linearly with the corpus. The corpus grew from 3,046 to
3,089 drawn cases in the three merges above, and the fuzz pipeline adds to it every day.

## Proposal

### 1. Cache each case's result by the hash of its inputs

This is the largest gain and the one that keeps CI flat as the corpus grows. A result is a pure function of its
inputs, so a result whose inputs are unchanged need not be computed again. `raster.mjs` already does this for
mermaid.js's raster with a `.key` file of `rasterKey` and the SVG's hash. The same pattern extends to every step:

| Step | Result | Key |
|---|---|---|
| `raster.mjs` | score, and STM's raster for `STM_RASTER_DIR` | `rasterKey`, mermaid.js's SVG hash, STM's SVG hash |
| `same-picture.mjs` | score | its `rasterKey`, the stylesheet SVG hash, the attribute SVG hash |
| Round trip | facts of the written text | the oracle key below, the written text's hash, the case name |
| `facts.mjs` | facts, boxes, dagre, ELK and SVG files of a case | the oracle key, the source's hash, the case name |

The oracle key is the hash of what `oracle-key` hashes today, without the corpus: `package-lock.json`, the oracle's
`.mjs` files and the fonts. The case name is in the key because `seedOf` seeds `Math.random` from it.

Cases stay in one `actions/cache` entry, saved from main as today and restored by prefix on a pull request. The
scheduled weekly run keeps skipping the cache, so a change to the runner's fonts still shows.

With this, a pull request like #355 draws 43 cases instead of 4,400 in each of the three steps, and the oracle runs only
on cases whose source changed. A pull request that changes the core's output for every case still pays the full cost,
which the next steps reduce.

The freshness check keeps its meaning: a reused facts file was written by the same mermaid.js, oracle scripts and fonts
from the same source.

### 2. Move the checks that do not depend on macOS to Linux

The same-picture test compares two of STM's outputs drawn on the same machine. The round trip already compares a
differing case with the oracle's facts of the original on the same runner, so that fonts do not fail it. Neither needs
the macOS fallback fonts that the committed boxes files name. A new Linux job can run both, with no queue and 4 cores.
The `l4` job then keeps only the oracle freshness check and the L4 scores, which `corpus/l4` and the boxes files tie
to macOS.

A Linux run may score a few emoji or CJK cases differently in the same-picture test, so
`tools/oracle/same-picture-exceptions.txt` may need different lines. That has to be measured before the move.

### 3. Draw on every core

`openPage` and `openOracle` can open one page per core in the same browser, and the scripts can run cases through a
pool of pages. Each case already writes its own files, and `facts.mjs` seeds each case from its name, so the order does
not change the output. The logs and `scores.txt` need sorting by case. This helps the runs the cache cannot: a mermaid
bump, a change to STM's text measurement, and the weekly scheduled run. Expect 2 to 3 times on a 3-core runner.

### 4. Build STM once and pass its SVGs as an artifact

The `l4` job installs .NET and builds the conformance project in Debug to write STM's SVGs and text. A Linux job can
write them once and upload them, and the macOS job then needs only Node. This is the artifact hand-off of the original
idea, applied to STM's output rather than to each type. It saves about 2 minutes of macOS time per run, and it needs a
check that the Linux SVGs equal the macOS ones. CI already requires the JIT and AOT hashes to match on each OS, but no
job compares them across operating systems.

### 5. Trim the build matrix

`dotnet format --verify-no-changes` gives the same answer on every OS and takes about 2 minutes on each. The ILC probe
publish only proves that ILC refuses reflection, which does not depend on the OS. Both can run on Linux only. That
saves about 3 minutes of each macOS and Windows build.

### 6. Shard by diagram type only if cold runs stay too slow

Splitting the corpus into one job per type, with each job uploading its results and a final job downloading them to
compare, makes a cold run faster. It does not help the common pull request once step 1 is in place, because those
cases are cached. On macOS it hurts: 35 jobs would compete for the same 5 runners, and each pays about 2 to 3 minutes
of setup. If a cold run is still too slow after steps 1 and 3, the corpus can be split into 2 or 3 shards balanced by
case count. Flowchart alone is 935 of 4,788 cases. The per-type files that already exist, `corpus/l4/<type>.txt`, make
each shard's output easy to merge.

## Expected result

| | macOS minutes per pull request | `l4` wall time, nothing redrawn | `l4` wall time, every case redrawn |
|---|---|---|---|
| Today | about 50 | 34 to 44 min | about 55 min |
| After steps 1, 2, 4 and 5 | about 15 | about 5 min | about 30 min |
| After step 3 as well | about 15 | about 5 min | about 12 to 15 min |

These are estimates from the step timings above, not measurements.

## Results

#378 made steps 1 to 5, with two changes to the proposal.

- The same-picture test stays on macOS, in the `l4` job. On Linux six unicode ER cases scored over the floor and one
  other case under it, so `same-picture-exceptions.txt` would differ from what `mise run same-picture` gives on a
  developer's Mac. With its cache it costs seconds on a warm run.
- The pooled pages first gave 37 state cases other facts than the serial run. mermaid's `generateId` numbers ids with
  a count that runs across the page, so a state diagram's last concurrent region was named by the cases drawn before
  it. The oracle now restarts that count with each case's seed. 38 state cases got new region ids, and 22 L1 entries of
  the state ledger no longer differ.

Times of the `l4` job's steps on CI's macOS runner, in minutes:

| Step | Before | Every case redrawn (run 46521932366) | Nothing redrawn (run 46531464825) |
|---|---|---|---|
| Oracle on the corpus | 8 to 10, or skipped on an exact cache hit | 3.0 | 0.3 |
| Raster and score | 11 to 12 | 2.7, with STM's rasters reused | 0.2 |
| Same-picture test | 17 | 5.8 | 0.1 |
| Whole `l4` job | 34 to 44 | 12.7 | 1.3 |

The oracle round trip moved to the Linux `oracle-roundtrip` job, which took 6.4 minutes cold and 2.9 warm, against 7 to
11 minutes of macOS time before. The warm run reused 4,831 oracle results, 4,481 mermaid.js rasters, 3,110 STM scores
and 3,110 same-picture scores from a 114 MB cache. Run 46531464825 took 15 minutes from push to green, of which 7.7
minutes were the `l4` job's wait for a macOS runner.

On a developer's machine with 11 cores, `facts.mjs` wrote the whole corpus in 77 seconds, and the serial script took
about 10 minutes for it on CI.

## The macOS queue

After #378 the macOS runners were still the bottleneck of pull request CI. On 2026-12-03 at 23:52 UTC, 3 macOS jobs
were running and 49 were queued. Each pull request queued four macOS jobs: `build (macos-latest)` of 5 to 15 minutes,
`budget (AOT)` and `budget (JIT)` of 6 to 12 minutes each, and `l4` of about 3 minutes with its cache. Pull requests of
diagram types edit the same lists, so each merge makes the others conflict, and their next push went to the back of a
macOS queue of 2 hours.

So a pull request now queues one macOS job:

- Its `build` job runs on Linux and Windows only. A push to main, the weekly run and a dispatched run still build on
  macOS.
- Its `budget` job runs only with the `benchmarks` label, as the `benchmarks` job does.
- The `l4 (linux)` job runs the `l4` job's checks on Linux against Linux files: `corpus/l4-linux` and
  `tools/oracle/same-picture-exceptions-linux.txt`. The 51 cases whose boxes files name a macOS fallback font keep their
  committed files there through `ORACLE_KEEP_FALLBACK_CASES`. The macOS `l4` job starts on a pull request only once
  `l4 (linux)` passes, and stays the full check against the macOS oracle.

The cost is a second set of L4 outcomes and same-picture exceptions. A pull request that changes what STM draws commits
`corpus/l4/<type>.txt`, which `mise run raster` writes on a Mac, and `corpus/l4-linux/<type>.txt`, which comes from the
`oracle-corpus-linux` artifact of the `l4 (linux)` job. Section 2's concern holds: on Linux some unicode cases score
differently in the same-picture test, so the Linux list is its own file and the macOS list still matches
`mise run same-picture` on a Mac.

## Not covered

The `benchmarks` job takes 54 minutes of a macOS runner on each push to main. #319 already limited it to main, the
weekly schedule and labelled pull requests. Running it only on the schedule, or after a burst of merges settles, would
free a macOS runner for pull requests.

`fuzz-differential.yml` takes 50 to 90 minutes of a macOS runner each night. It runs at 03:43 UTC and does not compete
with daytime pull requests today.
