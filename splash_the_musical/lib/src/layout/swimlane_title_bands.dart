// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneTitleBands {
	static const double Clearance = 4.0;
	static const double Epsilon = 0.001;
	static const double MinShared = 8.0;

	static void apply(SwimlaneGraph layout, String direction) {
		SwimlaneTitleBands.liftTopBands(layout, direction);
		SwimlaneTitleBands.shiftLeftBands(layout, direction);
		SwimlaneTitleBands.liftTopBands(layout, direction);
		SwimlaneTitleBands.shiftLeftBands(layout, direction);
	}

	static List<SwimlaneTitleBandsSegment> segments(SwimlaneEdge edge) {
		List<SwimlaneTitleBandsSegment> segments = <SwimlaneTitleBandsSegment>[];
		List<SwimlanePoint> points = <SwimlanePoint>[];
		List<SwimlanePoint> t2868_l = edge.points ?? (<SwimlanePoint>[]);
		int t2869_n = t2868_l.length;
		for (int t2870_i = 0; t2870_i < t2869_n; t2870_i++) {
			SwimlanePoint point = t2868_l[t2870_i];
			{
				if ((points.length == 0) || (!(((points[points.length - 1].x - point.x).abs() < 0.001) && ((points[points.length - 1].y - point.y).abs() < 0.001)))) {
					points.add(point);
				}
			}
		}
		for (int i = 0; i < (points.length - 1); i++) {
			SwimlanePoint a = points[i];
			SwimlanePoint b = points[i + 1];
			bool horizontal = ((a.y - b.y).abs() < 0.001) && ((a.x - b.x).abs() > 0.001);
			bool vertical = ((a.x - b.x).abs() < 0.001) && ((a.y - b.y).abs() > 0.001);
			if (horizontal || vertical) {
				segments.add(SwimlaneTitleBandsSegment.ofSwimlanePointSwimlanePointBoolBool(a, b, horizontal, vertical));
			}
		}
		return segments;
	}

	static double overlap(double a1, double a2, double b1, double b2) {
		return math.max(0.0, math.min(math.max(a1, a2), math.max(b1, b2)) - math.max(math.min(a1, a2), math.min(b1, b2)));
	}

	static SwimlaneRect? validRect(SwimlaneNode node) {
		SwimlaneRect? t2871_p;
		return ((((((((t2871_p = node.titleRect) != null) && t2871_p!.left.isFinite) && t2871_p!.right.isFinite) && t2871_p!.top.isFinite) && t2871_p!.bottom.isFinite) && (t2871_p!.right > t2871_p!.left)) && (t2871_p!.bottom > t2871_p!.top)) ? t2871_p! : null;
	}

	static List<SwimlaneNode> uniqueNodes(SwimlaneGraph layout) {
		Map<String, SwimlaneNode> byId = <String, SwimlaneNode>{};
		List<String> order = <String>[];
		List<SwimlaneNode> t2872_l = layout.nodes;
		int t2873_n = t2872_l.length;
		for (int t2874_i = 0; t2874_i < t2873_n; t2874_i++) {
			SwimlaneNode node = t2872_l[t2874_i];
			{
				if (!byId.containsKey(node.id)) {
					order.add(node.id);
				}
				byId[node.id] = node;
			}
		}
		List<SwimlaneNode> nodes = <SwimlaneNode>[];
		List<String> t2875_l = order;
		int t2876_n = t2875_l.length;
		for (int t2877_i = 0; t2877_i < t2876_n; t2877_i++) {
			String id = t2875_l[t2877_i];
			{
				nodes.add(dictionaryGet<String, SwimlaneNode>(byId, id));
			}
		}
		return nodes;
	}

	static void liftTopBands(SwimlaneGraph layout, String direction) {
		String upper = InvariantCase.toUpperInvariantString(direction);
		if (((upper == "LR") || (upper == "RL")) || (upper == "BT")) {
			return;
		}
		List<SwimlaneNode> nodes = SwimlaneTitleBands.uniqueNodes(layout);
		SwimlaneLanes model = SwimlaneLanes(nodes);
		List<(SwimlaneNode, SwimlaneRect)> lanes = <(SwimlaneNode, SwimlaneRect)>[];
		List<SwimlaneNode> t2878_l = nodes;
		int t2879_n = t2878_l.length;
		for (int t2880_i = 0; t2880_i < t2879_n; t2880_i++) {
			SwimlaneNode node = t2878_l[t2880_i];
			{
				SwimlaneRect? t2881_p = null;
				double? t2882_p = null;
				double? t2883_p = null;
				if (((((((!model.isLane(node.id)) || ((t2881_p = SwimlaneTitleBands.validRect(node)) == null)) || ((t2882_p = node.y) == null)) || ((t2883_p = node.height) == null)) || (!t2882_p!.isFinite)) || (!t2883_p!.isFinite)) || (t2883_p! <= 0.0)) {
					continue;
				}
				double titleHeight = t2881_p!.bottom - t2881_p!.top;
				if ((titleHeight <= 0.0) || ((t2881_p!.right - t2881_p!.left) < titleHeight)) {
					continue;
				}
				lanes.add((node, t2881_p!));
			}
		}
		if (lanes.length == 0) {
			return;
		}
		double topDelta = 0.0;
		List<SwimlaneEdge> t2884_l = layout.edges;
		int t2885_n = t2884_l.length;
		for (int t2886_i = 0; t2886_i < t2885_n; t2886_i++) {
			SwimlaneEdge edge = t2884_l[t2886_i];
			{
				if (edge.isLayoutOnly) {
					continue;
				}
				List<SwimlaneTitleBandsSegment> t2887_l = SwimlaneTitleBands.segments(edge);
				int t2888_n = t2887_l.length;
				for (int t2889_i = 0; t2889_i < t2888_n; t2889_i++) {
					SwimlaneTitleBandsSegment segment = t2887_l[t2889_i];
					{
						List<(SwimlaneNode, SwimlaneRect)> t2890_l = lanes;
						int t2891_n = t2890_l.length;
						for (int t2892_i = 0; t2892_i < t2891_n; t2892_i++) {
							(SwimlaneNode, SwimlaneRect) t2893_e = t2890_l[t2892_i];
							SwimlaneRect rect = t2893_e.$2;
							{
								double y = segment.a.y;
								if (((segment.horizontal && (y >= (rect.top - 0.001))) && (y <= (rect.bottom + 0.001))) && (SwimlaneTitleBands.overlap(segment.a.x, segment.b.x, rect.left, rect.right) >= 8.0)) {
									topDelta = math.max(topDelta, (rect.bottom - y) + 4.0);
								}
							}
						}
					}
				}
			}
		}
		if (topDelta <= 0.001) {
			return;
		}
		List<(SwimlaneNode, SwimlaneRect)> t2894_l = lanes;
		int t2895_n = t2894_l.length;
		for (int t2896_i = 0; t2896_i < t2895_n; t2896_i++) {
			(SwimlaneNode, SwimlaneRect) t2897_e = t2894_l[t2896_i];
			SwimlaneNode node = t2897_e.$1;
			SwimlaneRect rect = t2897_e.$2;
			{
				node!.y = node!.y! - (topDelta / 2.0);
				node!.height = node!.height! + topDelta;
				SwimlaneRect lifted = rect.copy();
				lifted.top = rect.top - topDelta;
				lifted.bottom = rect.bottom - topDelta;
				node!.titleRect = lifted;
			}
		}
	}

	static void shiftLeftBands(SwimlaneGraph layout, String direction) {
		if (InvariantCase.toUpperInvariantString(direction) != "LR") {
			return;
		}
		List<SwimlaneNode> nodes = SwimlaneTitleBands.uniqueNodes(layout);
		SwimlaneLanes model = SwimlaneLanes(nodes);
		List<(SwimlaneNode, SwimlaneRect)> lanes = <(SwimlaneNode, SwimlaneRect)>[];
		List<SwimlaneNode> t2898_l = nodes;
		int t2899_n = t2898_l.length;
		for (int t2900_i = 0; t2900_i < t2899_n; t2900_i++) {
			SwimlaneNode node = t2898_l[t2900_i];
			{
				SwimlaneRect? t2901_p = null;
				double? t2902_p = null;
				double? t2903_p = null;
				if (((((((!model.isLane(node.id)) || ((t2901_p = SwimlaneTitleBands.validRect(node)) == null)) || ((t2902_p = node.x) == null)) || ((t2903_p = node.width) == null)) || (!t2902_p!.isFinite)) || (!t2903_p!.isFinite)) || (t2903_p! <= 0.0)) {
					continue;
				}
				double titleWidth = t2901_p!.right - t2901_p!.left;
				if ((titleWidth <= 0.0) || ((t2901_p!.bottom - t2901_p!.top) < titleWidth)) {
					continue;
				}
				lanes.add((node, t2901_p!));
			}
		}
		if (lanes.length == 0) {
			return;
		}
		double leftDelta = 0.0;
		List<SwimlaneEdge> t2904_l = layout.edges;
		int t2905_n = t2904_l.length;
		for (int t2906_i = 0; t2906_i < t2905_n; t2906_i++) {
			SwimlaneEdge edge = t2904_l[t2906_i];
			{
				if (edge.isLayoutOnly) {
					continue;
				}
				List<SwimlaneTitleBandsSegment> t2907_l = SwimlaneTitleBands.segments(edge);
				int t2908_n = t2907_l.length;
				for (int t2909_i = 0; t2909_i < t2908_n; t2909_i++) {
					SwimlaneTitleBandsSegment segment = t2907_l[t2909_i];
					{
						List<(SwimlaneNode, SwimlaneRect)> t2910_l = lanes;
						int t2911_n = t2910_l.length;
						for (int t2912_i = 0; t2912_i < t2911_n; t2912_i++) {
							(SwimlaneNode, SwimlaneRect) t2913_e = t2910_l[t2912_i];
							SwimlaneRect rect = t2913_e.$2;
							{
								if (((segment.vertical && (segment.a.x >= (rect.left - 0.001))) && (segment.a.x <= (rect.right + 0.001))) && (SwimlaneTitleBands.overlap(segment.a.y, segment.b.y, rect.top, rect.bottom) >= 8.0)) {
									leftDelta = math.max(leftDelta, (rect.right - segment.a.x) + 4.0);
								} else if (((segment.horizontal && (segment.a.y >= (rect.top - 0.001))) && (segment.a.y <= (rect.bottom + 0.001))) && (SwimlaneTitleBands.overlap(segment.a.x, segment.b.x, rect.left, rect.right) >= 8.0)) {
									leftDelta = math.max(leftDelta, (rect.right - math.min(segment.a.x, segment.b.x)) + 4.0);
								}
							}
						}
					}
				}
			}
		}
		if (leftDelta <= 0.001) {
			return;
		}
		List<(SwimlaneNode, SwimlaneRect)> t2914_l = lanes;
		int t2915_n = t2914_l.length;
		for (int t2916_i = 0; t2916_i < t2915_n; t2916_i++) {
			(SwimlaneNode, SwimlaneRect) t2917_e = t2914_l[t2916_i];
			SwimlaneNode node = t2917_e.$1;
			SwimlaneRect rect = t2917_e.$2;
			{
				node!.x = node!.x! - (leftDelta / 2.0);
				node!.width = node!.width! + leftDelta;
				SwimlaneRect shifted = rect.copy();
				shifted.left = rect.left - leftDelta;
				shifted.right = rect.right - leftDelta;
				node!.titleRect = shifted;
			}
		}
	}
}
