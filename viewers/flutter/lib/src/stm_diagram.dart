import 'dart:math' as math;

import 'package:flutter/foundation.dart';
import 'package:flutter/gestures.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_svg/flutter_svg.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_animation_painter.dart';
import 'stm_diagram_controller.dart';
import 'stm_drawing.dart';
import 'stm_renderer.dart';

/// Builds what a StmDiagram shows in place of a drawing when its source did not render and it has no earlier drawing.
typedef StmErrorBuilder = Widget Function(BuildContext context, StmRenderError error);

/// Draws a Mermaid or mockup source, rendered in an isolate in the attribute output and drawn with flutter_svg.
///
/// Drag pans, a pinch and ctrl or cmd with the wheel zoom about the pointer, and a double-tap zooms in. With the focus,
/// `+` and `-` zoom about the middle, `0` fits, the arrows pan and a plain wheel pans. The diagram fits on its first
/// drawing and on each resize until the reader or a call moves the camera, and its [controller] fits, zooms and pans
/// with no gesture. The camera is one Transform over the drawing, so a pan or a zoom renders nothing again.
///
/// The attribute output names one font family, SvgOutput.fontFamily of the render, Liberation Sans by default, which
/// the app registers, as docs/viewers.md of the repository shows.
class StmDiagram extends StatefulWidget {
  const StmDiagram({
    super.key,
    required this.source,
    this.controller,
    this.renderer,
    this.icons,
    this.textMeasurer,
    this.look,
    this.background,
    this.onTap,
    this.errorBuilder,
    this.focusNode,
    this.autofocus = false,
    this.collapsible = true,
  });

  /// The Mermaid or mockup source.
  final String source;

  /// The controller of the camera and the render. The widget makes its own when none is given, which
  /// [StmDiagramState.controller] and [StmDiagramController.of] give.
  final StmDiagramController? controller;

  /// The renderer, which several diagrams may share. The widget makes its own of [icons] and [textMeasurer] when none
  /// is given, and stops it when it is disposed.
  final StmRenderer? renderer;

  /// The icons of the widget's own renderer, such as [StmAssetIcons.load] gives. Unused with a [renderer].
  final IIconProvider? icons;

  /// The text measurer of the widget's own renderer, for labels in a font other than Liberation Sans. Unused with a
  /// [renderer].
  final ITextMeasurer? textMeasurer;

  /// The look to render in, such as `calm`, or the default.
  final String? look;

  /// The colour painted behind the drawing over the whole box. Nothing is painted when it is null.
  final Color? background;

  /// Called with the id of the topmost element under a tap, or null where there is none.
  final ValueChanged<String?>? onTap;

  /// What is shown when the source did not render and there is no earlier drawing. A line of the message by default.
  final StmErrorBuilder? errorBuilder;

  final FocusNode? focusNode;
  final bool autofocus;

  /// Whether a tap on a group, a flowchart's subgraph, opens or closes it in place. [onTap] gets the group's id either
  /// way.
  final bool collapsible;

  @override
  State<StmDiagram> createState() => StmDiagramState();
}

class StmDiagramState extends State<StmDiagram> with TickerProviderStateMixin {
  StmDiagramController? _ownController;
  StmRenderer? _ownRenderer;
  FocusNode? _ownFocus;
  PictureInfo? _picture;
  StmAnimationPictures? _layers;
  StmDrawing? _drawing;
  StmAnimationPictures? _motionLayers;
  PictureInfo? _fading;
  ViewerRect? _fadingBox;
  var _request = 0;
  var _lastFocal = Offset.zero;
  var _lastScale = 1.0;
  Offset? _doubleTapAt;

  /// The controller the widget uses: the one it was given or its own.
  StmDiagramController get controller => widget.controller ?? _ownController!;

  StmRenderer get _renderer => widget.renderer ?? _ownRenderer!;

  FocusNode get _focus => widget.focusNode ?? (_ownFocus ??= FocusNode(debugLabel: 'StmDiagram'));

  @override
  void initState() {
    super.initState();
    if (widget.controller == null) {
      _ownController = StmDiagramController();
    }
    controller.attach(this);
    controller.onGroups = _changeGroups;
    if (widget.renderer == null) {
      _ownRenderer = StmRenderer(icons: widget.icons, textMeasurer: widget.textMeasurer);
    }
    _render();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    controller.animations = !(MediaQuery.maybeDisableAnimationsOf(context) ?? false);
  }

  @override
  void didUpdateWidget(StmDiagram oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.controller != oldWidget.controller) {
      (oldWidget.controller ?? _ownController)?.detach();
      if (widget.controller != null) {
        _ownController?.dispose();
        _ownController = null;
      } else {
        _ownController = StmDiagramController();
      }
      controller.attach(this);
      controller.onGroups = _changeGroups;
      controller.animations = !(MediaQuery.maybeDisableAnimationsOf(context) ?? false);
      final drawing = _drawing;
      if (drawing != null) {
        controller.renderStatus = StmRenderDone(drawing);
      }
    }
    var rerender = widget.source != oldWidget.source || widget.look != oldWidget.look;
    if (widget.renderer != oldWidget.renderer ||
        (widget.renderer == null &&
            (widget.icons != oldWidget.icons || widget.textMeasurer != oldWidget.textMeasurer))) {
      _ownRenderer?.dispose();
      _ownRenderer = widget.renderer == null
          ? StmRenderer(icons: widget.icons, textMeasurer: widget.textMeasurer)
          : null;
      rerender = true;
    }
    if (rerender) {
      _render();
    }
  }

  @override
  void dispose() {
    _request++;
    controller.detach();
    _ownController?.dispose();
    _ownRenderer?.dispose();
    _ownFocus?.dispose();
    _picture?.picture.dispose();
    _layers?.dispose();
    _dropMotion();
    super.dispose();
  }

  Future<void> _render() async {
    final request = ++_request;
    final source = widget.source;
    final renderer = _renderer;
    controller.renderStatus = StmRenderPending(source);
    try {
      // A new look of the same source keeps the groups the reader opened and closed.
      final kept = _drawing?.source == source && controller.groups.isNotEmpty ? controller.collapsedGroups.value : null;
      final drawing = await renderer.render(source, look: widget.look, collapsed: kept);
      if (!mounted || request != _request) {
        return;
      }
      final PictureInfo picture;
      StmAnimationPictures? layers;
      try {
        picture = await vg.loadPicture(SvgStringLoader(drawing.svg), null);
      } on Object catch (e) {
        throw StmRenderException('flutter_svg could not draw the SVG: $e', const []);
      }
      final animation = drawing.animation;
      if (animation != null) {
        try {
          layers = await StmAnimationPictures.load(animation);
        } on Object catch (e) {
          picture.picture.dispose();
          throw StmRenderException('flutter_svg could not draw the animation\'s layers: $e', const []);
        }
      }
      if (!mounted || request != _request) {
        picture.picture.dispose();
        layers?.dispose();
        return;
      }
      setState(() {
        _dropMotion();
        _picture?.picture.dispose();
        _layers?.dispose();
        _picture = picture;
        _layers = layers;
        _drawing = drawing;
      });
      controller.renderStatus = StmRenderDone(drawing);
    } on StmRenderException catch (e) {
      if (!mounted || request != _request) {
        return;
      }
      setState(() => controller.renderStatus = StmRenderError(source, e));
    } on StateError {
      // The renderer was disposed while it rendered, which only a newer render or the widget's dispose does.
    }
  }

  void _dropMotion() {
    _motionLayers?.dispose();
    _motionLayers = null;
    _fading?.picture.dispose();
    _fading = null;
    _fadingBox = null;
  }

  /// Renders the drawing with the groups [to] closes and the motion from the one with the groups [from] closes, and
  /// gives it to the controller, which plays the motion.
  Future<void> _changeGroups(GroupState from, GroupState to, String? anchor) async {
    final request = ++_request;
    final source = widget.source;
    final renderer = _renderer;
    try {
      final drawing = await renderer.transition(
        source,
        look: widget.look,
        from: List.of(from.collapsed),
        to: List.of(to.collapsed),
        anchor: anchor,
      );
      if (!mounted || request != _request) {
        return;
      }
      final picture = await vg.loadPicture(SvgStringLoader(drawing.svg), null);
      StmAnimationPictures? layers;
      StmAnimationPictures? motion;
      try {
        if (drawing.animation case final animation?) {
          layers = await StmAnimationPictures.load(animation);
        }
        if (drawing.transition case final transition?) {
          motion = await StmAnimationPictures.load(transition.motion);
        }
      } on Object {
        picture.picture.dispose();
        layers?.dispose();
        rethrow;
      }
      if (!mounted || request != _request) {
        picture.picture.dispose();
        layers?.dispose();
        motion?.dispose();
        return;
      }
      setState(() {
        _dropMotion();
        _fading = motion == null ? null : _picture;
        _fadingBox = motion == null ? null : _drawing?.viewBox;
        if (motion == null) {
          _picture?.picture.dispose();
        }
        _layers?.dispose();
        _picture = picture;
        _layers = layers;
        _motionLayers = motion;
        _drawing = drawing;
      });
      controller.renderStatus = StmRenderDone(drawing);
    } on StmRenderException catch (e) {
      if (!mounted || request != _request) {
        return;
      }
      setState(() => controller.renderStatus = StmRenderError(source, e));
    } on StateError {
      // The renderer was disposed while it rendered, which only a newer render or the widget's dispose does.
    }
  }

  void _onScaleStart(ScaleStartDetails details) {
    _lastFocal = details.localFocalPoint;
    _lastScale = 1;
    _focus.requestFocus();
  }

  void _onScaleUpdate(ScaleUpdateDetails details) {
    final pan = details.localFocalPoint - _lastFocal;
    final factor = _lastScale > 0 ? details.scale / _lastScale : 1.0;
    _lastFocal = details.localFocalPoint;
    _lastScale = details.scale;
    controller.gesture(pan, factor, details.localFocalPoint);
  }

  void _onTapUp(TapUpDetails details) {
    _focus.requestFocus();
    final id = controller.elementAt(details.localPosition);
    widget.onTap?.call(id);
    if (widget.collapsible && id != null) {
      controller.toggleGroup(id);
    }
  }

  void _onDoubleTap() {
    controller.zoomBy(2, focalPoint: _doubleTapAt, animate: true);
  }

  void _onPointerSignal(PointerSignalEvent event) {
    final resolver = GestureBinding.instance.pointerSignalResolver;
    switch (event) {
      case PointerScrollEvent():
        final keys = HardwareKeyboard.instance;
        if (keys.isControlPressed || keys.isMetaPressed) {
          resolver.register(event, (event) {
            final scroll = event as PointerScrollEvent;
            controller.zoomBy(_wheelFactor(scroll.scrollDelta.dy), focalPoint: scroll.localPosition);
          });
        } else if (_focus.hasFocus) {
          resolver.register(event, (event) => controller.panBy(-(event as PointerScrollEvent).scrollDelta));
        }
      case PointerScaleEvent():
        resolver.register(event, (event) {
          final scale = event as PointerScaleEvent;
          controller.zoomBy(scale.scale, focalPoint: scale.localPosition);
        });
      default:
        break;
    }
  }

  /// A wheel's notch of 100 pixels zooms by 1.25 at most, out for a scroll down and in for a scroll up.
  static double _wheelFactor(double dy) => math.pow(1.25, -dy.clamp(-100, 100) / 100).toDouble();

  KeyEventResult _onKey(FocusNode node, KeyEvent event) {
    if (event is! KeyDownEvent && event is! KeyRepeatEvent) {
      return KeyEventResult.ignored;
    }
    const step = 40.0;
    final key = event.logicalKey;
    final character = event.character;
    if (character == '+' ||
        character == '=' ||
        key == LogicalKeyboardKey.equal ||
        key == LogicalKeyboardKey.add ||
        key == LogicalKeyboardKey.numpadAdd) {
      controller.zoomBy(1.25, animate: true);
    } else if (character == '-' || key == LogicalKeyboardKey.minus || key == LogicalKeyboardKey.numpadSubtract) {
      controller.zoomBy(0.8, animate: true);
    } else if (character == '0' || key == LogicalKeyboardKey.digit0 || key == LogicalKeyboardKey.numpad0) {
      controller.fit();
    } else if (key == LogicalKeyboardKey.arrowLeft) {
      controller.panBy(const Offset(step, 0));
    } else if (key == LogicalKeyboardKey.arrowRight) {
      controller.panBy(const Offset(-step, 0));
    } else if (key == LogicalKeyboardKey.arrowUp) {
      controller.panBy(const Offset(0, step));
    } else if (key == LogicalKeyboardKey.arrowDown) {
      controller.panBy(const Offset(0, -step));
    } else {
      return KeyEventResult.ignored;
    }
    return KeyEventResult.handled;
  }

  @override
  Widget build(BuildContext context) {
    final controller = this.controller;
    return StmDiagramScope(
      controller: controller,
      child: Focus(
        focusNode: _focus,
        autofocus: widget.autofocus,
        onKeyEvent: _onKey,
        child: Listener(
          onPointerSignal: _onPointerSignal,
          child: GestureDetector(
            behavior: HitTestBehavior.opaque,
            onScaleStart: _onScaleStart,
            onScaleUpdate: _onScaleUpdate,
            onTapUp: _onTapUp,
            onDoubleTapDown: (details) => _doubleTapAt = details.localPosition,
            onDoubleTap: _onDoubleTap,
            child: LayoutBuilder(builder: (context, constraints) => _box(context, constraints, controller)),
          ),
        ),
      ),
    );
  }

  Widget _box(BuildContext context, BoxConstraints constraints, StmDiagramController controller) {
    final picture = _picture;
    final drawing = _drawing;
    final natural = drawing == null ? const Size(300, 150) : Size(drawing.viewBox.width, drawing.viewBox.height);
    final size = constraints.hasBoundedWidth && constraints.hasBoundedHeight
        ? constraints.biggest
        : constraints.constrain(natural);
    controller.layout(size);
    final status = controller.status.value;
    final children = <Widget>[
      if (widget.background case final colour?) Positioned.fill(child: ColoredBox(color: colour)),
      if (picture != null && drawing != null)
        Positioned(
          left: 0,
          top: 0,
          width: drawing.viewBox.width,
          height: drawing.viewBox.height,
          child: ListenableBuilder(
            listenable: controller.camera,
            builder: (context, child) => Transform(transform: _matrix(controller.shown, drawing.viewBox), child: child),
            child: RepaintBoundary(child: _drawn(controller, picture, drawing)),
          ),
        )
      else if (status is StmRenderError)
        Positioned.fill(child: widget.errorBuilder?.call(context, status) ?? _ErrorLine(status.message)),
    ];
    return SizedBox.fromSize(
      size: size,
      child: ClipRect(child: Stack(children: children)),
    );
  }

  /// The still, or the animation's layers at the controller's frame once it has one, or a group's motion while it plays.
  Widget _drawn(StmDiagramController controller, PictureInfo picture, StmDrawing drawing) {
    final layers = _layers;
    final motion = _motionLayers;
    final transition = drawing.transition;
    if (motion != null && transition != null) {
      return CustomPaint(
        painter: _MotionPainter(
          still: layers == null || drawing.animation == null
              ? _PicturePainter(picture)
              : StmAnimationPainter(layers, picture, controller.frame, drawing.viewBox),
          motion: motion,
          frame: controller.motionFrame,
          time: controller.motionTime,
          transition: transition,
          viewBox: drawing.viewBox,
          fading: _fading,
          fadingBox: _fadingBox,
        ),
      );
    }
    if (layers == null || drawing.animation == null) {
      return CustomPaint(painter: _PicturePainter(picture));
    }
    return CustomPaint(painter: StmAnimationPainter(layers, picture, controller.frame, drawing.viewBox));
  }

  /// The camera as a matrix over the drawing, whose box starts at the viewBox's corner: the point p is drawn at
  /// Scale · p + (OffsetX, OffsetY).
  static Matrix4 _matrix(Camera camera, ViewerRect viewBox) {
    final s = camera.scale;
    return Matrix4(
      s,
      0,
      0,
      0,
      0,
      s,
      0,
      0,
      0,
      0,
      1,
      0,
      camera.offsetX + s * viewBox.x,
      camera.offsetY + s * viewBox.y,
      0,
      1,
    );
  }
}

final class _PicturePainter extends CustomPainter {
  _PicturePainter(this.picture);

  final PictureInfo picture;

  @override
  void paint(Canvas canvas, Size size) {
    final own = picture.size;
    if (own.width > 0 && own.height > 0 && own != size) {
      canvas.scale(size.width / own.width, size.height / own.height);
    }
    canvas.drawPicture(picture.picture);
  }

  @override
  bool shouldRepaint(_PicturePainter oldDelegate) => oldDelegate.picture != picture;
}

/// A group's motion while it plays, over the drawing before as it fades out, and the drawing after once it ends.
final class _MotionPainter extends CustomPainter {
  _MotionPainter({
    required this.still,
    required this.motion,
    required this.frame,
    required this.time,
    required this.transition,
    required this.viewBox,
    required this.fading,
    required this.fadingBox,
  }) : super(repaint: frame);

  final CustomPainter still;
  final StmAnimationPictures motion;
  final ValueListenable<AnimationFrame?> frame;
  final ValueListenable<double> time;
  final StmTransition transition;
  final ViewerRect viewBox;
  final PictureInfo? fading;
  final ViewerRect? fadingBox;

  @override
  void paint(Canvas canvas, Size size) {
    final state = frame.value;
    if (state == null) {
      still.paint(canvas, size);
      return;
    }
    final before = fading;
    final box = fadingBox;
    if (before != null && box != null && transition.fadeOut > 0) {
      final opacity = (1 - time.value / transition.fadeOut).clamp(0.0, 1.0);
      if (opacity > 0) {
        canvas.save();
        canvas.translate(box.x + transition.shiftX - viewBox.x, box.y + transition.shiftY - viewBox.y);
        canvas.saveLayer(null, Paint()..color = Color.fromRGBO(0, 0, 0, opacity));
        canvas.drawPicture(before.picture);
        canvas.restore();
        canvas.restore();
      }
    }
    StmAnimationPainter.paintFrame(canvas, size, motion, state, viewBox);
  }

  @override
  bool shouldRepaint(_MotionPainter oldDelegate) => true;
}

class _ErrorLine extends StatelessWidget {
  const _ErrorLine(this.message);

  final String message;

  @override
  Widget build(BuildContext context) {
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Text(
          message,
          textAlign: TextAlign.center,
          style: const TextStyle(color: Color(0xFFB00020)),
        ),
      ),
    );
  }
}
