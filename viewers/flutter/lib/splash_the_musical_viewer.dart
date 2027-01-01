/// The Flutter viewer of SplashTheMusical: StmDiagram, its StmDiagramController, the StmRenderer that renders in an
/// isolate, and the source editor StmSourceField with StmSourceEditor, which pairs it with a diagram. docs/viewers.md
/// of the repository describes it.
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
        DiagramBox,
        DiagramCrumb,
        DiagramGroup,
        DiagramLevel,
        DiagramLevelFilter,
        DiagramLevelRow,
        DiagramOutline,
        DiagramOutlineMark,
        DiagramOutlineRow,
        DrillBand,
        DrillMove,
        DrillMoveKind,
        DrillPlan,
        DrillSlide,
        DrillState,
        DrillStop,
        DrillTransition,
        HitIndex,
        HitTarget,
        IIconProvider,
        ITextMeasurer,
        IconPack,
        IconRegistry,
        MermaidDiagnostic,
        OutlineBand,
        OutlineBandKind,
        OutlinePlan,
        OutlineTransition,
        PlayerEnding,
        PlayerTimeline,
        SchemaModules,
        SourceClassifier,
        SourceKind,
        SourceSpan,
        ViewerPoint,
        ViewerRect,
        ViewerSize;

export 'src/asset_icons.dart';
export 'src/stm_diagram.dart';
export 'src/stm_diagram_controller.dart' hide StmDiagramControllerBinding;
export 'src/stm_drawing.dart'
    show StmAnimation, StmCollapseParts, StmDrawing, StmRenderException, StmRenderRequest, StmStep;
export 'src/stm_renderer.dart';
export 'src/stm_source_editor.dart';
export 'src/stm_source_field.dart';
