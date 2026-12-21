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
		if (ModuleFor(document) is not DiagramModuleBase module)
		{
			return document;
		}

		var drawn = module.WithData(document, data, limits, checkpoint, diagnostic => diagnostics?.Add(diagnostic));
		if (!ReferenceEquals(drawn, document) && drawn.FrontMatterAnimation is { } block)
		{
			drawn.Animation = ReadAnimation(module.SourceOf(drawn), block, drawn, module, limits, checkpoint);
		}

		return drawn;
	}
}
