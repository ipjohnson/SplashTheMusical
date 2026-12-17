using SkiaSharp;
using SplashTheMusical.Text;

namespace SplashTheMusical.Raster;

/// <summary>
/// The typefaces of one call: the host's faces, which it disposes, and those of the system it falls back to, which SkiaSharp's
/// font manager shares between callers and which are left to their finalizers.
/// </summary>
internal sealed class RasterFonts : IDisposable
{
	private readonly List<SKTypeface> _faces;
	private readonly Dictionary<SKTypeface, (OpenTypeKerning Kerning, int UnitsPerEm)> _kerning = [];
	private readonly Dictionary<(string Family, int Weight), SKTypeface> _system = [];
	private readonly Dictionary<(SKTypeface Face, int CodePoint), SKTypeface?> _fallbacks = [];

	private RasterFonts(List<SKTypeface> faces) => _faces = faces;

	/// <summary>
	/// The kerning of a face the host gave, which STM's measurer applies too, from the core's reader of the font file, or
	/// <c>null</c> for a face of the system or a file it does not read.
	/// </summary>
	public (OpenTypeKerning Kerning, int UnitsPerEm)? Kerning(SKTypeface face) => _kerning.TryGetValue(face, out var kerning) ? kerning : null;

	public static RasterFonts Load(IReadOnlyList<byte[]> files)
	{
		ArgumentNullException.ThrowIfNull(files);
		var faces = new List<SKTypeface>(files.Count);
		try
		{
			for (var i = 0; i < files.Count; i++)
			{
				var bytes = files[i] ?? throw new ArgumentException($"RasterOptions.Fonts[{i}] is null.", nameof(files));
				using var data = SKData.CreateCopy(bytes);
				faces.Add(SKTypeface.FromData(data) ?? throw new ArgumentException($"RasterOptions.Fonts[{i}] is not a font file SkiaSharp reads.", nameof(files)));
			}
		}
		catch
		{
			foreach (var face in faces)
			{
				face.Dispose();
			}

			throw;
		}

		var fonts = new RasterFonts(faces);
		for (var i = 0; i < faces.Count; i++)
		{
			try
			{
				var font = OpenTypeFont.Read(files[i]);
				if (!font.Kerning.IsEmpty)
				{
					fonts._kerning[faces[i]] = (font.Kerning, font.UnitsPerEm);
				}
			}
			catch (InvalidDataException)
			{
			}
		}

		return fonts;
	}

	/// <summary>
	/// The typeface of a text of <paramref name="family"/> and <paramref name="weight"/>, and whether to embolden it: the
	/// host's face nearest the weight, else the system's face of the family.
	/// </summary>
	public (SKTypeface Face, bool Embolden) Pick(string family, int weight)
	{
		if (_faces.Count == 0)
		{
			return (System(family, weight), false);
		}

		var best = _faces[0];
		foreach (var face in _faces)
		{
			if (face.FontStyle.Slant == SKFontStyleSlant.Upright && best.FontStyle.Slant != SKFontStyleSlant.Upright
				|| face.FontStyle.Slant == best.FontStyle.Slant && Math.Abs(face.FontWeight - weight) < Math.Abs(best.FontWeight - weight))
			{
				best = face;
			}
		}

		return (best, weight >= 600 && best.FontWeight < 600);
	}

	/// <summary>A typeface of the system that has <paramref name="codePoint"/>, when <paramref name="face"/> does not, or <c>null</c>.</summary>
	public SKTypeface? Fallback(SKTypeface face, int codePoint)
	{
		if (_fallbacks.TryGetValue((face, codePoint), out var found))
		{
			return found;
		}

		found = SKFontManager.Default.MatchCharacter(face.FamilyName, face.FontStyle, null, codePoint);
		_fallbacks[(face, codePoint)] = found;
		return found;
	}

	public void Dispose()
	{
		foreach (var face in _faces)
		{
			face.Dispose();
		}
	}

	private SKTypeface System(string family, int weight)
	{
		if (!_system.TryGetValue((family, weight), out var face))
		{
			var style = new SKFontStyle(weight, (int)SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
			face = (family.Length > 0 ? SKFontManager.Default.MatchFamily(family, style) : null) ?? SKTypeface.FromFamilyName(null, style) ?? SKTypeface.Default;
			_system[(family, weight)] = face;
		}

		return face;
	}
}
