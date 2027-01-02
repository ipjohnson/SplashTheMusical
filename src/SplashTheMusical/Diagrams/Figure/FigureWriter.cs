using System.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Writes a figure's body, the inverse of <see cref="FigureReader"/>, in one order: the frame's first lines, the
/// definitions, the row, the path, the sides with their blocks before their edges, the outcomes, the questions, the trace,
/// the stages, the tracks with their edges last, the table, the clock, the strip, the panels, the lanes with their spans
/// before their moments, the counts, the callouts, the map, its routes, the chains of blocks inside blocks with their edges last, what
/// <c>blocks:</c> says of them, the notes, the sources and what was left out.
/// </summary>
internal sealed class FigureWriter(FigureDocument document, StringBuilder output)
{
	private const string Indent = "  ";
	private const string RowIndent = "    ";

	/// <exception cref="ArgumentException">A text or a name of a document that no parse made cannot be written so that it reads back as itself.</exception>
	public void Write()
	{
		Line("", document.FigureTitle is { } title ? FigureDocument.Type + " " + Text(title) : FigureDocument.Type);
		Frame("subtitle", document.Subtitle);
		if (document.Direction == FigureDirection.Right)
		{
			Line("", "direction: right");
		}

		if (document.Roles.Count + document.Kinds.Count + document.Marks.Count > 0 || document.PointWords is not null)
		{
			_ = output.Append('\n');
			Define("role", document.Roles, Name);
			Define("kind", document.Kinds, KindName);
			Define("mark", document.Marks, Name);
			Frame("point", document.PointWords?.Words);
		}

		if (document.Row is { } row)
		{
			Part("row", row.Heading);
			Blocks(row.Blocks, inPath: false);
			Notes(Indent, row.Notes);
		}

		if (document.Path is { } path)
		{
			Part("path", path.Heading);
			for (var i = 0; i < path.Blocks.Count; i++)
			{
				if (i > 0 && i <= path.Hops.Count)
				{
					Hop(path.Hops[i - 1]);
				}

				Block(path.Blocks[i], inPath: true);
			}
		}

		Side("left", document.Left);
		Side("right", document.Right);
		Questions();
		Tracks();
		Lanes();
		Map();
		Nests();
		if (document.Notes.Count > 0)
		{
			Part("notes", null);
			foreach (var note in document.Notes)
			{
				Row(Indent, note);
			}
		}

		if (document.Sources.Count + document.LeftOut.Count > 0)
		{
			_ = output.Append('\n');
			foreach (var source in document.Sources)
			{
				Frame("source", source);
			}

			foreach (var leftOut in document.LeftOut)
			{
				Frame("leftout", leftOut);
			}
		}
	}

	private void Questions()
	{
		if (document.Outcomes is { } outcomes)
		{
			Part("outcomes", outcomes.Heading);
			Blocks(outcomes.Blocks, inPath: false);
		}

		if (document.Questions is { } questions)
		{
			Part("questions", questions.Heading);
			foreach (var question in questions.Questions)
			{
				Line(Indent, Words(question.Text, question.Text.EndsWith(':')));
				foreach (var answer in question.Answers)
				{
					Answer(answer);
				}
			}
		}

		if (document.Trace is { } trace)
		{
			var words = Words(trace.Answer, FigureSyntax.ColonIn(trace.Answer, quotes: true) >= 0);
			_ = output.Append('\n');
			Line("", FigureSyntax.Trace + " " + Headed(words, trace.Text));
		}
	}

	private void Answer(FigureAnswer answer)
	{
		var words = Words(answer.Words, FigureSyntax.ColonIn(answer.Words, quotes: true) >= 0);
		var line = Headed(words + " -> " + End(answer.Outcome), answer.Text);
		if (FigureSyntax.ArrowIn(line, 0, out var length) != words.Length + 1 || length != 2)
		{
			throw new ArgumentException($"The answer {answer.Words} of a figure would read with other words.", nameof(answer));
		}

		Line(RowIndent, line);
	}

	/// <summary>The head and its text, when the head ends at the colon between them.</summary>
	private static string Headed(string head, string? text)
	{
		var line = head + After(text);
		return FigureSyntax.ColonIn(line, quotes: true) == (text is null ? -1 : head.Length)
			? line
			: throw new ArgumentException($"The line {line} of a figure would read with another head.", nameof(head));
	}

	/// <summary>The words of a question or an answer, in double quotes where their line could read them as something else.</summary>
	/// <param name="endsHead">Whether the words hold a colon that their line would read.</param>
	private static string Words(string words, bool endsHead)
	{
		_ = Text(words);
		var needsQuotes = endsHead
			|| words.StartsWith('"')
			|| words.StartsWith("%%", StringComparison.Ordinal)
			|| FigureSyntax.ArrowIn(words, 0, out _) >= 0;
		return !needsQuotes ? words
			: words.Contains('"') ? throw new ArgumentException($"The words {words} of a figure need double quotes and hold one.", nameof(words))
			: "\"" + words + "\"";
	}

	private void Frame(string word, string? text)
	{
		if (text is not null)
		{
			Line("", word + After(text));
		}
	}

	private void Define(string word, List<FigureDefinition> definitions, Func<string, string> name)
	{
		foreach (var definition in definitions)
		{
			var tone = definition.Tone is { } given ? " = " + FigureSyntax.WordOf(given) : "";
			Line("", word + " " + name(definition.Name) + tone + After(definition.Words));
		}
	}

	private void Part(string word, string? heading)
	{
		_ = output.Append('\n');
		Line("", word + ":" + (heading is null ? "" : " " + Text(heading)));
	}

	private void Side(string word, FigureSide? side)
	{
		if (side is null)
		{
			return;
		}

		Part(word, side.Heading);
		Blocks(side.Blocks, inPath: false);
		foreach (var edge in side.Edges)
		{
			if (edge is FigureJoin join)
			{
				Join(join);
			}
			else if (edge is FigureChain chain)
			{
				Chain(chain);
			}
		}
	}

	private void Tracks()
	{
		var stages = new Dictionary<string, FigureName>(StringComparer.Ordinal);
		if (document.Stages is { } given)
		{
			Part("stages", given.Heading);
			foreach (var stage in given.Stages)
			{
				Line(Indent, BlockName(stage.Name) + After(stage.Words));
				foreach (var held in stage.Stages)
				{
					Line(RowIndent, BlockName(held.Name) + After(held.Words));
				}
			}

			foreach (var stage in given.InOrder())
			{
				stages[stage.Name.Text] = stage.Name;
			}
		}

		foreach (var track in document.Tracks)
		{
			_ = output.Append('\n');
			Line("", FigureSyntax.Track + " " + BlockName(track.Name) + After(track.Sentence));
			foreach (var station in track.Stations)
			{
				var (name, own) = (stages.GetValueOrDefault(station.Stage), station.Block.Names[0]);
				var isRenamed = name is null || own.Text != name.Text || own.Code != name.Code;
				Station(StageName(station.Stage) + (isRenamed ? FigureSyntax.As + BlockName(own) : ""), station.Block);
				if (station.Beside is { } beside)
				{
					Station(FigureSyntax.Beside + " " + StageName(station.Stage) + FigureSyntax.As + BlockName(beside.Names[0]), beside);
				}
			}

			foreach (var edge in track.Edges)
			{
				Chain(edge);
			}
		}

		if (document.Table is { } table)
		{
			Part("table", table.Heading);
			foreach (var row in table.Rows)
			{
				TableRow(row);
			}
		}
	}

	private void Lanes()
	{
		if (document.Clock is not { } clock)
		{
			return;
		}

		_ = output.Append('\n');
		Line("", FigureSyntax.Time + " " + clock.Text());
		if (document.Strip is { } strip)
		{
			_ = output.Append('\n');
			Line("", Headed(FigureSyntax.Strip + " " + BlockName(strip.Name), strip.Sentence));
			Spans(Indent, strip.Spans, clock);
		}

		if (document.Panels is { } panels)
		{
			Part(FigureSyntax.Panels, panels.Heading);
			foreach (var panel in panels.Panels)
			{
				if (panel.Break is { } words)
				{
					Line(Indent, FigureSyntax.Break + After(words));
				}

				Line(Indent, Headed(clock.Written(panel.Start) + " " + FigureSyntax.Dots + " " + clock.Written(panel.End, panel.Start) + FigureClock.TickText(panel.Tick), panel.Words));
			}
		}

		foreach (var lane in document.Lanes)
		{
			_ = output.Append('\n');
			Line("", Headed(FigureSyntax.Lane + " " + BlockName(lane.Name), lane.Sentence));
			foreach (var row in lane.Rows)
			{
				if (row.Name is { } name)
				{
					var written = BlockName(name);
					Line(Indent, Headed(Quoted(written, name.Text, FigureSyntax.DotsIn(written, 0) >= 0), row.Words));
				}

				Spans(row.Name is null ? Indent : RowIndent, row.Spans, clock);
			}

			foreach (var moment in lane.Moments)
			{
				Line(Indent, Headed(Kind(moment.Kind) + FigureSyntax.At + " " + clock.Written(moment.Time) + (moment.Target is { } target ? " -> " + LaneName(target) : ""), moment.Text));
			}

			Notes(Indent, lane.Notes);
		}

		foreach (var count in document.Counts)
		{
			_ = output.Append('\n');
			Line("", Headed(FigureSyntax.Count + " " + BlockName(count.Name), count.Words));
			Line(Indent, FigureSyntax.Of + ": " + LaneName(count.Lane));
			if (count.Limit is { } limit)
			{
				Line(Indent, FigureSyntax.FullAt + ": " + JsNumber.ToString(limit));
			}
		}

		if (document.Callouts.Count > 0)
		{
			_ = output.Append('\n');
			foreach (var callout in document.Callouts)
			{
				var place = callout.Time is { } time ? clock.Written(time)
					: Quoted(Name(callout.Span!), callout.Span!, HoldsIn(callout.Span!) || FigureTimes.Read(callout.Span) is not null);
				var lane = Quoted(LaneName(callout.Lane), callout.Lane, HoldsIn(callout.Lane));
				Line("", Headed(FigureSyntax.Callout + " " + place + FigureSyntax.In + lane, RowText(callout.Text)));
			}
		}
	}

	/// <summary>Writes the spans of one row, each with its start unless that is the end of the one above it.</summary>
	private void Spans(string indent, List<FigureSpan> spans, FigureClock clock)
	{
		for (var i = 0; i < spans.Count; i++)
		{
			var span = spans[i];
			if (span.Follows && (i == 0 || spans[i - 1].End != span.Start))
			{
				throw new ArgumentException($"The span {span.Name} of a figure does not start where the one above it ends.", nameof(spans));
			}

			var tags = Tags(span.Block);
			var written = BlockName(span.Block.Names[0]);
			var name = Quoted(written, span.Block.Names[0].Code ? "`" + span.Name + "`" : span.Name, FigureSyntax.DotsIn(written, 0) >= 0 || (tags.Length == 0 && FigureReader.NameLength(written) != written.Length));
			var start = span.Follows ? "" : " " + clock.Written(span.Start);
			var end = span.End is { } stop ? " " + clock.Written(stop, span.Start) : "";
			Line(indent, Headed(name + tags + start + " " + FigureSyntax.Dots + end, span.Block.Sentence));
			Rows(indent + Indent, span.Block, inPath: false);
		}
	}

	private string LaneName(string name) => BlockName(new FigureName(name));

	/// <summary>Whether the line of a callout would read the name as the end of its place.</summary>
	private static bool HoldsIn(string name) => (" " + name + " ").Contains(FigureSyntax.In, StringComparison.Ordinal);

	/// <summary>A name as <see cref="Name"/> wrote it, in double quotes too when <paramref name="needsQuotes"/>.</summary>
	private static string Quoted(string written, string name, bool needsQuotes) =>
		!needsQuotes || written != name ? written
		: name.Contains('"') ? throw new ArgumentException($"The name {name} of a figure needs double quotes and holds one.", nameof(name))
		: "\"" + name + "\"";

	/// <summary>Writes the chains, where a block that stands in both is its name alone, and then the rest of each block.</summary>
	private void Nests()
	{
		var shared = FigureChains.Shared(document.Nests);
		foreach (var nest in document.Nests)
		{
			_ = output.Append('\n');
			Line("", FigureSyntax.Nest + (nest.Heading is null ? "" : " " + Text(nest.Heading)));
			Nested(nest.Blocks, Indent, shared);
			foreach (var edge in nest.Edges)
			{
				Chain(edge);
			}
		}

		Details(FigureChains.Blocks(document.Nests), shared, hasNotes: true);
	}

	private void Nested(List<FigureNested> blocks, string indent, HashSet<FigureBlock> named)
	{
		foreach (var nested in blocks)
		{
			var block = nested.Block;
			Line(indent, Names(block) + (named.Contains(block) ? "" : Tags(block) + After(block.Sentence)));
			Nested(nested.Held, indent + Indent, named);
		}
	}

	/// <summary>Writes <c>blocks:</c> with the blocks that have something to say there, or nothing.</summary>
	/// <param name="named">The blocks whose own line is their name alone, so their role, marks and sentence stand here too.</param>
	/// <param name="hasNotes">Whether the notes stand here, and not under the block's own line.</param>
	private void Details(List<FigureBlock> blocks, HashSet<FigureBlock> named, bool hasNotes)
	{
		var isFirst = true;
		foreach (var block in blocks)
		{
			var head = named.Contains(block) ? Tags(block) + After(block.Sentence) : "";
			if (head.Length == 0 && block.Rows.Count + (hasNotes ? block.Notes.Count : 0) == 0)
			{
				continue;
			}

			if (isFirst)
			{
				Part(FigureSyntax.Details, null);
				isFirst = false;
			}

			Line(Indent, Names(block) + head);
			Rows(RowIndent, block, inPath: false, hasNotes);
		}
	}

	private string Names(FigureBlock block) => string.Join(" + ", block.Names.ConvertAll(BlockName));

	private void Station(string head, FigureBlock block)
	{
		Line(Indent, head + Tags(block) + After(block.Sentence));
		Rows(RowIndent, block, inPath: false);
	}

	/// <summary>The name of a stage on a line of a track, which reads some names as another line that the stages do not.</summary>
	private string StageName(string name)
	{
		var written = Name(name);
		var needsQuotes = written == name
			&& (name.Contains(FigureSyntax.As, StringComparison.Ordinal) || FigureSyntax.FirstWord(name).SequenceEqual(FigureSyntax.Beside));
		return !needsQuotes ? written
			: name.Contains('"') ? throw new ArgumentException($"The stage {name} of a figure needs double quotes and holds one.", nameof(name))
			: "\"" + name + "\"";
	}

	private void Map()
	{
		if (document.Map is { } map)
		{
			Part(FigureSyntax.Map, map.Heading);
			foreach (var part in map.Parts)
			{
				MapPart(part, Indent);
			}
		}

		foreach (var route in document.Routes)
		{
			_ = output.Append('\n');
			Line("", FigureSyntax.Route + " " + Name(route.Name) + After(route.Words));
			foreach (var step in route.Steps)
			{
				Line(Indent, string.Join(" -> ", step.Stops.ConvertAll(End)) + After(step.Text));
			}
		}

		if (document.Map is not null)
		{
			Details(document.Map.Blocks(), [], hasNotes: false);
		}
	}

	private void MapPart(FigureMapPart part, string indent)
	{
		var block = part.Block;
		if (part.Below is not null && indent != Indent)
		{
			throw new ArgumentException($"The part {block.Display} of a figure's map stands in a group and below another one.", nameof(part));
		}

		Line(indent, string.Join(" + ", block.Names.ConvertAll(PartName)) + (part.Below is { } below ? FigureSyntax.Below + PartName(new FigureName(below)) : "") + Tags(block) + After(block.Sentence));
		Notes(indent + Indent, block.Notes);
		foreach (var inner in part.Parts)
		{
			MapPart(inner, indent + Indent);
		}
	}

	/// <summary>The name of a part, whose line would read <c>below</c> in it as the word before another name.</summary>
	private string PartName(FigureName name)
	{
		var written = BlockName(name);
		return written.StartsWith('"') || !written.Contains(FigureSyntax.Below, StringComparison.Ordinal) ? written
			: written.Contains('"') ? throw new ArgumentException($"The part {name.Text} of a figure needs double quotes and holds one.", nameof(name))
			: "\"" + written + "\"";
	}

	private void TableRow(FigureTableRow row)
	{
		foreach (var cell in row.Cells)
		{
			_ = Text(cell);
		}

		var cells = string.Join(" | ", row.Cells);
		var read = FigureSyntax.Cells(cells);
		for (var i = 0; i < row.Cells.Count; i++)
		{
			if (read.Count != row.Cells.Count || read[i] != row.Cells[i])
			{
				throw new ArgumentException($"The row {row.Heading} of a figure's table would read with other cells.", nameof(row));
			}
		}

		Row(Indent, new FigureText(row.Heading, cells));
	}

	private void Blocks(List<FigureBlock> blocks, bool inPath)
	{
		foreach (var block in blocks)
		{
			Block(block, inPath);
		}
	}

	private void Block(FigureBlock block, bool inPath)
	{
		Line(Indent, Names(block) + Tags(block) + After(block.Sentence));
		Rows(RowIndent, block, inPath);
	}

	/// <summary>The role and the marks of a block in their brackets, after a space, or nothing for a block without one.</summary>
	private string Tags(FigureBlock block)
	{
		var tags = new List<string>();
		if (block.End)
		{
			tags.Add(FigureSyntax.End);
		}

		if (block.Wait)
		{
			tags.Add(FigureSyntax.Wait);
		}

		if (block.Outlives)
		{
			tags.Add(FigureSyntax.Outlives);
		}

		if (block.Shape != FigureShape.Card)
		{
			tags.Add(FigureSyntax.WordOf(block.Shape));
		}

		if (block.Role is { } role)
		{
			tags.Add(Name(role));
		}

		tags.AddRange(block.Marks.ConvertAll(Name));
		return tags.Count == 0 ? "" : " [" + string.Join(", ", tags) + "]";
	}

	private void Rows(string indent, FigureBlock block, bool inPath, bool hasNotes = true)
	{
		foreach (var row in block.Rows)
		{
			if (row.Heading == FigureSyntax.Note
				|| (row.Heading is { } heading && FigureSyntax.ArrowIn(heading, 0, out _) >= 0)
				|| (inPath && (row.Heading ?? row.Text).StartsWith('>')))
			{
				throw new ArgumentException($"The row {row.Heading ?? row.Text} of a figure's block would read as a note, an edge or a hop.", nameof(block));
			}

			Row(indent, row);
		}

		if (hasNotes)
		{
			Notes(indent, block.Notes);
		}
	}

	private void Notes(string indent, List<string> notes)
	{
		foreach (var note in notes)
		{
			Line(indent, FigureSyntax.Note + After(note));
		}
	}

	private void Row(string indent, FigureText row) => Line(indent, RowText(row));

	private static string RowText(FigureText row)
	{
		var text = row.Heading is not { } heading ? Text(row.Text) : Text(heading) + (row.Text.Length == 0 ? ":" : After(row.Text));
		if (FigureSyntax.HeadingEnd(text) != (row.Heading?.Length ?? -1))
		{
			throw new ArgumentException($"The line {text} of a figure would read with another heading.", nameof(row));
		}

		return text;
	}

	private void Hop(FigureHop hop)
	{
		if (hop.Event is { } happening
			&& (happening.StartsWith('>')
				|| happening.Contains(" > ", StringComparison.Ordinal)
				|| (happening.StartsWith('(') && (hop.Point is not null || happening.EndsWith(')')))))
		{
			throw new ArgumentException($"The event {happening} of a figure's hop would read as a point.", nameof(hop));
		}

		if (hop.Event is not null || hop.Point is not null)
		{
			Line(Indent, (hop.Event is null ? "" : "> " + Text(hop.Event)) + (hop.Event is null || hop.Point is null ? "" : " ") + (hop.Point is null ? "" : "> (" + Name(hop.Point) + ")"));
		}
	}

	private void Chain(FigureChain chain)
	{
		var line = new StringBuilder();
		for (var i = 0; i < chain.Stops.Count; i++)
		{
			_ = line.Append(i == 0 ? "" : chain.Stops[i].Both ? " <-> " : " -> ").Append(string.Join(", ", chain.Stops[i].Ends.ConvertAll(End)));
		}

		Line(Indent, Kind(chain.Kind) + line + After(chain.Text));
	}

	private void Join(FigureJoin join)
	{
		if (join.Target is not { } target)
		{
			throw new ArgumentException("A join of a figure has no target.", nameof(join));
		}

		Line(Indent, Kind(join.Kind) + FigureSyntax.Join + " -> " + End(target) + After(join.Text));
		foreach (var member in join.Members)
		{
			Line(RowIndent, End(member.End) + After(member.Text));
		}

		foreach (var leaving in join.Leaving)
		{
			Line(RowIndent, "-> " + End(leaving.End) + After(leaving.Text));
		}
	}

	/// <summary>The kind before an edge or a moment, with the space after it, or nothing without one.</summary>
	private string Kind(string? kind) =>
		kind is null ? ""
		: FigureSyntax.IsKind(kind, document.Kinds) ? kind + " "
		: throw new ArgumentException($"The figure has no kind {kind}, so its line would read as one that starts with that name.", nameof(kind));

	private static string After(string? text) => text is null ? "" : ": " + Text(text);

	private static string Text(string text) => FigureSyntax.IsTrimmed(text)
		? text
		: throw new ArgumentException($"The text '{text}' of a figure is empty or has space at an end, which no line keeps.", nameof(text));

	private string End(FigureEnd end) => end.Kind switch
	{
		FigureEndKind.Any => FigureSyntax.Any,
		FigureEndKind.Point => "(" + Name(end.Names[0]) + ")",
		_ => string.Join(" + ", end.Names.ConvertAll(static name => new FigureName(name)).ConvertAll(BlockName)),
	};

	private static string KindName(string name) => FigureReader.IsKindName(Text(name))
		? name
		: throw new ArgumentException($"'{name}' cannot name a kind of a figure, because a kind is one word that stands first on an edge's line.", nameof(name));

	/// <summary>The name of a block, in backticks when it is code.</summary>
	private string BlockName(FigureName name)
	{
		var written = name.Code ? "`" + name.Text + "`" : name.Text;
		if (FigureReader.Code(written) != (name.Code ? name.Text : null))
		{
			throw new ArgumentException($"The name {name.Text} of a figure's block holds backticks, which would read as the mark of a name in code.", nameof(name));
		}

		return Name(written);
	}

	/// <summary>The name, in double quotes where a line could read it as something else.</summary>
	private string Name(string name)
	{
		_ = Text(name);
		var needsQuotes = FigureSyntax.SyntaxIn(name) is not null
			|| name.Contains('=')
			|| name.StartsWith('>')
			|| name.StartsWith("%%", StringComparison.Ordinal)
			|| name.StartsWith("+ ", StringComparison.Ordinal)
			|| name.EndsWith(" +", StringComparison.Ordinal)
			|| FigureSyntax.StartsLine(FigureSyntax.FirstWord(name), document.Kinds);
		if (needsQuotes && name.Contains('"'))
		{
			throw new ArgumentException($"The name {name} of a figure holds a double quote, which no name does.", nameof(name));
		}

		return needsQuotes ? "\"" + name + "\"" : name;
	}

	private void Line(string indent, string text)
	{
		if (text.AsSpan().IndexOfAny('\r', '\n') >= 0 || text.Contains("%%{", StringComparison.Ordinal) || text.StartsWith("%%", StringComparison.Ordinal))
		{
			throw new ArgumentException($"The line {text} of a figure holds a line break, a directive or a comment.", nameof(text));
		}

		_ = output.Append(indent).Append(text).Append('\n');
	}
}
