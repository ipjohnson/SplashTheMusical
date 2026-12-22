# splash-the-musical-editor

An editor of Mermaid and mockup source on [CodeMirror 6](https://codemirror.net/), for a page that shows the diagram
beside it with `<stm-diagram>` of `splash-the-musical-viewer`. It colours the source with the source classifier of
[SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM), underlines each problem a render reports over
its extent, and gives the diagram the source as the reader types. The classifier is one C# class, `SourceClassifier`,
that InauguralSwim transpiles into `splash-the-musical` and `splash_the_musical`, so the Flutter viewer's editor of
ipjohnson/SplashTheMusical#1018 will colour a source as this one does. It is an alpha, and it is not published yet.

## What it adds to a page

The editor of `stmEditor`, paired with an `<stm-diagram>`, adds 114.6 KB gzipped to a page, and 355.8 KB minified.
esbuild 0.28.2 measured it on 2026-12-22, at version 0.5.0, bundling a page that calls `stmEditor` with a diagram,
minified for es2022, and gzip at level 9:

| Bundle | Minified | Gzipped |
|---|---:|---:|
| The page, whole | 355.8 KB | 114.6 KB |
| Without splash-the-musical | 323.5 KB | 105.2 KB |
| Without splash-the-musical, CodeMirror and Lezer | 6.5 KB | 2.7 KB |

So CodeMirror and Lezer are 102.5 KB of it gzipped, the classifier and the parts of `splash-the-musical` it uses 9.4 KB,
and the package's own code 2.7 KB. Of the minified bytes, `@codemirror/view` is 185.2 KB, `@codemirror/state` 45.9 KB,
`splash-the-musical` 32.4 KB, `@codemirror/commands` 22.7 KB, `@lezer/common` 20.2 KB, `@codemirror/language` 16.6 KB,
`@codemirror/lint` 13.6 KB, `@lezer/highlight` 6.9 KB and the package 5.4 KB.

A page that already has `<stm-diagram>` shares almost none of it: on the same day the page of
`import 'splash-the-musical-viewer'` was 13.9 KB gzipped, and 128.3 KB with the editor beside it, 114.4 KB more. The
renderer itself runs in the viewer's `Worker` and is not in either bundle.

`viewers/editor-web/build.sh` measures the first table again and writes it to `.artifacts/editor-web/size.md`.

## Use

```ts
import 'splash-the-musical-viewer';
import { stmEditor } from 'splash-the-musical-editor';

const diagram = document.querySelector('stm-diagram')!;
const view = stmEditor({ parent: document.querySelector('#editor')!, diagram });
```

`stmEditor` puts an `EditorView` in `parent` with the extensions of `stmSetup`: line numbers, undo, the default keys
with Tab to indent, the lint gutter, STM's language and the light theme, or the dark one with `dark: true`. Its source
is `doc`, else the diagram's source. `delay` is the milliseconds between the last edit and the diagram's new source,
250 when left out, and `extensions` adds the host's own.

A host that builds its own editor takes the parts it wants:

```ts
import { EditorView, basicSetup } from 'codemirror';
import { stm, stmDarkTheme, stmDiagramSync } from 'splash-the-musical-editor';

new EditorView({
  parent,
  doc: source,
  extensions: [basicSetup, stm(), stmDarkTheme, stmDiagramSync(diagram, { delay: 300 })],
});
```

| Export | What it is |
|---|---|
| `stm()`, `stmLanguage` | STM's language. Its parser runs `SourceClassifier.classify` on the document, and its line comment is `%%` |
| `stmTags`, `stmTagOf(kind)` | The highlight tag of each kind, by its name or its `SourceKind` |
| `stmLightTheme`, `stmDarkTheme` | The editor's colours and a colour for each kind |
| `stmLightHighlightStyle`, `stmDarkHighlightStyle` | The colours of each kind alone, for a host with its own editor theme |
| `stmDiagramSync(diagram, options)` | Keeps an `<stm-diagram>` in step with the editor |
| `StmDiagramSync` | The class behind `stmDiagramSync`, over any host with a `state` and a `dispatch` |
| `stmLintDiagnostics(doc, diagnostics)` | CodeMirror's diagnostics of STM's |
| `stmLinter(check)`, `stmLintSource(check)` | A linter of a check the host runs, for an editor with no diagram beside it |
| `diagnosticRange`, `kindName`, `severityName` | What any editor needs, also in the subpath `splash-the-musical-editor/source` |

## The pairing

`stmDiagramSync` gives the diagram the editor's source when the editor starts, and again `delay` milliseconds after
the last of a run of edits. So the diagram takes its source from the editor alone. Each `stm-render` and
`stm-render-error` of the diagram sets the editor's marks to the event's diagnostics:

- Each mark covers the diagnostic's `length` from its `line` and `column`, and is a point when the length is 0.
- A diagnostic with no line marks the start of the source, and a line or a column past the end is held to the end of
  the source or of its line.
- The marks are over the source the diagram drew, mapped through the edits the reader made since.
- A failure with no diagnostics marks its message at the start of the source.
- A render without diagnostics clears the marks.
- An event of a source the host gave the diagram itself marks nothing.

The element drops a render that a newer source overtakes, so each event is of the source it holds.

## Colours

Each kind of the classifier has a tag of its own in `stmTags`, derived from a standard tag of `@lezer/highlight`. So a
highlight style written for other languages colours STM source too, and `stmLightHighlightStyle` and
`stmDarkHighlightStyle` tell apart the kinds that share a standard tag.

| Kind | Standard tag |
|---|---|
| `front-matter-key` | `attributeName` |
| `front-matter-value` | `attributeValue` |
| `directive` | `meta` |
| `comment` | `comment` |
| `diagram-type` | `definitionKeyword` |
| `keyword` | `keyword` |
| `id` | `variableName` |
| `class-name` | `className` |
| `property` | `propertyName` |
| `text` | `content` |
| `string` | `string` |
| `number` | `number` |
| `operator` | `operator` |
| `punctuation` | `punctuation` |

The language's parser classifies the whole document on each change. The classifier reads the source once and runs no
parser of STM's.

## Another editor

A host with another editor, such as Monaco, uses the classifier and the diagnostics itself.
`SourceClassifier.classify` of `splash-the-musical` gives the spans of a source, each a `kind`, a `start` and a `length`
in UTF-16 code units, which are a JavaScript string's offsets. `kindName` names each kind. `diagnosticRange` gives the
offsets a diagnostic is about, by the rules of the pairing. The subpath `splash-the-musical-editor/source` imports no
CodeMirror.

```ts
import * as monaco from 'monaco-editor';
import { SourceClassifier } from 'splash-the-musical';
import { diagnosticRange, kindName, severityName } from 'splash-the-musical-editor/source';

const diagram = document.querySelector('stm-diagram')!;
const editor = monaco.editor.create(container, { value: diagram.source, language: 'plaintext' });
const model = editor.getModel()!;
const colours = editor.createDecorationsCollection();
const at = (offset: number) => model.getPositionAt(offset);

function colour() {
  colours.set(
    SourceClassifier.classify(model.getValue()).map((span) => ({
      range: monaco.Range.fromPositions(at(span.start), at(span.start + span.length)),
      options: { inlineClassName: `stm-${kindName(span.kind)}` },
    })),
  );
}

let timer: ReturnType<typeof setTimeout> | undefined;
model.onDidChangeContent(() => {
  colour();
  clearTimeout(timer);
  timer = setTimeout(() => (diagram.source = model.getValue()), 250);
});
colour();

const severities = { error: monaco.MarkerSeverity.Error, warning: monaco.MarkerSeverity.Warning, info: monaco.MarkerSeverity.Info };
function mark(event: Event) {
  const source = model.getValue();
  if (diagram.source !== source) return; // the reader typed since, and the next render marks it
  const { diagnostics } = (event as CustomEvent).detail;
  monaco.editor.setModelMarkers(model, 'stm', diagnostics.map((d) => {
    const { from, to } = diagnosticRange(source, d);
    const [start, end] = [at(from), at(to)];
    return {
      startLineNumber: start.lineNumber, startColumn: start.column,
      endLineNumber: end.lineNumber, endColumn: end.column,
      message: d.message, severity: severities[severityName(d.severity)],
    };
  }));
}
diagram.addEventListener('stm-render', mark);
diagram.addEventListener('stm-render-error', mark);
```

The page's stylesheet colours the classes, such as `.stm-keyword { color: #cf222e; }`. A host with no diagram gives
the editor the diagnostics of `tryParse` of `splash-the-musical`, which are `MermaidDiagnostic`s with a numeric
severity that `severityName` names.

## Versions

The package pins its CodeMirror and Lezer packages. A host that uses CodeMirror itself installs the same versions,
because two copies of `@codemirror/state` in one page break the extensions of each.

## Building

`viewers/editor-web/build.sh` builds the package over the tarball of `splash-the-musical` that `mise run transpiled`
writes, packs it to `.artifacts/editor-web/npm`, installs it in a host project and measures it there.
`viewers/editor-web/test.sh`, which `mise run editor-web` runs, runs the tests in that host with node: the language
against `SourceClassifier.classify`, the lint marks, and the pairing with a fake `<stm-diagram>`.

## Licence

MIT. CodeMirror and Lezer are MIT, and npm installs them beside the package, which holds none of their code.
