import 'package:flutter/rendering.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

import 'support.dart';

const _coloured = '''
flowchart LR
  subgraph S ["Group"]
    A --> B
  end
''';

/// The source DiagnosticLengthTests holds: Ccc at line 2, column 11, length 3 is refused.
const _refused = 'flowchart TD\n  A --> B Ccc\n';

/// A renderer that records what it renders, over a real one.
final class _Recording implements StmRenderer {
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

MermaidDiagnostic _diagnostic(int severity, int line, int column, int length) =>
    MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(severity, 'a problem', line, column)..length = length;

RenderEditable _editable(WidgetTester tester) => tester.allRenderObjects.whereType<RenderEditable>().single;

/// The pieces of text the field draws, each with its style, in order.
List<(String, TextStyle?)> _pieces(WidgetTester tester) {
  final pieces = <(String, TextStyle?)>[];
  _editable(tester).text!.visitChildren((span) {
    if (span is TextSpan && span.text != null) {
      pieces.add((span.text!, span.style));
    }
    return true;
  });
  return pieces;
}

TextStyle? _styleOf(WidgetTester tester, String text) => _pieces(tester).firstWhere((p) => p.$1 == text).$2;

Matcher _wavy(Color color) => isA<TextStyle>()
    .having((s) => s.decoration, 'decoration', TextDecoration.underline)
    .having((s) => s.decorationStyle, 'decorationStyle', TextDecorationStyle.wavy)
    .having((s) => s.decorationColor, 'decorationColor', color);

void main() {
  final theme = StmSourceTheme.light;

  testWidgets('colours a keyword and a string with the theme', (tester) async {
    final controller = StmSourceController(text: _coloured);
    addTearDown(controller.dispose);
    await pumpApp(tester, StmSourceField(controller: controller));
    expect(_styleOf(tester, 'subgraph')?.color, theme.keyword!.color);
    expect(_styleOf(tester, '"Group"')?.color, theme.string!.color);
    expect(_styleOf(tester, 'flowchart'), theme.diagramType);
    expect(_styleOf(tester, '-->'), theme.operator);
    expect(_pieces(tester).map((p) => p.$1).join(), _coloured);
  });

  testWidgets('draws in a theme the host replaces', (tester) async {
    final controller = StmSourceController(text: _coloured);
    addTearDown(controller.dispose);
    await pumpApp(tester, StmSourceField(controller: controller));
    controller.theme = StmSourceTheme.dark.copyWith(keyword: const TextStyle(color: Color(0xFF00FF00)));
    await tester.pump();
    expect(_styleOf(tester, 'subgraph')?.color, const Color(0xFF00FF00));
    expect(_styleOf(tester, '"Group"')?.color, StmSourceTheme.dark.string!.color);
    expect(_editable(tester).text!.style?.color, StmSourceTheme.dark.style.color);
  });

  testWidgets('underlines the token the render refuses with a wavy line', (tester) async {
    final renderer = StmRenderer();
    addTearDown(renderer.dispose);
    final diagram = StmDiagramController();
    addTearDown(diagram.dispose);
    final controller = StmSourceController(text: _refused);
    addTearDown(controller.dispose);
    await pumpApp(
      tester,
      StmSourceEditor(controller: controller, diagramController: diagram, renderer: renderer),
      size: const Size(800, 300),
    );
    final status = await settleRender(tester, diagram);
    expect(status, isA<StmRenderError>());
    await tester.pump();
    final error = controller.diagnostics.single;
    expect((error.line, error.column, error.length), (2, 11, 3));
    expect(controller.marks, [StmSourceMark(_refused.indexOf('Ccc'), _refused.indexOf('Ccc') + 3, error.severity)]);
    expect(_styleOf(tester, 'Ccc'), _wavy(theme.error));
    expect(_pieces(tester).where((p) => p.$2?.decorationStyle == TextDecorationStyle.wavy).map((p) => p.$1), ['Ccc']);
  });

  test('marks a point, a line and overlapping problems', () {
    final controller = StmSourceController(text: 'flowchart TD\n  A --> B\n');
    addTearDown(controller.dispose);

    controller.diagnostics = [_diagnostic(DiagnosticSeverity.Error, 2, 3, 0)];
    expect(controller.marks, [const StmSourceMark(15, 16, DiagnosticSeverity.Error)]);

    controller.diagnostics = [_diagnostic(DiagnosticSeverity.Error, 2, 10, 0)];
    expect(controller.marks, [const StmSourceMark(21, 22, DiagnosticSeverity.Error)], reason: 'the end of the line');

    controller.diagnostics = [_diagnostic(DiagnosticSeverity.Warning, 2, 0, 0)];
    expect(controller.marks, [const StmSourceMark(15, 22, DiagnosticSeverity.Warning)], reason: 'no column');

    controller.diagnostics = [
      _diagnostic(DiagnosticSeverity.Error, 9, 1, 3),
      _diagnostic(DiagnosticSeverity.Info, 0, 0, 0),
    ];
    expect(controller.marks, isEmpty, reason: 'no such line');

    controller.diagnostics = [
      _diagnostic(DiagnosticSeverity.Warning, 2, 3, 6),
      _diagnostic(DiagnosticSeverity.Error, 2, 5, 3),
    ];
    expect(controller.marks, [
      const StmSourceMark(15, 17, DiagnosticSeverity.Warning),
      const StmSourceMark(17, 20, DiagnosticSeverity.Error),
      const StmSourceMark(20, 21, DiagnosticSeverity.Warning),
    ]);
  });

  testWidgets('keeps the span tree while only the selection moves', (tester) async {
    final controller = StmSourceController(text: _coloured);
    addTearDown(controller.dispose);
    await pumpApp(tester, StmSourceField(controller: controller));
    final before = _editable(tester).text;
    controller.selection = const TextSelection.collapsed(offset: 5);
    await tester.pump();
    expect(identical(_editable(tester).text, before), isTrue);
    controller.text = '$_coloured  C\n';
    await tester.pump();
    expect(identical(_editable(tester).text, before), isFalse);
  });

  group('undo', () {
    late StmSourceController controller;
    late UndoHistoryController undo;

    setUp(() {
      controller = StmSourceController(text: 'flowchart LR\n');
      undo = UndoHistoryController();
    });

    tearDown(() {
      controller.dispose();
      undo.dispose();
    });

    Future<void> type(WidgetTester tester) async {
      await pumpApp(tester, StmSourceField(controller: controller, undoController: undo));
      // A tap gives the text a selection, and with it a first entry in the history.
      await tester.tap(find.byType(EditableText));
      await tester.pump(const Duration(seconds: 1));
      await tester.enterText(find.byType(EditableText), 'flowchart TD\n');
      await tester.pump(const Duration(seconds: 1));
      expect(undo.value.canUndo, isTrue);
    }

    testWidgets('undoes and redoes an edit through the UndoHistoryController', (tester) async {
      await type(tester);
      controller.diagnostics = [_diagnostic(DiagnosticSeverity.Error, 1, 11, 2)];
      await tester.pump(const Duration(seconds: 1));
      undo.undo();
      await tester.pump();
      expect(controller.text, 'flowchart LR\n');
      undo.redo();
      await tester.pump();
      expect(controller.text, 'flowchart TD\n');
    });

    testWidgets('undoes an edit with control Z', (tester) async {
      await type(tester);
      await tester.sendKeyDownEvent(LogicalKeyboardKey.controlLeft);
      await tester.sendKeyEvent(LogicalKeyboardKey.keyZ);
      await tester.sendKeyUpEvent(LogicalKeyboardKey.controlLeft);
      await tester.pump();
      expect(controller.text, 'flowchart LR\n');
    });
  });

  group('Tab', () {
    late StmSourceController controller;
    final changes = <String>[];

    setUp(() {
      controller = StmSourceController(text: 'mockup\nbody:\n- p: A\n- p: B\n');
      changes.clear();
    });

    tearDown(() => controller.dispose());

    Future<FocusNode> focus(WidgetTester tester) async {
      final node = FocusNode();
      addTearDown(node.dispose);
      await pumpApp(tester, StmSourceField(controller: controller, focusNode: node, onChanged: changes.add));
      node.requestFocus();
      await tester.pump();
      return node;
    }

    Future<void> shiftTab(WidgetTester tester) async {
      await tester.sendKeyDownEvent(LogicalKeyboardKey.shiftLeft);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.sendKeyUpEvent(LogicalKeyboardKey.shiftLeft);
      await tester.pump();
    }

    testWidgets('inserts two spaces at the cursor and keeps the focus', (tester) async {
      final node = await focus(tester);
      controller.selection = const TextSelection.collapsed(offset: 13);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.pump();
      expect(controller.text, 'mockup\nbody:\n  - p: A\n- p: B\n');
      expect(controller.selection, const TextSelection.collapsed(offset: 15));
      expect(node.hasFocus, isTrue);
      expect(changes, [controller.text]);
    });

    testWidgets('replaces a selection on one line with two spaces', (tester) async {
      await focus(tester);
      controller.selection = const TextSelection(baseOffset: 16, extentOffset: 18);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.pump();
      expect(controller.text, 'mockup\nbody:\n- p  A\n- p: B\n');
    });

    testWidgets('indents each line of a selection over lines, and Shift+Tab takes the spaces off', (tester) async {
      await focus(tester);
      controller.selection = const TextSelection(baseOffset: 14, extentOffset: 22);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.pump();
      expect(controller.text, 'mockup\nbody:\n  - p: A\n  - p: B\n');
      expect(controller.selection, const TextSelection(baseOffset: 16, extentOffset: 26));
      await shiftTab(tester);
      expect(controller.text, 'mockup\nbody:\n- p: A\n- p: B\n');
      expect(controller.selection, const TextSelection(baseOffset: 14, extentOffset: 22));
    });

    testWidgets('Shift+Tab takes up to two spaces off the line of the cursor', (tester) async {
      controller.text = 'mockup\nbody:\n   - p: A\n';
      await focus(tester);
      controller.selection = const TextSelection.collapsed(offset: 18);
      await shiftTab(tester);
      expect(controller.text, 'mockup\nbody:\n - p: A\n');
      expect(controller.selection, const TextSelection.collapsed(offset: 16));
      await shiftTab(tester);
      expect(controller.text, 'mockup\nbody:\n- p: A\n');
      await shiftTab(tester);
      expect(controller.text, 'mockup\nbody:\n- p: A\n', reason: 'no spaces are left');
      expect(changes, hasLength(2));
    });

    testWidgets('moves the focus from a field that is read only and inserts nothing', (tester) async {
      final node = FocusNode();
      addTearDown(node.dispose);
      await pumpApp(
        tester,
        Column(
          children: [
            Expanded(
              child: StmSourceField(controller: controller, focusNode: node, readOnly: true),
            ),
            Focus(child: const SizedBox(height: 10)),
          ],
        ),
      );
      node.requestFocus();
      await tester.pump();
      controller.selection = const TextSelection.collapsed(offset: 0);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.pump();
      expect(controller.text, 'mockup\nbody:\n- p: A\n- p: B\n');
      expect(node.hasFocus, isFalse);
    });
  });

  testWidgets('numbers the lines in a gutter that keeps to them as the field scrolls', (tester) async {
    final source = List.generate(200, (i) => '  A$i --> B$i').join('\n');
    final controller = StmSourceController(text: 'flowchart LR\n$source');
    addTearDown(controller.dispose);
    await pumpApp(tester, StmSourceField(controller: controller));
    final gutter = tester.renderObject<RenderParagraph>(
      find.byWidgetPredicate((w) => w is RichText && w.text.toPlainText().startsWith('1\n2\n')),
    );
    expect(gutter.text.toPlainText().split('\n'), List.generate(201, (i) => '${i + 1}'));

    double gutterY(int line) {
      final numbers = gutter.text.toPlainText();
      final at = line == 1 ? 0 : numbers.indexOf('\n$line\n') + 1;
      return gutter.localToGlobal(gutter.getOffsetForCaret(TextPosition(offset: at), Rect.zero)).dy;
    }

    double lineY(int line) {
      final editable = _editable(tester);
      final text = controller.text;
      var at = 0;
      for (var i = 1; i < line; i++) {
        at = text.indexOf('\n', at) + 1;
      }
      return editable.localToGlobal(editable.getLocalRectForCaret(TextPosition(offset: at)).topLeft).dy;
    }

    expect(gutterY(1), moreOrLessEquals(lineY(1), epsilon: 1));
    await tester.drag(find.byType(StmSourceField), const Offset(0, -2200));
    await tester.pumpAndSettle();
    expect(lineY(120), lessThan(300));
    expect(gutterY(120), moreOrLessEquals(lineY(120), epsilon: 1));
    expect(gutterY(125), moreOrLessEquals(lineY(125), epsilon: 1));
  });

  testWidgets('scrolls a long line sideways instead of wrapping it, so each line is one row of the gutter', (
    tester,
  ) async {
    final controller = StmSourceController(text: 'flowchart LR\n  ${'A' * 300} --> B\n  C\n');
    addTearDown(controller.dispose);
    await pumpApp(tester, StmSourceField(controller: controller));
    final editable = _editable(tester);
    final third = controller.text.indexOf('C');
    final row = editable.getLocalRectForCaret(const TextPosition(offset: 0)).height;
    expect(editable.getLocalRectForCaret(TextPosition(offset: third)).top, moreOrLessEquals(2 * row, epsilon: 1));
    expect(editable.size.width, greaterThan(1000));
    final scroll = tester.widgetList<SingleChildScrollView>(find.byType(SingleChildScrollView));
    expect(scroll.map((s) => s.scrollDirection), containsAll([Axis.vertical, Axis.horizontal]));
  });

  testWidgets('renders an edit again after the debounce', (tester) async {
    final renderer = _Recording();
    addTearDown(renderer.dispose);
    final diagram = StmDiagramController();
    addTearDown(diagram.dispose);
    final controller = StmSourceController(text: flowchart);
    addTearDown(controller.dispose);
    await pumpApp(
      tester,
      StmSourceEditor(controller: controller, diagramController: diagram, renderer: renderer),
      size: const Size(800, 300),
    );
    await settleRender(tester, diagram);
    expect(renderer.sources, [flowchart]);

    controller.text = '$flowchart  C --> D\n';
    await tester.pump(const Duration(milliseconds: 100));
    controller.text = '$flowchart  C --> E\n';
    await tester.pump(const Duration(milliseconds: 200));
    expect(renderer.sources, hasLength(1), reason: 'the text changed within the debounce');
    await tester.pump(const Duration(milliseconds: 150));
    final status = await settleRender(tester, diagram);
    expect(renderer.sources, [flowchart, '$flowchart  C --> E\n']);
    expect(status, isA<StmRenderDone>());
    expect(diagram.drawing!.hits.targets.map((t) => t.id), contains('E'));
  });

  testWidgets('clears the underlines when an edit renders', (tester) async {
    final renderer = StmRenderer();
    addTearDown(renderer.dispose);
    final diagram = StmDiagramController();
    addTearDown(diagram.dispose);
    final controller = StmSourceController(text: _refused);
    addTearDown(controller.dispose);
    await pumpApp(
      tester,
      StmSourceEditor(
        controller: controller,
        diagramController: diagram,
        renderer: renderer,
        debounce: const Duration(milliseconds: 50),
      ),
      size: const Size(800, 300),
    );
    await settleRender(tester, diagram);
    await tester.pump();
    expect(controller.diagnostics, hasLength(1));
    controller.text = 'flowchart TD\n  A --> B\n';
    await tester.pump(const Duration(milliseconds: 60));
    await settleRender(tester, diagram);
    await tester.pump();
    expect(controller.diagnostics, isEmpty);
    expect(_pieces(tester).where((p) => p.$2?.decoration == TextDecoration.underline), isEmpty);
  });
}
