using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Wardley parser rents its text, tokens and values from the array pool, and <c>populateDb</c>'s checks look up node
/// ids in a pooled table, so a parse allocates only the document it returns.
/// <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class WardleyAllocationTests
{
	private const string Source =
		"wardley-beta\ntitle Tea Shop\nevolution Genesis@0.3 -> Custom / Emerging\nanchor Business [0.95, 0.63]\n"
		+ "component Cup of Tea [0.79, 0.61] label [-19, 4] (buy) inertia\ncomponent \"Kettle\" [0.43, 0.35]\n"
		+ "pipeline Kettle {\n  component Electric [0.53]\n}\nBusiness -> Cup of Tea ; serves\nCup of Tea +'heat'> Kettle\n"
		+ "evolve Kettle 0.62\nnote \"Standardising #quot;power#quot;\" [0.30, 0.49]\nannotations [0.1, 0.9]\n"
		+ "annotation 1,[0.6, 0.65] \"Critical\"\naccelerator Go [0.2, 0.85]\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("wardley", 0, ResourceLimits.Default, []);
		WardleyDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = WardleyParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((WardleyDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static WardleyDocument Model()
	{
		var document = new WardleyDocument { DiagramTitle = Copy("Tea Shop") };
		document.Stages.Add(new WardleyStage(Copy("Genesis")) { Boundary = 0.3 });
		document.Stages.Add(new WardleyStage(Copy("Custom")) { SecondName = Copy("Emerging") });
		document.Anchors.Add(new WardleyAnchor(Copy("Business"), 0.95, 0.63));
		document.Components.Add(new WardleyComponent(Copy("Cup of Tea"), 0.79, 0.61) { Label = new WardleyOffset(-19, 4), Strategy = WardleyStrategy.Buy, Inertia = true });
		document.Components.Add(new WardleyComponent(Copy("Kettle"), 0.43, 0.35));
		var pipeline = new WardleyPipeline(Copy("Kettle"));
		pipeline.Components.Add(new WardleyPipelineComponent(Copy("Electric"), 0.53));
		document.Pipelines.Add(pipeline);
		document.Links.Add(new WardleyLink(Copy("Business"), "") { Arrow = WardleyArrow.Plain, To = Copy("Cup of Tea"), Label = Copy("serves") });
		document.Links.Add(new WardleyLink(Copy("Cup of Tea"), "") { Arrow = WardleyArrow.Flow, ArrowLabel = Copy("heat"), ArrowFlow = WardleyFlow.Forward, To = Copy("Kettle") });
		document.Evolves.Add(new WardleyEvolve(Copy("Kettle"), 0.62));
		document.Notes.Add(new WardleyNote(Copy("Standardising #quot;power#quot;"), 0.30, 0.49));
		document.AnnotationsBox = new WardleyPosition(0.1, 0.9);
		document.Annotations.Add(new WardleyAnnotation(1, 0.6, 0.65, Copy("Critical")));
		document.Accelerators.Add(new WardleyAccelerator(Copy("Go"), 0.2, 0.85));
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
