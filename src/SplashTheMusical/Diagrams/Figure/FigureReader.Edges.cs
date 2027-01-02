using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	private void ReadEdges(FigureSide side, int index)
	{
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsEdge(child))
			{
				_context.Checkpoint.Check(_lines[child].Line);
				Count(_lines[child]);
				if (ReadEdge(child) is { } edge)
				{
					side.Edges.Add(edge);
				}
			}
		}
	}

	private FigureEdge? ReadEdge(int index)
	{
		var line = _lines[index];
		var headEnd = HeadEnd(line);
		var start = line.Start;
		string? kind = null;
		var word = FigureSyntax.FirstWord(_source[start..headEnd]);
		var rest = Skip(start + word.Length, headEnd);
		var whole = FirstName(_source[start..headEnd]);
		var isRefused = _refusedNames.Contains(whole);
		if (!isRefused && FigureSyntax.IsKind(word, _document.Kinds) && !StartsWithArrow(_source[rest..headEnd]))
		{
			if (_blocks.ContainsKey(whole) && !_blocks.ContainsKey(FirstName(_source[rest..headEnd]).Trim('"')))
			{
				Error(FigureProblems.NameNeedsQuotes, $"'{word}' is a kind, and a kind starts an edge. Write the block's name in double quotes: \"{whole}\".", line, start, whole.Length);
				return null;
			}

			kind = word.ToString();
			_ = _usedKinds.Add(kind);
			start = rest;
		}

		var head = Trim(_source[start..headEnd]).ToString();
		var text = TextIn(headEnd + 1, line.End);
		if (text is not null)
		{
			WarnOfLongLabel(line, Skip(headEnd + 1, line.End), text, $"'{Shown(head)}'");
		}

		var first = FigureSyntax.FirstWord(head);
		if (first.SequenceEqual(FigureSyntax.Join))
		{
			return ReadJoin(index, kind, start, headEnd, head, text);
		}

		if (kind is null && !isRefused && RefuseUnknownKind(line, start, FirstName(head)))
		{
			return null;
		}

		RefuseLinesUnder(index, "an edge that is not a 'join'");
		if (kind is null && !isRefused && !RefuseFirstWord(line, start, first, FirstName(head)))
		{
			return null;
		}

		var stops = ReadStops(line, start, headEnd, head);
		return stops is null ? null : new FigureChain { Kind = kind, Text = text, Stops = stops, Line = line.Line, Column = ColumnOf(line, line.Start) };
	}

	private static bool StartsWithArrow(ReadOnlySpan<char> text) => FigureSyntax.ArrowIn(text, 0, out _) == 0;

	/// <summary>The first name of an edge as written, without the names that a comma or <c> + </c> joins to it.</summary>
	private static string FirstName(ReadOnlySpan<char> head)
	{
		var arrow = FigureSyntax.ArrowIn(head, 0, out _);
		var name = head[..(arrow < 0 ? head.Length : arrow)];
		var comma = FigureSyntax.IndexOutsideQuotes(name, 0, ",");
		name = comma < 0 ? name : name[..comma];
		var plus = FigureSyntax.IndexOutsideQuotes(name, 0, " + ");
		return Trim(plus < 0 ? name : name[..plus]).ToString();
	}

	/// <summary>Whether the first name of an indented line may stand without quotes, with an error when it may not.</summary>
	private bool RefuseFirstWord(FigureLine line, int start, ReadOnlySpan<char> word, string name)
	{
		if (name == FigureSyntax.Any || !FigureSyntax.StartsLine(word, _document.Kinds))
		{
			return true;
		}

		Error(
			FigureProblems.NameNeedsQuotes,
			name.Length == 0 ? $"The line names nothing before '{word}'." : $"'{word}' starts a line of its own kind. Write the name in double quotes: \"{name}\".",
			line,
			start,
			Math.Max(name.Length, 1));
		return false;
	}

	/// <summary>
	/// Whether the first name of an edge is no block, and is one after its first words, which then stand where a kind
	/// does, with an error.
	/// </summary>
	private readonly bool RefuseUnknownKind(FigureLine line, int start, string name)
	{
		if (name.StartsWith('"') || name.StartsWith('(') || _blocks.ContainsKey(name) || Closest(name, _blockNames) is not null)
		{
			return false;
		}

		for (var at = name.IndexOf(' '); at >= 0; at = name.IndexOf(' ', at + 1))
		{
			var after = Trim(name.AsSpan(at)).ToString();
			if (!after.StartsWith('(') && !after.StartsWith('"') && after is not (FigureSyntax.Any or FigureSyntax.Join) && !_blocks.ContainsKey(after))
			{
				continue;
			}

			var kind = name[..at];
			var kinds = new List<string>(FigureSyntax.KnownKinds);
			kinds.AddRange(_document.Kinds.ConvertAll(static definition => definition.Name));
			var nearest = Nearest(kind, kinds);
			Error(
				FigureProblems.UnknownKind,
				$"'{kind}' is not a kind of this figure.{(nearest is null ? $" The kinds are {MockupProblems.List([.. kinds])}. Write one of them, or define it with no indent: 'kind {kind} = <tone>: <what it says>'." : Meant(nearest))}",
				line,
				start,
				kind.Length);
			return true;
		}

		return false;
	}

	private List<FigureStop>? ReadStops(FigureLine line, int start, int headEnd, string head)
	{
		var stops = new List<FigureStop>();
		var both = false;
		while (true)
		{
			var arrow = FigureSyntax.ArrowIn(_source[..headEnd], start, out var length);
			var stopEnd = arrow < 0 ? headEnd : arrow;
			if (Trim(_source[start..stopEnd]).IsEmpty)
			{
				Error(FigureProblems.InvalidLine, "An edge names a block at each side of its arrow. Write 'from -> to: what happens'.", line);
				return null;
			}

			stops.Add(new FigureStop(ReadEnds(line, start, stopEnd, head), both));
			if (arrow < 0)
			{
				break;
			}

			both = length == 3;
			start = arrow + length;
		}

		for (var i = 0; i < stops.Count; i++)
		{
			foreach (var end in stops[i].Ends)
			{
				if (end.Kind == FigureEndKind.Any && (i > 0 || stops[i].Ends.Count > 1 || stops.Count > 2 || stops[1].Both))
				{
					Problem(
						DiagnosticSeverity.Error,
						FigureProblems.InvalidLine,
						"'any' stands for every state that has not ended, so it is the one source of an edge with one arrow: 'any -> closed: close'. Write a block named any in double quotes.",
						end.Line,
						end.Column,
						FigureSyntax.Any.Length);
				}
			}
		}

		return stops;
	}

	/// <summary>Reads the ends that commas join, from <paramref name="start"/> to <paramref name="end"/>.</summary>
	/// <param name="head">The edge as a message shows it.</param>
	private List<FigureEnd> ReadEnds(FigureLine line, int start, int end, string head)
	{
		var ends = new List<FigureEnd>();
		while (true)
		{
			var comma = FigureSyntax.IndexOutsideQuotes(_source[..end], start, ",");
			if (ReadEnd(line, start, comma < 0 ? end : comma, head) is { } read)
			{
				ends.Add(read);
			}

			if (comma < 0)
			{
				return ends;
			}

			start = comma + 1;
		}
	}

	/// <summary>Reads one end, a block's name or names, a point in round brackets or <c>any</c>, and marks it as reached.</summary>
	private FigureEnd? ReadEnd(FigureLine line, int start, int end, string head)
	{
		start = Skip(start, end);
		var text = Trim(_source[start..end]);
		end = start + text.Length;
		var column = ColumnOf(line, start);
		if (text.SequenceEqual(FigureSyntax.Any))
		{
			return new FigureEnd(FigureEndKind.Any, [], line.Line, column);
		}

		if (text.StartsWith("(", StringComparison.Ordinal) && text[^1] == ')')
		{
			if (Name(line, start + 1, end - 1) is not { } point)
			{
				return null;
			}

			if (!_points.ContainsKey(point))
			{
				var nearest = Nearest(point, [.. _points.Keys]);
				Error(
					FigureProblems.UnknownPoint,
					$"The edge '{Shown(head)}' names no point '({point})'.{(nearest is null ? $" A point stands on a hop of the path: '> what happens > ({point})'." : Meant($"({nearest})"))}",
					line,
					start,
					text.Length);
				return null;
			}

			return new FigureEnd(FigureEndKind.Point, [point], line.Line, column);
		}

		return ReadBlockEnd(line, start, end, head, null);
	}

	/// <summary>Reads the name or the names of one block, and marks it as reached.</summary>
	/// <param name="head">The edge, the step or the words of the answer, as a message shows them.</param>
	/// <param name="question">The question of an answer, or <c>null</c> for an edge or a step.</param>
	private FigureEnd? ReadBlockEnd(FigureLine line, int start, int end, string head, string? question)
	{
		start = Skip(start, end);
		var column = ColumnOf(line, start);
		var names = new List<string>();
		FigureBlock? block = null;
		while (true)
		{
			var plus = FigureSyntax.IndexOutsideQuotes(_source[..end], start, " + ");
			var nameEnd = plus < 0 ? end : plus;
			var nameStart = Skip(start, nameEnd);
			var length = Trim(_source[nameStart..nameEnd]).Length;
			if (Name(line, start, nameEnd) is not { } written)
			{
				return null;
			}

			var name = Code(written) ?? written;
			if (!_blocks.TryGetValue(name, out var found))
			{
				if (_refusedNames.Contains(name))
				{
					return null;
				}

				if (question is null && _arrangement == FigureArrangement.Map)
				{
					RefusePart(line, nameStart, length, name, head);
				}
				else if (question is null)
				{
					RefuseBlock(line, nameStart, length, name, head);
				}
				else
				{
					RefuseOutcome(line, nameStart, length, name, head, question);
				}

				return null;
			}

			if (block is not null && !ReferenceEquals(found, block))
			{
				Error(
					question is null ? FigureProblems.UnknownBlock : FigureProblems.UnknownOutcome,
					question is null && _arrangement == FigureArrangement.Map ? $"'{names[0]}' and '{name}' are two parts, and a step goes through one after the other: '{names[0]} -> {name}'."
						: question is null ? $"'{names[0]}' and '{name}' are two blocks. Join them with a comma: '{names[0]}, {name}'."
						: $"'{names[0]}' and '{name}' are two outcomes, and an answer leads to one.",
					line,
					nameStart,
					length);
				return null;
			}

			block = found;
			names.Add(name);
			if (plus < 0)
			{
				_ = _reached.Add(block);
				return new FigureEnd(FigureEndKind.Block, names, line.Line, column);
			}

			start = plus + 3;
		}
	}

	private void RefuseBlock(FigureLine line, int offset, int length, string name, string head)
	{
		var nearest = _points.ContainsKey(name) ? $"({name})" : Nearest(name, _blockNames);
		if (nearest is null && _hasRefusedNested)
		{
			return;
		}

		Error(
			FigureProblems.UnknownBlock,
			$"The edge '{Shown(head)}' names no block '{name}'.{(nearest is not null ? Meant(nearest) : _arrangement == FigureArrangement.Nest ? $" Write a line for it under a 'nest': '{name}: <what it is>'." : $" Write a line for it under 'path:', 'left:' or 'right:': '{name}: <what happens there>'.")}",
			line,
			offset,
			length);
	}

	/// <summary>Reads <c>join -> target: text</c> and the rows under it.</summary>
	private FigureJoin? ReadJoin(int index, string? kind, int start, int headEnd, string head, string? text)
	{
		const string Form = "Write 'join -> target: text' with a row under it for each source, 'source: text'.";
		var line = _lines[index];
		var targetStart = start + FigureSyntax.Join.Length;
		var arrow = FigureSyntax.ArrowIn(_source[..headEnd], targetStart, out var length);
		if (!Trim(_source[targetStart..arrow]).IsEmpty || length != 2 || FigureSyntax.ArrowIn(_source[..headEnd], arrow + length, out _) >= 0)
		{
			Error(FigureProblems.InvalidLine, $"A 'join' has an arrow after it and one target. {Form} A block whose name starts with 'join' stands in double quotes.", line, start, headEnd - start);
			return null;
		}

		var target = ReadOneEnd(line, arrow + length, headEnd, head, "A 'join' has one target. Write another one as a row, '-> target: text'.");
		var end = EndOf(index);
		if (end == index + 1)
		{
			Error(FigureProblems.InvalidLine, "The 'join' joins nothing. " + Form, line);
		}

		var refused = end == index + 1;
		var join = new FigureJoin { Kind = kind, Text = text, Target = target, Line = line.Line, Column = ColumnOf(line, line.Start) };
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			var row = _lines[child];
			RefuseLinesUnder(child, "a row of a 'join'");
			Count(row);
			if (ReadBranch(row, head, out var leaves) is { } branch)
			{
				(leaves ? join.Leaving : join.Members).Add(branch);
			}
			else
			{
				refused = true;
			}
		}

		if (join.Members.Count == 0 && !refused)
		{
			Error(FigureProblems.InvalidLine, "The 'join' has no source. " + Form, line);
		}

		return join;
	}

	/// <summary>Reads a row of a <c>join</c>: a source and its text, or <c>-> target: text</c>.</summary>
	private FigureBranch? ReadBranch(FigureLine line, string head, out bool leaves)
	{
		var headEnd = HeadEnd(line);
		var start = line.Start;
		var arrow = FigureSyntax.ArrowIn(_source[..headEnd], start, out var length);
		leaves = arrow == start && length == 2;
		if (arrow >= 0 && !leaves)
		{
			Error(FigureProblems.InvalidLine, "A row of a 'join' is a source and its text, 'source: text', or an edge that leaves the line, '-> target: text'.", line);
			return null;
		}

		start = leaves ? arrow + length : start;
		var shown = leaves ? Trim(_source[line.Start..headEnd]).ToString() : head;
		var first = Trim(_source[start..headEnd]).ToString();
		if (!leaves && !_refusedNames.Contains(first) && !RefuseFirstWord(line, start, FigureSyntax.FirstWord(first), first))
		{
			return null;
		}

		if (ReadOneEnd(line, start, headEnd, shown, "A row of a 'join' names one block. Write the other on a row of its own.") is not { } end)
		{
			return null;
		}

		var text = TextIn(headEnd + 1, line.End);
		if (text is not null)
		{
			WarnOfLongLabel(line, Skip(headEnd + 1, line.End), text, $"'{Shown(first)}' in '{Shown(head)}'");
		}

		return new FigureBranch(end, text);
	}

	/// <summary>Reads an end where only one may stand, which is not <c>any</c>.</summary>
	private FigureEnd? ReadOneEnd(FigureLine line, int start, int end, string head, string problem)
	{
		start = Skip(start, end);
		if (FigureSyntax.IndexOutsideQuotes(_source[..end], start, ",") >= 0)
		{
			Error(FigureProblems.InvalidLine, problem, line, start, end - start);
			return null;
		}

		var read = ReadEnd(line, start, end, head);
		if (read is { Kind: FigureEndKind.Any })
		{
			Error(FigureProblems.InvalidLine, "'any' stands for every state that has not ended, and no 'join' takes it. Write 'any -> target: text' on a line of its own.", line, start, end - start);
			return null;
		}

		return read;
	}
}
