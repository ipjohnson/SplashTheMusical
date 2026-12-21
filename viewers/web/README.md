# splash-the-musical-viewer

The custom element `<stm-diagram>`, which draws a Mermaid or mockup source in a web page with
[SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM) and lets the reader pan, zoom and fit it. The
npm package `splash-the-musical` parses, lays out and renders the source in a `Worker`, so the page needs no .NET and no
server, and its main thread stays free while a large diagram renders. It is an alpha, and it is not published yet.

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
on each resize until the reader moves the camera. An animated diagram shows its still, its final state.

The package is ES modules with bare imports of `splash-the-musical`, for a bundler such as Vite, esbuild or webpack.
`StmRenderer.default` starts `new Worker(new URL('./worker.js', import.meta.url), { type: 'module' })`, which Vite and
webpack bundle as a worker. With esbuild, bundle `splash-the-musical-viewer/default-worker` as `worker.js` beside the
page's bundle, as `build.sh` does for the sample page.

## Icons

STM fetches nothing. A host that gives its diagrams icons writes a worker module of its own, which builds a `Mermaid`
with its `IIconProvider` and serves the element's requests with it:

```ts
// icons-worker.ts
import { Mockup, createMermaid } from 'splash-the-musical';
import { myIconRegistry } from './my-icons.ts';
import { serveRenders } from 'splash-the-musical-viewer/worker';

serveRenders(createMermaid({ icons: myIconRegistry, modules: [Mockup.module] }));
```

```ts
import { StmRenderer } from 'splash-the-musical-viewer';

const renderer = new StmRenderer(new Worker(new URL('./icons-worker.js', import.meta.url), { type: 'module' }));
document.querySelector('stm-diagram')!.renderer = renderer;
```

One renderer serves any number of elements. `sample/icons.ts` builds an `IconRegistry` from an Iconify JSON set.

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

## The controller

`element.controller` is an `StmDiagramController`:

| Member | What it does |
|---|---|
| `camera` | The `Camera` drawn now: the point `p` of the diagram's `viewBox` is at the pixel `scale · p + (offsetX, offsetY)` of the element's box |
| `diagramBounds` | The diagram's `viewBox` as a `ViewerRect`, or null before the first drawing |
| `fit()` | Fits the whole diagram, and fits again on each resize until the camera moves |
| `actualSize()` | Sets the scale to 1 about the middle of the element |
| `zoomTo(id)` | Fits the element of the drawing with that SVG `id`, and answers false when there is none |
| `zoomBy(factor, point?)` | Multiplies the scale about a pixel of the element's box, its middle when no point is given |
| `panBy(dx, dy)` | Moves the drawing by a distance in pixels |
| `idAt(point)` | The id of the topmost element of the drawing under a pixel of the element's box, or null |

`fit`, `actualSize` and `zoomTo` move over `CameraTransition.DefaultDuration`, or at once when the reader asks for
reduced motion, and their promises settle when the camera is there. The camera, its limits and the hit index are the
viewer kernel of `splash-the-musical/viewer`, which the Flutter viewer shares.

## Events

| Event | Detail |
|---|---|
| `stm-render` | `svg`, the SVG as the Worker wrote it, `diagnostics`, the warnings of the source, `animated` and `states`, a mockup's states |
| `stm-render-error` | `message` and `diagnostics`, the problems of a source that does not draw. The element keeps its last drawing and shows the message in its `error` part |

Each diagnostic has a `severity` of `error`, `warning` or `info`, a `message`, a 1-based `line` and `column`, 0 when
unknown, and a `code` or null.

## Styling

The element is a block 24rem high unless the page sets its height. Its parts are `canvas`, the SVG that fills it,
`camera`, the group the camera transforms, and `error`.

## Licence

MIT.
