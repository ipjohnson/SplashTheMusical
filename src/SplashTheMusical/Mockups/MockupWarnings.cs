using System.Text;
using InauguralSwim;
using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The warnings that come with a laid out mockup, for an author who cannot see the picture: a text its box cuts or
/// that runs past its box, a box drawn outside the canvas, text with a contrast under 4.5 to 1 on its background, and
/// a selector of the source's <c>style</c> that matches no element. Each is reported once for an element, however
/// many states draw it.
/// </summary>
internal sealed class MockupWarnings
{
	/// <summary>The contrast of WCAG 2's level AA for text.</summary>
	public const double MinContrast = 4.5;

	/// <summary>How far past its room a text or a box may reach before it is reported, so that rounding is not.</summary>
	private const double Tolerance = 1;

	/// <summary>The most characters of a text a message quotes.</summary>
	private const int Quoted = 40;

	private static readonly MockupColor Paper = new(255, 255, 255, 1);

	private readonly MockupLayout _layout;
	private readonly MockupRenderContext _context;
	private readonly HashSet<MockupElement> _cut = new(ReferenceEqualityComparer.Instance);
	private readonly HashSet<MockupElement> _outside = new(ReferenceEqualityComparer.Instance);
	private readonly HashSet<MockupElement> _faint = new(ReferenceEqualityComparer.Instance);
	private MockupTexts _texts;

	private MockupWarnings(MockupLayout layout, MockupRenderContext context)
	{
		_layout = layout;
		_context = context;
		_texts = layout.Texts;
	}

	/// <summary>Reports the warnings of the frames the layout draws, and the selectors no frame the cascade built matched.</summary>
	public static void Report(MockupLayout layout, MockupCascade cascade, MockupRenderContext context)
	{
		var warnings = new MockupWarnings(layout, context);
		foreach (var frame in layout.Frames)
		{
			warnings._texts = frame.Texts;
			warnings.Visit(frame.Root, 0, 0, clipped: false, blockClipped: false, outside: false, Paper);
		}

		foreach (var (selector, component) in cascade.Unmatched())
		{
			if (NamesDark(selector))
			{
				// A rule of the dark look matches in that look, and this render may be of the other.
				continue;
			}

			context.Report(MockupProblems.Warning(
				MockupProblems.UnmatchedRule,
				component is null
					? $"The selector '{selector.Text}' matches no element, so its rule draws nothing. Check its tags, classes and ids against the elements of body."
					: $"The selector '{selector.Text}' of {component}'s style matches no element, so its rule draws nothing. It reaches only the root of each use of {component}, which ':scope' selects, and what is under it, so check its tags, classes and ids against the body of {component} and what its uses give its slots.",
				selector.Line,
				selector.Column));
		}
	}

	private static bool NamesDark(MockupSelector selector)
	{
		foreach (var compound in selector.Compounds)
		{
			if (compound.Classes.Contains("dark"))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Checks a box and what is under it. A box inside one that clips cannot be drawn outside the canvas, and nor can
	/// what is under a box already reported, except a positioned box. An absolute box is clipped as the content of its
	/// containing block is, which <paramref name="blockClipped"/> says.
	/// </summary>
	private void Visit(MockupNode node, double originX, double originY, bool clipped, bool blockClipped, bool outside, MockupColor background)
	{
		var box = node.Box;
		if (box.Hidden)
		{
			return;
		}

		var style = node.Style;
		var x = originX + box.X + box.ShiftX;
		var y = originY + box.Y + box.ShiftY;
		if (node.Run >= 0)
		{
			if (!style.VisibilityHidden && node.Parent is { Element: { } owner } parent)
			{
				CheckText(node, owner, parent, originX, originY, x, y, background);
			}

			return;
		}

		var shown = !style.VisibilityHidden;
		var positioned = node.Parent is not null && style.Position != PwtPosition.Static;
		if (positioned)
		{
			clipped = style.Position == PwtPosition.Absolute ? blockClipped : clipped;
			outside = false;
		}

		if (shown)
		{
			var fill = style.Resolve(style.Background);
			if (fill.A > 0)
			{
				background = Over(fill, background);
			}
		}

		if (shown && node.Element is { } element)
		{
			if (!clipped && !outside && Outside(element, x, y, box.BoxWidth, box.BoxHeight))
			{
				outside = true;
			}

			if (element.DrawsPart && node.Shown >= 0)
			{
				CheckField(node, element, background);
			}
		}

		clipped |= style.OverflowHidden;
		if (positioned || node.Parent is null)
		{
			blockClipped = clipped;
		}

		foreach (var child in node.Children)
		{
			Visit(child, x, y, clipped, blockClipped, outside, background);
		}
	}

	/// <summary>Reports a box that reaches past an edge of the canvas, and gives whether it did.</summary>
	private bool Outside(MockupElement element, double x, double y, double width, double height)
	{
		var canvasWidth = _layout.CanvasWidth;
		var canvasHeight = _layout.CanvasHeight;
		var edges = new List<string>();
		if (x < -Tolerance)
		{
			edges.Add($"starts {Pixels(-x)} px left of it");
		}

		if (x + width > canvasWidth + Tolerance)
		{
			edges.Add($"ends {Pixels(x + width - canvasWidth)} px right of it");
		}

		if (y < -Tolerance)
		{
			edges.Add($"starts {Pixels(-y)} px above it");
		}

		if (y + height > canvasHeight + Tolerance)
		{
			edges.Add($"ends {Pixels(y + height - canvasHeight)} px below it");
		}

		if (edges.Count == 0)
		{
			return false;
		}

		if (_outside.Add(element))
		{
			var canvas = x + width > canvasWidth + Tolerance
				? $", or give the canvas room for it, such as 'canvas: {{ width: {Pixels(Math.Ceiling(x + width))} }}'"
				: "";
			var crossed = edges.ToArray();
			_context.Report(MockupProblems.Warning(
				MockupProblems.OffCanvas,
				$"'{Key(element)}' is drawn outside the canvas of {Pixels(canvasWidth)} by {Pixels(canvasHeight)} px: it {MockupProblems.List(crossed)}. Make it smaller or move it{canvas}.",
				element.Line,
				element.Column) with
			{ File = element.File });
		}

		return true;
	}

	/// <summary>
	/// A text of an element: cut by an ellipsis, wider or taller than the element's content box, or pushed past it, and
	/// its contrast on the background under it. <paramref name="parentX"/> and <paramref name="parentY"/> are where the
	/// element's box is drawn.
	/// </summary>
	private void CheckText(MockupNode node, MockupElement owner, MockupNode parent, double parentX, double parentY, double x, double y, MockupColor background)
	{
		var style = node.Style;
		var box = node.Box;
		var run = node.Run;
		var text = _texts.Text(run);
		var lines = _texts.Lines(run, box.BoxWidth);
		var widest = 0.0;
		var drawnLeft = double.MaxValue;
		var drawnRight = double.MinValue;
		for (var i = 0; i < lines.Count; i++)
		{
			var width = lines[i].Width;
			widest = Math.Max(widest, width);
			var left = width > box.BoxWidth + 0.01 ? x : style.TextAlign switch
			{
				MockupTextAlign.Center => x + ((box.BoxWidth - width) / 2),
				MockupTextAlign.Right => x + box.BoxWidth - width,
				_ => x,
			};
			drawnLeft = Math.Min(drawnLeft, left);
			drawnRight = Math.Max(drawnRight, left + width);
		}

		var outer = parent.Box;
		var contentLeft = parentX + outer.BorderLeft + outer.PaddingLeft;
		var contentTop = parentY + outer.ContentTop;
		var contentWidth = Math.Max(0, outer.BoxWidth - outer.FrameWidth);
		var contentHeight = Math.Max(0, outer.BoxHeight - outer.FrameHeight);
		var height = lines.Count == 0 ? 0 : lines[^1].Top + lines[^1].Height;
		var how = parent.Style.OverflowHidden ? "is cut" : "runs past it";
		string? cut = null;
		if (MockupLayoutStep.Cuts(style) && widest > box.BoxWidth + Tolerance)
		{
			cut = $"is {Pixels(widest)} px wide in a box of {Pixels(box.BoxWidth)} px, and is cut with an ellipsis";
		}
		else if (widest > contentWidth + Tolerance)
		{
			cut = $"is {Pixels(widest)} px wide in a box of {Pixels(contentWidth)} px, and {how}";
		}
		else if (lines.Count > 0 && (drawnLeft < contentLeft - Tolerance || drawnRight > contentLeft + contentWidth + Tolerance))
		{
			var past = Math.Max(contentLeft - drawnLeft, drawnRight - contentLeft - contentWidth);
			cut = $"is {Pixels(widest)} px wide and is placed {Pixels(past)} px past the side of its box of {Pixels(contentWidth)} px, and {how}";
		}
		else if (y + height > contentTop + contentHeight + Tolerance)
		{
			cut = $"is {lines.Count} {(lines.Count == 1 ? "line" : "lines")}, {Pixels(height)} px tall, in a box {Pixels(contentHeight)} px tall, and {how}";
		}

		if (cut is not null && _cut.Add(owner))
		{
			_context.Report(MockupProblems.Warning(
				MockupProblems.TextCut,
				$"The text '{Quote(text)}' {cut}. Give its box more room, or the text fewer words.",
				owner.Line,
				owner.Column) with
			{ File = owner.File });
		}

		CheckContrast(owner, text, style.Color, background);
	}

	/// <summary>A control's value or placeholder, or an img's alt, that its box cuts, and the contrast of a value.</summary>
	private void CheckField(MockupNode node, MockupElement element, MockupColor background)
	{
		var box = node.Box;
		var run = node.Shown;
		var text = _texts.Text(run);
		var width = Math.Max(0, box.BoxWidth - box.FrameWidth);
		var height = Math.Max(0, box.BoxHeight - box.FrameHeight);
		string? cut = null;
		if (element.Tag == "textarea")
		{
			var lines = _texts.Lines(run, width);
			var lineHeight = _texts.LineHeight(run);
			var fits = Math.Max(1, (int)Math.Floor((height + 0.01) / lineHeight));
			if (lines.Count > fits)
			{
				cut = $"is {lines.Count} lines in a textarea that shows {fits}, and the rest is cut";
			}
		}
		else
		{
			var room = element.Tag == "select" ? Math.Max(0, width - Math.Max(0, MockupRenderer.Chevron - box.PaddingRight)) : width;
			var textWidth = _texts.Width(run, text);
			if (textWidth > room + Tolerance)
			{
				cut = $"is {Pixels(textWidth)} px wide in a box of {Pixels(room)} px, and is cut with an ellipsis";
			}
		}

		if (cut is not null && _cut.Add(element))
		{
			_context.Report(MockupProblems.Warning(
				MockupProblems.TextCut,
				$"The text '{Quote(text)}' {cut}. Give its box more room, or the text fewer words.",
				element.Line,
				element.Column) with
			{ File = element.File });
		}

		// A placeholder and an alt are drawn dimmed on purpose, so only a value is held to the contrast.
		if (element.Tag != "img" && element.ShowsValue)
		{
			CheckContrast(element, text, node.Style.Color, background);
		}
	}

	private void CheckContrast(MockupElement element, string text, MockupColor color, MockupColor background)
	{
		if (color.A <= 0)
		{
			return;
		}

		var drawn = Over(color, background);
		var ratio = Contrast(drawn, background);
		if (ratio < MinContrast && _faint.Add(element))
		{
			_context.Report(MockupProblems.Warning(
				MockupProblems.LowContrast,
				$"The text '{Quote(text)}' is {Rgb(drawn)} on {Rgb(background)}, a contrast of {JsNumber.ToString(Math.Floor(ratio * 10) / 10)} to 1, under {JsNumber.ToString(MinContrast)} to 1. Give it a darker or a lighter color, or its box another background.",
				element.Line,
				element.Column) with
			{ File = element.File });
		}
	}

	/// <summary><paramref name="color"/> painted over an opaque <paramref name="under"/>.</summary>
	private static MockupColor Over(MockupColor color, MockupColor under)
	{
		var a = Math.Clamp(color.A, 0, 1);
		return new MockupColor(
			(color.R * a) + (under.R * (1 - a)),
			(color.G * a) + (under.G * (1 - a)),
			(color.B * a) + (under.B * (1 - a)),
			1);
	}

	/// <summary>The contrast ratio of WCAG 2, from 1 to 21.</summary>
	public static double Contrast(MockupColor a, MockupColor b)
	{
		var (first, second) = (Luminance(a), Luminance(b));
		var (light, dark) = first >= second ? (first, second) : (second, first);
		return (light + 0.05) / (dark + 0.05);
	}

	/// <summary>The relative luminance of WCAG 2.</summary>
	private static double Luminance(MockupColor color) =>
		(0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));

	private static double Linear(double channel)
	{
		var c = Math.Clamp(channel, 0, 255) / 255;
		return c <= 0.04045 ? c / 12.92 : JsMath.Pow((c + 0.055) / 1.055, 2.4);
	}

	private static string Rgb(MockupColor color) =>
		$"rgb({Channel(color.R)}, {Channel(color.G)}, {Channel(color.B)})";

	private static int Channel(double value) => (int)Math.Round(Math.Clamp(value, 0, 255));

	private static string Pixels(double value) => JsNumber.ToString(Math.Round(value));

	private static string Key(MockupElement element)
	{
		var key = new StringBuilder();
		MockupWriter.WriteKey(key, element);
		return key.ToString();
	}

	private static string Quote(string text)
	{
		if (text.Length <= Quoted)
		{
			return text;
		}

		var keep = char.IsHighSurrogate(text[Quoted - 2]) ? Quoted - 2 : Quoted - 1;
		return string.Concat(text.AsSpan(0, keep), MockupTexts.Ellipsis);
	}
}
