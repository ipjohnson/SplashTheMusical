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
		List<SwimlanePoint> t2867_l = edge.points ?? (<SwimlanePoint>[]);
		int t2868_n = t2867_l.length;
		for (int t2869_i = 0; t2869_i < t2868_n; t2869_i++) {
			SwimlanePoint point = t2867_l[t2869_i];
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
		SwimlaneRect? t2870_p;
		return ((((((((t2870_p = node.titleRect) != null) && t2870_p!.left.isFinite) && t2870_p!.right.isFinite) && t2870_p!.top.isFinite) && t2870_p!.bottom.isFinite) && (t2870_p!.right > t2870_p!.left)) && (t2870_p!.bottom > t2870_p!.top)) ? t2870_p! : null;
	}

	static List<SwimlaneNode> uniqueNodes(SwimlaneGraph layout) {
		Map<String, SwimlaneNode> byId = <String, SwimlaneNode>{};
		List<String> order = <String>[];
		List<SwimlaneNode> t2871_l = layout.nodes;
		int t2872_n = t2871_l.length;
		for (int t2873_i = 0; t2873_i < t2872_n; t2873_i++) {
			SwimlaneNode node = t2871_l[t2873_i];
			{
				if (!byId.containsKey(node.id)) {
					order.add(node.id);
				}
				byId[node.id] = node;
			}
		}
		List<SwimlaneNode> nodes = <SwimlaneNode>[];
		List<String> t2874_l = order;
		int t2875_n = t2874_l.length;
		for (int t2876_i = 0; t2876_i < t2875_n; t2876_i++) {
			String id = t2874_l[t2876_i];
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
		List<SwimlaneNode> t2877_l = nodes;
		int t2878_n = t2877_l.length;
		for (int t2879_i = 0; t2879_i < t2878_n; t2879_i++) {
			SwimlaneNode node = t2877_l[t2879_i];
			{
				SwimlaneRect? t2880_p = null;
				double? t2881_p = null;
				double? t2882_p = null;
				if (((((((!model.isLane(node.id)) || ((t2880_p = SwimlaneTitleBands.validRect(node)) == null)) || ((t2881_p = node.y) == null)) || ((t2882_p = node.height) == null)) || (!t2881_p!.isFinite)) || (!t2882_p!.isFinite)) || (t2882_p! <= 0.0)) {
					continue;
				}
				double titleHeight = t2880_p!.bottom - t2880_p!.top;
				if ((titleHeight <= 0.0) || ((t2880_p!.right - t2880_p!.left) < titleHeight)) {
					continue;
				}
				lanes.add((node, t2880_p!));
			}
		}
		if (lanes.length == 0) {
			return;
		}
		double topDelta = 0.0;
		List<SwimlaneEdge> t2883_l = layout.edges;
		int t2884_n = t2883_l.length;
		for (int t2885_i = 0; t2885_i < t2884_n; t2885_i++) {
			SwimlaneEdge edge = t2883_l[t2885_i];
			{
				if (edge.isLayoutOnly) {
					continue;
				}
				List<SwimlaneTitleBandsSegment> t2886_l = SwimlaneTitleBands.segments(edge);
				int t2887_n = t2886_l.length;
				for (int t2888_i = 0; t2888_i < t2887_n; t2888_i++) {
					SwimlaneTitleBandsSegment segment = t2886_l[t2888_i];
					{
						List<(SwimlaneNode, SwimlaneRect)> t2889_l = lanes;
						int t2890_n = t2889_l.length;
						for (int t2891_i = 0; t2891_i < t2890_n; t2891_i++) {
							(SwimlaneNode, SwimlaneRect) t2892_e = t2889_l[t2891_i];
							SwimlaneRect rect = t2892_e.$2;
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
		List<(SwimlaneNode, SwimlaneRect)> t2893_l = lanes;
		int t2894_n = t2893_l.length;
		for (int t2895_i = 0; t2895_i < t2894_n; t2895_i++) {
			(SwimlaneNode, SwimlaneRect) t2896_e = t2893_l[t2895_i];
			SwimlaneNode node = t2896_e.$1;
			SwimlaneRect rect = t2896_e.$2;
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
		List<SwimlaneNode> t2897_l = nodes;
		int t2898_n = t2897_l.length;
		for (int t2899_i = 0; t2899_i < t2898_n; t2899_i++) {
			SwimlaneNode node = t2897_l[t2899_i];
			{
				SwimlaneRect? t2900_p = null;
				double? t2901_p = null;
				double? t2902_p = null;
				if (((((((!model.isLane(node.id)) || ((t2900_p = SwimlaneTitleBands.validRect(node)) == null)) || ((t2901_p = node.x) == null)) || ((t2902_p = node.width) == null)) || (!t2901_p!.isFinite)) || (!t2902_p!.isFinite)) || (t2902_p! <= 0.0)) {
					continue;
				}
				double titleWidth = t2900_p!.right - t2900_p!.left;
				if ((titleWidth <= 0.0) || ((t2900_p!.bottom - t2900_p!.top) < titleWidth)) {
					continue;
				}
				lanes.add((node, t2900_p!));
			}
		}
		if (lanes.length == 0) {
			return;
		}
		double leftDelta = 0.0;
		List<SwimlaneEdge> t2903_l = layout.edges;
		int t2904_n = t2903_l.length;
		for (int t2905_i = 0; t2905_i < t2904_n; t2905_i++) {
			SwimlaneEdge edge = t2903_l[t2905_i];
			{
				if (edge.isLayoutOnly) {
					continue;
				}
				List<SwimlaneTitleBandsSegment> t2906_l = SwimlaneTitleBands.segments(edge);
				int t2907_n = t2906_l.length;
				for (int t2908_i = 0; t2908_i < t2907_n; t2908_i++) {
					SwimlaneTitleBandsSegment segment = t2906_l[t2908_i];
					{
						List<(SwimlaneNode, SwimlaneRect)> t2909_l = lanes;
						int t2910_n = t2909_l.length;
						for (int t2911_i = 0; t2911_i < t2910_n; t2911_i++) {
							(SwimlaneNode, SwimlaneRect) t2912_e = t2909_l[t2911_i];
							SwimlaneRect rect = t2912_e.$2;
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
		List<(SwimlaneNode, SwimlaneRect)> t2913_l = lanes;
		int t2914_n = t2913_l.length;
		for (int t2915_i = 0; t2915_i < t2914_n; t2915_i++) {
			(SwimlaneNode, SwimlaneRect) t2916_e = t2913_l[t2915_i];
			SwimlaneNode node = t2916_e.$1;
			SwimlaneRect rect = t2916_e.$2;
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
