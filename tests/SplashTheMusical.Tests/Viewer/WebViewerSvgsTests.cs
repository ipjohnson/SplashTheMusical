using System.Text.Json;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Icons;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>
/// .NET's SVGs of the diagrams of <c>viewers/web</c>'s sample page, which its Chromium test holds what
/// <c>&lt;stm-diagram&gt;</c> draws to. Each is drawn as the package's <c>serveRenders</c> draws it: parsed, then
/// rendered in the stylesheet output with the animation paused at its final state, by a <see cref="Mermaid"/> of the
/// mockup type and, for the diagrams with icons, the Iconify set the page bundles. The kernel's
/// <see cref="ViewerRender.Draw"/> decides what is drawn, as it does in the Worker.
/// </summary>
public class WebViewerSvgsTests
{
	/// <summary>
	/// The folder that holds <c>cases.txt</c>, a line of the renderer, a tab and the source's path in the repository for
	/// each diagram, as <c>viewers/web/sample/cases.mjs</c> writes it. A line of a level a case drills to goes on with a
	/// tab, the level's trail, a tab and the name of its SVG, and for a data document with a list of open rows, a tab and
	/// the list as JSON. <see cref="WritesTheSvgsWhenAsked"/> writes
	/// <c>dotnet/&lt;name&gt;.svg</c> beside it for each diagram that draws, where the name is the path when the line
	/// gives none, and <c>dotnet/&lt;name&gt;.error</c> with the first problem for each that does not.
	/// </summary>
	private const string FolderVariable = "STM_WEB_VIEWER_DIR";

	private static readonly Mermaid DefaultRenderer = new(modules: [Mockup.Module]);

	private static readonly Mermaid IconsRenderer = new(
		modules: [Mockup.Module],
		icons: IconRegistry.Default.With(IconPack.FromIconifyJson(File.ReadAllText(Path.Combine(Repository.Root(), "viewers/web/sample/icons.json")))));

	/// <summary>The renderer of the page's diagram that draws the packs of <c>splash-the-musical-icons</c>.</summary>
	private static readonly Mermaid BundledRenderer = new(modules: [Mockup.Module], icons: BundledIcons.Default);

	/// <summary>The renderer of the page's worker module that has the module of <c>avro</c>.</summary>
	private static readonly Mermaid SchemasRenderer = new(modules: [SchemaModules.Avro]);

	private static readonly RenderOptions ViewerOptions = new() { Animation = AnimationOptions.Default with { Autoplay = false } };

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
		foreach (var line in File.ReadAllLines(Path.Combine(path, "cases.txt")))
		{
			if (line.Length == 0)
			{
				continue;
			}

			var columns = line.Split('\t');
			var renderer = columns[0] switch
			{
				"default" or "collapsible" => DefaultRenderer,
				"icons" => IconsRenderer,
				"bundled" => BundledRenderer,
				"schemas" => SchemasRenderer,
				var other => throw new FormatException($"There is no renderer {other}."),
			};
			var request = new ViewerRequest
			{
				Collapsible = columns[0] == "collapsible",
				Focus = columns.Length > 3 ? columns[2] : null,
				OpenRows = columns.Length > 4 ? OpenRows(columns[4]) : null,
			};
			var source = columns[1];
			var target = Path.Combine(path, "dotnet", columns.Length > 3 ? columns[3] : source);
			Directory.CreateDirectory(Path.GetDirectoryName(target)!);
			var (svg, error) = Draw(renderer, File.ReadAllText(Path.Combine(root, source)), request);
			File.WriteAllText(svg is null ? target + ".error" : target + ".svg", svg ?? error);
		}
	}

	[VerifyTest]
	public void AnAnimatedDiagramIsDrawnPausedAtItsFinalState()
	{
		var (svg, _) = Draw(DefaultRenderer, File.ReadAllText(Path.Combine(Repository.Root(), "site/public/animation/flow.mmd")));

		NotNull(svg);
		svg.Should().Contain("animation-play-state:paused");
		svg.Should().NotContain("animation-play-state:running");
	}

	[VerifyTest]
	public void TheSampleDiagramDrawsTheIconsOfThePagesSet()
	{
		var source = File.ReadAllText(Path.Combine(Repository.Root(), "viewers/web/sample/icons.mmd"));

		var (withIcons, _) = Draw(IconsRenderer, source);
		var (without, _) = Draw(DefaultRenderer, source);

		NotNull(withIcons);
		NotNull(without);
		withIcons.Should().Contain("M12 2l2.9 6.6");
		without.Should().NotContain("M12 2l2.9 6.6");
	}

	[VerifyTest]
	public void ASourceThatDoesNotParseGivesItsFirstProblem()
	{
		var (svg, error) = Draw(DefaultRenderer, "flowchart LR\n  A -->\n");

		svg.Should().BeNull();
		error.Should().Contain("Expecting an id");
	}

	[VerifyTest]
	public void TheListOfOpenRowsOfALineDrawsThoseRows()
	{
		var source = File.ReadAllText(Path.Combine(Repository.Root(), "corpus/data/json-shop.data"));

		var (closed, _) = Draw(DefaultRenderer, source, new ViewerRequest { OpenRows = OpenRows("[]") });
		var (open, _) = Draw(DefaultRenderer, source, new ViewerRequest { OpenRows = OpenRows("[\"till\"]") });

		NotNull(closed);
		NotNull(open);
		closed.Should().NotContain(">clerk<");
		open.Should().Contain(">clerk<");
		open.Should().NotContain(">street<");
	}

	private static List<string> OpenRows(string json)
	{
		using var list = JsonDocument.Parse(json);
		return [.. list.RootElement.EnumerateArray().Select(row => NotNull(row.GetString()))];
	}

	/// <summary>The SVG of a source, or null and the first problem, as <c>renderForViewer</c> of viewers/web gives them.</summary>
	private static (string? Svg, string Error) Draw(Mermaid mermaid, string source, ViewerRequest? request = null)
	{
		if (!mermaid.TryParse(source, out var document, out var diagnostics) || document is null)
		{
			return (null, diagnostics.Count > 0 ? diagnostics[0].Message : "The source could not be parsed.");
		}

		try
		{
			var rendered = ViewerRender.Draw(mermaid, source, document, request ?? new ViewerRequest(), ViewerOptions).Rendered;
			return (rendered.Svg, "");
		}
		catch (MermaidParseException e)
		{
			return (null, e.Message);
		}
	}
}
