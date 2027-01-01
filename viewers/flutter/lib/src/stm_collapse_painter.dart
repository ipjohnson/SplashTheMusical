import 'package:flutter/animation.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_animation_painter.dart';

/// The easing the web viewer gives each motion of a collapse, `cubic-bezier(0.4, 0, 0.2, 1)`.
const Curve collapseEasing = Cubic(0.4, 0, 0.2, 1);

/// How far a motion from [begin] to [end] is at the time [t], from 0 to 1, with [collapseEasing].
double motionProgress(double t, double begin, double end) {
  if (!(end > begin)) {
    return t >= end ? 1 : 0;
  }
  return collapseEasing.transform(((t - begin) / (end - begin)).clamp(0.0, 1.0));
}

/// Draws on a layer of the opacity, straight on the canvas at 1 and nothing at 0.
void withOpacity(Canvas canvas, double opacity, void Function() draw) {
  if (opacity <= 0) {
    return;
  }
  if (opacity >= 1) {
    draw();
    return;
  }
  canvas.saveLayer(null, Paint()..color = Color.fromRGBO(0, 0, 0, opacity));
  draw();
  canvas.restore();
}

/// A drawing's parts on layers of their own, decoded once, with the viewBox their pictures start at.
final class StmCollapseLayers {
  StmCollapseLayers(this.pictures, this.layers, this.parts, this.viewBox);

  final StmAnimationPictures pictures;
  final List<AnimatedLayer> layers;
  final Map<String, CollapsePart> parts;
  final ViewerRect viewBox;

  void dispose() => pictures.dispose();
}

/// Plays the viewer kernel's CollapsePlan from the old drawing's parts to the new one's, as viewers/web/src/collapse.ts
/// plays it in the browser: a node moves, a frame resizes and its title moves with its top, what appears fades in, and
/// copies of what left are drawn over the new drawing as they fade out. The layers between the parts, which hold the
/// lines and their labels, fade, the old ones out and the new ones in. Every box of the plan is in the new drawing's
/// units.
final class StmCollapsePainter extends CustomPainter {
  StmCollapsePainter({
    required this.before,
    required this.after,
    required this.plan,
    required this.time,
    required this.still,
  }) : super(repaint: time);

  final StmCollapseLayers before;
  final StmCollapseLayers after;
  final CollapsePlan plan;

  /// The seconds since the motion started, or null once it ended, when [still] is drawn.
  final ValueListenable<double?> time;
  final PictureInfo still;

  @override
  void paint(Canvas canvas, Size size) {
    final t = time.value;
    final own = (t == null ? still : after.pictures.base).size;
    if (own.width > 0 && own.height > 0 && own != size) {
      canvas.scale(size.width / own.width, size.height / own.height);
    }
    if (t == null) {
      canvas.drawPicture(still.picture);
      return;
    }
    final moves = <String, CollapseMotion>{};
    final ghosts = <CollapseMotion>[];
    for (final motion in plan.motions) {
      switch (motion.kind) {
        case CollapseMotionKind.Leave || CollapseMotionKind.Shrink:
          ghosts.add(motion);
        default:
          moves[motion.id] = motion;
      }
    }
    final lines = motionProgress(t, CollapseTransition.LateBegin, CollapseTransition.Duration);
    canvas.drawPicture(after.pictures.base.picture);
    for (var i = 0; i < after.layers.length; i++) {
      final id = after.layers[i].id;
      final picture = after.pictures.layers[i].picture;
      final motion = moves[id];
      if (motion != null) {
        _drawMoved(canvas, i, motion, t);
      } else if (after.parts.containsKey(id)) {
        canvas.drawPicture(picture);
      } else {
        withOpacity(canvas, lines, () => canvas.drawPicture(picture));
      }
    }
    final shiftX = plan.heldTo.x - plan.heldFrom.x;
    final shiftY = plan.heldTo.y - plan.heldFrom.y;
    canvas.save();
    canvas.translate(before.viewBox.x + shiftX - after.viewBox.x, before.viewBox.y + shiftY - after.viewBox.y);
    final oldLines = 0.6 * (1 - motionProgress(t, 0, CollapseTransition.EarlyEnd));
    for (var i = 0; i < before.layers.length; i++) {
      final id = before.layers[i].id;
      if (!before.parts.containsKey(id) && oldLines > 0) {
        withOpacity(canvas, oldLines, () => canvas.drawPicture(before.pictures.layers[i].picture));
      }
    }
    canvas.restore();
    for (final motion in ghosts) {
      _drawGhost(canvas, motion, t, shiftX, shiftY);
    }
  }

  void _drawMoved(Canvas canvas, int index, CollapseMotion motion, double t) {
    final e = motionProgress(t, motion.begin, motion.end);
    final picture = after.pictures.layers[index].picture;
    final shape = after.pictures.shapes[index];
    final framed = shape != null && after.parts[motion.id]?.isGroup == true;
    switch (motion.kind) {
      case CollapseMotionKind.Appear:
        withOpacity(canvas, e, () => canvas.drawPicture(picture));
      case CollapseMotionKind.Move || CollapseMotionKind.Grow when framed:
        final now = _lerp(motion.from, motion.to, e);
        canvas.drawPicture(shape.before.picture);
        canvas.save();
        canvas.transform(_boxToBox(_minus(motion.to, after.viewBox), _minus(now, after.viewBox)));
        canvas.drawPicture(shape.shape.picture);
        canvas.restore();
        canvas.drawPicture(shape.markers.picture);
        canvas.save();
        if (motion.kind == CollapseMotionKind.Move) {
          final dx = motion.from.x + motion.from.width / 2 - (motion.to.x + motion.to.width / 2);
          final dy = motion.from.y - motion.to.y;
          canvas.translate(dx * (1 - e), dy * (1 - e));
        }
        canvas.drawPicture(shape.after.picture);
        canvas.restore();
      default:
        final dx = motion.from.x + motion.from.width / 2 - (motion.to.x + motion.to.width / 2);
        final dy = motion.from.y + motion.from.height / 2 - (motion.to.y + motion.to.height / 2);
        canvas.save();
        canvas.translate(dx * (1 - e), dy * (1 - e));
        canvas.drawPicture(picture);
        canvas.restore();
    }
  }

  void _drawGhost(Canvas canvas, CollapseMotion motion, double t, double shiftX, double shiftY) {
    final e = motionProgress(t, motion.begin, motion.end);
    final opacity = motion.kind == CollapseMotionKind.Leave ? 1 - e : (e < 0.6 ? 1.0 : 1 - (e - 0.6) / 0.4);
    if (opacity <= 0) {
      return;
    }
    final offsetX = before.viewBox.x + shiftX - after.viewBox.x;
    final offsetY = before.viewBox.y + shiftY - after.viewBox.y;
    withOpacity(canvas, opacity, () {
      for (var i = 0; i < before.layers.length; i++) {
        if (before.layers[i].id != motion.id) {
          continue;
        }
        final shape = before.pictures.shapes[i];
        if (motion.kind == CollapseMotionKind.Shrink && shape != null) {
          canvas.save();
          canvas.translate(offsetX, offsetY);
          canvas.drawPicture(shape.before.picture);
          canvas.restore();
          // The copy's frame is drawn at the old box, which is the motion's from less the shift.
          final old = ViewerRect(motion.from.x - shiftX, motion.from.y - shiftY, motion.from.width, motion.from.height);
          canvas.save();
          canvas.transform(
            _boxToBox(_minus(old, before.viewBox), _minus(_lerp(motion.from, motion.to, e), after.viewBox)),
          );
          canvas.drawPicture(shape.shape.picture);
          canvas.restore();
          canvas.save();
          canvas.translate(offsetX, offsetY);
          canvas.drawPicture(shape.markers.picture);
          canvas.drawPicture(shape.after.picture);
          canvas.restore();
        } else {
          canvas.save();
          canvas.translate(offsetX, offsetY);
          canvas.drawPicture(before.pictures.layers[i].picture);
          canvas.restore();
        }
      }
    });
  }

  static ViewerRect _lerp(ViewerRect a, ViewerRect b, double e) => ViewerRect(
    a.x + (b.x - a.x) * e,
    a.y + (b.y - a.y) * e,
    a.width + (b.width - a.width) * e,
    a.height + (b.height - a.height) * e,
  );

  static ViewerRect _minus(ViewerRect box, ViewerRect origin) =>
      ViewerRect(box.x - origin.x, box.y - origin.y, box.width, box.height);

  /// The matrix that draws what is in the box [from] in the box [to].
  static Float64List _boxToBox(ViewerRect from, ViewerRect to) {
    final sx = from.width > 0 ? to.width / from.width : 1.0;
    final sy = from.height > 0 ? to.height / from.height : 1.0;
    return Float64List.fromList([sx, 0, 0, 0, 0, sy, 0, 0, 0, 0, 1, 0, to.x - from.x * sx, to.y - from.y * sy, 0, 1]);
  }

  @override
  bool shouldRepaint(StmCollapsePainter oldDelegate) =>
      oldDelegate.before != before ||
      oldDelegate.after != after ||
      oldDelegate.plan != plan ||
      oldDelegate.still != still;
}
