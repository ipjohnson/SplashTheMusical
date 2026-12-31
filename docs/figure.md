# The figure diagram type

Dec 31, 2026. This is a proposal for a diagram type of STM's own, and none of it is built. It gives the type's goal,
the rules of its drawing, a candidate syntax, what an agent is given and what has to be found out before a plan is
written. ipjohnson/SplashTheMusical#1122 tracks it.

The keyword, key, role and option names here are working names. Any of them that [Decisions](#decisions) does not
mark as the owner's may change, and [The trial](#the-trial) is meant to change the syntax.

## Summary

A `figure` is a picture that explains how something works: a life cycle, a pipeline, a procedure or the parts of a
system. An agent or a person writes what the figure says, and STM decides where everything goes and how it looks.

- **It is a diagram type of STM's own.** mermaid.js has no such type, so it has no upstream grammar and no oracle
  case, as `mockup` has none.
- **A node says more than a label.** It has a name, a sentence and a role, and it may carry a mark.
- **The author states meaning and never style.** The source has roles and kinds. It has no colour, no size and no
  coordinate.
- **One path is the main path.** It is drawn straight down the middle. Everything else stands beside it.
- **Lines are few.** Edges of one kind into one node join into one line, and an edge from every state is a sentence
  with a stub.
- **The figure explains itself.** A legend is drawn from the roles, marks and kinds the source uses, and notes stand
  in a panel of their own.
- **A check asks for what is missing**, such as a node with no sentence or a mark the legend has no words for.

## Contents

- [Where it comes from](#where-it-comes-from)
- [What an author and a host get](#what-an-author-and-a-host-get)
- [Decisions](#decisions)
- [An example](#an-example)
- [The file](#the-file)
- [The body](#the-body)
- [Nodes](#nodes)
- [The path](#the-path)
- [Edges](#edges)
- [Around the graph](#around-the-graph)
- [How it is drawn](#how-it-is-drawn)
- [Problems](#problems)
- [What an agent is given](#what-an-agent-is-given)
- [How an agent comes to write one](#how-an-agent-comes-to-write-one)
- [From a flowchart](#from-a-flowchart)
- [The layout](#the-layout)
- [The trial](#the-trial)
- [Target figures](#target-figures)
- [What stays out](#what-stays-out)
- [Open questions](#open-questions)
- [Sources](#sources)

## Where it comes from

On Dec 31, 2026, the owner compared two pictures of one subject, the life cycle of a unit of work in AgentDriver. An
agent had drawn the first as SVG, with every box and line placed by hand. The second was a Mermaid flowchart of the
same subject. The owner said of the first: "I think it just pops better, it has lots more information", and "I think
we could create a design language for this".

What the hand figure did that the flowchart could not say:

| The hand figure | A flowchart |
|---|---|
| A node has a name and a sentence under it | A node has one label, so the agent wrote the name, a colon and the sentence into it, and the box wrapped to six centred lines |
| The main path runs straight down the middle | Ranks follow the edges alone. A node that nothing points to is at the top, and the main path is not drawn as a path |
| Waits that return stand on the left, and failures on the right | A node's side follows the order the layout found |
| Three edges with one target and one meaning are one line with one label | Each edge has a route and a label box of its own |
| "cancel" from every state is a sentence and a dashed stub | An edge from a node named "any state" |
| Colour says a node's role and an edge's kind, and a legend names each | `classDef` with colours the author picks, and no legend |
| A title, a panel of notes, a short strip of a second sequence and a line of sources | No place for anything that is not a node or an edge |

The hand figure also held more: about 22 states against the flowchart's 13 nodes.

The hand figure has costs of its own. Its author chose the coordinates of every box, line and text. Adding one state
means placing the boxes below it again. Nothing reads the SVG back as states and edges, so nothing can check it,
convert it or animate it.

**Why not hints on a flowchart.** A hint tells the layout where to put what the flowchart already holds. It cannot
add the sentence, the role, the legend or the notes, which the grammar has no place for. A hint is also optional, so
an agent that leaves it out gets the plain flowchart again. In a type of its own the places for that information are
part of the grammar, and a check asks for the ones a source leaves empty.

## What an author and a host get

- An author writes a figure in about forty lines, with no coordinate and no colour, and gets the main path straight,
  the side paths in columns, joined lines, a legend and notes.
- Adding a state is one line of source, and the figure lays out again.
- A figure with no styling still looks finished, because the role of a node and the kind of an edge decide how each
  is drawn, in every look.
- The legend is always right. It lists what the figure uses and nothing else, and a mark with no words is an error.
- A source outside the language is reported with its line and column and with what to write in its place.
- An agent that has never seen the language learns it from `stm`: a reference of one page, a check, and a skill that
  says when to write a figure and when to write Mermaid.
- A host draws the source as SVG in both SVG outputs and in every look, in a `mermaid` fence and in a fence of the
  type's own.
- The same source gives the same SVG in .NET, TypeScript and Dart, because the type is written in the subset
  InauguralSwim transpiles.

## Decisions

The owner's decisions are quoted with the date. The others are this document's, and a review of it or the trial can
change any of them.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | A type or hints | A diagram type of its own, not a look and hints on `flowchart` and not rules for hand-drawn SVG alone | The owner's, Dec 31, 2026, chosen from the three on a card as "A type of its own" |
| 2 | The keyword | `figure` | This document's. It is the word for a picture that explains, and no Mermaid type has it |
| 3 | The source format | YAML after the keyword line, as `mockup` has | This document's, until [The trial](#the-trial) |
| 4 | What the source may say | Meaning only: names, sentences, roles, marks, kinds, the path and notes. No colour, size, coordinate or route | This document's. Every rule of [How it is drawn](#how-it-is-drawn) reads meaning, so a figure cannot be drawn against the rules |
| 5 | A node's spelling | One line: a key of the id, the role and the marks, as `checks.work.runner`, whose value is the sentence | This document's, after `mockup`'s decision 8, which spells an element `div#main.card` |
| 6 | The roles | A closed set, `work`, `wait`, `decision`, `end` and `point`, which every look draws | This document's. An open set would need a colour from the author, which decision 4 rules out |
| 7 | The main path | At most one, named by `path` | This document's. [Open questions](#open-questions) asks about a second |
| 8 | The legend | Drawn from what the source uses, with the author's words for each | This document's |
| 9 | A figure in a `mermaid` fence | `Mermaid.CoreModules` lists the type's module, so `Mermaid.Default` draws a figure in a `mermaid` fence | This document's, after `mockup`'s decision 29, where the owner called a refusal in a `mermaid` fence wrong |
| 10 | The example | A pull request's life cycle, not the hand figure's own subject | This document's. The hand figure shows another project's internals, and its rules are what this design needs |

## An example

```yaml
---
title: Life cycle of a pull request
---
figure
subtitle: A repository with required checks and a merge queue.
legend:
  work: something runs
  decision: waits on a person
  point: rules are checked
  runner: Uses a CI runner
path: [draft, checks, review, merge-rules, queued, merging, merged]
nodes:
  - draft.wait: Not ready. No reviewer is asked yet.
  - checks.work.runner: The required checks run on the head commit.
  - review.decision: A reviewer approves or asks for changes.
  - merge-rules.point: merge rules
  - queued.wait: Waits in the merge queue for its turn.
  - merging.work.runner: The queue tests it on the tip of main.
  - merged.end: main holds the change.
  - changes-requested.wait: Back with the author, who pushes a fix.
  - conflicted.wait: main moved, and the branch no longer merges. The author rebases.
  - failing.decision: A required check failed. The author reruns the job or pushes a fix.
  - closed.end: Closed without a merge.
edges:
  flow:
    - draft -> checks: marked ready
    - checks -> review: checks passed
    - review -> merge-rules: approved
    - queued -> merging: its turn
    - merging -> merged: passed on main's tip
    - review -> changes-requested: changes requested
    - changes-requested, conflicted -> checks: a new push runs the checks again
    - failing -> checks: rerun, new push
    - any -> closed: close
  fail:
    - checks -> failing: check failed
    - merging -> failing: failed in the queue
    - queued -> conflicted: main moved
notes:
  - A push to the branch in any state starts the checks again and drops the approvals of the older head.
  - The queue tests each pull request on top of the ones ahead of it.
  - Who may approve and which checks are required are the branch's rules, which the point reads.
```

The picture below is a reference placed by hand, as the hand figure was. STM does not draw it. It is the bar the
rules of this design are held to: a build of the type is good when a reader picks its drawing of this source as often
as the reference.

![The life cycle of a pull request as a figure: six states down the middle from draft to merged with a point named merge rules between review and queued, the states changes-requested and conflicted on the left with one joined line back to checks, the state failing on the right with two failure lines joined into it, a panel of three notes, the end closed with a dashed stub and the words "close: from any state that has not ended", and a legend of the roles, the point, the mark and the failure kind](figure/pull-request.png)

[figure/pull-request.svg](figure/pull-request.svg) is the picture's SVG.

What the reference shows of the rules:

- The seven nodes of `path` stand in one column, and each hop's label is beside its line.
- `merge-rules` is a point, drawn as a small diamond on the line with its name beside it.
- The two edges into `checks` from the left share their text, so they are one line with one label.
- The two failures into `failing` are one line. Each keeps its own text where it starts.
- `any -> closed` is the sentence "close: from any state that has not ended" and a stub.
- The legend has the four roles in use, the point, the mark `runner` and the kind `fail`, and no entry for `flow`.

## The file

A file has three parts, in Mermaid's order, as a mockup's has:

1. **The front matter**, optional, between two `---` lines, with `title`, `config` and `animation`.
2. **The keyword line**, `figure`. It is the type's detector.
3. **The body**, which is one YAML mapping to the end of the file.

The type's module is in the core and `Mermaid.CoreModules` lists it, as decision 9 has it. The file type is `.figure`
and the fence name this design gives a host is `figure`, besides `mermaid`.

## The body

| Key | Holds | Needed |
|---|---|---|
| `subtitle` | One line under the title | No |
| `direction` | `down` or `right`, the way the path runs. `down` when it is left out | No |
| `nodes` | The nodes, as [Nodes](#nodes) gives | Yes |
| `path` | The ids of the main path in order, as [The path](#the-path) gives | No |
| `edges` | The edges by kind, as [Edges](#edges) gives | No |
| `legend` | The author's words for a role, a mark or a kind, or `false` for no legend | Only for a mark |
| `notes` | Paragraphs of the notes panel | No |
| `sources` | One line under the figure that says what it was read from | No |

An unknown key is an error, with the keys the body takes.

## Nodes

A node is one line of `nodes`. Its key is the node's id, then its role, then its marks, joined with dots. Its value
is the node's sentence.

```yaml
nodes:
  - checks.work.runner: The required checks run on the head commit.
```

- **The id** is drawn as the node's name. An id is letters, digits, `-` and `_`.
- **The sentence** is drawn under the name. It wraps to the node's width, and a node of more than three lines gets
  the warning `LongText`.
- **The role** is one of the table below. A node without one is a `wait`.
- **A mark** is any other word after the id. It is drawn as a small dot in the node's corner, and `legend` must give
  its words.

| Role | It says | Drawn |
|---|---|---|
| `work` | Someone or something is working | A box |
| `wait` | Nothing happens until an event | A box |
| `decision` | It waits on a person's choice | A box |
| `end` | Nothing follows | A box |
| `point` | A check that takes no time, between two nodes | A small diamond on the line, with its sentence beside it as its name |

Each look gives each role a fill and an outline. It tells the roles apart by more than hue, as the looks do today
for the classes `idle`, `active`, `done` and `blocked`. The reference tells them apart by colour alone, and a build does better.

The long form is a mapping, for what one line cannot hold:

```yaml
nodes:
  - failing.decision:
      name: failing checks
      text: A required check failed.
      lines: [The author reruns the job., The author pushes a fix.]
      side: right
```

| Key | Holds |
|---|---|
| `name` | The name drawn, when it is not the id |
| `text` | The sentence |
| `lines` | Short lines drawn under the sentence, each on a row of its own |
| `side` | `left` or `right` of the path, when the author must fix it |

## The path

`path` names the nodes of the main path in order. A figure without one is laid out by its edges alone, as a
flowchart is.

- **Every hop of the path is an edge**, whether `edges` lists it or not. `edges` lists a hop to give it a text.
- **The path is drawn in one column**, or one row when `direction` is `right`. Its nodes have one width and its line
  is heavier than the others.
- **A node off the path stands beside the path node it is joined to**, in a column to the left or to the right.
- **A path that visits a node twice, or names a node `nodes` does not have, is an error.**

## Edges

`edges` is a mapping from a kind to a list. An edge is one line: its key is the ends with `->` between them, and its
value is its text.

| Kind | It says | Drawn |
|---|---|---|
| `flow` | The ordinary way on | The look's line colour |
| `fail` | Something went wrong | A colour of its own in each look, with its text in that colour |
| `act` | A person steps in | A second colour of its own, with its text in that colour |

- **Several sources** are written with commas, `changes-requested, conflicted -> checks`. It is one edge for each.
- **`any` as the source** is an edge from every node that is not an `end`. It is never drawn as lines. STM writes the
  text, a colon and "from any state that has not ended" over a dashed stub into the target.
- **More than three sources** are drawn the same way, with the sources named in the sentence.
- **Edges of one kind into one node join into one line.** Those with the same text share one label on the joined
  line. Those with different texts keep each text where the edge starts.
- **An edge with no text** is drawn without a label.
- **The legend names a kind** only when the figure uses it, and never names `flow`.

## Around the graph

- **The title and the subtitle** are drawn at the top left.
- **The legend** is one row under them. It has an entry for each role, mark and kind the figure uses. A role's or
  a kind's entry starts with its own word, such as Work or Failure, and what `legend` gives follows it after a colon,
  as "Work: something runs". A mark's entry is its words from `legend` alone.
- **The notes** are a panel with the heading Notes. STM puts it in the largest room the columns leave, and never over
  a node or a line.
- **The sources line** is drawn small under the figure.

## How it is drawn

These are the rules a build draws by. Each reads what the source says and nothing else.

1. **The path first.** It is straight, in the middle, and heavier than every other line.
2. **Two columns beside it.** A node off the path is in the rank of the path node it is joined to. Nodes whose lines
   join stand in one column, and the columns are kept even.
3. **Every line is level or upright**, as DeathRattleDazzle draws them.
4. **A label is beside its line**, at the end where the edge starts, in the colour of its kind.
5. **One line into a node for each kind**, with a dot where a line joins another.
6. **Colour only with meaning.** A fill says a role, a line's colour says a kind, and nothing else is coloured.
7. **Three weights.** Path nodes and the path's line are strongest, side nodes and their lines come next, and the
   legend, notes and sources are lightest.
8. **Names in one face, sentences in another.** A name is drawn in the look's monospaced face, because a name in an
   explaining figure is most often an identifier. `names: plain` in the body draws it in the text face.
9. **Boxes of a column have one width**, and every box and line is on a grid of 4.
10. **Text at a contrast of at least 4.5 to 1**, as every look of STM's own gives.

Rule 2 is the least certain. The reference's columns were chosen by hand, and [The layout](#the-layout) says what has
to be found out before the rule is fixed.

## Problems

A problem has a line, a column, a code and a message that says what to write, as a mockup's problems do.

```text
pr.figure:9:5: error UnknownRole: 'working' is not a role. The roles are work, wait, decision, end and point.
pr.figure:9:5: error MarkWithoutWords: The mark 'runner' has no words. Add 'runner: <what it says>' under legend.
pr.figure:27:7: error UnknownNode: The edge 'queued -> conflict' names no node 'conflict'. Did you mean 'conflicted'?
pr.figure:14:5: warning NoSentence: The node 'queued' has no sentence. Say in one sentence what happens here.
pr.figure:31:7: warning LongLabel: The text of 'review -> changes-requested' has 9 words. An edge's text is 4 or fewer.
```

- **Errors** refuse the render: YAML the reader refuses, an unknown key, role or kind, a mark without words, an id
  used twice, an edge or a path that names no node, and a path that visits a node twice.
- **Warnings** come with the picture: `NoSentence`, `LongText`, `LongLabel`, `Unreached` for a node no edge reaches,
  `UnusedLegend` for words of a role, mark or kind the figure does not use, `NoPath` for a figure of more than six
  nodes without a `path`, and `Crowded` for a figure of more than 24 nodes, which says to split it.
- **Limits** are `ResourceLimits`', as for every type.

`NoSentence` is what makes a figure hold more than a flowchart. An agent that writes a bare graph is told, node by
node, what a reader would ask.

## What an agent is given

An agent has not seen this language where it learned to write, as `mockup`'s design says of that type. So it comes
from STM, in the three forms a mockup has:

- **A reference of one page**, `stm figure --reference`, written from the tables the parser reads and held to them by
  a test. It gives the keys, the roles, the kinds, the forms of a node and an edge, and one worked example.
- **Problems that say what to write**, `stm figure --check`, in the form above, with `--json`.
- **A skill**, `src/SplashTheMusical/skills/splashthemusical-figure/SKILL.md`, beside the animation's. It says how to
  write a figure and, first, when.

## How an agent comes to write one

The owner asked on Dec 31, 2026: "How do we get the agent to reach for the diagram tool and generate this master
piece instead of mermaid.js?" An agent writes Mermaid for three reasons, and each has an answer.

| Why an agent writes Mermaid | What changes it | Whose part |
|---|---|---|
| The host's prompt names the `mermaid` fence as the way to show a diagram | The prompt names the `figure` fence beside it, with one sentence that says when: to explain how something works, such as a life cycle, a pipeline or a procedure. Mermaid stays for a sequence, an ER diagram, a gantt chart and a graph with no main path | The host's |
| A fence costs no tool call, and a hand-drawn SVG costs a long run | A figure is a fence too. The host draws a `figure` fence as it draws a `mermaid` one, and decision 9 draws a figure in a `mermaid` fence | The host's and STM's |
| It has seen Mermaid and not this language | The reference, the check and the skill of [What an agent is given](#what-an-agent-is-given) | STM's |

Two more parts are STM's:

- **The skill's first section is when.** It lists the questions a figure answers and the ones Mermaid answers, so an
  agent that loads it picks before it writes.
- **A flowchart that should have been a figure is told so.** [From a flowchart](#from-a-flowchart) gives the
  conversion, and `stm` can name it when a flowchart's labels hold a name, a colon and a sentence.

Whether an agent then writes a figure is measured, not assumed. [The trial](#the-trial) counts it.

## From a flowchart

An agent writes a Mermaid flowchart by habit. `stm figure --from-flowchart flow.mmd` converts one into a figure it
can finish, as `stm mockup --from-html` converts a prototype.

- A label of a name, a colon and a sentence becomes the id and the sentence.
- A `classDef` class becomes a role where its name is a role's, and a mark with the warning `MarkWithoutWords`
  otherwise.
- The longest chain of the graph becomes `path`.
- A node that stands for "any state", with edges to ends alone, becomes `any`.
- A dotted edge keeps the kind `flow`, and an edge into a node of the class `fail` or `error` becomes `fail`.
- Every node the conversion gives no sentence gets `NoSentence`, which tells the agent what to add.

## The layout

This is the part of the design with the most unknown. What DeathRattleDazzle does today, from
[death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md):

- It draws every edge level or upright, and gives each end a place of its own on its node's side.
- `dread.joinTargets` joins the edges into one node that have one line style and no label, and `dread.trunk` does it
  for the edges that leave one node.
- `DreadOptions.KeepOrder` keeps the order of the nodes of a rank.
- It does not read `LayoutGraph.SameRank`, and a `LayoutGraph` has no way to name a path.

What a figure needs that it does not do:

| Need | Today |
|---|---|
| A named path held in one straight column | Nothing holds it. A chain is often straight, and no rule makes it so |
| A node off the path in the rank of the path node it is joined to, on a chosen side | Ranks follow the edges, and the order stage chooses the side |
| A joined line that carries a label, and joined edges that each keep a text at their start | Only edges with no label join |
| A point drawn on a line, taking the room of a diamond and not of a box | A node is a box of its measured size |
| A stub with a sentence, and panels placed in the room the graph leaves | Not part of a graph layout |

Two ways to get there, which a spike must choose between:

- **In DeathRattleDazzle.** A `LayoutGraph` gains a path and a side for a node, and the stages hold them. The figure
  then gains every rule the engine has, and every graph type could name a path later. The engine's kept stages are
  held to a reference of mermaid 13's `layered`, so each new rule needs a switch that is off for that reference.
- **A layout of the type's own.** It places the path as a column and the side nodes in two columns by the rules of
  [How it is drawn](#how-it-is-drawn), and it routes the lines between fixed boxes. It is small, and it is exactly
  the rules. It needs lines routed between boxes it has placed. Whether the layout project's routing stages can route
  between boxes they did not place is not known.

The spike draws the example and the two other [target figures](#target-figures) both ways as far as each goes, and
counts the drawing faults of each with the research folder's faults. It changes no file of `src`.

Whichever is chosen is written in InauguralSwim's subset from its first commit, with `swim check` on its folder, as
the layout project's engines are.

## The trial

`mockup` had a trial: fresh agents wrote screens from the design, and what they wrote by habit changed the language,
as its decision 26 records. A figure has two questions for one.

**Which syntax.** Each agent gets the reference, a check that reports problems, and a subject to explain from a
short text. It gets no picture. Two syntaxes are tried, each with two models:

- **YAML**, as [An example](#an-example) has it.
- **Lines**, in a flowchart's hand: `checks[work, runner]: The required checks run on the head commit.` for a node
  and `checks --> failing : check failed` for an edge, under headings for the path, the kinds and the notes.

What is counted for each run: the problems of the first check by code, the checks until none is left, what the agent
wrote that the language does not have, and whether the figure says what the text said.

**Whether an agent writes one at all.** Each agent gets a host's prompt and a request such as "explain how a pull
request gets merged here". One prompt names only the `mermaid` fence. The other names the `figure` fence too, with
the one sentence of [How an agent comes to write one](#how-an-agent-comes-to-write-one). What is counted is what
each agent writes: a figure, a flowchart, prose or a hand-drawn SVG.

The trial needs a parser and a check, and no layout. Its agents do not see a drawing, as an agent in a host mostly
does not.

## Target figures

A language made from one figure may be that figure's template. Three targets hold it to more, each with a reference
placed by hand before the layout is built:

1. **A life cycle** with a main path, returns and failures. [An example](#an-example) is its reference.
2. **The parts of a system**, in groups, with one request's way through them as the path. It tests groups, and a
   path that crosses them.
3. **A procedure with choices**, a short path where each decision leaves to an end of its own. It tests many ends,
   few returns and a legend of marks.

The research folder's rule holds here: "The best drawing of a case, whoever drew it, is the bar for that case." The
references are that bar. With a reference as an entrant, its pick page could put a build's drawing beside one
without saying which is which.

## What stays out

- **Colours, sizes, coordinates and routes in the source**, as decision 4 has it. A figure that needs one is a
  hand-drawn SVG, or the rule that drew it badly is fixed.
- **Groups**, until the second target shows what they need.
- **More than one path.**
- **A second graph in one figure**, such as the hand figure's strip of five boxes above its main graph. It is two
  figures, or a later design.
- **Animation of its own.** The front matter's `animation:` block is every type's, and `walk` along `path` is the
  preset that fits. Its targets are a later part.
- **A figure in mermaid.js.** `mockup` has an npm package for `registerExternalDiagrams`, and a figure can follow it
  once it is built.
- **Reading the subject.** The hand figure was rich because its agent read the code first. The type gives that
  reading a place to go and asks for it with `NoSentence`. It does not do it.

## Open questions

1. **The name.** `figure` is also HTML's tag, which a mockup reads. Is there a better word for a picture that
   explains?
2. **The roles.** Are `work`, `wait`, `decision`, `end` and `point` the right five for the second and third targets,
   which are not life cycles?
3. **The side of a node.** Can a rule choose it as well as a person does, or is `side` written most of the time?
4. **A second path.** A system with a request's way and a reply's way has two. Is the second a path, or a kind?
5. **The kind `act`.** The hand figure coloured a person's step apart from a failure. Does a second coloured kind
   earn its legend entry?
6. **Where the notes go** when the columns leave no room.
7. **The look.** Does a figure draw in mermaid.js's look when a host names none, or in one of STM's own, since no
   mermaid.js drawing of it exists to match?

## Sources

- [docs/mockup.md](mockup.md), for a type of STM's own: its file, its decisions, its problems, what an agent is
  given, the conversion from HTML and its trial.
- [docs/death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md), for what the layout draws, its settings and
  what it does not do.
- `src/SplashTheMusical/Diagrams/ILayoutEngine.cs`, for what a `LayoutGraph` can say.
- `src/SplashTheMusical.Layout/DeathRattleDazzle/DreadOptions.cs`, for `KeepOrder` and the other options.
- [site/guide/looks.md](../site/guide/looks.md), for what every look gives and the classes `idle`, `active`, `done`
  and `blocked`.
- [research/README.md](../research/README.md), for faults, metrics and the pick page.
- `src/SplashTheMusical/skills/splashthemusical-animate/SKILL.md`, for the form of a skill.
- [docs/adding-a-diagram-type.md](adding-a-diagram-type.md), for a module's parts.
