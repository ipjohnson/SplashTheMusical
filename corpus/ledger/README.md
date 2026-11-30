# Parity ledgers

Each `<type>.txt` lists the corpus cases of one diagram type where STM differs from mermaid.js, one level per line.
Section 7 of [the parity plan](../../docs/mermaid-parity-plan.md) describes the rules. `LedgerTests` in
`tests/SplashTheMusical.Conformance` enforces them, and it needs no Node.

- A case that fails a level and is not listed fails the test.
- A listed case and level that no longer fails fails the test, so a ledger cannot go stale.

No file records the count of `bug` entries. `docs/parity/<type>.md` counts them from the type's ledger, so branches that
change different types change different files.

## Format

Lines are separated by LF. A line that starts with `#` is a comment. A line without a tab starts a category:

| Line | Category |
|---|---|
| `bug #N` or `bug owner/repo#N` | A bug, tracked by the issue |
| `by-design` | STM differs on purpose |
| `out-of-scope` | STM does not support it |

Every other line is an entry under the category above it: the case's path below its type folder without `.mmd`, a tab,
and the level it fails, `L0`, `L1`, `L2` or `L3`.

```text
bug #13
docs-pie-001	L0
by-design
e2e-pie-004	L2
```

## Rewriting

```bash
STM_WRITE_LEDGER='#13' dotnet run --project tests/SplashTheMusical.Conformance -- --treenode-filter "/*/*/LedgerTests/*"
```

This rewrites every ledger to list exactly the current differences. A listed entry keeps its category, and a new one goes
under `bug` with the issue the variable names. A comment below a category line moves to just below that line, and is
dropped when its category has no entry left. Review the diff before committing it.

## Differential fuzz finds

`.github/workflows/fuzz-differential.yml` adds the finds of a daily run as `fuzz-*` cases with `tools/fuzz/add-finds.sh`,
which lists each new difference under `bug #286`. #286, "Differential fuzz finds not yet in the corpus", is the umbrella
issue of the differences nobody has sorted by cause yet. The workflow opens one pull request from `fuzz/main` with them,
and while it is open a later run adds its finds to that pull request.

`LedgerTests` passes on the pull request, but a test that does not read the ledgers can fail on a new case, such as
`DetectionTests` or `InfoTests`, which holds every info case to L2. Fix such a cause on the branch, or delete the case
there and say why in the pull request. Merge the pull request once its checks pass, so the cases hold STM to what
mermaid.js does. Then move the entries out of
`bug #286`, one type at a time:

1. Group the type's entries under `bug #286` by cause. The pull request's report gives each find's source and the facts
   that differ.
2. Fix a cause when the fix is small. `LedgerTests` then fails on its entries, and you delete them.
3. For each remaining cause, open an issue, or reuse the open one of that cause, and move its entries by hand from
   `bug #286` to a `bug #N` category of the same ledger. `LedgerTests` checks only that each difference is listed, so
   moving an entry between categories keeps it passing.

#325 to #329 are the issues per type that sorted the first 192 finds this way. #286 stays open while a ledger lists an
entry under it.
