using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.OpenApi;

/// <summary>The cases of <c>corpus/openapi</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class OpenApiCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	/// <summary>A focus of each level kind the cases have.</summary>
	private static readonly string?[] Focuses =
	[
		null,
		"/plans",
		"/plans/{id}/steps > POST",
		"/plans/{id}/steps > POST > parameters",
		"/plans/{id}/steps > POST > body",
		"/plans/{id}/steps > POST > 4xx",
		"/plans/{id}/steps > POST > 201",
		"/plans/{id}/steps > POST > 201 > Step",
		"/search > GET",
		"/search > GET > parameters",
		"/plans/{id}/steps > POST > 201 > Step > plan",
		"/steps/{id} > GET > 200 > Step",
		"/steps/{id} > GET > 200 > Step > state",
		"/steps/{id} > GET > 200 > Step > checks",
		"/steps/{id} > GET > 200 > Step > meta",
		"/shapes > GET > 200 > Shape",
		"/shapes > GET > 200 > Shape > Circle",
		"/shapes > GET > 200 > Shape > Circle > ShapeBase",
		"/shapes > POST > body > NewShape",
		"/shapes > POST > body > NewShape > and/or 3",
		"/plans/{id} > GET > 200 > Plan > steps > plan > team > parent",
	];

	[VerifyTest]
	public void EachFocusNamesALevelOfSomeCase()
	{
		var unused = new List<string>();
		foreach (var focus in Focuses)
		{
			var named = false;
			foreach (var name in Cases())
			{
				var warnings = new List<MermaidDiagnostic>();
				Mermaid.Default.RenderSvg(OpenApiCorpus.Source(name), new RenderOptions { Focus = focus, Diagnostics = warnings });
				named |= warnings.Count == 0;
			}

			if (!named)
			{
				unused.Add(focus ?? "Paths");
			}
		}

		unused.Should().BeEmpty($"{string.Join('\n', unused)}");
	}

	public static IEnumerable<string> Cases() => OpenApiCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseDrawsEveryLevelInEveryLookAndBothOutputsInItsFrame(string name)
	{
		var source = OpenApiCorpus.Source(name);
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		var problems = new List<string>();
		foreach (var focus in Focuses)
		{
			var warnings = new List<MermaidDiagnostic>();
			Mermaid.Default.RenderSvg(document!, new RenderOptions { Focus = focus, Diagnostics = warnings });
			if (warnings.Count > 0)
			{
				continue;
			}

			foreach (var look in Mermaid.CoreLooks)
			{
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(document!, new RenderOptions { Focus = focus, Look = look.Name, Output = output })));
					var root = svg.Root!;
					var where = $"{focus ?? "Paths"} in {look.Name}, {(output.PresentationAttributes ? "attributes" : "stylesheet")}";
					if ((string?)root.Attribute("viewBox") != "0 0 640 360")
					{
						problems.Add($"{where}: viewBox {(string?)root.Attribute("viewBox")}");
					}

					if (!svg.Descendants(Ns + "g").Any(g => (string?)g.Attribute("class") == "stm-level"))
					{
						problems.Add($"{where}: no level");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseWritesBackToTheSameTextAndDrawing(string name)
	{
		var source = OpenApiCorpus.Source(name);
		var document = Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		written.Should().Be(source);
		Mermaid.Default.RenderSvg(Mermaid.Default.Parse(written)).Should().Be(Mermaid.Default.RenderSvg(document));
	}

	[VerifyTest]
	[Row(null)]
	[Row("/plans/{id}/steps > POST")]
	[Row("/plans/{id}/steps > POST > 4xx")]
	[Row("/plans > GET > 200 > Plan")]
	public void TheJsonTwinDrawsWhatTheYamlDraws(string? focus) =>
		Draw("plans.json", focus).Should().Be(Draw("plans.yaml", focus));

	[VerifyTest]
	public void TheFocusOfTheRenderNamesTheLevelItDraws()
	{
		var svg = XDocument.Parse(Draw("plans.yaml", "/plans/{id}/steps > POST > 201 > Step"));

		Texts(svg, "stm-level-crumb").Should().Equal(["Paths", "/plans", "{id}", "/steps", "POST", "201", "Step"]);
		Texts(svg, "stm-level-title").Should().Equal(["Step"]);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelWarnsAndDrawsThePaths()
	{
		var warnings = new List<MermaidDiagnostic>();
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(OpenApiCorpus.Source("plans.yaml"), new RenderOptions { Focus = "/plans > PUT", Diagnostics = warnings }));

		Single(warnings).Message.Should().Be("The focus '/plans > PUT' names no level, so the top level is shown. /plans has no row 'PUT'.");
		Texts(svg, "stm-level-title").Should().Equal(["Paths"]);
	}

	[VerifyTest]
	[Row(null, "1–8 of 19")]
	[Row("/search > GET > parameters", "1–8 of 12")]
	public void ALongListPagesInTheFrame(string? focus, string label)
	{
		var svg = XDocument.Parse(Draw("long-lists.yaml", focus));

		Texts(svg, "stm-level-page").Should().Equal([label]);
		svg.Descendants(Ns + "g").Count(g => ((string?)g.Attribute("class") ?? "").Split(' ').Contains("stm-level-row")).Should().Be(8);
		svg.Root!.Attribute("height")!.Value.Should().Be("360");
		double.Parse((string)svg.Root!.Attribute("width")!, CultureInfo.InvariantCulture).Should().Be(640);
	}

	private static string Draw(string name, string? focus) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(OpenApiCorpus.Source(name), new RenderOptions { Focus = focus }));

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}

/// <summary>The specs of <c>corpus/openapi</c>.</summary>
internal static class OpenApiCorpus
{
	public static string Folder { get; } = Path.Combine(Root(), "corpus", "openapi");

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Folder)
			.Where(f => f.EndsWith(".yaml", StringComparison.Ordinal) || f.EndsWith(".json", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string Source(string name) => File.ReadAllText(Path.Combine(Folder, name)).ReplaceLineEndings("\n");

	private static string Root()
	{
		for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
		{
			if (File.Exists(Path.Combine(folder.FullName, "SplashTheMusical.slnx")))
			{
				return folder.FullName;
			}
		}

		throw new InvalidOperationException("SplashTheMusical.slnx not found above " + AppContext.BaseDirectory);
	}
}
