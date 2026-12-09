using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.Sequence;

namespace SplashTheMusical.Animations;

/// <summary>A module whose diagrams an animation block can name elements of.</summary>
internal interface IAnimatedModule
{
	/// <summary>The elements of <paramref name="document"/> an animation's targets can name, in document order.</summary>
	AnimationScope AnimationScope(MermaidDocument document);
}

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
	IReadOnlyList<string> Classes);

/// <summary>
/// One hop of a route: the links from <paramref name="From"/> to <paramref name="To"/>, or, as a
/// <paramref name="Reply"/>, the links from <paramref name="To"/> to <paramref name="From"/> travelled backwards.
/// </summary>
/// <param name="Text">The <c>|text|</c> the hop's links have, or <c>null</c> when the hop names every link.</param>
internal sealed record ScopeHop(ScopeElement From, ScopeElement To, IReadOnlyList<ScopeElement> Links, bool Reply, string? Text)
{
	/// <summary>
	/// The target that names the hop's links in its direction: the id of its one link when it runs forwards, or the hop
	/// with its ends' ids.
	/// </summary>
	public string Target => !Reply && Links is [var link] && (link.SourceId ?? (link.Element.Kind == AnimationElementKind.Message ? link.Element.Id : null)) is { } id
		? id
		: $"{From.SourceId}-->{To.SourceId}" + (Text is null ? "" : $" |{Text}|");
}

/// <summary>A route's hops, in order, and the <c>"text"</c> written at its end, or <c>null</c>.</summary>
internal sealed record ScopeRoute(IReadOnlyList<ScopeHop> Hops, string? Text)
{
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
	private int _messages;

	/// <param name="typeName">The diagram's name in a problem's message, such as <c>flowchart</c>.</param>
	/// <param name="animated">Whether the type has animation targets at all.</param>
	public AnimationScope(string typeName, bool animated = true)
	{
		TypeName = typeName;
		Animated = animated;
	}

	public string TypeName { get; }

	public bool Animated { get; }

	/// <summary>Whether the diagram is a sequence diagram, whose natural order is its messages in source order.</summary>
	public bool Sequence { get; private init; }

	public IReadOnlyList<ScopeElement> Elements => _elements;

	/// <summary>The source ids a target can name, for a suggestion.</summary>
	public IEnumerable<string> SourceIds => _bySourceId.Keys;

	/// <summary>The class names some element has, for a suggestion.</summary>
	public IEnumerable<string> ClassNames => _elements.SelectMany(e => e.Classes).Distinct(StringComparer.Ordinal);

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
		foreach (var node in db.Requirements.Concat(db.Elements))
		{
			scope.Add(new ScopeElement(new AnimationElement(node.Name, AnimationElementKind.Node), node.Name, node.Name, null, null, node.Classes));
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
	/// The participants in the order they first appear, declared or not, and the messages in source order, each
	/// <c>msg:&lt;n&gt;</c> from 1.
	/// </summary>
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

		scope._messages = messages.Count;
		return scope;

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
			AddWhere(elements, e => e.Classes.Contains(name, StringComparer.Ordinal));
			if (elements.Count > 0)
			{
				return null;
			}

			suggestion = Suggestions.Closest(name, ClassNames) is { } closest ? "class:" + closest : null;
			return $"no element of the {TypeName} has the class '{name}': write class: and a class that classDef or ::: gives";
		}

		if (target.StartsWith("msg:", StringComparison.Ordinal))
		{
			if (_messages == 0)
			{
				return $"the {TypeName} has no messages: write msg:<n> only on a sequence diagram";
			}

			var number = target["msg:".Length..];
			if (int.TryParse(number, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n) && n >= 1 && n <= _messages && number[0] != '0')
			{
				AddWhere(elements, e => e.Element.Id == target && e.Element.Kind == AnimationElementKind.Message);
				return null;
			}

			return $"'{target}' names no message: write msg:<n> with n from 1 to {_messages}";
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

		var labelled = _elements.Where(e => Labelled(e, plain)).ToList();
		if (labelled.Count == 1)
		{
			elements.Add(labelled[0]);
			return null;
		}

		if (labelled.Count > 1)
		{
			return Ambiguous(plain, labelled);
		}

		suggestion = Suggestions.Closest(plain, Names);
		return Sequence
			? $"'{plain}' names no participant or message: write a participant's id or label, a message's text, msg:<n>, nodes, edges or a route such as A -> B. {Has()}"
			: $"'{plain}' names no node, subgraph or edge of the {TypeName}: write an id or a label the source gives, class:<name>, nodes, edges or a route such as A -> B. {Has()}";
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

		var names = parts.Select(p => p.Trim().TrimEnd('-').Trim()).ToArray();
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

	/// <summary>Whether <paramref name="target"/> names an element by its label, not by an id or another form.</summary>
	public bool NamesByLabel(string target) =>
		target is not ("nodes" or "edges")
		&& !target.StartsWith("class:", StringComparison.Ordinal)
		&& !target.StartsWith("msg:", StringComparison.Ordinal)
		&& !IsRoute(target)
		&& !_bySourceId.ContainsKey(target.Trim());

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

		var labelled = _elements.Where(e => IsEnd(e) && Labelled(e, name)).ToList();
		if (labelled.Count == 1)
		{
			return labelled[0];
		}

		if (labelled.Count > 1)
		{
			message = Ambiguous(name, labelled);
			return null;
		}

		var ends = _elements.Where(IsEnd).ToList();
		suggestion = Suggestions.Closest(name, ends.Select(e => e.SourceId!).Concat(ends.Select(e => e.Label)).Where(n => n.Length > 0));
		message = $"'{name}' names no {EndWord} of the {TypeName}: write the id or the label of one of its {EndWord}s, {List(ends.Select(e => e.SourceId!))}";
		return null;
	}

	/// <summary>
	/// The route <paramref name="target"/> writes, or <c>null</c> with a message that says why it names none: names
	/// joined by <c>-&gt;</c> or <c>--&gt;</c>, each hop's end name with an optional <c>|text|</c> before or after it,
	/// and an optional <c>"text"</c> at the end.
	/// </summary>
	public string? Route(string target, out ScopeRoute? route, out string? suggestion)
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
			if (End(name, out var message, out suggestion) is not { } end)
			{
				return message;
			}

			if (from is not null && Hop(from, end, label, fromName!, name, out message) is { } hop)
			{
				hops.Add(hop);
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
		var forwardText = forward.Where(l => text is null || Labelled(l, text)).ToList();
		if (forwardText.Count > 0)
		{
			return new ScopeHop(from, to, forwardText, false, text);
		}

		var backText = back.Where(l => text is null || Labelled(l, text)).ToList();
		if (backText.Count > 0)
		{
			return new ScopeHop(from, to, backText, true, text);
		}

		if (forward.Count + back.Count > 0)
		{
			var texts = forward.Concat(back).Select(l => l.Label.Trim()).Distinct(StringComparer.Ordinal).Select(l => l.Length > 0 ? $"'{l}'" : "no text");
			message = $"{fromName} has no {LinkWord} to {toName} with the text '{text}'. Its {LinkWord}s with {toName} have {List(texts)}";
			return null;
		}

		var outgoing = _elements.Where(e => IsLink(e) && e.From == from.SourceId).Select(e => e.To!).Distinct(StringComparer.Ordinal).ToList();
		var incoming = _elements.Where(e => IsLink(e) && e.To == from.SourceId).Select(e => e.From!).Distinct(StringComparer.Ordinal).ToList();
		var has = (outgoing.Count, incoming.Count) switch
		{
			(0, 0) => $"{fromName} has no {LinkWord}s",
			(_, 0) => $"{fromName} has {LinkWord}s to {List(outgoing)}",
			(0, _) => $"{fromName} has {LinkWord}s from {List(incoming)}",
			_ => $"{fromName} has {LinkWord}s to {List(outgoing)}, and from {List(incoming)}",
		};
		message = $"{fromName} has no {LinkWord} to {toName}. {has}";
		return null;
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
		var parallel = _elements.Count(e => IsLink(e) && e.From == element.From && e.To == element.To);
		return parallel > 1 && element.Label.Trim().Length > 0 && !element.Label.Contains('|') ? $"{hop} |{element.Label.Trim()}|" : hop;
	}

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
		[.. _elements.Where(e => IsLink(e) && e.From == from.SourceId && e.To == to.SourceId)];

	private string Ambiguous(string name, List<ScopeElement> labelled) =>
		$"'{name}' is the label of {List(labelled.Select(NameOf))}: write one of these instead";

	/// <summary>What the diagram has that a name can name, for a message.</summary>
	private string Has()
	{
		var ends = _elements.Where(IsEnd).Select(e => e.SourceId!).ToList();
		return ends.Count == 0 ? $"The {TypeName} has no {EndWord}s" : $"Its {EndWord}s are {List(ends)}";
	}

	/// <summary>Every id and label a plain name can be, for a suggestion.</summary>
	private IEnumerable<string> Names => SourceIds.Concat(_elements.Select(e => e.Label.Trim()).Where(l => l.Length > 0));

	private string EndWord => Sequence ? "participant" : "node";

	private string LinkWord => Sequence ? "message" : "edge";

	private static bool Labelled(ScopeElement element, string text) => element.Label.Trim() == text.Trim();

	private static bool IsEnd(ScopeElement element) =>
		element.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant;

	private static bool IsLink(ScopeElement element) =>
		element.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message && element.From is not null && element.To is not null;

	/// <summary>"A, B and C", or the first eight and how many more.</summary>
	private static string List(IEnumerable<string> names)
	{
		var all = names.Distinct(StringComparer.Ordinal).ToList();
		var shown = all.Take(8).ToList();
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
