// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class DiagramModuleBase implements IDiagramModule, IDiagramStyleRules {

	String get diagramType;

	bool detect(Uint16List text_a, int text_o, int text_n);

	MermaidDocument? parseDocument(Uint16List source_a, int source_o, int source_n, DiagramParseContext context);

	void writeDocument(MermaidDocument document, StringBuffer output);

	DiagramLayout layoutDocument(MermaidDocument document, DiagramRenderContext context);

	void renderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context);

	bool get animated {
		return false;
	}

	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.none(document.diagramType);
	}

	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder(<List<ScopeElement>>[], <ScopeElement>[]);
	}

	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return null;
	}

	List<String>? flowPath(MermaidDocument document, AnimationScope scope) {
		return null;
	}

	ScreenWalk? walk(MermaidDocument document, AnimationScope scope, ResourceLimits limits) {
		return null;
	}

	bool get laysOutPlayed {
		return false;
	}

	List<String>? states(MermaidDocument document) {
		return null;
	}

	LevelView? view(MermaidDocument document, MermaidConfig config, LevelChoice? choice, List<MermaidDiagnostic>? diagnostics) {
		return null;
	}

	bool layersDrawMore(MermaidDocument document, DiagramAnimation animation) {
		return false;
	}

	DiagramAnimation lowerPlayed(MermaidDocument document, DiagramAnimation lowered, AnimationStates? states) {
		return lowered;
	}

	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return AnimationTarget.ofStringStringStringDouble(null, null, null, 0.0);
	}

	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return null;
	}

	SweepGeometry? sweep(DiagramLayout layout, DiagramRenderContext context) {
		return null;
	}

	BoardGeometry? board(DiagramLayout layout, DiagramRenderContext context) {
		return null;
	}

	Map<String, BarGeometry>? bars(DiagramLayout layout) {
		return null;
	}

	(double, double)? followerNudge(DiagramLayout layout) {
		return null;
	}

	bool mayAnimateEdges(MermaidDocument document) {
		return false;
	}

	EdgeAnimations? edgeAnimations(DiagramLayout layout) {
		return null;
	}

	List<CssRule> styleRules(MermaidConfig config) {
		return <CssRule>[];
	}

	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return document;
	}

	MermaidDocument withData(MermaidDocument document, Map<String, String> data, ResourceLimits limits, Checkpoint checkpoint, void Function(MermaidDiagnostic) report) {
		return document;
	}

	String? sourceOf(MermaidDocument document) {
		return null;
	}
}
