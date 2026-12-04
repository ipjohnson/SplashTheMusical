using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Layout.Cose;

/// <summary>
/// cose-base 1.0.3's tiling: before the layout, the nodes without edges of each graph go into a dummy compound node of
/// their own, and each compound node whose members and their members have no edges loses its child graph. Both are
/// tiled in rows, and the compound node takes the rows' size. After the layout the members are put back in their rows
/// from the compound node's top left corner. cose-base keys the groups by the ids of their compound nodes, and their
/// order is JavaScript's key order, which <see cref="JsObject{T}"/> keeps.
/// </summary>
internal sealed class CoseTiling(CoseGraphManager graphManager, CoseOptions options)
{
	private readonly Dictionary<CoseNode, bool> _toBeTiled = [];
	private readonly JsObject<List<CoseNode>> _memberGroups = new();
	private readonly Dictionary<string, CoseNode> _idToDummyNode = new(StringComparer.Ordinal);
	private readonly List<CoseNode> _compoundOrder = [];
	private readonly Dictionary<CoseNode, Organization> _tiledMemberPack = [];
	private readonly JsObject<Organization> _tiledZeroDegreePack = new();

	/// <summary><c>tilingPreLayout</c>.</summary>
	public void PreLayout()
	{
		GroupZeroDegreeMembers();
		ClearCompounds();
		ClearZeroDegreeMembers();
	}

	/// <summary><c>tilingPostLayout</c>.</summary>
	public void PostLayout()
	{
		foreach (var id in _tiledZeroDegreePack.Keys)
		{
			var compoundNode = _idToDummyNode[id];
			AdjustLocations(_tiledZeroDegreePack[id], compoundNode.X, compoundNode.Y, Padding(compoundNode), Padding(compoundNode));
		}

		for (var i = _compoundOrder.Count - 1; i >= 0; i--)
		{
			var compoundNode = _compoundOrder[i];
			AdjustLocations(_tiledMemberPack[compoundNode], compoundNode.X, compoundNode.Y, Padding(compoundNode), Padding(compoundNode));
		}
	}

	// A compound node's padding as arithmetic reads paddingLeft, which only the root's node leaves undefined.
	private static double Padding(CoseNode node) => node.PaddingLeft ?? double.NaN;

	private void GroupZeroDegreeMembers()
	{
		var zeroDegree = new List<CoseNode>();
		foreach (var node in graphManager.AllNodes())
		{
			var parent = node.Parent!;
			if (NodeDegreeWithChildren(node) == 0 && (parent.Id is null || !ToBeTiled(parent)))
			{
				zeroDegree.Add(node);
			}
		}

		var tempMemberGroups = new JsObject<List<CoseNode>>();
		foreach (var node in zeroDegree)
		{
			var parentId = node.Parent!.Id ?? "undefined";
			if (!tempMemberGroups.TryGetValue(parentId, out var group))
			{
				tempMemberGroups[parentId] = group = [];
			}

			group.Add(node);
		}

		foreach (var parentId in tempMemberGroups.Keys)
		{
			var members = tempMemberGroups[parentId];
			if (members.Count <= 1)
			{
				continue;
			}

			var dummyCompoundId = "DummyCompound_" + parentId;
			_memberGroups[dummyCompoundId] = members;
			var parent = members[0].Parent!;
			var dummyCompound = new CoseNode(-1, dummyCompoundId)
			{
				PaddingLeft = parent.PaddingLeft is { } padding && padding != 0 && !double.IsNaN(padding) ? padding : 0,
			};
			_idToDummyNode[dummyCompoundId] = dummyCompound;
			var dummyParentGraph = graphManager.AddGraph(dummyCompound);
			var parentGraph = parent.Child!;
			parentGraph.Add(dummyCompound);
			foreach (var node in members)
			{
				parentGraph.Remove(node);
				dummyParentGraph.Add(node);
			}
		}
	}

	private void ClearCompounds()
	{
		FillCompoundOrderByDfs(graphManager.Root.Nodes);
		var childGraphMap = new JsObject<List<CoseNode>>();
		var idToNode = new Dictionary<string, CoseNode>(StringComparer.Ordinal);
		foreach (var compound in _compoundOrder)
		{
			idToNode[compound.Id!] = compound;
			childGraphMap[compound.Id!] = [.. compound.Child!.Nodes];
			graphManager.RemoveGraph(compound.Child!);
			compound.Child = null;
		}

		graphManager.ResetAllNodes();
		foreach (var id in childGraphMap.Keys)
		{
			var compoundNode = idToNode[id];
			var organization = TileNodes(childGraphMap[id], Padding(compoundNode) + Padding(compoundNode));
			_tiledMemberPack[compoundNode] = organization;
			compoundNode.Width = organization.Width;
			compoundNode.Height = organization.Height;
		}
	}

	private void ClearZeroDegreeMembers()
	{
		foreach (var id in _memberGroups.Keys)
		{
			var compoundNode = _idToDummyNode[id];
			var organization = TileNodes(_memberGroups[id], Padding(compoundNode) + Padding(compoundNode));
			_tiledZeroDegreePack[id] = organization;
			compoundNode.Width = organization.Width;
			compoundNode.Height = organization.Height;
		}
	}

	// getToBeTiled: a compound node whose members have no edges and whose compound members are to be tiled. It keeps
	// each answer, also the false of a member without children.
	private bool ToBeTiled(CoseNode node)
	{
		if (_toBeTiled.TryGetValue(node, out var known))
		{
			return known;
		}

		if (node.Child is null)
		{
			return _toBeTiled[node] = false;
		}

		foreach (var child in node.Child.Nodes)
		{
			if (NodeDegree(child) > 0)
			{
				return _toBeTiled[node] = false;
			}

			if (child.Child is null)
			{
				_toBeTiled[child] = false;
				continue;
			}

			if (!ToBeTiled(child))
			{
				return _toBeTiled[node] = false;
			}
		}

		return _toBeTiled[node] = true;
	}

	private static int NodeDegree(CoseNode node)
	{
		var degree = 0;
		foreach (var edge in node.Edges)
		{
			if (edge.Source.Id != edge.Target.Id)
			{
				degree++;
			}
		}

		return degree;
	}

	private static int NodeDegreeWithChildren(CoseNode node)
	{
		var degree = NodeDegree(node);
		if (node.Child is null)
		{
			return degree;
		}

		foreach (var child in node.Child.Nodes)
		{
			degree += NodeDegreeWithChildren(child);
		}

		return degree;
	}

	// fillCompexOrderByDFS: the compound nodes to be tiled, the inner ones first.
	private void FillCompoundOrderByDfs(List<CoseNode> children)
	{
		foreach (var child in children)
		{
			if (child.Child is not null)
			{
				FillCompoundOrderByDfs(child.Child.Nodes);
			}

			if (ToBeTiled(child))
			{
				_compoundOrder.Add(child);
			}
		}
	}

	private static void AdjustLocations(Organization organization, double x, double y, double compoundHorizontalMargin, double compoundVerticalMargin)
	{
		x += compoundHorizontalMargin;
		y += compoundVerticalMargin;
		var left = x;
		foreach (var row in organization.Rows)
		{
			x = left;
			double maxHeight = 0;
			foreach (var lNode in row)
			{
				lNode.X = x;
				lNode.Y = y;
				x += lNode.Width + organization.HorizontalPadding;
				if (lNode.Height > maxHeight)
				{
					maxHeight = lNode.Height;
				}
			}

			y += maxHeight + organization.VerticalPadding;
		}
	}

	// tileNodes: the nodes by area, largest first, each in the shortest row or a new one, whichever keeps the
	// organization closer to square.
	private Organization TileNodes(List<CoseNode> nodes, double minWidth)
	{
		var organization = new Organization(options.TilingPaddingVertical, options.TilingPaddingHorizontal) { Height = minWidth };
		JsSort.Sort(nodes, (n1, n2) =>
		{
			var a1 = n1.Width * n1.Height;
			var a2 = n2.Width * n2.Height;
			return a1 > a2 ? -1 : a1 < a2 ? 1 : 0;
		});

		foreach (var lNode in nodes)
		{
			if (organization.Rows.Count == 0)
			{
				InsertNodeToRow(organization, lNode, 0, minWidth);
			}
			else if (CanAddHorizontal(organization, lNode.Width, lNode.Height))
			{
				InsertNodeToRow(organization, lNode, ShortestRowIndex(organization), minWidth);
			}
			else
			{
				InsertNodeToRow(organization, lNode, organization.Rows.Count, minWidth);
			}

			ShiftToLastRow(organization);
		}

		return organization;
	}

	private static void InsertNodeToRow(Organization organization, CoseNode node, int rowIndex, double minWidth)
	{
		if (rowIndex == organization.Rows.Count)
		{
			organization.Rows.Add([]);
			organization.RowWidth.Add(minWidth);
			organization.RowHeight.Add(0);
		}

		var w = organization.RowWidth[rowIndex] + node.Width;
		if (organization.Rows[rowIndex].Count > 0)
		{
			w += organization.HorizontalPadding;
		}

		organization.RowWidth[rowIndex] = w;
		if (organization.Width < w)
		{
			organization.Width = w;
		}

		var h = node.Height;
		if (rowIndex > 0)
		{
			h += organization.VerticalPadding;
		}

		double extraHeight = 0;
		if (h > organization.RowHeight[rowIndex])
		{
			extraHeight = organization.RowHeight[rowIndex];
			organization.RowHeight[rowIndex] = h;
			extraHeight = organization.RowHeight[rowIndex] - extraHeight;
		}

		organization.Height += extraHeight;
		organization.Rows[rowIndex].Add(node);
	}

	private static int ShortestRowIndex(Organization organization)
	{
		var r = -1;
		var min = double.MaxValue;
		for (var i = 0; i < organization.Rows.Count; i++)
		{
			if (organization.RowWidth[i] < min)
			{
				r = i;
				min = organization.RowWidth[i];
			}
		}

		return r;
	}

	// getLongestRowIndex, which starts from Number.MIN_VALUE, the smallest positive double.
	private static int LongestRowIndex(Organization organization)
	{
		var r = -1;
		var max = double.Epsilon;
		for (var i = 0; i < organization.Rows.Count; i++)
		{
			if (organization.RowWidth[i] > max)
			{
				r = i;
				max = organization.RowWidth[i];
			}
		}

		return r;
	}

	private static bool CanAddHorizontal(Organization organization, double extraWidth, double extraHeight)
	{
		var sri = ShortestRowIndex(organization);
		if (sri < 0)
		{
			return true;
		}

		var min = organization.RowWidth[sri];
		if (min + organization.HorizontalPadding + extraWidth <= organization.Width)
		{
			return true;
		}

		double hDiff = 0;
		if (organization.RowHeight[sri] < extraHeight && sri > 0)
		{
			hDiff = extraHeight + organization.VerticalPadding - organization.RowHeight[sri];
		}

		var addToRowRatio = organization.Width - min >= extraWidth + organization.HorizontalPadding
			? (organization.Height + hDiff) / (min + extraWidth + organization.HorizontalPadding)
			: (organization.Height + hDiff) / organization.Width;

		hDiff = extraHeight + organization.VerticalPadding;
		var addNewRowRatio = organization.Width < extraWidth
			? (organization.Height + hDiff) / extraWidth
			: (organization.Height + hDiff) / organization.Width;

		if (addNewRowRatio < 1)
		{
			addNewRowRatio = 1 / addNewRowRatio;
		}

		if (addToRowRatio < 1)
		{
			addToRowRatio = 1 / addToRowRatio;
		}

		return addToRowRatio < addNewRowRatio;
	}

	// shiftToLastRow reads node.width, which a CoSENode leaves undefined, so its move never happens. It still reads the
	// longest row, and throws when no row is wider than Number.MIN_VALUE.
	private static void ShiftToLastRow(Organization organization)
	{
		if (LongestRowIndex(organization) < 0)
		{
			throw new InvalidOperationException("cose-base cannot tile a group whose rows have no width.");
		}
	}

	private sealed class Organization(double verticalPadding, double horizontalPadding)
	{
		public List<List<CoseNode>> Rows { get; } = [];

		public List<double> RowWidth { get; } = [];

		public List<double> RowHeight { get; } = [];

		public double Width { get; set; }

		public double Height { get; set; }

		public double VerticalPadding { get; } = verticalPadding;

		public double HorizontalPadding { get; } = horizontalPadding;
	}
}
