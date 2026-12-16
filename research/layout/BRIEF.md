# Brief

## Goal

A layout engine for the diagrams people write as text: flowcharts first, then state, class and ER diagrams. The north
star is a great layout at high speed with low memory use. The engine will later be written once and transpiled to C#,
Dart and TypeScript, so one engine serves a whole product.

This folder is the research that decides whether the idea is worth building. It is not the engine.

## The idea

General layout engines solve every graph that could exist. Real diagrams are a narrow slice of that space. They are
small, mostly trees, almost always planar, and their source text carries meaning a general engine throws away: the
order the author declared things in, the shapes, the labels and the line styles. An engine built for that slice can
search exactly where a general engine must guess, and can use what the author wrote.

The author is the first reader. What they wrote is the best evidence of what the picture should show.

## What the drawings look like

- Edges are orthogonal traces, like wires on a circuit board: horizontal and vertical segments at a uniform pitch with
  one corner radius.
- No trace overlaps another or passes through a node or a label.
- Traces cross only where no ordering avoids it.
- Edges that leave one node toward peers share a trunk.
- A small edit to the source moves few nodes.

## What "better" means

A gate comes first, as pass or fail:

- no two nodes overlap;
- no trace passes through a node or a label;
- no two traces lie on one line;
- every segment is horizontal or vertical;
- every edge ends on the border of its node;
- two runs give the same output.

Then three scores, each a number per diagram that reads only the finished geometry. They are reported apart and never
summed into one number, because they pull against each other.

1. **Reading cost.** A weighted sum of crossings, bends, edges that point against the flow, and edge length beyond the
   shortest possible. Crossings weigh most, then bends. Research supports that order: Purchase (1997) found crossings
   by far the most important for understanding, with bends second.
2. **Shape.** Area against the nodes' own area, distance from a target aspect ratio, whether distance on the page
   follows distance in the graph, alignment, a parent centred over its children, and how tightly a group's frame fits
   its members.
3. **Stability and agreement with the source.** The diagram is laid out again after a small edit, such as one node
   removed. The score is how far the surviving nodes move and how many pairs swap left-right or above-below order. It
   also counts the share of sibling pairs kept in declared order, and whether the declared-first source sits at the
   start.

The weights are not settled. The owner picks the better of two pictures on about fifty pairs, and the weights are
fitted to those picks.

## What the survey found

`docs/survey.txt` has every number. These are 21,806 real flowcharts from 15,611 repositories, at most three per
repository.

| Finding | Share |
|---|---:|
| Nodes at the median, the 90th and the 99th percentile | 8, 18, 45 |
| A forest: no cycle even when direction is ignored | 56.2% |
| One or two edges past a forest | 26.8% |
| Three to five edges past a forest | 10.9% |
| Planar | 97.0% |
| Directed acyclic | 82.5% |
| Top to bottom, left to right | 65%, 35% |
| Edges that run from an earlier-declared node to a later one | 85.1% |
| A lone source node is the first one declared | 92.7% |
| Edges with a label | 29.5% |
| Has groups | 37.2% |
| Of diagrams with groups: every node is in a group | 58.8% |
| Of edges in diagrams with groups: cross a group border | 45.4% |
| Of diagrams with two or more connected top-level groups: the groups form no cycle | 76.7% |
| Fan-outs of three or more whose exits share one label or have none | 68.2% |
| Cylinders that are end points, against 27% of rectangles | 65% |
| Stadiums that are a start point or an end point | 78% |
| Dotted edges that run against declaration order, against 13.2% of solid ones | 33.4% |
| The only cycle is one directed loop of three or more nodes | 4.7% |
| Has a pair a to b and b to a | 9.0% |

One signal did not survive the larger sample. In a few hundred diagrams a "no" branch looked far more likely to end the
flow than a "yes" branch. At this size it is 35% against 27%. Do not build a rule on the word.

## Hypotheses to test

Each is a rule the engine could follow. Each becomes a switch, so the scorer measures it on its own.

1. A forest is placed as a tidy tree, with no crossing by construction and no search.
2. A near-forest is placed as its tree, then every placement of the one or two extra edges is tried and the best
   score kept.
3. Declaration order picks the root, the flow direction and the order of siblings, and breaks every tie.
4. A parent is centred over its children.
5. The children of a fan-out share one trunk and sit at even spacing.
6. Cylinders are pulled to the last rank, and stadiums to the first or last, when ties allow.
7. A dotted edge weighs less than a solid one and is the first to take a long route.
8. A decision's branch with more of the diagram behind it runs straight, and the other leaves sideways.
9. Groups are ordered first, as nodes joined by the edges between them, and each group's members are then placed facing
   their neighbours outside.
10. A diagram whose only cycle is one loop is drawn as a loop.
11. A two-way pair is drawn as two adjacent parallel traces.
12. A label gets its own slot on its trace.

## What the owner has picked

`data/picks.json` holds each pick by diagram id.

- On the first four rows of the first sheet the owner picked "centred, own ports" every time: each edge leaves its
  parent at a port of its own, and the parent sits midway over its children. A shared trunk lost on looks, though the
  scorer rates the two the same.
- The owner's rule, in their words: "when there is only one node that continues we should try and center it". A parent
  with exactly one child that has children of its own sits in line with that child, so the main line runs straight.
  It is `ParentPlace.Spine`, and `SiblingOrder.ContinuingMiddle` also moves that child to the middle of its siblings.
- On the first three rows of the second sheet the owner picked that rule with the child moved to the middle.
- On the layered path the owner preferred the first layout with small fixes to its traces over a second search of
  the order, and asked for a compaction factor from 0 to 1 that lets long parallel lines merge.

## Experiments, in order

Each one can stop the idea before the next costs anything.

1. **The scorer.** The gate and the three scores, over any finished geometry. This is the only code meant to last.
2. **The tree path.** A tidy-tree placement with orthogonal traces for forests without groups. Hypotheses 3 to 6 are
   switches in it. The scorer compares each switch on against off across every forest in the data.
3. **The sheet.** About fifty diagrams, each drawn with a rule on and off, side by side as SVG in one HTML page for the
   owner to judge. Their picks set the weights.
4. **Near-forests.** Hypothesis 2, with exhaustive search over the extra edges.

Groups, loops, labels and the dense remainder wait until these four have results.

## What a result looks like

For each experiment: the numbers from the scorer over the whole data set, with a part of the data held out from any
tuning, and the sheet for the owner. If a tidy tree with these rules does not look clearly better to the owner than
plain alternatives, say so plainly. That outcome is as useful as success.

## Reading

Published papers are the only outside sources. These were found by search and read only as summaries, so check each
before relying on it.

- Purchase, "Which aesthetic has the greatest effect on human understanding?", 1997.
- Purchase, Cohen and James, "Validating graph drawing aesthetics", 1995.
- Purchase, "Metrics for graph drawing aesthetics", 2002.
- Ware, Purchase, Colpoys and McGill, "Cognitive measurements of graph aesthetics", 2002.
- Kieffer, Dwyer, Marriott and Wybrow, "HOLA: Human-like Orthogonal Network Layout", 2016.
- Di Bartolomeo and others, "Evaluating graph layout algorithms: a systematic review of methods and best practices",
  2024.
- Reingold and Tilford, "Tidier drawings of trees", 1981, and Buchheim, Jünger and Leipert, "Improving Walker's
  algorithm to run in linear time", 2002, for tree placement.
- Jünger and Mutzel, "2-layer straightline crossing minimization", 1997, and Gange, Stuckey and Marriott, "Optimal
  k-level planarization and crossing minimization", 2011, for exact ordering of small graphs.
