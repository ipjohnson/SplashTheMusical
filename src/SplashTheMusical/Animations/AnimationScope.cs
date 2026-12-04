using SplashTheMusical.Diagrams.Flowchart;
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
/// The elements of one diagram that an animation's targets name: a source id, <c>class:&lt;name&gt;</c>, <c>nodes</c>,
/// <c>edges</c>, <c>msg:&lt;n&gt;</c> and <c>A--&gt;B</c>.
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
	/// why it names none.
	/// </summary>
	public string? Resolve(string target, List<ScopeElement> elements, out string? suggestion)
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

		var arrow = target.IndexOf("-->", StringComparison.Ordinal);
		if (arrow > 0)
		{
			var from = target[..arrow].Trim();
			var to = target[(arrow + 3)..].Trim();
			AddWhere(elements, e => e.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message && e.From == from && e.To == to);
			return elements.Count > 0 ? null : $"no edge of the {TypeName} goes from '{from}' to '{to}': write A-->B with the ids of an edge's ends";
		}

		if (_bySourceId.TryGetValue(target, out var element))
		{
			elements.Add(element);
			return null;
		}

		suggestion = Suggestions.Closest(target, SourceIds);
		return Sequence
			? $"'{target}' names no participant: write a participant's id, msg:<n>, nodes, edges or A-->B"
			: $"'{target}' names no node, subgraph or edge of the {TypeName}: write an id the source gives, class:<name>, nodes, edges or A-->B";
	}

	/// <summary>The element of a source id, for a mark's <c>from</c> and <c>to</c>.</summary>
	public ScopeElement? Find(string sourceId) => _bySourceId.GetValueOrDefault(sourceId);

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
