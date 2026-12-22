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
		int t2004_b = points.length * 20;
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
			List<SwimlaneSegment> t2005_l = firstSegments;
			int t2006_n = t2005_l.length;
			for (int t2007_i = 0; t2007_i < t2006_n; t2007_i++) {
				SwimlaneSegment firstSegment = t2005_l[t2007_i];
				{
					List<SwimlaneSegment> t2008_l = secondSegments;
					int t2009_n = t2008_l.length;
					for (int t2010_i = 0; t2010_i < t2009_n; t2010_i++) {
						SwimlaneSegment secondSegment = t2008_l[t2010_i];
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
			(SwimlaneRect, SwimlaneRect)? t2011_p;
			if ((t2011_p = endpointRectsFor(edge)) == null) {
				return null;
			}
			if (segment.vertical) {
				double coord = segment.a.x;
				double leftBound = math.min(t2011_p!.$1.left, t2011_p!.$2.left);
				double rightBound = math.max(t2011_p!.$1.right, t2011_p!.$2.right);
				int? side = (coord < (leftBound - 0.001)) ? 2 : ((coord > (rightBound + 0.001)) ? 3 : null);
				if (side == null) {
					return null;
				}
				SwimlaneMaterializedGeometryCrossingExternalRail t2012_new = SwimlaneMaterializedGeometryCrossingExternalRail();
				t2012_new.edge = edge;
				t2012_new.points = points;
				t2012_new.segmentIndex = segment.index;
				t2012_new.vertical = true;
				t2012_new.side = side!;
				t2012_new.coord = coord;
				t2012_new.min = math.min(segment.a.y, segment.b.y);
				t2012_new.max = math.max(segment.a.y, segment.b.y);
				return t2012_new;
			}
			if (segment.horizontal) {
				double coord = segment.a.y;
				double topBound = math.min(t2011_p!.$1.top, t2011_p!.$2.top);
				double bottomBound = math.max(t2011_p!.$1.bottom, t2011_p!.$2.bottom);
				int? side = (coord < (topBound - 0.001)) ? 0 : ((coord > (bottomBound + 0.001)) ? 1 : null);
				if (side == null) {
					return null;
				}
				SwimlaneMaterializedGeometryCrossingExternalRail t2013_new = SwimlaneMaterializedGeometryCrossingExternalRail();
				t2013_new.edge = edge;
				t2013_new.points = points;
				t2013_new.segmentIndex = segment.index;
				t2013_new.vertical = false;
				t2013_new.side = side!;
				t2013_new.coord = coord;
				t2013_new.min = math.min(segment.a.x, segment.b.x);
				t2013_new.max = math.max(segment.a.x, segment.b.x);
				return t2013_new;
			}
			return null;
		}
		bool railsInteract(SwimlaneMaterializedGeometryCrossingExternalRail a, SwimlaneMaterializedGeometryCrossingExternalRail b) => (((!(identical(a.edge, b.edge))) && (a.vertical == b.vertical)) && (a.side == b.side)) && (SwimlaneGeometry.overlapLength(a.min, a.max, b.min, b.max) >= 8.0);
		List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> connectedComponents(List<SwimlaneMaterializedGeometryCrossingExternalRail> rails) {
			List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> result = <List<SwimlaneMaterializedGeometryCrossingExternalRail>>[];
			Set<SwimlaneMaterializedGeometryCrossingExternalRail> seen = <SwimlaneMaterializedGeometryCrossingExternalRail>{};
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2014_l = rails;
			int t2015_n = t2014_l.length;
			for (int t2016_i = 0; t2016_i < t2015_n; t2016_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2014_l[t2016_i];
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
						List<SwimlaneMaterializedGeometryCrossingExternalRail> t2017_l = rails;
						int t2018_n = t2017_l.length;
						for (int t2019_i = 0; t2019_i < t2018_n; t2019_i++) {
							SwimlaneMaterializedGeometryCrossingExternalRail next = t2017_l[t2019_i];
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
					List<SwimlanePoint> t2020_l = rail.points;
					int t2021_n = t2020_l.length;
					for (int t2022_i = 0; t2022_i < t2021_n; t2022_i++) {
						SwimlanePoint point = t2020_l[t2022_i];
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
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2024_l = component;
			int t2025_n = t2024_l.length;
			for (int t2026_i = 0; t2026_i < t2025_n; t2026_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2024_l[t2026_i];
				{
					if (!coords.any((double coord) => (coord - rail.coord).abs() < 0.001)) {
						coords.add(rail.coord);
					}
				}
			}
			while (coords.length < component.length) {
				double min = double.infinity;
				double max = double.negativeInfinity;
				List<double> t2027_l = coords;
				int t2028_n = t2027_l.length;
				for (int t2029_i = 0; t2029_i < t2028_n; t2029_i++) {
					double coord = t2027_l[t2029_i];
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
			List<SwimlaneMaterializedGeometryCrossingExternalRail> t2030_l = component;
			int t2031_n = t2030_l.length;
			for (int t2032_i = 0; t2032_i < t2031_n; t2032_i++) {
				SwimlaneMaterializedGeometryCrossingExternalRail rail = t2030_l[t2032_i];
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
					double t2033_d = assignment[j];
					double t2034_d = assignment[i];
					assignment[i] = t2033_d;
					assignment[j] = t2034_d;
					assignments.add(assignment);
				}
			}
			return assignments;
		}
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2035_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2035_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2035_t.$2;
		List<SwimlaneEdge> visibleEdges = SwimlaneMaterializedGeometry.visibleEdges(edges);
		int totalBends(Map<SwimlaneEdge, List<SwimlanePoint>>? replacements) {
			int sum = 0;
			List<SwimlaneEdge> t2036_l = visibleEdges;
			int t2037_n = t2036_l.length;
			for (int t2038_i = 0; t2038_i < t2037_n; t2038_i++) {
				SwimlaneEdge edge = t2036_l[t2038_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(replacementPointsFor(edge, replacements), 0.001);
				}
			}
			return sum;
		}
		List<SwimlaneMaterializedGeometryCrossingExternalRail> collectCrossingExternalRails() {
			List<SwimlaneMaterializedGeometryCrossingExternalRail> rails = <SwimlaneMaterializedGeometryCrossingExternalRail>[];
			List<SwimlaneEdge> t2039_l = visibleEdges;
			int t2040_n = t2039_l.length;
			for (int t2041_i = 0; t2041_i < t2040_n; t2041_i++) {
				SwimlaneEdge edge = t2039_l[t2041_i];
				{
					List<SwimlanePoint> points = replacementPointsFor(edge, null);
					List<SwimlaneSegment> t2042_l = SwimlaneMaterializedGeometry.segmentsFor(points);
					int t2043_n = t2042_l.length;
					for (int t2044_i = 0; t2044_i < t2043_n; t2044_i++) {
						SwimlaneSegment segment = t2042_l[t2044_i];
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
					List<SwimlaneSegment> t2046_l = SwimlaneMaterializedGeometry.segmentsFor(points);
					int t2047_n = t2046_l.length;
					for (int t2048_i = 0; t2048_i < t2047_n; t2048_i++) {
						SwimlaneSegment segment = t2046_l[t2048_i];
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
					List<SwimlaneSegment> t2050_l = firstSegments;
					int t2051_n = t2050_l.length;
					for (int t2052_i = 0; t2052_i < t2051_n; t2052_i++) {
						SwimlaneSegment firstSegment = t2050_l[t2052_i];
						{
							List<SwimlaneSegment> t2053_l = secondSegments;
							int t2054_n = t2053_l.length;
							for (int t2055_i = 0; t2055_i < t2054_n; t2055_i++) {
								SwimlaneSegment secondSegment = t2053_l[t2055_i];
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
			List<List<SwimlaneMaterializedGeometryCrossingExternalRail>> t2056_l = connectedComponents(collectCrossingExternalRails());
			int t2057_n = t2056_l.length;
			for (int t2058_i = 0; t2058_i < t2057_n; t2058_i++) {
				List<SwimlaneMaterializedGeometryCrossingExternalRail> component = t2056_l[t2058_i];
				{
					List<List<double>> t2059_l = coordinateAssignmentsFor(component);
					int t2060_n = t2059_l.length;
					for (int t2061_i = 0; t2061_i < t2060_n; t2061_i++) {
						List<double> assignment = t2059_l[t2061_i];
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
			List<SwimlaneSegment> t2063_l = SwimlaneMaterializedGeometry.segmentsFor(points);
			int t2064_n = t2063_l.length;
			for (int t2065_i = 0; t2065_i < t2064_n; t2065_i++) {
				SwimlaneSegment segment = t2063_l[t2065_i];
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
			List<String> t2066_l = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
			int t2067_n = t2066_l.length;
			for (int t2068_i = 0; t2068_i < t2067_n; t2068_i++) {
				String id = t2066_l[t2068_i];
				{
					SwimlaneNode? node = nodeByIdMap.get(id);
					SwimlaneRect? t2069_p = null;
					if ((node != null) && ((t2069_p = SwimlaneGeometry.rectOfNodeBounds(node!)) != null)) {
						rects.add(t2069_p!);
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
				List<SwimlanePoint?> t2070_a = <SwimlanePoint?>[SwimlanePoint(p0.x, p3.y), SwimlanePoint(p3.x, p0.y)];
				int t2071_o = 0;
				int t2072_n = t2070_a.length;
				for (int t2073_i = 0; t2073_i < t2072_n; t2073_i++) {
					SwimlanePoint corner = t2070_a[t2071_o + t2073_i]!;
					{
						rawCandidates.add(<SwimlanePoint>[...head, corner, ...tail]);
					}
				}
			}
			Set<String> seen = <String>{};
			List<List<SwimlanePoint>> result = <List<SwimlanePoint>>[];
			List<List<SwimlanePoint>> t2074_l = rawCandidates;
			int t2075_n = t2074_l.length;
			for (int t2076_i = 0; t2076_i < t2075_n; t2076_i++) {
				List<SwimlanePoint> raw = t2074_l[t2076_i];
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
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2077_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2077_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2077_t.$2;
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
					List<SwimlaneSegment> t2078_l = firstSegments!;
					int t2079_n = t2078_l.length;
					for (int t2080_i = 0; t2080_i < t2079_n; t2080_i++) {
						SwimlaneSegment firstSegment = t2078_l[t2080_i];
						{
							List<SwimlaneSegment> t2081_l = secondSegments!;
							int t2082_n = t2081_l.length;
							for (int t2083_i = 0; t2083_i < t2082_n; t2083_i++) {
								SwimlaneSegment secondSegment = t2081_l[t2083_i];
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
			List<SwimlaneSegment> t2084_l = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			int t2085_n = t2084_l.length;
			for (int t2086_i = 0; t2086_i < t2085_n; t2086_i++) {
				SwimlaneSegment segment = t2084_l[t2086_i];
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
			List<SwimlaneEdge> t2087_l = visibleEdges;
			int t2088_n = t2087_l.length;
			for (int t2089_i = 0; t2089_i < t2088_n; t2089_i++) {
				SwimlaneEdge other = t2087_l[t2089_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2090_l = SwimlaneMaterializedGeometry.segmentsFor(candidate);
					int t2091_n = t2090_l.length;
					for (int t2092_i = 0; t2092_i < t2091_n; t2092_i++) {
						SwimlaneSegment candidateSegment = t2090_l[t2092_i];
						{
							List<SwimlaneSegment> t2093_l = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(other, null, null));
							int t2094_n = t2093_l.length;
							for (int t2095_i = 0; t2095_i < t2094_n; t2095_i++) {
								SwimlaneSegment otherSegment = t2093_l[t2095_i];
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
			List<SwimlaneEdge> t2096_l = visibleEdges;
			int t2097_n = t2096_l.length;
			for (int t2098_i = 0; t2098_i < t2097_n; t2098_i++) {
				SwimlaneEdge edge = t2096_l[t2098_i];
				{
					List<SwimlanePoint> currentPoints = pointsFor(edge, null, null);
					int currentBends = SwimlaneGeometry.countOrthogonalBends(currentPoints, 0.001);
					double currentLength = pathLength(currentPoints);
					for (int index = 0; index <= (currentPoints.length - 4); index++) {
						List<List<SwimlanePoint>> t2099_l = shortcutCandidatesAt(currentPoints, index);
						int t2100_n = t2099_l.length;
						for (int t2101_i = 0; t2101_i < t2100_n; t2101_i++) {
							List<SwimlanePoint> candidate = t2099_l[t2101_i];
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
			List<SwimlaneMaterializedGeometryCrossingSegment?> t2102_a = firstSegments;
			int t2103_o = 0;
			int t2104_n = firstSegments.length;
			for (int t2105_i = 0; t2105_i < t2104_n; t2105_i++) {
				SwimlaneMaterializedGeometryCrossingSegment firstSegment = t2102_a[t2103_o + t2105_i]!;
				{
					List<SwimlaneMaterializedGeometryCrossingSegment?> t2106_a = secondSegments;
					int t2107_o = 0;
					int t2108_n = secondSegments.length;
					for (int t2109_i = 0; t2109_i < t2108_n; t2109_i++) {
						SwimlaneMaterializedGeometryCrossingSegment secondSegment = t2106_a[t2107_o + t2109_i]!;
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
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2110_l = current.pairs;
			int t2111_n = t2110_l.length;
			for (int t2112_i = 0; t2112_i < t2111_n; t2112_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2110_l[t2112_i];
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
			int t2113_b = points.length * 20;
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
			List<List<SwimlanePoint>> t2114_l = candidates;
			int t2115_n = t2114_l.length;
			for (int t2116_i = 0; t2116_i < t2115_n; t2116_i++) {
				List<SwimlanePoint> raw = t2114_l[t2116_i];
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
			List<SwimlaneSegment> t2117_l = firstSegments;
			int t2118_n = t2117_l.length;
			for (int t2119_i = 0; t2119_i < t2118_n; t2119_i++) {
				SwimlaneSegment firstSegment = t2117_l[t2119_i];
				{
					List<SwimlaneSegment> t2120_l = secondSegments;
					int t2121_n = t2120_l.length;
					for (int t2122_i = 0; t2122_i < t2121_n; t2122_i++) {
						SwimlaneSegment secondSegment = t2120_l[t2122_i];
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
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2123_l = current.pairs;
			int t2124_n = t2123_l.length;
			for (int t2125_i = 0; t2125_i < t2124_n; t2125_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2123_l[t2125_i];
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
		List<SwimlaneNode> t2126_l = nodeByIdMap.values;
		int t2127_n = t2126_l.length;
		for (int t2128_i = 0; t2128_i < t2127_n; t2128_i++) {
			SwimlaneNode node = t2126_l[t2128_i];
			{
				if (node.isGroup || node.isEdgeLabel) {
					continue;
				}
				double cx = node.x ?? 0.0;
				double cy = node.y ?? 0.0;
				SwimlaneRect? t2129_p;
				if ((t2129_p = SwimlaneGeometry.rectOfNodeBounds(node)) == null) {
					continue;
				}
				realNodes.add(SwimlaneNodeBounds(node.id, cx, cy, t2129_p!));
			}
		}
		if (realNodes.length == 0) {
			return;
		}
		Map<String, SwimlaneNodeBounds> nodeInfoById = <String, SwimlaneNodeBounds>{};
		List<SwimlaneNodeBounds> t2130_l = realNodes;
		int t2131_n = t2130_l.length;
		for (int t2132_i = 0; t2132_i < t2131_n; t2132_i++) {
			SwimlaneNodeBounds node = t2130_l[t2132_i];
			{
				nodeInfoById[node.id] = node;
			}
		}
		List<SwimlaneRectEntry> realNodeRects = <SwimlaneRectEntry>[];
		double minTop = double.infinity;
		double maxBottom = double.negativeInfinity;
		double minLeft = double.infinity;
		double maxRight = double.negativeInfinity;
		List<SwimlaneNodeBounds> t2133_l = realNodes;
		int t2134_n = t2133_l.length;
		for (int t2135_i = 0; t2135_i < t2134_n; t2135_i++) {
			SwimlaneNodeBounds node = t2133_l[t2135_i];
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
			Float64List t2136_a = trackSeeds;
			int t2137_o = 0;
			int t2138_n = trackSeeds.length;
			for (int t2139_i = 0; t2139_i < t2138_n; t2139_i++) {
				double seed = t2136_a[t2137_o + t2139_i];
				{
					for (int channel = 0; channel <= 2; channel++) {
						pushOrthogonalCandidate(candidates, SwimlaneGeometry.buildSameSideTrackPath(src, srcSide, dst, seed + (((outward.toDouble()) * 20.0) * (channel.toDouble()))));
					}
				}
			}
		}
		void addHorizontalToVerticalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> t2140_l = outwardTracksForSide(srcSide);
			int t2141_n = t2140_l.length;
			for (int t2142_i = 0; t2142_i < t2141_n; t2142_i++) {
				double xTrack = t2140_l[t2142_i];
				{
					List<double> t2143_l = outwardTracksForSide(dstSide);
					int t2144_n = t2143_l.length;
					for (int t2145_i = 0; t2145_i < t2144_n; t2145_i++) {
						double yTrack = t2143_l[t2145_i];
						{
							pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(xTrack, src.y), SwimlanePoint(xTrack, yTrack), SwimlanePoint(dst.x, yTrack), dst]);
						}
					}
				}
			}
		}
		void addVerticalToHorizontalCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> t2146_l = outwardTracksForSide(srcSide);
			int t2147_n = t2146_l.length;
			for (int t2148_i = 0; t2148_i < t2147_n; t2148_i++) {
				double yTrack = t2146_l[t2148_i];
				{
					List<double> t2149_l = outwardTracksForSide(dstSide);
					int t2150_n = t2149_l.length;
					for (int t2151_i = 0; t2151_i < t2150_n; t2151_i++) {
						double xTrack = t2149_l[t2151_i];
						{
							pushOrthogonalCandidate(candidates, <SwimlanePoint>[src, SwimlanePoint(src.x, yTrack), SwimlanePoint(xTrack, yTrack), SwimlanePoint(xTrack, dst.y), dst]);
						}
					}
				}
			}
		}
		void addHorizontalCrossingPairCandidates(List<List<SwimlanePoint>> candidates, SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<double> yTracks = <double>[...outwardTracksForSide(0), ...outwardTracksForSide(1)];
			List<double> t2152_l = outwardTracksForSide(srcSide);
			int t2153_n = t2152_l.length;
			for (int t2154_i = 0; t2154_i < t2153_n; t2154_i++) {
				double srcTrack = t2152_l[t2154_i];
				{
					List<double> t2155_l = outwardTracksForSide(dstSide);
					int t2156_n = t2155_l.length;
					for (int t2157_i = 0; t2157_i < t2156_n; t2157_i++) {
						double dstTrack = t2155_l[t2157_i];
						{
							List<double> t2158_l = yTracks;
							int t2159_n = t2158_l.length;
							for (int t2160_i = 0; t2160_i < t2159_n; t2160_i++) {
								double yTrack = t2158_l[t2160_i];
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
			List<double> t2161_l = outwardTracksForSide(srcSide);
			int t2162_n = t2161_l.length;
			for (int t2163_i = 0; t2163_i < t2162_n; t2163_i++) {
				double srcTrack = t2161_l[t2163_i];
				{
					List<double> t2164_l = outwardTracksForSide(dstSide);
					int t2165_n = t2164_l.length;
					for (int t2166_i = 0; t2166_i < t2165_n; t2166_i++) {
						double dstTrack = t2164_l[t2166_i];
						{
							List<double> t2167_l = xTracks;
							int t2168_n = t2167_l.length;
							for (int t2169_i = 0; t2169_i < t2168_n; t2169_i++) {
								double xTrack = t2167_l[t2169_i];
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
			Int32List t2171_a = sides;
			int t2172_o = 0;
			int t2173_n = sides.length;
			for (int t2174_i = 0; t2174_i < t2173_n; t2174_i++) {
				int side = t2171_a[t2172_o + t2174_i];
				{
					SwimlanePoint dst = SwimlaneGeometry.portForRectSide(dstNode, side);
					List<double> targetYTracks = ((side == 0) || (side == 1)) ? outwardTracksForSide(side) : externalYTracks;
					List<double> t2175_l = externalXTracks;
					int t2176_n = t2175_l.length;
					for (int t2177_i = 0; t2177_i < t2176_n; t2177_i++) {
						double track = t2175_l[t2177_i];
						{
							if (SwimlaneGeometry.isHorizontalSide(side)) {
								pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(track, departure.y), SwimlanePoint(track, dst.y), dst]);
							}
							List<double> t2178_l = targetYTracks;
							int t2179_n = t2178_l.length;
							for (int t2180_i = 0; t2180_i < t2179_n; t2180_i++) {
								double targetTrack = t2178_l[t2180_i];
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
			Int32List t2181_a = sides;
			int t2182_o = 0;
			int t2183_n = sides.length;
			for (int t2184_i = 0; t2184_i < t2183_n; t2184_i++) {
				int side = t2181_a[t2182_o + t2184_i];
				{
					SwimlanePoint dst = SwimlaneGeometry.portForRectSide(dstNode, side);
					List<double> targetXTracks = ((side == 2) || (side == 3)) ? outwardTracksForSide(side) : externalXTracks;
					List<double> t2185_l = externalYTracks;
					int t2186_n = t2185_l.length;
					for (int t2187_i = 0; t2187_i < t2186_n; t2187_i++) {
						double track = t2185_l[t2187_i];
						{
							if (!SwimlaneGeometry.isHorizontalSide(side)) {
								pushOrthogonalCandidate(candidates, <SwimlanePoint>[first, departure, SwimlanePoint(departure.x, track), SwimlanePoint(dst.x, track), dst]);
							}
							List<double> t2188_l = targetXTracks;
							int t2189_n = t2188_l.length;
							for (int t2190_i = 0; t2190_i < t2189_n; t2190_i++) {
								double targetTrack = t2188_l[t2190_i];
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
			List<SwimlaneMaterializedGeometryCrossingEdgePair> t2191_l = snapshot.pairs;
			int t2192_n = t2191_l.length;
			for (int t2193_i = 0; t2193_i < t2192_n; t2193_i++) {
				SwimlaneMaterializedGeometryCrossingEdgePair pair = t2191_l[t2193_i];
				{
					addNeighbor(pair.first, pair.second);
					addNeighbor(pair.second, pair.first);
				}
			}
			List<List<SwimlaneEdge>> components = <List<SwimlaneEdge>>[];
			Set<SwimlaneEdge> seen = <SwimlaneEdge>{};
			List<SwimlaneEdge> t2194_l = snapshot.edges;
			int t2195_n = t2194_l.length;
			for (int t2196_i = 0; t2196_i < t2195_n; t2196_i++) {
				SwimlaneEdge edge = t2194_l[t2196_i];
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
						List<SwimlaneEdge> t2197_l = (neighbors[current]) ?? (<SwimlaneEdge>[]);
						int t2198_n = t2197_l.length;
						for (int t2199_i = 0; t2199_i < t2198_n; t2199_i++) {
							SwimlaneEdge next = t2197_l[t2199_i];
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
			List<List<SwimlaneEdge>> t2200_l = crossingComponents(snapshot);
			int t2201_n = t2200_l.length;
			for (int t2202_i = 0; t2202_i < t2201_n; t2202_i++) {
				List<SwimlaneEdge> component = t2200_l[t2202_i];
				{
					Set<SwimlaneEdge> componentSet = Set.of(component);
					Set<String> componentEndpointIds = <String>{};
					List<SwimlaneEdge> t2203_l = component;
					int t2204_n = t2203_l.length;
					for (int t2205_i = 0; t2205_i < t2204_n; t2205_i++) {
						SwimlaneEdge edge = t2203_l[t2205_i];
						{
							List<String> t2206_b = SwimlaneMaterializedGeometry.crossingEndpointIds(edge);
							componentEndpointIds.addAll(t2206_b);
						}
					}
					List<SwimlaneEdge> group = List.of(component);
					List<SwimlaneEdge> t2207_l = visibleEdges;
					int t2208_n = t2207_l.length;
					for (int t2209_i = 0; t2209_i < t2208_n; t2209_i++) {
						SwimlaneEdge edge = t2207_l[t2209_i];
						{
							if (componentSet.contains(edge)) {
								continue;
							}
							if (SwimlaneMaterializedGeometry.crossingEndpointIds(edge).any((String t2210_v) => componentEndpointIds.contains(t2210_v))) {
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
			List<SwimlaneEdge> t2211_l = visibleEdges;
			int t2212_n = t2211_l.length;
			for (int t2213_i = 0; t2213_i < t2212_n; t2213_i++) {
				SwimlaneEdge edge = t2211_l[t2213_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
				}
			}
			return sum;
		}
		double totalLength() {
			double sum = 0.0;
			List<SwimlaneEdge> t2214_l = visibleEdges;
			int t2215_n = t2214_l.length;
			for (int t2216_i = 0; t2216_i < t2215_n; t2216_i++) {
				SwimlaneEdge edge = t2214_l[t2216_i];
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
			List<SwimlaneSegment> t2217_l = candidate.pathSegments;
			int t2218_n = t2217_l.length;
			for (int t2219_i = 0; t2219_i < t2218_n; t2219_i++) {
				SwimlaneSegment candidateSegment = t2217_l[t2219_i];
				{
					List<SwimlaneSegment> t2220_l = otherSegments;
					int t2221_n = t2220_l.length;
					for (int t2222_i = 0; t2222_i < t2221_n; t2222_i++) {
						SwimlaneSegment otherSegment = t2220_l[t2222_i];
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
			List<SwimlaneEdge> t2224_l = visibleEdges;
			int t2225_n = t2224_l.length;
			for (int t2226_i = 0; t2226_i < t2225_n; t2226_i++) {
				SwimlaneEdge other = t2224_l[t2226_i];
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
			List<SwimlaneEdge?> t2227_a = <SwimlaneEdge?>[remembered_1, remembered_2];
			int t2228_o = 0;
			int t2229_n = t2227_a.length;
			for (int t2230_i = 0; t2230_i < t2229_n; t2230_i++) {
				SwimlaneEdge? known = t2227_a[t2228_o + t2230_i];
				{
					if (((known != null) && (count < 2)) && conflicts(known!)) {
						found[count++] = known!;
					}
				}
			}
			List<SwimlaneEdge> t2231_l = visibleEdges;
			int t2232_n = t2231_l.length;
			for (int t2233_i = 0; t2233_i < t2232_n; t2233_i++) {
				SwimlaneEdge other = t2231_l[t2233_i];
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
			SwimlaneEdge? t2234_d = found[0];
			SwimlaneEdge? t2235_d = found[1];
			facts.firstConflict = t2234_d;
			facts.secondConflict = t2235_d;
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
			List<SwimlaneMaterializedGeometryCrossingPairCandidate> t2236_l = first.candidates;
			int t2237_n = t2236_l.length;
			for (int t2238_i = 0; t2238_i < t2237_n; t2238_i++) {
				SwimlaneMaterializedGeometryCrossingPairCandidate firstCandidate = t2236_l[t2238_i];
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
			List<SwimlaneSegment> t2239_l = segments;
			int t2240_n = t2239_l.length;
			for (int t2241_i = 0; t2241_i < t2240_n; t2241_i++) {
				SwimlaneSegment segment = t2239_l[t2241_i];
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
				SwimlaneMaterializedGeometryCrossingPairFacts t2243_new = SwimlaneMaterializedGeometryCrossingPairFacts();
				t2243_new.hitsNode = true;
				t2243_new.path = candidate;
				return raw.paired = t2243_new;
			}
			List<SwimlaneMaterializedGeometryCrossingSegment?> crossingSegments = SwimlaneMaterializedGeometryCrossingSegment.ofList(segments);
			SwimlaneMaterializedGeometryCrossingPairFacts t2244_new = SwimlaneMaterializedGeometryCrossingPairFacts();
			t2244_new.hitsNode = false;
			t2244_new.path = candidate;
			t2244_new.key = pathKey(candidate);
			t2244_new.segments = segments;
			t2244_new.crossingSegments = crossingSegments;
			t2244_new.horizontal = SwimlaneMaterializedGeometryCrossingSegment.ofDirection(crossingSegments, true);
			t2244_new.vertical = SwimlaneMaterializedGeometryCrossingSegment.ofDirection(crossingSegments, false);
			t2244_new.bends = SwimlaneGeometry.countOrthogonalBends(candidate, 0.001);
			t2244_new.totalBends = SwimlaneGeometry.countOrthogonalBends(candidate, 0.001);
			t2244_new.length = pathLength(candidate);
			return raw.paired = t2244_new;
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
				Int32List t2245_a = sides;
				int t2246_o = 0;
				int t2247_n = sides.length;
				for (int t2248_i = 0; t2248_i < t2247_n; t2248_i++) {
					int srcSide = t2245_a[t2246_o + t2248_i];
					{
						SwimlanePoint srcPort = SwimlaneGeometry.portForRectSide(srcNode!, srcSide);
						Int32List t2249_a = sides;
						int t2250_o = 0;
						int t2251_n = sides.length;
						for (int t2252_i = 0; t2252_i < t2251_n; t2252_i++) {
							int dstSide = t2249_a[t2250_o + t2252_i];
							{
								List<List<SwimlanePoint>> t2253_l = buildCandidatesForSides(srcPort, srcSide, SwimlaneGeometry.portForRectSide(dstNode!, dstSide), dstSide);
								int t2254_n = t2253_l.length;
								for (int t2255_i = 0; t2255_i < t2254_n; t2255_i++) {
									List<SwimlanePoint> path = t2253_l[t2255_i];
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
			List<SwimlaneMaterializedGeometryCrossingCandidate> t2256_l = candidatePathsFor(edge);
			int t2257_n = t2256_l.length;
			for (int t2258_i = 0; t2258_i < t2257_n; t2258_i++) {
				SwimlaneMaterializedGeometryCrossingCandidate raw = t2256_l[t2258_i];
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
				(SwimlaneMaterializedGeometryCrossingPairFacts, Int32List, int, int) t2259_t = scored[i];
				SwimlaneMaterializedGeometryCrossingPairFacts candidate_1 = t2259_t.$1;
				Int32List candidate_2 = t2259_t.$2;
				int candidate_3 = t2259_t.$3;
				int candidate_4 = t2259_t.$4;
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
			List<SwimlaneEdge> t2260_l = visibleEdges;
			int t2261_n = t2260_l.length;
			for (int t2262_i = 0; t2262_i < t2261_n; t2262_i++) {
				SwimlaneEdge edge = t2260_l[t2262_i];
				{
					baseBendsByEdge[edge] = SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
				}
			}
			List<SwimlaneEdge> t2263_l = visibleEdges;
			int t2264_n = t2263_l.length;
			for (int t2265_i = 0; t2265_i < t2264_n; t2265_i++) {
				SwimlaneEdge edge = t2263_l[t2265_i];
				{
					baseLengthByEdge[edge] = pathLength(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge));
				}
			}
			Map<SwimlaneEdge, SwimlaneMaterializedGeometryCrossingPairOption> optionsByEdge = <SwimlaneEdge, SwimlaneMaterializedGeometryCrossingPairOption>{};
			List<List<SwimlaneEdge>> groups = pairSearchGroups(current);
			List<List<SwimlaneEdge>> t2266_l = groups;
			int t2267_n = t2266_l.length;
			for (int t2268_i = 0; t2268_i < t2267_n; t2268_i++) {
				List<SwimlaneEdge> group = t2266_l[t2268_i];
				{
					List<SwimlaneEdge> t2269_l = group;
					int t2270_n = t2269_l.length;
					for (int t2271_i = 0; t2271_i < t2270_n; t2271_i++) {
						SwimlaneEdge edge = t2269_l[t2271_i];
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
			List<List<SwimlaneEdge>> t2272_l = groups;
			int t2273_n = t2272_l.length;
			for (int t2274_i = 0; t2274_i < t2273_n; t2274_i++) {
				List<SwimlaneEdge> group = t2272_l[t2274_i];
				{
					Set<SwimlaneEdge> crossingEdgeSet = <SwimlaneEdge>{};
					List<SwimlaneEdge> t2275_l = group;
					int t2276_n = t2275_l.length;
					for (int t2277_i = 0; t2277_i < t2276_n; t2277_i++) {
						SwimlaneEdge edge = t2275_l[t2277_i];
						{
							if (current.edgeSet.contains(edge)) {
								crossingEdgeSet.add(edge);
							}
						}
					}
					List<SwimlaneMaterializedGeometryCrossingPairOption> options = <SwimlaneMaterializedGeometryCrossingPairOption>[];
					List<SwimlaneEdge> t2278_l = group;
					int t2279_n = t2278_l.length;
					for (int t2280_i = 0; t2280_i < t2279_n; t2280_i++) {
						SwimlaneEdge edge = t2278_l[t2280_i];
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
			List<SwimlaneEdge> t2281_l = current.edges;
			int t2282_n = t2281_l.length;
			for (int t2283_i = 0; t2283_i < t2282_n; t2283_i++) {
				SwimlaneEdge edge = t2281_l[t2283_i];
				{
					int currentEdgeBends = SwimlaneGeometry.countOrthogonalBends(dictionaryGet<SwimlaneEdge, List<SwimlanePoint>>(basePoints, edge), 0.001);
					int currentAffected = dictionaryGetValueOrDefault<SwimlaneEdge, int>(crossingsByEdge, edge, 0);
					List<SwimlaneMaterializedGeometryCrossingCandidate> t2284_l = candidatePathsFor(edge);
					int t2285_n = t2284_l.length;
					for (int t2286_i = 0; t2286_i < t2285_n; t2286_i++) {
						SwimlaneMaterializedGeometryCrossingCandidate candidate = t2284_l[t2286_i];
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
			List<(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int)> t2287_l = improving;
			int t2288_n = t2287_l.length;
			for (int t2289_i = 0; t2289_i < t2288_n; t2289_i++) {
				(SwimlaneEdge, SwimlaneMaterializedGeometryCrossingCandidate, int, int) t2290_e = t2287_l[t2289_i];
				SwimlaneEdge edge = t2290_e.$1;
				SwimlaneMaterializedGeometryCrossingCandidate candidate = t2290_e.$2;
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
		List<SwimlaneEdge> t2293_l = edges;
		int t2294_n = t2293_l.length;
		for (int t2295_i = 0; t2295_i < t2294_n; t2295_i++) {
			SwimlaneEdge edge = t2293_l[t2295_i];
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
		List<SwimlanePoint> t2296_l = points;
		int t2297_n = t2296_l.length;
		for (int t2298_i = 0; t2298_i < t2297_n; t2298_i++) {
			SwimlanePoint point = t2296_l[t2298_i];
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
			List<SwimlaneEdge> t2299_l = edges;
			int t2300_n = t2299_l.length;
			for (int t2301_i = 0; t2301_i < t2300_n; t2301_i++) {
				SwimlaneEdge edge = t2299_l[t2301_i];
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
					List<SwimlaneMaterializedGeometryTerminalLane> t2304_l = candidates;
					int t2305_n = t2304_l.length;
					for (int t2306_i = 0; t2306_i < t2305_n; t2306_i++) {
						SwimlaneMaterializedGeometryTerminalLane lane = t2304_l[t2306_i];
						{
							Float64List t2307_a = shifts;
							int t2308_o = 0;
							int t2309_n = shifts.length;
							for (int t2310_i = 0; t2310_i < t2309_n; t2310_i++) {
								double shift = t2307_a[t2308_o + t2310_i];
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
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2311_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2311_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2311_t.$2;
		bool candidateIsSafe(SwimlaneEdge edge, List<SwimlanePoint> candidate) {
			List<SwimlaneSegment> candidateSegments = SwimlaneMaterializedGeometry.segmentsFor(candidate);
			if (candidateSegments.length != (candidate.length - 1)) {
				return false;
			}
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneSegment> t2312_l = candidateSegments;
			int t2313_n = t2312_l.length;
			for (int t2314_i = 0; t2314_i < t2313_n; t2314_i++) {
				SwimlaneSegment segment = t2312_l[t2314_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2315_l = edges;
			int t2316_n = t2315_l.length;
			for (int t2317_i = 0; t2317_i < t2316_n; t2317_i++) {
				SwimlaneEdge other = t2315_l[t2317_i];
				{
					List<SwimlanePoint>? otherPoints = null;
					if (((identical(other, edge)) || other.isLayoutOnly) || (!(((otherPoints = other.points) != null) && (otherPoints!.length >= 2)))) {
						continue;
					}
					List<SwimlaneSegment> t2320_l = candidateSegments;
					int t2321_n = t2320_l.length;
					for (int t2322_i = 0; t2322_i < t2321_n; t2322_i++) {
						SwimlaneSegment candidateSegment = t2320_l[t2322_i];
						{
							List<SwimlaneSegment> t2323_l = SwimlaneMaterializedGeometry.segmentsFor(SwimlaneGeometry.dedupeConsecutivePoints(otherPoints!, 0.001));
							int t2324_n = t2323_l.length;
							for (int t2325_i = 0; t2325_i < t2324_n; t2325_i++) {
								SwimlaneSegment otherSegment = t2323_l[t2325_i];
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
			List<SwimlaneEdge> t2326_l = edges;
			int t2327_n = t2326_l.length;
			for (int t2328_i = 0; t2328_i < t2327_n; t2328_i++) {
				SwimlaneEdge edge = t2326_l[t2328_i];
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
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2329_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2329_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2329_t.$2;
		List<SwimlaneRectEntry> blockingRectsFor(SwimlaneEdge edge, SwimlaneSegment rail) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneRectEntry> blocking = <SwimlaneRectEntry>[];
			List<SwimlaneRectEntry> t2330_l = realNodeRects!;
			int t2331_n = t2330_l.length;
			for (int t2332_i = 0; t2332_i < t2331_n; t2332_i++) {
				SwimlaneRectEntry entry = t2330_l[t2332_i];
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
					List<SwimlaneSegment> t2333_l = firstSegments!;
					int t2334_n = t2333_l.length;
					for (int t2335_i = 0; t2335_i < t2334_n; t2335_i++) {
						SwimlaneSegment firstSegment = t2333_l[t2335_i];
						{
							List<SwimlaneSegment> t2336_l = secondSegments!;
							int t2337_n = t2336_l.length;
							for (int t2338_i = 0; t2338_i < t2337_n; t2338_i++) {
								SwimlaneSegment secondSegment = t2336_l[t2338_i];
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
			List<SwimlaneSegment> t2339_l = candidateSegments;
			int t2340_n = t2339_l.length;
			for (int t2341_i = 0; t2341_i < t2340_n; t2341_i++) {
				SwimlaneSegment segment = t2339_l[t2341_i];
				{
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, realNodeRects!, endpointIds, -2.0)) {
						return false;
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(segment.a, segment.b, labelRects!, <String>[], -2.0)) {
						return false;
					}
				}
			}
			List<SwimlaneEdge> t2342_l = visibleEdges;
			int t2343_n = t2342_l.length;
			for (int t2344_i = 0; t2344_i < t2343_n; t2344_i++) {
				SwimlaneEdge other = t2342_l[t2344_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2345_l = candidateSegments;
					int t2346_n = t2345_l.length;
					for (int t2347_i = 0; t2347_i < t2346_n; t2347_i++) {
						SwimlaneSegment candidateSegment = t2345_l[t2347_i];
						{
							List<SwimlaneSegment> t2348_l = SwimlaneMaterializedGeometry.segmentsFor(pointsFor(other, null, null));
							int t2349_n = t2348_l.length;
							for (int t2350_i = 0; t2350_i < t2349_n; t2350_i++) {
								SwimlaneSegment otherSegment = t2348_l[t2350_i];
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
			List<SwimlaneEdge> t2351_l = visibleEdges;
			int t2352_n = t2351_l.length;
			for (int t2353_i = 0; t2353_i < t2352_n; t2353_i++) {
				SwimlaneEdge edge = t2351_l[t2353_i];
				{
					List<SwimlanePoint> points = pointsFor(edge, null, null);
					SwimlaneSegment? t2354_p;
					if ((t2354_p = middleRail(points)) == null) {
						continue;
					}
					List<SwimlaneRectEntry> blockers = blockingRectsFor(edge, t2354_p!);
					if (blockers.length == 0) {
						continue;
					}
					(double, double) t2355_t = SwimlaneMaterializedGeometry.extent(blockers, t2354_p!.horizontal);
					double low = t2355_t.$1;
					double high = t2355_t.$2;
					Float64List coords = Float64List.fromList([low - 20.0, high + 20.0]);
					Float64List t2356_a = coords;
					int t2357_o = 0;
					int t2358_n = coords.length;
					for (int t2359_i = 0; t2359_i < t2358_n; t2359_i++) {
						double coord = t2356_a[t2357_o + t2359_i];
						{
							List<SwimlanePoint>? candidate = candidateByMovingRail(points, t2354_p!, coord);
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
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2360_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2360_t.$1;
		bool pathHasNodeHit(SwimlaneEdge edge, List<SwimlanePoint> path) {
			List<String> endpointIds = SwimlaneMaterializedGeometry.endpointIds(edge);
			List<SwimlaneSegment> t2361_l = SwimlaneMaterializedGeometry.segmentsFor(path);
			int t2362_n = t2361_l.length;
			for (int t2363_i = 0; t2363_i < t2362_n; t2363_i++) {
				SwimlaneSegment segment = t2361_l[t2363_i];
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
					List<SwimlaneSegment> t2364_l = firstSegments!;
					int t2365_n = t2364_l.length;
					for (int t2366_i = 0; t2366_i < t2365_n; t2366_i++) {
						SwimlaneSegment firstSegment = t2364_l[t2366_i];
						{
							List<SwimlaneSegment> t2367_l = secondSegments!;
							int t2368_n = t2367_l.length;
							for (int t2369_i = 0; t2369_i < t2368_n; t2369_i++) {
								SwimlaneSegment secondSegment = t2367_l[t2369_i];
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
			List<SwimlaneEdge> t2370_l = visibleEdges;
			int t2371_n = t2370_l.length;
			for (int t2372_i = 0; t2372_i < t2371_n; t2372_i++) {
				SwimlaneEdge edge = t2370_l[t2372_i];
				{
					sum += SwimlaneGeometry.countOrthogonalBends(replacementPointsFor(edge, replacements), 0.001);
				}
			}
			return sum;
		}
		bool pathHasSharedTrack(SwimlaneEdge edge, List<SwimlanePoint> path, Map<SwimlaneEdge, List<SwimlanePoint>> replacements) {
			List<SwimlaneEdge> t2373_l = visibleEdges;
			int t2374_n = t2373_l.length;
			for (int t2375_i = 0; t2375_i < t2374_n; t2375_i++) {
				SwimlaneEdge other = t2373_l[t2375_i];
				{
					if (identical(other, edge)) {
						continue;
					}
					List<SwimlaneSegment> t2376_l = SwimlaneMaterializedGeometry.segmentsFor(path);
					int t2377_n = t2376_l.length;
					for (int t2378_i = 0; t2378_i < t2377_n; t2378_i++) {
						SwimlaneSegment candidateSegment = t2376_l[t2378_i];
						{
							List<SwimlaneSegment> t2379_l = SwimlaneMaterializedGeometry.segmentsFor(replacementPointsFor(other, replacements));
							int t2380_n = t2379_l.length;
							for (int t2381_i = 0; t2381_i < t2380_n; t2381_i++) {
								SwimlaneSegment otherSegment = t2379_l[t2381_i];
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
			List<SwimlaneEdge> t2382_l = visibleEdges;
			int t2383_n = t2382_l.length;
			for (int t2384_i = 0; t2384_i < t2383_n; t2384_i++) {
				SwimlaneEdge edge = t2382_l[t2384_i];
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
			List<List<SwimlaneEdge>> t2385_l = edgesByDestination();
			int t2386_n = t2385_l.length;
			for (int t2387_i = 0; t2387_i < t2386_n; t2387_i++) {
				List<SwimlaneEdge> destinationEdges = t2385_l[t2387_i];
				{
					for (int i = 0; i < destinationEdges.length; i++) {
						for (int j = i + 1; j < destinationEdges.length; j++) {
							SwimlaneEdge first = destinationEdges[i];
							SwimlaneEdge second = destinationEdges[j];
							(SwimlanePoint, SwimlanePoint)? t2388_p;
							(SwimlanePoint, SwimlanePoint)? t2389_p = null;
							if (((t2388_p = terminalTailFor(first)) == null) || ((t2389_p = terminalTailFor(second)) == null)) {
								continue;
							}
							List<SwimlanePoint>? firstCandidate = candidateWithDestinationTail(first, t2389_p!);
							List<SwimlanePoint>? secondCandidate = candidateWithDestinationTail(second, t2388_p!);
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
