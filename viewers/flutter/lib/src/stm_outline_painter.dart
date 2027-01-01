import 'package:flutter/foundation.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_collapse_painter.dart' show motionProgress, withOpacity;
import 'svg_targets.dart' show StmLevelFrame;

/// Draws a level's frame of the size: its ground, then [content] clipped to the inside of its line, then the line.
void paintOutlineFrame(Canvas canvas, StmLevelFrame frame, double width, double height, void Function() content) {
  final line = RRect.fromLTRBR(0.5, 0.5, width - 0.5, height - 0.5, Radius.circular(frame.radius));
  canvas.drawRRect(line, Paint()..color = Color(frame.ground));
  canvas.save();
  canvas.clipRRect(line);
  content();
  canvas.restore();
  canvas.drawRRect(
    line,
    Paint()
      ..color = Color(frame.outline)
      ..style = PaintingStyle.stroke
      ..strokeWidth = frame.outlineWidth,
  );
}

/// The box of a band of the kernel's OutlinePlan at the time [t] of the motion.
ViewerRect bandAt(OutlineBand band, double t) {
  final e = motionProgress(t, band.begin, band.end);
  final from = band.from;
  final to = band.to;
  return ViewerRect(from.x + (to.x - from.x) * e, from.y + (to.y - from.y) * e, to.width, to.height);
}

/// Plays the viewer kernel's OutlinePlan from one drawing of an outline to the next, after a row opened or closed in
/// place: the frame's ground, the boxes of the new drawing that do not move, each band clipped to its box, and the
/// frame's line over them. The frame goes from the old height to the new one, and nothing is drawn outside it.
final class StmOutlinePainter extends CustomPainter {
  StmOutlinePainter({
    required this.before,
    required this.after,
    required this.frame,
    required this.plan,
    required this.time,
  }) : super(repaint: time);

  final PictureInfo before;
  final PictureInfo after;
  final StmLevelFrame frame;
  final OutlinePlan plan;

  /// The seconds since the motion started, or null once it ended, when [after] is drawn alone.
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
    final e = motionProgress(t, 0, OutlineTransition.Duration);
    final height = plan.fromHeight + (plan.toHeight - plan.fromHeight) * e;
    paintOutlineFrame(canvas, frame, own.width, height, () {
      for (final box in plan.still) {
        canvas.save();
        canvas.clipRect(Rect.fromLTWH(box.x, box.y, box.width, box.height), doAntiAlias: false);
        canvas.drawPicture(after.picture);
        canvas.restore();
      }
      for (final band in plan.bands) {
        final leaving = band.kind == OutlineBandKind.Leave;
        final cut = leaving ? band.from : band.to;
        final now = bandAt(band, t);
        final opacity =
            band.fromOpacity + (band.toOpacity - band.fromOpacity) * motionProgress(t, band.begin, band.end);
        canvas.save();
        canvas.translate(now.x - cut.x, now.y - cut.y);
        canvas.clipRect(Rect.fromLTWH(cut.x, cut.y, cut.width, cut.height));
        withOpacity(canvas, opacity, () => canvas.drawPicture((leaving ? before : after).picture));
        canvas.restore();
      }
    });
  }

  @override
  bool shouldRepaint(StmOutlinePainter oldDelegate) =>
      oldDelegate.before != before || oldDelegate.after != after || oldDelegate.plan != plan;
}

/// Draws the ring around the part of a level that Enter presses. A row that a motion moves takes its ring with it, and
/// a slide to another level shows none.
final class StmPartFocusPainter extends CustomPainter {
  StmPartFocusPainter({required this.box, required this.colour, required this.isRow, this.plan, required this.time})
    : super(repaint: time);

  final ViewerRect box;
  final Color colour;

  /// Whether the part is a row, whose ring lies inside the frame. Any other part's ring lies around it.
  final bool isRow;

  /// The motion of the rows that [time] is of, or null when it is a slide's.
  final OutlinePlan? plan;
  final ValueListenable<double?> time;

  @override
  void paint(Canvas canvas, Size size) {
    var y = box.y;
    final t = time.value;
    if (t != null && plan == null) {
      return;
    }
    if (t != null) {
      final middle = box.y + box.height / 2;
      for (final band in plan!.bands) {
        if (band.kind == OutlineBandKind.Move && middle >= band.to.y && middle < band.to.bottom) {
          y += bandAt(band, t).y - band.to.y;
        }
      }
    }
    canvas.drawRRect(
      RRect.fromRectAndRadius(
        Rect.fromLTWH(box.x, y, box.width, box.height).inflate(isRow ? -1.5 : 2),
        const Radius.circular(4),
      ),
      Paint()
        ..color = colour
        ..style = PaintingStyle.stroke
        ..strokeWidth = 2,
    );
  }

  @override
  bool shouldRepaint(StmPartFocusPainter oldDelegate) =>
      oldDelegate.box != box || oldDelegate.colour != colour || oldDelegate.isRow != isRow || oldDelegate.plan != plan;
}
