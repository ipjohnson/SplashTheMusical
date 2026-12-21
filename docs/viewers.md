# Viewers for the web and Flutter

STM has two viewers. The web viewer is a custom element `<stm-diagram>`, and the Flutter viewer is a widget
`StmDiagram`. Each takes a Mermaid or mockup source and draws it with the packages that `mise run transpiled` writes,
so neither needs .NET or a server. Both pan, zoom and fit. Both play, pause, seek and step an `animation:` block. Both
will open and close a diagram's groups in place.

The two behave the same because the behaviour they share is one C# project, `src/SplashTheMusical.Viewer`, which
InauguralSwim writes to TypeScript and Dart. A viewer's own code handles only input, frame ticks and drawing.

The owner chose on 2026-12-21 that the viewers and the Dart player live in STM and that AgentDriver uses them. This
document is the design of ipjohnson/SplashTheMusical#938 and #939, under #942.

## Decision summary

| Question | Decision |
|---|---|
| What the web viewer is | A custom element `<stm-diagram>`, in the npm package `splash-the-musical-viewer` under `viewers/web` |
| What the Flutter viewer is | A widget `StmDiagram` with an `StmDiagramController`, in the pub package `splash_the_musical_viewer` under `viewers/flutter` |
| What draws the diagram | The transpiled packages `splash-the-musical` and `splash_the_musical`, through their entries `renderSvg` and `render` |
| Where the shared behaviour lives | `src/SplashTheMusical.Viewer`, transpiled as the unit `viewer` beside `layout` and `core` |
| What the shared behaviour is | The camera, the hit index, the animation player's timing and, later, the collapse state |
| What each viewer does itself | Input, frame ticks and drawing |
| Where layout and rendering run | Off the UI thread: in a `Worker` on the web and in an isolate in Flutter |
| Where icons come from | The host, through an `IIconProvider`. STM fetches nothing |
| Who owns the Dart player | STM, in `splash_the_musical_viewer`. AgentDriver builds its control bars against its controller |
| How fast a click moves | The first frame of motion within 100 ms of the click, and a transition of at most 300 ms |

## The packages

The web viewer is the npm package `splash-the-musical-viewer`, whose source is `viewers/web`. It defines the custom
element `<stm-diagram>`, which takes a source. It depends on the npm package `splash-the-musical`, whose entry is
`tools/packages/ts/index.ts`.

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
`viewBox`, so a point of the `viewBox` has the same coordinates in the one group whose `transform` is the camera. So a pan or a zoom changes one attribute and needs
no render. It fires `stm-render` with the SVG and the warnings, and `stm-render-error` with the message and the
diagnostics of a source that does not draw.

The Worker runs `serveRenders` of the subpath `splash-the-musical-viewer/worker` with a `Mermaid`. The package's own
worker module gives it the core's types and the mockup type. An `IIconProvider` cannot cross `postMessage`, so a host
that has icons writes a worker module that calls `serveRenders` with `createMermaid({ icons })`, and gives each element
a `StmRenderer` of that `Worker`. The sample page does so with an Iconify set it bundles.

The element renders with `AnimationOptions.Autoplay` off, so an animated diagram shows its still, its final state,
until the element drives the stylesheet output's animations with `PlayerTiming`.

`element.controller` is an `StmDiagramController` with `camera`, `fit()`, `actualSize()`, `zoomTo(id)`,
`zoomBy(factor, point)`, `panBy(dx, dy)` and `idAt(point)`. Every camera it sets comes from the kernel's `Camera`. A pan
and a resize go through `Camera.Clamp`. A zoom is held only by the scale limits of `Camera.ZoomAbout`, so the point
under the pointer stays under it. `fit`, `actualSize`, `zoomTo` and a double-click move over a `CameraTransition`, and at
once under reduced motion. `zoomTo` and `idAt` ask a `HitIndex` of each element with an `id`, whose boxes the element
measures with `getBBox` and the screen matrices once per drawing. The element fits on its first drawing and on each
resize until the camera moves, and `fit()` starts that again.

`viewers/web/build.sh` builds the package over the tarball of `mise run transpiled` and the sample page, a host of
both tarballs that draws the first corpus case of each folder, a diagram with the host's icons and an animated diagram.
`mise run viewer-web` runs it, has `WebViewerSvgsTests` write .NET's SVG of each diagram of the page, and runs the
Chromium test `viewers/web/sample/element.test.mjs`. That test holds the SVG each element receives, and the SVG it
draws as the browser serializes it, to .NET's, and drives the wheel, the keys, the controller, a resize and the
sources. `mise run viewer-web-sample` serves the page.

## The kernel

`src/SplashTheMusical.Viewer` holds what both viewers share. It keeps the core's rules from AGENTS.md: no LINQ, no
regex, no reflection, no `dynamic`, no runtime code generation and no global mutable state. Its project sets
`IsAotCompatible` as every project under `src` does. `tools/packages/transpiled.mjs` lists it as the unit `viewer`, so
`mise run transpiled` writes it into both packages, and their entries `tools/packages/ts/index.ts` and
`tools/packages/dart/splash_the_musical.dart` export its public types. It is not a NuGet package, because the viewers
reach it through npm and pub.

The viewer probe holds the TypeScript and the Dart to .NET's results. `tools/packages/probe/viewer.txt` lists camera,
player and hit cases, one per line. `ViewerProbe` in `tests/SplashTheMusical.Tests/Viewer` runs them in .NET, and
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

### The collapse state

The collapse state is the set of open groups of a diagram and the rules for opening and closing them, as
[collapse and expand](#collapse-and-expand) says. It comes after the levels layout lands in the core.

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

## Budgets

The first frame of motion comes within 100 ms of a click. A transition of the camera or of a collapse lasts at most
300 ms.

## Collapse and expand

Collapse and expand come after the levels layout lands in the core.

- A click on a group's title opens the group in place if it is closed, and closes it if it is open.
- The clicked title stays under the pointer.
- The camera moves only when the opened group does not fit in the viewer, and then by the least move that fits it.
- The same set of open groups always gives the same drawing, whatever order the groups were opened in.
- mermaid's `view: collapsed` on a subgraph sets the first state: that group starts closed.

The motion of a click is an `AnimatedSvg` transition from the drawing before the click to the drawing after it, which
the viewers already play as they play an `animation:` block.

## Testing

- **The kernel:** .NET unit tests hold the camera, the hit index and the player's timing, including each limit and each
  call at the edges of a cycle.
- **The transpiled kernel:** the TypeScript and Dart probes of `tools/packages/probe` drive the same calls as the .NET
  tests and give the same results.
- **The viewers:** each package's own tests hold its player to `FrameAt(t)` and `FrameAtStep(n)`, as
  [testing](animation.md#testing) says.
- **The web viewer's drawing:** the Chromium test of `mise run viewer-web` holds the SVG `<stm-diagram>` draws to .NET's
  for the diagrams of its sample page, as [the web viewer](#the-web-viewer) says.
