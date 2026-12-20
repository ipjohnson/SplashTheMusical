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

	private static readonly string[] Sides = BuildSides();

	private static string[] BuildSides() => ["top", "right", "bottom", "left"];

	private static readonly string[] Corners = BuildCorners();

	private static string[] BuildCorners() => ["border-top-left-radius", "border-top-right-radius", "border-bottom-right-radius", "border-bottom-left-radius"];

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
				: MockupProblems.Error(MockupProblems.UnknownProperty, "A custom property has a name after '--', such as --accent.", declaration.Line, declaration.Column);
		}

		var value = declaration.Value.Contains("var(", StringComparison.Ordinal) ? null : declaration.Value;
		return Apply(new MockupStyle(), declaration.Property, value) is { } error
			? MockupProblems.Error(error.Code, error.Message, declaration.Line, declaration.Column)
			: null;
	}

	/// <summary>
	/// Sets <paramref name="property"/> to <paramref name="value"/> on <paramref name="style"/>, or gives the problem.
	/// A <c>null</c> value checks only that the property is one of the subset.
	/// </summary>
	public static (string Code, string Message)? Apply(MockupStyle style, string property, string? value)
	{
		if (Array.IndexOf(NotBuilt, property) >= 0)
		{
			return (MockupProblems.NotBuilt, $"'{property}' is not built yet.");
		}

		var known = Set(style, property, value ?? "", value is null, out var expected);
		if (!known)
		{
			return (MockupProblems.UnknownProperty, $"'{property}' is not supported. {Hint(property)}");
		}

		return expected is null || value is null
			? null
			: (MockupProblems.InvalidValue, $"'{property}: {value}' is not supported. {expected}");
	}

	private static string Hint(string property) => property switch
	{
		"grid-template-columns" or "grid-template-rows" or "grid-area" or "grid-column" or "grid-row" or "grid" =>
			"A box is a flex container: use display: flex, or a table.",
		"float" or "clear" => "A box is a flex container: use flex-direction: row and justify-content.",
		"transition" or "animation" or "transform" => "A mockup moves only through its front matter's animation block.",
		"border-collapse" or "border-spacing" => "A cell's borders are drawn as written with no space between cells, so a ruled table is a bottom border on each cell, such as 'td { border-bottom: 1px solid #ccc }'.",
		_ => "The properties are those of docs/mockup.md: flex, size, space, position, paint, text and table.",
	};

	/// <summary>
	/// Whether the property is known. <paramref name="expected"/> says what the property takes when the value is not it.
	/// With <paramref name="nameOnly"/> no value is read.
	/// </summary>
	private static bool Set(MockupStyle style, string property, string value, bool nameOnly, out string? expected)
	{
		expected = null;
		var parts = nameOnly ? [] : Split(value);
		var one = parts.Length == 1 ? parts[0] : "";
		switch (property)
		{
			case "display":
				expected = one is "flex" or "none" ? null : one == "grid" ? Hint("grid") : "display is flex or none.";
				style.DisplayNone = one == "none";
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
				var negative = one.StartsWith('-');
				expected = one == "auto" || Size(negative ? one[1..] : one, "", out offset) ? null : $"{property} is a length in pixels, a percentage or auto.";
				if (negative)
				{
					offset = offset with { Value = -offset.Value };
				}

				style.Offsets[Array.IndexOf(Sides, property)] = offset;
				return true;
			case "z-index":
				var z = 0;
				expected = one == "auto" || int.TryParse(one, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out z) ? null : "z-index is a whole number or auto.";
				style.ZIndex = z;
				return true;
			case "flex-direction":
				expected = one is "row" or "column" ? null : "flex-direction is column or row.";
				style.Row = one == "row";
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
				if (parts.Length is 1 or 2 && Pixels(parts[0], out var rowGap) && Pixels(parts[^1], out var columnGap) && rowGap >= 0 && columnGap >= 0)
				{
					style.RowGap = rowGap;
					style.ColumnGap = columnGap;
				}
				else
				{
					expected = "gap is one or two lengths in pixels, such as 8px.";
				}

				return true;
			case "row-gap" or "column-gap":
				if (Pixels(one, out var gap) && gap >= 0)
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
					expected = $"{property} is a length in pixels, such as 8px.";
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
				expected = Size(one, "auto", out var basis) ? null : "flex-basis is a length in pixels, a percentage or auto.";
				style.Basis = basis;
				return true;
			case "width" or "height" or "min-width" or "min-height":
				expected = Size(one, "auto", out var size) ? null : $"{property} is a length in pixels, a percentage or auto. em, rem, viewport units and calc() are not supported.";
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
				expected = Size(one, "none", out var most) ? null : $"{property} is a length in pixels, a percentage or none.";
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
				expected = Box(parts, property == "margin", property == "padding" ? style.Padding : style.Margin)
					? null
					: $"{property} is one to four lengths in pixels, such as 8px 12px.";
				return true;
			case "overflow":
				expected = one is "visible" or "hidden" ? null : "overflow is visible or hidden.";
				style.OverflowHidden = one == "hidden";
				return true;
			case "visibility":
				expected = one is "visible" or "hidden" ? null : "visibility is visible or hidden.";
				style.VisibilityHidden = one == "hidden";
				return true;
			case "background" or "background-color":
				expected = Color(one, out var background) ? null : $"{property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor.";
				style.Background = background;
				return true;
			case "opacity":
				expected = Number(one, out var opacity) && opacity is >= 0 and <= 1 ? null : "opacity is a number from 0 to 1.";
				style.Opacity = expected is null ? opacity : style.Opacity;
				return true;
			case "border-radius":
				expected = SetRadii(style, parts) ? null : "border-radius is one to four lengths in pixels or percentages, such as 8px or 8px 8px 0 0.";
				return true;
			case "border-top-left-radius" or "border-top-right-radius" or "border-bottom-right-radius" or "border-bottom-left-radius":
				if (Size(one, "", out var corner))
				{
					style.Radii[Array.IndexOf(Corners, property)] = corner;
				}
				else
				{
					expected = $"{property} is a length in pixels or a percentage, such as 8px.";
				}

				return true;
			case "box-shadow":
				expected = SetShadow(style, parts) ? null : "box-shadow is none, or an x offset, a y offset and a colour, such as 0 2px rgba(0, 0, 0, 0.2). A shadow has no blur.";
				return true;
			case "color":
				expected = Color(one, out var color) && !color.Current ? null : "color is a colour: hex, rgb(), rgba(), a CSS colour name or transparent.";
				style.Color = expected is null ? color : style.Color;
				return true;
			case "font-family":
				var family = value.Trim().Trim('"', '\'');
				expected = family is "sans-serif" or "monospace" || FontTables.FindFamily(family) >= 0
					? null
					: "A font family is one STM measures: sans-serif, monospace, Liberation Sans, Arial, Arimo or Helvetica.";
				style.FontFamily = expected is null ? family : style.FontFamily;
				return true;
			case "font-size":
				expected = Pixels(one, out var fontSize) && fontSize > 0 ? null : "font-size is a length in pixels, such as 14px.";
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
				else if (one != "0" && Pixels(one, out var height) && height > 0)
				{
					style.LineHeight = height;
					style.LineHeightIsFactor = false;
				}
				else
				{
					expected = "line-height is normal, a number such as 1.4, or a length in pixels.";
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
				expected = one is "normal" or "nowrap" ? null : "white-space is normal or nowrap.";
				style.NoWrap = one == "nowrap";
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
				else if (Pixels(one, out var spacing))
				{
					style.LetterSpacing = spacing;
				}
				else
				{
					expected = "letter-spacing is normal or a length in pixels, such as 0.5px.";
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

		if (Pixels(one, out var pixels) && (margin || pixels >= 0))
		{
			(margin ? style.Margin : style.Padding)[side] = pixels;
		}
		else
		{
			expected = $"{property} is a length in pixels, such as 8px.";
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
			if (rest == side || rest.StartsWith(side + "-", StringComparison.Ordinal))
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
		"width" => $"{property} is a length in pixels, such as 1px.",
		"style" => $"{property} is solid, dashed, dotted or none.",
		"color" => $"{property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor.",
		_ => $"{property} is a width in pixels, a style of solid, dashed, dotted or none, and a colour, such as 1px solid #ccc.",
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
		if (part == "width" ? !(Pixels(value, out width) && width >= 0) : part == "style" ? line is null : !Color(value, out color))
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

		if (parts.Length == 3 && Number(parts[0], out grow) && grow >= 0 && Number(parts[1], out var shrink) && shrink >= 0 && Size(parts[2], "auto", out var basis))
		{
			(style.Grow, style.Shrink, style.Basis) = (grow, shrink, basis);
			return true;
		}

		return false;
	}

	private static bool SetShadow(MockupStyle style, string[] parts)
	{
		if (parts.Length == 1 && parts[0] == "none")
		{
			style.HasShadow = false;
			return true;
		}

		if (parts.Length != 3 || !Pixels(parts[0], out var x) || !Pixels(parts[1], out var y) || !Color(parts[2], out var color))
		{
			return false;
		}

		style.HasShadow = true;
		style.ShadowX = x;
		style.ShadowY = y;
		style.ShadowColor = color;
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
			if (!Size(parts[i], "", out values[i]))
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

	/// <summary>One to four lengths for the four sides, in CSS's order.</summary>
	private static bool Box(string[] parts, bool negative, double[] sides)
	{
		if (parts.Length is 0 or > 4)
		{
			return false;
		}

		Span<double> values = stackalloc double[4];
		for (var i = 0; i < parts.Length; i++)
		{
			if (!Pixels(parts[i], out values[i]) || (!negative && values[i] < 0))
			{
				return false;
			}
		}

		sides[0] = values[0];
		sides[1] = parts.Length > 1 ? values[1] : values[0];
		sides[2] = parts.Length > 2 ? values[2] : values[0];
		sides[3] = parts.Length > 3 ? values[3] : sides[1];
		return true;
	}

	/// <summary>A length in pixels, a percentage, or the keyword that means none of either.</summary>
	private static bool Size(string text, string keyword, out MockupLength length)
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

		if (Pixels(text, out var pixels) && pixels >= 0)
		{
			length = new(PwtUnit.Px, pixels);
			return true;
		}

		return false;
	}

	/// <summary>A length in <c>px</c>, or <c>0</c>.</summary>
	private static bool Pixels(string text, out double pixels)
	{
		pixels = 0;
		return text == "0" || (text.EndsWith("px", StringComparison.Ordinal) && Number(text.AsSpan()[..^2], out pixels));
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
}
