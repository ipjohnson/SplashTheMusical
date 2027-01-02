using SplashTheMusical.Mockups;

namespace SplashTheMusical.Diagrams.Figure;

internal ref partial struct FigureReader
{
	/// <summary>The ticks of a clock or a panel are at most these, which is more than any picture has room for.</summary>
	internal const int MostTicks = 200;

	private const string TimeForm = "time <start> .. <end>";
	private const string SpanForm = "name [role] <start> .. <end>: text";
	private const string MomentForm = "at <time> -> <lane>: what happens";
	private const string LaneForm = "lane <name>: <one sentence>";
	private const string StripForm = "strip <name>: <one sentence>";
	private const string PanelForm = "<start> .. <end>, tick <length>: what it shows";
	private const string CountForm = "count <name>: <what it says>";
	private const string CalloutForm = "callout <time or span> in <lane>: <text>";

	/// <summary>The spans of a row as it is read, each with its line.</summary>
	private sealed class SpanRow
	{
		public List<(FigureSpan Span, FigureLine Line)> Read { get; } = [];

		/// <summary>Whether the line above was refused, so that a span with no start gets no error of its own.</summary>
		public bool LastRefused { get; set; }

		public List<FigureSpan> Spans() => Read.ConvertAll(static read => read.Span);
	}

	/// <summary>Keeps the line of a word that a figure has once, and gives its index, or <paramref name="first"/> with an error for a second one.</summary>
	private readonly int OnceAt(int index, string word, int first)
	{
		var line = _lines[index];
		if (_once.TryAdd(word, line.Line))
		{
			return index;
		}

		Error(FigureProblems.DuplicateLine, $"A figure has one '{word}', and it is on line {_once[word]}. Leave one of them out.", line, line.Start, word.Length);
		return first;
	}

	/// <summary>Reads the clock and then what stands on it, because every other line is read by the clock's form.</summary>
	private void ReadLanes()
	{
		if (_time > 0)
		{
			ReadClock();
		}

		// A moment may lead to a lane that stands under its own.
		var lanes = new List<(FigureLane Lane, int Index)>();
		foreach (var index in _laneLines)
		{
			if (ReadLaneLine(index) is { } lane)
			{
				lanes.Add((lane, index));
			}
		}

		ReadStrip();
		ReadPanels();
		foreach (var (lane, index) in lanes)
		{
			ReadLaneParts(lane, index);
		}

		foreach (var index in _countLines)
		{
			ReadCount(index);
		}

		foreach (var index in _calloutLines)
		{
			ReadCallout(index);
		}

		if (_document.Clock is { End: null } clock && !_problems.Exists(static problem => problem.Severity == DiagnosticSeverity.Error))
		{
			var line = _lines[_time];
			if (_lastTime <= clock.Start)
			{
				Error(FigureProblems.InvalidTime, $"The clock runs on from {clock.Shown(clock.Start)}, and no other time of the figure says how far to draw it. Give it an end: '{TimeForm}'.", line);
			}
			else
			{
				RefuseCloseTicks(line, clock.Tick, clock.Start, _lastTime);
			}
		}
	}

	private void ReadClock()
	{
		var line = _lines[_time];
		RefuseLinesUnder(_time, $"'{FigureSyntax.Time}'");
		var start = line.Start + FigureSyntax.Time.Length;
		if (start < line.End && _source[start] == ':')
		{
			Error(FigureProblems.InvalidLine, $"The times stand after the word with no colon between them. Write '{TimeForm}'.", line, line.Start, FigureSyntax.Time.Length + 1);
			start++;
		}

		var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: false);
		if (colon >= 0)
		{
			Error(FigureProblems.InvalidLine, $"The clock takes no text. Write '{TimeForm}', and what it covers in 'subtitle:'.", line, start + colon, line.End - start - colon);
			return;
		}

		if (!ReadRange(line, start, line.End, TimeForm, out var range))
		{
			return;
		}

		if (range.Start is not { } first)
		{
			Error(FigureProblems.InvalidTime, $"The clock has no start. Write '{TimeForm}'.", line);
			return;
		}

		FigureTimeUnit? given = range.End is { } written ? written.Unit ?? first.Unit : first.Unit;
		if (first.Form == FigureTimeForm.Number && given is null)
		{
			Error(
				FigureProblems.InvalidTime,
				$"Nothing says what the numbers of the clock count. Write a unit after {(range.End is null ? "its start" : "its end")}, such as '{FigureSyntax.Time} 0 .. 30 min'. The units are {MockupProblems.List(FigureTimes.Units)}.",
				line,
				range.StartAt,
				range.Stop - range.StartAt);
			return;
		}

		var unit = given ?? FigureTimeUnit.Minute;
		var open = new FigureClock(first.Form, unit, 0, null);
		var from = open.Read(first, null)!.Value;
		double? to = null;
		if (range.End is { } last)
		{
			to = open.Read(last, first.Form == FigureTimeForm.Date ? FigureTimes.DayOf(from) : null);
			if (to is null)
			{
				Error(
					FigureProblems.InvalidTime,
					$"The clock starts at '{TextIn(range.StartAt, range.Dots)}' and ends at '{TextIn(range.EndAt, range.Stop)}', which are two forms of a time. Write both in one.",
					line,
					range.EndAt,
					range.Stop - range.EndAt);
				return;
			}

			if (to <= from)
			{
				Error(
					FigureProblems.TimeOrder,
					$"The clock starts at {open.Shown(from)} and ends at {open.Shown(to.Value)}, which is not later. Change one of them."
						+ (first.Form == FigureTimeForm.Clock ? $" A clock that runs past midnight has dates: '{FigureSyntax.Time} 2027-03-03 22:00 .. 2027-03-04 02:00'." : ""),
					line,
					range.StartAt,
					range.Stop - range.StartAt);
				return;
			}

			RefuseCloseTicks(line, range.Tick, from, to.Value, open);
		}

		_document.Clock = new FigureClock(first.Form, unit, from, to, range.Tick, line.Line, ColumnOf(line, line.Start));
	}

	/// <summary>What stands between the word or the indent of a line and its text: <c>start .. end, tick length</c>.</summary>
	private struct TimeRange
	{
		/// <summary>The start, or <c>null</c> without one.</summary>
		public FigureTime? Start { get; set; }

		/// <summary>The end, or <c>null</c> without one.</summary>
		public FigureTime? End { get; set; }

		public FigureDuration? Tick { get; set; }

		/// <summary>The offsets in the source of the start, the two dots, the end, and after the end.</summary>
		public int StartAt { get; set; }

		public int Dots { get; set; }

		public int EndAt { get; set; }

		public int Stop { get; set; }
	}

	/// <summary>Reads a start, an end and a tick, each of which may be missing. Gives <c>false</c> with an error.</summary>
	private readonly bool ReadRange(FigureLine line, int start, int end, string form, out TimeRange range)
	{
		range = new TimeRange();
		var comma = _source[start..end].IndexOf(',');
		var stop = comma < 0 ? end : start + comma;
		var isRead = true;
		if (comma >= 0)
		{
			range.Tick = ReadTick(line, stop + 1, end);
			isRead = range.Tick is not null;
		}

		start = Skip(start, stop);
		stop = start + Trim(_source[start..stop]).Length;
		var dots = FigureSyntax.DotsIn(_source[..stop], start);
		if (dots < 0)
		{
			Error(FigureProblems.InvalidLine, $"Write '{form}', with a space at each side of '{FigureSyntax.Dots}'.", line);
			return false;
		}

		(range.StartAt, range.Dots, range.Stop) = (start, dots, stop);
		range.EndAt = Skip(dots + FigureSyntax.Dots.Length, stop);
		if (start < dots)
		{
			range.Start = ReadTime(line, start, dots, null);
			isRead &= range.Start is not null;
		}

		if (range.EndAt < stop)
		{
			range.End = ReadTime(line, range.EndAt, stop, null);
			isRead &= range.End is not null;
		}

		return isRead;
	}

	private readonly FigureDuration? ReadTick(FigureLine line, int start, int end)
	{
		start = Skip(start, end);
		var text = Trim(_source[start..end]);
		if (FigureSyntax.FirstWord(text).SequenceEqual(FigureSyntax.Tick)
			&& FigureTimes.Read(text[FigureSyntax.Tick.Length..]) is { Form: FigureTimeForm.Number, Value: > 0, Unit: { } unit } read)
		{
			return new FigureDuration(read.Value / 1000, unit);
		}

		Error(
			FigureProblems.InvalidTime,
			$"After the comma stands the distance between two ticks, such as '{FigureSyntax.Tick} 5 min'. The units are {MockupProblems.List(FigureTimes.Units)}.",
			line,
			Math.Min(start, line.End - 1),
			Math.Max(text.Length, 1));
		return null;
	}

	private readonly void RefuseCloseTicks(FigureLine line, FigureDuration? tick, double from, double to, FigureClock? clock = null)
	{
		clock ??= _document.Clock!;
		if (tick is null || (to - from) / tick.Milliseconds <= MostTicks)
		{
			return;
		}

		var count = JsNumber.ToString(Math.Floor((to - from) / tick.Milliseconds));
		Error(FigureProblems.InvalidTime, $"A tick for each {tick.Text} from {clock.Shown(from)} to {clock.Shown(to)} makes {count} of them, and {MostTicks} is the most. Write a longer one.", line);
	}

	/// <summary>Reads the text from <paramref name="start"/> to <paramref name="end"/> as a time of any form, or gives <c>null</c> with an error.</summary>
	/// <param name="name">What an author may have meant as a name that ends with this text, or <c>null</c>.</param>
	private readonly FigureTime? ReadTime(FigureLine line, int start, int end, string? name)
	{
		var text = Trim(_source[start..end]);
		if (FigureTimes.Read(text) is { } time)
		{
			return time;
		}

		Error(
			FigureProblems.InvalidTime,
			$"'{Shown(text.ToString())}' is not a time. "
				+ (_document.Clock is { } clock ? $"Write it as the '{FigureSyntax.Time}' line has its times, such as '{clock.Shown(clock.Start)}'."
					: "A figure has clock times, as '08:30', dates with a time, as '2027-03-03 08:30', or numbers with a unit, as '30 min'.")
				+ Quote(name),
			line,
			start,
			text.Length);
		return null;
	}

	private static string Quote(string? name) => name is null ? "" : $" When it is part of the name, write the name in double quotes: \"{Shown(name)}\".";

	/// <summary>Reads a time in the form of the figure's clock. Gives <c>null</c> with an error, and without one when the clock was refused.</summary>
	/// <param name="day">The midnight a time without a date is counted from, or <c>null</c>.</param>
	private readonly double? ReadTimeOfClock(FigureLine line, int start, int end, double? day, string? name = null)
	{
		if (ReadTime(line, start, end, name) is not { } time || _document.Clock is not { } clock)
		{
			return null;
		}

		if (clock.Read(time, day) is { } read)
		{
			return read;
		}

		var text = Trim(_source[start..end]);
		var hasNoDate = clock.Form == FigureTimeForm.Date && time.Form == FigureTimeForm.Clock;
		Error(
			FigureProblems.InvalidTime,
			hasNoDate ? $"'{text}' has no date, and the figure's times are on more than one day. Write '{FigureTimes.DateText(FigureTimes.DayOf(clock.Start) + time.Value)}', or another date."
				: $"'{text}' is not written as the '{FigureSyntax.Time}' line has its times, such as '{clock.Shown(clock.Start)}'.{Quote(name)}",
			line,
			start,
			text.Length);
		return null;
	}

	/// <summary>The clock's start and end as a message shows them.</summary>
	private readonly string ClockShown()
	{
		var clock = _document.Clock!;
		return clock.Shown(clock.Start) + (clock.End is { } end ? " to " + clock.Shown(end) : " on");
	}

	/// <summary>Whether a start and an end are in order and inside the clock. Adds an error that names both when they are not.</summary>
	/// <param name="what">The span or the panel, as the start of a sentence.</param>
	/// <param name="name">What a moment in its place would say, or <c>null</c> where none may stand.</param>
	private bool IsInOrder(FigureLine line, double start, double? end, string what, string? name)
	{
		var clock = _document.Clock!;
		if (end is { } stop && stop <= start)
		{
			Error(
				FigureProblems.TimeOrder,
				stop < start ? $"{what} ends at {clock.Shown(stop)}, before it starts at {clock.Shown(start)}. Change one of them."
						+ (clock.Form == FigureTimeForm.Date && clock.OneDay is null ? " Write the date of its end when that is on a later day." : "")
					: $"{what} starts and ends at {clock.Shown(start)}, so it takes no time. Change one of them{(name is null ? "" : $", or write a moment: '{FigureSyntax.At} {clock.Written(start)}: {name}'")}.",
				line);
			return false;
		}

		if (start < clock.Start || (clock.End is { } last && (end > last || start > last || (end is null && start == last))))
		{
			Error(
				FigureProblems.OutsideTime,
				$"{what} runs from {clock.Shown(start)} {(end is { } shown ? "to " + clock.Shown(shown) : "on")}, and the figure's '{FigureSyntax.Time}' from {ClockShown()}. Change one of them.",
				line);
			return false;
		}

		_lastTime = Math.Max(_lastTime, end ?? start);
		return true;
	}

	/// <summary>Reads the time of a moment or a callout, which lies inside the clock.</summary>
	private double? ReadMomentTime(FigureLine line, int start, int end, string what)
	{
		if (ReadTimeOfClock(line, start, end, null) is not { } time)
		{
			return null;
		}

		var clock = _document.Clock!;
		if (time < clock.Start || time > clock.End)
		{
			Error(FigureProblems.OutsideTime, $"{what} stands at {clock.Shown(time)}, and the figure's '{FigureSyntax.Time}' runs from {ClockShown()}. Change one of them.", line, start, Trim(_source[start..end]).Length);
			return null;
		}

		_lastTime = Math.Max(_lastTime, time);
		return time;
	}

	/// <summary>Reads the name after the first word of a line and its text. Gives <c>null</c> with an error.</summary>
	private readonly FigureName? ReadNamedLine(int index, string word, string form, out string? text)
	{
		var line = _lines[index];
		text = null;
		var start = line.Start + word.Length;
		if (start == line.End || _source[start] == ':')
		{
			Error(FigureProblems.InvalidLine, $"The {word} has no name. Write '{form}'.", line, line.Start, word.Length);
			return null;
		}

		var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: true);
		var headEnd = colon < 0 ? line.End : start + colon;
		if (Name(line, start, headEnd) is not { } name)
		{
			return null;
		}

		text = TextIn(headEnd + 1, line.End);
		return Code(name) is { } code ? new FigureName(code, true) : new FigureName(name);
	}

	private FigureLane? ReadLaneLine(int index)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		if (ReadNamedLine(index, FigureSyntax.Lane, LaneForm, out var sentence) is not { } name)
		{
			_hasRefusedLane = true;
			return null;
		}

		var lane = new FigureLane(name, sentence, line.Line, ColumnOf(line, line.Start));
		_document.Lanes.Add(lane);
		if (_lanes.TryAdd(name.Text, lane))
		{
			_laneNames.Add(name.Text);
		}
		else
		{
			Error(FigureProblems.DuplicateName, $"'{name.Text}' is the lane of line {_lanes[name.Text].Line} already. Give this lane another name.", line, line.Start, HeadEnd(line) - line.Start);
		}

		return lane;
	}

	/// <summary>Reads the lines under a lane: its rows or its spans, its moments and its notes.</summary>
	private void ReadLaneParts(FigureLane lane, int index)
	{
		var end = EndOf(index);
		var hasRows = false;
		var hasParts = false;
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			hasRows |= IsLaneRow(child);
			hasParts |= !IsNote(child);
		}

		if (!hasParts)
		{
			Error(FigureProblems.InvalidLine, $"The lane '{lane.Name.Text}' has no span and no moment. Write each on an indented line, '{SpanForm}' or '{MomentForm}'.", _lines[index]);
			_ = _lanesWithRefused.Add(lane);
		}

		var spans = new SpanRow();
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsNote(child))
			{
				Add(lane.Notes, ReadNote(child));
			}
			else if (IsMoment(child))
			{
				if (ReadMoment(child, lane) is { } moment)
				{
					lane.Moments.Add(moment);
				}
			}
			else if (IsLaneRow(child))
			{
				ReadLaneRow(child, lane, names);
			}
			else if (hasRows)
			{
				Error(FigureProblems.InvalidLine, $"The lane '{lane.Name.Text}' has rows, so each of its spans stands under one of them. Give this line more indent, under its row.", _lines[child]);
				_ = _lanesWithRefused.Add(lane);
			}
			else
			{
				ReadSpan(child, spans, lane);
			}
		}

		if (spans.Read.Count > 0)
		{
			lane.Rows.Add(new FigureLaneRow { Spans = spans.Spans() });
			RefuseOverlaps(spans, byName: true);
		}
	}

	/// <summary>Whether a line of a lane names a row, which is one that has lines under it and no time and no role itself.</summary>
	private readonly bool IsLaneRow(int index)
	{
		var line = _lines[index];
		var headEnd = HeadEnd(line);
		return EndOf(index) > index + 1
			&& !IsNote(index)
			&& !IsMoment(index)
			&& FigureSyntax.DotsIn(_source[..headEnd], line.Start) < 0
			&& FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "[") < 0;
	}

	/// <summary>Whether a line starts with <c>at</c>, or with a kind and then <c>at</c>.</summary>
	private readonly bool IsMoment(int index)
	{
		var line = _lines[index];
		var first = Word(line);
		if (first.SequenceEqual(FigureSyntax.At))
		{
			return true;
		}

		var next = Skip(line.Start + first.Length, line.End);
		return FigureSyntax.IsKind(first, _document.Kinds) && next > line.Start + first.Length && FigureSyntax.FirstWord(_source[next..line.End]).SequenceEqual(FigureSyntax.At);
	}

	private void ReadLaneRow(int index, FigureLane lane, Dictionary<string, int> names)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		var headEnd = HeadEnd(line);
		FigureLaneRow? row = null;
		if (!RefusesFirstWord(line, line.Start, headEnd, "row") && Name(line, line.Start, headEnd) is { } text)
		{
			var name = Code(text) is { } code ? new FigureName(code, true) : new FigureName(text);
			if (!names.TryAdd(name.Text, line.Line))
			{
				Error(FigureProblems.DuplicateName, $"'{name.Text}' is the row of line {names[name.Text]} already. Give this row another name, or write its spans there.", line, line.Start, headEnd - line.Start);
			}

			row = new FigureLaneRow(name, TextIn(headEnd + 1, line.End), line.Line, ColumnOf(line, line.Start));
		}

		var spans = new SpanRow();
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsNote(child) || IsMoment(child))
			{
				Error(FigureProblems.InvalidIndent, $"A {(IsNote(child) ? "note" : "moment")} belongs to the whole lane. Give it the indent of the lane's rows.", _lines[child]);
				continue;
			}

			ReadSpan(child, spans, lane);
		}

		RefuseOverlaps(spans, byName: false);
		if (row is null)
		{
			_ = _lanesWithRefused.Add(lane);
		}
		else
		{
			lane.Rows.Add(new FigureLaneRow(row.Name, row.Words, row.Line, row.Column) { Spans = spans.Spans() });
		}
	}

	/// <summary>Whether the name of a span or a row starts with a word that starts another line, with an error.</summary>
	private readonly bool RefusesFirstWord(FigureLine line, int start, int end, string what)
	{
		var first = FigureSyntax.FirstWord(_source[start..end]);
		if (!FigureSyntax.StartsLine(first, _document.Kinds))
		{
			return false;
		}

		var written = Trim(_source[start..end]).ToString();
		Error(
			FigureProblems.NameNeedsQuotes,
			$"{(FigureSyntax.IsKind(first, _document.Kinds) ? $"'{first}' is a kind, and a kind starts a moment." : $"'{first}' starts a line of its own kind.")} Give the {what} another name, or write \"{written}\" in double quotes.",
			line,
			start,
			written.Length);
		return true;
	}

	/// <summary>Reads <c>name [role, mark] start .. end: text</c> into <paramref name="row"/>.</summary>
	/// <param name="lane">The lane, or <c>null</c> for a part of the strip.</param>
	private void ReadSpan(int index, SpanRow row, FigureLane? lane)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		if (ReadSpan(index, line, row, lane is not null) is { } span)
		{
			row.Read.Add((span, line));
			row.LastRefused = false;
			return;
		}

		row.LastRefused = true;
		if (lane is not null)
		{
			_ = _lanesWithRefused.Add(lane);
		}
	}

	private FigureSpan? ReadSpan(int index, FigureLine line, SpanRow row, bool inLane)
	{
		var headEnd = HeadEnd(line);
		var dots = FigureSyntax.DotsIn(_source[..headEnd], line.Start);
		if (dots < 0)
		{
			Error(
				IsEdge(index) ? FigureProblems.MisplacedEdge : FigureProblems.InvalidLine,
				IsEdge(index) ? $"A line to another lane starts with its time: '{MomentForm}'."
					: $"A span has a start and an end, '{SpanForm}', with a space at each side of '{FigureSyntax.Dots}'.{(inLane ? $" A moment is '{FigureSyntax.At} <time>: text', and a row has its spans on lines with more indent under it." : "")}",
				line);
			return null;
		}

		// What stands before the dots: the name, the brackets, and the start or nothing.
		var end = line.Start + Trim(_source[line.Start..dots]).Length;
		var bracket = FigureSyntax.IndexOutsideQuotes(_source[..end], line.Start, "[");
		var close = bracket < 0 ? -1 : FigureSyntax.IndexOutsideQuotes(_source[..end], bracket, "]");
		var tagsEnd = close < 0 ? end : close + 1;
		var nameEnd = bracket >= 0 ? bracket : line.Start + NameLength(_source[line.Start..end]);
		var timeAt = Skip(bracket >= 0 ? tagsEnd : nameEnd, end);
		if (Trim(_source[line.Start..nameEnd]).IsEmpty)
		{
			Error(FigureProblems.InvalidLine, $"The span has no name before its {(bracket < 0 ? "times" : "role")}. Write '{SpanForm}'.", line);
			return null;
		}

		if (RefusesFirstWord(line, line.Start, nameEnd, "span") || Name(line, line.Start, nameEnd) is not { } name)
		{
			return null;
		}

		var block = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		block.Names.Add(Code(name) is { } code ? new FigureName(code, true) : new FigureName(name));
		if (bracket >= 0)
		{
			ReadTags(line, bracket, tagsEnd, block);
		}

		if (block.End)
		{
			Error(FigureProblems.InvalidLine, $"'{FigureSyntax.End}' is a role of a block, and a span ends at its end time. Leave it out.", line, bracket, tagsEnd - bracket);
		}

		_ = ReadSentence(line, headEnd, block);
		ReadRows(index, block, FigureBlockPart.Span);
		var what = $"The span '{block.Display}'";
		var follows = timeAt == end;
		var start = follows ? StartAfter(line, row, what)
			: ReadTimeOfClock(line, timeAt, end, null, bracket < 0 && _source[line.Start] != '"' ? Trim(_source[line.Start..end]).ToString() : null);
		if (start is not { } first)
		{
			return null;
		}

		var stopAt = Skip(dots + FigureSyntax.Dots.Length, headEnd);
		var stop = stopAt == headEnd ? null : ReadTimeOfClock(line, stopAt, headEnd, _document.Clock!.Form == FigureTimeForm.Date ? FigureTimes.DayOf(first) : null);
		return (stop is not null || stopAt == headEnd) && IsInOrder(line, first, stop, what, block.Display)
			? new FigureSpan(block, first, stop, follows)
			: null;
	}

	/// <summary>The characters of the name that a text starts with, which a time may end.</summary>
	internal static int NameLength(ReadOnlySpan<char> text)
	{
		if (!text.StartsWith("\"", StringComparison.Ordinal))
		{
			return FigureTimes.TimeAtEnd(text);
		}

		var close = text[1..].IndexOf('"');
		return close < 0 ? text.Length : close + 2;
	}

	/// <summary>The start of a span that gives none, which is the end of the one above it.</summary>
	private readonly double? StartAfter(FigureLine line, SpanRow row, string what)
	{
		if (row.LastRefused || _document.Clock is not { } clock)
		{
			return null;
		}

		if (row.Read.Count == 0)
		{
			Error(FigureProblems.InvalidTime, $"{what} has no start, and no span stands above it. Write one before its '{FigureSyntax.Dots}', such as '{clock.Written(clock.Start)}'.", line);
			return null;
		}

		var above = row.Read[^1].Span;
		if (above.End is null)
		{
			Error(FigureProblems.InvalidTime, $"{what} has no start, and '{above.Name}' above it has no end. Write one of them.", line);
		}

		return above.End;
	}

	/// <summary>Adds an error for each span that starts before the one before it ends.</summary>
	/// <param name="byName">Whether only spans of one name are compared, because the lane names no rows.</param>
	private readonly void RefuseOverlaps(SpanRow row, bool byName)
	{
		var order = new List<int>();
		for (var i = 0; i < row.Read.Count; i++)
		{
			order.Add(i);
		}

		var read = row.Read;
		order.Sort((a, b) =>
		{
			var first = read[a].Span.Start.CompareTo(read[b].Span.Start);
			return first != 0 ? first : a.CompareTo(b);
		});
		var latest = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var at in order)
		{
			var (span, line) = read[at];
			var key = byName ? span.Name : "";
			if (!latest.TryGetValue(key, out var before))
			{
				latest.Add(key, at);
				continue;
			}

			var (other, otherLine) = read[before];
			if (other.End is not { } end || span.Start < end)
			{
				var clock = _document.Clock!;
				var ends = other.End is { } stop ? $"ends at {clock.Shown(stop)}" : "has no end";
				Error(
					FigureProblems.SpansOverlap,
					$"The span '{span.Name}' starts at {clock.Shown(span.Start)}, and '{other.Name}' of line {otherLine.Line}, which starts at {clock.Shown(other.Start)} in the same row, {ends}. "
						+ (byName ? "One name is one thing, which is not here twice at once. Change a time, or give one of them another name." : "Change a time, or move one of them to another row."),
					line);
			}

			if (other.End is not null && (span.End is null || span.End > other.End))
			{
				latest[key] = at;
			}
		}
	}

	/// <summary>Reads <c>kind at time -> lane: text</c>, of which the kind and the lane may be left out.</summary>
	private FigureMoment? ReadMoment(int index, FigureLane lane)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		RefuseLinesUnder(index, "a moment");
		var headEnd = HeadEnd(line);
		var start = line.Start;
		string? kind = null;
		if (!Word(line).SequenceEqual(FigureSyntax.At))
		{
			kind = Word(line).ToString();
			_ = _usedKinds.Add(kind);
			start = Skip(start + kind.Length, headEnd);
		}

		start = Skip(start + FigureSyntax.At.Length, headEnd);
		var arrow = FigureSyntax.ArrowIn(_source[..headEnd], start, out var length);
		var timeEnd = arrow < 0 ? headEnd : arrow;
		if (start >= timeEnd)
		{
			Error(FigureProblems.InvalidLine, $"The moment has no time. Write '{MomentForm}', or '{FigureSyntax.At} <time>: what happens' for one that leads nowhere.", line);
			return null;
		}

		if (FigureSyntax.DotsIn(_source[..timeEnd], start) >= 0)
		{
			Error(FigureProblems.InvalidLine, $"A moment has one time. What takes some is a span, which starts with a name: '{SpanForm}'.", line);
			return null;
		}

		string? target = null;
		var isRead = true;
		if (arrow >= 0)
		{
			var laneStart = Skip(arrow + length, headEnd);
			if (length != 2 || laneStart == headEnd || FigureSyntax.ArrowIn(_source[..headEnd], laneStart, out _) >= 0 || FigureSyntax.IndexOutsideQuotes(_source[..headEnd], laneStart, ",") >= 0)
			{
				Error(FigureProblems.InvalidLine, $"A moment leads to one other lane, '{MomentForm}'. Write each on a line of its own.", line, arrow, headEnd - arrow);
				isRead = false;
			}
			else
			{
				var found = FindLane(line, laneStart, headEnd, "The moment");
				if (ReferenceEquals(found, lane))
				{
					Error(FigureProblems.InvalidLine, $"The moment leads to the lane that it stands in. Name another lane, or write '{FigureSyntax.At} {Trim(_source[start..timeEnd])}: <what happens>'.", line, laneStart, headEnd - laneStart);
				}

				target = found?.Name.Text;
				isRead = found is not null;
			}
		}

		var text = TextIn(headEnd + 1, line.End);
		if (text is null && arrow < 0)
		{
			Warning(FigureProblems.NoSentence, $"The moment '{Trim(_source[line.Start..headEnd])}' has no text. Say after it what happens then.", line, line.Start, headEnd - line.Start);
		}
		else if (text is not null && arrow >= 0)
		{
			WarnOfLongLabel(line, Skip(headEnd + 1, line.End), text, $"'{Trim(_source[line.Start..headEnd])}'");
		}

		return ReadMomentTime(line, start, timeEnd, "The moment") is { } time && isRead
			? new FigureMoment(time, text, kind, target, line.Line, ColumnOf(line, line.Start))
			: null;
	}

	/// <summary>The lane that a line names, or <c>null</c> with an error, which a lane refused for its name takes the place of.</summary>
	/// <param name="what">What names the lane, as the start of a sentence.</param>
	private readonly FigureLane? FindLane(FigureLine line, int start, int end, string what)
	{
		start = Skip(start, end);
		if (Name(line, start, end) is not { } written)
		{
			return null;
		}

		var name = Code(written) ?? written;
		if (_lanes.TryGetValue(name, out var lane))
		{
			return lane;
		}

		var nearest = Nearest(name, _laneNames);
		if (_laneNames.Count > 0 && (nearest is not null || !_hasRefusedLane))
		{
			Error(
				FigureProblems.UnknownLane,
				$"{what} names no lane '{name}'.{(nearest is null ? $" The lanes are {MockupProblems.List([.. _laneNames])}." : Meant(nearest))}",
				line,
				start,
				Trim(_source[start..end]).Length);
		}

		return null;
	}

	private void ReadStrip()
	{
		if (_strip == 0)
		{
			return;
		}

		var line = _lines[_strip];
		var name = ReadNamedLine(_strip, FigureSyntax.Strip, StripForm, out var sentence);
		var spans = new SpanRow();
		var end = EndOf(_strip);
		if (end == _strip + 1)
		{
			Error(FigureProblems.InvalidLine, $"The strip has no span. Write each on an indented line, '{SpanForm}', or leave the strip out.", line);
		}

		for (var child = _strip + 1; child < end; child = EndOf(child))
		{
			if (IsNote(child) || IsMoment(child))
			{
				Error(FigureProblems.InvalidLine, $"A strip has spans alone. Write a {(IsNote(child) ? "note" : "moment")} under a '{FigureSyntax.Lane}'.", _lines[child]);
				continue;
			}

			ReadSpan(child, spans, null);
		}

		RefuseOverlaps(spans, byName: false);
		if (name is not null)
		{
			var strip = new FigureStrip(name, sentence, line.Line, ColumnOf(line, line.Start)) { Spans = spans.Spans() };
			_document.Strip = strip;
		}
	}

	private void ReadPanels()
	{
		if (_panels == 0)
		{
			return;
		}

		var heading = _lines[_panels];
		var panels = new FigurePanels { Heading = TextIn(heading.Start + FigureSyntax.Panels.Length + 1, heading.End), Line = heading.Line, Column = ColumnOf(heading, heading.Start) };
		_document.Panels = panels;
		var end = EndOf(_panels);
		if (end == _panels + 1)
		{
			Error(FigureProblems.InvalidLine, $"'panels:' has no panel. Write each on an indented line, '{PanelForm}', or leave the line out.", heading);
		}

		// The index of the 'break' line above, or 0.
		var gap = 0;
		FigurePanel? above = null;
		var hasRefused = false;
		for (var child = _panels + 1; child < end; child = EndOf(child))
		{
			var line = _lines[child];
			_context.Checkpoint.Check(line.Line);
			Count(line);
			if (Word(line).SequenceEqual(FigureSyntax.Break))
			{
				RefuseLinesUnder(child, $"'{FigureSyntax.Break}'");
				if (gap > 0 || child == _panels + 1)
				{
					Error(FigureProblems.InvalidLine, $"A '{FigureSyntax.Break}' stands between two panels, and no panel stands above this one.", line);
				}

				gap = child;
				continue;
			}

			RefuseLinesUnder(child, "a panel");
			var panel = ReadPanel(line, above, gap, hasRefused);
			gap = 0;
			hasRefused |= panel is null;
			if (panel is not null)
			{
				above = panel;
				panels.Panels.Add(panel);
			}
		}

		if (gap > 0)
		{
			Error(FigureProblems.InvalidLine, $"A '{FigureSyntax.Break}' stands between two panels, and no panel stands under this one.", _lines[gap]);
		}
	}

	/// <summary>Reads <c>start .. end, tick length: words</c>.</summary>
	/// <param name="above">The panel above, or <c>null</c>.</param>
	/// <param name="gap">The index of the <c>break</c> line between the two, or 0.</param>
	/// <param name="hasRefused">Whether a panel above was refused, so that nothing is said of what lies between.</param>
	private FigurePanel? ReadPanel(FigureLine line, FigurePanel? above, int gap, bool hasRefused)
	{
		var words = gap == 0 ? null : ReadBreak(_lines[gap]);
		var headEnd = HeadEnd(line);
		if (!ReadRange(line, line.Start, headEnd, PanelForm, out var range))
		{
			return null;
		}

		if (range.Start is null || range.End is null)
		{
			Error(FigureProblems.InvalidTime, $"A panel has a start and an end: '{PanelForm}'.", line);
			return null;
		}

		if (ReadTimeOfClock(line, range.StartAt, range.Dots, null) is not { } start
			|| ReadTimeOfClock(line, range.EndAt, range.Stop, _document.Clock!.Form == FigureTimeForm.Date ? FigureTimes.DayOf(start) : null) is not { } end
			|| !IsInOrder(line, start, end, "The panel", null))
		{
			return null;
		}

		var clock = _document.Clock!;
		RefuseCloseTicks(line, range.Tick, start, end);
		if (above is not null && start < above.End)
		{
			Error(FigureProblems.TimeOrder, $"The panel starts at {clock.Shown(start)}, before the one above it ends at {clock.Shown(above.End)}. Panels stand in the order of their times, and none runs into the next.", line);
			return null;
		}

		if (above is not null && !hasRefused)
		{
			if (start == above.End && gap > 0)
			{
				Error(FigureProblems.InvalidLine, $"Nothing lies between the two panels, because one ends and the next starts at {clock.Shown(start)}. Leave the '{FigureSyntax.Break}' out.", _lines[gap]);
			}
			else if (start > above.End && words is null)
			{
				var at = gap > 0 ? _lines[gap] : line;
				Warning(
					FigureProblems.NoSentence,
					$"Nothing says what is not drawn between {clock.Shown(above.End)} and {clock.Shown(start)}. Write it on a line between the two panels: '{FigureSyntax.Break}: <what is not drawn>'.",
					at,
					at.Start,
					at.End - at.Start);
			}
		}

		return new FigurePanel(start, end, range.Tick, TextIn(headEnd + 1, line.End), words, line.Line, ColumnOf(line, line.Start));
	}

	private readonly string? ReadBreak(FigureLine line)
	{
		var colon = line.Start + FigureSyntax.Break.Length;
		if (colon == line.End)
		{
			return null;
		}

		var next = Skip(colon, line.End);
		if (_source[next] != ':' || (next + 1 < line.End && !Parsing.PreambleParser.IsSpace(_source[next + 1])))
		{
			Error(FigureProblems.InvalidLine, $"Write '{FigureSyntax.Break}: <what is not drawn>', with a colon after the word and a space after the colon.", line);
			return null;
		}

		return TextIn(next + 1, line.End);
	}

	/// <summary>Reads a count and the rows under it, <c>of: lane</c> and <c>full at: number</c>.</summary>
	private void ReadCount(int index)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		var name = ReadNamedLine(index, FigureSyntax.Count, CountForm, out var words);
		FigureLane? lane = null;
		int? limit = null;
		var (hasLane, hasLimit) = (false, false);
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			RefuseLinesUnder(child, "a row of a count");
			var row = _lines[child];
			var colon = FigureSyntax.ColonIn(Text(row), quotes: false);
			var heading = colon < 0 ? default : Trim(Text(row)[..colon]);
			var isLane = heading.SequenceEqual(FigureSyntax.Of);
			if (!isLane && !heading.SequenceEqual(FigureSyntax.FullAt))
			{
				Error(FigureProblems.InvalidLine, $"The rows of a count are '{FigureSyntax.Of}: <lane>' and '{FigureSyntax.FullAt}: <number>'.", row);
				continue;
			}

			if (isLane ? hasLane : hasLimit)
			{
				Error(FigureProblems.DuplicateLine, $"The count has '{heading}:' already. Leave one of them out.", row);
				continue;
			}

			var start = Skip(row.Start + colon + 1, row.End);
			if (isLane)
			{
				hasLane = true;
				lane = FindLane(row, start, row.End, "The count");
				continue;
			}

			hasLimit = true;
			limit = ReadLimit(_source[start..row.End]);
			if (limit is null)
			{
				Error(FigureProblems.InvalidLine, $"'{FigureSyntax.FullAt}:' has a whole number from 1 on, which is how many spans are the most.", row);
			}
		}

		if (!hasLane)
		{
			Error(FigureProblems.InvalidLine, $"The count does not say what it counts. Write '{FigureSyntax.Of}: <lane>' on an indented line under it.", line);
		}

		if (name is null)
		{
			return;
		}

		foreach (var other in _document.Counts)
		{
			if (other.Name.Text == name.Text)
			{
				Error(FigureProblems.DuplicateName, $"'{name.Text}' is the count of line {other.Line} already. Give this count another name.", line);
				return;
			}
		}

		if (lane is not null)
		{
			_document.Counts.Add(new FigureCount(name, words, lane.Name.Text, limit, line.Line, ColumnOf(line, line.Start)));
		}
	}

	private static int? ReadLimit(ReadOnlySpan<char> text)
	{
		var number = 0;
		foreach (var c in text)
		{
			if (!char.IsAsciiDigit(c) || text.Length > 6)
			{
				return null;
			}

			number = (number * 10) + (c - '0');
		}

		return number == 0 ? null : number;
	}

	/// <summary>Reads <c>callout place in lane: heading: text</c>, whose place is a time or the name of a span.</summary>
	private void ReadCallout(int index)
	{
		var line = _lines[index];
		_context.Checkpoint.Check(line.Line);
		Count(line);
		RefuseLinesUnder(index, $"a '{FigureSyntax.Callout}'");
		var start = line.Start + FigureSyntax.Callout.Length;
		var headEnd = HeadEnd(line);
		var separator = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], start, FigureSyntax.In);
		if (separator < 0 || Trim(_source[start..separator]).IsEmpty)
		{
			Error(FigureProblems.InvalidLine, $"A callout names its place and its lane. Write '{CalloutForm}'.", line);
			return;
		}

		if (FigureSyntax.IndexOutsideQuotes(_source[..headEnd], separator + 1, FigureSyntax.In) >= 0)
		{
			Error(FigureProblems.NameNeedsQuotes, "The line has ' in ' twice, and one of them is part of a name. Write that name in double quotes, such as 'callout Ben in \"Waiting in line\"'.", line, start, headEnd - start);
			return;
		}

		var text = TextIn(headEnd + 1, line.End);
		if (text is null)
		{
			Error(FigureProblems.InvalidLine, $"The callout has no text. Write '{CalloutForm}'.", line);
		}

		start = Skip(start, separator);
		var lane = FindLane(line, separator + FigureSyntax.In.Length, headEnd, "The callout");
		double? time = null;
		string? span = null;
		if (_source[start] != '"' && FigureTimes.Read(_source[start..separator]) is not null)
		{
			time = ReadMomentTime(line, start, separator, "The callout");
		}
		else if (Name(line, start, separator) is { } name && lane is not null)
		{
			span = FindSpan(line, start, separator, Code(name) ?? name, lane);
		}

		if (lane is null || text is null || (time is null && span is null))
		{
			return;
		}

		var colon = FigureSyntax.HeadingEnd(text);
		var said = colon < 0 ? new FigureText(null, text) : new FigureText(Trim(text.AsSpan(0, colon)).ToString(), Trim(text.AsSpan(colon + 1)).ToString());
		_document.Callouts.Add(new FigureCallout(lane.Name.Text, time, span, said, line.Line, ColumnOf(line, line.Start)));
	}

	/// <summary>The name when it stands once among the spans of the lane, or <c>null</c> with an error.</summary>
	private readonly string? FindSpan(FigureLine line, int start, int end, string name, FigureLane lane)
	{
		FigureSpan? found = null;
		var names = new List<string>();
		var length = Trim(_source[start..end]).Length;
		foreach (var row in lane.Rows)
		{
			foreach (var span in row.Spans)
			{
				names.Add(span.Name);
				if (span.Name != name)
				{
					continue;
				}

				if (found is not null)
				{
					Error(
						FigureProblems.DuplicateName,
						$"The lane '{lane.Name.Text}' has '{name}' on line {found.Block.Line} and on line {span.Block.Line}, and the callout could mean either. Write a time in its place, such as '{_document.Clock!.Written(span.Start)}'.",
						line,
						start,
						length);
					return null;
				}

				found = span;
			}
		}

		if (found is not null)
		{
			return name;
		}

		var nearest = Nearest(name, names);
		if (nearest is not null || !_lanesWithRefused.Contains(lane))
		{
			Error(
				FigureProblems.UnknownSpan,
				$"The lane '{lane.Name.Text}' has no span '{name}'.{(nearest is null ? " Write the name of one that it has, or a time." : Meant(nearest))}",
				line,
				start,
				length);
		}

		return null;
	}

	/// <summary>Warns of each span, moment and callout that no panel shows.</summary>
	private readonly void WarnOfHidden()
	{
		if (_document.Panels is not { } panels || _document.Clock is not { } clock)
		{
			return;
		}

		foreach (var lane in _document.Lanes)
		{
			foreach (var row in lane.Rows)
			{
				foreach (var span in row.Spans)
				{
					if (!IsShown(panels, span.Start, span.End ?? double.PositiveInfinity, isSpan: true))
					{
						WarnOfHidden($"The span '{span.Name}' runs from {clock.Shown(span.Start)} {(span.End is { } end ? "to " + clock.Shown(end) : "on")}", span.Block.Line, span.Block.Column);
					}
				}
			}

			foreach (var moment in lane.Moments)
			{
				if (!IsShown(panels, moment.Time, moment.Time, isSpan: false))
				{
					WarnOfHidden($"The moment stands at {clock.Shown(moment.Time)}", moment.Line, moment.Column);
				}
			}
		}

		foreach (var callout in _document.Callouts)
		{
			if (callout.Time is { } time && !IsShown(panels, time, time, isSpan: false))
			{
				WarnOfHidden($"The callout stands at {clock.Shown(time)}", callout.Line, callout.Column);
			}
		}
	}

	private readonly void WarnOfHidden(string what, int line, int column) =>
		Problem(DiagnosticSeverity.Warning, FigureProblems.NotShown, $"{what}, which no panel shows. Write a panel that does, or leave it out.", line, column, 0);

	private static bool IsShown(FigurePanels panels, double start, double end, bool isSpan)
	{
		foreach (var panel in panels.Panels)
		{
			if (isSpan ? start < panel.End && end > panel.Start : start <= panel.End && end >= panel.Start)
			{
				return true;
			}
		}

		return false;
	}
}
