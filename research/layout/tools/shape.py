"""The first survey: the structure of the corpus's accepted flowcharts, from their facts files.

  python -I shape.py <corpus-dir>

Needs networkx. Superseded by survey.py, which also reads the harvested set.
"""
import glob
import os
import sys
from collections import Counter

import networkx as nx

corpus = sys.argv[1]


def read(path):
	nodes, edges, groups, accept = [], [], 0, False
	with open(path, encoding="utf-8") as f:
		for line in f:
			p = line.rstrip("\n").split("\t")
			if p[0] == "accept":
				accept = p[1] == "yes"
			elif p[0] == "node":
				nodes.append(p[1])
			elif p[0] == "edge":
				edges.append((p[1], p[2]))
			elif p[0] == "group":
				groups += 1
	return accept, nodes, edges, groups


def pct(a, b):
	return f"{100.0 * a / b:5.1f}%"


rows = []
for path in sorted(glob.glob(os.path.join(corpus, "flowchart", "*.facts.txt"))):
	accept, nodes, edges, groups = read(path)
	if not accept or not nodes:
		continue
	name = os.path.basename(path)
	d = nx.DiGraph()
	d.add_nodes_from(nodes)
	loops = 0
	for a, b in edges:
		if a == b:
			loops += 1
		elif a in d and b in d:
			d.add_edge(a, b)
	u = nx.Graph(d)
	v, e = u.number_of_nodes(), u.number_of_edges()
	comps = nx.number_connected_components(u)
	cyc = e - v + comps
	dag = nx.is_directed_acyclic_graph(d)
	planar = nx.check_planarity(u)[0]
	long_edges = None
	if dag:
		rank = {}
		for n in nx.topological_sort(d):
			rank[n] = max((rank[p] + 1 for p in d.predecessors(n)), default=0)
		long_edges = sum(1 for a, b in d.edges if rank[b] - rank[a] > 1)
	maxdeg = max((u.degree(n) for n in u), default=0)
	is_path = cyc == 0 and maxdeg <= 2
	# an in-tree or out-tree per component: every node has at most one parent, or at most one child
	out_tree = cyc == 0 and all(d.in_degree(n) <= 1 for n in d)
	in_tree = cyc == 0 and all(d.out_degree(n) <= 1 for n in d)
	rows.append(dict(name=name, real=name.startswith(("gh-", "ms-")), v=v, e=e, comps=comps, cyc=cyc, dag=dag, planar=planar,
		long=long_edges, groups=groups, loops=loops, maxdeg=maxdeg, path=is_path, out_tree=out_tree, in_tree=in_tree))


def report(title, rs):
	n = len(rs)
	if n == 0:
		return
	print(f"\n== {title}: {n} diagrams")
	vs = sorted(r["v"] for r in rs)
	es = sorted(r["e"] for r in rs)
	q = lambda xs, p: xs[min(len(xs) - 1, int(p * len(xs)))]
	print(f"nodes  median {q(vs, .5)}  p90 {q(vs, .9)}  p99 {q(vs, .99)}  max {vs[-1]}")
	print(f"edges  median {q(es, .5)}  p90 {q(es, .9)}  p99 {q(es, .99)}  max {es[-1]}")
	c = lambda f: sum(1 for r in rs if f(r))
	print(f"no edges                         {pct(c(lambda r: r['e'] == 0), n)}")
	print(f"path (a chain)                   {pct(c(lambda r: r['e'] > 0 and r['path']), n)}")
	print(f"forest, no cycle even undirected {pct(c(lambda r: r['cyc'] == 0), n)}")
	print(f"  of all: out-tree or in-tree    {pct(c(lambda r: r['out_tree'] or r['in_tree']), n)}")
	print(f"cyclomatic number 1 or 2         {pct(c(lambda r: 1 <= r['cyc'] <= 2), n)}")
	print(f"cyclomatic number 3 to 5         {pct(c(lambda r: 3 <= r['cyc'] <= 5), n)}")
	print(f"cyclomatic number over 5         {pct(c(lambda r: r['cyc'] > 5), n)}")
	print(f"directed acyclic                 {pct(c(lambda r: r['dag']), n)}")
	print(f"  DAG with no edge over one rank {pct(c(lambda r: r['dag'] and r['long'] == 0), n)}")
	print(f"planar                           {pct(c(lambda r: r['planar']), n)}")
	print(f"has groups                       {pct(c(lambda r: r['groups'] > 0), n)}")
	print(f"more than one component          {pct(c(lambda r: r['comps'] > 1), n)}")
	print(f"has a self loop                  {pct(c(lambda r: r['loops'] > 0), n)}")
	print(f"max degree over 6                {pct(c(lambda r: r['maxdeg'] > 6), n)}")
	nonplanar = [r for r in rs if not r["planar"]]
	if nonplanar:
		print("not planar: " + ", ".join(f"{r['name'][:-10]}({r['v']}n/{r['e']}e)" for r in nonplanar[:8]))


report("all accepted flowcharts", rows)
report("gh and ms: public repositories", [r for r in rows if r["real"]])
report("docs, e2e, parser, mermaider, fuzz, stm", [r for r in rows if not r["real"]])
prefixes = Counter(r["name"].split("-")[0] for r in rows)
print("\nprefixes:", dict(prefixes.most_common(8)))

real = [r for r in rows if r["real"]]
n = len(real)
c = lambda f: sum(1 for r in real if f(r))
print("\nreal, no groups:", pct(c(lambda r: r["groups"] == 0), n))
print("real, forest or near-forest (cyc<=2):", pct(c(lambda r: r["cyc"] <= 2), n))
print("real, cyc<=2 and no groups:", pct(c(lambda r: r["cyc"] <= 2 and r["groups"] == 0), n), c(lambda r: r["cyc"] <= 2 and r["groups"] == 0))
print("real, cyc<=2 with groups:", c(lambda r: r["cyc"] <= 2 and r["groups"] > 0))
