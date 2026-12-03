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

## Liberation fonts

`tools/oracle/fonts` holds the four Liberation Sans 2.1.5 faces from
[liberationfonts/liberation-fonts](https://github.com/liberationfonts/liberation-fonts). They are under the SIL Open
Font License 1.1, whose full text is in `tools/oracle/fonts/LICENSE`. The advance widths and kerning in
`src/SplashTheMusical/Text/Generated/FontTables.g.cs` are generated from them. The documentation site serves the four
faces with that license file, for its playground page.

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

`src/SplashTheMusical.Layout/Paths/JsMath.cs` ports fdlibm's `acos`, `atan`, `atan2`, `sin`, `cos`, `log`, `pow`,
their kernels and the medium-size `rem_pio2`, as V8's `src/base/ieee754.cc` has them.

```
Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.

Developed at SunSoft, a Sun Microsystems, Inc. business.
Permission to use, copy, modify, and distribute this
software is freely granted, provided that this notice
is preserved.
```

## roughjs

`src/SplashTheMusical/Rendering/Shapes/RoughEllipse.cs` ports the roughness-0 ellipse of
[rough-stuff/rough](https://github.com/rough-stuff/rough) 4.6.6, the version mermaid 12.3.0 uses: `generateEllipseParams`,
`_computeEllipsePoints` and `_curve` in `bin/renderer.js`.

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
`laneOrdering.ts`, `direction/lrTransform.ts`, and the title band passes of `direction/materializedGeometry.ts`.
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
`src/SplashTheMusical/Diagrams/Pie/PieLayoutStep.cs` and `PieRenderer.cs` port `draw` of
`packages/mermaid/src/diagrams/pie/pieRenderer.ts`, and `PieStyles.cs` ports the rules of `pieStyles.ts`.
`src/SplashTheMusical/Diagrams/Treemap` ports `packages/parser/src/language/treemap`: the grammar of `treemap.langium`
and its value converter, and `populate` of `packages/mermaid/src/diagrams/treemap/parser.ts` with `buildHierarchy` of
`utils.ts`.
`src/SplashTheMusical/Icons/MermaidIcons.cs` holds `unknownIcon` of `packages/mermaid/src/rendering-util/icons.ts` and
the icons of `packages/mermaid/src/diagrams/architecture/architectureIcons.ts`.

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
[iVis-at-Bilkent/layout-base](https://github.com/iVis-at-Bilkent/layout-base) 1.0.2.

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
```
