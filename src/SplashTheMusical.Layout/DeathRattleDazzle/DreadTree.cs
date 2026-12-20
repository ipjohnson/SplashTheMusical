namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// DeathRattleDazzle's tree path. It places a rooted forest as tidy trees and routes each edge as an orthogonal trace
/// from a port of its own on its parent's side. A tree has no crossing by construction and needs no search, and 56% of
/// the real flowcharts the research surveyed are forests.
/// </summary>
/// <remarks>
/// <para>
/// It is the research code's <c>TreeLayout.cs</c> of ipjohnson/SplashTheMusical#824, in the one variant the owner
/// picked: <c>SiblingOrder.ContinuingMiddle</c>, <c>ParentPlace.Spine</c> and a port per edge. Children follow the order
/// the author declared them in, except that an only child with children of its own moves to the middle of its
/// siblings, and its parent sits in line with it. The gaps and the pitch are the <see cref="DreadInput"/>'s.
/// </para>
/// <para>
/// The placement follows Reingold and Tilford, "Tidier drawings of trees", IEEE Transactions on Software Engineering
/// 7(2), 1981, in its contour form: each subtree keeps the leftmost and rightmost extent of every level, and siblings
/// are pushed apart until no level overlaps. That paper places binary trees of points, centres a parent over its
/// children, and sketches the extension to trees of any degree. Node sizes vary here, so a contour holds extents and
/// not positions, which is our own. The ports, the tracks, the labels and the sibling and parent rules are our own too.
/// </para>
/// <para>
/// The research code recurses and keeps a list per contour. Here the recursions are loops over a stack, and the
/// contours share one array that grows as a stack does: a child's contour lies just past its parent's merged contour,
/// and is merged into it in place. The operations on each double are the research code's, in its order, so a graph gets
/// the research code's coordinates bit for bit.
/// </para>
/// <para>
/// A centre label sits on the last stretch of its trace, before the child. Its far side keeps
/// <see cref="DreadRoutes.LabelLift"/> beyond the marker at the child's end, and its zone between the levels is deep
/// enough that its near side keeps a label lift beyond the marker at the parent's end too, so a label never covers or
/// touches an arrowhead. The caller gives each end's marker length in <see cref="DreadInput.EdgeSourceMarker"/> and
/// <see cref="DreadInput.EdgeTargetMarker"/>. We chose that over a label in the middle of its trace because the label
/// stays beside the node it leads to, and moves no further than the marker needs. The rule is our own.
/// </para>
/// <para>
/// Flow coordinates are used inside: c runs across the flow and t along it. Breadth and depth are a node's extents on
/// them. Each component is laid out top to bottom with its root first, and an inward component is then turned over.
/// </para>
/// </remarks>
internal sealed class DreadTree
{
	private double[] _breadth = [];
	private double[] _depth = [];
	private double[] _labelBreadth = [];
	private double[] _labelDepth = [];
	private double[] _nearMarker = [];
	private double[] _farMarker = [];
	private double[] _effective = [];
	private double[] _rel = [];
	private double[] _offset = [];
	private double[] _c = [];
	private double[] _t = [];
	private double[] _port = [];
	private double[] _labelAt = [];
	private double[] _points = [];
	private int[] _pointCount = [];
	private bool[] _labelled = [];
	private int[] _size = [];
	private int[] _level = [];
	private int[] _height = [];
	private int[] _track = [];
	private int[] _kids = [];
	private int[] _key = [];
	private int[] _first = [];
	private int[] _roots = [];
	private int[] _members = [];
	private int[] _stack = [];
	private int[] _next = [];
	private int[] _base = [];
	private int[] _merged = [];
	private int[] _sort = [];
	private double[] _levelDepth = [];
	private int[] _tracks = [];
	private double[] _labelZone = [];
	private double[] _levelStart = [];

	/// <summary>The room a label's zone keeps beyond the label's depth and the marker at the child's end.</summary>
	private const double LabelRoom = 8;

	/// <summary>The height of the stack of <see cref="Place"/>.</summary>
	private int _top;

	/// <summary>The extents of the contours on the stack, as the least and the most c of each level in turn.</summary>
	private double[] _contour = [];

	/// <summary>The doubles, ints and bools the arrays hold room for.</summary>
	/// <remarks>
	/// It is a sum of short statements because the time InauguralSwim takes over one sum grows exponentially with its
	/// terms, and one of all the arrays does not finish.
	/// </remarks>
	public long Size
	{
		get
		{
			long size = _breadth.Length + _depth.Length + _labelBreadth.Length + _labelDepth.Length + _effective.Length;
			size += _nearMarker.Length + _farMarker.Length;
			size += _rel.Length + _offset.Length + _c.Length + _t.Length + _port.Length + _labelAt.Length;
			size += _points.Length + _pointCount.Length + _labelled.Length + _size.Length + _level.Length;
			size += _height.Length + _track.Length + _kids.Length + _key.Length + _first.Length + _roots.Length;
			size += _members.Length + _stack.Length + _next.Length + _base.Length + _merged.Length + _sort.Length;
			size += _levelDepth.Length + _tracks.Length + _labelZone.Length + _levelStart.Length + _contour.Length;
			return size;
		}
	}

	/// <summary>
	/// Lays out <paramref name="input"/> by the tree path with the buffers of <paramref name="scratch"/>, and gives the
	/// scratch's result. Throws <see cref="ArgumentException"/> when <see cref="DreadInput.Validate"/> refuses the graph
	/// or it is not a rooted forest.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch)
	{
		input.Validate();
		if (scratch.Forest.Classify(input) != DreadForestKind.Rooted)
		{
			throw new ArgumentException("The graph is not a rooted forest, so the tree path does not take it.");
		}

		scratch.Begin(null);
		var result = scratch.Start(input);
		scratch.Tree.Layout(input, scratch.Forest, result, scratch.Check);
		return result;
	}

	/// <summary>
	/// Fills <paramref name="result"/>, which is empty and sized to <paramref name="input"/>, with the drawing of the
	/// rooted forest <paramref name="forest"/> of <paramref name="input"/>, with a tick of <paramref name="check"/> for each
	/// node of each pass over the nodes.
	/// </summary>
	public void Layout(DreadInput input, DreadForest forest, DreadResult result, DreadCheck check)
	{
		var n = input.NodeCount;
		Room(n);
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var nodeGap = input.NodeGap;
		var rankGap = input.RankGap;
		var pitch = input.Pitch;
		for (var i = 0; i < n; i++)
		{
			check.Tick();
			_breadth[i] = horizontal ? input.NodeHeight[i] : input.NodeWidth[i];
			_depth[i] = horizontal ? input.NodeWidth[i] : input.NodeHeight[i];
			_labelBreadth[i] = 0;
			_labelDepth[i] = 0;
			_nearMarker[i] = 0;
			_farMarker[i] = 0;
			var parentEdge = forest.ParentEdge[i];
			if (parentEdge >= 0)
			{
				// An edge of an inward tree enters the parent, so its source is the child.
				var inward = input.EdgeTarget[parentEdge] != i;
				_nearMarker[i] = inward ? input.EdgeSourceMarker[parentEdge] : input.EdgeTargetMarker[parentEdge];
				_farMarker[i] = inward ? input.EdgeTargetMarker[parentEdge] : input.EdgeSourceMarker[parentEdge];
			}

			if (parentEdge >= 0 && input.LabelShown[parentEdge * DreadInput.LabelSlots + DreadInput.CentreLabel])
			{
				var label = parentEdge * DreadInput.LabelSlots + DreadInput.CentreLabel;
				_labelBreadth[i] = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
				_labelDepth[i] = horizontal ? input.LabelWidth[label] : input.LabelHeight[label];
			}

			_effective[i] = Math.Max(_breadth[i], _labelBreadth[i]);
			_key[i] = input.NodeDeclared[i] < 0 ? int.MaxValue : input.NodeDeclared[i];
			_pointCount[i] = 0;
			_labelled[i] = false;
		}

		var roots = forest.RootCount;
		for (var r = 0; r < roots; r++)
		{
			check.Tick();
			var root = forest.Roots[r];
			_roots[r] = root;
			_first[root] = FirstDeclared(forest, root);
		}

		SortByKey(_roots, 0, roots, _first, _sort);

		var offset = 0.0;
		var total = 0.0;
		for (var r = 0; r < roots; r++)
		{
			check.Tick();
			var root = _roots[r];
			Measure(forest, root);
			Place(forest, root, nodeGap);
			var count = Walk(forest, root);
			var levels = _height[root];
			var min = double.PositiveInfinity;
			var max = double.NegativeInfinity;
			for (var l = 0; l < levels; l++)
			{
				min = Math.Min(min, _contour[2 * l]);
				max = Math.Max(max, _contour[2 * l + 1]);
			}

			// Ports and tracks.
			for (var l = 0; l < levels; l++)
			{
				_levelDepth[l] = 0;
				_tracks[l] = 0;
				_labelZone[l] = 0;
				_levelStart[l] = 0;
			}

			for (var i = 0; i < count; i++)
			{
				check.Tick();
				var v = _members[i];
				_levelDepth[_level[v]] = Math.Max(_levelDepth[_level[v]], _depth[v]);
			}

			for (var i = 0; i < count; i++)
			{
				check.Tick();
				var v = _members[i];
				var start = forest.ChildStart[v];
				var m = forest.ChildStart[v + 1] - start;
				if (m == 0)
				{
					continue;
				}

				var spread = Spread(_breadth[v], m);
				var left = 0;
				var right = 0;
				for (var j = 0; j < m; j++)
				{
					_port[_kids[start + j]] = _c[v] + (j - (m - 1) / 2.0) * spread;
					_track[_kids[start + j]] = -1;
				}

				for (var j = 0; j < m; j++)
				{
					var k = _kids[start + j];
					if (_c[k] < _port[k] - 0.5)
					{
						_track[k] = left;
						left++;
					}
				}

				for (var j = m - 1; j >= 0; j--)
				{
					var k = _kids[start + j];
					if (_c[k] > _port[k] + 0.5)
					{
						_track[k] = right;
						right++;
					}
				}

				var needed = Math.Max(left, right);
				_tracks[_level[v]] = Math.Max(_tracks[_level[v]], needed);
			}

			for (var i = 0; i < count; i++)
			{
				check.Tick();
				var v = _members[i];
				if (_labelDepth[v] > 0)
				{
					var l = _level[v] - 1;
					var gap = rankGap + Math.Max(_tracks[l] - 1, 0) * pitch;
					var zone = _labelDepth[v] + _nearMarker[v] + Math.Max(LabelRoom, 2 * DreadRoutes.LabelLift + _farMarker[v] - gap);
					_labelZone[l] = Math.Max(_labelZone[l], zone);
				}
			}

			for (var l = 1; l < levels; l++)
			{
				_levelStart[l] = _levelStart[l - 1] + _levelDepth[l - 1] + rankGap + Math.Max(_tracks[l - 1] - 1, 0) * pitch + _labelZone[l - 1];
			}

			var componentDepth = _levelStart[levels - 1] + _levelDepth[levels - 1];
			for (var i = 0; i < count; i++)
			{
				check.Tick();
				var v = _members[i];
				_c[v] += offset - min;
				_t[v] = _levelStart[_level[v]] + _levelDepth[_level[v]] / 2;
			}

			for (var i = 0; i < count; i++)
			{
				check.Tick();
				var v = _members[i];
				var p = forest.Parent[v];
				if (p < 0)
				{
					continue;
				}

				_port[v] += offset - min;
				var from = _t[p] + _depth[p] / 2;
				var to = _t[v] - _depth[v] / 2;
				if (_track[v] < 0)
				{
					SetPoints(v, 2, _port[v], from, _port[v], to, 0, 0, 0, 0);
				}
				else
				{
					var at = _levelStart[_level[p]] + _levelDepth[_level[p]] + rankGap / 2 + _track[v] * pitch;
					SetPoints(v, 4, _port[v], from, _port[v], at, _c[v], at, _c[v], to);
				}

				if (_labelDepth[v] > 0)
				{
					_labelled[v] = true;
					_labelAt[v] = _levelStart[_level[v]] - DreadRoutes.LabelLift - _nearMarker[v] - _labelDepth[v] / 2;
				}
			}

			if (forest.Inward[root])
			{
				for (var i = 0; i < count; i++)
				{
					check.Tick();
					TurnOver(_members[i], componentDepth);
				}
			}

			offset += max - min + nodeGap * 1.5;
			total = Math.Max(total, componentDepth);
		}

		var across = Math.Max(0, offset - nodeGap * 1.5);
		result.Width = horizontal ? total : across;
		result.Height = horizontal ? across : total;
		for (var v = 0; v < n; v++)
		{
			check.Tick();
			var along = reversed ? total - _t[v] : _t[v];
			result.NodeX[v] = horizontal ? along : _c[v];
			result.NodeY[v] = horizontal ? _c[v] : along;
			result.NodeWidth[v] = input.NodeWidth[v];
			result.NodeHeight[v] = input.NodeHeight[v];
			var edge = forest.ParentEdge[v];
			if (_pointCount[v] > 0)
			{
				result.RouteOwner[edge] = forest.Parent[v];
				for (var i = 0; i < _pointCount[v]; i++)
				{
					var x = _points[8 * v + 2 * i];
					var y = reversed ? total - _points[8 * v + 2 * i + 1] : _points[8 * v + 2 * i + 1];
					result.AddPoint(edge, horizontal ? y : x, horizontal ? x : y);
				}
			}

			if (_labelled[v])
			{
				var label = edge * DreadInput.LabelSlots + DreadInput.CentreLabel;
				var labelAlong = reversed ? total - _labelAt[v] : _labelAt[v];
				result.LabelPlaced[label] = true;
				result.LabelX[label] = horizontal ? labelAlong : _c[v];
				result.LabelY[label] = horizontal ? _c[v] : labelAlong;
			}
		}
	}

	/// <summary>The distance between two neighbouring ports on a parent's side.</summary>
	private static double Spread(double breadth, int children) =>
		children == 1 ? 0 : Math.Min(20, Math.Max(0, (breadth - 20) / (children - 1)));

	/// <summary>
	/// Sorts <paramref name="count"/> items from <paramref name="start"/> by their key, and two of one key by their index,
	/// as the research code's comparisons do. The order is total, so this merge sort gives what the research code's sort
	/// gives.
	/// </summary>
	private static void SortByKey(int[] items, int start, int count, int[] key, int[] buffer)
	{
		for (var width = 1; width < count; width *= 2)
		{
			for (var low = 0; low < count; low += 2 * width)
			{
				var middle = Math.Min(low + width, count);
				var high = Math.Min(low + 2 * width, count);
				var i = low;
				var j = middle;
				var k = low;
				while (i < middle && j < high)
				{
					var a = items[start + i];
					var b = items[start + j];
					if (key[b] < key[a] || (key[b] == key[a] && b < a))
					{
						buffer[k] = b;
						j++;
					}
					else
					{
						buffer[k] = a;
						i++;
					}

					k++;
				}

				while (i < middle)
				{
					buffer[k] = items[start + i];
					i++;
					k++;
				}

				while (j < high)
				{
					buffer[k] = items[start + j];
					j++;
					k++;
				}
			}

			Array.Copy(buffer, 0, items, start, count);
		}
	}

	/// <summary>The least order the author declared a node of the root's tree in, or the largest int when none was declared.</summary>
	private int FirstDeclared(DreadForest forest, int root)
	{
		var best = int.MaxValue;
		var top = 0;
		_stack[top] = root;
		top++;
		while (top > 0)
		{
			top--;
			var v = _stack[top];
			best = Math.Min(best, _key[v]);
			for (var i = forest.ChildStart[v]; i < forest.ChildStart[v + 1]; i++)
			{
				_stack[top] = forest.Children[i];
				top++;
			}
		}

		return best;
	}

	/// <summary>
	/// Gives each node of the root's tree its level, the nodes and the levels of its subtree, and its children in the
	/// order they are placed in.
	/// </summary>
	private void Measure(DreadForest forest, int root)
	{
		var count = 0;
		_level[root] = 0;
		_members[count] = root;
		count++;
		for (var i = 0; i < count; i++)
		{
			var v = _members[i];
			for (var j = forest.ChildStart[v]; j < forest.ChildStart[v + 1]; j++)
			{
				var k = forest.Children[j];
				_level[k] = _level[v] + 1;
				_members[count] = k;
				count++;
			}
		}

		for (var i = count - 1; i >= 0; i--)
		{
			var v = _members[i];
			var start = forest.ChildStart[v];
			var m = forest.ChildStart[v + 1] - start;
			_size[v] = 1;
			_height[v] = 1;
			for (var j = 0; j < m; j++)
			{
				var k = forest.Children[start + j];
				_size[v] += _size[k];
				_height[v] = Math.Max(_height[v], _height[k] + 1);
				_kids[start + j] = k;
			}

			Order(start, m);
		}
	}

	/// <summary>
	/// Puts the children from <paramref name="start"/> in declared order, then moves the one that has children of its
	/// own, when exactly one has, to the middle.
	/// </summary>
	private void Order(int start, int m)
	{
		SortByKey(_kids, start, m, _key, _sort);
		var only = -1;
		for (var j = 0; j < m; j++)
		{
			if (_size[_kids[start + j]] > 1)
			{
				only = only == -1 ? j : -2;
			}
		}

		if (only < 0)
		{
			return;
		}

		var child = _kids[start + only];
		var middle = (m - 1) / 2;
		for (var j = only; j < middle; j++)
		{
			_kids[start + j] = _kids[start + j + 1];
		}

		for (var j = only; j > middle; j--)
		{
			_kids[start + j] = _kids[start + j - 1];
		}

		_kids[start + middle] = child;
	}

	/// <summary>
	/// Places each subtree of the root's tree after its children, and leaves the root's contour at the bottom of
	/// <see cref="_contour"/>. Each child's offset from its parent is in <see cref="_rel"/>.
	/// </summary>
	private void Place(DreadForest forest, int root, double nodeGap)
	{
		_top = 0;
		Enter(root, 0);
		while (_top > 0)
		{
			var v = _stack[_top - 1];
			var start = forest.ChildStart[v];
			if (_next[v] < forest.ChildStart[v + 1] - start)
			{
				var k = _kids[start + _next[v]];
				_next[v]++;
				Enter(k, _base[v] + _merged[v]);
				continue;
			}

			Finish(forest, v);
			_top--;
			if (_top > 0)
			{
				Merge(_stack[_top - 1], v, nodeGap);
			}
		}
	}

	private void Enter(int v, int at)
	{
		_base[v] = at;
		_merged[v] = 0;
		_next[v] = 0;
		var need = 2 * (at + _height[v]);
		if (_contour.Length < need)
		{
			var more = new double[Math.Max(need, 2 * _contour.Length)];
			Array.Copy(_contour, more, _contour.Length);
			_contour = more;
		}

		_stack[_top] = v;
		_top++;
	}

	/// <summary>Merges the contour of <paramref name="k"/>, the parent's child placed last, into the parent's merged contour.</summary>
	private void Merge(int parent, int k, double nodeGap)
	{
		var at = _base[parent];
		var length = _merged[parent];
		var from = _base[k];
		var levels = _height[k];
		var shift = 0.0;
		if (_next[parent] > 1)
		{
			shift = double.NegativeInfinity;
			var common = Math.Min(length, levels);
			for (var l = 0; l < common; l++)
			{
				shift = Math.Max(shift, _contour[2 * (at + l) + 1] - _contour[2 * (from + l)] + nodeGap);
			}
		}

		_offset[k] = shift;
		for (var l = 0; l < levels; l++)
		{
			var low = _contour[2 * (from + l)] + shift;
			var high = _contour[2 * (from + l) + 1] + shift;
			if (l < length)
			{
				_contour[2 * (at + l)] = Math.Min(_contour[2 * (at + l)], low);
				_contour[2 * (at + l) + 1] = Math.Max(_contour[2 * (at + l) + 1], high);
			}
			else
			{
				_contour[2 * (at + l)] = low;
				_contour[2 * (at + l) + 1] = high;
			}
		}

		_merged[parent] = Math.Max(length, levels);
	}

	/// <summary>
	/// Places <paramref name="v"/> over its placed children, and turns its merged contour into its own: its box as the
	/// first level and the children's levels after it, all from its centre.
	/// </summary>
	private void Finish(DreadForest forest, int v)
	{
		var at = _base[v];
		var start = forest.ChildStart[v];
		var m = forest.ChildStart[v + 1] - start;
		if (m > 0)
		{
			var continuing = -1;
			var continuingCount = 0;
			for (var i = 0; i < m; i++)
			{
				if (_size[_kids[start + i]] > 1)
				{
					continuing = i;
					continuingCount++;
				}
			}

			// With a port of its own, the child sits under its port and not under the parent's centre.
			var centre = (_offset[_kids[start]] + _offset[_kids[start + m - 1]]) / 2;
			var p = continuingCount == 1
				? _offset[_kids[start + continuing]] - (continuing - (m - 1) / 2.0) * Spread(_breadth[v], m)
				: centre;
			for (var i = 0; i < m; i++)
			{
				var k = _kids[start + i];
				_rel[k] = _offset[k] - p;
			}

			for (var l = _merged[v] - 1; l >= 0; l--)
			{
				_contour[2 * (at + l + 1)] = _contour[2 * (at + l)] - p;
				_contour[2 * (at + l + 1) + 1] = _contour[2 * (at + l) + 1] - p;
			}
		}

		_contour[2 * at] = -_effective[v] / 2;
		_contour[2 * at + 1] = _effective[v] / 2;
	}

	/// <summary>Gives each node of the root's tree its c from the root's, and lists the tree's nodes in <see cref="_members"/> parent first.</summary>
	private int Walk(DreadForest forest, int root)
	{
		var count = 0;
		var top = 0;
		_c[root] = 0;
		_stack[top] = root;
		top++;
		while (top > 0)
		{
			top--;
			var v = _stack[top];
			_members[count] = v;
			count++;
			var start = forest.ChildStart[v];
			for (var j = forest.ChildStart[v + 1] - 1; j >= start; j--)
			{
				var k = _kids[j];
				_c[k] = _c[v] + _rel[k];
				_stack[top] = k;
				top++;
			}
		}

		return count;
	}

	private void SetPoints(int v, int count, double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3)
	{
		var at = 8 * v;
		_pointCount[v] = count;
		_points[at] = x0;
		_points[at + 1] = y0;
		_points[at + 2] = x1;
		_points[at + 3] = y1;
		_points[at + 4] = x2;
		_points[at + 5] = y2;
		_points[at + 6] = x3;
		_points[at + 7] = y3;
	}

	/// <summary>Turns a node of an inward tree over, with its trace, which then runs from the node to its parent, and its label.</summary>
	private void TurnOver(int v, double componentDepth)
	{
		_t[v] = componentDepth - _t[v];
		var at = 8 * v;
		var count = _pointCount[v];
		for (var i = 0; i < count; i++)
		{
			_points[at + 2 * i + 1] = componentDepth - _points[at + 2 * i + 1];
		}

		for (var i = 0; i < count / 2; i++)
		{
			var j = count - 1 - i;
			var x = _points[at + 2 * i];
			var y = _points[at + 2 * i + 1];
			_points[at + 2 * i] = _points[at + 2 * j];
			_points[at + 2 * i + 1] = _points[at + 2 * j + 1];
			_points[at + 2 * j] = x;
			_points[at + 2 * j + 1] = y;
		}

		if (_labelled[v])
		{
			_labelAt[v] = componentDepth - _labelAt[v];
		}
	}

	private void Room(int nodes)
	{
		if (_breadth.Length >= nodes)
		{
			return;
		}

		_breadth = new double[nodes];
		_depth = new double[nodes];
		_labelBreadth = new double[nodes];
		_labelDepth = new double[nodes];
		_nearMarker = new double[nodes];
		_farMarker = new double[nodes];
		_effective = new double[nodes];
		_rel = new double[nodes];
		_offset = new double[nodes];
		_c = new double[nodes];
		_t = new double[nodes];
		_port = new double[nodes];
		_labelAt = new double[nodes];
		_points = new double[8 * nodes];
		_pointCount = new int[nodes];
		_labelled = new bool[nodes];
		_size = new int[nodes];
		_level = new int[nodes];
		_height = new int[nodes];
		_track = new int[nodes];
		_kids = new int[nodes];
		_key = new int[nodes];
		_first = new int[nodes];
		_roots = new int[nodes];
		_members = new int[nodes];
		_stack = new int[nodes];
		_next = new int[nodes];
		_base = new int[nodes];
		_merged = new int[nodes];
		_sort = new int[nodes];
		_levelDepth = new double[nodes];
		_tracks = new int[nodes];
		_labelZone = new double[nodes];
		_levelStart = new double[nodes];
	}
}
