import 'package:flutter/gestures.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'support.dart';

/// A renderer that counts its renders, over a real one.
final class _Counting implements StmRenderer {
  final _inner = StmRenderer();
  final sources = <String>[];

  @override
  Future<StmDrawing> render(String source, {StmRenderRequest request = const StmRenderRequest()}) {
    sources.add(source);
    return _inner.render(source, request: request);
  }

  @override
  void dispose() => _inner.dispose();
}

const _size = Size(400, 300);
final _viewport = ViewerSize(_size.width, _size.height);

Camera _fitted(StmDiagramController c, [ViewerSize? viewport]) =>
    Camera.fit(c.drawing!.viewBox, viewport ?? _viewport, c.padding, c.limits);

ViewerPoint _under(Camera camera, Offset pixel) => camera.toDiagram(pixel.dx, pixel.dy);

Matcher _samePoint(ViewerPoint expected) => predicate<ViewerPoint>(
  (p) => (p.x - expected.x).abs() < 1e-6 && (p.y - expected.y).abs() < 1e-6,
  'the point ${expected.x}, ${expected.y}',
);

void main() {
  late StmDiagramController c;
  late _Counting renderer;

  setUp(() {
    c = StmDiagramController();
    renderer = _Counting();
  });

  tearDown(() {
    renderer.dispose();
  });

  Future<void> show(WidgetTester tester, {String source = flowchart, Size size = _size, bool autofocus = false}) async {
    await pumpDiagram(
      tester,
      StmDiagram(source: source, controller: c, renderer: renderer, autofocus: autofocus),
      size: size,
    );
    await settleRender(tester, c);
  }

  testWidgets('fits the diagram on its first drawing and reports the render done', (tester) async {
    await show(tester);
    final status = c.status.value;
    expect(status, isA<StmRenderDone>());
    expect((status! as StmRenderDone).diagnostics, isEmpty);
    expect(c.camera.value, isCamera(_fitted(c)));
    expect(c.hasMoved, isFalse);
  });

  testWidgets('applies the camera as one Transform, so pan and zoom render nothing again', (tester) async {
    await show(tester);
    c.zoomBy(3, focalPoint: const Offset(100, 100));
    c.panBy(const Offset(-25, 10));
    await tester.pump();
    final paint = tester.renderObject<RenderBox>(
      find.descendant(of: find.byType(RepaintBoundary).last, matching: find.byType(CustomPaint)),
    );
    final corner = c.camera.value.toScreen(c.drawing!.viewBox.x, c.drawing!.viewBox.y);
    final origin = paint.localToGlobal(Offset.zero);
    expect(origin.dx, moreOrLessEquals(corner.x));
    expect(origin.dy, moreOrLessEquals(corner.y));
    final far = paint.localToGlobal(Offset(c.drawing!.viewBox.width, 0));
    expect(far.dx - origin.dx, moreOrLessEquals(c.drawing!.viewBox.width * c.camera.value.scale));
    expect(renderer.sources, [flowchart]);
  });

  testWidgets('fits again on a resize until the camera moves, and holds a moved camera to the limits', (tester) async {
    await show(tester);
    var notified = 0;
    c.camera.addListener(() => notified++);
    await pumpDiagram(
      tester,
      StmDiagram(source: flowchart, controller: c, renderer: renderer),
      size: const Size(600, 500),
    );
    expect(c.camera.value, isCamera(_fitted(c, ViewerSize(600, 500))));
    expect(notified, 1);
    c.zoomBy(2);
    final moved = c.camera.value;
    await pumpDiagram(
      tester,
      StmDiagram(source: flowchart, controller: c, renderer: renderer),
      size: const Size(500, 400),
    );
    expect(c.hasMoved, isTrue);
    expect(c.camera.value, isCamera(moved.clamp(c.drawing!.viewBox, ViewerSize(500, 400), c.limits)));
    c.fit(animate: false);
    expect(c.hasMoved, isFalse);
    expect(c.camera.value, isCamera(_fitted(c, ViewerSize(500, 400))));
  });

  testWidgets('drag pans by the pointer\'s move', (tester) async {
    await show(tester);
    c.zoomBy(4);
    final before = c.camera.value;
    final gesture = await tester.startGesture(const Offset(200, 150));
    await gesture.moveBy(const Offset(40, 0));
    await tester.pump();
    final started = c.camera.value;
    await gesture.moveBy(const Offset(-30, 20));
    await tester.pump();
    await gesture.up();
    await tester.pump(kDoubleTapTimeout);
    expect(c.camera.value.scale, before.scale);
    expect(c.camera.value.offsetX - started.offsetX, moreOrLessEquals(-30));
    expect(c.camera.value.offsetY - started.offsetY, moreOrLessEquals(20));
    expect(c.hasMoved, isTrue);
  });

  testWidgets('a pinch zooms about the point between the fingers', (tester) async {
    await show(tester);
    final before = c.camera.value;
    const middle = Offset(200, 150);
    // The recognizer starts the pinch at the first finger's first move, when the point between the fingers is 5 px
    // left of the middle. What was under it then ends under the point between the fingers.
    final under = _under(before, middle - const Offset(5, 0));
    final one = await tester.startGesture(middle - const Offset(20, 0), pointer: 1);
    final two = await tester.startGesture(middle + const Offset(20, 0), pointer: 2);
    for (var i = 0; i < 4; i++) {
      await one.moveBy(const Offset(-10, 0));
      await two.moveBy(const Offset(10, 0));
      await tester.pump();
    }
    await one.up();
    await two.up();
    await tester.pump(kDoubleTapTimeout);
    expect(c.camera.value.scale, greaterThan(before.scale));
    final drawn = c.camera.value.toScreen(under.x, under.y);
    expect(drawn.x, moreOrLessEquals(middle.dx));
    expect(drawn.y, moreOrLessEquals(middle.dy));
  });

  testWidgets('ctrl or cmd and the wheel zoom about the pointer, and a plain wheel pans only with the focus', (
    tester,
  ) async {
    await show(tester);
    final pointer = TestPointer(1, PointerDeviceKind.mouse);
    const at = Offset(190, 140);
    await tester.sendEventToBinding(pointer.hover(at));
    for (final modifier in [LogicalKeyboardKey.controlLeft, LogicalKeyboardKey.metaLeft]) {
      final before = c.camera.value;
      await tester.sendKeyDownEvent(modifier);
      await tester.sendEventToBinding(pointer.scroll(const Offset(0, -100)));
      await tester.sendKeyUpEvent(modifier);
      await tester.pump();
      expect(c.camera.value.scale / before.scale, moreOrLessEquals(1.25));
      expect(_under(c.camera.value, at), _samePoint(_under(before, at)));
    }
    final zoomed = c.camera.value;
    await tester.sendEventToBinding(pointer.scroll(const Offset(0, 30)));
    await tester.pump();
    expect(c.camera.value, isCamera(zoomed));
    final node = Focus.of(tester.element(find.byType(GestureDetector)));
    node.requestFocus();
    await tester.pump();
    await tester.sendEventToBinding(pointer.scroll(const Offset(0, 30)));
    await tester.pump();
    expect(c.camera.value, isCamera(zoomed.pan(0, -30).clamp(c.drawing!.viewBox, _viewport, c.limits)));
  });

  testWidgets('a double-tap zooms in about the tap over a transition', (tester) async {
    await show(tester);
    final before = c.camera.value;
    const at = Offset(150, 150);
    await tester.tapAt(at);
    await tester.pump(kDoubleTapMinTime);
    await tester.tapAt(at);
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 100));
    expect(c.camera.value.scale, inExclusiveRange(before.scale, before.scale * 2));
    await tester.pumpAndSettle();
    final target = before.zoomAbout(2, at.dx, at.dy, c.limits).clamp(c.drawing!.viewBox, _viewport, c.limits);
    expect(c.camera.value, isCamera(target));
  });

  testWidgets('with the focus, + and - zoom, 0 fits and the arrows pan', (tester) async {
    await show(tester, autofocus: true);
    final fitted = c.camera.value;
    await tester.sendKeyEvent(LogicalKeyboardKey.equal);
    await tester.pumpAndSettle();
    expect(c.camera.value.scale / fitted.scale, moreOrLessEquals(1.25));
    await tester.sendKeyEvent(LogicalKeyboardKey.equal);
    await tester.sendKeyEvent(LogicalKeyboardKey.equal);
    await tester.pumpAndSettle();
    expect(c.camera.value.scale / fitted.scale, moreOrLessEquals(1.25 * 1.25 * 1.25));
    await tester.sendKeyEvent(LogicalKeyboardKey.minus);
    await tester.pumpAndSettle();
    expect(c.camera.value.scale / fitted.scale, moreOrLessEquals(1.25 * 1.25));
    final zoomed = c.camera.value;
    await tester.sendKeyEvent(LogicalKeyboardKey.arrowRight);
    await tester.sendKeyEvent(LogicalKeyboardKey.arrowDown);
    await tester.pump();
    expect(c.camera.value, isCamera(zoomed.pan(-40, 0).pan(0, -40).clamp(c.drawing!.viewBox, _viewport, c.limits)));
    await tester.sendKeyEvent(LogicalKeyboardKey.digit0);
    await tester.pumpAndSettle();
    expect(c.camera.value, isCamera(fitted));
    expect(c.hasMoved, isFalse);
  });

  testWidgets('zoomTo fits an element by its diagram id, and is false for an id the drawing lacks', (tester) async {
    await show(tester);
    expect(c.zoomTo('C'), isTrue);
    await tester.pumpAndSettle();
    expect(c.camera.value, isCamera(Camera.fit(c.drawing!.hits.bounds('C')!, _viewport, c.padding, c.limits)));
    final shown = c.camera.value;
    expect(c.zoomTo('missing'), isFalse);
    await tester.pumpAndSettle();
    expect(c.camera.value, isCamera(shown));
  });

  testWidgets('actualSize sets the scale to 1 about the middle', (tester) async {
    await show(tester, size: const Size(200, 150));
    c.actualSize();
    await tester.pumpAndSettle();
    expect(c.camera.value.scale, 1);
    expect(c.hasMoved, isTrue);
  });

  testWidgets('zoomBy and panBy are held to the limits', (tester) async {
    await show(tester);
    c.zoomBy(1000);
    expect(c.camera.value.scale, c.limits.maxScale);
    c.zoomBy(0.000001);
    expect(c.camera.value.scale, lessThan(c.limits.maxScale));
    expect(c.camera.value.scale, greaterThan(0));
    c.fit(animate: false);
    c.panBy(const Offset(10000, 0));
    final left = c.camera.value.toScreen(c.drawing!.viewBox.x, 0).x;
    expect(left, lessThanOrEqualTo(c.limits.margin + 1e-9));
  });

  testWidgets('the calls do nothing before the first drawing', (tester) async {
    final idle = StmDiagramController();
    addTearDown(idle.dispose);
    idle.fit();
    idle.actualSize();
    idle.zoomBy(2);
    idle.panBy(const Offset(5, 5));
    expect(idle.zoomTo('A'), isFalse);
    expect(idle.elementAt(Offset.zero), isNull);
    expect(idle.camera.value, isCamera(Camera.identity));
  });

  testWidgets('a tap gives the id of the element under it, or null', (tester) async {
    String? tapped = 'none';
    await pumpDiagram(
      tester,
      StmDiagram(source: flowchart, controller: c, renderer: renderer, onTap: (id) => tapped = id),
    );
    await settleRender(tester, c);
    final bounds = c.drawing!.hits.bounds('A')!;
    final centre = c.camera.value.toScreen(bounds.x + bounds.width / 2, bounds.y + bounds.height / 2);
    await tester.tapAt(Offset(centre.x, centre.y));
    await tester.pump(const Duration(milliseconds: 400));
    expect(tapped, 'A');
    await tester.tapAt(const Offset(2, 298));
    await tester.pump(const Duration(milliseconds: 400));
    expect(tapped, isNull);
  });

  testWidgets('reports a source that does not parse with its diagnostics and shows the message', (tester) async {
    await show(tester, source: 'flowchart LR\n  A -->');
    final status = c.status.value! as StmRenderError;
    expect(status.diagnostics, isNotEmpty);
    expect(find.text(status.message), findsOneWidget);
    expect(c.drawing, isNull);
  });

  testWidgets('reports a refused front matter value with the length of the value', (tester) async {
    await show(tester, source: '---\ntitle: "a \\q"\n---\npie\n  "A": 1\n');
    final status = c.status.value! as StmRenderError;
    expect(status.diagnostics.map((d) => (d.severity, d.line, d.column, d.length)), [
      (DiagnosticSeverity.Error, 2, 8, 6),
    ]);
  });

  testWidgets('reports a warning of a render done with the length of what it is about', (tester) async {
    const directive = '%%{init: {theme: dark}}%%';
    await show(tester, source: '$directive\npie\n  "A": 1\n');
    final status = c.status.value! as StmRenderDone;
    expect(status.diagnostics.map((d) => (d.severity, d.line, d.column, d.length)), [
      (DiagnosticSeverity.Warning, 1, 1, directive.length),
    ]);
  });

  testWidgets('shows the errorBuilder in place of the message', (tester) async {
    await pumpDiagram(
      tester,
      StmDiagram(
        source: 'flowchart LR\n  A -->',
        controller: c,
        renderer: renderer,
        errorBuilder: (context, error) => Text('line ${error.diagnostics.first.line}'),
      ),
    );
    await settleRender(tester, c);
    expect(find.textContaining('line '), findsOneWidget);
  });

  testWidgets('keeps the drawing it has while a new source renders and when it fails', (tester) async {
    await show(tester);
    await pumpDiagram(tester, StmDiagram(source: 'flowchart LR\n  A -->', controller: c, renderer: renderer));
    expect(c.status.value, isA<StmRenderPending>());
    expect(c.drawing!.source, flowchart);
    await settleRender(tester, c);
    expect(c.status.value, isA<StmRenderError>());
    expect(c.drawing!.source, flowchart);
    expect(find.byType(CustomPaint), findsWidgets);
    expect(find.text((c.status.value! as StmRenderError).message), findsNothing);
    await pumpDiagram(tester, StmDiagram(source: 'flowchart LR\n  X --> Y', controller: c, renderer: renderer));
    await settleRender(tester, c);
    expect(c.drawing!.hits.bounds('X'), isNotNull);
    expect(c.camera.value, isCamera(_fitted(c)));
    expect(renderer.sources, hasLength(3));
  });

  testWidgets('keeps a moved camera, held to the limits, on a new drawing', (tester) async {
    await show(tester);
    c.zoomBy(2);
    final moved = c.camera.value;
    await pumpDiagram(tester, StmDiagram(source: '$flowchart  C --> D\n', controller: c, renderer: renderer));
    await settleRender(tester, c);
    expect(c.drawing!.hits.bounds('D'), isNotNull);
    expect(c.camera.value, isCamera(moved.clamp(c.drawing!.viewBox, _viewport, c.limits)));
  });

  testWidgets('moves at once when the platform asks for no animations', (tester) async {
    await tester.pumpWidget(
      MediaQuery(
        data: const MediaQueryData(disableAnimations: true),
        child: Directionality(
          textDirection: TextDirection.ltr,
          child: Align(
            alignment: Alignment.topLeft,
            child: SizedBox.fromSize(
              size: _size,
              child: StmDiagram(source: flowchart, controller: c, renderer: renderer),
            ),
          ),
        ),
      ),
    );
    await settleRender(tester, c);
    c.zoomBy(2, animate: true);
    expect(c.camera.value.scale, moreOrLessEquals(_fitted(c).scale * 2));
    c.fit();
    expect(c.camera.value, isCamera(_fitted(c)));
  });

  testWidgets('makes its own controller and renderer when it is given none', (tester) async {
    final key = GlobalKey<StmDiagramState>();
    await pumpDiagram(tester, StmDiagram(key: key, source: flowchart));
    final own = key.currentState!.controller;
    await settleRender(tester, own);
    expect(own.status.value, isA<StmRenderDone>());
    expect(own.camera.value, isCamera(_fitted(own)));
    await tester.pumpWidget(const SizedBox());
  });

  testWidgets('moves to a new controller with the drawing it has', (tester) async {
    await show(tester);
    final next = StmDiagramController();
    addTearDown(next.dispose);
    await pumpDiagram(tester, StmDiagram(source: flowchart, controller: next, renderer: renderer));
    await tester.pump();
    expect(next.drawing, same(c.drawing));
    expect(next.camera.value, isCamera(_fitted(next)));
    expect(renderer.sources, [flowchart]);
  });
}
