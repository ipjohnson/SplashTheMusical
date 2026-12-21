---
name: splashthemusical-animate
description: Animate a Mermaid flowchart, sequence, ZenUML, state, block, use case, agentflow, class, ER, requirement, architecture or C4 diagram, git graph, gantt chart, timeline, user journey, kanban board, mindmap, tree view, XY chart, pie, radar or quadrant chart, treemap, Venn, packet or sankey diagram, Ishikawa or Cynefin diagram, Wardley map, swimlane, railroad or event modeling diagram with SplashTheMusical's animation block in its front matter. Use it when a diagram should show a request travelling, a failure, a recovery or where to look, step by step, and when `stm animate --check` reports a problem.
---

# Animating a Mermaid diagram

SplashTheMusical (STM) reads an `animation:` key in a diagram's front matter and plays it as steps a viewer can pause
and step through. mermaid.js, GitHub and other renderers ignore the key and draw the still diagram, so the source stays
valid Mermaid. Flowcharts, sequence, ZenUML, state, class, ER and requirement diagrams, git graphs, gantt charts,
timelines, user journeys, kanban boards, mindmaps, tree views, XY charts, pie charts, radar charts, quadrant charts,
treemaps, and Venn, packet and sankey diagrams animate, and so do block, use case, agentflow, architecture and C4
diagrams, which take a flowchart's actions. Ishikawa and Cynefin diagrams, Wardley maps, swimlanes, railroad diagrams
and event modeling diagrams animate too. Another type reports
`the <type> diagram has no animation targets yet`.

## How to write one

1. Write the diagram first, and make it parse without the animation.
2. Add `animation:` to its front matter, between the `---` lines.
3. Write the story as `steps:`, one step per thing the viewer should see, with a `label` that says it in words.
4. Check it with `stm animate --check`, and fix every problem it prints.

Never write CSS, and never write times. Steps give the order, and each step lasts `stepDuration`, `1s` by default.
Write `tracks:`, `at:` and `begin:` only when the user asks for exact timing.

## Pick the action by what the diagram should say

One word animates a whole diagram. `animation: auto` plays the one preset that fits the type, so anything `auto`
plays can also be asked for by name:

- `walk` on a flowchart, block, use case, agentflow, architecture, C4 or swimlane diagram, a sequence or ZenUML
  diagram, a state diagram, a gantt chart, a timeline and a git graph: each link in source order, captioned by its
  label, each message or numbered relation drawn in turn, a run of each transition, a sweep through the plan, each
  period arriving, or each commit landing.
- `build` on a class, ER or requirement diagram, a mindmap, a tree view, an Ishikawa, Cynefin, railroad or event
  modeling diagram: the diagram piece by piece.
- `point` on a pie, XY, radar or quadrant chart, a treemap, a Venn diagram, a packet, a kanban board and a journey:
  the biggest entry, the busiest column or the lowest-scored task ringed.
- `flow` on a sankey diagram, along every flow, and on a Wardley map, along its longest chain of links.

`auto` never picks `tour`. When the preset it picks has nothing to play, such as `walk` on a flowchart without edges,
`auto` plays `build`.

A preset is a whole story, named by what the viewer learns. Each type tells it with its own actions.

| Preset | What it does |
|---|---|
| `auto` | The preset of the type, as above. Use it when the user asks for animation and nothing more. |
| `walk` | What happens, in order: one hop per step. On a type with links the diagram appears as the request reaches it: a dot along each link in source order, with the link and the node it reaches appearing as it arrives, each message or C4 dynamic relation drawn in turn, a run of each state transition, a gantt chart's sweep, each commit of a git graph landing, or each period of a timeline or task of a journey arriving. |
| `build` | What it is made of: starts empty and shows the diagram piece by piece. It tells no story, so prefer steps. |
| `tour` | What each part is: each part in turn is lit and raised while the rest dims, captioned with its label, and the last step ends with the whole diagram undimmed. A part is the nodes of one position on a graph type, a mindmap, a tree view or a sankey, one message with its two participants on a sequence or ZenUML diagram, one column with its cards on a kanban board, one entry of a chart, treemap, Venn diagram or packet, one task or period of a gantt chart, timeline or journey, and else one position of the natural order. |
| `point` | Where to look: no steps, and a standing highlight on what the data picks on a journey, kanban board, mindmap or tree view root, chart, treemap, Venn diagram, packet or sankey diagram. On a flowchart, a sequence diagram and the other types without data, name the target: `only: [Orders DB]` rings nodes and lights links, `path: A -> B -> C` lights a route with a sheen, and `as: fail` gives the colour. Without a target there it animates nothing and reports a problem. |
| `flow` | Which way it moves: dashes marching along every edge, or along a Wardley map's longest chain of links. |

A preset takes `path: A -> B -> C` to run only along that route, and `stepDuration`, `loop: false` and `hold`. `walk` takes
`reveal: false` to keep the whole diagram on screen and only run a dot along each link or message. Only
`point` takes `as`, and `point` takes no `from`.

On a `mockup`, STM's own screen type, `walk` plays the screen filled in by a person: each field with a `value` typed a
character at a time, each checked toggle and each select with a value pressed, in the order of the Tab key, and last
the first `.primary` button pressed, or else the last button, so a form presses Save and not Cancel. The pointer moves
to each control and every part takes the time a person takes, so never shorten it with `stepDuration`, which a walk
does not read. `auto` walks a screen with a value to type, and tours any other. `walk` takes:

- `then: Saved`, a state of `states` that a step after the press crossfades to.
- `pointer: false`, which moves the focus with the Tab key and draws no pointer.
- `pace: 2`, a factor on every time, for a slower walk, or `pace: 0.5` for a quicker one.
- `path`, `only` and `from`, which name the controls by id or label. `reveal` does not apply.

In steps, `type: { at: Display name, text: Alex Morgan }` types in a field or a textarea, `type: Display name` types its
`value`, and `press: Save changes` presses a button, a link, a checkbox, a radio or a select. Nothing runs, so follow a
press with a step that has `state: Saved` to show what it leads to. A step's caption defaults to "Type Alex Morgan in
Display name" or "Press Save changes".

A step names one or more actions, which run together. Pick each by what it should say:

| Action | Says | Form |
|---|---|---|
| `travel` | A request or message goes along a route. | A route, such as `Client -> API -> DB "GET /orders"` |
| `ping` | A request goes and its reply comes back. | `{ route, request, reply }` |
| `stream` | Traffic keeps flowing. | `{ route, rate: trickle, steady or busy, always }` |
| `flow` | Something flows along a link from now on. | Links |
| `show` | An element appears. | Targets |
| `hide` | An element goes away. | Targets |
| `draw` | A new link is made. | Links |
| `erase` | A link is taken away. | Links |
| `run` | A state machine takes these transitions in turn. | A route of states, such as `"[*] -> Idle -> Loading"` |
| `try` | A state machine refuses a transition it does not have. | A route of two states, or `{ route, reason }` |
| `play` | Messages happen one after another in this step, or commits land. | Links, such as `msg:1..msg:3`, `1..3` on a C4 dynamic diagram, or commits, such as `commit:2..commit:4` |
| `note` | A span of messages, tasks, periods or commits costs or means something. | `{ span: msg:4..msg:5, text: 38 ms, as }` |
| `sweep` | A gantt chart's plan gets this far: each task grows as the playhead passes it. | A date such as `2024-01-16`, a task, or `end` |
| `move` | Work moves on a kanban board: the cards slide to the bottom of another column. | `{ cards: [Fix login], to: Review }`, by id or label |
| `expand` | A mindmap's or a tree view's node opens: its subtree grows out of it, level by level. | Nodes, such as `Research` or `src/lib` |
| `set` | An XY chart's bar changes: it grows or shrinks from its baseline to the value, which shows beside it. | `{ bar: Q3, value: 75 }`, or a list of them |
| `trace` | Everything that flows from one node to another. Every link on a way between them lights and the rest dims. | A route of two nodes, such as `Gas -> Industry` |
| `highlight` | Look at this for one step. | Targets |
| `focus` | Look only at these. Everything else dims. | Targets, `{ at, close: true }` to zoom, or `all` to end it |
| `callout` | A note on an element. | `{ at, text, as }` |
| `group` | These belong together. | `{ nodes, label, as }` |
| `because` | One thing causes another that no link joins. | `{ route: Cause -> Effect, text }` |
| `mark` | This is ok, failed, a warning or information. | `{ API: fail, Client -> API: ok }` |
| `badge` | A short status above a node. | `{ at, text, as }` |
| `count` | A number changes, such as a latency. | `{ at, from, to, unit, as }` |
| `fill` | A queue or pool fills or drains. | `{ at, value: 6/8 }` |
| `clear` | Take the mark, badge, count and meter away. | Targets |
| `type` | On a mockup, a person types in a field, a character at a time, with the pointer, the focus ring and a caret. | A field, or `{ at, text }` |
| `press` | On a mockup, a person presses a button, a link, a checkbox, a radio or a select. | Targets |
| `hang` | A node stops answering. | Nodes |
| `fail` | A node fails. | Nodes, or `{ API: timeout }` with the reason |
| `cut` | A link breaks. | Links |
| `restore` | A broken link comes back. | Links |
| `cascade` | A failure spreads along a route. | `{ route, reason }` |
| `retry` | A caller tries again. | `{ route, times, backoff, succeeds }` |
| `scale` | A node scales out. | `{ API: 3 }` |
| `recover` | A node comes back from `hang`, `fail` or `cascade`. | Nodes |
| `ghost` | An element is planned or missing. | Targets, or `{ Cache: clear }` to end it |

`as` takes a role: `ok`, `fail`, `warn` or `info`. A step also takes `label`, its caption, and `duration`.

Three more keys of the block tell other stories:

- `highlights:` holds `node`, `path` and `flow` entries that hold for the whole animation, for a diagram that makes one
  point without a story.
- `endings:` holds the outcomes after the shared `steps:`, each with a `name`, an `as` and `steps`, so a viewer picks
  the happy path or the failure.
- `tokens:` names the texts a `travel` carries, such as `order: "order #42"`, for `travel: { route, token: order }`.

## Name targets as the diagram reads

Do not add ids for the animation. Name what the diagram shows:

| Target | Names |
|---|---|
| `API` or `Orders DB` | The node, subgraph or participant with that id, else the one whose label it is |
| `Client -> API` | The edges or messages from Client to API |
| `Client -> API -> DB` | The links of each hop, in order |
| `API -> Client` where only `Client -> API` exists | The same link, run backwards as a reply |
| `API -> Cache \|miss\|` | The links from API to Cache whose label is `miss` |
| `Client -> API "GET /orders"` | The route, with the text the step takes as its label and its token |
| `msg:3` | The third message of a sequence diagram |
| `msg:1..msg:3` | The first three messages, in order |
| `note:1`, `activation:1` | A sequence diagram's first note, or the first activation it draws |
| `"3"`, `1..3` | A C4 dynamic diagram's third relation, or its first three in order. Quote a number used as a key |
| `commit:3`, `api..fix` | A git graph's third commit, or the commits from one to another in the order they land, each end an id, a message or `commit:<n>` |
| `class:hot`, `nodes`, `edges` | Every element of a class, every node, every edge |

When two nodes share a label, name one by its id. A flowchart edge has an id only when the source gives one, as in
`A e1@--> B`, and a route names it as well. Block, use case and agentflow links are named by a route too. A use case
diagram's `include` and `extend` relationships have the text `include` or `extend`, and a composite block, a system
boundary or an agentflow flow is a group, named by its id or title. An architecture edge and a C4 relation have no id,
so name them by a route, such as `server -> db`, whichever sides the architecture edge leaves and enters.

On the other graph types, a node is a class, an entity, a requirement or an element by its name, and a link is named
by its ends in the direction the source writes it:

| Type | `A -> B` names | `\|text\|` matches |
|---|---|---|
| Class | The relation `A <\|-- B`, `A --> B` or any other written from A | The relation's label |
| ER | The relationship `A \|\|--o{ B : places` | Its role, `places` |
| Requirement | The relationship `A - satisfies -> B` | Its type, `satisfies` |

A class's members, an entity's attributes, a requirement's fields and a class diagram's notes are no target.

On a git graph, a commit is named by its `id:` or its `msg:`, a branch by its name, and an arrow by its ends, such as
`api -> release`, from the parent to the child.

Gantt charts, timelines and journeys have no links. Name a task, a period or a section by its text, a gantt task by its
id too, or by number: `task:2`, `period:3`, `section:1`, and a range such as `task:1..task:3` for a `note`. A
timeline's period comes with its events. A journey's `mark` rings the task's face, and `highlights: [lowest]` rings
its lowest-scored task. A period that is a year names it bare or quoted, `show: "2020"`.

Charts have no links either. Name a pie's slice by its label or `slice:2`, a quadrant chart's point by its text or
`point:3`, a radar's curve by its name, its label or `curve:1`, and an XY chart's bar by its category or `bar:4`,
counted through the bar plots, and a line plot by its title or `line:1`. A category two bar plots share names two
bars, so name one by number. `highlights: [biggest]` and `[lowest]` let the data pick, and `build` grows an XY chart's
bars from their baseline. Every action on a pie moves its slice and draws no ring: `show` slides it in, and
`highlight`, `mark`, `hang` and `fail` pull it out for the step. Its legend entry follows it without being named.

Treemaps, Venn and packet diagrams have no links either. Name a treemap's tile or section by its name, or `tile:2`,
`section:1`; a Venn set by its id or label and an overlap by its label or its sets joined with `&`, such as
`Desirable&Feasible`; a packet's field by its label or `field:3`. A `focus` on a Venn overlap lights its region. A
sankey diagram's node is named by its text and a flow by its ends, `Coal -> Electricity`, with its value as its
`|text|`. `highlights: [biggest]` and `[lowest]` pick the largest and smallest tile, set, field or flow.

An Ishikawa diagram's effect and causes are named by their text, or a cause by its path when two share a text, such as
`Equipment/Lens`. `expand: Equipment` grows a cause's causes out of it. A Cynefin domain is named `complex` or
`Complex`, an item by its text, and a transition by its ends, such as `complex -> complicated`. A Wardley map's
component is named by its name, a link by its ends, such as `Kettle -> Power`, and a component's `evolve` arrow as
`evolve:Kettle`. A swimlane's lane is a group, named by its subgraph's id or title.

A railroad diagram's rule is named by its name, and a box by its text or as `<rule>/<text>`, such as `number/digit`,
when two boxes share a text. `expand: digit` grows a rule's boxes out of it. An event modeling diagram's frame is
named by its name in quotes, such as `"01"`, because a bare `01` is the number 1, or by its entity, such as
`AddItem`. A lane is a group named by its label, such as `"Stream: Cart"`, and a relation is named by its ends, such
as `01 -> 02`.

```mermaid
---
animation:
  steps:
    - travel: 01 -> 02 -> 03
      mark: { ItemAdded: ok }
    - focus: Events
---
eventmodeling

tf 01 ui CartUI
tf 02 cmd AddItem
tf 03 evt ItemAdded
```

```mermaid
---
animation:
  steps:
    - travel: Business -> Cup of Tea -> Kettle
      mark: { Kettle: warn }
    - label: The kettle becomes a commodity
      travel: evolve:Kettle
---
wardley-beta
anchor Business [0.95, 0.63]
component Cup of Tea [0.79, 0.61]
component Kettle [0.43, 0.35]
Business -> Cup of Tea
Cup of Tea -> Kettle
evolve Kettle 0.62
```

## YAML traps

The block is YAML, so a few values need quotes:

- Quote a value that starts with `[`, `{`, `*`, `#`, `&`, `!`, `|`, `>`, `%` or `@` and is not a list or a map, such as
  `"[beta] API"`. Without quotes YAML reads a list, a map, an alias, a comment or a block.
- Quote a value that holds `: `, such as `'Client -> API "POST: login"'`. Use single quotes around a value with double
  quotes in it.
- Quote a value that holds ` #`, such as `"order #42"`. YAML reads the rest of the line as a comment.
- Quote a name of digits that starts with `0`, such as an event modeling frame's `"01"`. YAML reads a bare `01` as
  the number 1.
- Write `msg:3`, not `#3`, for a message by number.
- Indent the step's actions under the `-` of the step, two spaces in from it.

## Check it

```sh
stm animate --check diagram.mmd
stm animate --check diagram.mmd --json
```

Each problem is printed as a compiler prints it, with its line and column in the front matter, and says what the
diagram has, such as `'Biling' names no node of the flowchart: write the id or the label of one of its nodes, Client,
API and DB (did you mean 'Billing'?)`. The command exits with 1 on an error. `--json` prints the problems as a JSON
array of `code`, `codeName`, `severity`, `message`, `line`, `column`, `length`, `path` and `suggestion`.

Without the `stm` command, parse the source with the package and read the same problems:

```csharp
var document = Mermaid.Default.Parse(source);
foreach (var problem in document.Animation?.Problems ?? [])
{
	Console.WriteLine($"{problem.Line}:{problem.Column}: {problem.CodeName}: {problem.Message}");
}
```

A problem drops only the part it is in, and the rest plays. Fix each one anyway, because the viewer misses what it
dropped. `stm animate --resolve` prints the steps with their labels, which shows the story the viewer gets.

## Mistakes to avoid

- A target that names nothing, or a hop with no link either way. Name the nodes the diagram has, and route along its
  edges.
- A label that two nodes share. Use the id.
- A step without a `label` when the default caption, such as "Step 3", says nothing.
- A preset with nothing to play, such as `flow` on a pie chart, which has no links. `stm animate --check` warns
  `flow has nothing to play on this pie chart, which has no links: write build, tour or point`, and the block animates
  nothing. Write one of the presets it names, or `auto`.
- Both `preset` and `steps` in one block. Pick one.
- Animating a type not listed here. Only flowcharts, sequence, ZenUML, state, block, use case, agentflow, class, ER,
  requirement, architecture and C4 diagrams, git graphs, gantt charts, timelines, user journeys, kanban boards,
  mindmaps, tree views, XY charts, pie charts, radar charts, quadrant charts, treemaps, and Venn, packet and sankey
  diagrams animate.
- Writing CSS, `<style>`, `<animate>` or times. STM writes those from the steps.

## Examples

A request through a flowchart, with a cache miss:

```mermaid
---
animation:
  steps:
    - label: The browser asks for its orders
      travel: Client -> Balancer -> API "GET /orders"
    - label: The cache misses
      travel: API -> Cache |miss|
    - label: The database answers
      travel: Orders DB -> API -> Balancer -> Client "200 OK"
---
flowchart LR
  Client --> Balancer
  Balancer --> API
  API -->|miss| Cache
  API --> DB[Orders DB]
```

A failure and the recovery:

```mermaid
---
animation:
  steps:
    - label: API 1 stops answering
      hang: API 1
    - label: The balancer gives up on it
      fail: { API 1: timeout }
    - label: The client retries
      retry: { route: Client -> Balancer, times: 3, backoff: true, succeeds: true }
    - label: Traffic moves to API 2
      travel: Balancer -> API 2
      scale: { API 2: 2 }
    - label: API 1 recovers
      recover: [API 1]
---
flowchart LR
  Client --> Balancer
  Balancer --> A1[API 1]
  Balancer --> A2[API 2]
```

Where to look, with a note and a cause:

```mermaid
---
animation:
  steps:
    - label: The pool runs out
      focus: [API, Orders DB]
      callout: { at: Orders DB, text: pool exhausted after 30 s, as: fail }
    - label: A nightly job holds the locks
      because: { route: Cron -> Orders DB, text: table locks }
    - focus: all
---
flowchart LR
  Client --> API
  API --> DB[Orders DB]
  Cron
```

A sequence diagram in one word:

```mermaid
---
animation: auto
---
sequenceDiagram
  Client->>API: POST /login
  API->>Auth: check password
  Auth-->>API: token
  API-->>Client: 200 OK
```

Messages with tokens, and values that need quotes:

```mermaid
---
animation:
  tokens:
    order: "order #42"
  steps:
    - label: Orders stream into the topic
      stream: { route: Shop -> Topic, rate: steady }
    - label: Billing charges the order
      travel: { route: Topic -> Billing, token: order, becomes: charged, as: ok }
    - travel: 'Billing -> Shop "receipt: paid"'
---
flowchart LR
  Shop --> Topic
  Topic --> Billing
  Billing --> Shop
```

Two outcomes of one request:

```mermaid
---
animation:
  steps:
    - label: A request reaches the API
      travel: Client -> API "GET /orders"
  endings:
    - name: Happy path
      as: ok
      steps:
        - travel: API -> DB -> API -> Client "200 OK"
    - name: The API times out
      as: fail
      steps:
        - label: The API hangs
          hang: API
        - label: The client gets no answer
          fail: { API: timeout }
---
sequenceDiagram
  Client->>API: GET /orders
  API->>DB: SELECT
  DB-->>API: rows
  API-->>Client: 200 OK
```

An order through an ER diagram, named by its relationships' roles:

```mermaid
---
animation:
  steps:
    - label: A customer places an order
      travel: CUSTOMER -> ORDER |places|
    - label: The order holds its line items
      travel: ORDER -> LINE-ITEM
      mark: { ORDER: ok }
---
erDiagram
  CUSTOMER ||--o{ ORDER : places
  ORDER ||--|{ LINE-ITEM : contains
```

A release told commit by commit:

```mermaid
---
animation:
  steps:
    - label: The API lands on main
      play: commit:1..commit:2
    - label: The feature takes two days
      play: ui..fix
      note: { span: ui..fix, text: 2 days }
    - label: The release merges it
      play: release
      badge: { at: release, text: v1.0, as: ok }
---
gitGraph
  commit id: "init"
  commit id: "api"
  branch feature
  commit id: "ui"
  commit id: "fix"
  checkout main
  merge feature id: "release"
```

A release plan, swept to the dates that matter:

```mermaid
---
animation:
  steps:
    - label: Design starts the release
      sweep: 2024-01-06
    - label: The UI is built early
      sweep: 2024-01-16
      badge: { at: Build UI, text: early, as: ok }
    - label: Launch
      sweep: end
---
gantt
  dateFormat YYYY-MM-DD
  section Design
  Design the API :des1, 2024-01-01, 7d
  Build UI :ui, after des1, 10d
  section Launch
  Ship :milestone, ship, after ui, 0d
```

A board where the work moves on:

```mermaid
---
animation:
  steps:
    - label: Review picks up the login fix
      move: { cards: [Fix login], to: Review }
    - label: The docs are done
      move: { cards: [Write docs], to: Done }
---
kanban
  todo[Todo]
    login[Fix login]
    docs[Write docs]
  review[Review]
  done[Done]
```

A mindmap that opens branch by branch. A `focus` on a tree's node keeps its subtree lit:

```mermaid
---
animation:
  steps:
    - expand: Origins
    - expand: Research
      focus: Research
---
mindmap
  root((Ideas))
    Origins
      History
    Research
      Effects
```

A quarter that falls short:

```mermaid
---
animation:
  steps:
    - label: The plan for Q3
      focus: Q3
    - label: Q3 came in at 45
      set: { bar: Q3, value: 45 }
      mark: { Q3: fail }
---
xychart
  x-axis [Q1, Q2, Q3, Q4]
  y-axis "Sales" 0 --> 100
  bar [40, 55, 75, 60]
```

Where the energy goes, on a sankey diagram:

```mermaid
---
animation:
  steps:
    - label: Coal reaches the homes
      travel: Coal -> Electricity -> Homes
    - label: Everything the gas feeds into industry
      trace: Gas -> Industry
---
sankey
Coal,Electricity,40
Gas,Electricity,30
Electricity,Homes,50
Electricity,Industry,20
Gas,Industry,10
```

Where to look on a flowchart, the database ringed in `fail`'s colour:

```mermaid
---
animation:
  preset: point
  only: [Orders DB]
  as: fail
---
flowchart LR
  Client --> API
  API --> DB[(Orders DB)]
```

One point without a story:

```mermaid
---
animation:
  highlights:
    - flow: Client -> API -> DB
    - node: Cache
      as: fail
---
flowchart LR
  Client --> API
  API --> DB
  API --> Cache
```
