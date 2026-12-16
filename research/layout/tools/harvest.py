"""Finds public flowcharts on GitHub with code search, fetches the files and writes each distinct flowchart once.

  python -I harvest.py <out-dir> [max-queries]

The out-dir gets hits.tsv (repo, path, ref), flowchart/<hash>.mmd and index.tsv (hash, repo, path, ref, fence), and
licenses.tsv (repo, spdx). Search goes through `gh api`, which holds the token. Files come from raw.githubusercontent.com.
"""
import concurrent.futures
import hashlib
import json
import os
import re
import subprocess
import sys
import time
import urllib.parse
import urllib.request

out = sys.argv[1]
max_queries = int(sys.argv[2]) if len(sys.argv) > 2 else 10**9
os.makedirs(os.path.join(out, "flowchart"), exist_ok=True)

HEADERS = ["flowchart TD", "flowchart LR", "flowchart TB", "graph TD", "graph LR", "graph TB"]
SIZES = ["size:<1500", "size:1500..4000", "size:4000..12000", "size:>12000"]
queries = []
for h in HEADERS:
	for s in SIZES:
		queries.append(f'"{h}" language:Markdown {s}')
for h in HEADERS:
	queries.append(f'"{h}" extension:mmd')
queries.append('flowchart extension:mermaid')
queries.append('graph extension:mermaid')
queries = queries[:max_queries]


def gh(path):
	for attempt in range(6):
		r = subprocess.run(["gh", "api", "-H", "Accept: application/vnd.github+json", path], capture_output=True, text=True)
		if r.returncode == 0:
			return json.loads(r.stdout)
		msg = (r.stderr or r.stdout)[:200].replace("\n", " ")
		if "rate limit" in msg.lower() or "secondary" in msg.lower() or "abuse" in msg.lower():
			time.sleep(30 + 30 * attempt)
			continue
		if "422" in msg or "Cannot access beyond" in msg:
			return None
		print("gh failed:", path[:90], msg, flush=True)
		time.sleep(10)
	return None


hits = {}
hits_path = os.path.join(out, "hits.tsv")
if os.path.exists(hits_path):
	for line in open(hits_path, encoding="utf-8"):
		p = line.rstrip("\n").split("\t")
		if len(p) == 3:
			hits[(p[0], p[1])] = p[2]
else:
	for qi, q in enumerate(queries):
		got = 0
		for page in range(1, 11):
			data = gh("search/code?per_page=100&page=%d&q=%s" % (page, urllib.parse.quote(q)))
			time.sleep(6.6)
			if not data or not data.get("items"):
				break
			for item in data["items"]:
				m = re.match(r"https://github\.com/[^/]+/[^/]+/blob/([^/]+)/", item.get("html_url", ""))
				if not m:
					continue
				key = (item["repository"]["full_name"], item["path"])
				if key not in hits:
					hits[key] = m.group(1)
					got += 1
			if len(data["items"]) < 100:
				break
		print(f"query {qi + 1}/{len(queries)} {q!r}: {got} new, {len(hits)} files", flush=True)
	with open(hits_path, "w", encoding="utf-8") as f:
		for (repo, path), ref in hits.items():
			f.write(f"{repo}\t{path}\t{ref}\n")

FENCE = re.compile(r"^(\s*)(```+|~~~+|:::)\s*mermaid\b.*$", re.I)


def dedent(body):
	lines = [l.rstrip() for l in body.replace("\r\n", "\n").replace("\r", "\n").split("\n")]
	while lines and not lines[0]:
		lines.pop(0)
	while lines and not lines[-1]:
		lines.pop()
	indents = [len(l) - len(l.lstrip(" \t")) for l in lines if l]
	cut = min(indents) if indents else 0
	return "\n".join(l[cut:] for l in lines) + "\n"


def fences(text):
	lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
	blocks = []
	i = 0
	while i < len(lines):
		m = FENCE.match(lines[i])
		if not m:
			i += 1
			continue
		mark = m.group(2)
		body = []
		j = i + 1
		while j < len(lines):
			t = lines[j].strip()
			if (mark == ":::" and t == ":::") or (mark != ":::" and t.startswith(mark[:3]) and set(t) == {mark[0]}):
				break
			body.append(lines[j])
			j += 1
		blocks.append(dedent("\n".join(body)))
		i = j + 1
	return blocks


def header(text):
	lines = text.split("\n")
	i = 0
	if lines and lines[0].strip() == "---":
		i = 1
		while i < len(lines) and lines[i].strip() != "---":
			i += 1
		i += 1
	for line in lines[i:]:
		t = line.strip()
		if not t or t.startswith("%%"):
			continue
		return t
	return ""


def fetch(item):
	(repo, path), ref = item
	url = "https://raw.githubusercontent.com/%s/%s/%s" % (repo, urllib.parse.quote(ref), urllib.parse.quote(path))
	try:
		req = urllib.request.Request(url, headers={"User-Agent": "diagram-survey"})
		with urllib.request.urlopen(req, timeout=30) as r:
			raw = r.read(2_000_000)
		text = raw.decode("utf-8", errors="replace")
	except Exception:
		return repo, path, ref, None
	low = path.lower()
	blocks = [dedent(text)] if low.endswith((".mmd", ".mermaid")) else fences(text)
	keep = []
	for n, b in enumerate(blocks):
		if re.match(r"^(flowchart|graph)\b", header(b)) and len(b) < 200_000:
			keep.append((n, b))
	return repo, path, ref, keep


seen = set()
files = fetched = failed = 0
with open(os.path.join(out, "index.tsv"), "w", encoding="utf-8") as index:
	with concurrent.futures.ThreadPoolExecutor(max_workers=12) as pool:
		for repo, path, ref, keep in pool.map(fetch, list(hits.items())):
			fetched += 1
			if keep is None:
				failed += 1
				continue
			for n, body in keep:
				h = hashlib.sha256(body.encode("utf-8")).hexdigest()[:20]
				if h in seen:
					continue
				seen.add(h)
				with open(os.path.join(out, "flowchart", h + ".mmd"), "w", encoding="utf-8") as f:
					f.write(body)
				index.write(f"{h}\t{repo}\t{path}\t{ref}\t{n}\n")
				files += 1
			if fetched % 500 == 0:
				print(f"fetched {fetched}/{len(hits)} files, {files} distinct flowcharts, {failed} failed", flush=True)
print(f"fetched {fetched} files, {files} distinct flowcharts, {failed} failed", flush=True)

repos = sorted({line.split("\t")[1] for line in open(os.path.join(out, "index.tsv"), encoding="utf-8")})
print(f"{len(repos)} repositories", flush=True)
with open(os.path.join(out, "licenses.tsv"), "w", encoding="utf-8") as f:
	for n, repo in enumerate(repos[:3500]):
		data = gh("repos/" + repo)
		spdx = ((data or {}).get("license") or {}).get("spdx_id") or "none"
		f.write(f"{repo}\t{spdx}\n")
		if (n + 1) % 500 == 0:
			print(f"licences {n + 1}/{len(repos)}", flush=True)
print("done", flush=True)
