import 'dart:ui' as ui;

import 'package:flutter/foundation.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:path_parsing/path_parsing.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_drawing.dart';

/// The pictures of an animation's base and layers, decoded once, and the shape of each layer a track redraws.
final class StmAnimationPictures {
  StmAnimationPictures._(this.base, this.layers, this.shapes, this.fixed);

  final PictureInfo base;
  final List<PictureInfo> layers;
  final List<StmShapePictures?> shapes;

  /// Whether each layer stays where it is when the view moves, as the frame around a picture does.
  final List<bool> fixed;

  static Future<StmAnimationPictures> load(StmAnimation animation) async {
    final animated = animation.animated;
    final base = await _loadSvg(animated.base_);
    final layers = <PictureInfo>[];
    final shapes = <StmShapePictures?>[];
    try {
      for (final layer in animated.layers) {
        layers.add(await _loadSvg(layer.svg));
        final shape = layer.shape;
        shapes.add(shape == null ? null : await StmShapePictures._load(shape));
      }
    } on Object {
      base.picture.dispose();
      for (final layer in layers) {
        layer.picture.dispose();
      }
      for (final shape in shapes) {
        shape?.dispose();
      }
      rethrow;
    }
    return StmAnimationPictures._(base, layers, shapes, [for (final layer in animated.layers) layer.fixed_]);
  }

  void dispose() {
    base.picture.dispose();
    for (final layer in layers) {
      layer.picture.dispose();
    }
    for (final shape in shapes) {
      shape?.dispose();
    }
  }
}

/// A layer cut at its shape: the pictures before it, of it, of its markers and after them, and its outline as a Path in
/// its own coordinates with the transform to the root's.
final class StmShapePictures {
  StmShapePictures._(this.before, this.shape, this.markers, this.after, this.outline, this.toRoot, this.fills);

  final PictureInfo before;
  final PictureInfo shape;
  final PictureInfo markers;
  final PictureInfo after;
  final ui.Path outline;
  final Float64List toRoot;

  /// Whether the shape has an inside to fill: a `line` has none.
  final bool fills;

  final _paths = <String, ui.Path>{};

  static Future<StmShapePictures> _load(AnimatedShape shape) async {
    final m = shape.toRoot;
    return StmShapePictures._(
      await _loadSvg(shape.before),
      await _loadSvg(shape.shapeSvg),
      await _loadSvg(shape.markers),
      await _loadSvg(shape.after),
      svgPath(shape.outline),
      Float64List.fromList([m.a, m.b, 0, 0, m.c, m.d, 0, 0, 0, 0, 1, 0, m.e, m.f, 0, 1]),
      shape.name != 'line',
    );
  }

  /// The Path of path data in the shape's coordinates, kept for the next frame that draws it.
  ui.Path path(String data) => _paths[data] ??= svgPath(data);

  void dispose() {
    before.picture.dispose();
    shape.picture.dispose();
    markers.picture.dispose();
    after.picture.dispose();
  }
}

Future<PictureInfo> _loadSvg(String svg) => vg.loadPicture(SvgStringLoader(svg), null);

/// Draws an animation's base and layers at the frame [frame] holds, in the viewBox's coordinates moved to its corner,
/// as AnimatedSvg.frameAt draws the still at that time, and [still] while it holds none.
final class StmAnimationPainter extends CustomPainter {
  StmAnimationPainter(this.pictures, this.still, this.frame, this.viewBox) : super(repaint: frame);

  final StmAnimationPictures pictures;
  final PictureInfo still;
  final ValueListenable<AnimationFrame?> frame;
  final ViewerRect viewBox;

  @override
  void paint(Canvas canvas, Size size) {
    final state = frame.value;
    final own = (state == null ? still : pictures.base).size;
    if (own.width > 0 && own.height > 0 && own != size) {
      canvas.scale(size.width / own.width, size.height / own.height);
    }
    if (state == null) {
      canvas.drawPicture(still.picture);
      return;
    }
    final view = state.view;
    canvas.save();
    if (view != null) {
      _moveView(canvas, view);
    }
    canvas.drawPicture(pictures.base.picture);
    canvas.restore();
    final layers = pictures.layers;
    for (var i = 0; i < layers.length; i++) {
      final layer = state.layers[i];
      if (layer.opacity <= 0) {
        continue;
      }
      canvas.save();
      if (view != null && !pictures.fixed[i]) {
        _moveView(canvas, view);
      }
      final transform = layer.transform;
      if (transform != null) {
        _inRoot(canvas, () => canvas.transform(_matrix(transform)));
      }
      if (layer.opacity < 1) {
        canvas.saveLayer(null, Paint()..color = Color.fromRGBO(0, 0, 0, layer.opacity));
      }
      final shape = pictures.shapes[i];
      if (shape != null && (layer.paint != null || layer.marks.isNotEmpty)) {
        canvas.drawPicture(shape.before.picture);
        final paint = layer.paint;
        if (paint == null) {
          canvas.drawPicture(shape.shape.picture);
        } else {
          _inShape(canvas, shape, () => _drawShape(canvas, shape, paint));
        }
        canvas.drawPicture(shape.markers.picture);
        if (layer.marks.isNotEmpty) {
          _inShape(canvas, shape, () => _drawMarks(canvas, shape, layer.marks));
        }
        canvas.drawPicture(shape.after.picture);
      } else {
        canvas.drawPicture(layers[i].picture);
      }
      if (layer.opacity < 1) {
        canvas.restore();
      }
      canvas.restore();
    }
  }

  /// Moves what is drawn next as [view] does, cut off at the edge of its box.
  void _moveView(Canvas canvas, AnimationView view) {
    _inRoot(canvas, () {
      final box = view.box;
      if (box != null) {
        canvas.clipRect(Rect.fromLTWH(box.x, box.y, box.width, box.height));
      }
      canvas.translate(view.x, view.y);
      canvas.scale(view.scale);
    });
  }

  /// Runs [apply] on the canvas in the root's coordinates, whose viewBox corner the pictures draw at the origin.
  void _inRoot(Canvas canvas, void Function() apply) {
    canvas.translate(-viewBox.x, -viewBox.y);
    apply();
    canvas.translate(viewBox.x, viewBox.y);
  }

  void _inShape(Canvas canvas, StmShapePictures shape, void Function() draw) {
    canvas.save();
    canvas.translate(-viewBox.x, -viewBox.y);
    canvas.transform(shape.toRoot);
    draw();
    canvas.restore();
  }

  static void _drawShape(Canvas canvas, StmShapePictures shape, AnimationShapePaint paint) {
    final fill = paint.fill;
    if (fill != null && shape.fills && paint.fillOpacity > 0) {
      canvas.drawPath(
        shape.outline,
        Paint()
          ..style = PaintingStyle.fill
          ..color = _colour(fill, paint.fillOpacity),
      );
    }
    final stroke = paint.stroke;
    if (stroke != null && paint.strokeOpacity > 0 && paint.strokeWidth > 0) {
      final dashes = paint.dashes;
      canvas.drawPath(
        dashes == null ? shape.outline : dashPath(shape.outline, dashes, paint.dashOffset),
        Paint()
          ..style = PaintingStyle.stroke
          ..strokeWidth = paint.strokeWidth
          ..color = _colour(stroke, paint.strokeOpacity),
      );
    }
  }

  static void _drawMarks(Canvas canvas, StmShapePictures shape, List<AnimationMark> marks) {
    for (final mark in marks) {
      final highlight = mark.highlight;
      if (highlight != null && highlight.opacity > 0) {
        final path = shape.path(highlight.path);
        final dashes = highlight.dashes;
        canvas.drawPath(
          dashes == null ? path : dashPath(path, dashes, highlight.dashOffset),
          Paint()
            ..style = PaintingStyle.stroke
            ..strokeWidth = highlight.width
            ..strokeCap = StrokeCap.round
            ..color = _colour(highlight.stroke, highlight.opacity),
        );
      }
      final dot = mark.dot;
      if (dot != null && dot.opacity > 0) {
        canvas.drawCircle(Offset(dot.x, dot.y), dot.radius, Paint()..color = _colour(dot.fill, dot.opacity));
      }
    }
  }

  static Float64List _matrix(AnimationMatrix m) =>
      Float64List.fromList([m.a, m.b, 0, 0, m.c, m.d, 0, 0, 0, 0, 1, 0, m.e, m.f, 0, 1]);

  static Color _colour(String hex, double opacity) {
    final rgb = int.parse(hex.substring(1, 7), radix: 16);
    return Color.fromARGB((opacity.clamp(0, 1) * 255).round(), (rgb >> 16) & 0xff, (rgb >> 8) & 0xff, rgb & 0xff);
  }

  @override
  bool shouldRepaint(StmAnimationPainter oldDelegate) =>
      oldDelegate.pictures != pictures ||
      oldDelegate.still != still ||
      oldDelegate.frame != frame ||
      oldDelegate.viewBox != viewBox;
}

/// The Path of SVG path data.
ui.Path svgPath(String data) {
  final proxy = _PathProxy();
  writeSvgPathDataToPath(data, proxy);
  return proxy.path;
}

final class _PathProxy extends PathProxy {
  final path = ui.Path();

  @override
  void close() => path.close();

  @override
  void cubicTo(double x1, double y1, double x2, double y2, double x3, double y3) =>
      path.cubicTo(x1, y1, x2, y2, x3, y3);

  @override
  void lineTo(double x, double y) => path.lineTo(x, y);

  @override
  void moveTo(double x, double y) => path.moveTo(x, y);
}

/// The dashes of [source] that a `stroke-dasharray` of [dashes] started at [offset] draws, as SVG reads them: an odd
/// count repeats, and a negative length or a pattern of no length draws the path solid.
ui.Path dashPath(ui.Path source, List<double> dashes, double offset) {
  if (dashes.isEmpty || dashes.any((d) => d < 0 || d.isNaN)) {
    return source;
  }
  final pattern = dashes.length.isOdd ? [...dashes, ...dashes] : dashes;
  final total = pattern.fold<double>(0, (sum, d) => sum + d);
  if (!(total > 0)) {
    return source;
  }
  final out = ui.Path();
  for (final metric in source.computeMetrics()) {
    var start = ((offset % total) + total) % total;
    var index = 0;
    while (start >= pattern[index]) {
      start -= pattern[index];
      index = (index + 1) % pattern.length;
    }
    var at = 0.0;
    var remaining = pattern[index] - start;
    while (at < metric.length) {
      final end = (at + remaining).clamp(0.0, metric.length);
      if (index.isEven && end > at) {
        out.addPath(metric.extractPath(at, end), Offset.zero);
      }
      at = end;
      index = (index + 1) % pattern.length;
      remaining = pattern[index];
    }
  }
  return out;
}
