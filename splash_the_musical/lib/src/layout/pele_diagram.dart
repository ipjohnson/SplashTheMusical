// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PeleDiagram {
	bool pooled = false;
	int nodeCount = 0;
	int groupCount = 0;
	int edgeCount = 0;
	int direction = 0;
	double nodeSpacing = 50.0;
	double rankSpacing = 50.0;
	double edgeSpacing = 20.0;
	double padding = 0.0;
	int routing = 0;
	double headRoom = 0.0;
	bool centre = false;
	bool endsInLine = false;
	bool narrow = false;
	bool pack = false;
	bool levels = false;
	bool square = false;
	bool choosePull = false;
	double groupMargin = 0.0;
	PeleMetrics metrics = PeleMetrics();
	late final Float64List nodeWidth;
	late final Float64List nodeHeight;
	late final Int32List nodeParent;
	late final Float64List nodeSpan;
	late final Float64List nodeSpanSideways;
	late final Float64List nodeX;
	late final Float64List nodeY;
	late final Int32List groupParent;
	late final Int32List groupDirection;
	late final Float64List groupPadTop;
	late final Float64List groupPadRight;
	late final Float64List groupPadBottom;
	late final Float64List groupPadLeft;
	late final Float64List groupTitleWidth;
	late final Float64List groupTitleHeight;
	late final List<bool> groupTitleLow;
	late final Int32List groupTitleSide;
	late final Float64List groupX;
	late final Float64List groupY;
	late final Float64List groupWidth;
	late final Float64List groupHeight;
	late final Float64List groupTitleX;
	late final Float64List groupTitleY;
	late final Int32List edgeSource;
	late final Int32List edgeTarget;
	late final Float64List edgeMinLen;
	late final Float64List edgeLabelWidth;
	late final Float64List edgeLabelHeight;
	late final Int32List edgeHeads;
	late final List<bool> edgeSourceShared;
	late final List<bool> edgeTargetShared;
	late final Float64List edgeStartLabelWidth;
	late final Float64List edgeStartLabelHeight;
	late final Float64List edgeEndLabelWidth;
	late final Float64List edgeEndLabelHeight;
	late final Float64List edgeStartMarker;
	late final Float64List edgeEndMarker;
	late final Float64List edgeStartMarkerWidth;
	late final Float64List edgeEndMarkerWidth;
	late final Float64List edgeStartLabelX;
	late final Float64List edgeStartLabelY;
	late final Float64List edgeEndLabelX;
	late final Float64List edgeEndLabelY;
	late final List<PeleRoute?> edgeRoute;
	late final Int32List edgeSourceSide;
	late final Int32List edgeTargetSide;
	late final Float64List edgeLabelX;
	late final Float64List edgeLabelY;
	double width = 0.0;
	double height = 0.0;

	PeleDiagram.ofIntIntInt(int nodes, int groups, int edges) {
		this.initOfIntIntIntPeleArena(nodes, groups, edges, null);
	}

	PeleDiagram.ofIntIntIntPeleArena(int nodes, int groups, int edges, PeleArena? arena) {
		this.initOfIntIntIntPeleArena(nodes, groups, edges, arena);
	}

	static Float64List doubles(PeleArena? arena, int count) {
		return (arena == null) ? (Float64List(count)) : arena!.doubles(count);
	}

	static Int32List ints(PeleArena? arena, int count) {
		return (arena == null) ? (Int32List(count)) : arena!.ints(count);
	}

	static List<bool> bools(PeleArena? arena, int count) {
		return (arena == null) ? (List<bool>.filled(count, false)) : arena!.bools(count);
	}

	void initOfIntIntIntPeleArena(int nodes, int groups, int edges, PeleArena? arena) {
		this.pooled = arena != null;
		this.nodeCount = nodes;
		this.groupCount = groups;
		this.edgeCount = edges;
		this.nodeWidth = PeleDiagram.doubles(arena, nodes);
		this.nodeHeight = PeleDiagram.doubles(arena, nodes);
		this.nodeParent = PeleDiagram.ints(arena, nodes);
		this.nodeSpan = PeleDiagram.doubles(arena, nodes);
		this.nodeSpanSideways = PeleDiagram.doubles(arena, nodes);
		this.nodeX = PeleDiagram.doubles(arena, nodes);
		this.nodeY = PeleDiagram.doubles(arena, nodes);
		for (int i = 0; i < nodes; i++) {
			this.nodeParent[i] = -1;
			this.nodeSpan[i] = double.nan;
			this.nodeSpanSideways[i] = double.nan;
		}
		this.groupParent = PeleDiagram.ints(arena, groups);
		this.groupDirection = PeleDiagram.ints(arena, groups);
		this.groupPadTop = PeleDiagram.doubles(arena, groups);
		this.groupPadRight = PeleDiagram.doubles(arena, groups);
		this.groupPadBottom = PeleDiagram.doubles(arena, groups);
		this.groupPadLeft = PeleDiagram.doubles(arena, groups);
		this.groupTitleWidth = PeleDiagram.doubles(arena, groups);
		this.groupTitleHeight = PeleDiagram.doubles(arena, groups);
		this.groupTitleLow = PeleDiagram.bools(arena, groups);
		this.groupTitleSide = PeleDiagram.ints(arena, groups);
		this.groupX = PeleDiagram.doubles(arena, groups);
		this.groupY = PeleDiagram.doubles(arena, groups);
		this.groupWidth = PeleDiagram.doubles(arena, groups);
		this.groupHeight = PeleDiagram.doubles(arena, groups);
		this.groupTitleX = PeleDiagram.doubles(arena, groups);
		this.groupTitleY = PeleDiagram.doubles(arena, groups);
		for (int i = 0; i < groups; i++) {
			this.groupParent[i] = -1;
			this.groupDirection[i] = -1;
		}
		this.edgeSource = PeleDiagram.ints(arena, edges);
		this.edgeTarget = PeleDiagram.ints(arena, edges);
		this.edgeMinLen = PeleDiagram.doubles(arena, edges);
		this.edgeLabelWidth = PeleDiagram.doubles(arena, edges);
		this.edgeLabelHeight = PeleDiagram.doubles(arena, edges);
		this.edgeHeads = PeleDiagram.ints(arena, edges);
		this.edgeSourceShared = PeleDiagram.bools(arena, edges);
		this.edgeTargetShared = PeleDiagram.bools(arena, edges);
		this.edgeStartLabelWidth = PeleDiagram.doubles(arena, edges);
		this.edgeStartLabelHeight = PeleDiagram.doubles(arena, edges);
		this.edgeEndLabelWidth = PeleDiagram.doubles(arena, edges);
		this.edgeEndLabelHeight = PeleDiagram.doubles(arena, edges);
		this.edgeStartMarker = PeleDiagram.doubles(arena, edges);
		this.edgeEndMarker = PeleDiagram.doubles(arena, edges);
		this.edgeStartMarkerWidth = PeleDiagram.doubles(arena, edges);
		this.edgeEndMarkerWidth = PeleDiagram.doubles(arena, edges);
		this.edgeStartLabelX = PeleDiagram.doubles(arena, edges);
		this.edgeStartLabelY = PeleDiagram.doubles(arena, edges);
		this.edgeEndLabelX = PeleDiagram.doubles(arena, edges);
		this.edgeEndLabelY = PeleDiagram.doubles(arena, edges);
		this.edgeRoute = List<PeleRoute?>.filled(edges, null);
		this.edgeSourceSide = PeleDiagram.ints(arena, edges);
		this.edgeTargetSide = PeleDiagram.ints(arena, edges);
		this.edgeLabelX = PeleDiagram.doubles(arena, edges);
		this.edgeLabelY = PeleDiagram.doubles(arena, edges);
		for (int i = 0; i < edges; i++) {
			this.edgeMinLen[i] = 1.0;
			this.edgeHeads[i] = 1;
			this.edgeRoute[i] = (arena == null) ? (PeleRoute()) : arena!.route();
		}
	}
}
