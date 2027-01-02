# The figure diagram type

Dec 31, 2026. This is the design of a diagram type of STM's own. It gives the type's goal, its source, every
arrangement a figure can have, the rules of its drawing, what an agent is given and what is not known yet.
ipjohnson/SplashTheMusical#1122 tracks it.

**What is built.** STM parses, checks and writes a figure with [a main path](#a-path-with-blocks-beside-it),
[questions over outcomes](#questions-over-outcomes), [tracks](#tracks-on-shared-stages),
[lanes on one clock](#lanes-on-one-clock), [a map](#a-map-with-a-route) or [blocks inside blocks](#nesting), in
`src/SplashTheMusical/Diagrams/Figure`. It [lays them out](#the-layout) and [draws them](#what-a-render-draws) in every
look and in both SVG outputs. The `strip`, the `panels:`, the `count` and the `callout` of lanes are not drawn yet: a
render refuses a figure that has one, and `stm figure --check` gives the warning `NotBuilt` for each. The routes of a map
place its groups, and their steps stand under it by number. The lines of the steps are not drawn yet. `FigureBuilder`
there builds a figure with a path in code. `stm figure --reference` prints the language and `stm figure --check` the
problems of a file, in `src/SplashTheMusical.Commands`. `stm figure --from-flowchart` there
[converts a flowchart](#from-a-flowchart). The skill `splashthemusical-figure` says when to write a figure and how.
[corpus/figure](../corpus/figure/README.md) holds the figures that tests read.

[enhanced-diagrams.md](enhanced-diagrams.md) says when to write a figure and when to write a Mermaid type, and it holds
the words the two share. The names here that [Decisions](#decisions) does not mark as the owner's may change.
[The trial](#the-trial) says what fresh agents wrote, and what it changed. [What a figure costs](#what-a-figure-costs)
gives the time and the tokens of one.

## Summary

A `figure` is a picture that explains how something works: a life cycle, a set of choices, a day at a machine or the
parts of a system. An agent or a person writes what the figure says, and STM decides where everything goes and how it
looks.

- **It is a diagram type of STM's own.** mermaid.js has no such type, so it has no upstream grammar and no oracle
  case, as `mockup` has none.
- **The source is plain lines.** Everything after a line's first colon is text, so text needs no quotes.
- **A block says more than a label.** It has a name, a sentence and a role, and it may carry marks and rows.
- **The author states meaning and never style.** The source has no colour, no size, no coordinate and no route. A role
  or a kind names a tone of a closed set, and the look draws it.
- **A figure has one arrangement.** A main path is one of six. The others are questions over outcomes, tracks, lanes on
  one clock, a map with a route, and nesting.
- **Lines are few.** The author joins edges of one meaning into one line, and an edge from every state is a sentence
  with a stub.
- **The figure explains itself.** It stands in the frame that the enhanced Mermaid types have: a title, a subtitle, a
  legend drawn from what the figure uses, notes, sources and what was left out.
- **A check asks for what is missing**, such as a block with no sentence or a mark with no words.

## Contents

- [Where it comes from](#where-it-comes-from)
- [What an author and a host get](#what-an-author-and-a-host-get)
- [When to write one](#when-to-write-one)
- [Decisions](#decisions)
- [An example](#an-example)
- [The file](#the-file)
- [The lines](#the-lines)
- [The frame's words](#the-frames-words)
- [Roles, kinds and marks](#roles-kinds-and-marks)
- [Blocks](#blocks)
- [Edges](#edges)
- [The arrangements](#the-arrangements)
  - [A path with blocks beside it](#a-path-with-blocks-beside-it)
  - [Questions over outcomes](#questions-over-outcomes)
  - [Tracks on shared stages](#tracks-on-shared-stages)
  - [Lanes on one clock](#lanes-on-one-clock)
  - [A map with a route](#a-map-with-a-route)
  - [Nesting](#nesting)
- [How it is drawn](#how-it-is-drawn)
- [Problems](#problems)
- [What an agent is given](#what-an-agent-is-given)
- [How an agent comes to write one](#how-an-agent-comes-to-write-one)
- [From a flowchart](#from-a-flowchart)
- [The layout](#the-layout)
- [What a render draws](#what-a-render-draws)
- [The trial](#the-trial)
- [What a figure costs](#what-a-figure-costs)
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
add a part the grammar has no place for. A hint is also optional, so an agent that leaves it out gets the plain
flowchart again. In a type of its own the places for that information are part of the grammar, and a check asks for the
ones a source leaves empty.

**Why more than a life cycle.** Six more figures were drawn by hand that day, each of a subject that Mermaid has no
type for. None of them fits a path with a column at each side. They share the frame, the roles and the blocks, and they
differ in how the blocks stand. That is what an arrangement is.

## What an author and a host get

- An author writes a figure in about forty lines, with no coordinate and no colour, and gets the main path straight,
  the side paths in columns, joined lines, a legend and notes.
- Adding a state is one line of source, and the figure lays out again.
- A figure with no styling still looks finished, because the role of a block and the kind of an edge decide how each
  is drawn, in every look.
- The legend is always right. It lists what the figure uses and nothing else, and a mark with no words is an error.
- A source outside the language is reported with its line and column and with what to write in its place.
- An agent that has never seen the language learns it from `stm`: a reference of one page, a check, and a skill that
  says when to write a figure and when to write Mermaid.
- A host draws the source as SVG in both SVG outputs and in every look, in a `mermaid` fence and in a fence of the
  type's own.
- The same source gives the same SVG in .NET, TypeScript and Dart, because the type is written in the subset
  InauguralSwim transpiles.

## When to write one

[The table of enhanced-diagrams.md](enhanced-diagrams.md#which-one-to-write) goes from the question a reader asks to
what to write. The boundary behind it is one test. A Mermaid type with comments is enough when the source without its
comments is still a correct diagram of the subject. A picture that needs a part Mermaid has no statement for is a
figure.

A figure is for a main path, for roles, for lines that join, for choices with their outcomes, for rows that act on each
other over time, and for one thing inside two others.

## Decisions

The owner's decisions are quoted with the date. The plan's are the choices of the plan that builds the type. The others
are this document's, or come from the counts of [the trial](#the-trial). A review or another trial can change any that
is not the owner's.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | A type or hints | A diagram type of its own, not a look and hints on `flowchart` and not rules for hand-drawn SVG alone | The owner's, Dec 31, 2026, chosen from the three on a card as "A type of its own" |
| 2 | The keyword | `figure`, with the title after it | This document's. It is the word for a picture that explains, and no Mermaid type has it |
| 3 | The source format | Plain lines, not YAML | The plan's. A sentence often holds a colon, which YAML needs quotes for, and a path reads in the order it runs |
| 4 | What the source may say | Meaning only: names, sentences, roles, marks, kinds, edges, times and notes. No colour, size, coordinate or route | This document's. Every rule of [How it is drawn](#how-it-is-drawn) reads meaning, so a figure cannot be drawn against the rules |
| 5 | The roles and the kinds | The author names them, and each has a tone of the closed set that [enhanced-diagrams.md](enhanced-diagrams.md#the-tones) gives | The plan's. Five fixed roles did not fit subjects that are not life cycles, and an open set of colours would break decision 4 |
| 6 | The frame and its words | Those of the enhanced Mermaid types, in [one table](enhanced-diagrams.md#the-words-shared-with-a-figure) | The plan's |
| 7 | The arrangements | Six, one to a figure | This document's, from the seven hand figures |
| 8 | The main path | At most one | The plan's. [Open questions](#open-questions) asks about a second |
| 9 | The legend | Drawn from what the source uses, with the author's words from the `role`, `kind` and `mark` lines | This document's |
| 10 | A figure in a `mermaid` fence | `Mermaid.CoreModules` lists the type's module, so `Mermaid.Default` draws a figure in a `mermaid` fence | This document's, after `mockup`'s decision 29, where the owner called a refusal in a `mermaid` fence wrong |
| 11 | The layout | A layout of the type's own, and not rules inside DeathRattleDazzle | The plan's, after a spike drew two life cycles with no overlap |
| 12 | The number of blocks | No limit but `ResourceLimits`' | This document's. A figure of 21 states drew without a fault in the spike, so a warning at 24 had no ground |
| 13 | The examples | Neutral, made-up subjects, and not the hand figures' own | The plan's. The hand figures show another project's internals |
| 14 | A heading after `left:` and `right:` | Taken, as after `path:` and `row:`, and it names what the side is about | The trial's. 5 Opus agents wrote one, on 10 lines, and the message that refused it made them drop what it said |
| 15 | A point that no edge leaves | The warning `Unreached`, and the reference says that a point is a rule with more than one answer | The trial's. 14 of 23 figures by Haiku had such a point, and it decides nothing. This document's own example had one too |
| 16 | Words of `point:` with no point | `UnusedWords` says to leave the line out, and no longer to write a point | The trial's. One agent did what the message said and added a point that decides nothing |
| 17 | `source:` | A file, a page or a person a reader can go to, and no line when there is none | The trial's. 15 of 23 figures by Haiku named something like "the description of the job". No check can tell, so the reference and the skill say it |
| 18 | A block named after a kind, such as `pay machine` beside `kind pay` | Still refused, with one problem that gives both ways out. Edges that use the name get no problem of their own | The trial's, from 2 runs. Taken as a block, `fail queued: main moved` would be a block too, and it is an edge with its arrow missing |
| 19 | A thing that goes round between its states, such as a lock | A `stateDiagram-v2`, named in the reference's first sentences and in the skill | The trial's. 5 of 6 Opus replies drew a door lock as a figure, and "no way is the usual one" did not stop them |
| 20 | What a host puts in its prompt | The whole page of `stm figure --reference`, and not its sentence alone | The trial's. None of 19 figures written from the sentence was valid, and 20 of 23 written from the page were |
| 21 | Two places of a track at one stage | `beside <stage> as <name>`, a line of its own that stands off the track's line | This document's. Two lines for one stage would read as a stage that the track has twice, and most of those are mistakes |
| 22 | Where the groups of a map stand | The route places them: right from group to group, and down inside a group in the source's order | This document's, from [the spike of Jan 1, 2027](#a-map-with-a-route), against five other ways |
| 23 | What an author can say about a place | `below` and the name of a group, and no row, no column and no side | This document's, from the same spike. It says what belongs together, and one of it did more than a row and a column for each group |
| 24 | A map with no route | An error that names `architecture-beta` and `flowchart` | This document's. The route is what places the groups |
| 25 | Where two chains of `nest` stand | The first closes in from the left, the second from the right, and what sits in both stands on the seam between them | This document's, from [the spike of Jan 1, 2027](#nesting), against three other ways |
| 26 | More than two chains | An error | This document's. A seam has two sides |
| 27 | A map before the lines of its routes are drawn | It is drawn with the steps under it and the warning `NotBuilt`, and the table of [enhanced-diagrams.md](enhanced-diagrams.md#which-one-to-write) keeps its `flowchart` | This document's. A map without its way answers half of its reader's question |
| 28 | A step that two routes share | It has one number, and each route's column has it in its place with a sentence. A second sentence says what happens there in that route | This document's. A reader follows one column from its first step to its last, and the line on the map needs one number |
| 29 | How routes are told apart | By the width and the dash of their stroke, and not by a colour | This document's. A colour in a figure is a role's or a kind's |
| 30 | An edge of a nesting that no line can be drawn for | It is left out, and the warning `NoRoomForEdge` names its two blocks | This document's. A line over a frame that holds neither block would say something false, and the rest of the figure still holds |

## An example

This is [corpus/figure/pull-request.figure](../corpus/figure/pull-request.figure).

```text
figure Life cycle of a pull request
subtitle: A repository with required checks and a merge queue.

role work = active: something runs
role decision = ask: waits on a person
mark runner: Uses a CI runner
point: rules are checked

path: From draft to merged
  draft: Not ready. No reviewer is asked yet.
  > marked ready
  checks [work, runner]: The required checks run on the head commit.
  > checks passed
  review [decision]: A reviewer approves or asks for changes.
  > approved > (merge rules)
  queued: Waits in the merge queue for its turn.
  > its turn
  merging [work, runner]: The queue tests it on the tip of main.
  > passed on main's tip
  merged [end]: main holds the change.

left:
  changes-requested: Back with the author, who pushes a fix.
  conflicted: main moved, and the branch no longer merges. The author rebases.
  review -> changes-requested: changes requested
  (merge rules) -> review: another approval is needed
  fail queued -> conflicted: main moved
  changes-requested, conflicted -> checks: a new push runs the checks again

right:
  failing [decision]: A required check failed. The author reruns the job or pushes a fix.
  closed [end]: Closed without a merge.
  fail join -> failing
    checks: check failed
    merging: failed in the queue
  failing -> checks: rerun, new push
  any -> closed: close

notes:
  A push to the branch in any state starts the checks again and drops the approvals of the older head.
  The queue tests each pull request on top of the ones ahead of it.
  Who may approve and which checks are required are the branch's rules, which the point reads.
```

STM draws it so, in the look `calm`. [In the look `midnight`](figure/pull-request-midnight.svg) it is dark.

![STM's drawing of the life cycle of a pull request: six numbered states down a band in the middle from draft to merged, with a diamond named merge rules between review and queued, the states changes-requested and conflicted on the left with one joined line back to checks and a panel of three notes under them, and the state failing on the right with two dashed failure lines joined into it over the end closed with its stub](figure/pull-request-calm.svg)

[corpus/figure/online-order.figure](../corpus/figure/online-order.figure) has 23 blocks: 4 in a row above the
path, 9 on the path and 10 beside it.

![STM's drawing of the life cycle of an online order: a row of four blocks from a visit to an order, nine numbered states down the middle from placed to kept with two points, the blocks restock, substitute, parcel shop and second try on the left over a panel of notes, and the blocks payment problem, support case, lost, returning, refunded and cancelled on the right with dashed failure lines and dotted lines where a person acts](figure/online-order-calm.svg)

[It is dark](figure/online-order-midnight.svg) in the look `midnight`. `mise run readme-figures` writes these, the two
each of [questions](#questions-over-outcomes), [tracks](#tracks-on-shared-stages) and [lanes](#lanes-on-one-clock), and
the four of [maps](#a-map-with-a-route) from the corpus.

The picture below is a reference placed by hand, as the hand figure was. It is older than STM's drawing, and it is the
bar the rules of this design are held to: a build of the type is good when a reader picks its drawing of this source as
often as the reference.

![The life cycle of a pull request as a figure: six states down the middle from draft to merged with a point named merge rules between review and queued with a line back to review, the states changes-requested and conflicted on the left with one joined line back to checks, the state failing on the right with two failure lines joined into it, a panel of three notes, the end closed with a dashed stub and the words "close: from any state that has not ended", and a legend of the roles, the point, the mark and the failure kind](figure/pull-request.png)

[figure/pull-request.svg](figure/pull-request.svg) is the picture's SVG.

What the reference shows of the rules:

- The blocks of `path:` stand in one column, and each hop's text is beside its line.
- `(merge rules)` is a point, drawn as a small diamond on the line with its name beside it. Its other answer leaves it
  at the side.
- The two edges into `checks` from the left share their text, so they are one line with one label.
- The two failures into `failing` are one line. Each keeps its own text where it starts.
- `any -> closed` is the sentence "close: from any state that has not ended" and a stub.
- The legend has the roles in use, the point, the mark `runner` and the kind `fail`, and no entry for an ordinary edge.

The reference is older than the line syntax and differs from it in two places. Its legend has an entry for a block with
no role, and it tells the roles apart by colour alone. A build has no such entry, and it gives each tone a sign.

## The file

A file has three parts, in Mermaid's order:

1. **The front matter**, optional, between two `---` lines, with `config` and `animation`. Its `title` is
   the figure's when the keyword line has none.
2. **The keyword line**, `figure` and the title. `figure` is the type's detector.
3. **The body**, which is every line after it.

The type's module is in the core and `Mermaid.CoreModules` lists it, as decision 10 has it. The file type is `.figure`
and the fence name this design gives a host is `figure`, besides `mermaid`.

`%% @look midnight` above the keyword line picks the look, as in every type. It is the one annotation a figure takes.
Every other comment line is a comment. A directive, `%%{init: …}%%`, stands on lines of its own.

## The lines

- **A line's first colon that a space or the end of the line follows ends its head.** All that comes after it is text.
  Text needs no quotes, and it may hold colons, commas, brackets and arrows.
- **Indented lines belong to the line above them that is indented less.** The indent is spaces, and two are enough. A
  body that is indented as a whole under its keyword line, as Mermaid's examples are, reads as one that is not.
- **A line with no indent** is one of three:
  - one of the figure's own words: `figure`, `subtitle:`, `source:`, `leftout:` and `direction:`
  - a definition: `role`, `kind`, `mark` and `point:`
  - the start of a part: `notes:`, or a line that [The arrangements](#the-arrangements) gives
- **A word that a figure has once** is given once: `subtitle:`, `direction:`, `point:` and each part. `source:` and
  `leftout:` may stand several times.
- **The lines with no indent stand in any order.** A block may have a role that a later line defines.
- **A blank line** means nothing. Put one where it helps a reader of the source.
- **A name may hold spaces, and most names need no quotes.** A name is in double quotes when it holds something that its
  line reads as syntax:

  | Where the name stands | Quote it when it holds |
  |---|---|
  | On any line | A comma, a round or square bracket, ` + `, `->`, or a colon that a space or the end of the line follows |
  | After `callout` | ` in ` too, because `in` stands before the lane |
  | Of a span | ` .. ` too. Without a role or a mark also a last word that starts with a digit, as `"Job 7" 08:02 .. 08:10`, because the time stands there |
  | A group of `map:` | ` below ` too, because `below` stands before the group it is under |
  | A stage on a line of a `track` | ` as ` too, because `as` stands before the track's own name for it, and a first word `beside` |
  | First on an indented line | A first word that such a line may start with: `any`, `at`, `break`, `join`, `note` or a kind, such as `fail` |

  So `count Drinks in the making:` and `handed over as put in a locker` need no quotes, and
  `callout Ben in "Waiting in line"` needs them. A name holds no double quote, because nothing escapes one.
- **In a text**, `` `code` `` is drawn in the monospaced face and `**words**` in bold.
- **A line with no indent that starts with another word is an error**, with the words that fit there. A block never
  stands with no indent. It is always under a part.

## The frame's words

These have the meaning and the drawing they have around a Mermaid type.
[The frame](enhanced-diagrams.md#the-frame) says how they stand.

| Line | It says |
|---|---|
| `figure Life cycle of a pull request` | The title |
| `subtitle: A repository with a merge queue.` | One sentence under the title: what the figure covers, or what to see in it |
| `notes:` with a row for each note | Something a reader should know about the whole figure |
| `source: The repository's settings page` | What the figure was made from: a file, a page or a person the reader can go to. Without one, leave the line out. It may stand several times |
| `leftout: A pull request from a fork` | What the subject has and the figure does not show. It may stand several times |

- **A note's heading** is what stands before its first colon, as `Why the queue: two changes may break each other`. A
  note with no colon has none.
- **A note about one block** is a `note:` line under the block.
- **The legend has no line.** It is drawn from what the figure uses.
- **A numbered mark has no line.** STM numbers a note or a callout that has no room where it belongs, and its text
  stands under the picture.

`direction: right` runs a path along a row. Lanes and tracks need no direction, and a figure of them that has the line
gets `UnusedWords`. `down` is what a figure has without it.

## Roles, kinds and marks

```text
role work = active: something runs
role decision = ask: waits on a person
kind refund = other: money goes back
mark stock: Holds the goods in stock
point: a rule decides
```

- **A role** says what sort of block this is. The author names it, gives it a tone and says what it means. The legend
  shows the name and the words, as "Work: something runs". Without the words it shows the name alone.
- **A kind** says the same of an edge. Its name is one word, because it stands first on an edge's line.
- **A role or a kind of the author's needs its tone.** One that STM knows keeps its own without one.
- **A mark** says one thing that is true of several blocks, whatever their roles are. Its words are needed, because it
  is drawn as a small sign in the block's corner.
- **`point:`** gives the words of the diamond that a point is drawn as.

**The tones** are `plain`, `active`, `ask`, `good`, `muted`, `other` and `fail`.
[enhanced-diagrams.md](enhanced-diagrams.md#the-tones) says what each means. A colour in place of a tone is an error.

STM knows these without a line. A line may give one of them words or another tone, as `role end: the change is over`.

| Word | On | It says | Tone |
|---|---|---|---|
| `end` | A block | Nothing follows. It is drawn as a pill | `good` |
| `wait` | A block or a span of time | Nothing happens until something else does. A span is hatched | `plain` |
| `flow` | An edge | The ordinary way on. It is what an edge has without a kind, and the legend never names it | `plain` |
| `fail` | An edge | Something went wrong | `fail` |
| `act` | An edge | A person steps in | `ask` |

**Two kinds of end.** `end` may stand beside a role, and then the role gives the tone. `kept [end]` and
`cancelled [end, stopped]` are both ends, and the legend tells them apart.

## Blocks

A block is one line. Its name comes first, then its role and its marks in brackets, then its sentence.

```text
support case [decision]: Someone at the shop decides what to do.
  Comes from: a late, a lost or a damaged parcel
  Leaves to: a second parcel, or the money back
  note: Most cases end within a day.
```

- **The name** is drawn first, and edges use it. A name in backticks is drawn in the monospaced face.
- **The sentence** says in a few words what happens there. A block of the figure without one gets a warning.
- **A block has one role at most**, besides `end` or `wait`, and any number of marks. It is not both `end` and `wait`.
  A block with no role is a plain card, and the legend has no entry for it.
- **An indented line is a row** of the block, drawn under the sentence. What stands before its colon is its heading. In
  `map:` and `nest` an indented line is a block inside the block, so the rows of such a block stand under `blocks:`, as
  [Nesting](#nesting) shows. A `note:` line stays a note of the block there too.
- **`packed + labelled`** is one block for two states that a reader need not tell apart. An edge may name either one,
  or both as the line has them.
- **A name stands once** among the blocks of a figure, so an edge that uses it can mean only one. Three names are not a
  second block:
  - a line of a [`track`](#tracks-on-shared-stages), which names a stage that `stages:` has,
  - a [span](#lanes-on-one-clock), whose name says whose time it is,
  - a block of [`nest`](#nesting) that sits in two chains, and its line under `blocks:`.

## Edges

An edge is one line: its ends with `->` between them, a colon and its text.

| Line | It draws |
|---|---|
| `review -> changes-requested: changes requested` | One line |
| `fail queued -> conflicted: main moved` | One line of the kind `fail`. A kind stands first |
| `changes-requested, conflicted -> checks: a new push` | One line that several sources join, with one text |
| `picking -> restock, substitute: goods are missing` | One line that splits to several targets |
| `carried -> second try -> parcel shop: no one is home` | Two edges in a row |
| `carried <-> second try: no one is home` | One line with an arrow at each end |
| `failing -> (merge rules): approved by an owner` | A line into a point |
| `any -> closed: close` | The sentence "close: from any state that has not ended" and a dashed stub into the target |
| `placed, paid, picking, restock -> cancelled: the customer cancels` | More than three sources are a sentence and a stub too, with the sources named |

**`join`** is several edges in one line, each with a text of its own:

```text
fail join -> support case: someone has to look
  handed over: not scanned for 2 days
  on the road: not scanned for 5 days
  carried: damaged
  -> lost: not found in 10 days
```

- **Each row is a source** and its text, which stands where the edge starts.
- **The text after the target** is the joined line's own, and stands on the line.
- **A row that starts with `->`** is an edge that leaves the joined line for another target.

**`any`** is the only source of its edge, which has one arrow. No `join` takes it.

**In a [nesting](#nesting)** an edge has one arrow, `->` or `<->`, between two blocks, with a kind and a text as here. It
takes no comma, no `join` and no `any`.

The author joins edges, with `join` or with commas. Edges on lines of their own stay lines of their own. An edge with no
text has no label.

## The arrangements

A figure has one arrangement, which its first line of the kind decides.

| Arrangement | Its lines | A reader asks | Its placement |
|---|---|---|---|
| [A path with blocks beside it](#a-path-with-blocks-beside-it) | `path:`, with `left:`, `right:`, `row:` and `table:` | What is the usual way, and what happens off it? | A rule, which a spike drew two figures by |
| [Questions over outcomes](#questions-over-outcomes) | `questions:` and `outcomes:`, with `trace` | Which case leads where? | A rule, which a spike drew one figure by |
| [Tracks on shared stages](#tracks-on-shared-stages) | `stages:` and `track`, with `table:` | How do these processes differ, stage by stage? | A rule, which is [built](#the-layout) |
| [Lanes on one clock](#lanes-on-one-clock) | `time` and `lane`, with `strip`, `panels:`, `count` and `callout` | How do these things hold each other up? | A rule, which is [built](#lanes-and-their-clock) but for `strip`, `panels:`, `count` and `callout` |
| [A map with a route](#a-map-with-a-route) | `map:` and `route`, with `blocks:` | Which parts are there, and which way does this go through them? | [A rule](#a-map-with-a-route), which is [built](#groups-and-parts). The lines of its routes are not drawn yet |
| [Nesting](#nesting) | `nest`, with `blocks:` | What sits inside what? | A rule, which is [built](#chains-and-their-seam) |

The path, the questions, the tracks, the lanes, the map and the nesting are built. The lines of a map's routes are
not drawn yet. A source with the lines of two arrangements is an error, and so is a source with none, which is told to
write a `flowchart` when none of them fits. `direction:` and `point:` say
nothing of another arrangement than a path, and get the warning `UnusedWords` there.

### A path with blocks beside it

One way through is the usual one. It runs straight down the middle, and what happens off it stands at its sides.

```text
figure How a lost key is replaced
subtitle: One building with one caretaker.

role work = active: someone does something
role stopped = muted: ended without a new key

row: Before it starts
  Key: Every tenant has two
  Report: By phone or at the desk
  Request: What this figure follows
  note: A key that is found within a day needs no request.

path: From the report to a new key
  reported: The tenant says which key is gone.
  > the caretaker reads it > (tenant check)
  ordered [work]: The locksmith cuts a key.
  > the key arrives
  ready: It lies at the desk for 30 days.
  > the tenant signs
  handed over [end]: The old key no longer opens the door.

right:
  refused [end, stopped]: The name is not on the lease.
  fail (tenant check) -> refused: not a tenant
left:
  wrong key: It does not turn.
  ready -> wrong key: the tenant tries it
  wrong key -> ordered: cut again
```

- **`path:`** has a heading or none. Its blocks stand in the order of the source.
- **A `>` line is the hop** between the block above it and the block under it. It holds the event, then a point in
  round brackets: `> approved > (merge rules)`. Either may be left out, and so may the line.
- **Every hop is an edge.** No other line repeats it. The blocks of a path and of a row take no other edge among them,
  so an edge stands under `left:` or `right:`.
- **A point is a rule with more than one answer.** One goes on along the path, and an edge that leaves the point gives
  each other one. Its name stands on one hop.
- **`left:` and `right:`** have a heading or none, as `right: When it goes wrong`. They hold the blocks of a side and
  the edges drawn on it. The author chooses the side. A good habit is what comes back on the left, and what goes wrong
  on the right.
- **`row:`** is a short second sequence above the path, for what leads up to it. Its blocks are joined in order. A
  `note:` line in it stands beside the row.
- **`table:`** is for facts that no block holds, such as what each size costs. It stands under the picture and above the
  notes, with a heading or none:

```text
table: The three sizes of plot
  Size: **Small** | **Middle** | **Large**
  A year costs: 40 euros | 90 euros | 170 euros, and 2 mornings of work
```

  A line is a row: what it compares, a colon, and its cells with ` | ` between them. The first row sets how many columns
  there are, and may name them. A row with another count is an error that says both counts, and so is an empty cell.
  [garden-plot](../corpus/figure/garden-plot.figure) has one.
- **A path that visits a block twice is an error.** So is an edge that names no block.

**Not known yet:**

- Whether a rule can choose a block's side as well as an author does. Then `left:` and `right:` could be one part.
  [What a figure costs](#what-a-figure-costs) shows authors who had to draw first to choose it.
- How a row of more than about six blocks breaks, and what stands beside a path that runs along a row.
- Where a figure with a very long side column is better cut in two.

### Questions over outcomes

A list of questions is asked in order, and each answer leads to an outcome. The questions are rows, the outcomes are
columns, and what happens at an outcome is a table under its column.

```text
figure A payment is declined. What does the shop do?
subtitle: The shop asks from the top, and the first answer that fits decides.

role again = active: the shop tries again
role customer = ask: the customer acts
role over = muted: the order ends
mark held: The goods stay reserved

outcomes: What happens there
  same card [again, held]: The shop charges the card once more.
    Ends when: the bank answers
  another card [customer, held]: The page asks for another card.
    Ends when: the customer pays, or after 30 minutes
  call the bank [customer]: The page asks the customer to call.
    Ends when: the customer comes back
  cancel [over]: The goods go back on sale.

questions:
  Did the bank answer?
    No, and it was asked fewer than 3 times -> same card: after 2 s
    No, and it was asked 3 times -> another card
  What is the bank's reason?
    The card was reported stolen -> cancel
    The card has expired -> another card
    The amount is over the card's limit -> another card
    The bank wants to speak to the customer -> call the bank
    It gives none -> another card

trace The amount is over the card's limit: An order of 96 euros. The bank answered at once, so its reason decided.
```

[corpus/figure/book-donation.figure](../corpus/figure/book-donation.figure) has 20 answers and 7 outcomes. STM draws it so
in the look `calm`, and [it is dark](figure/book-donation-midnight.svg) in the look `midnight`.

![STM's drawing of where a given book goes: twenty numbered answers in five groups, each with a level line to a dot on the upright line of its outcome, which gets wider with each answer and ends in a box with the outcome's name. Under the seven boxes is a table of what happens there, who does it and how long it takes. The numbers 1 to 18 are linked at the left, the row of answer 18 has an outline and a heavy line to the box of the shelf, which has the number 18 too, and a panel beside the table says what the case was](figure/book-donation-calm.svg)

- **`outcomes:` and `questions:`** have a heading or none, and a figure has both. They stand in any order.
- **An outcome is a block.** Its rows are the rows of the table, and outcomes that share a heading share the row.
- **A question holds its answers.** An answer is its words, `->`, one outcome and a text or none. The words may
  hold commas and brackets, and they are in double quotes only when they hold ` -> ` or a colon with a space after it.
- **A question is the whole line.** It may hold a colon and not end with one. It is in double quotes only when it holds
  ` -> ` or ends with a colon.
- **The words of an answer stand once in their question.** Two questions may have the same answer, such as `No`.
- **STM numbers the answers** through the whole list.
- **`trace`** follows one real case, and a figure has one at most. It names the answer that decided, by its words, which
  stand once in the figure then. The answers above it are drawn as asked, and those under it as not asked.
- **The columns** stand in the order in which `outcomes:` lists them. Another order may have fewer crossings, but the
  author's keeps outcomes together that belong together.

**Not known yet:**

- An answer that leads to another question and not to the next one. The list asks from the top, and a real tree has no
  form yet.
- Whether an answer that several questions share should be one row.
- How long the words and the text of an answer may be. No warning holds them yet.

### Tracks on shared stages

Several processes pass the same stages, and some skip one. Each process is a track, and the stages line the tracks up,
so a reader compares them stage by stage. A table under the tracks compares them in words, in the same columns.

```text
figure Three ways a parcel reaches a customer
subtitle: Read down a column for one way, and along a row to compare them.

role shop = active: the shop works
role carrier = other: the carrier works
role customer = ask: the customer acts

stages:
  Ready
    packed
    collected
  On the road
    sorted
    carried
  Arrived
    handed over

track To the door: A driver brings it.
  packed [shop]
  collected [carrier]: once a day
  sorted [carrier]
  carried [carrier]: by a driver
  handed over [customer]: at the door
  fail handed over -> sorted: no one is home, 2 times at most
track To a locker: The customer fetches it.
  packed [shop]
  collected [carrier]: once a day
  sorted [carrier]
  carried [carrier]: with many others
  handed over as put in a locker [customer]: a code opens it
track From the counter: The customer comes to the shop.
  packed [shop]
  handed over as waiting at the counter [customer]

table: The same three, in words
  It takes: 1 to 2 days | 1 to 2 days | 1 hour
  It costs: 4.90 | 2.90 | nothing
  When no one comes: It goes back after 2 tries | It goes back after 7 days | It stays for 14 days
```

STM draws it so, in the look `calm`. [In the look `midnight`](figure/parcel-ways-midnight.svg) it is dark.

![STM's drawing of three ways a parcel reaches a customer: three columns of blocks on five rows of stages in three bands, where a thin line of the third column passes the stages collected, sorted and carried, a dashed failure line goes back from handed over to sorted at the left of the first column, and a table under the columns compares them in words](figure/parcel-ways-calm.svg)

- **`stages:`** names the stages in order. After a stage's colon stand words that say what it is. A stage with stages
  under it is a group, which is a heading for them and no stage itself. A group holds no group. What follows `stages:`
  is a heading.
- **`track`** has the process's name, and after the colon one sentence that says what it is. A figure with one track
  gets the warning `OneTrack`.
- **A line of a `track`** names a stage it has, once in each track and in the order of `stages:`. `as` gives it the
  track's own name for it. Roles, marks, a sentence, and the rows and the notes under it are as in [a block](#blocks),
  but a stage needs no sentence. A stage the track does not name is passed with a thin line.
- **A stage that `stages:` does not have is an error**, which suggests the nearest one:

```text
  parcel.figure:20:3: error UnknownStage: The track 'To the door' names no stage 'sortd'. Did you mean 'sorted'?
```

- **`beside`** is a second place at a stage, such as where a job waits or is given up:

```text
  a few users [machine, users]: the staff first
  beside a few users as held back [wait]: The error count is above its limit.
```

  It stands off the track's line, at the right of the stage. Its line goes there and back, and only there when it is
  an `end`. A stage has one at most, and it gets `NoSentence` without a sentence.
- **An edge in a track** is one that does not go on to the next stage. It has one arrow between two of the track's
  stages, which it names by the stage or by the track's own name. A count stands in its text, as `2 times at most`
  does. An edge of no kind to the next stage is an error, because the track goes there by itself.
- **`table:`** has a row for each line, and a cell for each track with ` | ` between them. A row with too few or too
  many cells is an error, and so is an empty cell. A cell that holds ` | ` itself has it in backticks.

**Not known yet:**

- What seven tracks and more look like. [six-breads](../corpus/figure/six-breads.figure) has six, in blocks of 144. A
  block never gets narrower than that, so a figure of more tracks gets wider.
- Whether a stage's words belong under its name at the left, where they are drawn now, when a stage has a long sentence.

### Lanes on one clock

Several things run on one clock, and one holds another up. Each lane is a row of spans. A `gantt` shows rows of bars
too. It cannot show that the end of one bar starts another in a second row, or a second view on the same clock.

```text
figure Why coffee takes eleven minutes at eight
subtitle: Two baristas make two drinks at once. Ada waits for a place and not for her drink.

role making = active: a barista makes a drink
role cleaning = muted: the machine is cleaned

time 08:00 .. 10:20, tick 20 min

strip Ada's 11 minutes:
  in the line [wait] 08:02 .. 08:10: 8 min
  being made [making] 08:10 .. 08:13: 3 min

panels:
  08:00 .. 08:30, tick 5 min
  break: 1 h 30 min, and no one waits
  10:00 .. 10:20, tick 5 min: The quiet hour

lane The line: Has ordered, and waits
  Ada [wait] 08:02 .. 08:10
  Ben [wait] 08:03 .. 08:12
  at 08:10 -> The bar: Ada's turn
  at 08:12 -> The bar: Ben's turn
lane The bar: Two places
  Left
    Cleo [making] 08:01 .. 08:10
    Ada [making] .. 08:13
  Right
    Dan [making] 08:02 .. 08:12
    Ben [making] .. 08:16
lane The machine
  clean [cleaning] 10:05 .. 10:15: No drink can be made

count Drinks in the making: both places are taken
  of: The bar
  full at: 2

callout 08:03 in The bar: One order too many: The two places are taken for the next 7 minutes.
callout Ben in The line: He waits 9 minutes for a drink that takes 4.
```

STM does not draw the strip, the panels, the count and the callouts yet. This is what it draws of lanes, from
[corpus/figure/late-ferry.figure](../corpus/figure/late-ferry.figure), in the look `calm`.
[In the look `midnight`](figure/late-ferry-midnight.svg) it is dark.

![STM's drawing of a ferry that left late: three lanes named Ferry, Ramp and Crew under a clock from 08:30 to 09:20, where a green arrow leads from the end of docking to the start of lowered, a dashed red one from the start of jammed to the start of cutting the strap, and two green ones from the end of cutting the strap to the ramp and from there to the cars that drive on, and the last bar of the ferry has a torn edge](figure/late-ferry-calm.svg)

Two cases are larger: [corpus/figure/night-outage.figure](../corpus/figure/night-outage.figure) is a day of an incident
with a long quiet part, and [corpus/figure/poster-printers.figure](../corpus/figure/poster-printers.figure) is a pool of
printers over half an hour.

- **`time`** gives the clock from start to end. `..` with nothing after it runs on past the picture, which then ends
  at the last time the figure names. `tick 20 min` after a comma is the distance between two ticks, in `s`, `min` or
  `h`. Without it the drawing picks one. 200 ticks are the most.
- **A time has one of three forms**, and the `time` line decides which for the whole figure:

  | The form | `time` | A span |
  |---|---|---|
  | A clock time, with seconds or without | `time 08:00 .. 10:20` | `Ada 08:02 .. 08:10` |
  | A date with a clock time | `time 2027-03-03 12:00 .. 2027-03-04 12:00` | `asleep 2027-03-03 21:45 .. 2027-03-04 06:20` |
  | A number, of up to three decimals | `time 0 .. 30 min` | `Ada 2 .. 10` |

  The end of a span needs no date on the day of its start, and no time needs one when the whole clock is on one day.
  A number needs a unit only on the `time` line, and may have another one. A figure of more than one day has dates.
- **A span** is written as a block is, with a start and an end before its colon, and with rows and notes under it. A
  span with no start begins where the one above it ends, as `being made [making] .. 08:13`. One with no end, as
  `Ada 08:10 ..`, runs on past the picture. It has no role `end`.
- **A span's name** says whose time it is. It may stand in several lanes, as Ada's does, and again in one lane when the
  same one comes back. No edge uses it.
- **A row** of a lane is a name with its spans under it, as `Left` is. No span of a row runs into the next one. A lane
  has either rows or spans. In a lane with no rows, as `The line`, spans of different names may overlap, and STM gives
  those that do a row each. Two spans of one name may not, because one thing is not there twice at once.
- **`at`** is a moment. `at 08:20: text` marks it in its lane. `at 08:10 -> The bar: text` is a line from this lane to
  another, and says that one caused the other. A kind may stand before it, as `fail at 08:10 -> The bar: no milk`. A
  moment belongs to the whole lane, and not to one of its rows.
- **`note:`** under a lane is a note beside it.
- **`strip`** is one row over the lanes, to scale from its first start to its last end. It answers one question about
  the whole time, and it has spans alone.
- **`panels:`** cut the clock into parts, each with a scale of its own. `break` says what is not drawn between two
  parts, and one is asked for where two panels have time between them. Without `panels:`, one scale runs through. What
  no panel shows gets the warning `NotShown`.
- **`count`** draws how many spans of a lane run at each moment. STM counts them. `full at` is the level it points out,
  and the text after the name says what the level means.
- **`callout`** names its place, which is a time or a span, and its lane. A span it names must stand once in that lane.
  When it stands there twice, the callout gives a time. Its text may have a heading, as a note's. A Mermaid comment's
  `@callout` is the same word.

A span that ends before it starts is refused with both times, and so is one outside the clock or over another one:

```text
coffee.figure:28:5: error TimeOrder: The span 'Dan' ends at 08:02, before it starts at 08:12. Change one of them.
coffee.figure:26:5: error SpansOverlap: The span 'Ada' starts at 08:09, and 'Cleo' of line 25, which starts at 08:01 in the same row, ends at 08:10. Change a time, or move one of them to another row.
```

**Not known yet:**

- How many rows a lane gets before a reader loses the spans in it, when many of them overlap.
- Whether a moment should be held to a span that starts or ends at its time. The drawing joins it to one when there is
  one.

### A map with a route

The parts of a system stand in groups, and one request goes through them. Its steps are numbered, and their texts stand
under the map.

```text
figure How an order gets its label
subtitle: Follow the numbers. Every line that leaves the shop's frame goes to another company or to the customer.

map:
  The customer: At home, with a phone.
    Web page: Shows the goods and takes the order.
  The shop: One team runs it, in one data centre.
    In front: Answers within a second.
      Web server: Checks the basket and the prices.
      Order service: Knows the state of every order.
    Behind: Works while no one waits.
      Queue: Holds work for later.
      Label worker: Takes one job at a time.
    Order store [store]: Every order, for ten years.
  The bank: Another company.
    Card service: Charges the card.
  The carrier: Another company.
    Label service: Makes a label for each parcel.

route There: From the basket to the label
  Web page -> Web server: The page sends the basket.
  Web server -> Order service: The basket becomes an order.
  Order service -> Card service: The card is charged, and the bank answers at once.
  Order service -> Order store: The order is saved as paid.
  Order service -> Queue: A job is added, so a slow carrier holds no one up.
  Queue -> Label worker: The worker takes the job when it is free.
  Label worker -> Label service: The worker asks for a label, and asks again when no answer comes.
route Back: What the customer sees
  Label worker -> Order store: The label's number is stored with the order.
  Web server -> Web page: The page shows where the parcel is.
```

This is [corpus/figure/web-shop.figure](../corpus/figure/web-shop.figure). STM draws it so in the look `calm`, with
no lines between the parts yet. [In the look `midnight`](figure/web-shop-midnight.svg) it is dark.

![STM's drawing of the map of a web shop without the lines of its routes: the customer at the left, the shop in the middle with the groups in front and behind over the order store, and the bank over the carrier at the right, where the parts that a step joins across two groups stand at one height. Under it stand the seven steps of the route There and the two of the route Back, each with its number](figure/web-shop-calm.svg)

[corpus/figure/weather-warning.figure](../corpus/figure/weather-warning.figure) is a map of four groups and fifteen
parts, [drawn in the look `calm`](figure/weather-warning-calm.svg) and
[in the look `midnight`](figure/weather-warning-midnight.svg).
[corpus/figure/bike-repair.figure](../corpus/figure/bike-repair.figure) has two routes that share a step, and rows under
`blocks:`, [in the look `calm`](figure/bike-repair-calm.svg) and [in the look
`midnight`](figure/bike-repair-midnight.svg).

- **A block of `map:` with blocks under it is a group**, and every other block is a part. Groups may stand in groups, and
  a part may stand in none.
- **`[store]` and `[folder]`** after a part's name give it the shape of a store or of a folder. STM knows both words in a
  map, and the legend says what each means. A group has neither, and no role or mark of a map has one of the two names.
- **A `note:` line** under a part or a group is a note about it. It has more indent than the part, as the parts of a
  group have.
- **A group may have a role**, which gives its frame the colour of the role's tone, and marks.
- **`blocks:`** says more about a part or a group, as it does for [blocks inside blocks](#nesting): its rows, and a role, a
  sentence or a note that its own line leaves out. It adds no part. A line under a part in `map:` is a part inside it, so
  rows have no other place.
- **A `route`** has a name and its steps in order. STM numbers the steps through every route of the figure.
- **A step** may pass several parts, as `Web page -> Orders -> Queue: text`, with one number. It names parts and no group,
  it has one arrow's direction and no kind, and it goes to another part than the one it leaves.
- **The first route is the strongest line.** Each later one is thinner and has a dash of its own.
- **Two routes share a step** when it goes through the same parts in the same order in both. It has one number, which the
  first route gives it, and it stands in the column of each at its place in that route. A second sentence says what
  happens there in the second route, and stands in that route's column alone. Without one, the column has the sentence of
  the other route. `NoSentence` comes only when no route has one. A step that one route takes twice has two numbers,
  because the numbers of a route are its order.
- **`below`** puts a group of the map under another one, which it names: `The hall below The visitor: 1,800 seats`. It
  is the one word about a place, and most maps need none.

**The placement rule.** The route places the groups, and the author's order places what is inside one. A route runs
right from group to group and down inside a group:

1. **The first route starts in the first column.** Every other group of the map stands one column to the right of the
   group that a step first comes to it from. So groups that are reached from the same group share a column.
2. **A group that a later route starts in**, and that no step came to before, stands one column to the left of the group
   its step goes to. A group that no step touches stands at the foot of the first column.
3. **Inside a group is one column**, of its parts and of the groups in it, in the order of the source. So an author
   lists the parts in the order in which the route meets them.
4. **The groups of a column are sorted** by the height of the parts they are joined to, and by the order in which the
   steps meet them when two are equal.
5. **They move up and down until the most steps run level.** A group wants the height in the middle of those its steps
   ask for, the lower of two in the middle, and a step of the first route counts three times. The heights are packed
   with a least gap as [the side blocks of a path](#the-layout) are. This goes over the columns to the right, back, and
   to the right again.
6. **A group with `below` stands in the column of the group it names**, straight under it, and has no wish of its own.
   The first of the two that a step comes to gives the column of both.

A part that stands in no group follows the same rules as a group.

**What an author gives** is the route, the order of the parts and, where it helps, one `below`. A map with no route has
nothing that could place its groups. So it is an error, which says to write an `architecture-beta` or a `flowchart`.

**The lines of the spike** had these rules, which the step that draws routes can start from:

- A line runs on a grid of 20, leaves and enters a part at a place of its own, and never runs along another line or over
  the name or the sentence of a group.
- It takes the way that costs least: 1 for each 20 of its length, 3 for a bend, 8 for a crossing, 3 for each 20 inside a
  group where it neither starts nor ends, and 0.6 for each 20 right beside another line. After all are laid, each is
  laid again until nothing changes.
- A group's border stands between two lines of the grid, so a line crosses it and never runs on it.
- The number stands in the middle of the line's longest run, or as near to it as it is clear of everything else.
- A part is 200 wide. Two parts of a group stand 60 apart, and two groups of a column 80.
- The gap between two columns is the narrowest of 60, 100 and 140 for which a wider one saves no crossing and no bend.

![The reference for a map, placed by hand: the customer at the left, the shop in the middle with its web server and order service in a row over the order store, the queue and the label worker, and the bank and the carrier at the right, with seven numbered heavy steps, two dashed ones and their texts under the map](figure/map-web-shop.png)

This is the reference, which was placed by hand. [figure/map-web-shop.svg](figure/map-web-shop.svg) is its SVG. Below,
the rule places the same source. It is 980 wide and not 1,500, with half the bends:

![The same source placed by the rule: the customer, the shop and a third column with the bank over the carrier, where the shop's parts stand in one column, the steps between groups run level and those inside the shop run down](figure/map-web-shop-rule.png)

**What was tried.** The spike was a script that is not in this repository. It placed the reference's source and three
more, [a library that looks for a book](figure/map-library.figure), [a photo on its way to the front
page](figure/map-front-page.figure) and [a concert ticket with three
routes](../corpus/figure/concert-ticket.figure), with one router
for all ways but `dread`. Each cell has the crossings, the bends, the length of all lines and the size of the map
without its frame:

| Way | Web shop | Library | Front page | Concert |
|---|---|---|---|---|
| By hand | 0, 4, 2,240, 1,500 x 500 | - | - | - |
| A column for each group, in the order the route meets them | 0, 4, 1,960, 1,300 x 920 | 0, 8, 3,420, 1,540 x 410 | 0, 2, 860, 1,220 x 660 | 1, 9, 4,940, 1,620 x 1,040 |
| To the right inside a group too | 1, 3, 2,220, 1,780 x 460 | 0, 6, 2,640, 1,140 x 800 | 0, 1, 640, 2,180 x 300 | 3, 6, 5,720, 2,020 x 1,060 |
| `dread`, the best of four runs | 0, 8, 3,000, 2,060 x 350 | 0, 12, 2,274, 1,174 x 704 | 0, 4, 736, 2,230 x 269 | 2, 26, 7,985, 2,739 x 801 |
| A row and a column from the author | 1, 3, 1,740, 1,220 x 920 | 0, 7, 1,900, 900 x 680 | 1, 6, 1,020, 1,220 x 440 | 0, 9, 3,060, 1,230 x 1,200 |
| The rule, with the order in which the steps meet the parts | 0, 4, 1,640, 980 x 920 | 0, 5, 2,080, 900 x 920 | 0, 2, 860, 1,220 x 660 | 2, 9, 3,100, 980 x 1,300 |
| **The rule** | 0, 2, 1,620, 980 x 920 | 0, 5, 2,080, 900 x 920 | 0, 2, 860, 1,220 x 660 | 1, 6, 2,460, 980 x 1,280 |
| **The rule with one `below`** | - | 0, 4, 1,640, 900 x 800 | - | 0, 4, 1,780, 980 x 960 |
| The best of a search | 0, 3, 1,780, 700 x 920 | 0, 3, 1,920, 980 x 800 | 0, 0, 800, 980 x 640 | 0, 4, 2,020, 1,060 x 960 |

A map has an overlap only with `dread` running down, where 1 to 5 lines go through the words of a group. So the table
has its run to the right, which is the better of two: with and without room for the number on each line. The web
shop needs no `below`. One on the front page makes it 900 wide in place of 1,220, with as many bends.

- **`dread`** draws every source without a fault when it runs to the right, and it is not made for a route. It is the
  widest way on three of the four maps, and it has the most bends on all but one. It spreads the lines of a part over
  its side, so steps that could run level have two bends.
- **A column for each group** gets wide, and a group that others stand between is far away. A desk that asks four places
  needs lines around all of them.
- **To the right inside a group too** is short for one straight chain. It makes every map wide: 2,180 for the seven
  steps of the photo, which a page shows at less than half its size.
- **A row and a column from the author** costs 9 to 19 pairs of numbers for a map. The author has to draw the map first
  to know them, and a cell as tall as its row still puts groups far apart. It is also a place and not a meaning, which
  decision 4 keeps out.
- **The order in which the steps meet the parts**, in place of the source's, needs nothing from an author. But a store
  that two parts use then stands between them. With the parts of each source shuffled, 12 times each, the order met has
  fewer bends on two of the four maps, so the source's order is only as good as the author's.
- **One `below`** is worth a lot where the rule is at its weakest: a group that two others use, and a group that asks
  many. It takes the concert from 6 bends and a crossing to 4 and none. In the wrong place it costs: the bank below the
  shop gives the web shop a crossing and two more bends.
- **The best of a search** changed the column of a group or the order in a column for as long as the picture got better,
  over 81 to 141 arrangements. It shows what is left to gain. It reads the picture and not the source, so one more step
  can move every group, and it put the shop's queue under the worker that empties it.

The same ways side by side: [the web shop](figure/map-web-shop-ways.png), [the library](figure/map-library-ways.png),
[the front page](figure/map-front-page-ways.png) and the concert ticket:

![Six ways to place the map of a concert ticket: a column for each group, to the right inside a group too, the dread engine, a row and a column from the author, the rule, and the rule with one below](figure/map-concert-ways.png)

**On 60 random maps** of 3 to 7 groups, with 572 steps, the rule draws no text, number or line over another, and no line
is missing. Their lines are 13% shorter than with a column for each group and have 3% fewer bends, with 126 crossings
against 119. A random walk goes back and forth more than a real route, so this is a test of the lines and not of the
rule's picture.

**Not known yet:**

- How many columns a page can take. A chain of more than five groups is over 1,500 wide. An author can break it with
  `below`, and a warning such as `TooWide` could say so.
- Whether the gap between two parts of a group should grow so that both of their steps run level. The visitor's two
  parts in the concert ticket have one level step and one with a bend.
- How many routes one map can show. There are five dashes, and a seventh route has the dash of the second.
- Whether `below` is needed inside a group, where all stands in one column today.

### Nesting

Things sit inside things, and one thing may sit in two chains that have no order between them.

```text
figure What a tenant holds, and what it may use
subtitle: A project belongs to one tenant, and it runs on machines that many tenants share.

role owner = ask: whose it is
role shared = active: used by many tenants

nest What the tenant holds
  Tenant [owner]: A company with a contract.
    People: Sign in with the company's address.
    Workspace [owner]: One for each department.
      Shared files: Seen by the whole department.
      Project
nest What it may use
  Region [shared]: Two buildings in one country.
    Machine pool [shared]: 40 machines for all tenants.
      Other tenants' projects: They never see each other.
      Project

blocks:
  Project: One program with its data.
    Moves to another workspace: when its owner asks
    Moves to another pool: at night, with no stop
  Tenant:
    Pays: once a month
    Ends: 30 days after the contract
  Machine pool:
    Each project gets: 2 machines at least
```

- **A block under a block sits inside it.** What follows `nest` is the heading of its chain. It may be left out, and a
  colon after the word is read too.
- **A name stands in a chain once.** A block that would hold itself is an error that names the blocks between it and
  itself, `House > Board > key > House`. So is one that would do so through both chains.
- **An edge joins two blocks** of which none holds the other, such as a folder and the program that writes it. It stands
  under either `nest` with the indent of the outermost blocks, `Repair book -> Shed: a copy hangs at the door`, and
  names blocks of both chains, those of later lines too. An edge between a block and one that holds it is an error that
  names both, because the frame says that already. It is one through either chain.
- **A name that stands in two chains is one block.** It is drawn once, where the chains meet.
- **`blocks:`** holds what a line in a chain has no room for: the rows of a block, and the role and the sentence of a
  block in two chains. It names only blocks that a chain has, and it adds none. A [map](#a-map-with-a-route) takes it
  too. A role or a sentence given in two places is an error.
- **`outlives` in a block's brackets** says that the block stays when the one that holds it is gone, as
  `Report [write, outlives]: Says which pictures were moved.` It stands beside a role, a mark, `end` or `wait`. A block in
  two chains outlives one of its holders at least, and its sentence or a row says which. A block that nothing holds gets
  a warning for the word, and so does any block of another arrangement. A role or a mark of a figure with `nest` has
  another name.
- **A block in two chains may hold others.** They are in both chains with it, so a line under either place puts them
  there. A block inside it that the other chain puts elsewhere is an error.

**The placement rule.** The two chains close in from the left and from the right, and they meet at what sits in both:

1. **The first chain is the left half and the second the right one.** The halves have one width, and they meet in an
   upright seam. Each chain's heading stands over its half.
2. **A block that holds one of both chains is a frame that is open at the seam**, with no border there. Each frame
   stands 16 inside the one that holds it, so each level is nearer to the middle. Its tone is its role's.
3. **A block in both chains stands on the seam**, half in each, with the strongest outline of the figure. What it holds
   is inside it, and its border is closed.
4. **A frame has its words at its top**: the name, the sentence and the rows. What it holds stands under them.
5. **A block of one chain alone is a card in its half.** It ends before the seam. It stands above or under the block on
   the seam, as in the source. So does a block that holds cards alone, as a frame with a border all around it. Cards
   that follow each other stand side by side where two of them have room, and under one another where not.
6. **Both halves are filled from the top down at once.** At a block of both, the half that is there first waits for the
   other. The two outer frames end together.
7. **Several blocks of both chains stand under one another**, in the order of the first chain, and the second chain
   follows it. Where that order cuts a frame in two, because another block comes between two of its own, the first order
   that cuts none takes its place. They may sit in different frames, as the two instruments of
   [the tour](figure/nest-tour.figure) do.
8. **An edge leaves the border of its first block and ends at the border of the second.** Its line goes around every
   card and all words of the frames. It crosses the border of a frame that holds one of its two blocks and not the
   other, and no other border. Where the halves meet, two frames that each hold one of the blocks have no border, so a
   line may cross the seam there.
9. **The text of an edge stands beside its line**, off every border and every word. The gaps between blocks grow until
   the lines and the texts have room.
10. **An edge that has no such way is not drawn**, and a text that finds no place is left out. The render gives a
    warning that names the two blocks, `NoRoomForEdge` or `NoRoomForText`. A line through a frame would say that the
    frame has a part in it. It happens where many edges meet at one block.

A nesting without an edge is placed by the first seven alone.

**What an author gives** is the two chains and nothing about a place. The first `nest` is the left one.

![The reference for nesting, placed by hand: the frames tenant and workspace close in from the left and region and machine pool from the right, and the project stands on the seam between them](figure/nest-tenant.png)

This is the reference, which was placed by hand. [figure/nest-tenant.svg](figure/nest-tenant.svg) is its SVG. It is
flatter than the rule's drawing, because its author saw that the cards fit beside the project. The rule needs no such
look, and STM draws the source so, in the look `calm`. [In the look `midnight`](figure/tenant-project-midnight.svg) it is
dark.

![STM's drawing of what a tenant holds and what it may use: the frames tenant and workspace at the left and region and machine pool at the right are open at the seam, where the project stands under the cards of each half](figure/tenant-project-calm.svg)

**A larger one** is [corpus/figure/street-market.figure](../corpus/figure/street-market.figure). Its three blocks of both
chains stand in different frames, and one of them holds two others:

![STM's drawing of who runs a street market and where it stands: a bread stall and a soup kitchen on the seam between the food group and the north side, a pottery stall between the craft group and the south side, and a visiting circus with a closed border](figure/street-market-calm.svg)

**What a program may reach** is [corpus/figure/photo-sorter.figure](../corpus/figure/photo-sorter.figure). Its roles say
what the program may read, what it may change as well, and the exceptions to each. The dashed outlines are the blocks that
`outlives` is written on:

![STM's drawing of what a photo sorter may reach: blue frames for the folders it may read with two red exceptions inside, green frames for its own files with two grey exceptions inside, and its albums on the seam with a dashed outline](figure/photo-sorter-calm.svg)

**Edges between the blocks** are in [corpus/figure/allotment-shed.figure](../corpus/figure/allotment-shed.figure). Two
of them go from one chain to the other, and the third has a kind of its own:

```text
nest Where it stands
  Allotment: Between the railway and the brook.
    Shed [place]: Locked at night.
      Mower
      Petrol can: Ten litres.
    Rain tank: 1,000 litres.
    Beds: Four rows of ten.
  Repair book -> Shed: a copy hangs at the door
  Seed swap -> Beds: seedlings in May
  water Rain tank -> Beds: a hose, by hand
```

![STM's drawing of what the tools of an allotment belong to and where they stand: a line from the repair book at the left to the frame of the shed at the right, one from the seed swap to the beds, and a dashed one from the rain tank to the beds, each with its text beside it](figure/allotment-shed-calm.svg)

**What was tried**, on [the reference's source](../corpus/figure/tenant-project.figure) and on three more: [a
parcel](figure/nest-parcel.figure), [a museum](figure/nest-museum.figure) with two pieces in both chains, and [a
tour](figure/nest-tour.figure) whose two instruments share a holder in one chain and not in the other. Each cell has the
overlaps, the crossings of borders or lines, the bends and the size:

| Way | Tenant | Parcel | Museum | Tour |
|---|---|---|---|---|
| By hand | 0, 0, 0, 1,000 x 290 | - | - | - |
| **Halves that meet at a seam**, the rule | 0, 0, 0, 800 x 399 | 0, 0, 0, 800 x 274 | 0, 0, 0, 800 x 420 | 0, 0, 0, 800 x 389 |
| Whole frames that overlap | 2, 17, 0, 800 x 399 | 0, 9, 0, 800 x 274 | 4, 18, 0, 800 x 450 | 0, 14, 0, 800 x 389 |
| Halves with their words beside the next level | 0, 0, 0, 1,040 x 196 | 0, 0, 0, 1,230 x 175 | 0, 0, 0, 1,230 x 240 | - |
| `dread`, with a line from each holder | 0, 0, 8, 901 x 367 | 0, 0, 4, 490 x 406 | 0, 1, 8, 919 x 423 | 0, 1, 14, 1,276 x 279 |

- **`dread`** is what a `flowchart` gives today, with a line from each holder to what it holds. It is clear, but the
  reader follows 5 to 9 lines to learn what sits in what, where a frame shows it.
- **Whole frames** go around the block from both sides, as circles of a set do. That is the exact picture of "inside
  both", and no one can read it: each frame of one chain crosses each of the other, and a card of one half lies in the
  frames of both.
- **Words beside the next level** give a figure that is low and wide. Each level takes a column of 190, so a third level
  makes it over 1,200 wide, and the words wrap sooner. It has no form for two blocks in different frames.
- **A row and a column from the author** was not tried. What a block sits in already says where it stands.

The same ways side by side: [the tenant](figure/nest-tenant-ways.png), [the parcel](figure/nest-parcel-ways.png), [the
tour](figure/nest-tour-ways.png) and the museum:

![Ways to place who owns a glass and where it stands: halves that meet at the seam, whole frames that overlap, halves with their words beside them, and the dread engine with a line for each holder](figure/nest-museum-ways.png)

**What the rule does not take:**

- **Three chains.** A seam has two sides. Three are an error, which says to write two figures or to make one chain a
  mark.
- **One chain alone.** It is a tree, and a `treeView-beta` or a `mindmap` shows it. A warning says so, and it is drawn
  as closed frames, one inside the other.
- **Two chains that no order untangles.** When one chain has A with B and C with D, and the other has A with C and B with
  D, every order cuts a frame. It is an error that names a block and what it holds.

`FigureNestOrder` finds the first order that cuts no frame, or says that there is none. It keeps all the orders that are
left as a tree and takes those away that a frame of the second chain refuses, so it never goes through them one by one.

**Not known yet:**

- How often the first chain's order cuts a frame. It cut none in the spike's sources.
- How deep a chain can go before a reader is lost. Each level adds its words to the height, about 50 for a name and a
  sentence. The deepest here has four levels, and [six have a fill of their own](#what-a-render-draws).
- Whether cards should stand beside the block on the seam when they fit there, as in the reference.
- How many edges a nesting carries before a reader loses a line. The case here has three.

## How it is drawn

These are the rules a build draws by. Each reads what the source says and nothing else. Rules 1 to 5 are the path's.

1. **The path first.** It is straight, in the middle, and heavier than every other line.
2. **Two columns beside it.** A side block stands as near as it can to the height of the path block it is joined to.
3. **Every line is level or upright**, as DeathRattleDazzle draws them.
4. **A label is beside its line**, at the end where the edge starts, in the colour of its kind.
5. **Joined edges are one line**, with a dot where each joins it.
6. **Colour only with meaning.** A fill says a role, a line's colour says a kind, and nothing else is coloured.
7. **Three weights.** The path or what stands in its place is strongest, side blocks and their lines come next, and the
   legend, notes and sources are lightest.
8. **Boxes of a column have one width**, and every box and line is on a grid of 4.
9. **Nothing covers anything.** No text stands on a line, a box or another text, and nothing is cut at the canvas.
10. **Text at a contrast of at least 4.5 to 1**, as every look of STM's own gives, and no meaning told by hue alone.

## Problems

A problem has a line, a column, a code and a message that says what to write, as a mockup's problems do.

```text
pr.figure:4:13: error UnknownTone: 'purple' is not a tone. The tones are plain, active, ask, good, muted, other and fail.
pr.figure:12:11: error UnknownRole: 'wrok' is neither a role nor a mark of this figure. Did you mean 'work'?
pr.figure:6:6: error MarkWithoutWords: The mark 'runner' has no words. Write 'mark runner: <what it says>'.
pr.figure:26:18: error UnknownBlock: The edge 'queued -> conflict' names no block 'conflict'. Did you mean 'conflicted'?
pr.figure:16:3: warning NoSentence: The block 'queued' has no sentence. Say in one sentence what happens here.
pr.figure:25:32: warning LongLabel: The text of 'review -> changes-requested' has 12 words. An edge's text is 8 or fewer.
coffee.figure:28:5: error TimeOrder: The span 'Dan' ends at 08:02, before it starts at 08:12. Change one of them.
pay.figure:24:29: error UnknownOutcome: The answer 'The card has expired' of the question 'What is the bank's reason?' names no outcome 'another crad'. Did you mean 'another card'?
```

Every problem of a source is reported at once, in the order of its lines. A name close to one the figure has is
suggested.

- **Errors** refuse the render:
  - a line with no indent that starts with an unknown word
  - an unknown role, tone or kind, a role or a kind of the author's without a tone, and a mark without words
  - two blocks with one name, by the rule of [Blocks](#blocks), and a path that visits a block twice
  - a role, a kind, a mark, a lane, a track or a route defined twice, and a role and a mark with one name
  - an edge that names no block or no point, and an edge that stands outside `left:` and `right:` or under a block of a
    `nest` (`MisplacedEdge`)
  - an edge of a `nest` between a block and one that holds it (`EdgeToHolder`), from a block to itself, or with more
    than one block at a side
  - a name that needs quotes and has none, a tab in an indent, and a line that no line above it takes
  - a line of a track that names no stage, one it has already or one that comes before the stage above it, and a track
    with no stage
  - a line of `blocks:` that names no block or repeats its role or its sentence
  - a block of a chain that would hold itself (`HoldsItself`), a third chain (`TooManyChains`), a block in two places of
    a chain, one in a shared block that the other chain puts elsewhere (`TwoHolders`), two chains that no order
    untangles (`TangledChains`), and a role or a mark named `outlives` in a figure with `nest`
  - an answer that names no outcome or several, a question with no answer, an answer that stands twice in its question,
    and a `trace` that names no answer or one that several questions have
  - a text that is no time or has another form than the figure's `time` line, and ticks that are too close
  - a clock, a span or a panel that does not end after it starts, one outside the clock, a span over another one of its
    row, and a panel over the one above it
  - a moment or a count that names no lane, and a moment that leads to its own lane
  - a step of a route that names no part, a group or the part it comes from, a route with no step, and a `below` that
    names no group of the map or stands in a circle
  - a part with two shapes or with a shape and `end`, a group with a shape, and a role or a mark named `store` or
    `folder` in a map
  - a callout that names no lane, or a span that its lane does not have or has twice
  - a row of `table:` with more or fewer cells than there are tracks, or than the first row has under a path, and a
    `table:` in a figure of questions, of lanes or of blocks inside blocks, or in a map
  - a source with no arrangement or with two, `questions:` without `outcomes:` or the other way round, `stages:`
    without a `track` or the other way round, `time` without a `lane` or the other way round, and `map:` without a
    `route` or the other way round
- **Warnings** come with the picture: `NoSentence` for a block, a track, a `trace`, a moment, what two panels leave
  out or a step of a route, `LongText` for a sentence of more than three lines, `LongLabel`, `Unreached` for a side
  block no edge touches, a point no edge leaves, a stage no track has or an outcome no answer leads to, `OneTrack` for
  tracks with nothing to compare, `NotShown` for a span, a moment or a callout outside every panel, `OneChain` for one
  chain, `NoSharedBlock` for two that do not meet, and `UnusedWords` for a role, a kind, a mark or words of `point:`
  that the figure does not use, for a `direction:` without a path, and for an `outlives` on a block that no other one
  holds. Three lines are 120 characters, the width of a side block in the picture above. `Unreached` and `UnusedWords`
  wait until the source has no error. Four are warnings of the layout: `NoRoomForText` for an edge whose text covers
  something wherever it stands, `NoRoomForEdge` for an edge of a `nest` whose line does, `TooWide` for [questions that
  are wider than a screen](#questions-and-outcomes), and `NotBuilt` for a map, whose routes have no lines yet.
- **The codes** are in `FigureProblems`, in `src/SplashTheMusical/Diagrams/Figure/FigureSyntax.cs`.
- **Limits** are `ResourceLimits`', as for every type.

`NoSentence` is what makes a figure hold more than a flowchart. An agent that writes a bare graph is told, block by
block, what a reader would ask. A stage, a span and an end do not get it. A track does, and so does a block beside a
stage.

## What an agent is given

An agent has not seen this language where it learned to write, as `mockup`'s design says of that type. So it comes
from STM, in the three forms a mockup has:

- **A reference of one page**, `stm figure --reference`, written from the tables the parser reads and held to them by
  a test. It says first when to write a figure and when which Mermaid type, and gives the lines, the forms of a block,
  a hop, an edge, a `join`, a question, a line of a track and of a lane, a part of a map, a step and a block of a nest,
  the tones, and a worked example of each arrangement. It names only what the parser takes. It says which parts of lanes
  are not drawn yet, and that the lines of a map's routes are not. A host puts it in every session, so a test keeps it to 14,700
  characters, which are about 3,700 tokens. It was 6,000 for the path alone.
- **Problems that say what to write**, `stm figure --check [input] [--json]`, in the form above. It exits with 1
  on an error and with 0 on warnings alone. A source whose first line is no keyword gets `NoKeyword`.
- **A skill**, `src/SplashTheMusical/skills/splashthemusical-figure/SKILL.md`, beside the animation's. It says how to
  write a figure and, first, when.

## How an agent comes to write one

The owner asked on Dec 31, 2026: "How do we get the agent to reach for the diagram tool and generate this master
piece instead of mermaid.js?" An agent writes Mermaid for three reasons, and each has an answer.

| Why an agent writes Mermaid | What changes it | Whose part |
|---|---|---|
| The host's prompt names the `mermaid` fence as the way to show a diagram | The prompt names the `figure` fence beside it, and holds the whole page of `stm figure --reference`. The page's first sentences say when to write a figure and when a Mermaid type. The sentences without the page are not enough: [the trial](#the-trial) got no valid figure from them | The host's |
| A fence costs no tool call, and a hand-drawn SVG costs a long run | A figure is a fence too. The host draws a `figure` fence as it draws a `mermaid` one, and decision 10 draws a figure in a `mermaid` fence | The host's and STM's |
| It has seen Mermaid and not this language | The reference, the check and the skill of [What an agent is given](#what-an-agent-is-given) | STM's |

Two more parts are STM's:

- **The skill's first section is when.** It holds the table of
  [enhanced-diagrams.md](enhanced-diagrams.md#which-one-to-write) with what is built today, so an agent that loads it
  picks before it writes.
- **A flowchart that should have been a figure is told so.** [From a flowchart](#from-a-flowchart) gives the
  conversion, and `stm` can name it when a flowchart's labels hold a name, a colon and a sentence.

Whether an agent then writes a figure is measured, not assumed. [The trial](#the-trial) counted it.

## From a flowchart

An agent writes a Mermaid flowchart by habit. `stm figure --from-flowchart flow.mmd` converts one into a figure it
can finish, as `stm mockup --from-html` converts a prototype. `FigureFromFlowchart` in
`src/SplashTheMusical/Diagrams/Figure` does it. The figure goes to stdout, and it always parses.

**A node becomes a block:**

- A label of a name, a colon and a sentence becomes a block's name and its sentence. So does a label whose first line
  is the name and whose other lines are three words or more. One word after a colon, as in `Step 1: Build`, stays in the
  name.
- Two nodes with one label get two names, `Deploy` and `Deploy 2`, and a warning.
- A node that no edge leaves gets the role `end`. One that a failure leads to gets it only beside a role, because `end`
  alone has the tone `good`.
- A decision stays a block, and its answers stay the texts of its edges. A point has no place for the answer that goes
  on along the path, so the agent decides which decisions are points.
- A node that stands for "any state", with edges to ends alone, becomes `any`.

**A class becomes a role where its name is one, and a mark otherwise.** A colour says nothing a tone can be read from,
so only the name counts:

| The class | It becomes |
|---|---|
| A tone's name, such as `active` or `muted` | A role with that tone |
| `done`, `success` | A role with the tone `good` |
| `idle` | A role with the tone `muted` |
| `error`, `failed`, `failure`, `blocked` | A role with the tone `fail` |
| `wait`, `waiting` | The role `wait` |
| Any other, such as `runner` | A mark whose words are its name, with the warning to write what it says |

**The longest chain from a start to an end becomes `path:`**, and an edge's text becomes the `>` line of its hop.

- A chain with no failure wins over a longer one that has one, because the path is the usual way.
- A block that only a failure leaves is an end of such a chain, as a last step that is tried again or rolled back.
- A loop is cut at the edge that leads back. When every chain with no failure runs into a loop, the path ends at the
  block that leads back.
- A flowchart's direction is not kept. A path runs down.

**An edge is a `fail`** when it leads to a node of the class `fail`, `failed`, `failure` or `error`, when its text says so,
as `tests failed` does and `no errors` does not, or when the name of the node it leads to does, as `Build failed`. Every
other edge is an ordinary one, a dotted one too.

**A node off the path** goes under `right:` when a failure leads to it, through other nodes too, or when `any` does. Every
other one goes under `left:`.

**What a figure has no place for is a warning on stderr:** the styles, a link, a tooltip, an image, the config and the
animation. A subgraph is one too. Its title goes into a note with the names of what it holds, and an edge to or from it
goes to its first or from its last block. The title, the accessibility text and the annotations of the whole flowchart
are kept as the frame's words.

**The check's problems come after them**, under the name `<stdout>` with their line in the figure. Every block the
conversion gives no sentence gets `NoSentence`, which tells the agent what to add. An end gets none, as in every figure.

## The layout

A path has a layout of the type's own. A spike of Dec 31, 2026 drew a figure of 21 states and one of 11 this way with no
overlap. It was a script and is not in this repository.

DeathRattleDazzle is not used for it. It has no way to name a path and hold it straight, a node's side follows from its
order stage, only edges with no label join, and a stub or a panel is no part of a graph.
[death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md) says what it draws.

**Where the blocks stand** is built. `FigurePlacer` in `src/SplashTheMusical/Diagrams/Figure` measures the blocks and
gives every place as a `FigurePlaces`:

- The path is one column of blocks of one width with a fixed gap between them. A hop is longer only when its texts need
  it. A point is a diamond on its hop, and its name stands at the side where no edge of the point leaves.
- A side block wants the height of the path block or the point it is joined to. An edge that comes from the path pulls
  ten times as hard as one that only leads back.
- A block with several edges wants the height in the middle of them by their pull, and the first of two that are equal.
  That is always the height of one block it is joined to, and never one between two. So an edge far back moves no block
  away from the one beside it, and neither does a state that is added to the path.
- A block joined to no path block takes the wish of the block it is joined to: the furthest along of those that lead to
  it, or else the nearest of those it leads to.
- The blocks of a side are sorted by their wish and packed with a least gap. Their tops are the ones nearest to the
  wishes that never cross, which is an isotonic regression with those weights. None stands over the path's start.
- An edge from `any` or from more than three sources is a stub and pulls nothing. Its sentence and its dashed line stand
  above its target. One into the path has its sentence in the column, at its target's height.
- Blocks that no edge places, such as an end reached from `any`, go to the foot of their column, where the last ends
  with the path. Two short ones stand side by side.
- A block holds its notes under its rows, so a note needs no numbered mark.
- The row above the path holds as many blocks as fit the picture's width, and four at least. The others go on in a
  second line. Its notes stand beside it when there is room, and under it when there is none.
- `direction: right` turns all of this: the left side stands above the path and the right side below it. All blocks have
  one width, the headings stand before the path, and a stub stands at the side of its block that is away from the path.

**Where the lines run** is built too. `FigureRouter` in the same folder adds the lines and the texts of the edges to the
`FigurePlaces`:

- Two ends whose heights overlap are joined with one straight line. Other ends are spread along their side of the
  block, ordered by where they lead, and two of them change places when fewer lines cross then. A block or a point with
  more lines than it has room for is made longer.
- Lines run in lanes between the path and a column, in the order in which the fewest lines cross. A join has one lane.
  Two lanes whose spans do not overlap share a place.
- A line between blocks of one column runs outside it, or straight between two neighbours when its text has room there.
- A line between a block at the left and one at the right crosses the path in a hop, where no text and no point is in
  its way. With no such hop it runs around the path's end.
- A line of a block of the row leaves it at its bottom and runs under the row. Such a row stays in one line, and its
  notes stand beside it or over it.
- No line runs along another one. Where two cross, the one along the path has a gap, and the path has none.
- A text stands at the start of its edge, where it covers no block, line or other text. The text of a line that several
  sources join stands at the line's end. The text of a chain such as `a -> b -> c` stands at both of its lines.
- A text that finds no place gets one: the channel gets wider, or there is more room before or after the path, or a
  straight line gets a lane. When that fails too the text is left out, and the render gives the warning `NoRoomForText`,
  which names the edge.

**Where the table stands** is built too. `FigureTablePlacer` in the same folder places the rows of a path's table and of
the tracks' one:

- A thin rule stands over each row, and a cell goes on in a second line at the width of its column.
- The headings of a path's table stand in a column of 88 to 200 at the left. The others have one width, which shares out
  the width of the picture and is 400 at most.
- No column gets narrower than the longest word of a cell, up to 304. When the table then needs more width than the
  picture has, the figure is as wide as the table, and the path stands in the middle over it.

**Where the frame stands** is built too. `FigureLayoutStep` puts the title, the subtitle and the legend above the
picture and the sources and what was left out under it, as [the frame](enhanced-diagrams.md#the-frame) says:

- The notes stand on a panel under the side column that ends first, down to where the path or the longer column ends. A
  line or a text of an edge there moves the panel under it. With `direction: right` the room is at the right of the side
  that ends first.
- Notes that do not fit there stand under the picture in one to three columns, and so do the notes of a figure with no
  side. The notes of a figure with a table stand under the table.

`FigureLayoutCheck` in `tests/SplashTheMusical.Tests/Figure` reads a finished `FigureLayout`. It fails on a text over
another text, a line through a block or a text, two lines that run along each other or cross with no gap, a text or a
panel of the frame over a part of the picture, and a part off the canvas. Every case of corpus/figure that is drawn is
held to it, and so will be the cases of the other arrangements.

### Questions and outcomes

`FigureQuestionsPlacer` gives the places of a figure with questions as a `FigureQuestionsPlaces`:

- **Each answer is a numbered row** under the band of its question. Its text stands at the right end of the row.
- **Each outcome is a column**, in the order of the source. A level line runs from the answer to a dot on the column, and
  the column runs down to the outcome's box. It starts 2.5 wide and gets wider with each answer that joins it, up to 14.
- **The room between an answer and its line grows with the answer**, because a font STM has no width table for, such as
  Trebuchet MS, draws some texts wider than they are measured.
- **A level line has a gap where it crosses a column** that has started above it. The column has none.
- **The table stands under the boxes** in the same columns: the outcome's sentence, a row for each heading in the order
  the source first has it, the rows with no heading, the marks and the notes. The headings stand at its left, and an
  outcome without a row has nothing there.
- **A column is as wide as its name and its texts need**, from 104 to 216. Its name has one line and its sentence five at
  most.
- **The corner at the left of the table** holds the traced case and, under it, the notes of the figure. Notes that do not
  fit there stand under the picture.
- **The widest figure is 1,920**, which a common screen shows at full size. A figure that would be wider gives its texts
  more lines, down to columns as wide as their longest word. One that is still wider is drawn whole, with the warning
  `TooWide`. It names the words to shorten, and says when there are too many outcomes. Twelve outcomes of ordinary words
  fit.

### Tracks and stages

`FigureTrackPlacer` gives every place as the `FigureTrackPlaces` of the `FigurePlaces`:

- A stage is a row and a track is a column. The names of the stages stand in a column of their own at the left, each
  with its words under it. The blocks of a row have one height and one top.
- All the blocks of the tracks have one width, which is 240 for two tracks, 208 for three, 184 for four, 160 for five
  and 144 for six and more. A word that is wider makes them wider, up to 304, and after that it breaks.
- A group of stages is a band across all the tracks with its name at its top. Stages between two groups have a band
  with no name.
- The line of a track runs straight down the middle of its blocks. It is 4 wide between two stages that follow each
  other, and 1 wide where it passes a stage that the track does not have. After its last stage it goes on thin to the
  last row, unless that stage is an `end`.
- What stands beside a stage is at the right of the stage's block, and its column is wider for it.
- An edge runs in a lane at the left of its track's blocks, in the tone of its kind, with its text at the left of the
  lane. The shortest edges have the nearest lanes. Where a line to a block crosses a lane, the lane has a gap. A text
  that finds no place is left out with `NoRoomForText`.
- The table stands under the last row, with each cell under its track and the headings under the names of the stages.
- The notes stand under the picture, in as many columns as it has room for.

### Lanes and their clock

`FigureLanePlacer` gives every place as the `FigureLanePlaces` of the `FigurePlaces`:

- The axis is the gantt chart's `GanttClock`, with the distance of `tick` or the finest whose labels have room. The days
  stand over the hours in a figure with dates. The labels stand under the lanes too when those are taller than 620.
- A lane is a band with its name, its sentence and its notes at the left. The names of its rows stand in a second column.
- **The bars are to scale.** One is at least 3 wide. In a lane with no rows, a span takes the first row where it and the
  name before it have room, and a span that follows another stays in its row.
- **A text stands in its bar**, in at most three lines. The name of a bar that is too short stands beside it, and so does
  its sentence. A text that has no room in either place stands under the picture, and a number in the bar or near it
  leads there. When the name has no room, the number's text says the role and the times too.
- **The line of a moment is upright at its time.** It leaves the bar that ends or starts then, or else one that runs then,
  and it reaches the one that starts or ends then in the other lane. Two lines at one time stand 9 apart. A line runs
  behind a bar, and has a gap at each text.
- The text of a moment stands in its own lane, over the rows when it leads up or nowhere and under them when it leads
  down, beside its line and where no other line runs.
- The clock is 640 wide, or 800, 960 or 1,120 when fewer texts then stand under the picture.

### Groups and parts

`FigureMapPlacer` gives every place as the `FigureMapPlaces` of the `FigurePlaces`, by
[the placement rule](#a-map-with-a-route):

- All the parts have one width, which is 200. A word that is wider makes them wider, up to 300, and after that it breaks.
  Their heights are whole squares of a grid of 20, and 60 at least.
- A group is a frame with its name, its sentence, its marks, its rows and its notes at its top, and what it holds in a column
  under them. It leaves 30 at the sides and at the bottom, and it is as wide as its widest word when that is more.
- The parts stand on the grid and the frames between two lines of it, so a route that runs on the grid crosses a frame
  and never runs along one.
- Two parts of a column stand 60 apart, two frames 80 and two columns 100. The step that draws the routes may take
  another gap between two columns, as the spike did.
- A group wants the heights at which its steps run level, and the groups of a column are packed by an isotonic regression
  as the side blocks of a path are. Here the distances count and not their squares, so most wishes are met exactly.
- The notes of the figure stand under the steps, in as many columns as the map has room for.

`FigureStepsPlacer` puts the steps of the routes 24 under the map, and adds them to the `FigureMapPlaces`:

- Each route has a column, with a sample of its stroke, its name and what it shows at the top. Under them each step has
  its number and its sentence. A step that no route gives a sentence has its parts there, "From Desk to Bench".
- As many columns stand side by side as the map has room for, and the next ones go on in a row under them. A column is
  240 wide at least, and as wide as its longest word up to 360. After that the word breaks.
- A picture is as wide as one column needs, so a map of one narrow group gets wider for its steps.

`FigureMapSteps` gives the steps their numbers and `FigureRouteStroke` the routes their strokes. The lines on the map will
read both from `FigureMapPlaces.Routes`. The lines are not drawn yet, and a render and a check say so with the warning
`NotBuilt`.

### Chains and their seam

`FigureNestPlacer` gives every place as the `FigureNestPlaces` of the `FigurePlaces`, by the rule of
[Nesting](#nesting):

- A half is 400 wide. It is wider when a chain is so deep that its innermost block would get less than 208, or than the
  longest word of its texts, up to 304.
- A block on the seam is 260 wide, and wider for a long word or for what it holds. All of them have one width.
- There are 16 between a frame and what it holds, between two blocks, and between the seam and a card.
- The words of a frame at the right start 8 after the seam.
- One chain is as wide as its cards need to stand side by side, from 400 to 800.
- The last frames of the two halves end together when each is the last thing in its half.

`FigureNestRouter` adds the edges. Without one it changes nothing. With one the gaps of 16 are 24:

- `FigureNestGrid` finds the cheapest way of level and upright parts for each edge, one after the other. A way is cheap
  when it is short and has few bends and few crossings. It keeps 8 from each card and from each line beside it, and
  starts and ends with a straight part.
- A later line may cross an earlier one and does not run along it. The level one has a gap where they cross.
- A text stands beside its line in rows of at most 200, as near to the line's start as it can. It keeps 8 from the
  words of a frame.
- A line with no way or a text with no place makes its gaps larger, and everything is placed again. A line that found
  none is the first to be drawn in the next round. What finds none in 8 rounds is left out with its warning.
- A line that runs around the outside of both halves makes the picture wider.

Each layout is written in InauguralSwim's subset from its first commit, with `swim check` on its folder, as the layout
project's engines are.

## What a render draws

`FigureRenderer` draws the layout the same way in every look, the look `mermaid` too, because mermaid.js has no drawing
of its own to go back to. The look gives the colours and the font:

- **A plain block is a card between the background and the text in colour**, and so is a block with the role `wait`. It
  does not have the theme's node colour, which is violet in Mermaid's default theme and would read as a role.
- **A role's blocks have the fill, the outline and the sign of its tone.** An end is a pill.
- **The path has a band behind it**, a line of 2.5 and a number in each block. Every other line is 1.5 wide, but for
  the lines of [tracks](#the-layout).
- **Tracks have a thin rule between two rows**, which has a gap where a text of an edge stands on it. The legend ends
  with "Thin line: the track does not have this stage" when a track passes one.
- **A span is a bar with the fill, the outline and the sign of its role's tone.** A wait is hatched where no text stands.
  What runs on past the clock has a torn edge, and so have the bands of a clock with no end. The legend explains both.
  A moment that leads nowhere is a diamond over its lane. `ClockBar` draws the bars of the gantt chart too.
- **An edge with a kind has its tone's line, dash and sign**, and its text is a chip with the tone's fill. The text of an
  ordinary edge has no fill. A chip leaves a little room at each side of its text, because a font STM has no width table
  for, such as Trebuchet MS, draws some texts wider than they are measured.
- **A mark is a small outlined pill with its name**, before the block's sign.
- **The legend** has the roles, the point, the marks and the kinds that the figure uses. A name STM knows has STM's words
  when the source gives none: "End: nothing follows", "Wait: nothing happens until something else does", "Fail:
  something went wrong", "Act: a person steps in". A point's are "a rule with more than one answer".
- **Code is monospaced** in the stylesheet output. The attribute output has one font family for every text, because
  flutter_svg draws the one the host registered, so code is in that.
- **Only the first run of a line has a place.** Code and bold words follow the run before them, so a font that draws a
  run wider or narrower than STM measures it leaves neither an overlap nor a hole.

**A map has frames behind its cards.** A group's frame is between the background and the text in colour, and a group in
another one is darker than the one around it, so the two stay apart. In a dark look it has the colour of the
background, because the cards in it are lighter than that. Only a role gives a frame another colour. A store is drawn
as a cylinder and a folder with a tab, both inside the box of their part, and each of the two that a map uses has an
entry in the legend.

**The steps under a map have the same numbers as its lines will have**, in the discs of a path. The first route's stroke is
3 wide and unbroken. The later ones are 2 wide, each with a dash of its own. All have the colour of the lines.

**Blocks inside blocks have the same cards, marks and texts.** `FigureNestRenderer` draws the rest:

- **The deeper a frame is, the stronger is its fill.** Each level adds 7 in 100 of the outline of its tone to the
  background, so a frame stands out from one of the same tone around it in every look. Six levels have a fill of their
  own, and the deepest figure here has four with its cards. In a deeper chain the last two take turns. A frame still
  differs from the one around it there, and only its place says how deep it is.
- **A card in a frame of its own tone has the fill of the next level.** Any other card has that of its tone, and a plain
  card on a light background has the background's.
- **A frame's outline is 1.5 wide**, and it has the sign of its tone.
- **A block of both chains has an outline of 2.5** in its tone, or in the colour of the lines when it has no role.
- **A block that outlives the one that holds it has a dashed outline**, whether it is a card, a frame or a block of both
  chains. The legend then has "Dashed outline: outlives the block that holds it".
- **An edge's line, arrow and text are those of every other edge.** Each keeps its colour on a pale frame. A line that
  would have less than 3 to 1 on one of the fills it runs over is moved towards black or white, and so is a text with
  less than 4.5 to 1. A figure without an edge has no group for lines.
- **Every outline is at least 3 to 1 on both of its sides**, and so is every sign on its fill. A look's outline that is
  fainter on a deep frame is moved towards black or white there. Text is at least 4.5 to 1. `FigureNestTests` measures
  all of it from the SVG, in every look.

**Questions have the same cards, marks and texts.** `FigureQuestionsRenderer` draws the rest:

- **An outcome's box, its column and the lines into it have the colour of its role.** The box has the role's sign too. An
  outcome without a role has a grey line.
- **A traced case links the numbers of the answers that were asked** with a line at the left. The row that decided is the
  strongest: it has an outline, bold words and a line of 3.5. The box it leads to has a heavy outline and the number of
  that answer, and so has the panel that says what the case was.
- **An answer that was not asked has a hollow number** and quieter words. The legend explains the link and the hollow
  number.

The title and the subtitle are the SVG's `title` and `desc`, which a screen reader reads.

## The trial

`mockup` had a trial: fresh agents wrote screens from the design, and what they wrote by habit changed the language,
as its decision 26 records. A figure had one on Jan 1, 2027, with Claude Opus 5.6 and Claude Haiku 5.5.
ipjohnson/SplashTheMusical#1138 has its texts, its requests and the count of each run.

**Can an agent that has never seen the language write a figure?** Each of 24 agents got the reference, the check and a
text to explain, and no picture. All 24 wrote a figure that passes, 14 on the first check and 10 on the second. Opus
left out none of the 198 facts that were counted. Haiku gave 10 of them only in part, and 3 of its figures have a line
that contradicts the text. The check finds no wrong sentence.

**Does an agent pick the right type?** 96 replies to eight requests matched
[the table](enhanced-diagrams.md#which-one-to-write) in 80 cases. 10 of the 16 misses drew questions with outcomes as a
`flowchart`, which is what the table said until `questions:` was read. 5 drew a door lock as a figure.

**What it changed** is decisions 14 to 20.

**What it did not change:**

- **`TwoRoles`, `LongLabel`, a hop after the last block and a tone used as a role** came once each, and the message for
  each fixed it in one check.
- **The title on the fence's own line and the roles of the reference's example used without a `role` line** came in 1
  and 2 replies of agents that had no check. The page now says that the `figure` line stands in a fence too, and to
  define one's own roles.
- **The parts of a system** became steps in all 3 figures that Haiku wrote of them. That is a reason to build
  [`map:`](#a-map-with-a-route), and not to change `path:`. Until the lines of its routes are drawn the table gives a
  `flowchart`.

**A second try after the changes** asked both models for three of the requests, 3 times each, once with the page in the
prompt and once with the skill's text. All 36 replies picked the table's type: a `gantt` for the plan of an exhibition,
a `stateDiagram-v2` for the door lock and a `figure` for the states of a delivery. 11 of the 12 figures had no error,
and each of their points had an edge for its other answer. One had its title on the fence's own line.

Three runs for each text or request show a habit and not a rate. The agents saw no drawing, and no figure was drawn, so
the trial does not say whether their figures look right. [What a figure costs](#what-a-figure-costs) does, for nine
others.

## What a figure costs

**A figure took Claude Opus 5.6 41 s and 4,198 output tokens. The same subject placed by hand took it 107 s and
12,696.** So the language costs a third of the tokens and two fifths of the time, and Claude Haiku 5.5 shows the same
third. ipjohnson/SplashTheMusical#1154 asked for the numbers and has each run. They were measured on Jan 1, 2027, for a
main path, the one arrangement that was built then.

| A mean of | Runs | Seconds | Output tokens | Of them thinking | Words in the picture | Tokens a word | Pictures drawn |
|---|---|---|---|---|---|---|---|
| **A figure, Opus 5.6** | 6 | **41** | **4,198** | 891 | 498 | 8.4 | 1.8 |
| By hand, Opus 5.6 | 6 | 107 | 12,696 | 5,175 | 655 | 19.4 | 1.8 |
| **A figure, Haiku 5.5** | 3 | **72** | **15,848** | 13,197 | 542 | 29.2 | 1.7 |
| By hand, Haiku 5.5 | 3 | 197 | 44,638 | 37,149 | 503 | 88.7 | 1.3 |
| By hand, the one of Dec 31, 2026 | 1 | 377 | 34,886 | 23,130 | 615 | 56.7 | not recorded |
| By hand, the six of Dec 31, 2026 | 6 | 156 | about 16,000 | not recorded | about 650 | about 25 | 3 |

- **Each run was a fresh agent** in an empty folder, with one of three made-up subjects of 664 to 682 words: a suitcase
  that does not arrive, a hole in a road and a night in a bakery. It had seen no figure of its subject.
- **For a figure** it had the page of `stm figure --reference`, `stm figure --check`, `stm render` to a PNG and a look
  at that PNG. By hand it had `python3`, a command that draws an SVG as a PNG, and the same look.
- **The figures of Dec 31** are those of the issue. Their model and their subjects are not recorded, so the rows by hand
  of Jan 1 are the ones to compare with.
- **Most runs sent one command twice**, often an edit, because the permissions of the measurement refused the first.
  That is in the numbers of both ways.
- **Opus's pictures by hand say more.** They hold about 30% more words. Counted by the word, a figure still costs less
  than half.

**How many rounds a figure took:**

| | Opus 5.6 | Haiku 5.5 |
|---|---|---|
| No problem on the first check | 4 of 6 | 0 of 3 |
| Checks until none was left | 1, and 2 in the other 2 | 2, and 3 in one |
| Pictures drawn until the agent was content | 2, and 1 in one | 2, and 1 in one |

Five of the six Opus runs drew a second picture of a figure that had no problem. They changed what the first one showed:
three moved a block whose line crossed the path, and two renamed a point.

**Whether the drawings have a fault.** All nine pass `FigureLayoutCheck`, with the path down and to the right. To the
eye:

| Fault | Figures |
|---|---|
| The text of an edge stands half on the path's band and half off it | 9 of 9 |
| A line between the two sides crosses the path | 1 of 6 by Opus, 2 of 3 by Haiku |
| The answer stands before the point's question, or the point has the name of the other answer | 3 of 3 by Haiku |
| `source:` names nothing a reader can go to | 1 of 6 by Opus, 3 of 3 by Haiku |
| Two roles have one tone, so the legend shows one colour with two meanings | 1 of 3 by Haiku |

The six pictures that Opus placed by hand have none of these, and no overlap. The agent that measured looked at all of
them. So the gain of the language is its cost, and not yet a better picture. What only the language gives is a source
that can be checked, edited by the line and drawn in every look.

**What it should change.** No figure cost more than the same model's by hand. These are what took a second round or left
a fault:

| Change | Why | Issue |
|---|---|---|
| Let a hop say which answer of its point goes on | 2 of 6 Opus runs redrew for it, and 3 of 3 Haiku runs wrote the answer before a question | ipjohnson/SplashTheMusical#1208 |
| Take a comma in a point's name | One comma gave up to 5 problems, and following them gives a wrong source | ipjohnson/SplashTheMusical#1209 |
| Say when a side block stands at the wrong side | 3 of 6 Opus runs redrew for it | ipjohnson/SplashTheMusical#1210 |
| Set the limit of an edge's text from what it draws | `LongLabel` came in 5 of 9 first checks, each time for 9 words where 8 may stand | ipjohnson/SplashTheMusical#1211 |
| Keep an edge's text off the edge of the band | 9 of 9 drawings | ipjohnson/SplashTheMusical#1212 |
| Show in the reference when to leave `source:` out | 4 of 9 figures, after decision 17 | ipjohnson/SplashTheMusical#1213 |

Opus had two runs for a subject and Haiku one, which shows a size and not a rate. Nobody has picked between the two ways
without knowing which is which, and the cost of an edit to a figure that exists is not measured.

## Target figures

A language made from one figure may be that figure's template. So each arrangement is held to a target before it is
built.

1. **A small life cycle.** [An example](#an-example) is its source, and the picture there is its reference.
2. **A large life cycle**, [corpus/figure/online-order.figure](../corpus/figure/online-order.figure), with 20 states and no
   picture. It has what the small one lacks:

   | What | Where in the source |
   |---|---|
   | One box for two states | `packed + labelled` |
   | A line that splits | `picking -> restock, substitute` |
   | A text on a joined line | `fail join -> support case: someone has to look` |
   | An edge that leaves a joined line | `-> lost: not found in 10 days` |
   | Two kinds of end | `kept [end]`, and `refunded` and `cancelled` with `[end, stopped]` |
   | A row above the graph | `row: From a visit to an order` |
   | A side column over several ranks | The blocks of `left:`, which go with `picking`, `carried` and `delivered` |
   | A block of several rows | `support case` |

3. **A map and a nesting**, with a reference placed by hand for each: [a web shop](#a-map-with-a-route) and
   [a tenant](#nesting). The corpus has both, a concert ticket,
   [a map of a real size](../corpus/figure/weather-warning.figure) with four groups and fifteen parts, a street market
   with three blocks in both chains, what a photo sorter may reach, and the tools of an allotment with edges between
   their blocks. `docs/figure` has the source of the five others that the rules were tried on.
4. **The examples of [The arrangements](#the-arrangements).** Each is small. The step that builds an arrangement adds a
   target of a real size with a neutral subject.

The research folder's rule holds here: "The best drawing of a case, whoever drew it, is the bar for that case." With
a reference as an entrant, its pick page could put a build's drawing beside one without saying which is which.

## What stays out

- **Colours, sizes, coordinates and routes in the source**, as decision 4 has it. A figure that needs one is a
  hand-drawn SVG, or the rule that drew it badly is fixed.
- **A second main path**, and two arrangements in one figure. `row:`, `strip` and `count` are parts of their arrangement
  and not a second one. `table:` is a part of two: a path and tracks. Questions have none, because the rows of their
  outcomes are their table.
- **Animation of its own.** The front matter's `animation:` block is every type's, and `walk` along `path:` is the
  preset that fits. Its targets are a later part.
- **A figure in mermaid.js.** `mockup` has an npm package for `registerExternalDiagrams`, and a figure can follow it
  once it is built.
- **Reading the subject.** The hand figure was rich because its agent read the code first. The type gives that
  reading a place to go and asks for it with `NoSentence`. It does not do it.

## Open questions

Each arrangement has its own list above. These are about the whole type.

1. **The name.** `figure` is also HTML's tag, which a mockup reads. Is there a better word for a picture that
   explains?
2. **A second path.** A system with a request's way and a reply's way has two. A map has several routes. Does a path
   need the same?
3. **The kind `act`.** The hand figure coloured a person's step apart from a failure. Does a second coloured kind
   earn its legend entry?
4. **The marks.** How many signs can a reader tell apart in a block's corner before a figure needs fewer marks?
5. **Names in quotes.** Which names need them depends on the line. `Waiting in line` needs none as a
   lane's name and needs them in a `callout`. Will an agent know, or does the check have to tell it?
6. **The parts of other arrangements.** A `table:` stands under a path and under tracks. Would one under lanes, or a
   `row:` above them, be used?

## Sources

- [docs/enhanced-diagrams.md](enhanced-diagrams.md), for the boundary, the shared words, the frame and the tones.
- [docs/mockup.md](mockup.md), for a type of STM's own: its file, its decisions, its problems, what an agent is
  given, the conversion from HTML and its trial.
- [docs/death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md), for what the layout draws, its settings and
  what it does not do.
- [site/guide/looks.md](../site/guide/looks.md), for what every look gives and the classes `idle`, `active`, `done`
  and `blocked`.
- [research/README.md](../research/README.md), for faults, metrics and the pick page.
- `src/SplashTheMusical/skills/splashthemusical-animate/SKILL.md`, for the form of a skill.
- [docs/adding-a-diagram-type.md](adding-a-diagram-type.md), for a module's parts.
