# splash-the-musical-mermaid

STM's mockup diagram type for mermaid.js. A host registers it with one call, and a `mockup` block in a `mermaid`
fence draws the SVG that [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM) draws of it in .NET.
[docs/mockup.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md) describes the language.

The package is not on npm yet. `tools/mermaid-mockup/build.sh` writes its tarball to `.artifacts/mermaid-mockup/npm`.

## Register it

```js
import mermaid from 'mermaid';
import mockup from 'splash-the-musical-mermaid';

await mermaid.registerExternalDiagrams([mockup]);
mermaid.initialize({ startOnLoad: true });
```

Then a fence such as this one draws a screen:

````markdown
```mermaid
mockup
canvas: { width: 360 }
body:
  - .toolbar:
      - h3: Plans
      - button.primary: New plan
  - p: No plans yet.
```
````

The package's entry holds only the keyword's detector. mermaid.js loads the rest, with the package
`splash-the-musical` it depends on, the first time it draws a mockup. esbuild writes that part as a chunk of 4.7 MB,
1.2 MB gzipped.

## What it draws

The renderer hands STM the text mermaid.js gives it, the front matter's `title`, and the config mermaid.js merged from
`initialize`, the front matter and the directives as STM's site config. STM measures text with its own width tables, so
the SVG does not depend on the browser's fonts. The svg element mermaid.js made is replaced by STM's. A warning of STM,
such as a text its box cuts, goes to mermaid.js's log, and a source STM refuses throws STM's message, which mermaid.js
draws as its error diagram.

mermaid.js hands a diagram no other key of the front matter, so a mockup's `animation:` block does not play and the
mockup draws as it does without one. [In mermaid.js](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md#in-mermaidjs)
lists what differs from a render by STM.

## Licence

MIT.
