namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	/// <summary>
	/// Reads <c>blocks:</c>, whose lines say more about blocks that stand elsewhere: a role, marks and a sentence that no
	/// other line gives, the rows and the notes. It waits until every block is read, and adds none. Under a chain and in a
	/// map a line under a block is a block inside it, so these two have the part.
	/// </summary>
	private void ReadDetails()
	{
		// Another arrangement has refused the part as a whole, and a map without a part has an error of its own.
		if (_details == 0 || !(_arrangement == FigureArrangement.Nest || (_arrangement == FigureArrangement.Map && _blocks.Count > 0)))
		{
			return;
		}

		var line = _lines[_details];
		var start = line.Start + FigureSyntax.Details.Length + 1;
		if (TextIn(start, line.End) is { } text)
		{
			Error(FigureProblems.InvalidLine, $"'{FigureSyntax.Details}:' has no text. Write the name of each block on an indented line under it.", line, Skip(start, line.End), text.Length);
		}

		var lines = new Dictionary<FigureBlock, int>();
		var end = EndOf(_details);
		for (var child = _details + 1; child < end; child = EndOf(child))
		{
			_context.Checkpoint.Check(_lines[child].Line);
			Count(_lines[child]);
			ReadDetail(child, lines);
		}
	}

	/// <param name="lines">The line of each block that the part has named.</param>
	private void ReadDetail(int index, Dictionary<FigureBlock, int> lines)
	{
		var line = _lines[index];
		if (IsNote(index))
		{
			Error(FigureProblems.InvalidIndent, "A note about a block has more indent than the block's name, and stands on a line under it.", line);
			return;
		}

		if (IsEdge(index))
		{
			Error(FigureProblems.MisplacedEdge, $"'{FigureSyntax.Details}:' says more about one block on each line, and has no arrow: '{NestedForm}'.{(_arrangement == FigureArrangement.Nest ? $" An edge stands under a '{FigureSyntax.Nest}'." : "")}", line);
			return;
		}

		var said = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		var headEnd = HeadEnd(line);
		if (!ReadHead(line, headEnd, said, FigureBlockPart.Details, out var hasTags))
		{
			return;
		}

		_ = ReadSentence(line, headEnd, said);
		if (!Named(line, said, out var block))
		{
			return;
		}

		if (block is null)
		{
			RefuseDetail(line, said.Names[0].Text);
			return;
		}

		if (!lines.TryAdd(block, line.Line))
		{
			Error(FigureProblems.DuplicateName, $"'{block.Display}' stands on line {lines[block]} of '{FigureSyntax.Details}:' already. Write both as one.", line, line.Start, headEnd - line.Start);
			return;
		}

		Say(line, block, said, hasTags);
		if (said.Shape != FigureShape.Card && _tagLines[block] == line.Line)
		{
			RefuseShape(line, FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "["), headEnd, block);
		}

		ReadRows(index, block, FigureBlockPart.Details);
	}

	/// <summary>Adds an error for a name that no block has, unless the block's own line was refused.</summary>
	private readonly void RefuseDetail(FigureLine line, string name)
	{
		var nearest = Nearest(name, _blockNames);
		if (_refusedNames.Contains(name) || (nearest is null && _hasRefusedNested))
		{
			return;
		}

		Error(
			FigureProblems.UnknownBlock,
			$"'{FigureSyntax.Details}:' says more about the blocks of the figure, and none has the name '{name}'.{(nearest is null ? " Write where the block stands first, and here what its line has no room for." : Meant(nearest))}",
			line,
			line.Start,
			HeadEnd(line) - line.Start);
	}
}
