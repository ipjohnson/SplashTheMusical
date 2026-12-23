using System.Collections.Frozen;
using System.Globalization;
using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The properties of the mockup's CSS subset. <see cref="Apply"/> sets one declaration on a style, and refuses a
/// property outside the subset and a value outside the property's grammar with a message that says what to write.
/// </summary>
internal static class MockupProperties
{
	private static readonly string[] NotBuilt = BuildNotBuilt();

	private static string[] BuildNotBuilt() => [];

	/// <summary>
	/// The properties of the subset in their groups, each with its values and a note. A value is a choice of forms
	/// separated by <c> | </c>, each a keyword, a literal or a placeholder such as <c>&lt;length&gt;</c>, and <c>{1,4}</c>
	/// after a form repeats it one to four times. <see cref="Apply"/> refuses every property outside it, and
	/// <see cref="MockupReference"/> prints it.
	/// </summary>
	internal static readonly (string Group, string[] Names, string Values, string Note)[] Table = BuildTable();

	private static (string Group, string[] Names, string Values, string Note)[] BuildTable() =>
	[
		("Flex container", ["display"], "flex | block | inline-flex | inline-block | grid | none", "block is a column"),
		("Flex container", ["flex-direction"], "column | row", ""),
		("Flex container", ["flex-wrap"], "nowrap | wrap", ""),
		("Flex container", ["justify-content"], "flex-start | center | flex-end | space-between | space-around | space-evenly", ""),
		("Flex container", ["align-items"], "stretch | flex-start | center | flex-end", ""),
		("Flex container", ["gap"], "<length>{1,2}", ""),
		("Flex container", ["row-gap", "column-gap"], "<length>", ""),
		("Flex item", ["flex"], "<n> | none | auto | <n> <n> <length>", ""),
		("Flex item", ["flex-grow", "flex-shrink"], "<n>", ""),
		("Flex item", ["flex-basis"], "<length> | <%> | auto", ""),
		("Flex item", ["align-self"], "auto | stretch | flex-start | center | flex-end", ""),
		("Grid", ["grid-template-columns"], "200px 1fr | repeat(3, 1fr) | none", "tracks of <length>, <%> and fr"),
		("Grid", ["grid-column"], "span <n> | 1 / -1 | auto", "1 / -1 is every column"),
		("Size", ["width", "height", "min-width", "min-height"], "<length> | <%> | auto", ""),
		("Size", ["max-width", "max-height"], "<length> | <%> | none", ""),
		("Space", ["padding"], "<length>{1,4}", ""),
		("Space", ["padding-top", "padding-right", "padding-bottom", "padding-left"], "<length>", ""),
		("Space", ["margin"], "<length>{1,4} | 0 auto", "auto takes the free space"),
		("Space", ["margin-top", "margin-right", "margin-bottom", "margin-left"], "<length> | auto", ""),
		("Position", ["position"], "static | relative | absolute", ""),
		("Position", ["top", "right", "bottom", "left"], "<length> | <%> | auto", "may be below 0"),
		("Position", ["z-index"], "<n> | auto", ""),
		("Position", ["transform"], "none | translate(<length>, <%>) | translateX(<length>)", "rotate() is dropped"),
		("Clip and hide", ["overflow", "visibility"], "visible | hidden", ""),
		("Paint", ["background"], "<color> | none | linear-gradient(#fff, red) | url(a)", "a gradient as its first colour"),
		("Paint", ["background-color"], "<color>", ""),
		("Paint", ["background-image"], "none | linear-gradient(#fff, red) | url(a)", "url() is not drawn"),
		("Paint", ["opacity"], "<n>", "from 0 to 1"),
		("Paint", ["border", "border-top", "border-right", "border-bottom", "border-left"], "<length> <style> <color> | none", ""),
		("Paint", ["border-width"], "<length>{1,4}", ""),
		("Paint", ["border-style"], "<style>{1,4}", ""),
		("Paint", ["border-color"], "<color>{1,4}", ""),
		("Paint", ["border-top-width", "border-right-width", "border-bottom-width", "border-left-width"], "<length>", ""),
		("Paint", ["border-top-style", "border-right-style", "border-bottom-style", "border-left-style"], "<style>", ""),
		("Paint", ["border-top-color", "border-right-color", "border-bottom-color", "border-left-color"], "<color>", ""),
		("Paint", ["border-radius"], "<length>{1,4} | <%>{1,4}", "the corners from the top left"),
		("Paint", ["border-top-left-radius", "border-top-right-radius"], "<length> | <%>", ""),
		("Paint", ["border-bottom-right-radius", "border-bottom-left-radius"], "<length> | <%>", ""),
		("Paint", ["box-shadow"], "<length> <length> <color> | <length> <length> <length> <length> <color> | none", ""),
		("Text", ["color"], "<color>", "not currentColor"),
		("Text", ["font-family"], "sans-serif | monospace | Liberation Sans | Arial | Arimo | Helvetica", "one family"),
		("Text", ["font-size"], "<length>", ""),
		("Text", ["font-weight"], "normal | bold | 400 | 700", "or another of 100 to 900"),
		("Text", ["font-style"], "normal | italic", ""),
		("Text", ["line-height"], "normal | <n> | <length>", "<n> times the font size"),
		("Text", ["text-align"], "left | center | right", ""),
		("Text", ["white-space"], "normal | nowrap | pre", ""),
		("Text", ["text-overflow"], "clip | ellipsis", ""),
		("Text", ["text-transform"], "none | uppercase", ""),
		("Text", ["text-decoration"], "none | underline | line-through", ""),
		("Text", ["letter-spacing"], "normal | <length>", ""),
		("List", ["list-style", "list-style-type"], "disc | decimal | none", "on a ul, an ol or an li"),
		("Table", ["table-layout"], "auto | fixed", "fixed needs the table's width"),
		("Table", ["vertical-align"], "top | middle | bottom", "on a cell"),
		("Not drawn", ["text-shadow", "filter", "backdrop-filter", "cursor", "pointer-events", "user-select"], "<any>", ""),
		("Not drawn", ["-webkit-font-smoothing", "-moz-osx-font-smoothing", "text-rendering"], "<any>", ""),
		("Not drawn", ["transition", "transition-property", "transition-duration", "transition-delay", "will-change"], "<any>", ""),
		("Not drawn", ["transition-timing-function", "transition-behavior", "animation", "animation-name"], "<any>", ""),
		("Not drawn", ["animation-duration", "animation-timing-function", "animation-delay", "animation-direction"], "<any>", ""),
		("Not drawn", ["animation-iteration-count", "animation-fill-mode", "animation-play-state", "animation-composition"], "<any>", ""),
	];

	private static readonly FrozenSet<string> Taken = BuildTaken();

	private static FrozenSet<string> BuildTaken()
	{
		var names = new List<string>();
		foreach (var row in Table)
		{
			foreach (var name in row.Names)
			{
				names.Add(name);
			}
		}

		return FrozenSet.Create(StringComparer.Ordinal, [.. names]);
	}

	/// <summary>The properties of CSS's grid outside the subset's shape, which are told the shape.</summary>
	private static readonly FrozenSet<string> GridOutside = BuildGridOutside();

	private static FrozenSet<string> BuildGridOutside() => FrozenSet.Create(
		StringComparer.Ordinal,
		[
			"grid-template-rows", "grid-template-areas", "grid-template", "grid", "grid-area", "grid-row", "grid-row-start", "grid-row-end",
			"grid-column-start", "grid-column-end", "grid-auto-flow", "grid-auto-rows", "grid-auto-columns", "justify-items", "justify-self",
			"place-items", "place-self",
		]);

	private static readonly string[] Sides = BuildSides();

	private static string[] BuildSides() => ["top", "right", "bottom", "left"];

	private static readonly string[] Corners = BuildCorners();

	private static string[] BuildCorners() => ["border-top-left-radius", "border-top-right-radius", "border-bottom-right-radius", "border-bottom-left-radius"];

	private static readonly FrozenSet<string> Motion = BuildMotion();

	private static FrozenSet<string> BuildMotion() => FrozenSet.Create(
		StringComparer.Ordinal,
		[
			"transition", "transition-property", "transition-duration", "transition-timing-function", "transition-delay", "transition-behavior",
			"animation", "animation-name", "animation-duration", "animation-timing-function", "animation-delay", "animation-iteration-count",
			"animation-direction", "animation-fill-mode", "animation-play-state", "animation-composition", "will-change",
		]);

	private static readonly string[] Gradients = BuildGradients();

	private static string[] BuildGradients() =>
		["linear-gradient", "radial-gradient", "conic-gradient", "repeating-linear-gradient", "repeating-radial-gradient", "repeating-conic-gradient"];

	/// <summary>The transform functions that are drawn as if they were not there.</summary>
	private static readonly string[] Dropped = BuildDropped();

	private static string[] BuildDropped() =>
	[
		"rotate", "rotateX", "rotateY", "rotateZ", "rotate3d", "scale", "scaleX", "scaleY", "scaleZ", "scale3d", "skew", "skewX", "skewY", "matrix", "matrix3d",
	];

	/// <summary>
	/// The problem of a declaration as it is written, or <c>null</c>. A value with <c>var()</c> is checked when the
	/// cascade knows the custom property, and a custom property holds any text.
	/// </summary>
	public static MermaidDiagnostic? Check(MockupDeclaration declaration)
	{
		if (declaration.Property.StartsWith("--", StringComparison.Ordinal))
		{
			return declaration.Property.Length > 2
				? null
				: MockupProblems.Error(MockupProblems.UnknownProperty, "A custom property has a name after '--', such as --accent.", declaration.Line, declaration.Column, declaration.Length);
		}

		var value = declaration.Value.Contains("var(", StringComparison.Ordinal) ? null : declaration.Value;
		return Apply(new MockupStyle(), declaration.Property, value) is { } error
			? MockupProblems.Error(error.Code, error.Message, declaration.Line, declaration.Column, declaration.Length)
			: null;
	}

	/// <inheritdoc cref="Apply(MockupStyle, string, string?, out string?)"/>
	public static (string Code, string Message)? Apply(MockupStyle style, string property, string? value) => Apply(style, property, value, out _);

	/// <summary>
	/// Sets <paramref name="property"/> to <paramref name="value"/> on <paramref name="style"/>, or gives the problem.
	/// A <c>null</c> value checks only that the property is one of the subset. <paramref name="approximated"/> is the
	/// message of the warning <c>Approximated</c> when the declaration is drawn as near as the subset can.
	/// </summary>
	public static (string Code, string Message)? Apply(MockupStyle style, string property, string? value, out string? approximated)
	{
		approximated = null;
		if (Array.IndexOf(NotBuilt, property) >= 0)
		{
			return (MockupProblems.NotBuilt, $"'{property}' is not built yet.");
		}

		if (GridOutside.Contains(property))
		{
			return (MockupProblems.InvalidValue, value is null ? $"'{property}' is not supported. {GridForm}" : $"'{property}: {value}' is not supported. {GridForm}");
		}

		if (!Taken.Contains(property) || !Set(style, property, value ?? "", value is null, out var expected, out var drawn))
		{
			return (MockupProblems.UnknownProperty, $"'{property}' is not supported. {Hint(property)}");
		}

		if (expected is null || value is null)
		{
			approximated = drawn is null || value is null ? null : $"'{property}: {value}' {drawn}";
			return null;
		}

		return (MockupProblems.InvalidValue, $"'{property}: {value}' is not supported. {expected}");
	}

	/// <summary>What a grid outside the subset's shape is told to write.</summary>
	private const string GridForm = "A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.";

	private static string Hint(string property) => property switch
	{
		"float" or "clear" => "A box is a flex container: use flex-direction: row and justify-content.",
		"border-collapse" or "border-spacing" => "A cell's borders are drawn as written with no space between cells, so a ruled table is a bottom border on each cell, such as 'td { border-bottom: 1px solid #ccc }'.",
		_ => "The properties are those 'stm mockup --reference' lists: flex, grid, size, space, position, paint, text, list and table.",
	};

	/// <summary>
	/// Whether the property is known. <paramref name="expected"/> says what the property takes when the value is not it,
	/// and <paramref name="drawn"/> what is drawn in its place when it is approximated. With <paramref name="nameOnly"/>
	/// no value is read.
	/// </summary>
	private static bool Set(MockupStyle style, string property, string value, bool nameOnly, out string? expected, out string? drawn)
	{
		expected = null;
		drawn = null;
		if (Approximate(property) is { } reason)
		{
			expected = nameOnly || value.Trim().Length > 0 ? null : $"{property} needs a value.";
			drawn = nameOnly || value.Trim() is "none" or "auto" ? null : reason;
			return true;
		}

		var parts = nameOnly ? [] : Split(value);
		var one = parts.Length == 1 ? parts[0] : "";
		switch (property)
		{
			case "display":
				MockupDisplay? display = one switch
				{
					"flex" => MockupDisplay.Flex,
					"block" => MockupDisplay.Block,
					"inline-flex" => MockupDisplay.InlineFlex,
					"inline-block" => MockupDisplay.InlineBlock,
					"grid" => MockupDisplay.Grid,
					"none" => MockupDisplay.None,
					_ => null,
				};
				expected = display is null ? "display is flex, block, inline-flex, inline-block, grid or none." : null;
				style.Display = display ?? style.Display;
				return true;
			case "grid-template-columns":
				expected = SetTracks(style, parts) ? null : GridForm;
				return true;
			case "grid-column":
				expected = SetSpan(style, parts) ? null : GridForm;
				return true;
			case "position":
				PwtPosition? position = one switch
				{
					"static" => PwtPosition.Static,
					"relative" => PwtPosition.Relative,
					"absolute" => PwtPosition.Absolute,
					_ => null,
				};
				expected = position is null ? "position is static, relative or absolute. fixed and sticky are not supported." : null;
				style.Position = position ?? style.Position;
				return true;
			case "top" or "right" or "bottom" or "left":
				var offset = MockupLength.Auto;
				expected = one == "auto" || Signed(one, style, out offset) ? null : $"{property} is a length, a percentage or auto.";
				style.Offsets[Array.IndexOf(Sides, property)] = offset;
				return true;
			case "z-index":
				var z = 0;
				var auto = one == "auto";
				expected = auto || int.TryParse(one, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out z) ? null : "z-index is a whole number or auto.";
				style.ZIndex = auto || expected is not null ? null : z;
				return true;
			case "flex-direction":
				expected = one is "row" or "column" ? null : "flex-direction is column or row.";
				style.Row = one == "row";
				style.DirectionSet = expected is null;
				return true;
			case "flex-wrap":
				expected = one is "wrap" or "nowrap" ? null : "flex-wrap is nowrap or wrap.";
				style.Wrap = one == "wrap";
				return true;
			case "justify-content":
				PwtJustify? justify = one switch
				{
					"flex-start" => PwtJustify.Start,
					"center" => PwtJustify.Center,
					"flex-end" => PwtJustify.End,
					"space-between" => PwtJustify.SpaceBetween,
					"space-around" => PwtJustify.SpaceAround,
					"space-evenly" => PwtJustify.SpaceEvenly,
					_ => null,
				};
				expected = justify is null ? "justify-content is flex-start, center, flex-end, space-between, space-around or space-evenly." : null;
				style.Justify = justify ?? style.Justify;
				return true;
			case "align-items" or "align-self":
				PwtAlign? align = one switch
				{
					"stretch" => PwtAlign.Stretch,
					"flex-start" => PwtAlign.Start,
					"center" => PwtAlign.Center,
					"flex-end" => PwtAlign.End,
					"auto" when property == "align-self" => PwtAlign.Auto,
					_ => null,
				};
				expected = align is null ? $"{property} is stretch, flex-start, center or flex-end." : null;
				if (align is { } chosen && property == "align-items")
				{
					style.AlignItems = chosen;
				}
				else if (align is { } self)
				{
					style.AlignSelf = self;
				}

				return true;
			case "gap":
				if (parts.Length is 1 or 2 && Pixels(parts[0], style, out var rowGap) && Pixels(parts[^1], style, out var columnGap) && rowGap >= 0 && columnGap >= 0)
				{
					style.RowGap = rowGap;
					style.ColumnGap = columnGap;
				}
				else
				{
					expected = "gap is one or two lengths, such as 8px or 1rem.";
				}

				return true;
			case "row-gap" or "column-gap":
				if (Pixels(one, style, out var gap) && gap >= 0)
				{
					if (property == "row-gap")
					{
						style.RowGap = gap;
					}
					else
					{
						style.ColumnGap = gap;
					}
				}
				else
				{
					expected = $"{property} is a length, such as 8px or 1rem.";
				}

				return true;
			case "flex":
				expected = SetFlex(style, parts) ? null : "flex is a number, none, auto, or a grow factor, a shrink factor and a basis, such as 1 1 120px.";
				return true;
			case "flex-grow" or "flex-shrink":
				if (Number(one, out var factor) && factor >= 0)
				{
					if (property == "flex-grow")
					{
						style.Grow = factor;
					}
					else
					{
						style.Shrink = factor;
					}
				}
				else
				{
					expected = $"{property} is a number of 0 or more.";
				}

				return true;
			case "flex-basis":
				expected = Size(one, style, "auto", out var basis) ? null : "flex-basis is a length, a percentage or auto.";
				style.Basis = basis;
				return true;
			case "width" or "height" or "min-width" or "min-height":
				expected = Size(one, style, "auto", out var size) ? null : $"{property} is a length, a percentage or auto. Viewport units and calc() are not supported.";
				switch (property)
				{
					case "width":
						style.Width = size;
						break;
					case "height":
						style.Height = size;
						break;
					case "min-width":
						style.MinWidth = size;
						break;
					default:
						style.MinHeight = size;
						break;
				}

				return true;
			case "max-width" or "max-height":
				expected = Size(one, style, "none", out var most) ? null : $"{property} is a length, a percentage or none.";
				if (property == "max-width")
				{
					style.MaxWidth = most;
				}
				else
				{
					style.MaxHeight = most;
				}

				return true;
			case "padding" or "margin":
				expected = Box(parts, style, property == "margin")
					? null
					: property == "margin"
						? "margin is one to four lengths or auto, such as 8px 12px or 0 auto."
						: "padding is one to four lengths, such as 8px 12px or 1.5rem.";
				return true;
			case "overflow":
				expected = one is "visible" or "hidden" ? null : "overflow is visible or hidden.";
				style.OverflowHidden = one == "hidden";
				return true;
			case "visibility":
				expected = one is "visible" or "hidden" ? null : "visibility is visible or hidden.";
				style.VisibilityHidden = one == "hidden";
				return true;
			case "background-color":
				expected = Color(one, out var background) ? null : $"{property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor.";
				style.Background = background;
				return true;
			case "background" or "background-image":
				expected = SetBackground(style, property == "background", parts, out drawn)
					? null
					: property == "background"
						? "background is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor. A gradient is drawn as its first colour."
						: "background-image is none or a gradient, which is drawn as its first colour.";
				return true;
			case "opacity":
				expected = Number(one, out var opacity) && opacity is >= 0 and <= 1 ? null : "opacity is a number from 0 to 1.";
				style.Opacity = expected is null ? opacity : style.Opacity;
				return true;
			case "border-radius":
				expected = SetRadii(style, parts) ? null : "border-radius is one to four lengths or percentages, such as 8px or 8px 8px 0 0.";
				return true;
			case "border-top-left-radius" or "border-top-right-radius" or "border-bottom-right-radius" or "border-bottom-left-radius":
				if (Size(one, style, "", out var corner))
				{
					style.Radii[Array.IndexOf(Corners, property)] = corner;
				}
				else
				{
					expected = $"{property} is a length or a percentage, such as 8px.";
				}

				return true;
			case "box-shadow":
				expected = nameOnly || SetShadow(style, value, out drawn)
					? null
					: "box-shadow is none, or an x offset, a y offset, an optional blur and spread, and a colour, such as 0 2px rgba(0, 0, 0, 0.2). A blur is drawn as no blur.";
				return true;
			case "transform":
				expected = nameOnly || SetTransform(style, parts, out drawn)
					? null
					: "transform is none, or translate(), translateX() and translateY() of lengths and percentages. rotate(), scale(), skew() and matrix() are drawn as if they were not there.";
				return true;
			case "color":
				expected = Color(one, out var color) && !color.Current ? null : "color is a colour: hex, rgb(), rgba(), a CSS colour name or transparent.";
				style.Color = expected is null ? color : style.Color;
				return true;
			case "font-family":
				var family = value.Trim().Trim('"', '\'');
				expected = FontTables.FindFamily(family) >= 0
					? null
					: "A font family is one STM measures: sans-serif, Liberation Sans, Arial, Arimo, Helvetica, monospace, Liberation Mono or Cousine.";
				style.FontFamily = expected is null ? family : style.FontFamily;
				return true;
			case "font-size":
				expected = Pixels(one, style, out var fontSize, true) && fontSize > 0 ? null : "font-size is a length, such as 14px or 1.25em.";
				style.FontSize = expected is null ? fontSize : style.FontSize;
				return true;
			case "font-weight":
				var weight = one switch
				{
					"normal" => 400,
					"bold" => 700,
					_ => int.TryParse(one, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number is >= 100 and <= 900 ? number : 0,
				};
				expected = weight == 0 ? "font-weight is normal, bold or a number from 100 to 900." : null;
				style.FontWeight = weight == 0 ? style.FontWeight : weight;
				return true;
			case "font-style":
				expected = one is "normal" or "italic" ? null : "font-style is normal or italic.";
				style.Italic = one == "italic";
				return true;
			case "line-height":
				if (one == "normal")
				{
					style.LineHeight = 0;
					style.LineHeightIsFactor = false;
				}
				else if (Number(one, out var lines) && lines > 0)
				{
					style.LineHeight = lines;
					style.LineHeightIsFactor = true;
				}
				else if (one != "0" && Pixels(one, style, out var height) && height > 0)
				{
					style.LineHeight = height;
					style.LineHeightIsFactor = false;
				}
				else
				{
					expected = "line-height is normal, a number such as 1.4, or a length such as 20px.";
				}

				return true;
			case "text-align":
				MockupTextAlign? textAlign = one switch
				{
					"left" => MockupTextAlign.Left,
					"center" => MockupTextAlign.Center,
					"right" => MockupTextAlign.Right,
					_ => null,
				};
				expected = textAlign is null ? "text-align is left, center or right." : null;
				style.TextAlign = textAlign ?? style.TextAlign;
				return true;
			case "white-space":
				expected = one is "normal" or "nowrap" or "pre" ? null : "white-space is normal, nowrap or pre.";
				style.NoWrap = one is "nowrap" or "pre";
				style.KeepsSpaces = one == "pre";
				return true;
			case "text-overflow":
				expected = one is "clip" or "ellipsis" ? null : "text-overflow is clip or ellipsis.";
				style.Ellipsis = one == "ellipsis";
				return true;
			case "letter-spacing":
				if (one == "normal")
				{
					style.LetterSpacing = 0;
				}
				else if (Pixels(one, style, out var spacing))
				{
					style.LetterSpacing = spacing;
				}
				else
				{
					expected = "letter-spacing is normal or a length, such as 0.5px or 0.05em.";
				}

				return true;
			case "text-transform":
				expected = one is "none" or "uppercase" ? null : "text-transform is none or uppercase.";
				style.Uppercase = one == "uppercase";
				return true;
			case "table-layout":
				expected = one is "auto" or "fixed" ? null : "table-layout is auto or fixed.";
				style.FixedLayout = one == "fixed";
				return true;
			case "vertical-align":
				PwtVerticalAlign? verticalAlign = one switch
				{
					"top" => PwtVerticalAlign.Top,
					"middle" => PwtVerticalAlign.Middle,
					"bottom" => PwtVerticalAlign.Bottom,
					_ => null,
				};
				expected = verticalAlign is null ? "vertical-align is top, middle or bottom, and places what a cell holds in its row." : null;
				style.VerticalAlign = verticalAlign ?? style.VerticalAlign;
				return true;
			case "text-decoration":
				MockupDecoration? decoration = one switch
				{
					"none" => MockupDecoration.None,
					"underline" => MockupDecoration.Underline,
					"line-through" => MockupDecoration.LineThrough,
					_ => null,
				};
				expected = decoration is null ? "text-decoration is none, underline or line-through." : null;
				style.Decoration = decoration ?? style.Decoration;
				return true;
			case "list-style" or "list-style-type":
				MockupListStyle? listStyle = one switch
				{
					"disc" => MockupListStyle.Disc,
					"decimal" => MockupListStyle.Decimal,
					"none" => MockupListStyle.None,
					_ => null,
				};
				expected = listStyle is null ? $"{property} is disc, decimal or none." : null;
				style.ListStyle = listStyle ?? style.ListStyle;
				return true;
		}

		return SetBorder(style, property, parts, out expected) || SetSide(style, property, one, out expected);
	}

	/// <summary>
	/// What is drawn in place of a property that changes no box and that the subset does not draw, or <c>null</c> for
	/// every other property.
	/// </summary>
	private static string? Approximate(string property) => property switch
	{
		"text-shadow" => "is not drawn, because a text has no shadow in a mockup.",
		"filter" or "backdrop-filter" => "is not drawn, because flutter_svg draws no filter.",
		"cursor" or "pointer-events" or "user-select" => "is not drawn, because a picture has no pointer.",
		"-webkit-font-smoothing" or "-moz-osx-font-smoothing" or "text-rendering" => "is not drawn, because the viewer draws the text its own way.",
		_ => Motion.Contains(property) ? "is not drawn. A mockup moves only through its front matter's animation block." : null,
	};

	/// <summary><c>padding-top</c>, <c>margin-left</c> and the other sides.</summary>
	private static bool SetSide(MockupStyle style, string property, string one, out string? expected)
	{
		expected = null;
		var margin = property.StartsWith("margin-", StringComparison.Ordinal);
		if (!margin && !property.StartsWith("padding-", StringComparison.Ordinal))
		{
			return false;
		}

		var side = Array.IndexOf(Sides, property[(margin ? 7 : 8)..]);
		if (side < 0)
		{
			return false;
		}

		if (margin && one == "auto")
		{
			style.Margin[side] = 0;
			style.MarginAuto[side] = true;
		}
		else if (Pixels(one, style, out var pixels) && (margin || pixels >= 0))
		{
			(margin ? style.Margin : style.Padding)[side] = pixels;
			if (margin)
			{
				style.MarginAuto[side] = false;
			}
		}
		else
		{
			expected = margin ? $"{property} is a length or auto, such as 8px." : $"{property} is a length, such as 8px or 1rem.";
		}

		return true;
	}

	/// <summary><c>border</c>, a side's <c>border-top</c>, and the <c>-width</c>, <c>-style</c> and <c>-color</c> of all sides or of one.</summary>
	private static bool SetBorder(MockupStyle style, string property, string[] parts, out string? expected)
	{
		expected = null;
		if (property != "border" && !property.StartsWith("border-", StringComparison.Ordinal))
		{
			return false;
		}

		var rest = property.Length > 7 ? property[7..] : "";
		var first = 0;
		var last = 3;
		foreach (var side in Sides)
		{
			if (rest.StartsWith(side, StringComparison.Ordinal) && (rest.Length == side.Length || rest[side.Length] == '-'))
			{
				first = last = Array.IndexOf(Sides, side);
				rest = rest.Length > side.Length ? rest[(side.Length + 1)..] : "";
			}
		}

		if (rest is not ("" or "width" or "style" or "color"))
		{
			return false;
		}

		// A value for each side, as padding takes them, is only for the properties of all four sides.
		if (rest.Length > 0 && first != last && parts.Length is > 1 and <= 4)
		{
			for (var side = 0; side < 4; side++)
			{
				var part = parts[side < parts.Length ? side : side == 3 && parts.Length == 3 ? 1 : side - 2];
				if (!SetBorderPart(style, rest, part, side, side))
				{
					expected = BorderExpected(property, rest);
				}
			}

			return true;
		}

		if (rest.Length > 0)
		{
			if (parts.Length != 1 || !SetBorderPart(style, rest, parts[0], first, last))
			{
				expected = BorderExpected(property, rest);
			}

			return true;
		}

		if (parts.Length is 0 or > 3)
		{
			expected = BorderExpected(property, rest);
			return true;
		}

		// The shorthand sets the parts it leaves out to their initial values.
		for (var side = first; side <= last; side++)
		{
			style.BorderWidth[side] = 3;
			style.BorderStyle[side] = MockupBorderStyle.None;
			style.BorderColor[side] = MockupColor.CurrentColor;
		}

		foreach (var part in parts)
		{
			if (!SetBorderPart(style, "width", part, first, last) && !SetBorderPart(style, "style", part, first, last) && !SetBorderPart(style, "color", part, first, last))
			{
				expected = BorderExpected(property, rest);
			}
		}

		return true;
	}

	private static string BorderExpected(string property, string part) => part switch
	{
		"width" => $"{property} is a length, such as 1px.",
		"style" => $"{property} is solid, dashed, dotted or none.",
		"color" => $"{property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor.",
		_ => $"{property} is a width, a style of solid, dashed, dotted or none, and a colour, such as 1px solid #ccc.",
	};

	private static bool SetBorderPart(MockupStyle style, string part, string value, int first, int last)
	{
		var width = 0.0;
		var color = default(MockupColor);
		MockupBorderStyle? line = value switch
		{
			"none" => MockupBorderStyle.None,
			"solid" => MockupBorderStyle.Solid,
			"dashed" => MockupBorderStyle.Dashed,
			"dotted" => MockupBorderStyle.Dotted,
			_ => null,
		};
		if (part == "width" ? !(Pixels(value, style, out width) && width >= 0) : part == "style" ? line is null : !Color(value, out color))
		{
			return false;
		}

		for (var side = first; side <= last; side++)
		{
			if (part == "width")
			{
				style.BorderWidth[side] = width;
			}
			else if (part == "style")
			{
				style.BorderStyle[side] = line ?? MockupBorderStyle.None;
			}
			else
			{
				style.BorderColor[side] = color;
			}
		}

		return true;
	}

	private static bool SetFlex(MockupStyle style, string[] parts)
	{
		if (parts.Length == 1 && parts[0] == "none")
		{
			(style.Grow, style.Shrink, style.Basis) = (0, 0, MockupLength.Auto);
			return true;
		}

		if (parts.Length == 1 && parts[0] == "auto")
		{
			(style.Grow, style.Shrink, style.Basis) = (1, 1, MockupLength.Auto);
			return true;
		}

		if (parts.Length == 1 && Number(parts[0], out var grow) && grow >= 0)
		{
			(style.Grow, style.Shrink, style.Basis) = (grow, 1, new MockupLength(PwtUnit.Px, 0));
			return true;
		}

		if (parts.Length == 3 && Number(parts[0], out grow) && grow >= 0 && Number(parts[1], out var shrink) && shrink >= 0 && Size(parts[2], style, "auto", out var basis))
		{
			(style.Grow, style.Shrink, style.Basis) = (grow, shrink, basis);
			return true;
		}

		return false;
	}

	/// <summary>
	/// A list of shadows, of which the first is drawn. Its blur is dropped, and a shadow with <c>inset</c> is not drawn.
	/// <paramref name="drawn"/> says so.
	/// </summary>
	private static bool SetShadow(MockupStyle style, string value, out string? drawn)
	{
		drawn = null;
		var shadows = SplitCommas(value);
		if (shadows.Count == 1 && shadows[0] == "none")
		{
			style.HasShadow = false;
			return true;
		}

		var inset = false;
		var blurred = false;
		var shown = "";
		Span<double> lengths = stackalloc double[4];
		for (var i = 0; i < shadows.Count; i++)
		{
			var parts = Split(shadows[i]);
			var count = 0;
			var hasColor = false;
			var color = MockupColor.CurrentColor;
			var isInset = false;
			var blur = -1;
			for (var p = 0; p < parts.Length; p++)
			{
				if (parts[p] == "inset" && !isInset)
				{
					isInset = true;
				}
				else if (count < 4 && Pixels(parts[p], style, out lengths[count]))
				{
					blur = count == 2 ? p : blur;
					count++;
				}
				else if (!hasColor && Color(parts[p], out color))
				{
					hasColor = true;
				}
				else
				{
					return false;
				}
			}

			if (count < 2 || (count > 2 && lengths[2] < 0))
			{
				return false;
			}

			if (i > 0)
			{
				continue;
			}

			inset = isInset;
			blurred = count > 2 && lengths[2] != 0;
			var kept = new List<string>();
			for (var p = 0; p < parts.Length; p++)
			{
				if (parts[p] != "inset" && (p != blur || !blurred))
				{
					kept.Add(parts[p]);
				}
			}

			shown = string.Join(' ', kept);
			style.HasShadow = !isInset;
			style.ShadowX = lengths[0];
			style.ShadowY = lengths[1];
			style.ShadowSpread = count > 3 ? lengths[3] : 0;
			style.ShadowColor = color;
		}

		var several = shadows.Count > 1;
		drawn = inset
			? "is not drawn, because a mockup draws no inset shadow."
			: several
				? blurred ? $"is drawn as its first shadow without its blur, as {shown}." : $"is drawn as its first shadow, {shown}."
				: blurred ? $"is drawn without its blur, as {shown}." : null;
		return true;
	}

	/// <summary>
	/// A colour, <c>none</c>, a gradient drawn as its first colour, or a <c>url()</c> that is not drawn. Only the shorthand
	/// <c>background</c> sets the colour with an image, as CSS's shorthand resets it.
	/// </summary>
	private static bool SetBackground(MockupStyle style, bool shorthand, string[] parts, out string? drawn)
	{
		drawn = null;
		if (parts.Length != 1)
		{
			return false;
		}

		var one = parts[0];
		if (one == "none")
		{
			style.Background = shorthand ? MockupColor.Transparent : style.Background;
			return true;
		}

		if (shorthand && Color(one, out var color))
		{
			style.Background = color;
			return true;
		}

		var open = one.IndexOf('(');
		if (open < 0 || !one.EndsWith(')'))
		{
			return false;
		}

		var name = one[..open];
		if (name == "url")
		{
			style.Background = shorthand ? MockupColor.Transparent : style.Background;
			drawn = "is not drawn, because STM fetches no image.";
			return true;
		}

		if (Array.IndexOf(Gradients, name) < 0)
		{
			return false;
		}

		foreach (var argument in SplitCommas(one[(open + 1)..^1]))
		{
			foreach (var part in Split(argument))
			{
				if (Color(part, out var first))
				{
					style.Background = first;
					drawn = $"is drawn as its first colour, {part}.";
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// <c>none</c>, or a list of transform functions: each <c>translate()</c> moves the box, and a function of
	/// <see cref="Dropped"/> is drawn as if it were not there, which <paramref name="drawn"/> says.
	/// </summary>
	private static bool SetTransform(MockupStyle style, string[] parts, out string? drawn)
	{
		drawn = null;
		var x = new MockupLength(PwtUnit.Px, 0);
		var y = new MockupLength(PwtUnit.Px, 0);
		if (parts.Length == 1 && parts[0] == "none")
		{
			(style.TranslateX, style.TranslateY) = (x, y);
			return true;
		}

		if (parts.Length == 0)
		{
			return false;
		}

		var dropped = new List<string>();
		var kept = new List<string>();
		foreach (var part in parts)
		{
			var open = part.IndexOf('(');
			if (open <= 0 || !part.EndsWith(')'))
			{
				return false;
			}

			var name = part[..open];
			var arguments = SplitCommas(part[(open + 1)..^1]);
			if (Array.IndexOf(Dropped, name) >= 0)
			{
				dropped.Add(part);
				continue;
			}

			var ok = name switch
			{
				"translate" => arguments.Count is 1 or 2 && Move(ref x, arguments[0], style) && (arguments.Count == 1 || Move(ref y, arguments[1], style)),
				"translateX" => arguments.Count == 1 && Move(ref x, arguments[0], style),
				"translateY" => arguments.Count == 1 && Move(ref y, arguments[0], style),
				_ => false,
			};
			if (!ok)
			{
				return false;
			}

			kept.Add(part);
		}

		(style.TranslateX, style.TranslateY) = (x, y);
		if (dropped.Count > 0)
		{
			drawn = kept.Count > 0
				? $"is drawn without {MockupProblems.List([.. dropped])}, as {string.Join(' ', kept)}."
				: $"is drawn without {MockupProblems.List([.. dropped])}.";
		}

		return true;
	}

	/// <summary>Adds a translate's length to <paramref name="total"/>, which holds lengths in pixels or percentages but not both.</summary>
	private static bool Move(ref MockupLength total, string text, MockupStyle style)
	{
		if (!Signed(text, style, out var length))
		{
			return false;
		}

		if (length.Value == 0)
		{
			return true;
		}

		if (total.Value != 0 && total.Unit != length.Unit)
		{
			return false;
		}

		total = new(length.Unit, total.Value + length.Value);
		return true;
	}

	/// <summary>One to four radii for the four corners, in CSS's order from the top left, as padding takes its sides.</summary>
	private static bool SetRadii(MockupStyle style, string[] parts)
	{
		if (parts.Length is 0 or > 4)
		{
			return false;
		}

		Span<MockupLength> values = stackalloc MockupLength[4];
		for (var i = 0; i < parts.Length; i++)
		{
			if (!Size(parts[i], style, "", out values[i]))
			{
				return false;
			}
		}

		style.Radii[0] = values[0];
		style.Radii[1] = parts.Length > 1 ? values[1] : values[0];
		style.Radii[2] = parts.Length > 2 ? values[2] : values[0];
		style.Radii[3] = parts.Length > 3 ? values[3] : style.Radii[1];
		return true;
	}

	/// <summary>
	/// One to four lengths for the four sides of the padding or the margin, in CSS's order. A margin may be negative
	/// and <c>auto</c>.
	/// </summary>
	private static bool Box(string[] parts, MockupStyle style, bool margin)
	{
		if (parts.Length is 0 or > 4)
		{
			return false;
		}

		Span<double> values = stackalloc double[4];
		Span<bool> autos = stackalloc bool[4];
		for (var i = 0; i < parts.Length; i++)
		{
			autos[i] = margin && parts[i] == "auto";
			if (!autos[i] && (!Pixels(parts[i], style, out values[i]) || (!margin && values[i] < 0)))
			{
				return false;
			}
		}

		var sides = margin ? style.Margin : style.Padding;
		for (var side = 0; side < 4; side++)
		{
			// A side left out takes the value of the one opposite it, as top does for bottom and right for left.
			var from = side < parts.Length ? side : side == 3 && parts.Length > 1 ? 1 : side - 2 >= 0 && side - 2 < parts.Length ? side - 2 : 0;
			sides[side] = values[from];
			if (margin)
			{
				style.MarginAuto[side] = autos[from];
			}
		}

		return true;
	}

	/// <summary><c>grid-template-columns</c>: a list of tracks, each a length, a percentage or a number of <c>fr</c>, and <c>repeat(n, tracks)</c> among them.</summary>
	private static bool SetTracks(MockupStyle style, string[] parts)
	{
		if (parts.Length == 1 && parts[0] == "none")
		{
			style.GridColumns = [];
			return true;
		}

		var tracks = new List<MockupLength>();
		foreach (var part in parts)
		{
			if (part.StartsWith("repeat(", StringComparison.Ordinal) && part.EndsWith(')'))
			{
				var inner = part[7..^1];
				var comma = inner.IndexOf(',', StringComparison.Ordinal);
				if (comma < 0
					|| !int.TryParse(inner.AsSpan(0, comma).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var times)
					|| times < 1)
				{
					return false;
				}

				var repeated = Split(inner[(comma + 1)..]);
				if (repeated.Length == 0)
				{
					return false;
				}

				for (var n = 0; n < times; n++)
				{
					foreach (var one in repeated)
					{
						if (!Track(one, style, out var track))
						{
							return false;
						}

						tracks.Add(track);
					}
				}
			}
			else if (Track(part, style, out var track))
			{
				tracks.Add(track);
			}
			else
			{
				return false;
			}
		}

		if (tracks.Count == 0)
		{
			return false;
		}

		style.GridColumns = [.. tracks];
		return true;
	}

	/// <summary>A grid track: a length, a percentage or a number of <c>fr</c>.</summary>
	private static bool Track(string text, MockupStyle style, out MockupLength track)
	{
		if (text.EndsWith("fr", StringComparison.Ordinal) && Number(text.AsSpan()[..^2], out var fraction) && fraction >= 0)
		{
			track = new(PwtUnit.Fr, fraction);
			return true;
		}

		return Size(text, style, "", out track);
	}

	/// <summary><c>grid-column</c>: <c>auto</c>, <c>span n</c>, or <c>1 / -1</c> for every column.</summary>
	private static bool SetSpan(MockupStyle style, string[] parts)
	{
		var joined = string.Concat(parts);
		if (joined == "auto")
		{
			style.GridColumnSpan = 1;
			return true;
		}

		if (joined == "1/-1")
		{
			style.GridColumnSpan = 0;
			return true;
		}

		if (parts.Length == 2 && parts[0] == "span" && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var span) && span >= 1)
		{
			style.GridColumnSpan = span;
			return true;
		}

		return false;
	}

	/// <summary>A length, a percentage, or the keyword that means none of either.</summary>
	private static bool Size(string text, MockupStyle style, string keyword, out MockupLength length)
	{
		length = MockupLength.Auto;
		if (text == keyword && keyword.Length > 0)
		{
			return true;
		}

		if (text.EndsWith('%') && Number(text.AsSpan()[..^1], out var percent) && percent >= 0)
		{
			length = new(PwtUnit.Percent, percent);
			return true;
		}

		if (Pixels(text, style, out var pixels) && pixels >= 0)
		{
			length = new(PwtUnit.Px, pixels);
			return true;
		}

		return false;
	}

	/// <summary>A length or a percentage, which may be below 0.</summary>
	private static bool Signed(string text, MockupStyle style, out MockupLength length)
	{
		var negative = text.StartsWith('-');
		if (!Size(negative ? text[1..] : text, style, "", out length))
		{
			return false;
		}

		length = negative ? new(length.Unit, -length.Value) : length;
		return true;
	}

	/// <summary>
	/// A length in pixels: <c>0</c>, or a number of <c>px</c>, <c>em</c> or <c>rem</c>. An <c>em</c> is the element's
	/// font size, or with <paramref name="ofParent"/>, for <c>font-size</c> itself, the parent's. A <c>rem</c> is the
	/// canvas's.
	/// </summary>
	private static bool Pixels(string text, MockupStyle style, out double pixels, bool ofParent = false)
	{
		pixels = 0;
		if (text == "0")
		{
			return true;
		}

		if (text.EndsWith("rem", StringComparison.Ordinal))
		{
			if (!Number(text.AsSpan()[..^3], out var rem))
			{
				return false;
			}

			pixels = rem * style.RootFontSize;
			return true;
		}

		if (text.EndsWith("em", StringComparison.Ordinal))
		{
			if (!Number(text.AsSpan()[..^2], out var em))
			{
				return false;
			}

			pixels = em * (ofParent ? style.ParentFontSize : style.FontSize);
			return true;
		}

		return text.EndsWith("px", StringComparison.Ordinal) && Number(text.AsSpan()[..^2], out pixels);
	}

	private static bool Number(ReadOnlySpan<char> text, out double number) =>
		double.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out number) && double.IsFinite(number);

	/// <summary>A colour of the subset: hex, <c>rgb()</c>, <c>rgba()</c>, a CSS colour name, <c>transparent</c> or <c>currentColor</c>.</summary>
	public static bool TryColor(string text, out MockupColor color) => Color(text.Trim(), out color);

	private static bool Color(string text, out MockupColor color)
	{
		color = MockupColor.Transparent;
		if (text.Length == 0)
		{
			return false;
		}

		if (text.Equals("currentColor", StringComparison.OrdinalIgnoreCase))
		{
			color = MockupColor.CurrentColor;
			return true;
		}

		if (text == "transparent")
		{
			return true;
		}

		if (text.StartsWith("hsl", StringComparison.OrdinalIgnoreCase) || !Khroma.TryRgba(text, out var r, out var g, out var b, out var a))
		{
			return false;
		}

		color = new(r, g, b, a);
		return true;
	}

	/// <summary>The parts of a value that spaces separate, with a function such as <c>rgb(0, 0, 0)</c> as one part.</summary>
	private static string[] Split(string value)
	{
		if (value.Length > 0 && !HasSpace(value))
		{
			return [value];
		}

		var parts = new List<string>();
		var depth = 0;
		var start = -1;
		for (var i = 0; i <= value.Length; i++)
		{
			var c = i < value.Length ? value[i] : ' ';
			depth += c == '(' ? 1 : c == ')' ? -1 : 0;
			if (char.IsWhiteSpace(c) && depth <= 0)
			{
				if (start >= 0)
				{
					parts.Add(value[start..i]);
					start = -1;
				}
			}
			else if (start < 0)
			{
				start = i;
			}
		}

		return [.. parts];
	}

	private static bool HasSpace(string value)
	{
		foreach (var c in value)
		{
			if (char.IsWhiteSpace(c))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The parts of a value that commas outside parentheses separate, each trimmed.</summary>
	private static List<string> SplitCommas(string value)
	{
		var parts = new List<string>();
		var depth = 0;
		var start = 0;
		for (var i = 0; i <= value.Length; i++)
		{
			var c = i < value.Length ? value[i] : ',';
			depth += c == '(' ? 1 : c == ')' ? -1 : 0;
			if (c == ',' && depth <= 0)
			{
				parts.Add(value[start..i].Trim());
				start = i + 1;
			}
		}

		return parts;
	}
}
