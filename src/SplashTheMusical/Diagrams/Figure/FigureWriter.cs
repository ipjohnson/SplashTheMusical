using System.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Writes a figure's body, the inverse of <see cref="FigureReader"/>, in one order: the frame's first lines, the
/// definitions, the row, the path, the sides with their blocks before their edges, the outcomes, the questions, the trace,
/// the stages, the tracks with their edges last, the table, the map, its routes, the notes, the sources and what was left out.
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
		Map();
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

	private void Station(string head, FigureBlock block)
	{
		Line(Indent, head + Tags(block) + After(block.Sentence));
		Rows(block, inPath: false);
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
	}

	private void MapPart(FigureMapPart part, string indent)
	{
		var block = part.Block;
		if (block.Rows.Count > 0 || (part.Below is not null && indent != Indent))
		{
			throw new ArgumentException($"The part {block.Display} of a figure's map has rows, which would read as parts inside it, or stands in a group and below another one.", nameof(part));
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
		Line(Indent, string.Join(" + ", block.Names.ConvertAll(BlockName)) + Tags(block) + After(block.Sentence));
		Rows(block, inPath);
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

	private void Rows(FigureBlock block, bool inPath)
	{
		foreach (var row in block.Rows)
		{
			if (row.Heading == FigureSyntax.Note
				|| (row.Heading is { } heading && FigureSyntax.ArrowIn(heading, 0, out _) >= 0)
				|| (inPath && (row.Heading ?? row.Text).StartsWith('>')))
			{
				throw new ArgumentException($"The row {row.Heading ?? row.Text} of a figure's block would read as a note, an edge or a hop.", nameof(block));
			}

			Row(RowIndent, row);
		}

		Notes(RowIndent, block.Notes);
	}

	private void Notes(string indent, List<string> notes)
	{
		foreach (var note in notes)
		{
			Line(indent, FigureSyntax.Note + After(note));
		}
	}

	private void Row(string indent, FigureText row)
	{
		var text = row.Heading is not { } heading ? Text(row.Text) : Text(heading) + (row.Text.Length == 0 ? ":" : After(row.Text));
		if (FigureSyntax.HeadingEnd(text) != (row.Heading?.Length ?? -1))
		{
			throw new ArgumentException($"The line {text} of a figure would read with another heading.", nameof(row));
		}

		Line(indent, text);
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

		Line(Indent, KindOf(chain) + line + After(chain.Text));
	}

	private void Join(FigureJoin join)
	{
		if (join.Target is not { } target)
		{
			throw new ArgumentException("A join of a figure has no target.", nameof(join));
		}

		Line(Indent, KindOf(join) + FigureSyntax.Join + " -> " + End(target) + After(join.Text));
		foreach (var member in join.Members)
		{
			Line(RowIndent, End(member.End) + After(member.Text));
		}

		foreach (var leaving in join.Leaving)
		{
			Line(RowIndent, "-> " + End(leaving.End) + After(leaving.Text));
		}
	}

	private string KindOf(FigureEdge edge)
	{
		if (edge.Kind is null)
		{
			return "";
		}

		if (!FigureSyntax.IsKind(edge.Kind, document.Kinds))
		{
			throw new ArgumentException($"The figure has no kind {edge.Kind}, so the edge would read as one from a block of that name.", nameof(edge));
		}

		return edge.Kind + " ";
	}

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
