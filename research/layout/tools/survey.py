"""Surveys flowcharts from their facts and sources.

  python -I survey.py corpus <corpus-dir>            the gh-* and ms-* flowcharts of the corpus
  python -I survey.py harvest <harvest-dir> [cap]    the harvested flowcharts, at most cap per repository (default 3)
"""
import glob
import itertools
import os
import re
import sys
from collections import Counter, defaultdict

import networkx as nx

mode, root = sys.argv[1], sys.argv[2]
cap = int(sys.argv[3]) if len(sys.argv) > 3 else 3

if mode == "corpus":
	folder = os.path.join(root, "flowchart")
	paths = sorted(glob.glob(os.path.join(folder, "gh-*.facts.txt")) + glob.glob(os.path.join(folder, "ms-*.facts.txt")))
else:
	folder = os.path.join(root, "flowchart")
	per_repo = Counter()
	paths = []
	total_listed = 0
	for line in open(os.path.join(root, "index.tsv"), encoding="utf-8"):
		h, repo = line.split("\t")[:2]
		total_listed += 1
		if per_repo[repo] >= cap:
			continue
		p = os.path.join(folder, h + ".facts.txt")
		if os.path.exists(p):
			per_repo[repo] += 1
			paths.append(p)
	print(f"harvest: {total_listed} distinct flowcharts listed, {len(per_repo)} repositories, {len(paths)} kept at {cap} per repository")


def pct(a, b):
	return f"{100.0 * a / b:5.1f}% ({a}/{b})" if b else "n/a"


def q(xs, p):
	xs = sorted(xs)
	return xs[min(len(xs) - 1, int(p * len(xs)))] if xs else 0


YES = {"yes", "y", "true", "ok", "success", "pass", "passed", "valid", "approved", "found", "hit", "allowed", "allow"}
NO = {"no", "n", "false", "fail", "failed", "failure", "error", "invalid", "rejected", "denied", "deny", "miss", "timeout", "retry"}


def kind(label):
	t = re.sub(r"<[^>]+>", " ", label).strip().lower().strip("?!. ")
	if not t:
		return "none"
	first = re.split(r"[^a-z]+", t)[0]
	if t in YES or first in YES:
		return "yes"
	if t in NO or first in NO:
		return "no"
	return "other"


refused = 0
D = []  # per diagram rows
C = Counter()
shape_role = defaultdict(Counter)
style_all, style_back = Counter(), Counter()
branch = defaultdict(Counter)
label_words = Counter()
node_label_len, edge_label_len = [], []
cyc_min, cyc_decl = [], []
depth_by_dir, width_by_dir = defaultdict(list), defaultdict(list)
hacks = Counter()

for path in paths:
	nodes, edges, groups, accept = {}, [], {}, False
	with open(path, encoding="utf-8") as f:
		for line in f:
			p = line.rstrip("\n").split("\t")
			if p[0] == "accept":
				accept = p[1] == "yes"
			elif p[0] == "node" and len(p) > 1:
				nodes[p[1]] = (p[2] if len(p) > 2 else "", p[3] if len(p) > 3 else "")
			elif p[0] == "edge" and len(p) > 5:
				edges.append((p[1], p[2], p[3], p[4], p[5], p[6] if len(p) > 6 else ""))
			elif p[0] == "group" and len(p) > 1:
				groups[p[1]] = p[3].split(",") if len(p) > 3 and p[3] else []
	if not accept or not nodes:
		refused += 1
		continue
	src = open(path[: -len(".facts.txt")] + ".mmd", encoding="utf-8").read()
	head = re.search(r"^\s*(?:flowchart|graph)(?:-elk)?[ \t]+([A-Za-z]{2})\b", src, re.M)
	d0 = head.group(1).upper() if head else "none"
	d0 = "TB" if d0 == "TD" else d0
	C["dir " + d0] += 1
	C["diagrams"] += 1
	body = src.split("\n", 1)[1] if "\n" in src else ""
	if "~~~" in body:
		hacks["invisible link ~~~"] += 1
	if re.search(r"-{3,}>|={3,}>|-\.{2,}->|(?<![-<ox])-{4,}(?![->])", body):
		hacks["longer link such as --->"] += 1
	if re.search(r"^\s*linkStyle\b", body, re.M):
		hacks["linkStyle"] += 1
	if re.search(r"^\s*direction\s+(TB|TD|LR|RL|BT)\b", body, re.M):
		hacks["direction inside a subgraph"] += 1
	if re.search(r"\S\s+&\s+\S", body):
		hacks["& between nodes"] += 1
	if re.search(r"^\s*(classDef|style|class)\s", body, re.M) or ":::" in body:
		hacks["classDef, style, class or :::"] += 1
	if re.search(r"-->.*-->|---.*-->|==>.*==>", body):
		hacks["a chain statement a --> b --> c"] += 1

	pos = {}
	for n in nodes:
		m = re.search(r"(?<![\w.-])" + re.escape(n) + r"(?![\w-])", src)
		if m:
			pos[n] = m.start()
	known = len(pos) == len(nodes)

	d = nx.DiGraph()
	d.add_nodes_from(nodes)
	multi = Counter()
	to_group = 0
	for a, b, se, ee, line, label in edges:
		C["edges"] += 1
		style_all[line] += 1
		if label:
			C["edges labelled"] += 1
			edge_label_len.append(len(re.sub(r"<[^>]+>", " ", label)))
			w = re.findall(r"[a-z]+", label.lower())
			if w:
				label_words[w[0]] += 1
		if se == "arrow" and ee == "arrow":
			C["edges with two arrows"] += 1
		if a in groups or b in groups:
			to_group += 1
		if a == b:
			C["self loops"] += 1
		elif a in nodes and b in nodes:
			multi[(a, b)] += 1
			d.add_edge(a, b, line=line, label=label)
	C["edges ending on a group"] += to_group
	C["parallel edges"] += sum(v - 1 for v in multi.values())
	mutual = sum(1 for a, b in d.edges if d.has_edge(b, a)) // 2
	C["mutual pairs a->b and b->a"] += mutual
	for n, (label, shape) in nodes.items():
		node_label_len.append(len(re.sub(r"<[^>]+>", " ", label)))
		if "<br" in label.lower() or "\\n" in label or "\n" in label:
			C["nodes with a line break"] += 1
	C["nodes"] += len(nodes)

	u = nx.Graph(d)
	v, e = u.number_of_nodes(), u.number_of_edges()
	comps = nx.number_connected_components(u)
	cyc = e - v + comps
	dag = nx.is_directed_acyclic_graph(d)
	planar = nx.check_planarity(u)[0]
	maxdeg = max((u.degree(n) for n in u), default=0)
	row = dict(v=v, e=e, cyc=cyc, dag=dag, planar=planar, groups=len(groups), comps=comps, dir=d0,
		path=cyc == 0 and maxdeg <= 2 and e > 0, star=False, ring=False, mutual=mutual)
	# a star: one hub joined to every other node, and nothing else
	if e >= 3 and cyc == 0 and comps == 1 and maxdeg == v - 1:
		row["star"] = True
	# a ring: the diagram's only cycle is one directed loop of three or more nodes
	if not dag and cyc >= 1:
		sccs = [c for c in nx.strongly_connected_components(d) if len(c) > 1]
		if len(sccs) == 1 and len(sccs[0]) >= 3:
			sub = d.subgraph(sccs[0])
			if sub.number_of_edges() == len(sccs[0]):
				row["ring"] = True
				row["ring_share"] = len(sccs[0]) / v
	if dag and e > 0:
		rank = {}
		for n in nx.topological_sort(d):
			rank[n] = max((rank[p] + 1 for p in d.predecessors(n)), default=0)
		per = Counter(rank.values())
		row["depth"], row["width"] = max(rank.values()) + 1, max(per.values())
		row["long"] = sum(1 for a, b in d.edges if rank[b] - rank[a] > 1)
		if comps == 1:
			depth_by_dir[d0].append(row["depth"])
			width_by_dir[d0].append(row["width"])

	if known:
		C["order known"] += 1
		back = [(a, b) for a, b in d.edges if pos[b] < pos[a]]
		C["edges against order"] += len(back)
		C["edges with order"] += d.number_of_edges() - len(back)
		for a, b in back:
			style_back[d.edges[a, b]["line"]] += 1
		if not dag:
			scc_edges = []
			for comp in nx.strongly_connected_components(d):
				if len(comp) > 1:
					scc_edges += [(a, b) for a, b in d.edges if a in comp and b in comp]
			best = None
			if len(scc_edges) <= 30:
				for k in range(1, 5):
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
				cyc_decl.append(len(back))
		sources = [n for n in d if d.in_degree(n) == 0 and d.out_degree(n) > 0]
		if len(sources) == 1:
			C["one source"] += 1
			if pos[sources[0]] == min(pos.values()):
				C["one source, declared first"] += 1
		# children in declaration order: does a parent's first-declared child also have the most behind it
	desc = {n: len(nx.descendants(d, n)) for n in d} if v <= 400 else {}

	for n, (label, shape) in nodes.items():
		outs = list(d.out_edges(n, data=True))
		role = "source" if d.in_degree(n) == 0 else "sink" if d.out_degree(n) == 0 else "inner"
		shape_role[shape][role] += 1
		if shape == "diam":
			C["diamonds"] += 1
		if len(outs) >= 2 and desc:
			kinds = [kind(x[2]["label"]) for x in outs]
			labelled = all(k != "none" for k in kinds)
			if shape == "diam":
				C["diamonds with 2+ outs"] += 1
				C["diamonds, all outs labelled"] += labelled
				C["diamonds with yes and no"] += "yes" in kinds and "no" in kinds
			elif labelled:
				C["other shapes, 2+ outs all labelled"] += 1
			if labelled or shape == "diam":
				for (a, b, data), k in zip(outs, kinds):
					branch[k]["n"] += 1
					branch[k]["sink"] += d.out_degree(b) == 0
					if known:
						branch[k]["known"] += 1
						branch[k]["back"] += pos[b] < pos[a]
				if "yes" in kinds and "no" in kinds:
					y, x = outs[kinds.index("yes")][1], outs[kinds.index("no")][1]
					C["yes/no pairs"] += 1
					C["yes/no: more past yes"] += desc[y] > desc[x]
					C["yes/no: more past no"] += desc[y] < desc[x]
			if len(outs) >= 3:
				C["fan nodes (3+ outs)"] += 1
				C["fan nodes, one label or none"] += len({x[2]["label"] for x in outs}) == 1
				C["fan nodes, all targets are sinks"] += all(d.out_degree(x[1]) == 0 for x in outs)
		if d.in_degree(n) >= 3:
			C["merge nodes (3+ ins)"] += 1

	if groups:
		parent = {}
		for g, members in groups.items():
			for m in members:
				parent[m] = g
		def top(n):
			seen = set()
			while n in parent and n not in seen:
				seen.add(n)
				n = parent[n]
			return n if n in groups else None
		depth = 0
		for g in groups:
			k, x, seen = 1, g, set()
			while x in parent and x not in seen:
				seen.add(x)
				x = parent[x]
				k += 1
			depth = max(depth, k)
		row["group_depth"] = depth
		tops = {g for g in groups if g not in parent}
		row["top_groups"] = len(tops)
		qg = nx.DiGraph()
		qg.add_nodes_from(tops)
		cross = inside = outside = 0
		for a, b in d.edges:
			ta, tb = top(a), top(b)
			if ta is None or tb is None:
				outside += ta is None and tb is None
				cross += (ta is None) != (tb is None)
			elif ta == tb:
				inside += 1
			else:
				cross += 1
				qg.add_edge(ta, tb)
		row["g_cross"], row["g_inside"], row["g_free"] = cross, inside, outside
		grouped = sum(1 for n in nodes if top(n) is not None)
		row["all_grouped"] = grouped == len(nodes)
		if len(tops) >= 2 and qg.number_of_edges() > 0:
			row["q_dag"] = nx.is_directed_acyclic_graph(qg)
			row["q_chain"] = row["q_dag"] and all(qg.in_degree(g) <= 1 and qg.out_degree(g) <= 1 for g in qg)
	D.append(row)

n = len(D)
c = lambda f: sum(1 for r in D if f(r))
print(f"\naccepted flowcharts: {n}   refused or empty: {refused}   nodes {C['nodes']}   edges {C['edges']}")
print("\n-- size and class")
print(f"nodes  median {q([r['v'] for r in D], .5)}  p90 {q([r['v'] for r in D], .9)}  p99 {q([r['v'] for r in D], .99)}  max {max(r['v'] for r in D)}")
print(f"edges  median {q([r['e'] for r in D], .5)}  p90 {q([r['e'] for r in D], .9)}  p99 {q([r['e'] for r in D], .99)}  max {max(r['e'] for r in D)}")
print("a chain                     ", pct(c(lambda r: r["path"]), n))
print("a star (one hub)            ", pct(c(lambda r: r["star"]), n))
print("a forest                    ", pct(c(lambda r: r["cyc"] == 0), n))
print("1 or 2 edges past a forest  ", pct(c(lambda r: 1 <= r["cyc"] <= 2), n))
print("3 to 5 edges past a forest  ", pct(c(lambda r: 3 <= r["cyc"] <= 5), n))
print("more                        ", pct(c(lambda r: r["cyc"] > 5), n))
print("directed acyclic            ", pct(c(lambda r: r["dag"]), n))
print("  acyclic, no edge over one rank", pct(c(lambda r: r["dag"] and r.get("long", 0) == 0), n))
print("planar                      ", pct(c(lambda r: r["planar"]), n))
print("more than one component     ", pct(c(lambda r: r["comps"] > 1), n))
print("one directed loop of 3+ nodes is the only cycle", pct(c(lambda r: r["ring"]), n), " median share of the nodes on it:", round(q([r["ring_share"] for r in D if r["ring"]], .5), 2))
print("has a mutual pair a->b, b->a", pct(c(lambda r: r["mutual"] > 0), n))
print("direction:", {k[4:]: v for k, v in C.items() if k.startswith("dir ")})
for k in ("TB", "LR"):
	if depth_by_dir[k]:
		print(f"  {k}: connected acyclic diagrams {len(depth_by_dir[k])}, ranks median {q(depth_by_dir[k], .5)} p90 {q(depth_by_dir[k], .9)}, widest rank median {q(width_by_dir[k], .5)} p90 {q(width_by_dir[k], .9)}")

print("\n-- what the author wrote by hand (share of diagrams)")
for k, v in hacks.most_common():
	print(f"  {k:36} {pct(v, n)}")

print("\n-- declaration order")
print("diagrams where every id was found:", pct(C["order known"], n))
print("edges from an earlier-declared node to a later one:", pct(C["edges with order"], C["edges with order"] + C["edges against order"]))
print("one source node:", pct(C["one source"], C["order known"]), " and it is declared first:", pct(C["one source, declared first"], C["one source"]))
same = sum(1 for a, b in zip(cyc_min, cyc_decl) if a == b)
print(f"cyclic diagrams with an exact minimum: {len(cyc_min)}; edges against order are a minimum set: {pct(same, len(cyc_min))}")

print("\n-- edges")
for s in style_all:
	print(f"  {s:10} {style_all[s]:6}  against declaration order {pct(style_back[s], style_all[s])}")
print("labelled:", pct(C["edges labelled"], C["edges"]), " two arrows:", pct(C["edges with two arrows"], C["edges"]),
	" end on a group:", pct(C["edges ending on a group"], C["edges"]), " parallel:", pct(C["parallel edges"], C["edges"]), " self loops:", C["self loops"])
print(f"edge label length  median {q(edge_label_len, .5)}  p90 {q(edge_label_len, .9)}   node label length  median {q(node_label_len, .5)}  p90 {q(node_label_len, .9)}   nodes with a line break {pct(C['nodes with a line break'], C['nodes'])}")
print("first words of edge labels:", label_words.most_common(16))

print("\n-- decisions")
print("diamonds:", C["diamonds"], " with 2+ outs:", C["diamonds with 2+ outs"], " all outs labelled:", pct(C["diamonds, all outs labelled"], C["diamonds with 2+ outs"]),
	" yes and no:", pct(C["diamonds with yes and no"], C["diamonds with 2+ outs"]))
print("other shapes with 2+ outs, all labelled:", C["other shapes, 2+ outs all labelled"])
for k in ("yes", "no", "other", "none"):
	b = branch[k]
	print(f"  branch {k:5} n={b['n']:5}  target is a sink {pct(b['sink'], b['n'])}  against declaration order {pct(b['back'], b['known'])}")
print("yes/no pairs:", C["yes/no pairs"], " more past yes", C["yes/no: more past yes"], " more past no", C["yes/no: more past no"])

print("\n-- fans")
print("nodes with 3+ outs:", C["fan nodes (3+ outs)"], " one label or none:", pct(C["fan nodes, one label or none"], C["fan nodes (3+ outs)"]),
	" every target a sink:", pct(C["fan nodes, all targets are sinks"], C["fan nodes (3+ outs)"]), "  nodes with 3+ ins:", C["merge nodes (3+ ins)"])

print("\n-- shape by role")
for s, k in sorted(shape_role.items(), key=lambda kv: -sum(kv[1].values()))[:9]:
	t = sum(k.values())
	print(f"  {s:9} n={t:6}  source {100 * k['source'] / t:4.0f}%  inner {100 * k['inner'] / t:4.0f}%  sink {100 * k['sink'] / t:4.0f}%")

G = [r for r in D if r["groups"] > 0]
g = len(G)
print("\n-- groups")
print("diagrams with groups:", pct(g, n))
if g:
	print("top-level groups  median", q([r["top_groups"] for r in G], .5), " p90", q([r["top_groups"] for r in G], .9), "  nested (depth 2+):", pct(sum(1 for r in G if r["group_depth"] >= 2), g))
	print("every node is in a group:", pct(sum(1 for r in G if r["all_grouped"]), g))
	cross, inside, free = sum(r["g_cross"] for r in G), sum(r["g_inside"] for r in G), sum(r["g_free"] for r in G)
	print("edges: inside one top group", pct(inside, cross + inside + free), " across a border", pct(cross, cross + inside + free), " outside all groups", pct(free, cross + inside + free))
	Q = [r for r in G if "q_dag" in r]
	print("with 2+ connected top groups:", len(Q), " the groups form no cycle:", pct(sum(1 for r in Q if r["q_dag"]), len(Q)), " and form chains:", pct(sum(1 for r in Q if r["q_chain"]), len(Q)))
