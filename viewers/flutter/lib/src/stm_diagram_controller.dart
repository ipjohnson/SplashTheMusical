import 'package:flutter/foundation.dart';
import 'package:flutter/scheduler.dart';
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_drawing.dart';

/// Where a StmDiagram's render of its source is.
sealed class StmRenderStatus {
  const StmRenderStatus(this.source);

  /// The source the status is of.
  final String source;
}

/// The source is rendering. The diagram still shows the drawing it had, if any.
final class StmRenderPending extends StmRenderStatus {
  const StmRenderPending(super.source);
}

/// The source rendered, and the diagram draws it.
final class StmRenderDone extends StmRenderStatus {
  StmRenderDone(this.drawing) : super(drawing.source);

  final StmDrawing drawing;

  /// What the render reported besides the drawing, such as a warning.
  List<MermaidDiagnostic> get diagnostics => drawing.diagnostics;
}

/// The source did not render. The diagram still shows the drawing it had, if any.
final class StmRenderError extends StmRenderStatus {
  const StmRenderError(super.source, this.error);

  final StmRenderException error;

  String get message => error.message;

  /// The problems of the source, empty when it parsed and failed another way.
  List<MermaidDiagnostic> get diagnostics => error.diagnostics;
}

/// The camera and the render of a StmDiagram. A host passes one in, or reads the widget's own with
/// [StmDiagramController.of]. Every camera it gives comes from the viewer kernel's Camera.
class StmDiagramController {
  StmDiagramController({
    CameraLimits? limits,
    this.padding = 16,
    this.transitionDuration = CameraTransition.DefaultDuration,
  }) : limits = limits ?? CameraLimits.default_;

  /// The least and the greatest scale, and the pixels a pan may show beyond the diagram.
  final CameraLimits limits;

  /// The pixels free on each side of what [fit] and [zoomTo] show.
  final double padding;

  /// The seconds a move of [fit], [actualSize], [zoomTo] and an animated zoom lasts.
  final double transitionDuration;

  final _camera = ValueNotifier<Camera>(Camera.identity);
  final _status = ValueNotifier<StmRenderStatus?>(null);
  StmDrawing? _drawing;
  ViewerSize? _viewport;
  Camera? _pending;
  var _moved = false;
  var _animations = true;
  Ticker? _ticker;
  CameraTransition? _transition;
  final _clock = Stopwatch()..start();
  Ticker? _playerTicker;
  StmAnimation? _animation;
  PlayerTiming? _timing;
  final _frame = ValueNotifier<AnimationFrame?>(null);
  final _time = ValueNotifier<double>(0);
  final _currentStep = ValueNotifier<int>(-1);
  final _isPlaying = ValueNotifier<bool>(false);

  /// The controller of the nearest StmDiagram above the context.
  static StmDiagramController? of(BuildContext context) =>
      context.dependOnInheritedWidgetOfExactType<StmDiagramScope>()?.controller;

  /// The camera the diagram draws with: the point p of the viewBox is drawn at Scale · p + (OffsetX, OffsetY) of the
  /// widget's box.
  ValueListenable<Camera> get camera => _camera;

  /// Where the render of the widget's source is: pending, done with the drawing and its diagnostics, or an error with
  /// the diagnostics. Null before the first render starts.
  ValueListenable<StmRenderStatus?> get status => _status;

  /// The drawing the diagram shows, which stays while a newer source renders.
  StmDrawing? get drawing => _drawing;

  /// The size of the widget's box, once it is laid out.
  ViewerSize? get viewport => _viewport;

  /// Whether the camera moved since the last fit, by the reader or by a call. The diagram fits again on a resize and on
  /// a new drawing only while it has not.
  bool get hasMoved => _moved;

  /// Fits the whole diagram in the widget's box, and fits again on each resize until the camera moves.
  void fit({bool animate = true}) {
    final drawing = _drawing;
    final viewport = _viewport;
    if (drawing == null || viewport == null) {
      return;
    }
    _moved = false;
    _go(Camera.fit(drawing.viewBox, viewport, padding, limits), animate);
  }

  /// Sets the scale to 1 about the middle of the widget's box.
  void actualSize({bool animate = true}) {
    final viewport = _viewport;
    if (viewport == null || _drawing == null) {
      return;
    }
    _moved = true;
    _go(_clamp(_base(animate).scaleAbout(1, viewport.width / 2, viewport.height / 2, limits)), animate);
  }

  /// Fits the element with the id, a diagram's id such as a node's name or an SVG id, in the widget's box. False when
  /// the drawing has no such element.
  bool zoomTo(String id, {bool animate = true}) {
    final drawing = _drawing;
    final viewport = _viewport;
    final bounds = drawing?.hits.bounds(id);
    if (bounds == null || viewport == null) {
      return false;
    }
    _moved = true;
    _go(Camera.fit(bounds, viewport, padding, limits), animate);
    return true;
  }

  /// Multiplies the scale by the factor about the point of the widget's box, its middle when none is given.
  void zoomBy(double factor, {Offset? focalPoint, bool animate = false}) {
    final viewport = _viewport;
    if (viewport == null || _drawing == null) {
      return;
    }
    final x = focalPoint?.dx ?? viewport.width / 2;
    final y = focalPoint?.dy ?? viewport.height / 2;
    _moved = true;
    _go(_clamp(_base(animate).zoomAbout(factor, x, y, limits)), animate);
  }

  /// Moves the drawing by the offset in the widget's pixels, held within the limits' margin of the diagram.
  void panBy(Offset offset, {bool animate = false}) {
    if (_viewport == null || _drawing == null) {
      return;
    }
    _moved = true;
    _go(_clamp(_base(animate).pan(offset.dx, offset.dy)), animate);
  }

  /// Pans by [pan] and zooms by [factor] about [focalPoint] in one move, as a drag or a pinch does.
  void gesture(Offset pan, double factor, Offset focalPoint) {
    if (_viewport == null || _drawing == null) {
      return;
    }
    _moved = true;
    _go(_clamp(_base(false).pan(pan.dx, pan.dy).zoomAbout(factor, focalPoint.dx, focalPoint.dy, limits)), false);
  }

  /// Whether the drawing has an animation the controller plays.
  bool get isAnimated => _animation != null;

  /// The animation's steps, empty for a still drawing.
  List<StmStep> get steps => _animation?.steps ?? const [];

  /// The label of each id a step or a layer names, for a caption.
  Map<String, String> get names => _animation?.names ?? const {};

  /// The length of the animation's cycle in seconds, 0 for a still drawing.
  double get duration => _animation?.duration ?? 0;

  /// Whether the animation plays, for a Play and Pause button. It plays through a loop's hold.
  ValueListenable<bool> get isPlaying => _isPlaying;

  /// The index into [steps] of the step the time is in, -1 for a still drawing.
  ValueListenable<int> get currentStep => _currentStep;

  /// The time of the cycle the diagram draws, in seconds.
  ValueListenable<double> get time => _time;

  /// Whether a step ends after the time, so [nextStep] moves.
  bool get canGoNext => _timing?.canGoNext ?? false;

  /// Whether a step ends before the time, so [previousStep] moves.
  bool get canGoPrevious => _timing?.canGoPrevious ?? false;

  /// Plays on from where [pause] stopped, or from 0 at the end of the cycle.
  void play() => _player((timing, now) => timing.play(now));

  /// Stops where the cycle is.
  void pause() => _player((timing, now) => timing.pause(now));

  /// Plays when paused, and pauses when playing.
  void toggle() => _player((timing, now) => timing.toggle(now));

  /// Shows the frame at the time of the cycle in seconds, paused.
  void seek(double seconds) => _player((timing, now) => timing.seek(seconds));

  /// Shows the end of the step at the index, paused.
  void goToStep(int index) => _player((timing, now) => timing.goToStep(index));

  /// Shows the end of the next step, paused.
  void nextStep() => _player((timing, now) => timing.nextStep(now));

  /// Shows the end of the previous step, paused.
  void previousStep() => _player((timing, now) => timing.previousStep(now));

  double get _now => _clock.elapsedMicroseconds / Duration.microsecondsPerSecond;

  void _player(void Function(PlayerTiming timing, double now) call) {
    final timing = _timing;
    if (timing == null) {
      return;
    }
    call(timing, _now);
    _showPlayer();
  }

  void _showPlayer() {
    final timing = _timing;
    final animation = _animation;
    if (timing == null || animation == null) {
      _playerTicker?.stop();
      _isPlaying.value = false;
      _currentStep.value = -1;
      _time.value = 0;
      _frame.value = null;
      return;
    }
    final time = timing.tick(_now);
    if (_frame.value == null || time != _time.value) {
      _frame.value = animation.stateAt(time);
    }
    _time.value = time;
    _currentStep.value = timing.currentStep;
    _isPlaying.value = timing.isPlaying;
    final ticker = _playerTicker;
    if (ticker != null) {
      if (timing.isPlaying && !ticker.isActive) {
        ticker.start();
      } else if (!timing.isPlaying && ticker.isActive) {
        ticker.stop();
      }
    }
  }

  void _setAnimation(StmAnimation? animation) {
    if (identical(animation, _animation)) {
      return;
    }
    _animation = animation;
    _timing = animation == null ? null : PlayerTiming(animation.timeline, _now, !_animations, null);
    _frame.value = null;
    _showPlayer();
  }

  /// The id of the topmost element under the point of the widget's box, or null.
  String? elementAt(Offset position) {
    final drawing = _drawing;
    if (drawing == null) {
      return null;
    }
    final point = _shown.toDiagram(position.dx, position.dy);
    return drawing.hits.at(point.x, point.y);
  }

  Camera get _shown => _pending ?? _camera.value;

  Camera _base(bool animate) {
    _commit();
    final transition = _transition;
    if (animate && transition != null) {
      return transition.to;
    }
    return _camera.value;
  }

  Camera _clamp(Camera camera) => camera.clamp(_drawing!.viewBox, _viewport!, limits);

  void _go(Camera to, bool animate) {
    _commit();
    final ticker = _ticker;
    _ticker?.stop();
    _transition = null;
    if (!animate || !_animations || ticker == null || !(transitionDuration > 0)) {
      _camera.value = to;
      return;
    }
    _transition = CameraTransition(_camera.value, to, 0, transitionDuration, CameraEasing.EaseOut);
    ticker.start();
  }

  void _tick(Duration elapsed) {
    final transition = _transition;
    if (transition == null) {
      _ticker?.stop();
      return;
    }
    final now = elapsed.inMicroseconds / Duration.microsecondsPerSecond;
    _camera.value = transition.at(now);
    if (transition.isDone(now)) {
      _ticker?.stop();
      _transition = null;
    }
  }

  void _commit() {
    final pending = _pending;
    if (pending != null) {
      _pending = null;
      _camera.value = pending;
    }
  }

  void _dispose() {
    _ticker?.dispose();
    _ticker = null;
    _transition = null;
    _playerTicker?.dispose();
    _playerTicker = null;
  }

  /// Releases the listenables. A controller the host made is the host's to dispose, after its widget is gone.
  void dispose() {
    _dispose();
    _camera.dispose();
    _status.dispose();
    _frame.dispose();
    _time.dispose();
    _currentStep.dispose();
    _isPlaying.dispose();
  }
}

/// The calls StmDiagram makes on its controller, which a host does not.
extension StmDiagramControllerBinding on StmDiagramController {
  void attach(TickerProvider vsync) {
    _ticker?.dispose();
    _ticker = vsync.createTicker(_tick);
    _playerTicker?.dispose();
    _playerTicker = vsync.createTicker((_) => _showPlayer());
    _showPlayer();
  }

  void detach() => _dispose();

  set animations(bool value) {
    if (value == _animations) {
      return;
    }
    _animations = value;
    final timing = _timing;
    if (timing != null) {
      timing.setReducedMotion(!value, _now);
      _showPlayer();
    }
  }

  /// The state of the animation's layers at [time], null for a still drawing.
  ValueListenable<AnimationFrame?> get frame => _frame;

  /// The camera of this frame. It is [camera]'s value apart from the frame of a resize, whose camera [camera] gets
  /// after the frame.
  Camera get shown => _shown;

  set renderStatus(StmRenderStatus status) {
    if (status is StmRenderDone) {
      _setDrawing(status.drawing);
    }
    _status.value = status;
  }

  /// The camera to draw this frame in a box of the size. A resize fits the diagram again until the camera moved, and
  /// holds the camera to the limits after. [camera] gets the new camera after the frame.
  Camera layout(Size size) {
    final viewport = ViewerSize(size.width, size.height);
    final known = _viewport;
    if (known != null && known.width == viewport.width && known.height == viewport.height) {
      return _shown;
    }
    _viewport = viewport;
    final drawing = _drawing;
    if (drawing == null || size.isEmpty) {
      return _shown;
    }
    final camera = _moved ? _clamp(_shown) : Camera.fit(drawing.viewBox, viewport, padding, limits);
    if (camera == _shown) {
      return _shown;
    }
    _ticker?.stop();
    _transition = null;
    _pending = camera;
    SchedulerBinding.instance.addPostFrameCallback((_) => _commit());
    return camera;
  }

  void _setDrawing(StmDrawing drawing) {
    final first = _drawing == null;
    _drawing = drawing;
    _setAnimation(drawing.animation);
    final viewport = _viewport;
    if (viewport == null || viewport.width <= 0 || viewport.height <= 0) {
      return;
    }
    if (first || !_moved) {
      _moved = false;
      _go(Camera.fit(drawing.viewBox, viewport, padding, limits), false);
    } else {
      _go(_clamp(_base(false)), false);
    }
  }
}

/// Gives the widgets under a StmDiagram its controller.
class StmDiagramScope extends InheritedWidget {
  const StmDiagramScope({super.key, required this.controller, required super.child});

  final StmDiagramController controller;

  @override
  bool updateShouldNotify(StmDiagramScope oldWidget) => controller != oldWidget.controller;
}
