using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary><c>@focus</c> in a type that lists it, which no core type does yet, and in one that does not.</summary>
public class FocusWordTests
{
	private const int Slice = AnnotationWords.FirstStatement;

	private static readonly AnnotationWords Words = new("A pie chart", ["a slice"], [AnnotationWords.Focus(1 << Slice)]);

	[VerifyTest]
	public void TwoPartsOfOneChartTakeIt()
	{
		var (above, warnings) = Read("pie\n%% @focus\n\"a\" : 1\n\"b\" : 2\n%% @focus @note Half of it\n\"c\" : 3\n");

		above.Should().Equal(["focus=", "", "focus=|note=Half of it"]);
		warnings.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("pie\n%% @focus yes\n\"a\" : 1\n", "2:11: warning: '@focus' takes no value, and 'yes' is one.")]
	[Row("pie\n%% @focus\n%% @focus\n\"a\" : 1\n", "2:4: warning: '@focus' is given again on line 3, and the last one counts.")]
	[Row("%% @focus\npie\n\"a\" : 1\n", "1:4: warning: '@focus' stands above a slice, not above the keyword line.")]
	[Row("pie\n\"a\" : 1\n%% @focus\n", "3:4: warning: '@focus' has no statement under it.")]
	public void AProblemIsAWarning(string source, string warning) => Read(source).Warnings.Should().Equal([warning]);

	[VerifyTest]
	public void AWriteGivesItNoValue()
	{
		var output = new StringBuilder();
		AnnotationWriter.Write(output, [new MermaidAnnotation("focus", null), new MermaidAnnotation("note", "Half")], "  ");

		output.ToString().Should().Be("  %% @focus\n  %% @note Half\n");
	}

	[VerifyTest]
	public void ATypeThatDoesNotListItWarnsAndDrawsTheSame()
	{
		const string Plain = "pie\n\"a\" : 1\n\"b\" : 2\n";
		var source = Plain.Replace("\"b\"", "%% @focus\n\"b\"", StringComparison.Ordinal);

		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeTrue();

		Single(diagnostics).ToString().Should().StartWith("3:4: warning: A pie chart has no word '@focus'.");
		Mermaid.Default.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(Plain));
	}

	/// <summary>The annotations above each line that starts with a quote, as a parser of the type would read them.</summary>
	private static (List<string> Above, List<string> Warnings) Read(string source)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var bodyStart = source.IndexOf("pie", StringComparison.Ordinal);
		var text = string.Join('\n', source[bodyStart..].Split('\n').Where(line => !line.StartsWith("%%", StringComparison.Ordinal)));
		var reader = new AnnotationReader(source, text, new DiagramParseContext("pie", bodyStart, ResourceLimits.Default, diagnostics), Words);
		var above = new List<string>();
		try
		{
			reader.ReadPreamble();
			for (var at = text.IndexOf("\n\"", StringComparison.Ordinal); at >= 0; at = text.IndexOf("\n\"", at + 1, StringComparison.Ordinal))
			{
				above.Add(string.Join('|', reader.Above(at + 1, Slice).Select(a => $"{a.Word}={a.Value}")));
			}

			reader.Finish(Mermaid.Default.Parse("pie\n"));
		}
		finally
		{
			reader.Dispose();
		}

		return (above, diagnostics.Select(d => d.ToString()).ToList());
	}
}
