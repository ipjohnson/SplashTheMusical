// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class VennLayout {
	static const double Small = 1E-10;

	static VennSolution chart(List<VennArea> data, double width, double height, double padding, double Function() random, void Function()? check) {
		Set<String> toRemove = <String>{};
		List<VennArea> t2964_l = data;
		int t2965_n = t2964_l.length;
		for (int t2966_i = 0; t2966_i < t2965_n; t2966_i++) {
			VennArea datum = t2964_l[t2966_i];
			{
				if ((datum.size == 0.0) && (datum.sets.length == 1)) {
					toRemove.add(datum.sets[0]);
				}
			}
		}
		List<VennArea> kept = <VennArea>[];
		List<VennArea> t2967_l = data;
		int t2968_n = t2967_l.length;
		for (int t2969_i = 0; t2969_i < t2968_n; t2969_i++) {
			VennArea datum = t2967_l[t2969_i];
			{
				bool removed = false;
				List<String> t2970_l = datum.sets;
				int t2971_n = t2970_l.length;
				for (int t2972_i = 0; t2972_i < t2971_n; t2972_i++) {
					String set = t2970_l[t2972_i];
					{
						if (toRemove.contains(set)) {
							removed = true;
							break;
						}
					}
				}
				if (!removed) {
					kept.add(datum);
				}
			}
		}
		return (kept.length > 0) ? VennLayout.layout(kept, width, height, padding, random, check) : (VennSolution(JsObject<VennCircleState>(), JsObject<VennTextCentre>()));
	}

	static VennSolution layout(List<VennArea> data, double width, double height, double padding, double Function() random, void Function()? check) {
		JsObject<VennCircleState> solution = VennLayout.normalizeSolution(VennLayout.venn(data, random, check), 1.5707963267948966);
		JsObject<VennCircleState> circles = VennLayout.scaleSolution(solution, width, height, padding);
		return VennSolution(circles, VennLayout.computeTextCentres(circles, data, false, check));
	}

	static JsObject<VennCircleState> venn(List<VennArea> sets, double Function() random, void Function()? check) {
		List<VennArea> areas = VennLayout.addMissingAreas(sets, check);
		JsObject<VennCircleState> circles = VennLayout.bestInitialLayout(areas, random, check);
		List<String> keys = circles.keys;
		List<String?> setIds = List<String?>.filled(keys.length, null);
		for (int i = 0; i < setIds.length; i++) {
			setIds[i] = keys[i];
		}
		Float64List initial = Float64List(setIds.length * 2);
		JsObject<VennCircleState> current = JsObject<VennCircleState>();
		for (int i = 0; i < setIds.length; i++) {
			VennCircleState circle = circles.getItem(setIds[i]!);
			initial[2 * i] = circle.X;
			initial[(2 * i) + 1] = circle.Y;
			current.setItem(setIds[i]!, VennCircleState(setIds[i]!, 0.0, 0.0, circle.Radius));
		}
		(double, Float64List) t2973_t = Fmin.nelderMead((Float64List values) {
			if (check != null) {
				check!();
			}
			for (int i = 0; i < setIds.length; ++i) {
				VennCircleState circle = current.getItem(setIds[i]!);
				circle.X = values[2 * i];
				circle.Y = values[(2 * i) + 1];
			}
			return VennLayout.lossFunction(current, areas);
		}, initial, 500, 1E-06, 1E-05);
		Float64List? positions = t2973_t.$2;
		for (int i = 0; i < setIds.length; ++i) {
			circles.getItem(setIds[i]!).X = positions![2 * i];
			circles.getItem(setIds[i]!).Y = positions![(2 * i) + 1];
		}
		return circles;
	}

	static double distanceFromIntersectArea(double r1, double r2, double overlap) {
		if (((math.min(r1, r2) * math.min(r1, r2)) * 3.141592653589793) <= (overlap + 1E-10)) {
			return (r1 - r2).abs();
		}
		return Fmin.bisect((double distance) => CircleIntersection.circleOverlap(r1, r2, distance) - overlap, 0.0, r1 + r2);
	}

	static List<VennArea> addMissingAreas(List<VennArea> areas, void Function()? check) {
		List<VennArea> result = List.of(areas);
		List<String> ids = <String>[];
		Set<String> pairs = <String>{};
		List<VennArea> t2974_l = areas;
		int t2975_n = t2974_l.length;
		for (int t2976_i = 0; t2976_i < t2975_n; t2976_i++) {
			VennArea area = t2974_l[t2976_i];
			{
				if (area.sets.length == 1) {
					ids.add(area.sets[0]);
				} else if (area.sets.length == 2) {
					pairs.add(StringJoin.joinCharIEnumerable(59, area.sets));
					pairs.add("${area.sets[1]};${area.sets[0]}");
				}
			}
		}
		JsSort.sort<String>(ids, (String a, String b) => ((a == b) ? 0 : ((StringCompareOrdinal.compareOrdinalStringString(a, b) < 0) ? (-1) : 1)).toDouble());
		for (int i = 0; i < ids.length; ++i) {
			if (check != null) {
				check!();
			}
			for (int j = i + 1; j < ids.length; ++j) {
				if (!pairs.contains("${ids[i]};${ids[j]}")) {
					result.add(VennArea(<String>[ids[i], ids[j]], 0.0));
				}
			}
		}
		return result;
	}

	static (List<Float64List?>, List<Float64List?>) getDistanceMatrices(List<VennArea> areas, List<VennArea> sets, JsObject<int> setIds) {
		List<Float64List?> distances = VennLayout.zeros(sets.length, sets.length);
		List<Float64List?> constraints = VennLayout.zeros(sets.length, sets.length);
		List<VennArea> t2977_l = areas;
		int t2978_n = t2977_l.length;
		for (int t2979_i = 0; t2979_i < t2978_n; t2979_i++) {
			VennArea current = t2977_l[t2979_i];
			{
				if (current.sets.length != 2) {
					continue;
				}
				int left = setIds.getItem(current.sets[0]);
				int right = setIds.getItem(current.sets[1]);
				double r1 = math.sqrt(sets[left].size / 3.141592653589793);
				double r2 = math.sqrt(sets[right].size / 3.141592653589793);
				double distance = VennLayout.distanceFromIntersectArea(r1, r2, current.size);
				distances[left]![right] = distances[right]![left] = distance;
				int c = 0;
				if ((current.size + 1E-10) >= math.min(sets[left].size, sets[right].size)) {
					c = 1;
				} else if (current.size <= 1E-10) {
					c = -1;
				}
				constraints[left]![right] = constraints[right]![left] = c.toDouble();
			}
		}
		return (distances, constraints);
	}

	static List<Float64List?> zeros(int rows, int columns) {
		List<Float64List?> result = List<Float64List?>.filled(rows, null);
		for (int i = 0; i < rows; i++) {
			result[i] = Float64List(columns);
		}
		return result;
	}

	static double constrainedMdsGradient(Float64List x, Float64List fxprime, List<Float64List?> distances, List<Float64List?> constraints) {
		for (int i = 0; i < fxprime.length; ++i) {
			fxprime[i] = 0.0;
		}
		double loss = 0.0;
		for (int i = 0; i < distances.length; ++i) {
			double xi = x[2 * i];
			double yi = x[(2 * i) + 1];
			for (int j = i + 1; j < distances.length; ++j) {
				double xj = x[2 * j];
				double yj = x[(2 * j) + 1];
				double dij = distances[i]![j];
				double constraint = constraints[i]![j];
				double squaredDistance = ((xj - xi) * (xj - xi)) + ((yj - yi) * (yj - yi));
				double distance = math.sqrt(squaredDistance);
				double delta = squaredDistance - (dij * dij);
				if (((constraint > 0.0) && (distance <= dij)) || ((constraint < 0.0) && (distance >= dij))) {
					continue;
				}
				loss += (2.0 * delta) * delta;
				fxprime[2 * i] += (4.0 * delta) * (xi - xj);
				fxprime[(2 * i) + 1] += (4.0 * delta) * (yi - yj);
				fxprime[2 * j] += (4.0 * delta) * (xj - xi);
				fxprime[(2 * j) + 1] += (4.0 * delta) * (yj - yi);
			}
		}
		return loss;
	}

	static JsObject<VennCircleState> bestInitialLayout(List<VennArea> areas, double Function() random, void Function()? check) {
		JsObject<VennCircleState> initial = VennLayout.greedyLayout(areas, check);
		if (areas.length >= 8) {
			JsObject<VennCircleState> constrained = VennLayout.constrainedMdsLayout(areas, random, check);
			double constrainedLoss = VennLayout.lossFunction(constrained, areas);
			double greedyLoss = VennLayout.lossFunction(initial, areas);
			if ((constrainedLoss + 1E-08) < greedyLoss) {
				initial = constrained;
			}
		}
		return initial;
	}

	static JsObject<VennCircleState> constrainedMdsLayout(List<VennArea> areas, double Function() random, void Function()? check) {
		int Restarts = 10;
		List<VennArea> sets = <VennArea>[];
		JsObject<int> setIds = JsObject<int>();
		List<VennArea> t2980_l = areas;
		int t2981_n = t2980_l.length;
		for (int t2982_i = 0; t2982_i < t2981_n; t2982_i++) {
			VennArea area = t2980_l[t2982_i];
			{
				if (area.sets.length == 1) {
					setIds.setItem(area.sets[0], sets.length);
					sets.add(area);
				}
			}
		}
		(List<Float64List?>, List<Float64List?>) t2983_t = VennLayout.getDistanceMatrices(areas, sets, setIds);
		List<Float64List?>? distances = t2983_t.$1;
		List<Float64List?>? constraints = t2983_t.$2;
		Float64List rowNorms = Float64List(distances!.length);
		for (int i = 0; i < distances!.length; i++) {
			rowNorms[i] = Fmin.norm2(distances![i]!);
		}
		double norm = Fmin.norm2(rowNorms) / (distances!.length.toDouble());
		List<Float64List?> t2984_a = distances!;
		int t2985_o = 0;
		int t2986_n = distances!.length;
		for (int t2987_i = 0; t2987_i < t2986_n; t2987_i++) {
			Float64List row = t2984_a[t2985_o + t2987_i]!;
			{
				for (int j = 0; j < row.length; j++) {
					row[j] /= norm;
				}
			}
		}
		(double, Float64List)? best = null;
		for (int i = 0; i < 10; ++i) {
			Float64List initial = Float64List(distances!.length * 2);
			for (int k = 0; k < initial.length; k++) {
				initial[k] = random();
			}
			(double, Float64List) t2988_t = Fmin.conjugateGradient((Float64List x, Float64List fxprime) {
				if (check != null) {
					check!();
				}
				return VennLayout.constrainedMdsGradient(x, fxprime, distances!, constraints!);
			}, initial, 500);
			double current_1 = t2988_t.$1;
			Float64List current_2 = t2988_t.$2;
			if ((best == null) || (current_1 < best!.$1)) {
				best = (current_1, current_2);
			}
		}
		Float64List positions = best!.$2;
		JsObject<VennCircleState> circles = JsObject<VennCircleState>();
		for (int i = 0; i < sets.length; ++i) {
			String set = sets[i].sets[0];
			circles.setItem(set, VennCircleState(set, positions[2 * i] * norm, positions[(2 * i) + 1] * norm, math.sqrt(sets[i].size / 3.141592653589793)));
		}
		return circles;
	}

	static JsObject<VennCircleState> greedyLayout(List<VennArea> areas, void Function()? check) {
		JsObject<VennCircleState> circles = JsObject<VennCircleState>();
		JsObject<List<VennLayoutOverlap>> setOverlaps = JsObject<List<VennLayoutOverlap>>();
		List<VennArea> t2989_l = areas;
		int t2990_n = t2989_l.length;
		for (int t2991_i = 0; t2991_i < t2990_n; t2991_i++) {
			VennArea area = t2989_l[t2991_i];
			{
				if (area.sets.length == 1) {
					String set = area.sets[0];
					VennCircleState circle = VennCircleState(set, 10000000000.0, 10000000000.0, math.sqrt(area.size / 3.141592653589793));
					circle.Size = area.size;
					circles.setItem(set, circle);
					setOverlaps.setItem(set, <VennLayoutOverlap>[]);
				}
			}
		}
		List<VennArea> pairs = <VennArea>[];
		List<VennArea> t2992_l = areas;
		int t2993_n = t2992_l.length;
		for (int t2994_i = 0; t2994_i < t2993_n; t2994_i++) {
			VennArea area = t2992_l[t2994_i];
			{
				if (area.sets.length == 2) {
					pairs.add(area);
				}
			}
		}
		List<VennArea> t2995_l = pairs;
		int t2996_n = t2995_l.length;
		for (int t2997_i = 0; t2997_i < t2996_n; t2997_i++) {
			VennArea current = t2995_l[t2997_i];
			{
				double weight = 1.0;
				String left = current.sets[0];
				String right = current.sets[1];
				if ((current.size + 1E-10) >= math.min(VennLayout.get<VennCircleState>(circles, left).Size, VennLayout.get<VennCircleState>(circles, right).Size)) {
					weight = 0.0;
				}
				VennLayout.get<List<VennLayoutOverlap>>(setOverlaps, left).add(VennLayoutOverlap.ofStringDoubleDouble(right, current.size, weight));
				VennLayout.get<List<VennLayoutOverlap>>(setOverlaps, right).add(VennLayoutOverlap.ofStringDoubleDouble(left, current.size, weight));
			}
		}
		List<VennLayoutSetOverlap> mostOverlapped = <VennLayoutSetOverlap>[];
		List<String> t2998_l = setOverlaps.keys;
		int t2999_n = t2998_l.length;
		for (int t3000_i = 0; t3000_i < t2999_n; t3000_i++) {
			String set = t2998_l[t3000_i];
			{
				double size = 0.0;
				List<VennLayoutOverlap> t3001_l = setOverlaps.getItem(set);
				int t3002_n = t3001_l.length;
				for (int t3003_i = 0; t3003_i < t3002_n; t3003_i++) {
					VennLayoutOverlap overlap = t3001_l[t3003_i];
					{
						size += overlap.size * overlap.weight;
					}
				}
				mostOverlapped.add(VennLayoutSetOverlap.ofStringDouble(set, size));
			}
		}
		JsSort.sort<VennLayoutSetOverlap>(mostOverlapped, (VennLayoutSetOverlap a, VennLayoutSetOverlap b) => b.size - a.size);
		if (mostOverlapped.length == 0) {
			throw VennException("Cannot read properties of undefined (reading 'set')");
		}
		JsObject<bool> positioned = JsObject<bool>();
		void positionSet(double x, double y, String index) {
			circles.getItem(index).X = x;
			circles.getItem(index).Y = y;
			positioned.setItem(index, true);
		}
		positionSet(0.0, 0.0, mostOverlapped[0].set);
		List<(double, double)> points = <(double, double)>[];
		for (int i = 1; i < mostOverlapped.length; ++i) {
			String setIndex = mostOverlapped[i].set;
			List<VennLayoutOverlap> overlap = <VennLayoutOverlap>[];
			List<VennLayoutOverlap> t3004_l = setOverlaps.getItem(setIndex);
			int t3005_n = t3004_l.length;
			for (int t3006_i = 0; t3006_i < t3005_n; t3006_i++) {
				VennLayoutOverlap o = t3004_l[t3006_i];
				{
					if (positioned.in_(o.set)) {
						overlap.add(o);
					}
				}
			}
			VennCircleState set = circles.getItem(setIndex);
			JsSort.sort<VennLayoutOverlap>(overlap, (VennLayoutOverlap a, VennLayoutOverlap b) => b.size - a.size);
			if (overlap.length == 0) {
				throw VennException("ERROR: missing pairwise overlap information");
			}
			points.clear();
			for (int j = 0; j < overlap.length; ++j) {
				VennCircleState p1 = VennLayout.get<VennCircleState>(circles, overlap[j].set);
				double d1 = VennLayout.distanceFromIntersectArea(set.Radius, p1.Radius, overlap[j].size);
				points.add((p1.X + d1, p1.Y));
				points.add((p1.X - d1, p1.Y));
				points.add((p1.X, p1.Y + d1));
				points.add((p1.X, p1.Y - d1));
				for (int k = j + 1; k < overlap.length; ++k) {
					VennCircleState p2 = VennLayout.get<VennCircleState>(circles, overlap[k].set);
					double d2 = VennLayout.distanceFromIntersectArea(set.Radius, p2.Radius, overlap[k].size);
					(double, double, double, double)? t3007_p;
					if ((t3007_p = CircleIntersection.circleCircleIntersection(p1.X, p1.Y, d1, p2.X, p2.Y, d2)) != null) {
						points.add((t3007_p!.$1, t3007_p!.$2));
						points.add((t3007_p!.$3, t3007_p!.$4));
					}
				}
			}
			double bestLoss = 1E+50;
			(double, double) t3008_t = points[0];
			double bestPoint_1 = t3008_t.$1;
			double bestPoint_2 = t3008_t.$2;
			List<(double, double)> t3009_l = points;
			int t3010_n = t3009_l.length;
			for (int t3011_i = 0; t3011_i < t3010_n; t3011_i++) {
				(double, double) t3012_e = t3009_l[t3011_i];
				double point_1 = t3012_e.$1;
				double point_2 = t3012_e.$2;
				{
					if (check != null) {
						check!();
					}
					set.X = point_1;
					set.Y = point_2;
					double localLoss = VennLayout.lossFunction(circles, pairs);
					if (localLoss < bestLoss) {
						bestLoss = localLoss;
						double t3013_d = point_1;
						double t3014_d = point_2;
						bestPoint_1 = t3013_d;
						bestPoint_2 = t3014_d;
					}
				}
			}
			positionSet(bestPoint_1, bestPoint_2, setIndex);
		}
		return circles;
	}

	static double lossFunction(JsObject<VennCircleState> circles, List<VennArea> overlaps) {
		double output = 0.0;
		List<VennCircleState>? members = null;
		List<VennArea> t3015_l = overlaps;
		int t3016_n = t3015_l.length;
		for (int t3017_i = 0; t3017_i < t3016_n; t3017_i++) {
			VennArea area = t3015_l[t3017_i];
			{
				if (area.sets.length == 1) {
					continue;
				}
				double overlap;
				if (area.sets.length == 2) {
					VennCircleState left = VennLayout.get<VennCircleState>(circles, area.sets[0]);
					VennCircleState right = VennLayout.get<VennCircleState>(circles, area.sets[1]);
					overlap = CircleIntersection.circleOverlap(left.Radius, right.Radius, CircleIntersection.distanceVennCircleStateVennCircleState(left, right));
				} else {
					members = members ?? (<VennCircleState>[]);
					members!.clear();
					List<String> t3018_l = area.sets;
					int t3019_n = t3018_l.length;
					for (int t3020_i = 0; t3020_i < t3019_n; t3020_i++) {
						String set = t3018_l[t3020_i];
						{
							members!.add(VennLayout.get<VennCircleState>(circles, set));
						}
					}
					overlap = CircleIntersection.intersectionArea(members!, null);
				}
				output += (overlap - area.size) * (overlap - area.size);
			}
		}
		return output;
	}

	static void orientateCircles(List<VennCircleState> circles, double orientation) {
		JsSort.sort<VennCircleState>(circles, (VennCircleState a, VennCircleState b) => b.Radius - a.Radius);
		if (circles.length > 0) {
			double largestX = circles[0].X;
			double largestY = circles[0].Y;
			List<VennCircleState> t3021_l = circles;
			int t3022_n = t3021_l.length;
			for (int t3023_i = 0; t3023_i < t3022_n; t3023_i++) {
				VennCircleState circle = t3021_l[t3023_i];
				{
					circle.X -= largestX;
					circle.Y -= largestY;
				}
			}
		}
		if (circles.length == 2) {
			double dist = CircleIntersection.distanceVennCircleStateVennCircleState(circles[0], circles[1]);
			if (dist < (circles[1].Radius - circles[0].Radius).abs()) {
				circles[1].X = ((circles[0].X + circles[0].Radius) - circles[1].Radius) - 1E-10;
				circles[1].Y = circles[0].Y;
			}
		}
		if (circles.length > 1) {
			double rotation = JsMath.atan2(circles[1].X, circles[1].Y) - orientation;
			double c = JsMath.cos(rotation);
			double s = JsMath.sin(rotation);
			List<VennCircleState> t3024_l = circles;
			int t3025_n = t3024_l.length;
			for (int t3026_i = 0; t3026_i < t3025_n; t3026_i++) {
				VennCircleState circle = t3024_l[t3026_i];
				{
					double x = circle.X;
					double y = circle.Y;
					circle.X = (c * x) - (s * y);
					circle.Y = (s * x) + (c * y);
				}
			}
		}
		if (circles.length > 2) {
			double angle = JsMath.atan2(circles[2].X, circles[2].Y) - orientation;
			while (angle < 0.0) {
				angle += 6.283185307179586;
			}
			while (angle > 6.283185307179586) {
				angle -= 6.283185307179586;
			}
			if (angle > 3.141592653589793) {
				double slope = circles[1].Y / (1E-10 + circles[1].X);
				List<VennCircleState> t3027_l = circles;
				int t3028_n = t3027_l.length;
				for (int t3029_i = 0; t3029_i < t3028_n; t3029_i++) {
					VennCircleState circle = t3027_l[t3029_i];
					{
						double d = (circle.X + (slope * circle.Y)) / (1.0 + (slope * slope));
						circle.X = (2.0 * d) - circle.X;
						circle.Y = ((2.0 * d) * slope) - circle.Y;
					}
				}
			}
		}
	}

	static List<VennLayoutCluster> disjointCluster(List<VennCircleState> circles) {
		Int32List parent = Int32List(circles.length);
		int find(int circle) {
			if (parent[circle] != circle) {
				parent[circle] = find(parent[circle]);
			}
			return parent[circle];
		}
		for (int i = 0; i < parent.length; i++) {
			parent[i] = i;
		}
		for (int i = 0; i < circles.length; ++i) {
			for (int j = i + 1; j < circles.length; ++j) {
				double maxDistance = circles[i].Radius + circles[j].Radius;
				if ((CircleIntersection.distanceVennCircleStateVennCircleState(circles[i], circles[j]) + 1E-10) < maxDistance) {
					parent[find(j)] = find(i);
				}
			}
		}
		List<VennLayoutCluster> clusters = <VennLayoutCluster>[];
		Map<String, VennLayoutCluster> byRoot = <String, VennLayoutCluster>{};
		for (int i = 0; i < circles.length; ++i) {
			String setId = circles[find(i)].SetId;
			List<VennLayoutCluster?> cluster = List<VennLayoutCluster?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, VennLayoutCluster>(byRoot, setId, cluster, null))) {
				cluster[0] = VennLayoutCluster();
				dictionaryAdd(byRoot, setId, cluster[0]!);
				clusters.add(cluster[0]!);
			}
			cluster[0]!.Circles.add(circles[i]);
		}
		return clusters;
	}

	static VennLayoutBounds getBoundingBox(List<VennCircleState> circles) {
		double xMax = double.negativeInfinity;
		double xMin = double.infinity;
		double yMax = double.negativeInfinity;
		double yMin = double.infinity;
		List<VennCircleState> t3030_l = circles;
		int t3031_n = t3030_l.length;
		for (int t3032_i = 0; t3032_i < t3031_n; t3032_i++) {
			VennCircleState c = t3030_l[t3032_i];
			{
				xMax = math.max(xMax, c.X + c.Radius);
			}
		}
		List<VennCircleState> t3033_l = circles;
		int t3034_n = t3033_l.length;
		for (int t3035_i = 0; t3035_i < t3034_n; t3035_i++) {
			VennCircleState c = t3033_l[t3035_i];
			{
				xMin = math.min(xMin, c.X - c.Radius);
			}
		}
		List<VennCircleState> t3036_l = circles;
		int t3037_n = t3036_l.length;
		for (int t3038_i = 0; t3038_i < t3037_n; t3038_i++) {
			VennCircleState c = t3036_l[t3038_i];
			{
				yMax = math.max(yMax, c.Y + c.Radius);
			}
		}
		List<VennCircleState> t3039_l = circles;
		int t3040_n = t3039_l.length;
		for (int t3041_i = 0; t3041_i < t3040_n; t3041_i++) {
			VennCircleState c = t3039_l[t3041_i];
			{
				yMin = math.min(yMin, c.Y - c.Radius);
			}
		}
		return VennLayoutBounds.ofDoubleDoubleDoubleDouble(xMin, xMax, yMin, yMax);
	}

	static JsObject<VennCircleState> normalizeSolution(JsObject<VennCircleState> solution, double orientation) {
		List<VennCircleState> all = <VennCircleState>[];
		List<String> t3042_l = solution.keys;
		int t3043_n = t3042_l.length;
		for (int t3044_i = 0; t3044_i < t3043_n; t3044_i++) {
			String key = t3042_l[t3044_i];
			{
				VennCircleState circle = solution.getItem(key);
				circle.SetId = key;
				all.add(circle.copy());
			}
		}
		List<VennLayoutCluster> clusters = VennLayout.disjointCluster(all);
		VennLayoutCluster? at(int index) => (index < clusters.length) ? clusters[index] : null;
		List<VennLayoutCluster> t3045_l = clusters;
		int t3046_n = t3045_l.length;
		for (int t3047_i = 0; t3047_i < t3046_n; t3047_i++) {
			VennLayoutCluster cluster = t3045_l[t3047_i];
			{
				VennLayout.orientateCircles(cluster.Circles, orientation);
				VennLayoutBounds bounds = VennLayout.getBoundingBox(cluster.Circles);
				cluster.Size = (bounds.xMax - bounds.xMin) * (bounds.yMax - bounds.yMin);
				cluster.Bounds = bounds;
			}
		}
		JsSort.sort<VennLayoutCluster>(clusters, (VennLayoutCluster a, VennLayoutCluster b) => b.Size - a.Size);
		if (clusters.length == 0) {
			throw VennException("Cannot read properties of undefined (reading 'bounds')");
		}
		List<VennCircleState> circles = clusters[0].Circles;
		VennLayoutBounds returnBounds = clusters[0].Bounds;
		double spacing = (returnBounds.xMax - returnBounds.xMin) / 50.0;
		void addCluster(VennLayoutCluster? cluster, bool right, bool bottom) {
			if (cluster == null) {
				return;
			}
			VennLayoutBounds bounds = cluster!.Bounds;
			double xOffset;
			double yOffset;
			if (right) {
				xOffset = (returnBounds.xMax - bounds.xMin) + spacing;
			} else {
				xOffset = returnBounds.xMax - bounds.xMax;
				double centreing = ((bounds.xMax - bounds.xMin) / 2.0) - ((returnBounds.xMax - returnBounds.xMin) / 2.0);
				if (centreing < 0.0) {
					xOffset += centreing;
				}
			}
			if (bottom) {
				yOffset = (returnBounds.yMax - bounds.yMin) + spacing;
			} else {
				yOffset = returnBounds.yMax - bounds.yMax;
				double centreing = ((bounds.yMax - bounds.yMin) / 2.0) - ((returnBounds.yMax - returnBounds.yMin) / 2.0);
				if (centreing < 0.0) {
					yOffset += centreing;
				}
			}
			List<VennCircleState> t3048_l = cluster!.Circles;
			int t3049_n = t3048_l.length;
			for (int t3050_i = 0; t3050_i < t3049_n; t3050_i++) {
				VennCircleState c = t3048_l[t3050_i];
				{
					c.X += xOffset;
					c.Y += yOffset;
					circles.add(c);
				}
			}
		}
		int index = 1;
		while (index < clusters.length) {
			addCluster(at(index), true, false);
			addCluster(at(index + 1), false, true);
			addCluster(at(index + 2), true, true);
			index += 3;
			returnBounds = VennLayout.getBoundingBox(circles);
		}
		return VennLayout.toObjectNotation(circles);
	}

	static JsObject<VennCircleState> scaleSolution(JsObject<VennCircleState> solution, double width, double height, double padding) {
		List<VennCircleState> circles = <VennCircleState>[];
		List<String> t3051_l = solution.keys;
		int t3052_n = t3051_l.length;
		for (int t3053_i = 0; t3053_i < t3052_n; t3053_i++) {
			String key = t3051_l[t3053_i];
			{
				VennCircleState circle = solution.getItem(key);
				circle.SetId = key;
				circles.add(circle);
			}
		}
		width -= 2.0 * padding;
		height -= 2.0 * padding;
		VennLayoutBounds bounds = VennLayout.getBoundingBox(circles);
		if ((bounds.xMax == bounds.xMin) || (bounds.yMax == bounds.yMin)) {
			return solution;
		}
		double xScaling = width / (bounds.xMax - bounds.xMin);
		double yScaling = height / (bounds.yMax - bounds.yMin);
		double scaling = math.min(yScaling, xScaling);
		double xOffset = (width - ((bounds.xMax - bounds.xMin) * scaling)) / 2.0;
		double yOffset = (height - ((bounds.yMax - bounds.yMin) * scaling)) / 2.0;
		List<VennCircleState> scaled = <VennCircleState>[];
		List<VennCircleState> t3054_l = circles;
		int t3055_n = t3054_l.length;
		for (int t3056_i = 0; t3056_i < t3055_n; t3056_i++) {
			VennCircleState circle = t3054_l[t3056_i];
			{
				scaled.add(VennCircleState(circle.SetId, (padding + xOffset) + ((circle.X - bounds.xMin) * scaling), (padding + yOffset) + ((circle.Y - bounds.yMin) * scaling), scaling * circle.Radius));
			}
		}
		return VennLayout.toObjectNotation(scaled);
	}

	static JsObject<VennCircleState> toObjectNotation(List<VennCircleState> circles) {
		JsObject<VennCircleState> result = JsObject<VennCircleState>();
		List<VennCircleState> t3057_l = circles;
		int t3058_n = t3057_l.length;
		for (int t3059_i = 0; t3059_i < t3058_n; t3059_i++) {
			VennCircleState circle = t3057_l[t3059_i];
			{
				result.setItem(circle.SetId, circle);
			}
		}
		return result;
	}

	static double circleMargin(double x, double y, List<VennCircleState> interior, List<VennCircleState> exterior) {
		double margin = interior[0].Radius - CircleIntersection.distanceDoubleDoubleDoubleDouble(interior[0].X, interior[0].Y, x, y);
		for (int i = 1; i < interior.length; ++i) {
			double m = interior[i].Radius - CircleIntersection.distanceDoubleDoubleDoubleDouble(interior[i].X, interior[i].Y, x, y);
			if (m <= margin) {
				margin = m;
			}
		}
		for (int i = 0; i < exterior.length; ++i) {
			double m = CircleIntersection.distanceDoubleDoubleDoubleDouble(exterior[i].X, exterior[i].Y, x, y) - exterior[i].Radius;
			if (m <= margin) {
				margin = m;
			}
		}
		return margin;
	}

	static VennTextCentre computeTextCentre(List<VennCircleState> interior, List<VennCircleState> exterior, bool symmetricalTextCentre, void Function()? check) {
		List<(double, double)> points = <(double, double)>[];
		List<VennCircleState> t3060_l = interior;
		int t3061_n = t3060_l.length;
		for (int t3062_i = 0; t3062_i < t3061_n; t3062_i++) {
			VennCircleState c = t3060_l[t3062_i];
			{
				points.add((c.X, c.Y));
				points.add((c.X + (c.Radius / 2.0), c.Y));
				points.add((c.X - (c.Radius / 2.0), c.Y));
				points.add((c.X, c.Y + (c.Radius / 2.0)));
				points.add((c.X, c.Y - (c.Radius / 2.0)));
			}
		}
		(double, double) t3063_t = points[0];
		double initial_1 = t3063_t.$1;
		double initial_2 = t3063_t.$2;
		double margin = VennLayout.circleMargin(points[0].$1, points[0].$2, interior, exterior);
		for (int i = 1; i < points.length; ++i) {
			double m = VennLayout.circleMargin(points[i].$1, points[i].$2, interior, exterior);
			if (m >= margin) {
				(double, double) t3064_t = points[i];
				initial_1 = t3064_t.$1;
				initial_2 = t3064_t.$2;
				margin = m;
			}
		}
		(double, Float64List) t3065_t = Fmin.nelderMead((Float64List p) {
			if (check != null) {
				check!();
			}
			return (-1.0) * VennLayout.circleMargin(p[0], p[1], interior, exterior);
		}, Float64List.fromList([initial_1, initial_2]), 500, 1E-10, 1E-10);
		Float64List? solution = t3065_t.$2;
		double x = symmetricalTextCentre ? 0.0 : solution![0];
		double y = solution![1];
		bool valid = true;
		List<VennCircleState> t3066_l = interior;
		int t3067_n = t3066_l.length;
		for (int t3068_i = 0; t3068_i < t3067_n; t3068_i++) {
			VennCircleState i = t3066_l[t3068_i];
			{
				if (CircleIntersection.distanceDoubleDoubleDoubleDouble(x, y, i.X, i.Y) > i.Radius) {
					valid = false;
					break;
				}
			}
		}
		List<VennCircleState> t3069_l = exterior;
		int t3070_n = t3069_l.length;
		for (int t3071_i = 0; t3071_i < t3070_n; t3071_i++) {
			VennCircleState e = t3069_l[t3071_i];
			{
				if (CircleIntersection.distanceDoubleDoubleDoubleDouble(x, y, e.X, e.Y) < e.Radius) {
					valid = false;
					break;
				}
			}
		}
		if (valid) {
			return VennTextCentre.ofDoubleDoubleBool(x, y, false);
		}
		if (interior.length == 1) {
			return VennTextCentre.ofDoubleDoubleBool(interior[0].X, interior[0].Y, false);
		}
		List<VennArc> arcs = <VennArc>[];
		CircleIntersection.intersectionArea(interior, arcs);
		if (arcs.length == 0) {
			return VennTextCentre.ofDoubleDoubleBool(0.0, -1000.0, true);
		}
		if (arcs.length == 1) {
			return VennTextCentre.ofDoubleDoubleBool(arcs[0].circle.X, arcs[0].circle.Y, false);
		}
		if (exterior.length > 0) {
			return VennLayout.computeTextCentre(interior, <VennCircleState>[], false, check);
		}
		double centerX = 0.0;
		double centerY = 0.0;
		List<VennArc> t3072_l = arcs;
		int t3073_n = t3072_l.length;
		for (int t3074_i = 0; t3074_i < t3073_n; t3074_i++) {
			VennArc arc = t3072_l[t3074_i];
			{
				centerX += arc.p1X;
				centerY += arc.p1Y;
			}
		}
		return VennTextCentre.ofDoubleDoubleBool(centerX / (arcs.length.toDouble()), centerY / (arcs.length.toDouble()), false);
	}

	static JsObject<List<String>> getOverlappingCircles(JsObject<VennCircleState> circles) {
		JsObject<List<String>> result = JsObject<List<String>>();
		List<String> ids = circles.keys;
		List<String> t3075_l = ids;
		int t3076_n = t3075_l.length;
		for (int t3077_i = 0; t3077_i < t3076_n; t3077_i++) {
			String id = t3075_l[t3077_i];
			{
				result.setItem(id, <String>[]);
			}
		}
		for (int i = 0; i < ids.length; i++) {
			String ci = ids[i];
			VennCircleState a = circles.getItem(ci);
			for (int j = i + 1; j < ids.length; ++j) {
				String cj = ids[j];
				VennCircleState b = circles.getItem(cj);
				double d = CircleIntersection.distanceVennCircleStateVennCircleState(a, b);
				if ((d + b.Radius) <= (a.Radius + 1E-10)) {
					result.getItem(cj).add(ci);
				} else if ((d + a.Radius) <= (b.Radius + 1E-10)) {
					result.getItem(ci).add(cj);
				}
			}
		}
		return result;
	}

	static JsObject<VennTextCentre> computeTextCentres(JsObject<VennCircleState> circles, List<VennArea> areas, bool symmetricalTextCentre, void Function()? check) {
		JsObject<VennTextCentre> result = JsObject<VennTextCentre>();
		JsObject<List<String>> overlapped = VennLayout.getOverlappingCircles(circles);
		for (int i = 0; i < areas.length; ++i) {
			if (check != null) {
				check!();
			}
			List<String> area = areas[i].sets;
			JsObject<bool> areaIds = JsObject<bool>();
			JsObject<bool> exclude = JsObject<bool>();
			List<String> t3078_l = area;
			int t3079_n = t3078_l.length;
			for (int t3080_i = 0; t3080_i < t3079_n; t3080_i++) {
				String set = t3078_l[t3080_i];
				{
					areaIds.setItem(set, true);
					List<String> t3081_l = VennLayout.get<List<String>>(overlapped, set);
					int t3082_n = t3081_l.length;
					for (int t3083_i = 0; t3083_i < t3082_n; t3083_i++) {
						String overlap = t3081_l[t3083_i];
						{
							exclude.setItem(overlap, true);
						}
					}
				}
			}
			List<VennCircleState> interior = <VennCircleState>[];
			List<VennCircleState> exterior = <VennCircleState>[];
			List<String> t3084_l = circles.keys;
			int t3085_n = t3084_l.length;
			for (int t3086_i = 0; t3086_i < t3085_n; t3086_i++) {
				String setId = t3084_l[t3086_i];
				{
					if (areaIds.in_(setId)) {
						interior.add(circles.getItem(setId));
					} else if (!exclude.in_(setId)) {
						exterior.add(circles.getItem(setId));
					}
				}
			}
			result.setItem(StringJoin.joinCharIEnumerable(44, area), VennLayout.computeTextCentre(interior, exterior, symmetricalTextCentre, check));
		}
		return result;
	}

	static T get<T>(JsObject<T> values, String key) {
		List<T?> value = List<T?>.filled(1, null);
		return values.tryGetValue(key, value) ? (value[0] as T) : (throw VennException("Cannot read properties of undefined, the set ${key}"));
	}
}
