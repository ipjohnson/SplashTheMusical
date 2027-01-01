import 'package:flutter/foundation.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_collapse_painter.dart' show motionProgress, withOpacity;
import 'stm_outline_painter.dart';
import 'svg_targets.dart' show StmLevelFrame;

/// Plays the viewer kernel's DrillPlan from one level's drawing to the next. Both drawings have the frame's size and
/// place. Each band of the plan, the bar of breadcrumbs and the body under it, is clipped to its box, and each drawing's
/// band slides along x and fades as its DrillSlide says. A band with no slide, and everything outside both boxes, is the
/// new drawing's, still. Every box of the plan is in the diagram's units.
///
/// With [outline], the two drawings are outlines, each as tall as its rows. The frame is then drawn once, from the old
/// height to the new one, and the bands slide inside it. An outline at the root has no crumbs, so its head, which starts
/// at the frame's top, is of its body.
final class StmDrillPainter extends CustomPainter {
  StmDrillPainter({
    required this.before,
    required this.beforeBox,
    required this.after,
    required this.afterBox,
    required this.plan,
    required this.time,
    this.outline,
  }) : super(repaint: time);

  /// The drawing of the level the move left, and its viewBox.
  final PictureInfo before;
  final ViewerRect beforeBox;

  /// The drawing of the level the move drew, and its viewBox.
  final PictureInfo after;
  final ViewerRect afterBox;

  final DrillPlan plan;

  /// The seconds since the slide started, or null once it ended, when [after] is drawn alone.
  final ValueListenable<double?> time;

  /// What a slide between two outlines needs besides the plan, or null for levels drawn alone.
  final StmOutlineSlide? outline;

  @override
  void paint(Canvas canvas, Size size) {
    final own = after.size;
    if (own.width > 0 && own.height > 0 && own != size) {
      canvas.scale(size.width / own.width, size.height / own.height);
    }
    final t = time.value;
    if (t == null) {
      canvas.drawPicture(after.picture);
      return;
    }
    if (outline case final outline?) {
      _outlines(canvas, outline, t);
      return;
    }
    final bar = _local(plan.bar);
    final body = _local(plan.body);
    canvas.save();
    canvas.clipPath(
      Path()
        ..fillType = PathFillType.evenOdd
        ..addRect(Offset.zero & Size(afterBox.width, afterBox.height))
        ..addRect(bar)
        ..addRect(body),
      doAntiAlias: false,
    );
    canvas.drawPicture(after.picture);
    canvas.restore();
    _band(canvas, DrillBand.Bar, bar, t);
    _band(canvas, DrillBand.Body, body, t);
  }

  void _band(Canvas canvas, int band, Rect box, double t) {
    canvas.save();
    canvas.clipRect(box, doAntiAlias: false);
    var moved = false;
    for (final slide in plan.slides) {
      if (slide.band != band) {
        continue;
      }
      moved = true;
      _slide(canvas, slide, t, null);
    }
    if (!moved) {
      canvas.drawPicture(after.picture);
    }
    canvas.restore();
  }

  void _slide(Canvas canvas, DrillSlide slide, double t, RRect? part) {
    final e = motionProgress(t, slide.begin, slide.end);
    final x = slide.fromX + (slide.toX - slide.fromX) * e;
    final opacity = slide.fromOpacity + (slide.toOpacity - slide.fromOpacity) * e;
    final picture = slide.leaving ? before : after;
    final origin = slide.leaving ? beforeBox : afterBox;
    canvas.save();
    canvas.translate(x + origin.x - afterBox.x, origin.y - afterBox.y);
    if (part != null) {
      canvas.clipRRect(part);
    }
    withOpacity(canvas, opacity, () => canvas.drawPicture(picture.picture));
    canvas.restore();
  }

  void _outlines(Canvas canvas, StmOutlineSlide outline, double t) {
    final e = motionProgress(t, 0, DrillTransition.Duration);
    final height = beforeBox.height + (afterBox.height - beforeBox.height) * e;
    paintOutlineFrame(canvas, outline.frame, afterBox.width, height, () {
      for (final band in const [DrillBand.Body, DrillBand.Bar]) {
        var moved = false;
        for (final slide in plan.slides) {
          if (slide.band == band) {
            moved = true;
            _outlineBand(canvas, band, slide.leaving, (part) => _slide(canvas, slide, t, part));
          }
        }
        if (!moved) {
          _outlineBand(canvas, band, false, (_) => canvas.drawPicture(after.picture));
        }
      }
    });
  }

  /// Draws a band of one of two outlines in the band's box. [draw] takes the inside of that drawing's own frame, whose
  /// line does not slide with the band.
  void _outlineBand(Canvas canvas, int band, bool leaving, void Function(RRect inside) draw) {
    final headed = leaving ? outline!.beforeHasCrumbs : outline!.afterHasCrumbs;
    if (band == DrillBand.Bar && !headed) {
      return;
    }
    final own = leaving ? beforeBox : afterBox;
    final box = band == DrillBand.Bar ? plan.bar : (headed ? plan.body : plan.bar.union(plan.body));
    canvas.save();
    canvas.clipRect(_local(box), doAntiAlias: false);
    final radius = Radius.circular(outline!.frame.radius);
    draw(RRect.fromLTRBR(0.5, 0.5, own.width - 0.5, own.height - 0.5, radius).deflate(1.5));
    canvas.restore();
  }

  /// A box of the plan in the new drawing's picture, which starts at its viewBox's corner.
  Rect _local(ViewerRect box) => Rect.fromLTWH(box.x - afterBox.x, box.y - afterBox.y, box.width, box.height);

  @override
  bool shouldRepaint(StmDrillPainter oldDelegate) =>
      oldDelegate.before != before || oldDelegate.after != after || oldDelegate.plan != plan;
}

/// The frame of the two outlines a drill slides between, and whether each draws the bar of breadcrumbs.
final class StmOutlineSlide {
  const StmOutlineSlide(this.frame, {required this.beforeHasCrumbs, required this.afterHasCrumbs});

  final StmLevelFrame frame;
  final bool beforeHasCrumbs;
  final bool afterHasCrumbs;

  /// Of the two drawings' levels, or null unless both are outlines.
  static StmOutlineSlide? of(DiagramLevel? before, DiagramLevel? after, StmLevelFrame? frame) {
    final from = before?.outline;
    final to = after?.outline;
    return from == null || to == null || frame == null
        ? null
        : StmOutlineSlide(frame, beforeHasCrumbs: from.head.y > 0, afterHasCrumbs: to.head.y > 0);
  }
}
