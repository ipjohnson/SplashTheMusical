using System.Text.Json;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// .NET's SVGs of the cases that tools/mermaid-mockup's Chromium test draws in mermaid.js with the package
/// splash-the-musical-mermaid registered, and holds to these. Each is <see cref="Mockup.Default"/>'s render of the
/// case's source with its site config and svg id, as <c>stm render</c> draws it.
/// </summary>
public class MermaidMockupSvgsTests
{
	/// <summary>
	/// The folder that holds <c>cases.json</c>, as <c>tools/mermaid-mockup/test/cases.mjs</c> writes it.
	/// <see cref="WritesTheSvgsWhenAsked"/> writes <c>dotnet/&lt;name&gt;.svg</c> beside it for each case that draws, and
	/// <c>dotnet/&lt;name&gt;.error</c> with the exception's message for each that does not.
	/// </summary>
	private const string FolderVariable = "STM_MERMAID_MOCKUP_DIR";

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheSvgsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var root = Repository.Root();
		var path = Path.GetFullPath(folder, root);
		using var cases = JsonDocument.Parse(File.ReadAllText(Path.Combine(path, "cases.json")));
		foreach (var item in cases.RootElement.EnumerateArray())
		{
			var name = item.GetProperty("name").GetString()!;
			var source = File.ReadAllText(Path.Combine(root, item.GetProperty("path").GetString()!));
			var siteConfig = item.GetProperty("siteConfig") is { ValueKind: JsonValueKind.Object } config ? Value(config) : null;
			var target = Path.Combine(path, "dotnet", name);
			Directory.CreateDirectory(Path.GetDirectoryName(target)!);
			var (svg, error) = Draw(source, siteConfig, item.GetProperty("svgId").GetString()!);
			File.WriteAllText(svg is null ? target + ".error" : target + ".svg", svg ?? error);
		}
	}

	[VerifyTest]
	public void TheSvgTakesTheIdAndTheSiteConfigsTheme()
	{
		var source = File.ReadAllText(Path.Combine(Repository.Root(), "corpus/mockup/states.mockup"));
		var dark = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString("dark") });

		var (light, _) = Draw(source, null, "mermaid-0");
		var (drawn, _) = Draw(source, dark, "mermaid-0");

		NotNull(light);
		NotNull(drawn);
		drawn.Should().StartWith("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"mermaid-0\"");
		drawn.Should().NotBe(light);
	}

	[VerifyTest]
	public void ASourceThatDoesNotParseGivesItsMessage()
	{
		var (svg, error) = Draw("mockup\nbody:\n  - detials: Draft\n", null, "mermaid-0");

		svg.Should().BeNull();
		error.Should().Contain("detials");
	}

	private static (string? Svg, string Error) Draw(string source, MermaidValue? siteConfig, string svgId)
	{
		try
		{
			return (Mockup.Default.RenderSvg(source, new RenderOptions { SvgId = svgId, SiteConfig = siteConfig }), "");
		}
		catch (MermaidParseException e)
		{
			return (null, e.Message);
		}
	}

	private static MermaidValue Value(JsonElement element)
	{
		switch (element.ValueKind)
		{
			case JsonValueKind.Object:
				var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
				foreach (var property in element.EnumerateObject())
				{
					entries[property.Name] = Value(property.Value);
				}

				return MermaidValue.FromEntries(entries);
			case JsonValueKind.Array:
				var items = new List<MermaidValue>();
				foreach (var item in element.EnumerateArray())
				{
					items.Add(Value(item));
				}

				return MermaidValue.FromItems(items);
			case JsonValueKind.String:
				return MermaidValue.FromString(element.GetString()!);
			case JsonValueKind.Number:
				return MermaidValue.FromNumber(element.GetDouble());
			case JsonValueKind.True:
				return MermaidValue.True;
			case JsonValueKind.False:
				return MermaidValue.False;
			default:
				return MermaidValue.Null;
		}
	}
}
