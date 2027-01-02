using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;
using D3Node = global::SplashTheMusical.Layout.Treemaps.TreemapNode;
using D3Treemap = global::SplashTheMusical.Layout.Treemaps.Treemap;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// Lays a treemap with <c>%% @view bars</c> out as bars from one line on one scale. Each group has a bar for its sum, and
/// under it, further in, a bar for each thing it holds, the largest first. The names stand in a column at the left, and the
/// value and the share of the whole at the end of each bar.
/// </summary>
/// <remarks>
/// The sums and the order are those of the treemap itself, from <see cref="D3Treemap.Sum"/> and
/// <see cref="D3Treemap.SortByValue"/>. The values of a group past the eighth join into one bar. A treemap with an animation
/// joins none, because a step may name each of them.
/// </remarks>
internal static class TreemapBarsLayoutStep
{
	/// <summary>The values of a group that have a bar of their own when it has more than one past them.</summary>
	public const int MostValues = 8;

	private const double PictureWidth = 760;
	private const double NameWidth = 240;
	private const double Indent = 16;

	/// <summary>The most that the names of the innermost level are moved in.</summary>
	private const double MostIndent = 96;
	private const double NameGap = 12;

	/// <summary>The least room for the longest bar.</summary>
	private const double LeastPlot = 240;
	private const double NumberGap = 8;
	private const double GroupHeight = 16;
	private const double ValueHeight = 12;
	private const double RowGap = 8;
	private const double GroupGap = 4;
	private const double TopGap = 12;

	/// <summary>The length of a bar for zero, so it can be told from no bar.</summary>
	private const double LeastLength = 1.5;
	private const double PaleTint = 0.3;

	public static FontSpec Font(TreemapBarTextKind kind, string family) => kind switch
	{
		TreemapBarTextKind.Group => new(family, 13, 700),
		TreemapBarTextKind.Name => new(family, 13),
		TreemapBarTextKind.Sum => new(family, 12, 700),
		_ => new(family, 12),
	};

	public static double LineHeight(TreemapBarTextKind kind) => kind is TreemapBarTextKind.Group or TreemapBarTextKind.Name ? 16 : 15;

	public static TreemapLayout Run(TreemapDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	/// <summary>A bar before it has a place.</summary>
	private sealed class Row(TreemapNode? node, double value, int depth, bool isGroup, string name)
	{
		/// <summary>The node, or <c>null</c> for joined values.</summary>
		public TreemapNode? Node { get; } = node;

		public double Value { get; } = value;

		/// <summary>The groups it is in.</summary>
		public int Depth { get; } = depth;

		public bool IsGroup { get; } = isGroup;

		public string Name { get; } = name;

		public TreemapBarTextKind NameKind => IsGroup ? TreemapBarTextKind.Group : TreemapBarTextKind.Name;

		public TreemapBarTextKind ValueKind => IsGroup ? TreemapBarTextKind.Sum : TreemapBarTextKind.Value;

		public List<string> Lines { get; set; } = [];

		public string? ValueText { get; set; }

		public double ValueWidth { get; set; }

		public string? ShareText { get; set; }

		public double ShareWidth { get; set; }

		public double NumbersWidth => ValueWidth + (ValueWidth > 0 && ShareWidth > 0 ? NumberGap : 0) + ShareWidth;

		public double Height => Math.Max(Lines.Count * LineHeight(NameKind), IsGroup ? GroupHeight : ValueHeight);
	}

	private sealed class Step
	{
		private readonly TreemapDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly TreemapConfig _config;
		private readonly string _family;
		private readonly Dictionary<D3Node, TreemapNode> _nodes = new(ReferenceEqualityComparer.Instance);
		private readonly List<Row> _rows = [];
		private readonly bool _joins;
		private double _whole;

		public Step(TreemapDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_config = TreemapConfig.Of(context.Styles);
			_family = Mermaid.FontFamily(context.Config);
			_joins = document.Animation is null;
		}

		public TreemapLayout Run()
		{
			var root = new D3Node(0);
			TreemapLayoutStep.Build(_document.Nodes, root, _nodes, _context);
			D3Treemap.Sum(root);
			D3Treemap.SortByValue(root);
			_whole = root.Value;
			AddRows(root, 0);
			var deepest = WriteTexts();

			var indent = Math.Min(Indent, MostIndent / Math.Max(1, deepest));
			var names = 0.0;
			foreach (var row in _rows)
			{
				var font = Font(row.NameKind, _family);
				row.Lines = WrappedText.Lines(row.Name, NameWidth - (row.Depth * indent), font, _context.TextMeasurer, _context.Checkpoint, tags: false);
				names = Math.Max(names, (row.Depth * indent) + WrappedText.Widest(row.Lines, font, _context.TextMeasurer));
			}

			var start = _rows.Count == 0 ? 0 : Math.Ceiling(names) + NameGap;
			var width = PictureWidth;
			foreach (var row in _rows)
			{
				width = Math.Max(width, Math.Ceiling(start + LeastPlot + NumberGap + row.NumbersWidth));
			}

			var (tops, height) = Tops();
			var title = (string.IsNullOrEmpty(_document.DiagramTitle) ? _document.Title : _document.DiagramTitle) is { } given ? XyChartText.ShownOf(given) : null;
			var tones = DiagramTones.Of(_context);
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title, [], [], []);
			var frame = FrameLayout.Of(words, width, height, tones, _family, _context.TextMeasurer, _context.Checkpoint);
			var margin = 0.0;
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), tones, _family, _context.TextMeasurer, _context.Checkpoint);
			}

			var drawing = new TreemapBarsDrawing(frame, Math.Min(_context.Look.CornerRadius ?? 2, 4));
			var rules = new TreemapLayoutStep.ElementRules();
			Draw(drawing, rules, tones, frame.PictureX + margin, frame.PictureY + margin, start, width, indent, tops);
			return new TreemapLayout(frame.Width, _config.UseMaxWidth ? null : frame.Height, new SvgViewBox(0, 0, frame.Width, frame.Height))
			{
				Bars = drawing,
				StyleClasses = TreemapLayoutStep.Classes(_document),
				Rules = rules.Rules,
			};
		}

		/// <summary>Adds a row for each child of <paramref name="group"/>, with what the child holds after it, and one for the values that join.</summary>
		private void AddRows(D3Node group, int depth)
		{
			var values = 0;
			foreach (var child in group.Children)
			{
				values += child.HasChildren ? 0 : 1;
			}

			// One value past the eighth keeps its bar, because a bar that holds it alone would only hide its name.
			var own = _joins && values > MostValues + 1 ? MostValues : values;
			var (drawn, joined) = (0, 0.0);
			foreach (var child in group.Children)
			{
				_context.Checkpoint.Check();
				if (!child.HasChildren && ++drawn > own)
				{
					joined += child.Value;
					continue;
				}

				var node = _nodes[child];
				_rows.Add(new Row(node, child.Value, depth, child.HasChildren, TreemapLayoutStep.Collapse(node.Name)));
				if (child.HasChildren)
				{
					AddRows(child, depth + 1);
				}
			}

			if (values > own)
			{
				_rows.Add(new Row(null, joined, depth, false, string.Create(CultureInfo.InvariantCulture, $"{values - own} more")));
			}
		}

		/// <summary>Gives each row its value and its share, and returns the depth of the deepest one.</summary>
		private int WriteTexts()
		{
			var format = TreemapValueFormat.For(_config.ValueFormat, _context.Limits.MaxOutputLength);
			var shared = double.IsFinite(_whole) && _whole > 0;
			var decimals = false;
			foreach (var row in _rows)
			{
				decimals |= shared && Math.Abs(Percent(row) - Math.Round(Percent(row))) > 1e-9;
			}

			var deepest = 0;
			foreach (var row in _rows)
			{
				deepest = Math.Max(deepest, row.Depth);
				if (_config.ShowValues)
				{
					row.ValueText = TreemapLayoutStep.Collapse(format.Format(row.Value));
					row.ValueWidth = _context.TextMeasurer.Measure(row.ValueText, Font(row.ValueKind, _family)).Width;
				}

				if (shared)
				{
					row.ShareText = ShareOf(Percent(row), decimals);
					row.ShareWidth = _context.TextMeasurer.Measure(row.ShareText, Font(TreemapBarTextKind.Share, _family)).Width;
				}
			}

			return deepest;
		}

		private double Percent(Row row) => row.Value / _whole * 100;

		/// <summary>A share in words. Every share of a treemap has one decimal, or none has.</summary>
		private static string ShareOf(double percent, bool decimals) =>
			percent is > 0 and < 0.05 ? "<0.1%"
				: D3Format.ToFixed(percent, decimals ? 1 : 0) + "%";

		/// <summary>The top of each row and the height of them all.</summary>
		private (double[] Tops, double Height) Tops()
		{
			var tops = new double[_rows.Count];
			var y = 0.0;
			for (var i = 0; i < _rows.Count; i++)
			{
				var row = _rows[i];
				if (i > 0)
				{
					var before = _rows[i - 1];
					var parts = row.IsGroup || row.Depth < before.Depth;
					y += RowGap + (!parts ? 0 : row.Depth == 0 ? TopGap : GroupGap);
				}

				tops[i] = y;
				y += row.Height;
			}

			return (tops, y);
		}

		/// <summary>The length of a bar for one, at which the longest bar with its numbers ends at the right.</summary>
		private double Scale(double start, double width)
		{
			var scale = double.PositiveInfinity;
			foreach (var row in _rows)
			{
				if (row.Value > 0)
				{
					scale = Math.Min(scale, (width - start - NumberGap - row.NumbersWidth) / row.Value);
				}
			}

			return double.IsFinite(scale) ? scale : 0;
		}

		private void Draw(
			TreemapBarsDrawing drawing,
			TreemapLayoutStep.ElementRules rules,
			DiagramTones tones,
			double left,
			double top,
			double start,
			double width,
			double indent,
			double[] tops)
		{
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(_context.Config.ThemeVariables, "background"), SchemeColor.White);
			var color = SchemeColor.FromKhroma(tones.Series[0]);
			SeriesPaint Paint(BarTexture texture) => new(color.Hex, SchemeColor.Mix(color, background, PaleTint).Hex, background.Hex) { Texture = texture };
			var (group, single, joined) = (Paint(BarTexture.Solid), Paint(BarTexture.Pale), Paint(BarTexture.Striped));
			var (text, quiet) = (tones[DiagramTone.Plain].Text, tones[DiagramTone.Muted].Text);
			var ids = TreemapAnimation.Ids(_document);
			var classes = TreemapLayoutStep.ClassStyles(_document);
			var scale = Scale(start, width);
			for (var i = 0; i < _rows.Count; i++)
			{
				_context.Checkpoint.Check();
				var row = _rows[i];
				var middle = top + tops[i] + (row.Height / 2);
				var length = row.Value * scale;
				length = double.IsFinite(length) ? Math.Max(length, LeastLength) : LeastLength;
				var half = (row.IsGroup ? GroupHeight : ValueHeight) / 2;
				var box = new ShapeBounds(left + start, middle - half, left + start + length, middle + half);

				var nameWidth = WrappedText.Widest(row.Lines, Font(row.NameKind, _family), _context.TextMeasurer);
				var name = Text(row.NameKind, row.Lines, left + (row.Depth * indent), middle, nameWidth, row.Node is null ? quiet : text);
				var x = box.MaxX + NumberGap;
				TreemapBarText? value = null;
				if (row.ValueWidth > 0)
				{
					value = Text(row.ValueKind, [row.ValueText!], x, middle, row.ValueWidth, text);
					x += row.ValueWidth + NumberGap;
				}

				var share = row.ShareText is { } percent ? Text(TreemapBarTextKind.Share, [percent], x, middle, row.ShareWidth, quiet) : null;
				string? rectClass = null;
				var outline = tones[DiagramTone.Muted].Outline;
				if (row.Node?.ClassName is { } cls)
				{
					var styles = TreemapLayoutStep.Styles2String(classes.GetValueOrDefault(cls));
					rectClass = styles.NodeStyles.Length > 0 ? rules.For(styles.NodeStyles, important: true, colorAsFill: false) : null;
					outline = styles.BorderStyles.Contains("stroke:", StringComparison.Ordinal) ? null : outline;
				}

				var bar = new TreemapBar(box, row.Node is null ? joined : row.IsGroup ? group : single, name, value, share)
				{
					Id = row.Node is { } node ? ids[node] : null,
					RectClass = rectClass,
					RectOutline = outline,
				};
				drawing.Bars.Add(bar);
				if (bar.Id is { } id)
				{
					drawing.ById[id] = bar;
				}
			}
		}

		private static TreemapBarText Text(TreemapBarTextKind kind, List<string> lines, double x, double middle, double width, string color)
		{
			var half = lines.Count * LineHeight(kind) / 2;
			return new TreemapBarText(kind, lines, new ShapeBounds(x, middle - half, x + width, middle + half), color);
		}
	}
}
