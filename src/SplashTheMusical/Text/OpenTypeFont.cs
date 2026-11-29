namespace SplashTheMusical.Text;

/// <summary>
/// What text measurement needs from one face of a TrueType or OpenType font file: the units per em, the line box, the
/// x-height, the weight and style, the glyph of each character, the advance of each glyph and the kerning.
/// </summary>
/// <remarks>
/// It reads <c>head</c>, <c>hhea</c>, <c>maxp</c>, <c>hmtx</c>, <c>cmap</c>, <c>OS/2</c>, <c>kern</c> and <c>GPOS</c>,
/// which TrueType and CFF outlines share, and no outline. A variable font is read at its default instance, because
/// <c>hmtx</c> holds that instance's advances. The face keeps none of the file's bytes.
/// </remarks>
internal sealed class OpenTypeFont
{
	private const uint TrueType = 0x00010000;
	private const uint Cff = 0x4F54544F; // OTTO
	private const uint AppleTrueType = 0x74727565; // true
	private const uint Collection = 0x74746366; // ttcf
	private const uint Woff = 0x774F4646; // wOFF
	private const uint Woff2 = 0x774F4632; // wOF2

	private readonly ushort[] _advances;

	private OpenTypeFont(
		int unitsPerEm,
		int hheaAscender,
		int hheaDescender,
		(int Ascent, int Descent, int LineGap) lineBox,
		int xHeight,
		int weight,
		FontStyle style,
		ushort[] advances,
		OpenTypeCharacterMap characters,
		OpenTypeKerning kerning)
	{
		UnitsPerEm = unitsPerEm;
		HheaAscender = hheaAscender;
		HheaDescender = hheaDescender;
		(Ascent, Descent, LineGap) = lineBox;
		XHeight = xHeight;
		Weight = weight;
		Style = style;
		_advances = advances;
		Characters = characters;
		Kerning = kerning;
		var letters = 0;
		var sum = 0L;
		for (var c = 'a'; c <= 'z'; c++)
		{
			var glyph = characters.Glyph(c);
			if (glyph != 0)
			{
				letters++;
				sum += Advance(glyph);
			}
		}

		FallbackAdvance = letters == 0 ? unitsPerEm / 2 : (int)Math.Round((double)sum / letters);
	}

	public int UnitsPerEm { get; }

	/// <summary>The ascender of <c>hhea</c>.</summary>
	public int HheaAscender { get; }

	/// <summary>The descender of <c>hhea</c>. It is negative.</summary>
	public int HheaDescender { get; }

	/// <summary>The distance from the baseline to the top of the line box, as Chromium picks it.</summary>
	public int Ascent { get; }

	/// <summary>The distance from the baseline to the bottom of the line box, as a positive number.</summary>
	public int Descent { get; }

	public int LineGap { get; }

	/// <summary>The <c>sxHeight</c> of <c>OS/2</c> version 2 or later, or 0.</summary>
	public int XHeight { get; }

	/// <summary>The <c>usWeightClass</c> of <c>OS/2</c>, or 400 without one.</summary>
	public int Weight { get; }

	public FontStyle Style { get; }

	/// <summary>The width of a letter of a script the face does not cover: the mean advance of the letters a to z.</summary>
	public int FallbackAdvance { get; }

	public OpenTypeCharacterMap Characters { get; }

	public OpenTypeKerning Kerning { get; }

	/// <summary>The advance of <paramref name="glyph"/>. Glyphs past the last long metric share its advance.</summary>
	public int Advance(int glyph) => _advances[Math.Min(glyph, _advances.Length - 1)];

	/// <exception cref="InvalidDataException">The file is not a font file this reads, or it is truncated or corrupted.</exception>
	public static OpenTypeFont Read(ReadOnlySpan<byte> file)
	{
		var head = Table(file, "head", required: true);
		var hhea = Table(file, "hhea", required: true);
		var maxp = Table(file, "maxp", required: true);
		var hmtx = Table(file, "hmtx", required: true);
		var cmap = Table(file, "cmap", required: true);
		var os2 = Table(file, "OS/2", required: false);
		var kern = Table(file, "kern", required: false);
		var gpos = Table(file, "GPOS", required: false);

		var unitsPerEm = head.U16(18);
		if (unitsPerEm is < 16 or > 16384)
		{
			throw head.Invalid($"gives {unitsPerEm} units per em, outside 16 to 16384");
		}

		if (maxp.U16(4) == 0)
		{
			throw maxp.Invalid("gives no glyphs");
		}

		var metricCount = hhea.U16(34);
		if (metricCount == 0)
		{
			throw hhea.Invalid("gives no horizontal metrics");
		}

		hmtx.Require(0, metricCount, 4);
		var advances = new ushort[metricCount];
		for (var g = 0; g < advances.Length; g++)
		{
			advances[g] = (ushort)hmtx.U16(4 * g);
		}

		var ascender = hhea.S16(4);
		var descender = hhea.S16(6);
		var lineBox = (Ascent: ascender, Descent: -descender, LineGap: hhea.S16(8));
		var weight = 400;
		var style = (head.U16(44) & 0x2) != 0 ? FontStyle.Italic : FontStyle.Normal;
		var xHeight = 0;
		if (os2.Length >= 78)
		{
			var weightClass = os2.U16(4);
			weight = weightClass switch
			{
				>= 1 and <= 9 => weightClass * 100,
				>= 1 and <= 1000 => weightClass,
				_ => 400,
			};
			var selection = os2.U16(62);
			style = (selection & 0x1) != 0 ? FontStyle.Italic : (selection & 0x200) != 0 ? FontStyle.Oblique : style;
			var typo = (Ascent: os2.S16(68), Descent: -os2.S16(70), LineGap: os2.S16(72));
			if ((selection & 0x80) != 0)
			{
				// USE_TYPO_METRICS.
				lineBox = typo;
			}
			else if (ascender == 0 && descender == 0)
			{
				lineBox = typo.Ascent != 0 || typo.Descent != 0 ? typo : (os2.U16(74), os2.U16(76), 0);
			}

			if (os2.U16(0) >= 2 && os2.Length >= 88)
			{
				xHeight = os2.S16(86);
			}
		}

		var kerning = OpenTypeKerning.None;
		if (gpos.Length > 0 && OpenTypeKerning.HasKernFeature(gpos))
		{
			kerning = OpenTypeKerning.FromGpos(gpos);
		}
		else if (kern.Length > 0)
		{
			kerning = OpenTypeKerning.FromKernTable(kern);
		}

		return new OpenTypeFont(unitsPerEm, ascender, descender, lineBox, xHeight, weight, style, advances, OpenTypeCharacterMap.Read(cmap), kerning);
	}

	/// <summary>The table <paramref name="tag"/> of <paramref name="file"/>, or an empty one when it has none and it is not required.</summary>
	/// <exception cref="InvalidDataException">The file is not a font file this reads, or the table is missing or outside the file.</exception>
	public static FontData Table(ReadOnlySpan<byte> file, string tag, bool required)
	{
		var directory = new FontData("table directory", file);
		var version = directory.U32(0);
		switch (version)
		{
			case TrueType or Cff or AppleTrueType:
				break;
			case Collection:
				throw new InvalidDataException("The file is a font collection. Pass each face of it as its own font file.");
			case Woff or Woff2:
				throw new InvalidDataException("The file is a WOFF font. Pass the TrueType or OpenType font file it compresses.");
			default:
				throw new InvalidDataException("The file is not a TrueType or OpenType font.");
		}

		var count = directory.U16(4);
		directory.Require(12, count, 16);
		var wanted = ((uint)tag[0] << 24) | ((uint)tag[1] << 16) | ((uint)tag[2] << 8) | tag[3];
		for (var i = 0; i < count; i++)
		{
			var record = 12 + (16 * i);
			if (directory.U32(record) == wanted)
			{
				long offset = directory.U32(record + 8);
				long length = directory.U32(record + 12);
				if (offset + length > file.Length)
				{
					throw new InvalidDataException($"The font's {tag} table ends at byte {offset + length} of a file of {file.Length} bytes.");
				}

				return new FontData(tag, file.Slice((int)offset, (int)length));
			}
		}

		if (required)
		{
			throw new InvalidDataException($"The font has no {tag} table.");
		}

		return new FontData(tag, []);
	}
}
