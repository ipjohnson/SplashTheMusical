using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Block;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Benchmarks;

/// <summary>Whether Mermaider draws a case: its verdict and the label words its SVG lacks.</summary>
/// <param name="Renders">Whether <see cref="LenientMermaider.RenderSvg"/> returns without an exception.</param>
/// <param name="Checked">Whether STM's document model of the case gives labels to look for.</param>
/// <param name="Missing">The words of STM's labels that no <c>text</c> element of Mermaider's SVG holds.</param>
/// <param name="Unlike">
/// Why Mermaider's drawing of the case is not functionally equivalent to STM's, as <see cref="MermaiderDrawing.Unlike"/>
/// gives it, or null when it is.
/// </param>
public sealed record MermaiderVerdict(bool Renders, bool Checked, IReadOnlyList<string> Missing, string? Unlike = null)
{
	/// <summary>Whether Mermaider's SVG is a drawing of the diagram, which the benchmark set prefers its cases to be.</summary>
	public bool Draws => Renders && Missing.Count == 0;

	/// <summary>
	/// Whether Mermaider's row of a stage of the case is a budget of STM's: a case it draws has a <c>parse</c> row, and a
	/// <c>render</c> row only when it draws the case alike.
	/// </summary>
	public bool HasRow(string stage) => Draws && (stage == "parse" || Unlike is null);
}

/// <summary>
/// The rule that a case's Mermaider row measures a drawing of the diagram. Mermaider must render the case without an
/// exception, and its SVG must hold every word of the labels STM's document model has for the diagram's nodes, edges,
/// messages and entities. A word is a run of letters and digits, compared without case, so wrapping, markup, entity
/// codes and punctuation do not count as a difference. The words of the SVG are those inside its <c>text</c> elements.
/// </summary>
/// <remarks>
/// The rule reads the model of the types STM measures, <see cref="StmBenchmarks.Measured"/>, because those are the rows a
/// budget compares. A case of another type is checked only for rendering without an exception.
/// <para>
/// A case Mermaider draws can still be one it does not draw alike, as <see cref="Unlike"/> decides. Its render is then no
/// budget of STM's, and <c>docs/benchmarks/own-budget.txt</c> holds STM's render instead. The case stays in the
/// benchmark set, which <see cref="Draws(string)"/> picks.
/// </para>
/// </remarks>
public static class MermaiderDrawing
{
	/// <summary>
	/// The reasons Mermaider's drawing of a case is not functionally equivalent to STM's, each with the predicate on the
	/// case's resolved config that gives it. A case that one of them holds for has no Mermaider <c>render</c> row.
	/// </summary>
	public static readonly IReadOnlyList<(string Reason, Func<MermaidConfig, bool> Holds)> UnlikeReasons =
	[
		("look handDrawn", HandDrawn),
	];

	/// <summary>The verdict on a source.</summary>
	public static MermaiderVerdict Judge(string source)
	{
		var unlike = Unlike(source);
		string svg;
		try
		{
			svg = LenientMermaider.RenderSvg(source);
		}
		catch (Exception)
		{
			return new MermaiderVerdict(false, false, [], unlike);
		}

		var labels = Labels(source);
		if (labels is null)
		{
			return new MermaiderVerdict(true, false, [], unlike);
		}

		var drawn = TextWords(svg);
		var missing = labels.SelectMany(Words).Distinct(StringComparer.Ordinal).Where(w => !drawn.Contains(w)).ToList();
		return new MermaiderVerdict(true, true, missing, unlike);
	}

	/// <summary>Whether Mermaider draws a source, as <see cref="Judge"/> decides.</summary>
	public static bool Draws(string source) => Judge(source).Draws;

	/// <summary>
	/// The first of <see cref="UnlikeReasons"/> that holds for the config STM resolves for a source, or null when none does
	/// or STM does not parse the source.
	/// </summary>
	public static string? Unlike(string source)
	{
		if (!StmBenchmarks.Stm.TryParse(source, out var document, out _) || document is null)
		{
			return null;
		}

		var config = StmBenchmarks.Stm.ResolveStyles(document).Config;
		return UnlikeReasons.FirstOrDefault(r => r.Holds(config)).Reason;
	}

	/// <summary>
	/// Whether the resolved look is <c>handDrawn</c>, which STM draws with rough.js's outlines and fills as mermaid.js
	/// does, and Mermaider as plain shapes.
	/// </summary>
	public static bool HandDrawn(MermaidConfig config) => config.Look == "handDrawn";

	/// <summary>
	/// The labels of the diagram's nodes, edges, messages and entities in STM's document model, or <c>null</c> when STM does
	/// not parse the source or its type has no rule.
	/// </summary>
	public static IReadOnlyList<string>? Labels(string source)
	{
		if (!StmBenchmarks.Stm.TryParse(source, out var document, out _))
		{
			return null;
		}

		var labels = new List<string>();
		switch (document)
		{
			case FlowchartDocument flowchart:
				labels.AddRange(flowchart.Nodes.Where(n => n.Icon is null && n.Image is null).Select(n => n.Label));
				labels.AddRange(flowchart.Edges.Select(e => e.Label));
				labels.AddRange(flowchart.Subgraphs.Select(s => s.Title));
				break;
			case StateDocument state:
				State(state.Statements, labels);
				break;
			case ClassDocument classDocument:
				Class(classDocument.Statements, labels);
				break;
			case ErDocument er:
				Er(er.Statements, labels);
				break;
			case RequirementDocument requirement:
				foreach (var statement in requirement.Statements)
				{
					if (statement is RequirementDefinition definition)
					{
						labels.Add(definition.Name);
					}
					else if (statement is RequirementElement element)
					{
						labels.Add(element.Name);
					}
				}

				break;
			case BlockDocument block:
				Block(block.Statements, labels);
				break;
			case C4Document c4:
				C4(c4.Statements, labels);
				break;
			case SequenceDocument sequence:
				Sequence(sequence.Statements, labels);
				break;
			case ZenUmlDocument zenUml:
				ZenUml(zenUml, labels);
				break;
			case PieDocument pie:
				labels.AddRange(pie.Sections.Select(s => s.Label));
				break;
			case QuadrantDocument quadrant:
				foreach (var statement in quadrant.Statements)
				{
					if (statement is QuadrantPoint point)
					{
						labels.Add(point.Text);
					}
					else if (statement is QuadrantLabel label)
					{
						labels.Add(label.Text);
					}
				}

				break;
			case XyChartDocument xyChart:
				if (xyChart.DiagramTitle is { } title)
				{
					labels.Add(title);
				}

				foreach (var statement in xyChart.Statements)
				{
					if (statement is XyChartAxis axis)
					{
						labels.AddRange(axis.Categories ?? []);
						if (axis.Title is { } axisTitle)
						{
							labels.Add(axisTitle);
						}
					}
					else if (statement is XyChartPlot { Kind: XyChartPlotKind.Line } plot)
					{
						labels.AddRange(plot.Points.Select(p => p.Label).OfType<string>());
					}
				}

				break;
			case GanttDocument gantt:
				if (gantt.DiagramTitle is { } ganttTitle)
				{
					labels.Add(ganttTitle);
				}

				foreach (var statement in gantt.Statements)
				{
					if (statement is GanttSection section)
					{
						labels.Add(section.Name);
					}
					else if (statement is GanttTask task)
					{
						labels.Add(task.Name);
					}
				}

				break;
			case SankeyDocument sankey:
				labels.AddRange(sankey.Links.SelectMany(l => new[] { l.Source, l.Target }).Distinct(StringComparer.Ordinal));
				break;
			case VennDocument venn:
				foreach (var subset in venn.Subsets)
				{
					if (subset.Label is { Length: > 0 } label)
					{
						labels.Add(label);
					}
					else if (subset.Sets.Count == 1)
					{
						labels.Add(subset.Sets[0]);
					}
				}

				break;
			case RadarDocument radar:
				if (radar.DiagramTitle is { Length: > 0 } radarTitle)
				{
					labels.Add(radarTitle);
				}

				labels.AddRange(radar.Axes.Select(a => a.Label ?? a.Name));
				labels.AddRange(radar.Curves.Select(c => c.Label ?? c.Name));
				break;
			case RailroadDocument railroad:
				foreach (var rule in railroad.Rules)
				{
					labels.Add(rule.Name);
					Railroad(rule.Definition, labels);
				}

				break;
			default:
				return null;
		}

		return labels;
	}

	/// <summary>The words of a label, without its HTML tags and entity codes, in lower case.</summary>
	public static IEnumerable<string> Words(string text)
	{
		var plain = new StringBuilder(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			var skip = c switch
			{
				'<' => text.IndexOf('>', i + 1),
				'&' or '#' => EntityEnd(text, i),
				_ => -1,
			};
			if (skip > i)
			{
				plain.Append(' ');
				i = skip;
			}
			else
			{
				plain.Append(c);
			}
		}

		return Runs(plain.ToString());
	}

	/// <summary>The words inside the <c>text</c> elements of an SVG, with their entities decoded.</summary>
	public static IReadOnlySet<string> TextWords(string svg)
	{
		var words = new HashSet<string>(StringComparer.Ordinal);
		var depth = 0;
		var content = new StringBuilder();
		for (var i = 0; i < svg.Length; i++)
		{
			if (svg[i] != '<')
			{
				if (depth > 0)
				{
					content.Append(svg[i]);
				}

				continue;
			}

			var end = svg.IndexOf('>', i + 1);
			if (end < 0)
			{
				break;
			}

			var tag = svg.AsSpan(i + 1, end - i - 1);
			var closing = tag.StartsWith("/");
			var name = closing ? tag[1..] : tag;
			var nameEnd = name.IndexOfAny(" \t\r\n/");
			name = nameEnd < 0 ? name : name[..nameEnd];
			if (name.SequenceEqual("text"))
			{
				if (closing)
				{
					depth = Math.Max(0, depth - 1);
				}
				else if (!tag.EndsWith("/"))
				{
					depth++;
				}
			}

			content.Append(' ');
			i = end;
		}

		foreach (var word in Runs(Decode(content.ToString())))
		{
			words.Add(word);
		}

		return words;
	}

	private static string Decode(string text) => text
		.Replace("&lt;", "<", StringComparison.Ordinal)
		.Replace("&gt;", ">", StringComparison.Ordinal)
		.Replace("&quot;", "\"", StringComparison.Ordinal)
		.Replace("&#39;", "'", StringComparison.Ordinal)
		.Replace("&apos;", "'", StringComparison.Ordinal)
		.Replace("&nbsp;", " ", StringComparison.Ordinal)
		.Replace("&amp;", "&", StringComparison.Ordinal);

	/// <summary>The end of an entity code such as <c>&amp;amp;</c> or mermaid's <c>#quot;</c> and <c>#35;</c> at a place, or -1.</summary>
	private static int EntityEnd(string text, int start)
	{
		var i = start + 1;
		if (text[start] == '&' && i < text.Length && text[i] == '#')
		{
			i++;
		}

		var nameStart = i;
		while (i < text.Length && char.IsAsciiLetterOrDigit(text[i]) && i - nameStart < 10)
		{
			i++;
		}

		return i > nameStart && i < text.Length && text[i] == ';' ? i : -1;
	}

	/// <summary>The runs of letters and digits of a text, in lower case. A written <c>\n</c> separates two runs.</summary>
	private static IEnumerable<string> Runs(string text)
	{
		text = text.Replace("\\n", " ", StringComparison.Ordinal);
		var start = -1;
		for (var i = 0; i <= text.Length; i++)
		{
			var inWord = i < text.Length && char.IsLetterOrDigit(text[i]);
			if (inWord && start < 0)
			{
				start = i;
			}
			else if (!inWord && start >= 0)
			{
				yield return text[start..i].ToLowerInvariant();
				start = -1;
			}
		}
	}

	/// <summary>Each state's description, or its id when it has none, and each transition's label.</summary>
	private static void State(List<StateStatement> statements, List<string> labels)
	{
		var states = new Dictionary<string, string?>(StringComparer.Ordinal);
		var unlabelled = new HashSet<string>(StringComparer.Ordinal) { StateRef.StartOrEnd };

		void Name(string id, string? description)
		{
			if (!states.TryGetValue(id, out var known) || known is null)
			{
				states[id] = description;
			}
		}

		void Walk(List<StateStatement> list)
		{
			foreach (var statement in list)
			{
				switch (statement)
				{
					case StateDeclaration declaration:
						Name(declaration.State.Id, declaration.Description);
						break;
					case StateTransition transition:
						Name(transition.From.Id, null);
						Name(transition.To.Id, null);
						if (transition.Label is { } label)
						{
							labels.Add(label);
						}

						break;
					case StateBlock block:
						if (block.Kind != StateKind.Default)
						{
							unlabelled.Add(block.Id);
						}

						Name(block.Id, block.Description);
						if (block.Statements is { } inner)
						{
							Walk(inner);
						}

						break;
				}
			}
		}

		Walk(statements);
		labels.AddRange(states.Where(s => !unlabelled.Contains(s.Key)).Select(s => s.Value ?? s.Key));
	}

	/// <summary>Each class's label, or its name when it has none, and each relation's label.</summary>
	private static void Class(List<ClassStatement> statements, List<string> labels)
	{
		var classes = new Dictionary<string, string?>(StringComparer.Ordinal);

		void Name(string name, string? label)
		{
			if (!classes.TryGetValue(name, out var known) || known is null)
			{
				classes[name] = label;
			}
		}

		void Walk(List<ClassStatement> list)
		{
			foreach (var statement in list)
			{
				switch (statement)
				{
					case ClassDefinition definition:
						Name(definition.Name, definition.Label);
						break;
					case ClassRelation relation:
						Name(relation.From, null);
						Name(relation.To, null);
						if (relation.Label is { } label)
						{
							labels.Add(label);
						}

						break;
					case ClassNamespace ns:
						Walk(ns.Statements);
						break;
				}
			}
		}

		Walk(statements);
		labels.AddRange(classes.Select(c => c.Value ?? c.Key));
	}

	/// <summary>Each entity's alias, or its name when it has none, and each relationship's role.</summary>
	private static void Er(List<ErStatement> statements, List<string> labels)
	{
		var entities = new Dictionary<string, string?>(StringComparer.Ordinal);

		void Name(string name, string? alias)
		{
			if (!entities.TryGetValue(name, out var known) || known is null)
			{
				entities[name] = alias;
			}
		}

		void Walk(List<ErStatement> list)
		{
			foreach (var statement in list)
			{
				switch (statement)
				{
					case ErEntity entity:
						Name(entity.Name, entity.Alias);
						break;
					case ErRelationship relationship:
						Name(relationship.EntityA, null);
						Name(relationship.EntityB, null);
						labels.Add(relationship.Role);
						break;
					case ErSubgraph subgraph:
						Walk(subgraph.Statements);
						break;
				}
			}
		}

		Walk(statements);
		labels.AddRange(entities.Select(e => e.Value ?? e.Key));
	}

	/// <summary>
	/// The text of each terminal, nonterminal and special sequence of a railroad expression. A lookahead of a group is
	/// drawn as <c>(...)</c>, so the group's texts are not drawn.
	/// </summary>
	private static void Railroad(RailroadExpression expression, List<string> labels)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				labels.Add(terminal.Value);
				break;
			case RailroadNonterminal nonterminal:
				labels.Add(nonterminal.Name);
				break;
			case RailroadSpecial special:
				labels.Add(special.Text);
				break;
			case RailroadLookahead { Element: RailroadTerminal or RailroadNonterminal or RailroadSpecial or RailroadLookahead } lookahead:
				Railroad(lookahead.Element, labels);
				break;
			case RailroadSequence sequence:
				sequence.Elements.ForEach(e => Railroad(e, labels));
				break;
			case RailroadChoice choice:
				choice.Alternatives.ForEach(e => Railroad(e, labels));
				break;
			case RailroadOptional optional:
				Railroad(optional.Element, labels);
				break;
			case RailroadRepetition repetition:
				Railroad(repetition.Element, labels);
				break;
			case RailroadExclusion exclusion:
				Railroad(exclusion.Element, labels);
				Railroad(exclusion.Except, labels);
				break;
		}
	}

	/// <summary>Each block's label, or its id when it has none, and each link's label. A composite block draws no label.</summary>
	private static void Block(List<BlockStatement> statements, List<string> labels)
	{
		var blocks = new Dictionary<string, string?>(StringComparer.Ordinal);
		var composites = new HashSet<string>(StringComparer.Ordinal);

		void Name(BlockNode node)
		{
			if (node.Id.Length > 0 && (!blocks.TryGetValue(node.Id, out var known) || known is null))
			{
				blocks[node.Id] = node.Label;
			}
		}

		void Walk(List<BlockStatement> list)
		{
			foreach (var statement in list)
			{
				switch (statement)
				{
					case BlockNode node:
						Name(node);
						break;
					case BlockEdge edge:
						edge.Nodes.ForEach(Name);
						labels.AddRange(edge.Links.Select(l => l.Label).OfType<string>());
						break;
					case BlockComposite composite:
						if (composite.Header is BlockNode header)
						{
							composites.Add(header.Id);
						}

						Walk(composite.Statements);
						break;
				}
			}
		}

		Walk(statements);
		labels.AddRange(blocks.Where(b => !composites.Contains(b.Key)).Select(b => b.Value ?? b.Key));
	}

	/// <summary>The label of each element and boundary, its second positional argument, and of each relation, its third.</summary>
	private static void C4(List<C4Statement> statements, List<string> labels)
	{
		foreach (var statement in statements)
		{
			var positional = statement.Arguments.Where(a => a.Name is null).Select(a => a.Value).ToList();
			var index = statement switch
			{
				C4Element or C4Boundary => 1,
				C4Relation => 2,
				_ => -1,
			};
			if (index >= 0 && index < positional.Count)
			{
				labels.Add(positional[index]);
			}

			if (statement is C4Boundary boundary)
			{
				C4(boundary.Statements, labels);
			}
		}
	}

	/// <summary>Each participant's description, or its id when it has none, and each message's text.</summary>
	private static void Sequence(List<SequenceStatement> statements, List<string> labels)
	{
		var actors = new Dictionary<string, string?>(StringComparer.Ordinal);

		void Name(string id, string? description)
		{
			if (!actors.TryGetValue(id, out var known) || known is null)
			{
				actors[id] = description;
			}
		}

		void Walk(List<SequenceStatement> list)
		{
			foreach (var statement in list)
			{
				switch (statement)
				{
					case SequenceParticipant participant:
						Name(participant.Id, participant.Description);
						break;
					case SequenceMessage message:
						Name(message.From, null);
						Name(message.To, null);
						labels.Add(message.Text);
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

		Walk(statements);
		labels.AddRange(actors.Select(a => a.Value ?? a.Key));
	}

	/// <summary>Each declared participant's label, or its name, and each message's signature or content.</summary>
	private static void ZenUml(ZenUmlDocument document, List<string> labels)
	{
		foreach (var declaration in document.Declarations)
		{
			IEnumerable<ZenUmlParticipant> participants = declaration switch
			{
				ZenUmlParticipant participant => [participant],
				ZenUmlGroup group => group.Participants ?? [],
				_ => [],
			};
			labels.AddRange(participants.Select(p => p.Label ?? p.Name).OfType<string>());
		}

		void Walk(IEnumerable<ZenUmlStatement> list)
		{
			foreach (var statement in list)
			{
				if (statement is ZenUmlMessage message)
				{
					if (message.Signature is { } signature)
					{
						labels.Add(signature);
					}

					Walk(message.Statements ?? []);
				}
				else if (statement is ZenUmlAsyncMessage { Content: { } content })
				{
					labels.Add(content);
				}
			}
		}

		Walk(document.Statements);
	}
}
