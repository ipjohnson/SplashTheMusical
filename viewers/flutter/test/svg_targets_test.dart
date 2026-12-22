import 'dart:typed_data';

import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:splash_the_musical_viewer/src/svg_targets.dart';

/// A measurer whose every character is 10 wide, with an ascent of 8 and a descent of 2.
final class _TenWide implements ITextMeasurer {
  @override
  TextMetrics measure(Uint16List text, int offset, int length, FontSpec font) =>
      TextMetrics.ofDoubleDoubleDouble(10.0 * length, 8, 2);
}

SvgMeasure _measure(String body, {String root = 'viewBox="-8 -8 200 100"'}) =>
    measureSvg('<svg xmlns="http://www.w3.org/2000/svg" $root>$body</svg>', _TenWide());

List<double> _box(SvgMeasure measure, String id) {
  final bounds = HitIndex(measure.targets).bounds(id)!;
  return [bounds.x, bounds.y, bounds.width, bounds.height];
}

void main() {
  test('reads the viewBox, or the width and height from the origin, or 300 by 150', () {
    final viewBox = _measure('').viewBox;
    expect([viewBox.x, viewBox.y, viewBox.width, viewBox.height], [-8, -8, 200, 100]);
    final sized = _measure('', root: 'width="120px" height="40"').viewBox;
    expect([sized.x, sized.y, sized.width, sized.height], [0, 0, 120, 40]);
    final bare = _measure('', root: '').viewBox;
    expect([bare.width, bare.height], [300, 150]);
  });

  test('names a part by its data-id before its id, in the order the drawing starts them', () {
    final measure = _measure(
      '<g id="mermaid-flowchart-A-0" data-id="A"><rect x="0" y="0" width="10" height="10"/></g>'
      '<g id="only-id"><circle cx="50" cy="50" r="5"/></g>'
      '<g><rect width="5" height="5"/></g>',
    );
    expect(measure.targets.map((t) => t.id), ['A', 'only-id']);
  });

  test('applies the transforms of the element and its ancestors', () {
    final measure = _measure(
      '<g transform="translate(100, 20)"><g data-id="n" transform="scale(2)">'
      '<rect x="-5" y="-5" width="10" height="10"/></g></g>'
      '<rect data-id="r" x="0" y="0" width="10" height="20" transform="rotate(90)"/>'
      '<rect data-id="about" x="0" y="0" width="10" height="10" transform="rotate(180, 10, 10)"/>'
      '<rect data-id="m" width="10" height="10" transform="matrix(1,0,0,1,30,40)"/>'
      '<g transform="translate(1 2) scale(3)"><line data-id="l" x1="0" y1="0" x2="1" y2="1"/></g>',
    );
    expect(_box(measure, 'n'), [90, 10, 20, 20]);
    expect(_box(measure, 'r').map((v) => v.roundToDouble()), [-20, 0, 20, 10]);
    expect(_box(measure, 'about').map((v) => v.roundToDouble()), [10, 10, 10, 10]);
    expect(_box(measure, 'm'), [30, 40, 10, 10]);
    expect(_box(measure, 'l'), [1, 2, 3, 3]);
  });

  test('measures circles, ellipses, polygons and paths with their control points', () {
    final measure = _measure(
      '<circle data-id="c" cx="10" cy="10" r="5"/>'
      '<ellipse data-id="e" cx="10" cy="10" rx="8" ry="4"/>'
      '<polygon data-id="p" points="0,0 20,5 10,30"/>'
      '<path data-id="q" d="M0,0 L10,0 C20,0 20,20 10,20 Z"/>'
      '<path data-id="rel" d="m5 5 h10 v10"/>',
    );
    expect(_box(measure, 'c'), [5, 5, 10, 10]);
    expect(_box(measure, 'e'), [2, 6, 16, 8]);
    expect(_box(measure, 'p'), [0, 0, 20, 30]);
    expect(_box(measure, 'q'), [0, 0, 20, 20]);
    expect(_box(measure, 'rel'), [5, 5, 10, 10]);
  });

  test('measures text with the measurer, its anchor and its tspans', () {
    final measure = _measure(
      '<g text-anchor="middle"><text data-id="t" font-size="14"><tspan x="50" y="20">abcd</tspan>'
      '<tspan x="50" y="40">ab</tspan></text></g>'
      '<text data-id="end" x="100" y="10" text-anchor="end">abc</text>'
      '<text data-id="blank" x="0" y="0"> </text>',
    );
    expect(_box(measure, 't'), [30, 12, 40, 30]);
    expect(_box(measure, 'end'), [70, 2, 30, 10]);
    expect(measure.targets.map((t) => t.id), isNot(contains('blank')));
  });

  test('leaves out what is not drawn: definitions, hidden elements and empty shapes', () {
    final measure = _measure(
      '<defs><rect data-id="d" width="10" height="10"/></defs>'
      '<clipPath id="clip"><rect width="10" height="10"/></clipPath>'
      '<g data-id="hidden" display="none"><rect width="10" height="10"/></g>'
      '<rect data-id="empty" width="0" height="0"/>'
      '<g data-id="group"><rect x="1" y="1" width="2" height="2"/><rect x="10" y="10" width="2" height="2"/></g>',
    );
    expect(measure.targets.map((t) => t.id), ['group']);
    expect(_box(measure, 'group'), [1, 1, 11, 11]);
  });

  test('gives a path it cannot read and a transform it cannot read no bounds and no transform', () {
    final measure = _measure(
      '<path data-id="bad" d="M0,0 L"/>'
      '<rect data-id="skew" width="10" height="10" transform="perspective(3)"/>',
    );
    expect(_box(measure, 'skew'), [0, 0, 10, 10]);
    expect(HitIndex(measure.targets).bounds('bad'), isNull);
  });
}
