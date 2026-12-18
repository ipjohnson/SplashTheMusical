using System.Collections.Immutable;

namespace SplashTheMusical.Layout.Markers;

/// <summary>
/// How far along an edge's line, back from the node it ends on, the marker of each arrow type reaches, for a layout
/// that keeps labels clear of markers.
/// </summary>
/// <remarks>
/// Each length is the largest of the arrow type's markers in <see cref="EdgeMarkers.Sets"/>, at either end, in either
/// look and with or without its margin: the marker's extent behind its <c>refX</c>, scaled from its view box, and the
/// <see cref="MarkerOffsets.Line"/> or <see cref="MarkerOffsets.Dash"/> offset that pulls the line back before it,
/// rounded up. A barb drawn in stroke-width units is taken at a stroke of 2. The table is our own.
/// </remarks>
internal static class MarkerLengths
{
	public static ImmutableArray<(string ArrowType, double Length)> Lengths { get; } =
	[
		("arrow_cross", 14),
		("arrow_point", 15),
		("arrow_barb", 16),
		("arrow_barb_neo", 16),
		("arrow_circle", 18),
		("arrow_open_head", 14),
		("arrow_hollow_circle", 17),
		("arrow_hierarchy", 10),
		("aggregation", 18),
		("extension", 18),
		("composition", 18),
		("dependency", 13),
		("lollipop", 14),
		("only_one", 15),
		("zero_or_one", 27),
		("one_or_more", 24),
		("zero_or_more", 36),
		("requirement_arrow", 20),
		("requirement_contains", 20),
	];

	/// <summary>The length the marker of <paramref name="arrowType"/> reaches along its line, or 0 when it draws no marker.</summary>
	public static double Of(string? arrowType)
	{
		foreach (var (type, length) in Lengths)
		{
			if (string.Equals(type, arrowType, StringComparison.Ordinal))
			{
				return length;
			}
		}

		return 0;
	}
}
