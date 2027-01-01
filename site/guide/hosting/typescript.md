# Hosting in TypeScript

This page is TypeScript only. It covers the npm packages: `splash-the-musical`, the library, its use in a `Worker`,
the custom element `<stm-diagram>` of `splash-the-musical-viewer`, and the `stm` command of
`splash-the-musical-cli`.

## The package splash-the-musical

`splash-the-musical` is STM transpiled from C# to TypeScript by InauguralSwim. It is an ES module of ES2022 with no
dependency, and it needs no browser and no DOM. CI runs it on node 22. Each release is held to the SVGs that the .NET
package of the same version draws.

```bash
npm install splash-the-musical
```

`renderSvg`, `render`, `renderDocument`, `renderDocumentSvg`, `parse`, `tryParse`, `write` and `expandAnimation` take a
string, or a parsed document, then optional options and a `Mermaid`, and use `Mermaid.default_` when they are given
none. `createMermaid` builds a `Mermaid` of the parts it is given, as
[Extending STM](/guide/extending/#registering-an-extension) shows, and `mermaidValue` turns what `JSON.parse` gives into
the `MermaidValue` of a site config:

```ts
import { MermaidOptions, createMermaid, mermaidValue, renderSvg } from 'splash-the-musical';

const options = new MermaidOptions();
options.siteConfig = mermaidValue(JSON.parse('{ "theme": "forest", "flowchart": { "curve": "linear" } }'));
const mermaid = createMermaid({ options });

const svg = renderSvg(source, undefined, mermaid);
```

`resolveStyles`, `resolveTypeStyles`, `lookPaint`, `textMetrics`, `mermaidIcon`, `timeSpanFromSeconds`,
`animationFrameAt` and `animationStateAt` stand in for the C# members that .NET overloads or that take a default, and
the package exports the `CancellationToken` and `TimeSpan` they and `ILayoutEngine` take. The package README lists them.

The package also exports the public types of the .NET API, such as `RenderOptions` and the documents of each diagram
type, with the members C# gives them. Another method that .NET overloads is named by its parameter types, as
`renderSvgMermaidDocumentRenderOptionsCancellationToken`. A span of characters is a `Uint16Array` with an offset and a
length, and a member named by a keyword takes a trailing underscore, as `Mermaid.default_`. The subpaths
`splash-the-musical/core` and `splash-the-musical/layout` export every type of the core and of the layout project, and
`splash-the-musical/viewer` the viewers' shared kernel.

## Rendering in a worker

A large diagram can take longer to lay out than a frame, so a page renders it in a `Worker` and keeps its main thread
free. A worker module imports the package and posts back the SVG:

```ts
// render-worker.ts
import { renderSvg } from 'splash-the-musical';

self.addEventListener('message', (event: MessageEvent<string>) => {
  try {
    self.postMessage({ svg: renderSvg(event.data) });
  } catch (error) {
    self.postMessage({ error: String(error) });
  }
});
```

```ts
const worker = new Worker(new URL('./render-worker.js', import.meta.url), { type: 'module' });
worker.addEventListener('message', (event: MessageEvent<{ svg?: string; error?: string }>) => {
  const diagram = document.querySelector('#diagram')!;
  diagram.innerHTML = event.data.svg ?? '';
});
worker.postMessage(source);
```

Vite and webpack bundle `new Worker(new URL(...), { type: 'module' })` as a worker of its own. A `Mermaid` and its
extensions stay in the worker, because an object of a class does not cross `postMessage`. `<stm-diagram>` below does
this for the page.

## The element stm-diagram

`<stm-diagram>` of the npm package `splash-the-musical-viewer` draws a Mermaid or mockup source in a web page. The
reader pans, zooms and fits it. It plays an `animation:` block, flips a mockup's states, draws the host's icons and
opens and closes a flowchart's groups. It renders in a `Worker` with `splash-the-musical`, so the page needs no .NET
and no server. It is an alpha.

```bash
npm install splash-the-musical-viewer
```

The sample check type-checks a block against `splash-the-musical` alone, so the blocks of the viewer below are not
compiled:

```ts no-compile
import 'splash-the-musical-viewer';
```

```html
<stm-diagram look="calm">
  flowchart LR
    A[Order placed] --> B{In stock?}
    B -->|yes| C[Ship]
</stm-diagram>
```

The element takes its source from its `source` property, else its `source` attribute, else its text content less the
indent its lines share. Its attributes `look`, `state`, `all-states`, `ending`, `autoplay` and `collapsible` choose
what it draws. It draws the diagram and nothing else, so the buttons and captions are the host's, built on
`element.controller` and the element's events:

```ts no-compile
const diagram = document.querySelector('stm-diagram')!;
const { controller } = diagram;
playButton.onclick = () => controller.toggle();
fitButton.onclick = () => controller.fit();
diagram.addEventListener('stm-animationchange', () => {
  caption.textContent = controller.animation?.caption ?? '';
});
```

### Icons

An `IIconProvider` cannot cross `postMessage`, but an Iconify JSON icon set can. `stmIcons` takes sets the page has
and loaders the host writes, and the element's `icons` attribute is a URL it fetches for each prefix a diagram names:

```ts no-compile
import { stmIcons } from 'splash-the-musical-viewer';
import { bundledIcons } from 'splash-the-musical-icons/browser';
import brand from './brand-icons.json';

stmIcons.add(brand);
stmIcons.use(bundledIcons);
```

A host that wants its own `IIconProvider`, layout engines or diagram types writes a worker module that calls
`serveRenders` of `splash-the-musical-viewer/worker` with them, and gives each element a `StmRenderer` of that worker:

```ts no-compile
// my-worker.ts
import { Mockup } from 'splash-the-musical';
import { serveRenders } from 'splash-the-musical-viewer/worker';
import { myIconRegistry } from './my-icons.ts';

serveRenders({ icons: myIconRegistry, modules: [Mockup.module] });
```

### Schema types that a host adds

The package's own worker does not draw [Avro](/guide/schema-documents#avro),
[GraphQL](/guide/schema-documents#graphql), [Protobuf](/guide/schema-documents#protobuf) and
[XML](/guide/schema-documents#xml-schema) schemas and
[SQL](/guide/schema-documents#sql) files, so that a page without one does not load the code. A page that has
one writes a worker module that adds the module of the type, or `all` for every type of
that subpath:

```ts no-compile
// schema-worker.ts
import { avro, graphQL, protobuf, sql, xsd, wsdl } from 'splash-the-musical/schema-modules';
import { serveRenders } from 'splash-the-musical-viewer/worker';

serveRenders({ modules: [avro, graphQL, protobuf, sql, xsd, wsdl] });
```

```ts no-compile
import { StmRenderer } from 'splash-the-musical-viewer';

const renderer = new StmRenderer(new Worker(new URL('./schema-worker.js', import.meta.url), { type: 'module' }));
document.querySelector('stm-diagram')!.renderer = renderer;
```

A click on a row of a schema then opens its level, as in an OpenAPI spec. Without the module, the `stm-render-error` event carries an
error that names the module to add.

The element's
[README](https://github.com/ipjohnson/SplashTheMusical/blob/main/viewers/web/README.md) is its reference: every
attribute, the controller, the events, the input and the styling. The site's live diagrams, such as those of
[Looks](/guide/looks), are `<stm-diagram>`.

## The npm stm

The npm package `splash-the-musical-cli` is the `stm` command in node. It runs the command of .NET's `stm`, so it
takes the same options and gives the same output, messages, exit codes and files. It draws PNGs with resvg and carries
no font:

```bash
npx splash-the-musical-cli render diagram.mmd -o diagram.svg
```

[The `stm` command](/guide/cli) describes its commands.
