using System.Xml.Linq;
using SplashTheMusical.Diagrams.Sql;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Sql;

/// <summary>The cases of <c>corpus/sql</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class SqlCorpusTests
{
	public static IEnumerable<string> Cases() => SqlCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseDrawsItsTablesInEveryLookAndBothOutputs(string name)
	{
		var document = (SqlDocument)SqlCorpus.Stm.Parse(SqlCorpus.Source(name));
		var problems = new List<string>();
		foreach (var look in Mermaid.CoreLooks)
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var warnings = new List<MermaidDiagnostic>();
				var svg = XDocument.Parse(SvgDocuments.Checked(SqlCorpus.Stm.RenderSvg(document, new RenderOptions { Look = look.Name, Output = output, Diagnostics = warnings })));
				var nodes = svg.Descendants().Count(e => look.Options.Enhances("er")
					? (string?)e.Attribute("class") == "stm-er-table"
					: ((string?)e.Attribute("id") ?? "").StartsWith("mermaid-entity-", StringComparison.Ordinal));
				if (nodes < document.Tables.Count || warnings.Count > 0)
				{
					problems.Add($"{look.Name}: {nodes} entities of {document.Tables.Count}. {string.Join(' ', warnings)}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseReadsAndWritesBackToTheSameTextAndDrawing(string name)
	{
		var source = SqlCorpus.Source(name);
		SqlCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");

		var written = SqlCorpus.Stm.Write(document!);

		written[written.IndexOf("sql\n", StringComparison.Ordinal)..].Should().Be(source[source.IndexOf("sql\n", StringComparison.Ordinal)..]);
		SqlCorpus.Stm.RenderSvg(SqlCorpus.Stm.Parse(written)).Should().Be(SqlCorpus.Stm.RenderSvg(document!));
	}

	/// <summary>The title, the config, a directive and an animation give a file what they give an erDiagram of its tables.</summary>
	[VerifyTest]
	[Row("")]
	[Row("title: A bakery")]
	[Row("config:\n  er:\n    minEntityWidth: 300\n    entityPadding: 30\n    nodeSpacing: 90\n    useMaxWidth: false")]
	[Row("config:\n  er:\n    layout: dagre\n    theme: dark")]
	[Row("config:\n  layout: dagre\n  look: handDrawn\n  handDrawnSeed: 1")]
	[Row("animation: auto")]
	[Row("animation: tour")]
	[Row("animation:\n  steps:\n    - label: An order\n      show: [customer, customer -> order]\n      ring: order_line")]
	public void TheFrontMatterWorksAsOnAnErDiagram(string frontMatter)
	{
		var tables = SqlCorpus.File("walk.txt");
		tables = tables[tables.IndexOf("sql\n", StringComparison.Ordinal)..];
		var head = frontMatter.Length == 0 ? "" : $"---\n{frontMatter}\n---\n";
		foreach (var directive in (string[])["", "%%{init: {\"er\": {\"rankSpacing\": 200}}}%%\n", "%%{init: {\"config\": {\"minEntityWidth\": 400}}}%%\n"])
		{
			var document = (SqlDocument)SqlCorpus.Stm.Parse(head + directive + tables);
			var diagram = SqlCorpus.Stm.Parse(head + directive + SqlCorpus.Stm.Write(document.Entities));
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var options = new RenderOptions { Output = output };
				SqlCorpus.Stm.RenderSvg(document, options).Should().Be(
					SqlCorpus.Stm.RenderSvg(diagram, options).Replace("aria-roledescription=\"er\"", "aria-roledescription=\"sql\"", StringComparison.Ordinal));
			}

			(document.Animation?.Problems.Count ?? 0).Should().Be(diagram.Animation?.Problems.Count ?? 0);
		}
	}

	[VerifyTest]
	public void TheStepsOfAnAnimationNameTablesAndLines()
	{
		var document = SqlCorpus.Stm.Parse(SqlCorpus.Source("walk.txt"));
		var animation = NotNull(document.Animation);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Select(s => s.Label).Should().Equal(["A customer places an order", "The order holds lines"]);
		SqlCorpus.Stm.Render(document).IsAnimated.Should().BeTrue();
	}

	[VerifyTest]
	public void AHostsConfigAndStrictStylingWorkOnAFile()
	{
		var source = SqlCorpus.Source("ends.sql");
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["er"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["rankSpacing"] = MermaidValue.FromNumber(500) }),
		});

		SqlCorpus.Stm.RenderSvg(source, new RenderOptions { SiteConfig = site }).Should().NotBe(SqlCorpus.Stm.RenderSvg(source));
		SqlCorpus.Stm.RenderSvg(source, new RenderOptions { StrictStyling = new StrictStyling() }).Should().Be(SqlCorpus.Stm.RenderSvg(source));
	}
}
