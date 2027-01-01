using System.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Writes a figure's body, the inverse of <see cref="FigureReader"/>, in one order: the frame's first lines, the
/// definitions, the row, the path, the sides with their blocks before their edges, the notes, the sources and what was
/// left out.
/// </summary>
internal sealed class FigureWriter(FigureDocument document, StringBuilder output)
{
	private const string Indent = "  ";
	private const string RowIndent = "    ";

	/// <exception cref="ArgumentException">A text or a name of a document that no parse made cannot be written so that it reads back as itself.</exception>
	public void Write()
	{
		Line("", document.FigureTitle is { } title ? FigureDocument.Type + " " + title : FigureDocument.Type);
		Frame("subtitle", document.Subtitle);
		if (document.Direction == FigureDirection.Right)
		{
			Line("", "direction: right");
		}

		if (document.Roles.Count + document.Kinds.Count + document.Marks.Count > 0 || document.PointWords is not null)
		{
			_ = output.Append('\n');
			Define("role", document.Roles);
			Define("kind", document.Kinds);
			Define("mark", document.Marks);
			Frame("point", document.PointWords?.Words);
		}

		if (document.Row is { } row)
		{
			Part("row", row.Heading);
			Blocks(row.Blocks);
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

				Block(path.Blocks[i]);
			}
		}

		Side("left", document.Left);
		Side("right", document.Right);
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

	private void Frame(string word, string? text)
	{
		if (text is not null)
		{
			Line("", word + ": " + text);
		}
	}

	private void Define(string word, List<FigureDefinition> definitions)
	{
		foreach (var definition in definitions)
		{
			var tone = definition.Tone is { } given ? " = " + FigureSyntax.WordOf(given) : "";
			Line("", word + " " + Name(definition.Name) + tone + After(definition.Words));
		}
	}

	private void Part(string word, string? heading)
	{
		_ = output.Append('\n');
		Line("", word + ":" + (heading is null ? "" : " " + heading));
	}

	private void Side(string word, FigureSide? side)
	{
		if (side is null)
		{
			return;
		}

		Part(word, side.Heading);
		Blocks(side.Blocks);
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

	private void Blocks(List<FigureBlock> blocks)
	{
		foreach (var block in blocks)
		{
			Block(block);
		}
	}

	private void Block(FigureBlock block)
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

		if (block.Role is { } role)
		{
			tags.Add(Name(role));
		}

		tags.AddRange(block.Marks.ConvertAll(Name));
		var names = string.Join(" + ", block.Names.ConvertAll(name => Name(name.Code ? "`" + name.Text + "`" : name.Text)));
		Line(Indent, names + (tags.Count == 0 ? "" : " [" + string.Join(", ", tags) + "]") + After(block.Sentence));
		foreach (var row in block.Rows)
		{
			Row(RowIndent, row);
		}

		Notes(RowIndent, block.Notes);
	}

	private void Notes(string indent, List<string> notes)
	{
		foreach (var note in notes)
		{
			Line(indent, FigureSyntax.Note + ": " + note);
		}
	}

	private void Row(string indent, FigureText row) =>
		Line(indent, row.Heading is not { } heading ? row.Text : row.Text.Length == 0 ? heading + ":" : heading + ": " + row.Text);

	private void Hop(FigureHop hop)
	{
		if (hop.Event is not null || hop.Point is not null)
		{
			Line(Indent, (hop.Event is null ? "" : "> " + hop.Event) + (hop.Event is null || hop.Point is null ? "" : " ") + (hop.Point is null ? "" : "> (" + Name(hop.Point) + ")"));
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

	private static string KindOf(FigureEdge edge) => edge.Kind is null ? "" : edge.Kind + " ";

	private static string After(string? text) => text is null ? "" : ": " + text;

	private string End(FigureEnd end) => end.Kind switch
	{
		FigureEndKind.Any => FigureSyntax.Any,
		FigureEndKind.Point => "(" + Name(end.Names[0]) + ")",
		_ => string.Join(" + ", end.Names.ConvertAll(Name)),
	};

	/// <summary>The name, in double quotes where a line could read it as something else.</summary>
	private string Name(string name)
	{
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
