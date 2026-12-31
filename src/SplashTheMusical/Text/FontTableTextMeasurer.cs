using System.Globalization;

namespace SplashTheMusical.Text;

/// <summary>
/// The default <see cref="ITextMeasurer"/>. It adds the advance widths and the kerning of the generated tables of
/// <see cref="FontTables"/>.
/// </summary>
/// <remarks>
/// It takes the first family of the CSS list it has a table for, and the generic sans-serif table when it has none. A
/// weight over 500 takes the bold face, and italic or oblique the italic face, as CSS font matching does for a family
/// with only those faces. A character outside the table is as wide as its script's fallback: none for marks and
/// format characters, one em for wide characters such as CJK and emoji, and the face's mean letter width for the rest.
/// The first call of each face builds that face's advances and kerning of printable ASCII, so later calls look a pair
/// up by index instead of searching the kerning table.
/// </remarks>
public sealed class FontTableTextMeasurer : ITextMeasurer
{
	// Each face's table for printable ASCII, made on first use.
	private readonly AsciiWidths?[] _ascii = new AsciiWidths?[FontTables.FamilyCount * 4];

	// The first font-family lists Measure read, each with its family, so that a render that measures in a few fonts reads
	// each list once. A list that finds every slot taken is read again on each call, which allocates nothing. No slot is
	// evicted, so the bytes a call allocates do not depend on the fonts other threads measure in.
	private readonly FamilyChoice?[] _families = new FamilyChoice?[8];

	public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font)
	{
		var family = FamilyOf(font.Family);
		var index = (4 * family) + (font.Weight > 500 ? 1 : 0) + (font.Style == FontStyle.Normal ? 0 : 2);
		var face = FontTables.Face(index);
		var ascii = Volatile.Read(ref _ascii[index]) ?? AsciiWidths.Publish(_ascii, index, AsciiWidths.Of(face));
		var units = 0L;
		var previous = '\0';
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (AsciiWidths.Holds(c))
			{
				var width = ascii.Advance(c);
				if (width >= 0)
				{
					units += width + (previous == '\0' ? 0 : AsciiWidths.Holds(previous) ? ascii.Kerning(previous, c) : face.Kerning(previous, c));
					previous = c;
					continue;
				}
			}

			var advance = face.Advance(c);
			if (advance >= 0)
			{
				units += advance + (previous == '\0' ? 0 : face.Kerning(previous, c));
				previous = c;
				continue;
			}

			previous = '\0';
			if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
			{
				units += Fallback(char.ConvertToUtf32(c, text[i + 1]), face.UnitsPerEm, face.FallbackAdvance);
				i++;
			}
			else
			{
				units += Fallback(c, face.UnitsPerEm, face.FallbackAdvance);
			}
		}

		var scale = font.Size / face.UnitsPerEm;
		return new TextMetrics(units * scale, face.Ascender * scale, -face.Descender * scale) { XHeight = face.XHeight * scale };
	}

	/// <summary>
	/// The box of the outlines of the printable ASCII characters of <paramref name="text"/>, which the tables hold. Any
	/// other character moves the pen as <see cref="Measure"/> does and adds no outline.
	/// </summary>
	internal TextInk? Ink(ReadOnlySpan<char> text, in FontSpec font)
	{
		var face = FontTables.Face((4 * FamilyOf(font.Family)) + (font.Weight > 500 ? 1 : 0) + (font.Style == FontStyle.Normal ? 0 : 2));
		long pen = 0;
		int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
		var previous = '\0';
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			var advance = face.Advance(c);
			if (advance < 0)
			{
				previous = '\0';
				if (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
				{
					pen += Fallback(char.ConvertToUtf32(c, text[i + 1]), face.UnitsPerEm, face.FallbackAdvance);
					i++;
				}
				else
				{
					pen += Fallback(c, face.UnitsPerEm, face.FallbackAdvance);
				}

				continue;
			}

			pen += previous == '\0' ? 0 : face.Kerning(previous, c);
			previous = c;
			if (face.Ink(c, out var xMin, out var yMin, out var xMax, out var yMax) && (xMin != xMax || yMin != yMax))
			{
				left = (int)Math.Min(left, pen + xMin);
				right = (int)Math.Max(right, pen + xMax);
				top = Math.Min(top, -yMax);
				bottom = Math.Max(bottom, -yMin);
			}

			pen += advance;
		}

		if (left > right)
		{
			return null;
		}

		var scale = font.Size / face.UnitsPerEm;
		return new TextInk(left * scale, top * scale, right * scale, bottom * scale);
	}

	/// <summary>The index of the face of <see cref="FontTables.Face"/> that draws <paramref name="font"/>.</summary>
	internal static int FaceIndex(in FontSpec font) =>
		(4 * Family(font.Family)) + (font.Weight > 500 ? 1 : 0) + (font.Style == FontStyle.Normal ? 0 : 2);

	/// <summary>The index of the first family of a CSS <c>font-family</c> list that has a table, or the sans-serif family 0.</summary>
	internal static int Family(ReadOnlySpan<char> families)
	{
		foreach (var range in families.Split(','))
		{
			var name = families[range].Trim();
			if (name.Length >= 2 && (name[0] is '"' or '\'') && name[^1] == name[0])
			{
				name = name[1..^1].Trim();
			}

			var family = FontTables.FindFamily(name);
			if (family >= 0)
			{
				return family;
			}
		}

		return 0;
	}

	private int FamilyOf(string families)
	{
		for (var i = 0; i < _families.Length; i++)
		{
			if (Volatile.Read(ref _families[i]) is { } kept && string.Equals(kept.Families, families, StringComparison.Ordinal))
			{
				return kept.Family;
			}
		}

		var family = Family(families);
		for (var i = 0; i < _families.Length; i++)
		{
			if (Volatile.Read(ref _families[i]) is null)
			{
				Interlocked.CompareExchange(ref _families[i], new FamilyChoice(families, family), null);
				break;
			}
		}

		return family;
	}

	private sealed class FamilyChoice(string families, int family)
	{
		public string Families { get; } = families;

		public int Family { get; } = family;
	}

	/// <summary>The width, in design units, of a character the face does not map. A lone surrogate is as wide as a letter.</summary>
	internal static int Fallback(int codePoint, int unitsPerEm, int letterAdvance)
	{
		switch (CharUnicodeInfo.GetUnicodeCategory(codePoint))
		{
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.EnclosingMark:
			case UnicodeCategory.Format:
			case UnicodeCategory.Control:
				return 0;
		}

		return IsWide(codePoint) ? unitsPerEm : letterAdvance;
	}

	/// <summary>True for the East Asian wide and fullwidth blocks and the emoji blocks.</summary>
	private static bool IsWide(int c) =>
		c is (>= 0x1100 and <= 0x115F) // Hangul Jamo initials
			or (>= 0x2E80 and <= 0x303E) // CJK radicals, punctuation
			or (>= 0x3041 and <= 0x33FF) // kana, CJK compatibility
			or (>= 0x3400 and <= 0x4DBF) // CJK extension A
			or (>= 0x4E00 and <= 0x9FFF) // CJK unified ideographs
			or (>= 0xA000 and <= 0xA4CF) // Yi
			or (>= 0xAC00 and <= 0xD7A3) // Hangul syllables
			or (>= 0xF900 and <= 0xFAFF) // CJK compatibility ideographs
			or (>= 0xFE30 and <= 0xFE4F) // CJK compatibility forms
			or (>= 0xFF00 and <= 0xFF60) // fullwidth forms
			or (>= 0xFFE0 and <= 0xFFE6)
			or (>= 0x2600 and <= 0x27BF) // miscellaneous symbols, dingbats
			or (>= 0x1F000 and <= 0x1FAFF) // emoji
			or (>= 0x20000 and <= 0x3FFFD); // CJK extensions B and later
}
