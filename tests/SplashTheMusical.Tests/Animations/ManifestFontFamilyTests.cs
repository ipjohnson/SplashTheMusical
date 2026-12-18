using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The manifest's <c>fontFamily</c> of docs/animation/manifest.schema.json: the one family every <c>text</c> of the base
/// and the layers names, in the file form, the bundle form and the manifest of each other ending.
/// </summary>
public class ManifestFontFamilyTests
{
	private const string Diagram = "animation:\n  steps:\n    - travel: e1\n---\nflowchart LR\n  A e1@-->|first| B\n  B --> C\n";

	private const string ThemeFont = "config:\n  fontFamily: Courier New\n";

	[VerifyTest]
	[Row(false, null, "", "Liberation Sans")]
	[Row(true, null, "", "Liberation Sans")]
	[Row(true, "Inter", "", "Inter")]
	[Row(false, "Inter", "", "Liberation Sans")]
	[Row(true, null, ThemeFont, "Liberation Sans")]
	[Row(true, "Inter", ThemeFont, "Inter")]
	public void TheManifestNamesTheFamilyOfEveryTextOfTheBaseAndTheLayers(bool attributes, string? family, string config, string expected)
	{
		var output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet;
		var options = new RenderOptions { Output = family is null ? output : output with { FontFamily = family } };
		var animated = NotNull(Mermaid.Default.Render($"---\n{config}{Diagram}", options).Animation);

		Families(animated).Should().Equal(new[] { expected });
		Family(animated.Manifest).Should().Be(expected);
		Family(animated.WriteBundle()).Should().Be(expected);
	}

	[VerifyTest]
	public void EachOtherEndingsManifestNamesTheFamilyOfItsTexts()
	{
		var options = new RenderOptions { Output = SvgOutput.Attributes with { FontFamily = "Inter" } };
		var source = AnimationModelTests.Source(AnimationEndingTests.Block, AnimationEndingTests.Body);
		var animated = NotNull(Mermaid.Default.Render(source, options).Animation);
		using var json = JsonDocument.Parse(animated.Manifest);
		var nested = json.RootElement.GetProperty("endings").EnumerateArray()
			.Where(e => e.TryGetProperty("manifest", out _))
			.Select(e => e.GetProperty("manifest").GetProperty("fontFamily").GetString())
			.ToList();

		nested.Should().Equal(new[] { "Inter" });
		foreach (var ending in animated.Endings)
		{
			var svg = NotNull(ending.Svg);
			Families(svg).Should().Equal(new[] { "Inter" });
			Family(svg.Manifest).Should().Be("Inter");
		}
	}

	[VerifyTest]
	public void TheRulesReportAManifestWithoutAFontFamily()
	{
		var manifest = JsonNode.Parse(Mermaid.Default.Render("---\n" + Diagram).Animation!.Manifest)!;
		manifest.AsObject().Remove("fontFamily");

		var problems = ManifestRules.Problems(manifest.ToJsonString(), bundle: false);

		problems.Should().Contain("$ has no 'fontFamily'");
	}

	[VerifyTest]
	[Row("\"\"")]
	[Row("null")]
	[Row("1")]
	public void TheRulesReportAFontFamilyThatIsNotANonEmptyString(string family)
	{
		var manifest = JsonNode.Parse(Mermaid.Default.Render("---\n" + Diagram).Animation!.Manifest)!;
		manifest["fontFamily"] = JsonNode.Parse(family);

		var problems = ManifestRules.Problems(manifest.ToJsonString(), bundle: false);

		problems.Should().Contain("$.fontFamily is not a non-empty string");
	}

	// The distinct font-family values of the base and the layers, which name it only on text.
	private static List<string> Families(AnimatedSvg animated)
	{
		var svgs = new List<string> { animated.Base };
		svgs.AddRange(animated.Layers.Select(l => l.Svg));
		var families = new List<string>();
		foreach (var svg in svgs)
		{
			foreach (var element in XDocument.Parse(svg).Descendants())
			{
				if (element.Attribute("font-family") is { } family)
				{
					element.Name.LocalName.Should().Be("text");
					families.Add(family.Value);
				}
			}
		}

		return families.Distinct().ToList();
	}

	private static string? Family(string manifest)
	{
		using var json = JsonDocument.Parse(manifest);
		return json.RootElement.GetProperty("fontFamily").GetString();
	}
}
