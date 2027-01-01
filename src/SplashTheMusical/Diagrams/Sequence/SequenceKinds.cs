using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>The word and the sign of each participant type of mermaid, for a card of the enhanced layout.</summary>
internal static class SequenceKinds
{
	/// <summary>The width and the height of a sign.</summary>
	public const double Size = 18;

	/// <summary>The word of a type, or <c>null</c> for <c>participant</c> and for a type mermaid does not draw.</summary>
	public static string? Word(string type) => type switch
	{
		"actor" => "Actor",
		"boundary" => "Boundary",
		"control" => "Control",
		"entity" => "Entity",
		"database" => "Database",
		"collections" => "Collections",
		"queue" => "Queue",
		_ => null,
	};

	/// <summary>Writes the sign of a type that has a <see cref="Word"/>, from its top left.</summary>
	public static void Write(SvgWriter svg, string type, double x, double y, string color, string fill)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-seq-sign");
		svg.WriteAttribute(SvgName.Transform, $"translate({x}, {y})");
		svg.WriteAttribute(SvgName.D, type switch
		{
			"actor" => "M9,1.5A3.5,3.5,0,1,1,9,8.5A3.5,3.5,0,1,1,9,1.5ZM2.5,16.5C2.5,9.5,15.5,9.5,15.5,16.5Z",
			"boundary" => "M1.5,4L1.5,14M1.5,9L6,9M11.25,3.75A5.25,5.25,0,1,1,11.25,14.25A5.25,5.25,0,1,1,11.25,3.75Z",
			"control" => "M9,4A6,6,0,1,1,9,16A6,6,0,1,1,9,4ZM12,1.5L8.5,4L12,6.5",
			"entity" => "M9,2A6,6,0,1,1,9,14A6,6,0,1,1,9,2ZM3,16.5L15,16.5",
			"database" => "M3,4.25C3,1,15,1,15,4.25L15,13.75C15,17,3,17,3,13.75ZM3,4.25C3,7.5,15,7.5,15,4.25",
			"collections" => "M5.5,2L16,2L16,12L5.5,12ZM12.5,12L12.5,16L2,16L2,6L5.5,6",
			_ => "M4,4L14,4C17.25,4,17.25,14,14,14L4,14C0.75,14,0.75,4,4,4ZM14,4C10.75,4,10.75,14,14,14",
		});
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, 1.4);
		svg.WriteAttribute("stroke-linejoin", "round");
		svg.EndElement();
	}
}
