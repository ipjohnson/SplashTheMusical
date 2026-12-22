import 'stm_drawing.dart';
import 'stm_renderer.dart';

StmRenderer createPlatformRenderer(StmRendererParts parts) => _EventRenderer(parts);

/// The web has no isolates, so each render runs in a later event of the page's thread, after the frame that asked.
final class _EventRenderer implements StmRenderer {
  _EventRenderer(this._parts);

  final StmRendererParts _parts;
  StmRendering? _rendering;
  var _disposed = false;

  @override
  Future<StmDrawing> render(String source, {String? look, bool collapsible = false, List<String>? collapsed}) async {
    await Future<void>.delayed(Duration.zero);
    if (_disposed) {
      throw StateError('The StmRenderer is disposed.');
    }
    return (_rendering ??= StmRendering(
      _parts,
    )).render(source, look: look, collapsible: collapsible, collapsed: collapsed);
  }

  @override
  void dispose() => _disposed = true;
}
