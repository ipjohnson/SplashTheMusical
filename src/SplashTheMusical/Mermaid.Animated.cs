using System.Text;
using SplashTheMusical.Animations;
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
		var model = (options?.Animation ?? _options.Animation).Enabled && document.Animation is { Duration.Ticks: > 0 } resolved ? resolved : null;
		var states = model is not null && AnimationStates.HasStates(model) && ModuleFor(document) is IAnimatedRenderer
			? AnimationStates.Lower(model, ScopeOf(ModuleFor(document), document))
			: null;
		var animation = states?.Lowered ?? model;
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

		var scratch = _bufferPool.Rent();
		var recording = new LayerRecording(elements, [.. painted], [.. scaled], scratch.Output);
		var attention = Render(document, scratch.Output, options, limits, checkpoint, scratch, recording, states);
		var bytes = scratch.Output.WrittenSpan.ToArray();
		_bufferPool.Return(scratch);
		var still = Encoding.UTF8.GetString(bytes);
		long total = still.Length;
		ResourceGuard.OutputLength(total, limits);
		if (animation is null || model is null)
		{
			return new AnimatedSvg(still, limits);
		}

		checkpoint.Check();
		var layered = new LayeredDocument(bytes, recording, animation, (options?.Animation ?? _options.Animation).Autoplay, ScopeOf(ModuleFor(document), document), checkpoint, model, states, attention?.View);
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
}
