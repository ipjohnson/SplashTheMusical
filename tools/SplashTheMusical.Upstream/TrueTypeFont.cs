using SplashTheMusical.Text;

namespace SplashTheMusical.Upstream;

/// <summary>The metrics of a TrueType or OpenType font file that the generated tables hold, read by the core's <c>OpenTypeFont</c>.</summary>
/// <param name="UnitsPerEm">The design units of one em, from <c>head</c>.</param>
/// <param name="Ascender">The ascender from <c>hhea</c>, in design units.</param>
/// <param name="Descender">The descender from <c>hhea</c>, in design units. It is negative.</param>
/// <param name="XHeight">The <c>sxHeight</c> of <c>OS/2</c>, in design units, or 0 when the font gives none.</param>
/// <param name="Advances">The advance width of each Basic Multilingual Plane character the <c>cmap</c> maps, in design units.</param>
/// <param name="Kerning">The horizontal kerning of each pair of those characters, in design units, from the <c>kern</c> table.</param>
/// <param name="Ink">
/// The box of the outline of each printable ASCII character the font maps, from its <c>glyf</c> header, in design
/// units with y up. A character without an outline, such as the space, has an empty box at 0. A font without
/// <c>glyf</c> has none.
/// </param>
public sealed record TrueTypeFont(
	int UnitsPerEm,
	int Ascender,
	int Descender,
	int XHeight,
	SortedDictionary<char, int> Advances,
	SortedDictionary<(char Left, char Right), int> Kerning,
	SortedDictionary<char, (int XMin, int YMin, int XMax, int YMax)> Ink
)
{
	public static TrueTypeFont Read(byte[] file)
	{
		var font = OpenTypeFont.Read(file);
		var advances = new SortedDictionary<char, int>();
		var byGlyph = new Dictionary<int, List<char>>();
		for (var r = 0; r < font.Characters.RunCount; r++)
		{
			var (start, end, glyph) = font.Characters.Run(r);
			for (var c = start; c <= Math.Min(end, 0xFFFF); c++)
			{
				var g = glyph + (c - start);
				advances[(char)c] = font.Advance(g);
				if (!byGlyph.TryGetValue(g, out var characters))
				{
					byGlyph[g] = characters = [];
				}

				characters.Add((char)c);
			}
		}

		var kerning = new SortedDictionary<(char, char), int>();
		var kern = OpenTypeFont.Table(file, "kern", required: false);
		if (kern.Length > 0)
		{
			foreach (var ((left, right), value) in OpenTypeKerning.KernTablePairs(kern))
			{
				if (byGlyph.TryGetValue(left, out var lefts) && byGlyph.TryGetValue(right, out var rights))
				{
					foreach (var l in lefts)
					{
						foreach (var r in rights)
						{
							kerning[(l, r)] = value;
						}
					}
				}
			}
		}

		return new TrueTypeFont(font.UnitsPerEm, font.HheaAscender, font.HheaDescender, font.XHeight, advances, kerning, ReadInk(file, font));
	}

	private static SortedDictionary<char, (int, int, int, int)> ReadInk(byte[] file, OpenTypeFont font)
	{
		var ink = new SortedDictionary<char, (int, int, int, int)>();
		var glyf = OpenTypeFont.Table(file, "glyf", required: false);
		if (glyf.Length == 0)
		{
			return ink;
		}

		var longOffsets = OpenTypeFont.Table(file, "head", required: true).S16(50) != 0;
		var loca = OpenTypeFont.Table(file, "loca", required: true);
		for (var c = ' '; c <= '~'; c++)
		{
			var glyph = font.Characters.Glyph(c);
			if (glyph == 0)
			{
				continue;
			}

			var start = longOffsets ? loca.U32(4L * glyph) : 2L * loca.U16(2L * glyph);
			var end = longOffsets ? loca.U32(4L * (glyph + 1)) : 2L * loca.U16(2L * (glyph + 1));
			ink[c] = end == start
				? (0, 0, 0, 0)
				: (glyf.S16(start + 2), glyf.S16(start + 4), glyf.S16(start + 6), glyf.S16(start + 8));
		}

		return ink;
	}
}
