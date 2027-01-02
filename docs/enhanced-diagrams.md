# Enhanced Mermaid diagrams

Dec 31, 2026. This is the design of STM's own drawing of Mermaid's types, with details that a source's comments hold.
Four parts are built: [the frame](#the-frame), [the tones](#the-tones), the reading of comments, which are checked and
written back, and [the default look with its way back](#the-default-and-the-way-back), so `@look` changes every type's
drawing. [The gantt chart](#the-gantt-charts-layout), [the sequence diagram](#the-sequence-diagrams-layout),
[the ER diagram](#the-er-diagrams-layout), [the XY chart](#the-xy-charts-layout),
[the user journey](#the-user-journeys-layout) and [the git graph](#the-git-graphs-layout) have an enhanced layout, which
draws a source's own statements, its comments and its animations, and which every look but `mermaid` draws. A treemap with
`%% @view bars` is drawn as [sorted bars](#the-treemaps-bars) in the same looks, and a flowchart with `%% @view matrix` as
[a matrix](#the-flowcharts-matrix). Around the picture of
[every other Mermaid type](#the-frame-of-the-other-types) stand the title, the subtitle, the notes and the sources of its
comments. In a [flowchart](#flowchart), a [swimlane diagram](#swimlane-diagram), a [class diagram](#class-diagram), a
[state diagram](#state-diagram) and a [requirement diagram](#requirement-diagram) a note can also be about one part of the
picture, and [a numbered mark](#the-marks-on-the-parts-of-a-picture) stands at that part. The section of each other type's
layout says what it draws and whether a look turns it on, and [What is read now](#what-is-read-now) says which comments are
read. This document also says when to write a Mermaid type and when to write a [figure](figure.md), and it gives the words
the two share.
ipjohnson/SplashTheMusical#1132 tracks it.

## Summary

- **STM draws a Mermaid type in a layout that says more**, and it is the default. The types are the gantt chart, the
  sequence diagram, the ER diagram, the XY chart, the user journey and the git graph. A treemap is drawn as bars, and a
  flowchart as a matrix, when its source asks for it.
- **A comment adds a detail to the statement under it.** `%% @owner Ada` above a task says who does the task.
  mermaid.js strips comments, so the source draws in every Mermaid host.
- **A comment never adds a part to the picture.** A picture that needs a part Mermaid has no statement for is a
  `figure`.
- **A frame stands around the picture**: a title, a subtitle, a legend, notes, numbered marks, sources and what was
  left out. A `figure` has the same frame and the same words.
- **The source never names a colour.** A word has a meaning, and the look gives the meaning its colour.
- **The way back is one word.** `Look = "mermaid"` or `%% @look mermaid` draws what mermaid.js draws.

## Contents

- [Which one to write](#which-one-to-write)
- [The boundary](#the-boundary)
- [The comments](#the-comments)
- [The words of every type](#the-words-of-every-type)
- [What is read now](#what-is-read-now)
- [The part in focus](#the-part-in-focus)
- [Each type's words](#each-types-words)
- [The words shared with a figure](#the-words-shared-with-a-figure)
- [The frame](#the-frame)
- [The tones](#the-tones)
- [The parts of a chart](#the-parts-of-a-chart)
- [The default and the way back](#the-default-and-the-way-back)
- [What a plain source gets](#what-a-plain-source-gets)
- [What was dropped, renamed and merged](#what-was-dropped-renamed-and-merged)
- [Decisions](#decisions)
- [Open questions](#open-questions)

## Which one to write

Find the question your reader asks. One subject can raise several, and each question has its own picture.

| The reader asks | Subjects | Write |
|---|---|---|
| Who sends what to whom, in which order, how long did it take, and where did it fail? | A request that is sent again after a timeout. A declined payment that a second card saves. A login | `sequenceDiagram` with [comments](#sequence-diagram) |
| Which case leads where? | What a shop does with a declined payment, by the bank's reason. Who gets a support ticket | `figure` with [`questions:`](figure.md#questions-over-outcomes) |
| Which states does one thing pass through, what is the usual way, and what happens off it? | The life of a payment, an order or a pull request. The states of a request with its tries and its waits | `figure` with [`path:`](figure.md#a-path-with-blocks-beside-it) |
| Which states and transitions exist, with no usual way to point out? | A door lock. A parser's states | `stateDiagram-v2` |
| What does a database hold, and how do its tables relate? | The tables of a shop. A new schema under review | `erDiagram` with [comments](#er-diagram) |
| When is each task done, by whom, and how late is it? | A project plan. A release | `gantt` with [comments](#gantt-chart) |
| How do things that share a clock hold each other up? | Drinks that wait for a barista. Jobs that wait for a machine | `figure` with [`lane`](figure.md#lanes-on-one-clock) |
| How do several processes differ, stage by stage? | Three ways a parcel is delivered. Two kinds of review | `figure` with [`track`](figure.md#tracks-on-shared-stages) |
| Which parts does a system have, and which way does one request take through them? | A web shop with its queue and its database | `figure` with [`map:`](figure.md#a-map-with-a-route), once the lines of its routes are drawn. Until then `flowchart` |
| What sits inside what, when one thing is inside two? | A parcel in an order and on a shelf | `figure` with [`nest`](figure.md#nesting) |
| What sits inside what, in one tree? | A folder. A topic with its parts | `treeView-beta` or `mindmap` |
| What depends on what, with no usual way to point out? | The packages of a repository | `flowchart`. With too many edges to follow, `flowchart` with `%% @view matrix` |
| How did a number change, and what caused it? | The response time of a year | `xychart-beta` with [comments](#xy-chart) |
| How is a whole shared out? | What fills a disk | `treemap-beta` with `%% @view bars` to compare sizes, or `pie` |
| How did a person feel at each step, and what would help? | A first week with a product | `journey` with [comments](#user-journey) |
| What was each branch for, and which commits matter? | A release with a hotfix | `gitGraph` with [comments](#git-graph) |

A subject that no row fits, such as a class model, is one of Mermaid's other types. Those take
[the words of every type](#the-words-of-every-type). A screen is a [mockup](mockup.md).

The skill `src/SplashTheMusical/skills/splashthemusical-figure/SKILL.md` has this table with what to write today, and
`FigureSkillTests` holds the two together.

**Three pairs are easy to mix up:**

- **A sequence or a figure for something that is retried.** Write a sequence for one run with its messages. Write a
  figure for every state a request can be in.
- **A gantt chart or lanes.** Rows of bars on one axis are a `gantt`. Write lanes when a bar in one row starts or
  ends a bar in another, or when the picture has a second view on the same clock.
- **A figure or a state diagram.** A figure goes from a start to an end. A thing that goes round between its states and
  never ends, such as a lock, is a `stateDiagram-v2`, even when one of its states is the usual one.

## The boundary

A comment describes or summarises something the Mermaid source already draws. It never adds a node, an edge or a bar.

**The test:** delete the comments. What is left must still be a correct diagram of the subject. When it is not, the
picture is a `figure`.

| The author wants | Is it a comment? |
|---|---|
| To say that a task is 45% done | Yes. The bar is there, and the comment says how much of it is filled |
| To say how long a task was planned to take | Yes. The outline is an earlier value of the same bar |
| To gather four messages under the name "Charge the card" | Yes. The messages are there, and the name summarises them |
| To show a message that was never written down as one | No. Write the message in Mermaid |
| To show what a task waits for, when nothing in the source is that thing | No. Name it in `@wait` or `@note`, or draw lanes in a figure |
| To show which node of a flowchart is on the main path | No. A main path and roles are a figure's |

Two rules follow from it:

- **What Mermaid can say is written in Mermaid.** A participant that is a database is
  `participant D@{ "type": "database" }`, a finished task is `done`, and a commit's version is its `tag:`. No word
  repeats one of these.
- **Flowcharts and state diagrams take only [the words of every type](#the-words-of-every-type).** For a flowchart
  [`@view`](#flowchart) is one of them, which shows the same nodes and edges in another picture. An author who needs
  more for one of them has a figure.

## The comments

An annotation is a comment on a line of its own, above the statement it describes:

```mermaid
gantt
    dateFormat YYYY-MM-DD
    section Build
    %% @owner Mei @progress 10%
    %% @note The bank changed its message format.
    Card payments :active, pay, 2027-01-18, 16d
```

The form of a line:

- **It starts with `%%`**, then spaces or none, then `@` and a word. A word is lower-case letters, with a space or the
  end of the line after it.
- **A word's value follows it after a space.** Four words, `@fail`, `@retry`, `@ok` and `@focus`,
  have no value.
- **A short value ends at the next ` @` and a word**, so one line may hold several words. The words with a short
  value are `@look`, `@view`, `@owner`, `@progress`, `@planned`, `@asof`, `@took`, `@fail`, `@retry`, `@ok`, `@rows`,
  `@date` and `@focus`.
- **A text takes the rest of its line.** Every other word has a text, so `%% @note Ask @ada first` is one note. A text
  stands last on its line, and it is one line however long it is.
- **A value with a name and a text has a colon between them**, as `@target 500: Under half a second`. The colon is the
  first one that a space or the end of the line follows. A figure's lines have the same form.
- **A name that holds a comma or a colon with a space after it is in double quotes.** A text needs no quotes.

STM reads only this form. `%% @Owner Ada` and `%% @ada, please check` are plain comments. A comment after a statement
on the same line is not an annotation, and neither is a bare `%%` line. A directive, `%%{init: …}%%`, is Mermaid's own.

### What a comment attaches to

1. An annotation belongs to the next statement. Blank lines and other comments between them change nothing.
2. An annotation above the type's keyword line belongs to the whole diagram. Front matter stays first in the file, as
   mermaid.js needs it, so these annotations stand between the front matter and the keyword.
3. Some words are always the whole diagram's, such as `@subtitle` and `@asof`. They belong to it wherever they stand,
   and a write puts them above the keyword line.
4. Where two statements share one line, the annotation belongs to the first.
5. An annotation above a statement that opens a block, such as `loop`, belongs to the block. One above the line that ends
   a block, such as an ER diagram's `}` or `end`, has no statement under it.
6. Some statements set something of the whole diagram, such as a gantt chart's `title` and `dateFormat` or an ER diagram's
   `direction` outside a `subgraph`. A `@note` above one is about the whole diagram, and a write puts it above the keyword
   line.

These rules hold for a `@note` above a statement only in [a type that takes one there](#the-words-of-every-type).

A write of the document, such as `stm format`, puts each annotation above the same statement, one word to a line where
its value is a text. It keeps an annotation that has a problem too, apart from one with no statement under it and one
that [the type does not keep](#what-is-read-now). A plain comment is not an annotation, and this design does not change
what a write does with it.

### Problems

A problem in an annotation is a warning. It never stops a render, and the rest of the diagram draws.

```text
plan.mmd:5:8: warning: A gantt chart has no word '@ownr'. Did you mean '@owner'? Its words are @owner, @progress, …
plan.mmd:8:18: warning: '@progress' takes a percentage from 0% to 100%, and 'half' is none.
plan.mmd:14:8: warning: '@note' has no statement under it.
```

| A warning says | When |
|---|---|
| The type has no such word | The word is unknown, or it is another type's |
| The value cannot be read | A percentage, a duration, a date or a number is not one, or a value is missing |
| Nothing stands under it | No statement follows |
| The statement takes no such word | `@owner` stands above a `section`, for instance |
| The word stands twice | A word that may be given once has two values. The last one counts |
| No look has the name | `@look` names a look that the host does not have |
| The name is not in the source | `@group` names a table, or `@event` a category, that the source does not have |
| The table stays in another place | `@group` names a table that an earlier `@group` or a `subgraph` has |

An annotation whose value holds `%%{` gets a warning too, and a write leaves it out, because `%%{` starts a directive.

A comment that was never meant for STM may start with `@`, such as `%% @lanes`. It gets a warning, and the drawing
does not change.

## The words of every type

Every Mermaid type takes these above the keyword line, apart from `@view`, which only a type with a second picture
takes. The first six are always the whole diagram's, wherever they stand.

| Word | Value | It says | May repeat |
|---|---|---|---|
| `@title` | A text | The title of the picture | No |
| `@subtitle` | A text | One sentence under the title: what it covers, or what to see in it | No |
| `@source` | A text | What the picture was made from: a file, a page or a person the reader can go to | Yes |
| `@leftout` | A text | What the subject has and the picture does not show | Yes |
| `@look` | A look's name | The look this diagram draws in, as [The default and the way back](#the-default-and-the-way-back) gives | No |
| `@view` | `matrix` or `bars` | Another picture of the same source. `matrix` is a flowchart's and `bars` a treemap's | No |
| `@note` | A text | Something a reader should know. Above the keyword line it is about the whole picture. Above a statement it is about the statement, in [the types that take it there](#what-is-read-now) | Yes |

```mermaid
%% @title The bank's new format cost us six days
%% @subtitle The card payments run over, and the opening moves with them.
%% @source The team's plan of 27 January 2027
%% @leftout The work of the design agency, which has a plan of its own.
%% @note All dates are working days: weekends are left out of every length.
gantt
    dateFormat YYYY-MM-DD
    excludes weekends
    section Build
    Card payments :active, pay, 2027-01-18, 16d
```

**The title.** Mermaid has a title of its own, in the front matter's `title` or in a type's `title` statement.
Write that one first, because every host shows it. `@title` is for the enhanced drawing alone, when mermaid.js's
drawing should stay as it is. When a source has both, the enhanced drawing shows `@title`.

**A note's heading.** What stands before the first colon of a note is its heading, as in the note above. A note with no
colon has none. The colon has a space or the end of the line after it, so the one in `10:30` starts no heading.

**A note above a statement.** Only a type whose parser reads annotations takes a `@note` above a statement. These are the
gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey, the git graph, the flowchart, the swimlane
diagram, the class diagram, the state diagram and the requirement diagram. In every other type such a note gets a warning,
and a write leaves it out, as [What is read now](#what-is-read-now) says.

## What is read now

The parsers of the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey, the git graph, the
flowchart, the swimlane diagram, the class diagram, the state diagram and the requirement diagram read the annotations above
their statements. For every other Mermaid type `src/SplashTheMusical/Parsing/SharedAnnotations.cs` reads the words of the
whole diagram. The parser of the treemap reads the same words. It and the flowchart's check the value of `@view` too:

| Annotation | In a type whose parser reads annotations | In every other Mermaid type |
|---|---|---|
| `@title`, `@subtitle`, `@source`, `@leftout` and `@look`, anywhere | Kept above the keyword line | Kept above the keyword line |
| `@note` above the keyword line | Kept | Kept |
| `@note` above a statement | Kept above the statement, or above the keyword line for a setting | A warning says that it is not kept, and a write leaves it out |
| One of [the type's own words](#each-types-words), or `@view` in a flowchart or a treemap | Read and checked | `@view` is kept above the keyword line, wherever it stands. Its value is checked |
| Any other word | A warning names the type's words. A write keeps the comment | A warning names the type's words. A write keeps the comment only when it stands above the keyword line |

**What is drawn.** A word that is kept above the keyword line is drawn in [the frame](#the-frame) by every Mermaid type, in
every look but `mermaid`. A type that has an enhanced layout draws the frame with it, and
[the frame of the other types](#the-frame-of-the-other-types) stands around mermaid.js's drawing. `@look` picks the look.
`@view` draws [a treemap's bars](#the-treemaps-bars) and [a flowchart's matrix](#the-flowcharts-matrix). In every other type
it is a warning that the type has no such word.

STM's own types, [mockup](mockup.md), [openapi](openapi.md), [asyncapi](asyncapi.md), [jsonschema](json-schema.md),
[avro](avro.md), [graphql](graphql.md), [protobuf](protobuf.md), [xsd](xsd.md), [wsdl](xsd.md#wsdl), [sql](sql.md) and the
[data documents](data-documents.md), take no annotations.

A [figure](figure.md#the-file) takes `@look` alone, and every other annotation is a comment in one.

## The part in focus

`%% @focus` above a statement says that the title is about the part the statement draws. It has no value. No type takes it
yet: the sankey, the pie, the timeline and the quadrant chart each take it with their enhanced layout, and until then it
gets the warning of an unknown word.

```text
%% @title Repairs take almost half of the workshop's hours
pie
    %% @focus
    "Repairs" : 46
    "New orders" : 34
    "Cleaning" : 20
```

- **It adds nothing to the picture.** The part is there without it. It is drawn stronger and the others lighter, each in
  its own colour, as [The parts of a chart](#the-parts-of-a-chart) says. The word gives no reason, so the title says why
  the part matters.
- **Two parts may have it**, and both are in focus then. With every part in focus, none stands out.
- **Without it no part is lighter.** STM never picks a part itself.

## Each type's words

Each example draws in mermaid.js as if its comments were not there.

### Gantt chart

| Word | Above | Value | It says |
|---|---|---|---|
| `@owner` | A task | A name, without an `@` | Who does the task |
| `@progress` | A task | A percentage | How much of it is done, drawn as the filled part of its bar |
| `@planned` | A task | A duration such as `10d`, or an end date in the chart's `dateFormat` | What was planned. The plan is an outline behind the bar, with the difference in words |
| `@wait` | A task | A text: what it waits for | The task is a wait and no one works on it. Its bar is hatched |
| `@asof` | The whole chart | A date in the chart's `dateFormat` | The day the chart tells the state of. It takes the place of today's line |

```mermaid
%% @subtitle The card payments are 6 days over their plan, and the opening moves with them.
%% @asof 2027-01-27
gantt
    title The shop opens online
    dateFormat YYYY-MM-DD
    section Design
    %% @owner Ada
    Pages and texts :done, pages, 2027-01-04, 8d
    section Build
    %% @owner Raj
    Orders :done, orders, 2027-01-11, 7d
    %% @owner Mei @progress 45% @planned 10d
    %% @note The bank changed its message format.
    Card payments :active, crit, pay, after orders, 16d
    %% @wait The bank tests our messages.
    Approval :crit, bank, after pay, 5d
    section Open
    %% @planned 2027-02-02
    Shop is open :milestone, open, after bank, 0d
```

A date in a chart with no `dateFormat` is written `YYYY-MM-DD`. A `@planned` above a milestone takes a date and no
duration. A `vert` task is a line over the rows, so it takes `@note` alone. Any other word above one gets a warning.

A task with `@wait` is still a task of the source. A wait that no task stands for is no comment's to add.

### Sequence diagram

| Word | Above | Value | It says |
|---|---|---|---|
| `@about` | A `participant` or an `actor` | A text | What the participant is, on its card |
| `@phase` | A message or a block | A text | A phase starts here. It runs to the next `@phase` or to the end |
| `@took` | A message | A number with `ms`, `s`, `min`, `h` or `d` | How long it took |
| `@wait` | A message | A text: what the sender waited for | The sender waited before it sent this. The wait is a hatched stretch above the message |
| `@fail` | A message | None | The message says that something failed |
| `@retry` | A message | None | The message tries again what failed |
| `@ok` | A message | None | The message says that it worked |

```mermaid
%% @subtitle The shop tries a second card, so the customer never sees the decline.
sequenceDiagram
    title A declined card still ends in a sale
    participant W as Web page
    %% @about Takes orders and keeps their state.
    participant S as Shop
    %% @about Another company's service.
    participant B as Bank
    %% @phase Place the order
    %% @took 24 ms
    W->>S: Order the basket
    %% @phase Charge the card
    %% @took 31 ms
    S->>B: Charge the first card
    %% @took 310 ms @fail
    %% @note One decline in nine is saved by the second card.
    B-->>S: Declined
    %% @retry @took 29 ms
    %% @wait 2 s, so the bank is not flooded
    S->>B: Charge the second card
    %% @took 742 ms @ok
    B-->>S: Paid
    %% @phase Answer the customer
    %% @took 26 ms
    S-->>W: The order is placed
```

- **A phase's total time** is drawn when every message of the phase has a `@took` and none of them stands in a `par`
  block, or in an `else` or an `option` branch. In any other case a sum would be wrong, so none is drawn.
- **A phase starts outside every block.** A `@phase` inside a `loop` or an `alt` would cut it, so it is a warning that names
  the block, and the phase is not drawn.
- **`@retry` may stand with `@fail` or `@ok`.** `@fail` and `@ok` do not stand together. A message with both gets a warning,
  and the last one counts.
- **A time is a number, one unit and nothing else**, such as `1.5 s`. An hour and 12 minutes are `72 min`.
- **A `@note` stands above any statement** but an `autonumber`, and above an `else`, an `and` or an `option` too. An annotation
  above an `end` has no statement, so it gets a warning.

### ER diagram

| Word | Above | Value | It says |
|---|---|---|---|
| `@about` | A table | A text | What one row of the table is |
| `@rows` | A table | A number, drawn as written, such as `8.4M` or `1,200,000`. It may end in `k`, `K`, `M`, `B` or `T` | How many rows it holds |
| `@mark` | A table or a column | One name or several with commas | The table or column has this mark, such as `personal` |
| `@values` | A column | Values with commas | The values the column may have |
| `@group` | The whole diagram | A name, a colon and the names of its tables | These tables belong together |

```mermaid
%% @subtitle An order copies its prices, so a new price never changes an old order.
%% @group People: CUSTOMER
%% @group Sales: ORDER, ORDER_LINE
%% @group Goods: PRODUCT
%% @mark personal: Erased when the customer asks for it
erDiagram
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_LINE : holds
    PRODUCT ||--o{ ORDER_LINE : "is sold in"
    %% @about A person who has bought something.
    %% @rows 1.2M
    CUSTOMER {
        int id PK
        %% @mark personal
        string email UK
        string country
    }
    %% @about One purchase.
    %% @rows 8.4M
    ORDER {
        int id PK
        int customer_id FK
        %% @values placed, paid, sent, returned
        string status
    }
    ORDER_LINE {
        int order_id FK
        int product_id FK
        %% @note In cents, copied from the product on the day of the order.
        int price
    }
    PRODUCT {
        int id PK
        int price "in cents, today"
    }
```

`@mark` above the keyword line, with a colon, gives a mark its words for the legend. A mark in a column's row is drawn
by its name, so it needs no words. The words are the same as a figure's `mark` line.

`@group` names a table as the source's relationships do, by its name and not by the alias in brackets. A table that only a
relationship names counts, and a `subgraph` is none. A `@note` may stand above a table, a column, a relationship, a
`subgraph`, a `direction`, a `classDef`, a `class` or a `style`.

A table is in one group. Two `@group` lines with one name are one group. Each of these gets a warning:

- **A table that two groups name** stays in the one that the source gives first.
- **A table in a `subgraph`** stays there, wherever the `@group` stands, because a comment does not move what the source draws.
  The rest of the group is drawn.
- **A name that the source does not have** refuses its whole `@group` line, and none of its tables is grouped by it.

[The ER diagram's layout](#the-er-diagrams-layout) says how each word is drawn.

### XY chart

| Word | Belongs to | Value | It says |
|---|---|---|---|
| `@target` | The whole chart | A number of the value axis, a colon and a text | The value to reach or to stay under |
| `@event` | The whole chart | A category or a number of the other axis, a colon and a text | Something happened here |
| `@callout` | The `line` or `bar` under it | `max`, `min`, `first`, `last`, or a category or a number of the other axis, with a colon and a text or without | This value matters. It is drawn with its number, and with the text when there is one |

```mermaid
%% @subtitle The fraud check slowed the checkout, and a queue brought it back under its target.
%% @target 500: Under half a second
%% @event Apr: The fraud check starts
%% @event Jul: The fraud check moves to a queue
xychart-beta
    title "Time to check out, in ms"
    x-axis [Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep]
    y-axis "ms" 0 --> 900
    %% @callout max: Every order waited for the check
    %% @callout last
    line [420, 450, 480, 610, 790, 840, 520, 410, 380]
```

Each may be given several times. A category that holds a comma or a colon is quoted, as in the chart itself.

- **The value axis is the `y-axis`, and the other one the `x-axis`**, in a horizontal chart too.
- **A number is written as in the chart**, without an exponent or a unit. A target may lie outside the axis's range.
- **A category has the chart's own text.** mermaid.js reads `[Week 1, Week 2]` as `Week1` and `Week2`, and a comment may
  name either form. A category named `max`, `min`, `first` or `last` is quoted in a `@callout`.
- **An x axis that the source does not give counts the values** from 1, so `%% @event 4: The sale starts` stands at the
  fourth value.
- **On an x axis with a range**, an event may stand at any number of it. A callout names the place of a value: the values
  stand at even steps from the start of the range to its end.
- **A place that the axis does not have is a warning**, and so is a callout where its line or bar has no value. The axis is
  the one the chart ends up with, so the comments may stand above it.

### User journey

| Word | Above | Value | It says |
|---|---|---|---|
| `@quote` | A task | A text, without quotation marks | What the person said |
| `@fix` | A task | A text | What would make the step better |
| `@lane` | A task | A name, a colon and a text | The task's cell in a lane under the curve, such as where it happens |

```mermaid
%% @subtitle The first bill sells the product. The email check nearly loses the customer.
journey
    title The first hour with a billing app
    section Find it
        %% @quote Looks simpler than what I use.
        %% @lane Where: App store
        Read the reviews: 4: Dana
    section Start
        %% @quote Where is the email? It took 11 minutes.
        %% @fix Let people in first and check the address later.
        %% @lane Where: Mail
        Check the email: 1: Dana, Support
        %% @lane Where: App
        Send the first bill: 5: Dana
```

A lane has one cell for each task, and a task with no `@lane` of that name leaves its cell empty. Lanes with several
names stand under each other in the order the source names them.

- **A task takes one `@quote`, one `@fix` and one `@lane` of each name.** When one is given again above the same task, a
  warning says so, and the last one counts.
- **A `@quote` in quotation marks is a warning**, because the drawing adds its own. Marks around a part of the text are
  fine.
- **A lane's name that holds a comma or a colon is quoted**, as in `%% @lane "Where, and how": By phone`.
- **A `@note` stands above a section or a task.** One above `title`, `accTitle` or `accDescr` is about the whole journey.

[The user journey's layout](#the-user-journeys-layout) says how each word is drawn.

### Git graph

| Word | Above | Value | It says |
|---|---|---|---|
| `@about` | A `branch` | A text | What the branch is for. Above the keyword line it is about the main branch, which no statement makes |
| `@date` | A `commit`, a `merge` or a `cherry-pick` | `YYYY-MM-DD`, with `HH:mm` or without | When it was made |

```mermaid
%% @subtitle The login fault was fixed from the released version, not from the work in progress.
%% @about What customers run
gitGraph
    %% @date 2027-02-01
    commit id: "Release 1" tag: "v1.0"
    %% @about New search, four weeks of work
    branch search
    commit id: "Search index"
    checkout main
    %% @about One fault that kept people out
    branch fix-login
    %% @date 2027-02-09
    %% @note Reported by nine customers in one morning.
    commit id: "Accept long names"
    checkout main
    %% @date 2027-02-10
    merge fix-login tag: "v1.0.1"
    checkout search
    commit id: "Search page"
    checkout main
    merge search tag: "v1.1"
```

- **A `@date` is a day, or a day, a space and a time**, as `2027-02-09 14:30`. A day or a time that does not exist, such as
  `2027-02-30` or `24:00`, is a warning.
- **A branch takes one `@about`, and a commit, a merge or a cherry-pick takes one `@date`.** When one is given again above
  the same statement, a warning says so, and the last one counts.
- **A `@note` stands above any statement.** One above `title`, `accTitle` or `accDescr` is about the whole graph, and an
  `@about` there is about the main branch. A write puts both above the keyword line.
- **A `@note` above a `checkout` or a `switch`** is about the branch it names, because the statement draws nothing.

[The git graph's layout](#the-git-graphs-layout) says how each word is drawn.

### Treemap

A treemap takes the words of [every type](#the-words-of-every-type), and one of them asks for another picture of it:

| Word | Above | Value | It says |
|---|---|---|---|
| `@view` | The keyword line | `bars` | Draw the treemap as sorted bars |

```mermaid
%% @view bars
%% @subtitle The films alone take almost half of the disk.
treemap-beta
title What fills the disk, in GB
"Music"
    "Albums": 61
    "Podcasts": 22.5
"Videos"
    "Films": 212
    "Holidays"
        "Alps": 48
        "Lake": 31
"Documents": 9.5
```

- **Write it when a reader compares sizes.** Lengths from one line are easier to compare than areas. A treemap shows better
  that the parts fill a whole.
- **Without the word the source draws the treemap.** The bars are never the default.
- **Any other value is a warning**, and so is a missing one. The treemap is drawn then.

[The treemap's bars](#the-treemaps-bars) says what is drawn.

### Class diagram

A class diagram has no word of its own. It takes the words of every type, and a `@note` above a statement or a member.

```mermaid
%% @title A bakery's orders
classDiagram
    %% @note The shop's own part, which the web page never writes to.
    namespace Shop {
        class Loaf {
            %% @note In grams, before it is baked.
            +int weight
            +isFresh() bool
        }
    }
    %% @note Paid first: An order is paid before its loaves are baked.
    class Order {
        +int id
    }
    %% @note One order in nine has more than ten.
    Order "1" *-- "1..*" Loaf : holds
    note for Order "Kept for seven years"
```

| The note stands above | It is about | Its heading, when it gives none |
|---|---|---|
| A `class`, a `style`, a `cssClass`, a `click`, a `link`, a `callback` or an annotation such as `<<interface>> Loaf` | The class. Of several classes, the first one the statement names | The class's label |
| A member, in a class's body or in its own statement `Loaf : +int weight` | The member | The class and the member, such as `Loaf: int weight` |
| A relation | The relation | Both classes, and the label when it has one, such as `Order and Loaf: holds` |
| A `namespace` | The namespace | Its label |
| A `note` or a `note for` | The box that the statement draws | None |
| A `direction`, a `classDef`, `accTitle` or `accDescr` | The whole diagram. A write puts it above the keyword line | None |

- **Mermaid's own `note for` stays what it is**, a box in the picture that every host draws. A `@note` is a number in the
  picture and a text under it.
- **A note above the `}` of a class or a namespace** has no statement under it, and gets a warning.

[The marks on the parts of a picture](#the-marks-on-the-parts-of-a-picture) says where each number stands.

### State diagram

A state diagram has no word of its own. It takes the words of every type, and a `@note` above a statement.

```mermaid
stateDiagram-v2
    %% @note On one of two floors.
    Shelf : On the shelf
    %% @note Three weeks: A reader can ask for three more.
    state Loan {
        Out --> Late
        %% @note Runs beside the loan, for the next reader.
        --
        Free --> Asked
    }
    %% @note One in nine is late.
    Shelf --> Loan : borrowed
```

| The note stands above | It is about | Its heading, when it gives none |
|---|---|---|
| A state, its description, `state "label" as id`, a fork, a join or a choice | The state | What the picture calls it |
| A `style`, a `class` or a `click` | The first state the statement names | What the picture calls it |
| A composite state | The composite state | Its label |
| A transition | Its line | Both states, and the label when it has one, such as `On the shelf and Loan: borrowed`. A `[*]` is `Start` or `End` |
| A `--` | The region that starts under it | None |
| A `direction` in a composite state | The composite state | Its label |
| A `note left of` or a `note right of` | The box that the statement draws | None |
| A `direction` outside a composite state, a `classDef`, a `scale`, `hide empty description`, a floating note, `accTitle` or `accDescr` | The whole diagram. A write puts it above the keyword line | None |

- **A state can have several statements.** The notes of all of them stand side by side at the state.
- **A note above the `}` of a composite state** has no statement under it, and gets a warning.

### Requirement diagram

A requirement diagram has no word of its own. It takes the words of every type, and a `@note` above a statement.

```mermaid
requirementDiagram
    %% @note Measured at noon.
    requirement water {
        id: 1
        text: the beds stay wet
    }
    element valve {
        type: part
    }
    %% @note One valve for two beds.
    valve - satisfies -> water
```

| The note stands above | It is about | Its heading, when it gives none |
|---|---|---|
| A requirement or an element, or a field in its braces | The requirement or the element. A write puts a field's note above the statement | Its name |
| A `style`, a `class` or `water:::old` | The first requirement or element the statement names | Its name |
| A relationship | Its line | Both names and the relationship, such as `valve and water: satisfies` |
| A `direction`, a `classDef`, `accTitle` or `accDescr` | The whole diagram. A write puts it above the keyword line | None |

### Flowchart

A flowchart takes a `@note` above a statement and the words of [every type](#the-words-of-every-type), and one of them asks
for another picture of it:

| Word | Above | Value | It says |
|---|---|---|---|
| `@view` | The keyword line | `matrix` | Draw the edges as a matrix |

```mermaid
%% @view matrix
%% @subtitle Loans and Members use each other.
flowchart LR
    subgraph Lending
        Loans --> Members & Fines
        Members -->|open loans| Loans
    end
    Website --> Loans & Members & Catalog
    Fines --> Mail
    Loans & Members & Fines & Catalog & Mail & Website --> Common
```

- **Write it when a graph has too many edges to follow.** A matrix shows at once what everything uses and which nodes use each
  other, however many edges there are. A flowchart shows better which way one request takes.
- **Without the word the source draws the flowchart.** The matrix is never the default.
- **It is for 5 to 60 nodes.** With more than 60 a warning says so, and the flowchart is drawn. Fewer than 5 draw a matrix too,
  which a flowchart shows better.
- **Any other value is a warning**, and so is a missing one. The flowchart is drawn then.
- **A swimlane diagram has no matrix**, though its statements are a flowchart's. `@view` is a warning in one.
- **An animated flowchart keeps its steps.** A node's action plays on the names of its row and its column, and an edge's on its
  cell, as [the matrix's animation](#its-animation) says.

[The flowchart's matrix](#the-flowcharts-matrix) says what is drawn.

A note above a statement is about one part of the picture:

```mermaid
flowchart TD
    %% @note The machine reads the label.
    drop([Book drop]) --> sorted{Damaged?}
    %% @note Three people work here.
    subgraph back[Back room]
        %% @note One in forty: A torn page is the usual reason.
        sorted -->|yes| repair[Repair desk]
        %% @note Glue needs a day to dry.
        repair
    end
```

| The note stands above | It is about | Its heading, when it gives none |
|---|---|---|
| A statement with edges, such as `A --> B --> C` | The first edge the statement adds | Both nodes, and the label when it has one, such as `Damaged? and Repair desk: yes` |
| A statement that adds no edge, such as `A[Shelf]` or `A & B` | The first node it names | The node's label |
| A `style`, a `class` or a `click` | The first node, edge or subgraph it names | Its label |
| A `linkStyle` with numbers | The edge of the first number | As for an edge |
| A `subgraph`, or a `direction` in one | The subgraph | Its title |
| A `direction` outside a subgraph, a `classDef`, `linkStyle default`, `accTitle` or `accDescr` | The whole diagram. A write puts it above the keyword line | None |

- **A write gives each node and each edge a statement of its own**, so a note stands above the part it is about, however many
  parts the statement had.
- **A collapsed subgraph hides the notes of what is in it.** They are in the picture once the subgraph opens. The note of the
  subgraph itself stays.
- **A note above `end`** has no statement under it, and gets a warning.
- **With `%% @view matrix`** a number stands after the name of its node or subgraph, or in the cell of its edge.

### Swimlane diagram

The statements of a swimlane diagram are a flowchart's, and a note above one is about the same part. A note above `subgraph` is
about the lane. It has no word of its own and no matrix.

## The words shared with a figure

A word in both languages has one meaning and one drawing. This table is the list, and [figure.md](figure.md) holds to
it.

| Meaning | In a Mermaid comment | In a figure |
|---|---|---|
| **Title.** What the picture is about | Mermaid's own title, or `@title` | The text after `figure` |
| **Subtitle.** One sentence under the title | `@subtitle` | `subtitle:` |
| **Legend.** What the signs in the picture say. It is drawn from what the picture uses, so no word asks for it | None | None. A `role`, `kind` or `mark` line gives an entry its words |
| **Note.** Something a reader should know, with a heading before a colon or without one | `@note` | A row of `notes:` for the whole picture, and `note:` under a block for the block |
| **Named mark.** A sign the author names, which may stand in many places. Its words are in the legend | `@mark` | `mark`, and the name in brackets |
| **Numbered mark.** A number STM puts where a note or a callout has no room. Its text stands under the picture | None. STM decides | None. STM decides |
| **Callout.** A note that names its own place, such as `max` or a time | `@callout` | `callout` |
| **Source.** What the picture was made from | `@source` | `source:` |
| **Left out.** What the subject has and the picture does not show | `@leftout` | `leftout:` |
| **About.** One sentence that says what a thing is | `@about` | The text after a block's name |
| **Wait.** Nothing happens until something else does. It is hatched where it has a length | `@wait` | `[wait]` |
| **Group.** Things that belong together, in a titled area | `@group` | A block of `map:` with blocks under it |
| **Lane.** A named row across the picture, whose places line up with the rows above and below it | `@lane` | `lane` |
| **Failure.** Something went wrong | `@fail` | `fail` before an edge |
| **Look.** The look the picture draws in | `@look` | `%% @look`, the one annotation a figure takes |

A mark is a sign whose words stand outside the picture. A named mark and a numbered mark are the two sorts of it.

## The frame

The frame is one piece of code that each enhanced type and `figure` calls with its measured picture. Every part is
optional. With no part given, the frame adds nothing, and the canvas is the picture's own.

From top to bottom:

1. **The title**, at the top left.
2. **The subtitle**, under it. It wraps to the picture's width.
3. **The legend**, in a row that wraps. It has an entry for each sign the picture uses and no other: a role, a kind, a
   named mark, a wait, a progress, a plan. An entry is drawn as the picture draws the thing, so a wait's entry is a
   hatched box and a failure's is a line. STM has words for the signs it knows, such as "Planned" or "Critical". The author's words
   take their place where the source gives them.
4. **The picture.**
5. **The numbered marks' texts and the notes of the whole picture**, in one to three columns. A type may give the notes
   a free room inside the picture instead.
6. **The sources line**, which starts with "Source".
7. **The left-out line**, which starts with "Left out".

A note about a statement stands beside what the statement draws. When there is no room for it, a numbered mark stands
there instead, and its text goes to part 5. In a type without an enhanced layout it is always a mark. The numbers follow
the reading order of the picture. The author writes no number.

A narrow picture widens to a least width, so the title stays readable. Text wraps and is never cut.

`FrameLayout.Of` in `src/SplashTheMusical/Rendering` places a `DiagramFrame` around a picture's width and height. It gives
the canvas and where the picture stands on it, and `FrameLayout.Write` draws the parts after the module has drawn the
picture:

- **A frame with a part has a margin of 16** on every side of the picture, and is 320 wide or more without it.
- **The marks' texts and then the notes fill the columns** in their order, each from top to bottom. There are as many
  columns as fit at a width of 220, from one to three.
- **The notes stand in the free room** when it is 160 wide or more and all of them fit. In any other case all of them
  stand under the picture. The marks' texts always do.
- **Several sources share the one line**, with a semicolon after each that does not end a sentence. What was left out
  does too.
- **`NumberedMark` draws the number** in the picture and before its text, so the two are the same.

### The frame of the other types

A type without an enhanced layout is drawn as mermaid.js draws it, with the frame around it when the source has one of
the words `@title`, `@subtitle`, `@note`, `@source` and `@leftout` for the whole diagram. `FramedPicture` in
`src/SplashTheMusical/Rendering` does it for every module at once, in `Mermaid.Draw`:

- **It is for a look that enhances a type**, which is every look but `mermaid` and a host's look with no
  `EnhancedTypes`. A module that draws the frame itself says so in `DiagramModuleBase.DrawsFrame`. An ER diagram with
  `look: handDrawn` has no enhanced layout, so it takes this frame too. So do a treemap without `%% @view bars` and a
  flowchart without `%% @view matrix`, and the bars and the matrix draw their own.
- **A diagram has one title.** With `@title` the frame has the title, and the type draws neither its own nor the room for
  it. `DiagramRenderContext.OwnTitle` gives a layout the title to draw. Without `@title` the type draws its own title in its
  picture, and the frame has none. The accessible title and description are the source's in both cases.
- **The picture is moved and not changed.** It is cut off at the edge of its own canvas, as the root `svg` cuts it off when
  there is no frame, so nothing it draws covers a text of the frame.
- **No text is lost with the title's room.** A pie, a radar chart, a Wardley map, a Cynefin diagram and mermaid.js's gantt
  chart keep a fixed room for their title. With `@title` their picture starts at the highest thing they draw, such as a label
  moved up into that room.
- **An animation plays inside the frame.** The picture's box grows for the callouts, the groups and the badges beside the
  diagram, and the frame stands around them, so none covers a word. The module, the overlays and the view of a close focus
  are in the picture's group, so each place the animation gives moves with it, and the frame is outside. It is never
  dimmed, moved or enlarged. [animation.md](animation.md#attention-actions) says what a close focus does there.
- **A source with none of these words draws the same bytes as without the frame.**

#### The marks on the parts of a picture

A note above a statement in a type without an enhanced layout is a numbered mark at the part the statement draws, with its
text under the picture. A note with no heading of its own has the part's name as its heading. `PartMarks` in
`src/SplashTheMusical/Rendering` numbers, places and draws the marks of every such type. The types are the flowchart, the
swimlane diagram, the class diagram, the state diagram and the requirement diagram, whichever engine lays them out.

- **A mark stands at the top right corner of its part**, half over the edge. A mark of a class's member stands at the right
  edge of the class, at the member's row. A mark of an edge, a transition, a relation or a relationship stands beside its
  label, or on the middle of its line when it has none.
- **Two marks at one part stand side by side**, in the order of the source.
- **A mark moves along the edge of its part** when it would cover a text, another mark, another part or an arrowhead. When
  every place covers something, it stands where it covers the least, and a text counts a thousand times as much as a shape.
- **The numbers follow the order of the picture.** `PartMarks` splits it into rows, each row into columns and so on, and
  reads them from the top left. A group, such as a subgraph or a namespace, comes before what is in it, and a class before its
  members.
- **The picture grows for a mark at its edge**, and nothing else in it moves.
- **In an animation a mark comes and fades with its part**, and stands still while the part is raised. It keeps off the signs
  that the actions `mark`, `badge`, `count`, `fill`, `cut` and `scale` draw at the parts. The texts under the picture are
  always shown.
- **A note about something the picture does not draw**, such as a flowchart's `A ~~~ B` or a `style` of a class that no
  statement adds, keeps its text under the picture, without a number.

A module says what its notes are about, where a mark can stand and what it keeps off, as
[adding-a-diagram-type.md](adding-a-diagram-type.md) describes.

`PartMarkTests` in the conformance project draws every corpus case of these types with a note above each statement and member,
in both outputs. It fails when a mark covers a text or another mark, is cut, or has no text with its number.

`FramedDiagramTests` in the conformance project draws cases of each corpus folder with these words, in every look and both
outputs. It also holds that no text of a picture is cut with `@title` that is whole without it.

## The tones

A tone is a meaning a look gives a fill, an outline, a text colour and a sign. The set is closed. A source that names a
colour, such as `purple` or `#2563EB`, gets a problem that lists the tones.

| Tone | It says | An example of its sign |
|---|---|---|
| `plain` | Nothing to point out | None |
| `active` | Something works here | A play badge |
| `ask` | It needs a person | A question mark |
| `good` | It ended well, or it passed | A tick |
| `muted` | It is over, off or in the background | A bar |
| `other` | A second kind of work, apart from `active` | A ring |
| `fail` | Something went wrong | A cross |

- **A Mermaid comment never names a tone.** Its words have one: `@fail` draws in `fail`, `@retry` in `active` and
  `@ok` in `good`.
- **A figure names a tone only in a `role` or a `kind` line**, as `role decision = ask`.
- **A tone is never told by its hue alone.** Its sign or its outline tells it too.
- **A wait is a hatch and not a tone**, so a wait can stand in any of them.
- **The series of a chart** take colours the look orders. A source does not choose them.

Each look gives the colours, held to a contrast of 4.5 to 1 for text and 3 to 1 for a line, on the fill and on the
background. `fail` and `ask` are never two shades of one hue. The signs are the same in every look.

An edge kind has a tone and draws in its colour, with the tone's sign beside the label. `fail` is dashed, `act` dotted
and a kind with the tone `other` dash-dotted. Every other edge is solid.

[looks-and-svg-writers.md](looks-and-svg-writers.md#the-tones) says where each colour comes from.

## The parts of a chart

The slices of a pie, the nodes of a sankey and the sections of a timeline are areas that stand side by side. `PartColors` in
`src/SplashTheMusical/Rendering` gives them their colours. [The sankey's layout](#the-sankeys-layout) draws with it, and no look turns
that on yet.

- **The colours are the ten that mermaid.js gives a sankey's nodes**, in their order and in every look, because the owner
  chose that scheme. After ten they start again. On a dark background a colour is made lighter until it has a contrast of 3
  to 1 with it.
- **An author's colour wins.** `PartColors.Given` finds the theme variables, such as `pie1` to `pie12`, that the source or the
  host's config sets. The colour a theme gives such a variable is not the author's and is not used.
- **Two parts that touch differ in lightness too**, by a contrast of 1.25 to 1 or more. A part that would have its
  neighbour's colour, such as the eleventh slice beside the first, takes another of the ten. Two colours of an author are
  kept as they are.
- **An outline and a gap stand between two parts.** The outline is a shade of the part's own colour with a contrast of 3 to
  1 with the background, and the gap is the background. So the edge shows to a reader who sees no hue, in a pale colour
  and between two equal ones too.
- **A text on a part has a contrast of 4.5 to 1 with it.** It has the look's text colour, or the background's where only that
  reads. A text beside a part has the look's own colour.

Each colour comes in three strengths, which [`@focus`](#the-part-in-focus) asks for:

| Strength | The area | Its outline | A flow that others cross |
|---|---|---|---|
| Plain | The colour | 1 wide | At an opacity of 0.4 |
| In focus | The colour, a fifth stronger against a light background, and at least 1.9 to 1. On a dark one the colour itself, at 3.6 to 1 or more | 2.5 wide, stronger than the area and at 4.5 to 1 or more | In the area's colour, at 0.8 |
| Beside a part in focus | The colour mixed into the background, to 1.35 to 1 at most, or 2.4 to 1 on a dark one | 1 wide | At 0.15 |

**The series of an XY chart keep their own colours**, which [the tones](#the-tones) give. They are for lines and bars, which a
marker or a texture tells apart. Each is dark enough for a thin line, so they are all about as light as each other: two
that follow each other have a contrast of as little as 1.02 to 1, and neighbours of the ten have 1.38 to 1 or more. Two areas
in them that touch would differ by their hue alone. The ten are no colours for a line in turn, because the palest has a
contrast of 1.6 to 1 with white.

`PartColorsTests` holds the contrasts, the neighbours and the part in focus in every look.

## The default and the way back

The owner asked on Dec 31, 2026: "why don't we always do this as the default and people can opt back to mermaid?"

- **The look `stm`**, `StmDefaultLook`, is the look of a host that names none. It has the config, the theme and the
  stylesheet of the look `mermaid`.
- **`LookOptions.EnhancedTypes`** holds the diagram types that draw in the enhanced layout. It is empty in
  `LookOptions.Default`, and the look `mermaid` keeps it empty. The look `stm`, every look a `LookDesign` makes, such as
  those of `StmLook.All`, and every `ColorSchemeLook` hold the types that are finished. They take them from
  `EnhancedDiagrams.Types` in `src/SplashTheMusical/Looks/StmDefaultLook.cs`, which holds `gantt`, `sequence`, `er`,
  `xychart`, `journey`, `gitGraph`, `treemap`, `flowchart-v2` and `flowchart-elk`. A treemap also needs the comment
  `%% @view bars`, and a flowchart `%% @view matrix`.
- **A type turns on by itself.** Its last step adds it to `EnhancedDiagrams.Types`, once every case of its corpus draws
  well. Until then a comment of the type is drawn only when it is one of
  [the frame's](#the-frame-of-the-other-types), and [What is read now](#what-is-read-now) says which comments are kept.
- **A module asks `LookOptions.Enhances` and never reads the look's name**, as
  [adding-a-diagram-type.md](adding-a-diagram-type.md) says.

The ways back to mermaid.js's drawing:

| Who | How | What changes |
|---|---|---|
| A host | `Look = "mermaid"` in `MermaidOptions` or in a render's options | Every diagram |
| A person at a shell | `stm render --look mermaid`, which wins over the source's `@look` | One render |
| An author | `%% @look mermaid` | One diagram, in every host that has not locked its look |

`@look` takes the name of any look the host has. It names a whole design and not a colour. An author's `@look` wins
over the host's look, also over one a render names, unless the host has locked it. `MermaidOptions.LockLook` locks it,
and so does `StrictStyling`, which reports or refuses an `@look` with the rest of the author's styling. A name that is
no look of the host is a warning, and the host's look draws. The parse gives the warning, and so does a render to the
`RenderOptions.Diagnostics` that do not hold it yet. The names are those of the instance that draws, so a document that
one `Mermaid` parsed finds the looks of the one that renders it.

In the look `mermaid`, only `@look` has an effect. The other annotations are read as in every look and draw nothing,
the frame's among them.

The conformance levels, the fuzzing, the L4 rasters, the same-picture tests and the budgets name the look `mermaid`, as
`StmFactsProvider.OracleLook` and `StmBenchmarks.Stm`. They go on comparing STM with mermaid.js. `DefaultLookTests`
holds the look `stm` to the look `mermaid` in the types that have no enhanced layout, and in a treemap and a
flowchart without `@view`.

## What a plain source gets

A source with no annotation gets the enhanced layout too. It gets a better drawing and no content that it does not
hold.

| Type | From the source alone |
|---|---|
| Gantt chart | Names in a column at the left, bars at the right on one axis, weeks or months over the days, a line from a task to the one that waits for it, a sign for `crit` besides its colour, and a legend |
| Sequence diagram | Participants as cards, rows of even height, and every text beside or over its own line |
| ER diagram | Tables as cards, a sign for each key, and a relation that ends at its foreign key's row when the names show which one it is |
| XY chart | Quiet grid lines, round steps on the axis, and a line's name at its end |
| User journey | The scores as a curve over the sections |
| Git graph | Branches as named rows, with commit labels that do not touch |
| Treemap | mermaid.js's treemap. The bars need `%% @view bars` |
| Flowchart | mermaid.js's flowchart. The matrix needs `%% @view matrix` |

- **Nothing is guessed.** STM draws no owner, no phase and no reason that the source does not state. A relation whose
  column is not clear ends at the card.
- **The legend is drawn when the picture uses a sign.** A chart of one series has none.
- **A better layout can still read worse for one source.** A type is not turned on while a case of its corpus does,
  unless the step that turns it on lists the case with its reason.

### The gantt chart's layout

`GanttEnhancedLayoutStep` and `GanttEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Gantt` draw it from the same
`GanttDb` as mermaid.js's drawing, so the dates, the excluded days and what is refused are the same.

- **The names stand in a column at the left.** A name longer than 220, or than a quarter of a wider page, wraps. One long
  word widens the column to 300 before it is broken.
- **`GanttClock` is the axis**, and it knows nothing of tasks. [A figure's lanes](figure.md#lanes-and-their-clock) have it
  too, and `ClockBar` draws the bars, the hatch and the torn edge of both. Its ticks are the finest whose labels have room, and no finer
  than the chart's own times. Where those give fewer than four labels, the next finer ticks are drawn, with a label on every
  second, third or later one. The months stand over the days, the days over the hours and the years over the months. A
  part of a date that the `dateFormat` does not give is not written. The clock is repeated under the rows when they are
  taller than 620.
- **`tickInterval` and `axisFormat` are kept** while they say something. Labels that do not fit are left out at even steps.
  An `axisFormat` that gives one label to the whole chart, such as `%Y` over a week, gives way to the clock's own labels.
- **A milestone is a diamond with its date**, and a critical task has an exclamation mark before its name.
- **Today and each `vert` task are a line with a text over the rows.** Texts that would touch stand in lanes. A `vert` with the
  time and the text of another is drawn once. Today's line has its date, and is drawn only inside the chart's time.
- **A line with an arrow runs from the end of a task to each task whose start names it with `after`.** `until` draws none.
- **Excluded days are a quiet band** in a chart of 200 days or less. In a longer one a weekend is too narrow to see.
- **In compact mode** a name stands in its bar, or beside it when it does not fit, and a row takes a task only where its bar
  and its name are free.

The comments add to it, in `GanttDetails` and `GanttEnhancedTexts`:

- **The owners stand in a column** between the names and the bars, under the word "Owner". A chart without an owner has no
  such column.
- **The progress is the filled part of the bar**, in the colour that stands out more from the background, with the
  percentage beside the bar. A bar without a `@progress` has no percentage and no filled part.
- **The plan is a dashed outline around the bar**, from the task's start, as high as the row allows. A milestone's is a dashed
  diamond at the planned date.
- **The difference stands beside the bar in words.** A duration gives "6 days over plan" or "2 days under plan", a date
  "6 days after plan" or "2 days before plan", and no difference "as planned". Excluded days do not count, so 16 days
  planned for 10 are 6 days over whatever weekends lie between. A planned date is read as the task's own end is, with
  `inclusiveEndDates` too.
- **A wait is a hatched bar** with its text as a note. A milestone with a `@wait` has the text alone.
- **A note stands beside its bar**, or under it in two lines of 340 at most, where no line goes through it. In any other case
  a numbered mark stands beside the bar. A section's one note stands in the section's row. The notes of a `vert` task, and
  several notes of a section, are always marks.
- **A note above a `click`** is about the first task it names. A note about a section without a task, or a `click` on no task,
  stands under the picture.
- **The line of `@asof` says "As of" and its date**, and is drawn with `todayMarker off` too. The clock grows to hold that day
  and every plan.
- **In compact mode** the owner, the percentage and the difference follow the name beside the bar, and every note is a mark.
- **Values move before they cover a line.** They stand at the right of the bar, at its left, or under it, and only when a line
  crosses each of these does a background under the text interrupt the line.

A chart plays every animation that mermaid.js's layout plays, as
[animation.md](animation.md#gantt-charts-timelines-and-journeys) says:

- **An effect stands on the task's bar**: a mark's ring, a badge, a raise and a sweep's growth. A callout starts after the
  texts beside the bar, and a close focus and a group hold the name too.
- **The texts, the plan and the lines to the task fade with the bar and stand still**, because a name far from its bar would
  move away if the bar's raise scaled it. They are in the follower that `AnimationFollowers.TextsId` names.
- **A section is its title, and a `vert` task its text.** A section's notes and the line of a `vert` are their followers.

The chart reads `useWidth`, `useMaxWidth`, `axisFormat`, `tickInterval`, `topAxis` and `displayMode` of the `gantt` config.
`topAxis` repeats the clock under the rows, because the clock is always at the top. The sizes and the paddings are the
layout's own, so the other keys, such as `barHeight` and `leftPadding`, change nothing.

### The sequence diagram's layout

`SequenceEnhancedLayoutStep` and `SequenceEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Sequence` draw it from the
same `SequenceDb` as mermaid.js's drawing. It draws the words of [the comments](#sequence-diagram) and of the frame. A
ZenUML diagram has a layout of its own, which no look changes.

- **`SequenceColumns` places the lifelines.** A gap is as wide as the cards and the texts in it need. What stands over
  several gaps widens them evenly, and only by what they lack. So one long text widens one column and not all of them.
- **A participant is a card with its name.** An `actor` and each other type has its sign and its word, such as "Database".
  The names of its links stand on the card. They cannot be clicked, because STM writes no link into an SVG.
- **The cards are repeated under the rows** when those are taller than 620, unless `mirrorActors` is `false`.
- **A `box` is a tint of its colour** behind its participants, with its text over them. A pale colour stays as it is, and a
  strong one is mixed with the background. A box without a colour is grey.
- **A message's text stands over its line.** When the line passes other lifelines, the text stands in the gap nearest to the
  line's middle that is wide enough. When none is, it stands across the lifelines, which it interrupts. It never stands on
  an activation.
- **A message wraps** at 220, or at the room between its columns up to 420. The lines of a wrapped text are about as long as
  each other. One long word takes up to 420 before it is broken. A line break of the source stays.
- **A message to its own sender** is a loop with its text at the right of it.
- **Each arrow has its own head**, a path at the line's end. `->>` has a filled one, `-)` an open one, `-x` a cross and `->`
  none. A half head stands on the side its name says, in both directions. A central connection has a circle on the lifeline.
- **A number of `autonumber` stands in a ring** before the first line of its message's text.
- **An activation starts at the line of the message before it.** A nested one stands beside the one around it. One that the
  source does not end runs to the end of the lifeline. One that starts or ends right after the start of a block starts or ends
  under its tab, and one that ends after a block passes its end.
- **A created participant's card stands at the end of the message that creates it.** The lifeline of a destroyed one ends in a
  cross under its last message.
- **A note is a box beside its lifeline or over it.** One over several participants reaches past the outer two.
- **A block is a frame around its messages.** `loop`, `alt`, `opt`, `par`, `par_over`, `critical` and `break` have a tab at the
  top left with the source's keyword and its text. The tab has a row of its own, and the lifelines and the activations pass
  behind it. A `par_over` has the word `par`, as in mermaid.js's drawing.
- **A branch starts at a dashed line** with a tab of its own for `else`, `and` or `option`. Every second branch has a tint.
- **A frame reaches as far as what it holds**: its lifelines, the texts and the notes beside them, and the cards created in it.
  A frame in another one is 8 smaller at each side, and no side stands on a lifeline. An empty block is around all participants.
- **A block's text wraps** at 220, or at the room in its frame up to 420.
- **A `rect` is an area of its colour** without a tab. A colour on which a text would not be readable is mixed with what is
  around it. Without a colour, or with one that could not be told from what is around it, the area is a little darker than
  that, or lighter in a dark theme.

The comments add to it, in `SequenceDetails` and `SequenceEnhancedSides`:

- **A phase is a band behind its rows**, with its name and its total at the left. The band of a phase runs from its first row
  to the next phase, and the rows before the first `@phase` have none.
- **A total is written with two units at most**, such as "1.11 s" or "2 min 52 s". A phase that holds a `@wait` has the words
  "without the wait" under its total, because a wait is a text and no number.
- **The times stand in a column** at the right of the participants, under the word "Time", each beside the last line of its
  message's text. A time is written as the source writes it.
- **The longest time is bold with the word "longest"**, and so is the longest phase. Nothing is the longest when no time is
  shorter, and no phase is while a phase has no total.
- **`@fail`, `@retry` and `@ok` are a sign before the message's text** and the colour of its line: a cross, a round arrow and a
  check. With `@retry` and another one the message has both signs, and the line has the other one's colour. The arrow and the
  dashes stay the source's.
- **A wait is a hatched stretch on its sender's lifeline**, in a row of its own above the message, with its text beside it.
- **What a participant is stands on its card**, under its name.
- **A note stands beside its row**, at the right of the times, in at most 4 lines. A longer one is a numbered mark there, with
  its text under the picture. A note about a participant or a `box`, or above a statement that draws no row, such as
  `activate` or `link`, is a numbered mark on the card or beside the title of the `box`. One about nothing that is drawn stands
  under the picture without a number.
- **The legend names each sign that the picture has**: failed, tried again, worked and waiting.

A diagram plays every animation that mermaid.js's layout plays, as [animation.md](animation.md#sequence-actions) says.
`SequenceAnimation` gives the places, the colours and the lines:

- **A dot, a drawn line and a stream run along the message's own line**, from the sender to the head at the receiver, and
  around the loop of a message to its own sender. They take the line's colour.
- **A mark's ring, a badge and a raise stand on the participant's card.** A callout of a message starts after the texts at
  the right of its row, so its leader crosses none of them.
- **The time, the note, the wait and the mark of a message fade with it and stand still**, and so do a participant's marks.
  They are in the follower that `AnimationFollowers.TextsId` names.
- **An activation that the source does not end comes with the message before it**, because no target names it.
- **The phases, the frames of the blocks and the boxes are always shown.**

The diagram reads `mirrorActors`, `hideUnusedParticipants`, `showSequenceNumbers`, `messageAlign`, `noteAlign` and
`useMaxWidth` of the `sequence` config. The sizes, the margins and the fonts of messages, notes and actors are the layout's
own, so the other keys, such as `actorMargin` and `messageFontSize`, change nothing.

`SequencePicture` in the tests reads the texts, the boxes and the lines from an SVG. `SequenceEnhancedTests` of the
conformance project fails when a text of a corpus case is over a line, a card or another text, when two frames touch, and when
a message or a note is not in the blocks and the branch that hold it in the source.

### The ER diagram's layout

`ErEnhancedLayoutStep`, `ErPlacement` and `ErEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Er` draw it from the same
`ErDb` as mermaid.js's drawing. It draws the words of [the comments](#er-diagram) and of the frame. The tables of a
[SQL file](sql.md#the-layout) are drawn in it too, and follow the option of `er`. A diagram whose config has
`look: handDrawn` keeps mermaid.js's layout in every look, because only that layout draws its strokes.

- **A table is a card.** Its name or its alias stands in a head, and each column has a row with its keys, its name, its type
  and its comment. A part that no column of the table has takes no room. A table without columns is its head alone.
- **The shadows of a look lie under the relationship lines**, so the sign at a line's end shows in a dark look too.
- **A key has a sign and its letters**: a key for `PK`, an arrow for `FK` and a diamond for `UK`. The name of a primary key
  column is bold. The legend says the words.
- **A line ends at the row of a foreign key** where `ErForeignKeys` finds the one column that the relationship is about, and
  else at the card. It never ends at the row of another column. The end at the other table is at its card, because the
  source does not say which column a foreign key refers to.
- **The line comes in from a side** to reach its row. In a diagram that flows down or up it runs beside the card to the row,
  in a lane of its own, and the cards keep that room clear.
- **A cardinality is the sign of crow's foot notation** at its end of the line, outside the card. The legend gives each that
  the picture has its words, such as "Zero or more". A non-identifying relationship is dashed.
- **Lines that end at one row stand apart**, and so do the lines at one side of a card. A card grows when its ends need more
  room than it has.
- **A relationship of a table with itself** is a loop beside the card, with its label at the loop. It goes to the row of the
  foreign key, such as `manager_employee_id`, where there is one.
- **A name wraps** at 220 and a comment too, and a column's name and type at 180. One long word takes up to 360 in a head and
  300 in a row before it is broken. The label of a line wraps at 160.
- **A `subgraph` is an area with its title** around its tables, and a line may end at it. The title stands where no line comes
  through. An area that is too narrow for that gets wider, and the diagram is laid out again. Where an engine still leaves no
  such place, a box under the title interrupts the line.
- **`classDef`, `class` and `style`** colour the card's head, its outline and its texts. The rows keep the theme's colour. A
  text colour that could not be read on what is under it is replaced by one that can.

The comments add to it, in `ErDetails`, `ErGroup` and `ErEnhancedTexts`:

- **A `@group` is an area with its title**, drawn as a `subgraph` is. The engine gets it as a group, so its tables stand together,
  and no other table stands in it. The title is the name as written, without Markdown, and wraps at 260. No relationship
  ends at the area, because the source's relationships name tables.
- **What a table holds stands in its head**, under its name. It wraps at the card's width, or at 220 in a narrower card. One of
  more than four lines gets up to 320.
- **The number of rows stands at the right of the name**, as written and with the word, such as "8.4M rows" or "1 row".
- **The names of all tables stand at the left** once one table has a sentence, a number of rows or a mark, or a card has a number
  in its head. Else they stand in the middle of their heads.
- **A mark is its name in a pill**, beside the table's name where there is room and else under it, and in a column's row after the
  type. The pills of a table's columns stand under each other.
- **The legend has each mark of the picture that the source gives words.** One without words is not in it.
- **The values of a column stand in its row** with a dot between two, as "placed · paid · sent". A line ends after a dot and
  not in a value.
- **A note of up to three lines stands on the card**: a table's under its rows, and a column's in its row under the comment and the
  values. A longer one is a numbered mark after the pills, with its text under the picture.
- **A note about a relationship or a `subgraph` is a numbered mark** after the label or the title. A note above the `direction` of a
  `subgraph` is about that `subgraph`, and one above a `class` or a `style` about the first table or `subgraph` it names. One
  about nothing that is drawn, such as a `classDef`, stands under the picture without a number.
- **A table that two statements give** has the last sentence and the last number of rows, and the marks and the notes of both.

A diagram plays every animation that mermaid.js's layout plays, as [animation.md](animation.md#other-graph-types) says.
`ErAnimation` gives the places, the colours and the lines:

- **A dot, a drawn line and a stream run along the relationship's own line**, from the first end to the second, and around the
  loop of a table with itself.
- **A table plays as its card**, with its rows, its marks and its notes. A mark's ring, a badge and a raise stand on the card.
- **A label comes with its line**, with the number of its note. A callout of a relationship starts at the edge of its label.
- **A `subgraph` is its area with its title.** The area of a `@group` is always shown, and no target names it, also when it has
  the name of a `subgraph`. The notes under the picture are always shown.

A foreign key belongs to a relationship when its column has the key `FK` and its name says the other table:

| The column | The table | Why |
|---|---|---|
| `customer_id`, `customerId`, `fk_customer`, `customer` | `CUSTOMER` | The table's name, with or without a word for a key |
| `sku` | A table whose primary key is `sku` | The primary key's name, unless it is one many tables have, such as `id` |
| `billing_address_id` | `ADDRESS` | The table's name after other words. When `BILLING_ADDRESS` is a table too, the column names that one, also in `old_billing_address_id` |

Case, separators and a plural do not count.

The column must be able to hold the relationship. So it is in the table at the end with many rows, or in either table of a
relationship of one to one. A relationship of many to many has no column, and its line ends at the cards.

When two columns fit, the label picks one only if it is the column's name or the words before the table's, such as
`billing`. A label that is a column's whole name picks it in every case. When two columns or two relationships are left,
none is picked, and the lines end at the cards. Two tables with the primary key `sku` are such a case for a column `sku`.

The engine is `layout: dread` where neither the diagram nor the host sets `layout`. `LayoutPorts` tells it where each end is
held and how much room to keep beside a card. Another engine places the cards with that room around them, and `ErPlacement`
takes each line from there to its row. dagre places a group without its title, so `ErPlacement` keeps the title's width beside
one of the group's cards. The diagram reads `nodeSpacing`, `rankSpacing` and `useMaxWidth` of the `er`
config. The sizes, the paddings and the fonts are the layout's own, so the other keys, such as `entityPadding`,
change nothing.

`ErPicture` in the tests reads the cards, the rows, the lines and the texts from an SVG. `ErEnhancedTests` of the conformance
project fails when a corpus case has a text or a mark over a line, a card, a sign or another text, a text past its head or row, a line through a card, a line that
does not end at the row of its foreign key, or a line that ends at the row of any other column. It fails too when a group's area
does not hold its own tables, or meets another table or another area, and when a line goes through a title.

### The XY chart's layout

`XyChartEnhancedLayoutStep` and `XyChartEnhancedRenderer` in `src/SplashTheMusical/Diagrams/XyChart` draw it, with the title,
the frame's words and the words of [the comments](#xy-chart). `XyChartDetails` reads what the comments say, and
`XyChartEnhancedRemarks.cs` holds the part of the layout that places it.

- **An axis has round steps** of 1, 2, 2.5 or 5 times a power of ten, which `XyChartSteps` finds. Each step has a quiet grid
  line. Numbers from 10,000 have commas.
- **The value axis keeps the source's range**, and a side of it grows when a value is outside. A range from high to low turns
  the axis round. Without a range, the axis starts at zero when the chart has a bar, or when the lowest value is half of the
  highest or less.
- **A bar stands on zero**, or on the end of the axis that is nearest to it. It is 1.5 long at least, so a zero can be told
  from a missing value.
- **The bars of several series stand side by side.** mermaid.js draws them over each other.
- **An x axis that the source does not give counts the values** from 1. A number axis puts the values of each series at even
  places from its start to its end, as mermaid.js does.
- **A series has its colour from [the tones](#the-tones)**, or from the source's `plotColorPalette`. A colour that is too close
  to the background is made darker or lighter.
- **A series is told from the others without its colour.** `SeriesDrawing` gives each line its marker. Bars are full, pale with
  an outline, hatched or striped. A line over bars has an edge in the background's colour. The markers of a long line stand
  24 apart or more.
- **A line's name stands at its end**, in its colour. Names that would meet move apart, and a dotted line leads to each. In a
  horizontal chart they stand under the rows. A line that ends before the others, or whose name has no room there, is in the
  legend.
- **Bars have a legend** when the chart has another series. The name of the only bar series stands over the plot.
- **The names of the categories wrap** to three lines, and very long ones to six. Names that do not fit turn by 45 degrees and
  then by 90, and the last resort is to leave names out at even steps. `XyChartNames` decides it. A horizontal chart has its
  names at the left, wrapped at 180, and grows for up to 80 of them.
- **The text of a point stands in the nearest free place**, which `XyChartRoom` finds. It covers no line, no bar and no other
  text. A dotted line leads to one that is further away. A text without a free place has a numbered mark, and stands under the
  chart.
- **A target is a dashed line** across the plot at its value, over the bars and under the lines. Its words stand at its end,
  beside the plot, or under the rows of a horizontal chart. They share that side with the names of the lines, and words that
  would meet move apart. The value axis grows for a target outside the data or the source's range.
- **An event is a thin line** across the plot at its category or its number, behind the bars. Its words stand over the plot, or
  at the right of a horizontal chart. Words that would meet move apart, and the line bends to them. A bar's value may interrupt
  the line, and no other text does.
- **A callout is a dot** on its value with the number beside it in the series' colour, and its text under the number. It takes
  the nearest free place as a point's text does, and its text wraps narrower for a near one. The value axis leaves room past the
  point for a text of up to five lines. Callouts of one value share a dot. A bar that is called out has no second number.
- **Words without room have a numbered mark**, and stand under the chart with their value or their category. These are the
  longest words of events that do not fit beside each other, a target or an event of more than four lines, and a callout without
  a free place.
- **A note above a series or an axis** stands under the chart, with the name of the series or the axis when it has no heading.
- **A bar's value** is in the bar when it fits, and past its end when it does not or when `showDataLabelOutsideBar` is set. Each
  series has its own values. A value that no place is free for is left out.
- **The chart has the size of `width` and `height`**, its frame included. It grows when its bars, its rows or its texts need
  more. The value axis is repeated over the rows when those are taller than 620.
- **A chart without a word or a callout is a sparkline** when the config hides the numbers of both axes, or when it is less than
  100 high and the source names no category. It has only its bars and its lines, and the longest bar fills the chart.
- **The chart draws its background** when `backgroundColor` asks for another one than the page's. It also does when the source
  names a theme whose background is another one, such as `dark`, because its texts are made for that background.

A chart plays every animation that mermaid.js's layout plays, as
[animation.md](animation.md#xy-pie-radar-and-quadrant-charts) says. `XyChartAnimation` gives the places and the colours:

- **A bar grows from what it stands on**, to either side of zero. A bar that is pale, hatched or striped grows pale with its
  outline.
- **A callout's dot is part of its bar or its line**, so it fades, moves and is scaled with it. The value in or over a bar is too.
- **The number and the text of a callout fade with the value and stand still**, and so do the name of a line and the texts of
  its points. They are in the follower that `AnimationFollowers.TextsId` names.
- **A mark's ring is around the bar and the dot on its end.** A badge and an animation's callout keep off the texts of the
  chart where they can.
- **The axes, the legend, the targets, the events and the notes are always shown**, because no target names them.

The chart reads `width`, `height`, `useMaxWidth`, `showTitle`, `showLegend`, `showDataLabel`, `showDataLabelOutsideBar` and
`chartOrientation` of the `xyChart` config. Of an axis it reads `showLabel` and `showTitle`, and of `xAxis` also `showTick`,
`showAxisLine` and `labelRotation`. Of the theme's `xyChart` it reads `backgroundColor`, `plotColorPalette` and the colours of
the labels and the titles of both axes, which it makes readable. The sizes of the texts and the paddings are the layout's own,
so the other keys, such as `titleFontSize` and `plotReservedSpacePercent`, change nothing. Nor do `titleColor`,
`dataLabelColor` and the colours of the ticks and the axis lines.

`XyChartPicture` in the tests reads the texts, the bars, the lines, the targets, the events and the callouts from an SVG.
`XyChartEnhancedTests` of the conformance project draws the corpus in every look. It fails when a text is cut, when one covers
another text, a line, a dot or the end of a bar, when two bars touch, when a text or a series has too little contrast, and when
a bar, a point, a target, an event or a callout is not at its value. The unit tests do the same for random charts.

### The user journey's layout

`JourneyEnhancedLayoutStep` and `JourneyEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Journey` draw it, with
the title, the frame's words and the words of [the comments](#user-journey). `JourneyDetails` reads what the comments say, and
`JourneyQuotes` finds the places of the quotes.

- **The scores are one curve**, from left to right in the order of the tasks. It is the monotone cubic of d3's
  `curveMonotoneX`, so it is never over or under both of the scores it joins.
- **Each score is a face**, with the mood mermaid.js gives it: a smile over 3, a sad face under 3 and a straight mouth at 3.
  The area between the curve and the score 3 has the colour of `good` over it and of `fail` under it.
- **The lowest and the highest score stand out.** Their faces are larger and have their number. They are full too, unless the
  lowest score smiles or the highest is sad. When every task has one score, none stands out.
- **The lines go from 1 to 5**, and further when a score is outside that. Over ten scores apart, they stand at the round steps
  of `XyChartSteps`.
- **A score that is not a number has no face.** "No score" stands in its column, and the curve has a gap there. An empty score
  is 0, as in mermaid.js.
- **A section is a band over its tasks.** A section without a task keeps an empty column. mermaid.js leaves it out. Tasks before
  the first section have no band.
- **Each person has a mark**, under each of their tasks and with their name in the legend. `JourneyInitials` gives each person
  initials that no other has, so a mark is told without its colour.
- **Every task has a column of the same width**, from 96 to 160. A name wraps to three lines, or to five where that keeps the
  journey in one row. A longer name takes more lines, and no name is cut.
- **A long journey wraps into rows** of 1020 at most, or of `useWidth`. Ten short tasks fit one row. `JourneyRows` makes the rows
  about the same length and breaks between two sections where it can. The curve leaves a row with an arrow and comes back at the
  same score in the next one. A section that goes on has its band in both rows, open at the cut.

The comments add to it:

- **A quote is a card over or under its task's point**, in quotation marks, with a line to the point. It stands over a score
  of 3 or more and under a lower one, so it is outside the coloured area, unless the other side is much nearer. It takes the
  nearest place there that covers no part of the curve, no face, no score and no other quote. The row grows where the card needs
  room over or under the lines.
- **A quote is wider than its column**, up to 260, where the tasks beside it have none. A quote of a task without a score stands
  at its "No score".
- **A fix is a card under its task's name and people**, with the word "Fix" over its text.
- **A lane is a row of cells under the fixes**, with its name over it at the left. Every task has a cell, and the cell of a task
  without a text is an empty outline. A section without a task has no cell. Each row of a long journey has every lane.
- **A note above a task is a numbered mark** under its name, and one above a section is a mark in the section's band where that
  starts. The texts stand under the journey.
- **A column is up to 224 wide** in a journey of one row where that keeps a quote, a fix or a cell to five lines. A longer text
  takes more lines, and none is cut.

A journey plays every animation that mermaid.js's layout plays, as
[animation.md](animation.md#gantt-charts-timelines-and-journeys) says. `JourneyAnimation` gives the places and the colours:

- **A task is its face.** A mark rings the face with its number, and a raise and a paint act on the face alone.
- **The curve comes to a task.** The part of the curve and of the coloured area from the task before, the arrow from the row
  before, the name, the people, the quote, the fix and the cells fade with the face and stand still. They are in the follower
  that `AnimationFollowers.TextsId` names.
- **A badge and a count stand at the side of the face away from its quote.** Without a quote they stand under a smile and over
  any other face, so they stay off the sections' bands.
- **A callout stands under the journey.** When a row or a note stands under the task, its leader turns under the task's own row
  and the callout stands at the right, so the leader crosses no text.
- **A group outlines the columns of its tasks**, closer than other groups, because the next column is near. A quote that is
  wider than its column may reach over the outline.
- **A section is its bands**, in every row it goes through. A paint changes the first of them alone, because a layer of the
  manifest holds the paint of one shape.
- **The lines of the scores, the lines between two sections and the names of the lanes are always shown.**

Of the `journey` config the layout reads `useWidth` and `useMaxWidth`. The sizes and the colours are its own, so the other keys,
such as `width`, `taskFontSize`, `sectionFills` and `titleColor`, change nothing.

`JourneyPicture` in the tests reads the faces, the marks, the curves, the cards, the cells and the texts from an SVG.
`JourneyEnhancedTests` of the conformance project draws the corpus in every look. It fails when a text is cut or stands over a
line, the curve, a face or another text, when a text has too little contrast, when a face is not at its score, and when the
curve leaves the heights of the two scores it joins. It fails too when a card or a cell covers the curve, a line or a face, and
when a quote, a fix, a cell or a note is missing or is not at its own task. The unit tests do the same for random journeys.

### The git graph's layout

`GitEnhancedLayoutStep` and `GitEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Git` draw it, with the title,
the frame's words and the words of [the comments](#git-graph). `GitDetails` reads what the comments say.

`GitHistory` runs the statements once more and gives each branch its start, its end and its lane. What mermaid.js refuses is
refused here too, because `GitData` reads the document first.

- **A branch is a lane**, from the commit it was made from to its last commit or its last merge. Its name stands at its start:
  over the lane from left to right, and beside it in an upright graph.
- **A finished branch frees its lane.** A branch is finished when its last commit was merged. The next branch may then have the
  lane. A branch that was never merged keeps its lane to the end.
- **The `order:` of the branches is the order of their lanes.** A branch never stands over one of a lower order that it is
  beside. `mainBranchOrder` counts too.
- **The commits stand in the order of the source**, unless [every one has a date](#a-git-graph-to-scale). With
  `parallelCommits` those at the same distance from the start stand side by side.
- **A line changes its lane only between two commits**, and never where a label or a name stands. A label moves its commit
  along the lane until both have room. So no label touches another one, a commit or a lane.
- **A label has up to four lines**, and up to 156 in width from left to right or 220 in an upright graph. A longer text has a
  numbered mark in the graph, and stands under it.
- **An id that mermaid.js makes up is left out.** A message, which mermaid.js does not draw, stands under the id, or alone where
  the commit has no id.
- **A merge, a cherry-pick, a highlight and a reverse each have a sign**, with its word in the legend. A merge with
  `type: HIGHLIGHT` has both.
- **A cherry-pick has a dashed line from its source**, which runs between two lanes. Without a `tag:` its label says where it
  comes from, in place of mermaid.js's tag `cherry-pick:id`.
- **A tag is a chip with a hole**, under the label or beside it in an upright graph.
- **A long graph from left to right wraps into rows** of 1020 at most, or of `useWidth`. One that is up to a quarter wider than
  1020 stays in one row. A lane that goes on leaves its row with an arrow, and has its name again in the next one. An upright
  graph has no rows.
- **A commit that takes the place of an earlier one with its id** stands where it was made, as in mermaid.js. A branch that
  started at the earlier one starts at the last commit before it.

The comments add to it:

- **A branch's sentence stands under its name** at the start of its lane, in three lines where it is up to 216 wide, or 220 in
  an upright graph. A longer one takes more lines, and none is cut. A lane that goes on in another row has its name there
  again, and not its sentence.
- **A date stands with its commit**, over the label. It has the year on the first commit and on each one of another year than
  the one before it, as `Feb 1, 2027` and then `Feb 9` or `Feb 9, 14:30`.
- **A note is a card at its commit, under the label and the tags, or under the sentence of its branch.** A card has up to four
  lines, and the cards of one commit or branch have up to six. Any other note is a numbered mark there, and its text stands
  under the graph. A note above a commit that a later one with its id takes the place of stands there too, without a mark.
- **With `showBranches` or `showCommitLabel` off** the sentences, the dates and the notes stay. A branch without a commit is
  then drawn only when it has a sentence or a note.
- **When every commit has a date, the lanes stand to scale**, as [A git graph to scale](#a-git-graph-to-scale) says. When one
  has none, the commits stand in order as without any.

A git graph plays every animation that mermaid.js's layout plays, as [animation.md](animation.md#git-graphs) says.
`GitAnimation` gives the places and the colours:

- **A commit is its sign with all that stands at it**: its label, its date, its tags and its notes. They come, fade and scale
  together, about the middle of the sign. A paint colours the outer shape of the sign and nothing else.
- **A line in two rows is one arrow.** A travel and a draw run through its first row and then through its second one, with one
  overlay for each, because a dash pattern starts again at each part of a path.
- **The line from a branch's name to its first commit comes with that commit**, and so does the break before a commit. A branch
  without a commit has its line with its name.
- **A branch is its name, its sentence and its notes.** Its names in later rows come and fade with it, and a paint changes the
  first one alone.
- **A badge stands over its commit where that is free, and otherwise under the commit's texts** with the count. There it may
  stand a little to the side. In an upright graph both stand after the commit's texts. The picture grows to hold them.
- **The legend, the title and the notes under the graph are always shown.**

Of the `gitGraph` config the layout reads `showBranches`, `showCommitLabel`, `mainBranchOrder`, `parallelCommits`, `useWidth` and
`useMaxWidth`. No label is turned, so `rotateCommitLabel` changes nothing. The theme's `git0` to `git7` change nothing either,
because the branches have the colours of a chart's series.

`GitPicture` in the tests reads the commits, the lines, the names, the tags, the labels, the dates, the sentences, the notes and
the breaks from an SVG. `GitEnhancedTests` of the conformance project draws the corpus in every look. It fails when one of the
texts is cut or touches another one, a commit, a line or a break, when a line goes over a commit that it does not end at, when a
commit is not joined with its parents, and when a commit, a name, an id, a message or a tag of the source is missing. It fails
too when a date, a sentence or a note is missing or is not at its own commit or branch, when a commit of a graph on a scale
stands before an earlier one, and when a break does not say its time. The unit tests do the same for random graphs.

#### A git graph to scale

- **Two neighbouring commits are at least as far apart as the time between them.** They are further apart only where a label, a
  note, a name or a line between them needs the room, as for commits of one day.
- **The scale is the graph's own.** At a small one the texts make a short gap as long as a long one, and at a large one the
  long gaps break. `SetScale` takes the one that does the least of both, and it counts the length of the graph too.
- **A long gap is a break**: two jagged lines through every lane, with the time between the two commits before the first lane,
  as "81 days". A gap is long when it would be over three times the length that the middle one needs, or over half a row.
- **The commits stand in the order of their dates**, also where the source gives all of one branch before the next one.
- **A date earlier than the one of a commit before it in the graph**, such as its parent or the last commit of the branch it
  merges, does not move the commit before that one. The commit stands right after it, keeps its own date, and the time to the
  next commit is counted from the later date.
- **Commits of one day stand in the order of their times.** One without a time stands after those of its day that the source
  has before it.
- **With `parallelCommits`** only commits of one date stand side by side.
- **A merged branch goes on to its merge**, so its lane shows how long it lived.
- **A graph in rows goes on with the time.** What a gap has at the end of a row counts for the start of the next one.

### The sankey's layout

`SankeyEnhancedLayoutStep` and `SankeyEnhancedRenderer` in `src/SplashTheMusical/Diagrams/Sankey` draw it, with the title and the
frame's words. No look turns it on yet, so every look draws mermaid.js's layout. The drawing is plain: each node has one colour,
and a flow has its source's.

- **Each node has room for its name and its value.** A source's name is at the left of its bar and a last node's at the right.
  Any other name stands over its bar, at the side where it covers the least of the flows. No name touches another one or a bar,
  but one may stand on a flow.
- **A name wraps and is never cut.** A word is broken only where it is wider than the widest distance of two columns, which is
  200. The value follows the last word, or stands under it. The names of the nodes from 12 percent of the largest value are bold.
- **A value has up to four digits that count**, and a comma before each three digits: 1,392, 204.5, 26.86 and 0.13. A whole
  number keeps all its digits. mermaid.js rounds to hundredths.
- **A node stands in the column after the last one that feeds it.** One that feeds none stands in the last column, and a source in
  the column before the first node it feeds.
- **A flow over several columns has a lane in each one between**, so it goes around the bars there and never behind them.
- **The order of a column is the one with the least crossing that `SankeyLanes` finds.** It sweeps over the columns from the order
  of the source and from the largest to the smallest. A crossing costs the width of the thinner flow, so wide flows cross
  least. Then the bars move, in that order, until the flows are as level as they can be. A tie keeps the order of the source.
- **All columns have one scale.** A bar is as high as the larger of its two sums, and 2 at least. A flow is 1 high at least.
- **The picture grows with its nodes.** Two flows take about 360 by 160. The columns stand 150 to 200 apart in a picture of up to
  1020 in width, and closer, down to 128, where they do not fit it. A sankey of more columns than that is wider. Every further
  node in a column adds to the height.
- **A cycle is refused**, with mermaid.js's message.

Of the `sankey` config the layout reads `showValues`, `prefix`, `suffix`, `nodeWidth`, `nodeColors` and `useMaxWidth`.
`nodeAlignment` counts when the source or the site sets it, and then the columns are d3-sankey's. A `width` or a `height` that is
set is the least size of the picture, without the words of the frame. `nodePadding` changes nothing, because the names need more
room, and `linkColor` and `labelStyle` change nothing yet.

A sankey with over 20,000 lanes, such as a chain of 300 nodes whose first one feeds every other, draws the flows past that
straight to their targets.

`SankeyPicture` in the tests reads the bars, the flows and the names from an SVG. `SankeyEnhancedTests` of the conformance project
draws the corpus in every look. It fails when a name or a bar is cut or touches another one, when a text has too little contrast,
when a flow goes behind a bar that it does not end at, when a bar is not as high as the larger of its two sums, and when a node, a
value or a flow of the source is missing. The unit tests do the same for random sankeys, and draw each one twice to hold that
the places are the same.

### The treemap's bars

`TreemapBarsLayoutStep` and `TreemapBarsRenderer` in `src/SplashTheMusical/Diagrams/Treemap` draw a treemap with
[`%% @view bars`](#treemap), with the title and the frame's words. `TreemapAnnotations` reads the comments. The sums and the order
are those of the treemap itself, so both pictures of a source agree.

- **The largest part comes first.** Each group has a bar for its sum, and the bars of what it holds stand under it, further
  in, the largest first again.
- **Every bar starts at one line and has one scale**, so the bars under a group add up to the group's own bar. A bar is 1.5 long
  at least, so a zero can be told from a missing value.
- **A group's bar is full and its name is bold.** A value's bar is pale with an outline.
- **At the end of a bar stand its value and its share of the whole.** The value has the source's `valueFormat`. Every share has
  one decimal, or none has when all of them are whole numbers. A share under 0.05% is "<0.1%". A treemap whose values are all
  zero has no shares.
- **The values of a group past the eighth join into one bar** when there are two of them or more. It is striped, stands last in
  its group and says how many it holds, as "4 more", with their sum and their share. A group never joins. The values outside every
  group join in the same way.
- **A treemap with an `animation` block joins no values**, because a step may name each of them.
- **The names stand in a column at the left**, which is up to 240 wide. A longer name wraps, and none is cut.
- **A `classDef` paints the bar** with its fill and its stroke. Its text colour is left out, because the texts stand beside the
  bar and not in it.

A treemap as bars plays every animation that the treemap plays, as
[animation.md](animation.md#treemaps-venn-diagrams-packets-and-sankeys) says. `TreemapAnimation` gives the places and the colours:

- **A tile is its bar with its texts**, and so is a section. They fade, move and are scaled together.
- **A mark rings the bar with its value and its share.** A badge and a count stand at the right of them.
- **A paint acts on the bar alone.**

Of the `treemap` config the layout reads `valueFormat`, `showValues` and `useMaxWidth`. Without `showValues` the bars keep their
shares. The sizes are the layout's own, so `nodeWidth`, `nodeHeight`, `padding`, `diagramPadding` and the sizes of the texts
change nothing.

`TreemapBarsPicture` in the tests reads the bars and the texts from an SVG. `TreemapBarsTests` of the conformance project draws
every treemap of the corpus as bars in every look. It fails when a text is cut, when one covers another text or a bar, when a
text has too little contrast, when a bar is missing, is out of order or is not at its value, and when the bars of a group do not
add up to its own. The unit tests do the same for random treemaps.

### The flowchart's matrix

`FlowchartMatrixLayoutStep` and `FlowchartMatrixRenderer` in `src/SplashTheMusical/Diagrams/Flowchart` draw a flowchart with
[`%% @view matrix`](#flowchart), with the title and the frame's words. `FlowchartAnnotations` reads the comments. The nodes and
the edges are those of `FlowchartData`, which the flowchart's own layouts draw, so both pictures of a source agree.

- **Each node is a row and a column**, in the same order. A filled cell is an edge from the node of the row to the node of the
  column. Several edges from one node to another are one cell.
- **The nodes that point at others come first.** `FlowchartMatrixOrder` gives the order, so every edge that is on no cycle
  lies above the diagonal. Where the edges leave a choice, the source's order stands.
- **An edge below the diagonal closes a cycle and stands out.** Its cell and the names of its two nodes have the tone `ask`, and
  the cell has a sign besides the colour. A node that points at itself has such a cell on the diagonal. In a cycle the order
  keeps the edges that point back few.
- **A subgraph is a band with its title**, and a subgraph in another stands further in. A band stays whole where the edges allow
  it. Where a whole band would put an edge that closes no cycle below the diagonal, the band is parted, and its title stands
  over each part.
- **A subgraph that an edge ends at has a row of its own**, in the place of its title. So has an empty one. A collapsed subgraph
  is one row.
- **Each row and each column ends in the number of its filled cells.** The largest number under the columns is bold, which is the
  node that most others use.
- **A label has a numbered mark in its cell** and its text below the picture, under the names of the two nodes. The labels and
  the notes of several edges between the same two nodes share a mark.
- **A note about a node or a subgraph has its number after the name** before the rows. The numbers run from the top row to the
  last.
- **An edge with no arrowhead is a hollow cell**, from the node that the source names first. An edge with two arrowheads fills
  both cells, so it is a cycle of two. An invisible edge is left out.
- **A legend explains the cells** that the picture has.
- **A name wraps**, and none is cut. The names over the columns run upward.

Shapes, the strokes of the edges, and the colours of `classDef`, `style` and `linkStyle` are left out. The sizes are the
layout's own, and of the `flowchart` config only `useMaxWidth` has an effect.

#### Its animation

A flowchart with an `animation` block keeps its steps when it is drawn as a matrix. `FlowchartMatrixAnimation` gives the
players what each element is here:

- **A node is its two names**, before its row and over its column, and its two counts fade with them. Every track plays on both
  names, such as the pulse of a `highlight`. The name over the column is a follower that `Mirrors` the other, `<node>~column`.
- **An edge is its cell**, and an edge with two arrowheads is both of its cells. A cell of several edges is drawn once for each,
  so it stays while one of them shows. A role, a `cut`, a `draw` and a highlight are drawn along the cell's outline.
- **A subgraph is its band**: the title's row, the outline of its own cells and the line beside the names. A `fill` track paints
  the title's row, and of a parted band the first one. No `scale` moves the band off its cells and over the texts beside it.
  The outline of the cells grows in width instead, so that is what a `highlight` shows. The band is the follower `<subgraph>~band`,
  and the outline that grows is `<subgraph>~outline`.
- **What runs along an edge becomes a highlight of the cell**, because a cell has no line. That is a travel's dot, a token, a
  `stream` and the dashes of `flow`. The outline is drawn around the cell, stays until the action ends, and takes the token's
  role. `AnimationMessages.Lower` does it for a layout that `DrawsLinksAsCells`. `stm animate --check` and the parser's
  diagnostics say so once, as an `OptionNotApplicable` warning. What `auto` picks gives no warning.
- **A mark rings both names**, and the one before the row has its glyph. The badge, the count, the replica tag and the meter stand
  on one line after the row's count, because other rows are close over and under it. `scale` shows the tag alone.
- **The number of a note shows with its part.** The one after a name fades with the node's counts, the one after a title with the
  band, and the one in a cell with the cell. The texts under the matrix stay.
- **mermaid.js's own `step` of an edge plays** as a highlight of its cell in its step, in both outputs. The dashes of `animate`
  have no step and stay still.

The look `mermaid` ignores `@view` and plays the animation on the flowchart. A source that picks it with `%% @look mermaid` gets no
warning about a matrix. When only a render's options pick it, the check does not know and warns.

`FlowchartMatrixPicture` in the tests reads the rows, the columns and the cells from an SVG. `FlowchartMatrixTests` of the
conformance project draws every flowchart of the corpus with up to 60 nodes as a matrix. It fails when a text is cut, when one
covers another text or a cell, when a text has too little contrast, when a row, a cell or a count is missing or wrong, and when
an edge that closes no cycle is below the diagonal. The unit tests do the same for random flowcharts.

## What was dropped, renamed and merged

The words of the first drafts, for a reader who meets one in an older note:

| Draft | Now | Why |
|---|---|---|
| `@card` | `@about`, and Mermaid's participant `type` | It held a technology and a kind. The kind is Mermaid's to say, and the rest is what the participant is |
| `@doc` | `@note` | A column's remark is a note about the statement under it |
| `@tag` | `@mark` | A figure names the same thing `mark` |
| `@waiting` | `@wait` | A figure's word is `wait`, and a sequence has waits too |
| `scope` in a figure | `subtitle` | One word for the sentence under the title |
| `sources` in a figure | `source` | One word for what the picture was made from |
| `left out` in a figure | `leftout` | One word in both |
| `legend` in a figure | None | A `role`, `kind` or `mark` line gives the words, so a second place would only repeat them |
| `kind job = purple` in a figure | `kind job = other` | A source names a tone and no colour |
| `@lane Where \| A \| B` | `@lane Where: A` above each task | A list by position is wrong after one task is added |

## Decisions

The owner's decisions are quoted with the date. The others are this document's or the plan's, and evidence can change
them.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | Where the details live | In comments: "not only through styles/colors but through extra layout of information/blocks etc that can live in the comments" | The owner's, Dec 31, 2026 |
| 2 | The default | The enhanced drawing, with a way back: "why don't we always do this as the default and people can opt back to mermaid?" | The owner's, Dec 31, 2026 |
| 3 | The boundary | A comment never adds a node, an edge or a bar | The plan's |
| 4 | The form | `%% @word value` on a line of its own above the statement | The plan's. mermaid.js strips such a line before it parses, and authors of diagrams in STM's corpus already write comments in this form |
| 5 | A problem in an annotation | A warning, never an error | The plan's |
| 6 | Several words on a line | A short value ends at the next ` @`, and a text takes the rest | This document's. A rule that ended a text at ` @` would cut a note that names a person |
| 7 | What Mermaid can say | It is written in Mermaid, and no word repeats it. `@title` is the exception | This document's |
| 8 | The words shared with a figure | One meaning and one drawing for each, in [one table](#the-words-shared-with-a-figure) | This document's |
| 9 | Colours | A closed set of tones that the looks draw | The plan's |
| 10 | Where a `@note` above a statement is taken | Only in a type whose parser reads annotations | The owner's, Dec 31, 2026, chosen on a card. The card's words were "Limit it: a statement's @note is for the types that read annotations" |
| 11 | The frame of a type without an enhanced layout | It stands around mermaid.js's own drawing, and `@title` takes the place of the type's title. A `@note` above a statement is [a numbered mark at its part](#the-marks-on-the-parts-of-a-picture) in a flowchart, a swimlane diagram, a class diagram, a state diagram and a requirement diagram, and comes to each other type with the step that reads it there | The plan's, which answers what was open question 2 |

## Open questions

1. **A comment for a person.** `%% @ada please check` gets a warning. Is that right, or should a word that is close to
   no known one stay silent?
2. **A phase and a block.** Is a phase that starts inside an `alt` ever what an author means?
3. **`@took` in a `par` block.** Is the longest branch the phase's time, or is no total better?
4. **An owner of several tasks.** Does a gantt chart need a view by owner, or is the name beside each task enough?
