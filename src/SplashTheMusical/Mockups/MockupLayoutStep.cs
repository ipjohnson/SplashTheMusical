using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Mockups;

/// <summary>One drawing of the canvas: its boxes and texts in one state, and how far right of the first it is drawn.</summary>
internal sealed record MockupFrame(MockupNode Root, MockupTexts Texts, MockupState? State, double X);

/// <summary>
/// A laid out mockup: one frame for the state the render names or for a source without states, and else a frame for
/// each state, side by side with its name under it. Every frame has the same canvas. The front matter's title is over
/// the frames, in a band of <see cref="MockupLayoutStep.TitleHeight"/> above the viewBox's 0.
/// </summary>
internal sealed class MockupLayout(List<MockupFrame> frames, double canvasWidth, double canvasHeight, double width, double height) : DiagramLayout(width, height)
{
	public List<MockupFrame> Frames { get; } = frames;

	/// <summary>The front matter's title, or <c>null</c>.</summary>
	public string? Title { get; init; }

	public double CanvasWidth { get; } = canvasWidth;

	public double CanvasHeight { get; } = canvasHeight;

	public MockupNode Root => Frames[0].Root;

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

		// Every state is laid out, also for a render of one, because the canvas is as tall as the tallest of them.
		var cascade = new MockupCascade(document);
		var all = new List<MockupFrame>();
		if (document.States.Count == 0)
		{
			all.Add(Frame(document, cascade, null, context));
		}

		foreach (var state in document.States)
		{
			all.Add(Frame(document, cascade, state, context));
		}

		var canvasHeight = 0.0;
		foreach (var frame in all)
		{
			canvasHeight = Math.Max(canvasHeight, frame.Root.Box.BoxHeight);
		}

		var frames = new List<MockupFrame>();
		foreach (var frame in all)
		{
			if (chosen is not null && frame.State != chosen)
			{
				continue;
			}

			if (frame.Root.Box.BoxHeight != canvasHeight)
			{
				PwtLayout.Run(frame.Root.Box, document.CanvasWidth, canvasHeight, true, frame.Texts);
			}

			frames.Add(frame with { X = frames.Count * (document.CanvasWidth + FrameGap) });
		}

		context.Checkpoint.Check();
		var width = (frames.Count * document.CanvasWidth) + ((frames.Count - 1) * FrameGap);
		var height = canvasHeight + (frames.Count > 1 ? LabelHeight : 0);
		var title = string.IsNullOrWhiteSpace(document.Title) ? null : document.Title.Trim();
		var top = title is null ? 0 : TitleHeight;
		return new MockupLayout(frames, document.CanvasWidth, canvasHeight, width, height + top)
		{
			ViewBox = new SvgViewBox(0, -top, width, height + top),
			Title = title,
		};
	}

	/// <summary>The canvas in one state, as tall as its own content unless the source gives the canvas a height.</summary>
	public static MockupFrame Frame(MockupDocument document, MockupCascade cascade, MockupState? state, MockupRenderContext context)
	{
		var root = cascade.Root(document, IsDark(context.ThemeVariables), state);
		var texts = new MockupTexts(context.TextMeasurer);
		Build(root, texts, context);
		PwtLayout.Run(root.Box, document.CanvasWidth, document.CanvasHeight ?? 0, document.CanvasHeight is not null, texts);
		return new MockupFrame(root, texts, state, 0);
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

	private static void Build(MockupNode node, MockupTexts texts, MockupRenderContext context)
	{
		context.Checkpoint.Check();
		var style = node.Style;
		var box = node.Box;
		box.Hidden = style.DisplayNone;
		box.Row = style.Row;
		box.Wrap = style.Wrap;
		box.Clips = style.OverflowHidden;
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
		(box.BorderTop, box.BorderRight, box.BorderBottom, box.BorderLeft) = (style.BorderUsed(0), style.BorderUsed(1), style.BorderUsed(2), style.BorderUsed(3));

		if (node.Element is { } element && MockupRenderer.ShownText(element) is { Length: > 0 } shown)
		{
			node.Shown = texts.Add(shown, style);
		}

		if (node.Element is { Text: { Length: > 0 } text })
		{
			// A text is a box of its own inside its element, as a browser wraps a flex container's text in an anonymous item.
			node.Children.Add(new MockupNode { Parent = node, Style = style, Run = texts.Add(text, style) });
		}

		var children = new PwtBox[node.Children.Count];
		for (var i = 0; i < children.Length; i++)
		{
			var child = node.Children[i];
			if (child.Run >= 0)
			{
				child.Box.Content = child.Run;
				if (Cuts(child.Style))
				{
					// A text cut with an ellipsis fills at most its element's content box, and the ellipsis ends there.
					child.Box.Clips = true;
					(child.Box.MaxWidthUnit, child.Box.MaxWidthValue) = (PwtUnit.Percent, 100);
				}
			}
			else
			{
				Build(child, texts, context);
			}

			children[i] = child.Box;
		}

		box.Children = children;
	}
}
