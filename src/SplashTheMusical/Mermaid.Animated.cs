using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	/// <inheritdoc cref="IMermaid.Render(ReadOnlySpan{char}, RenderOptions?, CancellationToken)"/>
	public RenderedSvg Render(ReadOnlySpan<char> source, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		var checkpoint = Checkpoint.Start(limits, cancellationToken);
		return Render(Parse(source, limits, options?.Animation ?? _options.Animation, checkpoint), options, limits, checkpoint);
	}

	/// <inheritdoc cref="IMermaidRenderer.Render(MermaidDocument, RenderOptions?, CancellationToken)"/>
	public RenderedSvg Render(MermaidDocument document, RenderOptions? options = null, CancellationToken cancellationToken = default)
	{
		var limits = options?.Limits ?? _options.Limits;
		return Render(document, options, limits, Checkpoint.Start(limits, cancellationToken));
	}

	private RenderedSvg Render(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		var model = (options?.Animation ?? _options.Animation).Enabled && document.Animation is { Duration.Ticks: > 0 } resolved ? resolved : null;
		if (model is null)
		{
			return new RenderedSvg(RenderSvg(document, options, limits, checkpoint), null);
		}

		// The layered render is the still attribute output without compact output, which draws every state and every
		// message overlay. When the options ask for that output and the animation has neither, it is also the SVG, so
		// one render gives both.
		var shared = (options?.Output ?? _options.Output).PresentationAttributes
			&& !LookFor(options).Options.CompactOutput
			&& !AnimationStates.HasStates(model)
			&& !AnimationMessages.HasMessages(model);
		var svg = shared ? null : RenderSvg(document, options, limits, checkpoint);
		var layerOptions = !shared && options is { Diagnostics: not null } ? options with { Diagnostics = null } : options;
		var (still, animated) = RenderLayers(document, layerOptions, limits, checkpoint, model);
		return new RenderedSvg(svg ?? still, animated);
	}

	/// <summary>
	/// The still attribute output, without <see cref="Looks.LookOptions.CompactOutput"/>, and the animation of
	/// <paramref name="model"/> cut from it into the base and the layers, with the manifest. The animation is held to
	/// <see cref="ResourceLimits.MaxOutputLength"/> as a whole, and is <c>null</c> when the render lowers none.
	/// </summary>
	private (string Still, AnimatedSvg? Animation) RenderLayers(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint, DiagramAnimation model)
	{
		var capture = new AnimatedCapture(model);
		var scratch = _bufferPool.Rent();
		Draw(document, scratch.Output, options, limits, checkpoint, scratch, capture);
		var bytes = scratch.Output.WrittenSpan.ToArray();
		_bufferPool.Return(scratch);
		var still = Encoding.UTF8.GetString(bytes);
		ResourceGuard.OutputLength(still.Length, limits);
		if (capture.Animation is not { } animation)
		{
			return (still, null);
		}

		checkpoint.Check();
		var layered = new LayeredDocument(bytes, capture.Recording!, animation, (options?.Animation ?? _options.Animation).Autoplay, ScopeOf(ModuleFor(document), document), checkpoint, model, capture.States, capture.Messages, capture.Attention?.View);
		var @base = layered.PartSvg(layered.Parts[0]);
		long total = @base.Length;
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
		return (still, new AnimatedSvg(layered, still, @base, layers, manifest, limits));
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
	/// What a render for the layers of <see cref="Render(MermaidDocument, RenderOptions?, CancellationToken)"/> gives
	/// them: <see cref="Model"/> with its states and travels lowered, the lowerings, the placed callouts, groups and
	/// reasons, and the recording of the elements the lowered animation names.
	/// </summary>
	/// <param name="model">The document's animation, or <c>null</c> when it is off or lasts no time.</param>
	private sealed class AnimatedCapture(DiagramAnimation? model)
	{
		public DiagramAnimation? Model { get; } = model;

		public DiagramAnimation? Animation { get; set; }

		public AnimationStates? States { get; set; }

		public AnimationMessages? Messages { get; set; }

		/// <summary>The placed callouts, groups and reasons and the view of a close focus, or <c>null</c> when it draws none.</summary>
		public AttentionDrawing? Attention { get; set; }

		public LayerRecording? Recording { get; set; }
	}
}
