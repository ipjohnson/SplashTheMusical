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
| What the shared behaviour is | The camera, the hit index, the animation player's timing and the collapse state |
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
[collapse and expand](#collapse-and-expand) says. `GroupState` holds it. It starts from `Mermaid.Groups`, so a group
the source or the config's `dread.collapse` closes starts closed. `Toggle` gives a new state with one group opened or
closed. It refuses a group inside a closed group, and the groups inside a closed group keep their state.
`Collapsed` is the closed groups in ordinal order, the value of `RenderOptions.CollapsedGroups`, and the drawing
depends on that set alone.

`Camera.Reveal` moves the camera by the least pan that shows a box inside the padding, at the same scale.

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

`viewers/flutter` is the pub package `splash_the_musical_viewer`. It depends on `splash_the_musical` by `path:`, the
pub package `mise run transpiled` writes to `.artifacts/transpiled/pub`, and on `flutter_svg`, `path_parsing` and
`xml`. Nothing is published yet, so it sets `publish_to: none`.

`StmDiagram` takes a source and an optional `StmDiagramController`. A host that passes none reads the widget's own from
`StmDiagramState.controller`. The widget renders the source with a `StmRenderer`, loads the SVG with `vg.loadPicture`
and draws the picture under one `Transform` of the controller's camera. A pan or a zoom changes the matrix and renders
nothing again.

- **The renderer.** `StmRenderer` keeps one isolate, spawned on its first render, which builds its `Mermaid` once with
  `createMermaid` of `tools/packages/dart/splash_the_musical.dart`, with the mockup type beside the host's modules. Each
  render there writes the attribute output and measures it. On the web, which has no isolates, it renders in a later
  event of the page's thread. The example does not build for the web yet: dart2js refuses integer literals of
  `splash_the_musical` that JavaScript cannot hold, as ipjohnson/SplashTheMusical#939 records. Several widgets may
  share one renderer, and a widget given none makes its own.
- **What it gives back.** `StmDrawing` holds the SVG, its `viewBox`, a `HitIndex` and the render's diagnostics. A
  source that does not render fails with `StmRenderException`, which carries `MermaidParseException`'s diagnostics.
- **Bounds.** The render isolate measures the attribute output, because neither `RenderedSvg` nor `AnimatedSvg` gives
  an element's bounds. Each element with a `data-id`, the diagram's id such as a node's name, or else an `id` is a
  `HitTarget`, in the order the SVG starts it. Its bounds are those of its shapes after their transforms. A path's bounds
  are those of its points and control points, and a text is measured with the render's `ITextMeasurer`.
- **The controller.** `fit()`, `actualSize()`, `zoomTo(id)`, `zoomBy(factor, focalPoint:)` and `panBy(offset)` take
  every camera from the kernel's `Camera`, held by `Camera.Clamp` to `CameraLimits`. `fit`, `actualSize`, `zoomTo` and
  the zooms of the keys and the double-tap move over a `CameraTransition` of `CameraTransition.DefaultDuration`, and
  at once under `MediaQuery.disableAnimations`. `camera` is a `ValueListenable<Camera>`, and `status` gives
  `StmRenderPending`, `StmRenderDone` with the drawing and its diagnostics, or `StmRenderError` with the message and
  the diagnostics. A failed render keeps the drawing the widget had.
- **Fit.** The widget fits on its first drawing and on each resize and new drawing until the reader or a call moves the
  camera. `fit()` starts that again. A resize's camera is drawn in the frame of the resize and given to `camera`'s
  listeners after it.
- **Input.** As [input](#input) says, with ScaleGestureRecognizer for the drag and the pinch. With the focus, `+` and
  `-` zoom by 1.25 about the middle, `0` fits, the arrows pan by 40 pixels and a plain wheel pans. A tap gives `onTap`
  the id the hit index finds under it.
- **Icons.** `StmAssetIcons.load` reads Iconify JSON sets from the app's assets into an `IconRegistry` before any
  render, so the render isolate reads no asset. A host passes it, or its own `IIconProvider`, to the widget or the
  renderer.
- **Text.** The labels are sized with STM's width tables of Liberation Sans, `TextMeasurer.Default`, unless the host
  gives an `ITextMeasurer`. The attribute output names one family on every text, and the app registers that font. The
  package bundles no font, so every package STM publishes stays MIT. The example app declares the four Liberation Sans
  faces, which `viewers/flutter/tool/prepare-example.sh` copies from `tools/oracle/fonts`.
- **Groups.** `StmDrawing.groups` lists a flowchart's subgraphs, and a tap opens or closes one in place, as [collapse
  and expand](#collapse-and-expand) says.
- **An animated source.** `StmDrawing.animation` holds the animation of a source with an `animation:` block, and the
  widget plays it with the Dart player of [animation.md](animation.md#the-dart-player) through the controller's
  `play()`, `pause()`, `seek(t)`, `nextStep()` and `previousStep()`.

`viewers/flutter/example` draws the first corpus case of every file of `tools/flutter-svg-probe/cases`, one per type,
a diagram with icons from its asset set `assets/icons/demo.json`, the animation fixture `request-flow.mmd` with a
control bar that steps it and shows each step's caption, and a flowchart whose nested groups open and close on a tap.
Its `android`, `ios`, `linux`, `macos`, `web` and `windows` folders are those `flutter create` writes.

`mise run flutter-viewer` checks the Dart's format, runs `flutter analyze` on the package and the example, and runs the
package's tests. CI's `flutter-viewer` job runs it after `transpiled-packages`, with the pub package that job writes.
The golden tests of `test/golden_test.dart` hold a set of cases to the drawings of `test/goldens`, which are CI's: Linux x64
with the Flutter the job pins. Another system draws glyphs with its own rasterizer, so the golden tests run on Linux
only, and `mise run flutter-viewer-goldens` rewrites the goldens in a Linux x64 Docker container with that Flutter.

## Budgets

The first frame of motion comes within 100 ms of a click. A transition of the camera or of a collapse lasts at most
300 ms.

## Collapse and expand

- A click on a group's title opens the group in place if it is closed, and closes it if it is open.
- The clicked title stays under the pointer.
- The camera moves only when the opened group does not fit in the viewer, and then by the least move that fits it.
- The same set of open groups always gives the same drawing, whatever order the groups were opened in.
- mermaid's `view: collapsed` on a subgraph sets the first state: that group starts closed.

The motion of a click is an `AnimatedSvg` transition from the drawing before the click to the drawing after it, which
the viewers already play as they play an `animation:` block. `GroupTransitions.Render` in the core makes it from the
source, the closed groups before and after, and the clicked group:

- It renders the drawing after, `GroupTransition.Still`, and two renders that scale each node and group by 1, so
  `AnimatedLayer.Box` gives each one's box before and after.
- The clicked group's title is the middle of a closed group's node, and `GroupTransitions.TitleOffset` below the top of
  an open group's frame. `ShiftX` and `ShiftY` are how far it moved. The viewer moves its camera by them, so the title
  stays under the pointer.
- `Motion` is the drawing after with a `translate` track on each node and group from where it was, moved by the
  shift, to where it is. A node the drawing before did not show starts at the closed group it came out of, and fades
  in. An edge fades in over the second half, because its path changes. The motion lasts
  `GroupTransitions.DefaultDuration`, 300 ms.
- The viewer draws the drawing before, moved by the shift, under the motion, and fades it out over `FadeOut`, the
  first half. When the motion ends it draws `Still`, and reveals the clicked group with `Camera.Reveal` when it does
  not fit.
- A diagram other than a flowchart has no group, and gives the still alone.

In the Flutter viewer, a tap on a group's frame or its closed node opens or closes it, unless `StmDiagram.collapsible`
is false. A tap anywhere on the frame counts, not only on the title. `StmDiagramController` gives `groups`,
`collapsedGroups` as a listenable, `isGroupClosed`, `toggleGroup(id)` and `setCollapsedGroups(ids)`. With
`MediaQuery.disableAnimations` set the drawing after shows at once, with the camera moved by the shift. The render
isolate makes the four renders of a transition. The time to the first frame of motion grows with the diagram, and the
100 ms budget is not measured yet.

## Testing

- **The kernel:** .NET unit tests hold the camera, the hit index and the player's timing, including each limit and each
  call at the edges of a cycle.
- **The transpiled kernel:** the TypeScript and Dart probes of `tools/packages/probe` drive the same calls as the .NET
  tests and give the same results.
- **The viewers:** each package's own tests hold its player to `FrameAt(t)` and `FrameAtStep(n)`, as
  [testing](animation.md#testing) says.
