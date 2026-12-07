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

		var states = AnimationStates.HasStates(model) && ModuleFor(document) is IAnimatedRenderer
			? AnimationStates.Lower(model, ScopeOf(ModuleFor(document), document))
			: null;

		// The layered render is the still attribute output without compact output, which draws every state. When the
		// options ask for that output and the diagram has no states, it is also the SVG, so one render gives both.
		var shared = (options?.Output ?? _options.Output).PresentationAttributes && !LookFor(options).Options.CompactOutput && states is null;
		var svg = shared ? null : RenderSvg(document, options, limits, checkpoint);
		var layerOptions = !shared && options is { Diagnostics: not null } ? options with { Diagnostics = null } : options;
		var animated = RenderLayers(document, layerOptions, limits, checkpoint, model, states);
		return new RenderedSvg(svg ?? animated.Still, animated);
	}

	/// <summary>
	/// The animation of <paramref name="model"/>: the still attribute output, without
	/// <see cref="Looks.LookOptions.CompactOutput"/>, cut into the base and the layers, and the manifest. They are held
	/// together to <see cref="ResourceLimits.MaxOutputLength"/>.
	/// </summary>
	private AnimatedSvg RenderLayers(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint, DiagramAnimation model, AnimationStates? states)
	{
		var animation = states?.Lowered ?? model;
		var elements = new List<AnimationElement>();
		var painted = new List<bool>();
		var scaled = new List<bool>();
		var slots = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var track in animation.Tracks)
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

		var scratch = _bufferPool.Rent();
		var recording = new LayerRecording(elements, [.. painted], [.. scaled], scratch.Output);
		var attention = Draw(document, scratch.Output, options, limits, checkpoint, scratch, recording, states);
		var bytes = scratch.Output.WrittenSpan.ToArray();
		_bufferPool.Return(scratch);
		var still = Encoding.UTF8.GetString(bytes);
		ResourceGuard.OutputLength(still.Length, limits);

		checkpoint.Check();
		var layered = new LayeredDocument(bytes, recording, animation, (options?.Animation ?? _options.Animation).Autoplay, ScopeOf(ModuleFor(document), document), checkpoint, model, states, attention?.View);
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
		return new AnimatedSvg(layered, still, @base, layers, manifest, limits);
	}
}
