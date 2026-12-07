using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	/// <summary>
	/// Renders the diagram's animation for a player without CSS: <see cref="AnimatedSvg"/>'s base SVG, one SVG per
	/// animated element and the manifest, all in the attribute output. It writes the attribute output of
	/// <see cref="RenderOptions.Output"/> or <see cref="MermaidOptions.Output"/>, or <see cref="SvgOutput.Attributes"/>
	/// when that is the stylesheet output, and leaves out <see cref="Looks.LookOptions.CompactOutput"/>, so the base and the
	/// layers are cut from the still attribute output as <see cref="RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	/// writes it without compact output.
	/// </summary>
	/// <remarks>
	/// The parse and the render share one <see cref="ResourceLimits.RenderDeadline"/>, and the base, the layers and the
	/// manifest together are held to <see cref="ResourceLimits.MaxOutputLength"/>.
	/// </remarks>
	public AnimatedSvg RenderAnimated(ReadOnlySpan<char> source, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		var checkpoint = Checkpoint.Start(limits, cancellationToken);
		return RenderAnimated(Parse(source, limits, options?.Animation ?? _options.Animation, checkpoint), options, limits, checkpoint);
	}

	/// <inheritdoc cref="RenderAnimated(ReadOnlySpan{char}, RenderOptions?, CancellationToken)"/>
	public AnimatedSvg RenderAnimated(MermaidDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		return RenderAnimated(document, options, limits, Checkpoint.Start(limits, cancellationToken));
	}

	private AnimatedSvg RenderAnimated(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		var capture = new AnimatedCapture((options?.Animation ?? _options.Animation).Enabled);
		var scratch = _bufferPool.Rent();
		Render(document, scratch.Output, options, limits, checkpoint, scratch, capture);
		var bytes = scratch.Output.WrittenSpan.ToArray();
		_bufferPool.Return(scratch);
		var still = Encoding.UTF8.GetString(bytes);
		long total = still.Length;
		ResourceGuard.OutputLength(total, limits);
		if (capture.Animation is not { } animation || capture.Model is not { } model)
		{
			return new AnimatedSvg(still, limits);
		}

		checkpoint.Check();
		var layered = new LayeredDocument(bytes, capture.Recording!, animation, (options?.Animation ?? _options.Animation).Autoplay, ScopeOf(ModuleFor(document), document), checkpoint, model, capture.States, capture.Messages, capture.Attention?.View);
		var @base = layered.PartSvg(layered.Parts[0]);
		total = @base.Length;
		var layers = new List<AnimatedLayer>(layered.Parts.Count - 1);
		foreach (var part in layered.Parts.Skip(1))
		{
			checkpoint.Check();
			var svg = layered.PartSvg(part);
			total += svg.Length;
			ResourceGuard.OutputLength(total, limits);
			layers.Add(new AnimatedLayer(part.Id, part.FileName, svg));
		}

		var manifest = layered.Manifest(null, null);
		ResourceGuard.OutputLength(total + manifest.Length, limits);
		return new AnimatedSvg(layered, still, @base, layers, manifest, limits);
	}

	/// <summary>
	/// The animation the layers play: the document's, with the edge animations of mermaid.js's own syntax that
	/// <paramref name="layout"/> draws, or <c>null</c> when it lasts no time. Edge animations past the limits are left
	/// out with a warning.
	/// </summary>
	private static DiagramAnimation? Played(MermaidDocument document, IDiagramModule module, DiagramLayout layout, DiagramRenderContext context, ResourceLimits limits)
	{
		var model = document.Animation;
		if (module is IEdgeAnimations source && source.EdgeAnimations(layout) is { } edges)
		{
			model = edges.With(model, ScopeOf(module, document), limits, out var dropped);
			if (dropped is not null)
			{
				context.Report(new MermaidDiagnostic(DiagnosticSeverity.Warning, dropped, 0, 0));
			}
		}

		return model is { Duration.Ticks: > 0 } ? model : null;
	}

	/// <summary>
	/// The recording of the elements <paramref name="animation"/>'s tracks name, each with whether a painter redraws it
	/// and whether a track scales it.
	/// </summary>
	private static LayerRecording Record(DiagramAnimation? animation, PooledBufferWriter document)
	{
		var elements = new List<AnimationElement>();
		var painted = new List<bool>();
		var scaled = new List<bool>();
		var slots = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var track in animation?.Tracks ?? [])
		{
			foreach (var element in track.Elements)
			{
				if (!slots.TryGetValue(element.Id, out var slot))
				{
					slot = elements.Count;
					slots.Add(element.Id, slot);
					elements.Add(element);
					painted.Add(false);
					scaled.Add(false);
				}

				painted[slot] |= track.Property is AnimationProperty.Travel or AnimationProperty.Dash or AnimationProperty.Fill or AnimationProperty.Stroke or AnimationProperty.StrokeWidth;
				scaled[slot] |= track.Property == AnimationProperty.Scale;
			}
		}

		return new LayerRecording(elements, [.. painted], [.. scaled], document);
	}

	/// <summary>
	/// What a render for <see cref="RenderAnimated(MermaidDocument, RenderOptions?, CancellationToken)"/> gives the
	/// layers: <see cref="Model"/> with its states and travels lowered, the lowerings, the placed callouts, groups and
	/// reasons, and the recording of the elements the lowered animation names.
	/// </summary>
	/// <param name="enabled">Whether <see cref="AnimationOptions.Enabled"/> lets the render animate.</param>
	private sealed class AnimatedCapture(bool enabled)
	{
		public bool Enabled { get; } = enabled;

		/// <summary>The animation the layers play, as <see cref="Played"/> gives it, or <c>null</c> when it is off or lasts no time.</summary>
		public DiagramAnimation? Model { get; set; }

		public DiagramAnimation? Animation { get; set; }

		public AnimationStates? States { get; set; }

		public AnimationMessages? Messages { get; set; }

		/// <summary>The placed callouts, groups and reasons and the view of a close focus, or <c>null</c> when it draws none.</summary>
		public AttentionDrawing? Attention { get; set; }

		public LayerRecording? Recording { get; set; }
	}
}
