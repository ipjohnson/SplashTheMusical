using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Animations;

/// <summary>An element a target can name, with what a step label and a caption read from it.</summary>
/// <param name="SourceId">The id the source gives it, or <c>null</c> when a target cannot name it by an id.</param>
/// <param name="From">The source id of an edge's or message's first end.</param>
/// <param name="To">The source id of an edge's or message's last end.</param>
internal sealed record ScopeElement(
	AnimationElement Element,
	string? SourceId,
	string Label,
	string? From,
	string? To,
	IReadOnlyList<string> Classes)
{
	/// <summary>
	/// The id of the message a note or an activation comes with in the natural order, the last one before it, or
	/// <c>null</c> when no message comes before it.
	/// </summary>
	public string? With { get; init; }

	/// <summary>
	/// The unit direction a highlight's breath moves the element out along instead of scaling it, as a pie's slice pulls
	/// out from the centre and a quadrant chart's point towards the top right corner, or <c>null</c> for a breath that
	/// scales.
	/// </summary>
	public (double X, double Y)? Pull { get; init; }

	/// <summary>
	/// Whether every action shows the element by moving it along <see cref="Pull"/> and lights no role on it, as on a pie's
	/// slice, whose ring around its bounding box would cross the rest of the chart: a <c>show</c> slides it in, a
	/// <c>highlight</c> pulses it out, and a <c>mark</c> pulls it out for its step.
	/// </summary>
	public bool PullOnly { get; init; }
}

/// <summary>
/// An element no target names that plays its leader's tracks, as a pie's legend entry plays its slice's: it fades with
/// the leader, and moves <see cref="AnimationFollowers.Nudge"/> towards the chart while the leader is moved out.
/// </summary>
internal sealed class ScopeFollower(AnimationElement element, ScopeElement leader, FollowerKind kind = FollowerKind.Fades)
{
	public FollowerKind Kind { get; } = kind;

	public AnimationElement Element { get; } = element;

	public ScopeElement Leader { get; } = leader;
}

/// <summary>Which tracks of its leader a <see cref="ScopeFollower"/> plays.</summary>
internal enum FollowerKind
{
	/// <summary>The leader's <c>opacity</c>, and its <c>translate</c> as a nudge.</summary>
	Fades,

	/// <summary>Every track, because it is a second drawing of the leader, as the name over a matrix's column is of the name before its row.</summary>
	Mirrors,

	/// <summary>Every track but <c>scale</c>, because it stands on a grid it may not leave, as a subgraph's bar and the outline of its cells in a matrix do.</summary>
	Stays,

	/// <summary>The leader's <c>opacity</c> and <c>translate</c>, and its <c>scale</c> as the width of a line, as <see cref="AnimationFollowers.OutlineWidth"/> gives it.</summary>
	Outlines,
}

/// <summary>
/// One hop of a route: the links from <see cref="From"/> to <see cref="To"/>, or, as a
/// <see cref="Reply"/>, the links from <see cref="To"/> to <see cref="From"/> travelled backwards.
/// </summary>
internal sealed class ScopeHop(ScopeElement from, ScopeElement to, IReadOnlyList<ScopeElement> links, bool reply, string? text)
{
	public ScopeElement From { get; } = from;

	public ScopeElement To { get; } = to;

	public IReadOnlyList<ScopeElement> Links { get; } = links;

	public bool Reply { get; } = reply;

	/// <summary>The <c>|text|</c> the hop's links have, or <c>null</c> when the hop names every link.</summary>
	public string? Text { get; } = text;

	/// <summary>
	/// The target that names the hop's links in its direction: the id of its one link when it runs forwards, or the hop
	/// with its ends' ids.
	/// </summary>
	public string Target => !Reply && Links is [var link] && (link.SourceId ?? (link.Element.Kind == AnimationElementKind.Message ? link.Element.Id : null)) is { } id
		? id
		: $"{From.SourceId}-->{To.SourceId}" + (Text is null ? "" : $" |{Text}|");
}

/// <summary>How a problem's message names the elements of a type.</summary>
internal class ScopeWords(string end, string link, string kinds)
{
	/// <summary>What a route's name names, such as <c>node</c>.</summary>
	public string End { get; } = end;

	/// <summary>What a hop names, such as <c>edge</c>.</summary>
	public string Link { get; } = link;

	/// <summary>Every kind a plain name names, such as <c>node, subgraph or edge</c>.</summary>
	public string Kinds { get; } = kinds;
}

/// <summary>
/// The words of a screen, a mockup, whose boxes a plain name names by id or text, with what a message and a step's label
/// read of a box apart from its <see cref="ScopeElement"/>, by its element id, so no other type's elements are larger.
/// </summary>
internal sealed class ScreenWords(IReadOnlyDictionary<string, string> where, IReadOnlyDictionary<string, string> captions)
	: ScopeWords("element", "link", "element")
{
	/// <summary>
	/// How a message points at each box the source gives no id, such as <c>the button at line 12</c>. A box that is not in it
	/// has its source's own id.
	/// </summary>
	public IReadOnlyDictionary<string, string> Where { get; } = where;

	/// <summary>The text a step's label takes from a box whose label is blank, such as the first text inside it.</summary>
	public IReadOnlyDictionary<string, string> Captions { get; } = captions;
}

/// <summary>
/// A state of a screen with several: its name, the element of its canvas's own drawing, which a step's <c>state</c>
/// fades in, and the scope a step in the state finds its targets in.
/// </summary>
internal sealed class ScreenState(string name, ScopeElement frame, AnimationScope scope)
{
	public string Name { get; } = name;

	public ScopeElement Frame { get; } = frame;

	public AnimationScope Scope { get; } = scope;
}

/// <summary>
/// What <see cref="AnimationScope.Screens"/> builds a <see cref="ScreenState"/> from: the boxes the state draws, each with
/// the id a target names it by as its <see cref="ScopeElement.SourceId"/>.
/// </summary>
internal sealed class ScreenStateDraft(string name, ScopeElement frame, IReadOnlyList<ScopeElement> elements)
{
	public string Name { get; } = name;

	public ScopeElement Frame { get; } = frame;

	public IReadOnlyList<ScopeElement> Elements { get; } = elements;
}

/// <summary>What a control of a screen is to a walk.</summary>
internal enum ScreenControlKind
{
	/// <summary>An input that takes text, such as <c>text</c>, <c>email</c> or <c>password</c>.</summary>
	Field,

	/// <summary>A textarea.</summary>
	Area,

	/// <summary>A checkbox or a radio.</summary>
	Toggle,

	Select,

	Button,

	/// <summary>An <c>a</c>.</summary>
	Link,
}

/// <summary>
/// A control of a screen, which a walk can visit, in the order of the Tab key: its box, what it is, the text a field
/// types or a select shows, <c>on</c> for a checked toggle, or <c>null</c> without one, and where its box is drawn.
/// </summary>
internal sealed class ScreenControl(ScopeElement element, ScreenControlKind kind, string? value, int state, double x, double y, double width,
	int words)
{
	public ScopeElement Element { get; } = element;

	public ScreenControlKind Kind { get; } = kind;

	public string? Value { get; } = value;

	/// <summary>The index of the state of <c>states</c> it is drawn in, or 0 for a screen without states.</summary>
	public int State { get; } = state;

	/// <summary>The x of its box's centre, in the canvas's coordinates.</summary>
	public double X { get; } = x;

	/// <summary>The y of its box's centre.</summary>
	public double Y { get; } = y;

	/// <summary>The width of its box, which Fitts's law reads.</summary>
	public double Width { get; } = width;

	/// <summary>The words of the text drawn before it in its state, in document order.</summary>
	public int Words { get; } = words;

	/// <summary>Whether it types dots, as a <c>password</c> does.</summary>
	public bool Password { get; init; }

	/// <summary>Whether it has the class <c>primary</c>, which a walk presses last.</summary>
	public bool Primary { get; init; }

	/// <summary>Whether it has the class <c>disabled</c>, which the Tab key and a walk pass by.</summary>
	public bool Disabled { get; init; }

	/// <summary>Whether a field or a select shows a placeholder while it holds no value.</summary>
	public bool Placeholder { get; init; }
}

/// <summary>
/// The controls of a screen a walk visits, in the order of the Tab key in each state, from a layout of the screen in
/// STM's default text measure, and the canvas's bottom right corner, where the pointer comes in.
/// </summary>
internal sealed class ScreenWalk(IReadOnlyList<ScreenControl> controls, double cornerX, double cornerY)
{
	public IReadOnlyList<ScreenControl> Controls { get; } = controls;

	public double CornerX { get; } = cornerX;

	public double CornerY { get; } = cornerY;

	/// <summary>The place of <paramref name="control"/> in <see cref="Controls"/>, or -1.</summary>
	public int IndexOf(ScreenControl control)
	{
		for (var i = 0; i < Controls.Count; i++)
		{
			if (Controls[i] == control)
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>The control of <paramref name="element"/>, or <c>null</c> for an element that is no control.</summary>
	public ScreenControl? Of(AnimationElement element)
	{
		foreach (var control in Controls)
		{
			if (control.Element.Element == element)
			{
				return control;
			}
		}

		return null;
	}
}

/// <summary>A child of a tree's node, with the edge that joins them, or <c>null</c> where the tree draws none.</summary>
internal sealed class ScopeBranch(ScopeElement? link, ScopeElement child)
{
	public ScopeElement? Link { get; } = link;

	public ScopeElement Child { get; } = child;
}

/// <summary>A kanban board as its document gives it: its columns in order, and each column's cards in order.</summary>
internal sealed class AnimationBoard(IReadOnlyList<ScopeElement> columns, IReadOnlyDictionary<string, IReadOnlyList<ScopeElement>> cards)
{
	public IReadOnlyList<ScopeElement> Columns { get; } = columns;

	public IReadOnlyDictionary<string, IReadOnlyList<ScopeElement>> Cards { get; } = cards;

	/// <summary>The id of the column a card stands in at the start, or <c>null</c> for an element that is no card.</summary>
	public string? ColumnOf(string cardId)
	{
		foreach (var (column, cards) in Cards)
		{
			foreach (var card in cards)
			{
				if (card.Element.Id == cardId)
				{
					return column;
				}
			}
		}

		return null;
	}
}

/// <summary>A route's hops, in order, and the <c>"text"</c> written at its end, or <c>null</c>.</summary>
internal sealed class ScopeRoute(IReadOnlyList<ScopeHop> hops, string? text)
{
	public IReadOnlyList<ScopeHop> Hops { get; } = hops;

	public string? Text { get; } = text;

	public ScopeElement First => Hops[0].From;

	public ScopeElement Last => Hops[^1].To;
}

/// <summary>
/// The elements of one diagram that an animation's targets name: a source id or a label, <c>class:&lt;name&gt;</c>,
/// <c>nodes</c>, <c>edges</c>, <c>msg:&lt;n&gt;</c> and routes such as <c>A -&gt; B -&gt; C</c>.
/// </summary>
internal sealed class AnimationScope
{
	private readonly List<ScopeElement> _elements = [];
	private readonly Dictionary<string, ScopeElement> _bySourceId = new(StringComparer.Ordinal);

	// A state diagram's start and end states, which a route names [*], and the composite state each is in.
	private readonly List<ScopeElement> _starts = [];
	private readonly List<ScopeElement> _ends = [];
	private readonly Dictionary<string, string> _pseudoParent = new(StringComparer.Ordinal);

	// The elements a numbered target such as task:3 names, by its prefix, in order.
	private readonly Dictionary<string, List<ScopeElement>> _prefixed = new(StringComparer.Ordinal);
	private string? _endWord;
	private string? _hint;

	// The links a number names, in order: a C4 dynamic diagram's relations.
	private readonly List<ScopeElement> _numbered = [];

	// The nodes that land one after another, in order: a git graph's commits.
	private readonly List<ScopeElement> _landing = [];
	private ScopeWords? _words;

	// The name of the state of a screen this scope finds a step's targets in, and the ids it finds only when a target
	// names them exactly, which are another state's boxes and each state's frame.
	private string? _stateName;
	private HashSet<string>? _exact;
	private int _messages;
	private int _notes;
	private int _activations;

	/// <summary>The name a route gives a state diagram's start or end state.</summary>
	public const string StartOrEnd = StateRef.StartOrEnd;

	/// <param name="typeName">The diagram's name in a problem's message, such as <c>flowchart</c>.</param>
	/// <param name="animated">Whether the type has animation targets at all.</param>
	public AnimationScope(string typeName, bool animated = true)
	{
		TypeName = typeName;
		Animated = animated;
	}

	public string TypeName { get; }

	public bool Animated { get; }

	/// <summary>The front matter's <c>title</c>, which captions a <c>flow</c> of every link, or <c>null</c>.</summary>
	public string? Title { get; set; }

	/// <summary>Whether the diagram is a sequence diagram, whose natural order is its messages in source order.</summary>
	public bool Sequence { get; private init; }

	/// <summary>
	/// Whether the diagram is a screen of boxes inside boxes, a mockup: a plain name is an element's id or its text, a
	/// <c>tour</c> focuses each box of the canvas in turn, a <c>show</c> or a <c>hide</c> takes what its box holds, and a
	/// step without a duration takes the time to read what it lights.
	/// </summary>
	public bool Screen => _words is ScreenWords;

	/// <summary>Where a message points at <paramref name="element"/> of a screen the source gives no id, or <c>null</c>.</summary>
	public string? WhereOf(ScopeElement element) =>
		_words is ScreenWords screen && screen.Where.TryGetValue(element.Element.Id, out var where) ? where : null;

	/// <summary>The text a step's label takes from <paramref name="element"/> when its label is blank, or <c>null</c>.</summary>
	public string? CaptionOf(ScopeElement element) =>
		_words is ScreenWords screen && screen.Captions.TryGetValue(element.Element.Id, out var caption) ? caption : null;

	/// <summary>
	/// The states of a screen with several, in the order of its <c>states</c>, the default first, or none. Then
	/// <see cref="Elements"/> holds every state's boxes and frames, and a step finds its targets in its state's scope.
	/// </summary>
	public IReadOnlyList<ScreenState> States { get; private set; } = [];

	/// <summary>The state with the frame of <paramref name="element"/>, or <c>null</c>.</summary>
	public ScreenState? StateOfFrame(AnimationElement element)
	{
		foreach (var state in States)
		{
			if (state.Frame.Element == element)
			{
				return state;
			}
		}

		return null;
	}

	/// <summary>
	/// The levels of a tree drawn one level at a time, which a step's <c>drill</c> walks and a target names by their
	/// animation ids, or <c>null</c> for a type that draws no levels.
	/// </summary>
	public LevelDrill? Drill { get; private init; }

	/// <summary>Whether the diagram is a state diagram, whose links are transitions that <c>run</c> and <c>try</c> follow.</summary>
	public bool StateMachine { get; private init; }

	/// <summary>
	/// Whether the diagram's nodes land one after another, as a git graph's commits do: a <c>play</c> of one draws the
	/// links into it and then shows it, a <c>note</c> brackets a span of them, and <c>commit:&lt;n&gt;</c> and
	/// <c>&lt;first&gt;..&lt;last&gt;</c> name them in order.
	/// </summary>
	public bool Lands { get; private init; }

	/// <summary>Whether a number names each link, as a C4 dynamic diagram's relations, so <c>walk</c> draws them in turn.</summary>
	public bool NumbersLinks => _numbered.Count > 0;

	/// <summary>Whether the diagram's links are drawn as the cells of a matrix, which have no line for a dot or dashes to run along.</summary>
	public bool LinksAreCells { get; set; }

	/// <summary>Whether the elements arrive one after another, as a timeline's periods and a journey's tasks, so <c>walk</c> shows each in turn.</summary>
	public bool Arrives { get; private init; }

	/// <summary>The prefix of a landing node's number, such as <c>commit:3</c>.</summary>
	public const string CommitPrefix = "commit:";

	/// <summary>The ids of each group's members, such as a composite state's states and regions, for the natural order.</summary>
	public IReadOnlyDictionary<string, IReadOnlyList<string>> Children { get; private init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

	/// <summary>
	/// A link from each composite state to each of its concurrent regions and to its own start state, and from each region
	/// to its start state, which the natural order follows as transitions, so a composite comes when a transition enters
	/// it and its start state after it. No target names them.
	/// </summary>
	public IReadOnlyList<ScopeElement> Entries { get; private init; } = [];

	/// <summary>A gantt chart's plan, whose playhead <c>sweep</c> moves, or <c>null</c> for another type.</summary>
	public AnimationPlan? Plan { get; private init; }

	/// <summary>
	/// Whether a <c>note</c> brackets its span under the diagram, as a timeline's periods, a journey's tasks and a
	/// left-to-right git graph's commits run across it.
	/// </summary>
	public bool NotesBelow { get; private init; }

	/// <summary>The elements the highlight <c>lowest</c> picks, such as a journey's lowest-scored tasks, or none.</summary>
	public IReadOnlyList<ScopeElement> Lowest { get; private init; } = [];

	/// <summary>The elements the highlight <c>biggest</c> picks, or none.</summary>
	public IReadOnlyList<ScopeElement> Biggest { get; private init; } = [];

	/// <summary>
	/// The children of each node of a tree, a mindmap's or a tree view's, by the node's element id, which <c>expand</c>
	/// reveals and a <c>focus</c> lights with the node. Empty for another type.
	/// </summary>
	public IReadOnlyDictionary<string, IReadOnlyList<ScopeBranch>> Branches { get; private init; } = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);

	/// <summary>A kanban board, whose cards <c>move</c> moves, or <c>null</c> for another type.</summary>
	public AnimationBoard? Board { get; private init; }

	/// <summary>
	/// The nodes below <paramref name="node"/> in a tree, and the edges to them, by depth: the first list its children,
	/// the next their children. A node of <paramref name="stop"/> is in its level, and its children are not.
	/// </summary>
	public List<List<ScopeElement>> Levels(ScopeElement node, IReadOnlySet<string>? stop = null)
	{
		var levels = new List<List<ScopeElement>>();
		var current = new List<ScopeElement> { node };
		var seen = new HashSet<string>(StringComparer.Ordinal) { node.Element.Id };
		while (true)
		{
			var next = new List<ScopeElement>();
			foreach (var parent in current)
			{
				if ((parent != node && stop is not null && stop.Contains(parent.Element.Id)) || !Branches.TryGetValue(parent.Element.Id, out var branches))
				{
					continue;
				}

				foreach (var branch in branches)
				{
					if (seen.Add(branch.Child.Element.Id))
					{
						next.Add(branch.Child);
						if (branch.Link is { } link)
						{
							next.Add(link);
						}
					}
				}
			}

			if (next.Count == 0)
			{
				return levels;
			}

			levels.Add(next);
			current = next.FindAll(e => e.Element.Kind == AnimationElementKind.Node);
		}
	}

	/// <summary>
	/// The elements a focus lights the region of, such as a Venn diagram's overlaps, whose own drawing has no fill: while a
	/// focus lights one and dims other elements, a <see cref="StateOverlayKind.Region"/> overlay fills its region.
	/// </summary>
	public IReadOnlyList<ScopeElement> Regions { get; private init; } = [];

	/// <summary>The elements that play another element's tracks, such as a pie's legend entries, in the order they are drawn.</summary>
	public IReadOnlyList<ScopeFollower> Followers { get; private set; } = [];

	/// <summary>Adds <paramref name="followers"/> after the scope's own <see cref="Followers"/>.</summary>
	public void Follow(IReadOnlyList<ScopeFollower> followers)
	{
		if (followers.Count > 0)
		{
			Followers = [.. Followers, .. followers];
		}
	}

	/// <summary>
	/// The layers a module draws only for an animation whose tracks name them, such as a mockup's pointer and the focus
	/// ring of each control. A target names one by its exact id alone, and no part, order, focus or suggestion of the
	/// scope holds one.
	/// </summary>
	public IReadOnlyList<ScopeElement> Layers { get; private set; } = [];

	private Dictionary<string, ScopeElement>? _layers;

	/// <summary>Gives the scope, and the scope of each of its states, <paramref name="layers"/> as its <see cref="Layers"/>.</summary>
	public AnimationScope WithLayers(IReadOnlyList<ScopeElement> layers)
	{
		ArgumentNullException.ThrowIfNull(layers);
		var byId = new Dictionary<string, ScopeElement>(layers.Count, StringComparer.Ordinal);
		foreach (var layer in layers)
		{
			byId.TryAdd(layer.Element.Id, layer);
		}

		Layers = layers;
		_layers = byId;
		foreach (var state in States)
		{
			state.Scope.Layers = layers;
			state.Scope._layers = byId;
		}

		return this;
	}

	/// <summary>The layer of <see cref="Layers"/> with the id, or <c>null</c>.</summary>
	public ScopeElement? Layer(string id) => _layers is not null && _layers.TryGetValue(id, out var layer) ? layer : null;

	/// <summary>The value each bar of an XY chart shows, by its element's id, which <c>set</c> grows it from, or none.</summary>
	public IReadOnlyDictionary<string, double> Values { get; private init; } = new Dictionary<string, double>(StringComparer.Ordinal);

	public IReadOnlyList<ScopeElement> Elements => _elements;

	/// <summary>The source ids a target can name, for a suggestion.</summary>
	public IEnumerable<string> SourceIds => new List<string>(_bySourceId.Keys);

	/// <summary>The class names some element has, for a suggestion.</summary>
	public IReadOnlyList<string> ClassNames
	{
		get
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var names = new List<string>();
			foreach (var element in _elements)
			{
				foreach (var name in element.Classes)
				{
					if (seen.Add(name))
					{
						names.Add(name);
					}
				}
			}

			return names;
		}
	}

	/// <summary>The scope of a type that has no animation targets yet.</summary>
	public static AnimationScope None(string diagramType) => new(diagramType, animated: false);

	public static AnimationScope Of(FlowchartDocument document)
	{
		var scope = new AnimationScope("flowchart");
		foreach (var node in document.Nodes)
		{
			scope.Add(new ScopeElement(new AnimationElement(node.Id, AnimationElementKind.Node), node.Id, node.Label, null, null, node.Classes));
		}

		foreach (var subgraph in document.Subgraphs)
		{
			scope.Add(new ScopeElement(new AnimationElement(subgraph.Id, AnimationElementKind.Group), subgraph.Id, subgraph.Title, null, null, subgraph.Classes));
		}

		foreach (var edge in document.Edges)
		{
			scope.Add(new ScopeElement(
				new AnimationElement(edge.Id, AnimationElementKind.Edge),
				edge.IsUserDefinedId ? edge.Id : null,
				edge.Label,
				edge.Start,
				edge.End,
				edge.Classes));
		}

		if (FlowchartAnnotations.AsksForMatrix(document) is not null)
		{
			scope.LinksAreCells = true;
			scope.Followers = FlowchartMatrixAnimation.Followers(scope.Elements);
		}

		return scope;
	}

	/// <summary>
	/// The classes, by their names, and the lollipops' interfaces, by their labels, as nodes, the namespaces as groups and
	/// the relations as edges, each from the class written first to the one written second. A relation's label is its
	/// text. Notes are no target, so they and their links are visible from the start.
	/// </summary>
	public static AnimationScope Of(ClassData data)
	{
		var scope = new AnimationScope("class diagram");
		foreach (var node in data.Classes.Values)
		{
			scope.Add(new ScopeElement(new AnimationElement(node.Id, AnimationElementKind.Node), node.Id, node.Label, null, null, Words(node.CssClasses)));
		}

		foreach (var face in data.Interfaces)
		{
			scope.Add(new ScopeElement(new AnimationElement(face.Id, AnimationElementKind.Node), face.Id, face.Label, null, null, []));
		}

		foreach (var space in data.Namespaces.Values)
		{
			scope.Add(new ScopeElement(new AnimationElement(space.Id, AnimationElementKind.Group), space.Id, space.Label, null, null, []));
		}

		var count = 0;
		foreach (var relation in data.Relations)
		{
			count++;
			var id = ClassLayoutStep.RelationId(relation, count);
			scope.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Edge), null, relation.Title ?? "", relation.Id1, relation.Id2, []));
		}

		return scope;
	}

	/// <summary>
	/// The entities, by their names, as nodes, the subgraphs as groups and the relationships as edges, each from the
	/// entity written first. A relationship's label is its role. An entity is drawn by the id <c>ErDB</c> gives it.
	/// </summary>
	public static AnimationScope Of(ErDb db)
	{
		var scope = new AnimationScope("ER diagram");
		foreach (var entity in db.Entities)
		{
			if (!db.IsSubgraph(entity.Name))
			{
				var label = entity.Alias.Length > 0 ? entity.Alias : entity.Name;
				scope.Add(new ScopeElement(new AnimationElement(entity.Id, AnimationElementKind.Node), entity.Name, label, null, null, Words(entity.CssClasses)));
			}
		}

		foreach (var subgraph in db.Subgraphs)
		{
			scope.Add(new ScopeElement(new AnimationElement(subgraph.Id, AnimationElementKind.Group), subgraph.Id, subgraph.Title, null, null, subgraph.Classes));
		}

		for (var i = 0; i < db.Relationships.Count; i++)
		{
			var relationship = db.Relationships[i];
			var source = relationship.Source;
			scope.Add(new ScopeElement(new AnimationElement(ErData.EdgeId(relationship, i), AnimationElementKind.Edge), null, source.Role, source.EntityA, source.EntityB, []));
		}

		return scope;
	}

	/// <summary>
	/// The requirements and then the elements, by their names, as nodes, and the relationships as edges, each from its
	/// source to its target. A relationship's label is its type, such as <c>satisfies</c>.
	/// </summary>
	public static AnimationScope Of(RequirementDb db)
	{
		var scope = new AnimationScope("requirement diagram");
		foreach (var nodes in (List<RequirementDbNode>[])[db.Requirements, db.Elements])
		{
			foreach (var node in nodes)
			{
				scope.Add(new ScopeElement(new AnimationElement(node.Name, AnimationElementKind.Node), node.Name, node.Name, null, null, node.Classes));
			}
		}

		for (var i = 0; i < db.Relationships.Count; i++)
		{
			var relationship = db.Relationships[i];
			scope.Add(new ScopeElement(
				new AnimationElement(RequirementData.EdgeId(relationship, i), AnimationElementKind.Edge),
				null,
				RequirementData.RelationshipName(relationship.Type),
				relationship.Source,
				relationship.Target,
				[]));
		}

		return scope;
	}

	private static string[] Words(string classes) => classes.Split(' ', StringSplitOptions.RemoveEmptyEntries);

	/// <summary>
	/// The participants in the order they first appear, declared or not, the messages in source order, each
	/// <c>msg:&lt;n&gt;</c> from 1, the notes in source order, each <c>note:&lt;n&gt;</c>, and the activations the
	/// diagram draws in the order they start, each <c>activation:&lt;n&gt;</c>.
	/// </summary>
	/// <remarks>
	/// The followers are what the enhanced layout draws of a participant, a message or a note outside its own shape, such as
	/// a message's time and its wait. Only an element that may have some is a leader, and mermaid.js's layout draws none of them.
	/// </remarks>
	public static AnimationScope Of(SequenceDocument document)
	{
		var scope = new AnimationScope("sequence diagram") { Sequence = true };
		var participants = new List<ScopeElement>();
		var messages = new List<ScopeElement>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		Walk(document.Statements);
		foreach (var participant in participants)
		{
			scope.Add(participant);
		}

		foreach (var message in messages)
		{
			scope.Add(message);
		}

		var labels = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var participant in participants)
		{
			labels.Add(participant.Element.Id, participant.Label);
		}

		var db = SequenceDb.From(document);
		var notes = 0;
		var signals = 0;
		var followed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (actor, annotations) in db.ActorAnnotations)
		{
			if (annotations.Count > 0)
			{
				followed.Add(actor);
			}
		}

		foreach (var message in db.Messages)
		{
			if (message.Type == SequenceLineType.Note)
			{
				var id = SequenceRenderer.NoteId(notes++);
				Follow(message, id);
				scope.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Note), null, message.Text, null, null, []) { With = After(signals) });
			}
			else if (SequenceLayoutStep.IsSignal(message.Type))
			{
				Follow(message, SequenceRenderer.MessageId(signals++));
			}
		}

		var activations = SequenceAnimation.Activations(db, out var unended);
		foreach (var activation in unended)
		{
			followed.Add(SequenceAnimation.Owner(activation));
		}

		var followers = new List<ScopeFollower>(followed.Count);
		foreach (var element in scope.Elements)
		{
			if (followed.Contains(element.Element.Id))
			{
				followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.TextsId(element.Element.Id), AnimationElementKind.Node), element));
			}
		}

		scope.Followers = followers;
		for (var i = 0; i < activations.Count; i++)
		{
			var actor = activations[i].Actor;
			var id = SequenceRenderer.ActivationId(i);
			scope.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Activation), null, labels.GetValueOrDefault(actor, actor), null, null, []) { With = After(activations[i].With) });
		}

		return scope;

		static string? After(int messages) => messages == 0 ? null : SequenceRenderer.MessageId(messages - 1);

		void Follow(SequenceDbMessage message, string id)
		{
			if (message.Annotations.Count > 0)
			{
				followed.Add(id);
			}
		}

		void Walk(List<SequenceStatement> statements)
		{
			foreach (var statement in statements)
			{
				switch (statement)
				{
					case SequenceParticipant participant:
						Participant(participant.Id, participant.Description);
						break;
					case SequenceMessage message:
						Participant(message.From, null);
						Participant(message.To, null);
						var id = "msg:" + (messages.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
						messages.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Message), null, message.Text, message.From, message.To, []));
						break;
					case SequenceNote note:
						Participant(note.Actor, null);
						if (note.SecondActor is not null)
						{
							Participant(note.SecondActor, null);
						}

						break;
					case SequenceActivation activation:
						Participant(activation.Id, null);
						break;
					case SequenceBox box:
						Walk(box.Statements);
						break;
					case SequenceBlock block:
						Walk(block.Statements);
						foreach (var section in block.Sections)
						{
							Walk(section.Statements);
						}

						break;
				}
			}
		}

		void Participant(string id, string? description)
		{
			if (seen.Add(id))
			{
				participants.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Participant), id, description ?? id, null, null, []));
			}
		}
	}

	/// <summary>
	/// The scope of a diagram whose natural order is its messages, as another module than the sequence diagram's builds
	/// it: its participants, its messages, each <c>msg:&lt;n&gt;</c> from 1, and its activations, in document order.
	/// </summary>
	public static AnimationScope Messages(string typeName, IEnumerable<ScopeElement> elements)
	{
		var scope = new AnimationScope(typeName) { Sequence = true };
		foreach (var element in elements)
		{
			scope.Add(element);
		}

		return scope;
	}

	/// <summary>
	/// The scope of a diagram without links whose elements are also named by number, such as a gantt chart's tasks as
	/// <c>task:&lt;n&gt;</c>: each element in document order, and the <c>n</c>th of a prefix the <c>n</c>th element
	/// given with it, from 1.
	/// </summary>
	/// <param name="endWord">What a message calls an element a route or a label names, such as <c>task</c>.</param>
	/// <param name="hint">What a message says to write for a name that names nothing.</param>
	/// <param name="elements">Each element, with the prefix that numbers it, such as <c>task:</c>.</param>
	/// <param name="arrives">Whether the elements arrive one after another, as <see cref="Arrives"/> says.</param>
	public static AnimationScope Numbered(
		string typeName,
		string endWord,
		string hint,
		IEnumerable<(string Prefix, ScopeElement Element)> elements,
		bool notesBelow = false,
		AnimationPlan? plan = null,
		IReadOnlyList<ScopeElement>? lowest = null,
		IReadOnlyList<ScopeElement>? biggest = null,
		IReadOnlyList<ScopeElement>? regions = null,
		IReadOnlyDictionary<string, double>? values = null,
		bool arrives = false,
		IReadOnlyList<ScopeFollower>? followers = null)
	{
		var scope = new AnimationScope(typeName)
		{
			Followers = followers ?? [],
			NotesBelow = notesBelow,
			Arrives = arrives,
			Plan = plan,
			Lowest = lowest ?? [],
			Biggest = biggest ?? [],
			Regions = regions ?? [],
			Values = values ?? new Dictionary<string, double>(StringComparer.Ordinal),
		};
		scope._endWord = endWord;
		scope._hint = hint;
		foreach (var (prefix, element) in elements)
		{
			scope.Add(element);
			if (!scope._prefixed.TryGetValue(prefix, out var list))
			{
				scope._prefixed[prefix] = list = [];
			}

			list.Add(element);
		}

		return scope;
	}

	/// <summary>
	/// The scope of a graph another module than the flowchart's and the state diagram's builds, such as a block,
	/// architecture or C4 diagram: its nodes, groups and edges in document order, and <paramref name="children"/>, the ids
	/// of each group's members, for the natural order.
	/// </summary>
	/// <param name="words">How a problem's message names the diagram's elements, or a flowchart's words when null.</param>
	/// <param name="numbered">
	/// Whether each edge's source id is its number from 1, so <c>&lt;n&gt;</c> names one and
	/// <c>&lt;first&gt;..&lt;last&gt;</c> a range of them.
	/// </param>
	/// <param name="biggest">The elements the highlight <c>biggest</c> picks, such as a sankey diagram's biggest flows.</param>
	/// <param name="lowest">The elements the highlight <c>lowest</c> picks.</param>
	public static AnimationScope Graph(
		string typeName,
		IEnumerable<ScopeElement> elements,
		IReadOnlyDictionary<string, IReadOnlyList<string>> children,
		ScopeWords? words = null,
		bool numbered = false,
		IReadOnlyDictionary<string, IReadOnlyList<ScopeBranch>>? branches = null,
		AnimationBoard? board = null,
		IReadOnlyList<ScopeElement>? biggest = null,
		IReadOnlyList<ScopeElement>? lowest = null)
	{
		var scope = new AnimationScope(typeName)
		{
			Children = children,
			_words = words,
			Branches = branches ?? new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal),
			Board = board,
			Biggest = biggest ?? [],
			Lowest = lowest ?? [],
		};
		foreach (var element in elements)
		{
			scope.Add(element);
			if (numbered && element.Element.Kind == AnimationElementKind.Edge)
			{
				scope._numbered.Add(element);
			}
		}

		return scope;
	}

	/// <summary>
	/// The scope of a screen, a mockup: its elements in document order, each a node named by its id or its text, and
	/// <paramref name="branches"/>, the elements inside each box, which a focus lights with it.
	/// </summary>
	public static AnimationScope Boxes(string typeName, IEnumerable<ScopeElement> elements, IReadOnlyDictionary<string, IReadOnlyList<ScopeBranch>> branches, ScreenWords words)
	{
		var scope = new AnimationScope(typeName)
		{
			_words = words,
			_hint = "write an element's id, its text or class:<name>",
			Branches = branches,
		};
		foreach (var element in elements)
		{
			scope.Add(element);
		}

		return scope;
	}

	/// <summary>
	/// The scope of a tree drawn one level at a time, such as an OpenAPI spec, whose only targets are the
	/// levels of <paramref name="drill"/>, named by their animation ids.
	/// </summary>
	public static AnimationScope Drilled(string typeName, LevelDrill drill) =>
		new(typeName)
		{
			Drill = drill,
			_words = new ScopeWords("level", "link", "level"),
			_hint = $"name a level with drill: and its trail, such as drill: '/plans > GET', or {LevelDrill.Prefix} and its trail",
		};

	/// <summary>
	/// The scope of a screen with several states: every state's boxes, then each state's frame, with a
	/// <see cref="ScreenState"/> for each. A target names a box of the default state by its own id, and every other
	/// element by its element id. A state's scope finds a name among that state's boxes, and those other elements only
	/// by their element id. <paramref name="branches"/> and <paramref name="words"/> hold every state's boxes.
	/// </summary>
	public static AnimationScope Screens(string typeName, IReadOnlyList<ScreenStateDraft> states, IReadOnlyDictionary<string, IReadOnlyList<ScopeBranch>> branches, ScreenWords words)
	{
		const string Hint = "write an element's id, its text or class:<name>";
		var all = new AnimationScope(typeName) { _words = words, _hint = Hint, Branches = branches };
		var exact = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < states.Count; i++)
		{
			foreach (var element in states[i].Elements)
			{
				all.Add(i == 0 ? element : element with { SourceId = element.Element.Id });
				if (i > 0)
				{
					exact.Add(element.Element.Id);
				}
			}
		}

		foreach (var state in states)
		{
			all.Add(state.Frame);
			exact.Add(state.Frame.Element.Id);
		}

		var list = new List<ScreenState>(states.Count);
		foreach (var state in states)
		{
			var scope = new AnimationScope(typeName) { _words = words, _hint = Hint, Branches = branches, _stateName = state.Name, _exact = exact };
			foreach (var element in state.Elements)
			{
				scope.Add(element);
			}

			foreach (var id in exact)
			{
				if (all._bySourceId.TryGetValue(id, out var element))
				{
					scope._bySourceId.TryAdd(id, element);
				}
			}

			list.Add(new ScreenState(state.Name, state.Frame, scope));
		}

		all._exact = exact;
		all.States = list;
		foreach (var state in list)
		{
			state.Scope.States = list;
		}

		return all;
	}

	/// <summary>
	/// The names of the states other than this scope's that draw a box <paramref name="name"/> names by its id or its
	/// text, in the order of the states.
	/// </summary>
	private List<string> StatesDrawing(string name)
	{
		var drawing = new List<string>();
		foreach (var state in States)
		{
			var other = state.Scope;
			if (state.Name == _stateName)
			{
				continue;
			}

			var found = other._bySourceId.TryGetValue(name, out var element) && !_exact!.Contains(element.SourceId ?? "");
			if (found || other._elements.Exists(e => Labelled(e, name)))
			{
				drawing.Add(state.Name);
			}
		}

		return drawing;
	}

	/// <summary>
	/// The scope of a diagram whose nodes land one after another, such as a git graph's commits: its nodes in the order
	/// they land, each <c>commit:&lt;n&gt;</c> from 1, its groups and its links, and the members of each group.
	/// </summary>
	/// <param name="notesBelow">Whether the nodes run left to right, so a note's bracket goes below the diagram.</param>
	public static AnimationScope Landing(
		string typeName,
		IEnumerable<ScopeElement> elements,
		IReadOnlyDictionary<string, IReadOnlyList<string>> children,
		ScopeWords words,
		bool notesBelow,
		IReadOnlyList<ScopeFollower>? followers = null)
	{
		var scope = new AnimationScope(typeName) { Children = children, _words = words, Lands = true, NotesBelow = notesBelow, Followers = followers ?? [] };
		foreach (var element in elements)
		{
			scope.Add(element);
			if (element.Element.Kind == AnimationElementKind.Node)
			{
				scope._landing.Add(element);
			}
		}

		return scope;
	}

	/// <summary>
	/// The states as <see cref="StateData"/> gives them, a composite state or a region being a group, and the
	/// transitions in the order it gives them. A start or end state is labelled <c>[*]</c>, which a route resolves by
	/// the transition its hop takes. Notes and their links are no element.
	/// </summary>
	public static AnimationScope Of(StateDocument document)
	{
		var data = StateData.From(document, null);
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		var entries = new List<ScopeElement>();
		var scope = new AnimationScope("state diagram") { StateMachine = true, Children = children, Entries = entries };
		foreach (var node in data.Nodes)
		{
			if (node.Shape is "note" or "noteGroup")
			{
				continue;
			}

			var pseudo = node.Shape is "stateStart" or "stateEnd";
			var classes = new List<string>();
			foreach (var c in node.CssClasses.Split(' ', StringSplitOptions.RemoveEmptyEntries))
			{
				if (!c.StartsWith("statediagram-", StringComparison.Ordinal))
				{
					classes.Add(c);
				}
			}

			var label = pseudo ? StartOrEnd : node.Shape == "divider" ? "" : node.Label[0];
			var element = new ScopeElement(
				new AnimationElement(node.Id, node.IsGroup ? AnimationElementKind.Group : AnimationElementKind.Node),
				node.Id,
				label,
				null,
				null,
				classes);
			scope.Add(element);
			if (pseudo)
			{
				(node.Shape == "stateStart" ? scope._starts : scope._ends).Add(element);
				scope._pseudoParent[node.Id] = node.ParentId ?? StateData.Root;
			}

			if (node.ParentId is { } parent)
			{
				if (node.Shape is "stateStart" or "divider")
				{
					entries.Add(new ScopeElement(new AnimationElement(parent + "->" + node.Id, AnimationElementKind.Edge), null, "", parent, node.Id, []));
				}

				if (!children.TryGetValue(parent, out var members))
				{
					children[parent] = members = new List<string>();
				}

				((List<string>)members).Add(node.Id);
			}
		}

		foreach (var edge in data.Edges)
		{
			if (!edge.IsNoteEdge)
			{
				scope.Add(new ScopeElement(new AnimationElement(edge.Id, AnimationElementKind.Edge), null, edge.Label, edge.Start, edge.End, []));
			}
		}

		return scope;
	}

	/// <summary>
	/// Adds the elements <paramref name="target"/> names to <paramref name="elements"/>, or returns a message that says
	/// why it names none. A route adds each link once, in the direction of its first hop, and adds the links its hops
	/// name as replies to <paramref name="replies"/> too.
	/// </summary>
	public string? Resolve(string target, List<ScopeElement> elements, out string? suggestion, List<ScopeElement>? replies = null)
	{
		suggestion = null;
		if (!Animated)
		{
			return $"the {TypeName} diagram has no animation targets yet";
		}

		if (Drill is { } drill && target.Trim().StartsWith(LevelDrill.Prefix, StringComparison.Ordinal))
		{
			var focus = target.Trim().Substring(LevelDrill.Prefix.Length);
			if (drill.Resolve(focus, out var why) is { } trail)
			{
				elements.Add(LevelDrill.ElementOf(trail));
				return null;
			}

			return $"'{target.Trim()}' names no level of the {TypeName}: {why}";
		}

		if (target == "nodes")
		{
			AddWhere(elements, e => e.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Participant);
			return elements.Count > 0 ? null : $"the {TypeName} has no nodes";
		}

		if (target == "edges")
		{
			AddWhere(elements, e => e.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message);
			return elements.Count > 0 ? null : $"the {TypeName} has no edges";
		}

		if (target.StartsWith("class:", StringComparison.Ordinal))
		{
			var name = target["class:".Length..];
			AddWhere(elements, e => HasClass(e, name));
			if (elements.Count > 0)
			{
				return null;
			}

			suggestion = Suggestions.Closest(name, ClassNames) is { } closest ? "class:" + closest : null;
			return Screen
				? $"no element of the {TypeName} has the class '{name}': write class: and a class an element's key gives, such as button.primary"
				: $"no element of the {TypeName} has the class '{name}': write class: and a class that classDef or ::: gives";
		}

		if (target.StartsWith("msg:", StringComparison.Ordinal))
		{
			if (_messages == 0)
			{
				return $"the {TypeName} has no messages: write msg:<n> only on a sequence diagram";
			}

			var range = target.IndexOf("..", StringComparison.Ordinal);
			if (range < 0)
			{
				return Numbered(target, "msg:", _messages, "message", elements);
			}

			var first = Number(target.AsSpan("msg:".Length, range - "msg:".Length), _messages);
			var rest = target.AsSpan(range + 2).Trim();
			var last = rest.StartsWith("msg:", StringComparison.Ordinal) ? Number(rest["msg:".Length..], _messages) : -1;
			if (first < 0 || last < first)
			{
				return $"'{target}' names no range of messages: write msg:<first>..msg:<last> with the first from 1 to the last and the last up to {_messages}";
			}

			for (var n = first; n <= last; n++)
			{
				var id = "msg:" + n.ToString(System.Globalization.CultureInfo.InvariantCulture);
				AddWhere(elements, e => e.Element.Id == id && e.Element.Kind == AnimationElementKind.Message);
			}

			return null;
		}

		if (target.StartsWith("note:", StringComparison.Ordinal))
		{
			return _notes == 0
				? $"the {TypeName} has no notes: write note:<n> only on a sequence diagram with notes"
				: Numbered(target, "note:", _notes, "note", elements);
		}

		if (target.StartsWith("activation:", StringComparison.Ordinal))
		{
			return _activations == 0
				? $"the {TypeName} has no activations: write activation:<n> only on a diagram that draws activations"
				: Numbered(target, "activation:", _activations, "activation", elements);
		}

		foreach (var (prefix, numbered) in _prefixed)
		{
			if (target.StartsWith(prefix, StringComparison.Ordinal))
			{
				return NumberedRange(target, prefix, numbered, elements);
			}
		}

		if (Landed(target, elements, out var landed))
		{
			return landed;
		}

		if (_numbered.Count > 0 && NumberRange(target) is var (from, to) && !_bySourceId.ContainsKey(target.Trim()))
		{
			var first = Number(from, _numbered.Count);
			var last = to.Length == 0 ? first : Number(to, _numbered.Count);
			if (first < 0 || last < first)
			{
				return to.Length == 0
					? $"'{target.Trim()}' names no {LinkWord}: write a number from 1 to {_numbered.Count}"
					: $"'{target.Trim()}' names no range of {LinkWord}s: write <first>..<last> with the first from 1 to the last and the last up to {_numbered.Count}";
			}

			for (var n = first; n <= last; n++)
			{
				elements.Add(_numbered[n - 1]);
			}

			return null;
		}

		if (IsRoute(target))
		{
			var message = Route(target, out var route, out suggestion);
			if (route is null)
			{
				return message;
			}

			var named = new HashSet<AnimationElement>();
			foreach (var hop in route.Hops)
			{
				foreach (var link in hop.Links)
				{
					if (named.Add(link.Element))
					{
						elements.Add(link);
						if (hop.Reply)
						{
							replies?.Add(link);
						}
					}
				}
			}

			return null;
		}

		var plain = target.Trim();
		if (_bySourceId.TryGetValue(plain, out var element))
		{
			elements.Add(element);
			return null;
		}

		if (Layer(plain) is { } layer)
		{
			elements.Add(layer);
			return null;
		}

		if (StateMachine && plain == StartOrEnd)
		{
			_ = End(plain, out var message, out _);
			return message;
		}

		var labelled = _elements.FindAll(e => e.Element.Kind != AnimationElementKind.Activation && Labelled(e, plain));
		if (labelled.Count == 1)
		{
			elements.Add(labelled[0]);
			return null;
		}

		if (labelled.Count > 1)
		{
			return Ambiguous(plain, labelled);
		}

		if (_stateName is not null && StatesDrawing(plain) is { Count: > 0 } drawing)
		{
			return $"'{plain}' is not drawn in the state {_stateName}: its in draws it in {List(drawing)}. Write state: {drawing[0]} on this step or a step before it";
		}

		suggestion = Suggestions.Closest(plain, Names);
		if (_hint is not null)
		{
			return $"'{plain}' names no {EndWord} of the {TypeName}: {_hint}. {Has()}";
		}

		return Sequence
			? $"'{plain}' names no participant or message: write a participant's id or label, a message's or a note's text, msg:<n>, msg:<first>..msg:<last>, note:<n>, activation:<n>, nodes, edges or a route such as A -> B. {Has()}"
			: StateMachine
				? $"'{plain}' names no state or transition of the {TypeName}: write a state's id or label, a transition's event, class:<name>, nodes, edges or a route such as A -> B. {Has()}"
			: Lands
				? $"'{plain}' names no {_words?.Kinds} of the {TypeName}: write an id or a label the source gives, {CommitPrefix}<n>, a range such as {CommitPrefix}1..{CommitPrefix}{_landing.Count}, nodes, edges or a route such as A -> B. {Has()}"
				: $"'{plain}' names no {_words?.Kinds ?? "node, subgraph or edge"} of the {TypeName}: write an id or a label the source gives, {(_numbered.Count > 0 ? $"a {LinkWord}'s number, a range such as 1..{_numbered.Count}, " : "")}class:<name>, nodes, edges or a route such as A -> B. {Has()}";
	}

	/// <summary>
	/// Adds the two nodes, subgraphs or participants of <paramref name="target"/>, a route of two names such as
	/// <c>Cron -&gt; Orders DB</c>, to <paramref name="elements"/>, whether a link joins them or not, or returns a message
	/// that says why it names none.
	/// </summary>
	public string? Pair(string target, List<ScopeElement> elements, out string? suggestion)
	{
		suggestion = null;
		if (!Animated)
		{
			return $"the {TypeName} diagram has no animation targets yet";
		}

		var parts = target.Split("->");
		if (parts.Length != 2)
		{
			return $"'{target}' is not a route of two {EndWord}s: write the cause and its effect, such as Cron -> DB";
		}

		var names = new string[parts.Length];
		for (var i = 0; i < parts.Length; i++)
		{
			names[i] = parts[i].Trim().TrimEnd('-').Trim();
		}

		if (Array.Exists(names, n => n.Length == 0))
		{
			return $"'{target}' has an arrow without a name on one side: write the cause and its effect, such as Cron -> DB";
		}

		if (End(names[0], out var message, out suggestion) is not { } from)
		{
			return message;
		}

		if (End(names[1], out message, out suggestion) is not { } to)
		{
			return message;
		}

		if (from == to)
		{
			return $"'{target}' runs from {names[0]} to itself: name two {EndWord}s";
		}

		elements.Add(from);
		elements.Add(to);
		return null;
	}

	/// <summary>The element of a source id, for a mark's <c>from</c> and <c>to</c>.</summary>
	public ScopeElement? Find(string sourceId) => _bySourceId.GetValueOrDefault(sourceId);

	/// <summary>The label of the element of a source id, or the id when the scope has no such element.</summary>
	public string LabelOf(string sourceId)
	{
		var element = Find(sourceId);
		return element?.Label ?? sourceId;
	}

	/// <summary>Whether <paramref name="target"/> names an element by its label, not by an id or another form.</summary>
	public bool NamesByLabel(string target) =>
		target is not ("nodes" or "edges")
		&& !target.StartsWith("class:", StringComparison.Ordinal)
		&& !target.StartsWith("msg:", StringComparison.Ordinal)
		&& !target.StartsWith("note:", StringComparison.Ordinal)
		&& !target.StartsWith("activation:", StringComparison.Ordinal)
		&& !HasPrefix(target)
		&& !IsRoute(target)
		&& !(_numbered.Count > 0 && NumberRange(target) is not null)
		&& !(Lands && target.Contains("..", StringComparison.Ordinal))
		&& !_bySourceId.ContainsKey(target.Trim());

	/// <summary>
	/// Adds the nodes a landing diagram's <c>commit:&lt;n&gt;</c> or range <c>&lt;first&gt;..&lt;last&gt;</c> names, and
	/// returns whether the target is one of these, with a message that says why it names none. Each end of a range is a
	/// node's id, its label or its number.
	/// </summary>
	private bool Landed(string target, List<ScopeElement> elements, out string? message)
	{
		message = null;
		var text = target.Trim();
		if (!Lands || _bySourceId.ContainsKey(text) || IsRoute(text) || _elements.Exists(e => Labelled(e, text)))
		{
			return false;
		}

		var range = text.IndexOf("..", StringComparison.Ordinal);
		if (range < 0)
		{
			if (!text.StartsWith(CommitPrefix, StringComparison.Ordinal))
			{
				return false;
			}

			var n = Number(text.AsSpan(CommitPrefix.Length), _landing.Count);
			if (n < 0)
			{
				message = $"'{text}' names no {EndWord}: write {CommitPrefix}<n> with n from 1 to {_landing.Count}";
				return true;
			}

			elements.Add(_landing[n - 1]);
			return true;
		}

		var first = LandingIndex(text[..range]);
		var last = LandingIndex(text[(range + 2)..]);
		if (first < 0 || last < first)
		{
			message = $"'{text}' names no range of {EndWord}s: write <first>..<last>, each an id, a label or {CommitPrefix}<n> from 1 to {_landing.Count}, with the first landing before the last";
			return true;
		}

		for (var i = first; i <= last; i++)
		{
			elements.Add(_landing[i]);
		}

		return true;
	}

	/// <summary>The place in landing order, from 0, of the one node <paramref name="name"/> names by its id, its label or <c>commit:&lt;n&gt;</c>, or -1.</summary>
	private int LandingIndex(string name)
	{
		name = name.Trim();
		if (name.StartsWith(CommitPrefix, StringComparison.Ordinal))
		{
			var n = Number(name.AsSpan(CommitPrefix.Length), _landing.Count);
			return n < 0 ? -1 : n - 1;
		}

		if (_bySourceId.TryGetValue(name, out var element) && _landing.IndexOf(element) is >= 0 and var index)
		{
			return index;
		}

		var labelled = _landing.FindAll(e => Labelled(e, name));
		return labelled.Count == 1 ? _landing.IndexOf(labelled[0]) : -1;
	}

	/// <summary>Whether <paramref name="target"/> is a route, a name, an arrow <c>-&gt;</c> or <c>--&gt;</c>, and a name, and so on.</summary>
	public static bool IsRoute(string target) => target.Contains("->", StringComparison.Ordinal);

	/// <summary>
	/// The node, group or participant <paramref name="name"/> names: the one with that id, else the one with that label.
	/// Returns <c>null</c> with a message that says why it names none.
	/// </summary>
	public ScopeElement? End(string name, out string? message, out string? suggestion)
	{
		message = null;
		suggestion = null;
		if (!Animated)
		{
			message = $"the {TypeName} diagram has no animation targets yet";
			return null;
		}

		name = name.Trim();
		if (_bySourceId.TryGetValue(name, out var element) && IsEnd(element))
		{
			return element;
		}

		if (StateMachine && name == StartOrEnd)
		{
			message = $"{StartOrEnd} names a start or end state only in a route, by the transition it takes, such as \"{StartOrEnd} -> Idle\": write a route, quoted because it starts with [";
			return null;
		}

		var labelled = _elements.FindAll(e => IsEnd(e) && Labelled(e, name));
		if (labelled.Count == 1)
		{
			return labelled[0];
		}

		if (labelled.Count > 1)
		{
			message = Ambiguous(name, labelled);
			return null;
		}

		var ends = _elements.FindAll(IsEnd);
		var candidates = new List<string>();
		foreach (var end in ends)
		{
			if (Key(end).Length > 0)
			{
				candidates.Add(Key(end));
			}
		}

		foreach (var end in ends)
		{
			if (end.Label.Length > 0)
			{
				candidates.Add(end.Label);
			}
		}

		suggestion = Suggestions.Closest(name, candidates);
		message = $"'{name}' names no {EndWord} of the {TypeName}: write the id or the label of one of its {EndWord}s, {List(ends.ConvertAll(e => Display(Key(e))))}";
		return null;
	}

	/// <summary>
	/// The route <paramref name="target"/> writes, or <c>null</c> with a message that says why it names none: names
	/// joined by <c>-&gt;</c> or <c>--&gt;</c>, each hop's end name with an optional <c>|text|</c> before or after it,
	/// and an optional <c>"text"</c> at the end.
	/// </summary>
	/// <param name="missing">Whether a hop without a link is kept with no links, as a refused transition is, rather than refused.</param>
	public string? Route(string target, out ScopeRoute? route, out string? suggestion, bool missing = false)
	{
		route = null;
		suggestion = null;
		if (!Animated)
		{
			return $"the {TypeName} diagram has no animation targets yet";
		}

		var rest = target.AsSpan().Trim();
		string? text = null;
		if (rest.Length > 1 && rest[^1] == '"')
		{
			var open = rest[..^1].LastIndexOf('"');
			if (open < 0 || rest[open..].Contains("->", StringComparison.Ordinal))
			{
				return $"the text of '{target}' has no opening quote: write it at the route's end, such as A -> B \"GET /orders\"";
			}

			text = rest[(open + 1)..^1].ToString();
			rest = rest[..open].TrimEnd();
		}

		var parts = new List<string>();
		var start = 0;
		for (var i = 0; i < rest.Length; i++)
		{
			if (rest[i..].StartsWith("-->", StringComparison.Ordinal) || rest[i..].StartsWith("->", StringComparison.Ordinal))
			{
				parts.Add(rest[start..i].ToString());
				i += rest[i + 1] == '-' ? 2 : 1;
				start = i + 1;
			}
		}

		parts.Add(rest[start..].ToString());
		var hops = new List<ScopeHop>();
		ScopeElement? from = null;
		string? fromName = null;
		for (var i = 0; i < parts.Count; i++)
		{
			var part = parts[i].AsSpan().Trim();
			string? label = null;
			if (i > 0 && (ReadText(ref part, atStart: true) ?? ReadText(ref part, atStart: false)) is { } read)
			{
				label = read;
			}

			if (part.Contains('|'))
			{
				return $"'{parts[i].Trim()}' is not a name of a route: write a hop's text once, between two |, such as A -> B |miss|";
			}

			if (part.IsEmpty)
			{
				return $"'{target}' has an arrow without a name {(i == 0 ? "before" : "after")} it: write a route such as A -> B -> C";
			}

			var name = part.ToString();
			string? message;
			if (StateMachine && name == StartOrEnd)
			{
				if (Pseudo(i == 0 ? null : from, i == 0 && parts.Count > 1 ? parts[1] : null) is not { } pseudo)
				{
					var endState = _elements.Find(IsEnd);
					return $"the {TypeName} has no {StartOrEnd} state: write a route of the states it has, such as {(endState?.SourceId ?? "A")} -> B";
				}

				name = pseudo.SourceId!;
			}

			if (End(name, out message, out suggestion) is not { } end)
			{
				return message;
			}

			name = Display(name);

			if (from is not null && Hop(from, end, label, fromName!, name, out message) is { } hop)
			{
				hops.Add(hop);
			}
			else if (from is not null && missing)
			{
				hops.Add(new ScopeHop(from, end, [], false, label));
			}
			else if (from is not null)
			{
				return message;
			}

			from = end;
			fromName = name;
		}

		route = new ScopeRoute(hops, text);
		return null;
	}

	/// <summary>
	/// The start or end state a route's <c>[*]</c> names: as the route's first name, the start state with a transition to
	/// the next name, and as a later name, the end state with a transition from <paramref name="before"/>. Without one,
	/// the top level's, so the hop's message says what the state has. <c>null</c> when the diagram has none.
	/// </summary>
	/// <param name="next">The route's next part as written, with its <c>|text|</c>.</param>
	private ScopeElement? Pseudo(ScopeElement? before, string? next)
	{
		if (before is not null)
		{
			return _ends.Find(e => Links(before, e).Count > 0) ?? TopLevel(_ends);
		}

		var part = (next ?? "").AsSpan().Trim();
		_ = ReadText(ref part, atStart: true) ?? ReadText(ref part, atStart: false);
		var after = part.IsEmpty || part.SequenceEqual(StartOrEnd) ? null : End(part.ToString(), out _, out _);
		return (after is null ? null : _starts.Find(s => Links(s, after).Count > 0)) ?? TopLevel(_starts);

		ScopeElement? TopLevel(List<ScopeElement> states) =>
			states.Find(s => _pseudoParent[s.Element.Id] == StateData.Root) ?? (states.Count > 0 ? states[0] : null);
	}

	/// <summary>How a message names a state: its id, or <c>[*]</c> for a start or end state.</summary>
	public string Display(string id) => _pseudoParent.ContainsKey(id) ? StartOrEnd : id;

	/// <summary>
	/// The links from <paramref name="from"/> to <paramref name="to"/> with the text <paramref name="text"/>, when it is
	/// not <c>null</c>, or, when there are none, the links back from <paramref name="to"/> to <paramref name="from"/> as a
	/// reply. Returns <c>null</c> with a message that names the links <paramref name="from"/> has.
	/// </summary>
	/// <param name="fromName">The name the route gives <paramref name="from"/>, for the message.</param>
	public ScopeHop? Hop(ScopeElement from, ScopeElement to, string? text, string fromName, string toName, out string? message)
	{
		message = null;
		var forward = Links(from, to);
		var back = Links(to, from);
		var forwardText = forward.FindAll(l => text is null || Labelled(l, text));
		if (forwardText.Count > 0)
		{
			return new ScopeHop(from, to, forwardText, false, text);
		}

		var backText = back.FindAll(l => text is null || Labelled(l, text));
		if (backText.Count > 0)
		{
			return new ScopeHop(from, to, backText, true, text);
		}

		if (StateMachine && forward.Count + back.Count == 0 && Through(from, to, text) is { Count: > 0 } through)
		{
			return new ScopeHop(from, to, through, false, text);
		}

		if (forward.Count + back.Count > 0)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var texts = new List<string>();
			foreach (var links in (List<ScopeElement>[])[forward, back])
			{
				foreach (var link in links)
				{
					var label = link.Label.Trim();
					if (seen.Add(label))
					{
						texts.Add(label.Length > 0 ? $"'{label}'" : "no text");
					}
				}
			}

			message = $"{fromName} has no {LinkWord} to {toName} with the text '{text}'. Its {LinkWord}s with {toName} have {List(texts)}";
			return null;
		}

		message = NoLink(from, fromName, toName);
		return null;
	}

	/// <summary>
	/// A state diagram's hop that enters or leaves a composite state: from the composite <paramref name="from"/> to
	/// <paramref name="to"/>, the transitions from its start state to <paramref name="to"/>, and from the end state of a
	/// composite to <paramref name="to"/>, the composite's transitions to <paramref name="to"/>.
	/// </summary>
	private List<ScopeElement> Through(ScopeElement from, ScopeElement to, string? text)
	{
		var sources = from.Element.Kind == AnimationElementKind.Group
			? _starts.FindAll(s => _pseudoParent[s.Element.Id] == from.Element.Id)
			: _ends.Contains(from) && _bySourceId.TryGetValue(_pseudoParent[from.Element.Id], out var composite) ? [composite] : [];
		var through = new List<ScopeElement>();
		foreach (var source in sources)
		{
			foreach (var link in Links(source, to))
			{
				if (text is null || Labelled(link, text))
				{
					through.Add(link);
				}
			}
		}

		return through;
	}

	/// <summary>
	/// Why a hop from <paramref name="from"/> to <paramref name="toName"/> has no link: what links <paramref name="from"/>
	/// has, to which ends and from which.
	/// </summary>
	public string NoLink(ScopeElement from, string fromName, string toName)
	{
		var outgoing = new List<string>();
		var incoming = new List<string>();
		var seenOut = new HashSet<string>(StringComparer.Ordinal);
		var seenIn = new HashSet<string>(StringComparer.Ordinal);
		foreach (var e in _elements)
		{
			if (IsLink(e) && e.From == from.SourceId && seenOut.Add(Display(e.To!)))
			{
				outgoing.Add(Display(e.To!));
			}
		}

		foreach (var e in _elements)
		{
			if (IsLink(e) && e.To == from.SourceId && seenIn.Add(Display(e.From!)))
			{
				incoming.Add(Display(e.From!));
			}
		}
		var has = outgoing.Count == 0 && incoming.Count == 0 ? $"{fromName} has no {LinkWord}s"
			: incoming.Count == 0 ? $"{fromName} has {LinkWord}s to {List(outgoing)}"
			: outgoing.Count == 0 ? $"{fromName} has {LinkWord}s from {List(incoming)}"
			: $"{fromName} has {LinkWord}s to {List(outgoing)}, and from {List(incoming)}";
		return $"{fromName} has no {LinkWord} to {toName}. {has}";
	}

	/// <summary>The target that names <paramref name="element"/> alone where it can: its id, <c>msg:&lt;n&gt;</c>, or a hop with its text.</summary>
	public string NameOf(ScopeElement element)
	{
		if (element.SourceId is { } id)
		{
			return id;
		}

		if (element.Element.Kind == AnimationElementKind.Message || element.From is null || element.To is null)
		{
			return element.Element.Id;
		}

		var hop = $"{element.From}-->{element.To}";
		var parallel = 0;
		foreach (var e in _elements)
		{
			if (IsLink(e) && e.From == element.From && e.To == element.To)
			{
				parallel++;
			}
		}

		return parallel > 1 && element.Label.Trim().Length > 0 && !element.Label.Contains('|') ? $"{hop} |{element.Label.Trim()}|" : hop;
	}

	/// <summary>Adds the element <c>&lt;prefix&gt;&lt;n&gt;</c> names, or returns a message that says which numbers there are.</summary>
	private string? Numbered(string target, string prefix, int count, string what, List<ScopeElement> elements)
	{
		if (Number(target.AsSpan(prefix.Length), count) < 0)
		{
			return $"'{target}' names no {what}: write {prefix}<n> with n from 1 to {count}";
		}

		AddWhere(elements, e => e.Element.Id == target);
		return null;
	}

	/// <summary>The whole number from 1 to <paramref name="count"/> <paramref name="text"/> writes without a leading zero, or -1.</summary>
	private static int Number(ReadOnlySpan<char> text, int count) =>
		text.Length > 0 && text[0] != '0'
		&& int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n)
		&& n >= 1 && n <= count
			? n
			: -1;

	/// <summary>Reads a <c>|text|</c> at the start or the end of <paramref name="part"/> and takes it off.</summary>
	private static string? ReadText(ref ReadOnlySpan<char> part, bool atStart)
	{
		if (part.Length < 2 || part[atStart ? 0 : ^1] != '|')
		{
			return null;
		}

		string text;
		if (atStart)
		{
			var close = part[1..].IndexOf('|') + 1;
			if (close == 0)
			{
				return null;
			}

			text = part[1..close].Trim().ToString();
			part = part[(close + 1)..].Trim();
		}
		else
		{
			var open = part[..^1].LastIndexOf('|');
			if (open < 0)
			{
				return null;
			}

			text = part[(open + 1)..^1].Trim().ToString();
			part = part[..open].Trim();
		}

		return text;
	}

	private List<ScopeElement> Links(ScopeElement from, ScopeElement to) =>
		_elements.FindAll(e => IsLink(e) && e.From == from.SourceId && e.To == to.SourceId);

	private string Ambiguous(string name, List<ScopeElement> labelled) => Screen
		? $"'{name}' is the text of {List(labelled.ConvertAll(Describe))}: give the one you mean an id, such as button#save, and write the id"
		: $"'{name}' is the label of {List(labelled.ConvertAll(NameOf))}: write one of these instead";

	/// <summary>How a message names an element of a screen: its id in quotes, or where it is when the source gives no id.</summary>
	public string Describe(ScopeElement element) => WhereOf(element) ?? $"'{element.SourceId ?? element.Element.Id}'";

	/// <summary>What the diagram has that a name can name, for a message.</summary>
	private string Has()
	{
		if (Screen)
		{
			var names = new List<string>();
			foreach (var element in _elements)
			{
				if (element.SourceId is { } exact && _exact is not null && _exact.Contains(exact))
				{
					continue;
				}

				if (WhereOf(element) is null && element.SourceId is { } id)
				{
					names.Add(id);
				}
				else if (element.Label.Trim() is { Length: > 0 } text)
				{
					names.Add(text);
				}
			}

			return names.Count == 0 ? $"The {TypeName} has no element with an id or a text" : $"Its ids and texts are {List(names)}";
		}

		var ends = _elements.FindAll(IsEnd).ConvertAll(e => Display(Key(e)));
		return ends.Count == 0 ? $"The {TypeName} has no {EndWord}s" : $"Its {EndWord}s are {List(ends)}";
	}

	/// <summary>Every id and label a plain name can be, for a suggestion.</summary>
	private List<string> Names
	{
		get
		{
			// A screen's ids that the source does not give, and the ids of another state's boxes, are no suggestion.
			var names = new List<string>(_bySourceId.Count);
			foreach (var (id, element) in _bySourceId)
			{
				if (!Screen || (WhereOf(element) is null && (_exact is null || !_exact.Contains(id))))
				{
					names.Add(id);
				}
			}

			foreach (var element in _elements)
			{
				var label = element.Label.Trim();
				if (label.Length > 0)
				{
					names.Add(label);
				}
			}

			return names;
		}
	}

	private static bool HasClass(ScopeElement element, string name)
	{
		for (var i = 0; i < element.Classes.Count; i++)
		{
			if (element.Classes[i] == name)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether <paramref name="target"/> starts with the prefix of a numbered target, such as <c>task:</c>.</summary>
	private bool HasPrefix(string target)
	{
		foreach (var prefix in _prefixed.Keys)
		{
			if (target.StartsWith(prefix, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	private string EndWord => _endWord ?? _words?.End ?? (Sequence ? "participant" : StateMachine ? "state" : "node");

	/// <summary>The name a message gives an element: its source id, or its id such as <c>task:3</c>.</summary>
	private static string Key(ScopeElement element) => element.SourceId ?? element.Element.Id;

	/// <summary>
	/// Adds the element <c>&lt;prefix&gt;&lt;n&gt;</c> names, or each of a range <c>&lt;prefix&gt;&lt;first&gt;..&lt;prefix&gt;&lt;last&gt;</c>,
	/// or returns a message that says which numbers there are.
	/// </summary>
	private static string? NumberedRange(string target, string prefix, List<ScopeElement> numbered, List<ScopeElement> elements)
	{
		var what = prefix.TrimEnd(':');
		var range = target.IndexOf("..", StringComparison.Ordinal);
		var first = Number(target.AsSpan(prefix.Length, (range < 0 ? target.Length : range) - prefix.Length).Trim(), numbered.Count);
		var last = first;
		if (range >= 0)
		{
			var rest = target.AsSpan(range + 2).Trim();
			last = rest.StartsWith(prefix, StringComparison.Ordinal) ? Number(rest[prefix.Length..], numbered.Count) : -1;
		}

		if (first < 0 || last < first)
		{
			return range < 0
				? $"'{target}' names no {what}: write {prefix}<n> with n from 1 to {numbered.Count}"
				: $"'{target}' names no range of {what}s: write {prefix}<first>..{prefix}<last> with the first from 1 to the last and the last up to {numbered.Count}";
		}

		for (var n = first; n <= last; n++)
		{
			elements.Add(numbered[n - 1]);
		}

		return null;
	}

	private string LinkWord => _words?.Link ?? (Sequence ? "message" : StateMachine ? "transition" : "edge");

	/// <summary>The digits of <c>&lt;n&gt;</c>, with an empty last, or of <c>&lt;first&gt;..&lt;last&gt;</c>, or <c>null</c>.</summary>
	private static (string First, string Last)? NumberRange(string target)
	{
		var text = target.Trim();
		var range = text.IndexOf("..", StringComparison.Ordinal);
		var first = range < 0 ? text : text[..range].Trim();
		var last = range < 0 ? "" : text[(range + 2)..].Trim();
		return first.Length > 0 && Digits(first) && Digits(last) && (range < 0 || last.Length > 0)
			? (first, last)
			: null;
	}

	private static bool Digits(string text)
	{
		foreach (var c in text)
		{
			if (!char.IsAsciiDigit(c))
			{
				return false;
			}
		}

		return true;
	}

	private static bool Labelled(ScopeElement element, string text) => element.Label.Trim() == text.Trim();

	private static bool IsEnd(ScopeElement element) =>
		element.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant;

	private static bool IsLink(ScopeElement element) =>
		element.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message && element.From is not null && element.To is not null;

	/// <summary>"A, B and C", or the first eight and how many more.</summary>
	private static string List(IEnumerable<string> names)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var all = new List<string>();
		foreach (var name in names)
		{
			if (seen.Add(name))
			{
				all.Add(name);
			}
		}

		var shown = all.GetRange(0, Math.Min(all.Count, 8));
		if (all.Count > shown.Count)
		{
			return string.Join(", ", shown) + " and " + (all.Count - shown.Count).ToString(System.Globalization.CultureInfo.InvariantCulture) + " more";
		}

		return shown.Count switch
		{
			0 => "none",
			1 => shown[0],
			_ => string.Join(", ", shown[..^1]) + " and " + shown[^1],
		};
	}

	private void Add(ScopeElement element)
	{
		_elements.Add(element);
		switch (element.Element.Kind)
		{
			case AnimationElementKind.Message:
				_messages++;
				break;
			case AnimationElementKind.Note:
				_notes++;
				break;
			case AnimationElementKind.Activation:
				_activations++;
				break;
		}

		if (element.SourceId is not null)
		{
			_bySourceId.TryAdd(element.SourceId, element);
		}
	}

	private void AddWhere(List<ScopeElement> into, Func<ScopeElement, bool> match)
	{
		foreach (var element in _elements)
		{
			if (match(element))
			{
				into.Add(element);
			}
		}
	}
}
