# Third-party notices

SplashTheMusical includes code and data derived from the following projects.

## Mermaider

Parts of the parsers, layout engines, renderers and tests come from [nullean/mermaider](https://github.com/nullean/mermaider).
`tools/oracle/facts.mjs` and `tools/oracle/extract.mjs` start from its `scripts/mjs-facts.mjs`.
`tools/corpus/corpus.mjs` is a port of its `scripts/mermaid-docs-corpus.py` and `scripts/mermaid-test-corpus.py`. The
`corpus/*/mermaider-*.mmd` cases are its hand-written cases, gallery examples and spec test sources.
`tests/SplashTheMusical.Conformance/OverlapLint.cs` is a port of `tests/Mermaider.Tests/Snapshots/LayoutSkeleton/OverlapLint.cs`
in the [ipjohnson/mermaider](https://github.com/ipjohnson/mermaider) fork.
`src/SplashTheMusical/ResourceLimits.cs`, `src/SplashTheMusical/MermaidResourceLimitException.cs` and
`src/SplashTheMusical/Parsing/ResourceGuard.cs` take their limits, defaults and checks from its `Models/ResourceLimits.cs`,
`MermaidResourceLimitException.cs` and `Rendering/ResourceGuard.cs`.
`src/SplashTheMusical/SvgSanitizer.cs` and `src/SplashTheMusical/Rendering/SvgValues.cs` are a port of `SvgSanitizer.cs`,
`SvgValueAllowlist.cs` and `MermaidSvgException.cs` in the ipjohnson/mermaider fork, and
`tests/SplashTheMusical.Tests/Rendering/SvgSanitizerTests.cs` and `SvgSanitizerFuzzTests.cs` port its tests of them.
The 15 colour palettes of `src/SplashTheMusical/Looks/ColorSchemeLook.cs` are the `Bg`, `Fg`, `Accent`, `Muted` and
computed `Line` colours of `Themes.BuiltIn` in `src/Mermaider/Theming/Themes.cs` of the ipjohnson/mermaider fork, and
`src/SplashTheMusical/Looks/SchemePalette.cs` takes the green, the red and the 12 series colours of its
`Rendering/CategoricalPalette.cs`, its brightening of them on a dark background and the inputs of `DiagramColors`.

```
MIT License

Copyright (c) 2025 Nullean

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Third-party corpus cases

The `corpus/*/gh-*.mmd` and `corpus/*/ms-*.mmd` cases are Mermaid diagrams copied from public GitHub repositories.
`corpus/third-party.tsv` names the repository, commit, path, SPDX licence and URL of each case. Each case is under the
licence of its repository: MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause, ISC, Unlicense, CC0-1.0, CC-BY-4.0 or a public
domain dedication. The licence file of each repository, with its copyright notice, is in
`corpus/third-party/<owner>/<repository>`, beside the `NOTICE` file of an Apache-2.0 repository that has one. The
attribution a CC-BY-4.0 case requires is its row of `corpus/third-party.tsv`, which names its source and its licence.
The cases are copied unchanged except for line ends, trailing spaces and indentation.

## Liberation fonts

`tools/oracle/fonts` holds the four Liberation Sans 2.1.5 faces and the four Liberation Mono 2.1.5 faces from
[liberationfonts/liberation-fonts](https://github.com/liberationfonts/liberation-fonts). They are under the SIL Open
Font License 1.1, whose full text is in `tools/oracle/fonts/LICENSE`. The advance widths and kerning in
`src/SplashTheMusical/Text/Generated/FontTables.g.cs` are generated from them. The documentation site serves the four
Liberation Sans faces with that license file, for its playground page. The `stm` command embeds the regular and bold
Liberation Sans faces unchanged, to draw the text of the PNGs it writes. The tests of the Flutter viewer
`viewers/flutter` read the four Liberation Sans faces, and `viewers/flutter/tool/prepare-example.sh` copies them with
that license file into its example app, which commits neither. The command is not a package, and the viewer package
holds no font, so no package STM publishes carries the fonts.

```
Digitized data copyright (c) 2010 Google Corporation
	with Reserved Font Arimo, Tinos and Cousine.
Copyright (c) 2012 Red Hat, Inc.
	with Reserved Font Name Liberation.
```

## khroma

`src/SplashTheMusical/Themes/Khroma.cs` is a port of the parsing, formatting and `adjust`, `darken`, `lighten`,
`invert`, `isDark`, `rgba` and `mix` functions of [fabiospampinato/khroma](https://github.com/fabiospampinato/khroma)
2.1.0, with its table of colour keywords.

```
The MIT License (MIT)

Copyright (c) 2019-present Fabio Spampinato, Andrew Maney

Permission is hereby granted, free of charge, to any person obtaining a
copy of this software and associated documentation files (the "Software"),
to deal in the Software without restriction, including without limitation
the rights to use, copy, modify, merge, publish, distribute, sublicense,
and/or sell copies of the Software, and to permit persons to whom the
Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
DEALINGS IN THE SOFTWARE.
```

## stylis

`CssText.AppendStylis` in `src/SplashTheMusical/Rendering/CssText.cs` follows the whitespace rules of
[thysultan/stylis](https://github.com/thysultan/stylis) 4, the CSS compiler mermaid uses, so STM writes the same text.

```
MIT License

Copyright (c) 2016-present Sultan Tarimo

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## dagre-d3-es

`src/SplashTheMusical.Layout/Dagre` is a port of the `src/dagre` and `src/graphlib` folders of
[tbo47/dagre-es](https://github.com/tbo47/dagre-es), published as dagre-d3-es 7.0.14, the version mermaid 12.3.0 uses.

```
Original dagre-d3 copyright: Copyright (c) 2013 Chris Pettitt
Original dagre copyright: Copyright (c) 2012-2014 Chris Pettitt
Original graphlib copyright: Copyright (c) 2012-2014 Chris Pettitt

Copyright (c) 2022-2024 Thibaut Lassalle, David Newell, Alois Klink, Sidharth Vinod and dagre-es contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

## d3-shape and d3-path

`src/SplashTheMusical.Layout/Paths/CurveWriter.cs` ports the line curves of [d3/d3-shape](https://github.com/d3/d3-shape)
3.2.1, and `PathWriter.cs` the path writer of [d3/d3-path](https://github.com/d3/d3-path) 3.1.1.
`src/SplashTheMusical/Diagrams/Pie/PieArc.cs` ports d3-shape's `pie` and `arc` and d3-path's `arc`.
`src/SplashTheMusical/Diagrams/Sankey/SankeyLayoutStep.cs` writes d3-sankey's `sankeyLinkHorizontal` as d3-shape
1.3.7's `linkHorizontal` and d3-path 1.0.9 write it, and holds the `schemeTableau10` colours of
[d3/d3-scale-chromatic](https://github.com/d3/d3-scale-chromatic) 3.1.1, which is under the same license.

```
Copyright 2010-2026 Mike Bostock (d3-shape)
Copyright 2015-2026 Mike Bostock (d3-path)

Permission to use, copy, modify, and/or distribute this software for any purpose
with or without fee is hereby granted, provided that the above copyright notice
and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND
FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS
OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER
TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF
THIS SOFTWARE.
```

## fdlibm

`src/SplashTheMusical.Layout` compiles `JsMath` from the source files of the package InauguralSwim.Portable, which
the InauguralSwim section lists. Its `JsMath.cs` ports fdlibm's `acos`, `atan`, `atan2`, `sin`, `cos`, `log`, `pow`,
their kernels, `__ieee754_rem_pio2` and `__kernel_rem_pio2` with its tables of 2/pi and pi/2, and
`JsMathAsinTanLog2.cs` ports `asin`, `tan` with `__kernel_tan`, `log10`, and FreeBSD msun's `log2` with `k_log1p`, as
V8's `src/base/ieee754.cc` has them. Its `JsMathChromium.cs` calls that `__kernel_rem_pio2`.

```
Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.

Developed at SunSoft, a Sun Microsystems, Inc. business.
Permission to use, copy, modify, and distribute this
software is freely granted, provided that this notice
is preserved.
```

## roughjs

`src/SplashTheMusical.Layout/Rough` ports [rough-stuff/rough](https://github.com/rough-stuff/rough) 4.6.6, the version
mermaid 12.3.0 uses: `Random` in `bin/math.js`, the options, op sets and stroke functions of `bin/renderer.js` with
their private helpers, `svgPath`, `solidFillPolygon`, and the line, rectangle, ellipse, circle, linear path, polygon,
arc, curve and path methods of `RoughGenerator` in `bin/generator.js` with their solid fills.

```
MIT License

Copyright (c) 2019 Preet Shihn

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Iconify utils

`MermaidIcon.Drawing` and the alias merging and name splitting in `src/SplashTheMusical/Icons` port `iconToSVG`,
`mergeIconData` and `stringToIcon` of [iconify/iconify](https://github.com/iconify/iconify)'s `@iconify/utils`, which
mermaid 12.3.0 uses. `IconPack.FromIconifyJson` reads its JSON icon set format.

```
MIT License

Copyright (c) 2021-PRESENT Vjacheslav Trushkin

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## js-sequence-diagrams

mermaid's `sequenceDiagram.jison`, which `src/SplashTheMusical/Diagrams/Sequence/SequenceLexer.cs` and
`SequenceParser.cs` port, is based on the jison grammar of [js-sequence-diagrams](https://bramp.github.io/js-sequence-diagrams/),
under the Simplified BSD license.

```
Copyright (c) 2012-2013 Andrew Brampton (bramp.net)
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.
2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR
ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND
ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## dayjs

`src/SplashTheMusical/Diagrams/Gantt/GanttDayjs.cs` ports the parts of [iamkun/dayjs](https://github.com/iamkun/dayjs)
1.11.23 that mermaid's gantt db calls: `format` and `add` of the core, the `en` locale, and the `customParseFormat`,
`advancedFormat` and `isoWeek` plugins.

```
MIT License

Copyright (c) 2018-present, iamkun

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## V8

`JsDate.Parse` in `src/SplashTheMusical/JsDate.cs` follows the date string parser of [V8](https://github.com/v8/v8),
`src/date/dateparser.h`, `dateparser.cc` and `dateparser-inl.h`: the ECMAScript date time string format, then the
legacy parser with its day, time and time zone composers and its keyword table.

```
Copyright 2006-2011, the V8 project authors. All rights reserved.
Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

    * Redistributions of source code must retain the above copyright
      notice, this list of conditions and the following disclaimer.
    * Redistributions in binary form must reproduce the above
      copyright notice, this list of conditions and the following
      disclaimer in the documentation and/or other materials provided
      with the distribution.
    * Neither the name of Google Inc. nor the names of its
      contributors may be used to endorse or promote products derived
      from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## mermaid

The syntax, default configuration, themes, shapes and test cases follow [mermaid-js/mermaid](https://github.com/mermaid-js/mermaid).
The `docs-*`, `e2e-*` and `parser-*` cases in `corpus/` are taken from its docs and tests. `corpus/SOURCE.txt` names
the tag and commit. The classes in `src/SplashTheMusical/Config/Generated` are generated from its
`packages/mermaid/src/schemas/config.schema.yaml`, and their documentation comments are the schema's descriptions. The
theme classes in `src/SplashTheMusical/Themes` are ports of the files of `packages/mermaid/src/themes`.
`src/SplashTheMusical/Rendering/MermaidStylesheet.cs` is a port of `getStyles` in `packages/mermaid/src/styles.ts` and
`createCssStyles` in `packages/mermaid/src/mermaidAPI.ts`. `src/SplashTheMusical/Text/MermaidText.cs` is a port of
`hasBreaks` and `splitBreaks` in `packages/mermaid/src/diagrams/common/common.ts`, and of `wrapLabel`, `breakString` and
`calculateTextDimensions` in `packages/mermaid/src/utils.ts`. In `src/SplashTheMusical.Layout`, `Paths/EdgePath.cs` and
`Paths/RoundedPath.cs` port `insertEdge`'s path code in `packages/mermaid/src/rendering-util/rendering-elements/edges.js`
and `getLineFunctionsWithOffset` in `packages/mermaid/src/utils/lineWithOffset.ts`, and `Markers` holds the markers of
`rendering-elements/markers.js` and the marker ids of `rendering-elements/edgeMarker.ts`.
`src/SplashTheMusical/Diagrams/Flowchart` ports the lexer and grammar of
`packages/mermaid/src/diagrams/flowchart/parser/flow.jison`, the actions of `flowDb.ts`, the text rewrites of
`flowParser.ts`, `packages/mermaid/src/preprocess.ts` and `encodeEntities` in `packages/mermaid/src/utils.ts`. Its
layout and drawing port `getData` in `flowDb.ts`, `flowRenderer-v3-unified.ts`, the dagre renderer and
`mermaid-graphlib.js` of `packages/mermaid/src/rendering-util/layout-algorithms/dagre`, and the clusters, edges,
edge labels and `createText` of `packages/mermaid/src/rendering-util`.
`Diagrams/Flowchart/FlowchartElk.cs` ports `buildElkGraphFromLayoutData` and the functions it calls in
`packages/mermaid/src/rendering-util/layout-algorithms/elk/render.ts`, with `subgraphFeedbackEdges.ts`,
`nestedEdgeOrder.ts` and `find-common-ancestor.ts` of that folder, and the measuring of `createGraphWithElements` in
`rendering-util/createGraph.ts`. `Diagrams/Flowchart/FlowchartElkOutput.cs` ports the output side of the same
`render.ts`, from `applyElkLayoutResult` to `separateOppositeEdgeLabels`, with `geometry.ts` and `lineHops.ts` of that
folder and `paintLayoutData` of `layout-algorithms/common/index.ts`. In `src/SplashTheMusical.Layout`,
`Paths/LineJumps.cs` ports `packages/mermaid/src/rendering-util/rendering-elements/lineJump.ts`, and `Swimlane` ports
the swimlane layout of `packages/mermaid/src/rendering-util/layout-algorithms/swimlanes`: `helpers.ts`, `lanes.ts`,
`pipeline.ts`, the phase files from `phase0.helpers.ts` to `phase4.coordinates.ts`, `driving-tree.ts`,
`laneOrdering.ts`, `orthogonalRouter/router.ts`, `postProcessing.ts`, and the files of `direction` but `validation.ts`.
`Diagrams/Flowchart/FlowchartStepBadges.cs` and the step marks of `Diagrams/Flowchart/FlowchartRenderer.cs` port
`packages/mermaid/src/rendering-util/rendering-elements/edgeStepAnimation.ts` and `rendering-util/edgeStep.ts`.
`src/SplashTheMusical/Rendering/Shapes` ports the node shapes of `packages/mermaid/src/rendering-util/rendering-elements/shapes`
and the intersections of `rendering-elements/intersect`.
`src/SplashTheMusical/Diagrams/Requirement` ports `packages/mermaid/src/diagrams/requirement`: the grammar of
`parser/requirementDiagram.jison`, `requirementDb.ts`, `requirementRenderer.ts` and `styles.js`, and the
`requirementBox` shape of `rendering-elements/shapes/requirementBox.ts`.
`src/SplashTheMusical/Diagrams/Block` ports `packages/mermaid/src/diagrams/block`: the grammar of
`parser/block.jison`, `blockDB.ts`, the grid of `layout.ts`, `renderHelpers.ts`, `blockRenderer.ts` and `styles.ts`,
and the `composite` and `block_arrow` shapes of `rendering-elements/shapes/composite.ts` and
`rendering-elements/shapes/blockArrow.ts`.
`src/SplashTheMusical/Diagrams/C4` ports `packages/mermaid/src/diagrams/c4`: the lexer and grammar of
`parser/c4Diagram.jison`, `c4Db.ts`, the layout and drawing of `c4Renderer.ts` and `svgDraw.ts`, the shape choice and
colours of `c4ShapeAdapter.ts` and the rules of `styles.js`. `src/SplashTheMusical/Diagrams/C4/C4Label.cs` ports
`packages/mermaid/src/rendering-util/rendering-elements/shapes/c4LabelHelper.ts`.
`src/SplashTheMusical/Diagrams/Sequence` ports `packages/mermaid/src/diagrams/sequence`: the lexer and grammar of
`parser/sequenceDiagram.jison`, which is based on js-sequence-diagrams (see above), and the actions, `apply`,
`parseMessage`, `parseBoxData`, `addActor`, `addLinks` and `addALink` of `sequenceDb.ts`, and in
`SequenceLayoutStep.cs` the placing of participants, boxes and messages of `draw` in `sequenceRenderer.ts`, with
`getMaxMessageWidthPerActor`, `calculateActorMargins`, `addActorRenderingData`, `buildMessageModel`, `boundMessage`,
`drawMessage` and `drawActorsPopup`, the shape geometry of the `drawActorType` functions of `svgDraw.js`, and the band
model of `actorBands.ts`. `SequenceRenderer.cs` ports the drawing of `draw` and `drawMessage` in
`sequenceRenderer.ts`, of `drawActor`, `drawBox`, `drawActivation`, `drawLoop`, `drawLabel`, `drawText`, the marker and
drop shadow functions of `svgDraw.js`, and of `drawRect` and `drawBackgroundRect` in
`packages/mermaid/src/diagrams/common/svgDrawCommon.ts`. `SequenceStyles.cs` ports the rules of `styles.js` and the
palette colours of `paletteColor` in `svgDraw.js`.
`src/SplashTheMusical/Diagrams/XyChart` ports `packages/mermaid/src/diagrams/xychart`: the lexer and grammar of
`parser/xychart.jison`, the data of `xychartDb.ts` and the check of `xychartRenderer.ts`'s `draw` on a chart with no
plot.
`XyChartLayout.cs` and `XyChartDrawnAxis.cs` port the components and the orchestrator of `chartBuilder`, and
`XyChartRenderer.cs` the drawing of `xychartRenderer.ts`.
`src/SplashTheMusical/Diagrams/Gantt` ports `packages/mermaid/src/diagrams/gantt`: the lexer and grammar of
`parser/gantt.jison` and the actions, `getTasks`, `compileTasks`, `getStartDate`, `getEndDate`, `parseDuration`,
`checkTaskDates`, `fixTaskDates` and `isInvalidDate` of `ganttDb.js`.
`src/SplashTheMusical/Diagrams/Pie` ports `packages/parser/src/language/pie`: the grammar of `pie.langium` and its
token builder, and the actions of `packages/mermaid/src/diagrams/pie/pieDb.ts`. `src/SplashTheMusical/Parsing/CommonTerminals.cs`
ports the terminals of `packages/parser/src/language/common/common.langium` and its value converter, and langium's
`convertString` from [eclipse-langium/langium](https://github.com/eclipse-langium/langium), which is MIT licensed.
`src/SplashTheMusical/Diagrams/Quadrant` ports `packages/mermaid/src/diagrams/quadrant-chart`: the lexer and grammar of
`parser/quadrant.jison`, the actions of `quadrantDb.ts` and `utils.ts`, the layout of `quadrantBuilder.ts` and the
drawing of `quadrantRenderer.ts`.
`src/SplashTheMusical/Diagrams/Timeline` ports `packages/mermaid/src/diagrams/timeline`: the lexer and grammar of
`parser/timeline.jison` and the actions of `timelineDb.js`. It also ports `draw`, `drawTasks` and `drawEvents` of
`timelineRenderer.ts` and `timelineRendererVertical.ts`, `drawNode`, `wrap`, `getVirtualNodeHeight` and `initGraphics`
of `svgDraw.js` and `getStyles` of its `styles.js`.
`src/SplashTheMusical/Diagrams/Journey` ports `packages/mermaid/src/diagrams/user-journey`: the lexer and grammar of
`parser/journey.jison` and the actions of `journeyDb.js`.
`src/SplashTheMusical/Diagrams/Agentflow` ports `packages/mermaid/src/diagrams/agentflow`: the lexer and grammar of
`parser/agentflow.jison`, the text rewrite of `parser/agentflowParser.ts`, the actions, `stripLineTrailingCommas` and
`stripPrototypeKeys` of `agentflowDb.ts`, and the shape aliases of `shapes.ts`.
`src/SplashTheMusical/Diagrams/Sankey` ports `packages/mermaid/src/diagrams/sankey`: the lexer and grammar of
`parser/sankey.jison`, `prepareTextForParsing` of `sankeyUtils.ts` and the data of `sankeyDB.ts`.
`src/SplashTheMusical/Diagrams/Sankey/SankeyLayoutStep.cs` and `SankeyRenderer.cs` port `draw` of
`packages/mermaid/src/diagrams/sankey/sankeyRenderer.ts`, and `SankeyStyles.cs` ports the rules of `styles.js`.
`src/SplashTheMusical/Diagrams/Pie/PieLayoutStep.cs` and `PieRenderer.cs` port `draw` of
`packages/mermaid/src/diagrams/pie/pieRenderer.ts`, and `PieStyles.cs` ports the rules of `pieStyles.ts`.
`src/SplashTheMusical/Diagrams/Radar` ports `packages/parser/src/language/radar`: the grammar of `radar.langium` and
its token builder, the actions and checks of `packages/mermaid/src/diagrams/radar/db.ts`, the drawing of `renderer.ts`
and the rules of `styles.ts`.
`src/SplashTheMusical/Diagrams/Venn` ports `packages/mermaid/src/diagrams/venn`: the lexer and grammar of
`parser/venn.jison`, the actions of `vennDB.ts`, the drawing of `vennRenderer.ts` and the rules of `styles.ts`.
`src/SplashTheMusical/Diagrams/Treemap` ports `packages/parser/src/language/treemap`: the grammar of `treemap.langium`
and its value converter, and `populate` of `packages/mermaid/src/diagrams/treemap/parser.ts` with `buildHierarchy` of
`utils.ts`.
`src/SplashTheMusical/Icons/MermaidIcons.cs` holds `unknownIcon` of `packages/mermaid/src/rendering-util/icons.ts` and
the icons of `packages/mermaid/src/diagrams/architecture/architectureIcons.ts`.
`src/SplashTheMusical/Diagrams/Kanban` ports `packages/mermaid/src/diagrams/kanban`: the lexer and grammar of
`parser/kanban.jison`, and `addNode`, `getSection`, `decorateNode`, `getType` and `getData` of `kanbanDb.ts`.
It also ports `draw` of `kanbanRenderer.ts`, `getStyles` and `genSections` of its `styles.ts`, `kanbanSection` of
`packages/mermaid/src/rendering-util/rendering-elements/clusters.js` and `kanbanItem` of its `shapes/kanbanItem.ts`.
`src/SplashTheMusical/Diagrams/Architecture` ports `packages/parser/src/language/architecture`: the grammar of
`architecture.langium` and `arch.langium` and the value converter, the checks of
`packages/mermaid/src/diagrams/architecture/architectureDb.ts`, and the element ids `architectureRenderer.ts` gives
cytoscape. It also ports `getDataStructures` of `architectureDb.ts`, `layoutArchitecture`, `getAlignments`,
`getRelativeConstraints` and `getSegmentWeights` of `architectureRenderer.ts`, `drawEdges`, `drawGroups`,
`drawServices` and `drawJunctions` of `svgDraw.ts`, and the rules of `architectureStyles.ts`.
`src/SplashTheMusical/Diagrams/Packet` ports `packages/parser/src/language/packet`: the grammar of `packet.langium` and
its token builder, and `populate` and `getNextFittingBlock` of `packages/mermaid/src/diagrams/packet/parser.ts`.
It also ports `draw` and `drawWord` of `packages/mermaid/src/diagrams/packet/renderer.ts` and `styles` of its `styles.ts`.
`src/SplashTheMusical/Diagrams/TreeView` ports `packages/parser/src/language/treeView`: the grammar of
`treeView.langium` and its value converter, `preprocessBoxDrawing` of
`packages/mermaid/src/diagrams/treeView/boxDrawingPreprocessor.ts`, `populate` of its `parser.ts` and `addNode` of its
`db.ts`. It also ports `drawTree`, `positionLabel` and `positionLine` of its `renderer.ts`, the icons and
`getNodeIcon` of its `icons.ts`, and `styles` of its `styles.ts`.
`src/SplashTheMusical/Diagrams/Ishikawa` ports `packages/mermaid/src/diagrams/ishikawa`: the lexer and grammar of
`parser/ishikawa.jison`, `addNode` of `ishikawaDb.ts`, `draw` of `ishikawaRenderer.ts` with the functions it calls,
and the rules of `ishikawaStyles.ts`.
`src/SplashTheMusical/Diagrams/Wardley` ports `packages/parser/src/language/wardley`: the grammar of `wardley.langium`
and its value converter, and `populateDb` of `packages/mermaid/src/diagrams/wardley/wardleyParser.ts` and the
`WardleyBuilder` of `wardleyBuilder.ts`. It also ports `draw` and `getTheme` of `wardleyRenderer.ts`.
`WardleyBuilder` of `wardleyBuilder.ts`.
`src/SplashTheMusical/Diagrams/Git` ports `packages/parser/src/language/gitGraph`: the grammar of `gitGraph.langium` and
`reference.langium` and its token builder, and `populate` of `packages/mermaid/src/diagrams/git/gitGraphParser.ts` and
the actions of `gitGraphAst.ts`. It also ports `draw` of `gitGraphRenderer.ts` and `getStyles` of the git `styles.js`.
`src/SplashTheMusical/Diagrams/Cynefin` ports `packages/mermaid/src/diagrams/cynefin`: `draw` of `cynefinRenderer.ts`,
the boundaries and seeded random numbers of `cynefinBoundaries.ts`, `styles` of its `styles.ts`, and `setDomains` and
`setTransitions` of `cynefinDb.ts`.
`src/SplashTheMusical/Diagrams/Railroad` ports `packages/parser/src/language/railroad` and `railroad-ebnf`: the
grammars of `railroad.langium` and `railroad-ebnf.langium` and their value converters, and the transforms of
`packages/mermaid/src/diagrams/railroad/parser/railroadParser.ts` and `ebnfParser.ts`.
Its layout and drawing port `RailroadRenderer` of `packages/mermaid/src/diagrams/railroad/railroadRenderer.ts`, and
`buildRailroadStyleOptions` and `getStyles` of its `styles.ts`.
It also ports `railroad-abnf` and `railroad-peg`: the grammars of `railroad-abnf.langium` and `railroad-peg.langium` and
their value converters, and the transforms of `abnfParser.ts` and `pegParser.ts`.
`src/SplashTheMusical/Diagrams/EventModeling` ports `packages/parser/src/language/eventmodeling`: the grammar of
`event-modeling.langium` and its token builder, and `setAst`, `getState`, `calculateSwimlaneProps`,
`findNextAvailableIndex`, `extractNamespace`, `decidePositionRelation`, `findBoxByLineIndex` and the text of
`calculateTextProps` of `packages/mermaid/src/diagrams/eventmodeling/db.ts`. Its layout and renderer port the rest of
`getState`, `calculateTextProps`, `calculateEntityVisualProps`, `calculateX` and `evolveFramePositioned` of that
`db.ts`, and `draw` of its `renderer.ts`.
`src/SplashTheMusical/Diagrams/Flowchart/FlowchartTitleClearing.cs` follows `clearTitles` of mermaid 13's
`packages/core/src/layout/layered/titles.ts` in [mermaid-js/mermaid-v13](https://github.com/mermaid-js/mermaid-v13),
under the same licence.

```
The MIT License (MIT)

Copyright (c) 2014 - 2022 Knut Sveidqvist

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

## @zenuml/core

`src/SplashTheMusical/Diagrams/ZenUml` ports [@zenuml/core](https://github.com/mermaid-js/zenuml-core) 3.50.1, which
`@mermaid-js/mermaid-zenuml` draws ZenUML diagrams with: the lexer and grammar of `src/g4/sequenceLexer.g4` and
`src/g4/sequenceParser.g4`, `getComment` of `src/parser/index.js`, `formatText` of `src/utils/StringUtil.ts`, the
participants of `ToCollector.js` and `OrderedParticipants.ts`, the senders and receivers of `Owner.js`, `From.ts`,
`Origin.js` and `RetContext.js`, the labels of `SignatureText.ts`, the message count of `MessageCollector.ts`, the
statements of `src/svg/walkStatements.ts`, the comment text of `src/components/Comment/Comment.ts`, and the groups of
`buildGroups` in `src/svg/buildParticipantGeometry.ts`. Its layout and renderer port `renderToSvg`: the positions of
`src/positioning/Coordinates.ts`, `src/positioning/david/DavidEisenstat.ts`, `src/positioning/VerticalCoordinates.ts`,
the statement view models of `src/positioning/vertical/vm`, `src/positioning/FrameBorder.ts` and
`src/parser/FrameBuilder.ts`, the geometry of `src/svg/buildGeometry.ts`, `src/svg/buildStatementGeometry.ts`,
`src/svg/buildFragmentGeometry.ts`, `src/svg/buildParticipantGeometry.ts` and `src/svg/computeReturnDebt.ts`, the
drawing and styles of `src/svg/renderToSvg.ts` and `src/svg/components`, and the icons of `src/svg/icons.ts`,
`src/assets/actor.svg` and `src/assets/Robustness_Diagram_*.svg`.

```
MIT License

Copyright (c) 2022 Peng Xiao

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## d3-time, d3-time-format, d3-scale, d3-array and d3-axis

`src/SplashTheMusical/Diagrams/Gantt/GanttTime.cs` ports the local time intervals and ticks of
[d3/d3-time](https://github.com/d3/d3-time) 3.1.1, `tickStep` of [d3/d3-array](https://github.com/d3/d3-array) 3.2.5
and the time scale of [d3/d3-scale](https://github.com/d3/d3-scale) 4.0.3. `GanttTimeFormat.cs` ports the formatter of
[d3/d3-time-format](https://github.com/d3/d3-time-format) 4.1.1, and `GanttLayoutStep.cs` and `GanttRenderer.cs` the
axis of [d3/d3-axis](https://github.com/d3/d3-axis) 3.0.1.

```
Copyright 2010-2026 Mike Bostock

Permission to use, copy, modify, and/or distribute this software for any purpose
with or without fee is hereby granted, provided that the above copyright notice
and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND
FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS
OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER
TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF
THIS SOFTWARE.
```

## d3-scale and d3-array

`src/SplashTheMusical/Diagrams/XyChart/XyChartScales.cs` ports the linear and band scales of
[d3/d3-scale](https://github.com/d3/d3-scale) 4.0.3 and the `ticks` of [d3/d3-array](https://github.com/d3/d3-array)
3.2.5.

```
Copyright 2010-2026 Mike Bostock (d3-scale)
Copyright 2010-2026 Mike Bostock (d3-array)

Permission to use, copy, modify, and/or distribute this software for any purpose
with or without fee is hereby granted, provided that the above copyright notice
and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND
FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS
OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER
TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF
THIS SOFTWARE.
```

## Libre Franklin

`tests/SplashTheMusical.Tests/Fixtures/fonts` holds the regular and bold faces of Libre Franklin 1.002 by Impallari
Type, from [fonts.google.com](https://fonts.google.com/specimen/Libre+Franklin), for the tests of
`FontFileTextMeasurer`. They are under the SIL Open Font License 1.1, whose full text is in
`tests/SplashTheMusical.Tests/Fixtures/fonts/LICENSE`.

```
Copyright (c) 2015, Impallari Type (www.impallari.com)
```

## Sugiyama

The package `SplashTheMusical.Layout.Sugiyama` depends on the NuGet package [Sugiyama](https://www.nuget.org/packages/Sugiyama),
Mermaider's layered layout engine from [nullean/mermaider](https://github.com/nullean/mermaider), and
`tests/SplashTheMusical.Conformance` references it too. STM copies none of its source. The package carries its own
notices, which credit [dagre](https://github.com/dagrejs/dagre) for its network simplex and nesting-graph rankers.

```
MIT License

Copyright (c) 2025 Nullean

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## SkiaSharp and Skia

The package `SplashTheMusical.Raster` depends on the NuGet packages [SkiaSharp](https://www.nuget.org/packages/SkiaSharp)
and [SkiaSharp.NativeAssets.Linux.NoDependencies](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Linux.NoDependencies)
4.159.0, from [mono/SkiaSharp](https://github.com/mono/SkiaSharp), and draws with them. STM copies none of their source.
SkiaSharp is MIT. Its native libraries hold Google's [Skia](https://github.com/google/skia), under the BSD 3-Clause
licence, and the libraries Skia uses, such as FreeType, libpng and expat. Each native assets package carries their
licences in its `THIRD-PARTY-NOTICES.txt`.

```
Copyright (c) 2015-2016 Xamarin, Inc.
Copyright (c) 2017-2018 Microsoft Corporation.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

```
Copyright (c) 2011 Google Inc. All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

   * Redistributions of source code must retain the above copyright
notice, this list of conditions and the following disclaimer.
   * Redistributions in binary form must reproduce the above
copyright notice, this list of conditions and the following disclaimer
in the documentation and/or other materials provided with the
distribution.
   * Neither the name of Google Inc. nor the names of its
contributors may be used to endorse or promote products derived from
this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## d3-sankey

`src/SplashTheMusical.Layout/Sankey/SankeyLayout.cs` ports the layout of [d3/d3-sankey](https://github.com/d3/d3-sankey)
0.12.3, `src/sankey.js` and `src/align.js`, the version mermaid 12.3.0 uses.

```
Copyright 2015, Mike Bostock
All rights reserved.

Redistribution and use in source and binary forms, with or without modification,
are permitted provided that the following conditions are met:

* Redistributions of source code must retain the above copyright notice, this
  list of conditions and the following disclaimer.

* Redistributions in binary form must reproduce the above copyright notice,
  this list of conditions and the following disclaimer in the documentation
  and/or other materials provided with the distribution.

* Neither the name of the author nor the names of contributors may be used to
  endorse or promote products derived from this software without specific prior
  written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR
ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON
ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## d3-hierarchy

`src/SplashTheMusical.Layout/Treemaps/Treemap.cs` ports `sum`, `sort`, `descendants` and `leaves` of the hierarchy,
the `treemap` layout and the `squarify`, `dice` and `slice` tilings of
[d3/d3-hierarchy](https://github.com/d3/d3-hierarchy) 3.1.3.

```
Copyright 2010-2026 Mike Bostock

Permission to use, copy, modify, and/or distribute this software for any purpose
with or without fee is hereby granted, provided that the above copyright notice
and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND
FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS
OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER
TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF
THIS SOFTWARE.
```

## cytoscape-cose-bilkent, cose-base and layout-base

`src/SplashTheMusical.Layout/Cose` ports the layout `run` of
[cytoscape/cytoscape.js-cose-bilkent](https://github.com/cytoscape/cytoscape.js-cose-bilkent) 4.1.0, the `CoSELayout`,
`CoSENode` and constants of [iVis-at-Bilkent/cose-base](https://github.com/iVis-at-Bilkent/cose-base) 1.0.3, and the
graph model, `Layout`, `FDLayout`, `IGeometry` and `RandomSeed` of
[iVis-at-Bilkent/layout-base](https://github.com/iVis-at-Bilkent/layout-base) 1.0.2. `CoseBilkentLayout` there ports
the end points of a straight edge, `intersectLineEllipse` and `shortenIntersection`, of
[cytoscape/cytoscape.js](https://github.com/cytoscape/cytoscape.js) 3.35.0, which carries the same MIT License with the
notice `Copyright (c) 2016-2025, The Cytoscape Consortium.`, and mermaid's cose-bilkent layout, under mermaid's notice
above.

```
Copyright (c) 2016-2018, The Cytoscape Consortium.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

cose-base carries the MIT License below, and layout-base the same with the notice `Copyright (c) 2019 iVis@Bilkent`.

```
MIT License

Copyright (c) 2019 - present, iVis@Bilkent.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## d3-format and d3-scale

`src/SplashTheMusical/Diagrams/Treemap/D3Format.cs` ports `format` of the default locale of
[d3/d3-format](https://github.com/d3/d3-format) 3.1.0, and `TreemapLayoutStep.cs` the ordinal scale of
[d3/d3-scale](https://github.com/d3/d3-scale) 4.0.2.

```
Copyright 2010-2026 Mike Bostock

Permission to use, copy, modify, and/or distribute this software for any purpose
with or without fee is hereby granted, provided that the above copyright notice
and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES WITH
REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF MERCHANTABILITY AND
FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY SPECIAL, DIRECT,
INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES WHATSOEVER RESULTING FROM LOSS
OF USE, DATA OR PROFITS, WHETHER IN AN ACTION OF CONTRACT, NEGLIGENCE OR OTHER
TORTIOUS ACTION, ARISING OUT OF OR IN CONNECTION WITH THE USE OR PERFORMANCE OF
THIS SOFTWARE.
## cytoscape-fcose

`src/SplashTheMusical.Layout/Fcose/FcoseSpectral.cs` ports `spectralLayout` of `src/fcose/spectral.js` and
`getTopMostNodes` and `connectComponents` of `src/fcose/auxiliary.js` of
[iVis-at-Bilkent/cytoscape.js-fcose](https://github.com/iVis-at-Bilkent/cytoscape.js-fcose) 2.2.0.

```
Copyright (c) 2018 - present, iVis-at-Bilkent.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## layout-base 2.0.1

`src/SplashTheMusical.Layout/Fcose/FcoseMatrix.cs` ports `Matrix` of `src/util/Matrix.js` of
[iVis-at-Bilkent/layout-base](https://github.com/iVis-at-Bilkent/layout-base) 2.0.1, the version cytoscape-fcose
2.2.0 uses.

```
MIT License

Copyright (c) 2019 iVis@Bilkent

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## JamaJS

`src/SplashTheMusical.Layout/Fcose/FcoseSvd.cs` ports `SVD.svd` and `SVD.hypot` of `src/util/SVD.js` of layout-base
2.0.1, which adopts the singular value decomposition of
[dragonfly-ai/JamaJS](https://github.com/dragonfly-ai/JamaJS) under the Apache License 2.0. JamaJS is a JavaScript
translation of JAMA, the public domain Java matrix package of The MathWorks and the National Institute of Standards
and Technology. The C# port changes the JavaScript only in its syntax: it keeps the operations and their order, and
adds a limit on the passes of the iteration.

```
                            Apache License
                        Version 2.0, January 2004
                     http://www.apache.org/licenses/

TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

1. Definitions.

   "License" shall mean the terms and conditions for use, reproduction,
   and distribution as defined by Sections 1 through 9 of this document.

   "Licensor" shall mean the copyright owner or entity authorized by
   the copyright owner that is granting the License.

   "Legal Entity" shall mean the union of the acting entity and all
   other entities that control, are controlled by, or are under common
   control with that entity. For the purposes of this definition,
   "control" means (i) the power, direct or indirect, to cause the
   direction or management of such entity, whether by contract or
   otherwise, or (ii) ownership of fifty percent (50%) or more of the
   outstanding shares, or (iii) beneficial ownership of such entity.

   "You" (or "Your") shall mean an individual or Legal Entity
   exercising permissions granted by this License.

   "Source" form shall mean the preferred form for making modifications,
   including but not limited to software source code, documentation
   source, and configuration files.

   "Object" form shall mean any form resulting from mechanical
   transformation or translation of a Source form, including but
   not limited to compiled object code, generated documentation,
   and conversions to other media types.

   "Work" shall mean the work of authorship, whether in Source or
   Object form, made available under the License, as indicated by a
   copyright notice that is included in or attached to the work
   (an example is provided in the Appendix below).

   "Derivative Works" shall mean any work, whether in Source or Object
   form, that is based on (or derived from) the Work and for which the
   editorial revisions, annotations, elaborations, or other modifications
   represent, as a whole, an original work of authorship. For the purposes
   of this License, Derivative Works shall not include works that remain
   separable from, or merely link (or bind by name) to the interfaces of,
   the Work and Derivative Works thereof.

   "Contribution" shall mean any work of authorship, including
   the original version of the Work and any modifications or additions
   to that Work or Derivative Works thereof, that is intentionally
   submitted to Licensor for inclusion in the Work by the copyright owner
   or by an individual or Legal Entity authorized to submit on behalf of
   the copyright owner. For the purposes of this definition, "submitted"
   means any form of electronic, verbal, or written communication sent
   to the Licensor or its representatives, including but not limited to
   communication on electronic mailing lists, source code control systems,
   and issue tracking systems that are managed by, or on behalf of, the
   Licensor for the purpose of discussing and improving the Work, but
   excluding communication that is conspicuously marked or otherwise
   designated in writing by the copyright owner as "Not a Contribution."

   "Contributor" shall mean Licensor and any individual or Legal Entity
   on behalf of whom a Contribution has been received by Licensor and
   subsequently incorporated within the Work.

2. Grant of Copyright License. Subject to the terms and conditions of
   this License, each Contributor hereby grants to You a perpetual,
   worldwide, non-exclusive, no-charge, royalty-free, irrevocable
   copyright license to reproduce, prepare Derivative Works of,
   publicly display, publicly perform, sublicense, and distribute the
   Work and such Derivative Works in Source or Object form.

3. Grant of Patent License. Subject to the terms and conditions of
   this License, each Contributor hereby grants to You a perpetual,
   worldwide, non-exclusive, no-charge, royalty-free, irrevocable
   (except as stated in this section) patent license to make, have made,
   use, offer to sell, sell, import, and otherwise transfer the Work,
   where such license applies only to those patent claims licensable
   by such Contributor that are necessarily infringed by their
   Contribution(s) alone or by combination of their Contribution(s)
   with the Work to which such Contribution(s) was submitted. If You
   institute patent litigation against any entity (including a
   cross-claim or counterclaim in a lawsuit) alleging that the Work
   or a Contribution incorporated within the Work constitutes direct
   or contributory patent infringement, then any patent licenses
   granted to You under this License for that Work shall terminate
   as of the date such litigation is filed.

4. Redistribution. You may reproduce and distribute copies of the
   Work or Derivative Works thereof in any medium, with or without
   modifications, and in Source or Object form, provided that You
   meet the following conditions:

   (a) You must give any other recipients of the Work or
       Derivative Works a copy of this License; and

   (b) You must cause any modified files to carry prominent notices
       stating that You changed the files; and

   (c) You must retain, in the Source form of any Derivative Works
       that You distribute, all copyright, patent, trademark, and
       attribution notices from the Source form of the Work,
       excluding those notices that do not pertain to any part of
       the Derivative Works; and

   (d) If the Work includes a "NOTICE" text file as part of its
       distribution, then any Derivative Works that You distribute must
       include a readable copy of the attribution notices contained
       within such NOTICE file, excluding those notices that do not
       pertain to any part of the Derivative Works, in at least one
       of the following places: within a NOTICE text file distributed
       as part of the Derivative Works; within the Source form or
       documentation, if provided along with the Derivative Works; or,
       within a display generated by the Derivative Works, if and
       wherever such third-party notices normally appear. The contents
       of the NOTICE file are for informational purposes only and
       do not modify the License. You may add Your own attribution
       notices within Derivative Works that You distribute, alongside
       or as an addendum to the NOTICE text from the Work, provided
       that such additional attribution notices cannot be construed
       as modifying the License.

   You may add Your own copyright statement to Your modifications and
   may provide additional or different license terms and conditions
   for use, reproduction, or distribution of Your modifications, or
   for any such Derivative Works as a whole, provided Your use,
   reproduction, and distribution of the Work otherwise complies with
   the conditions stated in this License.

5. Submission of Contributions. Unless You explicitly state otherwise,
   any Contribution intentionally submitted for inclusion in the Work
   by You to the Licensor shall be under the terms and conditions of
   this License, without any additional terms or conditions.
   Notwithstanding the above, nothing herein shall supersede or modify
   the terms of any separate license agreement you may have executed
   with Licensor regarding such Contributions.

6. Trademarks. This License does not grant permission to use the trade
   names, trademarks, service marks, or product names of the Licensor,
   except as required for reasonable and customary use in describing the
   origin of the Work and reproducing the content of the NOTICE file.

7. Disclaimer of Warranty. Unless required by applicable law or
   agreed to in writing, Licensor provides the Work (and each
   Contributor provides its Contributions) on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
   implied, including, without limitation, any warranties or conditions
   of TITLE, NON-INFRINGEMENT, MERCHANTABILITY, or FITNESS FOR A
   PARTICULAR PURPOSE. You are solely responsible for determining the
   appropriateness of using or redistributing the Work and assume any
   risks associated with Your exercise of permissions under this License.

8. Limitation of Liability. In no event and under no legal theory,
   whether in tort (including negligence), contract, or otherwise,
   unless required by applicable law (such as deliberate and grossly
   negligent acts) or agreed to in writing, shall any Contributor be
   liable to You for damages, including any direct, indirect, special,
   incidental, or consequential damages of any character arising as a
   result of this License or out of the use or inability to use the
   Work (including but not limited to damages for loss of goodwill,
   work stoppage, computer failure or malfunction, or any and all
   other commercial damages or losses), even if such Contributor
   has been advised of the possibility of such damages.

9. Accepting Warranty or Additional Liability. While redistributing
   the Work or Derivative Works thereof, You may choose to offer,
   and charge a fee for, acceptance of support, warranty, indemnity,
   or other liability obligations and/or rights consistent with this
   License. However, in accepting such obligations, You may act only
   on Your own behalf and on Your sole responsibility, not on behalf
   of any other Contributor, and only if You agree to indemnify,
   defend, and hold each Contributor harmless for any liability
   incurred by, or claims asserted against, such Contributor by reason
   of your accepting any such warranty or additional liability.

END OF TERMS AND CONDITIONS
```

## cose-base 2.2.0

`src/SplashTheMusical.Layout/Fcose/FcoseLayout.cs` and `FcoseConstraintHandler.cs` port the `CoSELayout`, `CoSENode`
and `ConstraintHandler` of [iVis-at-Bilkent/cose-base](https://github.com/iVis-at-Bilkent/cose-base) 2.2.0 and the
`FDLayout` and `LGraphManager.includesInvalidEdge` of layout-base 2.0.1, the versions cytoscape-fcose 2.2.0 uses, with
the layout `run` of `src/fcose/index.js`, `src/fcose/cose.js` and `relocateComponent` of `src/fcose/auxiliary.js` of
cytoscape-fcose 2.2.0, whose notices are above.

```
MIT License

Copyright (c) 2019 - present, iVis@Bilkent.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## cytoscape.js

`src/SplashTheMusical/Diagrams/Architecture/ArchitectureLayoutStep.cs` ports, from
[cytoscape/cytoscape.js](https://github.com/cytoscape/cytoscape.js) 3.35.0, the manual edge endpoints of
`manualEndptToPx`, the bend of `findSegmentsPoints` with `edge-distances: endpoints`, the midpoints of `storeAllpts`,
and the box a compound node and its label get in `updateCompoundBounds`, `boundingBoxImpl` and
`updateBoundsFromLabel`.

```
Copyright (c) 2016-2026, The Cytoscape Consortium.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:
## @upsetjs/venn.js and fmin

`src/SplashTheMusical.Layout/Venn` ports the layout and the circle intersections of
[upsetjs/venn.js](https://github.com/upsetjs/venn.js) 2.0.0, and the Nelder–Mead, bisection and conjugate gradient
optimizers of [benfred/fmin](https://github.com/benfred/fmin) 0.0.4, which it bundles.
`src/SplashTheMusical/Diagrams/Venn/VennLayoutStep.cs` and `VennLayout.cs` port the label, colour, `wrapText` and
`arcsToPath` code of venn.js's `VennDiagram` chart in `src/diagram.js`.

```
MIT License

Copyright (c) 2013 Ben Frederickson
Copyright (c) 2021 Samuel Gratzl

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

```
BSD 3-Clause License

Copyright (c) 2016, Ben Frederickson
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

* Redistributions of source code must retain the above copyright notice, this
  list of conditions and the following disclaimer.

* Redistributions in binary form must reproduce the above copyright notice,
  this list of conditions and the following disclaimer in the documentation
  and/or other materials provided with the distribution.

* Neither the name of the copyright holder nor the names of its
  contributors may be used to endorse or promote products derived from
  this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## path-data-parser, points-on-curve and points-on-path

`PathData`, `PointsOnCurve` and `PointsOnPath` in `src/SplashTheMusical.Layout/Rough` port
[pshihn/path-data-parser](https://github.com/pshihn/path-data-parser) 0.1.0, `parsePath`, `absolutize` and `normalize`
with its arc conversion, [pshihn/bezier-points](https://github.com/pshihn/bezier-points)'s points-on-curve 0.2.0,
`pointsOnBezierCurves` and `simplify`, and [pshihn/points-on-path](https://github.com/pshihn/points-on-path) 0.2.1,
`pointsOnPath`, the versions roughjs 4.6.6 uses in mermaid 12.3.0. Each is under this license, with the copyright line
`Copyright (c) 2020 Preet Shihn`, which points-on-path writes as `Copyright (c) 2020 Preet`.

```
MIT License

Copyright (c) 2020 Preet Shihn

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## DOMPurify

`FlowchartLabels.Sanitize` in `src/SplashTheMusical/Diagrams/Flowchart/FlowchartLabels.cs` follows the element rules
of [cure53/DOMPurify](https://github.com/cure53/DOMPurify) 3.4.18, the version mermaid 12.3.0 uses: its default
`ALLOWED_TAGS` and `FORBID_CONTENTS`, its SVG and MathML element lists and its namespace check. DOMPurify is
Copyright (c) Cure53 and other contributors, and is licensed under the Apache License 2.0 or the Mozilla Public License
2.0. STM uses it under the Apache License 2.0, whose text is in the JamaJS notice above.

## roughjs fills and hachure-fill

`src/SplashTheMusical.Layout/Rough/Fill` and `RoughSvg` port the pattern fills of roughjs 4.6.6, under the roughjs
notice above: `patternFillPolygons` and `patternFillArc` of `bin/renderer.js`, the fillers of `bin/fillers`, and the
attributes `RoughSVG.draw` in `bin/svg.js` sets. `HachureFill` ports `hachureLines` of
[pshihn/hachure-fill](https://github.com/pshihn/hachure-fill) 0.5.2, which roughjs's fillers call.

```
MIT License

Copyright (c) 2023 Preet Shihn

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## InauguralSwim

`tools/swim/check.sh` runs `swim check` of [ipjohnson/InauguralSwim](https://github.com/ipjohnson/InauguralSwim)'s
package InauguralSwim.Tool, in the way of that repository's `tests/stm/run.sh`, which it follows.
`tools/swim/run.sh` builds DeathRattleDazzle's probe with `swim build`, type-checks its TypeScript, runs it on each
target and compares the lines with .NET's, following that repository's `tests/rrk/run.sh`. The mains of
`tools/swim/death-rattle-dazzle` follow its `tests/rrk/main`. `src/SplashTheMusical` compiles the source file of its
package InauguralSwim.Annotations, the internal attribute classes of `[DotNetOnly]` and the other escape hatches.
`src/SplashTheMusical.Layout` compiles the source files of its package InauguralSwim.Portable, the internal class
`JsMath`. The npm package splash-the-musical and the pub package splash_the_musical, which `tools/packages/transpiled.sh`
writes with `swim build`, hold the files of InauguralSwim's runtime that the transpiled code uses.

```
MIT License

Copyright (c) 2026 Ian Johnson

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## .NET runtime

`src/SplashTheMusical.Layout/DeathRattleDazzle/DreadSort.cs` ports the introsort of `ArraySortHelper<T>` for a
comparison from [dotnet/runtime](https://github.com/dotnet/runtime), so blocks of equal keys end in the order
`List<T>.Sort` gives them, as the research code of DeathRattleDazzle sorts them.

```
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Material Symbols, SVG Logos and Font Awesome Free

`src/SplashTheMusical.IconPacks/Generated/IconBundle.g.cs` holds icons of four Iconify icon sets, which `mise run icons`
cuts down to the icons `tools/icons/bundle.json` selects and stores compressed. The icons themselves are not changed.
`src/SplashTheMusical.IconPacks/Generated/icons.txt` lists each one. The sets are the ones the npm packages of
`tools/icons/package.json` hold. The npm package `splash-the-musical-icons` holds the same icons as Iconify JSON files in
its `packs` folder, which `tools/packages/transpiled.sh` writes from `IconBundle.g.cs`.

- **Material Symbols**, by Google, from [google/material-design-icons](https://github.com/google/material-design-icons),
  as `@iconify-json/material-symbols` 1.2.103 packs them. They are under the Apache License 2.0, whose text is in the
  JamaJS notice above. The repository has no `NOTICE` file.
- **SVG Logos**, by Gil Barbara, from [gilbarbara/logos](https://github.com/gilbarbara/logos), as `@iconify-json/logos`
  1.2.21 packs them. They are dedicated to the public domain under
  [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The logos are their owners' trademarks.
- **Font Awesome Free** 7.3 solid and brands icons, from [FortAwesome/Font-Awesome](https://github.com/FortAwesome/Font-Awesome),
  as `@iconify-json/fa7-solid` 1.2.5 and `@iconify-json/fa7-brands` 1.2.4 pack them. They are under the
  [Creative Commons Attribution 4.0 International License](https://creativecommons.org/licenses/by/4.0/). The brand
  icons are their owners' trademarks.

```
Font Awesome Free by @fontawesome - https://fontawesome.com
License - https://fontawesome.com/license/free
Copyright (c) 2026 Fonticons, Inc. (https://fontawesome.com)
```

## toml-test

`tests/SplashTheMusical.Tests/Fixtures/TomlTest` holds the TOML 1.0 cases of
[toml-lang/toml-test](https://github.com/toml-lang/toml-test) v2.2.0, commit ce08da1ddb075d1c7596d663c7fcba9a2ae02c5c,
which `mise run toml-test-fixture` copies unchanged with the repository's `LICENSE`. They are test data and are not
part of any package.

```
The MIT License (MIT)

Copyright (c) 2018 TOML authors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

## pele, and the layered layout of @mermaid-js/core

`src/SplashTheMusical.Layout/Pele` follows the layered layout of [obsidianmd/pele](https://github.com/obsidianmd/pele)
1.13.0, `src/layout/layered.ts`, as `@mermaid-js/core` 13.0.0 carries it in `packages/core/src/layout/layered/layered.ts`
of [mermaid-js/mermaid](https://github.com/mermaid-js/mermaid): the stages `orient`, `rank`, `reduceCrossings`,
`position`, `sideEnds`, `spread`, `settle`, `snap`, `alignLabels`, `alignPorts`, `straighten`, `pastLabels` and
`assignTracks`, the item and route building of `layOut`, and mermaid's `pullToHeld`, `groupArranger` and lengths of
`units.ts`. Each source file names the functions it follows. mermaid's licence is the one under "mermaid" above.
`tests/SplashTheMusical.Tests/Fixtures/Pele` holds what that package lays out, which `mise run pele-fixture` writes. It
is test data and is not part of any package.

```
MIT License

Copyright (c) 2026 kepano

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
