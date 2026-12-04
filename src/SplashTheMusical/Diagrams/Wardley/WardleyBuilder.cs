namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// A short fluent way to build a <see cref="WardleyDocument"/>: each method adds one statement. Positions are
/// <c>[visibility, evolution]</c>, as the source writes them.
/// </summary>
/// <example>
/// <code>
/// var document = new WardleyBuilder("Tea Shop")
///     .Stages("Genesis", "Custom", "Product", "Commodity")
///     .Anchor("Business", 0.95, 0.63)
///     .Component("Cup of Tea", 0.79, 0.61)
///     .Component("Kettle", 0.43, 0.35, WardleyStrategy.Buy)
///     .Link("Business", "Cup of Tea")
///     .Link("Cup of Tea", "Kettle", "boils")
///     .Evolve("Kettle", 0.62)
///     .Note("Kettles evolve", 0.30, 0.49)
///     .Build();
/// </code>
/// </example>
public sealed class WardleyBuilder
{
	private readonly WardleyDocument _document;

	/// <summary>Starts a map with the title <paramref name="title"/>, or without one.</summary>
	public WardleyBuilder(string? title = null) => _document = new WardleyDocument { DiagramTitle = title };

	/// <summary>Sets the stages of the evolution axis.</summary>
	public WardleyBuilder Stages(params string[] names)
	{
		ArgumentNullException.ThrowIfNull(names);
		_document.Stages.Clear();
		foreach (var name in names)
		{
			_document.Stages.Add(new WardleyStage(name));
		}

		return this;
	}

	public WardleyBuilder Anchor(string name, double visibility, double evolution)
	{
		_document.Anchors.Add(new WardleyAnchor(name, visibility, evolution));
		return this;
	}

	public WardleyBuilder Component(string name, double visibility, double evolution, WardleyStrategy? strategy = null, bool inertia = false)
	{
		_document.Components.Add(new WardleyComponent(name, visibility, evolution) { Strategy = strategy, Inertia = inertia });
		return this;
	}

	/// <summary>Adds <c>from -&gt; to</c>, with <c>; label</c> when <paramref name="label"/> is set.</summary>
	public WardleyBuilder Link(string from, string to, string? label = null)
	{
		_document.Links.Add(new WardleyLink(from, to) { Arrow = WardleyArrow.Plain, Label = label });
		return this;
	}

	/// <summary>Adds a pipeline under <paramref name="parent"/> with components at the evolutions given.</summary>
	public WardleyBuilder Pipeline(string parent, params (string Name, double Evolution)[] components)
	{
		ArgumentNullException.ThrowIfNull(components);
		var pipeline = new WardleyPipeline(parent);
		foreach (var (name, evolution) in components)
		{
			pipeline.Components.Add(new WardleyPipelineComponent(name, evolution));
		}

		_document.Pipelines.Add(pipeline);
		return this;
	}

	public WardleyBuilder Evolve(string component, double target)
	{
		_document.Evolves.Add(new WardleyEvolve(component, target));
		return this;
	}

	public WardleyBuilder Note(string text, double visibility, double evolution)
	{
		_document.Notes.Add(new WardleyNote(text, visibility, evolution));
		return this;
	}

	public WardleyDocument Build() => _document;
}
