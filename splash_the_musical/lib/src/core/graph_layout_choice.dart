// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GraphLayoutChoice {
	int engine = 0;
	String? warning = null;
	ILayoutEngine? host = null;
	static const String Elk = "elk";
	static const String Dagre = "dagre";
	static const String ElkBox = "elk.box";
	static const String Dread = "dread";
	static const String DreadLevels = "dread.levels";
	static final List<String?> OtherRegistered = GraphLayoutChoice.buildOtherRegistered();

	GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(int Engine, String? Warning, ILayoutEngine? Host) {
		this.engine = Engine;
		this.warning = Warning;
		this.host = Host;
	}

	GraphLayoutChoice();

	GraphLayoutChoice._copy(GraphLayoutChoice other) {
		this.engine = other.engine;
		this.warning = other.warning;
		this.host = other.host;
	}

	GraphLayoutChoice copy() {
		return GraphLayoutChoice._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GraphLayoutChoice && this.engine == other.engine && this.warning == other.warning && this.host == other.host;
	}

	@override
	int get hashCode => Object.hash(this.engine, this.warning, this.host);

	static List<String?> buildOtherRegistered() {
		return <String?>["swimlane", "cose-bilkent", "elk.stress", "elk.force", "elk.mrtree", "elk.sporeOverlap", "elk.rectpacking"];
	}

	static GraphLayoutChoice forMermaidConfig(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		return GraphLayoutChoice.forStringElkConfig(config.layout, config.elk);
	}

	static GraphLayoutChoice forStringElkConfigDiagramRenderContext(String? layout, ElkConfig elk, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		ILayoutEngine? host = null;
		return ((host = GraphLayoutChoice.hostEngine(layout, context)) != null) ? (GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(2, null, host!)) : GraphLayoutChoice.forStringElkConfig(layout, elk);
	}

	static ILayoutEngine? hostEngine(String? layout, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		if (layout == null) {
			return null;
		}
		return context.layoutEngine(layout!) ?? ((layout! == "dread.levels") ? PeleLayoutEngine.levels : (((layout! == "dread") || ((((layout! == "elk") || (layout! == "elk.box")) && (context.elkEngine == null)) && (!context.dagreForElk))) ? PeleLayoutEngine.instance : null));
	}

	static bool isElkFallback(String? layout, ILayoutEngine host) {
		return (host == PeleLayoutEngine.instance) && ((layout == "elk") || (layout == "elk.box"));
	}

	static GraphLayoutChoice forStringElkConfig(String? layout, ElkConfig elk) {
		if (elk == null) {
			throw ArgumentError("ArgumentNullException: elk");
		}
		if (layout == "dagre") {
			return GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(0, null, null);
		}
		if ((layout == "elk") || (layout == "elk.box")) {
			String? value = null;
			return ((value = GraphLayoutChoice.outOfScope(elk)) != null) ? (GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(0, "STM's layered engine does not take the ELK option ${value!}, so the diagram is laid out with dagre.", null)) : (GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(1, null, null));
		}
		return (ArrayIndexOf.indexOfStringArrayString(GraphLayoutChoice.OtherRegistered, layout) >= 0) ? (GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(0, "STM does not have the layout ${layout ?? ""}, so the diagram is laid out with dagre.", null)) : (GraphLayoutChoice.ofGraphLayoutEngineStringILayoutEngine(0, "Layout algorithm ${layout ?? ""} is not registered. Using dagre as fallback.", null));
	}

	static String? outOfScope(ElkConfig elk) {
		if (elk == null) {
			throw ArgumentError("ArgumentNullException: elk");
		}
		FlowchartElkPreset preset = FlowchartElk.resolvePreset(elk.preset);
		FlowchartElkPreset expected = FlowchartElk.defaultPreset;
		if (((((!(preset == expected)) && (elk.layeringStrategy == null)) && (elk.nodePlacementStrategy == null)) && (elk.nodePlacementAlignment == null)) && (elk.cycleBreakingStrategy == null)) {
			return "preset=${elk.preset ?? ""}";
		}
		if ((elk.layeringStrategy ?? preset.layering) != expected.layering) {
			return "layeringStrategy=${elk.layeringStrategy ?? preset.layering}";
		}
		if ((elk.nodePlacementStrategy ?? preset.placement) != expected.placement) {
			return "nodePlacementStrategy=${elk.nodePlacementStrategy ?? preset.placement}";
		}
		if ((elk.nodePlacementStrategy ?? preset.containerPlacement) != expected.containerPlacement) {
			return "nodePlacementStrategy=${elk.nodePlacementStrategy ?? preset.containerPlacement}";
		}
		if ((elk.nodePlacementAlignment ?? preset.alignment) != expected.alignment) {
			return "nodePlacementAlignment=${elk.nodePlacementAlignment ?? preset.alignment}";
		}
		if ((elk.cycleBreakingStrategy ?? preset.cycleBreaking) != expected.cycleBreaking) {
			return "cycleBreakingStrategy=${elk.cycleBreakingStrategy ?? preset.cycleBreaking}";
		}
		if (elk.mergeEdges ?? false) {
			return "mergeEdges=true";
		}
		if (elk.forceNodeModelOrder ?? false) {
			return "forceNodeModelOrder=true";
		}
		return (elk.considerModelOrder != "NODES_AND_EDGES") ? "considerModelOrder=${elk.considerModelOrder ?? "undefined"}" : null;
	}
}
