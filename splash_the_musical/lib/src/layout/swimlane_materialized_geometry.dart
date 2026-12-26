// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneMaterializedGeometry {
	static const double EpsLocal = 0.001;
	static const double MinShared = 8.0;

	static Map<SwimlaneEdge, List<SwimlanePoint>> newCrossingReplacements() {
		return <SwimlaneEdge, List<SwimlanePoint>>{};
	}

	static List<String> crossingEndpointIds(SwimlaneEdge edge) {
		List<String> ids = <String>[];
		if (!((edge.start ?? "").isEmpty)) {
			ids.add(edge.start!);
		}
		if (!((edge.end ?? "").isEmpty)) {
			ids.add(edge.end!);
		}
		return ids;
	}

	static String crossingPathKey(List<SwimlanePoint> points) {
		int t2005_b = points.length * 20;
		StringBuffer key = StringBuffer();
		for (int i = 0; i < points.length; i++) {
			if (i > 0) {
				(key..writeCharCode(124));
			}
			((((key..write(SwimlaneGeometry.toFixed(points[i].x, 3) ?? "")))..writeCharCode(44))..write(SwimlaneGeometry.toFixed(points[i].y, 3) ?? ""));
		}
		return key.toString();
	}

	static void reassignCrossingExternalRailChannels(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint> replacementPointsFor(SwimlaneEdge edge, Map<SwimlaneEdge, List<SwimlanePoint>>? replacements) {
			List<List<SwimlanePoint>?> replaced = List<List<SwimlanePoint>?>.filled(1, null);
			return SwimlaneGeometry.dedupeConsecutivePoints(((replacements != null) && (dictionaryTryGetValue<SwimlaneEdge, List<SwimlanePoint>>(replacements!, edge, replaced, null))) ? replaced[0]! : (edge.points ?? (<SwimlanePoint>[])), 0.001);
		}
		int pairCrossings(List<SwimlaneSegment> firstSegments, List<SwimlaneSegment> secondSegments) {
			int count = 0;
			List<SwimlaneSegment> t2006_l = firstSegments;
			int t2007_n = t2006_l.length;
			for (int t2008_i = 0; t2008_i < t2007_n; t2008_i++) {
				SwimlaneSegment firstSegment = t2006_l[t2008_i];
				{
					List<SwimlaneSegment> t2009_l = secondSegments;
					int t2010_n = t2009_l.length;
					for (int t2011_i = 0; t2011_i < t2010_n; t2011_i++) {
						SwimlaneSegment secondSegment = t2009_l[t2011_i];
						{
							if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(firstSegment.a, firstSegment.b, secondSegment.a, secondSegment.b, 0.001)) {
								count++;
							}
						}
					}
				}
			}
			return count;
		}
		(SwimlaneRect, SwimlaneRect)? endpointRectsFor(SwimlaneEdge edge) {
			SwimlaneNode? srcNode = ((edge.start ?? "").isEmpty) ? null : nodeByIdMap.get(edge.start!);
			SwimlaneNode? dstNode = ((edge.end ?? "").isEmpty) ? null : nodeByIdMap.get(edge.end!);
			SwimlaneRect? src = (srcNode == null) ? null : SwimlaneGeometry.rectOfNodeBounds(srcNode!);
			SwimlaneRect? dst = (dstNode == null) ? null : SwimlaneGeometry.rectOfNodeBounds(dstNode!);
			return ((src != null) && (dst != null)) ? (src!, dst!) : null;
		}
		SwimlaneMaterializedGeometryCrossingExternalRail? crossingExternalRailForSegment(SwimlaneEdge edge, List<SwimlanePoint> points, SwimlaneSegment segment) {
			if ((segment.index <= 0) || ((segment.index + 1) >= (points.length - 1))) {
				return null;
			}
			(SwimlaneRect, SwimlaneRect)? t2012_p;
			if ((t2012_p = endpointRectsFor(edge)) == null) {
				return null;
			}
			if (segment.vertical) {
				double coord = segment.a.x;
				double leftBound = math.min(t2012_p!.$1.left, t2012_p!.$2.left);
				double rightBound = math.max(t2012_p!.$1.right, t2012_p!.$2.right);
				int? side = (coord < (leftBound - 0.001)) ? 2 : ((coord > (rightBound + 0.001)) ? 3 : null);
				if (side == null) {
					return null;
				}
				SwimlaneMaterializedGeometryCrossingExternalRail t2013_new = SwimlaneMaterializedGeometryCrossingExternalRail();
				t2013_new.edge = edge;
				t2013_new.points = points;
				t2013_new.segmentIndex = segment.index;
				t2013_new.vertical = true;
				t2013_new.side = side!;
				t2013_new.coord = coord;
				t2013_new.min = math.min(segment.a.y, segment.b.y);
				t2013_new.max = math.max(segment.a.y, segment.b.y);
				return t2013_new;
			}
			if (segment.horizontal) {
				double coord = segment.a.y;
				double topBound = math.min(t2012_p!.$1.top, t2012_p!.$2.top);
				double bottomBound = math.max(t2012_p!.$1.bottom, t2012_p!.$2.bottom);
				int? side = (coord < (topBound - 0.001)) ? 0 : ((coord > (bottomBound + 0.001)) ? 1 : null);
				if (side == null) {
					return null;
				}
				SwimlaneMaterializedGeometryCrossingExternalRail t2014_new = SwimlaneMaterializedGeometryCrossingExternalRail();
				t2014_new.edge = edge;
				t2014_new.points = points;
				t2014_new.segmentIndex = segment.index;
				t2014_new.vertical = false;
				t2014_new.side = side!;
				t2014_new.coord = coord;
				t2014_new.min = math.min(segment.a.x, segment.b.x);
				t2014_new.max = math.max(segment.a.x, segment.b.x);
				return t2014_new;
			}
			return null;
		}
		bool railsInteract(SwimlaneMaterializedGeometryCrossingExternalRail a, SwimlaneMaterializedGeometryCrossingExternalRail b) => (((!(identical(a.edge, b.edge))) && (a.vertical == b.vertical)) && (a.side == b.side)) && (SwimlaneGeometry.overlapLength(a.min, a.max, b.min, b.max) >= 8.0);
		List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> connectedComponents(List<SwimlaneMaterializedGeometryCrossingExternalRail> rails) {
			List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> result = <List<SwimlaneMaterializedGeometryCrossingExternalRail>>[];
			Set<SwimlaneMaterializedGeometryCrossingExternalRail> seen = <SwimlaneMaterializedGeometryCrossingExternalRail>{};
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2015_l = rails;
			int t2016_n = t2015_l.length;
			for (int t2017_i = 0; t2017_i < t2016_n; t2017_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2015_l[t2017_i];
				{
					if (seen.contains(rail)) {
						continue;
					}
					List<SwimlaneMaterializedGeometryCrossingExternalRail> queue = <SwimlaneMaterializedGeometryCrossingExternalRail>[rail];
					List<SwimlaneMaterializedGeometryCrossingExternalRail> component = <SwimlaneMaterializedGeometryCrossingExternalRail>[];
					seen.add(rail);
					while (queue.length > 0) {
						SwimlaneMaterializedGeometryCrossingExternalRail current = queue[queue.length - 1];
						queue.removeAt(queue.length - 1);
						component.add(current);
						List<SwimlaneMaterializedGeometryCrossingExternalRail> t2018_l = rails;
						int t2019_n = t2018_l.length;
						for (int t2020_i = 0; t2020_i < t2019_n; t2020_i++) {
							SwimlaneMaterializedGeometryCrossingExternalRail next = t2018_l[t2020_i];
							{
								if ((!seen.contains(next)) && railsInteract(current, next)) {
									seen.add(next);
									queue.add(next);
								}
							}
						}
					}
					if (component.length > 1) {
						result.add(component);
					}
				}
			}
			return result;
		}
		Map<SwimlaneEdge, List<SwimlanePoint>>? replacementsForAssignment(List<SwimlaneMaterializedGeometryCrossingExternalRail> component, List<double> assignment) {
			Map<SwimlaneEdge, List<SwimlanePoint>> draftByEdge = SwimlaneMaterializedGeometry.newCrossingReplacements();
			for (int i = 0; i < component.length; i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = component[i];
				double coord = assignment[i];
				List<List<SwimlanePoint>?> points = List<List<SwimlanePoint>?>.filled(1, null);
				if (!(dictionaryTryGetValue<SwimlaneEdge, List<SwimlanePoint>>(draftByEdge, rail.edge, points, null))) {
					points[0] = <SwimlanePoint>[];
					List<SwimlanePoint> t2021_l = rail.points;
					int t2022_n = t2021_l.length;
					for (int t2023_i = 0; t2023_i < t2022_n; t2023_i++) {
						SwimlanePoint point = t2021_l[t2023_i];
						{
							points[0]!.add(SwimlanePoint(point.x, point.y));
						}
					}
				}
				if (rail.vertical) {
					points[0]![rail.segmentIndex].x = coord;
					points[0]![rail.segmentIndex + 1].x = coord;
				} else {
					points[0]![rail.segmentIndex].y = coord;
					points[0]![rail.segmentIndex + 1].y = coord;
				}
				draftByEdge[rail.edge] = points[0]!;
			}
			Map<SwimlaneEdge, List<SwimlanePoint>> replacements = SwimlaneMaterializedGeometry.newCrossingReplacements();
			for (final MapEntry(key: edge, value: points) in draftByEdge.entries) {
				{
					List<SwimlanePoint> simplified = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(points, 0.001));
					if (SwimlaneMaterializedGeometry.segmentsFor(simplified).length != (simplified.length - 1)) {
						return null;
					}
					replacements[edge] = simplified;
				}
			}
			return replacements;
		}
		double Buffer = 2.0;
		double RailChannelGap = 12.0;
		List<double> uniqueCoordsFor(List<SwimlaneMaterializedGeometryCrossingExternalRail> component) {
			List<double> coords = <double>[];
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2025_l = component;
			int t2026_n = t2025_l.length;
			for (int t2027_i = 0; t2027_i < t2026_n; t2027_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2025_l[t2027_i];
				{
					if (!coords.any((double coord) => (coord - rail.coord).abs() < 0.001)) {
						coords.add(rail.coord);
					}
				}
			}
			while (coords.length < component.length) {
				double min = double.infinity;
				double max = double.negativeInfinity;
				List<double> t2028_l = coords;
				int t2029_n = t2028_l.length;
				for (int t2030_i = 0; t2030_i < t2029_n; t2030_i++) {
					double coord = t2028_l[t2030_i];
					{
						min = math.min(min, coord);
						max = math.max(max, coord);
					}
				}
				int side = component[0].side;
				coords.add(((side == 2) || (side == 0)) ? (min - (12.0 * ((component.length - coords.length).toDouble()))) : (max + (12.0 * ((component.length - coords.length).toDouble()))));
			}
			return coords;
		}
		int MaxIterations = 4;
		int MaxExhaustiveComponent = 6;
		List<List<double>> coordinateAssignmentsFor(List<SwimlaneMaterializedGeometryCrossingExternalRail> component) {
			List<double> current = <double>[];
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2031_l = component;
			int t2032_n = t2031_l.length;
			for (int t2033_i = 0; t2033_i < t2032_n; t2033_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2031_l[t2033_i];
				{
					current.add(rail.coord);
				}
			}
			List<double> coords = uniqueCoordsFor(component);
			List<List<double>> assignments = <List<double>>[];
			if (component.length <= 6) {
				List<bool> used = List<bool>.filled(coords.length, false);
				List<double> next = <double>[];
				void visit() {
					if (next.length == component.length) {
						bool differs = false;
						for (int index = 0; index < next.length; index++) {
							if ((next[index] - current[index]).abs() >= 0.001) {
								differs = true;
								break;
							}
						}
						if (differs) {
							assignments.add(<double>[...next]);
						}
						return;
					}
					for (int i = 0; i < coords.length; i++) {
						if (used[i]) {
							continue;
						}
						used[i] = true;
						next.add(coords[i]);
						visit();
						next.removeAt(next.length - 1);
						used[i] = false;
					}
				}
				visit();
				return assignments;
			}
			for (int i = 0; i < current.length; i++) {
				for (int j = i + 1; j < current.length; j++) {
					List<double> assignment = List.of(current);
					double t2034_d = assignment[j];
					double t2035_d = assignment[i];
					assignment[i] = t2034_d;
					assignment[j] = t2035_d;
					assignments.add(assignment);
				}
			}
			return assignments;
		}
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2036_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2036_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2036_t.$2;
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		int totalBends(Map<SwimlaneEdge, List<SwimlanePoint>>? replacements) {
			int sum = 0;
			List<SwimlaneEdge> t2037_l = visibleEdges;
			int t2038_n = t2037_l.length;
			for (int t2039_i = 0; t2039_i < t2038_n; t2039_i++) {
				SwimlaneEdge edge = t2037_l[t2039_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(replacementPointsFor(edge, replacements), 0.001);
				}
			}
			return sum;
		}
		List<SwimlaneMaterializedGeometryCrossingExternalRail> collectCrossingExternalRails() {
			List<SwimlaneMaterializedGeometryCrossingExternalRail> rails = <SwimlaneMaterializedGeometryCrossingExternalRail>[];
			List<SwimlaneEdge> t2040_l = visibleEdges;
			int t2041_n = t2040_l.length;
			for (int t2042_i = 0; t2042_i < t2041_n; t2042_i++) {
				SwimlaneEdge edge = t2040_l[t2042_i];
				{
					List<SwimlanePoint> points = replacementPointsFor(edge, null);
					List<SwimlaneSegment> t2043_l = SwimlaneMaterializedGeometry.segmentsFor(points);
					int t2044_n = t2043_l.length;
					for (int t2045_i = 0; t2045_i < t2044_n; t2045_i++) {
						SwimlaneSegment segment = t2043_l[t2045_i];
						{
							SwimlaneMaterializedGeometryCrossingExternalRail? rail = null;
							if ((rail = crossingExternalRailForSegment(edge, points, segment)) != null) {
								rails.add(rail!);
							}
						}
					}
				}
			}
			return rails;
		}
		bool candidateIsSafe(Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			for (final MapEntry(key: edge, value: points) in replacements.entries) {
				{
					List<String> endpointIds = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
					List<SwimlaneSegment> t2047_l = SwimlaneMaterializedGeometry.segmentsFor(points);
					int t2048_n = t2047_l.length;
					for (int t2049_i = 0; t2049_i < t2048_n; t2049_i++) {
						SwimlaneSegment segment = t2047_l[t2049_i];
						{
							if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
								return false;
							}
							if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
								return false;
							}
						}
					}
				}
			}
			for (int i = 0; i < visibleEdges.length; i++) {
				SwimlaneEdge first = visibleEdges[i];
				bool firstChanged = replacements.containsKey(first);
				List<SwimlaneSegment> firstSegments = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(first, replacements));
				for (int j = i + 1; j < visibleEdges.length; j++) {
					SwimlaneEdge second = visibleEdges[j];
					if ((!firstChanged) && (!replacements.containsKey(second))) {
						continue;
					}
					List<SwimlaneSegment> secondSegments = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(second, replacements));
					List<SwimlaneSegment> t2051_l = firstSegments;
					int t2052_n = t2051_l.length;
					for (int t2053_i = 0; t2053_i < t2052_n; t2053_i++) {
						SwimlaneSegment firstSegment = t2051_l[t2053_i];
						{
							List<SwimlaneSegment> t2054_l = secondSegments;
							int t2055_n = t2054_l.length;
							for (int t2056_i = 0; t2056_i < t2055_n; t2056_i++) {
								SwimlaneSegment secondSegment = t2054_l[t2056_i];
								{
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(firstSegment, secondSegment, 0.5) >= 8.0) {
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
		List<List<SwimlaneSegment>?> baseSegmentsByEdge = List<List<SwimlaneSegment>?>.filled(visibleEdges.length, null);
		IntMatrix basePairCrossings = IntMatrix(visibleEdges.length, visibleEdges.length);
		int baseCrossings = 0;
		int currentStrictCrossingCount() {
			for (int i = 0; i < visibleEdges.length; i++) {
				baseSegmentsByEdge[i] = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(visibleEdges[i], null));
			}
			baseCrossings = 0;
			for (int i = 0; i < visibleEdges.length; i++) {
				for (int j = i + 1; j < visibleEdges.length; j++) {
					basePairCrossings.setItem(i, j, pairCrossings(baseSegmentsByEdge[i]!, baseSegmentsByEdge[j]!));
					baseCrossings += basePairCrossings.getItem(i, j);
				}
			}
			return baseCrossings;
		}
		int strictCrossingCount(Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			List<List<SwimlaneSegment>?> segmentsByEdge = List<List<SwimlaneSegment>?>.filled(visibleEdges.length, null);
			List<bool> replaced = List<bool>.filled(visibleEdges.length, false);
			for (int i = 0; i < visibleEdges.length; i++) {
				replaced[i] = replacements.containsKey(visibleEdges[i]);
				segmentsByEdge[i] = replaced[i] ? SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(visibleEdges[i], replacements)) : baseSegmentsByEdge[i]!;
			}
			int count = baseCrossings;
			for (int i = 0; i < visibleEdges.length; i++) {
				for (int j = i + 1; j < visibleEdges.length; j++) {
					if (replaced[i] || replaced[j]) {
						count += pairCrossings(segmentsByEdge[i]!, segmentsByEdge[j]!) - basePairCrossings.getItem(i, j);
					}
				}
			}
			return count;
		}
		for (int iteration = 0; iteration < 4; iteration++) {
			int currentCrossings = currentStrictCrossingCount();
			if (currentCrossings == 0) {
				return;
			}
			Map<SwimlaneEdge, List<SwimlanePoint>>? bestReplacements = null;
			int bestCrossings = currentCrossings;
			int bestBends = totalBends(null);
			double bestDisplacement = double.infinity;
			List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> t2057_l = connectedComponents(collectCrossingExternalRails());
			int t2058_n = t2057_l.length;
			for (int t2059_i = 0; t2059_i < t2058_n; t2059_i++) {
				List<SwimlaneMaterializedGeometryCrossingExternalRail> component = t2057_l[t2059_i];
				{
					List<List<double>> t2060_l = coordinateAssignmentsFor(component);
					int t2061_n = t2060_l.length;
					for (int t2062_i = 0; t2062_i < t2061_n; t2062_i++) {
						List<double> assignment = t2060_l[t2062_i];
						{
							Map<SwimlaneEdge, List<SwimlanePoint>>? replacements = replacementsForAssignment(component, assignment);
							if ((replacements == null) || (!candidateIsSafe(replacements!))) {
								continue;
							}
							int candidateCrossings = strictCrossingCount(replacements!);
							if (candidateCrossings >= currentCrossings) {
								continue;
							}
							int candidateBends = totalBends(replacements!);
							double candidateDisplacement = 0.0;
							for (int index = 0; index < component.length; index++) {
								candidateDisplacement += (assignment[index] - component[index].coord).abs();
							}
							if ((candidateCrossings > bestCrossings) || ((candidateCrossings == bestCrossings) && ((candidateBends > bestBends) || ((candidateBends == bestBends) && (candidateDisplacement >= bestDisplacement))))) {
								continue;
							}
							bestReplacements = replacements!;
							bestCrossings = candidateCrossings;
							bestBends = candidateBends;
							bestDisplacement = candidateDisplacement;
						}
					}
				}
			}
			if (bestReplacements == null) {
				return;
			}
			for (final MapEntry(key: edge, value: points) in bestReplacements!.entries) {
				{
					edge.points = points;
				}
			}
		}
	}

	static void shortcutRedundantOrthogonalJogs(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint> pointsFor(SwimlaneEdge edge, SwimlaneEdge? replacementEdge, List<SwimlanePoint>? replacement) => SwimlaneGeometry.dedupeConsecutivePoints(((replacementEdge != null) && (identical(edge, replacementEdge!))) ? (replacement ?? (<SwimlanePoint>[])) : (edge.points ?? (<SwimlanePoint>[])), 0.001);
		double pathLength(List<SwimlanePoint> points) {
			double sum = 0.0;
			List<SwimlaneSegment> t2064_l = SwimlaneMaterializedGeometry.segmentsFor(points);
			int t2065_n = t2064_l.length;
			for (int t2066_i = 0; t2066_i < t2065_n; t2066_i++) {
				SwimlaneSegment segment = t2064_l[t2066_i];
				{
					sum += JsMath.hypot(segment.a.x - segment.b.x, segment.a.y - segment.b.y);
				}
			}
			return sum;
		}
		bool segmentRunsAlongRectBorder(SwimlaneSegment segment, SwimlaneRect rect) {
			if (segment.horizontal) {
				double y = segment.a.y;
				bool onBorder = ((y - rect.top).abs() < 1.0) || ((y - rect.bottom).abs() < 1.0);
				return onBorder && (SwimlaneGeometry.overlapLength(segment.a.x, segment.b.x, rect.left, rect.right) >= 8.0);
			}
			if (segment.vertical) {
				double x = segment.a.x;
				bool onBorder = ((x - rect.left).abs() < 1.0) || ((x - rect.right).abs() < 1.0);
				return onBorder && (SwimlaneGeometry.overlapLength(segment.a.y, segment.b.y, rect.top, rect.bottom) >= 8.0);
			}
			return false;
		}
		List<SwimlaneRect> endpointRectsFor(SwimlaneEdge edge) {
			List<SwimlaneRect> rects = <SwimlaneRect>[];
			List<String> t2067_l = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
			int t2068_n = t2067_l.length;
			for (int t2069_i = 0; t2069_i < t2068_n; t2069_i++) {
				String id = t2067_l[t2069_i];
				{
					SwimlaneNode? node = nodeByIdMap.get(id);
					SwimlaneRect? t2070_p = null;
					if ((node != null) && ((t2070_p = SwimlaneGeometry.rectOfNodeBounds(node!)) != null)) {
						rects.add(t2070_p!);
					}
				}
			}
			return rects;
		}
		List<List<SwimlanePoint>> shortcutCandidatesAt(List<SwimlanePoint> points, int index) {
			if ((index + 3) >= points.length) {
				return <List<SwimlanePoint>>[];
			}
			SwimlanePoint p0 = points[index];
			SwimlanePoint p1 = points[index + 1];
			SwimlanePoint p2 = points[index + 2];
			SwimlanePoint p3 = points[index + 3];
			bool isHvh = (SwimlaneGeometry.isHorizontalSegment(p0, p1, 0.001) && SwimlaneGeometry.isVerticalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p2, p3, 0.001);
			bool isVhv = (SwimlaneGeometry.isVerticalSegment(p0, p1, 0.001) && SwimlaneGeometry.isHorizontalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isVerticalSegment(p2, p3, 0.001);
			if ((!isHvh) && (!isVhv)) {
				return <List<SwimlanePoint>>[];
			}
			bool outerSegmentsOppose = isHvh ? (SwimlaneGeometry.sign(p1.x - p0.x) != SwimlaneGeometry.sign(p3.x - p2.x)) : (SwimlaneGeometry.sign(p1.y - p0.y) != SwimlaneGeometry.sign(p3.y - p2.y));
			if (!outerSegmentsOppose) {
				return <List<SwimlanePoint>>[];
			}
			List<SwimlanePoint> head = ListMembers.getRange<SwimlanePoint>(points, 0, index + 1);
			List<SwimlanePoint> tail = ListMembers.getRange<SwimlanePoint>(points, index + 3, points.length - (index + 3));
			List<List<SwimlanePoint>> rawCandidates = <List<SwimlanePoint>>[];
			if (SwimlaneGeometry.sameX(p0, p3, 0.001) || SwimlaneGeometry.sameY(p0, p3, 0.001)) {
				rawCandidates.add(<SwimlanePoint>[...head, ...tail]);
			} else {
				List<SwimlanePoint?> t2071_a = <SwimlanePoint?>[SwimlanePoint(p0.x, p3.y), SwimlanePoint(p3.x, p0.y)];
				int t2072_o = 0;
				int t2073_n = t2071_a.length;
				for (int t2074_i = 0; t2074_i < t2073_n; t2074_i++) {
					SwimlanePoint corner = t2071_a[t2072_o + t2074_i]!;
					{
						rawCandidates.add(<SwimlanePoint>[...head, corner, ...tail]);
					}
				}
			}
			Set<String> seen = <String>{};
			List<List<SwimlanePoint>> result = <List<SwimlanePoint>>[];
			List<List<SwimlanePoint>> t2075_l = rawCandidates;
			int t2076_n = t2075_l.length;
			for (int t2077_i = 0; t2077_i < t2076_n; t2077_i++) {
				List<SwimlanePoint> raw = t2075_l[t2077_i];
				{
					List<SwimlanePoint> candidate = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(raw, 0.001));
					if (SwimlaneMaterializedGeometry.segmentsFor(candidate).length != (candidate.length - 1)) {
						continue;
					}
					if (!candidate.any((SwimlanePoint point) => SwimlaneGeometry.samePoint(point, p3, 0.001))) {
						continue;
					}
					if (!seen.add(SwimlaneMaterializedGeometry.crossingPathKey(candidate))) {
						continue;
					}
					result.add(candidate);
				}
			}
			return result;
		}
		double Buffer = 2.0;
		int MaxIterations = 8;
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2078_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2078_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2078_t.$2;
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		int strictCrossingCount(SwimlaneEdge? replacementEdge, List<SwimlanePoint>? replacement) {
			List<List<SwimlaneSegment>?> segmentsByEdge = List<List<SwimlaneSegment>?>.filled(visibleEdges.length, null);
			for (int i = 0; i < visibleEdges.length; i++) {
				segmentsByEdge[i] = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(visibleEdges[i], replacementEdge, replacement));
			}
			int count = 0;
			for (int i = 0; i < visibleEdges.length; i++) {
				List<SwimlaneSegment>? firstSegments = segmentsByEdge[i];
				for (int j = i + 1; j < visibleEdges.length; j++) {
					List<SwimlaneSegment>? secondSegments = segmentsByEdge[j];
					List<SwimlaneSegment> t2079_l = firstSegments!;
					int t2080_n = t2079_l.length;
					for (int t2081_i = 0; t2081_i < t2080_n; t2081_i++) {
						SwimlaneSegment firstSegment = t2079_l[t2081_i];
						{
							List<SwimlaneSegment> t2082_l = secondSegments!;
							int t2083_n = t2082_l.length;
							for (int t2084_i = 0; t2084_i < t2083_n; t2084_i++) {
								SwimlaneSegment secondSegment = t2082_l[t2084_i];
								{
									if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(firstSegment.a, firstSegment.b, secondSegment.a, secondSegment.b, 0.001)) {
										count++;
									}
								}
							}
						}
					}
				}
			}
			return count;
		}
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate, int currentCrossings) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
			List<SwimlaneRect> endpointRects = endpointRectsFor(edge);
			List<SwimlaneSegment> t2085_l = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			int t2086_n = t2085_l.length;
			for (int t2087_i = 0; t2087_i < t2086_n; t2087_i++) {
				SwimlaneSegment segment = t2085_l[t2087_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
						return false;
					}
					if (endpointRects.any((SwimlaneRect rect) => segmentRunsAlongRectBorder(segment, rect))) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2088_l = visibleEdges;
			int t2089_n = t2088_l.length;
			for (int t2090_i = 0; t2090_i < t2089_n; t2090_i++) {
				SwimlaneEdge other = t2088_l[t2090_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2091_l = SwimlaneMaterializedGeometry.segmentsFor(candidate);
					int t2092_n = t2091_l.length;
					for (int t2093_i = 0; t2093_i < t2092_n; t2093_i++) {
						SwimlaneSegment candidateSegment = t2091_l[t2093_i];
						{
							List<SwimlaneSegment> t2094_l = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(other, null, null));
							int t2095_n = t2094_l.length;
							for (int t2096_i = 0; t2096_i < t2095_n; t2096_i++) {
								SwimlaneSegment otherSegment = t2094_l[t2096_i];
								{
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= 8.0) {
										return false;
									}
								}
							}
						}
					}
				}
			}
			return strictCrossingCount(edge, candidate) <= currentCrossings;
		}
		for (int iteration = 0; iteration < 8; iteration++) {
			int currentCrossings = strictCrossingCount(null, null);
			SwimlaneEdge? bestEdge = null;
			List<SwimlanePoint>? bestPath = null;
			int bestCrossings = currentCrossings;
			double bestBends = double.infinity;
			double bestLength = double.infinity;
			List<SwimlaneEdge> t2097_l = visibleEdges;
			int t2098_n = t2097_l.length;
			for (int t2099_i = 0; t2099_i < t2098_n; t2099_i++) {
				SwimlaneEdge edge = t2097_l[t2099_i];
				{
					List<SwimlanePoint> currentPoints = pointsFor(edge, null, null);
					int currentBends = SwimlaneGeometry.countOrthogonalBends(currentPoints, 0.001);
					double currentLength = pathLength(currentPoints);
					for (int index = 0; index <= (currentPoints.length - 4); index++) {
						List<List<SwimlanePoint>> t2100_l = shortcutCandidatesAt(currentPoints, index);
						int t2101_n = t2100_l.length;
						for (int t2102_i = 0; t2102_i < t2101_n; t2102_i++) {
							List<SwimlanePoint> candidate = t2100_l[t2102_i];
							{
								int candidateBends = SwimlaneGeometry.countOrthogonalBends(candidate, 0.001);
								double candidateLength = pathLength(candidate);
								bool improvesShape = (candidateBends < currentBends) || ((candidateBends == currentBends) && (candidateLength < (currentLength - 0.001)));
								if ((!improvesShape) || (!candidateIsSafe(edge, candidate, currentCrossings))) {
									continue;
								}
								int candidateCrossings = strictCrossingCount(edge, candidate);
								if ((candidateCrossings > bestCrossings) || ((candidateCrossings == bestCrossings) && (((candidateBends.toDouble()) > bestBends) || (((candidateBends.toDouble()) == bestBends) && (candidateLength >= bestLength))))) {
									continue;
								}
								bestEdge = edge;
								bestPath = candidate;
								bestCrossings = candidateCrossings;
								bestBends = candidateBends.toDouble();
								bestLength = candidateLength;
							}
						}
					}
				}
			}
			if ((bestEdge == null) || (bestPath == null)) {
				return;
			}
			bestEdge!.points = bestPath!;
		}
	}

	static void resolveRenderedOrthogonalCrossings(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint> replacementPointsFor(SwimlaneEdge edge, Map<SwimlaneEdge, List<SwimlanePoint>>? replacements) {
			List<List<SwimlanePoint>?> replaced = List<List<SwimlanePoint>?>.filled(1, null);
			return SwimlaneGeometry.dedupeConsecutivePoints(((replacements != null) && (dictionaryTryGetValue<SwimlaneEdge, List<SwimlanePoint>>(replacements!, edge, replaced, null))) ? replaced[0]! : (edge.points ?? (<SwimlanePoint>[])), 0.001);
		}
		int crossingCountBetweenSegments(List<SwimlaneMaterializedGeometryCrossingSegment?> firstSegments, List<SwimlaneMaterializedGeometryCrossingSegment?> secondSegments) {
			int count = 0;
			List<SwimlaneMaterializedGeometryCrossingSegment?> t2103_a = firstSegments;
			int t2104_o = 0;
			int t2105_n = firstSegments.length;
			for (int t2106_i = 0; t2106_i < t2105_n; t2106_i++) {
				SwimlaneMaterializedGeometryCrossingSegment firstSegment = t2103_a[t2104_o + t2106_i]!;
				{
					List<SwimlaneMaterializedGeometryCrossingSegment?> t2107_a = secondSegments;
					int t2108_o = 0;
					int t2109_n = secondSegments.length;
					for (int t2110_i = 0; t2110_i < t2109_n; t2110_i++) {
						SwimlaneMaterializedGeometryCrossingSegment secondSegment = t2107_a[t2108_o + t2110_i]!;
						{
							if (firstSegment.strictlyCrosses(secondSegment, 0.001)) {
								count++;
							}
						}
					}
				}
			}
			return count;
		}
		Map<SwimlaneEdge, int> currentCrossingsByEdge(SwimlaneMaterializedGeometryCrossingSnapshot current) {
			Map<SwimlaneEdge, int> result = <SwimlaneEdge, int>{};
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2111_l = current.pairs;
			int t2112_n = t2111_l.length;
			for (int t2113_i = 0; t2113_i < t2112_n; t2113_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2111_l[t2113_i];
				{
					result[pair.first] = (dictionaryGetValueOrDefault<SwimlaneEdge, int>(result, pair.first, 0)) + pair.count;
					result[pair.second] = (dictionaryGetValueOrDefault<SwimlaneEdge, int>(result, pair.second, 0)) + pair.count;
				}
			}
			return result;
		}
		double pathLength(List<SwimlanePoint> points) {
			double sum = 0.0;
			for (int index = 1; index < points.length; index++) {
				SwimlanePoint previous = points[index - 1];
				sum += (points[index].x - previous.x).abs() + (points[index].y - previous.y).abs();
			}
			return sum;
		}
		void pushOrthogonalCandidate(List<List<SwimlanePoint>> candidates, List<SwimlanePoint> points) {
			List<SwimlanePoint> candidate = (SwimlaneGeometry.hasNoConsecutiveRepeats(points, 0.001) && SwimlaneGeometry.isSimplified(points)) ? points : SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(points, 0.001));
			if (candidate.length == 0) {
				return;
			}
			for (int i = 0; i < (candidate.length - 1); i++) {
				if ((!SwimlaneGeometry.isHorizontalSegment(candidate[i], candidate[i + 1], 0.001)) && (!SwimlaneGeometry.isVerticalSegment(candidate[i], candidate[i + 1], 0.001))) {
					return;
				}
			}
			candidates.add(candidate);
		}
		String pathKey(List<SwimlanePoint> points) {
			int t2114_b = points.length * 20;
			StringBuffer key = StringBuffer();
			for (int i = 0; i < points.length; i++) {
				if (i > 0) {
					(key..writeCharCode(124));
				}
				((((key..write(SwimlaneGeometry.toFixed(points[i].x, 3) ?? "")))..writeCharCode(44))..write(SwimlaneGeometry.toFixed(points[i].y, 3) ?? ""));
			}
			return key.toString();
		}
		List<List<SwimlanePoint>> dedupeCandidatePaths(List<List<SwimlanePoint>> candidates) {
			Set<String> seen = <String>{};
			List<List<SwimlanePoint>> result = <List<SwimlanePoint>>[];
			List<List<SwimlanePoint>> t2115_l = candidates;
			int t2116_n = t2115_l.length;
			for (int t2117_i = 0; t2117_i < t2116_n; t2117_i++) {
				List<SwimlanePoint> raw = t2115_l[t2117_i];
				{
					List<SwimlanePoint> candidate = SwimlaneGeometry.hasNoConsecutiveRepeats(raw, 0.001) ? raw : SwimlaneGeometry.dedupeConsecutivePoints(raw, 0.001);
					String key = pathKey(candidate);
					if (seen.contains(key) || (candidate.length < 2)) {
						continue;
					}
					seen.add(key);
					result.add(candidate);
				}
			}
			return result;
		}
		SwimlaneRouteShape shapeOf(SwimlaneMaterializedGeometryCrossingPairCandidate candidate) => candidate.facts.shape = candidate.facts.shape ?? SwimlaneGeometry.routeShape(candidate.path);
		bool segmentsShareTrack(List<SwimlaneSegment> firstSegments, List<SwimlaneSegment> secondSegments) {
			List<SwimlaneSegment> t2118_l = firstSegments;
			int t2119_n = t2118_l.length;
			for (int t2120_i = 0; t2120_i < t2119_n; t2120_i++) {
				SwimlaneSegment firstSegment = t2118_l[t2120_i];
				{
					List<SwimlaneSegment> t2121_l = secondSegments;
					int t2122_n = t2121_l.length;
					for (int t2123_i = 0; t2123_i < t2122_n; t2123_i++) {
						SwimlaneSegment secondSegment = t2121_l[t2123_i];
						{
							if (SwimlaneGeometry.sameAxisSegmentOverlapLength(firstSegment, secondSegment, 0.5) >= 8.0) {
								return true;
							}
						}
					}
				}
			}
			return false;
		}
		int currentPairAffected(SwimlaneMaterializedGeometryCrossingSnapshot current, SwimlaneEdge firstEdge, SwimlaneEdge secondEdge) {
			int currentAffected = 0;
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2124_l = current.pairs;
			int t2125_n = t2124_l.length;
			for (int t2126_i = 0; t2126_i < t2125_n; t2126_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2124_l[t2126_i];
				{
					if ((((identical(pair.first, firstEdge)) || (identical(pair.second, firstEdge))) || (identical(pair.first, secondEdge))) || (identical(pair.second, secondEdge))) {
						currentAffected += pair.count;
					}
				}
			}
			return currentAffected;
		}
		double Anchor = 20.0;
		double localTrackForSameSide(SwimlanePoint src, int side, SwimlanePoint dst) => (side == 2) ? (math.min(src.x, dst.x) - 20.0) : ((side == 3) ? (math.max(src.x, dst.x) + 20.0) : ((side == 0) ? (math.min(src.y, dst.y) - 20.0) : (math.max(src.y, dst.y) + 20.0)));
		int ExtraChannelCount = 2;
		int MaxIterations = 4;
		int MaxCrossingPairCandidatesPerEdge = 48;
		double RouteTouchTolerance = 6.0;
		bool touchesAtBend(SwimlaneRouteShape first, SwimlaneRouteShape second) => SwimlaneGeometry.routesTouchAtBendSwimlaneRouteShapeSwimlaneRouteShapeDouble(first, second, 6.0);
		bool candidatesShareTrack(SwimlaneMaterializedGeometryCrossingPairCandidate firstCandidate, SwimlaneMaterializedGeometryCrossingPairCandidate secondCandidate) => segmentsShareTrack(firstCandidate.facts.segments, secondCandidate.facts.segments) || touchesAtBend(shapeOf(firstCandidate), shapeOf(secondCandidate));
		List<SwimlaneNodeBounds> realNodes = <SwimlaneNodeBounds>[];
		List<SwimlaneNode> t2127_l = nodeByIdMap.values;
		int t2128_n = t2127_l.length;
		for (int t2129_i = 0; t2129_i < t2128_n; t2129_i++) {
			SwimlaneNode node = t2127_l[t2129_i];
			{
				if (node.isGroup || node.isEdgeLabel) {
					continue;
				}
				double cx = node.x ?? 0.0;
				double cy = node.y ?? 0.0;
				SwimlaneRect? t2130_p;
				if ((t2130_p = SwimlaneGeometry.rectOfNodeBounds(node)) == null) {
					continue;
				}
				realNodes.add(SwimlaneNodeBounds(node.id, cx, cy, t2130_p!));
			}
		}
		if (realNodes.length == 0) {
			return;
		}
		Map<String, SwimlaneNodeBounds> nodeInfoById = <String, SwimlaneNodeBounds>{};
		List<SwimlaneNodeBounds> t2131_l = realNodes;
		int t2132_n = t2131_l.length;
		for (int t2133_i = 0; t2133_i < t2132_n; t2133_i++) {
			SwimlaneNodeBounds node = t2131_l[t2133_i];
			{
				nodeInfoById[node.id] = node;
			}
		}
		List<SwimlaneRectEntry> realNodeRects = <SwimlaneRectEntry>[];
		double minTop = double.infinity;
		double maxBottom = double.negativeInfinity;
		double minLeft = double.infinity;
		double maxRight = double.negativeInfinity;
		List<SwimlaneNodeBounds> t2134_l = realNodes;
		int t2135_n = t2134_l.length;
		for (int t2136_i = 0; t2136_i < t2135_n; t2136_i++) {
			SwimlaneNodeBounds node = t2134_l[t2136_i];
			{
				realNodeRects.add(SwimlaneRectEntry(node.id, node.rect));
				minTop = math.min(minTop, node.rect.top);
				maxBottom = math.max(maxBottom, node.rect.bottom);
				minLeft = math.min(minLeft, node.rect.left);
				maxRight = math.max(maxRight, node.rect.right);
			}
		}
		Int32List sides = Int32List.fromList([0, 1, 2, 3]);
		double outsideTop = minTop - 20.0;
		double outsideBottom = maxBottom + 20.0;
		double outsideLeft = minLeft - 20.0;
		double outsideRight = maxRight + 20.0;
		double outsideTrack(int side) => (side == 0) ? outsideTop : ((side == 1) ? outsideBottom : ((side == 2) ? outsideLeft : outsideRight));
		List<double> outwardTracksForSide(int side) {
			int outward = ((side == 2) || (side == 0)) ? (-1) : 1;
			List<double> tracks = <double>[];
			for (int channel = 0; channel <= 2; channel++) {
				tracks.add(outsideTrack(side) + (((outward.toDouble()) * 20.0) * (channel.toDouble())));
			}
			return tracks;
		}
		void addSameSideCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst) {
			int outward = ((srcSide == 2) || (srcSide == 0)) ? (-1) : 1;
			Float64List trackSeeds = Float64List.fromList([localTrackForSameSide(src, srcSide, dst), outsideTrack(srcSide)]);
			Float64List t2137_a = trackSeeds;
			int t2138_o = 0;
			int t2139_n = trackSeeds.length;
			for (int t2140_i = 0; t2140_i < t2139_n; t2140_i++) {
				double seed = t2137_a[t2138_o + t2140_i];
				{
					for (int channel = 0; channel <= 2; channel++) {
						pushOrthogonalCandidate(candidates, SwimlaneGeometry.buildSameSideTrackPath(src, srcSide, dst, seed + (((outward.toDouble()) * 20.0) * (channel.toDouble()))));
					}
				}
			}
		}
		void addHorizontalToVerticalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> t2141_l = outwardTracksForSide(srcSide);
			int t2142_n = t2141_l.length;
			for (int t2143_i = 0; t2143_i < t2142_n; t2143_i++) {
				double xTrack = t2141_l[t2143_i];
				{
					List<double> t2144_l = outwardTracksForSide(dstSide);
					int t2145_n = t2144_l.length;
					for (int t2146_i = 0; t2146_i < t2145_n; t2146_i++) {
						double yTrack = t2144_l[t2146_i];
						{
							pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(xTrack, src.y), SwimlanePoint(xTrack, yTrack), SwimlanePoint(dst.x, yTrack), dst]);
						}
					}
				}
			}
		}
		void addVerticalToHorizontalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> t2147_l = outwardTracksForSide(srcSide);
			int t2148_n = t2147_l.length;
			for (int t2149_i = 0; t2149_i < t2148_n; t2149_i++) {
				double yTrack = t2147_l[t2149_i];
				{
					List<double> t2150_l = outwardTracksForSide(dstSide);
					int t2151_n = t2150_l.length;
					for (int t2152_i = 0; t2152_i < t2151_n; t2152_i++) {
						double xTrack = t2150_l[t2152_i];
						{
							pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(src.x, yTrack), SwimlanePoint(xTrack, yTrack), SwimlanePoint(xTrack, dst.y), dst]);
						}
					}
				}
			}
		}
		void addHorizontalCrossingPairCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> yTracks = <double>[...outwardTracksForSide(0), ...outwardTracksForSide(1)];
			List<double> t2153_l = outwardTracksForSide(srcSide);
			int t2154_n = t2153_l.length;
			for (int t2155_i = 0; t2155_i < t2154_n; t2155_i++) {
				double srcTrack = t2153_l[t2155_i];
				{
					List<double> t2156_l = outwardTracksForSide(dstSide);
					int t2157_n = t2156_l.length;
					for (int t2158_i = 0; t2158_i < t2157_n; t2158_i++) {
						double dstTrack = t2156_l[t2158_i];
						{
							List<double> t2159_l = yTracks;
							int t2160_n = t2159_l.length;
							for (int t2161_i = 0; t2161_i < t2160_n; t2161_i++) {
								double yTrack = t2159_l[t2161_i];
								{
									pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(srcTrack, src.y), SwimlanePoint(srcTrack, yTrack), SwimlanePoint(dstTrack, yTrack), SwimlanePoint(dstTrack, dst.y), dst]);
								}
							}
						}
					}
				}
			}
		}
		void addVerticalCrossingPairCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> xTracks = <double>[...outwardTracksForSide(2), ...outwardTracksForSide(3)];
			List<double> t2162_l = outwardTracksForSide(srcSide);
			int t2163_n = t2162_l.length;
			for (int t2164_i = 0; t2164_i < t2163_n; t2164_i++) {
				double srcTrack = t2162_l[t2164_i];
				{
					List<double> t2165_l = outwardTracksForSide(dstSide);
					int t2166_n = t2165_l.length;
					for (int t2167_i = 0; t2167_i < t2166_n; t2167_i++) {
						double dstTrack = t2165_l[t2167_i];
						{
							List<double> t2168_l = xTracks;
							int t2169_n = t2168_l.length;
							for (int t2170_i = 0; t2170_i < t2169_n; t2170_i++) {
								double xTrack = t2168_l[t2170_i];
								{
									pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(src.x, srcTrack), SwimlanePoint(xTrack, srcTrack), SwimlanePoint(xTrack, dstTrack), SwimlanePoint(dst.x, dstTrack), dst]);
								}
							}
						}
					}
				}
			}
		}
		List<List<SwimlanePoint>> buildCandidatesForSides(SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<List<SwimlanePoint>> candidates = <List<SwimlanePoint>>[];
			List<SwimlanePoint>? path = null;
			if ((path = SwimlaneGeometry.buildOrthogonalPortPath(src, srcSide, dst, dstSide, 20.0, 0.001)) != null) {
				pushOrthogonalCandidate(candidates, path!);
			}
			if (srcSide == dstSide) {
				addSameSideCandidates(candidates, src, srcSide, dst);
			}
			bool srcHorizontal = SwimlaneGeometry.isHorizontalSide(srcSide);
			bool dstHorizontal = SwimlaneGeometry.isHorizontalSide(dstSide);
			if (srcHorizontal && (!dstHorizontal)) {
				addHorizontalToVerticalCandidates(candidates, src, srcSide, dst, dstSide);
			} else if ((!srcHorizontal) && dstHorizontal) {
				addVerticalToHorizontalCandidates(candidates, src, srcSide, dst, dstSide);
			} else if (srcHorizontal) {
				addHorizontalCrossingPairCandidates(candidates, src, srcSide, dst, dstSide);
			} else {
				addVerticalCrossingPairCandidates(candidates, src, srcSide, dst, dstSide);
			}
			return dedupeCandidatePaths(candidates);
		}
		void addVerticalDepartureOuterTrackCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint first, SwimlanePoint departure, SwimlaneNodeBounds dstNode) {
			List<double> externalXTracks = <double>[...outwardTracksForSide(2), ...outwardTracksForSide(3)];
			List<double> externalYTracks = <double>[...outwardTracksForSide(0), ...outwardTracksForSide(1)];
			Int32List t2172_a = sides;
			int t2173_o = 0;
			int t2174_n = sides.length;
			for (int t2175_i = 0; t2175_i < t2174_n; t2175_i++) {
				int side = t2172_a[t2173_o + t2175_i];
				{
					SwimlanePoint dst = SwimlaneGeometry.portForRectSide(dstNode, side);
					List<double> targetYTracks = ((side == 0) || (side == 1)) ? outwardTracksForSide(side) : externalYTracks;
					List<double> t2176_l = externalXTracks;
					int t2177_n = t2176_l.length;
					for (int t2178_i = 0; t2178_i < t2177_n; t2178_i++) {
						double track = t2176_l[t2178_i];
						{
							if (SwimlaneGeometry.isHorizontalSide(side)) {
								pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(track, departure.y), SwimlanePoint(track, dst.y), dst]);
							}
							List<double> t2179_l = targetYTracks;
							int t2180_n = t2179_l.length;
							for (int t2181_i = 0; t2181_i < t2180_n; t2181_i++) {
								double targetTrack = t2179_l[t2181_i];
								{
									pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(track, departure.y), SwimlanePoint(track, targetTrack), SwimlanePoint(dst.x, targetTrack), dst]);
								}
							}
						}
					}
				}
			}
		}
		void addHorizontalDepartureOuterTrackCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint first, SwimlanePoint departure, SwimlaneNodeBounds dstNode) {
			List<double> externalXTracks = <double>[...outwardTracksForSide(2), ...outwardTracksForSide(3)];
			List<double> externalYTracks = <double>[...outwardTracksForSide(0), ...outwardTracksForSide(1)];
			Int32List t2182_a = sides;
			int t2183_o = 0;
			int t2184_n = sides.length;
			for (int t2185_i = 0; t2185_i < t2184_n; t2185_i++) {
				int side = t2182_a[t2183_o + t2185_i];
				{
					SwimlanePoint dst = SwimlaneGeometry.portForRectSide(dstNode, side);
					List<double> targetXTracks = ((side == 2) || (side == 3)) ? outwardTracksForSide(side) : externalXTracks;
					List<double> t2186_l = externalYTracks;
					int t2187_n = t2186_l.length;
					for (int t2188_i = 0; t2188_i < t2187_n; t2188_i++) {
						double track = t2186_l[t2188_i];
						{
							if (!SwimlaneGeometry.isHorizontalSide(side)) {
								pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(departure.x, track), SwimlanePoint(dst.x, track), dst]);
							}
							List<double> t2189_l = targetXTracks;
							int t2190_n = t2189_l.length;
							for (int t2191_i = 0; t2191_i < t2190_n; t2191_i++) {
								double targetTrack = t2189_l[t2191_i];
								{
									pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(departure.x, track), SwimlanePoint(targetTrack, track), SwimlanePoint(targetTrack, dst.y), dst]);
								}
							}
						}
					}
				}
			}
		}
		List<List<SwimlanePoint>> terminalPreservingOuterTrackCandidates(SwimlaneEdge edge) {
			SwimlaneNodeBounds? dstNode = ((edge.end ?? "").isEmpty) ? null : (nodeInfoById[edge.end!]);
			if (((edge.start ?? "").isEmpty) || (dstNode == null)) {
				return <List<SwimlanePoint>>[];
			}
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(edge.points ?? (<SwimlanePoint>[]), 0.001);
			if (points.length < 4) {
				return <List<SwimlanePoint>>[];
			}
			SwimlanePoint first = points[0];
			SwimlanePoint departure = points[1];
			List<List<SwimlanePoint>> candidates = <List<SwimlanePoint>>[];
			if (SwimlaneGeometry.isVerticalSegment(first, departure, 0.001)) {
				addVerticalDepartureOuterTrackCandidates(candidates, first, departure, dstNode!);
			} else if (SwimlaneGeometry.isHorizontalSegment(first, departure, 0.001)) {
				addHorizontalDepartureOuterTrackCandidates(candidates, first, departure, dstNode!);
			}
			return candidates;
		}
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		Map<SwimlaneEdge, int> edgeIndex = <SwimlaneEdge, int>{};
		double indexOf(SwimlaneEdge edge) {
			Int32List index = Int32List(1);
			return ((dictionaryTryGetValue<SwimlaneEdge, int>(edgeIndex, edge, index, 0)) ? index[0] : 0).toDouble();
		}
		List<List<SwimlaneEdge>> crossingComponents(SwimlaneMaterializedGeometryCrossingSnapshot snapshot) {
			Map<SwimlaneEdge, List<SwimlaneEdge>> neighbors = <SwimlaneEdge, List<SwimlaneEdge>>{};
			void addNeighbor(SwimlaneEdge edge, SwimlaneEdge neighbor) {
				List<List<SwimlaneEdge>?> list = List<List<SwimlaneEdge>?>.filled(1, null);
				if (!(dictionaryTryGetValue<SwimlaneEdge, List<SwimlaneEdge>>(neighbors, edge, list, null))) {
					neighbors[edge] = list[0] = <SwimlaneEdge>[];
				}
				if (!list[0]!.any((SwimlaneEdge existing) => identical(existing, neighbor))) {
					list[0]!.add(neighbor);
				}
			}
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2192_l = snapshot.pairs;
			int t2193_n = t2192_l.length;
			for (int t2194_i = 0; t2194_i < t2193_n; t2194_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2192_l[t2194_i];
				{
					addNeighbor(pair.first, pair.second);
					addNeighbor(pair.second, pair.first);
				}
			}
			List<List<SwimlaneEdge>> components = <List<SwimlaneEdge>>[];
			Set<SwimlaneEdge> seen = <SwimlaneEdge>{};
			List<SwimlaneEdge> t2195_l = snapshot.edges;
			int t2196_n = t2195_l.length;
			for (int t2197_i = 0; t2197_i < t2196_n; t2197_i++) {
				SwimlaneEdge edge = t2195_l[t2197_i];
				{
					if (seen.contains(edge)) {
						continue;
					}
					List<SwimlaneEdge> queue = <SwimlaneEdge>[edge];
					List<SwimlaneEdge> component = <SwimlaneEdge>[];
					seen.add(edge);
					while (queue.length > 0) {
						SwimlaneEdge current = queue[queue.length - 1];
						queue.removeAt(queue.length - 1);
						component.add(current);
						List<SwimlaneEdge> t2198_l = (neighbors[current]) ?? (<SwimlaneEdge>[]);
						int t2199_n = t2198_l.length;
						for (int t2200_i = 0; t2200_i < t2199_n; t2200_i++) {
							SwimlaneEdge next = t2198_l[t2200_i];
							{
								if (seen.add(next)) {
									queue.add(next);
								}
							}
						}
					}
					JsSort.sort<SwimlaneEdge>(component, (SwimlaneEdge a, SwimlaneEdge b) => indexOf(a) - indexOf(b));
					if (component.length > 1) {
						components.add(component);
					}
				}
			}
			return components;
		}
		List<List<SwimlaneEdge>> pairSearchGroups(SwimlaneMaterializedGeometryCrossingSnapshot snapshot) {
			List<List<SwimlaneEdge>> groups = <List<SwimlaneEdge>>[];
			List<List<SwimlaneEdge>> t2201_l = crossingComponents(snapshot);
			int t2202_n = t2201_l.length;
			for (int t2203_i = 0; t2203_i < t2202_n; t2203_i++) {
				List<SwimlaneEdge> component = t2201_l[t2203_i];
				{
					Set<SwimlaneEdge> componentSet = Set.of(component);
					Set<String> componentEndpointIds = <String>{};
					List<SwimlaneEdge> t2204_l = component;
					int t2205_n = t2204_l.length;
					for (int t2206_i = 0; t2206_i < t2205_n; t2206_i++) {
						SwimlaneEdge edge = t2204_l[t2206_i];
						{
							List<String> t2207_b = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
							componentEndpointIds.addAll(t2207_b);
						}
					}
					List<SwimlaneEdge> group = List.of(component);
					List<SwimlaneEdge> t2208_l = visibleEdges;
					int t2209_n = t2208_l.length;
					for (int t2210_i = 0; t2210_i < t2209_n; t2210_i++) {
						SwimlaneEdge edge = t2208_l[t2210_i];
						{
							if (componentSet.contains(edge)) {
								continue;
							}
							if (SwimlaneMaterializedGeometry.crossingEndpointIds(edge).any((String t2211_v) => componentEndpointIds.contains(t2211_v))) {
								group.add(edge);
							}
						}
					}
					JsSort.sort<SwimlaneEdge>(group, (SwimlaneEdge a, SwimlaneEdge b) => indexOf(a) - indexOf(b));
					groups.add(group);
				}
			}
			return groups;
		}
		for (int index = 0; index < visibleEdges.length; index++) {
			edgeIndex[visibleEdges[index]] = index;
		}
		Map<SwimlaneEdge, List<SwimlanePoint>> basePoints = <SwimlaneEdge, List<SwimlanePoint>>{};
		int totalBends() {
			int sum = 0;
			List<SwimlaneEdge> t2212_l = visibleEdges;
			int t2213_n = t2212_l.length;
			for (int t2214_i = 0; t2214_i < t2213_n; t2214_i++) {
				SwimlaneEdge edge = t2212_l[t2214_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
				}
			}
			return sum;
		}
		double totalLength() {
			double sum = 0.0;
			List<SwimlaneEdge> t2215_l = visibleEdges;
			int t2216_n = t2215_l.length;
			for (int t2217_i = 0; t2217_i < t2216_n; t2217_i++) {
				SwimlaneEdge edge = t2215_l[t2217_i];
				{
					sum += pathLength(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge));
				}
			}
			return sum;
		}
		Map<SwimlaneEdge, List<SwimlaneSegment>> baseSegmentsOf = <SwimlaneEdge, List<SwimlaneSegment>>{};
		List<List<SwimlaneMaterializedGeometryCrossingSegment?>?> baseCrossingSegments = List<List<SwimlaneMaterializedGeometryCrossingSegment?>?>.filled(visibleEdges.length, null);
		SwimlaneMaterializedGeometryCrossingSnapshot takeCrossingSnapshot() {
			int count = 0;
			List<SwimlaneMaterializedGeometryCrossingEdgePair> pairs = <SwimlaneMaterializedGeometryCrossingEdgePair>[];
			Set<SwimlaneEdge> edgeSet = <SwimlaneEdge>{};
			List<SwimlaneEdge> edgeOrder = <SwimlaneEdge>[];
			for (int i = 0; i < visibleEdges.length; i++) {
				SwimlaneEdge first = visibleEdges[i];
				List<SwimlaneMaterializedGeometryCrossingSegment?>? firstSegments = baseCrossingSegments[i];
				for (int j = i + 1; j < visibleEdges.length; j++) {
					SwimlaneEdge second = visibleEdges[j];
					int pairCount = crossingCountBetweenSegments(firstSegments!, baseCrossingSegments[j]!);
					if (pairCount > 0) {
						count += pairCount;
						pairs.add(SwimlaneMaterializedGeometryCrossingEdgePair(first, second, pairCount));
						if (edgeSet.add(first)) {
							edgeOrder.add(first);
						}
						if (edgeSet.add(second)) {
							edgeOrder.add(second);
						}
					}
				}
			}
			JsSort.sort<SwimlaneEdge>(edgeOrder, (SwimlaneEdge a, SwimlaneEdge b) => indexOf(a) - indexOf(b));
			return SwimlaneMaterializedGeometryCrossingSnapshot(count, pairs, edgeSet, edgeOrder);
		}
		SwimlaneMaterializedGeometryCrossingSegmentIndex baseIndex = SwimlaneMaterializedGeometryCrossingSegmentIndex(<List<SwimlaneMaterializedGeometryCrossingSegment?>?>[]);
		int crossingCountWithSingleReplacement(SwimlaneMaterializedGeometryCrossingSnapshot current, int currentAffected, SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingCandidate candidate, int maxCrossings) {
			int others = current.count - currentAffected;
			if (others > maxCrossings) {
				return 2147483647;
			}
			List<SwimlanePoint> points = candidate.points;
			List<SwimlaneMaterializedGeometryCrossingSegment?> replacementSegments = candidate.segments = candidate.segments ?? SwimlaneMaterializedGeometryCrossingSegment.ofPoints(SwimlaneGeometry.hasNoConsecutiveRepeats(points, 0.001) ? points : SwimlaneGeometry.dedupeConsecutivePoints(points, 0.001));
			int count = others + baseIndex.count(replacementSegments, dictionaryGet<SwimlaneEdge, int>(edgeIndex, edge), maxCrossings - others, null, 0.001);
			return (count <= maxCrossings) ? count : 2147483647;
		}
		Map<SwimlaneEdge, SwimlaneRouteShape> baseShapes = <SwimlaneEdge, SwimlaneRouteShape>{};
		bool conflictsWithRoute(SwimlaneMaterializedGeometryCrossingCandidate candidate, SwimlaneEdge other) {
			List<SwimlaneSegment> otherSegments = dictionaryGet<SwimlaneEdge, List<SwimlaneSegment>>(baseSegmentsOf, other);
			List<SwimlaneSegment> t2218_l = candidate.pathSegments;
			int t2219_n = t2218_l.length;
			for (int t2220_i = 0; t2220_i < t2219_n; t2220_i++) {
				SwimlaneSegment candidateSegment = t2218_l[t2220_i];
				{
					List<SwimlaneSegment> t2221_l = otherSegments;
					int t2222_n = t2221_l.length;
					for (int t2223_i = 0; t2223_i < t2222_n; t2223_i++) {
						SwimlaneSegment otherSegment = t2221_l[t2223_i];
						{
							if (SwimlaneGeometry.sameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= 8.0) {
								return true;
							}
						}
					}
				}
			}
			return touchesAtBend(candidate.shape, dictionaryGet<SwimlaneEdge, SwimlaneRouteShape>(baseShapes, other));
		}
		bool candidateHasSegmentConflict(SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingCandidate candidate) {
			SwimlaneEdge? last = null;
			if (((last = candidate.lastConflict) != null) && conflictsWithRoute(candidate, last!)) {
				return true;
			}
			List<SwimlaneEdge> t2225_l = visibleEdges;
			int t2226_n = t2225_l.length;
			for (int t2227_i = 0; t2227_i < t2226_n; t2227_i++) {
				SwimlaneEdge other = t2225_l[t2227_i];
				{
					if ((identical(other, edge)) || (identical(other, candidate.lastConflict))) {
						continue;
					}
					if (conflictsWithRoute(candidate, other)) {
						candidate.lastConflict = other;
						return true;
					}
				}
			}
			return false;
		}
		void countSharedTrackConflicts(SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingPairCandidate candidate) {
			SwimlaneMaterializedGeometryCrossingPairFacts facts = candidate.facts;
			List<SwimlaneSegment> candidateSegments = facts.segments;
			SwimlaneRouteShape candidateShape = shapeOf(candidate);
			bool conflicts(SwimlaneEdge other) => segmentsShareTrack(candidateSegments, dictionaryGet<SwimlaneEdge, List<SwimlaneSegment>>(baseSegmentsOf, other)) || touchesAtBend(candidateShape, dictionaryGet<SwimlaneEdge, SwimlaneRouteShape>(baseShapes, other));
			SwimlaneEdge? remembered_1 = facts.firstConflict;
			SwimlaneEdge? remembered_2 = facts.secondConflict;
			List<SwimlaneEdge?> found = List<SwimlaneEdge?>.filled(2, null);
			int count = 0;
			List<SwimlaneEdge?> t2228_a = <SwimlaneEdge?>[remembered_1, remembered_2];
			int t2229_o = 0;
			int t2230_n = t2228_a.length;
			for (int t2231_i = 0; t2231_i < t2230_n; t2231_i++) {
				SwimlaneEdge? known = t2228_a[t2229_o + t2231_i];
				{
					if (((known != null) && (count < 2)) && conflicts(known!)) {
						found[count++] = known!;
					}
				}
			}
			List<SwimlaneEdge> t2232_l = visibleEdges;
			int t2233_n = t2232_l.length;
			for (int t2234_i = 0; t2234_i < t2233_n; t2234_i++) {
				SwimlaneEdge other = t2232_l[t2234_i];
				{
					if (count == 2) {
						break;
					}
					if (((identical(other, edge)) || (identical(other, remembered_1))) || (identical(other, remembered_2))) {
						continue;
					}
					if (conflicts(other)) {
						found[count++] = other;
					}
				}
			}
			SwimlaneEdge? t2235_d = found[0];
			SwimlaneEdge? t2236_d = found[1];
			facts.firstConflict = t2235_d;
			facts.secondConflict = t2236_d;
			candidate.sharedTrackConflictCount = count;
			candidate.sharedTrackConflict = found[0];
		}
		bool conflictsOnlyWith(SwimlaneEdge candidateEdge, SwimlaneMaterializedGeometryCrossingPairCandidate candidate, SwimlaneEdge edge) {
			if (candidate.sharedTrackConflictCount < 0) {
				countSharedTrackConflicts(candidateEdge, candidate);
			}
			return (candidate.sharedTrackConflictCount == 0) || ((candidate.sharedTrackConflictCount == 1) && (identical(candidate.sharedTrackConflict, edge)));
		}
		SwimlaneMaterializedGeometryCrossingPairScore bestScoreForOptionPair(SwimlaneMaterializedGeometryCrossingPairScoring context, SwimlaneMaterializedGeometryCrossingPairOption first, SwimlaneMaterializedGeometryCrossingPairOption second, SwimlaneMaterializedGeometryCrossingPairScore best) {
			SwimlaneMaterializedGeometryCrossingPairScore pairBest = best;
			int currentCount = context.current.count;
			int currentAffected = currentPairAffected(context.current, first.edge, second.edge);
			int firstIndex = dictionaryGet<SwimlaneEdge, int>(edgeIndex, first.edge);
			int secondIndex = dictionaryGet<SwimlaneEdge, int>(edgeIndex, second.edge);
			int otherBends = (context.currentBends - (dictionaryGetValueOrDefault<SwimlaneEdge, int>(context.baseBendsByEdge, first.edge, 0))) - (dictionaryGetValueOrDefault<SwimlaneEdge, int>(context.baseBendsByEdge, second.edge, 0));
			double otherLength = (context.currentLength - (dictionaryGetValueOrDefault<SwimlaneEdge, double>(context.baseLengthByEdge, first.edge, 0.0))) - (dictionaryGetValueOrDefault<SwimlaneEdge, double>(context.baseLengthByEdge, second.edge, 0.0));
			Int32List secondOthers = Int32List(second.candidates.length);
			if (secondOthers.length == 0) {
				return pairBest;
			}
			int fewestSecondOthers = 2147483647;
			for (int index = 0; index < secondOthers.length; index++) {
				SwimlaneMaterializedGeometryCrossingPairCandidate candidate = second.candidates[index];
				secondOthers[index] = candidate.otherCrossings - candidate.crossingsWith[firstIndex];
				fewestSecondOthers = math.min(fewestSecondOthers, secondOthers[index]);
			}
			Int32List secondConflictsOnlyWithFirst = Int32List(secondOthers.length);
			List<SwimlaneMaterializedGeometryCrossingPairCandidate> t2237_l = first.candidates;
			int t2238_n = t2237_l.length;
			for (int t2239_i = 0; t2239_i < t2238_n; t2239_i++) {
				SwimlaneMaterializedGeometryCrossingPairCandidate firstCandidate = t2237_l[t2239_i];
				{
					int firstConflictsOnlyWithSecond = 0;
					int rowWithoutBetween = ((currentCount - currentAffected) + firstCandidate.otherCrossings) - firstCandidate.crossingsWith[secondIndex];
					if ((rowWithoutBetween + fewestSecondOthers) > math.min(currentCount - 1, pairBest.crossings)) {
						continue;
					}
					for (int secondPosition = 0; secondPosition < secondOthers.length; secondPosition++) {
						SwimlaneMaterializedGeometryCrossingPairCandidate secondCandidate = second.candidates[secondPosition];
						int withoutBetween = rowWithoutBetween + secondOthers[secondPosition];
						if (withoutBetween > math.min(currentCount - 1, pairBest.crossings)) {
							continue;
						}
						int bends = (otherBends + firstCandidate.totalBends) + secondCandidate.totalBends;
						double length = (otherLength + firstCandidate.length) + secondCandidate.length;
						bool tieWins = (bends < pairBest.bends) || ((bends == pairBest.bends) && (length < pairBest.length));
						int maxCrossings = math.min(currentCount - 1, tieWins ? pairBest.crossings : (pairBest.crossings - 1));
						if (withoutBetween > maxCrossings) {
							continue;
						}
						if (firstConflictsOnlyWithSecond == 0) {
							firstConflictsOnlyWithSecond = conflictsOnlyWith(first.edge, firstCandidate, second.edge) ? 1 : (-1);
						}
						if (firstConflictsOnlyWithSecond < 0) {
							break;
						}
						if (secondConflictsOnlyWithFirst[secondPosition] == 0) {
							secondConflictsOnlyWithFirst[secondPosition] = conflictsOnlyWith(second.edge, secondCandidate, first.edge) ? 1 : (-1);
						}
						if (secondConflictsOnlyWithFirst[secondPosition] < 0) {
							continue;
						}
						int maxBetween = maxCrossings - withoutBetween;
						int between = SwimlaneMaterializedGeometryCrossingSegment.countCrossings(firstCandidate.horizontal, secondCandidate.vertical, 0, maxBetween, 0.001);
						if (between <= maxBetween) {
							between = SwimlaneMaterializedGeometryCrossingSegment.countCrossings(firstCandidate.vertical, secondCandidate.horizontal, between, maxBetween, 0.001);
						}
						if ((between > maxBetween) || candidatesShareTrack(firstCandidate, secondCandidate)) {
							continue;
						}
						Map<SwimlaneEdge, List<SwimlanePoint>> replacements = SwimlaneMaterializedGeometry.newCrossingReplacements();
						replacements[first.edge] = firstCandidate.path;
						replacements[second.edge] = secondCandidate.path;
						pairBest = SwimlaneMaterializedGeometryCrossingPairScore(replacements, withoutBetween + between, bends, length);
					}
				}
			}
			return pairBest;
		}
		Map<SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>> candidatePaths = <SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>>{};
		void refreshBase() {
			candidatePaths.clear();
			for (int index = 0; index < visibleEdges.length; index++) {
				SwimlaneEdge edge = visibleEdges[index];
				List<SwimlanePoint> points = replacementPointsFor(edge, null);
				basePoints[edge] = points;
				baseSegmentsOf[edge] = SwimlaneMaterializedGeometry.segmentsFor(points);
				baseCrossingSegments[index] = SwimlaneMaterializedGeometryCrossingSegment.ofList(dictionaryGet<SwimlaneEdge, List<SwimlaneSegment>>(baseSegmentsOf, edge));
				baseShapes[edge] = SwimlaneGeometry.routeShape(points);
			}
			baseIndex = SwimlaneMaterializedGeometryCrossingSegmentIndex(baseCrossingSegments);
		}
		Map<SwimlaneEdge, List<String>> endpointIdsByEdge = <SwimlaneEdge, List<String>>{};
		bool segmentsHitNode(SwimlaneEdge edge, List<SwimlaneSegment> segments) {
			List<List<String>?> endpointIds = List<List<String>?>.filled(1, null);
			if (!(dictionaryTryGetValue<SwimlaneEdge, List<String>>(endpointIdsByEdge, edge, endpointIds, null))) {
				endpointIdsByEdge[edge] = endpointIds[0] = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
			}
			List<SwimlaneSegment> t2240_l = segments;
			int t2241_n = t2240_l.length;
			for (int t2242_i = 0; t2242_i < t2241_n; t2242_i++) {
				SwimlaneSegment segment = t2240_l[t2242_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects, endpointIds[0]!, -2.0)) {
						return true;
					}
				}
			}
			return false;
		}
		bool candidateHitsNode(SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingCandidate candidate) => candidate.hitsNode = candidate.hitsNode ?? segmentsHitNode(edge, candidate.pathSegments);
		SwimlaneMaterializedGeometryCrossingPairFacts pairFactsOf(SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingCandidate raw) {
			SwimlaneMaterializedGeometryCrossingPairFacts? paired = null;
			if ((paired = raw.paired) != null) {
				return paired!;
			}
			List<SwimlanePoint> points = raw.points;
			List<SwimlanePoint> candidate = (SwimlaneGeometry.hasNoConsecutiveRepeats(points, 0.001) && SwimlaneGeometry.isSimplified(points)) ? points.map((SwimlanePoint point) => point.copy()).toList() : SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(points, 0.001));
			List<SwimlaneSegment> segments = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			if (segmentsHitNode(edge, segments)) {
				SwimlaneMaterializedGeometryCrossingPairFacts t2244_new = SwimlaneMaterializedGeometryCrossingPairFacts();
				t2244_new.hitsNode = true;
				t2244_new.path = candidate;
				return raw.paired = t2244_new;
			}
			List<SwimlaneMaterializedGeometryCrossingSegment?> crossingSegments = SwimlaneMaterializedGeometryCrossingSegment.ofList(segments);
			SwimlaneMaterializedGeometryCrossingPairFacts t2245_new = SwimlaneMaterializedGeometryCrossingPairFacts();
			t2245_new.hitsNode = false;
			t2245_new.path = candidate;
			t2245_new.key = pathKey(candidate);
			t2245_new.segments = segments;
			t2245_new.crossingSegments = crossingSegments;
			t2245_new.horizontal = SwimlaneMaterializedGeometryCrossingSegment.ofDirection(crossingSegments, true);
			t2245_new.vertical = SwimlaneMaterializedGeometryCrossingSegment.ofDirection(crossingSegments, false);
			t2245_new.bends = SwimlaneGeometry.countOrthogonalBends(candidate, 0.001);
			t2245_new.totalBends = SwimlaneGeometry.countOrthogonalBends(candidate, 0.001);
			t2245_new.length = pathLength(candidate);
			return raw.paired = t2245_new;
		}
		Map<SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>> sideCandidatePaths = <SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>>{};
		Map<SwimlaneEdge, (List<SwimlanePoint>?, List<SwimlaneMaterializedGeometryCrossingCandidate>)> terminalCandidatePaths = <SwimlaneEdge, (List<SwimlanePoint>?, List<SwimlaneMaterializedGeometryCrossingCandidate>)>{};
		List<SwimlaneMaterializedGeometryCrossingCandidate> buildCandidatePathsFor(SwimlaneEdge edge) {
			SwimlaneNodeBounds? srcNode = ((edge.start ?? "").isEmpty) ? null : (nodeInfoById[edge.start!]);
			SwimlaneNodeBounds? dstNode = ((edge.end ?? "").isEmpty) ? null : (nodeInfoById[edge.end!]);
			if ((srcNode == null) || (dstNode == null)) {
				return <SwimlaneMaterializedGeometryCrossingCandidate>[];
			}
			List<List<SwimlaneMaterializedGeometryCrossingCandidate>?> sidePaths = List<List<SwimlaneMaterializedGeometryCrossingCandidate>?>.filled(1, null);
			if (!(dictionaryTryGetValue<SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>>(sideCandidatePaths, edge, sidePaths, null))) {
				sidePaths[0] = <SwimlaneMaterializedGeometryCrossingCandidate>[];
				Int32List t2246_a = sides;
				int t2247_o = 0;
				int t2248_n = sides.length;
				for (int t2249_i = 0; t2249_i < t2248_n; t2249_i++) {
					int srcSide = t2246_a[t2247_o + t2249_i];
					{
						SwimlanePoint srcPort = SwimlaneGeometry.portForRectSide(srcNode!, srcSide);
						Int32List t2250_a = sides;
						int t2251_o = 0;
						int t2252_n = sides.length;
						for (int t2253_i = 0; t2253_i < t2252_n; t2253_i++) {
							int dstSide = t2250_a[t2251_o + t2253_i];
							{
								List<List<SwimlanePoint>> t2254_l = buildCandidatesForSides(srcPort, srcSide, SwimlaneGeometry.portForRectSide(dstNode!, dstSide), dstSide);
								int t2255_n = t2254_l.length;
								for (int t2256_i = 0; t2256_i < t2255_n; t2256_i++) {
									List<SwimlanePoint> path = t2254_l[t2256_i];
									{
										sidePaths[0]!.add(SwimlaneMaterializedGeometryCrossingCandidate(path));
									}
								}
							}
						}
					}
				}
				sideCandidatePaths[edge] = sidePaths[0]!;
			}
			List<(List<SwimlanePoint>?, List<SwimlaneMaterializedGeometryCrossingCandidate>)?> terminal = List<(List<SwimlanePoint>?, List<SwimlaneMaterializedGeometryCrossingCandidate>)?>.filled(1, null);
			if ((!(dictionaryTryGetValue<SwimlaneEdge, (List<SwimlanePoint>?, List<SwimlaneMaterializedGeometryCrossingCandidate>)>(terminalCandidatePaths, edge, terminal, null))) || (!(identical(terminal[0]!.$1, edge.points)))) {
				terminalCandidatePaths[edge] = terminal[0] = (edge.points, terminalPreservingOuterTrackCandidates(edge).map((List<SwimlanePoint> path) => SwimlaneMaterializedGeometryCrossingCandidate(path)).toList());
			}
			List<SwimlaneMaterializedGeometryCrossingCandidate> candidates = List.of(sidePaths[0]!);
			listAddRange(candidates, terminal[0]!.$2);
			return candidates;
		}
		List<SwimlaneMaterializedGeometryCrossingCandidate> candidatePathsFor(SwimlaneEdge edge) {
			List<List<SwimlaneMaterializedGeometryCrossingCandidate>?> paths = List<List<SwimlaneMaterializedGeometryCrossingCandidate>?>.filled(1, null);
			if (!(dictionaryTryGetValue<SwimlaneEdge, List<SwimlaneMaterializedGeometryCrossingCandidate>>(candidatePaths, edge, paths, null))) {
				candidatePaths[edge] = paths[0] = buildCandidatePathsFor(edge);
			}
			return paths[0]!;
		}
		List<SwimlaneMaterializedGeometryCrossingPairCandidate> crossingPairCandidatesFor(SwimlaneEdge edge, SwimlaneMaterializedGeometryCrossingSnapshot current, Map<SwimlaneEdge, int> crossingCountByEdge) {
			Set<String> seen = <String>{};
			List<(SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int)> scored = <(SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int)>[];
			List<SwimlaneMaterializedGeometryCrossingCandidate> t2257_l = candidatePathsFor(edge);
			int t2258_n = t2257_l.length;
			for (int t2259_i = 0; t2259_i < t2258_n; t2259_i++) {
				SwimlaneMaterializedGeometryCrossingCandidate raw = t2257_l[t2259_i];
				{
					SwimlaneMaterializedGeometryCrossingPairFacts facts = pairFactsOf(edge, raw);
					if (facts.hitsNode) {
						continue;
					}
					if (seen.contains(facts.key) || (facts.path.length < 2)) {
						continue;
					}
					seen.add(facts.key);
					Int32List crossingsWith = Int32List(visibleEdges.length);
					int currentAffected = dictionaryGetValueOrDefault<SwimlaneEdge, int>(crossingCountByEdge, edge, 0);
					int replacementAffected = baseIndex.count(facts.crossingSegments, dictionaryGet<SwimlaneEdge, int>(edgeIndex, edge), currentAffected, crossingsWith, 0.001);
					int crossings = (current.count - currentAffected) + replacementAffected;
					if (crossings > current.count) {
						continue;
					}
					scored.add((facts, crossingsWith, replacementAffected, crossings));
				}
			}
			JsSort.sort<(SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int)>(scored, ((SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int) a, (SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int) b) {
				double order = (a.$4 - b.$4).toDouble();
				if (order != 0.0) {
					return order;
				}
				order = (a.$1.bends - b.$1.bends).toDouble();
				return (order != 0.0) ? order : (a.$1.length - b.$1.length);
			});
			List<SwimlaneMaterializedGeometryCrossingPairCandidate> result = <SwimlaneMaterializedGeometryCrossingPairCandidate>[];
			for (int i = 0; (i < scored.length) && (i < 48); i++) {
				(SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int) t2260_t = scored[i];
				SwimlaneMaterializedGeometryCrossingPairFacts candidate_1 = t2260_t.$1;
				Int32List candidate_2 = t2260_t.$2;
				int candidate_3 = t2260_t.$3;
				int candidate_4 = t2260_t.$4;
				SwimlaneMaterializedGeometryCrossingPairFacts facts = candidate_1;
				result.add(SwimlaneMaterializedGeometryCrossingPairCandidate(facts, facts.horizontal, facts.vertical, facts.totalBends, facts.length, candidate_2, candidate_3));
			}
			return result;
		}
		Map<SwimlaneEdge, List<SwimlanePoint>>? bestPairedReplacement(SwimlaneMaterializedGeometryCrossingSnapshot current) {
			int currentBends = totalBends();
			double currentLength = totalLength();
			Map<SwimlaneEdge, int> crossingCountByEdge = currentCrossingsByEdge(current);
			Map<SwimlaneEdge, int> baseBendsByEdge = <SwimlaneEdge, int>{};
			Map<SwimlaneEdge, double> baseLengthByEdge = <SwimlaneEdge, double>{};
			List<SwimlaneEdge> t2261_l = visibleEdges;
			int t2262_n = t2261_l.length;
			for (int t2263_i = 0; t2263_i < t2262_n; t2263_i++) {
				SwimlaneEdge edge = t2261_l[t2263_i];
				{
					baseBendsByEdge[edge] = SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
				}
			}
			List<SwimlaneEdge> t2264_l = visibleEdges;
			int t2265_n = t2264_l.length;
			for (int t2266_i = 0; t2266_i < t2265_n; t2266_i++) {
				SwimlaneEdge edge = t2264_l[t2266_i];
				{
					baseLengthByEdge[edge] = pathLength(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge));
				}
			}
			Map<SwimlaneEdge, SwimlaneMaterializedGeometryCrossingPairOption> optionsByEdge = <SwimlaneEdge, SwimlaneMaterializedGeometryCrossingPairOption>{};
			List<List<SwimlaneEdge>> groups = pairSearchGroups(current);
			List<List<SwimlaneEdge>> t2267_l = groups;
			int t2268_n = t2267_l.length;
			for (int t2269_i = 0; t2269_i < t2268_n; t2269_i++) {
				List<SwimlaneEdge> group = t2267_l[t2269_i];
				{
					List<SwimlaneEdge> t2270_l = group;
					int t2271_n = t2270_l.length;
					for (int t2272_i = 0; t2272_i < t2271_n; t2272_i++) {
						SwimlaneEdge edge = t2270_l[t2272_i];
						{
							if (optionsByEdge.containsKey(edge)) {
								continue;
							}
							List<SwimlaneMaterializedGeometryCrossingPairCandidate> candidates = crossingPairCandidatesFor(edge, current, crossingCountByEdge);
							if (candidates.length > 0) {
								optionsByEdge[edge] = SwimlaneMaterializedGeometryCrossingPairOption(edge, candidates);
							}
						}
					}
				}
			}
			SwimlaneMaterializedGeometryCrossingPairScore best = SwimlaneMaterializedGeometryCrossingPairScore(SwimlaneMaterializedGeometry.newCrossingReplacements(), current.count, currentBends, currentLength);
			SwimlaneMaterializedGeometryCrossingPairScoring scoringContext = SwimlaneMaterializedGeometryCrossingPairScoring(current, currentBends, currentLength, baseBendsByEdge, baseLengthByEdge);
			List<List<SwimlaneEdge>> t2273_l = groups;
			int t2274_n = t2273_l.length;
			for (int t2275_i = 0; t2275_i < t2274_n; t2275_i++) {
				List<SwimlaneEdge> group = t2273_l[t2275_i];
				{
					Set<SwimlaneEdge> crossingEdgeSet = <SwimlaneEdge>{};
					List<SwimlaneEdge> t2276_l = group;
					int t2277_n = t2276_l.length;
					for (int t2278_i = 0; t2278_i < t2277_n; t2278_i++) {
						SwimlaneEdge edge = t2276_l[t2278_i];
						{
							if (current.edgeSet.contains(edge)) {
								crossingEdgeSet.add(edge);
							}
						}
					}
					List<SwimlaneMaterializedGeometryCrossingPairOption> options = <SwimlaneMaterializedGeometryCrossingPairOption>[];
					List<SwimlaneEdge> t2279_l = group;
					int t2280_n = t2279_l.length;
					for (int t2281_i = 0; t2281_i < t2280_n; t2281_i++) {
						SwimlaneEdge edge = t2279_l[t2281_i];
						{
							List<SwimlaneMaterializedGeometryCrossingPairOption?> option = List<SwimlaneMaterializedGeometryCrossingPairOption?>.filled(1, null);
							if (dictionaryTryGetValue<SwimlaneEdge, SwimlaneMaterializedGeometryCrossingPairOption>(optionsByEdge, edge, option, null)) {
								options.add(option[0]!);
							}
						}
					}
					for (int i = 0; i < options.length; i++) {
						SwimlaneMaterializedGeometryCrossingPairOption first = options[i];
						for (int j = i + 1; j < options.length; j++) {
							SwimlaneMaterializedGeometryCrossingPairOption second = options[j];
							if ((!crossingEdgeSet.contains(first.edge)) && (!crossingEdgeSet.contains(second.edge))) {
								continue;
							}
							best = bestScoreForOptionPair(scoringContext, first, second, best);
						}
					}
				}
			}
			return (best.replacements.length > 0) ? best.replacements : null;
		}
		for (int iteration = 0; iteration < 4; iteration++) {
			refreshBase();
			SwimlaneMaterializedGeometryCrossingSnapshot current = takeCrossingSnapshot();
			int currentCrossings = current.count;
			if (currentCrossings == 0) {
				return;
			}
			List<(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int)> improving = <(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int)>[];
			Map<SwimlaneEdge, int> crossingsByEdge = currentCrossingsByEdge(current);
			List<SwimlaneEdge> t2282_l = current.edges;
			int t2283_n = t2282_l.length;
			for (int t2284_i = 0; t2284_i < t2283_n; t2284_i++) {
				SwimlaneEdge edge = t2282_l[t2284_i];
				{
					int currentEdgeBends = SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
					int currentAffected = dictionaryGetValueOrDefault<SwimlaneEdge, int>(crossingsByEdge, edge, 0);
					List<SwimlaneMaterializedGeometryCrossingCandidate> t2285_l = candidatePathsFor(edge);
					int t2286_n = t2285_l.length;
					for (int t2287_i = 0; t2287_i < t2286_n; t2287_i++) {
						SwimlaneMaterializedGeometryCrossingCandidate candidate = t2285_l[t2287_i];
						{
							int maxCrossings = (candidate.bends < currentEdgeBends) ? currentCrossings : (currentCrossings - 1);
							int candidateCrossings = crossingCountWithSingleReplacement(current, currentAffected, edge, candidate, maxCrossings);
							if (candidateCrossings <= maxCrossings) {
								improving.add((edge, candidate, candidateCrossings, improving.length));
							}
						}
					}
				}
			}
			improving.sort(((SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int) a, (SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int) b) => (a.$3 != b.$3) ? a.$3.compareTo(b.$3) : ((a.$2.bends != b.$2.bends) ? a.$2.bends.compareTo(b.$2.bends) : a.$4.compareTo(b.$4)));
			SwimlaneEdge? bestEdge = null;
			List<SwimlanePoint>? bestPath = null;
			List<(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int)> t2288_l = improving;
			int t2289_n = t2288_l.length;
			for (int t2290_i = 0; t2290_i < t2289_n; t2290_i++) {
				(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int) t2291_e = t2288_l[t2290_i];
				SwimlaneEdge edge = t2291_e.$1;
				SwimlaneMaterializedGeometryCrossingCandidate candidate = t2291_e.$2;
				{
					if ((!candidateHitsNode(edge!, candidate!)) && (!candidateHasSegmentConflict(edge!, candidate!))) {
						bestEdge = edge!;
						bestPath = candidate!.points;
						break;
					}
				}
			}
			if ((bestEdge != null) && (bestPath != null)) {
				bestEdge!.points = bestPath!.map((SwimlanePoint point) => point.copy()).toList();
				continue;
			}
			Map<SwimlaneEdge, List<SwimlanePoint>>? pairedReplacement = null;
			if ((pairedReplacement = bestPairedReplacement(current)) == null) {
				return;
			}
			for (final MapEntry(key: edge, value: points) in pairedReplacement!.entries) {
				{
					edge.points = points;
				}
			}
		}
	}

	static List<SwimlaneSegment> segmentsFor(List<SwimlanePoint> points) {
		return SwimlaneGeometry.orthogonalSegmentsForPoints(points, 0.001);
	}

	static bool orthogonallyAligned(SwimlanePoint a, SwimlanePoint b) {
		return SwimlaneGeometry.sameX(a, b, 0.001) || SwimlaneGeometry.sameY(a, b, 0.001);
	}

	static List<SwimlaneEdge> visibleEdges(List<SwimlaneEdge> edges) {
		List<SwimlaneEdge> visible = <SwimlaneEdge>[];
		List<SwimlaneEdge> t2294_l = edges;
		int t2295_n = t2294_l.length;
		for (int t2296_i = 0; t2296_i < t2295_n; t2296_i++) {
			SwimlaneEdge edge = t2294_l[t2296_i];
			{
				if (!edge.isLayoutOnly) {
					visible.add(edge);
				}
			}
		}
		return visible;
	}

	static List<SwimlanePoint> copyPoints(List<SwimlanePoint> points) {
		List<SwimlanePoint> copy = <SwimlanePoint>[];
		List<SwimlanePoint> t2297_l = points;
		int t2298_n = t2297_l.length;
		for (int t2299_i = 0; t2299_i < t2298_n; t2299_i++) {
			SwimlanePoint point = t2297_l[t2299_i];
			{
				copy.add(point.copy());
			}
		}
		return copy;
	}

	static (double, double) extent(List<SwimlaneRectEntry> rects, bool topAndBottom) {
		double low = topAndBottom ? rects[0].rect.top : rects[0].rect.left;
		double high = topAndBottom ? rects[0].rect.bottom : rects[0].rect.right;
		for (int i = 1; i < rects.length; i++) {
			SwimlaneRect rect = rects[i].rect;
			double lo = topAndBottom ? rect.top : rect.left;
			double hi = topAndBottom ? rect.bottom : rect.right;
			if ((lo < low) || lo.isNaN) {
				low = lo;
			}
			if ((hi > high) || high.isNaN) {
				high = hi;
			}
		}
		return (low, high);
	}

	static List<String> endpointIds(SwimlaneEdge edge) {
		List<String> ids = <String>[];
		if (!((edge.start ?? "").isEmpty)) {
			ids.add(edge.start!);
		}
		if (!((edge.end ?? "").isEmpty)) {
			ids.add(edge.end!);
		}
		return ids;
	}

	static void separateSharedRenderedTerminalLanes(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		SwimlanePoint rectIntersect(SwimlaneNode node, SwimlanePoint point) {
			double x = node.x ?? 0.0;
			double y = node.y ?? 0.0;
			double dx = point.x - x;
			double dy = point.y - y;
			double w = (node.width ?? 0.0) / 2.0;
			double h = (node.height ?? 0.0) / 2.0;
			if ((dy.abs() * w) > (dx.abs() * h)) {
				if (dy < 0.0) {
					h = -h;
				}
				return SwimlanePoint(x + ((dy == 0.0) ? 0.0 : ((h * dx) / dy)), y + h);
			}
			if (dx < 0.0) {
				w = -w;
			}
			return SwimlanePoint(x + w, y + ((dx == 0.0) ? 0.0 : ((w * dy) / dx)));
		}
		SwimlaneMaterializedGeometryTerminalLane? terminalLaneFor(SwimlaneEdge edge, List<SwimlanePoint>? routePoints, bool atStart) {
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(routePoints ?? (<SwimlanePoint>[]), 0.001);
			if (points.length < 2) {
				return null;
			}
			String? nodeId = atStart ? edge.start : edge.end;
			SwimlaneNode? node = ((nodeId ?? "").isEmpty) ? null : nodeByIdMap.get(nodeId!);
			SwimlaneRect? rect = (node == null) ? null : SwimlaneGeometry.rectOfNodeBounds(node!);
			if (((node == null) || ((nodeId ?? "").isEmpty)) || (rect == null)) {
				return null;
			}
			SwimlanePoint endpoint = atStart ? points[0] : points[points.length - 1];
			SwimlanePoint adjacent = atStart ? points[1] : points[points.length - 2];
			SwimlanePoint boundary = rectIntersect(node!, endpoint);
			SwimlanePoint railEnd = endpoint;
			if (SwimlaneMaterializedGeometry.orthogonallyAligned(adjacent, boundary)) {
				railEnd = adjacent;
			}
			if (SwimlaneGeometry.sameX(boundary, railEnd, 0.001)) {
				return SwimlaneMaterializedGeometryTerminalLane(edge, nodeId!, atStart, true, boundary.x, math.min(boundary.y, railEnd.y), math.max(boundary.y, railEnd.y), boundary, railEnd, rect!);
			}
			if (SwimlaneGeometry.sameY(boundary, railEnd, 0.001)) {
				return SwimlaneMaterializedGeometryTerminalLane(edge, nodeId!, atStart, false, boundary.y, math.min(boundary.x, railEnd.x), math.max(boundary.x, railEnd.x), boundary, railEnd, rect!);
			}
			return null;
		}
		double projectedOverlapLength(SwimlaneMaterializedGeometryTerminalLane a, SwimlaneMaterializedGeometryTerminalLane b) => math.max(0.0, math.min(a.max, b.max) - math.max(a.min, b.min));
		bool sameTerminalFace(SwimlaneMaterializedGeometryTerminalLane a, SwimlaneMaterializedGeometryTerminalLane b) {
			if ((a.nodeId != b.nodeId) || (a.vertical != b.vertical)) {
				return false;
			}
			if (!a.vertical) {
				bool aOnHorizontalFace = ((a.boundary.x - a.rect.left).abs() < 1.0) || ((a.boundary.x - a.rect.right).abs() < 1.0);
				return aOnHorizontalFace && SwimlaneGeometry.sameX(a.boundary, b.boundary, 1.0);
			}
			bool aOnVerticalFace = ((a.boundary.y - a.rect.top).abs() < 1.0) || ((a.boundary.y - a.rect.bottom).abs() < 1.0);
			return aOnVerticalFace && SwimlaneGeometry.sameY(a.boundary, b.boundary, 1.0);
		}
		bool exactTerminalLaneConflict(SwimlaneMaterializedGeometryTerminalLane a, SwimlaneMaterializedGeometryTerminalLane b) {
			if ((a.nodeId != b.nodeId) || (a.vertical != b.vertical)) {
				return false;
			}
			double shared = projectedOverlapLength(a, b);
			return (shared >= 8.0) && ((a.coord - b.coord).abs() < 0.5);
		}
		List<SwimlanePoint>? shiftedCandidate(SwimlaneMaterializedGeometryTerminalLane lane, double shift) {
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(lane.edge.points ?? (<SwimlanePoint>[]), 0.001);
			if (points.length < 2) {
				return null;
			}
			SwimlanePoint shiftedBoundary = lane.vertical ? (SwimlanePoint(lane.boundary.x + shift, lane.boundary.y)) : (SwimlanePoint(lane.boundary.x, lane.boundary.y + shift));
			bool boundaryStaysOnSameFace() {
				if (((lane.boundary.y - lane.rect.top).abs() < 1.0) || ((lane.boundary.y - lane.rect.bottom).abs() < 1.0)) {
					return (SwimlaneGeometry.sameY(shiftedBoundary, lane.boundary, 0.001) && (shiftedBoundary.x >= (lane.rect.left + 1.0))) && (shiftedBoundary.x <= (lane.rect.right - 1.0));
				}
				if (((lane.boundary.x - lane.rect.left).abs() < 1.0) || ((lane.boundary.x - lane.rect.right).abs() < 1.0)) {
					return (SwimlaneGeometry.sameX(shiftedBoundary, lane.boundary, 0.001) && (shiftedBoundary.y >= (lane.rect.top + 1.0))) && (shiftedBoundary.y <= (lane.rect.bottom - 1.0));
				}
				return false;
			}
			SwimlanePoint shiftedRailEnd = lane.vertical ? (SwimlanePoint(lane.railEnd.x + shift, lane.railEnd.y)) : (SwimlanePoint(lane.railEnd.x, lane.railEnd.y + shift));
			if (!boundaryStaysOnSameFace()) {
				return null;
			}
			if (lane.atStart) {
				bool railEndIsAdjacent = (points.length > 1) && SwimlaneGeometry.samePoint(points[1], lane.railEnd, 0.001);
				List<SwimlanePoint> rest = ListMembers.getRange<SwimlanePoint>(points, railEndIsAdjacent ? 2 : 1, points.length - (railEndIsAdjacent ? 2 : 1));
				if ((rest.length > 0) && (!SwimlaneMaterializedGeometry.orthogonallyAligned(rest[0], shiftedRailEnd))) {
					return null;
				}
				return <SwimlanePoint>[shiftedBoundary, shiftedRailEnd, ...rest];
			}
			bool railEndIsBeforeLast = (points.length > 1) && SwimlaneGeometry.samePoint(points[points.length - 2], lane.railEnd, 0.001);
			List<SwimlanePoint> before = ListMembers.getRange<SwimlanePoint>(points, 0, math.max(0, points.length - (railEndIsBeforeLast ? 2 : 1)));
			if ((before.length > 0) && (!SwimlaneMaterializedGeometry.orthogonallyAligned(before[before.length - 1], shiftedRailEnd))) {
				return null;
			}
			return <SwimlanePoint>[...before, shiftedRailEnd, shiftedBoundary];
		}
		bool laneIsStraightCollinearConnector(SwimlaneMaterializedGeometryTerminalLane lane) {
			SwimlaneEdge edge = lane.edge;
			List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(edge.points ?? (<SwimlanePoint>[]), 0.001);
			if (points.length != 2) {
				return false;
			}
			SwimlaneNode? start = ((edge.start ?? "").isEmpty) ? null : nodeByIdMap.get(edge.start!);
			SwimlaneNode? end = ((edge.end ?? "").isEmpty) ? null : nodeByIdMap.get(edge.end!);
			if ((start == null) || (end == null)) {
				return false;
			}
			double startX = start!.x ?? 0.0;
			double startY = start!.y ?? 0.0;
			double endX = end!.x ?? 0.0;
			double endY = end!.y ?? 0.0;
			SwimlanePoint a = points[0];
			SwimlanePoint b = points[1];
			return ((SwimlaneGeometry.sameY(a, b, 0.001) && ((startY - endY).abs() < 1.0)) && ((startX - endX).abs() > 1.0)) || ((SwimlaneGeometry.sameX(a, b, 0.001) && ((startX - endX).abs() < 1.0)) && ((startY - endY).abs() > 1.0));
		}
		double minFaceClearance = 16.0;
		bool nearTerminalLaneConflict(SwimlaneMaterializedGeometryTerminalLane a, SwimlaneMaterializedGeometryTerminalLane b) {
			if ((((a.nodeId != b.nodeId) || (a.vertical != b.vertical)) || a.vertical) || (a.atStart == b.atStart)) {
				return false;
			}
			double shared = projectedOverlapLength(a, b);
			if (shared < 8.0) {
				return false;
			}
			double faceSpan = a.rect.bottom - a.rect.top;
			if ((shared < faceSpan) || (shared > (2.0 * faceSpan))) {
				return false;
			}
			return sameTerminalFace(a, b) && ((a.coord - b.coord).abs() < 16.0);
		}
		double trackShift = 7.0;
		Float64List shifts = Float64List.fromList([-7.0, 7.0, -14.0, 14.0, -21.0, 21.0]);
		for (int iteration = 0; iteration < 8; iteration++) {
			List<SwimlaneMaterializedGeometryTerminalLane> lanes = <SwimlaneMaterializedGeometryTerminalLane>[];
			List<SwimlaneEdge> t2300_l = edges;
			int t2301_n = t2300_l.length;
			for (int t2302_i = 0; t2302_i < t2301_n; t2302_i++) {
				SwimlaneEdge edge = t2300_l[t2302_i];
				{
					if (edge.isLayoutOnly) {
						continue;
					}
					SwimlaneMaterializedGeometryTerminalLane? startLane = null;
					if ((startLane = terminalLaneFor(edge, edge.points, true)) != null) {
						lanes.add(startLane!);
					}
					SwimlaneMaterializedGeometryTerminalLane? endLane = null;
					if ((endLane = terminalLaneFor(edge, edge.points, false)) != null) {
						lanes.add(endLane!);
					}
				}
			}
			bool fixedOne = false;
			for (int i = 0; (i < lanes.length) && (!fixedOne); i++) {
				for (int j = i + 1; (j < lanes.length) && (!fixedOne); j++) {
					SwimlaneMaterializedGeometryTerminalLane first = lanes[i];
					SwimlaneMaterializedGeometryTerminalLane second = lanes[j];
					if ((identical(first.edge, second.edge)) || (!(exactTerminalLaneConflict(first, second) || nearTerminalLaneConflict(first, second)))) {
						continue;
					}
					bool fixingNearConflict = !exactTerminalLaneConflict(first, second);
					List<SwimlaneMaterializedGeometryTerminalLane> candidates = <SwimlaneMaterializedGeometryTerminalLane>[first, second];
					JsSort.sort<SwimlaneMaterializedGeometryTerminalLane>(candidates, (SwimlaneMaterializedGeometryTerminalLane a, SwimlaneMaterializedGeometryTerminalLane b) {
						bool aPreservesStraight = laneIsStraightCollinearConnector(a);
						bool bPreservesStraight = laneIsStraightCollinearConnector(b);
						if (aPreservesStraight != bPreservesStraight) {
							return ((aPreservesStraight ? 1 : 0) - (bPreservesStraight ? 1 : 0)).toDouble();
						}
						return (((!b.atStart) ? 1 : 0) - ((!a.atStart) ? 1 : 0)).toDouble();
					});
					List<SwimlaneMaterializedGeometryTerminalLane> t2305_l = candidates;
					int t2306_n = t2305_l.length;
					for (int t2307_i = 0; t2307_i < t2306_n; t2307_i++) {
						SwimlaneMaterializedGeometryTerminalLane lane = t2305_l[t2307_i];
						{
							Float64List t2308_a = shifts;
							int t2309_o = 0;
							int t2310_n = shifts.length;
							for (int t2311_i = 0; t2311_i < t2310_n; t2311_i++) {
								double shift = t2308_a[t2309_o + t2311_i];
								{
									List<SwimlanePoint>? candidate = shiftedCandidate(lane, shift);
									if (candidate == null) {
										continue;
									}
									SwimlaneMaterializedGeometryTerminalLane? nextLane = terminalLaneFor(lane.edge, candidate!, lane.atStart);
									if ((nextLane == null) || lanes.any((SwimlaneMaterializedGeometryTerminalLane other) => (!(identical(other.edge, lane.edge))) && (exactTerminalLaneConflict(nextLane!, other) || (fixingNearConflict && nearTerminalLaneConflict(nextLane!, other))))) {
										continue;
									}
									lane.edge.points = candidate!;
									fixedOne = true;
									break;
								}
							}
							if (fixedOne) {
								break;
							}
						}
					}
				}
			}
			if (!fixedOne) {
				return;
			}
		}
	}

	static void collapseRedundantRectangularDoglegs(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint>? withoutDogleg(List<SwimlanePoint> points, int i) {
			if ((i + 4) >= points.length) {
				return null;
			}
			SwimlanePoint p0 = points[i];
			SwimlanePoint p1 = points[i + 1];
			SwimlanePoint p2 = points[i + 2];
			SwimlanePoint p3 = points[i + 3];
			SwimlanePoint p4 = points[i + 4];
			bool terminalVerticalDogleg = ((((((SwimlaneGeometry.isHorizontalSegment(p0, p1, 0.001) && SwimlaneGeometry.isVerticalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p2, p3, 0.001)) && SwimlaneGeometry.isVerticalSegment(p3, p4, 0.001)) && SwimlaneGeometry.sameX(p0, p3, 0.001)) && SwimlaneGeometry.sameX(p0, p4, 0.001)) && SwimlaneGeometry.sameX(p1, p2, 0.001)) && (((p1.x - p0.x) * (p3.x - p2.x)) < 0.0);
			bool terminalHorizontalDogleg = ((((((SwimlaneGeometry.isVerticalSegment(p0, p1, 0.001) && SwimlaneGeometry.isHorizontalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isVerticalSegment(p2, p3, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p3, p4, 0.001)) && SwimlaneGeometry.sameY(p0, p3, 0.001)) && SwimlaneGeometry.sameY(p0, p4, 0.001)) && SwimlaneGeometry.sameY(p1, p2, 0.001)) && (((p1.y - p0.y) * (p3.y - p2.y)) < 0.0);
			if (terminalVerticalDogleg || terminalHorizontalDogleg) {
				return SwimlaneGeometry.dedupeConsecutivePoints(<SwimlanePoint>[...ListMembers.getRange<SwimlanePoint>(points, 0, i + 1), p4, ...ListMembers.getRange<SwimlanePoint>(points, i + 5, points.length - (i + 5))], 0.001);
			}
			if ((i + 5) >= points.length) {
				return null;
			}
			SwimlanePoint p5 = points[i + 5];
			bool verticalDogleg = (((((((SwimlaneGeometry.isVerticalSegment(p0, p1, 0.001) && SwimlaneGeometry.isHorizontalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isVerticalSegment(p2, p3, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p3, p4, 0.001)) && SwimlaneGeometry.isVerticalSegment(p4, p5, 0.001)) && SwimlaneGeometry.sameX(p0, p4, 0.001)) && SwimlaneGeometry.sameX(p0, p5, 0.001)) && SwimlaneGeometry.sameX(p2, p3, 0.001)) && (((p2.x - p1.x) * (p4.x - p3.x)) < 0.0);
			bool horizontalDogleg = (((((((SwimlaneGeometry.isHorizontalSegment(p0, p1, 0.001) && SwimlaneGeometry.isVerticalSegment(p1, p2, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p2, p3, 0.001)) && SwimlaneGeometry.isVerticalSegment(p3, p4, 0.001)) && SwimlaneGeometry.isHorizontalSegment(p4, p5, 0.001)) && SwimlaneGeometry.sameY(p0, p4, 0.001)) && SwimlaneGeometry.sameY(p0, p5, 0.001)) && SwimlaneGeometry.sameY(p2, p3, 0.001)) && (((p2.y - p1.y) * (p4.y - p3.y)) < 0.0);
			if ((!verticalDogleg) && (!horizontalDogleg)) {
				return null;
			}
			return SwimlaneGeometry.dedupeConsecutivePoints(<SwimlanePoint>[...ListMembers.getRange<SwimlanePoint>(points, 0, i + 1), p5, ...ListMembers.getRange<SwimlanePoint>(points, i + 6, points.length - (i + 6))], 0.001);
		}
		double buffer = 2.0;
		int maxIterations = 8;
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2312_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2312_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2312_t.$2;
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate) {
			List<SwimlaneSegment> candidateSegments = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			if (candidateSegments.length != (candidate.length - 1)) {
				return false;
			}
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneSegment> t2313_l = candidateSegments;
			int t2314_n = t2313_l.length;
			for (int t2315_i = 0; t2315_i < t2314_n; t2315_i++) {
				SwimlaneSegment segment = t2313_l[t2315_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2316_l = edges;
			int t2317_n = t2316_l.length;
			for (int t2318_i = 0; t2318_i < t2317_n; t2318_i++) {
				SwimlaneEdge other = t2316_l[t2318_i];
				{
					List<SwimlanePoint>? otherPoints = null;
					if (((identical(other, edge)) || other.isLayoutOnly) || (!(((otherPoints = other.points) != null) && (otherPoints!.length >= 2)))) {
						continue;
					}
					List<SwimlaneSegment> t2321_l = candidateSegments;
					int t2322_n = t2321_l.length;
					for (int t2323_i = 0; t2323_i < t2322_n; t2323_i++) {
						SwimlaneSegment candidateSegment = t2321_l[t2323_i];
						{
							List<SwimlaneSegment> t2324_l = SwimlaneMaterializedGeometry.segmentsFor(SwimlaneGeometry.dedupeConsecutivePoints(otherPoints!, 0.001));
							int t2325_n = t2324_l.length;
							for (int t2326_i = 0; t2326_i < t2325_n; t2326_i++) {
								SwimlaneSegment otherSegment = t2324_l[t2326_i];
								{
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= 8.0) {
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
		for (int iteration = 0; iteration < 8; iteration++) {
			bool fixedOne = false;
			List<SwimlaneEdge> t2327_l = edges;
			int t2328_n = t2327_l.length;
			for (int t2329_i = 0; t2329_i < t2328_n; t2329_i++) {
				SwimlaneEdge edge = t2327_l[t2329_i];
				{
					if (edge.isLayoutOnly) {
						continue;
					}
					List<SwimlanePoint> points = SwimlaneGeometry.dedupeConsecutivePoints(edge.points ?? (<SwimlanePoint>[]), 0.001);
					for (int i = 0; i <= (points.length - 5); i++) {
						List<SwimlanePoint>? candidate = withoutDogleg(points, i);
						if ((candidate == null) || (!candidateIsSafe(edge, candidate!))) {
							continue;
						}
						edge.points = candidate!;
						fixedOne = true;
						break;
					}
					if (fixedOne) {
						break;
					}
				}
			}
			if (!fixedOne) {
				return;
			}
		}
	}

	static void liftObstacleHuggingSameSideRails(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint> pointsFor(SwimlaneEdge edge, SwimlaneEdge? replacementEdge, List<SwimlanePoint>? replacement) => SwimlaneGeometry.dedupeConsecutivePoints((identical(edge, replacementEdge)) ? (replacement ?? (<SwimlanePoint>[])) : (edge.points ?? (<SwimlanePoint>[])), 0.001);
		SwimlaneSegment? middleRail(List<SwimlanePoint> points) {
			List<SwimlaneSegment> segments = SwimlaneMaterializedGeometry.segmentsFor(points);
			if (segments.length != 3) {
				return null;
			}
			SwimlaneSegment middle = segments[1];
			if ((segments[0].horizontal == middle.horizontal) || (segments[2].horizontal == middle.horizontal)) {
				return null;
			}
			return middle;
		}
		List<SwimlanePoint>? candidateByMovingRail(List<SwimlanePoint> points, SwimlaneSegment rail, double coord) {
			List<SwimlanePoint> candidate = SwimlaneMaterializedGeometry.copyPoints(points);
			if (rail.horizontal) {
				candidate[rail.index].y = coord;
				candidate[rail.index + 1].y = coord;
			} else if (rail.vertical) {
				candidate[rail.index].x = coord;
				candidate[rail.index + 1].x = coord;
			} else {
				return null;
			}
			List<SwimlanePoint> simplified = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(candidate, 0.001));
			return (SwimlaneMaterializedGeometry.segmentsFor(simplified).length == (simplified.length - 1)) ? simplified : null;
		}
		double buffer = 2.0;
		double clearance = 20.0;
		int maxIterations = 8;
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2330_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2330_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2330_t.$2;
		List<SwimlaneRectEntry> blockingRectsFor(SwimlaneEdge edge, SwimlaneSegment rail) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneRectEntry> blocking = <SwimlaneRectEntry>[];
			List<SwimlaneRectEntry> t2331_l = realNodeRects!;
			int t2332_n = t2331_l.length;
			for (int t2333_i = 0; t2333_i < t2332_n; t2333_i++) {
				SwimlaneRectEntry entry = t2331_l[t2333_i];
				{
					if (endpointIds.contains(entry.id)) {
						continue;
					}
					SwimlaneRect rect = entry.rect;
					bool blocks = rail.horizontal ? (((SwimlaneGeometry.overlapLength(rail.a.x, rail.b.x, rect.left, rect.right) >= 8.0) && (rail.a.y >= (rect.top - 2.0))) && (rail.a.y <= (rect.bottom + 2.0))) : (((SwimlaneGeometry.overlapLength(rail.a.y, rail.b.y, rect.top, rect.bottom) >= 8.0) && (rail.a.x >= (rect.left - 2.0))) && (rail.a.x <= (rect.right + 2.0)));
					if (blocks) {
						blocking.add(entry);
					}
				}
			}
			return blocking;
		}
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		int strictCrossingCount(SwimlaneEdge? replacementEdge, List<SwimlanePoint>? replacement) {
			List<List<SwimlaneSegment>?> segmentsByEdge = List<List<SwimlaneSegment>?>.filled(visibleEdges.length, null);
			for (int i = 0; i < visibleEdges.length; i++) {
				segmentsByEdge[i] = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(visibleEdges[i], replacementEdge, replacement));
			}
			int count = 0;
			for (int i = 0; i < visibleEdges.length; i++) {
				List<SwimlaneSegment>? firstSegments = segmentsByEdge[i];
				for (int j = i + 1; j < visibleEdges.length; j++) {
					List<SwimlaneSegment>? secondSegments = segmentsByEdge[j];
					List<SwimlaneSegment> t2334_l = firstSegments!;
					int t2335_n = t2334_l.length;
					for (int t2336_i = 0; t2336_i < t2335_n; t2336_i++) {
						SwimlaneSegment firstSegment = t2334_l[t2336_i];
						{
							List<SwimlaneSegment> t2337_l = secondSegments!;
							int t2338_n = t2337_l.length;
							for (int t2339_i = 0; t2339_i < t2338_n; t2339_i++) {
								SwimlaneSegment secondSegment = t2337_l[t2339_i];
								{
									if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(firstSegment.a, firstSegment.b, secondSegment.a, secondSegment.b, 0.001)) {
										count++;
									}
								}
							}
						}
					}
				}
			}
			return count;
		}
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate, int currentCrossings) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneSegment> candidateSegments = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			if (candidateSegments.length != (candidate.length - 1)) {
				return false;
			}
			List<SwimlaneSegment> t2340_l = candidateSegments;
			int t2341_n = t2340_l.length;
			for (int t2342_i = 0; t2342_i < t2341_n; t2342_i++) {
				SwimlaneSegment segment = t2340_l[t2342_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2343_l = visibleEdges;
			int t2344_n = t2343_l.length;
			for (int t2345_i = 0; t2345_i < t2344_n; t2345_i++) {
				SwimlaneEdge other = t2343_l[t2345_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2346_l = candidateSegments;
					int t2347_n = t2346_l.length;
					for (int t2348_i = 0; t2348_i < t2347_n; t2348_i++) {
						SwimlaneSegment candidateSegment = t2346_l[t2348_i];
						{
							List<SwimlaneSegment> t2349_l = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(other, null, null));
							int t2350_n = t2349_l.length;
							for (int t2351_i = 0; t2351_i < t2350_n; t2351_i++) {
								SwimlaneSegment otherSegment = t2349_l[t2351_i];
								{
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= 8.0) {
										return false;
									}
								}
							}
						}
					}
				}
			}
			return strictCrossingCount(edge, candidate) <= currentCrossings;
		}
		for (int iteration = 0; iteration < 8; iteration++) {
			int currentCrossings = strictCrossingCount(null, null);
			bool fixedOne = false;
			List<SwimlaneEdge> t2352_l = visibleEdges;
			int t2353_n = t2352_l.length;
			for (int t2354_i = 0; t2354_i < t2353_n; t2354_i++) {
				SwimlaneEdge edge = t2352_l[t2354_i];
				{
					List<SwimlanePoint> points = pointsFor(edge, null, null);
					SwimlaneSegment? t2355_p;
					if ((t2355_p = middleRail(points)) == null) {
						continue;
					}
					List<SwimlaneRectEntry> blockers = blockingRectsFor(edge, t2355_p!);
					if (blockers.length == 0) {
						continue;
					}
					(double, double) t2356_t = SwimlaneMaterializedGeometry.extent(blockers, t2355_p!.horizontal);
					double low = t2356_t.$1;
					double high = t2356_t.$2;
					Float64List coords = Float64List.fromList([low - 20.0, high + 20.0]);
					Float64List t2357_a = coords;
					int t2358_o = 0;
					int t2359_n = coords.length;
					for (int t2360_i = 0; t2360_i < t2359_n; t2360_i++) {
						double coord = t2357_a[t2358_o + t2360_i];
						{
							List<SwimlanePoint>? candidate = candidateByMovingRail(points, t2355_p!, coord);
							if ((candidate == null) || (!candidateIsSafe(edge, candidate!, currentCrossings))) {
								continue;
							}
							edge.points = candidate!;
							fixedOne = true;
							break;
						}
					}
					if (fixedOne) {
						break;
					}
				}
			}
			if (!fixedOne) {
				return;
			}
		}
	}

	static void swapDestinationTerminalTailsToReduceCrossings(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlanePoint> replacementPointsFor(SwimlaneEdge edge, Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			List<List<SwimlanePoint>?> replaced = List<List<SwimlanePoint>?>.filled(1, null);
			return SwimlaneGeometry.dedupeConsecutivePoints((dictionaryTryGetValue<SwimlaneEdge, List<SwimlanePoint>>(replacements, edge, replaced, null)) ? replaced[0]! : (edge.points ?? (<SwimlanePoint>[])), 0.001);
		}
		double buffer = 2.0;
		int maxIterations = 4;
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2361_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2361_t.$1;
		bool pathHasNodeHit(SwimlaneEdge edge, List<SwimlanePoint> path) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneSegment> t2362_l = SwimlaneMaterializedGeometry.segmentsFor(path);
			int t2363_n = t2362_l.length;
			for (int t2364_i = 0; t2364_i < t2363_n; t2364_i++) {
				SwimlaneSegment segment = t2362_l[t2364_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return true;
					}
				}
			}
			return false;
		}
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		int crossingCount(Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			List<List<SwimlaneSegment>?> segmentsByEdge = List<List<SwimlaneSegment>?>.filled(visibleEdges.length, null);
			for (int i = 0; i < visibleEdges.length; i++) {
				segmentsByEdge[i] = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(visibleEdges[i], replacements));
			}
			int count = 0;
			for (int i = 0; i < visibleEdges.length; i++) {
				List<SwimlaneSegment>? firstSegments = segmentsByEdge[i];
				for (int j = i + 1; j < visibleEdges.length; j++) {
					List<SwimlaneSegment>? secondSegments = segmentsByEdge[j];
					List<SwimlaneSegment> t2365_l = firstSegments!;
					int t2366_n = t2365_l.length;
					for (int t2367_i = 0; t2367_i < t2366_n; t2367_i++) {
						SwimlaneSegment firstSegment = t2365_l[t2367_i];
						{
							List<SwimlaneSegment> t2368_l = secondSegments!;
							int t2369_n = t2368_l.length;
							for (int t2370_i = 0; t2370_i < t2369_n; t2370_i++) {
								SwimlaneSegment secondSegment = t2368_l[t2370_i];
								{
									if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(firstSegment.a, firstSegment.b, secondSegment.a, secondSegment.b, 0.001)) {
										count++;
									}
								}
							}
						}
					}
				}
			}
			return count;
		}
		int totalBends(Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			int sum = 0;
			List<SwimlaneEdge> t2371_l = visibleEdges;
			int t2372_n = t2371_l.length;
			for (int t2373_i = 0; t2373_i < t2372_n; t2373_i++) {
				SwimlaneEdge edge = t2371_l[t2373_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(replacementPointsFor(edge, replacements), 0.001);
				}
			}
			return sum;
		}
		bool pathHasSharedTrack(SwimlaneEdge edge, List<SwimlanePoint> path, Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			List<SwimlaneEdge> t2374_l = visibleEdges;
			int t2375_n = t2374_l.length;
			for (int t2376_i = 0; t2376_i < t2375_n; t2376_i++) {
				SwimlaneEdge other = t2374_l[t2376_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2377_l = SwimlaneMaterializedGeometry.segmentsFor(path);
					int t2378_n = t2377_l.length;
					for (int t2379_i = 0; t2379_i < t2378_n; t2379_i++) {
						SwimlaneSegment candidateSegment = t2377_l[t2379_i];
						{
							List<SwimlaneSegment> t2380_l = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(other, replacements));
							int t2381_n = t2380_l.length;
							for (int t2382_i = 0; t2382_i < t2381_n; t2382_i++) {
								SwimlaneSegment otherSegment = t2380_l[t2382_i];
								{
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(candidateSegment, otherSegment, 0.5) >= 8.0) {
										return true;
									}
								}
							}
						}
					}
				}
			}
			return false;
		}
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> path, Map<SwimlaneEdge, List<SwimlanePoint>> replacements) => (!pathHasNodeHit(edge, path)) && (!pathHasSharedTrack(edge, path, replacements));
		Map<SwimlaneEdge, List<SwimlanePoint>> noReplacements = <SwimlaneEdge, List<SwimlanePoint>>{};
		(SwimlanePoint, SwimlanePoint)? terminalTailFor(SwimlaneEdge edge) {
			List<SwimlanePoint> points = replacementPointsFor(edge, noReplacements);
			if (points.length < 4) {
				return null;
			}
			SwimlanePoint tailStart = points[points.length - 2];
			SwimlanePoint terminal = points[points.length - 1];
			if ((!SwimlaneGeometry.isHorizontalSegment(tailStart, terminal, 0.001)) && (!SwimlaneGeometry.isVerticalSegment(tailStart, terminal, 0.001))) {
				return null;
			}
			return (tailStart, terminal);
		}
		List<SwimlanePoint>? candidateWithDestinationTail(SwimlaneEdge edge, (SwimlanePoint, SwimlanePoint) tail) {
			List<SwimlanePoint> points = replacementPointsFor(edge, noReplacements);
			if (points.length < 3) {
				return null;
			}
			SwimlanePoint start = points[0];
			SwimlanePoint firstTurn = points[1];
			SwimlanePoint connector;
			if (SwimlaneGeometry.isHorizontalSegment(start, firstTurn, 0.001)) {
				connector = SwimlanePoint(firstTurn.x, tail.$1.y);
			} else if (SwimlaneGeometry.isVerticalSegment(start, firstTurn, 0.001)) {
				connector = SwimlanePoint(tail.$1.x, firstTurn.y);
			} else {
				return null;
			}
			List<SwimlanePoint> candidate = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.dedupeConsecutivePoints(<SwimlanePoint>[start, firstTurn, connector, tail.$1, tail.$2], 0.001));
			return (SwimlaneMaterializedGeometry.segmentsFor(candidate).length == (candidate.length - 1)) ? candidate : null;
		}
		List<List<SwimlaneEdge>> edgesByDestination() {
			List<List<SwimlaneEdge>> result = <List<SwimlaneEdge>>[];
			Map<String, List<SwimlaneEdge>> byId = <String, List<SwimlaneEdge>>{};
			List<SwimlaneEdge> t2383_l = visibleEdges;
			int t2384_n = t2383_l.length;
			for (int t2385_i = 0; t2385_i < t2384_n; t2385_i++) {
				SwimlaneEdge edge = t2383_l[t2385_i];
				{
					String? dstId = edge.end;
					if (((dstId ?? "").isEmpty) || (nodeByIdMap.get(dstId!) == null)) {
						continue;
					}
					List<SwimlanePoint> points = replacementPointsFor(edge, noReplacements);
					if (points.length < 4) {
						continue;
					}
					List<List<SwimlaneEdge>?> bucket = List<List<SwimlaneEdge>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<SwimlaneEdge>>(byId, dstId!, bucket, null))) {
						byId[dstId!] = bucket[0] = <SwimlaneEdge>[];
						result.add(bucket[0]!);
					}
					bucket[0]!.add(edge);
				}
			}
			return result;
		}
		for (int iteration = 0; iteration < 4; iteration++) {
			int currentCrossings = crossingCount(noReplacements);
			if (currentCrossings == 0) {
				return;
			}
			int currentBends = totalBends(noReplacements);
			Map<SwimlaneEdge, List<SwimlanePoint>>? bestReplacements = null;
			int bestCrossings = currentCrossings;
			int bestBends = currentBends;
			List<List<SwimlaneEdge>> t2386_l = edgesByDestination();
			int t2387_n = t2386_l.length;
			for (int t2388_i = 0; t2388_i < t2387_n; t2388_i++) {
				List<SwimlaneEdge> destinationEdges = t2386_l[t2388_i];
				{
					for (int i = 0; i < destinationEdges.length; i++) {
						for (int j = i + 1; j < destinationEdges.length; j++) {
							SwimlaneEdge first = destinationEdges[i];
							SwimlaneEdge second = destinationEdges[j];
							(SwimlanePoint, SwimlanePoint)? t2389_p;
							(SwimlanePoint, SwimlanePoint)? t2390_p = null;
							if (((t2389_p = terminalTailFor(first)) == null) || ((t2390_p = terminalTailFor(second)) == null)) {
								continue;
							}
							List<SwimlanePoint>? firstCandidate = candidateWithDestinationTail(first, t2390_p!);
							List<SwimlanePoint>? secondCandidate = candidateWithDestinationTail(second, t2389_p!);
							if ((firstCandidate == null) || (secondCandidate == null)) {
								continue;
							}
							Map<SwimlaneEdge, List<SwimlanePoint>> replacements = <SwimlaneEdge, List<SwimlanePoint>>{};
							replacements[first] = firstCandidate!;
							replacements[second] = secondCandidate!;
							if ((!candidateIsSafe(first, firstCandidate!, replacements)) || (!candidateIsSafe(second, secondCandidate!, replacements))) {
								continue;
							}
							int candidateCrossings = crossingCount(replacements);
							int candidateBends = totalBends(replacements);
							if (candidateCrossings >= currentCrossings) {
								continue;
							}
							if ((candidateCrossings > bestCrossings) || ((candidateCrossings == bestCrossings) && (candidateBends >= bestBends))) {
								continue;
							}
							bestReplacements = replacements;
							bestCrossings = candidateCrossings;
							bestBends = candidateBends;
						}
					}
				}
			}
			if (bestReplacements == null) {
				return;
			}
			for (final MapEntry(key: edge, value: points) in bestReplacements!.entries) {
				{
					edge.points = points;
				}
			}
		}
	}
}
