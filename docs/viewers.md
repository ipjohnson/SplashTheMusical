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

## The kernel

`src/SplashTheMusical.Viewer` holds what both viewers share. It keeps the core's rules from AGENTS.md: no LINQ, no
regex, no reflection, no `dynamic`, no runtime code generation and no global mutable state. Its project sets
`IsAotCompatible` as every project under `src` does. `tools/packages/transpiled.mjs` lists it as the unit `viewer`, so
`mise run transpiled` writes it into both packages, and the probes of `tools/packages/probe` hold its TypeScript and
Dart to .NET's results.

The kernel has no clock and no input of its own. A viewer passes it the time of each frame and each pointer event, and
reads back what to draw. So a .NET test drives the same calls as a frame loop and gets the same answers.

### The camera

The camera maps the diagram's coordinates onto the viewer's box with a scale and an offset. It does these things:

- Pan moves the offset by a distance in the viewer's pixels.
- Zoom about a point changes the scale and keeps that point of the diagram under the same pixel of the viewer.
- Fit to bounds sets the scale and offset that show a box of the diagram, the whole diagram or one element, inside the
  viewer with a padding on each side.
- Zoom limits keep the scale between a least and a greatest value. A zoom past a limit stops at it.
- An animated move goes from one camera to another over a duration with an easing. The viewer asks for the camera at
  each frame's time.

### The hit index

The hit index answers which element id is under a point of the diagram. A viewer builds it once per drawing from the ids
and boxes of the drawing's elements, and asks it on a click or a hover.

### The player's timing

The player's timing is the state of an `animation:` block's playback: the time in the cycle, whether it plays, and the
current step. It reads the steps, `autoplay`, `loop`, `hold`, `intro` and the endings from the manifest or from the
`metadata` element, and does what [playing, pausing and stepping](animation.md#playing-pausing-and-stepping) says:
play, pause, seek, next and previous step, autoplay on load, the loop with its hold and its intro, the switch of
ending, and reduced motion.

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
