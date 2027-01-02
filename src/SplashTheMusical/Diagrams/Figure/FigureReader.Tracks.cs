using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	private const string StageForm = "name: what the stage is";
	private const string TrackForm = "track <name>: <one sentence>";
	private const string StationForm = "stage [role, mark]: what happens there";
	private const string BesideForm = "beside <stage> as <name> [role]: <why it stands there>";

	/// <summary>A message names every stage of a figure that has no more than these.</summary>
	private const int MostNamedStages = 12;

	private void ReadStages(int index)
	{
		var start = AfterColon(index, "stages", "<heading>", once: true);
		if (start < 0)
		{
			_mayHaveArrangement = true;
			return;
		}

		var line = _lines[index];
		var stages = new FigureStages { Heading = TextIn(start, line.End) };
		_document.Stages = stages;
		var end = EndOf(index);
		if (end == index + 1)
		{
			Error(FigureProblems.NoArrangement, $"'stages:' has no stage. Write each on an indented line, in order, '{StageForm}'.", line);
		}

		for (var child = index + 1; child < end; child = EndOf(child))
		{
			var last = EndOf(child);
			if (ReadStage(child, isGroup: last > child + 1) is not { } stage)
			{
				_hasRefusedStage = true;
				continue;
			}

			stages.Stages.Add(stage);
			for (var inner = child + 1; inner < last; inner = EndOf(inner))
			{
				if (EndOf(inner) > inner + 1)
				{
					Error(FigureProblems.InvalidIndent, "A group holds stages and no other group. Give this line the indent of the stage above it.", _lines[inner + 1]);
				}

				if (ReadStage(inner, isGroup: false) is { } held)
				{
					stage.Stages.Add(held);
				}
				else
				{
					_hasRefusedStage = true;
				}
			}
		}
	}

	/// <summary>Reads <c>name: words</c>, or gives <c>null</c> with an error.</summary>
	private FigureStage? ReadStage(int index, bool isGroup)
	{
		var line = _lines[index];
		var what = isGroup ? "group" : "stage";
		_context.Checkpoint.Check(line.Line);
		Count(line);
		var headEnd = HeadEnd(line);
		if (FigureSyntax.ArrowIn(_source[line.Start..headEnd], 0, out _) >= 0)
		{
			Error(FigureProblems.MisplacedEdge, "The stages follow each other in the order of their lines. Write an edge under the 'track' that goes its way.", line);
			return null;
		}

		if (FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "[") is var bracket and >= 0)
		{
			Error(FigureProblems.InvalidLine, $"A {what} has no role and no mark. Write them where a track has the stage: '{StationForm}'.", line, bracket, headEnd - bracket);
			headEnd = bracket;
		}

		var first = FigureSyntax.FirstWord(_source[line.Start..headEnd]);
		if (FigureSyntax.StartsLine(first, _document.Kinds))
		{
			var written = Trim(_source[line.Start..headEnd]).ToString();
			Error(
				FigureProblems.NameNeedsQuotes,
				$"{StartsWith(first)} Give the {what} another name, or write \"{written}\" in double quotes here and in its tracks.",
				line,
				line.Start,
				written.Length);
			return null;
		}

		if (Name(line, line.Start, headEnd) is not { } text)
		{
			return null;
		}

		var name = Code(text) is { } code ? new FigureName(code, true) : new FigureName(text);
		var stage = new FigureStage(name, TextIn(HeadEnd(line) + 1, line.End), line.Line, ColumnOf(line, line.Start));
		var other = _groups.GetValueOrDefault(name.Text) ?? (_stageOrder.TryGetValue(name.Text, out var at) ? _stageList[at] : null);
		if (other is not null)
		{
			Error(FigureProblems.DuplicateName, $"The name '{name.Text}' is the {(_groups.ContainsKey(name.Text) ? "group" : "stage")} of line {other.Line} already. Give this {what} another name.", line, line.Start, headEnd - line.Start);
		}
		else if (isGroup)
		{
			_groups.Add(name.Text, stage);
		}
		else
		{
			_stageOrder.Add(name.Text, _stageList.Count);
			_stageList.Add(stage);
			_stageNames.Add(name.Text);
		}

		return stage;
	}

	/// <summary>Why a name that starts with the word needs quotes, as a message says it.</summary>
	private readonly string StartsWith(ReadOnlySpan<char> word) =>
		FigureSyntax.IsKind(word, _document.Kinds) ? $"'{word.ToString()}' is a kind, and a kind starts an edge." : $"'{word.ToString()}' starts a line of its own kind.";

	private void ReadTracks()
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var index in _tracks)
		{
			var line = _lines[index];
			_context.Checkpoint.Check(line.Line);
			Count(line);
			var start = line.Start + FigureSyntax.Track.Length;
			if (start == line.End || _source[start] == ':')
			{
				Error(FigureProblems.InvalidLine, $"The track has no name. Write '{TrackForm}'.", line, line.Start, FigureSyntax.Track.Length);
				continue;
			}

			var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: true);
			var headEnd = colon < 0 ? line.End : start + colon;
			start = Skip(start, headEnd);
			if (Name(line, start, headEnd) is not { } text)
			{
				continue;
			}

			var name = Code(text) is { } code ? new FigureName(code, true) : new FigureName(text);
			var track = new FigureTrack(name, TextIn(headEnd + 1, line.End), line.Line, ColumnOf(line, line.Start));
			_document.Tracks.Add(track);
			if (!names.TryAdd(name.Text, line.Line))
			{
				Error(FigureProblems.DuplicateName, $"'{name.Text}' is the track of line {names[name.Text]} already. Give this track another name.", line, start, headEnd - start);
			}

			if (track.Sentence is null)
			{
				Warning(FigureProblems.NoSentence, $"The track '{name.Text}' has no sentence. Say in one sentence what this process is.", line, line.Start, headEnd - line.Start);
			}

			ReadStations(index, track);
		}
	}

	/// <summary>Reads the lines under a track: its stations, then what stands beside them, and then its edges, which name both.</summary>
	private void ReadStations(int index, FigureTrack track)
	{
		var end = EndOf(index);

		// The place of each station by the stage's name and by the track's own name for it.
		var places = new Dictionary<string, int>(StringComparer.Ordinal);
		var (hasStation, hasRefused) = (false, false);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (!IsEdge(child) && !IsBeside(child))
			{
				hasStation = true;
				hasRefused |= !ReadStation(child, track, places);
			}
		}

		if (!hasStation)
		{
			Error(FigureProblems.InvalidLine, $"The track '{track.Name.Text}' has no stage. Write each that it has on an indented line, '{StationForm}'.", _lines[index]);
			return;
		}

		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (!IsEdge(child) && IsBeside(child))
			{
				ReadBeside(child, track, places, hasRefused);
			}
		}

		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsEdge(child))
			{
				_context.Checkpoint.Check(_lines[child].Line);
				Count(_lines[child]);
				if (ReadTrackEdge(child, track, places, hasRefused) is { } edge)
				{
					track.Edges.Add(edge);
				}
			}
		}
	}

	private readonly bool IsBeside(int index) => FigureSyntax.FirstWord(Text(_lines[index])).SequenceEqual(FigureSyntax.Beside);

	/// <summary>Reads <c>stage as name [role, mark]: sentence</c>. Gives whether the track has the stage that the line names.</summary>
	private bool ReadStation(int index, FigureTrack track, Dictionary<string, int> places)
	{
		var line = _lines[index];
		if (IsNote(index))
		{
			Error(FigureProblems.InvalidIndent, "A note about a stage of a track has more indent than the stage, and stands on a line under it.", line);
			return true;
		}

		if (_source[line.Start] == '>')
		{
			Error(FigureProblems.InvalidLine, $"A track has no hops, because it goes from each of its stages to the next. Write a stage here: '{StationForm}'.", line);
			return true;
		}

		if (ReadStageLine(index, line.Start, out var nameEnd, out var own) is not { } block)
		{
			return false;
		}

		var stage = block.Names[0].Text;
		if (!_stageOrder.TryGetValue(stage, out var at))
		{
			RefuseStage(line, line.Start, nameEnd - line.Start, stage, track, own);
			return false;
		}

		var name = own ?? _stageList[at].Name;
		block.Names[0] = name;
		if (places.TryGetValue(stage, out var placed))
		{
			Error(
				FigureProblems.DuplicateName,
				$"The track '{track.Name.Text}' has the stage '{stage}' already, on line {track.Stations[placed].Block.Line}. Write what stands beside it as '{FigureSyntax.Beside} {stage} as <name>: <why it stands there>'.",
				line,
				line.Start,
				nameEnd - line.Start);
			return true;
		}

		if (own is not null && ((own.Text != stage && (_stageOrder.ContainsKey(own.Text) || _groups.ContainsKey(own.Text))) || places.ContainsKey(own.Text)))
		{
			Error(FigureProblems.DuplicateName, $"'{own.Text}' names another stage already. Give '{stage}' another name in this track.", line, line.Start, nameEnd - line.Start);
			return true;
		}

		if (track.Stations.Count > 0 && track.Stations[^1].Stage is var last && _stageOrder[last] > at)
		{
			Error(
				FigureProblems.StageOrder,
				$"'{stage}' stands before '{last}' in 'stages:', and after it in this track. A track passes the stages in their order. Write a way back as an edge: '{last} -> {stage}: <what happens>'.",
				line,
				line.Start,
				nameEnd - line.Start);
			return true;
		}

		places.Add(stage, track.Stations.Count);
		if (own is not null && own.Text != stage)
		{
			places.Add(own.Text, track.Stations.Count);
		}

		track.Stations.Add(new FigureStation(stage, block));
		return true;
	}

	/// <summary>
	/// Reads a line of a track that names a stage from <paramref name="start"/> on. The block has the stage's name, and
	/// <paramref name="own"/> is the name after <c>as</c>. Gives <c>null</c> with an error.
	/// </summary>
	private FigureBlock? ReadStageLine(int index, int start, out int nameEnd, out FigureName? own)
	{
		var line = _lines[index];
		own = null;
		_context.Checkpoint.Check(line.Line);
		Count(line);
		var headEnd = HeadEnd(line);
		var bracket = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], start, "[");
		nameEnd = start + Trim(_source[start..(bracket < 0 ? headEnd : bracket)]).Length;
		var renamed = FigureSyntax.IndexOutsideQuotes(_source[..nameEnd], start, FigureSyntax.As);
		var stageEnd = renamed < 0 ? nameEnd : renamed;
		var first = FigureSyntax.FirstWord(_source[start..stageEnd]);
		if (FigureSyntax.StartsLine(first, _document.Kinds))
		{
			var written = Trim(_source[start..stageEnd]).ToString();
			Error(FigureProblems.NameNeedsQuotes, $"{StartsWith(first)} Write the stage in double quotes: \"{written}\".", line, start, written.Length);
			return null;
		}

		if (Name(line, start, stageEnd) is not { } stage || (renamed >= 0 && Name(line, renamed + FigureSyntax.As.Length, nameEnd) is null))
		{
			return null;
		}

		var block = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		block.Names.Add(new FigureName(Code(stage) ?? stage));
		if (renamed >= 0)
		{
			var text = Name(line, renamed + FigureSyntax.As.Length, nameEnd)!;
			own = Code(text) is { } code ? new FigureName(code, true) : new FigureName(text);
		}

		if (bracket >= 0)
		{
			ReadTags(line, bracket, headEnd, block);
		}

		_ = ReadSentence(line, headEnd, block);
		ReadRows(index, block, FigureBlockPart.Track);
		return block;
	}

	/// <summary>Adds an error for a stage that the figure does not have, unless a stage without a name was refused.</summary>
	/// <param name="own">The name after <c>as</c>, or <c>null</c>.</param>
	private readonly void RefuseStage(FigureLine line, int offset, int length, string name, FigureTrack track, FigureName? own)
	{
		if (_stageNames.Count == 0)
		{
			return;
		}

		if (_groups.TryGetValue(name, out var group))
		{
			var held = group.Stages.ConvertAll(static stage => stage.Name.Text);
			Error(FigureProblems.UnknownStage, $"'{name}' is a group of stages. Name the one that the track '{track.Name.Text}' has: {MockupProblems.List([.. held], "or")}.", line, offset, length);
			return;
		}

		var nearest = Nearest(name, _stageNames);
		if (nearest is null && _hasRefusedStage)
		{
			return;
		}

		var all = _stageNames.Count <= MostNamedStages ? $" The stages are {MockupProblems.List([.. _stageNames])}." : "";
		var form = own is null ? $" Write one of them, with the track's own name after it, '<stage> as {name}', or add a line for it under 'stages:'." : " Write one of them, or add a line for it under 'stages:'.";
		Error(
			FigureProblems.UnknownStage,
			$"The track '{track.Name.Text}' names no stage '{name}'.{(nearest is null ? all + form : Meant(nearest))}",
			line,
			offset,
			Math.Max(length, 1));
	}

	/// <summary>Reads <c>beside stage as name [role]: sentence</c>.</summary>
	private void ReadBeside(int index, FigureTrack track, Dictionary<string, int> places, bool hasRefused)
	{
		var line = _lines[index];
		var start = Skip(line.Start + FigureSyntax.Beside.Length, line.End);
		if (start >= HeadEnd(line))
		{
			Error(FigureProblems.InvalidLine, $"The line names no stage. Write '{BesideForm}', or write a stage named {FigureSyntax.Beside} in double quotes.", line);
			return;
		}

		if (ReadStageLine(index, start, out var nameEnd, out var own) is not { } block)
		{
			return;
		}

		var stage = block.Names[0].Text;
		if (!places.TryGetValue(stage, out var at))
		{
			if (!_stageOrder.ContainsKey(stage) && Nearest(stage, NamesOf(places)) is null)
			{
				RefuseStage(line, start, nameEnd - start, stage, track, own);
			}
			else if (!hasRefused)
			{
				Error(
					FigureProblems.UnknownStage,
					$"The track '{track.Name.Text}' does not have the stage '{stage}', so nothing stands beside it.{Meant(Nearest(stage, NamesOf(places)))}",
					line,
					start,
					nameEnd - start);
			}

			return;
		}

		if (own is null)
		{
			Error(FigureProblems.InvalidLine, $"What stands beside a stage has a name of its own. Write '{FigureSyntax.Beside} {stage} as <name> [role]: <why it stands there>'.", line, start, nameEnd - start);
			return;
		}

		block.Names[0] = own;
		var station = track.Stations[at];
		if (station.Beside is { } other)
		{
			Error(FigureProblems.DuplicateName, $"'{other.Display}' stands beside '{stage}' already, on line {other.Line}. One block stands beside a stage, so write both as one.", line, start, nameEnd - start);
			return;
		}

		if (_stageOrder.ContainsKey(own.Text) || places.ContainsKey(own.Text))
		{
			Error(FigureProblems.DuplicateName, $"'{own.Text}' is the name of a stage already. Give what stands beside '{stage}' another name.", line, start, nameEnd - start);
			return;
		}

		if (block.Sentence is null)
		{
			Warning(FigureProblems.NoSentence, $"The block '{own.Text}' has no sentence. Say in one sentence why it stands beside '{stage}'.", line, line.Start, HeadEnd(line) - line.Start);
		}

		station.Beside = block;
	}

	private static List<string> NamesOf(Dictionary<string, int> places) => [.. places.Keys];

	/// <summary>Reads <c>kind from -> to: text</c>, whose ends are stages that the track has.</summary>
	private FigureChain? ReadTrackEdge(int index, FigureTrack track, Dictionary<string, int> places, bool hasRefused)
	{
		const string Form = "An edge of a track joins two of its stages with one arrow, 'from -> to: what happens'.";
		var line = _lines[index];
		var headEnd = HeadEnd(line);
		var start = line.Start;
		RefuseLinesUnder(index, "an edge of a track");
		string? kind = null;
		var word = FigureSyntax.FirstWord(_source[start..headEnd]);
		var rest = Skip(start + word.Length, headEnd);
		var whole = FirstName(_source[start..headEnd]);
		if (FigureSyntax.IsKind(word, _document.Kinds) && !StartsWithArrow(_source[rest..headEnd]))
		{
			if (places.ContainsKey(whole) && !places.ContainsKey(FirstName(_source[rest..headEnd]).Trim('"')))
			{
				Error(FigureProblems.NameNeedsQuotes, $"'{word.ToString()}' is a kind, and a kind starts an edge. Write the stage's name in double quotes: \"{whole}\".", line, start, whole.Length);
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

		var arrow = FigureSyntax.ArrowIn(_source[..headEnd], start, out var length);
		if (length != 2
			|| FigureSyntax.ArrowIn(_source[..headEnd], arrow + length, out _) >= 0
			|| FigureSyntax.IndexOutsideQuotes(_source[..headEnd], start, ",") >= 0
			|| head.StartsWith(FigureSyntax.Join + " ->", StringComparison.Ordinal)
			|| head.StartsWith(FigureSyntax.Any + " ->", StringComparison.Ordinal))
		{
			Error(FigureProblems.InvalidLine, $"{Form} Write each on a line of its own, and with no 'join' and no 'any'.", line, start, headEnd - start);
			return null;
		}

		if (arrow == start || Skip(arrow + length, headEnd) == headEnd)
		{
			Error(FigureProblems.InvalidLine, $"{Form} This one names nothing at a side of its arrow.", line, start, headEnd - start);
			return null;
		}

		var from = ReadTrackEnd(line, start, arrow, head, track, places, hasRefused, isFirst: kind is null);
		var to = from is null ? null : ReadTrackEnd(line, arrow + length, headEnd, head, track, places, hasRefused, isFirst: false);
		if (from is null || to is null)
		{
			return null;
		}

		if (kind is null or FigureSyntax.Flow && places[to.Names[0]] == places[from.Names[0]] + 1)
		{
			Error(
				FigureProblems.InvalidLine,
				$"The track goes from '{from.Names[0]}' to '{to.Names[0]}' by itself, because that is its next stage. Leave the edge out, and write what happens in the sentence of a stage.",
				line,
				start,
				headEnd - start);
			return null;
		}

		return new FigureChain { Kind = kind, Text = text, Stops = [new FigureStop([from]), new FigureStop([to])], Line = line.Line, Column = ColumnOf(line, line.Start) };
	}

	/// <summary>Reads the name of a stage at one side of an edge's arrow.</summary>
	/// <param name="isFirst">Whether the name may hold a word that the author meant as a kind.</param>
	private readonly FigureEnd? ReadTrackEnd(FigureLine line, int start, int end, string head, FigureTrack track, Dictionary<string, int> places, bool hasRefused, bool isFirst)
	{
		start = Skip(start, end);
		var length = Trim(_source[start..end]).Length;
		if (Name(line, start, end) is not { } written)
		{
			return null;
		}

		var name = Code(written) ?? written;
		if (places.ContainsKey(name))
		{
			return new FigureEnd(FigureEndKind.Block, [name], line.Line, ColumnOf(line, start));
		}

		foreach (var station in track.Stations)
		{
			if (station.Beside is { } beside && beside.Names[0].Text == name)
			{
				Error(FigureProblems.UnknownStage, $"'{name}' stands beside '{station.Stage}', and goes back to it. Write the edge with '{station.Stage}' in its place.", line, start, length);
				return null;
			}
		}

		if (_stageOrder.ContainsKey(name))
		{
			if (!hasRefused)
			{
				Error(FigureProblems.UnknownStage, $"The track '{track.Name.Text}' does not have the stage '{name}', so '{Shown(head)}' does not reach it. Name a stage that it has, or write a line for this one.", line, start, length);
			}

			return null;
		}

		var names = NamesOf(places);
		var nearest = Nearest(name, names);
		if (isFirst && written[0] != '"' && RefuseKindBefore(line, start, name, places, nearest))
		{
			return null;
		}

		if (nearest is not null || (!hasRefused && !_hasRefusedStage && names.Count > 0))
		{
			string[] stages = [.. track.Stations.ConvertAll(static station => station.Stage)];
			Error(
				FigureProblems.UnknownStage,
				$"The edge '{Shown(head)}' names no stage '{name}' of the track '{track.Name.Text}'.{(nearest is null ? $" Its stages are {MockupProblems.List(stages)}." : Meant(nearest))}",
				line,
				start,
				length);
		}

		return null;
	}

	/// <summary>Whether a stage of the track stands after the first word of the name, which is then where a kind stands, with an error.</summary>
	private readonly bool RefuseKindBefore(FigureLine line, int start, string name, Dictionary<string, int> places, string? nearest)
	{
		var space = name.IndexOf(' ');
		if (space < 0 || !places.ContainsKey(Trim(name.AsSpan(space)).ToString()) || (nearest is not null && Closest(name, NamesOf(places)) is not null))
		{
			return false;
		}

		var kind = name[..space];
		var kinds = new List<string>(FigureSyntax.KnownKinds);
		kinds.AddRange(_document.Kinds.ConvertAll(static definition => definition.Name));
		var meant = Nearest(kind, kinds);
		Error(
			FigureProblems.UnknownKind,
			$"'{kind}' is not a kind of this figure.{(meant is null ? $" The kinds are {MockupProblems.List([.. kinds])}. Write one of them, or define it with no indent: 'kind {kind} = <tone>: <what it says>'." : Meant(meant))}",
			line,
			start,
			kind.Length);
		return true;
	}

	/// <summary>
	/// Reads the rows of <c>table:</c>, each with a cell for every <c>track</c> line or, in a figure without tracks, with as
	/// many as the first row. The table of a figure with questions, lanes or chains is refused as a whole.
	/// </summary>
	private void ReadTable()
	{
		if (_table == 0 || _arrangement is FigureArrangement.Questions or FigureArrangement.Lanes or FigureArrangement.Nest)
		{
			return;
		}

		var line = _lines[_table];
		var table = new FigureTable { Heading = TextIn(line.Start + "table:".Length, line.End) };
		_document.Table = table;
		var end = EndOf(_table);
		if (end == _table + 1)
		{
			var cells = _arrangement == FigureArrangement.Tracks ? "a cell for each track" : "as many cells in each";
			Error(FigureProblems.InvalidLine, $"'table:' has no row. Write each on an indented line, 'Heading: cell | cell', with {cells}, or leave the line out.", line);
		}

		for (var child = _table + 1; child < end; child = EndOf(child))
		{
			RefuseLinesUnder(child, "a row of the table");
			Count(_lines[child]);
			if (ReadTableRow(_lines[child]) is { } row)
			{
				table.Rows.Add(row);
			}
		}
	}

	private FigureTableRow? ReadTableRow(FigureLine line)
	{
		var text = Text(line);
		var colon = FigureSyntax.HeadingEnd(text);
		if (colon <= 0)
		{
			Error(FigureProblems.InvalidLine, "A row of the table starts with what it compares: 'It takes: 1 day | 2 days'.", line);
			return null;
		}

		var heading = Trim(text[..colon]).ToString();
		var cells = FigureSyntax.Cells(text[(colon + 1)..]);
		if (_tracks.Count > 0 && cells.Count != _tracks.Count)
		{
			var names = _document.Tracks.ConvertAll(static track => track.Name.Text);
			Error(
				FigureProblems.TableCells,
				$"The row '{Shown(heading)}' has {cells.Count} {(cells.Count == 1 ? "cell" : "cells")}, and the figure has {_tracks.Count} {(_tracks.Count == 1 ? "track" : "tracks")}. Write one for each, with ' | ' between them{(names.Count == _tracks.Count ? $": {Shown(string.Join(" | ", names))}" : "")}.",
				line);
			return null;
		}

		if (_firstRow == 0)
		{
			(_firstCells, _firstRow) = (cells.Count, line.Line);
		}
		else if (_arrangement != FigureArrangement.Tracks && cells.Count != _firstCells)
		{
			Error(
				FigureProblems.TableCells,
				$"The row '{Shown(heading)}' has {cells.Count} {(cells.Count == 1 ? "cell" : "cells")}, and the first row, on line {_firstRow}, has {_firstCells}. Write as many in every row, with ' | ' between them.",
				line);
			return null;
		}

		for (var i = 0; i < cells.Count; i++)
		{
			if (cells[i].Length == 0)
			{
				Error(FigureProblems.InvalidLine, $"Cell {i + 1} of the row '{Shown(heading)}' is empty. Write what holds there, such as 'none'.", line);
				return null;
			}
		}

		return new FigureTableRow(heading, cells, line.Line, ColumnOf(line, line.Start));
	}

	private readonly void WarnOfTracks()
	{
		if (_document.Stages is null)
		{
			return;
		}

		var used = new HashSet<string>(StringComparer.Ordinal);
		foreach (var track in _document.Tracks)
		{
			foreach (var station in track.Stations)
			{
				_ = used.Add(station.Stage);
			}
		}

		foreach (var stage in _stageList)
		{
			if (!used.Contains(stage.Name.Text))
			{
				Problem(DiagnosticSeverity.Warning, FigureProblems.Unreached, $"No track has the stage '{stage.Name.Text}'. Write it in a track, or leave it out.", stage.Line, stage.Column, 0);
			}
		}

		if (_document.Tracks is [var only])
		{
			Problem(DiagnosticSeverity.Warning, FigureProblems.OneTrack, "The figure has one track, and tracks compare processes. Write a 'path:' for one process.", only.Line, only.Column, 0);
		}
	}
}
