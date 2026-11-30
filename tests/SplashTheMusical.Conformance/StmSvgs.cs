namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes the SVG a provider draws for each corpus case, for tools/oracle/raster.mjs to rasterize at L4.
/// </summary>
public static class StmSvgs
{
	/// <summary>The environment variable that names the folder <c>mise run stm-svg</c> writes to.</summary>
	public const string FolderVariable = "STM_SVG_DIR";

	/// <summary>What <see cref="Write"/> wrote.</summary>
	/// <param name="Written">The number of SVGs written.</param>
	/// <param name="AcceptedWithoutSvg">The cases the provider accepted and drew no SVG for.</param>
	public sealed record Result(int Written, IReadOnlyList<string> AcceptedWithoutSvg);

	/// <summary>
	/// The environment variable that names the folder <c>mise run stm-attribute-svg</c> writes the attribute output of
	/// each case to.
	/// </summary>
	public const string AttributeFolderVariable = "STM_ATTRIBUTE_SVG_DIR";

	/// <summary>STM's SVG in <see cref="SvgOutput.Attributes"/>, with the oracle's site config.</summary>
	public sealed class AttributeOutput : IFactsProvider
	{
		private static readonly Mermaid Stm = new(new MermaidOptions
		{
			SiteConfig = StmFactsProvider.OracleSite,
			Limits = ResourceLimits.Unlimited,
			Output = SvgOutput.Attributes,
		});

		// The oracle page's clock, as StmFactsProvider renders the stylesheet output, so a gantt chart's today marker and
		// axis are the same in both outputs.
		private static readonly RenderOptions OracleRender = new() { Now = GanttFacts.OracleDay };

		public string Name => "stm-attributes";

		public CaseFacts Facts(string source)
		{
			if (!Stm.TryParse(source, out var document, out _))
			{
				return CaseFacts.Refused("parse");
			}

			try
			{
				return new CaseFacts(true, null, [], [], Svg: Stm.RenderSvg(document!, OracleRender));
			}
			catch (MermaidParseException e) when (e is not MermaidResourceLimitException)
			{
				return CaseFacts.Refused("render");
			}
		}
	}

	/// <summary>
	/// Empties the folder, then writes <c>&lt;name&gt;.svg</c> for each case the provider draws, in the case's subfolder.
	/// </summary>
	public static Result Write(string corpus, IFactsProvider provider, string folder)
	{
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		Directory.CreateDirectory(folder);
		var written = 0;
		var acceptedWithoutSvg = new List<string>();
		foreach (var name in CorpusCheck.Cases(corpus))
		{
			var facts = provider.Facts(CorpusComparison.Source(corpus, name));
			if (facts.Svg is not { } svg)
			{
				if (facts.Accepted)
				{
					acceptedWithoutSvg.Add(name);
				}

				continue;
			}

			var path = Path.Combine(folder, name + ".svg");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, svg);
			written++;
		}

		return new Result(written, acceptedWithoutSvg);
	}
}
