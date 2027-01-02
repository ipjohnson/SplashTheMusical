using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Layout.Sankey;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// Lays a sankey out in columns, with room for the name and the value of every node. A source's name is at the left of its
/// bar, a last node's at the right of it, and any other name over its bar. A flow over several columns has a lane in each
/// one between, so it goes around the bars there.
/// </summary>
/// <remarks>
/// A node stands in the column after the last one that feeds it. A node that feeds none stands in the last column, and a
/// source in the one before the first node it feeds, unless the source of the diagram sets <c>nodeAlignment</c>.
/// <see cref="SankeyLanes"/> orders the columns. All columns have one scale, and the canvas grows with the names and the flows.
/// </remarks>
internal static class SankeyEnhancedLayoutStep
{
	public const double LineHeight = 17;

	/// <summary>The width of a picture that its columns fit.</summary>
	private const double PageWidth = 1020;

	/// <summary>The distance between two columns when they have room, and the least one.</summary>
	private const double WidePitch = 200;
	private const double UsualPitch = 150;
	private const double LeastPitch = 128;

	private const double BarWidth = 12;
	private const double MostBarWidth = 100;
	private const double LeastBarHeight = 2;
	private const double WidestName = 200;

	/// <summary>The room between a bar and the name beside it or over it.</summary>
	private const double BesideGap = 7;
	private const double OverGap = 4;

	/// <summary>The room between a name and the bar of the column before.</summary>
	private const double ColumnGap = 10;
	private const double NodeGap = 8;
	private const double LaneGap = 6;

	/// <summary>The height of all flows of the fullest column: this, and more for each place in the longest one.</summary>
	private const double LeastFlows = 72;
	private const double FlowsPerPlace = 24;
	private const double MostFlows = 560;

	/// <summary>The part of the largest value from which a name is bold.</summary>
	private const double LargePart = 0.12;

	/// <summary>The most lanes of a sankey. A flow past them goes straight to its target.</summary>
	private const int MostLanes = 20_000;

	/// <summary>The steps along a flow at which a name looks for it.</summary>
	private const int Samples = 16;

	/// <summary>What the sides count besides the flows a name covers there, in square pixels. The middle counts nothing.</summary>
	private const double BetterSide = 8;

	public static SankeyLayout Run(SankeyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec NameFont(string family, bool isLarge) => new(family, 13, isLarge ? 700 : 400);

	/// <summary>
	/// A value with up to four digits that count and a comma before each three digits: <c>1,392</c>, <c>204.5</c>,
	/// <c>26.86</c> and <c>0.13</c>. A whole number keeps all its digits.
	/// </summary>
	internal static string ValueText(double value)
	{
		var size = Math.Abs(value);
		var scale = size >= 1000 ? 1.0 : size >= 100 ? 10 : 100;
		while (size > 0 && size * scale < 10 && scale < 1e9)
		{
			scale *= 10;
		}

		return XyChartSteps.Format(JsMath.Round(value * scale) / scale, 0, true);
	}

	private sealed class Node(string id)
	{
		public string Id { get; } = id;

		public List<int> In { get; } = [];

		public List<int> Out { get; } = [];

		/// <summary>The larger of the sums of its flows, as d3-sankey gives it.</summary>
		public double Value { get; set; }

		public int Column { get; set; }

		public string Color { get; set; } = "";

		/// <summary>The side of the bar its name stands at, or <see cref="SankeyNameSide.Middle"/> for over it.</summary>
		public SankeyNameSide Side { get; set; }

		public bool IsLarge { get; set; }

		public List<SankeyNameLine> Lines { get; set; } = [];

		public double TextHeight => Lines.Count * LineHeight;

		public SankeyPlace? Place { get; set; }

		public SankeyName? Name { get; set; }
	}

	private sealed class Step
	{
		private readonly SankeyDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly SankeyDiagramConfig _conf;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly string _family;
		private readonly SankeyDb _db;
		private readonly double _barWidth;
		private readonly List<Node> _nodes = [];

		/// <summary>The value of each flow as a part of the largest one's.</summary>
		private readonly double[] _weights;

		private readonly List<List<SankeyPlace>> _columns = [];

		/// <summary>The segments of each flow, from left to right.</summary>
		private readonly List<List<SankeySegment>> _segments = [];

		private double _left;
		private double _right;
		private double _pitch;
		private double _top;
		private double _height;

		public Step(SankeyDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_conf = context.Config.Sankey;
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			_db = SankeyDb.From(document);
			_barWidth = Math.Min(Given("nodeWidth", _conf.NodeWidth) ?? BarWidth, MostBarWidth);
			_weights = new double[_db.Links.Count];
		}

		private double Width => _left + ((_columns.Count - 1) * _pitch) + _barWidth + _right;

		public SankeyLayout Run()
		{
			if (_db.HasCircularLink())
			{
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, SankeyException.CircularLink, 0, 0));
			}

			ReadNodes();
			FindColumns();
			AddPlaces();
			PlaceColumns();
			SizePlaces();
			new SankeyLanes(_columns, _height, _checkpoint).Run();
			Trim();

			var title = _document.Title is { } given ? XyChartText.ShownOf(given) : null;
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, [], [], []);
			var tones = DiagramTones.Of(_context);
			var frame = FrameLayout.Of(words, Width, _height, tones, _family, _measurer, _checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, Width + (2 * margin), _height + (2 * margin), tones, _family, _measurer, _checkpoint);
			}

			var drawing = Draw(frame, frame.PictureX + margin, frame.PictureY + margin);
			return new SankeyLayout(frame.Width, _conf.UseMaxWidth ?? false ? null : frame.Height)
			{
				ViewBox = new SvgViewBox(0, 0, frame.Width, frame.Height),
				Enhanced = drawing,
			};
		}

		/// <summary>The value of a <c>sankey</c> setting, when the site or the diagram sets it.</summary>
		private double? Given(string name, double? value) =>
			value is { } number && double.IsFinite(number) && number > 0 && Sets(name) ? number : null;

		private bool Sets(string name)
		{
			var key = _context.Styles.Key;
			return key.Site.Initialized.Delta["sankey"]?[name] is not null || key.DocumentConfig["sankey"]?[name] is not null;
		}

		private void ReadNodes()
		{
			foreach (var id in _db.Nodes)
			{
				_nodes.Add(new Node(id));
			}

			var largest = 0.0;
			for (var i = 0; i < _weights.Length; i++)
			{
				var link = _db.Links[i];
				_nodes[link.Source].Out.Add(i);
				_nodes[link.Target].In.Add(i);
				_weights[i] = double.IsFinite(link.Value) ? Math.Max(0, link.Value) : 0;
				largest = Math.Max(largest, _weights[i]);
			}

			for (var i = 0; i < _weights.Length && largest > 0; i++)
			{
				_weights[i] /= largest;
			}

			var most = 0.0;
			foreach (var node in _nodes)
			{
				node.Value = Math.Max(Sum(node.In), Sum(node.Out));
				most = Math.Max(most, node.Value);
			}

			foreach (var node in _nodes)
			{
				node.IsLarge = node.Value >= most * LargePart;
			}

			double Sum(List<int> links)
			{
				var sum = 0.0;
				foreach (var link in links)
				{
					var value = _db.Links[link].Value;
					sum += double.IsNaN(value) ? 0 : value;
				}

				return sum;
			}
		}

		private double WeightOf(List<int> links)
		{
			var sum = 0.0;
			foreach (var link in links)
			{
				sum += _weights[link];
			}

			return sum;
		}

		/// <summary>The length of the longest way to each node, or from each node with <paramref name="back"/>.</summary>
		private int[] Distances(bool back)
		{
			var distances = new int[_nodes.Count];
			var left = new int[_nodes.Count];
			var ready = new List<int>();
			for (var i = 0; i < _nodes.Count; i++)
			{
				left[i] = (back ? _nodes[i].Out : _nodes[i].In).Count;
				if (left[i] == 0)
				{
					ready.Add(i);
				}
			}

			for (var at = 0; at < ready.Count; at++)
			{
				_checkpoint.Check();
				foreach (var link in back ? _nodes[ready[at]].In : _nodes[ready[at]].Out)
				{
					var next = back ? _db.Links[link].Source : _db.Links[link].Target;
					distances[next] = Math.Max(distances[next], distances[ready[at]] + 1);
					if (--left[next] == 0)
					{
						ready.Add(next);
					}
				}
			}

			return distances;
		}

		private void FindColumns()
		{
			var before = Distances(false);
			var last = 0;
			foreach (var distance in before)
			{
				last = Math.Max(last, distance);
			}

			var alignment = Sets("nodeAlignment") ? _conf.NodeAlignment : null;
			var after = alignment == "right" ? Distances(true) : [];
			for (var i = 0; i < _nodes.Count; i++)
			{
				var node = _nodes[i];
				node.Column = alignment switch
				{
					"right" => last - after[i],
					"left" or "center" => before[i],
					_ => node.Out.Count == 0 ? last : before[i],
				};
			}

			if (alignment is null or "center")
			{
				// What a source feeds is no source, so its column is known.
				foreach (var node in _nodes)
				{
					if (node.In.Count == 0)
					{
						var first = last;
						foreach (var link in node.Out)
						{
							first = Math.Min(first, _nodes[_db.Links[link].Target].Column);
						}

						node.Column = first - 1;
					}
				}
			}

			for (var i = 0; i <= last; i++)
			{
				_columns.Add([]);
			}

			foreach (var node in _nodes)
			{
				node.Side = node.In.Count == 0 ? SankeyNameSide.End : node.Out.Count == 0 && node.Column == last ? SankeyNameSide.Start : SankeyNameSide.Middle;
			}
		}

		private void AddPlaces()
		{
			for (var i = 0; i < _nodes.Count; i++)
			{
				var node = _nodes[i];
				node.Place = new SankeyPlace(i, node.Column, Math.Max(WeightOf(node.In), WeightOf(node.Out)), i);
				_columns[node.Column].Add(node.Place);
			}

			var lanes = 0;
			for (var i = 0; i < _weights.Length; i++)
			{
				_checkpoint.Check();
				var link = _db.Links[i];
				var segments = new List<SankeySegment>();
				var from = _nodes[link.Source].Place!;
				var to = _nodes[link.Target].Place!;
				var between = to.Column - from.Column - 1;
				if (lanes + between <= MostLanes)
				{
					lanes += between;
					for (var column = from.Column + 1; column < to.Column; column++)
					{
						var lane = new SankeyPlace(-1, column, _weights[i], link.Source);
						_columns[column].Add(lane);
						Join(lane);
					}
				}

				Join(to);
				_segments.Add(segments);

				void Join(SankeyPlace next)
				{
					var segment = new SankeySegment(from, next, i, _weights[i]);
					from.Out.Add(segment);
					next.In.Add(segment);
					segments.Add(segment);
					from = next;
				}
			}
		}

		/// <summary>Finds the distance between two columns and wraps the names to it.</summary>
		private void PlaceColumns()
		{
			var widest = 0.0;
			var word = 0.0;
			foreach (var node in _nodes)
			{
				_checkpoint.Check();
				node.Lines = Lines(node, WidestName);
				var width = WidthOf(node);
				if (node.Side == SankeyNameSide.End && node.Column == 0)
				{
					_left = Math.Max(_left, width + BesideGap);
				}
				else if (node.Side == SankeyNameSide.Start)
				{
					_right = Math.Max(_right, width + BesideGap);
				}
				else
				{
					widest = Math.Max(widest, width);
					word = Math.Max(word, WidestWord(node) + ColumnGap + (node.Side == SankeyNameSide.End ? _barWidth + BesideGap : 0));
				}
			}

			var gaps = _columns.Count - 1;
			var room = (PageWidth - _left - _right - _barWidth) / gaps;
			var wanted = gaps == 1 ? WidePitch : Math.Clamp(widest + _barWidth + (2 * ColumnGap), UsualPitch, WidePitch);
			_pitch = Math.Max(Math.Min(wanted, room), LeastPitch) + Math.Max(0, _barWidth - BarWidth);

			// A word is broken only where it is wider than the widest distance.
			_pitch = Math.Max(_pitch, Math.Min(word, WidePitch));
			if (Given("width", _conf.Width) is { } least)
			{
				_pitch = Math.Max(_pitch, (least - (2 * FrameLayout.Margin) - _left - _right - _barWidth) / gaps);
			}

			foreach (var node in _nodes)
			{
				_checkpoint.Check();
				if (node.Side == SankeyNameSide.Middle)
				{
					node.Lines = Lines(node, _pitch - ColumnGap);
				}
				else if (node.Side == SankeyNameSide.End && node.Column > 0)
				{
					node.Lines = Lines(node, _pitch - _barWidth - BesideGap - ColumnGap);
				}
			}
		}

		private double WidestWord(Node node)
		{
			var text = EntityCodes.Decode(node.Id);
			var font = NameFont(_family, node.IsLarge);
			var widest = 0.0;
			var start = 0;
			for (var i = 0; i <= text.Length; i++)
			{
				if (i == text.Length || char.IsWhiteSpace(text[i]))
				{
					widest = i > start ? Math.Max(widest, _measurer.Measure(text.AsSpan(start, i - start), font).Width) : widest;
					start = i + 1;
				}
			}

			return widest;
		}

		private static double WidthOf(Node node)
		{
			var width = 0.0;
			foreach (var line in node.Lines)
			{
				width = Math.Max(width, line.Width);
			}

			return width;
		}

		/// <summary>The name in lines of <paramref name="width"/> at most, with the value after its last word or under it.</summary>
		private List<SankeyNameLine> Lines(Node node, double width)
		{
			var font = NameFont(_family, node.IsLarge);
			var valueFont = NameFont(_family, false);
			var lines = new List<SankeyNameLine>();
			foreach (var words in WrappedText.Lines(EntityCodes.Decode(node.Id), width, font, _measurer, _checkpoint))
			{
				lines.Add(new SankeyNameLine(words, "", _measurer.Measure(words, font).Width));
			}

			if (!(_conf.ShowValues ?? true))
			{
				return lines;
			}

			var value = _conf.Prefix + ValueText(node.Value) + _conf.Suffix;
			var values = WrappedText.Lines(value, width, valueFont, _measurer, _checkpoint);
			if (values.Count == 1 && lines.Count > 0)
			{
				var after = lines[^1].Width + _measurer.Measure(" " + values[0], valueFont).Width;
				if (after <= width)
				{
					lines[^1] = new SankeyNameLine(lines[^1].Words, values[0], after);
					return lines;
				}
			}

			foreach (var part in values)
			{
				lines.Add(new SankeyNameLine("", part, _measurer.Measure(part, valueFont).Width));
			}

			return lines;
		}

		/// <summary>Finds the scale of the values, the room of each place and the height of the columns.</summary>
		private void SizePlaces()
		{
			var most = 0;
			var heaviest = 0.0;
			foreach (var column in _columns)
			{
				var weight = 0.0;
				foreach (var place in column)
				{
					weight += place.Weight;
					if (place.IsLane)
					{
						place.Gap = LaneGap;
						continue;
					}

					var node = _nodes[place.Node];
					place.Gap = NodeGap;
					place.Above = node.Side == SankeyNameSide.Middle && node.Lines.Count > 0 ? node.TextHeight + OverGap : 0;
					place.Least = node.Side == SankeyNameSide.Middle ? 0 : node.TextHeight;
				}

				most = Math.Max(most, column.Count);
				heaviest = Math.Max(heaviest, weight);
			}

			// Without a value there is nothing to scale, and every bar and flow has its least height.
			var scale = heaviest > 0 ? Math.Min(LeastFlows + (FlowsPerPlace * most), MostFlows) / heaviest : 0;
			_height = Size(scale);
			if (Given("height", _conf.Height) is { } given)
			{
				var least = given - (2 * FrameLayout.Margin);
				if (scale > 0 && _height < least)
				{
					// The height never shrinks as the scale grows, so halving finds the scale of a height.
					var (low, high) = (scale, scale * 2);
					while (Size(high) < least)
					{
						high *= 2;
					}

					for (var i = 0; i < 40; i++)
					{
						var middle = (low + high) / 2;
						(low, high) = Size(middle) < least ? (middle, high) : (low, middle);
					}

					_height = Size(high);
				}

				_height = Math.Max(_height, least);
			}
		}

		/// <summary>Gives each place and each flow its height at a scale, and returns the height the longest column needs.</summary>
		private double Size(double scale)
		{
			_checkpoint.Check();
			var height = 0.0;
			foreach (var column in _columns)
			{
				var needed = 0.0;
				foreach (var place in column)
				{
					place.Height = Math.Max(place.IsLane ? 1 : LeastBarHeight, place.Weight * scale);
					needed += place.Slot;
					foreach (var segment in place.Out)
					{
						segment.Width = segment.Weight * scale;
					}
				}

				height = Math.Max(height, needed);
			}

			return height;
		}

		/// <summary>Takes off the room over the highest place and under the lowest one, unless the height is the source's.</summary>
		private void Trim()
		{
			var (top, bottom) = (double.PositiveInfinity, double.NegativeInfinity);
			foreach (var column in _columns)
			{
				top = Math.Min(top, column[0].Y);
				bottom = Math.Max(bottom, column[^1].Y + column[^1].Slot - column[^1].Gap);
			}

			var least = (Given("height", _conf.Height) ?? 0) - (2 * FrameLayout.Margin);
			_height = Math.Max(bottom - top, least);
			_top = top - ((_height - (bottom - top)) / 2);
		}

		private SankeyLaneDrawing Draw(FrameLayout frame, double x, double y)
		{
			var parts = PartColors.Of(_context);
			FindColors(parts);
			var background = DiagramTones.BackgroundOf(_context.Config.ThemeVariables);
			var text = DiagramTones.TextOf(_context.Config.ThemeVariables, background);
			var areas = new List<SchemeColor> { background };
			var known = new HashSet<string>(StringComparer.Ordinal);
			foreach (var node in _nodes)
			{
				if (known.Add(node.Color))
				{
					var paint = parts.Paint(node.Color, PartStrength.Plain);
					areas.Add(SchemeColor.Mix(SchemeColor.FromKhroma(paint.Flow), background, paint.FlowOpacity));
				}
			}

			SchemeColor[] behind = [.. areas];
			var drawing = new SankeyLaneDrawing(
				frame,
				SchemeColor.Readable(text, behind, DiagramTones.TextContrast).Hex,
				SchemeColor.Readable(SchemeColor.Mix(text, background, 0.7), behind, DiagramTones.TextContrast).Hex);

			var order = new List<int>();
			for (var i = 0; i < _segments.Count; i++)
			{
				order.Add(i);
			}

			order.Sort((a, b) => _weights[a] != _weights[b] ? _weights[b].CompareTo(_weights[a]) : a.CompareTo(b));
			var between = new List<List<(SankeyFlowPart Part, double Width)>>();
			foreach (var _ in _columns)
			{
				between.Add([]);
			}

			foreach (var index in order)
			{
				var segments = _segments[index];
				var paint = parts.Paint(_nodes[_db.Links[index].Source].Color, PartStrength.Plain);
				var width = Math.Max(1, segments[0].Width);
				var flow = new SankeyFlow(SankeyAnimation.LinkId(index), width, paint.Flow, paint.FlowOpacity);
				var lift = (width - segments[0].Width) / 2;
				foreach (var segment in segments)
				{
					var part = new SankeyFlowPart(
						x + LeftOf(segment.From.Column) + _barWidth,
						y + segment.From.BarTop - _top + segment.FromOffset - lift,
						x + LeftOf(segment.To.Column),
						y + segment.To.BarTop - _top + segment.ToOffset - lift);
					flow.Parts.Add(part);
					between[segment.From.Column].Add((part, width));
				}

				drawing.Flows.Add(flow);
			}

			foreach (var node in _nodes)
			{
				var left = x + LeftOf(node.Column);
				var top = y + node.Place!.BarTop - _top;
				drawing.Bars.Add(new SankeyBar(node.Id, new ShapeBounds(left, top, left + _barWidth, top + node.Place.Height), node.Color));
			}

			PlaceNames(drawing, between);
			return drawing;
		}

		private double LeftOf(int column) => _left + (column * _pitch);

		/// <summary>The author's colour of each node, or the next of the ten, as mermaid.js gives them.</summary>
		private void FindColors(PartColors parts)
		{
			var plain = new List<Node>();
			foreach (var node in _nodes)
			{
				if (_conf.NodeColors is { } colors && colors.TryGetValue(node.Id, out var own) && SvgValues.IsAllowedPaint(own) && Themes.Khroma.TryRgba(own.Trim(), out _, out _, out _, out _))
				{
					node.Color = parts.Assign([own], [])[0];
				}
				else
				{
					plain.Add(node);
				}
			}

			var assigned = parts.Assign(new string?[plain.Count], []);
			for (var i = 0; i < assigned.Length; i++)
			{
				plain[i].Color = assigned[i];
			}
		}

		/// <summary>
		/// Stands each name at its bar. One over a bar ends at the bar's right side at first, where nothing else can be. Then it
		/// moves to the middle of the bar, or to the side where it covers less of the flows, unless another name or a bar is there.
		/// </summary>
		private void PlaceNames(SankeyLaneDrawing drawing, List<List<(SankeyFlowPart Part, double Width)>> between)
		{
			for (var i = 0; i < _nodes.Count; i++)
			{
				var node = _nodes[i];
				var bar = drawing.Bars[i].Box;
				if (node.Lines.Count == 0)
				{
					continue;
				}

				var middle = (bar.MinY + bar.MaxY - node.TextHeight) / 2;
				node.Name = node.Side switch
				{
					SankeyNameSide.End => NameOf(i, SankeyNameSide.End, bar.MinX - BesideGap, middle),
					SankeyNameSide.Start => NameOf(i, SankeyNameSide.Start, bar.MaxX + BesideGap, middle),
					_ => NameOf(i, SankeyNameSide.End, bar.MaxX, bar.MinY - OverGap - node.TextHeight),
				};
			}

			// A name that moved may have made room for the one before it, so each has a second try, from the last to the first.
			for (var i = 0; i < 2 * _nodes.Count; i++)
			{
				_checkpoint.Check();
				var index = i < _nodes.Count ? i : (2 * _nodes.Count) - 1 - i;
				var node = _nodes[index];
				if (node.Side != SankeyNameSide.Middle || node.Name is not { } name)
				{
					continue;
				}

				var bar = drawing.Bars[index].Box;
				var least = Cost(name);
				foreach (var side in new[] { SankeyNameSide.Middle, SankeyNameSide.End, SankeyNameSide.Start })
				{
					var x = side switch { SankeyNameSide.Middle => (bar.MinX + bar.MaxX) / 2, SankeyNameSide.End => bar.MaxX, _ => bar.MinX };
					var other = NameOf(index, side, x, name.Top);
					if (side != name.Side && Cost(other) is var cost && cost < least && IsFree(other.Box, index, drawing))
					{
						(node.Name, least) = (other, cost);
					}
				}

				double Cost(SankeyName at) =>
					Covered(at.Box, node.Column, between) + (at.Side switch { SankeyNameSide.Middle => 0, SankeyNameSide.End => 2, _ => 3 } * BetterSide);
			}

			foreach (var node in _nodes)
			{
				if (node.Name is { } name)
				{
					drawing.Names.Add(name);
				}
			}
		}

		private SankeyName NameOf(int node, SankeyNameSide side, double x, double top) => new(node, _nodes[node].IsLarge, _nodes[node].Lines, side, x, top);

		/// <summary>Whether no other name and no bar of the columns beside it is at <paramref name="box"/>.</summary>
		private bool IsFree(ShapeBounds box, int node, SankeyLaneDrawing drawing)
		{
			var column = _nodes[node].Column;
			for (var i = Math.Max(0, column - 1); i <= Math.Min(column + 1, _columns.Count - 1); i++)
			{
				foreach (var place in _columns[i])
				{
					if (place.IsLane || place.Node == node)
					{
						continue;
					}

					if (Meets(box, drawing.Bars[place.Node].Box) || (_nodes[place.Node].Name is { } name && Meets(box, name.Box)))
					{
						return false;
					}
				}
			}

			return true;
		}

		private static bool Meets(ShapeBounds a, ShapeBounds b) =>
			a.MinX - OverGap < b.MaxX && b.MinX - OverGap < a.MaxX && a.MinY < b.MaxY && b.MinY < a.MaxY;

		/// <summary>About how much of <paramref name="box"/> the flows at both sides of its column cover.</summary>
		private double Covered(ShapeBounds box, int column, List<List<(SankeyFlowPart Part, double Width)>> between)
		{
			var covered = 0.0;
			for (var i = Math.Max(0, column - 1); i <= column; i++)
			{
				foreach (var (part, width) in between[i])
				{
					if (Math.Min(part.Y1, part.Y2) >= box.MaxY || Math.Max(part.Y1, part.Y2) + width <= box.MinY || part.X1 >= box.MaxX || part.X2 <= box.MinX)
					{
						continue;
					}

					for (var k = 0; k < Samples; k++)
					{
						var from = part.X1 + ((part.X2 - part.X1) * SankeyFlowPart.Across((double)k / Samples));
						var to = part.X1 + ((part.X2 - part.X1) * SankeyFlowPart.Across((k + 1.0) / Samples));
						var top = part.Y1 + ((part.Y2 - part.Y1) * SankeyFlowPart.Down((k + 0.5) / Samples));
						var across = Math.Min(to, box.MaxX) - Math.Max(from, box.MinX);
						var down = Math.Min(top + width, box.MaxY) - Math.Max(top, box.MinY);
						covered += Math.Max(0, across) * Math.Max(0, down);
					}
				}
			}

			return covered;
		}
	}
}
