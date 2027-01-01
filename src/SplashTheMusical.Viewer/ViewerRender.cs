// RenderedSvg.States is experimental. swim compiles the unit without the project's NoWarn.
#pragma warning disable STM0001

using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Viewer;

/// <summary>
/// What a viewer asks of a drawing besides its source, which <see cref="ViewerRender.Draw"/> turns into a render. The
/// web viewer's attributes and the Flutter viewer's parameters are these, so both draw the same thing for the same
/// request.
/// </summary>
public sealed record ViewerRequest
{
	/// <summary>The state of a mockup to draw. <c>null</c> draws the first state of a mockup with states, or all of them with <see cref="AllStates"/>.</summary>
	public string? State { get; init; }

	/// <summary>Whether a mockup with states draws every state side by side, each with its name under it, as a render without <see cref="RenderOptions.State"/> does.</summary>
	public bool AllStates { get; init; }

	/// <summary>The ending of an animation with endings to play, as <see cref="AnimationOptions.Ending"/>. <c>null</c> plays its first.</summary>
	public string? Ending { get; init; }

	/// <summary>
	/// The look to draw in, as <see cref="RenderOptions.Look"/>, such as <c>stm</c> or <c>mermaid</c>. <c>null</c> keeps the
	/// look of the options.
	/// </summary>
	public string? Look { get; init; }

	/// <summary>
	/// Whether the viewer opens and closes groups. A flowchart with subgraphs is then drawn with the layout
	/// <see cref="ViewerRender.CollapsibleLayout"/> unless its source names a layout, so a group opens in place.
	/// </summary>
	public bool Collapsible { get; init; }

	/// <summary>The ids of the groups to draw closed, as <see cref="RenderOptions.CollapsedGroups"/>, when <see cref="Collapsible"/>. <c>null</c> closes the groups the source closes.</summary>
	public IReadOnlyCollection<string>? CollapsedGroups { get; init; }

	/// <summary>The level to draw of a diagram drawn one level at a time, as <see cref="RenderOptions.Focus"/>. <c>null</c> keeps the focus of the options.</summary>
	public string? Focus { get; init; }

	/// <summary>The page of the level's rows to draw, as <see cref="RenderOptions.LevelPage"/>. <c>null</c> keeps the page of the options.</summary>
	public int? LevelPage { get; init; }

	/// <summary>The filter of the level's switch to draw, as <see cref="RenderOptions.LevelFilter"/>. <c>null</c> keeps the filter of the options.</summary>
	public string? LevelFilter { get; init; }

	/// <summary>
	/// The ordered list of the rows open in place in a data document's outline, as <see cref="RenderOptions.OpenRows"/>.
	/// <c>null</c> keeps the list of the options, and without one opens the rows that fit. An empty list opens none.
	/// </summary>
	public IReadOnlyList<string>? OpenRows { get; init; }
}

/// <summary>What <see cref="ViewerRender.Draw"/> drew for a <see cref="ViewerRequest"/>.</summary>
public sealed class ViewerDrawing
{
	public ViewerDrawing(RenderedSvg rendered, IReadOnlyList<string> states, string? state, IReadOnlyList<DiagramGroup> groups, DiagramLevel? level, RenderOptions options)
	{
		Rendered = rendered;
		States = states;
		State = state;
		Groups = groups;
		Level = level;
		Options = options;
	}

	/// <summary>
	/// The options the render was drawn with: the viewer's own with the request's members on them, the first state of a
	/// mockup included. A second render with them, such as the Flutter viewer's <see cref="CollapseLayers.Render"/>,
	/// draws the same diagram.
	/// </summary>
	public RenderOptions Options { get; }

	/// <summary>The render, in the output of the options given.</summary>
	public RenderedSvg Rendered { get; }

	/// <summary>The names of a mockup's states, and empty for every other diagram.</summary>
	public IReadOnlyList<string> States { get; }

	/// <summary>The state drawn, or <c>null</c> when the drawing shows every state or the diagram has none.</summary>
	public string? State { get; }

	/// <summary>
	/// The groups a viewer opens and closes, each with whether this drawing shows it closed, which
	/// <see cref="CollapseState.FromGroups"/> takes. Empty unless the request is collapsible and the diagram is a
	/// flowchart with subgraphs.
	/// </summary>
	public IReadOnlyList<DiagramGroup> Groups { get; }

	/// <summary>
	/// The level drawn of a diagram drawn one level at a time, as <see cref="Mermaid.Level"/> gives it, which
	/// <see cref="DrillState"/> takes. <c>null</c> for a diagram of another type.
	/// </summary>
	public DiagramLevel? Level { get; }
}

/// <summary>Draws a diagram as a viewer shows it, so the web viewer and the Flutter viewer follow the same rules.</summary>
public static class ViewerRender
{
	/// <summary>The layout a collapsible flowchart is drawn with unless its source names one.</summary>
	public const string CollapsibleLayout = "dread.levels";

	/// <summary>
	/// Draws the document of <paramref name="source"/> for the request. <paramref name="options"/> are the viewer's
	/// own, such as its output and whether an animation plays on load, and the request's members go on top of them.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>A viewer flips between a mockup's states, so a mockup with states and no animation is drawn in its first
	/// state unless the request names one or asks for all of them. An animation moves through the states itself, so an
	/// animated mockup is given no state.</item>
	/// <item>Only a flowchart with subgraphs has groups, so no other diagram changes its layout for a collapsible
	/// request. The layout joins a site config the options already hold, unless that config names a layout.</item>
	/// </list>
	/// </remarks>
	public static ViewerDrawing Draw(Mermaid mermaid, string source, MermaidDocument document, ViewerRequest request, RenderOptions? options)
	{
		var collapsible = request.Collapsible && document is FlowchartDocument flowchart && flowchart.Subgraphs.Count > 0;
		var drawn = Options(options ?? new RenderOptions(), request, collapsible);
		var rendered = mermaid.Render(document, drawn);
		var state = request.State;
		if (state is null && !request.AllStates && rendered.States.Count > 0 && !rendered.IsAnimated)
		{
			state = rendered.States[0];
			drawn = drawn with { State = state };
			rendered = mermaid.Render(document, drawn);
		}

		IReadOnlyList<DiagramGroup> groups = collapsible ? mermaid.Groups(source, drawn) : new List<DiagramGroup>();

		// The render reported the level's warnings.
		var level = mermaid.Level(document, drawn with { Diagnostics = null });
		return new ViewerDrawing(rendered, rendered.States, state, groups, level, drawn);
	}

	private static RenderOptions Options(RenderOptions options, ViewerRequest request, bool collapsible)
	{
		var drawn = options;
		if (request.State is not null)
		{
			drawn = drawn with { State = request.State };
		}

		if (request.Ending is not null)
		{
			drawn = drawn with { Animation = (drawn.Animation ?? AnimationOptions.Default) with { Ending = request.Ending } };
		}

		if (request.Look is not null)
		{
			drawn = drawn with { Look = request.Look };
		}

		if (request.Focus is not null)
		{
			drawn = drawn with { Focus = request.Focus };
		}

		if (request.LevelPage is not null)
		{
			drawn = drawn with { LevelPage = request.LevelPage };
		}

		if (request.LevelFilter is not null)
		{
			drawn = drawn with { LevelFilter = request.LevelFilter };
		}

		if (request.OpenRows is not null)
		{
			drawn = drawn with { OpenRows = request.OpenRows };
		}

		if (collapsible)
		{
			// The layout goes under a site config the host gave, unless that config names a layout or is not a mapping.
			var site = drawn.SiteConfig;
			if (site is null || (site.Kind == MermaidValueKind.Mapping && site["layout"] is null))
			{
				var config = new OrderedDictionary<string, MermaidValue>();
				if (site is not null)
				{
					foreach (var entry in site.Entries)
					{
						config[entry.Key] = entry.Value;
					}
				}

				config["layout"] = MermaidValue.FromString(CollapsibleLayout);
				drawn = drawn with { SiteConfig = MermaidValue.FromEntries(config) };
			}

			if (request.CollapsedGroups is not null)
			{
				drawn = drawn with { CollapsedGroups = request.CollapsedGroups };
			}
		}

		return drawn;
	}
}
