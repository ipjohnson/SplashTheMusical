import 'package:splash_the_musical/splash_the_musical.dart';

import 'stm_drawing.dart';
import 'stm_renderer_io.dart' if (dart.library.js_interop) 'stm_renderer_web.dart';

/// Renders sources off the UI thread: in an isolate of its own, which it keeps for each render, or on the web, which
/// has no isolates, in a later event of the one thread.
///
/// The parts are sent to the isolate once, so [icons] and [textMeasurer] run there. An icon provider that reads
/// Flutter's assets reads them before, as [StmAssetIcons.load] does. Several StmDiagram widgets may share one renderer.
abstract interface class StmRenderer {
  factory StmRenderer({
    IIconProvider? icons,
    ITextMeasurer? textMeasurer,
    MermaidOptions? options,
    List<IDiagramModule>? modules,
    List<IDiagramLook>? looks,
    List<ILayoutEngine>? layoutEngines,
    String? fontFamily,
  }) => createPlatformRenderer(
    StmRendererParts(
      icons: icons,
      textMeasurer: textMeasurer,
      options: options,
      modules: modules,
      looks: looks,
      layoutEngines: layoutEngines,
      fontFamily: fontFamily,
    ),
  );

  /// The drawing of a Mermaid or mockup source in the attribute output for the request: its look, a mockup's state,
  /// an animation's ending, and for a collapsible flowchart its closed groups and its parts measured for the motion of
  /// a group, as the kernel's ViewerRender.draw draws it. It completes with [StmRenderException] when the source does
  /// not render, and with [StateError] after [dispose].
  Future<StmDrawing> render(String source, {StmRenderRequest request = const StmRenderRequest()});

  /// Stops the isolate. A render still running completes with [StateError].
  void dispose();
}
