---
name: splashthemusical-figure
description: Pick the right picture to explain something, and write it as a SplashTheMusical figure when it is a life cycle, a pipeline or a procedure with one usual way and other things that happen off it, a list of questions whose answers lead to outcomes, a comparison of processes stage by stage, or things that sit inside two others at once. Use it when the user asks for a diagram or a picture that explains how something works, before you choose between a figure and a Mermaid type such as a gantt chart, a sequence, state or ER diagram or a flowchart, and when `stm figure --check` reports a problem.
---

# Writing a figure

A `figure` is a diagram type of SplashTheMusical (STM). It explains how something works, in one of six arrangements: a
path straight through with what happens off it at the sides, questions in order with the outcomes that their answers
lead to, tracks that stand beside each other on shared stages, lanes on one clock, a map of a system's parts in their
groups, or blocks inside blocks, from two sides. Each has sentences in its blocks, a legend and notes.
The source says what things mean and holds no colour, size, position or route.

## When to write one, and when a Mermaid type

Pick before you write. Find the question your reader asks:

| The reader asks | Subjects | Write |
|---|---|---|
| Who sends what to whom, in which order, how long did it take, and where did it fail? | One login. One request that is sent again after a timeout | `sequenceDiagram` |
| Which case leads where? | What a shop does with a declined payment, by the bank's reason | `figure` |
| Which states does one thing pass through, what is the usual way, and what happens off it? | The life of a payment, an order or a pull request. A nightly job. A procedure with its exceptions | `figure` |
| Which states and transitions exist, with no usual way to point out? | A door lock. A parser's states | `stateDiagram-v2` |
| What does a database hold, and how do its tables relate? | The tables of a shop | `erDiagram` |
| When is each task done, by whom, and how late is it? | A project plan. A release | `gantt` |
| How do things that share a clock hold each other up? | Drinks that wait for a barista. Jobs that wait for a machine | `figure` |
| How do several processes differ, stage by stage? | Three ways a parcel is delivered | `figure` |
| Which parts does a system have, and which way does one request take through them? | A web shop with its queue and its database | `flowchart` |
| What sits inside what, when one thing is inside two? | A parcel in an order and on a shelf | `figure` |
| What sits inside what, in one tree? | A folder. A topic with its parts | `treeView-beta` or `mindmap` |
| What depends on what, with no usual way to point out? | The packages of a repository | `flowchart`. With too many edges to follow, `flowchart` with `%% @view matrix` |
| How did a number change, and what caused it? | The response time of a year | `xychart-beta` |
| How is a whole shared out? | What fills a disk | `treemap-beta` with `%% @view bars` to compare sizes, or `pie` |
| How did a person feel at each step, and what would help? | A first week with a product | `journey` |
| What was each branch for, and which commits matter? | A release with a hotfix | `gitGraph` |

**When the row says a Mermaid type, write that type in a `mermaid` fence and stop reading here.** A plan with dates is a
`gantt`, however much there is to explain about it. What the plan's tasks are and who does them are text in the chart.

Three pairs are easy to mix up:

- **A figure or a state diagram.** A figure goes from a start to an end. A thing that only goes round between its states
  and never ends, such as a lock, a door or a switch, is a `stateDiagram-v2`, even when one of its states is the usual
  one.
- **A figure or a sequence.** One run with its messages and times is a `sequenceDiagram`. Every state that a request
  can be in is a figure.
- **A figure or a flowchart.** Questions whose answers each lead to an outcome are a figure with `questions:`. A tree, where
  an answer leads to another question and not to the next one, is a `flowchart`. So are the parts of a system with the way
  of a request, until STM draws the lines of a [map](#a-systems-parts): a path of steps is not a map of parts.

## How to write one

1. **Read the subject first**: the code, the document or what the user said. A figure holds more than a graph, and what
   it holds comes from there.
2. **Pick the arrangement.** One usual way is a `path:`. Cases that lead to different outcomes are `questions:` with
   `outcomes:`. [Processes side by side](#processes-side-by-side),
   [things that share a clock](#things-that-share-a-clock), [a system's parts](#a-systems-parts) and
   [one thing inside two](#one-thing-inside-two) have sections of their own. A figure has one arrangement.
3. **Write down what a reader would ask**, and answer each in the place that fits:

   | The reader asks | Where the answer goes |
   |---|---|
   | What is this about, and what does it cover? | The title after `figure`, and `subtitle:` |
   | What is the usual way, from the start to the end? | The blocks of `path:`, in order |
   | What happens in this state? | The sentence of its block |
   | What makes it go on? | The hop between two blocks, `> the card is accepted` |
   | Where does a rule decide, and what if the answer is no? | A point on the hop, `> asked > (card check)`, and an edge that leaves it, `fail (card check) -> refused: expired` |
   | What comes back to the path? | `left:` |
   | What goes wrong, or ends early? | `right:` |
   | What can happen at any time? | `any -> cancelled: the guest cancels` |
   | Who has to act, and where does something work on its own? | A `role`, which gives its blocks a tone |
   | What is true of several blocks, whatever their role is? | A `mark` |
   | What does each size, price or sort of it have? | `table:`, a row for each fact. The first row may name the columns, as `Size: **Small** \| **Large**` |
   | Why is it so? Why 15 minutes? | `notes:`, or a `note:` under the block |
   | What led up to it? | `row:` |
   | Which case is this, and in which order is it asked? | The questions of `questions:`, with their answers |
   | Where does this case lead? | The outcome after the answer's arrow, `The card has expired -> another card` |
   | What happens there, and until when? | The sentence of the outcome, and rows with the same headings under each |
   | What was it in a real case? | `trace`, with the words of the answer that decided |
   | What did you leave out? | `leftout:` |
   | Where can I read more? | `source:`, when there is a file, a page or a person to go to |

4. **Print the language with `stm figure --reference`** and keep to it. It is one page, with every line and a worked
   example.
5. **Write the path alone first**, with its sentences and hops. Then add what happens off it, and then the notes. For
   questions, write the outcomes first, and then the questions in the order they are asked.
6. **Check it until nothing is printed**, as [Check it](#check-it) says.
7. **Read it once against the subject.** Every fact is there, and no line says more than the subject does. The check
   cannot see a wrong sentence.

**When there is a flowchart already** and the subject has one usual way, start from it. `stm figure --from-flowchart flow.mmd`
prints a figure with the flowchart's longest chain as its path. On stderr it says what it did not keep and which blocks
have no sentence. Write those sentences, give each mark its words, and check that the path is the usual way.

Put the figure in a `figure` fence, or in a `mermaid` fence where the host draws STM's types there. The first line
inside the fence is `figure` and the title.

## Processes side by side

When the reader asks how several processes differ, the figure has `stages:` and a `track` for each process, and no
`path:`. A reader goes along a row to see which processes have a stage and which pass it by.

| The reader asks | Where the answer goes |
|---|---|
| Which stages are there, in which order? | A line for each under `stages:`. Stages of one phase stand under its name |
| What is this process? | The sentence of its `track` |
| Does this process have the stage? | A line with the stage's name under the track, or no line. Do not write "none" or "skipped" |
| What does this process call it, or do there? | `tested as tried by a few`, and the sentence after the colon |
| Where does it go back to, and how often? | An edge under the track, `fail tested -> built: a test fails, 3 times at most` |
| Where does something wait beside the stage, or end there? | `beside tested as waiting for a tester [wait]: No one is free.` |
| How do they compare in time, cost or risk? | `table:`, with a cell for each track in the order of the tracks |

```figure
figure Two ways to change a recipe
subtitle: A bakery with one test oven.

role baker = active: a baker works
role guest = ask: guests decide

stages:
  Try
    written down
    baked once: One loaf in the test oven
    tasted
  Sell
    on the shelf

track A new bread: Nobody has eaten it yet.
  written down [baker]
  baked once [baker]: It takes a morning.
  beside baked once as waiting for the oven [wait]: Another loaf is in it.
  tasted [guest]: Ten guests say what they think.
  on the shelf [end]
  fail tasted -> written down: fewer than 7 like it
track A small change: The same bread with less salt.
  written down [baker]
  on the shelf as on the shelf for a week [guest]: Guests who notice tell the staff.

table:
  It takes: 2 weeks | 1 day
  It can go wrong: in the test oven | in front of guests
```

Two to six tracks fit. With more, leave out the ones that differ least, and name them in `leftout:`.

## Things that share a clock

When the reader asks how things on one clock hold each other up, the figure has `time` and a `lane` for each place,
and no `path:`. **STM draws the lanes, their spans and their moments. It checks `strip`, `panels:`, `count` and
`callout` and does not draw them yet**, and it refuses to draw a figure that has one. Leave them out where the picture
is needed now.

| The reader asks | Where the answer goes |
|---|---|
| From when to when, and how fine? | `time 08:00 .. 10:20, tick 20 min`. More than one day has dates, `2027-03-03 08:00`. A length has numbers, `time 0 .. 30 min` |
| What took time here, and whose time was it? | A span under its `lane`, `Ada [wait] 08:02 .. 08:10: text` |
| What came straight after it? | A span with no start, `Ada [making] .. 08:13` |
| How many run here at once? | A row for each place, with its spans under it, and a `count` of the lane with `full at:` |
| What did this start or stop over there? | A moment, `at 08:10 -> The bar: a place is free`, with a kind before it, as `fail at 08:10 -> The bar` |
| How was the whole time shared out? | `strip`, one row to scale over the lanes |
| What happened in the two minutes that matter? | `panels:`, each with its own ticks, and a `break:` line that says what is not drawn |
| Why does this moment matter? | `callout 08:03 in The bar: One order too many: Both places are taken.` |

```figure
figure Why the second load of bread is late
subtitle: A bakery with one oven, on a morning with a power cut.

role baking = active: bread is in the oven
role dark = fail: there is no power

time 04:00 .. 09:00, tick 1 h

strip The second load: From the dough to the shelf
  waits for the oven [wait] 04:40 .. 06:10: 90 min, 40 of them for the power
  bakes [baking] .. 06:55: 45 min

panels:
  04:00 .. 07:00, tick 15 min
  break: 1 h 30 min, when the shop sells and nothing is baked
  08:30 .. 09:00, tick 15 min

lane The table: Dough that is ready
  second load [wait] 04:40 .. 06:10
  third load [wait] 05:30 .. 06:55
lane The oven: One load at a time
  first load [baking] 04:10 .. 05:00
  no power [dark] .. 05:40
  first load [baking] .. 06:10: Baked again, and sold as crumbs.
  second load [baking] .. 06:55
  rolls [baking] 08:35 ..
  at 06:10 -> The table: the oven is free
lane The street
  power cut [dark] 05:00 .. 05:40
  fail at 05:00 -> The oven: the power is gone

callout no power in The oven: The one cause: Each later load is late by the same 70 minutes.
```

The times are checked: a span that ends before it starts, lies outside `time` or runs into the next one of its row is an
error that gives both times. A name that ends in a number stands in quotes when it has no role, `"Job 7" 08:02 .. 08:10`.

## A system's parts

A figure with a `map:` shows which parts a system has, in the groups they belong to, and has no `path:`. **STM draws the
groups and the parts, writes the steps of each route under them by number, and does not draw the lines of the steps
yet.** The check and the render say so with `NotBuilt`, which stays. So write a map when the reader asks what is where
and what happens, and a `flowchart` when they have to see the way of a request between the parts.

| The reader asks | Where the answer goes |
|---|---|
| Who owns what, or what runs where? | A group: a line under `map:` with its parts on lines with more indent. A group may stand in a group |
| What does this part do? | The sentence of the part |
| Is it a place where things are kept? | `[store]` after its name, or `[folder]` for files. Neither needs a line of its own |
| Which way does a request take? | A `route` with a line for each step, `Web page -> Order desk: The page sends the basket.` |
| What else is true of a part or a group? | Rows under its name in `blocks:`, as `Holds: 40 keys`. Under `map:` a line under a part is a part inside it |
| Which two groups belong together? | `The hall below The visitor: 1,800 seats.`, when one should stand under the other. Most maps need none |

```figure
figure Where a parcel is handed in and kept
subtitle: A village shop that takes parcels for a carrier.

role staff = active: someone works here

map:
  The sender: At home.
    Web form: Takes the address and prints a label.
  The shop: Open until eight in the evening.
    Counter [staff]: Weighs the parcel and scans its label.
    Back room: Keeps the parcels dry until the van comes.
      note: There is room for about 60.
  The carrier: Another company.
    Tracking list [store]: Every scan of every parcel, for a year.
    Van [staff]: Comes once a day, at six.

route A parcel: From the form to the van
  Web form -> Counter: The sender brings the parcel with its label.
  Counter -> Tracking list: The scan is saved.
  Counter -> Back room: The parcel waits for the van.
  Back room -> Van: The driver takes all of them.

blocks:
  The shop:
    Takes: parcels up to 20 kg
  Tracking list:
    Read by: the sender, with the number on the label
```

**The routes place the groups**, so a map needs one: each group stands one column to the right of the group that a step
first comes to it from. The parts of a group stand in the order of their lines. Write them in the order in which the
route reaches them.

**STM numbers the steps** through all the routes, and writes each under the map in the column of its route. A step that
two routes share, with the same parts in the same order, has one number. Give it a sentence in the second route only
when something else happens there. Without one it has the sentence of the first.

## One thing inside two

When one thing sits in two others that have nothing to do with each other, such as whose it is and where it stands, the
figure has two `nest` lines and no `path:`. The first chain closes in from the left and the second from the right. What
both of them name stands in the middle.

| The reader asks | Where the answer goes |
|---|---|
| What holds what? | A line under a line, with two more spaces. A chain may have any depth |
| What is this chain about? | The heading after `nest` |
| What is in both? | The same name in each chain |
| What is it, and what is true of it? | Its line under `blocks:`, with the sentence after its colon and rows under it |
| What may this thing do with each block, and where are the exceptions? | A role for each: what may be read, what may be changed, and the exceptions, each inside the block it is an exception to |
| What stays when the block around it is gone? | `outlives` in its brackets, `Report [write, outlives]: Kept for a year.` Its outline is dashed, and the legend says so |
| What does a block do with one that it does not sit in? | An edge under either `nest`, with the indent of its outermost blocks: `Bow -> Instrument room: is kept there`. It has one arrow and may have a kind |
| What else is there, to compare with? | One or two more blocks in a holder. Name the rest in `leftout:` |

```figure
figure Whose cello it is, and where it is tonight
subtitle: An orchestra on tour, with one truck.

role owner = ask: whose it is
role place = active: where it is tonight

nest Whose is it?
  Foundation [owner]: Lends 12 instruments.
    First cellist [owner]: Has it for five years.
      Bow: The cellist's own.
      Cello
nest Where is it tonight?
  Concert hall [place]: Locked from midnight.
    Instrument room [place]: 20 degrees, day and night.
      Harp: Too big for a case.
      Cello

blocks:
  Cello: Built in 1740.
    Insured: by the foundation
    Travels: on a seat of its own
```

A line under a block is a block inside it and not a row. So rows and notes stand under `blocks:`. With one chain there is
a tree, and a Mermaid type draws it. With three, write two figures.

## An example of a path

```figure
figure Life of a table reservation
subtitle: One restaurant, from the request to the paid bill.

role guest = ask: waits on the guest
role lost = muted: ended without a meal
mark table: Keeps a table free
point: a rule decides

path: The usual evening
  requested: The guest gives a date, a time and the number of people.
  > the book is read > (free table)
  held [guest, table]: The guest has 15 minutes to leave a card number.
  > the card is accepted
  confirmed [table]: The guest has a message with the time.
  > the guest arrives
  seated [table]: The guest eats and asks for the bill.
  > the bill is paid
  closed [end]: The table is free again.

left: Comes back
  waiting list [wait]: It waits for another reservation to be cancelled.
  (free table) -> waiting list: none is free
  waiting list -> held: a table comes free

right: Ends early
  expired [end, lost]: The table goes to the next guest.
  no-show [lost]: The guest is 20 minutes late and pays the fee.
  cancelled [end, lost]: Free of charge until 24 hours ahead.
  fail held -> expired: no card in 15 minutes
  fail confirmed -> no-show: 20 minutes late
  no-show -> seated: comes late, and a table is free
  requested, waiting list, held, confirmed -> cancelled: the guest cancels

notes:
  Why 15 minutes: Most guests who leave a card do so within 5.
  The fee: 10 euros a person, for a no-show and for a cancellation less than 24 hours ahead.
leftout: Groups of more than 8, which the restaurant takes by phone
```

## An example of questions

```figure
figure A guest asks for another table. Where do they sit?
subtitle: The host asks from the top, and the first answer that fits decides.

role moves = active: the guest sits somewhere else
role asks = ask: a person decides
mark drink: The guest gets a drink while they wait

outcomes: What happens then
  window table [moves]: The host leads the guest there at once.
    How long: no wait
  bar [moves, drink]: The guest waits at the bar for the next free table.
    How long: 20 minutes at most
  manager [asks]: The manager comes to the table.
    How long: 5 minutes
  same table: The host says why, and brings the menu.
    How long: no wait

questions:
  Why does the guest ask?
    Someone at the next table is loud -> manager
    There is a draught, or the sun is in their eyes -> window table: when one is free
  Is another table free?
    Yes, and nobody has booked it -> window table
    Yes, but it is booked within the hour -> same table
    No, but one pays now -> bar
    No -> same table

trace No, but one pays now: Two guests by the kitchen door on a full Saturday. They had a table 15 minutes later.
```

An answer leads to one outcome, and the questions are asked in order. So leave out an answer that only goes on to the
next question.

## Check it

```sh
stm figure --check life.figure
stm figure --check life.figure --json
```

The command prints each problem with its line, its column and what to write, and nothing when there is none. It exits
with 1 on an error. Fix the warnings too. Each one is something a reader misses:

- `NoSentence` asks for the sentence that says what happens in a block.
- `Unreached` names a side block that no edge reaches, a point that no edge leaves, an outcome that no answer leads to,
  or a stage that no track has.
- `OneTrack` says that there is nothing to compare. One process is a `path:`.
- `OneChain` says that the figure is a tree, and `NoSharedBlock` that two chains have nothing in common. Look for the
  name that belongs in both, or write the type the message names.
- `UnusedWords` names a line of the legend that the figure does not use, or an `outlives` on a block that no other one
  holds. Leave it out. Do not add a block or a point to use it.
- `NotShown` names a span, a moment or a callout that lies in no panel. Write a panel that shows it, or leave it out.
- `NotBuilt` names what STM reads and does not draw yet. Leave out the part of lanes that it names. At a `route` it says
  that the lines of a map's steps are not drawn. It is the one that stays when the map is what you want.

`stm render life.figure -o life.svg` draws the figure. `NoRoomForText` is a warning of the drawing: the text of an edge
found no place and is left out. Make the text shorter, or take out an edge that says what another one says.
`NoRoomForEdge` is one for an edge of a `nest` whose line has no way around the other blocks. Take out an edge at the
block that has the most. `TooWide` is one too: a figure of questions is wider than a screen. Shorten the words it names,
or join outcomes that a reader need not tell apart.

## Mistakes to avoid

- **A point with one answer.** A point is a rule that can say no, and an edge leaves it for that answer. A step that
  checks something and always goes on is a block or the event of a hop.
- **A `source:` that names nothing to go to**, such as "The description of the job". Leave the line out.
- **A role from an example.** `end` and `wait` are the roles that STM knows. Define every other with a `role` line.
- **Two roles on a block.** Keep the one that says what sort of block it is, and make the other a `mark`. Only `end` or
  `wait` stands beside a role.
- **A block named after a kind**, such as `pay machine` beside `kind pay`. Name it `machine`.
- **A hop after the last block.** A hop stands between two blocks. Write when it ends in the last block's sentence.
- **An edge for a hop.** The path joins its own blocks.
- **An answer that leads to a question.** It names an outcome. What no answer of a question fits goes on to the next one.
- **Two questions with the answer `Yes`, and a `trace` of it.** Give the answer that decided words of its own, such as
  `Yes, and nobody has booked it`.
- **Two arrangements in one figure**, such as `path:` and `stages:`. Write two figures. A `table:` is not one: it stands
  under a `path:` or under tracks. The table of questions is the rows of their outcomes.
- **A row of a table with fewer cells than the others.** Write `none` where nothing holds.
- **A stage that only says a process does not have it.** Leave the line out of the track, and its line passes the stage
  thin.
- **A step to a group**, such as `Web page -> The shop`. It goes to the part that the step reaches.
- **A part of a map with rows.** An indented line under it is a part in it. Write what else it needs as a `note:`.
- **An edge to a track's next stage.** The track joins its own stages.
- **A lane for each thing that waits.** A lane is a place, such as the line or the oven, and a span in it says who is
  there.
- **A row of a block under its line in a `nest` or a `map:`.** It would be a block inside it. Write it under `blocks:`.
- **An edge from a block to one that holds it**, such as `Cello -> Concert hall`. The frame says it. An edge goes to a
  block outside, and one that says "is in" is a line under its holder.
- **The same sentence in both chains.** Write it once, under `blocks:`.
- **A subject with no usual way, bent into a path.** Go back to the table, and write the Mermaid type.
