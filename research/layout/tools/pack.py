"""Packs the harvested flowcharts into JSON Lines shards for the research repository.

  python -I pack.py <harvest-dir> <seed-dir>

One line per flowchart STM's parser accepted: its id, repository, direction, source text, nodes with measured sizes,
edges with label sizes, and groups. No coordinate of any layout is written.
"""
import gzip
import json
import os
import re
import sys

harvest, seed = sys.argv[1], sys.argv[2]
folder = os.path.join(harvest, "flowchart")
data = os.path.join(seed, "data")
os.makedirs(data, exist_ok=True)

index = {}
for line in open(os.path.join(harvest, "index.tsv"), encoding="utf-8"):
	h, repo, path, ref, fence = line.rstrip("\n").split("\t")
	index[h] = (repo, path, ref, fence)

SHARD = 4000
written = skipped = 0
out = None
kept_index = []
for h in sorted(index):
	facts_path = os.path.join(folder, h + ".facts.txt")
	if not os.path.exists(facts_path):
		skipped += 1
		continue
	nodes, edges, groups, sizes, label_sizes, accept = [], [], [], {}, {}, False
	for line in open(facts_path, encoding="utf-8"):
		p = line.rstrip("\n").split("\t")
		if p[0] == "accept":
			accept = p[1] == "yes"
		elif p[0] == "node" and len(p) > 1:
			nodes.append({"id": p[1], "label": p[2] if len(p) > 2 else "", "shape": p[3] if len(p) > 3 else ""})
		elif p[0] == "edge" and len(p) > 5:
			edges.append({"from": p[1], "to": p[2], "fromEnd": p[3], "toEnd": p[4], "line": p[5], "label": p[6] if len(p) > 6 else ""})
		elif p[0] == "group" and len(p) > 1:
			groups.append({"id": p[1], "label": p[2] if len(p) > 2 else "", "members": p[3].split(",") if len(p) > 3 and p[3] else []})
		elif p[0] == "size" and len(p) == 5:
			try:
				w, hh = float(p[3]), float(p[4])
			except ValueError:
				continue
			if p[1] == "node":
				sizes[p[2]] = (w, hh)
			else:
				label_sizes.setdefault(p[2], []).append((w, hh))
	if not accept or not nodes:
		skipped += 1
		continue
	src = open(os.path.join(folder, h + ".mmd"), encoding="utf-8").read()
	head = re.search(r"^\s*(?:flowchart|graph)(?:-elk)?[ \t]+([A-Za-z]{2})\b", src, re.M)
	direction = head.group(1).upper() if head else ""
	direction = "TB" if direction == "TD" else direction
	for n in nodes:
		m = re.search(r"(?<![\w.-])" + re.escape(n["id"]) + r"(?![\w-])", src)
		n["declared"] = m.start() if m else -1
		if n["id"] in sizes:
			n["width"], n["height"] = sizes[n["id"]]
	for e in edges:
		if e["label"]:
			got = label_sizes.get(f'{e["from"]} --> {e["to"]}')
			if got:
				e["labelWidth"], e["labelHeight"] = got.pop(0)
	repo, path, ref, fence = index[h]
	if written % SHARD == 0:
		if out:
			out.close()
		out = gzip.open(os.path.join(data, f"flowcharts-{written // SHARD:03d}.jsonl.gz"), "wt", encoding="utf-8")
	out.write(json.dumps({"id": h, "repo": repo, "direction": direction, "source": src, "nodes": nodes, "edges": edges, "groups": groups}, ensure_ascii=False) + "\n")
	kept_index.append(f"{h}\t{repo}\t{path}\t{ref}\t{fence}\n")
	written += 1
if out:
	out.close()
with open(os.path.join(data, "index.tsv"), "w", encoding="utf-8") as f:
	f.write("id\trepo\tpath\tref\tfence\n")
	f.writelines(kept_index)
with open(os.path.join(data, "licenses.tsv"), "w", encoding="utf-8") as f:
	f.write("repo\tspdx\n")
	f.write(open(os.path.join(harvest, "licenses.tsv"), encoding="utf-8").read())
print(f"written {written} flowcharts, skipped {skipped}")
