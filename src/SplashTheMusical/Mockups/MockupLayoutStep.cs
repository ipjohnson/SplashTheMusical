using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Mockups;

/// <summary>The canvas of a laid out mockup with every box under it, and the texts the boxes hold.</summary>
internal sealed class MockupLayout(MockupNode root, MockupTexts texts, double width, double height) : DiagramLayout(width, height)
{
	public MockupNode Root { get; } = root;

	public MockupTexts Texts { get; } = texts;
}

/// <summary>Computes each element's style, gives PickwickTriplets a box for each element and each text, and runs it.</summary>
internal static class MockupLayoutStep
{
	public static MockupLayout Run(MockupDocument document, DiagramRenderContext context)
	{
		var dark = IsDark(context.Config.ThemeVariables);
		var root = new MockupCascade(document).Root(document, dark);
		var texts = new MockupTexts(context.TextMeasurer);
		Build(root, texts, context);
		PwtLayout.Run(root.Box, document.CanvasWidth, document.CanvasHeight ?? 0, document.CanvasHeight is not null, texts);
		context.Checkpoint.Check();
		return new MockupLayout(root, texts, document.CanvasWidth, root.Box.BoxHeight)
		{
			ViewBox = new SvgViewBox(0, 0, document.CanvasWidth, root.Box.BoxHeight),
		};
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

	private static void Build(MockupNode node, MockupTexts texts, DiagramRenderContext context)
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
		(box.PaddingTop, box.PaddingRight, box.PaddingBottom, box.PaddingLeft) = (style.Padding[0], style.Padding[1], style.Padding[2], style.Padding[3]);
		(box.MarginTop, box.MarginRight, box.MarginBottom, box.MarginLeft) = (style.Margin[0], style.Margin[1], style.Margin[2], style.Margin[3]);
		(box.BorderTop, box.BorderRight, box.BorderBottom, box.BorderLeft) = (style.BorderUsed(0), style.BorderUsed(1), style.BorderUsed(2), style.BorderUsed(3));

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
