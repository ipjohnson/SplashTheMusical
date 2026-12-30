using SplashTheMusical.Layout.Cose;

namespace SplashTheMusical.Layout.Fcose;

/// <summary>
/// cose-base 2.2.0's <c>ConstraintHandler.handleConstraints</c>, <c>initConstraintVariables</c> and
/// <c>updateDisplacements</c> on the alignment and relative placement constraints, with
/// <c>RELAX_MOVEMENT_ON_CONSTRAINTS</c> on and no fixed nodes. The ids of alignments and of the dummy nodes that stand
/// for them, <c>"dummy" + i</c>, share one key space, as they share JavaScript's maps.
/// </summary>
internal sealed partial class FcoseLayout
{
	private sealed class HandledConstraints
	{
		public HandledConstraints(FcoseConstraints constraints, FcoseLayout layout)
		{
			// fcose's run drops an empty list of constraints.
			Vertical = constraints.Vertical.Count > 0 ? constraints.Vertical : null;
			Horizontal = constraints.Horizontal.Count > 0 ? constraints.Horizontal : null;
			Relative = constraints.Relative.Count > 0 ? [.. constraints.Relative] : null;
			for (var i = 0; i < layout._graph.Count; i++)
			{
				IdToNode[layout._graph.Nodes[i].Id] = layout._nodes[i];
			}
		}

		public IReadOnlyList<IReadOnlyList<string>>? Vertical { get; }

		public IReadOnlyList<IReadOnlyList<string>>? Horizontal { get; }

		/// <summary>The relative placements, whose missing gaps <c>handleConstraints</c> fills in.</summary>
		public FcoseRelativeConstraint[]? Relative { get; }

		public Dictionary<string, CoseNode> IdToNode { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, List<string>> DummyToNodeVertical { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, List<string>> DummyToNodeHorizontal { get; } = new(StringComparer.Ordinal);

		public List<string> NodesInRelativeHorizontal { get; } = [];

		public List<string> NodesInRelativeVertical { get; } = [];

		public Dictionary<string, List<(bool After, string Other, double Gap)>> RelativeHorizontal { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, List<(bool After, string Other, double Gap)>> RelativeVertical { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, double> TempPositionHorizontal { get; } = new(StringComparer.Ordinal);

		public Dictionary<string, double> TempPositionVertical { get; } = new(StringComparer.Ordinal);
	}

	private readonly struct Adjacent(string id, double gap, bool horizontal)
	{
		public string Id { get; init; } = id;

		public double Gap { get; } = gap;

		public bool Horizontal { get; } = horizontal;
	}

	private sealed class OrderedSet
	{
		private readonly HashSet<string> _set = new(StringComparer.Ordinal);

		public List<string> Items { get; } = [];

		public void Add(string item)
		{
			if (_set.Add(item))
			{
				Items.Add(item);
			}
		}

		public bool Contains(string item) => _set.Contains(item);
	}

	private void HandleConstraints(HandledConstraints constraints)
	{
		var nodeIndexes = new Dictionary<string, int>(StringComparer.Ordinal);
		var xCoords = new List<double>();
		var yCoords = new List<double>();
		var leaves = new List<CoseNode>();
		foreach (var node in _graphManager.AllNodes())
		{
			if (node.Child is null)
			{
				nodeIndexes[Id(node)] = xCoords.Count;
				xCoords.Add(node.CenterX);
				yCoords.Add(node.CenterY);
				leaves.Add(node);
			}
		}

		double Coordinate(List<double> coords, string id) => nodeIndexes.TryGetValue(id, out var index) ? coords[index] : double.NaN;

		if (constraints.Relative is { } relative)
		{
			for (var i = 0; i < relative.Length; i++)
			{
				var c = relative[i];
				if (double.IsNaN(c.Gap))
				{
					var first = constraints.IdToNode[c.First];
					var second = constraints.IdToNode[c.Second];
					var gapped = c with
					{
						Gap = c.Horizontal
							? _defaultEdgeLength + first.Width / 2 + second.Width / 2
							: _defaultEdgeLength + first.Height / 2 + second.Height / 2,
					};
					relative[i] = gapped;
				}
			}
		}

		// The dag of the relative placements.
		var dag = new OrderedDictionary<string, List<Adjacent>>(StringComparer.Ordinal);
		if (constraints.Relative is not null)
		{
			foreach (var c in constraints.Relative)
			{
				if (!dag.TryGetValue(c.First, out var list))
				{
					dag[c.First] = list = [];
				}

				list.Add(new Adjacent(c.Second, c.Gap, c.Horizontal));
				if (!dag.ContainsKey(c.Second))
				{
					dag[c.Second] = [];
				}
			}
		}

		if (_options.Randomize)
		{
			Transform(constraints, xCoords, yCoords, nodeIndexes);
		}

		// The alignments.
		if (constraints.Vertical is { } vertical)
		{
			foreach (var ids in vertical)
			{
				var set = Distinct(ids);
				var position = Average(set.Items, xCoords, nodeIndexes);
				foreach (var id in set.Items)
				{
					xCoords[nodeIndexes[id]] = position;
				}
			}
		}

		if (constraints.Horizontal is { } horizontal)
		{
			foreach (var ids in horizontal)
			{
				var set = Distinct(ids);
				var position = Average(set.Items, yCoords, nodeIndexes);
				foreach (var id in set.Items)
				{
					yCoords[nodeIndexes[id]] = position;
				}
			}
		}

		// The relative placements, on dags where each alignment is one dummy node.
		if (constraints.Relative is not null)
		{
			var nodeToDummyVertical = new Dictionary<string, string>(StringComparer.Ordinal);
			var nodeToDummyHorizontal = new Dictionary<string, string>(StringComparer.Ordinal);
			var dummyToNodeVertical = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var dummyToNodeHorizontal = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var dummyPositionsVertical = new Dictionary<string, double>(StringComparer.Ordinal);
			var dummyPositionsHorizontal = new Dictionary<string, double>(StringComparer.Ordinal);
			FillDummies(constraints.Vertical, nodeToDummyVertical, dummyToNodeVertical, dummyPositionsVertical, xCoords, nodeIndexes);
			FillDummies(constraints.Horizontal, nodeToDummyHorizontal, dummyToNodeHorizontal, dummyPositionsHorizontal, yCoords, nodeIndexes);

			var dagOnHorizontal = new OrderedDictionary<string, List<Adjacent>>(StringComparer.Ordinal);
			var dagOnVertical = new OrderedDictionary<string, List<Adjacent>>(StringComparer.Ordinal);
			foreach (var (nodeId, adjacents) in dag)
			{
				foreach (var adjacent in adjacents)
				{
					var (toDummy, target) = adjacent.Horizontal ? (nodeToDummyVertical, dagOnHorizontal) : (nodeToDummyHorizontal, dagOnVertical);
					var sourceId = toDummy.GetValueOrDefault(nodeId) ?? nodeId;
					var targetNode = adjacent;
					if (toDummy.TryGetValue(adjacent.Id, out var dummy))
					{
						targetNode = adjacent with { Id = dummy };
					}

					if (!target.TryGetValue(sourceId, out var list))
					{
						target[sourceId] = list = [];
					}

					list.Add(targetNode);
					if (!target.ContainsKey(targetNode.Id))
					{
						target[targetNode.Id] = [];
					}
				}
			}

			var positionsHorizontal = FindPositions(dagOnHorizontal, Sources(dagOnHorizontal), id => Coordinate(xCoords, id), dummyPositionsHorizontalOrVertical: dummyPositionsVertical, nodeIndexes);
			var positionsVertical = FindPositions(dagOnVertical, Sources(dagOnVertical), id => Coordinate(yCoords, id), dummyPositionsHorizontalOrVertical: dummyPositionsHorizontal, nodeIndexes);
			Apply(positionsHorizontal, dummyToNodeVertical, xCoords, nodeIndexes);
			Apply(positionsVertical, dummyToNodeHorizontal, yCoords, nodeIndexes);
		}

		foreach (var node in leaves)
		{
			var index = nodeIndexes[Id(node)];
			node.SetCenter(xCoords[index], yCoords[index]);
		}
	}

	private string Id(CoseNode node) => _graph.Nodes[node.Index].Id;

	private static OrderedSet Distinct(IReadOnlyList<string> ids)
	{
		var set = new OrderedSet();
		foreach (var id in ids)
		{
			set.Add(id);
		}

		return set;
	}

	private static double Average(List<string> ids, List<double> coords, Dictionary<string, int> nodeIndexes)
	{
		double sum = 0;
		foreach (var id in ids)
		{
			sum += coords[nodeIndexes[id]];
		}

		return sum / ids.Count;
	}

	private static void FillDummies(
		IReadOnlyList<IReadOnlyList<string>>? alignments,
		Dictionary<string, string> nodeToDummy,
		Dictionary<string, List<string>> dummyToNode,
		Dictionary<string, double> dummyPositions,
		List<double> coords,
		Dictionary<string, int> nodeIndexes)
	{
		if (alignments is null)
		{
			return;
		}

		for (var i = 0; i < alignments.Count; i++)
		{
			var dummy = "dummy" + i;
			var nodes = new List<string>();
			dummyToNode[dummy] = nodes;
			foreach (var id in alignments[i])
			{
				nodeToDummy[id] = dummy;
				nodes.Add(id);
			}

			dummyPositions[dummy] = coords[nodeIndexes[alignments[i][0]]];
		}
	}

	private static void Apply(OrderedDictionary<string, double> positions, Dictionary<string, List<string>> dummyToNode, List<double> coords, Dictionary<string, int> nodeIndexes)
	{
		foreach (var (key, position) in positions)
		{
			if (dummyToNode.TryGetValue(key, out var nodes))
			{
				foreach (var id in nodes)
				{
					coords[nodeIndexes[id]] = position;
				}
			}
			else if (nodeIndexes.TryGetValue(key, out var index))
			{
				coords[index] = position;
			}
		}
	}

	// The source nodes of each weakly connected component of a dag.
	private static List<List<string>> Sources(OrderedDictionary<string, List<Adjacent>> dag)
	{
		var undirected = new OrderedDictionary<string, List<string>>(StringComparer.Ordinal);
		var hasIncoming = new HashSet<string>(StringComparer.Ordinal);
		foreach (var key in dag.Keys)
		{
			undirected[key] = [];
		}

		foreach (var (key, adjacents) in dag)
		{
			foreach (var adjacent in adjacents)
			{
				undirected[key].Add(adjacent.Id);
				undirected[adjacent.Id].Add(key);
				hasIncoming.Add(adjacent.Id);
			}
		}

		var sources = new List<List<string>>();
		var visited = new HashSet<string>(StringComparer.Ordinal);
		var queue = new Queue<string>();
		foreach (var key in undirected.Keys)
		{
			if (!visited.Add(key))
			{
				continue;
			}

			var component = new List<string> { key };
			queue.Enqueue(key);
			while (queue.Count > 0)
			{
				foreach (var neighbor in undirected[queue.Dequeue()])
				{
					if (visited.Add(neighbor))
					{
						queue.Enqueue(neighbor);
						component.Add(neighbor);
					}
				}
			}

			sources.Add(component.FindAll(id => !hasIncoming.Contains(id)));
		}

		return sources;
	}

	// findAppropriatePositionForRelativePlacement in the enforcement phase, with an empty set of fixed nodes.
	private OrderedDictionary<string, double> FindPositions(
		OrderedDictionary<string, List<Adjacent>> graph,
		List<List<string>> componentSources,
		Func<string, double> coordinate,
		Dictionary<string, double> dummyPositionsHorizontalOrVertical,
		Dictionary<string, int> nodeIndexes)
	{
		double Before(string id) => nodeIndexes.ContainsKey(id) ? coordinate(id) : dummyPositionsHorizontalOrVertical.TryGetValue(id, out var p) ? p : double.NaN;

		var inDegrees = new OrderedDictionary<string, int>(StringComparer.Ordinal);
		foreach (var key in graph.Keys)
		{
			inDegrees[key] = 0;
		}

		foreach (var adjacents in graph.Values)
		{
			foreach (var adjacent in adjacents)
			{
				inDegrees[adjacent.Id]++;
			}
		}

		var positionMap = new OrderedDictionary<string, double>(StringComparer.Ordinal);
		var pastMap = new OrderedDictionary<string, OrderedSet>(StringComparer.Ordinal);
		var queue = new Queue<string>();
		foreach (var (key, degree) in inDegrees)
		{
			if (degree == 0)
			{
				queue.Enqueue(key);
			}
			else
			{
				positionMap[key] = double.NegativeInfinity;
			}

			var past = new OrderedSet();
			past.Add(key);
			pastMap[key] = past;
		}

		double Position(string id) => positionMap.TryGetValue(id, out var p) ? p : double.NaN;

		foreach (var component in componentSources)
		{
			double position = 0;
			foreach (var id in component)
			{
				position += Before(id);
			}

			position /= component.Count;
			foreach (var id in component)
			{
				positionMap[id] = position;
			}
		}

		while (queue.Count > 0)
		{
			_check.Tick();
			var current = queue.Dequeue();
			foreach (var neighbor in graph[current])
			{
				if (Position(neighbor.Id) < Position(current) + neighbor.Gap)
				{
					positionMap[neighbor.Id] = Position(current) + neighbor.Gap;
				}

				inDegrees[neighbor.Id]--;
				if (inDegrees[neighbor.Id] == 0)
				{
					queue.Enqueue(neighbor.Id);
				}

				var union = new OrderedSet();
				foreach (var id in pastMap[current].Items)
				{
					union.Add(id);
				}

				foreach (var id in pastMap[neighbor.Id].Items)
				{
					union.Add(id);
				}

				pastMap[neighbor.Id] = union;
			}
		}

		// Each group of sinks and their predecessors keeps the middle of its extent.
		var components = new List<OrderedSet>();
		foreach (var (key, past) in pastMap)
		{
			if (graph[key].Count != 0)
			{
				continue;
			}

			var existAt = -1;
			for (var i = 0; i < components.Count; i++)
			{
				if (components[i].Contains(past.Items[0]))
				{
					existAt = i;
				}
			}

			if (existAt < 0)
			{
				var component = new OrderedSet();
				foreach (var id in past.Items)
				{
					component.Add(id);
				}

				components.Add(component);
			}
			else
			{
				foreach (var id in past.Items)
				{
					components[existAt].Add(id);
				}
			}
		}

		foreach (var component in components)
		{
			var minBefore = double.PositiveInfinity;
			var minAfter = double.PositiveInfinity;
			var maxBefore = double.NegativeInfinity;
			var maxAfter = double.NegativeInfinity;
			foreach (var id in component.Items)
			{
				var posBefore = Before(id);
				var posAfter = Position(id);
				if (posBefore < minBefore)
				{
					minBefore = posBefore;
				}

				if (posBefore > maxBefore)
				{
					maxBefore = posBefore;
				}

				if (posAfter < minAfter)
				{
					minAfter = posAfter;
				}

				if (posAfter > maxAfter)
				{
					maxAfter = posAfter;
				}
			}

			var diff = (minBefore + maxBefore) / 2 - (minAfter + maxAfter) / 2;
			foreach (var id in component.Items)
			{
				positionMap[id] = Position(id) + diff;
			}
		}

		return positionMap;
	}

	// The Procrustes rotation or reflection of the spectral layout towards the alignments (Borg and Groenen, "Modern
	// Multidimensional Scaling", 20.2), and the reflection the relative placements vote for.
	private void Transform(HandledConstraints constraints, List<double> xCoords, List<double> yCoords, Dictionary<string, int> nodeIndexes)
	{
		var target = new List<double[]>();
		var source = new List<double[]>();
		var standardTransformation = false;
		if (constraints.Vertical is { } vertical)
		{
			foreach (var ids in vertical)
			{
				var xPos = Average(Distinct(ids).Items, xCoords, nodeIndexes);
				foreach (var id in ids)
				{
					var index = nodeIndexes[id];
					target.Add([xPos, yCoords[index]]);
					source.Add([xCoords[index], yCoords[index]]);
				}
			}

			standardTransformation = true;
		}

		if (constraints.Horizontal is { } horizontal)
		{
			foreach (var ids in horizontal)
			{
				var yPos = Average(Distinct(ids).Items, yCoords, nodeIndexes);
				foreach (var id in ids)
				{
					var index = nodeIndexes[id];
					target.Add([xCoords[index], yPos]);
					source.Add([xCoords[index], yCoords[index]]);
				}
			}

			standardTransformation = true;
		}

		if (!standardTransformation)
		{
			return;
		}

		var targetTranspose = FcoseMatrix.Transpose([.. target]);
		var sourceTranspose = FcoseMatrix.Transpose([.. source]);
		for (var i = 0; i < targetTranspose.Length; i++)
		{
			targetTranspose[i] = FcoseMatrix.MultGamma(targetTranspose[i]);
			sourceTranspose[i] = FcoseMatrix.MultGamma(sourceTranspose[i]);
		}

		var temp = FcoseMatrix.MultMat(targetTranspose, FcoseMatrix.Transpose(sourceTranspose));
		var svd = FcoseSvd.Decompose(temp, _check);
		var transformation = FcoseMatrix.MultMat(svd.V, FcoseMatrix.Transpose(svd.U));
		double[] column0 = [transformation[0][0], transformation[1][0]];
		double[] column1 = [transformation[0][1], transformation[1][1]];
		for (var i = 0; i < nodeIndexes.Count; i++)
		{
			double[] point = [xCoords[i], yCoords[i]];
			xCoords[i] = FcoseMatrix.DotProduct(point, column0);
			yCoords[i] = FcoseMatrix.DotProduct(point, column1);
		}

		if (constraints.Relative is { } relative)
		{
			Reflect(relative, xCoords, yCoords, nodeIndexes);
		}
	}

	// applyReflectionForRelativePlacement: reflects an axis when most relative placements on it are the wrong way round.
	private static void Reflect(FcoseRelativeConstraint[] relative, List<double> xCoords, List<double> yCoords, Dictionary<string, int> nodeIndexes)
	{
		int reflectOnY = 0, notReflectOnY = 0, reflectOnX = 0, notReflectOnX = 0;
		foreach (var c in relative)
		{
			var coords = c.Horizontal ? xCoords : yCoords;
			var wrongWay = coords[nodeIndexes[c.First]] - coords[nodeIndexes[c.Second]] >= 0;
			if (c.Horizontal)
			{
				_ = wrongWay ? reflectOnY++ : notReflectOnY++;
			}
			else
			{
				_ = wrongWay ? reflectOnX++ : notReflectOnX++;
			}
		}

		var flipX = reflectOnY > notReflectOnY;
		var flipY = reflectOnX > notReflectOnX;
		for (var i = 0; i < nodeIndexes.Count; i++)
		{
			if (flipX)
			{
				xCoords[i] = -1 * xCoords[i];
			}

			if (flipY)
			{
				yCoords[i] = -1 * yCoords[i];
			}
		}
	}

	// CoSELayout.initConstraintVariables for the relative placements.
	private void InitConstraintVariables(HandledConstraints constraints)
	{
		if (constraints.Relative is not { } relative)
		{
			return;
		}

		var nodeToDummyVertical = new Dictionary<string, string>(StringComparer.Ordinal);
		var nodeToDummyHorizontal = new Dictionary<string, string>(StringComparer.Ordinal);
		Dummies(constraints.Vertical, nodeToDummyVertical, constraints.DummyToNodeVertical);
		Dummies(constraints.Horizontal, nodeToDummyHorizontal, constraints.DummyToNodeHorizontal);

		foreach (var c in relative)
		{
			var (toDummy, dummyToNode, nodes, map, temp, horizontal) = c.Horizontal
				? (nodeToDummyVertical, constraints.DummyToNodeVertical, constraints.NodesInRelativeHorizontal, constraints.RelativeHorizontal, constraints.TempPositionHorizontal, true)
				: (nodeToDummyHorizontal, constraints.DummyToNodeHorizontal, constraints.NodesInRelativeVertical, constraints.RelativeVertical, constraints.TempPositionVertical, false);
			var first = toDummy.TryGetValue(c.First, out var firstDummy) ? firstDummy : c.First;
			var second = toDummy.TryGetValue(c.Second, out var secondDummy) ? secondDummy : c.Second;
			foreach (var id in (ReadOnlySpan<string>)[first, second])
			{
				if (map.ContainsKey(id))
				{
					continue;
				}

				nodes.Add(id);
				map[id] = [];
				var node = constraints.IdToNode[dummyToNode.TryGetValue(id, out var members) ? members[0] : id];
				temp[id] = horizontal ? node.CenterX : node.CenterY;
			}

			map[first].Add((true, second, c.Gap));
			map[second].Add((false, first, c.Gap));
		}
	}

	private static void Dummies(IReadOnlyList<IReadOnlyList<string>>? alignments, Dictionary<string, string> nodeToDummy, Dictionary<string, List<string>> dummyToNode)
	{
		if (alignments is null)
		{
			return;
		}

		for (var i = 0; i < alignments.Count; i++)
		{
			var dummy = "dummy" + i;
			var nodes = new List<string>();
			dummyToNode[dummy] = nodes;
			foreach (var id in alignments[i])
			{
				nodeToDummy[id] = dummy;
				nodes.Add(id);
			}
		}
	}

	// CoSELayout.updateDisplacements: each alignment moves by its mean, and each relative placement is kept by moving
	// its nodes in a random order that changes every 10 iterations.
	private void UpdateDisplacements(HandledConstraints constraints)
	{
		if (constraints.Vertical is { } vertical)
		{
			foreach (var ids in vertical)
			{
				double total = 0;
				foreach (var id in ids)
				{
					total += constraints.IdToNode[id].DisplacementX;
				}

				var average = total / ids.Count;
				foreach (var id in ids)
				{
					constraints.IdToNode[id].DisplacementX = average;
				}
			}
		}

		if (constraints.Horizontal is { } horizontal)
		{
			foreach (var ids in horizontal)
			{
				double total = 0;
				foreach (var id in ids)
				{
					total += constraints.IdToNode[id].DisplacementY;
				}

				var average = total / ids.Count;
				foreach (var id in ids)
				{
					constraints.IdToNode[id].DisplacementY = average;
				}
			}
		}

		if (constraints.Relative is null)
		{
			return;
		}

		if (_totalIterations % 10 == 0)
		{
			Shuffle(constraints.NodesInRelativeHorizontal);
			Shuffle(constraints.NodesInRelativeVertical);
		}

		Relax(constraints, constraints.NodesInRelativeHorizontal, constraints.DummyToNodeVertical, constraints.RelativeHorizontal, constraints.TempPositionHorizontal, true);
		Relax(constraints, constraints.NodesInRelativeVertical, constraints.DummyToNodeHorizontal, constraints.RelativeVertical, constraints.TempPositionVertical, false);
	}

	private static void Relax(
		HandledConstraints constraints,
		List<string> nodes,
		Dictionary<string, List<string>> dummyToNode,
		Dictionary<string, List<(bool After, string Other, double Gap)>> map,
		Dictionary<string, double> temp,
		bool horizontal)
	{
		foreach (var nodeId in nodes)
		{
			var members = dummyToNode.GetValueOrDefault(nodeId);
			var first = constraints.IdToNode[members is not null ? members[0] : nodeId];
			var displacement = horizontal ? first.DisplacementX : first.DisplacementY;
			foreach (var (after, other, gap) in map[nodeId])
			{
				if (after)
				{
					var diff = (temp[other] - temp[nodeId]) - displacement;
					if (diff < gap)
					{
						displacement -= gap - diff;
					}
				}
				else
				{
					var diff = (temp[nodeId] - temp[other]) + displacement;
					if (diff < gap)
					{
						displacement += gap - diff;
					}
				}
			}

			temp[nodeId] = temp[nodeId] + displacement;
			if (members is not null)
			{
				foreach (var id in members)
				{
					Set(constraints.IdToNode[id]);
				}
			}
			else
			{
				Set(constraints.IdToNode[nodeId]);
			}

			void Set(CoseNode node)
			{
				if (horizontal)
				{
					node.DisplacementX = displacement;
				}
				else
				{
					node.DisplacementY = displacement;
				}
			}
		}
	}

	// The shuffle of initConstraintVariables, which swaps only the last third of the list.
	private void Shuffle(List<string> list)
	{
		for (var i = list.Count - 1; i >= (2.0 * list.Count / 3); i--)
		{
			var j = (int)Math.Floor(_random() * (i + 1));
			(list[i], list[j]) = (list[j], list[i]);
		}
	}
}
