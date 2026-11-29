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
	/// <summary>
	/// Draws a source. The result is the status <c>ok</c> or <c>error</c>, the diagram type, the milliseconds of the
	/// parse and of the render, the SVG, and then one <c>severity:line:column:message</c> entry per diagnostic.
	/// </summary>
	[JSExport]
	public static string[] Render(string source, string theme, string svgId)
	{
		var result = new List<string> { "ok", "", "0", "0", "" };
		var watch = Stopwatch.StartNew();
		try
		{
			var document = Mermaid.Default.Parse(source);
			result[1] = document.DiagramType;
			result[2] = Milliseconds(watch);

			var warnings = new List<MermaidDiagnostic>();
			var options = new RenderOptions
			{
				SvgId = svgId,
				Diagnostics = warnings,
				SiteConfig = theme.Length == 0
					? null
					: MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString(theme) }),
			};
			watch.Restart();
			result[4] = Mermaid.Default.RenderSvg(document, options);
			result[3] = Milliseconds(watch);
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

	private static string Milliseconds(Stopwatch watch) =>
		watch.Elapsed.TotalMilliseconds.ToString("0.0", CultureInfo.InvariantCulture);

	private static string Entry(MermaidDiagnostic diagnostic) =>
		string.Create(
			CultureInfo.InvariantCulture,
			$"{diagnostic.Severity.ToString().ToLowerInvariant()}:{diagnostic.Line}:{diagnostic.Column}:{diagnostic.Message}");
}
