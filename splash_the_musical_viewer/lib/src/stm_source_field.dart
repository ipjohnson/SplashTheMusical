import 'dart:math' as math;

import 'package:flutter/foundation.dart';
import 'package:flutter/services.dart';
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical/splash_the_musical.dart'
    show DiagnosticSeverity, MermaidDiagnostic, SourceClassifier, SourceKind, SourceSpan;

/// The colours and the font of a StmSourceField: a style for each SourceKind of the viewer kernel's SourceClassifier,
/// a colour for each DiagnosticSeverity, and the colours of the field and its gutter. A host replaces it with its own,
/// or with a [copyWith] of [light] or [dark], on [StmSourceController.theme].
@immutable
class StmSourceTheme {
  const StmSourceTheme({
    required this.style,
    this.frontMatterKey,
    this.frontMatterValue,
    this.directive,
    this.comment,
    this.diagramType,
    this.keyword,
    this.id,
    this.className,
    this.property,
    this.text,
    this.string,
    this.number,
    this.operator,
    this.punctuation,
    required this.error,
    required this.warning,
    required this.info,
    required this.background,
    required this.cursor,
    required this.selection,
    required this.gutter,
    required this.gutterBackground,
  });

  /// The font of the source and its colour where a span has no style of its own. Every line has the height of its
  /// strut, so the gutter's numbers keep to the lines.
  final TextStyle style;

  final TextStyle? frontMatterKey;
  final TextStyle? frontMatterValue;
  final TextStyle? directive;
  final TextStyle? comment;
  final TextStyle? diagramType;
  final TextStyle? keyword;
  final TextStyle? id;
  final TextStyle? className;
  final TextStyle? property;
  final TextStyle? text;
  final TextStyle? string;
  final TextStyle? number;
  final TextStyle? operator;
  final TextStyle? punctuation;

  /// The colour of the wavy underline of an error, a warning and an info.
  final Color error;
  final Color warning;
  final Color info;

  final Color background;
  final Color cursor;
  final Color selection;

  /// The colour of the line numbers and of the column behind them.
  final Color gutter;
  final Color gutterBackground;

  static const _font = TextStyle(
    fontFamily: 'Liberation Mono',
    fontFamilyFallback: ['Menlo', 'Consolas', 'DejaVu Sans Mono', 'Courier New', 'monospace'],
    fontSize: 13,
    height: 1.5,
  );

  /// Dark text on white.
  static final light = StmSourceTheme(
    style: _font.copyWith(color: const Color(0xFF1F2328)),
    frontMatterKey: const TextStyle(color: Color(0xFF0550AE)),
    frontMatterValue: const TextStyle(color: Color(0xFF0A3069)),
    directive: const TextStyle(color: Color(0xFF8250DF)),
    comment: const TextStyle(color: Color(0xFF6E7781), fontStyle: FontStyle.italic),
    diagramType: const TextStyle(color: Color(0xFFCF222E), fontWeight: FontWeight.bold),
    keyword: const TextStyle(color: Color(0xFFCF222E)),
    id: const TextStyle(color: Color(0xFF953800)),
    className: const TextStyle(color: Color(0xFF8250DF)),
    property: const TextStyle(color: Color(0xFF0550AE)),
    string: const TextStyle(color: Color(0xFF0A3069)),
    number: const TextStyle(color: Color(0xFF0550AE)),
    operator: const TextStyle(color: Color(0xFF116329)),
    punctuation: const TextStyle(color: Color(0xFF57606A)),
    error: const Color(0xFFCF222E),
    warning: const Color(0xFF9A6700),
    info: const Color(0xFF0969DA),
    background: const Color(0xFFFFFFFF),
    cursor: const Color(0xFF0969DA),
    selection: const Color(0x400969DA),
    gutter: const Color(0xFF8C959F),
    gutterBackground: const Color(0xFFF6F8FA),
  );

  /// Light text on near black.
  static final dark = StmSourceTheme(
    style: _font.copyWith(color: const Color(0xFFE6EDF3)),
    frontMatterKey: const TextStyle(color: Color(0xFF79C0FF)),
    frontMatterValue: const TextStyle(color: Color(0xFFA5D6FF)),
    directive: const TextStyle(color: Color(0xFFD2A8FF)),
    comment: const TextStyle(color: Color(0xFF8B949E), fontStyle: FontStyle.italic),
    diagramType: const TextStyle(color: Color(0xFFFF7B72), fontWeight: FontWeight.bold),
    keyword: const TextStyle(color: Color(0xFFFF7B72)),
    id: const TextStyle(color: Color(0xFFFFA657)),
    className: const TextStyle(color: Color(0xFFD2A8FF)),
    property: const TextStyle(color: Color(0xFF79C0FF)),
    string: const TextStyle(color: Color(0xFFA5D6FF)),
    number: const TextStyle(color: Color(0xFF79C0FF)),
    operator: const TextStyle(color: Color(0xFF7EE787)),
    punctuation: const TextStyle(color: Color(0xFF8B949E)),
    error: const Color(0xFFF85149),
    warning: const Color(0xFFD29922),
    info: const Color(0xFF58A6FF),
    background: const Color(0xFF0D1117),
    cursor: const Color(0xFF58A6FF),
    selection: const Color(0x66388BFD),
    gutter: const Color(0xFF6E7681),
    gutterBackground: const Color(0xFF010409),
  );

  /// The style of a SourceKind, or null where the kind keeps [style].
  TextStyle? styleOf(int kind) => switch (kind) {
    SourceKind.FrontMatterKey => frontMatterKey,
    SourceKind.FrontMatterValue => frontMatterValue,
    SourceKind.Directive => directive,
    SourceKind.Comment => comment,
    SourceKind.DiagramType => diagramType,
    SourceKind.Keyword => keyword,
    SourceKind.Id => id,
    SourceKind.ClassName => className,
    SourceKind.Property => property,
    SourceKind.Text => text,
    SourceKind.String => string,
    SourceKind.Number => number,
    SourceKind.Operator => operator,
    SourceKind.Punctuation => punctuation,
    _ => null,
  };

  /// The colour of the underline of a DiagnosticSeverity.
  Color colorOf(int severity) => switch (severity) {
    DiagnosticSeverity.Error => error,
    DiagnosticSeverity.Warning => warning,
    _ => info,
  };

  StmSourceTheme copyWith({
    TextStyle? style,
    TextStyle? frontMatterKey,
    TextStyle? frontMatterValue,
    TextStyle? directive,
    TextStyle? comment,
    TextStyle? diagramType,
    TextStyle? keyword,
    TextStyle? id,
    TextStyle? className,
    TextStyle? property,
    TextStyle? text,
    TextStyle? string,
    TextStyle? number,
    TextStyle? operator,
    TextStyle? punctuation,
    Color? error,
    Color? warning,
    Color? info,
    Color? background,
    Color? cursor,
    Color? selection,
    Color? gutter,
    Color? gutterBackground,
  }) => StmSourceTheme(
    style: style ?? this.style,
    frontMatterKey: frontMatterKey ?? this.frontMatterKey,
    frontMatterValue: frontMatterValue ?? this.frontMatterValue,
    directive: directive ?? this.directive,
    comment: comment ?? this.comment,
    diagramType: diagramType ?? this.diagramType,
    keyword: keyword ?? this.keyword,
    id: id ?? this.id,
    className: className ?? this.className,
    property: property ?? this.property,
    text: text ?? this.text,
    string: string ?? this.string,
    number: number ?? this.number,
    operator: operator ?? this.operator,
    punctuation: punctuation ?? this.punctuation,
    error: error ?? this.error,
    warning: warning ?? this.warning,
    info: info ?? this.info,
    background: background ?? this.background,
    cursor: cursor ?? this.cursor,
    selection: selection ?? this.selection,
    gutter: gutter ?? this.gutter,
    gutterBackground: gutterBackground ?? this.gutterBackground,
  );
}

/// The text of a StmSourceField. [buildTextSpan] colours the source by the spans of the viewer kernel's
/// SourceClassifier.classify, in the styles of [theme], and draws a wavy underline over each of [diagnostics].
///
/// A diagnostic is marked from its line and column over its length. One of length 0 is marked over one character, and
/// one with a line and no column over the line's text. A diagnostic of a line the source no longer has is not drawn.
/// The classification and the span tree are kept until the text, the diagnostics, the theme or the composing range
/// change, so moving the selection builds nothing.
class StmSourceController extends TextEditingController {
  StmSourceController({super.text, StmSourceTheme? theme}) : _theme = theme ?? StmSourceTheme.light;

  StmSourceTheme _theme;
  List<MermaidDiagnostic> _diagnostics = const [];
  var _revision = 0;

  String? _classifiedText;
  List<SourceSpan> _spans = const [];

  TextSpan? _built;
  String? _builtText;
  TextStyle? _builtStyle;
  TextRange _builtComposing = TextRange.empty;
  var _builtRevision = -1;

  /// The styles the source is drawn in.
  StmSourceTheme get theme => _theme;

  set theme(StmSourceTheme value) {
    if (identical(value, _theme)) {
      return;
    }
    _theme = value;
    _revision++;
    notifyListeners();
  }

  /// The problems to underline, such as those of StmRenderDone and StmRenderError, with lines and columns of [text].
  List<MermaidDiagnostic> get diagnostics => _diagnostics;

  set diagnostics(List<MermaidDiagnostic> value) {
    if (listEquals(value, _diagnostics)) {
      return;
    }
    _diagnostics = List.unmodifiable(value);
    _revision++;
    notifyListeners();
  }

  /// SourceClassifier.classify of [text], kept until the text changes.
  List<SourceSpan> get spans {
    final source = text;
    if (!identical(source, _classifiedText) && source != _classifiedText) {
      _spans = SourceClassifier.classify(source);
      _classifiedText = source;
    }
    return _spans;
  }

  /// The ranges of [text] each of [diagnostics] underlines, in source order and apart, with the severity drawn for
  /// each: the most severe where two overlap.
  List<StmSourceMark> get marks => _marks(text, _diagnostics);

  @override
  TextSpan buildTextSpan({required BuildContext context, TextStyle? style, required bool withComposing}) {
    final composing = withComposing && value.isComposingRangeValid ? value.composing : TextRange.empty;
    final source = text;
    final built = _built;
    if (built != null &&
        _builtRevision == _revision &&
        _builtStyle == style &&
        _builtComposing == composing &&
        (identical(_builtText, source) || _builtText == source)) {
      return built;
    }
    final span = TextSpan(style: style, children: _children(source, spans, _marks(source, _diagnostics), composing));
    _built = span;
    _builtText = source;
    _builtStyle = style;
    _builtComposing = composing;
    _builtRevision = _revision;
    return span;
  }

  List<InlineSpan> _children(String source, List<SourceSpan> spans, List<StmSourceMark> marks, TextRange composing) {
    final styles = <int, TextStyle?>{};
    TextStyle? styleOf(int kind, int severity, bool composed) {
      final key = (kind + 1) * 16 + (severity + 1) * 2 + (composed ? 1 : 0);
      return styles.putIfAbsent(key, () {
        var style = kind < 0 ? null : _theme.styleOf(kind);
        if (severity >= 0) {
          final wavy = TextStyle(
            decoration: TextDecoration.underline,
            decorationStyle: TextDecorationStyle.wavy,
            decorationColor: _theme.colorOf(severity),
          );
          style = style == null ? wavy : style.merge(wavy);
        }
        if (composed) {
          const underline = TextStyle(decoration: TextDecoration.underline, decorationStyle: TextDecorationStyle.solid);
          style = style == null ? underline : style.merge(underline);
        }
        return style;
      });
    }

    final children = <InlineSpan>[];
    final length = source.length;
    final hasComposing = composing.isValid && !composing.isCollapsed;
    var at = 0;
    var s = 0;
    var m = 0;
    while (at < length) {
      while (s < spans.length && spans[s].start + spans[s].length <= at) {
        s++;
      }
      while (m < marks.length && marks[m].end <= at) {
        m++;
      }
      var end = length;
      var kind = -1;
      if (s < spans.length) {
        final span = spans[s];
        if (span.start <= at) {
          kind = span.kind;
          end = span.start + span.length;
        } else {
          end = span.start;
        }
      }
      var severity = -1;
      if (m < marks.length) {
        final mark = marks[m];
        if (mark.start <= at) {
          severity = mark.severity;
          end = math.min(end, mark.end);
        } else {
          end = math.min(end, mark.start);
        }
      }
      var composed = false;
      if (hasComposing) {
        if (composing.start <= at && at < composing.end) {
          composed = true;
          end = math.min(end, composing.end);
        } else if (composing.start > at) {
          end = math.min(end, composing.start);
        }
      }
      end = math.min(end, length);
      children.add(TextSpan(text: source.substring(at, end), style: styleOf(kind, severity, composed)));
      at = end;
    }
    return children;
  }

  static List<StmSourceMark> _marks(String source, List<MermaidDiagnostic> diagnostics) {
    if (diagnostics.isEmpty) {
      return const [];
    }
    final lineStarts = <int>[0];
    for (var i = 0; i < source.length; i++) {
      if (source.codeUnitAt(i) == 0x0A) {
        lineStarts.add(i + 1);
      }
    }
    final raw = <StmSourceMark>[];
    for (final diagnostic in diagnostics) {
      final line = diagnostic.line;
      if (line < 1 || line > lineStarts.length) {
        continue;
      }
      final lineStart = lineStarts[line - 1];
      var lineEnd = line < lineStarts.length ? lineStarts[line] - 1 : source.length;
      if (lineEnd > lineStart && source.codeUnitAt(lineEnd - 1) == 0x0D) {
        lineEnd--;
      }
      int start;
      int end;
      if (diagnostic.column < 1) {
        start = lineStart;
        while (start < lineEnd && (source.codeUnitAt(start) == 0x20 || source.codeUnitAt(start) == 0x09)) {
          start++;
        }
        end = lineEnd;
      } else {
        start = math.min(lineStart + diagnostic.column - 1, lineEnd);
        end = diagnostic.length > 0 ? math.min(start + diagnostic.length, source.length) : start;
      }
      if (end <= start) {
        // A point: the character at it, or the one before it at the end of its line.
        if (start < lineEnd) {
          end = start + 1;
        } else if (start > lineStart) {
          start = start - 1;
          end = start + 1;
        } else {
          continue;
        }
      }
      raw.add(StmSourceMark(start, end, diagnostic.severity));
    }
    if (raw.length < 2) {
      return raw;
    }
    // Cut the marks at every edge, so overlapping ones become apart pieces with the most severe severity of each.
    final edges = <int>{
      for (final mark in raw) ...[mark.start, mark.end],
    }.toList()..sort();
    final marks = <StmSourceMark>[];
    for (var i = 0; i + 1 < edges.length; i++) {
      final from = edges[i];
      final to = edges[i + 1];
      var severity = -1;
      for (final mark in raw) {
        if (mark.start <= from && to <= mark.end && (severity < 0 || mark.severity < severity)) {
          severity = mark.severity;
        }
      }
      if (severity < 0) {
        continue;
      }
      if (marks.isNotEmpty && marks.last.end == from && marks.last.severity == severity) {
        marks[marks.length - 1] = StmSourceMark(marks.last.start, to, severity);
      } else {
        marks.add(StmSourceMark(from, to, severity));
      }
    }
    return marks;
  }
}

/// A range of a source that a diagnostic underlines, in UTF-16 code units, with its DiagnosticSeverity.
@immutable
class StmSourceMark {
  const StmSourceMark(this.start, this.end, this.severity);

  final int start;
  final int end;
  final int severity;

  @override
  bool operator ==(Object other) =>
      other is StmSourceMark && other.start == start && other.end == end && other.severity == severity;

  @override
  int get hashCode => Object.hash(start, end, severity);

  @override
  String toString() => 'StmSourceMark($start, $end, $severity)';
}

/// An editor of an STM source on Flutter's EditableText, with the colours and underlines of its
/// [StmSourceController], line numbers in a gutter that scrolls with the text, and undo through an
/// UndoHistoryController. Tab inserts [indent] at the cursor, or indents each line of a selection over several lines,
/// and Shift+Tab takes up to one [indent] of spaces off the start of each line it touches. Lines do not wrap: the
/// field scrolls sideways.
///
/// It depends only on Flutter's widgets library, so it draws no Material or Cupertino context menu or selection
/// handles itself. A host gives them through [contextMenuBuilder] and [selectionControls].
class StmSourceField extends StatefulWidget {
  const StmSourceField({
    super.key,
    this.controller,
    this.undoController,
    this.focusNode,
    this.onChanged,
    this.autofocus = false,
    this.readOnly = false,
    this.lineNumbers = true,
    this.indent = '  ',
    this.padding = const EdgeInsets.all(8),
    this.contextMenuBuilder,
    this.selectionControls,
  });

  /// The text and its colours. The field makes its own when none is given, which [StmSourceFieldState.controller]
  /// gives.
  final StmSourceController? controller;

  /// The undo history. The field makes its own when none is given, which [StmSourceFieldState.undoController] gives.
  final UndoHistoryController? undoController;

  final FocusNode? focusNode;

  /// Called with the text after each edit of the reader's, including Tab and Shift+Tab.
  final ValueChanged<String>? onChanged;

  final bool autofocus;
  final bool readOnly;

  /// Whether the gutter of line numbers shows.
  final bool lineNumbers;

  /// What Tab inserts. Front matter and mockup are indent-sensitive, so it is spaces.
  final String indent;

  /// The space around the text, and above and below the line numbers.
  final EdgeInsets padding;

  /// The menu of a right click or a long press, such as Material's AdaptiveTextSelectionToolbar.editableText. None
  /// shows when it is null.
  final EditableTextContextMenuBuilder? contextMenuBuilder;

  /// The selection handles of a touch screen, such as Material's materialTextSelectionControls. None show when it is
  /// null.
  final TextSelectionControls? selectionControls;

  @override
  State<StmSourceField> createState() => StmSourceFieldState();
}

class StmSourceFieldState extends State<StmSourceField> implements TextSelectionGestureDetectorBuilderDelegate {
  StmSourceController? _ownController;
  UndoHistoryController? _ownUndo;
  FocusNode? _ownFocus;
  late final TextSelectionGestureDetectorBuilder _gestures = TextSelectionGestureDetectorBuilder(delegate: this);
  final _vertical = ScrollController();
  final _horizontal = ScrollController();

  var _lineCount = 1;
  StmSourceTheme? _theme;
  List<MermaidDiagnostic> _diagnostics = const [];
  InlineSpan? _numbers;
  double? _gutterWidth;
  var _gutterDigits = 0;
  TextScaler? _gutterScaler;

  @override
  final GlobalKey<EditableTextState> editableTextKey = GlobalKey<EditableTextState>();

  @override
  bool get forcePressEnabled => false;

  @override
  bool get selectionEnabled => true;

  /// The controller the field uses: the one it was given or its own.
  StmSourceController get controller => widget.controller ?? (_ownController ??= StmSourceController());

  /// The undo history the field uses: the one it was given or its own.
  UndoHistoryController get undoController => widget.undoController ?? (_ownUndo ??= UndoHistoryController());

  FocusNode get _focus => widget.focusNode ?? (_ownFocus ??= FocusNode(debugLabel: 'StmSourceField'));

  @override
  void initState() {
    super.initState();
    controller.addListener(_changed);
    _measure();
  }

  @override
  void didUpdateWidget(StmSourceField oldWidget) {
    super.didUpdateWidget(oldWidget);
    final old = oldWidget.controller ?? _ownController;
    if (old != controller) {
      old?.removeListener(_changed);
      if (widget.controller != null) {
        _ownController?.dispose();
        _ownController = null;
      }
      controller.addListener(_changed);
      _measure();
    }
    final ownUndo = _ownUndo;
    if (widget.undoController != null && ownUndo != null) {
      // The EditableText lets go of it as it builds with the new one.
      _ownUndo = null;
      WidgetsBinding.instance.addPostFrameCallback((_) => ownUndo.dispose());
    }
  }

  @override
  void dispose() {
    controller.removeListener(_changed);
    _ownController?.dispose();
    _ownUndo?.dispose();
    _ownFocus?.dispose();
    _vertical.dispose();
    _horizontal.dispose();
    super.dispose();
  }

  void _changed() {
    final lines = _countLines(controller.text);
    if (lines != _lineCount || !identical(controller.theme, _theme) || controller.diagnostics != _diagnostics) {
      setState(_measure);
    }
  }

  static int _countLines(String text) {
    var lines = 1;
    for (var i = 0; i < text.length; i++) {
      if (text.codeUnitAt(i) == 0x0A) {
        lines++;
      }
    }
    return lines;
  }

  void _measure() {
    final theme = controller.theme;
    _lineCount = _countLines(controller.text);
    if (!identical(theme, _theme)) {
      _gutterWidth = null;
    }
    _theme = theme;
    _diagnostics = controller.diagnostics;
    _numbers = null;
  }

  TextStyle get _gutterStyle => _theme!.style.copyWith(color: _theme!.gutter, fontWeight: FontWeight.normal);

  /// The line numbers, one a line, each line with a diagnostic in the colour of its most severe one.
  InlineSpan _lineNumbers() {
    final cached = _numbers;
    if (cached != null) {
      return cached;
    }
    final severities = <int, int>{};
    for (final d in _diagnostics) {
      if (d.line >= 1 && d.line <= _lineCount) {
        final had = severities[d.line];
        if (had == null || d.severity < had) {
          severities[d.line] = d.severity;
        }
      }
    }
    final children = <InlineSpan>[];
    final plain = StringBuffer();
    for (var line = 1; line <= _lineCount; line++) {
      final severity = severities[line];
      if (severity == null) {
        plain.write(line);
      } else {
        if (plain.isNotEmpty) {
          children.add(TextSpan(text: plain.toString()));
          plain.clear();
        }
        children.add(
          TextSpan(
            text: '$line',
            style: TextStyle(color: _theme!.colorOf(severity), fontWeight: FontWeight.bold),
          ),
        );
      }
      if (line < _lineCount) {
        plain.write('\n');
      }
    }
    if (plain.isNotEmpty) {
      children.add(TextSpan(text: plain.toString()));
    }
    return _numbers = TextSpan(style: _gutterStyle, children: children);
  }

  double _gutterWidthOf(TextScaler scaler) {
    final digits = math.max(2, '$_lineCount'.length);
    final cached = _gutterWidth;
    if (cached != null && _gutterDigits == digits && _gutterScaler == scaler) {
      return cached;
    }
    final painter = TextPainter(
      text: TextSpan(
        text: '0' * digits,
        style: _gutterStyle.copyWith(fontWeight: FontWeight.bold),
      ),
      textDirection: TextDirection.ltr,
      textScaler: scaler,
    )..layout();
    final width = painter.width;
    painter.dispose();
    _gutterDigits = digits;
    _gutterScaler = scaler;
    return _gutterWidth = width;
  }

  void _indent(bool outdent) {
    final editable = editableTextKey.currentState;
    final value = controller.value;
    final selection = value.selection;
    if (editable == null || widget.readOnly || !selection.isValid) {
      return;
    }
    final next = outdent ? StmIndent.outdent(value, widget.indent.length) : StmIndent.indent(value, widget.indent);
    if (next != value) {
      editable.userUpdateTextEditingValue(next, SelectionChangedCause.keyboard);
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = controller.theme;
    final strut = StrutStyle.fromTextStyle(theme.style, forceStrutHeight: true);
    final scaler = MediaQuery.maybeTextScalerOf(context) ?? TextScaler.noScaling;
    final padding = widget.padding;
    final gutterWidth = widget.lineNumbers ? _gutterWidthOf(scaler) + padding.horizontal : 0.0;

    final editable = EditableText(
      key: editableTextKey,
      controller: controller,
      focusNode: _focus,
      undoController: undoController,
      style: theme.style,
      strutStyle: strut,
      cursorColor: theme.cursor,
      backgroundCursorColor: theme.gutter,
      selectionColor: theme.selection,
      selectionControls: widget.selectionControls,
      contextMenuBuilder: widget.contextMenuBuilder,
      keyboardType: TextInputType.multiline,
      textInputAction: TextInputAction.newline,
      maxLines: null,
      forceLine: false,
      autocorrect: false,
      enableSuggestions: false,
      smartDashesType: SmartDashesType.disabled,
      smartQuotesType: SmartQuotesType.disabled,
      autofocus: widget.autofocus,
      readOnly: widget.readOnly,
      onChanged: widget.onChanged,
      rendererIgnoresPointer: true,
      scrollPhysics: const NeverScrollableScrollPhysics(),
      showSelectionHandles:
          widget.selectionControls != null &&
          switch (defaultTargetPlatform) {
            TargetPlatform.android || TargetPlatform.iOS || TargetPlatform.fuchsia => true,
            TargetPlatform.linux || TargetPlatform.macOS || TargetPlatform.windows => false,
          },
    );

    return Shortcuts(
      shortcuts: const {
        SingleActivator(LogicalKeyboardKey.tab): _IndentIntent(),
        SingleActivator(LogicalKeyboardKey.tab, shift: true): _OutdentIntent(),
      },
      child: Actions(
        actions: {
          _IndentIntent: _IndentAction(this, outdent: false),
          _OutdentIntent: _IndentAction(this, outdent: true),
        },
        child: ColoredBox(
          color: theme.background,
          child: LayoutBuilder(
            builder: (context, constraints) {
              final height = constraints.hasBoundedHeight
                  ? math.max(0.0, constraints.maxHeight - padding.vertical)
                  : 0.0;
              return Stack(
                children: [
                  if (widget.lineNumbers)
                    Positioned(
                      left: 0,
                      top: 0,
                      bottom: 0,
                      width: gutterWidth,
                      child: ColoredBox(color: theme.gutterBackground),
                    ),
                  SingleChildScrollView(
                    controller: _vertical,
                    padding: EdgeInsets.only(top: padding.top, bottom: padding.bottom),
                    child: Row(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        if (widget.lineNumbers)
                          ExcludeSemantics(
                            child: SizedBox(
                              width: gutterWidth,
                              child: Padding(
                                padding: EdgeInsets.only(left: padding.left, right: padding.right),
                                child: Text.rich(
                                  _lineNumbers(),
                                  textAlign: TextAlign.right,
                                  strutStyle: strut,
                                  textScaler: scaler,
                                ),
                              ),
                            ),
                          ),
                        Expanded(
                          child: LayoutBuilder(
                            builder: (context, row) => SingleChildScrollView(
                              controller: _horizontal,
                              scrollDirection: Axis.horizontal,
                              child: ConstrainedBox(
                                constraints: BoxConstraints(minWidth: row.maxWidth, minHeight: height),
                                child: MouseRegion(
                                  cursor: SystemMouseCursors.text,
                                  child: _gestures.buildGestureDetector(
                                    behavior: HitTestBehavior.translucent,
                                    child: Padding(
                                      padding: EdgeInsets.only(left: padding.left, right: padding.right),
                                      child: ConstrainedBox(
                                        constraints: BoxConstraints(
                                          minWidth: math.max(0.0, row.maxWidth - padding.horizontal),
                                          minHeight: height,
                                        ),
                                        child: editable,
                                      ),
                                    ),
                                  ),
                                ),
                              ),
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                ],
              );
            },
          ),
        ),
      ),
    );
  }
}

/// Tab and Shift+Tab of a StmSourceField, as functions of the text and its selection.
abstract final class StmIndent {
  /// Inserts [indent] in place of a selection on one line, or before each line that has text of a selection over
  /// several lines.
  static TextEditingValue indent(TextEditingValue value, String indent) {
    final text = value.text;
    final selection = value.selection;
    final start = selection.start;
    final end = selection.end;
    if (!text.substring(start, end).contains('\n')) {
      return TextEditingValue(
        text: text.replaceRange(start, end, indent),
        selection: TextSelection.collapsed(offset: start + indent.length),
      );
    }
    final edits = <_Edit>[];
    for (final line in _lines(text, start, end)) {
      final lineEnd = _lineEnd(text, line);
      if (lineEnd > line) {
        edits.add(_Edit(line, 0, indent));
      }
    }
    return _apply(value, edits);
  }

  /// Takes up to [width] spaces off the start of each line the selection touches.
  static TextEditingValue outdent(TextEditingValue value, int width) {
    final text = value.text;
    final selection = value.selection;
    final edits = <_Edit>[];
    for (final line in _lines(text, selection.start, selection.end)) {
      var spaces = 0;
      while (spaces < width && line + spaces < text.length && text.codeUnitAt(line + spaces) == 0x20) {
        spaces++;
      }
      if (spaces > 0) {
        edits.add(_Edit(line, spaces, ''));
      }
    }
    return _apply(value, edits);
  }

  /// The start of each line from the one [start] is on to the one [end] is on, leaving out a last line that [end]
  /// only reaches the start of.
  static List<int> _lines(String text, int start, int end) {
    final lines = <int>[start == 0 ? 0 : text.lastIndexOf('\n', start - 1) + 1];
    for (var i = lines.first; i < end; i++) {
      if (text.codeUnitAt(i) == 0x0A && (i + 1 < end || end == start)) {
        lines.add(i + 1);
      }
    }
    return lines;
  }

  static int _lineEnd(String text, int line) {
    final end = text.indexOf('\n', line);
    return end < 0 ? text.length : end;
  }

  static TextEditingValue _apply(TextEditingValue value, List<_Edit> edits) {
    if (edits.isEmpty) {
      return value;
    }
    final text = value.text;
    final out = StringBuffer();
    var at = 0;
    for (final edit in edits) {
      out
        ..write(text.substring(at, edit.at))
        ..write(edit.insert);
      at = edit.at + edit.remove;
    }
    out.write(text.substring(at));
    int map(int offset) {
      var moved = offset;
      for (final edit in edits) {
        if (edit.at > offset) {
          break;
        }
        if (edit.remove > 0) {
          moved -= math.min(edit.remove, offset - edit.at);
        } else {
          moved += edit.insert.length;
        }
      }
      return moved;
    }

    final selection = value.selection;
    return TextEditingValue(
      text: out.toString(),
      selection: selection.copyWith(baseOffset: map(selection.baseOffset), extentOffset: map(selection.extentOffset)),
    );
  }
}

final class _Edit {
  const _Edit(this.at, this.remove, this.insert);

  final int at;
  final int remove;
  final String insert;
}

/// Tab or Shift+Tab, disabled in a read-only field so that the key moves the focus there.
final class _IndentAction extends Action<Intent> {
  _IndentAction(this.field, {required this.outdent});

  final StmSourceFieldState field;
  final bool outdent;

  @override
  bool isEnabled(Intent intent) => !field.widget.readOnly;

  @override
  Object? invoke(Intent intent) {
    field._indent(outdent);
    return null;
  }
}

final class _IndentIntent extends Intent {
  const _IndentIntent();
}

final class _OutdentIntent extends Intent {
  const _OutdentIntent();
}
