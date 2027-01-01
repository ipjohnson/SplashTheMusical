using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.AsyncApi;

/// <summary>The cases of <c>corpus/asyncapi</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class AsyncApiCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	/// <summary>A focus of each level kind the cases have.</summary>
	private static readonly string?[] Focuses =
	[
		null,
		"orderPlaced",
		"orderPlaced > announceOrder",
		"orderPlaced > messages",
		"orderPlaced > parameters",
		"orderPlaced > announceOrder > OrderPlaced",
		"orderPlaced > announceOrder > OrderPlaced > payload",
		"orderPlaced > announceOrder > OrderPlaced > Order > customer",
		"orderPlaced > announceOrder > OrderPlaced > headers",
		"orderPlaced > announceOrder > OrderPlacedV1 > payload > lines",
		"stockRequests > askStock > reply",
		"stockAnswers",
		"loans > messages",
		"loans > messages > LoanStarted",
		"loans > messages > LoanNoted",
		"loans > messages > LoanListed > payload > item > Film",
		"paintings",
		"paintings > watchPaintings1 > Counted > payload",
		"temperature > report > Reading > payload > sensor > last",
		"shop.orders.{region}.placed > announceOrder > OrderPlaced > payload",
		"ferry/{line}/sailings > tellSailings",
		"ferry/{line}/sailings > parameters > line",
		"ferry/{line}/sailings > tellSailings > Departed > payload > ferry",
		"ferry/bookings",
		"ferry/positions > followFerries > Position",
	];

	public static IEnumerable<string> Cases() => AsyncApiCorpus.Cases();

	[VerifyTest]
	public void EachFocusNamesALevelOfSomeCase()
	{
		var unused = new List<string>();
		foreach (var focus in Focuses)
		{
			if (!Cases().Any(name => Names(Mermaid.Default.Parse(AsyncApiCorpus.Source(name)), focus)))
			{
				unused.Add(focus ?? "Channels");
			}
		}

		unused.Should().BeEmpty($"{string.Join('\n', unused)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseDrawsEveryLevelInEveryLookAndBothOutputsInItsFrame(string name)
	{
		Mermaid.Default.TryParse(AsyncApiCorpus.Source(name), out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		var problems = new List<string>();
		foreach (var focus in Focuses.Where(f => Names(document!, f)))
		{
			foreach (var look in Mermaid.CoreLooks)
			{
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(document!, new RenderOptions { Focus = focus, Look = look.Name, Output = output })));
					var where = $"{focus ?? "Channels"} in {look.Name}, {(output.PresentationAttributes ? "attributes" : "stylesheet")}";
					if ((string?)svg.Root!.Attribute("viewBox") != "0 0 640 360")
					{
						problems.Add($"{where}: viewBox {(string?)svg.Root!.Attribute("viewBox")}");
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
		var source = AsyncApiCorpus.Source(name);
		var document = Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		Body(written).Should().Be(Body(source));
		Mermaid.Default.RenderSvg(Mermaid.Default.Parse(written)).Should().Be(Mermaid.Default.RenderSvg(document));
	}

	[VerifyTest]
	[Row(null)]
	[Row("orderPlaced > announceOrder > OrderPlaced")]
	[Row("orderPlaced > announceOrder > OrderPlaced > headers")]
	[Row("stockRequests > askStock > reply")]
	public void TheJsonTwinDrawsWhatTheYamlDraws(string? focus) =>
		Draw("shop.json", focus).Should().Be(Draw("shop.yaml", focus));

	[VerifyTest]
	public void AFocusReachesAFieldOfAMessagesPayload()
	{
		var svg = XDocument.Parse(Draw("shop.yaml", "orderPlaced > announceOrder > OrderPlaced > payload > customer"));

		Texts(svg, "stm-level-crumb").Should().Equal(["Channels", "shop.orders.{region}.placed", "announceOrder", "OrderPlaced", "Order", "Customer"]);
		Texts(svg, "stm-level-name").Should().Equal(["name", "email"]);
	}

	[VerifyTest]
	public void AnAddressTooLongForItsRowIsCutAndKeepsItsChips()
	{
		var svg = Draw("long-lists.yaml", null);

		svg.Should().Contain(">receive</text>");
		svg.Should().Contain(">send</text>");
		svg.Should().NotContain(">+2</text>");
		Texts(XDocument.Parse(svg), "stm-level-page").Should().Equal(["1–8 of 10"]);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelWarnsAndDrawsTheChannels()
	{
		var warnings = new List<MermaidDiagnostic>();
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(AsyncApiCorpus.Source("formats.yaml"), new RenderOptions { Focus = "loans > messages > LoanStarted > payload", Diagnostics = warnings }));

		Single(warnings).Message.Should().Be("The focus 'loans > messages > LoanStarted > payload' names no level, so the top level is shown. The row 'payload' of LoanStarted opens no level.");
		Texts(svg, "stm-level-title").Should().Equal(["Channels"]);
	}

	[VerifyTest]
	public void TheBlockAsyncapiSetsTheLevelAndTheFrame()
	{
		var source = "---\nconfig:\n  asyncapi:\n    focus: orderPlaced > countOrders\n    width: 480\n---\n" + AsyncApiCorpus.Source("shop.yaml");
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(source));

		Texts(svg, "stm-level-title").Should().Equal(["receive shop.orders.{region}.placed"]);
		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 480 360");
	}

	[VerifyTest]
	public void TheStepsOfDrillWalkFromAChannelToAFieldsSchema()
	{
		var animation = NotNull(Mermaid.Default.Parse(AsyncApiCorpus.Source("drill.yaml")).Animation);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Select(s => s.Label).Should().Equal(["greenhouse/{bed}/temperature", "send greenhouse/{bed}/temperature", "Reading", "Reading", "Sensor", "Back to the channels"]);
	}

	[VerifyTest]
	public void TheStepsOfDrillWalkADocumentOf2()
	{
		var animation = NotNull(Mermaid.Default.Parse(AsyncApiCorpus.Source("drill-2.yaml")).Animation);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Select(s => s.Label).Should().Equal(["ferry/{line}/sailings", "send ferry/{line}/sailings", "Departed", "Sailing", "Ferry", "Back to the channels"]);
	}

	[VerifyTest]
	public void AViewersDrillOnASchemaOfTheTrailGoesBackUpToIt()
	{
		var level = NotNull(Mermaid.Default.Level(Mermaid.Default.Parse(AsyncApiCorpus.Source("drill.yaml")), new RenderOptions { Focus = "temperature > report > Reading > payload > sensor" }));

		level.Rows.Single(r => r.Name == "last").Focus.Should().Be("temperature > report > Reading > payload");
	}

	private static bool Names(MermaidDocument document, string? focus)
	{
		var warnings = new List<MermaidDiagnostic>();
		Mermaid.Default.RenderSvg(document, new RenderOptions { Focus = focus, Diagnostics = warnings });
		return warnings.Count == 0;
	}

	private static string Body(string source) => source[source.IndexOf("asyncapi", StringComparison.Ordinal)..];

	private static string Draw(string name, string? focus) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(AsyncApiCorpus.Source(name), new RenderOptions { Focus = focus }));

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}

/// <summary>The documents of <c>corpus/asyncapi</c>.</summary>
internal static class AsyncApiCorpus
{
	private static readonly string Folder = Repository.Resolve("corpus/asyncapi");

	public static IEnumerable<string> Cases() =>
		Directory.EnumerateFiles(Folder)
			.Where(f => !f.EndsWith(".md", StringComparison.Ordinal))
			.Select(Path.GetFileName)
			.OfType<string>()
			.Order(StringComparer.Ordinal);

	public static string Source(string name) => File.ReadAllText(Path.Combine(Folder, name)).ReplaceLineEndings("\n");
}
