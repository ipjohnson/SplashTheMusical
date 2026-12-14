namespace SplashTheMusical.Layout.Fcose;

/// <summary>The options of fcose's spectral layout, at fcose's defaults.</summary>
internal sealed class FcoseSpectralOptions
{
	/// <summary>The number of nodes whose distances to every node the layout samples, <c>sampleSize</c>.</summary>
	public int SampleSize { get; init; } = 25;

	/// <summary>The length a graph distance of one edge stands for, <c>nodeSeparation</c>.</summary>
	public double NodeSeparation { get; init; } = 75;

	/// <summary>The tolerance of the power iteration, <c>piTol</c>.</summary>
	public double PiTol { get; init; } = 0.0000001;

	/// <summary>
	/// <c>samplingType</c>: <c>true</c> picks each sample as the node farthest from the samples before it, and
	/// <c>false</c> picks them at random.
	/// </summary>
	public bool GreedySampling { get; init; } = true;

	/// <summary>
	/// What a graph of two nodes adds to the gap between them. fcose adds <c>options.idealEdgeLength</c>, which fcose's
	/// default and mermaid's renderer both give as a function, so the sum is a string that cose's arithmetic reads as
	/// NaN. NaN is that value.
	/// </summary>
	public double IdealEdgeLength { get; init; } = double.NaN;

	/// <summary>The options mermaid's architecture renderer gives fcose, which set only <c>nodeSeparation</c> of these.</summary>
	public static FcoseSpectralOptions Mermaid(double nodeSeparation) => new() { NodeSeparation = nodeSeparation };
}

/// <summary>
/// The spectral layout's positions: the ids of fcose's <c>nodeIndexes</c> in its order, the nodes that are not
/// compound parents and then its dummy nodes, with the x and y of each.
/// </summary>
internal sealed record FcoseSpectralResult(IReadOnlyList<string> Ids, double[] X, double[] Y);

/// <summary>
/// <c>spectralLayout</c> of cytoscape-fcose 2.2.0, the start fcose gives cose when <c>randomize</c> is true, on the whole
/// graph, as fcose runs it when the <c>layoutUtilities</c> extension that packs components is not registered, which
/// mermaid does not register. It connects the graph's components through dummy nodes, samples graph distances from
/// greedily chosen nodes, and takes the two leading eigenvectors of the double-centred distances by power iteration
/// (Civril, Magdon-Ismail and Bocek-Rivele, "SSDE: Fast Graph Drawing Using Sampled Spectral Distance Embedding").
/// The arithmetic keeps the JavaScript's order, so the result matches fcose's to the last bit, and the caller gives
/// <c>Math.random</c> as <c>random</c>.
/// </summary>
internal static class FcoseSpectral
{
	/// <summary>
	/// The passes of each power iteration before <see cref="Run"/> gives up. fcose has no limit, and loops forever
	/// when the iteration does not settle.
	/// </summary>
	public const int MaxIterations = 100_000;

	private const double Infinity = 100000000;
	private const double Small = 0.000000001;

	/// <summary>
	/// The keys a plain object has through <c>Object.prototype</c>. fcose's <c>getTopMostNodes</c> finds a node's
	/// ancestors in a plain object, so an ancestor with one of these ids counts as one of the nodes.
	/// </summary>
	private static readonly HashSet<string> Inherited = new(StringComparer.Ordinal)
	{
		"constructor", "hasOwnProperty", "isPrototypeOf", "propertyIsEnumerable", "toLocaleString", "toString",
		"valueOf", "__defineGetter__", "__defineSetter__", "__lookupGetter__", "__lookupSetter__", "__proto__",
	};

	/// <summary>
	/// The <c>Math.random</c> mermaid's architecture renderer sets around fcose's run with <c>withSeededRandom</c>:
	/// mulberry32 from the seed's <c>seed &gt;&gt;&gt; 0</c>, or <c>null</c> for a seed of 0, which leaves
	/// <c>Math.random</c> unseeded.
	/// </summary>
	public static Func<double>? MermaidRandom(double seed)
	{
		if (seed == 0)
		{
			return null;
		}

		var state = ToUint32(seed);
		return () =>
		{
			unchecked
			{
				state += 1831565813;
				var t = state;
				t = (t ^ (t >> 15)) * (t | 1);
				t ^= t + ((t ^ (t >> 7)) * (t | 61));
				return (t ^ (t >> 14)) / 4294967296.0;
			}
		};
	}

	public static FcoseSpectralResult Run(FcoseGraph graph, FcoseSpectralOptions options, Func<double> random, LayoutCheck? check = null)
	{
		check ??= LayoutCheck.None;
		if (graph.Count == 0)
		{
			throw new ArgumentException("fcose runs the spectral layout only on a graph with nodes.", nameof(graph));
		}

		var dummies = new List<(string Key, List<int> Nodes)>();
		var all = new List<int>(graph.Count);
		for (var i = 0; i < graph.Count; i++)
		{
			all.Add(i);
		}

		ConnectComponents(graph, TopMostNodes(graph, all), dummies, check);
		for (var i = 0; i < graph.Count; i++)
		{
			if (graph.IsParent(i))
			{
				ConnectComponents(graph, TopMostNodes(graph, graph.Descendants(i)), dummies, check);
			}
		}

		// nodeIndexes, a Map: a key set again keeps its place and takes the new index.
		var keys = new List<string>();
		var nodeIndexes = new Dictionary<string, int>(StringComparer.Ordinal);
		var index = 0;
		for (var i = 0; i < graph.Count; i++)
		{
			if (!graph.IsParent(i))
			{
				Set(graph.Nodes[i].Id, index++);
			}
		}

		foreach (var (key, _) in dummies)
		{
			Set(key, index++);
		}

		var neighborhood = new List<string>[keys.Count];
		for (var i = 0; i < keys.Count; i++)
		{
			neighborhood[i] = [];
		}

		// The representative of each compound node: its leaf child with the fewest edges, or the first child's when every
		// child is a compound node.
		var parentChildMap = new Dictionary<int, int>();
		for (var i = 0; i < graph.Count; i++)
		{
			if (!graph.IsParent(i))
			{
				continue;
			}

			var children = graph.Children(i);
			while (!HasLeaf(graph, children))
			{
				children = graph.Children(children[0]);
			}

			var representative = -1;
			foreach (var child in children)
			{
				if (!graph.IsParent(child) && (representative < 0 || graph.Degree(child) < graph.Degree(representative)))
				{
					representative = child;
				}
			}

			parentChildMap[i] = representative;
		}

		for (var i = 0; i < graph.Count; i++)
		{
			check.Tick();
			var eleIndex = Get(graph.IsParent(i) ? graph.Nodes[parentChildMap[i]].Id : graph.Nodes[i].Id);
			foreach (var neighbor in graph.Neighbors(i))
			{
				Push(eleIndex, graph.Nodes[graph.IsParent(neighbor) ? parentChildMap[neighbor] : neighbor].Id);
			}
		}

		foreach (var (key, nodes) in dummies)
		{
			var eleIndex = Get(key);
			foreach (var node in nodes)
			{
				var disconnectedId = graph.Nodes[graph.IsParent(node) ? parentChildMap[node] : node].Id;
				Push(eleIndex, disconnectedId);
				Push(Get(disconnectedId), key);
			}
		}

		var nodeSize = keys.Count;
		var x = new double[nodeSize];
		var y = new double[nodeSize];
		if (nodeSize > 2)
		{
			var neighbors = new int[nodeSize][];
			for (var i = 0; i < nodeSize; i++)
			{
				var ids = neighborhood[i];
				var row = new int[ids.Count];
				for (var j = 0; j < ids.Count; j++)
				{
					row[j] = nodeIndexes.TryGetValue(ids[j], out var at) && at < nodeSize ? at : -1;
				}

				neighbors[i] = row;
			}

			var (xs, ys) = Spectral(neighbors, options, random, check);
			for (var i = 0; i < nodeSize; i++)
			{
				var at = nodeIndexes[keys[i]];
				(x[i], y[i]) = at < nodeSize ? (xs[at], ys[at]) : (double.NaN, double.NaN);
			}
		}
		else
		{
			var first = Node(keys[0]);
			x[0] = first.X;
			y[0] = first.Y;
			if (nodeSize == 2)
			{
				var second = Node(keys[1]);
				x[1] = first.X + first.OuterWidth / 2 + second.OuterWidth / 2 + options.IdealEdgeLength;
				y[1] = first.Y;
			}
		}

		return new FcoseSpectralResult(keys, x, y);

		void Set(string key, int value)
		{
			if (!nodeIndexes.ContainsKey(key))
			{
				keys.Add(key);
			}

			nodeIndexes[key] = value;
		}

		int Get(string key) => nodeIndexes.TryGetValue(key, out var value) ? value : -1;

		void Push(int at, string id)
		{
			if (at < 0 || at >= neighborhood.Length)
			{
				throw new FcoseException("Cannot read properties of undefined (reading 'push')");
			}

			neighborhood[at].Add(id);
		}

		FcoseNode Node(string id) =>
			graph.IndexOf.TryGetValue(id, out var at)
				? graph.Nodes[at]
				: throw new FcoseException("Cannot read properties of undefined (reading 'x')");
	}

	/// <summary>
	/// <c>getTopMostNodes</c>: the nodes no ancestor of which is among them, where an ancestor whose id is a key of
	/// <c>Object.prototype</c> always is.
	/// </summary>
	private static List<int> TopMostNodes(FcoseGraph graph, List<int> nodes)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			ids.Add(graph.Nodes[node].Id);
		}

		var roots = new List<int>();
		foreach (var node in nodes)
		{
			var root = true;
			for (var parent = graph.Parents[node]; parent >= 0; parent = graph.Parents[parent])
			{
				var id = graph.Nodes[parent].Id;
				if (ids.Contains(id) || Inherited.Contains(id))
				{
					root = false;
					break;
				}
			}

			if (root)
			{
				roots.Add(node);
			}
		}

		return roots;
	}

	private static bool HasLeaf(FcoseGraph graph, int[] nodes)
	{
		foreach (var node in nodes)
		{
			if (!graph.IsParent(node))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// <c>connectComponents</c> with a <c>dummyNodes</c> map: walks the components of the top-most nodes, and when there
	/// are two or more adds a dummy node joined to the node with the fewest edges of each.
	/// </summary>
	private static void ConnectComponents(FcoseGraph graph, List<int> topMostNodes, List<(string Key, List<int> Nodes)> dummies, LayoutCheck check)
	{
		var queue = new Queue<int>();
		var visited = new bool[graph.Count];
		var top = new bool[graph.Count];
		foreach (var node in topMostNodes)
		{
			top[node] = true;
		}

		var visitedTopMostNodes = new List<int>();
		var nodesConnectedToDummy = new List<int>();
		var isConnected = false;
		var count = 1;
		do
		{
			if (topMostNodes.Count == 0)
			{
				throw new FcoseException("Cannot read properties of undefined (reading 'descendants')");
			}

			var currentNode = topMostNodes[0];
			visitedTopMostNodes.Add(currentNode);
			Visit(currentNode);
			while (queue.Count != 0)
			{
				check.Tick();
				var node = queue.Dequeue();
				foreach (var neighbor in graph.Neighbors(node))
				{
					var currentNeighbor = neighbor;
					while (currentNeighbor >= 0 && !top[currentNeighbor])
					{
						currentNeighbor = graph.Parents[currentNeighbor];
					}

					if (currentNeighbor >= 0 && !visited[currentNeighbor])
					{
						visitedTopMostNodes.Add(currentNeighbor);
						Visit(currentNeighbor);
					}
				}
			}

			if (visitedTopMostNodes.Count == topMostNodes.Count)
			{
				isConnected = true;
			}

			if (!isConnected || count > 1)
			{
				var minDegreeNode = visitedTopMostNodes[0];
				foreach (var node in visitedTopMostNodes)
				{
					if (graph.Degree(node) < graph.Degree(minDegreeNode))
					{
						minDegreeNode = node;
					}
				}

				nodesConnectedToDummy.Add(minDegreeNode);
				foreach (var node in visitedTopMostNodes)
				{
					top[node] = false;
				}

				var stillTop = new List<int>(topMostNodes.Count);
				foreach (var n in topMostNodes)
				{
					if (top[n])
					{
						stillTop.Add(n);
					}
				}

				topMostNodes = stillTop;
				visitedTopMostNodes.Clear();
				count++;
			}
		}
		while (!isConnected);

		if (nodesConnectedToDummy.Count > 0)
		{
			dummies.Add(($"dummy{dummies.Count + 1}", nodesConnectedToDummy));
		}

		// A top-most node and its descendants, queued and visited. No descendant of a top-most node is top-most.
		void Visit(int topMost)
		{
			queue.Enqueue(topMost);
			visited[topMost] = true;
			foreach (var node in graph.Descendants(topMost))
			{
				queue.Enqueue(node);
				visited[node] = true;
			}
		}
	}

	private static (double[] X, double[] Y) Spectral(int[][] neighbors, FcoseSpectralOptions options, Func<double> random, LayoutCheck check)
	{
		var nodeSize = neighbors.Length;
		var sampleSize = nodeSize < options.SampleSize ? nodeSize : options.SampleSize;
		var nodeSeparation = options.NodeSeparation;

		// C holds NaN where fcose's array holds undefined, for a node no BFS reaches.
		var c = new double[nodeSize][];
		for (var i = 0; i < nodeSize; i++)
		{
			c[i] = new double[sampleSize];
			Array.Fill(c[i], double.NaN);
		}

		var samplesColumn = new int[sampleSize];
		var minDistancesColumn = new double[nodeSize];
		var distance = new double[nodeSize];
		var path = new int[nodeSize];

		if (!options.GreedySampling)
		{
			var count = 0;
			while (count < sampleSize)
			{
				check.Tick();
				var sample = (int)Math.Floor(random() * nodeSize);
				if (Array.IndexOf(samplesColumn, sample, 0, count) < 0)
				{
					samplesColumn[count++] = sample;
				}
			}

			for (var i = 0; i < sampleSize; i++)
			{
				Bfs(samplesColumn[i], i, false);
			}
		}
		else
		{
			var sample = (int)Math.Floor(random() * nodeSize);
			Array.Fill(minDistancesColumn, Infinity);
			for (var i = 0; i < sampleSize; i++)
			{
				samplesColumn[i] = sample;
				sample = Bfs(sample, i, true);
			}
		}

		for (var i = 0; i < nodeSize; i++)
		{
			for (var j = 0; j < sampleSize; j++)
			{
				c[i][j] *= c[i][j];
			}
		}

		var phi = new double[sampleSize][];
		for (var i = 0; i < sampleSize; i++)
		{
			phi[i] = new double[sampleSize];
			for (var j = 0; j < sampleSize; j++)
			{
				phi[i][j] = c[samplesColumn[j]][i];
			}
		}

		// The regularized pseudo-inverse of PHI.
		var svd = FcoseSvd.Decompose(phi, check);
		var aQ = svd.S;
		var maxS = aQ[0] * aQ[0] * aQ[0];
		var aSig = new double[sampleSize][];
		for (var i = 0; i < sampleSize; i++)
		{
			aSig[i] = new double[sampleSize];
			aSig[i][i] = aQ[i] / (aQ[i] * aQ[i] + maxS / (aQ[i] * aQ[i]));
		}

		var inv = FcoseMatrix.MultMat(FcoseMatrix.MultMat(svd.V, aSig), FcoseMatrix.Transpose(svd.U));

		var y1 = new double[nodeSize];
		var y2 = new double[nodeSize];
		for (var i = 0; i < nodeSize; i++)
		{
			y1[i] = random();
			y2[i] = random();
		}

		y1 = FcoseMatrix.Normalize(y1);
		y2 = FcoseMatrix.Normalize(y2);

		var v1 = new double[nodeSize];
		var theta1 = 0.0;
		var previous = Small;
		for (var passes = 1; ; passes++)
		{
			Converging(passes);
			Array.Copy(y1, v1, nodeSize);
			y1 = FcoseMatrix.MultGamma(FcoseMatrix.MultL(FcoseMatrix.MultGamma(v1), c, inv));
			theta1 = FcoseMatrix.DotProduct(v1, y1);
			y1 = FcoseMatrix.Normalize(y1);
			var current = FcoseMatrix.DotProduct(v1, y1);
			var temp = Math.Abs(current / previous);
			if (temp <= 1 + options.PiTol && temp >= 1)
			{
				break;
			}

			previous = current;
		}

		Array.Copy(y1, v1, nodeSize);

		var v2 = new double[nodeSize];
		var theta2 = 0.0;
		previous = Small;
		for (var passes = 1; ; passes++)
		{
			Converging(passes);
			Array.Copy(y2, v2, nodeSize);
			v2 = FcoseMatrix.MinusOp(v2, FcoseMatrix.MultCons(v1, FcoseMatrix.DotProduct(v1, v2)));
			y2 = FcoseMatrix.MultGamma(FcoseMatrix.MultL(FcoseMatrix.MultGamma(v2), c, inv));
			theta2 = FcoseMatrix.DotProduct(v2, y2);
			y2 = FcoseMatrix.Normalize(y2);
			var current = FcoseMatrix.DotProduct(v2, y2);
			var temp = Math.Abs(current / previous);
			if (temp <= 1 + options.PiTol && temp >= 1)
			{
				break;
			}

			previous = current;
		}

		Array.Copy(y2, v2, nodeSize);
		return (FcoseMatrix.MultCons(v1, Math.Sqrt(Math.Abs(theta1))), FcoseMatrix.MultCons(v2, Math.Sqrt(Math.Abs(theta2))));

		void Converging(int passes)
		{
			check.Tick();
			if (passes > MaxIterations)
			{
				throw new FcoseException($"The power iteration does not converge in {MaxIterations} passes.");
			}
		}

		// The graph distances from the pivot, times nodeSeparation, into column index of C. With greedy sampling it keeps
		// each node's distance to the nearest sample and returns the node farthest from every sample, or 1 when all are 0.
		int Bfs(int pivot, int index, bool samplingMethod)
		{
			var front = 0;
			var back = 0;
			var maxDist = 0.0;
			var maxInd = 1;
			Array.Fill(distance, Infinity);
			path[back] = pivot;
			distance[pivot] = 0;
			while (back >= front)
			{
				check.Tick();
				var current = path[front++];
				foreach (var temp in neighbors[current])
				{
					if (temp >= 0 && distance[temp] == Infinity)
					{
						distance[temp] = distance[current] + 1;
						path[++back] = temp;
					}
				}

				c[current][index] = distance[current] * nodeSeparation;
			}

			if (samplingMethod)
			{
				for (var i = 0; i < nodeSize; i++)
				{
					if (c[i][index] < minDistancesColumn[i])
					{
						minDistancesColumn[i] = c[i][index];
					}
				}

				for (var i = 0; i < nodeSize; i++)
				{
					if (minDistancesColumn[i] > maxDist)
					{
						maxDist = minDistancesColumn[i];
						maxInd = i;
					}
				}
			}

			return maxInd;
		}
	}

	private static uint ToUint32(double value)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			return 0;
		}

		var m = Math.Truncate(value) % 4294967296.0;
		return (uint)(m < 0 ? m + 4294967296.0 : m);
	}
}
