import 'package:flutter/foundation.dart';
import 'package:flutter/scheduler.dart';
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_drawing.dart';
import 'stm_level_parts.dart';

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
  var _autoplay = true;
  CollapseState? _collapse;
  final _closedGroups = ValueNotifier<List<String>>(const []);
  void Function()? _onGroups;
  ({String? group})? _pendingToggle;
  StmCollapse? _collapsing;
  final _collapseTime = ValueNotifier<double?>(null);
  final _flown = <String, ({double scale, double x, double y, int moves})>{};
  var _moves = 0;
  DrillState? _drill;
  final _trail = ValueNotifier<String?>(null);
  void Function()? _onDrill;
  StmLevelTarget? _drillTarget;
  DrillMove? _pendingMove;
  final _waitingMoves = <DrillMove>[];
  final _openRows = ValueNotifier<List<String>>(const []);
  final _focusedPart = ValueNotifier<String?>(null);
  StmDrill? _drilling;
  StmRowMotion? _rowMotion;
  final _drillTime = ValueNotifier<double?>(null);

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

  /// Fits the whole diagram in the widget's box, and fits again on each resize until the camera moves. A data document's
  /// outline is as tall as its rows, and the frame at its most height is fitted, so its text keeps its size when a row
  /// opens or closes.
  void fit({bool animate = true}) {
    _moves++;
    final drawing = _drawing;
    final viewport = _viewport;
    if (drawing == null || viewport == null) {
      return;
    }
    _moved = false;
    _go(Camera.fit(_frameOf(drawing), viewport, padding, limits), animate);
  }

  /// Sets the scale to 1 about the middle of the widget's box.
  void actualSize({bool animate = true}) {
    _moves++;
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
    _moves++;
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
    _moves++;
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
    _moves++;
    if (_viewport == null || _drawing == null) {
      return;
    }
    _moved = true;
    _go(_clamp(_base(animate).pan(offset.dx, offset.dy)), animate);
  }

  /// Pans by [pan] and zooms by [factor] about [focalPoint] in one move, as a drag or a pinch does.
  void gesture(Offset pan, double factor, Offset focalPoint) {
    _moves++;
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

  /// The names of a mockup's states, and empty for every other diagram and before the first drawing.
  List<String> get states => _drawing?.states ?? const [];

  /// The state drawn, or null when the drawing shows every state or the diagram has none.
  String? get state => _drawing?.state;

  /// Every ending of the drawing's animation in source order, and empty for an animation without endings.
  List<PlayerEnding> get endings => _animation?.timeline.endings.toList() ?? const [];

  /// A collapsible flowchart's subgraphs, each with whether the drawing shows it closed, and empty otherwise.
  List<DiagramGroup> get groups => _drawing?.groups ?? const [];

  /// The ids of the closed groups, in the order of [groups].
  ValueListenable<List<String>> get closedGroups => _closedGroups;

  /// Whether the group is closed. An id that names no group is not.
  bool isGroupClosed(String id) => _collapse?.isClosed(id) ?? false;

  /// Opens a closed group and closes an open one, as a tap on its title does. False when nothing changed.
  bool toggleGroup(String id) => _changeGroups((state) => state.toggle(id), id);

  /// Opens a group and each group that holds it. The groups inside it keep their state.
  bool openGroup(String id) => _changeGroups((state) => state.open(id), id);

  /// Closes a group. The groups inside it keep their state.
  bool closeGroup(String id) => _changeGroups((state) => state.close(id), id);

  /// Opens every group.
  bool openAllGroups() => _changeGroups((state) => state.openAll(), null);

  /// Closes every group, so the drawing shows the groups at the top and each opens to the groups inside it.
  bool closeAllGroups() => _changeGroups((state) => state.closeAll(), null);

  /// The level drawn of a diagram drawn one level at a time, such as an `openapi` spec: its trail, crumbs, rows, switch
  /// and page. Null for a diagram of another type and before the first drawing.
  DiagramLevel? get level => _drill?.level;

  /// The trail of the level drawn, such as `/plans/{id}/steps > POST`, as RenderOptions.Focus and `stm render --focus`
  /// read it. Empty at the top level, and null for a diagram not drawn one level at a time.
  ValueListenable<String?> get trail => _trail;

  /// What each level above the one drawn showed when the trail went down from it, from the top, which a move up shows
  /// again.
  List<DrillStop> get drillStops => _drill?.stops ?? const [];

  /// Whether a level is above the one drawn, so [goUp] moves.
  bool get canGoUp => _drill?.canGoUp ?? false;

  /// Whether the level drawn has a page after the one drawn, so [nextPage] moves.
  bool get hasNextPage => _drill?.hasNextPage ?? false;

  /// Whether the level drawn has a page before the one drawn, so [previousPage] moves.
  bool get hasPreviousPage => _drill?.hasPreviousPage ?? false;

  /// Draws the level the trail names, such as `/plans/{id}/steps > POST`. The trail of a crumb above the level drawn
  /// goes up to it as [toCrumb] does, and any other trail goes down to its level on its first page. A trail that names
  /// no level draws the top level with a warning in the drawing's diagnostics. False when the diagram is not drawn one
  /// level at a time or the trail is the one drawn.
  bool setTrail(String trail) {
    final state = _drill;
    if (state == null || trail == state.level.focus) {
      return false;
    }
    for (var depth = 0; depth < state.depth; depth++) {
      if (state.level.crumbs[depth].focus == trail) {
        return _drillMove(state.toCrumb(depth));
      }
    }
    return _drillMove(DrillMove(DrillMoveKind.Down, trail, 0, null, state.depth + 1)..openRows = state.openRows);
  }

  /// Drills into the level the row at the index of [level]'s rows opens, as a tap on the row does. A row of a data
  /// document's outline with the mark `+` opens in place instead. False for a row that opens none or is open in place.
  bool openRow(int row) => _drillMove(_drill?.open(row));

  /// The rows open in place in the data document's outline drawn, each as its trail, in the order they take the rows of
  /// the frame. It changes when the new drawing shows. Empty for a diagram that is not drawn as an outline.
  ValueListenable<List<String>> get openRows => _openRows;

  /// Opens the outline's row with the trail in place, such as `orders > 2`, as a tap on its `+` does. False for a trail
  /// that no row shown has, and for a row that is open or cannot open in place.
  bool openInPlace(String trail) => _drillMove(_drill?.openInPlace(trail));

  /// Closes the outline's row with the trail, as a tap on its `–` does. The rows open inside it are open again when it
  /// opens. False for a trail that no row shown has, and for a row that is not open in place.
  bool closeInPlace(String trail) => _drillMove(_drill?.closeInPlace(trail));

  /// Goes up one level, as Back and Escape do, to the page and filter it showed on the way down. False at the top level.
  bool goUp() => _drillMove(_drill?.up());

  /// Goes up to the level of the crumb at the depth, from 0 for the top level, as a tap on the crumb does. False for the
  /// level drawn and a depth outside the crumbs.
  bool toCrumb(int depth) => _drillMove(_drill?.toCrumb(depth));

  /// Shows the next page of the level's rows, as the pager's right arrow does. False on the last page.
  bool nextPage() => _drillMove(_drill?.nextPage());

  /// Shows the previous page of the level's rows, as the pager's left arrow does. False on the first page.
  bool previousPage() => _drillMove(_drill?.previousPage());

  /// Shows the filter at the index of [level]'s filters on its first page, as a tap on the switch's segment does. False
  /// for the filter drawn and an index outside the switch.
  bool showFilter(int filter) => _drillMove(_drill?.showFilter(filter));

  bool _drillMove(DrillMove? move) {
    if (move == null || _drill == null) {
      return false;
    }
    final pending = _pendingMove;
    if (pending != null && _inPlace(pending)) {
      // The drawing of a row that opens or closes is still on its way. This move was made from the drawing before it, so
      // it waits and is made from the new one, which keeps both.
      if (_waitingMoves.isNotEmpty && !_inPlace(_waitingMoves.last)) {
        _waitingMoves.removeLast();
      }
      _waitingMoves.add(move);
      return true;
    }
    _startMove(move);
    return true;
  }

  static bool _inPlace(DrillMove move) => move.kind == DrillMoveKind.OpenRow || move.kind == DrillMoveKind.CloseRow;

  void _startMove(DrillMove move) {
    _pendingMove = move;
    _drillTarget = (focus: move.focus, page: move.page, filter: move.filter, openRows: move.openRows);
    _onDrill?.call();
  }

  void _makeWaitingMove() {
    final state = _drill;
    while (state != null && _waitingMoves.isNotEmpty) {
      final move = _again(state, _waitingMoves.removeAt(0));
      if (move != null) {
        _startMove(move);
        return;
      }
    }
    _waitingMoves.clear();
  }

  /// The move made from a state whose rows opened or closed since, or null when it moves nothing any more.
  static DrillMove? _again(DrillState state, DrillMove move) => switch (move.kind) {
    DrillMoveKind.OpenRow => state.openInPlace(move.row!),
    DrillMoveKind.CloseRow => state.closeInPlace(move.row!),
    DrillMoveKind.Up => state.toCrumb(move.depth),
    DrillMoveKind.NextPage => state.nextPage(),
    DrillMoveKind.PreviousPage => state.previousPage(),
    _ => move.copy()..openRows = state.openRows,
  };

  bool get _levelMoves => _drilling != null || _rowMotion != null;

  void _showDrill() {
    final start = _drilling?.start ?? _rowMotion?.start;
    if (start == null) {
      _drillTime.value = null;
      return;
    }
    final t = _now - start;
    if (t >= (_drilling != null ? DrillTransition.Duration : OutlineTransition.Duration)) {
      _drilling = null;
      _rowMotion = null;
      _drillTime.value = null;
      return;
    }
    _drillTime.value = t;
  }

  bool _changeGroups(CollapseState Function(CollapseState state) change, String? group) {
    final state = _collapse;
    if (state == null) {
      return false;
    }
    final next = change(state);
    if (listEquals(next.closed.toList(), state.closed.toList())) {
      return false;
    }
    _collapse = next;
    _closedGroups.value = List.unmodifiable(next.closed);
    _pendingToggle = (group: group);
    _onGroups?.call();
    return true;
  }

  void _showCollapse() {
    final collapsing = _collapsing;
    if (collapsing == null) {
      _collapseTime.value = null;
      return;
    }
    final t = _now - collapsing.start;
    if (t >= CollapseTransition.Duration) {
      _collapsing = null;
      _collapseTime.value = null;
      return;
    }
    _collapseTime.value = t;
  }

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
    if (_collapsing != null || _levelMoves) {
      _showCollapse();
      _showDrill();
      final ticker = _playerTicker;
      if (ticker != null && !ticker.isActive) {
        ticker.start();
      }
      if ((_collapsing != null || _levelMoves) && (_timing == null || !_timing!.isPlaying)) {
        return;
      }
    }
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

  void _setAnimation(StmAnimation? animation, {bool atEnd = false, bool sameSource = false}) {
    if (identical(animation, _animation)) {
      return;
    }
    final last = _timing;
    _animation = animation;
    if (animation != null && last != null && sameSource) {
      // Another ending, look or state of the same source goes on from where the last drawing was.
      last.chooseEnding(animation.timeline, _now);
      _timing = last;
    } else {
      _timing = animation == null
          ? null
          : PlayerTiming(animation.timeline, _now, !_animations, atEnd || !_autoplay ? false : null);
    }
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

  Camera _clamp(Camera camera) => camera.clamp(_frameOf(_drawing!), _viewport!, limits);

  /// The box the camera fits and stays at: a level's frame, which an outline does not fill, or else the whole drawing.
  ViewerRect _frameOf(StmDrawing drawing) => _drill?.frame ?? drawing.viewBox;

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
    _collapsing = null;
    _onGroups = null;
    _drilling = null;
    _rowMotion = null;
    _onDrill = null;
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
    _closedGroups.dispose();
    _collapseTime.dispose();
    _trail.dispose();
    _drillTime.dispose();
    _openRows.dispose();
    _focusedPart.dispose();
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

  set autoplay(bool value) => _autoplay = value;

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

  /// The motion of a group that opens or closes, null while none plays.
  StmCollapse? get collapsing => _collapsing;

  /// The seconds since the motion of a group started, null while none plays.
  ValueListenable<double?> get collapseTime => _collapseTime;

  /// The closed groups the next render draws, or null for those the source closes.
  List<String>? get closedForRender => _collapse == null ? null : List.of(_collapse!.closed);

  /// Where the widget asks for a new drawing when the closed groups change.
  set onGroups(void Function()? value) => _onGroups = value;

  /// Where the widget asks for a new drawing when a move changes the level, page or filter to draw.
  set onDrill(void Function()? value) => _onDrill = value;

  /// The slide from one level to the next, null while none plays.
  StmDrill? get drilling => _drilling;

  /// The motion of an outline's rows after one opened or closed in place, null while none plays.
  StmRowMotion? get rowMotion => _rowMotion;

  /// The seconds since [drilling] or [rowMotion] started, null while neither plays.
  ValueListenable<double?> get drillTime => _drillTime;

  /// What the next render of the same source draws of its levels: the last move's, or else what is drawn. Null for a
  /// diagram not drawn one level at a time.
  StmLevelTarget? get drillForRender {
    final target = _drillTarget;
    if (target != null) {
      return target;
    }
    final state = _drill;
    return state == null
        ? null
        : (focus: state.level.focus, page: state.level.page, filter: state.filter, openRows: state.openRows);
  }

  /// Makes the move of a tap on the part with the id, as the hit index finds it: a row, a crumb, a segment of the
  /// switch or a pager arrow. False when the part moves nothing.
  bool clickLevel(String id) => _drillMove(_drill?.click(id));

  /// The id of the part of the level that Enter presses, null while the keyboard is on none.
  ValueListenable<String?> get focusedPart => _focusedPart;

  /// Puts the keyboard on the part after or before the one it is on. False past either end, where it is on none.
  bool focusPart({required bool forward}) {
    final state = _drill;
    final drawing = _drawing;
    if (state == null || drawing == null) {
      return false;
    }
    final parts = levelParts(state, drawing.hits);
    final now = _focusedPart.value;
    final next = now == null ? (forward ? 0 : -1) : parts.indexOf(now) + (forward ? 1 : -1);
    _focusedPart.value = next >= 0 && next < parts.length ? parts[next] : null;
    return _focusedPart.value != null;
  }

  /// Takes the keyboard off the part it is on.
  void unfocusPart() => _focusedPart.value = null;

  /// The camera of this frame. It is [camera]'s value apart from the frame of a resize, whose camera [camera] gets
  /// after the frame.
  Camera get shown => _shown;

  set renderStatus(StmRenderStatus status) {
    if (status is StmRenderDone) {
      _setDrawing(status.drawing);
    } else if (status is StmRenderError) {
      _pendingMove = null;
      _drillTarget = null;
      _waitingMoves.clear();
    }
    _status.value = status;
    if (status is StmRenderDone) {
      _makeWaitingMove();
    }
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
    final camera = _moved ? _clamp(_shown) : Camera.fit(_frameOf(drawing), viewport, padding, limits);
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
    final before = _drawing;
    _drawing = drawing;
    _setCollapse(drawing);
    final sameSource = before?.source == drawing.source;
    final toggle = _pendingToggle;
    _pendingToggle = null;
    if (_setDrill(before, drawing, sameSource)) {
      _setAnimation(drawing.animation, sameSource: sameSource);
      return;
    }
    final from = before?.parts;
    final to = drawing.parts;
    if (toggle != null && from != null && to != null && _viewport != null) {
      _setAnimation(drawing.animation, atEnd: true);
      _playCollapse(from, to, toggle.group);
      return;
    }
    _setAnimation(drawing.animation, sameSource: sameSource);
    final viewport = _viewport;
    if (viewport == null || viewport.width <= 0 || viewport.height <= 0) {
      return;
    }
    if (first || !_moved) {
      _moved = false;
      _go(Camera.fit(_frameOf(drawing), viewport, padding, limits), false);
    } else {
      _go(_clamp(_base(false)), false);
    }
  }
}

/// A motion of a group that plays: the plan, the parts of the drawing before and after, and when it started.
final class StmCollapse {
  StmCollapse(this.plan, this.before, this.after, this.start);

  final CollapsePlan plan;
  final StmCollapseParts before;
  final StmCollapseParts after;
  final double start;
}

extension on StmDiagramController {
  void _setCollapse(StmDrawing drawing) {
    final groups = drawing.groups;
    if (groups.isEmpty) {
      _collapse = null;
      _closedGroups.value = const [];
      return;
    }
    final state = CollapseState(
      [for (final group in groups) CollapseGroup(group.id, group.parent)],
      [
        for (final group in groups)
          if (group.collapsed) group.id,
      ],
    );
    _collapse = state;
    _closedGroups.value = List.unmodifiable(state.closed);
  }

  /// The camera holds the clicked title where it was, the parts move as the kernel plans, and the camera brings an
  /// opened group into view by the least move, or goes back to where it was before it did so when the group closes
  /// again. Open all and close all fit the diagram.
  void _playCollapse(StmCollapseParts before, StmCollapseParts after, String? group) {
    final plan = CollapseTransition.plan(before.parts.values.toList(), after.parts.values.toList(), group);
    _commit();
    _ticker?.stop();
    _transition = null;
    final camera = group == null ? _camera.value : _camera.value.holding(plan.heldFrom, plan.heldTo);
    _moved = true;
    _camera.value = camera;
    if (_animations) {
      _collapsing = StmCollapse(plan, before, after, _now);
      _showPlayer();
    }
    final viewport = _viewport!;
    var target = camera;
    final opened = plan.opened;
    if (group == null) {
      target = Camera.fit(_drawing!.viewBox, viewport, padding, limits);
      _flown.clear();
    } else if (opened != null) {
      target = camera.reveal(opened, viewport, padding, limits);
      if (target != camera) {
        final at = camera.toScreen(plan.heldTo.x, plan.heldTo.y);
        _flown[group] = (scale: camera.scale, x: at.x, y: at.y, moves: _moves);
      }
    } else {
      final flown = _flown.remove(group);
      if (flown != null && flown.moves == _moves) {
        target = Camera(flown.scale, flown.x - plan.heldTo.x * flown.scale, flown.y - plan.heldTo.y * flown.scale);
      }
    }
    if (target != camera) {
      _go(target, true);
    }
  }
}

/// What a render draws of a diagram drawn one level at a time. The open rows are null but for an outline.
typedef StmLevelTarget = ({String focus, int page, String? filter, List<String>? openRows});

/// The motion of an outline's rows that plays: the plan and when it started.
final class StmRowMotion {
  StmRowMotion(this.plan, this.start);

  final OutlinePlan plan;
  final double start;
}

/// A slide from one level to the next that plays: the plan and when it started.
final class StmDrill {
  StmDrill(this.plan, this.start);

  final DrillPlan plan;
  final double start;
}

extension on StmDiagramController {
  /// Takes the level of a new drawing. True when the drawing is a move from the drawing before, through its levels or of
  /// a row in place. The frame keeps its place, so the camera stays.
  bool _setDrill(StmDrawing? before, StmDrawing drawing, bool sameSource) {
    final move = _pendingMove;
    _pendingMove = null;
    _drillTarget = null;
    final level = drawing.level;
    final last = _drill;
    _drilling = null;
    _rowMotion = null;
    _drillTime.value = null;
    if (level == null) {
      _showLevel(null);
      _waitingMoves.clear();
      _focusedPart.value = null;
      return false;
    }
    if (last == null || !sameSource || before == null) {
      _showLevel(DrillState.from(level));
      _waitingMoves.clear();
      _focusedPart.value = null;
      return false;
    }
    final part = _focusedPart.value;
    if (move == null) {
      // Another look or state of the same source keeps the way down.
      final state = DrillState(level, last.stops);
      _showLevel(state);
      _focusedPart.value = part != null && levelParts(state, drawing.hits).contains(part) ? part : null;
      return false;
    }
    final state = last.arrive(move, level);
    _showLevel(state);
    if (part != null) {
      _focusedPart.value = partAfter(part, last, move, state, drawing.hits);
    }
    if (_animations && _viewport != null && StmDiagramController._inPlace(move)) {
      final plan = OutlineTransition.plan(last.level, level);
      if (plan.bands.isNotEmpty && drawing.levelFrame != null) {
        _rowMotion = StmRowMotion(plan, _now);
      }
    } else if (_animations && _viewport != null) {
      final plan = DrillTransition.plan(move.kind, last.level, level);
      if (plan.slides.isNotEmpty) {
        _drilling = StmDrill(plan, _now);
      }
    }
    _showPlayer();
    return true;
  }

  void _showLevel(DrillState? state) {
    _drill = state;
    _trail.value = state?.level.focus;
    final open = state?.openRows ?? const <String>[];
    if (!listEquals(open, _openRows.value)) {
      _openRows.value = List.unmodifiable(open);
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
