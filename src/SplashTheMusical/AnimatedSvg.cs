using SplashTheMusical.Animations;
using SplashTheMusical.Parsing;

namespace SplashTheMusical;

/// <summary>
/// An animated diagram in the attribute output, as <see cref="Mermaid.RenderAnimated(MermaidDocument, RenderOptions?, CancellationToken)"/>
/// writes it for a player without CSS, such as a Flutter host: the still attribute output cut in its own order into a base
/// SVG and layers, each a run of one animated element's elements or a run of untouched elements, and a JSON manifest
/// with the steps and the tracks, as <c>docs/animation/manifest.schema.json</c> fixes it. The base and the layers drawn on
/// top of each other in manifest order are the still attribute output.
/// </summary>
public sealed class AnimatedSvg
{
	private readonly LayeredDocument? _document;
	private readonly string _still;
	private readonly ResourceLimits _limits;

	internal AnimatedSvg(string still, ResourceLimits limits)
	{
		_still = still;
		_limits = limits;
		Base = still;
		Layers = [];
	}

	internal AnimatedSvg(LayeredDocument document, string still, string @base, IReadOnlyList<AnimatedLayer> layers, string manifest, ResourceLimits limits)
	{
		_document = document;
		_still = still;
		_limits = limits;
		Base = @base;
		Layers = layers;
		Manifest = manifest;
	}

	/// <summary>
	/// The SVG of the elements no track animates that the still draws before the first animated element, the manifest's
	/// <c>base.svg</c>. Without an animation, the still attribute output.
	/// </summary>
	public string Base { get; }

	/// <summary>
	/// The rest of the still in its own order, as the manifest's <c>layers</c>, each with the base's root, <c>viewBox</c>
	/// and size: a run of one animated element's elements, by its id, which repeats when its elements are apart, or a run
	/// of untouched elements, by <c>static:&lt;n&gt;</c>.
	/// </summary>
	public IReadOnlyList<AnimatedLayer> Layers { get; }

	/// <summary>
	/// The manifest in its file form, which names the base <c>base.svg</c> and each layer by its
	/// <see cref="AnimatedLayer.FileName"/>. <c>null</c> when the diagram does not animate: it has no animation block and
	/// no edge animations of mermaid.js's own syntax, <see cref="AnimationOptions.Enabled"/> is off, or its animation was
	/// dropped or lasts no time.
	/// </summary>
	public string? Manifest { get; }

	/// <summary>Whether the diagram animates, so <see cref="Manifest"/> and <see cref="Animation"/> are set.</summary>
	public bool IsAnimated => _document is not null;

	/// <summary>
	/// The resolved animation the manifest holds, or <c>null</c> when the diagram does not animate. It is the document's
	/// <see cref="MermaidDocument.Animation"/> with a flowchart's edge animations of mermaid.js's own syntax added: a
	/// <c>flow</c> for each edge whose dashes move and a <c>travel</c> for each <c>step</c> edge.
	/// </summary>
	public DiagramAnimation? Animation => _document?.Model;

	/// <summary>
	/// The manifest in its bundle form: one JSON document with the base's text under <c>svgText</c> and each layer's text
	/// under its own <c>svgText</c>, for a host that gets one document over the wire.
	/// </summary>
	/// <exception cref="InvalidOperationException">The diagram does not animate.</exception>
	/// <exception cref="MermaidResourceLimitException">The bundle is longer than <see cref="ResourceLimits.MaxOutputLength"/>.</exception>
	public string WriteBundle()
	{
		var document = Document();
		var bundle = document.Manifest(Base, [.. Layers.Select(l => l.Svg)]);
		ResourceGuard.OutputLength(bundle.Length, _limits);
		return bundle;
	}

	/// <summary>
	/// The still attribute SVG of the diagram at <paramref name="time"/> of the cycle, with each track's value at that
	/// time, which both players are held to. Each animated element's elements are where the still output has them, a
	/// layer that is not at rest wrapped in a <c>g</c> with its opacity and transform, and a running travel's highlight,
	/// dashed to end at the dot, and the dot drawn after its path. At the end of the cycle it is the still attribute output, byte for byte, unless a
	/// track's last value differs from the still or a highlight lasts to the end. Without an animation it is the still
	/// attribute output.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The frame is longer than <see cref="ResourceLimits.MaxOutputLength"/>.</exception>
	public string FrameAt(TimeSpan time)
	{
		if (_document is null)
		{
			return _still;
		}

		var frame = _document.FrameAt(time);
		ResourceGuard.OutputLength(frame.Length, _limits);
		return frame;
	}

	/// <summary>
	/// <see cref="FrameAt"/> at the end of the step <paramref name="step"/>, from 0: the still a viewer sees at that step,
	/// with the step's highlights.
	/// </summary>
	/// <exception cref="InvalidOperationException">The diagram does not animate.</exception>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is not the index of a step.</exception>
	public string FrameAtStep(int step)
	{
		var steps = Document().Animation.Steps;
		ArgumentOutOfRangeException.ThrowIfNegative(step);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(step, steps.Count);
		return FrameAt(steps[step].End);
	}

	private LayeredDocument Document() =>
		_document ?? throw new InvalidOperationException("The diagram does not animate, so it has no manifest and no steps.");
}

/// <summary>One layer of an <see cref="AnimatedSvg"/>: a run of the still's elements.</summary>
/// <param name="Id">
/// The animated element's id in the source, or <c>msg:&lt;n&gt;</c> for a sequence diagram's message, which repeats on
/// each layer of the element, or <c>static:&lt;n&gt;</c> for a run of elements no track animates.
/// </param>
/// <param name="FileName">The name the manifest gives the file, <c>layer-&lt;index&gt;.svg</c>.</param>
/// <param name="Svg">The SVG: the root of the still output with only the run's elements, inside their groups.</param>
public sealed record AnimatedLayer(string Id, string FileName, string Svg);
