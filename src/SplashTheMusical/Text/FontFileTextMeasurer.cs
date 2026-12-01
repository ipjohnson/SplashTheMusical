namespace SplashTheMusical.Text;

/// <summary>
/// An <see cref="ITextMeasurer"/> built from a host's own TrueType or OpenType font files, one file per face, for a
/// host that draws labels in that font.
/// </summary>
/// <remarks>
/// <para>
/// It measures every text in its own family, whatever family the <see cref="FontSpec"/> names, because a host that
/// draws in one font draws every label in it. Draw the SVG in <see cref="Family"/>.
/// </para>
/// <para>
/// The width is the sum of the advances of <c>hmtx</c> with the kerning, as <see cref="FontTableTextMeasurer"/> adds
/// them. TrueType and CFF outlines both keep their advances in <c>hmtx</c>. The kerning is the pair adjustment of the
/// <c>GPOS</c> <c>kern</c> feature, for the Latin script or else the default script, and the <c>kern</c> table when
/// <c>GPOS</c> has no <c>kern</c> feature. A font with neither is measured without kerning. Ligatures and other
/// substitutions are not applied. A character the font does not map is as wide as <see cref="FontTableTextMeasurer"/>
/// makes it: none for marks and format characters, one em for wide characters such as CJK and emoji, and the face's
/// mean letter width for the rest.
/// </para>
/// <para>
/// The ascent and descent are those of <c>OS/2</c>'s typo metrics when its <c>USE_TYPO_METRICS</c> flag is set, and
/// otherwise those of <c>hhea</c>, as Chromium reads them. The weight and style of a face are its <c>OS/2</c>
/// <c>usWeightClass</c> and <c>fsSelection</c>. A <see cref="FontSpec"/> gets the face CSS font matching picks from
/// them. A variable font file is one face at its default instance: its advances and weight are that instance's.
/// </para>
/// <para>
/// The measurer keeps no reference to the files. It is thread safe. The first call of each face builds that face's
/// advances and kerning of printable ASCII, about 9 KB, and later calls allocate nothing.
/// </para>
/// </remarks>
public sealed class FontFileTextMeasurer : ITextMeasurer
{
	private readonly OpenTypeFont[] _faces;

	// Each face's table for printable ASCII, made on first use.
	private readonly AsciiWidths?[] _ascii;

	private FontFileTextMeasurer(string family, OpenTypeFont[] faces)
	{
		Family = family;
		_faces = faces;
		_ascii = new AsciiWidths?[faces.Length];
	}

	/// <summary>The family name the measurer was built under.</summary>
	public string Family { get; }

	/// <summary>Builds a measurer from the bytes of each face's font file.</summary>
	/// <param name="family">The family name the host draws the SVG in.</param>
	/// <param name="fontFiles">One TrueType or OpenType file per face, such as regular, bold, italic and bold italic.</param>
	/// <exception cref="ArgumentException">
	/// <paramref name="family"/> is empty, no file is given, or two files have the same weight and style.
	/// </exception>
	/// <exception cref="InvalidDataException">A file is not a TrueType or OpenType font, or it is truncated or corrupted.</exception>
	public static FontFileTextMeasurer FromBytes(string family, params IEnumerable<byte[]> fontFiles)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(family);
		ArgumentNullException.ThrowIfNull(fontFiles);
		var faces = new List<OpenTypeFont>();
		foreach (var file in fontFiles)
		{
			ArgumentNullException.ThrowIfNull(file, nameof(fontFiles));
			faces.Add(Read(family, faces.Count, file));
		}

		return Build(family, faces);
	}

	/// <summary>Builds a measurer from a stream of each face's font file, which it reads to the end and does not close.</summary>
	/// <inheritdoc cref="FromBytes" path="/param"/>
	/// <inheritdoc cref="FromBytes" path="/exception"/>
	public static FontFileTextMeasurer FromStreams(string family, params IEnumerable<Stream> fontFiles)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(family);
		ArgumentNullException.ThrowIfNull(fontFiles);
		var faces = new List<OpenTypeFont>();
		foreach (var stream in fontFiles)
		{
			ArgumentNullException.ThrowIfNull(stream, nameof(fontFiles));
			using var copy = new MemoryStream();
			stream.CopyTo(copy);
			faces.Add(Read(family, faces.Count, copy.GetBuffer().AsSpan(0, (int)copy.Length)));
		}

		return Build(family, faces);
	}

	public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font)
	{
		var index = FaceIndex(font.Weight, font.Style);
		var face = _faces[index];
		var ascii = Volatile.Read(ref _ascii[index]) ?? AsciiWidths.Publish(_ascii, index, AsciiWidths.Of(face));
		var units = 0L;
		var previous = 0;

		// The character of the previous glyph when it is printable ASCII, or '\0'.
		var previousAscii = '\0';
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (AsciiWidths.Holds(c))
			{
				var width = ascii.Advance(c);
				if (width >= 0)
				{
					var asciiGlyph = ascii.Glyph(c);
					units += width + (previous == 0 ? 0 : previousAscii != '\0' ? ascii.Kerning(previousAscii, c) : face.Kerning.Kerning(previous, asciiGlyph));
					previous = asciiGlyph;
					previousAscii = c;
					continue;
				}
			}

			previousAscii = '\0';
			int codePoint = text[i];
			if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
			{
				codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
				i++;
			}

			var glyph = face.Characters.Glyph(codePoint);
			if (glyph != 0)
			{
				units += face.Advance(glyph) + (previous == 0 ? 0 : face.Kerning.Kerning(previous, glyph));
				previous = glyph;
			}
			else
			{
				previous = 0;
				units += FontTableTextMeasurer.Fallback(codePoint, face.UnitsPerEm, face.FallbackAdvance);
			}
		}

		var scale = font.Size / face.UnitsPerEm;
		return new TextMetrics(units * scale, face.Ascent * scale, face.Descent * scale) { XHeight = face.XHeight * scale };
	}

	/// <summary>
	/// The face CSS font matching picks: the faces of the nearest style first, then within them the nearest weight. A
	/// weight from 400 to 500 looks up to 500, then down, then up past 500. A lighter weight looks down then up, and a
	/// heavier one up then down.
	/// </summary>
	internal int FaceIndex(int weight, FontStyle style)
	{
		ReadOnlySpan<FontStyle> order = style switch
		{
			FontStyle.Italic => [FontStyle.Italic, FontStyle.Oblique, FontStyle.Normal],
			FontStyle.Oblique => [FontStyle.Oblique, FontStyle.Italic, FontStyle.Normal],
			_ => [FontStyle.Normal, FontStyle.Oblique, FontStyle.Italic],
		};
		foreach (var wanted in order)
		{
			var best = -1;
			for (var i = 0; i < _faces.Length; i++)
			{
				if (_faces[i].Style == wanted && (best < 0 || Nearer(_faces[i].Weight, _faces[best].Weight, weight)))
				{
					best = i;
				}
			}

			if (best >= 0)
			{
				return best;
			}
		}

		return 0;
	}

	/// <summary>True when CSS font matching prefers a face of weight <paramref name="a"/> to one of <paramref name="b"/> for <paramref name="wanted"/>.</summary>
	private static bool Nearer(int a, int b, int wanted) => Rank(a, wanted) < Rank(b, wanted);

	/// <summary>The order CSS font matching tries a face's weight in: lower is tried first.</summary>
	private static int Rank(int weight, int wanted)
	{
		if (weight == wanted)
		{
			return 0;
		}

		if (wanted is >= 400 and <= 500)
		{
			if (weight > wanted && weight <= 500)
			{
				return weight - wanted;
			}

			return weight < wanted ? 1000 + (wanted - weight) : 2000 + (weight - wanted);
		}

		if (wanted < 400)
		{
			return weight < wanted ? wanted - weight : 1000 + (weight - wanted);
		}

		return weight > wanted ? weight - wanted : 1000 + (wanted - weight);
	}

	private static OpenTypeFont Read(string family, int index, ReadOnlySpan<byte> file)
	{
		try
		{
			return OpenTypeFont.Read(file);
		}
		catch (InvalidDataException exception)
		{
			throw new InvalidDataException($"Font file {index + 1} of {family} cannot be read: {exception.Message}", exception);
		}
	}

	private static FontFileTextMeasurer Build(string family, List<OpenTypeFont> faces)
	{
		if (faces.Count == 0)
		{
			throw new ArgumentException("A measurer needs at least one font file.", "fontFiles");
		}

		for (var i = 0; i < faces.Count; i++)
		{
			for (var j = 0; j < i; j++)
			{
				if (faces[i].Weight == faces[j].Weight && faces[i].Style == faces[j].Style)
				{
					throw new ArgumentException(
						$"Font files {j + 1} and {i + 1} of {family} are both of weight {faces[i].Weight} and style {faces[i].Style}.",
						"fontFiles");
				}
			}
		}

		return new FontFileTextMeasurer(family, [.. faces]);
	}
}
