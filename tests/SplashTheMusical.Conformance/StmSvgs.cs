using SplashTheMusical.Diagrams;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes the SVG a provider draws for each corpus case, for tools/oracle/raster.mjs to rasterize at L4.
/// </summary>
public static class StmSvgs
{
	/// <summary>The environment variable that names the folder <c>mise run stm-svg</c> writes to.</summary>
	public const string FolderVariable = "STM_SVG_DIR";

	/// <summary>
	/// The environment variable that limits <see cref="Write"/> to the cases it names, comma-separated, such as
	/// <c>flowchart/basic,state/notes</c>, as <c>STM_RASTER_CASES</c> limits tools/oracle/raster.mjs.
	/// </summary>
	public const string CasesVariable = "STM_SVG_CASES";

	/// <summary>The cases <see cref="CasesVariable"/> names, or null when it is not set.</summary>
	public static IReadOnlySet<string>? CasesFromEnvironment() =>
		Environment.GetEnvironmentVariable(CasesVariable) is { Length: > 0 } list
			? list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal)
			: null;

	/// <summary>What <see cref="Write"/> wrote.</summary>
	/// <param name="Written">The number of SVGs written.</param>
	/// <param name="AcceptedWithoutSvg">The cases the provider accepted and drew no SVG for, besides those of <paramref name="NotDrawn"/>.</param>
	/// <param name="NotDrawn">The cases the provider accepted and refused to draw, because it does not draw their type.</param>
	public sealed record Result(int Written, IReadOnlyList<string> AcceptedWithoutSvg, IReadOnlyList<string> NotDrawn);

	/// <summary>
	/// The environment variable that names the folder <c>mise run stm-attribute-svg</c> writes the attribute output of
	/// each case to.
	/// </summary>
	public const string AttributeFolderVariable = "STM_ATTRIBUTE_SVG_DIR";

	/// <summary>
	/// The environment variables that name the folders <c>mise run same-picture-compact</c> writes the stylesheet output
	/// and the attribute output of each case to, in <see cref="CompactLook"/>.
	/// </summary>
	public const string CompactFolderVariable = "STM_COMPACT_SVG_DIR";

	/// <inheritdoc cref="CompactFolderVariable"/>
	public const string CompactAttributeFolderVariable = "STM_COMPACT_ATTRIBUTE_SVG_DIR";

	/// <summary>STM's SVG in <see cref="SvgOutput.Stylesheet"/>, with the oracle's site config, which L4 rasterizes.</summary>
	public sealed class StylesheetOutput() : Drawing(SvgOutput.Stylesheet, compact: false);

	/// <summary>STM's SVG in <see cref="SvgOutput.Attributes"/>, with the oracle's site config.</summary>
	public sealed class AttributeOutput() : Drawing(SvgOutput.Attributes, compact: false);

	/// <summary>
	/// STM's SVG in an output, with the oracle's site config, in the mermaid.js look or, when <paramref name="compact"/>,
	/// in <see cref="CompactLook"/>. It lays out <c>elk</c> and <c>elk.box</c> with the engine of <c>layout: dread</c>, as a library
	/// user's <see cref="Mermaid"/> without an ELK engine does, where <see cref="StmFactsProvider"/> lays them out with
	/// the dagre port for L3.
	/// </summary>
	public class Drawing(SvgOutput output, bool compact) : IFactsProvider
	{
		private readonly Mermaid _stm = new(
			new MermaidOptions
			{
				SiteConfig = StmFactsProvider.OracleSite,
				Limits = ResourceLimits.Unlimited,
				Output = output,
				Look = compact ? CompactLook.LookName : StmFactsProvider.OracleLook,
			},
			looks: [CompactLook.Instance]);

		// The oracle page's clock, as StmFactsProvider renders the stylesheet output, so a gantt chart's today marker and
		// axis are the same in both outputs.
		private static readonly RenderOptions OracleRender = new() { Now = GanttFacts.OracleDay };

		public string Name => "stm-" + (output.PresentationAttributes ? "attributes" : "stylesheet") + (compact ? "-compact" : "");

		public CaseFacts Facts(string source) => Facts(source, null);

		/// <param name="name">The case, whose name seeds the render's <c>Math.random</c> as the oracle's, or null for a host's seed.</param>
		public CaseFacts Facts(string source, string? name)
		{
			if (!_stm.TryParse(source, out var document, out _))
			{
				return CaseFacts.Refused("parse");
			}

			try
			{
				var render = name is null ? OracleRender : OracleRender with { MathRandomSeed = StmFactsProvider.OracleSeed(name) };
				return new CaseFacts(true, null, [], [], Svg: _stm.RenderSvg(document!, render));
			}
			catch (MermaidParseException e) when (e is not MermaidResourceLimitException)
			{
				return CaseFacts.Refused("render");
			}
			catch (DiagramNotDrawnException)
			{
				return new CaseFacts(true, null, [], [], NotDrawn: true);
			}
		}
	}

	/// <summary>
	/// Empties the folder, then writes <c>&lt;name&gt;.svg</c> for each case the provider draws, in the case's subfolder.
	/// </summary>
	/// <param name="only">The cases to write, or null for every case.</param>
	public static Result Write(string corpus, IFactsProvider provider, string folder, IReadOnlySet<string>? only = null)
	{
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		Directory.CreateDirectory(folder);
		var written = 0;
		var acceptedWithoutSvg = new List<string>();
		var notDrawn = new List<string>();
		foreach (var name in CorpusCheck.Cases(corpus))
		{
			if (only?.Contains(name) == false)
			{
				continue;
			}

			var facts = provider.Facts(CorpusComparison.Source(corpus, name), name);
			if (facts.Svg is not { } svg)
			{
				if (facts.Accepted)
				{
					(facts.NotDrawn ? notDrawn : acceptedWithoutSvg).Add(name);
				}

				continue;
			}

			var path = Path.Combine(folder, name + ".svg");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, svg);
			written++;
		}

		return new Result(written, acceptedWithoutSvg, notDrawn);
	}
}
