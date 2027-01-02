using SplashTheMusical.Diagrams;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	/// <summary>
	/// The document drawn with the sets of <see cref="RenderOptions.Data"/>, with its animation block read again for the
	/// values the tree now holds, and <paramref name="options"/> without the sets, so a render that renders again draws
	/// them once. A document without sets given is returned as it is.
	/// </summary>
	private MermaidDocument WithData(MermaidDocument document, ref RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		if (options?.Data is not { Count: > 0 } data)
		{
			return document;
		}

		var diagnostics = options.Diagnostics;
		options = options with { Data = null };
		return ModuleFor(document) is DiagramModuleBase module ? WithData(document, data, module, diagnostics, limits, checkpoint) : document;
	}

	/// <remarks>
	/// Apart from <see cref="WithData(MermaidDocument, ref RenderOptions?, ResourceLimits, Checkpoint)"/>, because the
	/// report's lambda captures <paramref name="diagnostics"/>, and a render without sets allocates nothing for it.
	/// </remarks>
	private static MermaidDocument WithData(
		MermaidDocument document,
		IReadOnlyDictionary<string, string> data,
		DiagramModuleBase module,
		ICollection<MermaidDiagnostic>? diagnostics,
		ResourceLimits limits,
		Checkpoint checkpoint)
	{
		var drawn = module.WithData(document, data, limits, checkpoint, diagnostic =>
		{
			if (diagnostics is not null)
			{
				diagnostics.Add(diagnostic);
			}
		});
		if (!ReferenceEquals(drawn, document) && drawn.FrontMatterAnimation is { } block)
		{
			drawn.Animation = ReadAnimation(module.SourceOf(drawn), block, drawn, module, enhanced: true, limits, checkpoint);
		}

		return drawn;
	}
}
