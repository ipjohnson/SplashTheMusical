# Animated diagrams

A diagram can carry an animation in its front matter's `animation:` block. STM's SVG plays it with CSS, and a host
plays, pauses and steps it with a control bar. mermaid.js, GitHub and every other Mermaid renderer ignore the block and
draw the finished diagram, so an animated source stays a valid Mermaid source.

STM animates flowcharts, sequence diagrams, ZenUML diagrams, state diagrams, block, use case, agentflow, architecture
and C4 diagrams, and class, ER and requirement diagrams, whose relations a route names by their ends. It animates gantt
charts, timelines and user journeys too, whose tasks and periods are named by their text or their number, such as
`task:2`, and a gantt chart's `sweep` moves a playhead through its plan. A git graph's commits land in order. It moves a
kanban board's cards between columns, and opens a mindmap's or a tree view's branches. XY, pie, radar and quadrant charts
animate too, and an XY chart's `set` grows a bar to a new value. Treemaps, and Venn, packet and sankey diagrams name
their tiles, sets, fields and nodes by their text. Ishikawa and Cynefin diagrams, Wardley maps, swimlanes, railroad
diagrams and event modeling diagrams animate too. Each example below is the source shown above it, drawn in your
browser by the web viewer `<stm-diagram>`, with the control bar this site draws. Drag a drawing to pan it, pinch or
use ctrl and the wheel to zoom, and press 0 to fit it. Each diagram plays when it comes into view. After its last step it
holds the final state for a rest and plays again, without the leading steps that only reveal the diagram.

- **Pause** stops it where it is, and **Play** runs it on from there, or from the start at the final state.
- **Previous** and **Next** go to the end of the previous or the next step and pause there. The left and right arrow
  keys do the same while the bar has the focus.
- The caption names the step, the two ends of the edge or message it follows, and its label.
- When your system asks for reduced motion, nothing moves. Play and the step buttons jump from the end of one step to
  the end of the next, and the bar says "Reduced motion".
- A screen reader reads the diagram's `accDescr` and then each step's label in order. The travelling dots are hidden
  from it.
- An SVG printed without a player, such as one opened on its own, shows the diagram at the end of its last step.

The [design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/animation.md) holds every rule this page
gives in short.

## A preset

A preset is a whole story in one word, named by what the viewer learns, and each diagram type tells it with its own
actions. Three have steps. `walk` shows what happens, in order, one hop per step: a dot along each link in source
order with the link and the node it reaches appearing as it arrives, each message of a sequence or ZenUML diagram or relation of a C4 dynamic diagram drawn in turn, a run of each
transition of a state diagram, a gantt chart's sweep, each commit of a git graph landing, or each period of a timeline
or task of a journey arriving. `build` shows what the diagram is made of, revealing it in its natural order. `tour`
shows what each part is: each part in turn is lit while the rest of the diagram dims, and the last step ends with
the whole diagram undimmed. A part is the nodes of one position on a graph, a mindmap, a tree view or a sankey, one
message with its two participants on a sequence or ZenUML diagram, one column with its cards on a kanban board, one
entry of a chart, a treemap, a Venn diagram or a packet, and one task or period of a gantt chart, a timeline or a
journey. Two are standing effects without steps. `point` shows where to
look, ringing what the data picks on a journey, a kanban board, a mindmap, a tree view or a chart. `flow` shows which
way things move, marching dashes along every edge, or along a Wardley map's longest chain of links.

`auto` plays the one of these presets that fits the diagram's type, so anything it plays can also be asked for by
name. It walks a flowchart, block, use case, agentflow, architecture, C4 or swimlane diagram, a sequence, ZenUML or
state diagram, a gantt chart, a timeline and a git graph. It builds a class, ER or requirement diagram, a mindmap, a
tree view, and an Ishikawa, Cynefin, railroad or event modeling diagram. It points at the biggest entry of a pie, XY,
radar or quadrant chart, a treemap, a Venn diagram and a packet, at a kanban board's busiest column and at a journey's
lowest-scored task. It flows a sankey diagram's flows and a Wardley map's longest chain of links. `auto` never picks
`tour`, and when the preset it picks has nothing to play, such as `walk` on a flowchart without edges, it builds. The
[playground](/playground) has a row per preset with an example on each of several diagram types, and a row of `auto`.

`walk` answers "what happens, in order?". The Developer is on screen at the start, and each step runs a dot along the
next link the source declares, with the link and the node it reaches appearing as it arrives. Each step's caption is
its link's label. `reveal: false` keeps the whole diagram on screen while the dots run, and on a sequence diagram runs a
dot along each message in place of drawing it.

<<< @/public/animation/walk.mmd{yaml}

<AnimatedDiagram name="walk" />

`build` answers "what is it made of?". The diagram starts empty and assembles in waves from its roots. A preset takes
options as a map, such as the time of one step and how long the final state holds before the animation repeats.

<<< @/public/animation/build.mmd{yaml}

<AnimatedDiagram name="build" />

`tour` answers "what is each part?". Each wave of nodes is lit and raised in turn while the rest dims, and the caption
is the part's label.

<<< @/public/animation/tour.mmd{yaml}

<AnimatedDiagram name="tour" />

`point` answers "where should I look?". It has no steps. On a journey it rings the lowest-scored task as a failure,
and on a flowchart, which has no data to pick from, `only` names the target and `as` gives its role. What stands at a
journey's task, such as its quote, its people and the curve that comes to it, shows with the task.

<<< @/public/animation/point.mmd{yaml}

<AnimatedDiagram name="point" />

`flow` answers "which way does it move?". Dashes march along every link for the whole cycle, and `path` limits them
to one route.

<<< @/public/animation/flow.mmd{yaml}

<AnimatedDiagram name="flow" />

## Steps

A list of steps says what happens in which order, without times. The actions of one step run together. `show` fades
elements in, `hide` fades them out, `travel` runs a dot along an edge or a message, `highlight` raises an outline and
`flow` marches dashes. A step may take its own `duration` and a `label` for its caption. A step without a label takes
the label of its first element.

Edges need ids to be named in a step, which a flowchart gives them with `e1@-->`. A sequence diagram's messages are
`msg:1`, `msg:2` and so on, in source order.

<<< @/public/animation/flowchart-steps.mmd{yaml}

<AnimatedDiagram name="flowchart-steps" />

<<< @/public/animation/sequence-steps.mmd{yaml}

<AnimatedDiagram name="sequence-steps" />

## State

A step can also show how things stand. `mark` gives a node a role, `ok`, `fail`, `warn` or `info`, with a ring and a
check, a cross, an exclamation mark or an i, and gives an edge or a message the role's colour. `badge` pins a short text
above a node, `count` rolls a number under it to a new value, and `fill` fills or drains a meter of slots under it,
whose last quarter warns. Each stays until a `clear` or the next action of its kind. The roles' colours come from the
theme and the look.

<<< @/public/animation/flowchart-states.mmd{yaml}

<AnimatedDiagram name="flowchart-states" />

## Failure and recovery

A step can tell what goes wrong and how the system copes. `hang` shows a node waiting, with the wait counting up, and
`fail` marks it with a cross and its reason, or `timeout` after a `hang`, and cuts the links into it. `cut` breaks a
link and `restore` brings it back. `cascade` fails the first node of a route, then runs the failure along each link to
the next node. `retry` sends numbered attempts along a route, each lost but the last with `succeeds: true`, the wait
doubling with `backoff: true`. `scale` stacks a node's replicas behind it with a ×n tag, and folds them back with 1.
`ghost` fades a planned or missing node or link with a dashed outline until `ghost: { Cache: clear }`. `recover` clears
a node's mark and badge and undoes what its `hang`, `fail` and the cascades that reached it did, so recovering every
node of a failure brings back the diagram as it was before.

<<< @/public/animation/flowchart-failure.mmd{yaml}

<AnimatedDiagram name="flowchart-failure" />

## Attention

A step can point the viewer at what matters. Each of these holds until the step ends:

- `focus` dims everything but its elements, the edges between them and the ends of the edges it names. With
  `close: true` the view also moves in on them. `focus: all` lifts a focus.
- `callout` puts a short text clear of the diagram, with a leader line to a node, an edge or a message. It takes the
  side its leader reaches without crossing a node, wraps a long text, and stacks clear of the step's other callouts.
- `group` draws a labelled outline around nodes the diagram does not group.
- `because` draws a curved line from one node to another that no edge joins, with its reason beside the bend.

`callout`, `group` and `because` take `as` with a role for their colours, as `badge` does.

<<< @/public/animation/flowchart-attention.mmd{yaml}

<AnimatedDiagram name="flowchart-attention" />

## Messages

A `travel` written as a map says more about its message. `token` runs a pill with a text in place of the dot, a name
under the block's `tokens` or the text itself, and `becomes` changes it halfway. `from` and `to` with a list fan the
message out, together or, with `each: true`, one after another. `ends: lost` drops it halfway and `ends: stall` stops
it short. `speed: slow` or `fast` changes its pace. `ping` sends a request and its reply back, `stream` runs a
continuous flow for the step or, with `always: true`, for the whole animation, and `draw` and `erase` draw a link from
its source, its arrowhead landing on arrival, and take it away.

<<< @/public/animation/flowchart-messages.mmd{yaml}

<AnimatedDiagram name="flowchart-messages" />

## Sequence diagrams

A step of a sequence or ZenUML diagram can group its messages. `play` draws a range such as `msg:1..msg:3` one message
after another, each from its sender to its receiver, and `note` brackets a span of messages beside the diagram with what
it costs or means. `mark`, `callout` and `travel` take a message as `msg:3`, as `Browser -> API` or as
`Browser -> API |GET /orders|`. A sequence diagram's notes are targets too, as `note:1` or by their text, and so are its
activations, as `activation:1`. What [a comment adds to a message](./looks#the-default-and-mermaid-js-s-drawing), such as
its time, shows with the message.

```yaml
animation:
  steps:
    - label: The first request misses the cache
      play: msg:1..msg:3
      mark: { "msg:3": warn }
    - label: The database answers, and the cache keeps a copy
      play: msg:4..msg:7
      note: { span: msg:4..msg:5, text: 38 ms, as: warn }
```

## Endings

One diagram often tells several stories: the request that succeeds and the one that times out. The steps under
`steps:` are the beginning every story shares, and each item of `endings:` names its outcome, takes an optional role
with `as`, and holds the steps after the shared ones. Each ending is a whole animation of its own. A count or a meter
goes on from where the shared steps left it.

<<< @/public/animation/flowchart-endings.mmd{yaml}

<AnimatedDiagram name="flowchart-endings" />

The SVG plays the first ending. `AnimationOptions.Ending`, or `stm render --ending "API 1 times out"`, plays another.
The `metadata` element lists every ending with its role and the time its own steps begin, so a host can offer the
choice, and a screen reader hears the ending's name before its steps.

## State machines

A state diagram runs as a machine. `run` follows a route of transitions: a ring marks the current state, and each
transition's event travels its edge. `try` shows a refused transition: its event stops short with the reason, or, when
the machine has no such transition, the reason runs from state to state, and the ring stays where it was. `[*]` is the
start or end state, and YAML needs a route that starts with it in quotes. A `run` through a transition the diagram
does not have is a problem that names the transitions the state has.

<<< @/public/animation/state-run.mmd{yaml}

<AnimatedDiagram name="state-run" />

## Other graphs

Block, use case and agentflow diagrams animate as a flowchart does, with the same actions and presets. Their links have
no ids, so a route names a link by its ends, such as `Release brief -> Drafting Agent`, and `|text|` picks one by its
label. A composite block, a system boundary and a flow are groups, which `build` reveals with their first member. A use
case diagram's `include` and `extend` relationships are named `|include|` and `|extend|`.

<<< @/public/animation/agentflow-steps.mmd{yaml}

<AnimatedDiagram name="agentflow-steps" />

## Plans and timelines

A gantt chart plays along its dates. `sweep` moves a playhead to a date, to a task's end or to `end`, and each task
grows behind it from its start. Its name, its comments' texts and the line from the task it waits for show as the
playhead reaches it. `animation: auto` sweeps the whole plan.
A timeline's periods arrive along its axis with their events, and a journey's `auto` rings its lowest-scored task as a
failure. A task, a period or a section is named by its text or its number, such as `task:2`, and `note` brackets a
span of them.

<<< @/public/animation/gantt-sweep.mmd{yaml}

<AnimatedDiagram name="gantt-sweep" />

## Boards and trees

A kanban board tells how work moves. `move: { cards: [Fix login], to: Review }` slides the cards to the bottom of
another column, the cards below close up, each column's count changes, and a column grows to hold its cards. A card or
a column is named by its id or its label. `animation: auto` points at the busiest column.

<<< @/public/animation/kanban-move.mmd{yaml}

<AnimatedDiagram name="kanban-move" />

A mindmap or a tree view opens branch by branch. `expand` grows a node's subtree out of it, a level at a time, and the
subtree is hidden until then. A `focus` on a node keeps its subtree lit, `animation: point` rings the root, and `animation: auto` builds the tree
level by level. A
tree view's node is named by its path, such as `src/lib`, or its name.

<<< @/public/animation/mindmap-expand.mmd{yaml}

<AnimatedDiagram name="mindmap-expand" />

## Charts

A treemap's tiles and sections, a Venn diagram's sets and overlaps and a packet's fields are named by their text, or by
their number where a text repeats, such as `tile:2` or `field:3`. A Venn overlap is also named by its sets, such as
`Desirable&Feasible`, and a `focus` on it lights its region. A sankey diagram's flows are named by their ends, and
`trace: Gas -> Industry` lights every flow on a way between two nodes and dims the rest. `animation: point` and
`highlights: [biggest]` ring the biggest tile, field or set, or light the biggest flow, and `[lowest]` the smallest.
`animation: auto` points on a treemap, a Venn diagram and a packet, and flows every flow of a sankey diagram.

<<< @/public/animation/sankey-trace.mmd{yaml}

<AnimatedDiagram name="sankey-trace" />

## Ishikawa, Cynefin, Wardley and swimlane diagrams

An Ishikawa diagram builds its effect and then each cause with the causes below it. A cause is named by its text, or by
its path such as `Equipment/Lens` when two causes share a text, and `expand` grows a cause's causes out of it.

<<< @/public/animation/ishikawa-expand.mmd{yaml}

<AnimatedDiagram name="ishikawa-expand" />

A Wardley map flows along its longest chain of links. A component is named by its name, a link by its ends, such as
`Kettle -> Power`, and a component's `evolve` arrow as `evolve:Kettle`, which a `travel` runs along.

<<< @/public/animation/wardley-steps.mmd{yaml}

<AnimatedDiagram name="wardley-steps" />

A Cynefin diagram's domains are there from the start, named `complex` or `Complex`. Its items arrive domain by domain
and then its transitions, each named by its ends, such as `complex -> complicated`. A swimlane animates as a flowchart
does, and each lane is a group named by its title.

## Railroad and event modeling diagrams

A railroad diagram builds rule by rule. A rule is named by its name, and a box by its text, or as `number/digit` when
two boxes share a text. `expand` grows a rule's boxes out of it.

<<< @/public/animation/railroad-expand.mmd{yaml}

<AnimatedDiagram name="railroad-expand" />

An event modeling diagram builds its frames from the left, each with the relations into it. A frame is named by its
name in quotes, such as `"01"`, or by its entity, such as `AddItem`. A lane is a group named by its label, and a
relation by its ends, such as `01 -> 02`.

<<< @/public/animation/eventmodeling-steps.mmd{yaml}

<AnimatedDiagram name="eventmodeling-steps" />

## Architecture and C4 diagrams

An architecture or C4 diagram animates as a flowchart does. Name a service, a junction, a group, a C4 element or a
boundary by its id or alias, or by its title or label. `A -> B` names the edge or relation between two of them,
whichever sides an architecture edge leaves and enters, and `|text|` its title or label. A C4 dynamic diagram numbers
its relations, so `play: 1..3` draws the first three in one step and `3` names the third. Quote a number that is a key,
as in `mark: { "2": warn }`.

```yaml
animation:
  steps:
    - label: The controller checks the user
      play: 1..2
      mark: { "2": warn }
    - play: 3
      callout: { at: "3", text: one row }
```

## Git graphs

A git graph's commits land one after another, each after the arrows into it have drawn. Name a commit by its `id:` or
its `msg:`, or as `commit:3`, the third to land, and a range such as `api..fix` or `commit:2..commit:4`. `play` lands
the commits it names, and `note` brackets a span of them below a graph that runs left to right, or right of a vertical
one. A branch is named by its name, and an arrow by its ends, such as `api -> release`. What stands at a commit, such as its
date, its tag and its note, comes with the commit, and a branch's sentence comes with its name.

```yaml
animation:
  steps:
    - label: The API lands on main
      play: commit:1..commit:2
    - label: The feature takes two days
      play: ui..fix
      note: { span: ui..fix, text: 2 days }
    - play: release
```

## Charts

A chart's entries are named by their label or their number: an XY chart's bars by category or `bar:4`, counted through
its bar plots, and its line plots by title or `line:1`, a pie's slices by label or `slice:2`, a radar's curves by name,
label or `curve:1`, and a quadrant chart's points by text or `point:3`. `highlights: [biggest]` and `[lowest]` let the
data pick, and `animation: auto` rings the biggest bar, the widest curve or the point nearest the top right, and pulls
the biggest slice out without a ring. Every animation on a pie moves its slice: `build` slides each slice in, `tour`,
`highlight`, `mark`, `hang` and `fail` pull it out with no ring, and the slice's legend entry fades and moves with it. `build` grows an XY chart's
bars from their baseline, and `set` grows or shrinks one to a value, which shows beside it. What a comment such as
`%% @callout` adds to a value shows and fades with that value.

```yaml
animation:
  steps:
    - label: The plan for Q3
      focus: Q3
    - label: Q3 came in at 45
      set: { bar: Q3, value: 45 }
      mark: { Q3: fail }
```

## A flowchart as a matrix

A flowchart whose source asks for [a matrix](/guide/looks) with `%% @view matrix` plays the same block. A node's action plays on
the names of its row and its column, and an edge's on its cell. A cell has no line for a dot to run along, so a `travel`, a
`stream` and a `flow` highlight the cell, and `stm animate --check` says so. Write `highlight` for an edge here. A badge,
a count and a meter stand after the row.

<<< @/public/animation/matrix.mmd{yaml}

<AnimatedDiagram name="matrix" />

## A title and notes around it

`%% @title`, `%% @subtitle`, `%% @note` and `%% @source` above the keyword stand around a diagram that plays, as they do
around [a still one](/guide/looks#a-title-notes-and-a-source-on-any-type). The steps play inside them: a close focus moves
in on the picture alone, and the title stays where it is.

<<< @/public/animation/class-framed.mmd{yaml}

<AnimatedDiagram name="class-framed" />

## Tracks and marks

Tracks give exact control. Each names a target, one property and its keyframes or span. A time is in seconds or
milliseconds, or refers to another track's `begin` or `end`, such as `ask.end + 0.2s`. A travel draws its `dot`, its
`highlight` or both. Marks end the steps a viewer steps through, and `from` and `to` name the ends the caption shows.

<<< @/public/animation/flowchart-tracks.mmd{yaml}

<AnimatedDiagram name="flowchart-tracks" />

<<< @/public/animation/sequence-tracks.mmd{yaml}

<AnimatedDiagram name="sequence-tracks" />

## Checking a block

A mistake in the block does not stop the diagram from drawing. STM drops the part it is in and reports a problem with
its code, its place in the front matter and a suggestion:

```console
$ stm animate --check diagram.mmd
diagram.mmd:12:15: error STM-A005: the travel draws nothing: write dot: true, highlight: true or both
```

`stm animate --expand` prints the source with its preset, steps or highlights replaced by the tracks and marks they become, so an
author can start with one word and edit the result. `stm animate --resolve` prints the steps and the tracks with
absolute times as JSON. The [playground](/playground) draws an animated source with its control bar too, and its
"Animated request flow" example is the steps example above.

The `SplashTheMusical` package carries an agent skill, `skills/splashthemusical-animate/SKILL.md`, which tells an agent
how to write an `animation:` block: which action tells which story, how to name targets without ids, the YAML traps,
and how to check the block.

## For hosts

### Rendering

`RenderSvg` writes the animation into the default output, the stylesheet output, with no option set:

::: code-group

```csharp [C#]
var mermaid = new Mermaid(new MermaidOptions
{
	Animation = new AnimationOptions { OnProblem = AnimationProblemMode.Refuse },
});
string svg = mermaid.RenderSvg(source, new RenderOptions { SvgId = "login-flow" });
```

```ts [TypeScript]
import { AnimationOptions, AnimationProblemMode, MermaidOptions, RenderOptions, createMermaid, renderSvg } from 'splash-the-musical';

const options = new MermaidOptions();
options.animation = new AnimationOptions();
options.animation.onProblem = AnimationProblemMode.Refuse;
const mermaid = createMermaid({ options });
const once = new RenderOptions();
once.svgId = 'login-flow';
const svg = renderSvg(source, once, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(
    options: MermaidOptions()..animation = (AnimationOptions()..onProblem = AnimationProblemMode.Refuse),
  );
  final svg = renderSvg(source, options: RenderOptions()..svgId = 'login-flow', mermaid: mermaid);
  print(svg);
}
```

:::

`AnimationOptions.Enabled = false` draws the final state with no animation. By default the animation plays on load,
so a page without a controller still moves through the cycle once, and a controller loops it. `Autoplay = false`
starts it paused at the final state. A block loops unless it says `loop: false`: after the last step the final state
stays for `hold`, and the loop plays again from the end of the intro, the leading steps that only `show` and have no
label. `intro: 0s` repeats every step. `OnProblem = Refuse` throws a `MermaidParseException` on an error in
the block, where the default draws what is valid and adds each problem to `RenderOptions.Diagnostics`.

The `@keyframes` rules are named after the SVG's id, as `<svg id>-stm-anim-<k>`. Give each SVG on one page an id of its
own, or put each in a shadow root, as this site does.

### A player without CSS

The [attribute output](/guide/attribute-output), for viewers without CSS such as flutter_svg, draws the final state. A
player without CSS gets the animation from `Render`, which takes every diagram, and whose result says whether it
animates:

::: code-group

```csharp [C#]
var options = new RenderOptions { Output = SvgOutput.Attributes };
RenderedSvg rendered = Mermaid.Default.Render(source, options);

if (!rendered.IsAnimated)
{
	Draw(rendered.Svg); // What RenderSvg writes, and all a still diagram allocates.
	return;
}

AnimatedSvg animated = rendered.Animation;
string background = animated.Base; // The untouched elements the still draws first.
foreach (AnimatedLayer layer in animated.Layers)
{
	Draw(layer.Svg); // The rest of the still in its order, drawn over the base. layer.Id names its element.
}

string manifest = animated.Manifest; // The steps, their labels and the tracks.
string bundle = animated.WriteBundle(); // The manifest with every SVG's text inlined, as one JSON document.
string still = animated.FrameAtStep(2); // The still at the end of the third step.
string frame = animated.FrameAt(TimeSpan.FromSeconds(1.5));

// The host's own drawing, such as flutter_svg's SvgPicture.string.
static void Draw(string svg)
{
}
```

```ts [TypeScript]
import { RenderOptions, SvgOutput, animationFrameAt, render } from 'splash-the-musical';

const options = new RenderOptions();
options.output = SvgOutput.attributes;
const rendered = render(source, options);

if (!rendered.isAnimated) {
	draw(rendered.svg); // What renderSvg writes, and all a still diagram allocates.
} else {
	const animated = rendered.animation!;
	draw(animated.base_); // The untouched elements the still draws first.
	for (const layer of animated.layers) {
		draw(layer.svg); // The rest of the still in its order, drawn over the base. layer.id names its element.
	}

	const manifest = animated.manifest; // The steps, their labels and the tracks.
	const bundle = animated.writeBundle(); // The manifest with every SVG's text inlined, as one JSON document.
	const still = animated.frameAtStep(2); // The still at the end of the third step.
	const frame = animationFrameAt(animated, 1.5); // The still 1.5 seconds into the cycle.
}

// The host's own drawing, such as an img element's src or a canvas.
function draw(svg: string): void {}
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final rendered = render(source, options: RenderOptions()..output = SvgOutput.attributes);

  if (!rendered.isAnimated) {
    draw(rendered.svg); // What renderSvg writes, and all a still diagram allocates.
    return;
  }

  final animated = rendered.animation!;
  draw(animated.base_); // The untouched elements the still draws first.
  for (final layer in animated.layers) {
    draw(layer.svg); // The rest of the still in its order, drawn over the base. layer.id names its element.
  }

  print(animated.manifest); // The steps, their labels and the tracks.
  print(animated.writeBundle()); // The manifest with every SVG's text inlined, as one JSON document.
  draw(animated.frameAtStep(2)); // The still at the end of the third step.
  draw(animationFrameAt(animated, 1.5)); // The still 1.5 seconds into the cycle.
}

// The host's own drawing, such as flutter_svg's SvgPicture.string.
void draw(String svg) {}
```

:::

TypeScript and Dart name the base `base_`. Their functions `animationFrameAt` and `animationStateAt` give `FrameAt` and
`StateAt` of a time in seconds.

`rendered.Svg` is the SVG of the output the options name, the string `RenderSvg` gives. In the stylesheet output it
plays the animation with CSS in a browser. The base, the layers and the manifest are always in the attribute output
without `CompactOutput`. When the options name that output and the animation has no state or message actions, one
render gives the SVG and the layers. Otherwise the layers take a second render.

The manifest follows
[manifest.schema.json](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/animation/manifest.schema.json),
and the [design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/animation.md#the-attribute-output-and-the-flutter-player)
says how a player reads it. Each layer is a run of one animated element's elements, with the element's id, or a run of
untouched elements, with the id `static:<n>`. An element whose elements are apart in the still, such as a flowchart
edge's line and label, has a layer per run, and a player applies the id's tracks to each. The base and the layers
stacked in order are the still attribute output, so a host without a player draws them as they are.

`FrameAt` and `FrameAtStep` give the still a player should draw at a time or a step, for a host's tests or for a
series of stills. `stm render --animated diagram.mmd -o folder` writes `base.svg`, the layers and `manifest.json`, and
`stm render --bundle diagram.mmd` writes the bundle, as [the `stm` command](/guide/cli) says.

### Playing it in a browser

The SVG carries its steps in a `metadata` element with the class `stm-animation`, a child of the root `svg`, whose
text is JSON that
[`metadata.schema.json`](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/animation/metadata.schema.json)
describes:

```json
{"version":1,"duration":6,"autoplay":true,"loop":true,"hold":0.8,"intro":0.8,
 "steps":[{"begin":0,"end":0.8,"label":"Browser","from":null,"to":null},
          {"begin":0.8,"end":1.6,"label":"The browser posts the login form","from":"Client","to":"API"}, ...],
 "names":{"Client":"Browser","API":"API gateway", ...}}
```

A host drives each animation of `svg.getAnimations({ subtree: true })` whose `animationName` starts with
`<svg id>-stm-anim-`. Each is one cycle long, and the frame at time `t` of the cycle is
`currentTime = t * 1000 + effect.getTiming().delay`. Without `Autoplay`, and with reduced motion, the delay is minus
the cycle's length, so the `currentTime` of 0 the browser starts with is the final state. To play from time `t`, call
`play()` first and then set `currentTime`, because `play()` moves a `currentTime` before 0 to 0. When `autoplay` is
true the host plays from 0 as it shows the diagram, and when `loop` is true it waits `hold` at the end and plays again
from `intro`, because CSS alone plays the cycle once.

This site's control bar uses
[`controller.js`](https://github.com/ipjohnson/SplashTheMusical/blob/main/site/.vitepress/theme/animation/controller.js),
a module with no dependencies and JSDoc types, which a host can copy into a viewer of its own:

```js
import { AnimationController } from './controller.js'

// null when the SVG has no animation metadata, so the host shows no controls.
const controller = AnimationController.attach(host.querySelector('svg'))
controller.addEventListener('change', ({ detail }) => {
	caption.textContent = detail.caption // "Step 2 of 7: Browser → API gateway · The browser posts the login form"
	playButton.textContent = detail.playing ? 'Pause' : 'Play'
	previousButton.ariaDisabled = String(!detail.canGoPrevious)
	nextButton.ariaDisabled = String(!detail.canGoNext)
})
playButton.onclick = () => controller.toggle()
previousButton.onclick = () => controller.previousStep()
nextButton.onclick = () => controller.nextStep()
```

| Member | What it does |
|---|---|
| `AnimationController.attach(svg, options?)` | A controller that plays from the start when the metadata's `autoplay` or `options.autoplay` says so, and is otherwise paused at the final state, or `null` for an SVG without metadata |
| `play()`, `pause()`, `toggle()` | Play from the start or from where Pause left the cycle, and stop where it is |
| `seek(seconds)` | The frame at a time of the cycle, paused |
| `nextStep()`, `previousStep()`, `goToStep(index)` | The end of a step, paused. The first two return `false` at the ends |
| `state` | `step`, `stepCount`, `playing`, `reducedMotion`, `canGoPrevious`, `canGoNext` and `caption` |
| `subscribe(listener)` | Calls the listener with each new `state`, as React's `useSyncExternalStore` asks, and returns the function that stops it |
| `stepchange`, `playstatechange`, `change` | Events whose `detail` is the new `state` |
| `setReducedMotion(value)`, `destroy()` | Override the `prefers-reduced-motion` media query, and let go of the SVG |

A looping diagram waits `hold` at its end and plays again from `intro`. With reduced motion, the controller never
plays the CSS animations: Play shows the end of each step in turn and holds it for the step's duration, and a loop
starts again at the first step after the intro.

### Contract

[docs/animation.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/animation.md#contract) lists the
schemas and the fixtures a viewer is built against: the front matter's `animation:` value, the metadata above and the
manifest the Flutter player will read.
