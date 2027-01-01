# splash-the-musical-viewer

The custom element `<stm-diagram>`, which draws a Mermaid or mockup source in a web page with
[SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM). The reader pans, zooms and fits it. It plays
an `animation:` block, flips a mockup's states, draws the host's icons, opens and closes a flowchart's groups, and
drills through an OpenAPI spec drawn one level at a time. The
npm package `splash-the-musical` parses, lays out and renders the source in a `Worker`, so the page needs no .NET and no
server, and its main thread stays free while a large diagram renders. It is an alpha.

## Use

```ts
import 'splash-the-musical-viewer';
```

```html
<stm-diagram>
  flowchart LR
    A[Order placed] --> B{In stock?}
    B -->|yes| C[Ship]
</stm-diagram>
```

The element takes its source from its `source` property, else its `source` attribute, else its text content less the
indent its lines share. It draws the stylesheet output's SVG into its shadow root, and fits it on its first drawing and
on each resize until the reader moves the camera. It draws the diagram and nothing else: buttons, captions and tabs
are the host's, built on `element.controller` and the events.

| Attribute | Property | What it does |
|---|---|---|
| `source` | `source` | The source to draw |
| `autoplay` | `autoplay` | `false` or `off` starts an animated diagram paused at its final state. Without it the diagram plays when it first comes into view |
| `ending` | `ending` | The ending of an animation with endings to play, its first when left out |
| `look` | `look` | The look to draw in, by its name, such as `midnight`. `stm` is the default, and `mermaid` draws as mermaid.js does |
| `state` | `state` | The state of a mockup to draw, its first when left out |
| `all-states` | `allStates` | Draws every state of a mockup side by side |
| `icons` | | A URL of Iconify JSON icon sets, which the element fetches for the icons a diagram names |
| `collapsible` | `collapsible` | Lets the reader open and close a flowchart's groups |
| | `renderer` | The `StmRenderer` to draw with, `StmRenderer.default` when left out |

The package is ES modules with bare imports of `splash-the-musical`, for a bundler such as Vite, esbuild or webpack.
`StmRenderer.default` starts `new Worker(new URL('./worker.js', import.meta.url), { type: 'module' })`, which Vite and
webpack bundle as a worker. With esbuild, bundle `splash-the-musical-viewer/default-worker` as `worker.js` beside the
page's bundle, as `build.sh` does for the sample page.

## Animation

A diagram with an `animation:` block plays from its start when it first comes into view, and loops as its source says.
With `autoplay="false"` it starts paused at its final state. The controller drives it:

```ts
const diagram = document.querySelector('stm-diagram')!;
const { controller } = diagram;
playButton.onclick = () => controller.toggle();
nextButton.onclick = () => controller.nextStep();
diagram.addEventListener('stm-animationchange', () => {
  const state = controller.animation; // null for a diagram without an animation
  playButton.textContent = state?.playing ? 'Pause' : 'Play';
  caption.textContent = state?.caption ?? '';
});
```

Under the reader's reduced motion setting, Play jumps from step end to step end with no motion. The timing is the
viewer kernel's `PlayerTiming`, which the Flutter viewer shares.

## Mockups

A mockup with `states` draws its first state. Set `state` to draw another, and read `controller.states` for the tabs:

```ts
for (const name of diagram.controller.states) {
  tabs.append(tab(name, () => (diagram.state = name)));
}
```

A mockup with an animation, such as a walk, plays as any animation does.

## Icons

A diagram names an icon as `prefix:name`, such as `logos:aws-lambda`. Mermaid's architecture icons are built in. Every
other icon comes from the host, as Iconify JSON icon sets, in one of these ways:

```ts
import { stmIcons } from 'splash-the-musical-viewer';
import brand from './brand-icons.json';

// A set the page has, such as the icons.json of an @iconify-json package.
stmIcons.add(brand);

// A loader, asked once per prefix for the names a diagram lacks. The host writes the fetch.
stmIcons.use((prefix, names) => fetch(`/icons/${prefix}.json?icons=${names.join(',')}`).then((r) => r.json()));
```

```ts
// The packs of splash-the-musical-icons: Material Symbols, SVG Logos and Font Awesome, each loaded on first use.
import { bundledIcons } from 'splash-the-musical-icons/browser';

stmIcons.use(bundledIcons);
```

```html
<!-- With no script: the element fetches this URL for each prefix a diagram names. -->
<stm-diagram icons="/icons/{prefix}.json?icons={names}">...</stm-diagram>
```

- Sets given to `add` are looked up first, then the Worker's own icons, then what the loaders gave, each loader in the
  order of `use`.
- A loader answers a set, or null when it has none of the names. A URL without `{prefix}` is one set, fetched once.
- A first drawing waits 300 ms for its icons. After that it draws mermaid's unknown icon and draws again when they
  arrive. A name no loader has draws the unknown icon, and the `stm-render` event carries the warning.
- A set or a loader added later draws each diagram that lacked an icon again.
- `stmIcons` is the icons of `StmRenderer.default`. Each `StmRenderer` has its own as `renderer.icons`.
- The element makes no request unless the page sets `icons`. `add` and `use` make none.

A host that wants its own `IIconProvider`, layout engines or diagram types writes a worker module:

```ts
// my-worker.ts
import { Mockup } from 'splash-the-musical';
import { serveRenders } from 'splash-the-musical-viewer/worker';
import { myIconRegistry } from './my-icons.ts';

serveRenders({ icons: myIconRegistry, modules: [Mockup.module] });
```

```ts
import { StmRenderer } from 'splash-the-musical-viewer';

const renderer = new StmRenderer(new Worker(new URL('./my-worker.js', import.meta.url), { type: 'module' }));
document.querySelector('stm-diagram')!.renderer = renderer;
```

One renderer serves any number of elements.

### Avro schemas

The package's own worker does not draw an Avro schema, so that a page without one does not load the code. Add its module
in a worker module of the page:

```ts
// avro-worker.ts
import { avro } from 'splash-the-musical/schema-modules';
import { serveRenders } from 'splash-the-musical-viewer/worker';

serveRenders({ modules: [avro] });
```

`graphQL` of the same subpath draws a GraphQL schema, `protobuf` a `.proto` file, `xsd` an XML Schema, `wsdl` a WSDL, `sql` the tables of a SQL file, and `all`
holds every module that a page adds this way. Give the element a `StmRenderer` of the worker,
as above. A click on a row of a schema then opens its level. Without the module, `stm-render-error` carries an error that names the
module to add.

## Collapse and expand

```html
<stm-diagram collapsible>
  flowchart LR
    subgraph shop [Shop]
      orders --> db
    end
    gateway --> orders
    shop@{ view: collapsed }
</stm-diagram>
```

With `collapsible`, a click on a closed group or Enter on its title opens the group in place, and a click anywhere in
an open group's frame away from its nodes closes it. The title stays under the pointer, the motion lasts 300 ms, and the
camera moves only when the opened group does not fit. `view: collapsed` in the source starts a group closed, and the
config's `dread.collapse.depth` starts every group from a depth closed. The flowchart is drawn with the layout
`dread.levels` unless its source names one, which is wider than the default layout. Only a flowchart's subgraphs
collapse.

## Levels

An `openapi` spec is drawn one level at a time in a frame of fixed size, with breadcrumbs across the top:

```html
<stm-diagram>
  openapi: 3.1.0
  info: { title: Plans API, version: 1.0.0 }
  paths:
    /plans/{id}:
      get: { summary: Get a plan, responses: { '200': { description: The plan } } }
</stm-diagram>
```

A click or Enter on a row that opens a level drills into it. A click on a crumb goes up to its level, and Escape,
Backspace or the mouse's back button go up one. The pager's arrows, PageDown and PageUp turn the page, and a segment of
the switch shows its filter. Going back up shows the page and filter the level showed on the way down. The new level
slides in over 250 ms, or at once under reduced motion, and the frame and the camera do not move. Each move draws the
level again in the Worker with the options `focus`, `levelPage` and `levelFilter`, so `stm render --focus` with the
same trail draws the same level. The moves are the viewer kernel's `DrillState`, which the Flutter viewer shares.

```ts
backButton.onclick = () => diagram.controller.goUp();
diagram.addEventListener('stm-render', () => {
  backButton.disabled = !diagram.controller.canGoUp;
  trail.textContent = diagram.controller.level?.crumbs.map((c) => c.text).join(' › ') ?? '';
});
```

### Rows that open in place

A JSON, YAML or TOML document after its keyword line is drawn as an outline, in a frame as tall as its rows up to a limit:

```html
<stm-diagram>
  json
  { "name": "Harbour Books", "address": { "street": "12 Harbour Rd", "city": "Lund" }, "tags": ["books", "coffee"] }
</stm-diagram>
```

The mark of a row says what a click or Enter on it does. `+` opens the row in place, `–` closes it, and `›` makes its level
the one drawn, as does the `…` row of a list that is cut. Escape then goes back up to the outline with the same rows open.
The rows below move over 250 ms, or at once under reduced motion. The camera stays, so the text keeps its size: the first
fit is of the frame at its most height. Rows are named by their trails, with `>` between keys:

```ts
diagram.controller.openInPlace('address');
console.log(diagram.controller.openRows); // the rows open now, in the order they were opened
```

## Input

| Input | What it does |
|---|---|
| Drag | Pans |
| Pinch | Zooms about the point between the fingers |
| Ctrl or cmd and the wheel | Zooms about the pointer |
| Double-click | Zooms in about the pointer |
| A plain wheel | Scrolls the page until the reader clicks or focuses the diagram, and pans it after that |
| `+` and `-` | Zoom in and out about the middle, when the diagram is focused |
| `0` | Fits the diagram, when it is focused |
| The arrow keys | Pan, and pan further with shift, when the diagram is focused |
| Escape, Backspace and the mouse's back button | Go up a level, when the diagram is focused |
| PageDown and PageUp | Turn a level's page, when the diagram is focused |

## The controller

`element.controller` is an `StmDiagramController`:

| Member | What it does |
|---|---|
| `camera` | The `Camera` drawn now: the point `p` of the diagram's `viewBox` is at the pixel `scale · p + (offsetX, offsetY)` of the element's box |
| `diagramBounds` | The diagram's `viewBox` as a `ViewerRect`, or null before the first drawing |
| `fit()` | Fits the whole diagram, a data document's frame at its most height, and fits again on each resize until the camera moves |
| `actualSize()` | Sets the scale to 1 about the middle of the element |
| `zoomTo(id)` | Fits the element of the drawing with that SVG `id`, and answers false when there is none |
| `zoomBy(factor, point?)` | Multiplies the scale about a pixel of the element's box, its middle when no point is given |
| `panBy(dx, dy)` | Moves the drawing by a distance in pixels |
| `idAt(point)` | The id of the topmost element of the drawing under a pixel of the element's box, or null |
| `animation` | What a control bar shows: `step`, `stepCount`, `playing`, `reducedMotion`, `canGoPrevious`, `canGoNext`, `caption` and `ending`, or null without an animation |
| `steps`, `names`, `endings`, `duration`, `time` | The animation's steps, the labels of the ids they name, its endings, and the cycle's length and time in seconds |
| `play()`, `pause()`, `toggle()` | Play from the current time, or from the start at the end, and stop |
| `seek(time)`, `goToStep(index)` | Show the frame at a time, or at a step's end, paused |
| `nextStep()`, `previousStep()` | Seek to the next or the previous step's end, and answer false when there is none |
| `setReducedMotion(value)` | Step with or without motion, or follow the reader's setting with null |
| `states`, `state` | A mockup's states, and the one drawn |
| `groups`, `closedGroups` | A collapsible flowchart's subgraphs, and the ids of the closed ones |
| `toggleGroup(id)`, `openGroup(id)`, `closeGroup(id)` | Open or close a group. `openGroup` also opens the groups that hold it |
| `openAllGroups()`, `closeAllGroups()` | Open or close every group. After close all, each group opens to the groups inside it |
| `level`, `trail` | The level drawn of a diagram drawn one level at a time: its `svgId`, `focus`, `crumbs`, `rows`, `filters`, `filter`, `page`, `pages`, `rowsPerPage`, the frame's size and `outline`, a data document's rows with their marks and boxes, and its trail, empty at the top. Both are null for another diagram |
| `canGoUp`, `hasNextPage`, `hasPreviousPage` | Whether there is a level above, and a page after or before the one drawn |
| `openRow(index)`, `toCrumb(depth)`, `goUp()` | Drill into the level of a row of `level.rows`, or open it in place when its mark is `+`, go up to the level of a crumb, or go up one |
| `openRows` | The ordered list of a data document's rows open in place, by their trails, and empty for another diagram |
| `openInPlace(trail)`, `closeInPlace(trail)` | Open or close the row of a data document with that trail, and answer false when it is not shown or does not open or close |
| `nextPage()`, `previousPage()`, `showFilter(index)` | Turn the page, or show a filter of `level.filters` on its first page |
| `setTrail(trail)` | Draw the level a trail names: a crumb's goes up to it, and any other slides down to its first page |

`fit`, `actualSize` and `zoomTo` move over `CameraTransition.DefaultDuration`, or at once when the reader asks for
reduced motion, and their promises settle when the camera is there. The camera, its limits and the hit index are the
viewer kernel of `splash-the-musical/viewer`, which the Flutter viewer shares.

## Events

| Event | Detail |
|---|---|
| `stm-render` | `svg`, the SVG as the Worker wrote it, `diagnostics`, the warnings of the source, `animated`, `states`, a mockup's states, `state`, the one drawn, `groups`, and `level`, the controller's `level` |
| `stm-render-error` | `message` and `diagnostics`, the problems of a source that does not draw. The element keeps its last drawing and shows the message in its `error` part |
| `stm-stepchange`, `stm-playstatechange`, `stm-animationchange` | The controller's `animation`, when the step, the playing flag or any member of it changes |
| `stm-groupschange` | `groups`, `closed`, `group`, the id that was opened or closed, and `latency` and `duration`, the milliseconds to the first motion and of the motion |
| `stm-levelchange` | `level`, the level drawn, whose `focus` is its trail, `move`, the move asked for, and `latency` and `duration`, the milliseconds to the first motion and of the motion. A row that opens or closes in place fires it too. It fires before the `stm-render` of the same drawing |
| `stm-camerachange` | The `Camera` of `splash-the-musical/viewer` that the `camera` part's transform shows, each time the element writes a new one: each step of a drag, a pinch, a wheel or a key, each frame of a transition, the first fit and each resize fit |
| `stm-click` | `point`, the pixel of the element's box, `diagramPoint`, that point in the drawing's viewBox units, `id`, what `idAt` answers there, `drill`, the move through levels the click makes or null, and `originalEvent`, the `pointerup`. It fires when a press and its release are within 4 pixels, and not for a drag. `preventDefault()` keeps a click on a group from opening or closing it, and a row, a crumb or an arrow from moving |
| `stm-dblclick` | The detail of `stm-click`, with the `dblclick` as `originalEvent`. `preventDefault()` keeps the element from zooming in |

A move, as `drill` and `move` give it, has a `kind` of `down`, `up`, `next-page`, `previous-page` or `switch`, the
`focus`, `page` and `filter` it draws, with null for the level's first filter, and its `depth`, the levels above it. In a
data document it also has `openRows`, the list it draws with, and the kinds `open-row` and `close-row`, which have the
row's trail as `row`.

Each diagnostic has a `severity` of `error`, `warning` or `info`, a `message`, a 1-based `line` and `column`, 0 when
unknown, a `length`, the UTF-16 code units of the source the problem is about from that point on, 0 when unknown, and a
`code` or null.

`stm-click` and `stm-dblclick` are cancelable, and every event bubbles and is composed. A host stops the zoom of a
double-click with `stm-dblclick`, because the element's own `dblclick` listener runs before a host's listener on the
element.

A host that draws its own HTML layer over the element lays it out in the drawing's viewBox units and gives it each
camera as one transform, so the layer follows every move with no layout reads:

```ts
diagram.addEventListener('stm-camerachange', (event) => {
  const { scale, offsetX, offsetY } = (event as CustomEvent<Camera>).detail;
  layer.style.transform = `matrix(${scale}, 0, 0, ${scale}, ${offsetX}, ${offsetY})`;
});
```

The layer sits at the element's top left, with `transform-origin: 0 0` and `pointer-events: none`.

## Styling

The element is a block 24rem high unless the page sets its height. Its parts are `canvas`, the SVG that fills it,
`camera`, the group the camera transforms, and `error`.

## Licence

MIT.
