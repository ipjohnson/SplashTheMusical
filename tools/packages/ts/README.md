# splash-the-musical

Mermaid diagrams in JavaScript and TypeScript, drawn the way mermaid.js draws them, with no browser and no DOM.

This package is [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM), the .NET library, transpiled
to TypeScript by [InauguralSwim](https://github.com/ipjohnson/InauguralSwim). It parses Mermaid text into a typed
model, writes the model back as Mermaid text, and renders it to SVG. Each release is held to the SVGs that the .NET
package of the same version draws. Its API can change before 1.0.

## Install

```bash
npm install splash-the-musical
```

The package is an ES module of ES2022 with no dependency. CI runs it on node 22.

## Render

```ts
import { renderSvg } from 'splash-the-musical';

const svg = renderSvg(`
flowchart TD
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
`);
```

`renderSvg`, `render`, `renderDocument`, `renderDocumentSvg`, `parse`, `tryParse`, `write` and `expandAnimation` take a
string, or a parsed document, and optional options, and use `Mermaid.default_` unless they are given another `Mermaid`.
`resolveStyles` and `resolveTypeStyles` do the same for the styles of a document or of a diagram type, which
`RenderOptions.styles` takes. `createMermaid` builds a `Mermaid` from the parts it is given, such as `MermaidOptions`, an
`IIconProvider` or `Mockup.module`, and `mermaidValue` turns what `JSON.parse` gives into the `MermaidValue` of a site
config. A source that does not parse throws `MermaidParseException`.

`splash-the-musical/schema-modules` exports the modules of the diagram types that `Mermaid.default_` does not have, each
by its name, and `all`. A bundler leaves out those a page does not import:

```ts
import { createMermaid, renderSvg } from 'splash-the-musical';
import { avro } from 'splash-the-musical/schema-modules';

const source = `avro
{ "type": "record", "name": "Order", "fields": [{ "name": "id", "type": "string" }] }
`;
const svg = renderSvg(source, undefined, createMermaid({ modules: [avro] }));
```

`graphQL` of the same subpath draws a GraphQL schema after the line `graphql`, and `protobuf` a `.proto` file after the
line `protobuf`. `sql` draws the `CREATE TABLE` statements of a SQL file as an ER diagram after the line `sql`.
`xsd` draws an XML Schema after the line `xsd`, and `wsdl` a WSDL 1.1 document after the line `wsdl`.

`lookPaint(fill, stroke)`, `textMetrics(width, ascent, descent)` and `mermaidIcon(body, { width, height })` make the
values a look, an `ITextMeasurer` and an `IIconProvider` give. `timeSpanFromSeconds` makes the `TimeSpan` of
`ResourceLimits.renderDeadline`, and `animationFrameAt` and `animationStateAt` give an `AnimatedSvg` at a time in
seconds. The package also exports `CancellationToken`, which an `ILayoutEngine` takes, `TimeSpan`, and the public types of
the .NET API, such as `RenderOptions`, `MermaidDocument` and the documents of each diagram type.

The other members of those types are the transpiled .NET API. A method that .NET overloads is named by its parameter
types, as `renderSvgMermaidDocumentRenderOptionsCancellationToken`, a span of characters is a `Uint16Array` with an
offset and a length, and `Default` is `default_`. The subpaths `splash-the-musical/core` and
`splash-the-musical/layout` export every type of the core and of the layout project.

## Licence

MIT. `THIRD-PARTY-NOTICES.md` lists the code STM is derived from and the licence of each.
