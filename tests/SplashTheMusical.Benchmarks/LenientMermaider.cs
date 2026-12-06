using Mermaider;
using Mermaider.Models;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// Mermaider's two entry points in <see cref="ParseMode.Lenient"/>. Since 0.19.0 Mermaider refuses by default some sources
/// mermaid.js accepts, such as an unquoted C4 argument or a <c>[</c> inside a quoted kanban label, and the benchmark set
/// holds cases mermaid.js accepts. <c>SplashTheMusical.Benchmarks.Paired</c> compiles this file too.
/// </summary>
internal static class LenientMermaider
{
	private static readonly Mermaider.Models.RenderOptions Options = new() { ParseMode = ParseMode.Lenient };

	/// <summary><c>MermaidRenderer.Parse</c> in lenient mode.</summary>
	public static object Parse(string source) => MermaidRenderer.Parse(source, ParseMode.Lenient);

	/// <summary><c>MermaidRenderer.RenderSvg</c> in lenient mode.</summary>
	public static string RenderSvg(string source) => MermaidRenderer.RenderSvg(source, Options);
}
