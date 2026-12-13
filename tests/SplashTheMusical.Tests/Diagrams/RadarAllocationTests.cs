using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The radar parser rents its text, tokens, entries and names from the array pool, so a parse allocates only the
/// document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to
/// no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class RadarAllocationTests
{
	private const string Source = "radar-beta\n  title Skills  map\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n  axis A[\"Agility\"], B\n  curve c[\"Naruto\\n&amp;\"]{\n    B: 2, A 1.5\n  }\n  curve d{3, 4}\n  showLegend false, ticks 3\n  max 8\n  graticule polygon\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("radar", 0, ResourceLimits.Default, []);
		RadarDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = RadarParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((RadarDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static RadarDocument Model()
	{
		var document = new RadarDocument
		{
			DiagramTitle = Copy("Skills map"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
			ShowLegend = false,
			Ticks = 3,
			Max = 8,
			Graticule = RadarGraticule.Polygon,
		};
		var a = Copy("A");
		var b = Copy("B");
		ReadOnlySpan<RadarAxis> axes = [new RadarAxis(a, Copy("Agility")), new RadarAxis(b)];
		var c = new RadarCurve(Copy("c"), Copy("Naruto\n&amp;"));
		ReadOnlySpan<RadarEntry> cEntries = [new RadarEntry(b, 2), new RadarEntry(a, 1.5)];
		c.Entries.AddRange(cEntries);
		var d = new RadarCurve(Copy("d"));
		ReadOnlySpan<RadarEntry> dEntries = [new RadarEntry(null, 3), new RadarEntry(null, 4)];
		d.Entries.AddRange(dEntries);
		ReadOnlySpan<RadarCurve> curves = [c, d];
		document.Axes.AddRange(axes);
		document.Curves.AddRange(curves);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
