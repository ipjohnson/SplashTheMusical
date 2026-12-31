using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Mockups;

/// <summary>One drawing of the canvas: its boxes and texts in one state, and how far right of the first it is drawn.</summary>
internal sealed class MockupFrame(MockupNode root, MockupTexts texts, MockupState? state, double x)
{
	public MockupNode Root { get; } = root;

	public MockupTexts Texts { get; } = texts;

	public MockupState? State { get; } = state;

	public double X { get; } = x;

	/// <summary>What the animation ids of the frame's boxes start with, as <see cref="MockupDocument.PrefixOf"/> gives it.</summary>
	public string Prefix { get; init; } = "";
}

/// <summary>
/// A laid out mockup: one frame for the state the render names or for a source without states, a frame for each state
/// an animation the render plays shows, drawn over each other, and else a frame for each state, side by side with its
/// name under it. Every frame has the same canvas. The front matter's title is over the frames, in a band of
/// <see cref="MockupLayoutStep.TitleHeight"/> above the viewBox's 0.
/// </summary>
internal sealed class MockupLayout(List<MockupFrame> frames, double canvasWidth, double canvasHeight, double width, double height) : DiagramLayout(width, height)
{
	public List<MockupFrame> Frames { get; } = frames;

	/// <summary>The front matter's title, or <c>null</c>.</summary>
	public string? Title { get; init; }

	public double CanvasWidth { get; } = canvasWidth;

	public double CanvasHeight { get; } = canvasHeight;

	public MockupNode Root => Frames[0].Root;

	/// <summary>Whether the frames are the states an animation shows, drawn over each other without their names.</summary>
	public bool Stacked { get; init; }

	/// <summary>Of <see cref="Stacked"/> frames, the one the animation shows at its end, which a still output draws alone.</summary>
	public MockupFrame? Final { get; init; }

	/// <summary>
	/// The box of each element of every frame by its animation id, in the root's coordinates, which an animation's
	/// callouts and close focus read, or <c>null</c> until one reads it.
	/// </summary>
	public Dictionary<string, Rendering.Shapes.ShapeBounds>? Places { get; set; }

	public MockupTexts Texts => Frames[0].Texts;
}

/// <summary>Computes each element's style, gives PickwickTriplets a box for each element and each text, and runs it.</summary>
internal static class MockupLayoutStep
{
	/// <summary>The space between two states drawn in a row, and the height their names take under them.</summary>
	public const double FrameGap = 24;

	public const double LabelHeight = 28;

	/// <summary>The height of the band above the canvas that the title is drawn in.</summary>
	public const double TitleHeight = 32;

	public static MockupLayout Run(MockupDocument document, MockupRenderContext context)
	{
		MockupState? chosen = null;
		if (context.State is { } name)
		{
			string[] names = [.. document.States.ConvertAll(s => s.Name)];
			chosen = document.States.Find(s => s.Name == name)
				?? throw new MermaidParseException(MockupProblems.Error(
					MockupProblems.UnknownState,
					names.Length == 0 ? $"'{name}' is not a state. The source has no states." : $"'{name}' is not a state. The states are {MockupProblems.List(names)}.",
					0,
					0));
		}

		// An animation the render plays shows its states over each other, unless the render names one.
		var stacked = chosen is null && context.Shown is { Count: > 0 } && document.States.Count > 0;

		// Every state is laid out, also for a render of one, because the canvas is as tall as the tallest of them. The
		// elements of the states the render draws are held to MaxElements together, and each other state's on its own.
		var cascade = new MockupCascade(document, context.Report);
		var all = new List<MockupFrame>();
		var drawn = 0;
		if (document.States.Count == 0)
		{
			all.Add(Frame(document, cascade, null, context, ref drawn));
		}

		foreach (var state in document.States)
		{
			var draws = chosen is null ? !stacked || context.Shown!.Contains(state.Name) : ReferenceEquals(state, chosen);
			if (draws)
			{
				all.Add(Frame(document, cascade, state, context, ref drawn));
			}
			else
			{
				all.Add(Frame(document, cascade, state, context));
			}
		}

		var canvasHeight = 0.0;
		foreach (var frame in all)
		{
			canvasHeight = Math.Max(canvasHeight, frame.Root.Box.BoxHeight);
		}

		var frames = new List<MockupFrame>();
		foreach (var frame in all)
		{
			if (chosen is not null && (frame.State is null || !ReferenceEquals(frame.State, chosen)))
			{
				continue;
			}

			if (stacked && (frame.State is null || !context.Shown!.Contains(frame.State.Name)))
			{
				continue;
			}

			if (frame.Root.Box.BoxHeight != canvasHeight)
			{
				PwtLayout.Run(frame.Root.Box, document.CanvasWidth, canvasHeight, true, frame.Texts);
			}

			var x = stacked ? 0 : frames.Count * (document.CanvasWidth + FrameGap);
			frames.Add(new MockupFrame(frame.Root, frame.Texts, frame.State, x) { Prefix = frame.Prefix });
		}

		foreach (var (declaration, tag) in cascade.RunApproximations)
		{
			context.Report(new MermaidDiagnostic(
				DiagnosticSeverity.Warning,
				$"'{declaration.Property}: {declaration.Value}' is drawn without it on the run '{tag}'. A run is not a box, and takes only color, font-family, font-size, font-weight, font-style, text-decoration and background.",
				declaration.Line,
				declaration.Column)
			{ Code = MockupProblems.Approximated, Length = declaration.Length, File = declaration.File });
		}

		context.Checkpoint.Check();
		var row = stacked ? 1 : frames.Count;
		var width = (row * document.CanvasWidth) + ((row - 1) * FrameGap);
		var height = canvasHeight + (row > 1 ? LabelHeight : 0);
		var title = string.IsNullOrWhiteSpace(document.Title) ? null : document.Title.Trim();
		var top = title is null ? 0 : TitleHeight;
		var layout = new MockupLayout(frames, document.CanvasWidth, canvasHeight, width, height + top)
		{
			ViewBox = new SvgViewBox(0, -top, width, height + top),
			Title = title,
			Stacked = stacked,
			Final = stacked ? frames.Find(f => f.State?.Name == context.Final) ?? frames[0] : null,
		};
		MockupWarnings.Report(layout, cascade, context);
		return layout;
	}

	/// <summary>
	/// The canvas in one state, as tall as its own content unless the source gives the canvas a height. Its elements are
	/// held to <see cref="ResourceLimits.MaxElements"/>.
	/// </summary>
	public static MockupFrame Frame(MockupDocument document, MockupCascade cascade, MockupState? state, MockupRenderContext context)
	{
		var elements = 0;
		return Frame(document, cascade, state, context, ref elements);
	}

	/// <summary>The canvas in one state, whose elements <paramref name="elements"/> counts on from the states counted before it.</summary>
	private static MockupFrame Frame(MockupDocument document, MockupCascade cascade, MockupState? state, MockupRenderContext context, ref int elements)
	{
		var root = cascade.Root(document, IsDark(context.ThemeVariables), state, context.LookVariables);
		var texts = new MockupTexts(context.TextMeasurer);
		Build(root, texts, context, ref elements);
		CheckTables(root);
		PwtLayout.Run(root.Box, document.CanvasWidth, document.CanvasHeight ?? 0, document.CanvasHeight is not null, texts);
		return new MockupFrame(root, texts, state, 0) { Prefix = document.PrefixOf(state) };
	}

	/// <summary>Whether the look is a dark one: the theme says so with <c>darkMode</c>, or its background is dark.</summary>
	private static bool IsDark(MermaidValue? theme)
	{
		if (theme is not { Kind: MermaidValueKind.Mapping })
		{
			return false;
		}

		if (theme["darkMode"] is { } darkMode && PreambleParser.IsTruthy(darkMode))
		{
			return true;
		}

		return theme["background"] is { Kind: MermaidValueKind.String } background
			&& Khroma.TryRgba(background.String, out _, out _, out _, out var alpha)
			&& alpha > 0
			&& Khroma.IsDark(background.String);
	}

	/// <summary>Whether an element's text ends in an ellipsis where its box cuts it.</summary>
	public static bool Cuts(MockupStyle style) => style.Ellipsis && style.OverflowHidden && style.NoWrap;

	private static void Build(MockupNode node, MockupTexts texts, MockupRenderContext context, ref int elements)
	{
		context.Checkpoint.Check();
		if (node.Element is { } counted && ++elements > context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), elements, context.Limits.MaxElements, counted.Line, counted.Column);
		}

		var style = node.Style;
		var box = node.Box;
		box.Hidden = style.DisplayNone;
		box.Row = style.DirectionSet ? style.Row : style.Inline;
		box.Inline = style.Inline;
		box.InlineLines = style.Display is MockupDisplay.Default or MockupDisplay.Block;
		box.Grid = style.Display == MockupDisplay.Grid && node.Tag is not ("table" or "tr" or "thead" or "tbody" or "tfoot");
		box.GridColumnUnits = new PwtUnit[style.GridColumns.Length];
		box.GridColumnValues = new double[style.GridColumns.Length];
		for (var i = 0; i < style.GridColumns.Length; i++)
		{
			(box.GridColumnUnits[i], box.GridColumnValues[i]) = (style.GridColumns[i].Unit, style.GridColumns[i].Value);
		}

		box.GridColumnSpan = style.GridColumnSpan;
		box.Wrap = style.Wrap;
		box.Clips = style.OverflowHidden;
		box.Table = node.Tag == "table";
		box.RowGroup = node.Tag is "thead" or "tbody" or "tfoot";
		box.Caption = node.Tag == "caption";
		box.Legend = node.Tag == "legend";
		box.FixedLayout = style.FixedLayout;
		box.ColumnSpan = node.Element?.ColumnSpan ?? 1;
		box.VerticalAlign = style.VerticalAlign;
		box.Justify = style.Justify;
		box.AlignItems = style.AlignItems;
		box.AlignSelf = style.AlignSelf;
		box.RowGap = style.RowGap;
		box.ColumnGap = style.ColumnGap;
		box.Grow = style.Grow;
		box.Shrink = style.Shrink;
		(box.BasisUnit, box.BasisValue) = (style.Basis.Unit, style.Basis.Value);
		(box.WidthUnit, box.WidthValue) = (style.Width.Unit, style.Width.Value);
		(box.HeightUnit, box.HeightValue) = (style.Height.Unit, style.Height.Value);
		(box.MinWidthUnit, box.MinWidthValue) = (style.MinWidth.Unit, style.MinWidth.Value);
		(box.MinHeightUnit, box.MinHeightValue) = (style.MinHeight.Unit, style.MinHeight.Value);
		(box.MaxWidthUnit, box.MaxWidthValue) = (style.MaxWidth.Unit, style.MaxWidth.Value);
		(box.MaxHeightUnit, box.MaxHeightValue) = (style.MaxHeight.Unit, style.MaxHeight.Value);
		box.Position = style.Position;
		(box.TopUnit, box.TopValue) = (style.Offsets[0].Unit, style.Offsets[0].Value);
		(box.RightUnit, box.RightValue) = (style.Offsets[1].Unit, style.Offsets[1].Value);
		(box.BottomUnit, box.BottomValue) = (style.Offsets[2].Unit, style.Offsets[2].Value);
		(box.LeftUnit, box.LeftValue) = (style.Offsets[3].Unit, style.Offsets[3].Value);
		(box.PaddingTop, box.PaddingRight, box.PaddingBottom, box.PaddingLeft) = (style.Padding[0], style.Padding[1], style.Padding[2], style.Padding[3]);
		(box.MarginTop, box.MarginRight, box.MarginBottom, box.MarginLeft) = (style.Margin[0], style.Margin[1], style.Margin[2], style.Margin[3]);
		(box.MarginTopAuto, box.MarginRightAuto, box.MarginBottomAuto, box.MarginLeftAuto) = (style.MarginAuto[0], style.MarginAuto[1], style.MarginAuto[2], style.MarginAuto[3]);
		if (!box.Hidden && style.Position == PwtPosition.Absolute && Array.IndexOf(style.MarginAuto, true) >= 0)
		{
			throw Problem(MockupProblems.InvalidValue, node, "A box with 'position: absolute' takes no auto margin. Place it with its offsets, such as 'top: 0; right: 0'.");
		}
		(box.BorderTop, box.BorderRight, box.BorderBottom, box.BorderLeft) = (style.BorderUsed(0), style.BorderUsed(1), style.BorderUsed(2), style.BorderUsed(3));

		if (node.Element is { } element && MockupRenderer.ShownText(element) is { Length: > 0 } shown)
		{
			node.Shown = texts.Add(shown, style);
		}

		if (node.Element?.Text is { Length: > 0 } text)
		{
			// A text is a box of its own inside its element, as a browser wraps a flex container's text in an anonymous item.
			node.Children.Add(new MockupNode { Parent = node, Style = style, Run = texts.Add(text, style) });
		}
		else if (node.Element?.Runs is { } runs)
		{
			var pieces = new List<MockupPiece>();
			Pieces(node, runs, pieces);
			if (pieces.Count > 0)
			{
				node.Children.Add(new MockupNode { Parent = node, Style = style, Run = texts.Add(pieces, style) });
			}
		}

		var children = new PwtBox[node.Children.Count];
		var items = 0;
		for (var i = 0; i < children.Length; i++)
		{
			var child = node.Children[i];
			if (child.Tag == "li" && !child.Style.DisplayNone)
			{
				// An item that is not displayed takes no number, as CSS counts the items of an ol.
				items++;
				if (Marker(child.Style.ListStyle, items) is { } marker)
				{
					child.Marker = texts.Add(marker, child.Style);
				}
			}

			if (child.Run >= 0)
			{
				child.Box.Content = child.Run;
				if (Cuts(child.Style))
				{
					// A text cut with an ellipsis fills at most its element's content box, and the ellipsis ends there.
					child.Box.Clips = true;
					child.Box.MaxWidthUnit = PwtUnit.Percent;
					child.Box.MaxWidthValue = 100;
				}
			}
			else
			{
				Build(child, texts, context, ref elements);
			}

			children[i] = child.Box;
		}

		box.Children = children;
	}

	/// <summary>The marker of the <paramref name="number"/>th shown item of a list, without the space after it, or <c>null</c>.</summary>
	public static string? Marker(MockupListStyle style, int number) => style switch
	{
		MockupListStyle.Disc => "\u2022",
		MockupListStyle.Decimal => number.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".",
		_ => null,
	};

	/// <summary>
	/// The pieces of a line of runs, each in the style of the element or the run that holds it, with a space between two
	/// runs where <see cref="MockupRun.Spaced"/> puts one. A space is in the style of what holds both runs. A <c>br</c>
	/// is a break, with no space on either side.
	/// </summary>
	private static void Pieces(MockupNode holder, List<MockupRun> runs, List<MockupPiece> into)
	{
		var owner = holder.IsRun ? holder : null;
		var inline = 0;
		MockupRun? previous = null;
		foreach (var run in runs)
		{
			var node = run.Element is null ? null : holder.Inlines[inline++];
			if (run.IsBreak)
			{
				into.Add(new MockupPiece("", holder.Style, owner, isBreak: true));
				previous = null;
				continue;
			}

			if (MockupRun.First(run) == '\0')
			{
				continue;
			}

			if (previous is not null && MockupRun.Spaced(previous, run))
			{
				into.Add(new MockupPiece(" ", holder.Style, owner));
			}

			if (node is null)
			{
				into.Add(new MockupPiece(run.Text!, holder.Style, owner));
			}
			else if (node.Element!.Runs is { } inner)
			{
				Pieces(node, inner, into);
			}
			else
			{
				into.Add(new MockupPiece(node.Element.Text ?? "", node.Style, node));
			}

			previous = run;
		}
	}

	/// <summary>
	/// Refuses what a table's layout does not take, once the cascade has given every element its style: a frame on a
	/// row, a margin on a cell, a percentage width beside a column of automatic width, and a table inside a cell of a
	/// column of automatic width.
	/// </summary>
	private static void CheckTables(MockupNode node)
	{
		if (node.Box.Hidden)
		{
			return;
		}

		if (node.Tag == "table")
		{
			CheckTable(node);
		}

		foreach (var child in node.Children)
		{
			CheckTables(child);
		}
	}

	private static void CheckTable(MockupNode table)
	{
		var columns = 0;
		var rows = new List<List<(MockupNode Cell, int Start, int Span)>>();
		foreach (var row in Rows(table))
		{

			var style = row.Style;
			for (var side = 0; side < 4; side++)
			{
				if (style.BorderUsed(side) > 0 || style.Padding[side] != 0 || style.Margin[side] != 0 || style.MarginAuto[side])
				{
					throw Problem(MockupProblems.InvalidValue, row, "A row draws no border and has no padding or margin. Put them on its cells, such as 'td { border-bottom: 1px solid #ccc }'.");
				}
			}

			var cells = new List<(MockupNode, int, int)>();
			var column = 0;
			foreach (var cell in row.Children)
			{
				if (!cell.Box.InFlow)
				{
					continue;
				}

				for (var side = 0; side < 4; side++)
				{
					if (cell.Style.Margin[side] != 0 || cell.Style.MarginAuto[side])
					{
						throw Problem(MockupProblems.InvalidValue, cell, "A cell has no margin, because the cells of a table touch. Space what it holds with its padding.");
					}
				}

				var span = cell.Box.ColumnSpan;
				cells.Add((cell, column, span));
				column += span;
			}

			columns = Math.Max(columns, column);
			rows.Add(cells);
		}

		// A fixed table takes its columns from its first row, and an automatic one from every row.
		var isFixed = table.Style.FixedLayout && table.Style.Width.Unit != PwtUnit.Auto;
		var pixels = new bool[columns];
		var percents = new bool[columns];
		MockupNode? percent = null;
		for (var r = 0; r < rows.Count && (r == 0 || !isFixed); r++)
		{
			foreach (var (cell, start, span) in rows[r])
			{
				var width = cell.Style.Width.Unit;
				if (width == PwtUnit.Percent && span > 1 && !isFixed)
				{
					throw Problem(MockupProblems.InvalidValue, cell, "A cell that spans columns takes a width in pixels and not a percentage. Give the percentage to a cell of one column.");
				}

				if (width == PwtUnit.Percent)
				{
					percent ??= cell;
				}

				for (var i = start; i < start + span; i++)
				{
					pixels[i] |= width == PwtUnit.Px;
					percents[i] |= width == PwtUnit.Percent;
				}
			}
		}

		for (var i = 0; i < columns && percent is not null; i++)
		{
			if (!pixels[i] && !percents[i])
			{
				throw Problem(MockupProblems.InvalidValue, percent, $"A '{percent.Tag}' has a percentage width beside column {i + 1}, which has none. Give every column of the table a width, in pixels or as a percentage, or give this cell a width in pixels.");
			}
		}

		if (isFixed)
		{
			return;
		}

		foreach (var cells in rows)
		{
			foreach (var (cell, start, span) in cells)
			{
				var automatic = false;
				for (var i = start; i < start + span; i++)
				{
					automatic |= !pixels[i] && !percents[i];
				}

				if (automatic && InnerTable(cell) is { } inner)
				{
					throw Problem(MockupProblems.InvalidElement, inner, "A table inside a cell of a column of automatic width is not supported. Give the column a width in pixels on a cell, such as 'style: \"width: 240px\"', or give the outer table a width and 'table-layout: fixed'.");
				}
			}
		}
	}

	/// <summary>
	/// The rows of a table that take part in its layout, a row group's in its place, after refusing a frame on a group as
	/// on a row.
	/// </summary>
	private static List<MockupNode> Rows(MockupNode table)
	{
		var rows = new List<MockupNode>();
		foreach (var child in table.Children)
		{
			if (!child.Box.InFlow)
			{
				continue;
			}

			if (!child.Box.RowGroup)
			{
				rows.Add(child);
				continue;
			}

			for (var side = 0; side < 4; side++)
			{
				if (child.Style.BorderUsed(side) > 0 || child.Style.Padding[side] != 0 || child.Style.Margin[side] != 0 || child.Style.MarginAuto[side])
				{
					throw Problem(MockupProblems.InvalidValue, child, $"A '{child.Tag}' draws no border and has no padding or margin. Put them on its cells, such as '{child.Tag} th {{ border-bottom: 1px solid #ccc }}'.");
				}
			}

			foreach (var row in child.Children)
			{
				if (row.Box.InFlow)
				{
					rows.Add(row);
				}
			}
		}

		return rows;
	}

	/// <summary>The first shown table under <paramref name="node"/>.</summary>
	private static MockupNode? InnerTable(MockupNode node)
	{
		foreach (var child in node.Children)
		{
			if (child.Box.Hidden || child.Run >= 0)
			{
				continue;
			}

			if (child.Tag == "table")
			{
				return child;
			}

			if (InnerTable(child) is { } found)
			{
				return found;
			}
		}

		return null;
	}

	private static MermaidParseException Problem(string code, MockupNode node, string message) =>
		new(MockupProblems.Error(code, message, node.Element?.Line ?? 0, node.Element?.Column ?? 0, file: node.Element?.File));
}
