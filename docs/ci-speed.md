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
| `benchmarks` (schedule, dispatch and label) | macOS | 54 min | 54 min | 23 min | 23 min |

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

## Not covered

The `benchmarks` job took 80 to 90 minutes of a macOS runner on each push to main in December 2026. On 6 December the
`l4` job of main's run waited more than two and a half hours for a macOS runner behind the pull requests' jobs, and
main's later pushes were cancelled while they waited. It now runs only on the weekly schedule, on `workflow_dispatch`
and on a pull request with the `benchmarks` label. The `budget` job holds every pull request's rows meanwhile.

`fuzz-differential.yml` runs 5 shards of the diagram types for about 3 hours each, 2 at a time on macOS runners, so a
run takes about 9 hours and leaves pull requests 3 of the 5 macOS runners. Its cron was 03:41 UTC, and from 5 to 8
December 2026 GitHub created the scheduled runs between 12:34 and 14:52 UTC instead, when they held all 5 runners and
every pull request's macOS jobs queued behind them. The cron is now 00:00 UTC, 7pm in New York, so a run that starts
as late still starts in the night there.

The `crash-fuzz` job of the table above left `ci.yml`, because new seeds on main found crashes the push did not cause.
`fuzz-crash.yml` runs the crash fuzzer at 01:17 UTC on 8 Linux runners.

## The gate job

Every job of `ci.yml` used to start at once, and the `build` and `budget` matrices ran with `fail-fast: false`. A pull
request that did not compile, failed a unit test or was not formatted still held its macOS and Windows runners for the
whole run, and the agents' next push ran it all again. 19 of the 21 failed pull request runs among the last 100, read on
2026-12-08, had their jobs listed. `build (ubuntu-latest)` failed in 8 of them, and the `budget` jobs alone spent 378
macOS minutes across the 19.

The `gate` job now builds, tests, checks the formatting and writes STM's SVGs on Linux, and every other job needs it.
The `stm-svg` job became its last steps. The matrices fail fast. A pull request that fails the gate holds no macOS or
Windows runner. A green pull request's `l4` job starts after the gate's build, test and formatting check, about 6
minutes later than it started after `stm-svg`. A run with failures in both the gate and `l4` now shows the second only
after the first is fixed.

## The committed L4 outcomes

The `l4` job used to fail when any file under `corpus/` differed after `raster.mjs`, whether a case got better or worse.
Most pull requests that change rendering rewrite a `corpus/l4/<type>.txt`, so such a pull request went stale whenever
another one merged, and one whose author did not run `mise run raster` failed once on every change. Each failure cost
another macOS run.

The oracle output under `corpus/` is still checked as strictly as before, because it depends only on the pinned
mermaid.js and the case. `corpus/l4` is compared with `tools/oracle/l4-compare.mjs` instead, and a pull request fails
only when a case is worse than its committed outcome. main owns `corpus/l4`: when a run on main finds it stale, the
`l4-records` job commits the rewritten files to main. A pull request
may still commit `corpus/l4` from `mise run raster`. The
[oracle README](../tools/oracle/README.md#the-committed-outcomes-and-mains-pull-request) describes the comparison and
the records commit.


## The swim-death-rattle-dazzle job

The `swim-death-rattle-dazzle` job runs `tools/swim/run.sh`, which installs InauguralSwim.Tool, transpiles
`src/SplashTheMusical.Layout/DeathRattleDazzle`, the engine of `layout: dread`, and its probe, and runs the probe with
node, dart and java. It runs on Linux after the gate, and no job needs it, so it is on no other job's path. On a
developer's Mac on 2026-12-17 the script took 3.2 minutes for the engine the name picked then: 1.2 to build swim, 1 for `swim check`, 0.6
for `swim build`, and 0.4 for tsc and the three targets. Since 2026-12-21 it restores the tool from NuGet in place of
the build of swim.

## The swim-mockup job

The `swim-mockup` job runs `tools/swim/mockup.sh`, which installs InauguralSwim.Tool, runs `swim check` on
`tools/swim/mockup.swim.json`, writes its TypeScript with `swim build`, compiles it with tsc, and renders the mockup
corpus with node. It runs on Linux after the gate, and no job needs it, so it is on no other job's path. On a
developer's Mac on 2026-12-23, with NuGet's and npm's caches warm, `swim build` of the layout project and the core took
68 seconds, tsc 2 and node 1.

## The transpiled-packages, transpiled-svg and cli-compare jobs

The `transpiled-packages` job runs `tools/packages/transpiled.sh`, which writes the npm and pub packages with
`swim build` and checks them with tsc, `dart analyze`, `npm pack` and `dart pub publish --dry-run`. The
`transpiled-svg` job downloads the packages it uploads and runs `tools/packages/transpiled-svg.sh`, which builds the
tests to write .NET's lines and renders the app probe through each package in both outputs. Both run on Linux, and no
other job needs them, so they are on no other job's path. On a developer's Mac on 2026-12-21, with NuGet's and npm's
caches warm and the tests built, the two scripts together took 1.6 minutes.

The two `cli-compare` jobs download the same packages, and each runs one part of `tools/packages/cli-compare.sh
--no-png`. The script was a step of `transpiled-svg` until 2027-01-01, when that job reached its limit of 30 minutes on
slow runners. GitHub's Linux runners have two speeds, and in the runs of that day the script's 246 cases and the checks
of the command line took this long:

| Part of the script | Fast runner, run 53096815884 | Slow runner, run 53089993989 |
|---|---|---|
| Install the tarballs and build .NET's `stm` | 42 s | 49 s |
| The checks of the command line, one after another on one processor | 101 s | 144 s |
| The cases, in batches of four | 841 s | 1,302 s |

Starting the npm `stm` was most of it. On a developer's Mac `render --bundle` took 1.29 s in node and 0.32 s in .NET,
and an animated case starts each `stm` six times. Half of node's time was `SchemeColor.Luminance` for the looks' chart
colours, because `JsMath.Pow` does its fused multiply-adds with BigInt in JavaScript. These changes followed:

- `SchemeColor` reads a channel's share of the luminance from a table, which takes the npm `stm` to 0.66 s.
- A worker per processor takes the next case as soon as it has none, where a batch waited for its slowest case. The
  checks of the command line run beside the cases.
- `--part 1/2` and `--part 2/2` split the cases over two jobs. Every second case goes to each part, so like cases spread
  over both. The parts together are every case, each once. When the jobs near 15 minutes, add a part to the matrix.

Node's compile cache took at most 4% off a start, so the script does not use it.

## The viewer-web job

The `viewer-web` job downloads the packages of `transpiled-packages` and runs `viewers/web/test.sh`, which builds the
npm packages `splash-the-musical-editor` and `splash-the-musical-viewer` and their sample page, builds the tests to write .NET's SVGs of the page's
diagrams with `WebViewerSvgsTests`, and runs the Chromium test. It runs on Linux, and no other job needs it, so it is
on no other job's path. On a developer's Mac on 2026-12-21, with NuGet's and npm's caches warm and the tests built, the
script took 14 seconds.

## The editor-web job

The `editor-web` job downloads the packages of `transpiled-packages` and runs `viewers/editor-web/test.sh`, which builds
the npm package `splash-the-musical-editor`, measures the bytes it adds to a page with esbuild, and runs its tests in
node. It needs no .NET and no browser. It runs on Linux, and no other job needs it, so it is on no other job's path. On
a developer's Mac on 2026-12-22, with npm's cache warm, the script took 16 seconds.

## The mermaid-mockup job

The `mermaid-mockup` job downloads the packages of `transpiled-packages` and runs `tools/mermaid-mockup/test.sh`, which
builds the npm package `splash-the-musical-mermaid`, builds the tests to write .NET's SVGs with
`MermaidMockupSvgsTests`, and draws each case in the oracle's mermaid.js in Chromium. It runs on Linux, and no other job
needs it, so it is on no other job's path. On a developer's Mac on 2026-12-24, with NuGet's and npm's caches warm, the
script took 1.7 minutes when it built the tests and 37 seconds when they were built.

## The swim-stm job

The `swim-stm` job runs `tools/swim/report.sh`, which builds InauguralSwim at the head of its main and runs `swim check`
on `tools/swim/stm.swim.json`, the layout project and the core. It reports what swim refuses and exits 0, so it fails no
pull request. It runs on Linux after the gate, and no job needs it, so it is on no other job's path. Once `swim check`
reports no problem, it also runs `swim build`, tsc and `dart analyze`, which add time.
