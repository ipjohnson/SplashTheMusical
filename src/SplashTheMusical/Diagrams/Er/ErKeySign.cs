using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// The sign of a column's key: a key for a primary one, an arrow for a foreign one and a diamond for a unique one. They
/// differ in their shape, so no colour has to tell them apart.
/// </summary>
internal static class ErKeySign
{
	/// <summary>The letters the source has for the key.</summary>
	public static string Letters(ErKey key) => key switch
	{
		ErKey.Primary => "PK",
		ErKey.Foreign => "FK",
		_ => "UK",
	};

	public static string Words(ErKey key) => key switch
	{
		ErKey.Primary => "Primary key",
		ErKey.Foreign => "Foreign key",
		_ => "Unique key",
	};

	/// <summary>Writes the sign around the middle <paramref name="x"/> and <paramref name="y"/>.</summary>
	public static void Write(SvgWriter svg, ErKey key, double x, double y, string color)
	{
		ArgumentNullException.ThrowIfNull(svg);
		var (left, right) = (x - 6, x + 6);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, key switch
		{
			ErKey.Primary => "stm-er-primary",
			ErKey.Foreign => "stm-er-foreign",
			_ => "stm-er-unique",
		});
		switch (key)
		{
			case ErKey.Primary:
				svg.WriteAttribute(SvgName.D, $"M{Round(left + 5.5)},{Round(y)}A2.75,2.75,0,1,1,{Round(left)},{Round(y)}A2.75,2.75,0,1,1,{Round(left + 5.5)},{Round(y)}L{Round(right)},{Round(y)}L{Round(right)},{Round(y + 3.5)}M{Round(right - 3)},{Round(y)}L{Round(right - 3)},{Round(y + 2.5)}");
				break;
			case ErKey.Foreign:
				svg.WriteAttribute(SvgName.D, $"M{Round(left + 1)},{Round(y)}L{Round(right - 1)},{Round(y)}M{Round(right - 5)},{Round(y - 3.5)}L{Round(right - 1)},{Round(y)}L{Round(right - 5)},{Round(y + 3.5)}");
				break;
			default:
				svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(y - 4.5)}L{Round(x + 4.5)},{Round(y)}L{Round(x)},{Round(y + 4.5)}L{Round(x - 4.5)},{Round(y)}Z");
				break;
		}

		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, 1.5);
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);
}
