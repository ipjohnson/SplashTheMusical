namespace SplashTheMusical.Text;

/// <summary>
/// The glyph of each character a font's <c>cmap</c> maps, as runs of consecutive characters on consecutive glyphs.
/// </summary>
/// <remarks>
/// It reads one Unicode subtable: format 12 under Windows UCS-4 or Unicode full repertoire when the font has one,
/// otherwise format 4 under Windows Unicode BMP or a Unicode platform encoding.
/// </remarks>
internal sealed class OpenTypeCharacterMap
{
	private const int AsciiCount = 128;

	private readonly ushort[] _ascii;
	private readonly int[] _starts;
	private readonly int[] _ends;
	private readonly int[] _glyphs;

	private OpenTypeCharacterMap(List<int> starts, List<int> ends, List<int> glyphs)
	{
		_starts = [.. starts];
		_ends = [.. ends];
		_glyphs = [.. glyphs];
		_ascii = new ushort[AsciiCount];
		for (var c = 0; c < AsciiCount; c++)
		{
			_ascii[c] = (ushort)Search(c);
		}
	}

	/// <summary>The number of runs.</summary>
	public int RunCount => _starts.Length;

	/// <summary>The first character, the last character and the glyph of the first character of run <paramref name="index"/>.</summary>
	public (int Start, int End, int Glyph) Run(int index) => (_starts[index], _ends[index], _glyphs[index]);

	/// <summary>The glyph of <paramref name="codePoint"/>, or 0 when the font does not map it.</summary>
	public int Glyph(int codePoint) => (uint)codePoint < AsciiCount ? _ascii[codePoint] : Search(codePoint);

	public static OpenTypeCharacterMap Read(FontData cmap)
	{
		var count = cmap.U16(2);
		cmap.Require(4, count, 8);
		long format12 = -1;
		long format4 = -1;
		for (var i = 0; i < count; i++)
		{
			var record = 4 + (8 * i);
			var platform = cmap.U16(record);
			var encoding = cmap.U16(record + 2);
			var offset = cmap.U32(record + 4);
			var format = cmap.U16(offset);
			var full = (platform == 3 && encoding == 10) || (platform == 0 && encoding is 4 or 6);
			var bmp = (platform == 3 && encoding == 1) || (platform == 0 && encoding <= 3);
			if (format == 12 && full && format12 < 0)
			{
				format12 = offset;
			}
			else if (format == 4 && bmp && (format4 < 0 || (platform == 3 && encoding == 1)))
			{
				format4 = offset;
			}
		}

		var starts = new List<int>();
		var ends = new List<int>();
		var glyphs = new List<int>();
		if (format12 >= 0)
		{
			Format12(cmap.From(format12), starts, ends, glyphs);
		}
		else if (format4 >= 0)
		{
			Format4(cmap.From(format4), starts, ends, glyphs);
		}
		else
		{
			throw cmap.Invalid("has no Unicode subtable of format 4 or 12");
		}

		return new OpenTypeCharacterMap(starts, ends, glyphs);
	}

	private static void Format4(FontData table, List<int> starts, List<int> ends, List<int> glyphs)
	{
		var segments = table.U16(6) / 2;
		var endsAt = 14;
		var startsAt = endsAt + (2 * segments) + 2;
		var deltasAt = startsAt + (2 * segments);
		var rangeOffsetsAt = deltasAt + (2 * segments);
		table.Require(rangeOffsetsAt, segments, 2);
		var next = 0;
		for (var s = 0; s < segments; s++)
		{
			var end = Math.Min(table.U16(endsAt + (2 * s)), 0xFFFE);
			var first = table.U16(startsAt + (2 * s));
			// A segment that starts inside the last one is cut to the characters after it, so a corrupted table maps
			// each character at most once.
			var start = Math.Max(first, next);
			var delta = table.S16(deltasAt + (2 * s));
			var rangeOffset = table.U16(rangeOffsetsAt + (2 * s));
			for (var c = start; c <= end; c++)
			{
				int glyph;
				if (rangeOffset == 0)
				{
					glyph = (c + delta) & 0xFFFF;
				}
				else
				{
					glyph = table.U16(rangeOffsetsAt + (2 * s) + rangeOffset + (2 * (c - first)));
					if (glyph != 0)
					{
						glyph = (glyph + delta) & 0xFFFF;
					}
				}

				if (glyph != 0)
				{
					Add(c, c, glyph, starts, ends, glyphs);
				}
			}

			next = Math.Max(next, end + 1);
		}
	}

	private static void Format12(FontData table, List<int> starts, List<int> ends, List<int> glyphs)
	{
		var count = table.U32(12);
		table.Require(16, count, 12);
		long next = 0;
		for (var g = 0L; g < count; g++)
		{
			var record = 16 + (12 * g);
			long start = table.U32(record);
			long end = Math.Min(table.U32(record + 4), 0x10FFFF);
			long glyph = table.U32(record + 8);
			if (start < next)
			{
				glyph += next - start;
				start = next;
			}

			// Glyph ids are 16 bits.
			end = Math.Min(end, start + (0xFFFF - glyph));
			if (start <= end)
			{
				if (glyph == 0)
				{
					glyph = 1;
					start++;
				}

				if (start <= end)
				{
					Add((int)start, (int)end, (int)glyph, starts, ends, glyphs);
				}

				next = end + 1;
			}
		}
	}

	private static void Add(int start, int end, int glyph, List<int> starts, List<int> ends, List<int> glyphs)
	{
		if (ends.Count > 0 && start == ends[^1] + 1 && glyph == glyphs[^1] + (start - starts[^1]))
		{
			ends[^1] = end;
			return;
		}

		starts.Add(start);
		ends.Add(end);
		glyphs.Add(glyph);
	}

	private int Search(int codePoint)
	{
		var lo = 0;
		var hi = _starts.Length - 1;
		while (lo <= hi)
		{
			var mid = (lo + hi) >>> 1;
			if (codePoint < _starts[mid])
			{
				hi = mid - 1;
			}
			else if (codePoint > _ends[mid])
			{
				lo = mid + 1;
			}
			else
			{
				return _glyphs[mid] + (codePoint - _starts[mid]);
			}
		}

		return 0;
	}
}
