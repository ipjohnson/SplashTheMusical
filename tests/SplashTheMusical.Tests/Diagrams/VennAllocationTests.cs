using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The venn parser rents its text, ids and statements from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class VennAllocationTests
{
	private const string Source = "venn-beta\n  title Team\n  set A[\"Alpha\"]:20\n    text A1[\"React\"]\n  set \"B b\"\n  union A, \"B b\"[ AB ]\ntext A, B2 x\n  style A fill:#ff6b6b, stroke-width:1px\n  style A1 fill:red\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("venn", 0, ResourceLimits.Default, []);
		VennDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = VennParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((VennDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static VennDocument Model()
	{
		var document = new VennDocument { DiagramTitle = Copy("Team") };
		var a = Copy("A");
		var b = Copy("B b");
		var fill = Copy("fill");
		ReadOnlySpan<VennSubset> subsets =
		[
			new VennSubset(new List<string>(1) { a }, Copy("Alpha"), 20),
			new VennSubset(new List<string>(1) { b }),
			new VennSubset(new List<string>(2) { a, b }, Copy("AB")),
		];
		ReadOnlySpan<VennText> texts =
		[
			new VennText(new List<string>(1) { a }, Copy("A1"), Copy("React")),
			new VennText(new List<string>(2) { a, Copy("B2") }, Copy("x")),
		];
		ReadOnlySpan<VennStyle> styles =
		[
			new VennStyle(
				new List<string>(1) { a },
				new List<VennStyleProperty>(2) { new(fill, Copy("#ff6b6b")), new(Copy("stroke-width"), Copy("1 px")) }),
			new VennStyle(new List<string>(1) { texts[0].Id }, new List<VennStyleProperty>(1) { new(fill, Copy("red")) }),
		];
		document.Subsets.AddRange(subsets);
		document.Texts.AddRange(texts);
		document.Styles.AddRange(styles);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
