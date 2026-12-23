using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The module of the diagram type <c>mockup</c>, STM's own type that docs/mockup.md designs. <see cref="Mermaid.CoreModules"/>
/// does not list it, so only a <see cref="Mermaid"/> that is given it, as <see cref="Mockup.Default"/> is, reads the keyword.
/// </summary>
internal sealed class MockupModule(MockupFiles files) : DiagramModule<MockupDocument, MockupLayout>
{
	internal static MockupModule Instance { get; } = new(MockupFiles.Own);

	/// <summary>The presets and libraries a parse reads its source with, unless its options give others.</summary>
	internal MockupFiles Files { get; } = files;

	public override string DiagramType => MockupDocument.Type;

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => MockupAnimation.Scope((MockupDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => MockupAnimation.Order(scope, from);

	/// <remarks>A screen with a value to type is walked, as a person fills it in, and any other is toured.</remarks>
	internal override string Auto(MermaidDocument document, AnimationScope scope) =>
		document is MockupDocument mockup && MockupWalk.Types(mockup) ? "walk" : "tour";

	internal override ScreenWalk? Walk(MermaidDocument document, AnimationScope scope, ResourceLimits limits) =>
		MockupWalk.Of((MockupDocument)document, scope, limits);

	/// <remarks>A box takes its paint from its computed style, which no track changes, so none has one here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => MockupAnimation.Place((MockupLayout)layout, element);

	/// <remarks>The layout draws the states the animation shows over each other.</remarks>
	internal override bool LaysOutPlayed => true;

	internal override IReadOnlyList<string>? States(MermaidDocument document) =>
		document is MockupDocument { States: { Count: > 0 } } mockup ? mockup.States.ConvertAll(static state => state.Name) : null;

	/// <remarks>The layers draw each state the animation shows, and the still only the state it ends in.</remarks>
	internal override bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation) =>
		document is MockupDocument { States: { Count: > 1 } } mockup && ScreenStateLowering.Shown(animation, MockupAnimation.Scope(mockup)).Shown.Count > 1;

	/// <remarks>Each box of a state takes the opacity of its state's frame, which a step's state fades.</remarks>
	internal override DiagramAnimation LowerPlayed(MermaidDocument document, DiagramAnimation lowered, AnimationStates? states) =>
		document is MockupDocument { States: { Count: > 1 } } mockup ? ScreenStateLowering.Lower(lowered, MockupAnimation.Scope(mockup), states?.Overlays) : lowered;

	/// <remarks>A set the host gives replaces the source's set of that name, and the tree is drawn again with it.</remarks>
	internal override MermaidDocument WithData(
		MermaidDocument document,
		IReadOnlyDictionary<string, string> data,
		ResourceLimits limits,
		Checkpoint checkpoint,
		Action<MermaidDiagnostic> report)
	{
		ArgumentNullException.ThrowIfNull(data);
		if (document is not MockupDocument mockup)
		{
			return document;
		}

		var names = new List<string>(data.Count);
		foreach (var (name, _) in data)
		{
			names.Add(name);
		}

		names.Sort(StringComparer.Ordinal);
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new MockupParseContext(0, limits, checkpoint, diagnostics);
		List<MockupDataSet>? sets = null;
		foreach (var name in names)
		{
			var index = mockup.Data.FindIndex(set => set.Name == name);
			if (index < 0)
			{
				string[] defined = [.. mockup.Data.ConvertAll(static set => set.Name)];
				report(MockupProblems.Warning(
					MockupProblems.UnknownSet,
					defined.Length == 0
						? $"The host gives the set '{name}', and the source has no 'data', so the set draws nothing."
						: $"The host gives the set '{name}', and the source has no set of that name, so it draws nothing. The sets are {MockupProblems.List(defined)}.",
					0,
					0));
				continue;
			}

			if (MockupParser.ReadGiven(name, data[name] ?? "", context) is { } given)
			{
				sets ??= [.. mockup.Data];
				sets[index] = given;
			}
		}

		if (diagnostics.Count > 0)
		{
			throw new MermaidParseException(diagnostics);
		}

		return sets is null ? document : MockupParser.Redraw(mockup, sets, context) ?? throw new MermaidParseException(diagnostics);
	}

	internal override string? SourceOf(MermaidDocument document) => (document as MockupDocument)?.Source;

	public override bool Detect(ReadOnlySpan<char> text) => MockupDocument.StartsWithType(text);

	protected override MockupDocument? AsDocument(MermaidDocument document) => document as MockupDocument;

	protected override MockupLayout? AsLayout(DiagramLayout layout) => layout as MockupLayout;

	public override MockupDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => Parse(source, context, Files);

	/// <summary>The document, with <paramref name="files"/> the presets and libraries its <c>preset</c> and <c>use</c> name.</summary>
	internal MockupDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context, MockupFiles files)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MockupParser.Parse(source, new MockupParseContext(context.BodyStart, context.Limits, context.Checkpoint, context.DiagnosticList) { Files = files });
	}

	public override void Write(MockupDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		MockupWriter.Write(document, output);
	}

	public override MockupLayout Layout(MockupDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var played = context.Played;
		IReadOnlySet<string>? shown = null;
		string? final = null;
		if (played is not null && context.State is null && document.States.Count > 0)
		{
			var (states, last) = ScreenStateLowering.Shown(played, MockupAnimation.Scope(document));
			var names = new HashSet<string>(StringComparer.Ordinal);
			foreach (var state in states)
			{
				names.Add(state.Name);
			}

			(shown, final) = (names, last?.Name);
		}

		foreach (var warning in document.Shadowed)
		{
			context.Report(warning);
		}

		var layout = MockupLayoutStep.Run(document, RenderContext(context, shown: shown, final: final));
		if (played is not null)
		{
			MockupAnimation.ReportHidden(layout, played, context.Report);
		}

		return layout;
	}

	public override void Render(MockupDocument document, MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var finalOnly = context.Animation is null && !svg.RecordsLayers;
		var marks = context.Animation is not null || context.States is not null || svg.RecordsLayers
			? new MockupMarks(svg, context.Animation, context.States, context.Played, all: !finalOnly)
			: null;
		MockupRenderer.Draw(layout, svg, RenderContext(context, sketch: true, marks, finalOnly: finalOnly));
	}

	/// <summary>
	/// The part of the core's context that the type's layout step and renderer read. The layout step reads the look's
	/// custom properties, and the renderer, with <paramref name="sketch"/>, the strokes of the <c>handDrawn</c> look.
	/// </summary>
	internal static MockupRenderContext RenderContext(
		DiagramRenderContext context,
		bool sketch = false,
		IMockupMarks? marks = null,
		IReadOnlySet<string>? shown = null,
		string? final = null,
		bool finalOnly = false) =>
		new(context.Checkpoint, context.TextMeasurer, context.SvgId, context.State, context.Config.ThemeVariables)
		{
			Icons = context.Icons,
			Limits = context.Limits,
			Report = context.Report,
			LookVariables = sketch ? null : MockupLook.Variables(context),
			Sketch = sketch ? MockupSketch.For(context) : null,
			Marks = marks,
			Shown = shown,
			Final = final,
			FinalOnly = finalOnly,
		};
}
