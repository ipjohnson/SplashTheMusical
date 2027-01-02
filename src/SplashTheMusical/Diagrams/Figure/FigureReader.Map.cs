using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	private const string PartForm = "name [role, mark]: what it is";
	private const string RouteForm = "route <name>: <what it shows>";
	private const string StepForm = "part -> part: what happens";

	/// <summary>A message names every part of a group that has no more than these.</summary>
	private const int MostNamedParts = 12;

	private void ReadMap(int index)
	{
		var start = AfterColon(index, FigureSyntax.Map, "<heading>", once: true);
		if (start < 0)
		{
			_mayHaveArrangement = true;
			return;
		}

		RefuseShapeNames(_document.Roles, "role");
		RefuseShapeNames(_document.Marks, "mark");
		var line = _lines[index];
		var map = new FigureMap { Heading = TextIn(start, line.End) };
		_document.Map = map;
		var end = EndOf(index);
		if (end == index + 1)
		{
			Error(FigureProblems.NoArrangement, $"'map:' has no part. Write each group on an indented line, '{PartForm}', and its parts on lines with more indent under it.", line);
		}

		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (ReadMapPart(child, null, 1) is { } part)
			{
				map.Parts.Add(part);
			}
		}

		ReadBelow(map);
	}

	/// <summary>Adds an error for each definition whose name gives a part of a map its shape.</summary>
	private readonly void RefuseShapeNames(List<FigureDefinition> definitions, string word)
	{
		foreach (var definition in definitions)
		{
			if (definition.Line > 0 && FigureSyntax.ShapeOf(definition.Name) != FigureShape.Card)
			{
				Problem(
					DiagnosticSeverity.Error,
					FigureProblems.DuplicateName,
					$"'{definition.Name}' is a shape that every map has already. Give this {word} another name.",
					definition.Line,
					definition.Column,
					definition.Name.Length);
			}
		}
	}

	/// <summary>Reads a part or a group with everything inside it, or gives <c>null</c> with an error.</summary>
	/// <param name="group">The name of the group it stands in, or <c>null</c>.</param>
	/// <exception cref="MermaidResourceLimitException">It stands deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	private FigureMapPart? ReadMapPart(int index, string? group, int depth)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		if (depth > _context.Limits.MaxRecursionDepth)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, _context.Limits.MaxRecursionDepth, line.Line, ColumnOf(line, line.Start));
		}

		if (IsNote(index))
		{
			Error(FigureProblems.InvalidIndent, "A note about a part has more indent than the part, and stands on a line under it.", line);
			return null;
		}

		if (IsEdge(index))
		{
			Error(FigureProblems.MisplacedEdge, $"The lines of a map are its groups and its parts. Write what goes from one part to another as a step under a 'route': '{StepForm}'.", line);
			return null;
		}

		var block = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		var part = new FigureMapPart(block);
		var headEnd = HeadEnd(line);
		var bracket = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "[");
		var nameEnd = bracket < 0 ? headEnd : bracket;
		var below = FigureSyntax.IndexOutsideQuotes(_source[..nameEnd], line.Start, FigureSyntax.Below);
		if (below >= 0 && group is not null)
		{
			Error(
				FigureProblems.InvalidLine,
				$"'below' places a group of the map itself, and this line stands in '{group}', whose parts stand in the order of their lines. Move the line, or write a name that holds ' below ' in double quotes.",
				line,
				line.Start,
				Trim(_source[line.Start..nameEnd]).Length);
			nameEnd = below;
		}

		var hasNames = ReadNames(line, below < 0 ? nameEnd : below, block, FigureBlockPart.Map);
		if (below >= 0 && group is null && Name(line, below + FigureSyntax.Below.Length, nameEnd) is { } other)
		{
			part.Below = Code(other) ?? other;
			var start = Skip(below + FigureSyntax.Below.Length, nameEnd);
			var length = Trim(_source[start..nameEnd]).Length;
			_below.Add((part, line, start, length));
		}

		if (bracket >= 0)
		{
			ReadTags(line, bracket, headEnd, block);
			_tagLines.Add(block, line.Line);
		}

		if (ReadSentence(line, headEnd, block))
		{
			_sentenceLines.Add(block, line.Line);
		}

		for (var i = 0; hasNames && i < block.Names.Count; i++)
		{
			AddName(line, block, block.Names[i].Text, FigureBlockPart.Map);
		}

		var end = EndOf(index);
		var isGroup = false;
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsNote(child))
			{
				Add(block.Notes, ReadNote(child));
				continue;
			}

			isGroup = true;
			if (ReadMapPart(child, hasNames ? block.Display : "a group", depth + 1) is { } inner)
			{
				part.Parts.Add(inner);
			}
		}

		if (!hasNames)
		{
			_hasRefusedNested = true;
			return null;
		}

		if (isGroup)
		{
			_mapGroups.Add(block, part);
		}
		else
		{
			_partNames.AddRange(block.Names.ConvertAll(static name => name.Text));
		}

		if (bracket >= 0)
		{
			RefuseShape(line, bracket, headEnd, block);
		}

		if (block.Sentence is null)
		{
			_unsaid.Add((block, line));
		}

		return part;
	}

	/// <summary>Adds an error when the brackets of a line give a shape to a group or to an end.</summary>
	private readonly void RefuseShape(FigureLine line, int bracket, int headEnd, FigureBlock block)
	{
		var isGroup = _mapGroups.ContainsKey(block);
		if (block.Shape == FigureShape.Card || !(isGroup || block.End))
		{
			return;
		}

		var shape = FigureSyntax.WordOf(block.Shape);
		Error(
			isGroup ? FigureProblems.InvalidLine : FigureProblems.TwoRoles,
			!isGroup ? $"'{shape}' and 'end' each give a part its shape, and '{block.Display}' has both. Leave one of them out."
				: $"'{shape}' is the shape of a part, and '{block.Display}' is a group, because parts stand under it. Leave '{shape}' out{(block.Line == line.Line ? ", or give the lines under it the indent of this one" : "")}.",
			line,
			bracket,
			Trim(_source[bracket..headEnd]).Length);
	}

	/// <summary>Warns of each group and part that neither its own line nor <c>blocks:</c> says anything of, and of each step that no step of its number does.</summary>
	private readonly void WarnOfUnsaid()
	{
		foreach (var (block, line) in _unsaid)
		{
			if (block.Sentence is null && !block.End)
			{
				Warning(
					FigureProblems.NoSentence,
					_mapGroups.ContainsKey(block) ? $"The group '{block.Display}' has no sentence. Say in one sentence what its parts have in common." : $"The part '{block.Display}' has no sentence. Say in one sentence what it does.",
					line,
					line.Start,
					HeadEnd(line) - line.Start);
			}
		}

		if (_unsaidSteps.Count == 0)
		{
			return;
		}

		var said = new HashSet<FigureMapStep>();
		foreach (var route in FigureMapSteps.Of(_document))
		{
			foreach (var step in route)
			{
				if (step.Text is not null)
				{
					_ = said.Add(step.Step);
				}
			}
		}

		foreach (var (step, line) in _unsaidSteps)
		{
			if (!said.Contains(step))
			{
				var head = Trim(_source[line.Start..HeadEnd(line)]).ToString();
				Warning(FigureProblems.NoSentence, $"The step '{Shown(head)}' has no sentence. Say after a colon what happens.", line, line.Start, head.Length);
			}
		}
	}

	/// <summary>Holds each <c>below</c> to a group of the map itself that does not stand below it.</summary>
	private readonly void ReadBelow(FigureMap map)
	{
		var named = new Dictionary<string, FigureMapPart>(StringComparer.Ordinal);
		foreach (var part in map.Parts)
		{
			foreach (var name in part.Block.Names)
			{
				_ = named.TryAdd(name.Text, part);
			}
		}

		foreach (var (part, line, start, length) in _below)
		{
			var name = part.Below!;
			if (part.Block.Names.Count == 0 || _refusedNames.Contains(name))
			{
				continue;
			}

			if (!named.TryGetValue(name, out var target))
			{
				var nearest = Nearest(name, [.. named.Keys]);
				Error(
					FigureProblems.UnknownBlock,
					_blocks.ContainsKey(name) ? $"'{name}' stands in a group, and 'below' names a group of the map itself. Name the one that '{part.Block.Display}' stands under."
						: $"'{part.Block.Display}' stands below no group '{name}'.{(nearest is null ? " Write the name of a group of the map after 'below', or the whole name in double quotes when it holds ' below '." : Meant(nearest))}",
					line,
					start,
					length);
				continue;
			}

			// Each group stands below one at most, so the way up ends at one that stands below none or comes back.
			var at = target;
			for (var i = 0; i < map.Parts.Count && !ReferenceEquals(at, part) && at.Below is { } next && named.TryGetValue(next, out var above); i++)
			{
				at = above;
			}

			if (ReferenceEquals(at, part))
			{
				Error(
					FigureProblems.InvalidLine,
					ReferenceEquals(target, part) ? $"'{part.Block.Display}' stands below itself. Name the group that it stands under." : $"'{part.Block.Display}' stands below '{name}', which stands below it. Leave one 'below' out.",
					line,
					start,
					length);

				// The others of the circle are right without this one.
				part.Below = null;
			}
		}
	}

	private void ReadRoutes()
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var index in _routes)
		{
			var line = _lines[index];
			_context.Checkpoint.Check(line.Line);
			Count(line);
			var start = line.Start + FigureSyntax.Route.Length;
			var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: true);
			var headEnd = colon < 0 ? line.End : start + colon;
			start = Skip(start, headEnd);
			if (start == headEnd)
			{
				Error(FigureProblems.InvalidLine, $"The route has no name. Write '{RouteForm}'.", line, line.Start, FigureSyntax.Route.Length);
				continue;
			}

			if (Name(line, start, headEnd) is not { } name)
			{
				continue;
			}

			var route = new FigureMapRoute(name, TextIn(headEnd + 1, line.End), line.Line, ColumnOf(line, line.Start));
			_document.Routes.Add(route);
			if (!names.TryAdd(name, line.Line))
			{
				Error(FigureProblems.DuplicateName, $"'{name}' is the route of line {names[name]} already. Give this route another name.", line, start, headEnd - start);
			}

			var end = EndOf(index);
			if (end == index + 1)
			{
				Error(FigureProblems.InvalidLine, $"The route '{name}' has no step. Write each on an indented line, in order, '{StepForm}'.", line);
			}

			for (var child = index + 1; child < end; child = EndOf(child))
			{
				if (ReadStep(child) is { } step)
				{
					route.Steps.Add(step);
				}
			}
		}
	}

	/// <summary>Reads <c>part -> part: text</c>, which may go through more parts, or gives <c>null</c> with an error.</summary>
	private FigureMapStep? ReadStep(int index)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		RefuseLinesUnder(index, "a step of a route");
		var headEnd = HeadEnd(line);
		var head = Trim(_source[line.Start..headEnd]).ToString();
		if (FigureSyntax.ArrowIn(head, 0, out _) < 0)
		{
			Error(FigureProblems.InvalidLine, $"A step of a route is written '{StepForm}', with a space at each side of '->'. Write a part under 'map:'.", line);
			return null;
		}

		if (FigureSyntax.IndexOutsideQuotes(head, 0, ",") >= 0)
		{
			Error(FigureProblems.InvalidLine, $"A step goes from one part to one other, '{StepForm}'. Write a step for each, or put a name that holds a comma in double quotes.", line, line.Start, head.Length);
			return null;
		}

		if (RefuseStepStart(line, head))
		{
			return null;
		}

		var stops = new List<FigureEnd>();
		var (start, isRefused) = (line.Start, false);
		FigureBlock? last = null;
		while (true)
		{
			var arrow = FigureSyntax.ArrowIn(_source[..headEnd], start, out var length);
			var stopEnd = arrow < 0 ? headEnd : arrow;
			if (Trim(_source[start..stopEnd]).IsEmpty)
			{
				Error(FigureProblems.InvalidLine, $"A step names a part at each side of its arrow. Write '{StepForm}'.", line, line.Start, head.Length);
				return null;
			}

			if (length == 3)
			{
				Error(FigureProblems.InvalidLine, $"A step goes one way. Write the way there and the way back as two steps, each '{StepForm}'.", line, arrow, length);
				return null;
			}

			if (ReadStepStop(line, start, stopEnd, head, last, out var block) is { } stop)
			{
				stops.Add(stop);
			}
			else
			{
				isRefused = true;
			}

			last = block;
			if (arrow < 0)
			{
				break;
			}

			start = arrow + length;
		}

		var step = new FigureMapStep(stops, TextIn(headEnd + 1, line.End), line.Line, ColumnOf(line, line.Start));
		if (step.Text is null)
		{
			_unsaidSteps.Add((step, line));
		}

		return isRefused ? null : step;
	}

	/// <summary>Whether the step starts with a word that another line starts with, with an error.</summary>
	private readonly bool RefuseStepStart(FigureLine line, string head)
	{
		var word = FigureSyntax.FirstWord(head);
		var name = FirstName(head);
		if (!FigureSyntax.StartsLine(word, _document.Kinds) || _refusedNames.Contains(name))
		{
			return false;
		}

		var rest = Trim(name.AsSpan(word.Length)).ToString().Trim('"');
		var isKind = FigureSyntax.IsKind(word, _document.Kinds) && _blocks.ContainsKey(rest);
		Error(
			isKind ? FigureProblems.InvalidLine : FigureProblems.NameNeedsQuotes,
			isKind ? $"A step of a route has no kind. Leave '{word}' out, and say what went wrong in the step's text."
				: $"'{word}' starts a line of its own kind. Write the name in double quotes: \"{name}\".",
			line,
			line.Start,
			isKind ? word.Length : Math.Max(name.Length, 1));
		return true;
	}

	/// <summary>Reads one part of a step, which is not the one before it.</summary>
	private FigureEnd? ReadStepStop(FigureLine line, int start, int end, string head, FigureBlock? last, out FigureBlock? block)
	{
		block = null;
		start = Skip(start, end);
		var length = Trim(_source[start..end]).Length;
		if (ReadBlockEnd(line, start, end, head, null) is not { } stop)
		{
			return null;
		}

		block = _blocks[stop.Names[0]];
		if (_mapGroups.TryGetValue(block, out var group))
		{
			var names = new List<string>();
			AddPartNames(group, names);
			Error(
				FigureProblems.UnknownBlock,
				$"'{block.Display}' is a group, and a step goes from part to part. Name the one in it that the step reaches{(names.Count is > 0 and <= MostNamedParts ? $": {MockupProblems.List([.. names], "or")}" : "")}.",
				line,
				start,
				length);
			return null;
		}

		if (ReferenceEquals(block, last))
		{
			Error(FigureProblems.InvalidLine, $"A step goes to another part, and this one stays at '{block.Display}'. Write what happens inside a part in the part's sentence, or in the text of the step that comes to it.", line, start, length);
			return null;
		}

		return stop;
	}

	private static void AddPartNames(FigureMapPart group, List<string> names)
	{
		foreach (var part in group.Parts)
		{
			if (part.IsGroup)
			{
				AddPartNames(part, names);
			}
			else
			{
				names.Add($"'{part.Block.Names[0].Text}'");
			}
		}
	}

	/// <summary>Adds an error for a name that no part and no group of the map has. Without a part the map has an error of its own, which every step would repeat.</summary>
	private readonly void RefusePart(FigureLine line, int offset, int length, string name, string head)
	{
		if (_partNames.Count == 0)
		{
			return;
		}

		var nearest = Nearest(name, _partNames);
		Error(
			FigureProblems.UnknownBlock,
			$"The step '{Shown(head)}' names no part '{name}'.{(nearest is null ? $" Write a line for it in its group under 'map:': '{name}: <what it does>'." : Meant(nearest))}",
			line,
			offset,
			length);
	}
}
