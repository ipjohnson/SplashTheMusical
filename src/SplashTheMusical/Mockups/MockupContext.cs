using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// What <see cref="MockupParser"/> gets besides the source. <see cref="MockupModule"/> makes it from the core's
/// <see cref="Diagrams.DiagramParseContext"/>, which the type's swim unit leaves out.
/// </summary>
internal sealed class MockupParseContext(int bodyStart, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics)
{
	/// <summary>The offset of the keyword <c>mockup</c> in the source.</summary>
	public int BodyStart { get; } = bodyStart;

	public ResourceLimits Limits { get; } = limits;

	public Checkpoint Checkpoint { get; } = checkpoint;

	/// <summary>Every diagnostic of the parse, also those found before the mockup's body.</summary>
	public List<MermaidDiagnostic> Diagnostics { get; } = diagnostics;

	/// <summary>The presets and libraries a source's <c>preset</c> and <c>use</c> name.</summary>
	public MockupFiles Files
	{
		get => _files ?? MockupFiles.Own;
		init => _files = value;
	}

	// Read only when a source is parsed, so MockupFiles.Own can check its library before it is set.
	private readonly MockupFiles? _files;

	private readonly HashSet<MermaidDiagnostic> _added = [];

	/// <summary>Adds a problem, once: each copy of a repeat reads the same element, and its problem is given once.</summary>
	public void Add(MermaidDiagnostic diagnostic)
	{
		if (_added.Add(diagnostic))
		{
			Diagnostics.Add(diagnostic);
		}
	}
}

/// <summary>
/// What <see cref="MockupLayoutStep"/> and <see cref="MockupRenderer"/> get besides the document. <see cref="MockupModule"/>
/// makes it from the core's <see cref="Diagrams.DiagramRenderContext"/>, which the type's swim unit leaves out.
/// </summary>
internal sealed class MockupRenderContext(Checkpoint checkpoint, ITextMeasurer textMeasurer, string svgId, string? state, MermaidValue? themeVariables)
{
	public Checkpoint Checkpoint { get; } = checkpoint;

	public ITextMeasurer TextMeasurer { get; } = textMeasurer;

	/// <summary>The <c>id</c> of the root <c>svg</c> element, which the ids of the clip paths start with.</summary>
	public string SvgId { get; } = svgId;

	/// <summary>The state the render names, or <c>null</c> to draw every state.</summary>
	public string? State { get; } = state;

	/// <summary>The theme variables of the resolved config, which say whether the look is dark.</summary>
	public MermaidValue? ThemeVariables { get; } = themeVariables;

	/// <summary>The host's icons, which an <c>icon</c> names.</summary>
	public IIconProvider Icons { get; init; } = NoIcons.Instance;

	/// <summary>The limits of the render, whose <see cref="ResourceLimits.MaxElements"/> each state's elements are held to.</summary>
	public ResourceLimits Limits { get; init; } = ResourceLimits.Default;

	/// <summary>Takes a warning that comes with the picture.</summary>
	public Action<MermaidDiagnostic> Report { get; init; } = static _ => { };

	/// <summary>The custom properties the look gives the canvas over the preset's, or <c>null</c> to keep the preset's.</summary>
	public IReadOnlyDictionary<string, string>? LookVariables { get; init; }

	/// <summary>Sketches the outlines of the <c>handDrawn</c> look, or <c>null</c> in any other look.</summary>
	public IMockupSketch? Sketch { get; init; }

	/// <summary>Marks each box's drawing for an animation, or <c>null</c> for a render that plays none.</summary>
	public IMockupMarks? Marks { get; init; }

	/// <summary>
	/// The names of the states the animation the render plays shows, which the layout draws over each other, or
	/// <c>null</c> for a render that plays none.
	/// </summary>
	public IReadOnlySet<string>? Shown { get; init; }

	/// <summary>The name of the state of <see cref="Shown"/> the animation shows at its end, or <c>null</c>.</summary>
	public string? Final { get; init; }

	/// <summary>Whether the renderer draws only the final state of stacked frames, as an output that does not play does.</summary>
	public bool FinalOnly { get; init; }
}

/// <summary>
/// What an animated render marks in the drawing: the layer and the group around each box's own drawing, which an
/// animation's tracks fade and focus, and the rings and badges of its state actions. <see cref="MockupModule"/> gives one
/// when the render plays an animation or records its layers.
/// </summary>
internal interface IMockupMarks
{
	/// <summary>
	/// Starts the marks of the box of <paramref name="node"/> in <paramref name="frame"/>, or of the frame's own drawing
	/// for its root, and returns whether it started a group.
	/// </summary>
	bool Begin(MockupNode node, MockupFrame frame);

	/// <summary>Ends the marks <see cref="Begin"/> started.</summary>
	void End(bool grouped);

	/// <summary>Writes the rings and badges of the state actions after <paramref name="frames"/>, the frames drawn of <paramref name="layout"/>.</summary>
	void Finish(MockupLayout layout, IReadOnlyList<MockupFrame> frames);

	/// <summary>
	/// Whether a walk draws what the control of <paramref name="node"/> shows, its text, its option or its check mark, so
	/// the control's own drawing leaves it out.
	/// </summary>
	bool TakesText(MockupNode node, MockupFrame frame);

	/// <summary>The layers a walk draws on the control of <paramref name="node"/>, in the order they are drawn, or none.</summary>
	IReadOnlyList<MockupWalkLayer> Walk(MockupNode node, MockupFrame frame);

	/// <summary>Starts a layer of its own with the id, with its group of the animation, and returns whether it started a group.</summary>
	bool BeginLayer(string id);

	/// <summary>The id of the layer of the pointer a walk moves, which is drawn above the canvas, or <c>null</c> when none is drawn.</summary>
	string? PointerId { get; }
}

/// <summary>What a walk draws on a control.</summary>
internal enum MockupWalkKind
{
	/// <summary>One text the control shows: the characters typed so far, its placeholder, its option or a check mark.</summary>
	Text,

	/// <summary>The caret after some of the characters.</summary>
	Caret,

	/// <summary>The focus ring around the control.</summary>
	Ring,
}

/// <summary>
/// One layer a walk draws on a control: its id, what it is, and the text a <see cref="MockupWalkKind.Text"/> shows,
/// empty for the placeholder, or the characters before a <see cref="MockupWalkKind.Caret"/>.
/// </summary>
internal readonly struct MockupWalkLayer(string id, MockupWalkKind kind, string text)
{
	public string Id { get; } = id;

	public MockupWalkKind Kind { get; } = kind;

	public string Text { get; } = text;
}

/// <summary>
/// The strokes of the <c>handDrawn</c> look: the path data of a rough outline or line, which the renderer paints as it
/// paints a border. <see cref="MockupModule"/> gives one that draws with STM's port of roughjs.
/// </summary>
internal interface IMockupSketch
{
	/// <summary>The <c>d</c> of each path of a rough stroke along <paramref name="outline"/>.</summary>
	IReadOnlyList<string> Outline(MockupOutline outline);

	/// <summary>The <c>d</c> of each path of a rough stroke from one point to the other.</summary>
	IReadOnlyList<string> Line(double x1, double y1, double x2, double y2);
}
