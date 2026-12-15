using System.Linq;

namespace SplashTheMusical.Text;

/// <summary>
/// The advances and the kerning of one face for printable ASCII, U+0020 to U+007E, in design units, read from the face's
/// own tables once so a measurer looks a pair up by index instead of searching the face's kerning. The kerning of each
/// pair is an index into the face's distinct values, a byte when there are at most 256 of them, as there are in every
/// Latin font the repository holds, so a table is about 9 KB.
/// </summary>
/// <remarks>
/// A measurer builds one per face on first use and keeps it. It holds only what the face's immutable tables give, so
/// two threads that build one for the same face build equal tables, and the measurer publishes the first with
/// <see cref="Interlocked.CompareExchange{T}(ref T, T, T)"/>.
/// </remarks>
internal sealed class AsciiWidths
{
	public const char First = ' ';

	public const int Count = '~' - ' ' + 1;

	// -1 for a character the face does not map.
	private readonly int[] _advances;
	private readonly byte[]? _kerningIndexes;
	private readonly int[] _kerningValues;

	// A font file's glyph of each character, or 0. The generated tables have no glyphs.
	private readonly int[] _glyphs;

	private AsciiWidths(int[] advances, int[] kerning, int[] glyphs)
	{
		_advances = advances;
		_glyphs = glyphs;
		var values = new List<int> { 0 };
		var indexes = new byte[kerning.Length];
		foreach (var (value, at) in kerning.Select((value, at) => (value, at)))
		{
			var index = values.IndexOf(value);
			if (index < 0)
			{
				index = values.Count;
				values.Add(value);
			}

			if (index > byte.MaxValue)
			{
				_kerningIndexes = null;
				_kerningValues = kerning;
				return;
			}

			indexes[at] = (byte)index;
		}

		_kerningIndexes = indexes;
		_kerningValues = [.. values];
	}

	/// <summary>Whether <paramref name="c"/> is printable ASCII, which the table holds.</summary>
	public static bool Holds(char c) => (uint)(c - First) < Count;

	/// <summary>The table of a face of the generated tables.</summary>
	public static AsciiWidths Of(FontFace face)
	{
		var advances = new int[Count];
		var kerning = new int[Count * Count];
		for (var left = 0; left < Count; left++)
		{
			advances[left] = face.Advance((char)(First + left));
			for (var right = 0; right < Count; right++)
			{
				kerning[(left * Count) + right] = face.Kerning((char)(First + left), (char)(First + right));
			}
		}

		return new AsciiWidths(advances, kerning, []);
	}

	/// <summary>The table of a face of a host's font file. A character the face maps to no glyph has no advance.</summary>
	public static AsciiWidths Of(OpenTypeFont face)
	{
		var advances = new int[Count];
		var glyphs = new int[Count];
		for (var i = 0; i < Count; i++)
		{
			glyphs[i] = face.Characters.Glyph(First + i);
			advances[i] = glyphs[i] == 0 ? -1 : face.Advance(glyphs[i]);
		}

		var kerning = new int[Count * Count];
		for (var left = 0; left < Count; left++)
		{
			for (var right = 0; right < Count; right++)
			{
				if (glyphs[left] != 0 && glyphs[right] != 0)
				{
					kerning[(left * Count) + right] = face.Kerning.Kerning(glyphs[left], glyphs[right]);
				}
			}
		}

		return new AsciiWidths(advances, kerning, glyphs);
	}

	/// <summary>The glyph a font file maps printable ASCII <paramref name="c"/> to.</summary>
	public int Glyph(char c) => _glyphs[c - First];

	/// <summary>The advance of printable ASCII <paramref name="c"/>, or -1 when the face does not map it.</summary>
	public int Advance(char c) => _advances[c - First];

	/// <summary>The kerning between two printable ASCII characters the face maps.</summary>
	public int Kerning(char left, char right)
	{
		var at = ((left - First) * Count) + (right - First);
		return _kerningIndexes is { } indexes ? _kerningValues[indexes[at]] : _kerningValues[at];
	}

	/// <summary>Publishes <paramref name="table"/> at <paramref name="index"/> unless another thread did first, and returns the one published.</summary>
	public static AsciiWidths Publish(AsciiWidths?[] tables, int index, AsciiWidths table) =>
		Interlocked.CompareExchange(ref tables[index], table, null) ?? table;
}
