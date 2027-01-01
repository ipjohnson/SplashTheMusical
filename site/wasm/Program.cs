using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using SplashTheMusical;

return 0;

/// <summary>What the playground page calls.</summary>
[SupportedOSPlatform("browser")]
public static partial class Playground
{
	// Every type a host adds from SchemaModules. No other page of the site loads this assembly.
	private static readonly Mermaid Stm = new(modules: SchemaModules.All);

	private static readonly PlaygroundLevel Level = new();

	/// <summary>
	/// Draws a source. <paramref name="part"/> is the id of the part of the last drawing that a reader clicked, whose level
	/// is drawn, or empty to draw the level on the page again. The result is the status <c>ok</c> or <c>error</c>, the
	/// diagram type, the milliseconds of the parse and of the render, the SVG, <see cref="PlaygroundLevel.Parts"/>, and
	/// then one <c>severity:line:column:message</c> entry per diagnostic.
	/// </summary>
	[JSExport]
	public static string[] Render(string source, string theme, string look, string svgId, string part)
	{
		var result = new List<string> { "ok", "", "0", "0", "", "" };
		var watch = Stopwatch.StartNew();
		try
		{
			var document = Stm.Parse(source);
			result[1] = document.DiagramType;
			result[2] = Milliseconds(watch);

			var warnings = new List<MermaidDiagnostic>();
			var options = Level.Options(source, part, Options(theme, look, svgId, warnings));
			watch.Restart();
			var rendered = Stm.Render(document, options);
			result[4] = rendered.Svg;
			result[3] = Milliseconds(watch);
			Level.Drawn(Stm, document, options, rendered.IsAnimated);
			result[5] = Level.Parts;
			result.AddRange(warnings.Select(Entry));
		}
		catch (MermaidParseException e)
		{
			result[0] = "error";
			result.AddRange(e.Diagnostics.Select(Entry));
		}
		catch (Exception e)
		{
			result[0] = "error";
			result.Add($"error:0:0:{e.GetType().Name}: {e.Message}");
		}

		return [.. result];
	}

	/// <summary>
	/// The stills of an animated source for an animated image. The result is the status <c>ok</c> or <c>error</c>, the
	/// manifest, the still at the end of the cycle, and then <c>FrameAt</c> at every <c>1 / fps</c> seconds from 0
	/// until the end of the cycle. Of an error, or a source that does not animate, the second entry is the message.
	/// </summary>
	[JSExport]
	public static string[] Frames(string source, string theme, string look, string svgId, int fps)
	{
		try
		{
			var rendered = Stm.Render(source, Options(theme, look, svgId, null));
			if (!rendered.IsAnimated)
			{
				return ["error", "The diagram does not animate."];
			}

			var animation = rendered.Animation;
			var duration = animation.Animation.Duration;
			var result = new List<string> { "ok", animation.Manifest, animation.FrameAt(duration) };
			var step = TimeSpan.FromSeconds(1.0 / fps);
			for (var time = TimeSpan.Zero; time < duration; time += step)
			{
				result.Add(animation.FrameAt(time));
			}

			return [.. result];
		}
		catch (Exception e)
		{
			return ["error", $"{e.GetType().Name}: {e.Message}"];
		}
	}

	private static RenderOptions Options(string theme, string look, string svgId, List<MermaidDiagnostic>? warnings) => new()
	{
		Look = look,
		SvgId = svgId,
		Diagnostics = warnings,
		SiteConfig = theme.Length == 0
			? null
			: MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString(theme) }),
	};

	private static string Milliseconds(Stopwatch watch) =>
		watch.Elapsed.TotalMilliseconds.ToString("0.0", CultureInfo.InvariantCulture);

	private static string Entry(MermaidDiagnostic diagnostic) =>
		string.Create(
			CultureInfo.InvariantCulture,
			$"{diagnostic.Severity.ToString().ToLowerInvariant()}:{diagnostic.Line}:{diagnostic.Column}:{diagnostic.Message}");
}
