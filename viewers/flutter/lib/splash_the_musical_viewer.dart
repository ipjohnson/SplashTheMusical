/// The Flutter viewer of SplashTheMusical: StmDiagram, its StmDiagramController and the StmRenderer that renders in an
/// isolate. docs/viewers.md of the repository describes it.
library;

export 'package:splash_the_musical/splash_the_musical.dart'
    show
        Camera,
        CameraLimits,
        DiagnosticSeverity,
        HitIndex,
        HitTarget,
        IIconProvider,
        ITextMeasurer,
        IconPack,
        IconRegistry,
        MermaidDiagnostic,
        ViewerPoint,
        ViewerRect,
        ViewerSize;

export 'src/asset_icons.dart';
export 'src/stm_diagram.dart';
export 'src/stm_diagram_controller.dart' hide StmDiagramControllerBinding;
export 'src/stm_drawing.dart' show StmDrawing, StmRenderException;
export 'src/stm_renderer.dart';
