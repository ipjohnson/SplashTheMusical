"""The second survey: what the source of a real flowchart says that a general layout ignores.

  python -I signals.py <corpus-dir>

Reads the gh-* and ms-* flowcharts of the corpus. Needs networkx. Superseded by survey.py.
"""
import glob
import itertools
import os
import re
import sys
from collections import Counter

import networkx as nx

folder = os.path.join(sys.argv[1], "flowchart")


def pct(a, b):
	return f"{100.0 * a / b:5.1f}% ({a}/{b})" if b else "n/a"


YES = {"yes", "y", "true", "ok", "success", "pass", "passed", "valid", "approved", "found", "hit", "allowed", "allow"}
NO = {"no", "n", "false", "fail", "failed", "failure", "error", "invalid", "rejected", "denied", "deny", "miss", "not found", "timeout", "retry"}


def kind(label):
	t = label.strip().lower().strip("?!. ")
	if t in YES:
		return "yes"
	if t in NO:
		return "no"
	first = re.split(r"[^a-z]+", t)[0] if t else ""
	if first in YES:
		return "yes"
	if first in NO:
		return "no"
	return "other" if t else "none"


diagrams = 0
direction = Counter()
shape_count = Counter()
label_words = Counter()
edges_total = 0
edges_labelled = 0
# declaration order
order_known = 0
decl_forward = decl_backward = 0
dag_backward = dag_edges = 0
cyc_graphs = 0
cyc_decl_is_min = 0
cyc_decl_back = []
cyc_min = []
# line styles
style_back = Counter()
style_all = Counter()
style_nontree = Counter()
# decisions
diamonds = 0
diam_out = Counter()
diam_labelled_all = 0
diam_two_plus = 0
diam_yes_no = 0
nondiam_decision = 0
branch = {"yes": Counter(), "no": Counter(), "other": Counter(), "none": Counter()}
yes_first = no_first = 0
yes_bigger = no_bigger = same = 0
# start and end
startish = Counter()
endish = Counter()
shape_role = {}
# sources and sinks
single_source = 0
src_first_declared = 0
# styling
with_classes = 0
# fan
fan_same_label = 0
fan_nodes = 0
bidir = 0
# groups
cross_group_edges = 0
group_edges_total = 0
grouped_diagrams = 0

for path in sorted(glob.glob(os.path.join(folder, "gh-*.facts.txt")) + glob.glob(os.path.join(folder, "ms-*.facts.txt"))):
	nodes, edges, groups, accept = {}, [], {}, False
	with open(path, encoding="utf-8") as f:
		for line in f:
			p = line.rstrip("\n").split("\t")
			if p[0] == "accept":
				accept = p[1] == "yes"
			elif p[0] == "node":
				nodes[p[1]] = (p[2] if len(p) > 2 else "", p[3] if len(p) > 3 else "")
			elif p[0] == "edge":
				edges.append((p[1], p[2], p[3], p[4], p[5], p[6] if len(p) > 6 else ""))
			elif p[0] == "group":
				groups[p[1]] = p[3].split(",") if len(p) > 3 and p[3] else []
	if not accept or not nodes:
		continue
	diagrams += 1
	src = open(path[: -len(".facts.txt")] + ".mmd", encoding="utf-8").read()
	head = re.search(r"^\s*(?:flowchart|graph)(?:-elk)?[ \t]+([A-Za-z]{2})\b", src, re.M)
	d0 = head.group(1).upper() if head else "none"
	direction["TB" if d0 == "TD" else d0] += 1
	if re.search(r"^\s*(classDef|style|class)\s", src, re.M) or ":::" in src:
		with_classes += 1

	# declaration order: the first place each id stands as a whole token in the source
	pos = {}
	for n in nodes:
		m = re.search(r"(?<![\w.-])" + re.escape(n) + r"(?![\w-])", src)
		if m:
			pos[n] = m.start()
	known = len(pos) == len(nodes)

	d = nx.DiGraph()
	d.add_nodes_from(nodes)
	for a, b, se, ee, line, label in edges:
		edges_total += 1
		style_all[line] += 1
		if label:
			edges_labelled += 1
			for w in re.findall(r"[a-z]+", label.lower())[:1]:
				label_words[w] += 1
		if se == "arrow" and ee == "arrow":
			bidir += 1
		if a != b and a in nodes and b in nodes:
			d.add_edge(a, b, line=line, label=label)
	for n, (label, shape) in nodes.items():
		shape_count[shape] += 1

	dag = nx.is_directed_acyclic_graph(d)
	if known:
		order_known += 1
		back = [(a, b) for a, b in d.edges if pos[b] < pos[a]]
		decl_backward += len(back)
		decl_forward += d.number_of_edges() - len(back)
		for a, b in d.edges:
			if pos[b] < pos[a]:
				style_back[d.edges[a, b]["line"]] += 1
		if dag:
			dag_backward += len(back)
			dag_edges += d.number_of_edges()
		else:
			cyc_graphs += 1
			scc_edges = []
			for comp in nx.strongly_connected_components(d):
				if len(comp) > 1:
					scc_edges += [(a, b) for a, b in d.edges if a in comp and b in comp]
			best = None
			if len(scc_edges) <= 40:
				for k in range(1, 6):
					for cut in itertools.combinations(scc_edges, k):
						h = d.copy()
						h.remove_edges_from(cut)
						if nx.is_directed_acyclic_graph(h):
							best = k
							break
					if best:
						break
			if best:
				cyc_min.append(best)
				cyc_decl_back.append(len(back))
				if len(back) == best:
					cyc_decl_is_min += 1
		sources = [n for n in d if d.in_degree(n) == 0 and d.out_degree(n) > 0]
		if len(sources) == 1:
			single_source += 1
			if pos[sources[0]] == min(pos.values()):
				src_first_declared += 1

	# edges outside a spanning forest, by line style
	u = nx.Graph(d)
	tree = set()
	for a, b in nx.minimum_spanning_edges(u, data=False):
		tree.add(frozenset((a, b)))
	for a, b in d.edges:
		if frozenset((a, b)) not in tree:
			style_nontree[d.edges[a, b]["line"]] += 1

	desc = {n: len(nx.descendants(d, n)) for n in d}
	for n, (label, shape) in nodes.items():
		outs = list(d.out_edges(n, data=True))
		if shape == "diam":
			diamonds += 1
			diam_out[min(len(outs), 4)] += 1
		if len(outs) >= 2:
			kinds = [kind(e[2]["label"]) for e in outs]
			labelled = all(k != "none" for k in kinds)
			if shape == "diam":
				diam_two_plus += 1
				if labelled:
					diam_labelled_all += 1
				if "yes" in kinds and "no" in kinds:
					diam_yes_no += 1
			elif labelled:
				nondiam_decision += 1
			if labelled or shape == "diam":
				for (a, b, data), k in zip(outs, kinds):
					c = branch[k]
					c["n"] += 1
					if d.out_degree(b) == 0:
						c["sink"] += 1
					if known and pos[b] < pos[a]:
						c["back"] += 1
				if "yes" in kinds and "no" in kinds:
					y = outs[kinds.index("yes")][1]
					x = outs[kinds.index("no")][1]
					if known:
						if pos[y] < pos[x]:
							yes_first += 1
						else:
							no_first += 1
					if desc[y] > desc[x]:
						yes_bigger += 1
					elif desc[y] < desc[x]:
						no_bigger += 1
					else:
						same += 1
			if len(outs) >= 3:
				fan_nodes += 1
				if len({e[2]["label"] for e in outs}) == 1:
					fan_same_label += 1
		t = label.strip().lower()
		role = "source" if d.in_degree(n) == 0 else "sink" if d.out_degree(n) == 0 else "inner"
		if re.match(r"^(start|begin|entry|init)\b", t):
			startish[role] += 1
		if re.match(r"^(end|stop|done|finish|exit|complete)\b", t):
			endish[role] += 1
		shape_role.setdefault(shape, Counter())[role] += 1

	if groups:
		grouped_diagrams += 1
		owner = {}
		for g, members in groups.items():
			for m in members:
				if m in nodes:
					owner[m] = g
		for a, b in d.edges:
			group_edges_total += 1
			if owner.get(a) != owner.get(b):
				cross_group_edges += 1

print(f"real flowcharts: {diagrams}, edges {edges_total}")
print("direction:", dict(direction.most_common()))
print("uses classDef, style, class or ::: ", pct(with_classes, diagrams))
print("\n-- declaration order (first place an id stands in the source)")
print("diagrams where every id was found:", pct(order_known, diagrams))
print("edges that point from an earlier-declared node to a later one:", pct(decl_forward, decl_forward + decl_backward))
print("acyclic diagrams: edges against declaration order:", pct(dag_backward, dag_edges))
print("cyclic diagrams:", cyc_graphs, " with an exact minimum found:", len(cyc_min))
print("  edges against declaration order are a minimum feedback set:", pct(cyc_decl_is_min, len(cyc_min)))
print("  minimum sizes:", dict(Counter(cyc_min)), " against-order counts:", dict(Counter(cyc_decl_back)))
print("one source node:", pct(single_source, order_known), " and it is the first declared:", pct(src_first_declared, single_source))
print("\n-- line styles")
for s in style_all:
	print(f"  {s:10} all {style_all[s]:5}  against declaration order {pct(style_back[s], style_all[s])}  outside a spanning forest {pct(style_nontree[s], style_all[s])}")
print("both ends arrows:", pct(bidir, edges_total))
print("\n-- labels")
print("edges with a label:", pct(edges_labelled, edges_total))
print("first words:", label_words.most_common(24))
print("\n-- decisions")
print("diamonds:", diamonds, " out-degree:", dict(sorted(diam_out.items())))
print("diamonds with 2+ outs whose outs are all labelled:", pct(diam_labelled_all, diam_two_plus))
print("diamonds with 2+ outs that have a yes-like and a no-like out:", pct(diam_yes_no, diam_two_plus))
print("other shapes with 2+ outs, all labelled:", nondiam_decision)
for k in ("yes", "no", "other", "none"):
	c = branch[k]
	print(f"  branch {k:5} n={c['n']:4}  target is a sink {pct(c['sink'], c['n'])}  points against declaration order {pct(c['back'], c['n'])}")
print("yes/no pairs: yes target declared first", yes_first, " no first", no_first)
print("yes/no pairs: more nodes reachable past yes", yes_bigger, " past no", no_bigger, " equal", same)
print("\n-- start and end by label")
print("label starts with start/begin/entry/init:", dict(startish))
print("label starts with end/stop/done/finish/exit/complete:", dict(endish))
print("\n-- shape by role (source / inner / sink)")
for s, c in sorted(shape_role.items(), key=lambda kv: -sum(kv[1].values()))[:8]:
	n = sum(c.values())
	print(f"  {s:8} n={n:5}  source {100*c['source']/n:4.0f}%  inner {100*c['inner']/n:4.0f}%  sink {100*c['sink']/n:4.0f}%")
print("\n-- fan-out")
print("nodes with 3+ outs:", fan_nodes, " whose outs share one label (or none):", pct(fan_same_label, fan_nodes))
print("\n-- groups")
print("diagrams with groups:", grouped_diagrams, " edges that cross a group border:", pct(cross_group_edges, group_edges_total))
