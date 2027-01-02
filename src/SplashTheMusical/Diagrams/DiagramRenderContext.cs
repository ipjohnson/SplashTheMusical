using SplashTheMusical.Config;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams;

/// <summary>What a module's layout step and renderer get besides the document: the resolved config and the host's extension points.</summary>
public sealed class DiagramRenderContext
{
	private readonly IReadOnlyList<ILayoutEngine> _layoutEngines;
	private readonly ICollection<MermaidDiagnostic>? _diagnostics;

	/// <param name="cancellationToken">The token that stops the layout and the drawing. <see cref="ResourceLimits.RenderDeadline"/> starts here.</param>
	public DiagramRenderContext(
		MermaidConfig config,
		string svgId,
		ITextMeasurer textMeasurer,
		IIconProvider icons,
		IReadOnlyList<ILayoutEngine> layoutEngines,
		ResourceLimits limits,
		bool allowRemoteImages = false,
		ICollection<MermaidDiagnostic>? diagnostics = null,
		CancellationToken cancellationToken = default)
		: this(MermaidStyles.ForConfig(config ?? throw new ArgumentNullException(nameof(config))), svgId, textMeasurer, icons, layoutEngines, limits, allowRemoteImages, diagnostics, SplashTheMusical.Checkpoint.Start(limits, cancellationToken))
	{
	}

	internal DiagramRenderContext(
		MermaidStyles styles,
		string svgId,
		ITextMeasurer textMeasurer,
		IIconProvider icons,
		IReadOnlyList<ILayoutEngine> layoutEngines,
		ResourceLimits limits,
		bool allowRemoteImages,
		ICollection<MermaidDiagnostic>? diagnostics,
		Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(styles);
		ArgumentNullException.ThrowIfNull(svgId);
		ArgumentNullException.ThrowIfNull(textMeasurer);
		ArgumentNullException.ThrowIfNull(icons);
		ArgumentNullException.ThrowIfNull(layoutEngines);
		ArgumentNullException.ThrowIfNull(limits);
		Styles = styles;
		SvgId = svgId;
		TextMeasurer = textMeasurer;
		Icons = icons;
		_layoutEngines = layoutEngines;
		Limits = limits;
		AllowRemoteImages = allowRemoteImages;
		_diagnostics = diagnostics;
		Checkpoint = checkpoint;
		Now = limits.TimeProvider.GetUtcNow();
	}

	/// <inheritdoc cref="RenderOptions.Now"/>
	public DateTimeOffset Now { get; init; }

	/// <inheritdoc cref="MermaidOptions.AllowRemoteImages"/>
	public bool AllowRemoteImages { get; }

	/// <summary>The options of the look the diagram is drawn in. Default: <see cref="LookOptions.Default"/>.</summary>
	public LookOptions Look { get; init; } = LookOptions.Default;

	/// <summary>Adds a warning of the render to the caller's <see cref="RenderOptions.Diagnostics"/>, when it gave one.</summary>
	public void Report(MermaidDiagnostic diagnostic) => _diagnostics?.Add(diagnostic);

	/// <summary>
	/// What the render reads that does not depend on the diagram, for the diagram's type and config. A context made from
	/// a config alone holds styles whose key no render matches.
	/// </summary>
	public MermaidStyles Styles { get; }

	/// <summary>The config the diagram is drawn with: the defaults, the site config, the front matter and the directives.</summary>
	public MermaidConfig Config => Styles.Config;

	/// <summary>The <c>id</c> of the root <c>svg</c> element, which mermaid.js prefixes element ids with.</summary>
	public string SvgId { get; }

	public ITextMeasurer TextMeasurer { get; }

	public IIconProvider Icons { get; }

	public ResourceLimits Limits { get; }

	/// <summary>The token of the call. A module passes it to the <see cref="ILayoutEngine"/> it calls.</summary>
	public CancellationToken CancellationToken => Checkpoint.CancellationToken;

	/// <summary>The token and the deadline of the call.</summary>
	internal Checkpoint Checkpoint { get; }

	/// <summary>The engine the graph diagrams lay out <c>elk</c> and <c>elk.box</c> with, or null when the host gave none.</summary>
	internal IElkLayoutEngine? ElkEngine => _layoutEngines is LayoutEngines engines ? engines.Elk : null;

	/// <inheritdoc cref="MermaidOptions.DagreForElk"/>
	internal bool DagreForElk => _layoutEngines is LayoutEngines { DagreForElk: true };

	/// <summary>
	/// The buffers the call rented from its <see cref="MermaidBufferPool"/>, or <c>null</c> when it has none, such as for
	/// a context a host made. Nothing a layout returns may point into them.
	/// </summary>
	internal Rendering.RenderScratch? Scratch { get; init; }

	// The drawings of an animated render, in one object a still render does not allocate.
	private AnimationDrawings? _drawings;

	/// <summary>
	/// The animation the renderer draws in the stylesheet output, set after the layout, or <c>null</c> when it draws
	/// none, as in the attribute output.
	/// </summary>
	internal Animations.AnimationStylesheet? Animation
	{
		get => _drawings?.Animation;
		set
		{
			if (value is not null || _drawings is not null)
			{
				(_drawings ??= new()).Animation = value;
			}
		}
	}

	/// <summary>
	/// The rings, badges, counts and meters the state actions draw, which the renderer writes after each element, or
	/// <c>null</c> when the animation has none or is off.
	/// </summary>
	internal Animations.StateDrawing? States
	{
		get => _drawings?.States;
		set
		{
			if (value is not null || _drawings is not null)
			{
				(_drawings ??= new()).States = value;
			}
		}
	}

	/// <summary>
	/// The tokens, trails, streams and drawings of the travels, which the renderer writes after each link and after the
	/// nodes, or <c>null</c> when the output plays no animation or it has none.
	/// </summary>
	internal Animations.MessageDrawing? Messages
	{
		get => _drawings?.Messages;
		set
		{
			if (value is not null || _drawings is not null)
			{
				(_drawings ??= new()).Messages = value;
			}
		}
	}

	/// <summary>
	/// The ids of the elements a scale track of the played animation names, so a renderer that scales an element in
	/// several groups gives each group the element's whole extent, or <c>null</c> when the output plays no animation.
	/// </summary>
	internal IReadOnlySet<string>? Scaled
	{
		get => _drawings?.Scaled;
		set
		{
			if (value is not null || _drawings is not null)
			{
				(_drawings ??= new()).Scaled = value;
			}
		}
	}

	/// <summary>Whether a layout that calls dagre keeps each call's input for its <c>DagreInputs</c>, as the conformance tests ask.</summary>
	/// <summary>
	/// <see cref="RenderOptions.State"/>, which the mockup's layout reads. It is kept in the object of the drawings,
	/// which only a render that names a state then makes larger, so no other render allocates a byte more for it.
	/// </summary>
	internal string? State
	{
		get => (_drawings as StatedDrawings)?.State;
		init
		{
			if (value is not null)
			{
				_drawings = new StatedDrawings(value) { Played = _drawings?.Played };
			}
		}
	}

	/// <summary>
	/// <see cref="RenderOptions.CollapsedGroups"/>, which a flowchart's layout reads. It is kept in the object of the
	/// drawings, as <see cref="State"/> is, so no other render allocates a byte more for it. A render that names a
	/// state of a mockup keeps the state, since no diagram has both.
	/// </summary>
	internal IReadOnlyCollection<string>? CollapsedGroups
	{
		get => (_drawings as CollapsedDrawings)?.Groups;
		init
		{
			if (value is not null && _drawings is not StatedDrawings)
			{
				_drawings = new CollapsedDrawings(value) { Played = _drawings?.Played };
			}
		}
	}

	/// <summary>
	/// <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/>, <see cref="RenderOptions.LevelFilter"/> and
	/// <see cref="RenderOptions.OpenRows"/>, which the layout of a diagram drawn one level at a time reads. They are kept in the object of the drawings, as
	/// <see cref="State"/> is. A render that names a state or collapsed groups keeps those, since no diagram has both.
	/// </summary>
	internal Levels.LevelChoice? Level
	{
		get => (_drawings as FocusedDrawings)?.Choice;
		init
		{
			if (value is not null && _drawings is not (StatedDrawings or CollapsedDrawings))
			{
				_drawings = new FocusedDrawings(value) { Played = _drawings?.Played };
			}
		}
	}

	/// <summary><see cref="RenderOptions.Focus"/>, the trail of the level to draw.</summary>
	internal string? Focus => Level?.Focus;

	/// <summary>
	/// The animation the render plays, given before the layout to a module whose layout reads it, as
	/// <see cref="DiagramModuleBase.LaysOutPlayed"/> says, or <c>null</c>. It is kept in the object of the drawings.
	/// </summary>
	internal Animations.DiagramAnimation? Played
	{
		get => _drawings?.Played;
		init
		{
			if (value is not null)
			{
				(_drawings ??= new()).Played = value;
			}
		}
	}

	internal bool RecordDagreInputs { get; init; }

	/// <summary>
	/// Whether the frame <see cref="Mermaid"/> draws around the picture has the title, set before the layout. The module's
	/// layout then draws no title of its own and keeps no room for one.
	/// </summary>
	internal bool TitleInFrame { get; set; }

	/// <summary><paramref name="title"/>, the diagram's own title, or <c>null</c> when <see cref="TitleInFrame"/> says the frame has one in its place.</summary>
	internal string? OwnTitle(string? title) => TitleInFrame ? null : title;

	/// <summary>
	/// The seed of the mulberry32 generator that stands in for <c>Math.random</c>, which roughjs draws from in the
	/// <c>handDrawn</c> look when <c>handDrawnSeed</c> is 0. Default: 0, so a host's render draws the same each time.
	/// </summary>
	internal uint MathRandomSeed { get; init; }

	/// <summary>
	/// A check for the dagre port that checks <see cref="Checkpoint"/>, and holds the nodes of every dagre graph it
	/// serves, with the dummy and border nodes the port adds, to <see cref="ResourceLimits.MaxNodesAfterLayout"/>. A
	/// module's layout takes one for all the dagre graphs of the diagram.
	/// </summary>
	internal LayoutCheck LayoutCheck()
	{
		var checkpoint = Checkpoint;
		var limits = Limits;
		var nodes = 0L;
		return new LayoutCheck(
			checkpoint.IsActive ? () => checkpoint.Check() : null,
			count =>
			{
				nodes += count;
				ResourceGuard.NodesAfterLayout(nodes, limits);
			});
	}

	/// <summary>The engine that answers to the <c>layout</c> name, or <c>null</c> when none does.</summary>
	public ILayoutEngine? LayoutEngine(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		foreach (var engine in _layoutEngines)
		{
			if (engine.Name == name)
			{
				return engine;
			}
		}

		return null;
	}
}

/// <summary>What an animated render draws besides the diagram, which <see cref="DiagramRenderContext"/> holds apart.</summary>
internal class AnimationDrawings
{
	public Animations.AnimationStylesheet? Animation { get; set; }

	public Animations.StateDrawing? States { get; set; }

	public Animations.MessageDrawing? Messages { get; set; }

	public IReadOnlySet<string>? Scaled { get; set; }

	public Animations.DiagramAnimation? Played { get; set; }
}

/// <summary>The drawings of a render whose host names the collapsed groups, with their ids.</summary>
internal sealed class CollapsedDrawings(IReadOnlyCollection<string> groups) : AnimationDrawings
{
	public IReadOnlyCollection<string> Groups { get; } = groups;
}

/// <summary>The drawings of a render that names the level to draw, its page, its filter or its open rows.</summary>
internal sealed class FocusedDrawings(Levels.LevelChoice choice) : AnimationDrawings
{
	public Levels.LevelChoice Choice { get; } = choice;
}

/// <summary>The drawings of a render that names a state of a mockup, with the state's name.</summary>
internal sealed class StatedDrawings(string state) : AnimationDrawings
{
	public string State { get; } = state;
}
