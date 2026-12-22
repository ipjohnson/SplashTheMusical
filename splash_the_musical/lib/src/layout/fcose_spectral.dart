// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class FcoseSpectral {
	static const int MaxIterations = 100000;

	static double Function()? mermaidRandom(double seed) {
		if (seed == 0.0) {
			return null;
		}
		int state = FcoseSpectral.toUint32(seed);
		return () {
			{
				state = (state + 1831565813).toUnsigned(32);
				int t = state;
				t = ((t ^ (t >> 15)) * (t | 1)).toUnsigned(32);
				t = t ^ ((t + (((t ^ (t >> 7)) * (t | 61)).toUnsigned(32))).toUnsigned(32));
				return ((t ^ (t >> 14)).toDouble()) / 4294967296.0;
			}
		};
	}

	static FcoseSpectralResult run(FcoseGraph graph, FcoseSpectralOptions options, double Function() random, LayoutCheck? check) {
		FcoseNode nodeFn(String id) {
			Int32List at = Int32List(1);
			return (dictionaryTryGetValue<String, int>(graph.indexOf, id, at, 0)) ? graph.nodes[at[0]] : (throw FcoseException("Cannot read properties of undefined (reading 'x')"));
		}
		check = check ?? LayoutCheck.none;
		if (graph.count == 0) {
			throw ArgumentError("ArgumentException: fcose runs the spectral layout only on a graph with nodes.");
		}
		List<(String, List<int>)> dummies = <(String, List<int>)>[];
		List<int> all = <int>[];
		for (int i = 0; i < graph.count; i++) {
			all.add(i);
		}
		FcoseSpectral.connectComponents(graph, FcoseSpectral.topMostNodes(graph, all), dummies, check!);
		for (int i = 0; i < graph.count; i++) {
			if (graph.isParent(i)) {
				FcoseSpectral.connectComponents(graph, FcoseSpectral.topMostNodes(graph, graph.descendants(i)), dummies, check!);
			}
		}
		List<String> keys = <String>[];
		Map<String, int> nodeIndexes = <String, int>{};
		void set(String key, int value) {
			if (!nodeIndexes.containsKey(key)) {
				keys.add(key);
			}
			nodeIndexes[key] = value;
		}
		int get(String key) {
			Int32List value = Int32List(1);
			return (dictionaryTryGetValue<String, int>(nodeIndexes, key, value, 0)) ? value[0] : (-1);
		}
		int index = 0;
		for (int i = 0; i < graph.count; i++) {
			if (!graph.isParent(i)) {
				set(graph.nodes[i].id, index++);
			}
		}
		List<(String, List<int>)> t1111_l = dummies;
		int t1112_n = t1111_l.length;
		for (int t1113_i = 0; t1113_i < t1112_n; t1113_i++) {
			(String, List<int>) t1114_e = t1111_l[t1113_i];
			String key = t1114_e.$1;
			{
				set(key!, index++);
			}
		}
		List<List<String>?> neighborhood = List<List<String>?>.filled(keys.length, null);
		void push(int at, String id) {
			if ((at < 0) || (at >= neighborhood.length)) {
				throw FcoseException("Cannot read properties of undefined (reading 'push')");
			}
			neighborhood[at]!.add(id);
		}
		for (int i = 0; i < keys.length; i++) {
			neighborhood[i] = <String>[];
		}
		Map<int, int> parentChildMap = <int, int>{};
		for (int i = 0; i < graph.count; i++) {
			if (!graph.isParent(i)) {
				continue;
			}
			Int32List children = graph.children(i);
			while (!FcoseSpectral.hasLeaf(graph, children)) {
				children = graph.children(children[0]);
			}
			int representative = -1;
			Int32List t1115_a = children;
			int t1116_o = 0;
			int t1117_n = children.length;
			for (int t1118_i = 0; t1118_i < t1117_n; t1118_i++) {
				int child = t1115_a[t1116_o + t1118_i];
				{
					if ((!graph.isParent(child)) && ((representative < 0) || (graph.degree(child) < graph.degree(representative)))) {
						representative = child;
					}
				}
			}
			parentChildMap[i] = representative;
		}
		for (int i = 0; i < graph.count; i++) {
			check!.tick();
			int eleIndex = get(graph.isParent(i) ? graph.nodes[dictionaryGet<int, int>(parentChildMap, i)].id : graph.nodes[i].id);
			Int32List t1119_a = graph.neighbors(i);
			int t1120_o = 0;
			int t1121_n = t1119_a.length;
			for (int t1122_i = 0; t1122_i < t1121_n; t1122_i++) {
				int neighbor = t1119_a[t1120_o + t1122_i];
				{
					push(eleIndex, graph.nodes[graph.isParent(neighbor) ? (dictionaryGet<int, int>(parentChildMap, neighbor)) : neighbor].id);
				}
			}
		}
		List<(String, List<int>)> t1123_l = dummies;
		int t1124_n = t1123_l.length;
		for (int t1125_i = 0; t1125_i < t1124_n; t1125_i++) {
			(String, List<int>) t1126_e = t1123_l[t1125_i];
			String key = t1126_e.$1;
			List<int> nodes = t1126_e.$2;
			{
				int eleIndex = get(key!);
				List<int> t1127_l = nodes!;
				int t1128_n = t1127_l.length;
				for (int t1129_i = 0; t1129_i < t1128_n; t1129_i++) {
					int node = t1127_l[t1129_i];
					{
						String disconnectedId = graph.nodes[graph.isParent(node) ? (dictionaryGet<int, int>(parentChildMap, node)) : node].id;
						push(eleIndex, disconnectedId);
						push(get(disconnectedId), key!);
					}
				}
			}
		}
		int nodeSize = keys.length;
		Float64List x = Float64List(nodeSize);
		Float64List y = Float64List(nodeSize);
		if (nodeSize > 2) {
			List<Int32List?> neighbors = List<Int32List?>.filled(nodeSize, null);
			for (int i = 0; i < nodeSize; i++) {
				List<String>? ids = neighborhood[i];
				Int32List row = Int32List(ids!.length);
				for (int j = 0; j < ids!.length; j++) {
					Int32List at = Int32List(1);
					row[j] = ((dictionaryTryGetValue<String, int>(nodeIndexes, ids![j], at, 0)) && (at[0] < nodeSize)) ? at[0] : (-1);
				}
				neighbors[i] = row;
			}
			(Float64List, Float64List) t1130_t = FcoseSpectral.spectral(neighbors, options, random, check!);
			Float64List? xs = t1130_t.$1;
			Float64List? ys = t1130_t.$2;
			for (int i = 0; i < nodeSize; i++) {
				int at = dictionaryGet<String, int>(nodeIndexes, keys[i]);
				(double, double) t1131_t = (at < nodeSize) ? (xs![at], ys![at]) : (double.nan, double.nan);
				x[i] = t1131_t.$1;
				y[i] = t1131_t.$2;
			}
		} else {
			FcoseNode first = nodeFn(keys[0]);
			x[0] = first.x;
			y[0] = first.y;
			if (nodeSize == 2) {
				FcoseNode second = nodeFn(keys[1]);
				x[1] = ((first.x + (first.outerWidth / 2.0)) + (second.outerWidth / 2.0)) + options.idealEdgeLength;
				y[1] = first.y;
			}
		}
		return FcoseSpectralResult(keys, x, y);
	}

	static List<int> topMostNodes(FcoseGraph graph, List<int> nodes) {
		Set<String> ids = <String>{};
		List<int> t1132_l = nodes;
		int t1133_n = t1132_l.length;
		for (int t1134_i = 0; t1134_i < t1133_n; t1134_i++) {
			int node = t1132_l[t1134_i];
			{
				ids.add(graph.nodes[node].id);
			}
		}
		List<int> roots = <int>[];
		List<int> t1135_l = nodes;
		int t1136_n = t1135_l.length;
		for (int t1137_i = 0; t1137_i < t1136_n; t1137_i++) {
			int node = t1135_l[t1137_i];
			{
				bool root = true;
				for (int parent = graph.parents[node]; parent >= 0; parent = graph.parents[parent]) {
					String id = graph.nodes[parent].id;
					if (ids.contains(id) || JsKeys.isInherited(id)) {
						root = false;
						break;
					}
				}
				if (root) {
					roots.add(node);
				}
			}
		}
		return roots;
	}

	static bool hasLeaf(FcoseGraph graph, Int32List nodes) {
		Int32List t1138_a = nodes;
		int t1139_o = 0;
		int t1140_n = nodes.length;
		for (int t1141_i = 0; t1141_i < t1140_n; t1141_i++) {
			int node = t1138_a[t1139_o + t1141_i];
			{
				if (!graph.isParent(node)) {
					return true;
				}
			}
		}
		return false;
	}

	static void connectComponents(FcoseGraph graph, List<int> topMostNodes, List<(String, List<int>)> dummies, LayoutCheck check) {
		Queue<int> queue = Queue<int>();
		List<bool> visited = List<bool>.filled(graph.count, false);
		void visit(int topMost) {
			queue.enqueue(topMost);
			visited[topMost] = true;
			List<int> t1142_l = graph.descendants(topMost);
			int t1143_n = t1142_l.length;
			for (int t1144_i = 0; t1144_i < t1143_n; t1144_i++) {
				int node = t1142_l[t1144_i];
				{
					queue.enqueue(node);
					visited[node] = true;
				}
			}
		}
		List<bool> top = List<bool>.filled(graph.count, false);
		List<int> t1145_l = topMostNodes;
		int t1146_n = t1145_l.length;
		for (int t1147_i = 0; t1147_i < t1146_n; t1147_i++) {
			int node = t1145_l[t1147_i];
			{
				top[node] = true;
			}
		}
		List<int> visitedTopMostNodes = <int>[];
		List<int> nodesConnectedToDummy = <int>[];
		bool isConnected = false;
		int count = 1;
		do {
			if (topMostNodes.length == 0) {
				throw FcoseException("Cannot read properties of undefined (reading 'descendants')");
			}
			int currentNode = topMostNodes[0];
			visitedTopMostNodes.add(currentNode);
			visit(currentNode);
			while (queue.count != 0) {
				check.tick();
				int node = queue.dequeue();
				Int32List t1148_a = graph.neighbors(node);
				int t1149_o = 0;
				int t1150_n = t1148_a.length;
				for (int t1151_i = 0; t1151_i < t1150_n; t1151_i++) {
					int neighbor = t1148_a[t1149_o + t1151_i];
					{
						int currentNeighbor = neighbor;
						while ((currentNeighbor >= 0) && (!top[currentNeighbor])) {
							currentNeighbor = graph.parents[currentNeighbor];
						}
						if ((currentNeighbor >= 0) && (!visited[currentNeighbor])) {
							visitedTopMostNodes.add(currentNeighbor);
							visit(currentNeighbor);
						}
					}
				}
			}
			if (visitedTopMostNodes.length == topMostNodes.length) {
				isConnected = true;
			}
			if ((!isConnected) || (count > 1)) {
				int minDegreeNode = visitedTopMostNodes[0];
				List<int> t1152_l = visitedTopMostNodes;
				int t1153_n = t1152_l.length;
				for (int t1154_i = 0; t1154_i < t1153_n; t1154_i++) {
					int node = t1152_l[t1154_i];
					{
						if (graph.degree(node) < graph.degree(minDegreeNode)) {
							minDegreeNode = node;
						}
					}
				}
				nodesConnectedToDummy.add(minDegreeNode);
				List<int> t1155_l = visitedTopMostNodes;
				int t1156_n = t1155_l.length;
				for (int t1157_i = 0; t1157_i < t1156_n; t1157_i++) {
					int node = t1155_l[t1157_i];
					{
						top[node] = false;
					}
				}
				List<int> stillTop = <int>[];
				List<int> t1158_l = topMostNodes;
				int t1159_n = t1158_l.length;
				for (int t1160_i = 0; t1160_i < t1159_n; t1160_i++) {
					int n = t1158_l[t1160_i];
					{
						if (top[n]) {
							stillTop.add(n);
						}
					}
				}
				topMostNodes = stillTop;
				visitedTopMostNodes.clear();
				count++;
			}
		} while (!isConnected);
		if (nodesConnectedToDummy.length > 0) {
			dummies.add(("dummy${dummies.length + 1}", nodesConnectedToDummy));
		}
	}

	static (Float64List, Float64List) spectral(List<Int32List?> neighbors, FcoseSpectralOptions options, double Function() random, LayoutCheck check) {
		void converging(int passes) {
			check.tick();
			if (passes > 100000) {
				throw FcoseException("The power iteration does not converge in 100000 passes.");
			}
		}
		int nodeSize = neighbors.length;
		int sampleSize = (nodeSize < options.sampleSize) ? nodeSize : options.sampleSize;
		double nodeSeparation = options.nodeSeparation;
		List<Float64List?> c = List<Float64List?>.filled(nodeSize, null);
		for (int i = 0; i < nodeSize; i++) {
			c[i] = Float64List(sampleSize);
			c[i]!.fillRange(0, c[i]!.length, double.nan);
		}
		Int32List samplesColumn = Int32List(sampleSize);
		Float64List minDistancesColumn = Float64List(nodeSize);
		Float64List distance = Float64List(nodeSize);
		Int32List path = Int32List(nodeSize);
		int bfs(int pivot, int index, bool samplingMethod) {
			int front = 0;
			int back = 0;
			double maxDist = 0.0;
			int maxInd = 1;
			distance.fillRange(0, distance.length, 100000000.0);
			path[back] = pivot;
			distance[pivot] = 0.0;
			while (back >= front) {
				check.tick();
				int current = path[front++];
				Int32List t1161_a = neighbors[current]!;
				int t1162_o = 0;
				int t1163_n = neighbors[current]!.length;
				for (int t1164_i = 0; t1164_i < t1163_n; t1164_i++) {
					int temp = t1161_a[t1162_o + t1164_i];
					{
						if ((temp >= 0) && (distance[temp] == 100000000.0)) {
							distance[temp] = distance[current] + 1.0;
							path[++back] = temp;
						}
					}
				}
				c[current]![index] = distance[current] * nodeSeparation;
			}
			if (samplingMethod) {
				for (int i = 0; i < nodeSize; i++) {
					if (c[i]![index] < minDistancesColumn[i]) {
						minDistancesColumn[i] = c[i]![index];
					}
				}
				for (int i = 0; i < nodeSize; i++) {
					if (minDistancesColumn[i] > maxDist) {
						maxDist = minDistancesColumn[i];
						maxInd = i;
					}
				}
			}
			return maxInd;
		}
		if (!options.greedySampling) {
			int count = 0;
			while (count < sampleSize) {
				check.tick();
				int sample = (random() * (nodeSize.toDouble())).floorToDouble().toInt();
				if (ArrayIndexOf.indexOfIntArrayIntIntInt(samplesColumn, sample, 0, count) < 0) {
					samplesColumn[count++] = sample;
				}
			}
			for (int i = 0; i < sampleSize; i++) {
				bfs(samplesColumn[i], i, false);
			}
		} else {
			int sample = (random() * (nodeSize.toDouble())).floorToDouble().toInt();
			minDistancesColumn.fillRange(0, minDistancesColumn.length, 100000000.0);
			for (int i = 0; i < sampleSize; i++) {
				samplesColumn[i] = sample;
				sample = bfs(sample, i, true);
			}
		}
		for (int i = 0; i < nodeSize; i++) {
			for (int j = 0; j < sampleSize; j++) {
				c[i]![j] *= c[i]![j];
			}
		}
		List<Float64List?> phi = List<Float64List?>.filled(sampleSize, null);
		for (int i = 0; i < sampleSize; i++) {
			phi[i] = Float64List(sampleSize);
			for (int j = 0; j < sampleSize; j++) {
				phi[i]![j] = c[samplesColumn[j]]![i];
			}
		}
		FcoseSvdResult svd = FcoseSvd.decompose(phi, check);
		Float64List aQ = svd.s;
		double maxS = (aQ[0] * aQ[0]) * aQ[0];
		List<Float64List?> aSig = List<Float64List?>.filled(sampleSize, null);
		for (int i = 0; i < sampleSize; i++) {
			aSig[i] = Float64List(sampleSize);
			aSig[i]![i] = aQ[i] / ((aQ[i] * aQ[i]) + (maxS / (aQ[i] * aQ[i])));
		}
		List<Float64List?> inv = FcoseMatrix.multMat(FcoseMatrix.multMat(svd.v, aSig), FcoseMatrix.transpose(svd.u));
		Float64List y1 = Float64List(nodeSize);
		Float64List y2 = Float64List(nodeSize);
		for (int i = 0; i < nodeSize; i++) {
			y1[i] = random();
			y2[i] = random();
		}
		y1 = FcoseMatrix.normalize(y1);
		y2 = FcoseMatrix.normalize(y2);
		Float64List v1 = Float64List(nodeSize);
		double theta1 = 0.0;
		double previous = 1E-09;
		for (int passes = 1; ; passes++) {
			converging(passes);
			v1.setRange(0, nodeSize, y1, 0);
			y1 = FcoseMatrix.multGamma(FcoseMatrix.multL(FcoseMatrix.multGamma(v1), c, inv));
			theta1 = FcoseMatrix.dotProduct(v1, y1);
			y1 = FcoseMatrix.normalize(y1);
			double current = FcoseMatrix.dotProduct(v1, y1);
			double temp = (current / previous).abs();
			if ((temp <= (1.0 + options.piTol)) && (temp >= 1.0)) {
				break;
			}
			previous = current;
		}
		v1.setRange(0, nodeSize, y1, 0);
		Float64List v2 = Float64List(nodeSize);
		double theta2 = 0.0;
		previous = 1E-09;
		for (int passes = 1; ; passes++) {
			converging(passes);
			v2.setRange(0, nodeSize, y2, 0);
			v2 = FcoseMatrix.minusOp(v2, FcoseMatrix.multCons(v1, FcoseMatrix.dotProduct(v1, v2)));
			y2 = FcoseMatrix.multGamma(FcoseMatrix.multL(FcoseMatrix.multGamma(v2), c, inv));
			theta2 = FcoseMatrix.dotProduct(v2, y2);
			y2 = FcoseMatrix.normalize(y2);
			double current = FcoseMatrix.dotProduct(v2, y2);
			double temp = (current / previous).abs();
			if ((temp <= (1.0 + options.piTol)) && (temp >= 1.0)) {
				break;
			}
			previous = current;
		}
		v2.setRange(0, nodeSize, y2, 0);
		return (FcoseMatrix.multCons(v1, math.sqrt(theta1.abs())), FcoseMatrix.multCons(v2, math.sqrt(theta2.abs())));
	}

	static int toUint32(double value) {
		if (value.isNaN || value.isInfinite) {
			return 0;
		}
		double m = value.truncateToDouble().remainder(4294967296.0);
		return ((m < 0.0) ? (m + 4294967296.0) : m).toInt();
	}
}
