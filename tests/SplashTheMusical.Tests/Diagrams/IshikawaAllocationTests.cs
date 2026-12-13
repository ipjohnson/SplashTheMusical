using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Ishikawa parser rents its text, tokens and open nodes from the array pool, so a parse allocates only the document
/// it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class IshikawaAllocationTests
{
	private const string Source = "ishikawa-beta\n  Blurry Photo\n  Process\n      Out of focus\n      #quot;Slow#quot; shutter\n  %% a comment\n  User\n      Shaky hands\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("ishikawa", 0, ResourceLimits.Default, []);
		IshikawaDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = IshikawaParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((IshikawaDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static IshikawaDocument Model()
	{
		var root = new IshikawaNode(Copy("Blurry Photo"));
		var document = new IshikawaDocument { Root = root };
		var process = new IshikawaNode(Copy("Process"));
		root.Children.Add(process);
		process.Children.Add(new IshikawaNode(Copy("Out of focus")));
		process.Children.Add(new IshikawaNode(Copy("#quot;Slow#quot; shutter")));
		var user = new IshikawaNode(Copy("User"));
		root.Children.Add(user);
		user.Children.Add(new IshikawaNode(Copy("Shaky hands")));
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
