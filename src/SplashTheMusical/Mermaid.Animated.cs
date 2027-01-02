using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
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
		return Render(Parse(source, limits, options?.Animation ?? _options.Animation, checkpoint, MockupFilesOf(options)), options, limits, checkpoint);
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
		document = WithData(document, ref options, limits, checkpoint);
		var (svg, animation) = RenderAnimated(document, options, limits, checkpoint);
		return new RenderedSvg(svg, animation, ModuleFor(document) is DiagramModuleBase module ? module.States(document) : null);
	}

	private (string Svg, AnimatedSvg? Animation) RenderAnimated(MermaidDocument document, RenderOptions? options, ResourceLimits limits, Checkpoint checkpoint)
	{
		var animationOptions = options?.Animation ?? _options.Animation;

		// Draw reports an ending the options name that the animation lacks.
		var played = AnimationEndings.Played(document.Animation, animationOptions, null);
		var model = animationOptions.Enabled && played is not null && played.Duration.Ticks > 0 ? played : null;
		var edges = animationOptions.Enabled && ModuleFor(document) is DiagramModuleBase edgeModule && edgeModule.MayAnimateEdges(document);
		if (model is null && !edges)
		{
			return (RenderSvg(document, options, limits, checkpoint), null);
		}

		// The layered render is the still attribute output without compact output, which draws every state, every
		// message overlay and every state of a mockup the animation shows. When the options ask for that output and the
		// animation has none of them, it is also the SVG, so one render gives both. The edge animations of mermaid.js's
		// own syntax add none.
		var shared = (options?.Output ?? _options.Output).PresentationAttributes
			&& !LookFor(document, options).Options.CompactOutput
			&& (model is null || (!AnimationStates.HasStates(model) && !AnimationMessages.HasMessages(model)))
			&& !(ModuleFor(document) is DiagramModuleBase drawn && drawn.LayersDrawMore(document, model ?? new DiagramAnimation()));
		var svg = shared ? null : RenderSvg(document, options, limits, checkpoint);
		var layerOptions = options;
		if (!shared && options is { Diagnostics: not null })
		{
			layerOptions = options with { Diagnostics = null };
		}

		var (still, layered, @base, layers, total) = RenderLayers(document, layerOptions, limits, checkpoint, model, options?.Diagnostics);
		if (layered is null)
		{
			return (svg ?? still, null);
		}

		var playing = layered.Model;
		if (playing.Endings.Count == 0)
		{
			var single = layered.Manifest(null, null);
			ResourceGuard.OutputLength(total + single.Length, limits);
			return (svg ?? still, new AnimatedSvg(layered, still, @base, layers, single, limits));
		}

		// Each ending the render does not play is a render of its own, whose diagnostics the first already gave.
		var others = new AnimatedSvg?[playing.Endings.Count];
		RenderOptions? quiet = null;
		if (options is not null)
		{
			quiet = options with { Diagnostics = null };
		}

		foreach (var (index, animation) in AnimationEndings.Others(playing))
		{
			checkpoint.Check();
			if (animation.Duration.Ticks <= 0)
			{
				continue;
			}

			var other = RenderLayers(document, quiet, limits, checkpoint, animation, null);
			if (other.Layered is null)
			{
				continue;
			}

			var own = other.Layered.Manifest(null, null);
			total += other.Length + own.Length;
			ResourceGuard.OutputLength(total, limits);
			others[index] = new AnimatedSvg(other.Layered, other.Still, other.Base, other.Layers, own, limits);
		}

		var manifest = layered.Manifest(null, null, others);
		ResourceGuard.OutputLength(total + manifest.Length, limits);
		return (svg ?? still, new AnimatedSvg(layered, still, @base, layers, manifest, limits, others));
	}

	/// <summary>
	/// The still attribute output, without <see cref="Looks.LookOptions.CompactOutput"/>, of a render that plays
	/// <paramref name="model"/> with the edge animations of mermaid.js's own syntax, as <see cref="Played"/> gives it, and
	/// the animation cut from it into the base and the layers, with their length. The layers are held to
	/// <see cref="ResourceLimits.MaxOutputLength"/> as a whole, and the animation is <c>null</c> when the render lowers none.
	/// </summary>
	/// <param name="model">The document's animation or one of its endings, or <c>null</c> for the edge animations alone.</param>
	/// <param name="diagnostics">Where the warning goes when the edge animations are left out.</param>
	private (string Still, LayeredDocument? Layered, string Base, List<AnimatedLayer> Layers, long Length) RenderLayers(
		MermaidDocument document,
		RenderOptions? options,
		ResourceLimits limits,
		Checkpoint checkpoint,
		DiagramAnimation? model,
		ICollection<MermaidDiagnostic>? diagnostics)
	{
		var capture = new AnimatedCapture(model, diagnostics);
		var scratch = _bufferPool.Rent();
		Draw(document, scratch.Output, options, limits, checkpoint, scratch, capture);
		var bytes = scratch.Output.WrittenSpan.ToArray();
		_bufferPool.Return(scratch);
		var still = Encoding.UTF8.GetString(bytes);
		ResourceGuard.OutputLength(still.Length, limits);
		if (capture.Animation is not { } animation || capture.Model is not { } plays)
		{
			return (still, null, still, [], 0);
		}

		checkpoint.Check();
		var layered = new LayeredDocument(bytes, capture.Recording!, capture.FontFamily!, animation, (options?.Animation ?? _options.Animation).Autoplay, ScopeOf(ModuleFor(document), document, capture.Followers), checkpoint, plays, capture.States, capture.Messages, capture.Attention?.View, capture.Framed);
		var @base = layered.PartSvg(layered.Parts[0]);
		long total = @base.Length;
		var layers = new List<AnimatedLayer>(layered.Parts.Count - 1);
		for (var i = 1; i < layered.Parts.Count; i++)
		{
			var part = layered.Parts[i];
			checkpoint.Check();
			var svg = layered.PartSvg(part);
			total += svg.Length;
			ResourceGuard.OutputLength(total, limits);
			layers.Add(new AnimatedLayer(part.Id, part.FileName, svg) { Shape = layered.Shape(part), Box = layered.Box(part), Fixed = part.Fixed });
		}

		return (still, layered, @base, layers, total);
	}

	/// <summary>
	/// The animation the layers play: <paramref name="animation"/>, the document's or one of its endings, with the edge
	/// animations of mermaid.js's own syntax that <paramref name="layout"/> draws, or <c>null</c> when it lasts no time.
	/// Edge animations past the limits are left out with a warning.
	/// </summary>
	private static DiagramAnimation? Played(DiagramAnimation? animation, MermaidDocument document, IDiagramModule module, DiagramLayout layout, ResourceLimits limits, ICollection<MermaidDiagnostic>? diagnostics)
	{
		var model = animation;
		if (module is DiagramModuleBase source && source.EdgeAnimations(layout) is { } edges)
		{
			model = edges.With(model, ScopeOf(module, document), limits, out var dropped);
			if (dropped is not null)
			{
				diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, dropped, 0, 0));
			}
		}

		return model is not null && model.Duration.Ticks > 0 ? model : null;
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
	/// <param name="source">The animation the render plays before the edge animations are added, the document's or one of its endings, or <c>null</c> for the edge animations alone.</param>
	/// <param name="diagnostics">Where the warning goes when the edge animations are left out.</param>
	private sealed class AnimatedCapture(DiagramAnimation? source, ICollection<MermaidDiagnostic>? diagnostics)
	{
		public DiagramAnimation? Source { get; } = source;

		public ICollection<MermaidDiagnostic>? Diagnostics { get; } = diagnostics;

		/// <summary>The animation the layers play, as <see cref="Played"/> gives it, or <c>null</c> when it is off or lasts no time.</summary>
		public DiagramAnimation? Model { get; set; }

		public DiagramAnimation? Animation { get; set; }

		public AnimationStates? States { get; set; }

		public AnimationMessages? Messages { get; set; }

		/// <summary>The placed callouts, groups and reasons and the view of a close focus, or <c>null</c> when it draws none.</summary>
		public AttentionDrawing? Attention { get; set; }

		/// <summary>The frame around the picture, or <c>null</c>.</summary>
		public FramedPicture? Framed { get; set; }

		/// <summary>The followers that hold the numbered marks of the notes, or <c>null</c>.</summary>
		public IReadOnlyList<ScopeFollower>? Followers { get; set; }

		public LayerRecording? Recording { get; set; }

		/// <summary>The <see cref="SvgOutput.FontFamily"/> the still names on each <c>text</c> and measures its labels with.</summary>
		public string? FontFamily { get; set; }
	}
}
