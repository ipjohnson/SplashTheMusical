import 'package:material_ui/material_ui.dart';
import 'package:splash_the_musical_viewer/splash_the_musical_viewer.dart';

/// A sample's source in StmSourceField beside its StmDiagram. An edit draws again after the editor's debounce, and the
/// render's diagnostics are underlined in the source and listed under it.
class EditorPage extends StatefulWidget {
  const EditorPage({super.key, required this.renderer, required this.title, required this.source});

  final StmRenderer renderer;
  final String title;
  final String source;

  @override
  State<EditorPage> createState() => _EditorPageState();
}

class _EditorPageState extends State<EditorPage> {
  late final _source = StmSourceController(text: widget.source);
  final _undo = UndoHistoryController();
  final _diagram = StmDiagramController();
  var _dark = false;

  @override
  void dispose() {
    _source.dispose();
    _undo.dispose();
    _diagram.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.sizeOf(context).width >= 720;
    return Scaffold(
      appBar: AppBar(
        title: Text('Edit: ${widget.title}'),
        actions: [
          ValueListenableBuilder<UndoHistoryValue>(
            valueListenable: _undo,
            builder: (context, value, _) => Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                IconButton(tooltip: 'Undo', icon: const Icon(Icons.undo), onPressed: value.canUndo ? _undo.undo : null),
                IconButton(tooltip: 'Redo', icon: const Icon(Icons.redo), onPressed: value.canRedo ? _undo.redo : null),
              ],
            ),
          ),
          IconButton(
            tooltip: _dark ? 'Light source' : 'Dark source',
            icon: Icon(_dark ? Icons.light_mode : Icons.dark_mode),
            onPressed: () => setState(() {
              _dark = !_dark;
              _source.theme = _dark ? StmSourceTheme.dark : StmSourceTheme.light;
            }),
          ),
        ],
      ),
      body: Column(
        children: [
          Expanded(
            child: StmSourceEditor(
              controller: _source,
              diagramController: _diagram,
              undoController: _undo,
              renderer: widget.renderer,
              background: Colors.white,
              direction: wide ? Axis.horizontal : Axis.vertical,
              autofocus: true,
              contextMenuBuilder: (context, state) =>
                  AdaptiveTextSelectionToolbar.editableText(editableTextState: state),
              selectionControls: materialTextSelectionControls,
            ),
          ),
          const Divider(height: 1),
          _Problems(source: _source),
        ],
      ),
    );
  }
}

/// The diagnostics the field underlines, one a line.
class _Problems extends StatelessWidget {
  const _Problems({required this.source});

  final StmSourceController source;

  @override
  Widget build(BuildContext context) {
    return ListenableBuilder(
      listenable: source,
      builder: (context, _) {
        final diagnostics = source.diagnostics;
        final lines = diagnostics.isEmpty
            ? const ['No problems']
            : [
                for (final d in diagnostics)
                  '${d.line}:${d.column} ${switch (d.severity) {
                    DiagnosticSeverity.Error => 'error',
                    DiagnosticSeverity.Warning => 'warning',
                    _ => 'info',
                  }}: ${d.message}',
              ];
        return ConstrainedBox(
          constraints: const BoxConstraints(maxHeight: 96),
          child: ListView(
            shrinkWrap: true,
            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
            children: [for (final line in lines) Text(line, maxLines: 2, overflow: TextOverflow.ellipsis)],
          ),
        );
      },
    );
  }
}
