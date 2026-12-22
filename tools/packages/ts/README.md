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

`renderSvg`, `render`, `renderDocument`, `parse`, `tryParse`, `write` and `expandAnimation` take a string, or a parsed
document, and optional options, and use `Mermaid.default_` unless they are given another `Mermaid`. `createMermaid`
builds one from the parts it is given, such as `MermaidOptions`, an `IIconProvider` or `Mockup.module`, and
`mermaidValue` turns what `JSON.parse` gives into the `MermaidValue` of a site config. A source that does not parse throws
`MermaidParseException`. The package also exports the public types of the .NET API, such as `RenderOptions`,
`MermaidDocument` and the documents of each diagram type.

The other members of those types are the transpiled .NET API. A method that .NET overloads is named by its parameter
types, as `renderSvgMermaidDocumentRenderOptionsCancellationToken`, a span of characters is a `Uint16Array` with an
offset and a length, and `Default` is `default_`. The subpaths `splash-the-musical/core` and
`splash-the-musical/layout` export every type of the core and of the layout project.

## Licence

MIT. `THIRD-PARTY-NOTICES.md` lists the code STM is derived from and the licence of each.
