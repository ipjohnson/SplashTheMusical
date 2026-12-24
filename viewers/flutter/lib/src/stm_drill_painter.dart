import 'package:flutter/foundation.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_collapse_painter.dart' show collapseEasing;

/// Plays the viewer kernel's DrillPlan from one level's drawing to the next. Both drawings have the frame's size and
/// place. Each band of the plan, the bar of breadcrumbs and the body under it, is clipped to its box, and each drawing's
/// band slides along x and fades as its DrillSlide says. A band with no slide, and everything outside both boxes, is the
/// new drawing's, still. Every box of the plan is in the diagram's units.
final class StmDrillPainter extends CustomPainter {
  StmDrillPainter({
    required this.before,
    required this.beforeBox,
    required this.after,
    required this.afterBox,
    required this.plan,
    required this.time,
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
      final e = _progress(t, slide.begin, slide.end);
      final x = slide.fromX + (slide.toX - slide.fromX) * e;
      final opacity = slide.fromOpacity + (slide.toOpacity - slide.fromOpacity) * e;
      if (opacity <= 0) {
        continue;
      }
      final picture = slide.leaving ? before : after;
      final origin = slide.leaving ? beforeBox : afterBox;
      canvas.save();
      canvas.translate(x + origin.x - afterBox.x, origin.y - afterBox.y);
      if (opacity >= 1) {
        canvas.drawPicture(picture.picture);
      } else {
        canvas.saveLayer(null, Paint()..color = Color.fromRGBO(0, 0, 0, opacity));
        canvas.drawPicture(picture.picture);
        canvas.restore();
      }
      canvas.restore();
    }
    if (!moved) {
      canvas.drawPicture(after.picture);
    }
    canvas.restore();
  }

  /// A box of the plan in the new drawing's picture, which starts at its viewBox's corner.
  Rect _local(ViewerRect box) => Rect.fromLTWH(box.x - afterBox.x, box.y - afterBox.y, box.width, box.height);

  static double _progress(double t, double begin, double end) {
    if (!(end > begin)) {
      return t >= end ? 1 : 0;
    }
    return collapseEasing.transform(((t - begin) / (end - begin)).clamp(0.0, 1.0));
  }

  @override
  bool shouldRepaint(StmDrillPainter oldDelegate) =>
      oldDelegate.before != before || oldDelegate.after != after || oldDelegate.plan != plan;
}
