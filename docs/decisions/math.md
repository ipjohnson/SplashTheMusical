# Decision: math in labels

Status: decided on 2026-12-10. The owner chose option E, the recommendation below. #691 tracks the work and lists its
issues. This was open decision 4 of [the parity plan](../mermaid-parity-plan.md#11-open-decisions). The spike was #63.
It was measured on 2026-12-08 against mermaid 12.3.0 and the KaTeX 0.18.10 that `tools/oracle/package-lock.json` pins.

The recommendation is option E: a typesetter of STM's own in a separate package. It ports KaTeX's path from TeX to
MathML for the commands mermaid users write, lays the MathML out by MathML Core's rules, and draws SVG text. It is built
in three stages. The first stage covers all the MathML of the two corpus cases that score under 0.5.

## What mermaid.js does

mermaid.js treats every `$$...$$` span in a label as TeX. `renderKatexUnsanitized` in
`packages/mermaid/src/diagrams/common/common.ts` picks one of three outputs:

| Environment | Output |
|---|---|
| `window.MathMLElement` exists, or `legacyMathML` or `forceLegacyMathML` is set | KaTeX's `renderToString` with `displayMode: true`. The output is `mathml`, or `htmlAndMathml` when `forceLegacyMathML` is set or MathML is missing and `legacyMathML` is set |
| No MathML and neither option set | Each span becomes the text `MathML is unsupported in this environment.` |
| The `@mermaid-js/tiny` build | Each span becomes `Katex is not supported in @mermaid-js/tiny. Please use the full mermaid library.` |

Two paths reach it. The shared node shapes call `labelHelper` in `rendering-util/rendering-elements/shapes/util.ts`,
which turns HTML labels on when the label has `$$`. `createText`'s `addHtmlSpan` then puts KaTeX's output in a
`foreignObject`. Block, C4, class, ER, flowchart, kanban, mindmap, requirement, state, swimlanes and usecase import those
shapes. Sequence has its own `drawKatex` and measures messages with `calculateMathMLDimensions`. mermaid's docs page
`docs/config/math.md` names only flowchart and sequence as supported.

### What the oracle draws

The oracle's Chromium has MathML, so mermaid.js writes KaTeX's MathML into a `foreignObject` and Chromium lays it out
with its own MathML Core engine. KaTeX's HTML layout and its fonts play no part.

The oracle's page style sets `font-family: "Liberation Sans" !important` on every element, and that includes `<math>`.
Chromium therefore lays math out in a font without an OpenType `MATH` table. The raster of
`e2e-katex-pr-check-1-should-render-a-complex-katex-flowchart-no-htmllabels` shows what follows from that:

- `\big` to `\Bigg` delimiters stay at text size.
- The `cases` and `bmatrix` tables are drawn on one line.
- `\phase` draws its content without the angle.
- Glyphs that Liberation Sans lacks come from macOS system fonts. A single-letter `mi` without `mathvariant` is in
  this group, because MathML Core maps it to its mathematical italic code point. The `font` lines of the boxes files name
  STIX Two Math, Apple Symbols and 蘋方-簡 (PingFang SC).

The L1 label fact is the text content of KaTeX's MathML, for example `αβγδϵζηθικλμνξοπρστυϕχψω` for
`$$\alpha\beta...\omega$$`.

## The corpus

| Type | Cases with `$$` | Cases |
|---|---:|---:|
| flowchart | 4 | 939 |
| sequence | 0 | 432 |
| every other type | 0 | 3,735 |

The four are mermaid's e2e cases `katex/pr-check/1` to `4`. `docs/config/math.md` has one more flowchart and one
sequence example, which the corpus does not take, because `tools/corpus/corpus.mjs` reads only `docs/syntax`. No
corpus case sets `legacyMathML` or `forceLegacyMathML`.

| Case | L4 as STM draws | L4 from ELK's layout | Ledger |
|---|---:|---:|---|
| `e2e-katex-pr-check-1-should-render-a-complex-katex-flowchart-no-htmllabels` | 0.5443 | 0.4811 | `bug #691`, L1 and L3 |
| `e2e-katex-pr-check-2-should-render-a-katex-flowchart-containing-the-greek-alphabet` | 0.1114 | 0.1632 | `bug #691`, L1 and L3 |
| `e2e-katex-pr-check-3-should-render-a-katex-flowchart-containing-set-theory-symbols` | 0.2058 | 0.2329 | `bug #691`, L1 and L3 |
| `e2e-katex-pr-check-4-should-render-consecutive-latex-equations-separated-by-text` | 0.6262 | 0.6381 | `bug #691`, L1 and L3 |

The scores are those #63 records. Today STM draws the TeX source, `$$` included, as SVG text in the label font. It also
reads the `\n` of `\nu` as a line break, so case 2's first label wraps after `\mu`.

The 18 formulas of the four cases use 127 distinct commands. Their MathML in the oracle's SVG uses 17 elements:
`math`, `mrow`, `mi`, `mo`, `mn`, `mtext`, `mstyle`, `msub`, `msup`, `msubsup`, `mover`, `mfrac`, `msqrt`, `mtable`,
`mtr`, `mtd` and `menclose`. Cases 2 and 3 use only `math`, `mrow`, `mi`, `mo` and `mtext`. The labels of the four
cases need 190 code points with the italic forms. Liberation Sans has 98 of them, and STIX Two Math has the other 92.

## Options

Sizes of the native AOT build were measured on osx-arm64 with the .NET 10.0.403 SDK, against a console program of
1,102,744 bytes that prints one line.

### A. Draw the source text

This is what STM does today. The ledger entries move to `out-of-scope`, and STM should stop reading `\n` inside
`$$...$$` as a line break.

- Size and AOT: nothing new.
- Parity: L1 and L3 differ in every math case. L4 stays where the table above has it, from 0.11 to 0.63.
- The reader sees TeX source.

### B. Leave math out

STM drops each `$$...$$` span from the label.

- Size and AOT: nothing new.
- Parity: L1 and L3 differ. L4 is not measured. A label that is only math draws an empty shape, which scores no better
  than A where mermaid.js draws a long formula.
- The reader loses the formula with no sign that it was there.

### C. mermaid.js's message without MathML

STM replaces each span with `MathML is unsupported in this environment.`, as mermaid.js does without MathML and
without `legacyMathML`.

- Size and AOT: one string.
- Parity: exact for mermaid.js in an environment without `MathMLElement`, such as jsdom. The oracle's Chromium has
  MathML, as have current Chrome, Firefox, Safari and mermaid-cli's puppeteer, so no corpus case matches. Holding it
  would need a second oracle run with `MathMLElement` removed.
- The reader loses the formula.

### D. A .NET typesetter package

Of the .NET libraries found, CSharpMath is the one that typesets TeX and hands out glyph outlines an SVG writer can
take. It is MIT licensed and targets `netstandard2.0`. Its last stable release is 0.5.1 of May 2021, and 1.0.0-pre.2
came out in August 2026. XamlMath.Shared 2.1.0, MIT and 296 KB, has a parser and TeX metrics but no fonts and no drawing,
which WpfMath and AvaloniaMath supply for their UI frameworks. It would need the same glyph and drawing work as
option E, so it was not measured further.

A scratch program drew 11 corpus formulas through an `ICanvas` that writes SVG paths. Its code and output are in the
spike's run folder, not in the repository.

| | 0.5.1 | 1.0.0-pre.2 |
|---|---:|---:|
| `CSharpMath.dll` | 185,344 B | 242,176 B |
| `CSharpMath.Rendering.dll`, which embeds Latin Modern Math and two more fonts | 1,574,912 B | 1,798,144 B |
| Native AOT program | 3,354,912 B | 3,371,504 B |
| Added to the native program | 2,252,168 B | 2,268,760 B |
| Trim and AOT warnings | none | none |

Both versions refuse 6 of the 11 formulas: `\relax`, `\Bigg`, `\Alpha`, `\empty`, `\overbrace` and `\phase` are
unknown commands. The five they draw at font size 16, as SVG paths:

| Formula | Width x height | SVG |
|---|---|---:|
| Lowercase Greek alphabet | 269.7 x 19.8 | 22,617 B |
| `x = \begin{cases}...\end{cases}` | 109.8 x 38.4 | 8,190 B |
| `x(t)=c_1\begin{bmatrix}...\end{bmatrix}e^{2t}` | 246.3 x 33.5 | 17,538 B |
| `\tilde{x}(t)` | 36.5 x 21.3 | 3,550 B |
| The continued fraction of case 1 | 126.2 x 81.9 | 15,592 B |

Under 0.5.1, JIT and native AOT wrote the same files.

- Size and AOT: about 2.25 MB more in a native program. The core may not depend on it, so it has to be a separate
  package with a hook in the core.
- Parity: the output is TeX's layout in Latin Modern Math, a serif face with stretched delimiters and stacked tables.
  The oracle draws Chromium's MathML layout in Liberation Sans. L3 sizes and L4 glyphs differ from the oracle in every
  case, and the six refused formulas still need option A. L1 needs KaTeX's MathML text, which CSharpMath does not
  produce, so the symbol table of option E is needed on top.
- Labels become paths, which a reader cannot select or search, and each formula adds 4 to 23 KB to the SVG.

### E. A typesetter of STM's own

STM ports KaTeX's path from TeX to MathML for the commands it supports, lays the MathML out by the MathML Core rules
Chromium follows for a font without a `MATH` table, and writes SVG text. KaTeX is MIT licensed, and the port keeps its
order of operations, as the rules for ports in `AGENTS.md` ask.

KaTeX 0.18.10 has about 15,300 lines of code in `src`. The port needs the parts that end in MathML:

| Part | KaTeX lines | Port for the corpus's commands |
|---|---:|---|
| Lexer, macro expander, parser and parse nodes | 2,342 | All of it, without regex |
| `symbols.ts` and `macros.ts` | 1,778 | Generated by a `mise` task from the pinned KaTeX, as tables |
| `buildMathML.ts` and `mathMLTree.ts` | 526 | All of it |
| `functions` and `environments` | 5,296, with their HTML builders | The MathML builders of about 15 of the 47 files in `functions` |
| `buildHTML.ts`, `fontMetricsData.js` and the rest of the HTML side | 5,500 | None |

The layout of the 17 elements is new code. Glyph widths come from the measurer's tables, with STIX Two Math added
for the glyphs Liberation Sans lacks. STIX Two Math is under the SIL Open Font License 1.1, as Liberation Sans is.

The estimate is 6,000 to 9,000 lines of C# and generated tables. At Mermaider's ratio of 1.6 MB of assembly for
37,000 lines, that is 0.25 to 0.4 MB of assembly. The native size was not measured. Drawing paths instead of text would
add about 22 KB of outlines for the 98 Liberation Sans glyphs and 28 KB for the 92 STIX Two Math glyphs the corpus
needs, and 188 KB for STIX Two Math's Greek, letterlike, arrow, operator and math italic blocks. Text needs none of it.

- Size and AOT: no dependency, no regex, no reflection. It can live in the core or in a package of its own.
- Parity: L1 is exact where the port is, because the label text is the MathML's text. L3 and L4 follow how closely the
  layout reproduces Chromium's. The L4 page draws STM's SVG text through the same Chromium font fallback as the
  oracle's MathML, so the glyphs match wherever the positions do.
- The reader sees the formula as the oracle's Chromium draws it, which is plainer than KaTeX's own look.
- Risk: the reference depends on macOS's fallback fonts. Bundling STIX Two Math in `tools/oracle/fonts` and naming it
  after Liberation Sans would remove that dependency, but it changes the oracle's output for every case whose text
  falls back today.

The stages:

1. The parser, the symbol tables and the MathML builders of the corpus's commands, with `math`, `mrow`, `mi`, `mo`,
   `mn`, `mtext`, `mstyle` and `mathvariant` laid out in a line. Cases 2 and 3 use nothing else. The label text of
   all four cases comes from the MathML, so their L1 labels can hold from this stage.
2. `msub`, `msup`, `msubsup`, `mover`, `munder`, `mfrac` and `msqrt`. Case 4 and most of case 1.
3. `mtable` and its environments, `menclose`, and the `minsize` and `maxsize` of delimiters. The rest of case 1.

## Recommendation

Option E, in a package of its own named `SplashTheMusical.Math`, which a host registers with an extension method as
`AddSugiyamaLayout` registers the layout `sugiyama`. Without the package the core keeps option A and stops reading `\n`
inside `$$...$$` as a line break.

The reasons:

- Only E can reach L1, L3 and L4 parity, because the oracle's picture is Chromium's MathML layout and no package
  reproduces it. D costs 2.25 MB, refuses 6 of 11 corpus formulas, and draws another typeface.
- As STM draws them, cases 2 and 3 score under 0.5. Stage 1, the smallest part of the work, covers all of their MathML.
  Their L4 after stage 1 is not measured.
- A package keeps the KaTeX tables out of hosts that draw no math, and the core's hook is the same kind of seam as
  `ILayoutEngine`.

With the decision, the four ledger entries moved from `bug #63` to `bug #691`. So did the entries of
`requirement/gh-jaemk-sirene-1`, whose invalid math STM accepts and mermaid.js refuses.
