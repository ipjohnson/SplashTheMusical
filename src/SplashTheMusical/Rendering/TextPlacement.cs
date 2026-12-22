using SplashTheMusical.Animations;
using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// Places the text of the attribute output on its alphabetic baseline, where flutter_svg draws it, at the <c>y</c>
/// where Chromium draws the stylesheet output. It folds <c>dy</c>, <c>dominant-baseline</c> and
/// <c>alignment-baseline</c> into <c>y</c> and names one font family on each <c>text</c>.
/// </summary>
/// <remarks>
/// <para>
/// A <c>y</c> or <c>dy</c> applies to the first character not yet placed, as SVG gives each character the value of
/// the nearest element that sets one. So a <c>tspan</c>'s own <c>dy</c> replaces its text's for the first character,
/// and a <c>dy</c> moves its line and the lines after it. The <c>em</c> of a <c>dy</c> is the element's font size.
/// </para>
/// <para>
/// An element's baseline is its <c>alignment-baseline</c>, or else the <c>dominant-baseline</c> it has or inherits,
/// in its own font. Chromium rounds the ascent A and the descent D to whole pixels and moves the alphabetic baseline
/// down by A for <c>text-before-edge</c> and <c>before-edge</c>, 0.8 A for <c>hanging</c>, (A - D) / 2 for
/// <c>central</c>, A / 2 for <c>mathematical</c>, half the x-height for <c>middle</c>, and up by D for
/// <c>ideographic</c>, <c>text-after-edge</c> and <c>after-edge</c>. It draws <c>auto</c>, <c>baseline</c>,
/// <c>alphabetic</c>, <c>text-top</c>, <c>text-bottom</c> and any other value on the alphabetic baseline.
/// tests/SplashTheMusical.Tests/Fixtures/Text holds Chromium's positions of each.
/// </para>
/// <para>
/// Chromium paints a line on its baseline rounded to a whole pixel. For a <c>tspan</c>'s characters it rounds the
/// unshifted baseline first and then shifts it, so a <c>tspan</c> under <c>central</c> at <c>y="201.5"</c> is painted a
/// pixel lower than its <c>getExtentOfChar</c> says. The <c>y</c> of a shifted <c>tspan</c> is written the same way.
/// </para>
/// <para>
/// A <c>text</c> or <c>tspan</c> that holds text gets the <c>y</c> of its first character, and the others keep the
/// <c>y</c> flutter_svg carries over from the element before. Text after a <c>tspan</c> in the same parent continues
/// at that <c>tspan</c>'s <c>y</c>.
/// </para>
/// <para>
/// flutter_svg moves an element with both <c>x</c> and <c>y</c> into the root's coordinates when its transform to the
/// root only translates and scales, and then draws its text at its own font size, unscaled. A <c>tspan</c> that
/// continues the line after it, with neither, it draws through that transform again. So under a transform that
/// scales, such an element gets <c>dy</c> in place of <c>y</c>, which keeps it in its own coordinates, and under one
/// that only translates, a continuing <c>tspan</c> gets the opposite translation as its <c>transform</c>. SVG gives a
/// <c>tspan</c> no transform, so a browser draws it as before.
/// </para>
/// </remarks>
internal sealed class TextPlacement(ITextMeasurer measurer, string fontFamily)
{
	// The y of the last placed character before any baseline moved it, the y and dy that apply to the next character,
	// whether a character of the text has been placed, and the y flutter_svg is at.
	private double _y;
	private double? _pendingY;
	private double? _pendingDy;
	private bool _placed;
	private double _written;

	// Whether flutter_svg moved the run the next continuing tspan follows into the root's coordinates.
	private bool _moved;

	/// <summary>
	/// Replaces the <c>y</c> and <c>dy</c> of <paramref name="output"/>, the attributes of <paramref name="element"/>,
	/// a resolved <c>text</c> or <c>tspan</c>, with the <c>y</c> flutter_svg draws it at, and gives a <c>text</c> the
	/// font family.
	/// </summary>
	/// <param name="holdsText">Whether text, rather than a child or the element's end, follows the start tag.</param>
	/// <param name="toRoot">The element's transform to the root's viewport, its own included, as flutter_svg composes it.</param>
	/// <exception cref="InvalidOperationException">A <c>y</c> or <c>dy</c> is a list or not a length.</exception>
	public void Place(CssElement element, ResolvedAttributes output, bool holdsText, Affine toRoot)
	{
		var isText = element.Name == "text";
		if (isText)
		{
			(_y, _pendingY, _pendingDy, _placed, _written, _moved) = (0, null, null, false, 0, false);
		}

		var size = element.Style!.FontSize;
		var ownY = Coordinate(element, "y", size);
		var ownDy = Coordinate(element, "dy", size);
		if (_placed && (ownY is not null || ownDy is not null))
		{
			(_pendingY, _pendingDy, _placed) = (null, null, false);
		}

		_pendingY = ownY ?? _pendingY;
		_pendingDy = ownDy ?? _pendingDy;
		output.Remove("y", "dy", "font-family");

		var position = _placed ? _y : (_pendingY ?? _y) + (_pendingDy ?? 0);
		var shift = Shift(element);

		// Chromium paints a tspan's characters on a baseline it rounds to a whole pixel before it shifts it, and a text's
		// own characters on the shifted baseline it rounds after.
		var y = (!isText && shift != 0 ? Math.Floor(position + 0.5) : position) + shift;
		if (holdsText)
		{
			(_y, _pendingY, _pendingDy, _placed) = (position, null, null, true);
		}

		var hasX = element.HasAttribute("x");
		var aligned = toRoot.B == 0 && toRoot.C == 0 && toRoot.A > 0 && toRoot.D > 0;
		if (isText || ownY is not null || ownDy is not null || hasX || y != _written)
		{
			if (hasX && aligned && (toRoot.A != 1 || toRoot.D != 1))
			{
				output.AddNumber("dy", Math.Round(Math.Round(y, 4) - Math.Round(_written, 4), 4));
				_moved = false;
			}
			else
			{
				output.AddNumber("y", Math.Round(y, 4));
				_moved = hasX && aligned;
			}

			_written = y;
		}
		else if (_moved && !hasX && toRoot.A == 1 && toRoot.D == 1 && toRoot.B == 0 && toRoot.C == 0 && (toRoot.E != 0 || toRoot.F != 0))
		{
			output.AddTranslate(-toRoot.E, -toRoot.F);
		}

		if (isText)
		{
			output.Add("font-family", fontFamily);
		}
	}

	/// <summary>How far below the alphabetic baseline Chromium draws <paramref name="element"/>'s baseline.</summary>
	internal double Shift(CssElement element)
	{
		if (!(element.TryAttribute("alignment-baseline", out var baseline) && !IsAuto(baseline)) && !Dominant(element, out baseline))
		{
			return 0;
		}

		var style = element.Style!;
		var metrics = measurer.Measure("x", new FontSpec(fontFamily, style.FontSize, (int)Math.Round(style.FontWeight)));
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var xHeight = metrics.XHeight > 0 ? metrics.XHeight : style.FontSize / 2;
		var name = baseline.Trim();
		return Is(name, "text-before-edge") || Is(name, "before-edge") ? ascent
			: Is(name, "hanging") ? 0.8 * ascent
			: Is(name, "central") ? (ascent - descent) / 2
			: Is(name, "mathematical") ? ascent / 2
			: Is(name, "middle") ? xHeight / 2
			: Is(name, "ideographic") || Is(name, "text-after-edge") || Is(name, "after-edge") ? -descent
			: 0;
	}

	private static bool Dominant(CssElement element, out ReadOnlySpan<char> baseline)
	{
		for (var e = element; e is not null; e = e.Parent)
		{
			if (e.TryAttribute("dominant-baseline", out var value) && !value.Trim().Equals("inherit", StringComparison.OrdinalIgnoreCase))
			{
				baseline = value;
				return true;
			}
		}

		baseline = default;
		return false;
	}

	private static bool IsAuto(ReadOnlySpan<char> value)
	{
		var name = value.Trim();
		return name.IsEmpty || Is(name, "auto") || Is(name, "baseline") || Is(name, "inherit");
	}

	private static bool Is(ReadOnlySpan<char> value, string name) => value.Equals(name, StringComparison.OrdinalIgnoreCase);

	private static double? Coordinate(CssElement element, string name, double fontSize)
	{
		if (!element.TryAttribute(name, out var text))
		{
			return null;
		}

		if (text.Trim().ContainsAny(" ,\t\n\r"))
		{
			throw new InvalidOperationException($"The attribute output places text by one {name}, not the list '{text}'.");
		}

		return AttributeStyles.Length(text, fontSize) is { } length && double.IsFinite(length)
			? length
			: throw new InvalidOperationException($"The attribute output cannot place text at the {name} '{text}'.");
	}
}
