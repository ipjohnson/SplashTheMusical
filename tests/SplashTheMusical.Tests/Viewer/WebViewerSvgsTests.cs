using SplashTheMusical.Benchmarks;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>
/// .NET's SVGs of the diagrams of <c>viewers/web</c>'s sample page, which its Chromium test holds what
/// <c>&lt;stm-diagram&gt;</c> draws to. Each is drawn as the package's <c>serveRenders</c> draws it: parsed, then
/// rendered in the stylesheet output with the animation paused at its final state, by a <see cref="Mermaid"/> of the
/// mockup type and, for the diagram of the page's own worker, the Iconify set it bundles.
/// </summary>
public class WebViewerSvgsTests
{
	/// <summary>
	/// The folder that holds <c>cases.txt</c>, a line of the renderer, a tab and the source's path in the repository for
	/// each diagram, as <c>viewers/web/sample/cases.mjs</c> writes it. <see cref="WritesTheSvgsWhenAsked"/> writes
	/// <c>dotnet/&lt;path&gt;.svg</c> beside it for each diagram that draws, and <c>dotnet/&lt;path&gt;.error</c> with the
	/// first problem for each that does not.
	/// </summary>
	private const string FolderVariable = "STM_WEB_VIEWER_DIR";

	private static readonly Mermaid DefaultRenderer = new(modules: [Mockup.Module]);

	private static readonly Mermaid IconsRenderer = new(
		modules: [Mockup.Module],
		icons: IconRegistry.Default.With(IconPack.FromIconifyJson(File.ReadAllText(Path.Combine(Repository.Root(), "viewers/web/sample/icons.json")))));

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

			var tab = line.IndexOf('\t');
			var renderer = line[..tab] switch
			{
				"default" => DefaultRenderer,
				"icons" => IconsRenderer,
				var other => throw new FormatException($"There is no renderer {other}."),
			};
			var source = line[(tab + 1)..];
			var target = Path.Combine(path, "dotnet", source);
			Directory.CreateDirectory(Path.GetDirectoryName(target)!);
			var (svg, error) = Draw(renderer, File.ReadAllText(Path.Combine(root, source)));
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

	/// <summary>The SVG of a source, or null and the first problem, as <c>renderForViewer</c> of viewers/web gives them.</summary>
	private static (string? Svg, string Error) Draw(Mermaid mermaid, string source)
	{
		if (!mermaid.TryParse(source, out var document, out var diagnostics) || document is null)
		{
			return (null, diagnostics.Count > 0 ? diagnostics[0].Message : "The source could not be parsed.");
		}

		try
		{
			var rendered = mermaid.Render(document, ViewerOptions);
			// The element flips between a mockup's states, so it opens on the first.
			if (rendered.States.Count > 0 && !rendered.IsAnimated)
			{
				rendered = mermaid.Render(document, ViewerOptions with { State = rendered.States[0] });
			}

			return (rendered.Svg, "");
		}
		catch (MermaidParseException e)
		{
			return (null, e.Message);
		}
	}
}
