/// The Flutter viewer of SplashTheMusical: StmDiagram, its StmDiagramController and the StmRenderer that renders in an
/// isolate. docs/viewers.md of the repository describes it.
library;

export 'package:splash_the_musical/splash_the_musical.dart'
    show
        AnimatedLayer,
        AnimatedShape,
        AnimatedSvg,
        AnimationDotFill,
        AnimationFrame,
        AnimationHighlightStroke,
        AnimationLayerFrame,
        AnimationMark,
        AnimationMatrix,
        AnimationShapePaint,
        AnimationView,
        Camera,
        CameraLimits,
        CollapseGroup,
        CollapseLayers,
        CollapseMotion,
        CollapseMotionKind,
        CollapsePart,
        CollapsePlan,
        CollapseState,
        CollapseTransition,
        DiagnosticSeverity,
        DiagramGroup,
        HitIndex,
        HitTarget,
        IIconProvider,
        ITextMeasurer,
        IconPack,
        IconRegistry,
        MermaidDiagnostic,
        PlayerTimeline,
        ViewerPoint,
        ViewerRect,
        ViewerSize;

export 'src/asset_icons.dart';
export 'src/stm_diagram.dart';
export 'src/stm_diagram_controller.dart' hide StmDiagramControllerBinding;
export 'src/stm_drawing.dart' show StmAnimation, StmCollapseParts, StmDrawing, StmRenderException, StmStep;
export 'src/stm_renderer.dart';
