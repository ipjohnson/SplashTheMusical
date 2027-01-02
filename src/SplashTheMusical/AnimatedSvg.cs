using SplashTheMusical.Animations;
using SplashTheMusical.Parsing;

namespace SplashTheMusical;

/// <summary>
/// The animation of an animated diagram in the attribute output, which <see cref="RenderedSvg.Animation"/> gives for a
/// player without CSS, such as a Flutter host: the still attribute output cut in its own order into a base SVG and
/// layers, each a run of one animated element's elements or a run of untouched elements, and a JSON manifest with the
/// steps and the tracks, as <c>docs/animation/manifest.schema.json</c> fixes it. The base and the layers drawn on top of
/// each other in manifest order are the still attribute output.
/// </summary>
public sealed class AnimatedSvg
{
	private readonly LayeredDocument _document;
	private readonly ResourceLimits _limits;
	private readonly IReadOnlyList<AnimatedSvg?> _others;

	/// <param name="others">
	/// Of an animation with endings, the render of each ending this one does not play, by its place among the endings, or
	/// <c>null</c> for this one's and for an ending that does not animate. Each of them gets this one's
	/// <see cref="Endings"/>.
	/// </param>
	internal AnimatedSvg(LayeredDocument document, string still, string @base, IReadOnlyList<AnimatedLayer> layers, string manifest, ResourceLimits limits, IReadOnlyList<AnimatedSvg?>? others = null)
	{
		_document = document;
		_limits = limits;
		Still = still;
		Base = @base;
		Layers = layers;
		Manifest = manifest;
		_others = others ?? [];
		if (others is null)
		{
			return;
		}

		var model = document.Model;
		var endings = new AnimatedEnding[model.Endings.Count];
		for (var i = 0; i < endings.Length; i++)
		{
			var ending = model.Endings[i];
			endings[i] = new AnimatedEnding(ending.Name, ending.Role, ending.Begin, i == model.Playing ? this : others[i]);
		}

		Endings = endings;
		foreach (var other in others)
		{
			if (other is not null)
			{
				other.Endings = endings;
			}
		}
	}

	/// <summary>
	/// Of an animation with endings, every ending in source order, with the render that plays it: this one for the
	/// ending it plays, and for each other its own base, layers and manifest, or <c>null</c> when that ending does not
	/// animate. Every render of the list has the same list. Empty for an animation without endings.
	/// </summary>
	public IReadOnlyList<AnimatedEnding> Endings { get; private set; } = [];

	/// <summary>
	/// The SVG of the elements no track animates that the still draws before the first animated element, the manifest's
	/// <c>base.svg</c>.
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
	/// <see cref="AnimatedLayer.FileName"/>.
	/// </summary>
	public string Manifest { get; }

	/// <summary>
	/// The resolved animation the manifest holds: the document's <see cref="MermaidDocument.Animation"/> with a
	/// flowchart's edge animations of mermaid.js's own syntax added, a <c>flow</c> for each edge whose dashes move and a
	/// <c>travel</c> for each <c>step</c> edge.
	/// </summary>
	public DiagramAnimation Animation => _document.Model;

	/// <summary>The still attribute output the base and the layers are cut from.</summary>
	internal string Still { get; }

	/// <summary>
	/// The manifest in its bundle form: one JSON document with the base's text under <c>svgText</c> and each layer's text
	/// under its own <c>svgText</c>, for a host that gets one document over the wire. Of an animation with endings, the
	/// manifest of each other ending is in its bundle form too.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The bundle is longer than <see cref="ResourceLimits.MaxOutputLength"/>.</exception>
	public string WriteBundle()
	{
		var bundle = _document.Manifest(Base, LayerTexts(), _others);
		ResourceGuard.OutputLength(bundle.Length, _limits);
		return bundle;
	}

	/// <summary>This render's manifest as the value of an ending's <c>manifest</c> in another's, its files in the folder <paramref name="folder"/>.</summary>
	internal void WriteManifest(System.Text.Json.Utf8JsonWriter json, bool bundle, string folder) =>
		_document.WriteManifest(json, bundle ? Base : null, bundle ? LayerTexts() : null, folder, null);

	private string[] LayerTexts()
	{
		var texts = new string[Layers.Count];
		for (var i = 0; i < texts.Length; i++)
		{
			texts[i] = Layers[i].Svg;
		}

		return texts;
	}

	/// <summary>
	/// The still attribute SVG of the diagram at <paramref name="time"/> of the cycle, with each track's value at that
	/// time, which both players are held to. Each animated element's elements are where the still output has them, a
	/// layer that is not at rest wrapped in a <c>g</c> with its opacity and transform, and a running travel's highlight,
	/// dashed to end at the dot, and the dot drawn after its path. At the end of the cycle it is the still attribute output, byte for byte, unless a
	/// track's last value differs from the still or a highlight lasts to the end.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The frame is longer than <see cref="ResourceLimits.MaxOutputLength"/>.</exception>
	public string FrameAt(TimeSpan time)
	{
		var frame = _document.FrameAt(time);
		ResourceGuard.OutputLength(frame.Length, _limits);
		return frame;
	}

	/// <summary>
	/// The state of each layer at <paramref name="time"/> of the cycle, the values <see cref="FrameAt"/> writes into the
	/// still, for a player that draws the base and the layers itself.
	/// </summary>
	public AnimationFrame StateAt(TimeSpan time) => _document.StateAt(time);

	/// <summary>
	/// <see cref="FrameAt"/> at the end of the step <paramref name="step"/>, from 0: the still a viewer sees at that step,
	/// with the step's highlights.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is not the index of a step.</exception>
	public string FrameAtStep(int step)
	{
		var steps = _document.Animation.Steps;
		ArgumentOutOfRangeException.ThrowIfNegative(step);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(step, steps.Count);
		return FrameAt(steps[step].End);
	}
}

/// <summary>One ending of an animated diagram, as <see cref="AnimatedSvg.Endings"/> lists it.</summary>
/// <param name="Name">The ending's <c>name</c>.</param>
/// <param name="Role">The ending's <c>as</c>, or <c>null</c>.</param>
/// <param name="Begin">The end of the steps every ending shares, where the ending's own steps begin.</param>
/// <param name="Svg">The render that plays the ending, or <c>null</c> when the ending does not animate.</param>
public sealed record AnimatedEnding(string Name, AnimationRole? Role, TimeSpan Begin, AnimatedSvg? Svg);

/// <summary>A box in the root's coordinates.</summary>
public sealed record AnimationBox(double X, double Y, double Width, double Height);

/// <summary>One layer of an <see cref="AnimatedSvg"/>: a run of the still's elements.</summary>
/// <param name="Id">
/// The animated element's id in the source, or <c>msg:&lt;n&gt;</c> for a sequence diagram's message, which repeats on
/// each layer of the element, or <c>static:&lt;n&gt;</c> for a run of elements no track animates.
/// </param>
/// <param name="FileName">The name the manifest gives the file, <c>layer-&lt;index&gt;.svg</c>.</param>
/// <param name="Svg">The SVG: the root of the still output with only the run's elements, inside their groups.</param>
public sealed record AnimatedLayer(string Id, string FileName, string Svg)
{
	/// <summary>
	/// The element's shape cut out of <see cref="Svg"/>, on the one layer of an element that a track paints, dashes or
	/// travels that holds its shape, or <c>null</c>.
	/// </summary>
	public AnimatedShape? Shape { get; init; }

	/// <summary>
	/// The box of the element's shapes in the root's coordinates, whose centre a <c>scale</c> track scales about, or
	/// <c>null</c> when no track scales the element or the layer is not the one the manifest gives its centre on.
	/// </summary>
	public AnimationBox? Box { get; init; }

	/// <summary>
	/// Whether the layer stays where it is when a close focus moves the view, as the title, the notes and the sources
	/// around a picture do. Only a diagram whose view moves has such a layer.
	/// </summary>
	public bool Fixed { get; init; }
}
