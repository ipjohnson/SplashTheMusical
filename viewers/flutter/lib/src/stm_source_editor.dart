import 'dart:async';

import 'package:flutter/scheduler.dart';
import 'package:flutter/widgets.dart';
import 'package:splash_the_musical/splash_the_musical.dart' show IIconProvider, MermaidDiagnostic;

import 'stm_diagram.dart';
import 'stm_diagram_controller.dart';
import 'stm_renderer.dart';
import 'stm_source_field.dart';

/// A StmSourceField beside a StmDiagram of its text. An edit renders again once the text has not changed for
/// [debounce], and the diagnostics of the render's StmRenderDone or StmRenderError become the field's underlines. The
/// classifier runs on the UI isolate, and parsing and rendering stay in the renderer's isolate. The underlines stay
/// where they are while the reader types, until the next render reports.
class StmSourceEditor extends StatefulWidget {
  const StmSourceEditor({
    super.key,
    this.initialSource = '',
    this.controller,
    this.diagramController,
    this.undoController,
    this.renderer,
    this.icons,
    this.look,
    this.background,
    this.collapsible = false,
    this.debounce = const Duration(milliseconds: 300),
    this.direction = Axis.horizontal,
    this.divider,
    this.onChanged,
    this.errorBuilder,
    this.autofocus = false,
    this.contextMenuBuilder,
    this.selectionControls,
  });

  /// The text of the editor's own controller. Unused with a [controller].
  final String initialSource;

  /// The text and its colours. The editor makes its own of [initialSource] when none is given.
  final StmSourceController? controller;

  /// The diagram's controller. The diagram makes its own when none is given.
  final StmDiagramController? diagramController;

  final UndoHistoryController? undoController;

  /// As StmDiagram's.
  final StmRenderer? renderer;
  final IIconProvider? icons;
  final String? look;
  final Color? background;
  final bool collapsible;
  final StmErrorBuilder? errorBuilder;

  /// How long the text stays the same before the diagram renders it.
  final Duration debounce;

  /// Whether the diagram is to the right of the field or below it.
  final Axis direction;

  /// What separates the field and the diagram. A faint line of the theme's gutter colour by default.
  final Widget? divider;

  /// Called with the text after each edit.
  final ValueChanged<String>? onChanged;

  final bool autofocus;
  final EditableTextContextMenuBuilder? contextMenuBuilder;
  final TextSelectionControls? selectionControls;

  @override
  State<StmSourceEditor> createState() => StmSourceEditorState();
}

class StmSourceEditorState extends State<StmSourceEditor> {
  StmSourceController? _ownController;
  StmDiagramController? _ownDiagram;
  Timer? _timer;
  late String _source;

  /// The controller the field uses: the one it was given or its own.
  StmSourceController get controller => widget.controller ?? _ownController!;

  /// The controller the diagram uses: the one it was given or its own.
  StmDiagramController get diagramController => widget.diagramController ?? _ownDiagram!;

  /// The source the diagram draws, which trails the field's text by [StmSourceEditor.debounce].
  String get renderedSource => _source;

  @override
  void initState() {
    super.initState();
    if (widget.controller == null) {
      _ownController = StmSourceController(text: widget.initialSource);
    }
    if (widget.diagramController == null) {
      _ownDiagram = StmDiagramController();
    }
    _source = controller.text;
    controller.addListener(_edited);
    diagramController.status.addListener(_rendered);
  }

  @override
  void didUpdateWidget(StmSourceEditor oldWidget) {
    super.didUpdateWidget(oldWidget);
    final oldController = oldWidget.controller ?? _ownController!;
    if (widget.controller != oldWidget.controller) {
      oldController.removeListener(_edited);
      if (widget.controller != null) {
        _ownController?.dispose();
        _ownController = null;
      } else {
        _ownController = StmSourceController(text: oldController.text);
      }
      controller.addListener(_edited);
      _timer?.cancel();
      _source = controller.text;
    }
    if (widget.diagramController != oldWidget.diagramController) {
      (oldWidget.diagramController ?? _ownDiagram!).status.removeListener(_rendered);
      if (widget.diagramController != null) {
        _ownDiagram?.dispose();
        _ownDiagram = null;
      } else {
        _ownDiagram = StmDiagramController();
      }
      diagramController.status.addListener(_rendered);
    }
  }

  @override
  void dispose() {
    _timer?.cancel();
    controller.removeListener(_edited);
    diagramController.status.removeListener(_rendered);
    _ownController?.dispose();
    _ownDiagram?.dispose();
    super.dispose();
  }

  void _edited() {
    final text = controller.text;
    _timer?.cancel();
    _timer = null;
    if (text == _source) {
      return;
    }
    _timer = Timer(widget.debounce, () {
      _timer = null;
      if (mounted && controller.text != _source) {
        setState(() => _source = controller.text);
      }
    });
  }

  void _rendered() {
    final status = diagramController.status.value;
    final List<MermaidDiagnostic> diagnostics;
    switch (status) {
      case StmRenderDone(:final source) when source == _source:
        diagnostics = status.diagnostics;
      case StmRenderError(:final source) when source == _source:
        diagnostics = status.diagnostics;
      default:
        return;
    }
    // The diagram reports a status while it builds when its controller changes, when the field may not be marked.
    if (SchedulerBinding.instance.schedulerPhase == SchedulerPhase.persistentCallbacks) {
      SchedulerBinding.instance.addPostFrameCallback((_) {
        if (mounted) {
          controller.diagnostics = diagnostics;
        }
      });
    } else {
      controller.diagnostics = diagnostics;
    }
  }

  @override
  Widget build(BuildContext context) {
    final field = StmSourceField(
      controller: controller,
      undoController: widget.undoController,
      onChanged: widget.onChanged,
      autofocus: widget.autofocus,
      contextMenuBuilder: widget.contextMenuBuilder,
      selectionControls: widget.selectionControls,
    );
    final diagram = StmDiagram(
      source: _source,
      controller: diagramController,
      renderer: widget.renderer,
      icons: widget.icons,
      look: widget.look,
      background: widget.background,
      collapsible: widget.collapsible,
      errorBuilder: widget.errorBuilder,
    );
    final line = controller.theme.gutter.withValues(alpha: 0.4);
    final divider =
        widget.divider ??
        (widget.direction == Axis.horizontal
            ? SizedBox(width: 1, child: ColoredBox(color: line))
            : SizedBox(height: 1, child: ColoredBox(color: line)));
    return Flex(
      direction: widget.direction,
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Expanded(child: field),
        divider,
        Expanded(child: diagram),
      ],
    );
  }
}
