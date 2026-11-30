#!/usr/bin/env bash
# The two steps with which .github/workflows/fuzz-differential.yml turns a run's finds into a pull request.
#
#   tools/fuzz/pull-request.sh prepare <finds folder> <report.md> <out folder>
#   tools/fuzz/pull-request.sh publish <out folder>
#
# prepare runs in a job that can only read. When a pull request from BRANCH into BASE is open, it starts from that pull
# request's head, so a run adds its finds to the open pull request. Otherwise it starts from HEAD. It runs
# tools/fuzz/add-finds.sh with ISSUE, commits the result, and writes to the out folder the commit as changes.bundle,
# the pull request's number and head when one is open, and body.md. When the finds add no case it writes no bundle.
#
# publish runs in the job that may write. It pushes the commit to BRANCH, then comments on the open pull request with
# body.md or opens one with it. A push to an open pull request is a fast-forward, so it fails when the branch moved
# after prepare read it. With DISPATCH_CI=true, which the workflow sets when it pushes with GITHUB_TOKEN, it also starts
# ci.yml on BRANCH, because GitHub starts no workflow for a push or a pull request of GITHUB_TOKEN.
#
# Both read REPO, such as ipjohnson/SplashTheMusical, BRANCH, BASE, and RUN_URL, and gh reads GH_TOKEN.
set -Eeuo pipefail
trap 'echo "pull-request failed at tools/fuzz/pull-request.sh:$LINENO: $BASH_COMMAND" >&2' ERR

title="Add differential fuzz finds to the corpus"
summary="${GITHUB_STEP_SUMMARY:-/dev/null}"

prepare() {
	local finds report out pr="" parent=""
	finds="$(cd "$1" && pwd)"
	report="$(cd "$(dirname "$2")" && pwd)/$(basename "$2")"
	mkdir -p "$3"
	out="$(cd "$3" && pwd)"
	rm -f "$out/changes.bundle" "$out/pr" "$out/parent" "$out/body.md"

	local open start
	open="$(gh pr list --repo "$REPO" --head "$BRANCH" --base "$BASE" --state open \
		--json number,headRefOid --jq '.[] | "\(.number) \(.headRefOid)"')"
	read -r pr parent <<<"$open" || true
	if [ -n "$pr" ]; then
		echo "pull request #$pr from $BRANCH is open, so the finds are added to its head $parent"
		git fetch --no-tags --quiet origin "$parent"
		start="$parent"
	else
		start="$(git rev-parse HEAD)"
	fi
	git switch --quiet --force-create fuzz-pull-request "$start"

	bash tools/fuzz/add-finds.sh "$finds" "${ISSUE:-#286}"
	git add -A corpus docs
	if git diff --cached --quiet; then
		echo "The finds add no case to the corpus." | tee -a "$summary"
		return 0
	fi
	local added
	added="$(git diff --cached --name-only --diff-filter=A -- 'corpus/*.mmd' | wc -l | tr -d ' ')"
	added="$added $([ "$added" -eq 1 ] && echo case || echo cases)"
	git -c user.name="github-actions[bot]" -c user.email="41898282+github-actions[bot]@users.noreply.github.com" \
		commit --quiet -m "Add $added from differential fuzzing to the corpus" -m "From $RUN_URL."
	git bundle create "$out/changes.bundle" fuzz-pull-request "^$start"
	echo "$pr" >"$out/pr"
	echo "$parent" >"$out/parent"

	{
		echo "Adds $added from the differential fuzz [run]($RUN_URL) to the corpus with \`tools/fuzz/add-finds.sh\`."
		echo "Each new difference is listed under \`bug ${ISSUE:-#286}\` in its type's ledger, and \`docs/parity\`, \`corpus/l4\`,"
		echo "the corpus README counts and the layered layout reports are rewritten."
		echo
		echo "A test that does not read the ledgers can fail on a new case, such as \`DetectionTests\`, a type's test that"
		echo "holds every case to a level, as \`InfoTests\` does, or \`ElkInputTests\`. Fix the cause on this branch, list the"
		echo "case where that test allows it, or delete the case and say why in a comment."
		echo "[corpus/ledger/README.md](corpus/ledger/README.md#differential-fuzz-finds) says how the entries under"
		echo "\`bug ${ISSUE:-#286}\` move to an issue per cause."
		echo
		cat "$report"
	} >"$out/body.md"
	# GitHub refuses a pull request body or comment over 65,536 characters.
	if [ "$(wc -c <"$out/body.md")" -gt 60000 ]; then
		head -c 60000 "$out/body.md" >"$out/body-cut.md"
		printf '\n\n---\nThe report is cut here. The fuzz-differential artifact of %s has all of it.\n' "$RUN_URL" >>"$out/body-cut.md"
		mv "$out/body-cut.md" "$out/body.md"
	fi
	echo "committed $added on top of $start"
}

publish() {
	local out pr parent head url
	out="$(cd "$1" && pwd)"
	pr="$(cat "$out/pr")"
	parent="$(cat "$out/parent")"
	if [ -n "$parent" ]; then
		git fetch --no-tags --quiet origin "$parent"
	fi
	git fetch --no-tags --quiet "$out/changes.bundle" fuzz-pull-request
	head="$(git rev-parse FETCH_HEAD)"

	if [ -n "$pr" ]; then
		git push --quiet origin "$head:refs/heads/$BRANCH"
		gh pr comment "$pr" --repo "$REPO" --body-file "$out/body.md" >/dev/null
		url="$(gh pr view "$pr" --repo "$REPO" --json url --jq .url)"
		echo "## Differential fuzz: added the finds to $url" >>"$summary"
	else
		# No pull request is open from the branch, so a branch left by a closed one is replaced.
		git push --quiet --force origin "$head:refs/heads/$BRANCH"
		if ! url="$(gh pr create --repo "$REPO" --base "$BASE" --head "$BRANCH" --title "$title" --body-file "$out/body.md")"; then
			{
				echo "## Differential fuzz: the pull request could not be opened"
				echo
				echo "The finds are on the branch \`$BRANCH\`. Open the pull request by hand, or turn on"
				echo "\"Allow GitHub Actions to create and approve pull requests\" or set the secret FUZZ_PR_TOKEN."
			} >>"$summary"
			echo "gh pr create failed; the finds are on the branch $BRANCH" >&2
			return 1
		fi
		echo "## Differential fuzz: opened $url" >>"$summary"
	fi
	echo "$url"

	if [ "${DISPATCH_CI:-false}" = true ]; then
		gh workflow run ci.yml --repo "$REPO" --ref "$BRANCH"
		echo "Started CI on \`$BRANCH\` with a workflow_dispatch event." >>"$summary"
	fi
}

# The whole script is read before prepare switches branches, which can change this file.
case "${1:-}" in
prepare) [ $# -eq 4 ] && { prepare "$2" "$3" "$4"; exit; } ;;
publish) [ $# -eq 2 ] && { publish "$2"; exit; } ;;
esac
echo "usage: tools/fuzz/pull-request.sh prepare <finds folder> <report.md> <out folder> | publish <out folder>" >&2
exit 2
