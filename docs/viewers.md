# Viewers for the web and Flutter

STM has two viewers. The web viewer is a custom element `<stm-diagram>`, and the Flutter viewer is a widget
`StmDiagram`. Each takes a Mermaid or mockup source and draws it with the packages that `mise run transpiled` writes,
so neither needs .NET or a server. Both pan, zoom and fit. Both play, pause, seek and step an `animation:` block. The
web viewer opens and closes a flowchart's groups in place, and the Flutter viewer will.

The two behave the same because the behaviour they share is one C# project, `src/SplashTheMusical.Viewer`, which
InauguralSwim writes to TypeScript and Dart. A viewer's own code handles only input, frame ticks and drawing.

The owner chose on 2026-12-21 that the viewers and the Dart player live in STM and that AgentDriver uses them. This
document is the design of ipjohnson/SplashTheMusical#938 and #939, under #942.

## Decision summary

| Question | Decision |
|---|---|
| What the web viewer is | A custom element `<stm-diagram>`, in the npm package `splash-the-musical-viewer` under `viewers/web` |
| What the Flutter viewer is | A widget `StmDiagram` with an `StmDiagramController`, in the pub package `splash_the_musical_viewer` under `viewers/flutter` |
| What the Flutter source editor is | `StmSourceField` on Flutter's `EditableText`, and `StmSourceEditor`, which pairs it with `StmDiagram`, in `splash_the_musical_viewer`, as [the source editor](#the-source-editor) says |
| What draws the diagram | The transpiled packages `splash-the-musical` and `splash_the_musical`, through their entries `renderSvg` and `render` |
| Where the shared behaviour lives | `src/SplashTheMusical.Viewer`, transpiled as the unit `viewer` beside `layout` and `core` |
| What the shared behaviour is | The camera, the hit index, the animation player's timing, the collapse state, the plan of a collapse's motion, the drill state and the plan of a drill's slide, what a viewer draws for a request, and the classifier of a source for an editor |
| How a collapse moves | The kernel plans each part's motion from the boxes a viewer measures, and each viewer plays the plan. The owner chose this on 2026-12-22 over a motion the core renders as an `AnimatedSvg`: "Keep #1004's kernel" |
| What each viewer does itself | Input, frame ticks and drawing |
| Where layout and rendering run | Off the UI thread: in a `Worker` on the web and in an isolate in Flutter |
| Where icons come from | The host, through an `IIconProvider`. The core fetches nothing. The web viewer fetches only a URL the host writes in its `icons` attribute, as the owner chose on 2026-12-21: "we can support icon as welll as host function" |
| Who owns the Dart player | STM, in `splash_the_musical_viewer`. AgentDriver builds its control bars against its controller |
| How a Flutter app gets the Dart packages | By git, at the tag `dart-v<version>` of the branch `dart`, as [depending on the viewer](#depending-on-the-viewer) says. pub.dev is not used |
| How fast a click moves | The first frame of motion within 100 ms of the click, and a transition of at most 300 ms |

## The packages

The web viewer is the npm package `splash-the-musical-viewer`, whose source is `viewers/web`. It defines the custom
element `<stm-diagram>`, which takes a source. It depends on the npm package `splash-the-musical`, whose entry is
`tools/packages/ts/index.ts`.

The web editor is the npm package `splash-the-musical-editor`, whose source is `viewers/editor-web`. It is a CodeMirror
6 language whose highlighting comes from [the source classifier](#the-source-classifier), a lint source of the
diagnostics, a light and a dark theme, and `stmDiagramSync`, which gives an `<stm-diagram>` the editor's source a
delay after each run of edits and marks the diagnostics of its `stm-render` and `stm-render-error`. It depends on
`splash-the-musical` and CodeMirror, not on `splash-the-musical-viewer`, so the viewer keeps no dependency.
[Its README](../viewers/editor-web/README.md) gives the bytes it adds to a page and how a host with another editor,
such as Monaco, uses the classifier and the diagnostics. The sample page of `viewers/web` puts it beside an
`<stm-diagram>`, as [the web viewer](#the-web-viewer) says.

The Flutter viewer is the pub package `splash_the_musical_viewer`, whose source is `viewers/flutter`. It holds the
widget `StmDiagram`, which takes a source, and its `StmDiagramController`, which a host passes in or reads from the
widget. It depends on the pub package `splash_the_musical`, whose entry is `tools/packages/dart/splash_the_musical.dart`.

Each viewer takes a Mermaid source or a mockup source and draws it with no .NET and no server. STM never fetches an
image, so a diagram that names an icon, such as `logos:aws`, gets it from the `IIconProvider` the host gives the
viewer, as ipjohnson/SplashTheMusical#932 sets out.

The web viewer draws the stylesheet output, and the Flutter viewer draws the attribute output's layers and manifest,
as [the Dart player](animation.md#the-dart-player) says. `flutter_svg` draws no CSS, which is why the two outputs
differ.

## The web viewer

`<stm-diagram>` takes its source from its `source` property, else its `source` attribute, else its text content less
the indent its lines share. A `StmRenderer` posts the source to a `Worker`, which parses it with `tryParse` and renders
it with `renderDocument` of `splash-the-musical`, and posts back the SVG and the diagnostics. The element parses the SVG
with `DOMParser` and draws it into its shadow root unchanged, inside a nested `svg` placed and sized at the diagram's
`viewBox`, so a point of the `viewBox` has the same coordinates in the one group whose `transform` is the camera. So a
pan or a zoom changes one attribute and needs no render. It fires `stm-render` with the SVG and the warnings, and
`stm-render-error` with the message and the diagnostics of a source that does not draw. Each diagnostic is a
`StmDiagnostic` with the severity, the message, the code and the `line`, `column` and `length` of `MermaidDiagnostic`,
where `length` is the UTF-16 code units of the source the problem is about and 0 when unknown.

The Worker runs `serveRenders` of the subpath `splash-the-musical-viewer/worker`. The package's own worker module
gives it the mockup type beside the core's types. A host that wants its own `IIconProvider`, layout engines or diagram
types writes a worker module that calls `serveRenders` with those parts, and gives each element a `StmRenderer` of
that `Worker`. A page that draws an [Avro schema](avro.md) adds its module, `avro` of `splash-the-musical/schema-modules`,
the same way, and one that draws a [GraphQL schema](graphql.md) adds `graphQL`. One that draws a
[`.proto` file](protobuf.md) adds `protobuf`, one that draws an [XML Schema](xsd.md) adds `xsd`, one that draws a [WSDL](xsd.md#wsdl) adds `wsdl`, and one that draws the tables of a [SQL file](sql.md) adds `sql`.

**Icons.** An `IIconProvider` cannot cross `postMessage`, but an Iconify JSON icon set can. Each `StmRenderer` has
`icons`, an `StmIcons`, and `stmIcons` is the default renderer's.

- `add` takes sets the page has, such as the `icons.json` of an `@iconify-json` package.
- `use` takes a loader, a function of a prefix and the names a drawing lacked that answers a set or null. The host
  writes it, so the host chooses what is fetched and from where.
- The `icons` attribute of the element is a URL that the element fetches, with `{prefix}` and `{names}` in it. It is
  the one request the viewer makes itself, and only when the host writes the attribute.
- `bundledIcons` of the subpath `splash-the-musical-icons/browser` is a loader of the four packs of
  `SplashTheMusical.IconPacks`. A bundler makes each pack a file of its own, loaded on the first use of its prefix.

The Worker's icons are a `ViewerIcons`: the sets `add` gave, then the provider `serveRenders` was given, then the sets
the loaders gave. It reads each set with `IconPack.FromIconifyJson`, so an alias resolves and a body is sanitized as in
.NET. It notes each name it lacks, and the render's reply lists them. The renderer asks each loader in the order of
`use`, once per prefix, and the element renders again when one brings an icon, so a diagram renders at most twice. A
first drawing waits 300 ms for its icons, and after that it draws with mermaid's unknown icon and draws again when
they arrive. A name no loader has is not asked for again until a set or a loader is added, which also draws again each
diagram that lacked an icon.

**Animation.** The element renders with `AnimationOptions.Autoplay` off, so the SVG shows its final state by itself.
`player.ts` reads the `metadata` element, and shows the frame at a time by setting each animation of the SVG's scoped
keyframes to that time plus its delay, as [the stylesheet output](animation.md#the-stylesheet-output) says. The time
comes from the kernel's `PlayerTiming`, which the element ticks with each frame's clock. A diagram plays from its start
when it first comes into view, unless its `autoplay` attribute is `false`. The controller has `play`, `pause`, `toggle`,
`seek`, `goToStep`, `nextStep`, `previousStep` and `setReducedMotion`, and `animation`, the state a control bar shows.
The element fires `stm-stepchange`, `stm-playstatechange` and `stm-animationchange`. Its `ending` attribute draws
another ending, and the playback goes on as `PlayerTiming.ChooseEnding` says. The element draws the diagram and nothing
else: the buttons and the caption are the host's, as they are for [the Dart player](animation.md#the-dart-player).

**What it draws.** The Worker gives the element's `state`, `all-states`, `ending`, `look` and `collapsible` to the
kernel's `ViewerRender.Draw`, as [what a viewer draws](#what-a-viewer-draws) says, with the options above: the
stylesheet output and autoplay off. So a mockup with `states` opens on its first, and `controller.states` and
`controller.state` give a host its tabs. With `collapsible`, a flowchart with subgraphs is drawn with `dread.levels`
and the reply lists its groups. A page that does not set the attribute keeps the SVG that `stm render` writes.
[Collapse and expand](#collapse-and-expand) says what a click does.

`element.controller` is an `StmDiagramController` with `camera`, `fit()`, `actualSize()`, `zoomTo(id)`,
`zoomBy(factor, point)`, `panBy(dx, dy)` and `idAt(point)`. Every camera it sets comes from the kernel's `Camera`. A pan
and a resize go through `Camera.Clamp`. A zoom is held only by the scale limits of `Camera.ZoomAbout`, so the point
under the pointer stays under it. `fit`, `actualSize`, `zoomTo` and a double-click move over a `CameraTransition`, and at
once under reduced motion. `zoomTo` and `idAt` ask a `HitIndex` of each element with an `id`, whose boxes the element
measures with `getBBox` and the screen matrices once per drawing. The element fits on its first drawing and on each
resize until the camera moves, and `fit()` starts that again.

**Events for a host's own layer.** The element fires `stm-camerachange` with the `Camera` each time it writes a new
transform on its camera group, so on every step of a gesture, every frame of a `CameraTransition`, the first fit and
each resize fit. A host that lays out its own HTML in the drawing's viewBox units gives that layer the camera's
`matrix(scale, 0, 0, scale, offsetX, offsetY)` and follows the drawing without polling. A press and a release within
`ClickSlop`, 4 pixels, fire `stm-click` with `point`, `diagramPoint`, `id`, what `idAt` answers, and `originalEvent`,
the `pointerup`. A double-click fires `stm-dblclick` with the same detail. Both are cancelable. A prevented
`stm-click` does not open or close a group, and a prevented `stm-dblclick` does not zoom. The element's `pointerdown`
captures the pointer, so the `click` that follows names only the element, and `stm-click` is how a host learns what was
clicked. The zoom is stopped through `stm-dblclick` rather than the `dblclick`'s `defaultPrevented`, because the
element's own `dblclick` listener runs before a host's listener on the element.

**Levels.** The Worker gives the element's level options to `ViewerRender.Draw` as the request's `Focus`, `LevelPage`,
`LevelFilter` and `OpenRows`, and its reply carries `ViewerDrawing.Level` as a plain object, its outline included, which
the element turns back into a `DiagramLevel` and keeps as a `DrillState`, as
[drill through levels](#drill-through-levels) says. It makes each part
that `DrillState.Click` moves a button. A click, Enter on a focused part, Escape, Backspace, BrowserBack, the mouse's
back button, PageDown, PageUp and the controller's calls each give a `DrillMove`, whose request the element draws next.
`stm-click` carries the move as `drill`, and a prevented `stm-click` makes none. When the drawing arrives, `Arrive`
gives the new state, and `drill.ts` plays `DrillTransition.Plan`: a copy of each drawing's `g.stm-level`, clipped to
the band's box, slides and fades with the Web Animations API over the new drawing, whose own parts of that band are
hidden until the copies go. With reduced motion the new drawing replaces the old one with no motion. The element fires
`stm-levelchange` with the level, the move, the time from the input to the first motion and the slide's length. A move
by the keyboard gives the focus to the row the trail came up through, the arrow that turned the page, or the new
level's first row, once the slide ends, because a part hidden under the slide takes no focus. Until then, and after a
click, the element holds the focus. A call while another source than the one drawn is set makes no move. `setTrail` goes up through `ToCrumb` when the trail is a crumb's, and otherwise
down to the trail, because a trail's `>` separators do not count its crumbs: `/plans/{id}` is three. A new source
starts again at the level its config focuses, with the rows open that open without a list.

A row of a data document opens and closes in place with the same calls, as [open rows in place](#open-rows-in-place)
says, and a `+` or `–` row has `aria-expanded`. `drill.ts` plays `OutlineTransition.Plan` for it. The rows of the still
boxes are the new drawing's own. Each band is a copy of its drawing's `g.stm-level`, clipped to the band's box, which
moves and fades with its clip, and the new drawing's rows and pager of that band are hidden until the copies go. The
ground and the outline of the new drawing go from the old height to the new one, the copies are clipped inside them, and
the drawing may paint below its `viewBox` until the motion ends. A drill between two outlines moves the frame's height
the same way. The root of an outline has no crumbs, so its head is in the plan's `Bar`: the element clips that drawing's
body to both boxes and gives it no bar. A next drawing ends a motion at once: its copies go, and the new motion starts
from the drawing it was going to. Of two moves made before the first one draws, the second is drawn. The camera is fitted
and held to `DrillState.Frame` rather than to the `viewBox`, and a row that opens or closes leaves it where it is. The row
keeps the focus after a move by the keyboard: at once when it is still, and otherwise when the motion ends. The
controller has `openInPlace(trail)`, `closeInPlace(trail)` and `openRows`. The moves `open-row` and `close-row` of
`stm-click` and `stm-levelchange` carry the row's trail as `row` and the list as `openRows`.

`viewers/web/build.sh` builds the package over the tarball of `mise run transpiled` and the sample page, a host of
both tarballs and of `splash-the-musical-icons` and `splash-the-musical-editor`. The page opens on an editor of
`stmEditor` beside a diagram, starting on the flowchart `viewers/web/sample/editor.mmd` with subgraphs and edge labels.
Below it the page draws animated diagrams with a control bar, mockups with state tabs, a diagram given its icons in
each way, collapsible flowcharts, four OpenAPI specs of `corpus/openapi` and two data documents of `corpus/data` with a
bar of Back, the pager and the trail, and the first corpus case of each folder. The editor's tarball is the one
`viewers/editor-web/build.sh` writes, and `build.sh` runs that script when `.artifacts/editor-web/npm` has none of the
library's version. `mise run viewer-web` runs `viewers/web/test.sh`, which builds the editor's package and then runs
`build.sh`, has `WebViewerSvgsTests` write .NET's SVG of each diagram of the page, and runs the Chromium test
`viewers/web/sample/element.test.mjs`. That test holds the SVG each element receives, and the SVG it
draws as the browser serializes it, to .NET's, and drives the wheel, the keys, the controller, a resize and the
sources. It plays, seeks and steps an animation and checks the drawing at each step end, flips a mockup's states,
counts the calls of a loader and the requests of the `icons` attribute, and opens and closes groups. On a flowchart
of 104 nodes in 8 groups it times six clicks, and fails when the median first motion comes after 100 ms or a motion
lasts over 300 ms. It takes the median because a busy machine can hold one click up. In `plans.yaml` it clicks down
two levels, then a crumb and Escape back up, holds each level's SVG to .NET's render of its trail, and fails on the same
budgets. It turns the pages of `long-lists.yaml` with the arrows, PageDown and PageUp, drills by Enter and by the
controller, and checks a prevented click and reduced motion. In `json-shop.data` it opens and closes rows with six clicks
on the same budgets, holds each drawing to .NET's render of the same open rows, and holds the motion at its start and its
end. It clicks again and sets another source while a motion plays. In `json-orders.data` it opens rows by Enter, makes the
list the top from its `…` row, and goes back up by Escape. In the editor it finds the
classes of the light theme's highlight style on a keyword, an arrow and a string. It types a node and waits for the
diagram to draw it, types a token the parser refuses and finds the lint mark over the text that `diagnosticRange`
gives for the diagnostic of `stm-render-error`, and undoes the edit with the keyboard, which clears the mark.
`mise run viewer-web-sample` serves the page.

## The kernel

`src/SplashTheMusical.Viewer` holds what both viewers share. It keeps the core's rules from AGENTS.md: no LINQ, no
regex, no reflection, no `dynamic`, no runtime code generation and no global mutable state. Its project sets
`IsAotCompatible` as every project under `src` does. `tools/packages/transpiled.mjs` lists it as the unit `viewer`, so
`mise run transpiled` writes it into both packages, and their entries `tools/packages/ts/index.ts` and
`tools/packages/dart/splash_the_musical.dart` export its public types. It is not a NuGet package, because the viewers
reach it through npm and pub.

The viewer probe holds the TypeScript and the Dart to .NET's results. `tools/packages/probe/viewer.txt` lists camera,
player, hit, collapse, motion, drill and classify cases, one per line. `ViewerProbe` in `tests/SplashTheMusical.Tests/Viewer` runs them in .NET, and
`viewer.mjs` and `viewer.dart` beside the file run them through the packages. `mise run transpiled-svg` fails on a line
that differs from .NET's.

The kernel has no clock and no input of its own. A viewer passes it the time of each frame and each pointer event, and
reads back what to draw. So a .NET test drives the same calls as a frame loop and gets the same answers.

### The camera

`Camera` maps the diagram's coordinates onto the viewer's box with a scale and an offset: the point `p` of the
diagram's `viewBox` is drawn at the pixel `Scale · p + (OffsetX, OffsetY)`. It is a value, and each call gives a new
one. It does these things:

- `Pan` moves the offset by a distance in the viewer's pixels.
- `ZoomAbout` multiplies the scale and keeps the point of the diagram under the same pixel of the viewer. `ScaleAbout`
  sets the scale about a pixel, as 100% does about the middle of the box.
- `Fit` sets the scale and offset that show a box of the diagram, the whole diagram or one element, centred in the
  viewer with a padding on each side. It goes under the least scale when the box needs it to show whole.
- `CameraLimits` keeps the scale between a least and a greatest value. A zoom past a limit stops at it, and a scale
  already past one moves only toward the limits. `Clamp` also keeps the viewer's box within a margin around the
  diagram, or a diagram smaller than the box within the box and its margin.
- `CameraTransition` goes from one camera to another over a duration with a `CameraEasing`. The viewer asks for the
  camera at each frame's time. `Camera.Lerp` moves the scale and the offsets on their own, so a point that both cameras
  draw at the same pixel stays there.

### The hit index

`HitIndex` answers which element id is under a point of the diagram, and which ids are in a box. A viewer builds it
once per drawing from `HitTarget`s, the ids and boxes of the drawing's elements in drawing order, and asks it on a
click or a hover. The topmost part under a point is the last drawn. `Bounds` gives the box of every part of an id,
which the viewer fits to zoom to an element. Neither `RenderedSvg` nor `AnimatedSvg` gives an element's bounds, so
the viewer measures them in what it draws.

### The player's timing

`PlayerTiming` is the state of an `animation:` block's playback: the time in the cycle, whether it plays, and the
current step. It plays a `PlayerTimeline`, the steps, `autoplay`, `loop`, `hold`, `intro` and the endings, which a
host reads from the manifest or from the `metadata` element, or gets from a render with `PlayerTimeline.FromAnimation`.
It does what [playing, pausing and stepping](animation.md#playing-pausing-and-stepping) says, as the site's
`controller.js` does: play, pause, seek, next and previous step, autoplay on load, the loop with its hold and its
intro, and reduced motion. `ChooseEnding` plays another ending's timeline. Paused at the end of the cycle it shows the
new ending's end, and otherwise a time among the shared steps stays and a later one goes to their end.

Each call that depends on time takes the viewer's clock in seconds, and `Tick` gives the time of the cycle to draw at a
frame.

A viewer passes the kernel each frame's time and draws the time the kernel gives back. The web viewer sets that time
on the stylesheet output's animations. The Flutter viewer drives the layers of the attribute output with it. Both are
held to `FrameAt(t)` and `FrameAtStep(n)`, as [testing](animation.md#testing) says.

### What a viewer draws

`ViewerRender.Draw` draws a document for a `ViewerRequest`, on top of the viewer's own `RenderOptions`, such as its
output. Both viewers call it, so the same request gives the same drawing. The owner asked on 2026-12-22 that the two
viewers be aligned: "I'd like you to align them on what's the best solution".

| Member of the request | What it does |
|---|---|
| `State` | Names the state of a mockup to draw. Without it, a mockup with states and no animation is drawn in its first state, because a viewer flips between them. An animated mockup is given no state, because its animation moves through them |
| `AllStates` | Draws every state side by side, as a render without `RenderOptions.State` does |
| `Ending` | Sets `AnimationOptions.Ending` |
| `Look` | Sets `RenderOptions.Look`, such as `stm`, the default, or `mermaid`, mermaid.js's drawing. A source's `%% @look` wins over it unless the viewer's `Mermaid` has `MermaidOptions.LockLook` |
| `Collapsible` | For a flowchart with subgraphs, sets the layout `dread.levels` in the site config unless that config or the source names a layout, and gives the drawing's `Groups` from `Mermaid.Groups` |
| `CollapsedGroups` | With `Collapsible`, sets `RenderOptions.CollapsedGroups` |
| `Focus` | Sets `RenderOptions.Focus`, the level a diagram drawn one level at a time shows |
| `LevelPage` | Sets `RenderOptions.LevelPage`, the page of the level's rows |
| `LevelFilter` | Sets `RenderOptions.LevelFilter`, the filter of the level's switch |
| `OpenRows` | Sets `RenderOptions.OpenRows`, the ordered list of the rows open in place in a data document's outline. An empty list opens none |

The `ViewerDrawing` holds the render, the mockup's `States`, the `State` drawn, the `Groups`, the `Level` of a diagram
drawn one level at a time and the `Options` it was rendered with, the first state of a mockup included, so a second render with them draws the same diagram.

Each viewer gives a host the same settings and the same controller names for what the kernel shares:

| | Web, `<stm-diagram>` | Flutter, `StmDiagram` |
|---|---|---|
| State | `state`, `all-states`, `controller.states`, `controller.state` | `state`, `allStates`, the same on the controller |
| Ending | `ending`, kept through `PlayerTiming.ChooseEnding` | `ending`, the same |
| Look | `look` | `look` |
| Autoplay | `autoplay`, on unless it is `false`. A fresh diagram plays when it first comes into view | `autoplay`, on by default. A fresh diagram plays when its drawing first shows, because Flutter has no event for coming into view |
| Playback | `play`, `pause`, `toggle`, `seek`, `goToStep`, `nextStep`, `previousStep` | The same |
| Camera | `fit`, `actualSize`, `zoomTo`, `zoomBy`, `panBy` | The same |
| Groups | `collapsible`, `groups`, `closedGroups`, `toggleGroup`, `openGroup`, `closeGroup`, `openAllGroups`, `closeAllGroups` | The same |
| Levels | `level`, `trail`, `setTrail`, `openRow`, `toCrumb`, `goUp`, `nextPage`, `previousPage`, `showFilter` and `stm-levelchange` | `level`, `trail`, `setTrail`, `openRow`, `toCrumb`, `goUp`, `nextPage`, `previousPage` and `showFilter` |
| Icons | `icons.add`, `icons.use`, the `icons` attribute and `bundledIcons` | `StmAssetIcons` and an `IIconProvider`. The owner said on 2026-12-20 that each platform loads icons its own way |

Both columns are built. `StmDiagram` passes its settings to the render isolate as a `StmRenderRequest`, which it turns
into the `ViewerRequest`, and `StmDiagramController` gives `states`, `state` and `endings`.

### The collapse state

`CollapseState` is the groups of a diagram and which of them are closed. It is a value, and each call gives a new one.
A host makes it from `Mermaid.Groups` with `FromGroups`, and draws it with `RenderOptions.CollapsedGroups` set to
`Closed`.

- The state is the set of closed groups alone. `Closed` lists them in the order of the groups, so the same set gives
  the same drawing whatever calls led to it.
- `Open` opens a group and each group that holds it. `Close` closes one. Neither changes the groups inside it, so
  closing a group and opening it again gives the drawing from before.
- `CloseAll` closes every group, so a drawing shows the groups at the top and each opens to the groups inside it.
- `IsShown` and `HiddenBy` say whether a group is drawn, and which closed group stands in its place.

### The motion of a collapse

`CollapseTransition.Plan` gives the motion from one drawing to the next after a group opened or closed. A viewer
measures the nodes and the group frames of both drawings, as it measures for the hit index, and gives them as
`CollapsePart`s with the id of the clicked group.

- The plan holds the clicked group's title: `HeldFrom` in the old drawing and `HeldTo` in the new one.
  `Camera.Holding` gives the camera that draws the new point at the old pixel. Every old box is moved by the same
  distance, so a part that kept its place beside the title has no motion.
- Each `CollapseMotion` is a `Move`, a `Grow` of the opened group's frame from its node, an `Appear`, a `Leave` or a
  `Shrink` of the closed group's frame to its node, from a box to a box between two times.
- What an opened group holds appears after `LateBegin`, and what a closed group held has left by `EarlyEnd`. Every
  motion ends within `Duration`, 0.3 s.
- `Camera.Reveal` gives the camera that shows the opened group's frame by the least move, or fits a frame too large
  for the viewer.

The plan is not an `AnimatedSvg`. Neither render output gives an element's box, so a viewer measures both drawings in
what it draws, and the kernel plans from those boxes. Each viewer plays the plan with what it draws with. The kernel
does not plan the lines, because their shape is the layout's.

### The drill state

`DrillState` is the level a viewer shows of a diagram drawn one level at a time, such as an `openapi` spec, and the
moves a reader makes from it. It is a value. A host makes it with `DrillState.From` from `ViewerDrawing.Level`, the
`DiagramLevel` that `Mermaid.Level` gives for the render: the level's trail as a focus, its crumbs, its rows with the
focus each opens, its switch, its page and the frame's size.

- `Click` takes the id the hit index finds and gives a `DrillMove`, or `null` when the part moves nothing. The ids are
  those `LevelRenderer` in `src/SplashTheMusical/Levels/LevelRenderer.cs` gives the level drawing's parts, after
  the SVG's id: `row-{i}` opens the row's level, `crumb-{d}` goes up to that crumb's level, `filter-{i}` shows that
  filter of the switch, and `page-previous` and `page-next` turn the page. A leaf, the last crumb, the filter drawn and
  an arrow at the end of the pages move nothing.
- The rows of a [data document](data-documents.md#the-outline) are the rows its outline shows, those open in place and
  each `…` row included, so `row-{i}` is the row at index `i` of `DiagramLevel.Rows` there too. A click on one goes by
  its mark in `DiagramLevel.Outline`, as [open rows in place](#open-rows-in-place) says.
- `Open`, `Close`, `ToCrumb`, `ShowFilter`, `PreviousPage` and `NextPage` make the same moves by index. `Open` of an
  outline's row opens it in place or makes its level the top, as its mark says, and `Close` closes one that is open in
  place. `OpenInPlace` and `CloseInPlace` take the row's trail, for a controller. `Up` goes one level up,
  which a viewer calls for Back and Escape, and gives `null` at the top level.
- A move down opens the level on its first page with the filter it shows first. A page keeps the filter, and a switch
  shows its filter on the first page.
- A move up shows the page and filter the level showed when the trail went down from it. The state keeps them as
  `Stops`, one per level above the one drawn. A level the viewer did not go down through, as when the first drawing
  had a focus, shows the page that holds the row the trail went through, with its first filter.
- `OpenRows` is the ordered list of open rows of the outline drawn, read from `DiagramLevel.Outline`, the rows that opened
  without a list included. It is `null` for a level that is not an outline. Each move has the list to draw with, and a
  move that opens or closes a row has the row's trail as `Row`. A host that builds a `DrillMove` itself, as for a trail it
  was given, puts the state's `OpenRows` in it.
- The viewer draws the move with `DrillMove.Request`, which sets the request's `Focus`, `LevelPage`, `LevelFilter` and
  `OpenRows`, and `Arrive` gives the state of the new drawing, with the list that drawing was made with. A move whose focus names no level draws the top level with a
  warning, and `Arrive` keeps only the stops the new level shares.

### The motion of a drill

`DrillTransition.Plan` gives the slide from one level's drawing to the next. Every level is drawn in the same frame,
so the camera does not move and the frame keeps its size and place. A data document's outline is the exception: its
drawing is as tall as its rows, and the plan's boxes are those of the frame at its most height. A row of an outline that
opens or closes in place has [a motion of its own](#the-motion-of-a-row-in-place), and no slides here.

- The plan has two boxes inside the frame's outline: `Bar`, the bar of breadcrumbs, and `Body`, everything under it.
  A viewer clips each drawing's bands to them and plays each `DrillSlide`: an offset along x and an opacity, from a
  start to an end between two times. What lies outside both boxes is the new drawing's.
- A move down or to the next page slides the old body out to the left by `Shift` of the frame's width as it fades,
  and the new body in from the right. A move up or to the previous page slides the other way. A switch fades the
  bodies in place. The bar fades from the old crumbs to the new when the level changed, and has no slide otherwise.
- The old bands move from 0 s and have faded by `LeaveEnd`. The new ones start at `EnterBegin`, 0.05 s, and end at
  `Duration`, 0.25 s, within the budget.

### The motion of a row in place

`OutlineTransition.Plan` gives the motion from one drawing of an outline to the next, after a move whose kind is `OpenRow`
or `CloseRow`. It reads the two drawings' `DiagramLevel`s, which hold each row's trail and box, so a viewer measures
nothing. It needs no clicked row, because the boxes say what moved.

- `Still` lists the boxes of the new drawing that do not move. The first holds the crumbs, the head and the rows above
  the first change. That change is under the clicked row, or under a cut branch above it that gains or loses rows.
- `Bands` lists what moves, each from a box to a box of the same size and from an opacity to an opacity, between two
  times. Rows that follow each other and go the same way are one band. The bands are in the order they are drawn:

| `OutlineBandKind` | What it is | When |
|---|---|---|
| `Leave` | Rows of the old drawing alone. They fade out where they were | From 0 s to `LeaveEnd`, 0.15 s |
| `Appear` | Rows of the new drawing alone. They fade in where they are | From `EnterBegin`, 0.05 s, to `Duration`, 0.25 s |
| `Move` | Rows both drawings show, and the pager. They are the new drawing's, over the other bands | From 0 s to `Duration` |

- A row is the same in both drawings when its trail is, and a `…` row when both drawings cut its branch.
- `FromHeight` and `ToHeight` are the heights of the frame's ground and outline, which go from one to the other over
  `Duration`. A viewer draws the ground, the still boxes, the bands and then the outline, and nothing outside the frame.
- A viewer clips a drawing to a band's `From` for `Leave`, and to its `To` for the others, and moves it by the distance
  between the two boxes. The boxes lie inside the frame's outline, as those of a drill's plan do.
- In a full frame a row that closes gives its rows to a branch that was cut. The rows that branch gains appear, and a row
  that keeps its place is still.
- Two drawings with another top or another page have no bands. `DrillTransition.Plan` gives their motion.

### The source classifier

`SourceClassifier.Classify` gives the spans of an STM source for an editor, which colours each by its kind. Each
`SourceSpan` is a `SourceKind`, a start and a length in UTF-16 code units, so an offset is one of a JavaScript or a
Dart string. The spans are in source order and no two overlap. A character in no span, such as a space, has no kind.
Both viewers' editors call it, as ipjohnson/SplashTheMusical#1015 sets out, so the web and Flutter editors colour a
source the same way.

It runs no parser and reads the source once, so an editor can call it on every keystroke on its UI thread or
isolate, and it gives spans for a source that does not parse. It keeps the core's rules: no regex, no LINQ, no line
strings and only static read-only tables.

`SourceClassifier.KindName` gives each kind the name an editor's style uses:

| Kind | Name | What it is |
|---|---|---|
| `FrontMatterKey` | `front-matter-key` | A key of the front matter at any depth, and a key of the `animation:` block that its reader does not know |
| `FrontMatterValue` | `front-matter-value` | A plain, quoted or block scalar of the front matter |
| `Directive` | `directive` | A `%%{ }%%` directive, whole, to its `}%%` on any line, or to the end of its line without one |
| `Comment` | `comment` | A `%%` comment, a YAML `#` comment, a CSS `/* */` comment, and a comment of a type's own, such as ZenUML's `//` or EBNF's `(* *)` |
| `DiagramType` | `diagram-type` | The keyword of the type line, such as `flowchart` or `mockup` |
| `Keyword` | `keyword` | A word the type gives a meaning, such as `subgraph`, `LR`, a mockup's body key, a tag or a CSS pseudo-class, and a key or a value the `animation:` block gives a meaning, such as `steps` or `walk` |
| `Id` | `id` | The id of a node, an edge or an element, such as a mockup's `#main` |
| `ClassName` | `class-name` | The name after `:::`, a `classDef`'s name, or a mockup's `.card` |
| `Property` | `property` | The name of a style declaration, a shape block's key, a mockup's attribute or a key of a JSON or YAML document |
| `Text` | `text` | Text that is not quoted, such as a node's label, an edge's text or a style's value |
| `String` | `string` | A quoted string, its quotes included |
| `Number` | `number` | A number, with its unit, such as `4px` |
| `Operator` | `operator` | An edge arrow of any length and form, `:::`, `@{`, `&`, and a CSS combinator |
| `Punctuation` | `punctuation` | The `---` of the front matter, a shape's brackets, the pipes of an edge label, a YAML dash, and `:`, `;` and `,` |

What it reads, in order:

- **The front matter**, when the source starts with a `---` line. It ends at the first `---` line with the same
  indent, as `PreambleParser.MatchFrontMatter` has it, or at the end of the source while the closing line is not
  typed yet. Its YAML is read a line at a time: dashes, keys, plain, quoted and block scalars, flow collections over
  any number of lines, and comments. Inside the `animation:` block, a key of `SourceTables.AnimationKeys` and a value
  of `SourceTables.AnimationValues` are keywords. They are the key lists and the presets, roles, easings, ends, rates
  and focus values of `AnimationReader`, so a key that the reader does not know, such as a misspelt `stpes`, stays a
  front matter key.
- **The directives and comments** before the type line, and after it wherever the type reads them.
- **The type line's keyword**, which chooses the type's table in `SourceTables`. A table's type matches when the word
  starts with it, in any case where `DiagramDetector` takes any case, so `stateDiagram-v2` and `RAILROAD-BETA` find
  their tables as the detector finds their types.
- **The body**, as the table's `SourceBody` says. `Lines` reads the table's keywords, operators and punctuation, and
  strings, numbers, comments and directives. `Flowchart`, `Mockup` and `Yaml` are readers of their own.

A source may have no type line, as an OpenAPI spec and a JSON Schema have none. When no table takes its first word and
it starts with a `{`, a `#` comment, the marker `---` after front matter, or a key of one word such as `openapi:`, it is
read as `Yaml` from there and has no `DiagramType`. The classifier does not check which document it is, so a schema
whose `$schema` is not typed yet has its colours.

A string runs to its closing quote, on a later line if it closes there, or to the end of its line when no closing
quote follows it. So a quote that is being typed colours one line, not the rest of the source.

**A flowchart** follows the rules of `FlowchartLexer`. Its keywords are `subgraph`, `end`, `direction`, `classDef`,
`class`, `style`, `linkStyle`, `click`, `call`, `href`, `default`, `interpolate`, `accTitle`, `accDescr`, the
directions and the link targets. An arrow is `Link`, `StartLink` or `InvisibleLink` of every length, with its `x`,
`o` or `<` end, and an edge's text between `--` and `-->` is text. A shape's brackets, from `(((` to `>`, are
punctuation and its label text or a string. After `style`, `classDef` and `linkStyle` come their targets and then
declarations, each name a property and each value a number or text. The first word after `click` and `subgraph` is
an id, and a subgraph's title may be a shape's label. A shape block after `@{` has properties and values, and a word
before `@` and an arrow is an edge id. Any other word is an id, or a number when it is digits.

**A mockup's** body is YAML. A key at the top is a keyword when it is one of `MockupParser`'s body keys, and a
property otherwise. Under `body` and `components`, a key after a dash is an element's selector: its tag a keyword,
its `#id` an id and each `.class` a class name. A component's name under `components`, which starts with a capital
letter or holds a hyphen, is a selector too. Every other key is a property. A plain value is a number or text, and a
quoted one a string. A `style` block is CSS: in a selector, a tag and a pseudo-class are keywords, a combinator an
operator, and an attribute's name a property. Inside a rule, each declaration is read as a flowchart's are.

**A JSON or YAML document**, after the keyword line `jsonschema`, `avro`, `json` or `yaml` or with no type line, has one reader,
because JSON is YAML's flow collection. Every key is a property, a quoted value a string, and a plain one a number or
text, so `true` and `null` are text. A `#` comment is a comment, and `%%` is none, because the documents' readers take
none. `toml` has no table.

**Block and agentflow** diagrams are read as a flowchart is, because their lexers take a flowchart's links, shapes,
`:::`, `@{ }` and style statements. Their tables give their own keywords, such as `columns`, `space`, `flow` and
`connector`.

**Every other type** STM parses has a table in `SourceTables.All` that `Lines` reads, with its lists taken from the
type's lexer, which the comment above each table names:

- `Keywords`, and `IgnoreCase` where the lexer takes a keyword in any case, as the jison lexers of sequence, state,
  ER, requirement, journey, timeline and quadrant diagrams do.
- `BlockStrings`, a string that may run over lines, such as a description between `"""` in a GraphQL schema.
- `TextKeywords`, whose argument is the rest of the line as text and strings, such as `title`, `section` and
  `accTitle`. After `accDescr`, a `{ }` block over several lines is text, as in a flowchart.
- `ColonText`, where a `:` starts a label to the end of its line, as a sequence diagram's message does. A type whose
  colon carries data, such as a pie's value or a gantt task's tags, has none.
- `Operators`, longest first, such as a sequence diagram's arrows and half arrows, a class diagram's `<|--`, an ER
  diagram's cardinalities and Wardley's `+<>`.
- `Punctuation`, `Quotes`, `LineComments` and `BlockComments`, such as Journey's `#`, ABNF's `;` and EBNF's `(* *)`.
- `WordsAreIds`, where a bare word is a node, a participant or an entity. In a type whose words are text, such as a
  mindmap, a gantt task or an Ishikawa cause, a word has no span.

A run of digits that no letter follows is a number, so `0-15` and `2024-01-01` are numbers and `3d` is not.

A type that no table names has `SourceTables.Fallback`, which gives its strings, numbers, comments and directives and
nothing else.

## Layout and rendering off the UI thread

A layout can take longer than a frame, so neither viewer runs one on its UI thread. The web viewer parses, lays out and
renders in a `Worker` and posts the SVG back. The Flutter viewer does the same in an isolate. The UI thread keeps
panning, zooming and playing the drawing it has while the next one is made.

## Input

| Input | What it does |
|---|---|
| Drag | Pans |
| Pinch | Zooms about the point between the fingers |
| Ctrl or cmd and the wheel | Zooms about the pointer |
| Double-tap or double-click | Zooms in about the pointer |
| A plain wheel, on a web page | Scrolls the page until the reader clicks or focuses the diagram, and pans it after that |

The controller of each viewer gives a host the calls with no gesture:

| Call | What it does |
|---|---|
| Fit | Fits the whole diagram in the viewer |
| 100% | Sets the scale to 1 about the middle of the viewer |
| Zoom to an element id | Fits the element with that id in the viewer |
| Play, pause, seek, next and previous step | As [the Dart player's controller](animation.md#the-dart-player) says |

## The Flutter viewer

`viewers/flutter` is the pub package `splash_the_musical_viewer`. In the checkout it depends on `splash_the_musical`
by `path:`, the pub package `mise run transpiled` writes to `.artifacts/transpiled/pub`, and on `flutter_svg`,
`path_parsing` and `xml`. It sets `publish_to: none`.

`StmDiagram` takes a source and an optional `StmDiagramController`. A host that passes none reads the widget's own from
`StmDiagramState.controller`. The widget renders the source with a `StmRenderer`, loads the SVG with `vg.loadPicture`
and draws the picture under one `Transform` of the controller's camera. A pan or a zoom changes the matrix and renders
nothing again.

- **The renderer.** `StmRenderer` keeps one isolate, spawned on its first render, which builds its `Mermaid` once with
  `createMermaid` of `tools/packages/dart/splash_the_musical.dart`, with the mockup type beside the host's modules, such as
  `SchemaModules.avro`. Each render there writes the attribute output and measures it. On the web, which has no isolates, it renders in a later
  event of the page's thread. The example does not build for the web yet: dart2js refuses integer literals of
  `splash_the_musical` that JavaScript cannot hold, as ipjohnson/SplashTheMusical#939 records. Several widgets may
  share one renderer, and a widget given none makes its own.
- **What it gives back.** The render isolate parses with `tryParse` and draws the document with `ViewerRender.draw`, as
  the web viewer's Worker does. `StmDrawing` holds the SVG, its `viewBox`, a `HitIndex` and the diagnostics of the
  parse and the render. A source that does not render fails with `StmRenderException`, which carries the diagnostics.
- **Bounds.** The render isolate measures the attribute output, because neither `RenderedSvg` nor `AnimatedSvg` gives
  an element's bounds. Each element with a `data-id`, the diagram's id such as a node's name, or else an `id` is a
  `HitTarget`, in the order the SVG starts it. Its bounds are those of its shapes after their transforms. A path's bounds
  are those of its points and control points, and a text is measured with the render's `ITextMeasurer`.
- **The controller.** `fit()`, `actualSize()`, `zoomTo(id)`, `zoomBy(factor, focalPoint:)` and `panBy(offset)` take
  every camera from the kernel's `Camera`, held by `Camera.Clamp` to `CameraLimits`. `fit`, `actualSize`, `zoomTo` and
  the zooms of the keys and the double-tap move over a `CameraTransition` of `CameraTransition.DefaultDuration`, and
  at once under `MediaQuery.disableAnimations`. `camera` is a `ValueListenable<Camera>`, and `status` gives
  `StmRenderPending`, `StmRenderDone` with the drawing and its diagnostics, or `StmRenderError` with the message and
  the diagnostics. Each diagnostic is the transpiled `MermaidDiagnostic`, with its `line`, `column` and `length`. A
  failed render keeps the drawing the widget had.
- **Fit.** The widget fits on its first drawing and on each resize and new drawing until the reader or a call moves the
  camera. `fit()` starts that again. A resize's camera is drawn in the frame of the resize and given to `camera`'s
  listeners after it.
- **Input.** As [input](#input) says, with ScaleGestureRecognizer for the drag and the pinch. With the focus, `+` and
  `-` zoom by 1.25 about the middle, `0` fits, the arrows pan by 40 pixels and a plain wheel pans. A tap gives `onTap`
  the id the hit index finds under it.
- **Levels.** A tap on a part of a diagram drawn one level at a time makes the move of `DrillState.Click`, as
  [drill through levels](#drill-through-levels) says. Tab and Shift+Tab go through the parts that move, with a ring
  around the one they are on, and leave the widget past the last. Enter makes that part's move. A row that opens or closes
  keeps the ring, a move up gives it to the row the trail came up through, an arrow keeps it while it turns the page, and
  any other move gives it to the first row that moves. `stm_drill_painter.dart` plays `DrillTransition.Plan`.
- **Open rows.** In a data document a tap or Enter on `+` and `–` opens and closes the row by the rules of
  [open rows in place](#open-rows-in-place). The controller has `openInPlace(trail)` and `closeInPlace(trail)`, and
  `openRows` is a `ValueListenable` of the list of the drawing shown, empty for a diagram that is not an outline.
  `StmRenderRequest.openRows` takes the list to the render isolate. A move made before a row's drawing is there waits
  for it and is made from it, so two quick taps open both rows. A new source drops the moves that wait.
- **The motion of a row.** `stm_outline_painter.dart` plays `OutlineTransition.Plan` with the two drawings' pictures, with
  the easing of a drill. It draws the frame's ground and line itself at each height, with the paint `StmLevelFrame` reads
  from the SVG. A drill between two outlines draws the frame so too. An outline at the root has no crumbs, so its head is
  of the body that slides. With `MediaQuery.disableAnimations` the new drawing replaces the old one.
- **The room of an outline.** The camera fits and stays at `DrillState.Frame`, and a widget with no given size takes the
  frame's, so neither changes when a row opens. `test/stm_outline_test.dart` holds these, each motion's first and last
  frame to the two drawings, and the time from a tap to the first frame of motion to the limit of `test/stm_drill_test.dart`.
- **Icons.** `StmAssetIcons.load` reads Iconify JSON sets from the app's assets into an `IconRegistry` before any
  render, so the render isolate reads no asset. A host passes it, or its own `IIconProvider`, to the widget or the
  renderer.
- **Text.** The labels are sized with STM's width tables of Liberation Sans, `TextMeasurer.Default`, unless the host
  gives an `ITextMeasurer`. The attribute output names one family on every text, and the app registers that font. The
  package bundles no font, so every package STM publishes stays MIT. The example app declares the four Liberation Sans
  faces and the four Liberation Mono faces of the source editor, which `viewers/flutter/tool/prepare-example.sh` copies
  from `tools/oracle/fonts`.
- **An animated source.** `StmDrawing.animation` holds the animation of a source with an `animation:` block, and the
  widget plays it with the Dart player of [animation.md](animation.md#the-dart-player) through the controller's
  `play()`, `pause()`, `seek(t)`, `nextStep()` and `previousStep()`.

`viewers/flutter/example` draws the first corpus case of every file of `tools/flutter-svg-probe/cases`, one per type,
every case of `corpus/openapi`, `corpus/asyncapi` and `corpus/jsonschema`, and every case of `corpus/data` once that folder exists, a diagram with icons from its asset set `assets/icons/demo.json` and the animation fixture `request-flow.mmd`, with a
control bar that steps it and shows each step's caption. Over a diagram drawn one level at a time it shows a bar with
Up, the trail, which the reader may type, and the pager. The edit button of its app bar opens the drawn source on an
editor page, `example/lib/editor_page.dart`, in `StmSourceEditor`, with undo and redo buttons, a dark theme and the
list of the render's diagnostics. Its `android`, `ios`, `linux`, `macos`, `web` and `windows` folders are those `flutter create`
writes.

`mise run flutter-viewer` checks the Dart's format, runs `flutter analyze` on the package and the example, and runs the
package's tests. CI's `flutter-viewer` job runs it after `transpiled-packages`, with the pub package that job writes.
The golden tests of `test/golden_test.dart` hold a set of cases to the drawings of `test/goldens`, which are CI's: Linux x64
with the Flutter the job pins. Another system draws glyphs with its own rasterizer, so the golden tests run on Linux
only, and `mise run flutter-viewer-goldens` rewrites the goldens in a Linux x64 Docker container with that Flutter.

### The source editor

`StmSourceField` edits an STM source beside a diagram, as ipjohnson/SplashTheMusical#1018 sets out under #1014. It is
in `viewers/flutter/lib/src/stm_source_field.dart`, and `StmSourceEditor` of `stm_source_editor.dart` pairs it with
`StmDiagram`.

It is built on `EditableText` of Flutter's widgets library, which `TextField` wraps, so the cursor, the selection, IME,
copy and paste and accessibility are Flutter's. `package:flutter/material.dart` is deprecated in Flutter 3.50 for the
package `material_ui`, so `TextField` would be a new dependency of the package. The field draws no Material or
Cupertino menu or selection handles itself: a host gives them through `contextMenuBuilder` and `selectionControls`, as
the example gives `AdaptiveTextSelectionToolbar.editableText` and `materialTextSelectionControls` of `material_ui`.

- **Colours.** `StmSourceController` is a `TextEditingController` whose `buildTextSpan` turns the spans of
  [the source classifier](#the-source-classifier) into `TextSpan`s, each in the style its kind has in the controller's
  `StmSourceTheme`. `StmSourceTheme.light` and `StmSourceTheme.dark` are the two the package gives, and a host sets its
  own, or a `copyWith` of one, on `theme`. The theme's style names Liberation Mono, which the app registers.
- **Problems.** `diagnostics` takes a list of `MermaidDiagnostic`, and `buildTextSpan` draws a wavy underline in the
  theme's colour of its severity from its `line` and `column` over its `length`. A diagnostic of length 0 is marked
  over the one character at its point, or the one before it at the end of its line. One with a line and no column is
  marked over the line's text, and one of a line the source does not have is not drawn. Where two overlap, the more
  severe one is drawn. The gutter draws the number of a line with a diagnostic in the same colour.
- **Cost.** The classification and the span tree are kept until the text, the diagnostics, the theme or the composing
  range change, so a move of the selection builds nothing. `buildTextSpan` builds the whole tree on each edit. On a
  flowchart of 1,000 lines, 7,790 spans and 10,789 `TextSpan`s, it took 1.0 ms in a profile build on an Apple silicon
  Mac, of which classifying took 0.5 ms, and an edit took 35 ms to the end of its frame.
- **Undo.** An `UndoHistoryController`, which the field makes when the host gives none, as `EditableText` records
  each edit. Ctrl or cmd and Z undo through the text editing shortcuts of the app.
- **Gutter.** The line numbers are a column beside the text in the same vertical scroll view, with the same forced
  strut, so each number keeps to its line as the field scrolls. Lines do not wrap: the text scrolls sideways under a
  gutter that stays.
- **Indent.** `Shortcuts` and `Actions` around the field make Tab insert `indent`, two spaces by default, in place of a
  selection on one line, or before each line with text of a selection over several lines. Shift+Tab takes up to one
  `indent` of spaces off the start of each line the selection touches. Front matter and mockup are indent-sensitive,
  which is why Tab is spaces. A read-only field leaves Tab to move the focus.
- **Pairing.** `StmSourceEditor` puts the field and a `StmDiagram` side by side or one above the other. An edit renders
  again once the text has stayed the same for `debounce`, 300 ms by default. The diagnostics of the `StmRenderDone` or
  `StmRenderError` of the source it rendered become the field's underlines, which stay where they are while the reader
  types until the next render reports. The classifier runs on the UI isolate, and parsing and rendering stay in the
  render isolate.

It has no completion, folding, search or multiple cursors, which `EditableText` does not have. Completion is
ipjohnson/SplashTheMusical#1019.

### Depending on the viewer

The Dart packages are not on pub.dev, because the owner cannot publish there. Each release adds a commit to the branch
`dart` of this repository with the tag `dart-v<version>`, and a Flutter app depends on the viewer by git:

```yaml
dependencies:
  splash_the_musical_viewer:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v<version>
      path: splash_the_musical_viewer
```

The branch holds the folders `splash_the_musical`, `splash_the_musical_icons` and `splash_the_musical_viewer` at its
root. The icons and the viewer depend on `splash_the_musical` by git at the same url, tag and its path, so pub resolves
all three from the one tag and the app needs no checkout of SplashTheMusical. An app that wants the icon packs names
`splash_the_musical_icons` the same way with its path.

`tools/packages/dart-git.sh`, `mise run dart-git`, writes that tree from the pub packages of `mise run transpiled` and
`viewers/flutter`, at the Version of `Directory.Build.props`. The viewer's folder holds its `lib`, its pubspec, its
README, the licence and the notices, and leaves out the example, the tests and `tool`. After the push to nuget.org,
the job `dart` of `release.yml` commits the tree to `dart` with `tools/packages/dart-git-commit.sh` and pushes the
branch and the tag together. It fails, and moves nothing, when the tag exists, and it never force-pushes. CI's
`flutter-viewer` job runs `tools/packages/dart-git-check.sh`, `mise run dart-git-check`: it commits the tree to a
throwaway git repository as the release does, and an app outside the checkout resolves the packages from it by a
`file://` url with `flutter pub get` and draws a flowchart and an icon with `StmDiagram` in `flutter test`.

## Budgets

The first frame of motion comes within 100 ms of a click. A transition of the camera, of a collapse, of a drill or of a
row that opens or closes in place lasts at most 300 ms.

## Collapse and expand

The web viewer has it with the attribute `collapsible`, and the Flutter viewer with `StmDiagram.collapsible`. Only a
flowchart's subgraphs collapse, as in the core.

- A click on a group opens it in place if it is closed, and closes it if it is open. A closed group is one node, and
  the whole node takes the click. An open group takes a click anywhere in its frame or on its title, except on a node
  inside it, which takes its own click. Where frames nest, the smallest frame under the pointer takes it. The owner
  chose "Whole frame, nodes excluded" on 2026-12-27, over the title alone, so a double-click on an open group's empty
  space toggles it rather than zooms.
- Enter on a group's title toggles it as a click does.
- The clicked group's title stays under the pointer.
- The camera moves only when the opened group does not fit in the viewer, and then by the least move that fits it.
  Closing the group puts the camera back where it was, unless the reader moved it since.
- The same set of open groups always gives the same drawing, whatever order the groups were opened in.
- mermaid's `view: collapsed` on a subgraph sets the first state: that group starts closed. The config's
  `dread.collapse` block closes every group from a depth on, so `depth: 1` starts with all groups closed and `depth: 2`
  with the top level open, as [the layout's settings](death-rattle-dazzle-layout.md) say. Without either, every group
  starts open.
- The groups inside a group keep their state when it closes and opens. After close all, each group opens to one
  level.
- The controller has `groups`, `closedGroups`, `toggleGroup`, `openGroup`, `closeGroup`, `openAllGroups` and
  `closeAllGroups`. The web element fires `stm-groupschange` with the time the click took, and the Flutter
  controller's `closedGroups` is a listenable.
- A web host that prevents the `stm-click` of a click on a title leaves the group as it was.

The motion of a click is the plan of [the motion of a collapse](#the-motion-of-a-collapse). The web viewer plays it
with the Web Animations API in `viewers/web/src/collapse.ts`. A line that keeps its path commands changes shape, and
the other lines fade, the old ones out and the new ones in. With reduced motion the new drawing replaces the old one
with no motion, and the camera still holds the title.

The Flutter viewer plays the same plan with pictures, in `viewers/flutter/lib/src/stm_collapse_painter.dart`:

- The render isolate draws a collapsible flowchart a second time, with `CollapseLayers.Render` of the core and the
  `ViewerDrawing.Options` of `ViewerRender.Draw`'s drawing. It puts each node and group on a layer of its own, and the
  edges with their labels in the `static:<n>` layers between. `AnimatedLayer.Box` gives each node's and group's box,
  and a group's `AnimatedLayer.Shape` cuts its frame out of its title. `StmCollapseParts` measures them as
  `CollapsePart`s: a node or a closed group by its box, and an open group by its frame with the middle of its title.
- A node moves from its old box's middle. A frame's rectangle is scaled from its old box to its new one, and its title
  moves with the middle of the box's top, except the opened group's, which the camera holds. What appears fades in.
  Copies of what left, and of a closed group's shrinking frame, are drawn over the new drawing as they fade out. Every
  line fades, the old ones out by `EarlyEnd` and the new ones in from `LateBegin`: the Flutter viewer does not change a
  line's shape.
- The easing is `cubic-bezier(0.4, 0, 0.2, 1)`, as in the web viewer.
- A tap in an open group's frame or on its title, or on a closed group's node, toggles it. The smallest box under the
  tap decides, so a tap on a node inside a frame is the node's.
- `test/stm_collapse_test.dart` measures the time from a toggle to the first frame of motion on a flowchart of 100
  nodes in 8 groups. It runs in debug mode, where it took 144 ms on a Mac and 447 ms on CI's runner against the budget's
  100 ms, so it fails above 1000 ms, as the owner chose on 2026-12-22. ipjohnson/SplashTheMusical#1012 tracks the
  budget and the work to meet it.

## Drill through levels

A diagram drawn one level at a time, an `openapi` spec, shows one level in a frame of fixed size, as
[the OpenAPI type](openapi.md) says. In a viewer the reader drills through it. ipjohnson/SplashTheMusical#1054 sets
this out, and [the drill state](#the-drill-state) and [the motion of a drill](#the-motion-of-a-drill) are its kernel.

- A click or Enter on a row that opens a level drills into it. A row that opens none does nothing.
- A row that refers to a level already on the trail, as a cycle of references does, goes back up to it as a click on
  its crumb does. A row that refers to the level shown opens none.
- A click on a crumb goes up to its level. Back and Escape go up one level.
- The pager's arrows turn the page, and a segment of the switch shows its filter.
- Going back up shows the page and filter the level showed on the way down.
- Each move draws the diagram again with `RenderOptions.Focus`, `LevelPage` and `LevelFilter` through
  `ViewerRender.Draw`, so a static render with the same focus draws the same level.
- The new level slides in within 300 ms, with its first motion within 100 ms. The frame keeps its size and place, and
  the camera does not move.

The kernel holds these rules, and both viewers play them.

## Open rows in place

A [data document](data-documents.md#the-outline) is drawn as an outline whose rows open in place, and its next level is the
drill above. ipjohnson/SplashTheMusical#1177 sets this out. The kernel holds the rules below, and neither viewer plays
them yet: `<stm-diagram>` makes the level of any row clicked the top, and `StmDiagram` draws the same rows again on a tap
on `+` or `–`. The next two steps of the issue build both viewers. The site's playground opens and closes the rows by these
rules, with no motion and no camera.

- A click on a row, or Enter on a focused one, does what its mark says:

| Mark | The move of `DrillState.Click` |
|---|---|
| `+` | `OpenRow`: the row's trail goes to the end of the list of open rows, so the rows opened earlier keep their rows |
| `–` | `CloseRow`: the row's trail leaves the list. The rows open inside it stay in the list |
| `›` | `Down` to the row's level, which becomes the top |
| `›` on a `…` row | `Down` to the branch the row cuts |
| `↑` | `Up` to the crumb of the level the row refers to. `Down` to it when it is between the top and the row |
| none | No move |

- A row that is closed and opened again in the next move gives the drawing from before, with the rows inside it as they
  were. The state draws it with the list from before the close, because a row at the end of the list takes its rows last.
- A row that closes in a full frame may give its rows to a branch that was cut. No rows are then left for it, so its mark
  is `›` and a click makes it the top. `OpenInPlace` with its trail still gives the drawing from before.
- After a row opens or closes, its index may be another. `DrillState.RowAt` gives it by `DrillMove.Row`, for the row to
  keep the focus.
- A move that changes the top or the page keeps the list, because its trails are written from the root. So a level shows
  open only the rows that are in the list.
- Going up opens the rows that were open when the trail went down, in their order, and then those opened since. A
  `DrillStop` keeps the list for that. A level that was not drawn on the way down, as when the first drawing had a focus,
  has the list as it is.
- Another source starts from its own default list: a viewer draws it with no `OpenRows` and takes `DrillState.From`. The
  same source drawn again, as in another look, is drawn with the state's `OpenRows`.
- The first motion comes within 100 ms of the click and the motion ends within 300 ms, as
  [the motion of a row in place](#the-motion-of-a-row-in-place) plans it. With reduced motion the new drawing replaces the
  old one.
- The camera does not move when a row opens or closes. A viewer fits a data document with
  `Camera.Fit(state.Frame, viewport, padding, limits)`, and holds the camera with `Camera.Clamp` to the same box.
  `DrillState.Frame` is the frame at its most height, `DiagramLevel.Height`, and not the drawing's view box. So the text
  keeps its size while the drawing grows and shrinks.

## Testing

- **The kernel:** .NET unit tests hold the camera, the hit index, the player's timing, the collapse state, the plan
  of a collapse's motion, the drill state, the plan of a drill's slide and the plan of a row in place, including each
  limit and each call at the edges of a cycle. `DrillStateOutlineTests` and `OutlineTransitionTests` make each move and
  plan from renders of data documents. The drill cases of the viewer probe walk the corpora of the types drawn in levels
  through `ViewerRender.Draw` in .NET, TypeScript and Dart.
- **The source classifier:** .NET tests hold the spans of a flowchart, a mockup, a source of every other type, a
  source with front matter, an `animation:` block and a directive, and a type without a table. For every corpus case
  they hold the spans in order, apart and inside the source. Where `DiagramDetector` finds a type, they hold that
  the type span starts at its keyword and that a table is chosen. They hold the animation tables to `AnimationReader`'s
  lists.
- **The transpiled kernel:** the TypeScript and Dart probes of `tools/packages/probe` drive the same calls as the .NET
  tests and give the same results.
- **The viewers:** each package's own tests hold its player to `FrameAt(t)` and `FrameAtStep(n)`, as
  [testing](animation.md#testing) says.
- **The Flutter source editor:** `test/stm_source_field_test.dart` holds the colours of a keyword and a string, a
  replaced theme, the wavy underline of the token a render refuses, the marks of a point, a line and overlapping
  problems, undo through the controller and ctrl Z, Tab and Shift+Tab, the gutter's numbers at their lines after a
  scroll, a long line that does not wrap, and the debounce of `StmSourceEditor`. The golden `goldens/editor.png` holds
  the editor beside its diagram.
- **The web editor:** `mise run editor-web` runs the node tests of `splash-the-musical-editor` over its packed
  tarball. They hold the highlighting of sources of several types to the spans of `SourceClassifier.classify`, each
  kind's tag to its standard tag, the marks of diagnostics at the edges of a line and of the source, and the pairing
  with a fake `<stm-diagram>`: the delay, the marks of each event and their mapping through later edits. The Chromium
  test of `mise run viewer-web` types into the editor of the sample page beside a real `<stm-diagram>`, as
  [the web viewer](#the-web-viewer) says.
- **The web viewer's drawing:** the Chromium test of `mise run viewer-web` holds the SVG `<stm-diagram>` draws to .NET's
  for the diagrams of its sample page, as [the web viewer](#the-web-viewer) says.
