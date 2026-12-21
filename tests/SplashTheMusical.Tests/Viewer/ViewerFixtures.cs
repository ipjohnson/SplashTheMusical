using System.Text.Json;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>The animation fixtures of <c>Fixtures/Animation</c> as a viewer reads them.</summary>
internal static class ViewerFixtures
{
	public static string Path(string name) => System.IO.Path.Combine(AppContext.BaseDirectory, "Fixtures", "Animation", name);

	/// <summary>The animation of a source's render, without the render deadline, because the tests check what it gives.</summary>
	public static AnimatedSvg Animate(string source) =>
		NotNull(Mermaid.Default.Render(source, new RenderOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }).Animation);

	/// <summary>The timeline of a fixture's manifest, read from its JSON as a host that has only the manifest reads it.</summary>
	public static PlayerTimeline Timeline(string name)
	{
		using var manifest = JsonDocument.Parse(File.ReadAllText(Path(name + ".manifest.json")));
		var root = manifest.RootElement;
		var steps = new List<PlayerStep>();
		foreach (var step in root.GetProperty("steps").EnumerateArray())
		{
			steps.Add(new PlayerStep(step.GetProperty("begin").GetDouble(), step.GetProperty("end").GetDouble()));
		}

		return new PlayerTimeline(
			root.GetProperty("duration").GetDouble(),
			root.GetProperty("autoplay").GetBoolean(),
			root.GetProperty("loop").GetBoolean(),
			root.GetProperty("hold").GetDouble(),
			root.GetProperty("intro").GetDouble(),
			steps,
			[],
			-1);
	}
}
