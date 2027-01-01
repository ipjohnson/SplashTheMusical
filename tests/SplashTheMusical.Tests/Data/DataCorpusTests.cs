using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Diagrams.Data;

namespace SplashTheMusical.Tests.Data;

/// <summary>
/// The cases of <c>corpus/data</c>. A data document has no oracle, so each case is held to reading without a problem,
/// writing back to its own text and drawing in both outputs.
/// </summary>
public class DataCorpusTests
{
	public static IEnumerable<string> Cases() =>
		Directory.GetFiles(Repository.Resolve("corpus/data"), "*.data").Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal)!;

	[VerifyTest]
	public void TheCorpusHasACaseOfEachFormat()
	{
		var formats = Cases().Select(name => ((DataDocument)Mermaid.Default.Parse(Source(name))).Format).ToHashSet();

		VerifyEquivalent(formats, new HashSet<DataFormat> { DataFormat.Json, DataFormat.Yaml, DataFormat.Toml });
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void ACaseReadsWritesBackAndDraws(string name)
	{
		var source = Source(name);

		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		Mermaid.Default.Write(document!).Should().Be(source);
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var warnings = new List<MermaidDiagnostic>();
			SvgDocuments.Checked(Mermaid.Default.RenderSvg(document!, new RenderOptions { Output = output, Diagnostics = warnings }));
			warnings.Should().BeEmpty($"{string.Join('\n', warnings)}");
		}
	}

	internal static string Source(string name) => File.ReadAllText(Path.Combine(Repository.Resolve("corpus/data"), name + ".data")).ReplaceLineEndings("\n");
}
