// Checks the functions and exports of tools/packages/dart/splash_the_musical.dart in the pub package that
// tools/packages/transpiled.sh builds: a host's layout engine as the site's samples write it, a flowchart built from
// nothing, the wrappers of the overloads C# names one way, the time of RenderDeadline and of an animation, and
// mermaidValue. It prints each problem and exits with 1 on any.
//
//   dart run bin/check.dart
import 'dart:io';
import 'dart:math' as math;

import 'package:splash_the_musical/splash_the_musical.dart';

final class RowEngine implements ILayoutEngine {
  final List<CancellationToken> tokens = [];

  @override
  String get name => 'row';

  @override
  void layout(LayoutGraph graph, CancellationToken cancellationToken) {
    tokens.add(cancellationToken);
    cancellationToken.throwIfCancellationRequested();
    var x = 0.0;
    for (final node in graph.nodes) {
      node.x = x + node.width / 2;
      node.y = node.height / 2;
      x += node.width + graph.nodeSpacing;
    }
    graph.width = x;
    graph.height = graph.nodes.map((node) => node.height).reduce(math.max);
  }
}

void main() {
  final problems = <String>[];
  void check(bool condition, String what) {
    if (!condition) {
      problems.add(what);
    }
  }

  void throws(void Function() call, String what) {
    try {
      call();
      problems.add('$what did not throw');
    } catch (_) {
      // Expected.
    }
  }

  // A layout engine of the host, called by its name layout with a CancellationToken.
  final row = RowEngine();
  final rowMermaid = createMermaid(
    options: MermaidOptions()..siteConfig = mermaidValue({'layout': 'row'}),
    layoutEngines: [row],
  );
  check(
    renderSvg('flowchart LR\n  a --> b', mermaid: rowMermaid).startsWith('<svg'),
    'a render with the engine row gives an SVG',
  );
  check(row.tokens.length == 1, 'the engine row is called once, not ${row.tokens.length} times');

  // A flowchart built from nothing has the type and keyword of C#'s new FlowchartDocument().
  final order = FlowchartDocument()..direction = 'LR';
  check(order.diagramType == 'flowchart-v2', 'FlowchartDocument().diagramType is ${order.diagramType}');
  check(order.keyword == 'flowchart', 'FlowchartDocument().keyword is ${order.keyword}');
  order.nodes.addAll([FlowchartNode('A'), FlowchartNode('B')]);
  order.edges.add(FlowchartEdge('A', 'B', 'A-B'));
  final written = write(order);
  check(
    written.startsWith('flowchart LR'),
    'write of a FlowchartDocument() starts ${written.substring(0, math.min(20, written.length))}',
  );
  final parsed = parse(written);
  check(parsed is FlowchartDocument && parsed.nodes.length == 2, 'the written flowchart parses back with its nodes');

  // renderDocumentSvg gives the SVG renderDocument gives, and the styles are those of the document's type.
  check(renderDocumentSvg(order) == renderDocument(order).svg, 'renderDocumentSvg gives renderDocument(...).svg');
  final styles = resolveStyles(order);
  check(styles.key.diagramType == 'flowchart-v2', 'resolveStyles gives the styles of ${styles.key.diagramType}');
  check(resolveTypeStyles('pie').key.diagramType == 'pie', 'resolveTypeStyles gives the styles of its type');
  check(
    renderDocumentSvg(order, options: RenderOptions()..styles = styles) == renderDocumentSvg(order),
    'a render with resolved styles draws what one without does',
  );

  // The values of the structs C# builds with a positional constructor or default arguments.
  final paint = lookPaint('#fff7ed', '#fdba74');
  check(paint.fill == '#fff7ed' && paint.stroke == '#fdba74', 'lookPaint keeps its fill and stroke');
  final metrics = textMetrics(10, 8, 2);
  check(
    metrics.width == 10 && metrics.ascent == 8 && metrics.descent == 2,
    'textMetrics keeps its width, ascent and descent',
  );
  final plain = mermaidIcon('<rect width="16" height="16"/>');
  check(
    plain.width == 16 &&
        plain.height == 16 &&
        plain.left == 0 &&
        plain.top == 0 &&
        plain.rotate == 0 &&
        !plain.horizontalFlip &&
        !plain.verticalFlip,
    'mermaidIcon has the defaults of C#',
  );
  final turned = mermaidIcon('<rect width="24" height="24"/>', width: 24, height: 24, rotate: 1, verticalFlip: true);
  check(
    turned.width == 24 && turned.height == 24 && turned.rotate == 1 && turned.verticalFlip && !turned.horizontalFlip,
    'mermaidIcon takes what it is given',
  );
  throws(() => mermaidIcon('<rect/>', width: 0), 'mermaidIcon of width 0');

  // RenderDeadline in seconds.
  final deadline = timeSpanFromSeconds(20.5);
  check(deadline.totalSeconds == 20.5, 'timeSpanFromSeconds(20.5) is ${deadline.totalSeconds} seconds');
  throws(() => timeSpanFromSeconds(double.nan), 'timeSpanFromSeconds of NaN');
  final limits = ResourceLimits.default_.copy()..renderDeadline = timeSpanFromSeconds(20);
  check(
    renderSvg('flowchart LR\n  a --> b', options: RenderOptions()..limits = limits).startsWith('<svg'),
    'a render with a deadline of 20 seconds gives an SVG',
  );

  // An animation at a time in seconds.
  final animated = render(
    '---\nanimation: build\n---\nflowchart LR\n  a --> b --> c',
    options: RenderOptions()..output = SvgOutput.attributes,
  ).animation;
  check(animated != null, 'a source with animation: build renders an animation');
  if (animated != null) {
    final at = TimeSpan.fromTicks(15000000);
    check(animationFrameAt(animated, 1.5) == animated.frameAt(at), 'animationFrameAt(1.5) is frameAt of 1.5 seconds');
    check(
      animationStateAt(animated, 1.5).layers.length == animated.stateAt(at).layers.length,
      'animationStateAt(1.5) is stateAt of 1.5 seconds',
    );
  }

  // mermaidValue gives the MermaidValue of what jsonDecode gives, and refuses anything else.
  final config = mermaidValue({
    'theme': 'forest',
    'flowchart': {'nodeSpacing': 80, 'htmlLabels': false},
    'list': [1.5, null, 'x'],
  });
  check(config.kind == MermaidValueKind.Mapping, 'mermaidValue of a Map is a mapping');
  final options = MermaidOptions()..siteConfig = config;
  check(
    renderSvg('flowchart LR\n  a --> b', mermaid: createMermaid(options: options)).contains('<svg'),
    'a site config of mermaidValue renders',
  );
  throws(() => mermaidValue({1: 'one'}), 'mermaidValue of a Map with an int key');
  throws(() => mermaidValue(Object()), 'mermaidValue of an Object');

  for (final problem in problems) {
    stderr.writeln(problem);
  }
  if (problems.isNotEmpty) {
    exit(1);
  }
  print('splash_the_musical: the entry functions hold');
}
