using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Cynefin parser rents its text, tokens and values from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class CynefinAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "cynefin-beta\n  title Strategy  map\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n  complex\n    \"Market research\"\n    'Probe\\n&amp;'\n  clear\n  chaotic \"Crisis\"\n  complex --> clear : \"Codified\"\n  clear --> chaotic\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("cynefin", 0, ResourceLimits.Default, []);
		CynefinDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = CynefinParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((CynefinDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static CynefinDocument Model()
	{
		var document = new CynefinDocument
		{
			DiagramTitle = Copy("Strategy map"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
		};
		var complex = new CynefinDomainBlock { Domain = CynefinDomain.Complex };
		complex.Items.Add(Copy("Market research"));
		complex.Items.Add(Copy("Probe\n&amp;"));
		document.Domains.Add(complex);
		document.Domains.Add(new CynefinDomainBlock { Domain = CynefinDomain.Clear });
		var chaotic = new CynefinDomainBlock { Domain = CynefinDomain.Chaotic };
		chaotic.Items.Add(Copy("Crisis"));
		document.Domains.Add(chaotic);
		document.Transitions.Add(new CynefinTransition { From = CynefinDomain.Complex, To = CynefinDomain.Clear, Label = Copy("Codified") });
		document.Transitions.Add(new CynefinTransition { From = CynefinDomain.Clear, To = CynefinDomain.Chaotic });
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
