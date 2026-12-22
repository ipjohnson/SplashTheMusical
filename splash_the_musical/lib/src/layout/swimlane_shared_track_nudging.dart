// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneSharedTrackNudging {
	static const double EpsLocal = 0.001;
	static const double MinShared = 8.0;
	static const double TrackShift = 7.0;
	static const double MinTrackGap = 7.0;
	static const double SourceDetourStub = 20.0;
	static const double Buffer = 2.0;
	static const int MaxIterations = 12;
	static final Float64List Shifts = Float64List.fromList([-7.0, 7.0, -14.0, 14.0, -21.0, 21.0]);

	static void nudgeSharedInteriorSubpaths(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlaneSharedTrackNudgingSegmentLite> segmentsFor(SwimlaneEdge edge, List<SwimlanePoint> points) => SwimlaneGeometry.orthogonalSegmentsForPoints(points, 0.001).map((SwimlaneSegment segment) => SwimlaneSharedTrackNudgingSegmentLite(segment, edge, (segment.index >= 1) && (segment.index <= (points.length - 3)))).toList();
		List<SwimlaneSharedTrackNudgingSegmentLite> allSegments() {
			List<SwimlaneSharedTrackNudgingSegmentLite> result = <SwimlaneSharedTrackNudgingSegmentLite>[];
			List<SwimlaneEdge> t2800_l = edges;
			int t2801_n = t2800_l.length;
			for (int t2802_i = 0; t2802_i < t2801_n; t2802_i++) {
				SwimlaneEdge edge = t2800_l[t2802_i];
				{
					List<SwimlanePoint>? points = null;
					if (edge.isLayoutOnly || (!(((points = edge.points) != null) && (points!.length >= 2)))) {
						continue;
					}
					listAddRange(result, segmentsFor(edge, SwimlaneGeometry.dedupeConsecutivePoints(points!, 0.001)));
				}
			}
			return result;
		}
		bool hasCrowdedParallelTrack(SwimlaneSharedTrackNudgingSegmentLite a, SwimlaneSharedTrackNudgingSegmentLite b) {
			if (a.horizontal && b.horizontal) {
				return (SwimlaneGeometry.overlapLength(a.a.x, a.b.x, b.a.x, b.b.x) >= 8.0) && ((a.a.y - b.a.y).abs() < 7.0);
			}
			if (a.vertical && b.vertical) {
				return (SwimlaneGeometry.overlapLength(a.a.y, a.b.y, b.a.y, b.b.y) >= 8.0) && ((a.a.x - b.a.x).abs() < 7.0);
			}
			return false;
		}
		List<SwimlanePoint>? shiftedCandidate(SwimlaneSharedTrackNudgingSegmentLite segment, double shift) {
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(segment.edge.points ?? (<SwimlanePoint>[]), 0.001);
			if ((points.length < 4) || (segment.index >= (points.length - 1))) {
				return null;
			}
			List<SwimlanePoint> candidate = points.map((SwimlanePoint p) => p.copy()).toList();
			if (segment.horizontal) {
				candidate[segment.index].y += shift;
				candidate[segment.index + 1].y += shift;
			} else if (segment.vertical) {
				candidate[segment.index].x += shift;
				candidate[segment.index + 1].x += shift;
			} else {
				return null;
			}
			return (segmentsFor(segment.edge, candidate).length == (candidate.length - 1)) ? candidate : null;
		}
		SwimlanePoint nodeCenter(SwimlaneNode node, SwimlaneRect rect) => SwimlanePoint(node.x ?? ((rect.left + rect.right) / 2.0), node.y ?? ((rect.top + rect.bottom) / 2.0));
		SwimlaneSharedTrackNudgingSourceDetourContext? sourceDetourContextFor(SwimlaneSharedTrackNudgingSegmentLite segment) {
			SwimlaneEdge edge = segment.edge;
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(edge.points ?? (<SwimlanePoint>[]), 0.001);
			if ((points.length != 4) || (segment.index != 1)) {
				return null;
			}
			SwimlaneNode? sourceNode = ((edge.start ?? "").isEmpty) ? null : nodeByIdMap.get(edge.start!);
			SwimlaneNode? targetNode = ((edge.end ?? "").isEmpty) ? null : nodeByIdMap.get(edge.end!);
			SwimlaneRect? sourceRect = (sourceNode == null) ? null : SwimlaneGeometry.rectOfNodeBounds(sourceNode!);
			SwimlaneRect? targetRect = (targetNode == null) ? null : SwimlaneGeometry.rectOfNodeBounds(targetNode!);
			List<SwimlanePoint> tail = ListMembers.getRange<SwimlanePoint>(points, segment.index + 2, points.length - (segment.index + 2));
			if (((((sourceNode == null) || (targetNode == null)) || (sourceRect == null)) || (targetRect == null)) || (tail.length == 0)) {
				return null;
			}
			return SwimlaneSharedTrackNudgingSourceDetourContext(nodeCenter(sourceNode!, sourceRect!), nodeCenter(targetNode!, targetRect!), sourceRect!, tail);
		}
		List<SwimlanePoint>? verticalSourceDetour(SwimlaneSharedTrackNudgingSegmentLite segment, double shift, SwimlaneSharedTrackNudgingSourceDetourContext context) {
			bool targetBelow = context.targetCenter.y >= context.sourceCenter.y;
			double sourcePortY = targetBelow ? context.sourceRect.bottom : context.sourceRect.top;
			double stubY = sourcePortY + (targetBelow ? 20.0 : (-20.0));
			if ((targetBelow && (segment.b.y <= (stubY + 0.001))) || ((!targetBelow) && (segment.b.y >= (stubY - 0.001)))) {
				return null;
			}
			double railX = segment.a.x + shift;
			List<SwimlanePoint> path = <SwimlanePoint>[SwimlanePoint(context.sourceCenter.x, sourcePortY), SwimlanePoint(context.sourceCenter.x, stubY), SwimlanePoint(railX, stubY), SwimlanePoint(railX, segment.b.y), ...context.tail];
			return SwimlaneGeometry.dedupeConsecutivePoints(path, 0.001);
		}
		List<SwimlanePoint>? horizontalSourceDetour(SwimlaneSharedTrackNudgingSegmentLite segment, double shift, SwimlaneSharedTrackNudgingSourceDetourContext context) {
			bool targetRight = context.targetCenter.x >= context.sourceCenter.x;
			double sourcePortX = targetRight ? context.sourceRect.right : context.sourceRect.left;
			double stubX = sourcePortX + (targetRight ? 20.0 : (-20.0));
			if ((targetRight && (segment.b.x <= (stubX + 0.001))) || ((!targetRight) && (segment.b.x >= (stubX - 0.001)))) {
				return null;
			}
			double railY = segment.a.y + shift;
			List<SwimlanePoint> path = <SwimlanePoint>[SwimlanePoint(sourcePortX, context.sourceCenter.y), SwimlanePoint(stubX, context.sourceCenter.y), SwimlanePoint(stubX, railY), SwimlanePoint(segment.b.x, railY), ...context.tail];
			return SwimlaneGeometry.dedupeConsecutivePoints(path, 0.001);
		}
		List<SwimlanePoint>? sourceDetourCandidate(SwimlaneSharedTrackNudgingSegmentLite segment, double shift) {
			SwimlaneSharedTrackNudgingSourceDetourContext? context = null;
			if ((context = sourceDetourContextFor(segment)) == null) {
				return null;
			}
			if (segment.vertical) {
				return verticalSourceDetour(segment, shift, context!);
			}
			return segment.horizontal ? horizontalSourceDetour(segment, shift, context!) : null;
		}
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2806_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2806_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2806_t.$2;
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate) {
			List<SwimlaneSharedTrackNudgingSegmentLite> candidateSegments = segmentsFor(edge, candidate);
			if (candidateSegments.length != (candidate.length - 1)) {
				return false;
			}
			List<String> endpointIds = <String>[];
			if (!((edge.start ?? "").isEmpty)) {
				endpointIds.add(edge.start!);
			}
			if (!((edge.end ?? "").isEmpty)) {
				endpointIds.add(edge.end!);
			}
			List<String?> ownLabelIds = ((edge.labelNodeId ?? "").isEmpty) ? (<String?>[]) : (<String?>[edge.labelNodeId!]);
			List<SwimlaneSharedTrackNudgingSegmentLite> t2807_l = candidateSegments;
			int t2808_n = t2807_l.length;
			for (int t2809_i = 0; t2809_i < t2808_n; t2809_i++) {
				SwimlaneSharedTrackNudgingSegmentLite segment = t2807_l[t2809_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, ownLabelIds.cast<String>(), -2.0)) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2810_l = edges;
			int t2811_n = t2810_l.length;
			for (int t2812_i = 0; t2812_i < t2811_n; t2812_i++) {
				SwimlaneEdge other = t2810_l[t2812_i];
				{
					List<SwimlanePoint>? otherPoints = null;
					if (((identical(other, edge)) || other.isLayoutOnly) || (!(((otherPoints = other.points) != null) && (otherPoints!.length >= 2)))) {
						continue;
					}
					List<SwimlaneSharedTrackNudgingSegmentLite> t2815_l = candidateSegments;
					int t2816_n = t2815_l.length;
					for (int t2817_i = 0; t2817_i < t2816_n; t2817_i++) {
						SwimlaneSharedTrackNudgingSegmentLite candidateSegment = t2815_l[t2817_i];
						{
							List<SwimlaneSharedTrackNudgingSegmentLite> t2818_l = segmentsFor(other, SwimlaneGeometry.dedupeConsecutivePoints(otherPoints!, 0.001));
							int t2819_n = t2818_l.length;
							for (int t2820_i = 0; t2820_i < t2819_n; t2820_i++) {
								SwimlaneSharedTrackNudgingSegmentLite otherSegment = t2818_l[t2820_i];
								{
									if (hasCrowdedParallelTrack(candidateSegment, otherSegment)) {
										return false;
									}
									if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(candidateSegment.a, candidateSegment.b, otherSegment.a, otherSegment.b, 0.001)) {
										return false;
									}
								}
							}
						}
					}
				}
			}
			return true;
		}
		for (int iteration = 0; iteration < 12; iteration++) {
			List<SwimlaneSharedTrackNudgingSegmentLite> segments = allSegments();
			bool fix = false;
			for (int i = 0; (i < segments.length) && (!fix); i++) {
				for (int j = i + 1; (j < segments.length) && (!fix); j++) {
					SwimlaneSharedTrackNudgingSegmentLite first = segments[i];
					SwimlaneSharedTrackNudgingSegmentLite second = segments[j];
					if ((identical(first.edge, second.edge)) || (!hasCrowdedParallelTrack(first, second))) {
						continue;
					}
					List<SwimlaneSharedTrackNudgingSegmentLite> candidates = <SwimlaneSharedTrackNudgingSegmentLite>[];
					if (first.interior) {
						candidates.add(first);
					}
					if (second.interior) {
						candidates.add(second);
					}
					List<SwimlaneSharedTrackNudgingSegmentLite> t2821_l = candidates;
					int t2822_n = t2821_l.length;
					for (int t2823_i = 0; t2823_i < t2822_n; t2823_i++) {
						SwimlaneSharedTrackNudgingSegmentLite segment = t2821_l[t2823_i];
						{
							Float64List t2824_a = SwimlaneSharedTrackNudging.Shifts;
							int t2825_o = 0;
							int t2826_n = SwimlaneSharedTrackNudging.Shifts.length;
							for (int t2827_i = 0; t2827_i < t2826_n; t2827_i++) {
								double shift = t2824_a[t2825_o + t2827_i];
								{
									List<SwimlanePoint>? direct = shiftedCandidate(segment, shift);
									if ((direct != null) && candidateIsSafe(segment.edge, direct!)) {
										segment.edge.points = direct!;
										fix = true;
										break;
									}
									List<SwimlanePoint>? detoured = sourceDetourCandidate(segment, shift);
									if ((detoured != null) && candidateIsSafe(segment.edge, detoured!)) {
										segment.edge.points = detoured!;
										fix = true;
										break;
									}
								}
							}
							if (fix) {
								break;
							}
						}
					}
				}
			}
			if (!fix) {
				return;
			}
		}
	}
}
