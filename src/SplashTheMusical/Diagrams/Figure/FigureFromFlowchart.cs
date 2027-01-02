using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Converts a flowchart into a figure that an author can finish, for <c>stm figure --from-flowchart</c>. A node becomes a
/// block, the chain <see cref="FlowchartChain"/> finds becomes the path, and every other node goes to a side with its
/// edges. What a figure has no place for gets a warning. <c>docs/figure.md</c> gives the rules under From a flowchart.
/// </summary>
internal sealed class FigureFromFlowchart
{
	/// <summary>The classes that say a role by their name, in lower case, each with its tone.</summary>
	private static readonly (string Name, DiagramTone Tone)[] RoleClasses = BuildRoleClasses();

	private static (string Name, DiagramTone Tone)[] BuildRoleClasses() =>
	[
		("plain", DiagramTone.Plain),
		("active", DiagramTone.Active),
		("ask", DiagramTone.Ask),
		("good", DiagramTone.Good),
		("done", DiagramTone.Good),
		("success", DiagramTone.Good),
		("muted", DiagramTone.Muted),
		("idle", DiagramTone.Muted),
		("other", DiagramTone.Other),
		("blocked", DiagramTone.Fail),
		("fail", DiagramTone.Fail),
		("failed", DiagramTone.Fail),
		("failure", DiagramTone.Fail),
		("error", DiagramTone.Fail),
	];

	/// <summary>The classes of a node or an edge that failed, in lower case.</summary>
	private static readonly string[] FailClasses = BuildFailClasses();

	private static string[] BuildFailClasses() => ["fail", "failed", "failure", "error"];

	private readonly FlowchartDocument _flowchart;
	private readonly List<MermaidDiagnostic> _problems;
	private readonly FigureDocument _figure = new();
	private readonly List<Block> _blocks = [];
	private readonly List<FlowchartLink> _links = [];

	/// <summary>Each edge that is drawn, with the blocks it ends at, or -1.</summary>
	private readonly List<(FlowchartEdge Edge, int From, int To)> _ends = [];

	/// <summary>The index in <see cref="_blocks"/> of each node by its id.</summary>
	private readonly Dictionary<string, int> _blockOf = new(StringComparer.Ordinal);
	private readonly Dictionary<string, FlowchartSubgraph> _groups = new(StringComparer.Ordinal);

	/// <summary>The names the blocks have, each with the number the last block of that name got.</summary>
	private readonly Dictionary<string, int> _names = new(StringComparer.Ordinal);
	private readonly HashSet<string> _defined = new(StringComparer.Ordinal);

	private FigureFromFlowchart(FlowchartDocument flowchart, List<MermaidDiagnostic> problems)
	{
		_flowchart = flowchart;
		_problems = problems;
	}

	/// <summary>
	/// The figure of <paramref name="flowchart"/>, which parses once it is written, or <c>null</c> with an error when the
	/// flowchart has no node. Each thing that is not kept is a warning in <paramref name="problems"/>, without a place,
	/// because a flowchart's document has none.
	/// </summary>
	public static FigureDocument? Convert(FlowchartDocument flowchart, List<MermaidDiagnostic> problems) =>
		new FigureFromFlowchart(flowchart, problems).Run();

	private FigureDocument? Run()
	{
		ReadFrame();
		ReadNodes();
		if (_blocks.Count == 0)
		{
			_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, "The flowchart has no node, and a figure's path needs a block.", 0, 0) { Code = FigureProblems.NoArrangement });
			return null;
		}

		ReadEdges();
		FindAny();
		WarnOfParts();
		WarnOfEdges();
		var path = FlowchartChain.Find(_blocks.Count, _links);
		PickSides(path);
		WritePath(path);
		WriteSides();
		WriteNotes();
		WarnOfStyles();
		return _figure;
	}

	// ---- The frame ----

	/// <summary>Keeps the title, the accessibility text and the annotations of the whole flowchart.</summary>
	private void ReadFrame()
	{
		_figure.FigureTitle = Clean(_flowchart.Title) ?? Clean(_flowchart.AccessibilityTitle);
		_figure.Subtitle = Clean(_flowchart.AccessibilityDescription);
		foreach (var annotation in _flowchart.DiagramAnnotations)
		{
			if (annotation.Ignored || Clean(annotation.Value) is not { } value)
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "title":
					_figure.FigureTitle = value;
					break;
				case "subtitle":
					_figure.Subtitle = value;
					break;
				case "source":
					_figure.Sources.Add(value);
					break;
				case "leftout":
					_figure.LeftOut.Add(value);
					break;
				case "note":
					_figure.Notes.Add(NoteOf(value));
					break;
				case "look":
					_figure.DiagramAnnotations = [new MermaidAnnotation("look", value)];
					break;
			}
		}

		if (_flowchart.FrontMatterConfig is not null || _flowchart.Directives.Count > 0)
		{
			NotKept("The config of the front matter and of the directives is not kept, because it says how the flowchart is drawn.");
		}

		if (_flowchart.FrontMatterAnimation is not null)
		{
			NotKept("The animation is not kept, because it names the flowchart's nodes.");
		}
	}

	// ---- The nodes and the edges ----

	private void ReadNodes()
	{
		// mermaid.js draws a subgraph with no member as a node, which has the subgraph's title.
		var empty = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in _flowchart.Subgraphs)
		{
			if (group.Nodes.Count > 0)
			{
				_groups[group.Id] = group;
			}
			else
			{
				_ = empty.Add(group.Id);
			}
		}

		foreach (var node in _flowchart.Nodes)
		{
			if (!_groups.ContainsKey(node.Id) && !empty.Contains(node.Id))
			{
				AddBlock(node.Id, node.Label, node.LabelType, node.Classes);
			}
		}

		foreach (var group in _flowchart.Subgraphs)
		{
			if (group.Nodes.Count == 0)
			{
				AddBlock(group.Id, group.Title, group.LabelType, group.Classes);
			}
		}
	}

	private void AddBlock(string id, string label, FlowchartLabelType type, List<string> classes)
	{
		var (name, sentence) = NameAndSentence(Lines(label, type));
		var code = FigureReader.Code(name);
		name = Clean((code ?? name).Replace('"', '\'')) ?? Clean(id.Replace('"', '\'')) ?? "block";
		_blockOf[id] = _blocks.Count;
		_blocks.Add(new Block(name, code is not null, sentence, classes));
	}

	/// <summary>Names the links, tooltips and images of the nodes, which a figure has no place for.</summary>
	private void WarnOfParts()
	{
		foreach (var node in _flowchart.Nodes)
		{
			if (_blockOf.ContainsKey(node.Id))
			{
				WarnOfParts(node);
			}
		}
	}

	private void WarnOfParts(FlowchartNode node)
	{
		var name = _blocks[_blockOf[node.Id]].Name;
		if (node.Link is { } link)
		{
			NotKept($"The link of '{name}' to {link} is not kept, because a block has none. Name the page in a 'source:' line if a reader should go there.");
		}

		if (Clean(node.Tooltip) is { } tooltip)
		{
			NotKept($"The tooltip of '{name}', '{tooltip}', is not kept. Write it as the block's sentence or as a 'note:' under it.");
		}

		if (node.Image is not null)
		{
			NotKept($"The image of '{name}' is not kept, because a block has none.");
		}
	}

	private void ReadEdges()
	{
		foreach (var edge in _flowchart.Edges)
		{
			// An invisible edge moves nodes and draws nothing.
			if (edge.Stroke == FlowchartStroke.Invisible)
			{
				continue;
			}

			var from = EndOf(edge.Start, isSource: true);
			var to = EndOf(edge.End, isSource: false);
			_ends.Add((edge, from, to));
			if (JoinsItself(edge, from, to))
			{
				continue;
			}

			var text = Join(Lines(edge.Label, edge.LabelType));
			var fails = HasClass(edge.Classes) || HasClass(_blocks[to].Classes) || FailureWords.Says(text) || FailureWords.Ends(_blocks[to].Name);
			var both = edge.Type is FlowchartEdgeType.DoublePoint or FlowchartEdgeType.DoubleCircle or FlowchartEdgeType.DoubleCross;
			_links.Add(new FlowchartLink(from, to, text, fails, both));
		}

		foreach (var link in _links)
		{
			if (link.From != link.To)
			{
				var to = _blocks[link.To];
				_blocks[link.From].HasNext = true;
				to.HasNext |= link.Both;
				to.IsReached = true;
			}
		}
	}

	private bool IsOfGroup(FlowchartEdge edge) => _groups.ContainsKey(edge.Start) || _groups.ContainsKey(edge.End);

	/// <summary>Whether the edge of a subgraph leads to no other block, so the figure has none for it.</summary>
	private bool JoinsItself(FlowchartEdge edge, int from, int to) =>
		from < 0 || to < 0 || (IsOfGroup(edge) && (from == to || edge.Start == edge.End));

	/// <summary>Names each edge that the figure has in another form or not at all.</summary>
	private void WarnOfEdges()
	{
		foreach (var (edge, from, to) in _ends)
		{
			if (JoinsItself(edge, from, to))
			{
				NotKept($"The edge '{NameOf(edge.Start)} -> {NameOf(edge.End)}' is not kept, because it joins a subgraph to itself.");
				continue;
			}

			if (IsOfGroup(edge))
			{
				NotKept($"The edge '{NameOf(edge.Start)} -> {NameOf(edge.End)}' joins a subgraph, which a figure has no block for. It is '{_blocks[from].Name} -> {_blocks[to].Name}' in the figure. Check that it is what the edge meant.");
			}

			if (edge.Type == FlowchartEdgeType.Open)
			{
				NotKept($"The edge '{_blocks[from].Name} -> {_blocks[to].Name}' had no arrowhead, and a figure's edge has one. Check that it points the right way.");
			}
		}
	}

	private static bool HasClass(List<string> classes)
	{
		foreach (var name in classes)
		{
			if (Array.IndexOf(FailClasses, name.ToLowerInvariant()) >= 0)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The block an edge ends at. For a subgraph it is the one the edge most likely meant: the last member that leads to no
	/// other member for a source, and the first one that no other member leads to for a target.
	/// </summary>
	private int EndOf(string id, bool isSource)
	{
		if (_blockOf.TryGetValue(id, out var block))
		{
			return block;
		}

		var members = new List<string>();
		AddMembers(id, members);
		var inside = new HashSet<string>(members, StringComparer.Ordinal);
		var passed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var edge in _flowchart.Edges)
		{
			if (edge.Stroke != FlowchartStroke.Invisible && edge.Start != edge.End && inside.Contains(edge.Start) && inside.Contains(edge.End))
			{
				_ = passed.Add(isSource ? edge.Start : edge.End);
			}
		}

		var fallback = -1;
		for (var i = 0; i < members.Count; i++)
		{
			var member = members[isSource ? members.Count - 1 - i : i];
			var at = _blockOf[member];
			if (!passed.Contains(member))
			{
				return at;
			}

			fallback = fallback < 0 ? at : fallback;
		}

		return fallback;
	}

	/// <summary>Adds the nodes of a subgraph and of those inside it, in the order of the source's nodes.</summary>
	private void AddMembers(string id, List<string> members)
	{
		var open = new List<string> { id };
		var seen = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < open.Count; i++)
		{
			foreach (var member in _groups[open[i]].Nodes)
			{
				if (!seen.Add(member))
				{
					continue;
				}

				if (_groups.ContainsKey(member))
				{
					open.Add(member);
				}
				else if (_blockOf.ContainsKey(member))
				{
					members.Add(member);
				}
			}
		}

		members.Sort((a, b) => _blockOf[a].CompareTo(_blockOf[b]));
	}

	private string NameOf(string id) =>
		_blockOf.TryGetValue(id, out var block) ? _blocks[block].Name : TitleOf(_groups[id]) ?? id;

	// ---- The places ----

	/// <summary>
	/// Marks each node that stands for any state: its name says so, nothing leads to it, and each of its edges goes to an
	/// end.
	/// </summary>
	private void FindAny()
	{
		foreach (var block in _blocks)
		{
			block.IsAny = !block.IsReached && block.HasNext && IsAnyState(block.Name);
		}

		foreach (var link in _links)
		{
			if (_blocks[link.From].IsAny && (link.Both || _blocks[link.To].HasNext))
			{
				_blocks[link.From].IsAny = false;
			}
		}

		for (var i = _links.Count - 1; i >= 0; i--)
		{
			var link = _links[i];
			link.FromAny = _blocks[link.From].IsAny;
			if (link.FromAny && link.From == link.To)
			{
				_links.RemoveAt(i);
			}
		}

		foreach (var block in _blocks)
		{
			if (block.IsAny)
			{
				if (block.Sentence is { } sentence)
				{
					NotKept($"The sentence of '{block.Name}', '{sentence}', is not kept, because the node is 'any' in the figure.");
				}

				continue;
			}

			NameBlock(block);
		}
	}

	/// <summary>Whether the name is such as <c>any state</c>, <c>From every state</c> or <c>(all states)</c>.</summary>
	private static bool IsAnyState(string name)
	{
		var words = new List<string>();
		foreach (var part in name.Split(' '))
		{
			var word = part.Trim('(', ')', '*', '.', '[', ']', '<', '>').ToLowerInvariant();
			if (word.Length > 0 && !(words.Count == 0 && word is "from" or "in" or "at") && word is not "other")
			{
				words.Add(word);
			}
		}

		return words.Count is 1 or 2
			&& words[0] is "any" or "every" or "all" or "each" or "anywhere"
			&& (words.Count == 1
				? words[0] is "any" or "anywhere"
				: words[1] is "state" or "states" or "status" or "step" or "steps" or "stage" or "stages" or "phase" or "point" or "time" or "node");
	}

	/// <summary>Gives a block a name that no block before it has.</summary>
	private void NameBlock(Block block)
	{
		if (_names.TryAdd(block.Name, 1))
		{
			return;
		}

		var name = block.Name;
		var number = _names[name];
		string free;
		do
		{
			number++;
			free = $"{name} {number}";
		}
		while (_names.ContainsKey(free));

		_names[name] = number;
		_names.Add(free, 1);
		block.Name = free;
		Warn(FigureProblems.DuplicateName, $"Another node is labelled '{name}' too, and a name stands once in a figure. This one is '{free}'. Give it a name that tells the two apart.");
	}

	/// <summary>
	/// Puts each block that is not on the path at a side. A failure leads to the ones at the right, through other blocks
	/// too, and what can happen in any state ends early, so it is there as well. Every other block is at the left.
	/// </summary>
	private void PickSides(List<int> path)
	{
		foreach (var index in path)
		{
			_blocks[index].OnPath = true;
		}

		// Beside the path a name such as 'Display error message' is enough. On it, it may be a step such as 'Check error rate'.
		foreach (var link in _links)
		{
			link.Fails |= !_blocks[link.To].OnPath && FailureWords.Says(_blocks[link.To].Name);
		}

		var next = new List<int>[_blocks.Count];
		for (var i = 0; i < next.Length; i++)
		{
			next[i] = [];
		}

		var failed = new List<int>();
		foreach (var link in _links)
		{
			next[link.From].Add(link.To);
			if (link.Fails && !_blocks[link.To].AfterFailure)
			{
				_blocks[link.To].AfterFailure = true;
				if (!_blocks[link.To].OnPath)
				{
					failed.Add(link.To);
				}
			}
		}

		for (var i = 0; i < failed.Count; i++)
		{
			foreach (var to in next[failed[i]])
			{
				if (!_blocks[to].AfterFailure && !_blocks[to].OnPath)
				{
					_blocks[to].AfterFailure = true;
					failed.Add(to);
				}
			}
		}

		foreach (var link in _links)
		{
			var to = _blocks[link.To];
			to.AtRight |= link.FromAny || to.AfterFailure;
		}
	}

	// ---- The figure ----

	private void WritePath(List<int> path)
	{
		var figurePath = new FigurePath();
		_figure.Path = figurePath;
		for (var i = 0; i < path.Count; i++)
		{
			if (i > 0)
			{
				figurePath.Hops.Add(new FigureHop(EventOf(HopLink(path[i - 1], path[i]))));
			}

			figurePath.Blocks.Add(BlockOf(_blocks[path[i]]));
		}
	}

	/// <summary>Takes the edge that is the hop between two blocks of the path: the first one that is no failure.</summary>
	private FlowchartLink HopLink(int from, int to)
	{
		FlowchartLink? hop = null;
		foreach (var link in _links)
		{
			if (link.From == from && link.To == to && (hop is null || (hop.Fails && !link.Fails)))
			{
				hop = link;
			}
		}

		hop!.IsHop = true;
		return hop;
	}

	/// <summary>
	/// The text of a hop's edge as an event. An event holds no <c> > </c>, does not start with <c>></c>, and is not in
	/// round brackets as a whole, because its line reads those as a point.
	/// </summary>
	private static string? EventOf(FlowchartLink link)
	{
		var text = link.Text;
		while (text is not null && (text[0] == '>' || (text[0] == '(' && text[^1] == ')')))
		{
			if (text[0] == '>')
			{
				var atLeast = text.StartsWith(">=", StringComparison.Ordinal);
				var rest = text.TrimStart('>', '=', ' ');
				text = rest.Length > 0 && char.IsAsciiDigit(rest[0]) ? (atLeast ? "at least " : "more than ") + rest : Clean(rest);
			}
			else if (text.IndexOf('(', 1) < 0 && text.IndexOf(')') == text.Length - 1)
			{
				text = Clean(text[1..^1]);
			}
			else
			{
				text += ".";
			}
		}

		while (text is not null && text.Contains(" > ", StringComparison.Ordinal))
		{
			text = text.Replace(" > ", " >", StringComparison.Ordinal);
		}

		return text;
	}

	private void WriteSides()
	{
		foreach (var block in _blocks)
		{
			if (!block.OnPath && !block.IsAny)
			{
				SideOf(block.AtRight).Blocks.Add(BlockOf(block));
			}
		}

		foreach (var link in _links)
		{
			var (from, to) = (_blocks[link.From], _blocks[link.To]);
			if (link.IsHop)
			{
				// The hop is the way there, and an edge with two arrowheads has a way back too.
				if (link.Both)
				{
					SideOf(link.Fails).Edges.Add(Edge(to, from, link, both: false));
				}

				continue;
			}

			SideOf(!to.OnPath ? to.AtRight : !from.OnPath && !from.IsAny ? from.AtRight : link.Fails || from.IsAny).Edges.Add(Edge(from, to, link, link.Both));
		}
	}

	private FigureSide SideOf(bool right) => right ? _figure.Right ??= new FigureSide() : _figure.Left ??= new FigureSide();

	private static FigureChain Edge(Block from, Block to, FlowchartLink link, bool both) => new()
	{
		Kind = link.Fails ? "fail" : null,
		Text = link.Text,
		Stops = [new FigureStop([End(from)]), new FigureStop([End(to)], both)],
	};

	private static FigureEnd End(Block block) => block.IsAny ? new FigureEnd(FigureEndKind.Any, []) : new FigureEnd(FigureEndKind.Block, [block.Name]);

	private FigureBlock BlockOf(Block block)
	{
		var written = new FigureBlock { Names = [new FigureName(block.Name, block.IsCode)], Sentence = block.Sentence };
		foreach (var name in block.Classes)
		{
			AddClass(written, name);
		}

		// The role 'end' has the tone good, which a block that a failure leads to and that has no role would be drawn in.
		if (!block.HasNext && block.IsReached && !written.Wait && (!block.AfterFailure || written.Role is not null))
		{
			written.End = true;
		}

		return written;
	}

	/// <summary>Gives a block the role or the mark that a class of its node names, and defines it once.</summary>
	private void AddClass(FigureBlock block, string name)
	{
		// A click statement adds the class clickable, and default is every node's.
		if (name is "clickable" or "default" || block.Marks.Contains(name))
		{
			return;
		}

		var lower = name.ToLowerInvariant();
		if (lower is "wait" or "waiting")
		{
			block.Wait = true;
			return;
		}

		foreach (var (role, tone) in RoleClasses)
		{
			if (role != lower)
			{
				continue;
			}

			if (block.Role is { } other)
			{
				if (other != name)
				{
					NotKept($"The class '{name}' of '{block.Display}' is not kept, because a block has one role, and this one has '{other}'.");
				}

				return;
			}

			block.Role = name;
			if (_defined.Add(name))
			{
				_figure.Roles.Add(new FigureDefinition(name, tone));
			}

			return;
		}

		block.Marks.Add(name);
		if (_defined.Add(name))
		{
			var words = Clean(name.Replace('-', ' ').Replace('_', ' ')) ?? name;
			_figure.Marks.Add(new FigureDefinition(name, null, words));
			Warn(FigureProblems.MarkWithoutWords, $"The class '{name}' is a mark, and its words are its name. Write what it says of a block, 'mark {name}: <what it says>', or make it a role with a tone, 'role {name} = <tone>: <what it says>'.");
		}
	}

	/// <summary>Writes each note above a statement with the name of its part, and the title of each subgraph with what it holds.</summary>
	private void WriteNotes()
	{
		if (FlowchartAnnotations.AnyOfParts(_flowchart))
		{
			foreach (var note in FlowchartNotes.Of(_flowchart, closed: []))
			{
				var read = note.ToFrameNote();
				if (Clean(read.Heading is null ? read.Text : $"{read.Heading}: {read.Text}") is { } line)
				{
					_figure.Notes.Add(NoteOf(line));
				}
			}
		}

		foreach (var group in _flowchart.Subgraphs)
		{
			if (group.Nodes.Count == 0 || TitleOf(group) is not { } title)
			{
				continue;
			}

			// mermaid.js lists the members in an order of its own. Here they stand in the source's, and groups after nodes.
			var members = group.Nodes.FindAll(id => _groups.ContainsKey(id) || _blockOf.ContainsKey(id));
			members.Sort((a, b) => _blockOf.GetValueOrDefault(a, _blocks.Count).CompareTo(_blockOf.GetValueOrDefault(b, _blocks.Count)));
			_figure.Notes.Add(NoteOf(title + ": " + string.Join(", ", members.ConvertAll(NameOf))));
			NotKept($"The subgraph '{title}' is not kept, because a figure with a main path has no groups. Its title and what it holds are in a note.");
		}
	}

	/// <summary>A note as its line reads: what stands before the first colon is its heading.</summary>
	private static FigureText NoteOf(string line)
	{
		// A line that starts with %% is a comment.
		var text = line.StartsWith("%%", StringComparison.Ordinal) ? Clean(line.TrimStart('%')) ?? "-" : line;
		var colon = FigureSyntax.HeadingEnd(text);
		return colon < 0 || Clean(text[..colon]) is not { } heading
			? new FigureText(null, text)
			: new FigureText(heading, Clean(text[(colon + 1)..]) ?? "");
	}

	/// <summary>One warning for every style, because a figure takes none.</summary>
	private void WarnOfStyles()
	{
		var hasStyles = _flowchart.DefaultEdgeStyles is not null;
		foreach (var definition in _flowchart.Classes)
		{
			hasStyles |= definition.Styles.Count > 0;
		}

		foreach (var node in _flowchart.Nodes)
		{
			hasStyles |= node.Styles.Count > 0;
		}

		foreach (var edge in _flowchart.Edges)
		{
			hasStyles |= edge.Styles is not null;
		}

		if (hasStyles)
		{
			NotKept("The styles of classDef, style and linkStyle are not kept, because a figure holds no colour. Where a colour said something, say it with a role or a kind and its tone.");
		}
	}

	// ---- Text ----

	/// <summary>The lines of a label as a browser shows them, without the empty ones.</summary>
	private static List<string> Lines(string label, FlowchartLabelType type)
	{
		var lines = new List<string>();
		foreach (var runs in FlowchartLabelText.Lines(label, type, html: true))
		{
			var line = new StringBuilder();
			foreach (var run in runs)
			{
				_ = line.Append(run.Text);
			}

			if (Clean(line.ToString()) is { } text)
			{
				lines.Add(text);
			}
		}

		return lines;
	}

	private static string? Join(List<string> lines) => lines.Count == 0 ? null : string.Join(' ', lines);

	private static string? TitleOf(FlowchartSubgraph group) => Join(Lines(group.Title, group.LabelType));

	/// <summary>
	/// The name and the sentence of a label: what stands before and after its first colon, or its first line and the
	/// others. Fewer than two words after a colon, or three after a line break, are part of the name, and so are lines in
	/// round brackets.
	/// </summary>
	private static (string Name, string? Sentence) NameAndSentence(List<string> lines)
	{
		var whole = Join(lines) ?? "";
		var colon = FigureSyntax.ColonIn(whole, quotes: false);
		if (colon > 0 && Clean(whole[..colon]) is { } name && Clean(whole[(colon + 1)..]) is { } sentence && WordsIn(sentence) > 1)
		{
			return (name, sentence);
		}

		if (colon < 0 && lines.Count > 1)
		{
			var rest = string.Join(' ', lines.GetRange(1, lines.Count - 1));
			if (WordsIn(rest) > 2 && rest[0] != '(')
			{
				return (lines[0], rest);
			}
		}

		return (whole, null);
	}

	private static int WordsIn(string text)
	{
		var words = 1;
		foreach (var c in text)
		{
			words += c == ' ' ? 1 : 0;
		}

		return words;
	}

	/// <summary>
	/// The text on one line with one space between its words, or <c>null</c> when it is empty. <c>%%{</c>, which starts a
	/// directive wherever it stands, gets a space.
	/// </summary>
	private static string? Clean(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var clean = new StringBuilder(text.Length);
		foreach (var c in text)
		{
			if (!Parsing.PreambleParser.IsSpace(c) && c != (char)0x85)
			{
				_ = clean.Append(c);
			}
			else if (clean.Length > 0 && clean[^1] != ' ')
			{
				_ = clean.Append(' ');
			}
		}

		var one = clean.ToString().Trim(' ').Replace("%%{", "%% {", StringComparison.Ordinal);
		return one.Length == 0 ? null : one;
	}

	private void NotKept(string message) => Warn(FigureProblems.NotKept, message);

	private void Warn(string code, string message) =>
		_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, 0, 0) { Code = code });

	/// <summary>A node on its way to a block.</summary>
	private sealed class Block(string name, bool isCode, string? sentence, List<string> classes)
	{
		public string Name { get; set; } = name;

		public bool IsCode { get; } = isCode;

		public string? Sentence { get; } = sentence;

		public List<string> Classes { get; } = classes;

		/// <summary>Whether an edge leaves it for another block.</summary>
		public bool HasNext { get; set; }

		/// <summary>Whether an edge of another block leads to it.</summary>
		public bool IsReached { get; set; }

		/// <summary>Whether it stands for any state, and so is <c>any</c> and no block.</summary>
		public bool IsAny { get; set; }

		public bool OnPath { get; set; }

		/// <summary>Whether a failure leads to it, through other blocks beside the path too.</summary>
		public bool AfterFailure { get; set; }

		public bool AtRight { get; set; }
	}
}

/// <summary>An edge of a flowchart between two blocks, by their index.</summary>
internal sealed class FlowchartLink(int from, int to, string? text, bool fails, bool both)
{
	public int From { get; } = from;

	public int To { get; } = to;

	public string? Text { get; } = text;

	/// <summary>Whether it says that something went wrong.</summary>
	public bool Fails { get; set; } = fails;

	/// <summary>Whether it has an arrowhead at each end.</summary>
	public bool Both { get; } = both;

	/// <summary>Whether it starts at the node that stands for any state.</summary>
	public bool FromAny { get; set; }

	/// <summary>Whether it is a hop of the path, which no other line repeats.</summary>
	public bool IsHop { get; set; }
}

/// <summary>Whether a text says that something failed.</summary>
internal static class FailureWords
{
	private static readonly string[] Words = BuildWords();

	private static string[] BuildWords() => ["fail", "fails", "failed", "failing", "failure", "failures", "error", "errors"];

	/// <summary>Whether a word such as <c>failed</c> stands in the text, and none such as <c>no</c> in the two before it.</summary>
	public static bool Says(string? text) => text is not null && Find(text, last: false);

	/// <summary>Whether the text ends in such a word, as <c>Build failed</c> does and <c>Error rate</c> does not.</summary>
	public static bool Ends(string text) => Find(text, last: true);

	private static bool Find(string text, bool last)
	{
		var says = false;

		// How many words from here on a word such as 'no' still turns around.
		var negated = 0;
		var at = 0;
		while (at < text.Length)
		{
			if (!char.IsLetterOrDigit(text[at]))
			{
				negated = text[at] == ' ' ? negated : 0;
				at++;
				continue;
			}

			var start = at;
			while (at < text.Length && char.IsLetterOrDigit(text[at]))
			{
				at++;
			}

			var word = text[start..at].ToLowerInvariant();
			if (word is "no" or "not" or "without" or "never" or "zero" or "0")
			{
				negated = 2;
				says &= !last;
				continue;
			}

			var isFailure = negated == 0 && Array.IndexOf(Words, word) >= 0;
			says = last ? isFailure : says || isFailure;
			negated = Math.Max(negated - 1, 0);
		}

		return says;
	}
}
