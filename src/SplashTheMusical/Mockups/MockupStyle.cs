using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Mockups;

/// <summary>A colour with channels from 0 to 255 and an alpha from 0 to 1, or <c>currentColor</c>.</summary>
internal readonly struct MockupColor(double r, double g, double b, double a, bool current = false)
{
	public double R { get; } = r;

	public double G { get; } = g;

	public double B { get; } = b;

	public double A { get; init; } = a;

	public bool Current { get; } = current;

	public static MockupColor Transparent { get; } = new(0, 0, 0, 0);

	public static MockupColor CurrentColor { get; } = new(0, 0, 0, 1, true);

	public bool Same(MockupColor other) => R == other.R && G == other.G && B == other.B && A == other.A && Current == other.Current;
}

internal readonly struct MockupLength(PwtUnit unit, double value)
{
	public PwtUnit Unit { get; } = unit;

	public double Value { get; } = value;

	public static MockupLength Auto { get; } = new(PwtUnit.Auto, 0);
}

internal enum MockupBorderStyle
{
	None,
	Solid,
	Dashed,
	Dotted,
}

internal enum MockupTextAlign
{
	Left,
	Center,
	Right,
}

/// <summary>
/// CSS's <c>display</c> of the subset. <see cref="Default"/> is a box no rule gives a <c>display</c>, a flex column as
/// every box is, which puts inline boxes in lines as <see cref="Block"/> does.
/// </summary>
internal enum MockupDisplay
{
	Default,
	Flex,
	Block,
	InlineFlex,
	InlineBlock,
	Grid,
	None,
}

internal enum MockupDecoration
{
	None,
	Underline,
	LineThrough,
}

/// <summary>The marker an <c>li</c> draws, its <c>list-style-type</c>.</summary>
internal enum MockupListStyle
{
	Disc,
	Decimal,
	None,
}

/// <summary>
/// The computed style of one element: the value of every property of the subset. Sides are in CSS's order, top, right,
/// bottom and left.
/// </summary>
internal sealed class MockupStyle
{
	public MockupDisplay Display { get; set; }

	public bool DisplayNone
	{
		get => Display == MockupDisplay.None;
		set => Display = value ? MockupDisplay.None : Display == MockupDisplay.None ? MockupDisplay.Default : Display;
	}

	/// <summary>An inline box: <c>display: inline-flex</c> or <c>inline-block</c>.</summary>
	public bool Inline => Display is MockupDisplay.InlineFlex or MockupDisplay.InlineBlock;

	/// <summary><c>flex-direction: row</c>. It counts only where <see cref="DirectionSet"/> says a rule set it, and an inline box is a row otherwise.</summary>
	public bool Row { get; set; }

	public bool DirectionSet { get; set; }

	/// <summary>The column tracks of a grid, each a length, a percentage or a number of <c>fr</c>.</summary>
	public MockupLength[] GridColumns { get; set; } = [];

	/// <summary>How many columns of its grid the box spans, with 0 for every column.</summary>
	public int GridColumnSpan { get; set; } = 1;

	public bool Wrap { get; set; }

	public PwtJustify Justify { get; set; }

	public PwtAlign AlignItems { get; set; } = PwtAlign.Stretch;

	public PwtAlign AlignSelf { get; set; }

	public double RowGap { get; set; }

	public double ColumnGap { get; set; }

	public double Grow { get; set; }

	public double Shrink { get; set; } = 1;

	public MockupLength Basis { get; set; }

	public MockupLength Width { get; set; }

	public MockupLength Height { get; set; }

	public MockupLength MinWidth { get; set; }

	public MockupLength MinHeight { get; set; }

	public MockupLength MaxWidth { get; set; }

	public MockupLength MaxHeight { get; set; }

	public PwtPosition Position { get; set; }

	/// <summary>
	/// The offsets <c>top</c>, <c>right</c>, <c>bottom</c> and <c>left</c>, each <c>auto</c> until a rule sets it. Each
	/// zero is written out, because InauguralSwim's TypeScript and Dart fill a new array of a readonly struct with nulls.
	/// </summary>
	public MockupLength[] Offsets { get; } = [default, default, default, default];

	/// <summary>
	/// The <c>z-index</c>, or <c>null</c> for <c>auto</c>. A positioned box with one roots a stacking context, and its
	/// stacking context paints it in this order, with <c>auto</c> as 0.
	/// </summary>
	public int? ZIndex { get; set; }

	public double[] Padding { get; } = new double[4];

	public double[] Margin { get; } = new double[4];

	/// <summary>The sides whose margin is <c>auto</c>, whose value in <see cref="Margin"/> is then 0.</summary>
	public bool[] MarginAuto { get; } = new bool[4];

	/// <summary>The widths as written. <see cref="BorderUsed"/> is what a side draws.</summary>
	public double[] BorderWidth { get; } = [3, 3, 3, 3];

	public MockupBorderStyle[] BorderStyle { get; } = new MockupBorderStyle[4];

	public MockupColor[] BorderColor { get; } = [MockupColor.CurrentColor, MockupColor.CurrentColor, MockupColor.CurrentColor, MockupColor.CurrentColor];

	/// <summary>The corner radii in CSS's order: top left, top right, bottom right and bottom left.</summary>
	public MockupLength[] Radii { get; } = [new(PwtUnit.Px, 0), new(PwtUnit.Px, 0), new(PwtUnit.Px, 0), new(PwtUnit.Px, 0)];

	public bool OverflowHidden { get; set; }

	public MockupColor Background { get; set; } = MockupColor.Transparent;

	public double Opacity { get; set; } = 1;

	public bool HasShadow { get; set; }

	public double ShadowX { get; set; }

	public double ShadowY { get; set; }

	/// <summary>How far the shadow's outline grows past the box's, or shrinks when it is below 0.</summary>
	public double ShadowSpread { get; set; }

	public MockupColor ShadowColor { get; set; }

	/// <summary>The <c>translate()</c> of <c>transform</c>, which moves the box where it is drawn and moves no other box. A percentage is of the box's own size.</summary>
	public MockupLength TranslateX { get; set; } = new(PwtUnit.Px, 0);

	public MockupLength TranslateY { get; set; } = new(PwtUnit.Px, 0);

	public bool Ellipsis { get; set; }

	/// <summary><c>table-layout: fixed</c> on a table.</summary>
	public bool FixedLayout { get; set; }

	/// <summary>Where a cell's content stands in its row. The tags' defaults give a cell <c>middle</c>, as a browser's own stylesheet does.</summary>
	public PwtVerticalAlign VerticalAlign { get; set; } = PwtVerticalAlign.Middle;

	// The properties from here on inherit.
	public bool VisibilityHidden { get; set; }

	public MockupColor Color { get; set; } = new(0, 0, 0, 1);

	public string FontFamily { get; set; } = "sans-serif";

	public double FontSize { get; set; } = 16;

	/// <summary>The parent's font size, which an <c>em</c> in <c>font-size</c> is of.</summary>
	public double ParentFontSize { get; set; } = 16;

	/// <summary>The canvas's font size, which a <c>rem</c> is of.</summary>
	public double RootFontSize { get; set; } = 16;

	public int FontWeight { get; set; } = 400;

	public bool Italic { get; set; }

	/// <summary>The line height in pixels, a multiple of the font size when <see cref="LineHeightIsFactor"/> is set, or 0 for <c>normal</c>.</summary>
	public double LineHeight { get; set; }

	public bool LineHeightIsFactor { get; set; }

	public MockupTextAlign TextAlign { get; set; }

	public bool NoWrap { get; set; }

	/// <summary>Whether a text keeps its spaces, tabs and line breaks, as <c>white-space: pre</c> does, which sets <see cref="NoWrap"/> too.</summary>
	public bool KeepsSpaces { get; set; }

	public bool Uppercase { get; set; }

	public MockupDecoration Decoration { get; set; }

	/// <summary>The space in pixels after each character, 0 for <c>normal</c>.</summary>
	public double LetterSpacing { get; set; }

	public MockupListStyle ListStyle { get; set; }

	/// <summary>The custom properties, which a style shares with its parent's until it sets one.</summary>
	public Dictionary<string, string> Variables { get; set; } = [];

	/// <summary>The width a side's border draws: none for the style <c>none</c>.</summary>
	public double BorderUsed(int side) => BorderStyle[side] == MockupBorderStyle.None ? 0 : BorderWidth[side];

	public MockupColor Resolve(MockupColor color) => color.Current ? Color : color;

	/// <summary>A new style with the inherited properties of this one and the initial value of every other.</summary>
	public MockupStyle Inherit() => new()
	{
		VisibilityHidden = VisibilityHidden,
		Color = Color,
		FontFamily = FontFamily,
		FontSize = FontSize,
		ParentFontSize = FontSize,
		RootFontSize = RootFontSize,
		FontWeight = FontWeight,
		Italic = Italic,
		LineHeight = LineHeight,
		LineHeightIsFactor = LineHeightIsFactor,
		TextAlign = TextAlign,
		NoWrap = NoWrap,
		KeepsSpaces = KeepsSpaces,
		Uppercase = Uppercase,
		Decoration = Decoration,
		LetterSpacing = LetterSpacing,
		ListStyle = ListStyle,
		Variables = Variables,
	};
}
