import 'dart:math' as math;
import 'dart:typed_data';

import 'package:path_parsing/path_parsing.dart';
import 'package:splash_the_musical/splash_the_musical.dart';
import 'package:xml/xml.dart';

/// What [measureSvg] reads from a drawing: its viewBox and the parts of its elements.
final class SvgMeasure {
  const SvgMeasure(this.viewBox, this.targets, [this.levelFrame]);

  /// The root's viewBox, or its width and height from the origin when it has none.
  final ViewerRect viewBox;

  /// The parts of the elements with a `data-id` or an `id`, in the order the drawing starts them, each with the bounds
  /// of what it draws in the viewBox's units. An element's id is its `data-id`, the diagram's id such as a node's
  /// name, or else its `id`.
  final List<HitTarget> targets;

  /// The paint of the first level the drawing has, or null for a drawing without one.
  final StmLevelFrame? levelFrame;
}

/// The paint of the frame that STM's LevelRenderer draws a level in, each colour as 0xAARRGGBB.
final class StmLevelFrame {
  const StmLevelFrame({
    required this.ground,
    required this.outline,
    required this.outlineWidth,
    required this.radius,
    required this.text,
  });

  /// The fill under the whole frame.
  final int ground;

  /// The colour and the width of the line around it, whose middle is half a unit inside the frame's box.
  final int outline;
  final double outlineWidth;

  /// The radius of the corners of that line.
  final double radius;

  /// The colour of the level's title.
  final int text;

  /// Reads the frame from the parts LevelRenderer names by their class. Null when one is missing or its colour is not
  /// written as `#rrggbb`.
  static StmLevelFrame? of(XmlElement root) {
    int? ground;
    int? text;
    for (final element in root.descendantElements) {
      switch (element.getAttribute('class')) {
        case 'stm-level-ground':
          ground ??= _colour(element.getAttribute('fill'));
        case 'stm-level-title':
          text ??= _colour(element.getAttribute('fill'));
        case 'stm-level-frame':
          final outline = _colour(element.getAttribute('stroke'));
          return ground == null || text == null || outline == null
              ? null
              : StmLevelFrame(
                  ground: ground,
                  outline: outline,
                  outlineWidth: _number(element.getAttribute('stroke-width')) ?? 1,
                  radius: _attribute(element, 'rx'),
                  text: text,
                );
      }
    }
    return null;
  }

  static int? _colour(String? text) {
    final rgb = text != null && text.length == 7 && text.startsWith('#')
        ? int.tryParse(text.substring(1), radix: 16)
        : null;
    return rgb == null ? null : 0xFF000000 | rgb;
  }
}

/// Measures the attribute output, SvgOutput.attributes, which neither RenderedSvg nor AnimatedSvg gives the bounds of.
/// A text is measured with [measurer], the one STM sized the labels with. A path's bounds are those of its points and
/// control points, which hold the curve.
SvgMeasure measureSvg(String svg, ITextMeasurer measurer) {
  final root = XmlDocument.parse(svg).rootElement;
  final viewBox = _viewBox(root);
  final measuring = _Measuring(measurer);
  measuring.children(root, _Affine.identity, const _Inherited());
  final targets = <HitTarget>[];
  for (final part in measuring.parts) {
    final box = part.box;
    if (box != null) {
      targets.add(HitTarget(part.id, ViewerRect(box.left, box.top, box.right - box.left, box.bottom - box.top)));
    }
  }
  return SvgMeasure(viewBox, targets, StmLevelFrame.of(root));
}

ViewerRect _viewBox(XmlElement root) {
  final numbers = _numbers(root.getAttribute('viewBox') ?? '');
  if (numbers.length == 4) {
    return ViewerRect(numbers[0], numbers[1], numbers[2], numbers[3]);
  }
  return ViewerRect(0, 0, _number(root.getAttribute('width')) ?? 300, _number(root.getAttribute('height')) ?? 150);
}

const _notDrawn = {
  'defs',
  'clipPath',
  'mask',
  'marker',
  'linearGradient',
  'radialGradient',
  'pattern',
  'symbol',
  'title',
  'desc',
  'metadata',
  'style',
  'filter',
};

final class _Part {
  _Part(this.id);

  final String id;
  _Box? box;
}

final class _Measuring {
  _Measuring(this.measurer);

  final ITextMeasurer measurer;
  final parts = <_Part>[];

  _Box? children(XmlElement element, _Affine transform, _Inherited inherited) {
    _Box? box;
    for (final child in element.childElements) {
      box = _Box.union(box, this.element(child, transform, inherited));
    }
    return box;
  }

  _Box? element(XmlElement element, _Affine parent, _Inherited inherited) {
    final name = element.localName;
    if (_notDrawn.contains(name) || element.getAttribute('display') == 'none') {
      return null;
    }
    final id = element.getAttribute('data-id') ?? element.getAttribute('id');
    final part = id == null || id.isEmpty ? null : _Part(id);
    if (part != null) {
      parts.add(part);
    }
    final transform = parent.times(_Affine.parse(element.getAttribute('transform')));
    final own = inherited.of(element);
    final box = switch (name) {
      'rect' || 'image' => _rect(element, transform),
      'circle' => _ellipse(element, transform, 'r', 'r'),
      'ellipse' => _ellipse(element, transform, 'rx', 'ry'),
      'line' => _Box.ofPoints(transform, [
        _attribute(element, 'x1'),
        _attribute(element, 'y1'),
        _attribute(element, 'x2'),
        _attribute(element, 'y2'),
      ]),
      'polyline' || 'polygon' => _Box.ofPoints(transform, _numbers(element.getAttribute('points') ?? '')),
      'path' => _path(element, transform),
      'text' => _text(element, transform, own),
      _ => children(element, transform, own),
    };
    part?.box = box;
    return box;
  }

  _Box? _text(XmlElement text, _Affine transform, _Inherited inherited) {
    var x = _attribute(text, 'x');
    var y = _attribute(text, 'y');
    final spans = text.childElements.where((child) => child.localName == 'tspan').toList();
    if (spans.isEmpty) {
      return _line(text.innerText, x, y, transform, inherited);
    }
    _Box? box;
    for (final span in spans) {
      final own = inherited.of(span);
      x = _number(span.getAttribute('x')) ?? x;
      y = _number(span.getAttribute('y')) ?? y;
      box = _Box.union(box, _line(span.innerText, x, y, transform, own));
    }
    return box;
  }

  _Box? _line(String text, double x, double y, _Affine transform, _Inherited inherited) {
    if (text.trim().isEmpty) {
      return null;
    }
    final font = FontSpec.ofStringDoubleIntFontStyle(inherited.family, inherited.size, inherited.weight, 0);
    final metrics = measurer.measure(Uint16List.fromList(text.codeUnits), 0, text.length, font);
    final left = switch (inherited.anchor) {
      'middle' => x - metrics.width / 2,
      'end' => x - metrics.width,
      _ => x,
    };
    return _Box.ofPoints(transform, [left, y - metrics.ascent, left + metrics.width, y + metrics.descent]);
  }
}

_Box? _rect(XmlElement element, _Affine transform) {
  final x = _attribute(element, 'x');
  final y = _attribute(element, 'y');
  final width = _attribute(element, 'width');
  final height = _attribute(element, 'height');
  if (width <= 0 && height <= 0) {
    return null;
  }
  return _Box.ofPoints(transform, [x, y, x + width, y, x, y + height, x + width, y + height]);
}

_Box? _ellipse(XmlElement element, _Affine transform, String rx, String ry) {
  final cx = _attribute(element, 'cx');
  final cy = _attribute(element, 'cy');
  final a = _attribute(element, rx);
  final b = _attribute(element, ry);
  if (a <= 0 && b <= 0) {
    return null;
  }
  return _Box.ofPoints(transform, [cx - a, cy - b, cx + a, cy - b, cx - a, cy + b, cx + a, cy + b]);
}

_Box? _path(XmlElement element, _Affine transform) {
  final d = element.getAttribute('d');
  if (d == null || d.trim().isEmpty) {
    return null;
  }
  final points = _PathPoints();
  try {
    writeSvgPathDataToPath(d, points);
  } on Object {
    return null;
  }
  return _Box.ofPoints(transform, points.values);
}

final class _PathPoints extends PathProxy {
  final values = <double>[];

  @override
  void moveTo(double x, double y) => values.addAll([x, y]);

  @override
  void lineTo(double x, double y) => values.addAll([x, y]);

  @override
  void cubicTo(double x1, double y1, double x2, double y2, double x3, double y3) =>
      values.addAll([x1, y1, x2, y2, x3, y3]);

  @override
  void close() {}
}

/// The font and anchor a text inherits from its ancestors.
final class _Inherited {
  const _Inherited({this.family = 'Liberation Sans', this.size = 16, this.weight = 400, this.anchor = 'start'});

  final String family;
  final double size;
  final int weight;
  final String anchor;

  _Inherited of(XmlElement element) {
    final family = element.getAttribute('font-family');
    final size = _number(element.getAttribute('font-size'));
    final weight = element.getAttribute('font-weight');
    final anchor = element.getAttribute('text-anchor');
    if (family == null && size == null && weight == null && anchor == null) {
      return this;
    }
    return _Inherited(
      family: family ?? this.family,
      size: size ?? this.size,
      weight: switch (weight) {
        null => this.weight,
        'bold' || 'bolder' => 700,
        'normal' => 400,
        _ => int.tryParse(weight) ?? this.weight,
      },
      anchor: anchor ?? this.anchor,
    );
  }
}

final class _Box {
  const _Box(this.left, this.top, this.right, this.bottom);

  final double left;
  final double top;
  final double right;
  final double bottom;

  static _Box? union(_Box? a, _Box? b) {
    if (a == null) {
      return b;
    }
    if (b == null) {
      return a;
    }
    return _Box(
      math.min(a.left, b.left),
      math.min(a.top, b.top),
      math.max(a.right, b.right),
      math.max(a.bottom, b.bottom),
    );
  }

  /// The box of the points, x and y in turn, after the transform.
  static _Box? ofPoints(_Affine transform, List<double> xy) {
    if (xy.length < 2) {
      return null;
    }
    var left = double.infinity;
    var top = double.infinity;
    var right = double.negativeInfinity;
    var bottom = double.negativeInfinity;
    for (var i = 0; i + 1 < xy.length; i += 2) {
      final x = transform.a * xy[i] + transform.c * xy[i + 1] + transform.e;
      final y = transform.b * xy[i] + transform.d * xy[i + 1] + transform.f;
      left = math.min(left, x);
      top = math.min(top, y);
      right = math.max(right, x);
      bottom = math.max(bottom, y);
    }
    if (!left.isFinite || !top.isFinite || !right.isFinite || !bottom.isFinite) {
      return null;
    }
    return _Box(left, top, right, bottom);
  }
}

/// An SVG transform: the point (x, y) goes to (a x + c y + e, b x + d y + f).
final class _Affine {
  const _Affine(this.a, this.b, this.c, this.d, this.e, this.f);

  static const identity = _Affine(1, 0, 0, 1, 0, 0);

  final double a;
  final double b;
  final double c;
  final double d;
  final double e;
  final double f;

  /// This transform after [other] is applied: other's point drawn in this one's space.
  _Affine times(_Affine other) {
    if (identical(other, identity)) {
      return this;
    }
    return _Affine(
      a * other.a + c * other.b,
      b * other.a + d * other.b,
      a * other.c + c * other.d,
      b * other.c + d * other.d,
      a * other.e + c * other.f + e,
      b * other.e + d * other.f + f,
    );
  }

  /// The transform list of an attribute: translate, scale, rotate, skewX, skewY and matrix. A function it cannot read
  /// ends the list there, as a browser drops the attribute.
  static _Affine parse(String? text) {
    if (text == null) {
      return identity;
    }
    var result = identity;
    var at = 0;
    while (true) {
      final open = text.indexOf('(', at);
      if (open < 0) {
        return result;
      }
      final close = text.indexOf(')', open);
      if (close < 0) {
        return identity;
      }
      final name = text.substring(at, open).replaceAll(',', ' ').trim();
      final v = _numbers(text.substring(open + 1, close));
      final next = switch ((name, v.length)) {
        ('translate', 1) => _Affine(1, 0, 0, 1, v[0], 0),
        ('translate', 2) => _Affine(1, 0, 0, 1, v[0], v[1]),
        ('scale', 1) => _Affine(v[0], 0, 0, v[0], 0, 0),
        ('scale', 2) => _Affine(v[0], 0, 0, v[1], 0, 0),
        ('rotate', 1) => _rotation(v[0]),
        ('rotate', 3) => _Affine(
          1,
          0,
          0,
          1,
          v[1],
          v[2],
        ).times(_rotation(v[0])).times(_Affine(1, 0, 0, 1, -v[1], -v[2])),
        ('skewX', 1) => _Affine(1, 0, math.tan(v[0] * math.pi / 180), 1, 0, 0),
        ('skewY', 1) => _Affine(1, math.tan(v[0] * math.pi / 180), 0, 1, 0, 0),
        ('matrix', 6) => _Affine(v[0], v[1], v[2], v[3], v[4], v[5]),
        _ => null,
      };
      if (next == null) {
        return identity;
      }
      result = result.times(next);
      at = close + 1;
    }
  }

  static _Affine _rotation(double degrees) {
    final r = degrees * math.pi / 180;
    final cos = math.cos(r);
    final sin = math.sin(r);
    return _Affine(cos, sin, -sin, cos, 0, 0);
  }
}

double _attribute(XmlElement element, String name) => _number(element.getAttribute(name)) ?? 0;

/// The number at the start of an attribute's value, with a unit such as px after it.
double? _number(String? text) {
  if (text == null) {
    return null;
  }
  final numbers = _numbers(text);
  return numbers.isEmpty ? null : numbers[0];
}

/// The numbers of a list such as a viewBox, points or a transform's arguments, apart by spaces, commas or signs.
List<double> _numbers(String text) {
  final numbers = <double>[];
  var i = 0;
  while (i < text.length) {
    final start = i;
    var c = text.codeUnitAt(i);
    if (c == 0x2B || c == 0x2D) {
      i++;
    }
    var digits = false;
    var dot = false;
    while (i < text.length) {
      c = text.codeUnitAt(i);
      if (c >= 0x30 && c <= 0x39) {
        digits = true;
      } else if (c == 0x2E && !dot) {
        dot = true;
      } else if ((c == 0x65 || c == 0x45) && digits) {
        i++;
        if (i < text.length && (text.codeUnitAt(i) == 0x2B || text.codeUnitAt(i) == 0x2D)) {
          i++;
        }
        continue;
      } else {
        break;
      }
      i++;
    }
    if (digits) {
      numbers.add(double.parse(text.substring(start, i)));
    } else {
      i = start + 1;
    }
  }
  return numbers;
}
