using SplashTheMusical.Mockups;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	private const string NestedForm = "name [role, mark]: what it is";
	private const string NestEdgeForm = "from -> to: what happens";

	/// <summary>The chains that a figure has at most, one at each side of the seam.</summary>
	private const int MostChains = 2;

	/// <summary>Reads <c>nest heading</c>, which may have a colon after its word, and the blocks under it.</summary>
	private void ReadNest(int index)
	{
		var line = _lines[index];
		var start = line.Start + FigureSyntax.Nest.Length;
		if (start < line.End && _source[start] == ':')
		{
			start++;
			if (start < line.End && !PreambleParser.IsSpace(_source[start]))
			{
				Error(FigureProblems.InvalidLine, $"Write '{FigureSyntax.Nest} <heading>', with a space after the word.", line, line.Start, FigureSyntax.Nest.Length);
				_hasRefusedNested = true;
				return;
			}
		}

		if (_document.Nests.Count == MostChains)
		{
			Error(
				FigureProblems.TooManyChains,
				$"A figure has two chains at most, which close in from the left and from the right, and this is another one. Write two figures, or make one chain a 'mark' of its blocks.",
				line);
		}

		if (_document.Nests.Count == 0)
		{
			RefuseOutlivesAsName(_document.Roles, "role");
			RefuseOutlivesAsName(_document.Marks, "mark");
		}

		var nest = new FigureNest { Heading = TextIn(start, line.End), Line = line.Line, Column = ColumnOf(line, line.Start) };
		_document.Nests.Add(nest);
		var hasBlock = false;
		for (var child = index + 1; child < EndOf(index); child = EndOf(child))
		{
			hasBlock |= !IsEdge(child);
		}

		if (!hasBlock)
		{
			Error(FigureProblems.NoArrangement, $"'{FigureSyntax.Nest}' has no block. Write each on an indented line, '{NestedForm}', and what sits in it on lines with more indent under it.", line);
		}

		ReadNested(index, nest, nest.Blocks, [], [], isRefused: false);
	}

	/// <summary>Adds an error for a definition with the name <c>outlives</c>, which the brackets of every chain's blocks take already.</summary>
	private readonly void RefuseOutlivesAsName(List<FigureDefinition> definitions, string word)
	{
		if (Definition(definitions, FigureSyntax.Outlives) is { } definition)
		{
			Problem(
				DiagnosticSeverity.Error,
				FigureProblems.DuplicateName,
				$"'{definition.Name}' says in every '{FigureSyntax.Nest}' already that a block outlives the one that holds it. Give this {word} another name.",
				definition.Line,
				definition.Column,
				definition.Name.Length);
		}
	}

	/// <summary>Reads the blocks under a line, each with the blocks in it. An edge beside the outermost ones waits until every block is read.</summary>
	/// <param name="holders">The blocks that the lines sit in, from the outermost.</param>
	/// <param name="lines">The line of each block of the chain.</param>
	/// <param name="isRefused">Whether a line above these was refused. Their names are read, so that a later line may use them, and nothing else is checked.</param>
	private void ReadNested(int index, FigureNest nest, List<FigureNested> target, List<FigureBlock> holders, Dictionary<FigureBlock, int> lines, bool isRefused)
	{
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			var line = _lines[child];
			_context.Checkpoint.Check(line.Line);
			Count(line);
			if (holders.Count == 0 && !IsNote(child) && IsEdge(child))
			{
				_nestEdges.Add((nest, child));
				continue;
			}

			if (holders.Count >= _context.Limits.MaxRecursionDepth)
			{
				throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), holders.Count + 1, _context.Limits.MaxRecursionDepth, line.Line, ColumnOf(line, line.Start));
			}

			var block = ReadNestedBlock(child, holders, lines, isRefused, out var isTaken);
			_hasRefusedNested |= !isTaken;
			var nested = new FigureNested(block ?? new FigureBlock(), line.Line, ColumnOf(line, line.Start));
			if (isTaken)
			{
				target.Add(nested);
			}

			holders.Add(nested.Block);
			ReadNested(child, nest, nested.Held, holders, lines, isRefused || !isTaken);
			holders.RemoveAt(holders.Count - 1);
		}
	}

	private void ReadNestEdges()
	{
		if (_nestEdges.Count == 0)
		{
			return;
		}

		var holders = FigureChains.Holders(_document.Nests);
		foreach (var (nest, index) in _nestEdges)
		{
			_context.Checkpoint.Check(_lines[index].Line);
			if (ReadNestEdge(index, holders) is { } edge)
			{
				nest.Edges.Add(edge);
			}
		}
	}

	/// <summary>Reads <c>kind from -> to: text</c> or <c>kind from &lt;-> to: text</c>, whose ends are two blocks of the chains that do not hold each other.</summary>
	private FigureChain? ReadNestEdge(int index, Dictionary<FigureBlock, List<FigureBlock>> holders)
	{
		var line = _lines[index];
		var headEnd = HeadEnd(line);
		var start = line.Start;
		var word = FigureSyntax.FirstWord(_source[start..headEnd]);
		var rest = Skip(start + word.Length, headEnd);
		if (FigureSyntax.IsKind(word, _document.Kinds) && !StartsWithArrow(_source[rest..headEnd]))
		{
			start = rest;
		}

		var head = Trim(_source[start..headEnd]).ToString();
		var arrow = FigureSyntax.ArrowIn(head, 0, out var length);
		if (FigureSyntax.ArrowIn(head, arrow + length, out _) >= 0
			|| FigureSyntax.IndexOutsideQuotes(head, 0, ",") >= 0
			|| head.StartsWith(FigureSyntax.Join + " ->", StringComparison.Ordinal)
			|| head.StartsWith(FigureSyntax.Any + " ->", StringComparison.Ordinal))
		{
			Error(
				FigureProblems.InvalidLine,
				$"An edge of a '{FigureSyntax.Nest}' joins two blocks, '{NestEdgeForm}'. Write each on a line of its own, and with no '{FigureSyntax.Join}' and no '{FigureSyntax.Any}'.",
				line,
				start,
				headEnd - start);
			return null;
		}

		if (ReadEdge(index) is not FigureChain { Stops: [{ Ends: [var from] }, { Ends: [var to] }] } edge)
		{
			return null;
		}

		var (first, second) = (_blocks[from.Names[0]], _blocks[to.Names[0]]);
		if (ReferenceEquals(first, second))
		{
			Error(FigureProblems.InvalidLine, $"The edge starts and ends at '{first.Display}', and an edge of a '{FigureSyntax.Nest}' joins two blocks. Say what the block does to itself in its sentence.", line, start, headEnd - start);
			return null;
		}

		var isHolder = FigureChains.Around(holders, second).Contains(first);
		if (isHolder || FigureChains.Around(holders, first).Contains(second))
		{
			var (holder, held) = isHolder ? (first, second) : (second, first);
			Error(
				FigureProblems.EdgeToHolder,
				$"'{holder.Display}' holds '{held.Display}', and its frame says so already. Leave the edge out, or write one from '{held.Display}' to a block outside '{holder.Display}'.",
				line,
				start,
				headEnd - start);
			return null;
		}

		return edge;
	}

	/// <summary>Whether the block may stand on the line, or adds an error when it sits in itself or stands in the chain already.</summary>
	private readonly bool MayStand(FigureLine line, FigureBlock block, List<FigureBlock> holders, Dictionary<FigureBlock, int> lines)
	{
		var length = HeadEnd(line) - line.Start;
		var held = holders.IndexOf(block);
		if (held >= 0)
		{
			RefuseCircle(holders.GetRange(held, holders.Count - held), line.Line, ColumnOf(line, line.Start), length);
			return false;
		}

		if (lines.TryAdd(block, line.Line))
		{
			return true;
		}

		Error(
			FigureProblems.DuplicateName,
			$"'{block.Display}' stands on line {lines[block]} of this chain already, and a block sits in one place of a chain. Give this block another name, or write the other place in a second '{FigureSyntax.Nest}'.",
			line,
			line.Start,
			length);
		return false;
	}

	/// <summary>Adds an error for blocks that each hold the next, of which the last holds the first.</summary>
	private readonly void RefuseCircle(List<FigureBlock> circle, int line, int column, int length)
	{
		var name = circle[0].Display;
		Problem(
			DiagnosticSeverity.Error,
			FigureProblems.HoldsItself,
			$"'{name}' would hold itself: {string.Join(" > ", circle.ConvertAll(static block => block.Display))} > {name}. Leave one of these lines out, or give this block another name.",
			line,
			column,
			length);
	}

	/// <summary>Reads the line of a block in a chain, and gives the block, which an earlier line may have named. Gives <c>null</c> with an error.</summary>
	/// <param name="isTaken">Whether the block may stand here.</param>
	private FigureBlock? ReadNestedBlock(int index, List<FigureBlock> holders, Dictionary<FigureBlock, int> lines, bool isRefused, out bool isTaken)
	{
		isTaken = false;
		var line = _lines[index];
		if (IsNote(index))
		{
			Error(FigureProblems.InvalidIndent, $"A line under a block of a chain is a block inside it. Write a note under the block's name in '{FigureSyntax.Details}:'.", line);
			return null;
		}

		if (IsEdge(index))
		{
			Error(FigureProblems.MisplacedEdge, $"An edge stands under its '{FigureSyntax.Nest}' with the indent of the outermost blocks, and this one has more: '{NestEdgeForm}'.", line);
			return null;
		}

		var said = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		var headEnd = HeadEnd(line);
		if (!ReadHead(line, headEnd, said, FigureBlockPart.Nest, out var hasTags))
		{
			return null;
		}

		_ = ReadSentence(line, headEnd, said, $"under its name in '{FigureSyntax.Details}:'");
		if (!Named(line, said, out var known))
		{
			return null;
		}

		if (known is null)
		{
			foreach (var name in said.Names)
			{
				if (!_blocks.TryAdd(name.Text, said))
				{
					Error(FigureProblems.DuplicateName, $"The block has the name '{name.Text}' twice.", line, line.Start, headEnd - line.Start);
					return null;
				}

				_blockNames.Add(name.Text);
			}
		}

		var block = known ?? said;
		isTaken = isRefused || MayStand(line, block, holders, lines);
		if (isTaken)
		{
			Say(line, block, said, hasTags);
		}

		return block;
	}

	/// <summary>Reads the names of a block and its brackets.</summary>
	private bool ReadHead(FigureLine line, int headEnd, FigureBlock block, FigureBlockPart part, out bool hasTags)
	{
		var bracket = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "[");
		hasTags = bracket >= 0;
		var hasNames = ReadNames(line, hasTags ? bracket : headEnd, block, part);
		if (hasTags)
		{
			ReadTags(line, bracket, headEnd, block);
		}

		return hasNames;
	}

	/// <summary>Finds the block that has the names of a line, or <c>null</c> when no block has one of them. Gives <c>false</c> with an error when they are the names of two blocks, or of one and of none.</summary>
	private readonly bool Named(FigureLine line, FigureBlock said, out FigureBlock? known)
	{
		known = null;
		var isOne = true;
		for (var i = 0; i < said.Names.Count; i++)
		{
			var other = _blocks.GetValueOrDefault(said.Names[i].Text);
			isOne &= i == 0 || ReferenceEquals(other, known);
			known ??= other;
		}

		if (!isOne)
		{
			Error(
				FigureProblems.DuplicateName,
				$"'{said.Display}' joins names that are not one block, which '{known!.Display}' of line {known.Line} is. Write the names of a block the same way wherever it stands.",
				line,
				line.Start,
				HeadEnd(line) - line.Start);
		}

		return isOne;
	}

	/// <summary>Gives the block the role, the marks and the sentence of a line, and adds an error for what another line gives it already.</summary>
	/// <param name="said">What the line says, which is the block itself for the first line that names it.</param>
	private readonly void Say(FigureLine line, FigureBlock block, FigureBlock said, bool hasTags)
	{
		var isFirst = ReferenceEquals(block, said);
		if (hasTags && !_tagLines.TryAdd(block, line.Line))
		{
			RefuseSecond(line, block, "role and its marks", _tagLines[block]);
		}
		else if (hasTags && !isFirst)
		{
			(block.Role, block.End, block.Wait, block.Shape, block.Outlives) = (said.Role, said.End, said.Wait, said.Shape, said.Outlives);
			block.Marks.AddRange(said.Marks);
		}

		if (said.Sentence is not null && !_sentenceLines.TryAdd(block, line.Line))
		{
			RefuseSecond(line, block, "sentence", _sentenceLines[block]);
		}
		else if (said.Sentence is not null)
		{
			block.Sentence = said.Sentence;
		}
	}

	private readonly void RefuseSecond(FigureLine line, FigureBlock block, string what, int first) =>
		Error(FigureProblems.DuplicateLine, $"Line {first} gives '{block.Display}' its {what} already. Write them in one place.", line);

	private readonly void WarnOfNestedWithoutSentence()
	{
		foreach (var block in FigureChains.Blocks(_document.Nests))
		{
			if (block.Sentence is null && !block.End)
			{
				Problem(
					DiagnosticSeverity.Warning,
					FigureProblems.NoSentence,
					$"The block '{block.Display}' has no sentence. Say in one sentence what it is, here or under its name in '{FigureSyntax.Details}:'.",
					block.Line,
					block.Column,
					0);
			}
		}
	}

	/// <summary>
	/// Adds an error when what the two chains say together cannot be: a block that holds itself through both, one inside a
	/// shared block that the other chain puts elsewhere, or shared blocks that no order keeps together.
	/// </summary>
	private readonly void CheckChains()
	{
		if (_hasRefusedNested || _document.Nests.Count != MostChains || HasCircle())
		{
			return;
		}

		var shared = FigureChains.Shared(_document.Nests);
		var holders = new Dictionary<FigureBlock, Held>();
		FindHolders(_document.Nests[0].Blocks, null, null, shared, holders);
		if (HasTwoHolders(_document.Nests[1].Blocks, null, null, shared, holders))
		{
			return;
		}

		if (FigureNestOrder.Of(_document.Nests[0], _document.Nests[1], shared, _context.Checkpoint, out var cut, out var held) is null)
		{
			Problem(
				DiagnosticSeverity.Error,
				FigureProblems.TangledChains,
				$"'{cut!.Block.Display}' holds {MockupProblems.List([.. held.ConvertAll(static block => $"'{block.Display}'")])}, and no order of the blocks in both chains keeps it whole with every other block that holds two of them. Leave one of these blocks out of a chain, or write two figures.",
				cut.Line,
				cut.Column,
				0);
		}
	}

	/// <summary>Whether a block holds itself through both chains, with an error for the first one that does.</summary>
	private readonly bool HasCircle()
	{
		var inside = new Dictionary<FigureBlock, List<FigureNested>>();
		foreach (var nest in _document.Nests)
		{
			AddHeld(nest.Blocks, inside);
		}

		// A walk from each block to what it holds, whose path holds no block twice.
		var done = new HashSet<FigureBlock>();
		foreach (var start in FigureChains.Blocks(_document.Nests))
		{
			var path = new List<(FigureBlock Block, int Next)> { (start, 0) };
			var onPath = new HashSet<FigureBlock> { start };
			while (path.Count > 0)
			{
				var (block, next) = path[^1];
				if (done.Contains(block) || next == inside[block].Count)
				{
					_ = done.Add(block);
					_ = onPath.Remove(block);
					path.RemoveAt(path.Count - 1);
					continue;
				}

				path[^1] = (block, next + 1);
				var held = inside[block][next];
				if (onPath.Add(held.Block))
				{
					path.Add((held.Block, 0));
					continue;
				}

				var blocks = path.ConvertAll(static step => step.Block);
				RefuseCircle(blocks.GetRange(blocks.IndexOf(held.Block), blocks.Count - blocks.IndexOf(held.Block)), held.Line, held.Column, 0);
				return true;
			}
		}

		return false;
	}

	private static void AddHeld(List<FigureNested> blocks, Dictionary<FigureBlock, List<FigureNested>> inside)
	{
		foreach (var nested in blocks)
		{
			if (!inside.TryGetValue(nested.Block, out var held))
			{
				held = [];
				inside.Add(nested.Block, held);
			}

			held.AddRange(nested.Held);
			AddHeld(nested.Held, inside);
		}
	}

	/// <param name="holder">The block that holds these, or <c>null</c>.</param>
	/// <param name="around">The shared block that they sit in, at any depth, or <c>null</c>.</param>
	private static void FindHolders(List<FigureNested> blocks, FigureBlock? holder, FigureBlock? around, HashSet<FigureBlock> shared, Dictionary<FigureBlock, Held> holders)
	{
		foreach (var nested in blocks)
		{
			holders[nested.Block] = new Held(holder, around, nested.Line);
			FindHolders(nested.Held, nested.Block, shared.Contains(nested.Block) ? nested.Block : around, shared, holders);
		}
	}

	/// <summary>Whether a block of the second chain sits in a shared block and has another holder in the first one, with an error.</summary>
	/// <param name="holders">Where each block of the first chain sits.</param>
	private readonly bool HasTwoHolders(List<FigureNested> blocks, FigureBlock? holder, FigureBlock? around, HashSet<FigureBlock> shared, Dictionary<FigureBlock, Held> holders)
	{
		var hasTwo = false;
		foreach (var nested in blocks)
		{
			if (holders.TryGetValue(nested.Block, out var first) && (first.Around ?? around) is { } both && !ReferenceEquals(first.Holder, holder))
			{
				static string In(FigureBlock? block) => block is null ? "in no block" : $"in '{block.Display}'";
				Problem(
					DiagnosticSeverity.Error,
					FigureProblems.TwoHolders,
					$"'{nested.Block.Display}' sits {In(first.Holder)} on line {first.Line} and {In(holder)} here. '{both.Display}' sits in both chains already, and so does all that is in it. Write '{nested.Block.Display}' in one chain alone, or under the same block in both.",
					nested.Line,
					nested.Column,
					0);
				hasTwo = true;
			}

			hasTwo |= HasTwoHolders(nested.Held, nested.Block, shared.Contains(nested.Block) ? nested.Block : around, shared, holders);
		}

		return hasTwo;
	}

	private readonly void WarnOfChains()
	{
		if (_document.Nests is [var only])
		{
			Problem(
				DiagnosticSeverity.Warning,
				FigureProblems.OneChain,
				"The figure has one chain, which is a tree. Write a 'treeView-beta' or a 'mindmap' for it, or a second 'nest' for the other things that one of its blocks sits in.",
				only.Line,
				only.Column,
				0);
		}
		else if (_document.Nests is [_, var second] && FigureChains.Shared(_document.Nests).Count == 0)
		{
			Problem(
				DiagnosticSeverity.Warning,
				FigureProblems.NoSharedBlock,
				"No block sits in both chains, so they do not meet. Write the name of the block that they have in common in both, or write two figures.",
				second.Line,
				second.Column,
				0);
		}
	}

	/// <summary>Where a block of a chain sits.</summary>
	private sealed class Held(FigureBlock? holder, FigureBlock? around, int line)
	{
		public FigureBlock? Holder { get; } = holder;

		/// <summary>The shared block that it sits in, at any depth, or <c>null</c>.</summary>
		public FigureBlock? Around { get; } = around;

		public int Line { get; } = line;
	}
}
