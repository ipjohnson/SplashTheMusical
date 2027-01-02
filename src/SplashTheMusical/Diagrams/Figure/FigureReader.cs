using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Mockups;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Reads a figure by the line syntax of <c>docs/figure.md</c>: the definitions first, then the blocks of each part, and
/// then the edges, the answers, the tracks, the lanes, the routes or what <c>blocks:</c> says, because a line may name what a
/// later line defines. It reports every problem it finds, in the order of the source, and gives a document only without an
/// error.
/// </summary>
internal ref partial struct FigureReader
{
	/// <summary>The characters of three lines of a side block, which a sentence is at most.</summary>
	internal const int LongestSentence = 120;

	/// <summary>The words an edge's text is at most.</summary>
	internal const int LongestLabel = 8;

	/// <summary>A longer name gets no suggestion, because comparing two long names takes the square of their length.</summary>
	private const int LongestSuggested = 100;

	private const string NameForm = "name [role, mark]: what happens there";

	private readonly ReadOnlySpan<char> _source;
	private readonly DiagramParseContext _context;
	private readonly FigureDocument _document = new();
	private readonly List<MermaidDiagnostic> _problems = [];

	// The lines of the words that a figure has once.
	private readonly Dictionary<string, int> _once = new(StringComparer.Ordinal);

	// Each name of each block, and the names in the order of the source, which suggestions are picked from.
	private readonly Dictionary<string, FigureBlock> _blocks = new(StringComparer.Ordinal);
	private readonly List<string> _blockNames = [];
	private readonly Dictionary<string, int> _points = new(StringComparer.Ordinal);

	// The names of blocks refused for their first word. An edge that uses one gets no error of its own.
	private readonly HashSet<string> _refusedNames = new(StringComparer.Ordinal);

	// What the figure uses of its definitions and its blocks. A role and a mark never share a name.
	private readonly HashSet<string> _usedTags = new(StringComparer.Ordinal);
	private readonly HashSet<string> _usedKinds = new(StringComparer.Ordinal);
	private readonly HashSet<FigureBlock> _reached = [];
	private PooledList<FigureLine> _lines;
	private int _elements;

	// Whether a line with no place in the figure was refused, which may be the arrangement the author meant.
	private bool _mayHaveArrangement;

	// The arrangement, and the first line of it.
	private FigureArrangement _arrangement;
	private FigureLine _arrangementLine;
	private bool _hasTwoArrangements;

	// The index of the 'direction:' line, or 0.
	private int _direction;

	// The words of each answer with their line, also of an answer whose outcome was refused.
	private readonly List<FigureText> _answers = [];

	// Whether an answer was refused without its words, which may be the ones that the trace names.
	private bool _hasRefusedAnswer;

	// The index of the 'questions:' line and of the 'trace' line, or 0.
	private int _questions;
	private int _trace;

	// The place of each stage in the order the tracks pass them, and the names in that order.
	private readonly Dictionary<string, int> _stageOrder = new(StringComparer.Ordinal);
	private readonly List<FigureStage> _stageList = [];
	private readonly List<string> _stageNames = [];

	// The groups by their name. A stage and a group never share one.
	private readonly Dictionary<string, FigureStage> _groups = new(StringComparer.Ordinal);

	// Whether a stage was refused without its name, which a track may then name.
	private bool _hasRefusedStage;

	// The index of each 'track' line and of the 'table:' line, which is 0 without one. They wait until every stage is read.
	private readonly List<int> _tracks = [];
	private int _table;

	// The index of each line of the lanes' arrangement, which wait until the clock is read. One that a figure has once is 0
	// without it.
	private readonly List<int> _laneLines = [];
	private readonly List<int> _countLines = [];
	private readonly List<int> _calloutLines = [];
	private int _time;
	private int _strip;
	private int _panels;

	// The lanes by their name, and the names in the order of the source.
	private readonly Dictionary<string, FigureLane> _lanes = new(StringComparer.Ordinal);
	private readonly List<string> _laneNames = [];

	// Whether a lane was refused without its name, which a moment may then name, and the lanes with a span that was refused.
	private bool _hasRefusedLane;
	private readonly HashSet<FigureLane> _lanesWithRefused = [];

	// The last time that the figure names, where the picture of a clock without an end stops.
	private double _lastTime = double.NegativeInfinity;

	// The cells and the line of the table's first row, which every other row of a path's table is held to, or 0.
	private int _firstCells;
	private int _firstRow;

	// The index of each 'route' line, which waits until the map is read.
	private readonly List<int> _routes = [];

	// The groups of the map by their block, and the names of the parts that are none, in the order of the source.
	private readonly Dictionary<FigureBlock, FigureMapPart> _mapGroups = [];
	private readonly List<string> _partNames = [];

	// Each part with a 'below', and where its line names the other one.
	private readonly List<(FigureMapPart Part, FigureLine Line, int Start, int Length)> _below = [];

	// The index of the 'blocks:' line, or 0.
	private int _details;

	// The line that gives the brackets of a block that may have several lines, and the one that gives its sentence.
	private readonly Dictionary<FigureBlock, int> _tagLines = [];
	private readonly Dictionary<FigureBlock, int> _sentenceLines = [];

	// Each 'outlives' in brackets, with the block as its line gives it.
	private readonly List<(FigureBlock Said, FigureLine Line, int Offset)> _outlives = [];

	// The lines of the chains that are edges, which may name a block of a later line.
	private readonly List<(FigureNest Nest, int Index)> _nestEdges = [];

	// Whether a line of a chain was refused, so that the chains are not as the author meant them.
	private bool _hasRefusedNested;

	private FigureReader(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		_source = source;
		_context = context;
		_lines = new PooledList<FigureLine>(64);
	}

	public static FigureDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var reader = new FigureReader(source, context);
		try
		{
			return reader.Run();
		}
		finally
		{
			reader._lines.Dispose();
		}
	}

	private FigureDocument? Run()
	{
		if (FigureLexer.Read(_source, _context, ref _lines, _problems) && _lines.Count > 0)
		{
			ReadKeywordLine();
			ReadLines();
		}

		var hasError = _problems.Exists(static problem => problem.Severity == DiagnosticSeverity.Error);
		if (!hasError)
		{
			WarnOfUnreached(_document.Left);
			WarnOfUnreached(_document.Right);
			WarnOfPointsWithOneAnswer();
			WarnOfUnreachedOutcomes();
			WarnOfTracks();
			WarnOfHidden();
			WarnOfChains();
			WarnOfUnusedWords();
		}

		_problems.Sort(InSourceOrder);
		foreach (var problem in _problems)
		{
			_context.Add(problem);
		}

		if (hasError)
		{
			return null;
		}

		ReadLook();
		return _document;
	}

	private static int InSourceOrder(MermaidDiagnostic a, MermaidDiagnostic b)
	{
		var order = a.Line.CompareTo(b.Line);
		order = order != 0 ? order : a.Column.CompareTo(b.Column);
		order = order != 0 ? order : string.CompareOrdinal(a.Code, b.Code);
		return order != 0 ? order : string.CompareOrdinal(a.Message, b.Message);
	}

	/// <summary>Reads <c>%% @look name</c>, the one annotation a figure takes.</summary>
	private readonly void ReadLook()
	{
		if (!AnnotationReader.HoldsAnnotation(_source))
		{
			return;
		}

		var reader = new AnnotationReader(_source, default, _context, AnnotationWords.LookAlone);
		try
		{
			reader.ReadPreamble();
			reader.ReadUnkept();
			reader.Finish(_document);
		}
		finally
		{
			reader.Dispose();
		}
	}

	private void ReadKeywordLine()
	{
		var line = _lines[0];
		var start = line.Start + FigureDocument.Type.Length;
		if (start < line.End && _source[start] == ':')
		{
			Error(FigureProblems.InvalidLine, "The title stands after the keyword with no colon between them. Write 'figure <title>'.", line, line.Start, FigureDocument.Type.Length + 1);
			return;
		}

		_document.FigureTitle = TextIn(start, line.End);
	}

	/// <summary>
	/// Reads every line after the keyword line. The smallest indent among them counts as none, so a figure whose body is
	/// indented under its keyword, as Mermaid's examples are, reads as one that is not.
	/// </summary>
	private void ReadLines()
	{
		var outer = int.MaxValue;
		for (var i = 1; i < _lines.Count; i++)
		{
			outer = Math.Min(outer, _lines[i].Indent);
		}

		for (var i = 1; i < _lines.Count; i = EndOf(i))
		{
			if (_lines[i].Indent == outer && !Word(_lines[i]).SequenceEqual(FigureDocument.Type))
			{
				ReadDefinition(i);
				if (_arrangement == FigureArrangement.None)
				{
					_arrangement = FigureSyntax.ArrangementOf(Word(_lines[i]));
					_arrangementLine = _lines[i];
				}
			}
		}

		var sides = new List<(FigureSide Side, int Index)>();
		for (var i = 1; i < _lines.Count; i = EndOf(i))
		{
			if (_lines[i].Indent > outer)
			{
				_mayHaveArrangement = true;
				Error(FigureProblems.InvalidIndent, $"The line has an indent, and no line above it takes one. Write it under {BlockParts()}, or with no indent.", _lines[i]);
			}
			else
			{
				ReadPart(i, sides);
			}
		}

		foreach (var (side, index) in sides)
		{
			ReadEdges(side, index);
		}

		ReadAnswers();
		ReadTracedAnswer();
		ReadTracks();
		ReadTable();
		ReadLanes();
		ReadRoutes();
		ReadDetails();
		ReadNestEdges();
		WarnOfNestedWithoutSentence();
		CheckChains();
		if (!_mayHaveArrangement && !_hasTwoArrangements)
		{
			RefuseMissingParts();
		}
	}

	/// <summary>Adds an error for each part that the arrangement needs and the figure does not have.</summary>
	private readonly void RefuseMissingParts()
	{
		if (_arrangement == FigureArrangement.Questions)
		{
			if (_document.Outcomes is null)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'outcomes:', where its answers lead. Write 'outcomes:' with an indented line under it for each, '{NameForm}'.", _arrangementLine);
			}

			if (_document.Questions is null)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'questions:', which lead to its outcomes. Write 'questions:' with an indented line under it for each, and under each question its answers, '{AnswerForm}'.", _arrangementLine);
			}
		}
		else if (_arrangement == FigureArrangement.Tracks)
		{
			if (_document.Stages is null)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'stages:', which its tracks pass. Write 'stages:' with an indented line under it for each, in order, '{StageForm}'.", _arrangementLine);
			}

			if (_tracks.Count == 0)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'track', which passes its stages. Write '{TrackForm}' for each process, with an indented line under it for each stage that it has, '{StationForm}'.", _arrangementLine);
			}
		}
		else if (_arrangement == FigureArrangement.Lanes)
		{
			if (_time == 0)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no '{FigureSyntax.Time}', the clock that its lanes share. Write '{TimeForm}', such as '{FigureSyntax.Time} 08:00 .. 10:30'.", _arrangementLine);
			}

			if (_laneLines.Count == 0)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no '{FigureSyntax.Lane}', which stands on its clock. Write '{LaneForm}' for each, with an indented line under it for each time that something takes there, '{SpanForm}'.", _arrangementLine);
			}
		}
		else if (_arrangement == FigureArrangement.Map)
		{
			if (_document.Map is null)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'map:', whose parts its routes go through. Write 'map:' with an indented line under it for each group, '{PartForm}', and its parts on lines with more indent under it.", _arrangementLine);
			}

			if (_routes.Count == 0)
			{
				Error(FigureProblems.NoArrangement, $"The figure has no 'route', and the way through a map is what places its groups. Write '{RouteForm}' with an indented line under it for each step, '{StepForm}'. Write an 'architecture-beta' or a 'flowchart' when nothing goes through the parts.", _arrangementLine);
			}
		}
		else if (_arrangement == FigureArrangement.Path && _document.Path is null)
		{
			Error(
				FigureProblems.NoArrangement,
				"The figure has no 'path:'. Write 'path:' with a line under it for each block of the usual way, or write a 'flowchart' when no way is the usual one.",
				_lines[0]);
		}
		else if (_arrangement == FigureArrangement.None)
		{
			Error(
				FigureProblems.NoArrangement,
				"The figure has no 'path:', no 'questions:', no 'stages:', no 'lane', no 'map:' and no 'nest'. Write 'path:' with a line under it for each block of the usual way, 'outcomes:' and 'questions:' to say which case leads where, 'stages:' with a 'track' for each process that the figure compares, 'time' with a 'lane' for each thing that shares the clock, 'map:' with a 'route' for a way through the parts of a system, or 'nest' to say what sits inside what. Write a 'flowchart' when none of them fits.",
				_lines[0]);
		}
	}

	/// <summary>The parts that an indented line stands under, as a message names them.</summary>
	private readonly string BlockParts() => _arrangement switch
	{
		FigureArrangement.Questions => "'outcomes:' or 'questions:'",
		FigureArrangement.Tracks => "'stages:', a 'track' or 'table:'",
		FigureArrangement.Lanes => "a 'lane', the 'strip', a 'count' or 'panels:'",
		FigureArrangement.Map => "'map:' or a 'route'",
		FigureArrangement.Nest => "a 'nest' or 'blocks:'",
		_ => "'path:', 'left:' or 'right:'",
	};

	/// <summary>The index after the lines that belong to the one at <paramref name="index"/>.</summary>
	private readonly int EndOf(int index)
	{
		var end = index + 1;
		while (end < _lines.Count && _lines[end].Indent > _lines[index].Indent)
		{
			end++;
		}

		return end;
	}

	/// <summary>The line's text up to its first space or colon.</summary>
	private readonly ReadOnlySpan<char> Word(FigureLine line)
	{
		var word = FigureSyntax.FirstWord(Text(line));
		var colon = word.IndexOf(':');
		return colon < 0 ? word : word[..colon];
	}

	private readonly ReadOnlySpan<char> Text(FigureLine line) => _source[line.Start..line.End];

	private void ReadDefinition(int index)
	{
		var line = _lines[index];
		switch (Word(line))
		{
			case "role":
				ReadDefinition(index, "role", "<tone>: <what it says>", _document.Roles);
				break;
			case "kind":
				ReadDefinition(index, "kind", "<tone>: <what it says>", _document.Kinds);
				break;
			case "mark":
				ReadDefinition(index, "mark", "", _document.Marks);
				break;
		}
	}

	/// <summary>
	/// Reads <c>role name = tone: words</c>, and the same of a kind and, without a tone, of a mark. A refused line still
	/// defines its name, so each block or edge that uses it gets no error of its own.
	/// </summary>
	private void ReadDefinition(int index, string word, string form, List<FigureDefinition> target)
	{
		var line = _lines[index];
		RefuseLinesUnder(index, $"'{word}'");
		var isMark = word == "mark";
		var start = line.Start + word.Length;
		if (start == line.End || _source[start] == ':')
		{
			Error(FigureProblems.InvalidLine, $"The {word} has no name. Write '{word} <name>{(isMark ? ": <what it says>" : " = " + form)}'.", line, line.Start, word.Length);
			return;
		}

		var colon = FigureSyntax.ColonIn(_source[start..line.End], quotes: true);
		var headEnd = colon < 0 ? line.End : start + colon;
		var words = TextIn(headEnd + 1, line.End);

		// The last equals sign, because a tone holds none.
		var equals = -1;
		for (var at = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], start, "="); at >= 0; at = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], at + 1, "="))
		{
			equals = at;
		}

		var column = Skip(start, line.End);
		if (Name(line, start, equals < 0 ? headEnd : equals) is not { } name)
		{
			return;
		}

		if (isMark && equals >= 0)
		{
			Error(FigureProblems.InvalidLine, $"A mark has no tone. Write 'mark {name}: <what it says>'.", line, equals, headEnd - equals);
			target.Add(new FigureDefinition(name));
			return;
		}

		DiagramTone? tone = null;
		if (equals >= 0)
		{
			var toneStart = Skip(equals + 1, headEnd);
			var written = TextIn(toneStart, headEnd) ?? "";
			tone = FigureSyntax.ToneOf(written);
			if (tone is null)
			{
				Error(
					FigureProblems.UnknownTone,
					written.Length == 0 ? $"The {word} '{name}' has no tone after its '='. {Tones()}" : $"'{written}' is not a tone. {Tones()}",
					line,
					written.Length == 0 ? equals : toneStart,
					Math.Max(written.Length, 1));
				target.Add(new FigureDefinition(name));
				return;
			}
		}

		var length = (equals < 0 ? headEnd : equals) - column;
		if (isMark && words is null)
		{
			Error(FigureProblems.MarkWithoutWords, $"The mark '{name}' has no words. Write 'mark {name}: <what it says>'.", line, column, length);
			target.Add(new FigureDefinition(name));
			return;
		}

		if (word == "kind" && !IsKindName(name))
		{
			Error(
				FigureProblems.InvalidLine,
				$"'{name}' cannot name a kind, because a kind stands first on an edge's line. Take one word that holds no comma, bracket, quote or arrow and is not any, at, break, join or note.",
				line,
				column,
				length);
			return;
		}

		var known = isMark ? [] : word == "role" ? FigureSyntax.KnownRoles : FigureSyntax.KnownKinds;
		if (tone is null && !isMark && Array.IndexOf(known, name) < 0)
		{
			Error(FigureProblems.MissingTone, $"The {word} '{name}' has no tone. Write '{word} {name} = {form}'. {Tones()}", line, column, length);
			target.Add(new FigureDefinition(name));
			return;
		}

		if (DefinedAs(word, name) is { } defined)
		{
			Error(FigureProblems.DuplicateName, $"'{name}' is {defined} already. Give this {word} another name.", line, column, length);
			return;
		}

		target.Add(new FigureDefinition(name, tone, words, line.Line, ColumnOf(line, column)));
	}

	/// <summary>What of the same names a name is already, or <c>null</c>. A role and a mark share their names, because a block's brackets hold both.</summary>
	private readonly string? DefinedAs(string word, string name)
	{
		if (word == "kind")
		{
			return Definition(_document.Kinds, name) is { } kind ? $"the kind of line {kind.Line}" : null;
		}

		return Definition(_document.Roles, name) is { } role ? $"the role of line {role.Line}"
			: Definition(_document.Marks, name) is { } mark ? $"the mark of line {mark.Line}"
			: word == "mark" && Array.IndexOf(FigureSyntax.KnownRoles, name) >= 0 ? "a role that every figure has"
			: null;
	}

	private static FigureDefinition? Definition(List<FigureDefinition> definitions, string name)
	{
		foreach (var definition in definitions)
		{
			if (definition.Name == name)
			{
				return definition;
			}
		}

		return null;
	}

	/// <summary>Whether a kind may have the name.</summary>
	internal static bool IsKindName(string name) =>
		FigureSyntax.FirstWord(name).Length == name.Length
		&& FigureSyntax.SyntaxIn(name) is null
		&& !name.StartsWith("%%", StringComparison.Ordinal)
		&& (!FigureSyntax.StartsLine(name, []) || Array.IndexOf(FigureSyntax.KnownKinds, name) >= 0);

	private static string Tones() => $"The tones are {MockupProblems.List(FigureSyntax.Tones)}.";

	/// <summary>Reads a line with no indent that is not a definition, and the blocks under it. The edges of a side wait in <paramref name="sides"/>.</summary>
	private void ReadPart(int index, List<(FigureSide Side, int Index)> sides)
	{
		var line = _lines[index];
		var word = Word(line);
		RefuseSecondArrangement(line, word);
		switch (word)
		{
			case "role" or "kind" or "mark":
				break;
			case "subtitle":
				_document.Subtitle = Sentence(index, "subtitle", "<one sentence>", once: true) ?? _document.Subtitle;
				break;
			case "source":
				Add(_document.Sources, Sentence(index, "source", "<the file, page or person it was made from>"));
				break;
			case "leftout":
				Add(_document.LeftOut, Sentence(index, "leftout", "<what the figure does not show>"));
				break;
			case "point":
				if (Sentence(index, "point", "<what a point says>", once: true) is { } words)
				{
					_document.PointWords = new FigureDefinition("point", null, words, line.Line, ColumnOf(line, line.Start));
				}

				break;
			case "direction":
				ReadDirection(index);
				break;
			case "row":
				ReadRow(index);
				break;
			case "path":
				ReadPath(index);
				break;
			case "left":
				_document.Left = ReadSide(index, "left", sides) ?? _document.Left;
				break;
			case "right":
				_document.Right = ReadSide(index, "right", sides) ?? _document.Right;
				break;
			case "outcomes":
				ReadOutcomes(index);
				break;
			case "questions":
				ReadQuestions(index);
				break;
			case "trace":
				ReadTrace(index);
				break;
			case "stages":
				ReadStages(index);
				break;
			case FigureSyntax.Track:
				_tracks.Add(index);
				break;
			case "table":
				_table = AfterColon(index, "table", "<heading>", once: true) < 0 ? _table : index;
				break;
			case FigureSyntax.Time:
				_time = OnceAt(index, FigureSyntax.Time, _time);
				break;
			case FigureSyntax.Strip:
				_strip = OnceAt(index, FigureSyntax.Strip, _strip);
				break;
			case FigureSyntax.Panels:
				_panels = AfterColon(index, FigureSyntax.Panels, "<heading>", once: true) < 0 ? _panels : index;
				break;
			case FigureSyntax.Lane:
				_laneLines.Add(index);
				break;
			case FigureSyntax.Count:
				_countLines.Add(index);
				break;
			case FigureSyntax.Callout:
				_calloutLines.Add(index);
				break;
			case FigureSyntax.Map:
				ReadMap(index);
				break;
			case FigureSyntax.Route:
				_routes.Add(index);
				break;
			case FigureSyntax.Nest:
				ReadNest(index);
				break;
			case FigureSyntax.Details:
				_details = AfterColon(index, FigureSyntax.Details, "", once: true) < 0 ? _details : index;
				break;
			case "notes":
				ReadNotes(index);
				break;
			default:
				RefuseWord(line, word.ToString());
				break;
		}
	}

	private static void Add(List<string> texts, string? text)
	{
		if (text is not null)
		{
			texts.Add(text);
		}
	}

	/// <summary>Adds an error for the first line that belongs to another arrangement than the figure's.</summary>
	private void RefuseSecondArrangement(FigureLine line, ReadOnlySpan<char> word)
	{
		if (word.SequenceEqual("table") && _arrangement == FigureArrangement.Questions && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.TwoArrangements,
				$"'table:' stands under a 'path:' or under tracks, and the '{Word(_arrangementLine).ToString()}' of line {_arrangementLine.Line} makes this a figure of questions, whose table is the rows of its outcomes. Write 'Heading: text' under each outcome.",
				line,
				line.Start,
				word.Length);
			return;
		}

		if (word.SequenceEqual("table") && _arrangement == FigureArrangement.Nest && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.TwoArrangements,
				$"'table:' stands under a 'path:' or under tracks, and the 'nest' of line {_arrangementLine.Line} makes this a figure of blocks inside blocks. Write what a row says under the name of its block in 'blocks:'.",
				line,
				line.Start,
				word.Length);
			return;
		}

		if (word.SequenceEqual(FigureSyntax.Details) && _arrangement is FigureArrangement.Path or FigureArrangement.Questions or FigureArrangement.Tracks or FigureArrangement.Lanes && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.TwoArrangements,
				$"'blocks:' goes with 'nest', and the '{Word(_arrangementLine).ToString()}' of line {_arrangementLine.Line} makes this another figure. Write 'Heading: text' on indented lines under the block itself.",
				line,
				line.Start,
				word.Length);
			return;
		}

		if (word.SequenceEqual(FigureSyntax.Details) && _arrangement == FigureArrangement.Map && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.NotBuilt,
				"'blocks:' goes with 'nest', and says no more about the parts of a map yet. Write what a part does after its name, and the rest as a 'note:' on an indented line under it.",
				line,
				line.Start,
				word.Length);
			return;
		}

		if (word.SequenceEqual("table") && _arrangement == FigureArrangement.Lanes && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.TwoArrangements,
				$"'table:' stands under a 'path:' or under tracks, and the '{Word(_arrangementLine).ToString()}' of line {_arrangementLine.Line} makes this a figure of lanes, which has none. Write what it says as a 'note:' of a lane or under 'notes:'.",
				line,
				line.Start,
				word.Length);
			return;
		}

		if (word.SequenceEqual("table") && _arrangement == FigureArrangement.Map && !_hasTwoArrangements)
		{
			Error(
				FigureProblems.TwoArrangements,
				$"'table:' stands under a 'path:' or under tracks, and the '{Word(_arrangementLine).ToString()}' of line {_arrangementLine.Line} makes this a map, which has none. Write what it says as a 'note:' under a part or under 'notes:'.",
				line,
				line.Start,
				word.Length);
			return;
		}

		var arrangement = FigureSyntax.ArrangementOf(word);
		if (arrangement == FigureArrangement.None || arrangement == _arrangement || _hasTwoArrangements)
		{
			return;
		}

		_hasTwoArrangements = true;
		var first = Word(_arrangementLine).ToString();
		Error(
			FigureProblems.TwoArrangements,
			$"'{word.ToString()}' and the '{first}' of line {_arrangementLine.Line} belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.",
			line,
			line.Start,
			word.Length);
	}

	private void RefuseWord(FigureLine line, string word)
	{
		_mayHaveArrangement = true;
		if (word == FigureDocument.Type)
		{
			Error(FigureProblems.DuplicateLine, "The source has one figure, whose keyword line is its first.", line, line.Start, word.Length);
			return;
		}

		var plain = new List<string>();
		foreach (var known in FigureSyntax.Lines)
		{
			plain.Add(known.TrimEnd(':'));
		}

		var isEdge = FigureSyntax.ArrowIn(Text(line), 0, out _) >= 0;
		Error(
			FigureProblems.UnknownKey,
			isEdge && _arrangement == FigureArrangement.Questions ? "An answer has more indent than its question, and stands on a line under it."
				: isEdge && _arrangement == FigureArrangement.Tracks ? "An edge has an indent, and stands under the 'track' whose stages it joins."
				: isEdge && _arrangement == FigureArrangement.Lanes ? $"A line to another lane has an indent, and stands under the '{FigureSyntax.Lane}' that it starts in: '{MomentForm}'."
				: isEdge && _arrangement == FigureArrangement.Map ? "A step has an indent, and stands under the 'route' that it belongs to."
				: isEdge && _arrangement == FigureArrangement.Nest ? "An edge has an indent, and stands under a 'nest' with the indent of its outermost blocks."
				: isEdge ? "An edge has an indent, and stands under 'left:' or 'right:', the side it is drawn at."
				: $"'{word}' starts no line of a figure.{Meant(Nearest(word, plain))} A line with no indent starts with {MockupProblems.List(FigureSyntax.Lines, "or")}, and a block stands indented under {BlockParts()}.",
			line,
			line.Start,
			isEdge ? line.End - line.Start : word.Length);
	}

	/// <summary>
	/// The offset after the word and its colon, or -1 with an error when the line is not <c>word:</c> and a space or its
	/// end, or when it is a second line of a word that a figure has once.
	/// </summary>
	private int AfterColon(int index, string word, string form, bool once)
	{
		var line = _lines[index];
		var colon = line.Start + word.Length;
		if (colon >= line.End || _source[colon] != ':' || (colon + 1 < line.End && !PreambleParser.IsSpace(_source[colon + 1])))
		{
			Error(FigureProblems.InvalidLine, $"Write '{word}:{(form.Length > 0 ? " " + form : "")}', with a colon after the word{(form.Length > 0 ? " and a space after the colon" : "")}.", line, line.Start, word.Length);
			return -1;
		}

		if (once && !_once.TryAdd(word, line.Line))
		{
			Error(FigureProblems.DuplicateLine, $"A figure has one '{word}:', and it is on line {_once[word]}. Write both as one.", line, line.Start, word.Length + 1);
			return -1;
		}

		return colon + 1;
	}

	/// <summary>The text of a line that has one and nothing under it, or <c>null</c> with an error.</summary>
	private string? Sentence(int index, string word, string form, bool once = false)
	{
		var start = AfterColon(index, word, form, once);
		RefuseLinesUnder(index, $"'{word}:'");
		if (start < 0)
		{
			return null;
		}

		var line = _lines[index];
		if (TextIn(start, line.End) is { } text)
		{
			return text;
		}

		Error(FigureProblems.InvalidLine, $"'{word}:' has no text. Write '{word}: {form}', or leave the line out.", line);
		return null;
	}

	private void ReadDirection(int index)
	{
		if (Sentence(index, "direction", "right", once: true) is not { } value)
		{
			return;
		}

		if (value is not ("right" or "down"))
		{
			Error(FigureProblems.InvalidLine, $"'{value}' is not a direction. A path runs 'right' or 'down', which is what it does without the line.", _lines[index]);
			return;
		}

		_direction = index;
		_document.Direction = value == "right" ? FigureDirection.Right : FigureDirection.Down;
	}

	private void ReadRow(int index)
	{
		var start = AfterColon(index, "row", "<heading>", once: true);
		if (start < 0)
		{
			return;
		}

		var row = new FigureRow { Heading = TextIn(start, _lines[index].End) };
		_document.Row = row;
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (IsNote(child))
			{
				Add(row.Notes, ReadNote(child));
			}
			else if (ReadBlock(child, FigureBlockPart.Beside) is { } block)
			{
				row.Blocks.Add(block);
			}
		}
	}

	private void ReadPath(int index)
	{
		var start = AfterColon(index, "path", "<heading>", once: true);
		if (start < 0)
		{
			_mayHaveArrangement = true;
			return;
		}

		var line = _lines[index];
		var path = new FigurePath { Heading = TextIn(start, line.End) };
		_document.Path = path;
		var end = EndOf(index);
		if (end == index + 1)
		{
			Error(FigureProblems.NoArrangement, $"The path has no blocks. Write each on an indented line, '{NameForm}'.", line);
		}

		FigureHop? hop = null;
		var hopLine = default(FigureLine);
		var started = false;
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (_source[_lines[child].Start] == '>')
			{
				if (!started || hop is not null)
				{
					Error(FigureProblems.InvalidLine, "A hop stands between two blocks of the path, and no block stands above this one.", _lines[child]);
				}

				hop = ReadHop(child);
				hopLine = _lines[child];
				continue;
			}

			var block = ReadBlock(child, FigureBlockPart.Path);
			if (started)
			{
				path.Hops.Add(hop ?? new FigureHop());
			}

			started = true;
			hop = null;
			if (block is not null)
			{
				path.Blocks.Add(block);
			}
		}

		if (hop is not null)
		{
			Error(FigureProblems.InvalidLine, "A hop stands between two blocks of the path, and no block stands under this one.", hopLine);
		}
	}

	/// <summary>Reads <c>> event > (point)</c>, of which either may be left out.</summary>
	private FigureHop ReadHop(int index)
	{
		const string Form = "Write '> event > (point)', '> event' or '> (point)'.";
		var line = _lines[index];
		RefuseLinesUnder(index, "a hop");
		var start = Skip(line.Start + 1, line.End);
		var text = _source[start..line.End];
		string? happening = null;
		var pointStart = text.StartsWith("(", StringComparison.Ordinal) && text[^1] == ')' ? start : text.StartsWith("> (", StringComparison.Ordinal) ? start + 2 : -1;
		if (pointStart < 0)
		{
			var point = text.IndexOf(" > (", StringComparison.Ordinal);
			pointStart = point < 0 ? -1 : start + point + 3;
			happening = TextIn(start, point < 0 ? line.End : start + point);
			if (happening is not null && (happening.Contains(" > ", StringComparison.Ordinal) || happening.StartsWith('>')))
			{
				Error(FigureProblems.InvalidLine, "A hop has one event, and a point after it in round brackets. " + Form, line, start, happening.Length);
				return new FigureHop();
			}

			if (happening is not null)
			{
				WarnOfLongLabel(line, start, happening, "the hop");
			}
		}

		if (pointStart < 0)
		{
			return new FigureHop(happening, null, line.Line, ColumnOf(line, line.Start));
		}

		if (_source[line.End - 1] != ')')
		{
			Error(FigureProblems.InvalidLine, "A point's name stands in round brackets at the end of the hop. " + Form, line, pointStart, line.End - pointStart);
			return new FigureHop();
		}

		if (Name(line, pointStart + 1, line.End - 1) is not { } name)
		{
			return new FigureHop();
		}

		if (!_points.TryAdd(name, line.Line))
		{
			Error(FigureProblems.DuplicateName, $"The point '({name})' is on the hop of line {_points[name]} already. Give this one another name.", line, pointStart, line.End - pointStart);
		}

		return new FigureHop(happening, name, line.Line, ColumnOf(line, line.Start));
	}

	private FigureSide? ReadSide(int index, string word, List<(FigureSide Side, int Index)> sides)
	{
		var start = AfterColon(index, word, "<heading>", once: true);
		if (start < 0)
		{
			return null;
		}

		var side = new FigureSide { Heading = TextIn(start, _lines[index].End) };
		sides.Add((side, index));
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			if (!IsEdge(child) && ReadBlock(child, FigureBlockPart.Beside) is { } block)
			{
				side.Blocks.Add(block);
			}
		}

		return side;
	}

	private void ReadNotes(int index)
	{
		var start = AfterColon(index, "notes", "", once: true);
		if (start < 0)
		{
			return;
		}

		var line = _lines[index];
		if (TextIn(start, line.End) is { } text)
		{
			Error(FigureProblems.InvalidLine, "'notes:' has no text. Write each note on an indented line under it.", line, Skip(start, line.End), text.Length);
		}

		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			RefuseLinesUnder(child, "a note");
			_document.Notes.Add(ReadText(_lines[child]));
		}
	}

	/// <summary>A line whose text before its first colon is a heading.</summary>
	private readonly FigureText ReadText(FigureLine line)
	{
		var text = Text(line);
		var colon = FigureSyntax.HeadingEnd(text);
		var column = ColumnOf(line, line.Start);
		return colon < 0
			? new FigureText(null, text.ToString(), line.Line, column)
			: new FigureText(Trim(text[..colon]).ToString(), Trim(text[(colon + 1)..]).ToString(), line.Line, column);
	}

	/// <summary>Whether the line is <c>note:</c> with a text or without. Space before the colon is not part of the word, as in every heading.</summary>
	private readonly bool IsNote(int index)
	{
		var text = Text(_lines[index]);
		var colon = FigureSyntax.ColonIn(text, quotes: false);
		return colon > 0 && Trim(text[..colon]).SequenceEqual(FigureSyntax.Note);
	}

	private string? ReadNote(int index)
	{
		var line = _lines[index];
		RefuseLinesUnder(index, "a note");
		var start = line.Start + FigureSyntax.ColonIn(Text(line), quotes: false) + 1;
		if (TextIn(start, line.End) is { } text)
		{
			return text;
		}

		Error(FigureProblems.InvalidLine, "The note has no text. Write 'note: <what a reader should know>'.", line);
		return null;
	}

	/// <summary>The end of the line's head: its first colon, or the end of the line.</summary>
	private readonly int HeadEnd(FigureLine line)
	{
		var colon = FigureSyntax.ColonIn(Text(line), quotes: true);
		return colon < 0 ? line.End : line.Start + colon;
	}

	private readonly bool IsEdge(int index)
	{
		var line = _lines[index];
		return FigureSyntax.ArrowIn(_source[line.Start..HeadEnd(line)], 0, out _) >= 0;
	}

	private FigureBlock? ReadBlock(int index, FigureBlockPart part)
	{
		var line = _lines[index];
		if (IsNote(index))
		{
			Error(FigureProblems.InvalidIndent, "A note about a block has more indent than the block, and stands on a line under it.", line);
			return null;
		}

		if (IsEdge(index))
		{
			Error(
				FigureProblems.MisplacedEdge,
				part == FigureBlockPart.Outcomes ? $"An outcome has no arrow. Write where an answer leads under its question in 'questions:', '{AnswerForm}'."
					: "An edge stands under 'left:' or 'right:', the side it is drawn at. The blocks of a path and of a row are joined in their order without one.",
				line);
			return null;
		}

		var block = new FigureBlock { Line = line.Line, Column = ColumnOf(line, line.Start) };
		var headEnd = HeadEnd(line);
		var bracket = FigureSyntax.IndexOutsideQuotes(_source[..headEnd], line.Start, "[");
		var hasNames = ReadNames(line, bracket < 0 ? headEnd : bracket, block, part);
		if (bracket >= 0)
		{
			ReadTags(line, bracket, headEnd, block);
		}

		if (!ReadSentence(line, headEnd, block) && hasNames && !block.End)
		{
			Warning(FigureProblems.NoSentence, $"The block '{block.Display}' has no sentence. Say in one sentence what happens here.", line, line.Start, headEnd - line.Start);
		}

		ReadRows(index, block, part);
		Count(line);
		if (!hasNames)
		{
			return null;
		}

		for (var i = 0; i < block.Names.Count; i++)
		{
			AddName(line, block, block.Names[i].Text, part);
		}

		return block;
	}

	/// <summary>Reads the sentence after the head of a block, and gives whether there is one.</summary>
	private readonly bool ReadSentence(FigureLine line, int headEnd, FigureBlock block, string rows = "on indented lines under it")
	{
		if (TextIn(headEnd + 1, line.End) is not { } sentence)
		{
			return false;
		}

		block.Sentence = sentence;
		if (sentence.Length > LongestSentence)
		{
			Warning(
				FigureProblems.LongText,
				$"The sentence of '{block.Display}' has {sentence.Length} characters, which is more than three lines. Keep it to {LongestSentence}, and write the rest as {(_arrangement == FigureArrangement.Map ? "a 'note:' on an indented line under it" : $"rows, 'Heading: text', {rows}")}.",
				line,
				Skip(headEnd + 1, line.End),
				sentence.Length);
		}

		return true;
	}

	/// <summary>Reads the names of a block, which <c> + </c> joins.</summary>
	private bool ReadNames(FigureLine line, int end, FigureBlock block, FigureBlockPart part)
	{
		var start = line.Start;
		var first = FigureSyntax.FirstWord(_source[start..end]);
		if (FigureSyntax.StartsLine(first, _document.Kinds))
		{
			var name = FirstName(_source[start..end]);
			var starts = FigureSyntax.IsKind(first, _document.Kinds) ? $"'{first}' is a kind, and a kind starts an edge." : $"'{first}' starts a line of its own kind.";
			Error(
				FigureProblems.NameNeedsQuotes,
				$"{starts} Give the block another name, or write \"{name}\" in double quotes here and {(part switch { FigureBlockPart.Outcomes => "in its answers", FigureBlockPart.Map => "in its steps", FigureBlockPart.Nest or FigureBlockPart.Details => "wherever it stands again", _ => "in its edges" })}.",
				line,
				start,
				name.Length);
			RefuseNames(start, end);
			return false;
		}

		if (_source[start] == '>')
		{
			Error(
				FigureProblems.InvalidLine,
				part == FigureBlockPart.Outcomes ? $"A hop stands between two blocks of 'path:'. Write an outcome here: '{NameForm}'."
					: part == FigureBlockPart.Map ? $"A hop stands between two blocks of 'path:'. Write a group or a part here: '{PartForm}'."
					: part is FigureBlockPart.Nest or FigureBlockPart.Details ? $"A hop stands between two blocks of 'path:'. Write a block here: '{NestedForm}'."
					: "A hop stands between two blocks of 'path:'. Write an edge here: 'from -> to: what happens'.",
				line);
			return false;
		}

		while (true)
		{
			var plus = FigureSyntax.IndexOutsideQuotes(_source[..end], start, " + ");
			if (Name(line, start, plus < 0 ? end : plus) is not { } name)
			{
				return false;
			}

			block.Names.Add(Code(name) is { } code ? new FigureName(code, true) : new FigureName(name));
			if (plus < 0)
			{
				return true;
			}

			start = plus + 3;
		}
	}

	/// <summary>Keeps the names from <paramref name="start"/> to <paramref name="end"/>, which <c> + </c> joins, as names of a refused block.</summary>
	private readonly void RefuseNames(int start, int end)
	{
		while (start < end)
		{
			var plus = FigureSyntax.IndexOutsideQuotes(_source[..end], start, " + ");
			if (TextIn(start, plus < 0 ? end : plus) is { } name)
			{
				_ = _refusedNames.Add(name.Trim('"'));
			}

			start = plus < 0 ? end : plus + 3;
		}
	}

	/// <summary>The text of a name in backticks, or <c>null</c> for a name without them.</summary>
	internal static string? Code(string name)
	{
		if (name.Length < 3 || name[0] != '`' || name.IndexOf('`', 1) != name.Length - 1)
		{
			return null;
		}

		var text = Trim(name.AsSpan(1, name.Length - 2));
		return text.IsEmpty ? null : text.ToString();
	}

	private void AddName(FigureLine line, FigureBlock block, string name, FigureBlockPart part)
	{
		if (_blocks.TryAdd(name, block))
		{
			_blockNames.Add(name);
			return;
		}

		var other = _blocks[name];
		var length = HeadEnd(line) - line.Start;
		if (part == FigureBlockPart.Path && _document.Path is { } path && path.Blocks.Contains(other))
		{
			Error(
				FigureProblems.PathRepeats,
				$"The path visits '{name}' twice, first on line {other.Line}. A path goes one way. Write a way back as an edge under 'left:', such as '{path.Blocks[^1].Display} -> {name}: <what happens>'.",
				line,
				line.Start,
				length);
			return;
		}

		Error(FigureProblems.DuplicateName, $"The name '{name}' is the block of line {other.Line} already. {(part == FigureBlockPart.Outcomes ? "An answer" : part == FigureBlockPart.Map ? "A step" : "An edge")} could mean either, so give this block another name.", line, line.Start, length);
	}

	/// <summary>Reads the roles and the marks of a block in its square brackets, which start at <paramref name="bracket"/>.</summary>
	private void ReadTags(FigureLine line, int bracket, int headEnd, FigureBlock block)
	{
		var end = bracket + Trim(_source[bracket..headEnd]).Length;
		if (_source[end - 1] != ']' || end - 1 == bracket)
		{
			Error(FigureProblems.InvalidLine, $"The roles and marks of a block stand in one pair of square brackets after its name: '{NameForm}'.", line, bracket, headEnd - bracket);
			return;
		}

		var start = bracket + 1;
		end--;
		while (true)
		{
			var comma = FigureSyntax.IndexOutsideQuotes(_source[..end], start, ",");
			var tagEnd = comma < 0 ? end : comma;
			var column = Skip(start, tagEnd);
			var length = Trim(_source[column..tagEnd]).Length;
			if (Name(line, start, tagEnd) is { } tag)
			{
				AddTag(line, column, length, tag, block);
			}

			if (comma < 0)
			{
				return;
			}

			start = comma + 1;
		}
	}

	private void AddTag(FigureLine line, int offset, int length, string tag, FigureBlock block)
	{
		var other = block.Role;
		if (tag is FigureSyntax.End or FigureSyntax.Wait)
		{
			var isEnd = tag == FigureSyntax.End;
			other = isEnd ? (block.Wait ? FigureSyntax.Wait : null) : block.End ? FigureSyntax.End : null;
			if (isEnd ? block.End : block.Wait)
			{
				other = tag;
			}

			block.End |= isEnd;
			block.Wait |= !isEnd;
		}
		else if (tag == FigureSyntax.Outlives && Definition(_document.Roles, tag) is null && Definition(_document.Marks, tag) is null)
		{
			if (block.Outlives)
			{
				Error(FigureProblems.TwoRoles, $"'{tag}' stands twice in the brackets.", line, offset, length);
			}

			block.Outlives = true;
			_outlives.Add((block, line, offset));
			return;
		}
		else if (_arrangement == FigureArrangement.Map && FigureSyntax.ShapeOf(tag) is not FigureShape.Card and var shape)
		{
			if (block.Shape != FigureShape.Card)
			{
				Error(
					FigureProblems.TwoRoles,
					block.Shape == shape ? $"'{tag}' stands twice in the brackets." : $"A part has one shape, and this one has '{FigureSyntax.WordOf(block.Shape)}' and '{tag}'. Leave one of them out.",
					line,
					offset,
					length);
			}

			block.Shape = shape;
			return;
		}
		else if (Definition(_document.Roles, tag) is not null)
		{
			block.Role = tag;
		}
		else if (Definition(_document.Marks, tag) is not null)
		{
			other = block.Marks.Contains(tag) ? tag : null;
			block.Marks.Add(tag);
		}
		else
		{
			var names = new List<string>(FigureSyntax.KnownRoles);
			names.AddRange(_document.Roles.ConvertAll(static role => role.Name));
			names.AddRange(_document.Marks.ConvertAll(static mark => mark.Name));
			if (_arrangement == FigureArrangement.Map)
			{
				foreach (var (word, _) in FigureSyntax.ShapeTable)
				{
					names.Add(word);
				}
			}
			else if (_arrangement == FigureArrangement.Nest)
			{
				names.Add(FigureSyntax.Outlives);
			}

			var nearest = Nearest(tag, names);
			Error(
				FigureProblems.UnknownRole,
				$"'{tag}' is neither a role nor a mark of this figure.{(nearest is null ? $" Define it with no indent{(_arrangement == FigureArrangement.Path ? " above the path" : "")}: 'role {tag} = <tone>: <what it says>' or 'mark {tag}: <what it says>'." : Meant(nearest))}",
				line,
				offset,
				length);
			return;
		}

		_ = _usedTags.Add(tag);
		if (other is not null)
		{
			Error(
				FigureProblems.TwoRoles,
				other == tag ? $"'{tag}' stands twice in the brackets."
					: $"A block has one role besides 'end' or 'wait', and this one has '{other}' and '{tag}'. Write what the second says as a mark.",
				line,
				offset,
				length);
		}
	}

	/// <summary>Reads the lines under a block: its rows and its notes.</summary>
	private void ReadRows(int index, FigureBlock block, FigureBlockPart part)
	{
		var end = EndOf(index);
		for (var child = index + 1; child < end; child = EndOf(child))
		{
			var line = _lines[child];
			if (IsNote(child))
			{
				Add(block.Notes, ReadNote(child));
				continue;
			}

			RefuseLinesUnder(child, "a row of a block");
			if (part == FigureBlockPart.Path && _source[line.Start] == '>')
			{
				Error(FigureProblems.InvalidIndent, "A hop has the indent of the blocks it stands between, and this one has more.", line);
				continue;
			}

			var row = ReadText(line);
			if (row.Heading is { } heading && FigureSyntax.ArrowIn(heading, 0, out _) >= 0)
			{
				Error(
					FigureProblems.MisplacedEdge,
					part == FigureBlockPart.Outcomes ? $"A row of an outcome has no arrow before its colon. Write where an answer leads under its question in 'questions:', '{AnswerForm}'."
						: part == FigureBlockPart.Span ? $"A row of a span has no arrow before its colon. A line to another lane stands in the lane, with the indent of its spans: '{MomentForm}'."
						: part == FigureBlockPart.Details ? "A row of a block has no arrow before its colon. Write what it says in words."
						: $"The edge has more indent than the block above it, so it would be a row of that block. Write it under {(part == FigureBlockPart.Track ? "its 'track' with the indent of the stages" : "'left:' or 'right:' with the indent of the blocks")} there.",
					line);
				continue;
			}

			block.Rows.Add(row);
		}
	}

	/// <summary>
	/// The name from <paramref name="start"/> to <paramref name="end"/> without its quotes, or <c>null</c> with an error
	/// when it is missing, its quotes do not close at its end, or it holds syntax and has none.
	/// </summary>
	private readonly string? Name(FigureLine line, int start, int end)
	{
		start = Skip(start, end);
		var text = Trim(_source[start..end]);
		if (text.IsEmpty)
		{
			Error(FigureProblems.InvalidLine, "A name is missing here.", line, Math.Min(start, line.End - 1), 1);
			return null;
		}

		if (text[0] == '"')
		{
			return Quoted(line, start, text, "A name");
		}

		if (FigureSyntax.SyntaxIn(text) is { } syntax)
		{
			var name = text.ToString().Replace("\"", "", StringComparison.Ordinal);
			Error(
				FigureProblems.NameNeedsQuotes,
				syntax == "->" ? "An edge is written 'from -> to: what happens', with a space at each side of '->'. A name that holds '->' stands in double quotes."
					: $"The name holds '{syntax}', which its line reads as syntax. Write it in double quotes: \"{name}\".",
				line,
				start,
				text.Length);
			return null;
		}

		return text.ToString();
	}

	/// <summary>The words of <paramref name="text"/> in its double quotes, or <c>null</c> with an error when they do not close at its end or hold nothing.</summary>
	private readonly string? Quoted(FigureLine line, int start, ReadOnlySpan<char> text, string what)
	{
		var inner = text.Length > 1 && text[1..].IndexOf('"') == text.Length - 2 ? Trim(text[1..^1]).ToString() : "";
		if (inner.Length == 0)
		{
			Error(FigureProblems.InvalidLine, $"{what} in double quotes ends at its second quote, holds no other one and is not empty.", line, start, text.Length);
			return null;
		}

		return inner;
	}

	/// <summary>Adds an error when a line has lines under it and <paramref name="what"/> takes none.</summary>
	private void RefuseLinesUnder(int index, string what)
	{
		if (EndOf(index) > index + 1)
		{
			Error(FigureProblems.InvalidIndent, $"The line has more indent than {what} above it, which takes no lines. Give both the same indent.", _lines[index + 1]);
		}
	}

	/// <summary>Counts a block, an edge or a row of a join, and holds them to <see cref="ResourceLimits.MaxElements"/>.</summary>
	private void Count(FigureLine line)
	{
		_elements++;
		if (_elements > _context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _context.Limits.MaxElements, line.Line, ColumnOf(line, line.Start));
		}
	}

	private void WarnOfLongLabel(FigureLine line, int offset, string text, string what)
	{
		var words = 0;
		for (var i = 0; i < text.Length; i++)
		{
			words += !PreambleParser.IsSpace(text[i]) && (i == 0 || PreambleParser.IsSpace(text[i - 1])) ? 1 : 0;
		}

		if (words > LongestLabel)
		{
			Warning(FigureProblems.LongLabel, $"The text of {what} has {words} words. An edge's text is {LongestLabel} or fewer.", line, offset, text.Length);
		}
	}

	private readonly void WarnOfUnreached(FigureSide? side)
	{
		if (side is null)
		{
			return;
		}

		foreach (var block in side.Blocks)
		{
			if (!_reached.Contains(block))
			{
				Problem(
					DiagnosticSeverity.Warning,
					FigureProblems.Unreached,
					$"No edge reaches the block '{block.Display}'. Write one under it, such as '{_document.Path!.Blocks[0].Display} -> {block.Names[0].Text}: <what happens>'.",
					block.Line,
					block.Column,
					0);
			}
		}
	}

	private readonly void WarnOfPointsWithOneAnswer()
	{
		var left = new HashSet<string>(StringComparer.Ordinal);
		AddPointsLeft(_document.Left, left);
		AddPointsLeft(_document.Right, left);
		foreach (var hop in _document.Path?.Hops ?? [])
		{
			if (hop.Point is { } point && !left.Contains(point))
			{
				Problem(
					DiagnosticSeverity.Warning,
					FigureProblems.Unreached,
					$"No edge leaves the point '({point})', so it has one answer and decides nothing. Write where its other answer leads under 'left:' or 'right:', such as 'fail ({point}) -> <block>: <what happens>', or leave the point out.",
					hop.Line,
					hop.Column,
					0);
			}
		}
	}

	/// <summary>Adds the points that an edge of the side leaves.</summary>
	private static void AddPointsLeft(FigureSide? side, HashSet<string> left)
	{
		if (side is null)
		{
			return;
		}

		foreach (var edge in side.Edges)
		{
			if (edge is FigureJoin join)
			{
				foreach (var member in join.Members)
				{
					AddPoint(member.End, left);
				}
			}
			else if (edge is FigureChain chain)
			{
				for (var i = 0; i < chain.Stops.Count; i++)
				{
					if (i == chain.Stops.Count - 1 && !chain.Stops[i].Both)
					{
						continue;
					}

					foreach (var end in chain.Stops[i].Ends)
					{
						AddPoint(end, left);
					}
				}
			}
		}
	}

	private static void AddPoint(FigureEnd end, HashSet<string> points)
	{
		if (end.Kind == FigureEndKind.Point)
		{
			_ = points.Add(end.Names[0]);
		}
	}

	private readonly void WarnOfUnusedWords()
	{
		var hasLanes = _document.Clock is not null;
		WarnOfUnused(_document.Roles, _usedTags, "role", hasLanes ? "no span has it" : "no block has it");
		WarnOfUnused(_document.Marks, _usedTags, "mark", hasLanes ? "no span has it" : "no block has it");
		WarnOfUnused(_document.Kinds, _usedKinds, "kind", hasLanes ? "no moment has it" : "no edge has it");
		if (_document.PointWords is { } words && _points.Count == 0)
		{
			Problem(
				DiagnosticSeverity.Warning,
				FigureProblems.UnusedWords,
				_document.Path is null ? "The legend has no entry for 'point:', because only a path has points. Leave the line out."
					: "The legend has no entry for 'point:', because the path has no point. Leave the line out. A point is for a rule with more than one answer: it stands on a hop, '> what happens > (its name)', and an edge leaves it for each other answer.",
				words.Line,
				words.Column,
				"point:".Length);
		}

		WarnOfUnusedOutlives();
		if (_document.Path is null && _direction > 0)
		{
			Warning(FigureProblems.UnusedWords, "Only a path has a direction, and this figure has none. Leave the line out.", _lines[_direction], _lines[_direction].Start, "direction:".Length);
		}
	}

	/// <summary>Adds a warning for each <c>outlives</c> that the figure does not draw, because no block holds its block.</summary>
	private readonly void WarnOfUnusedOutlives()
	{
		var outliving = FigureChains.Outliving(_document.Nests);
		foreach (var (said, line, offset) in _outlives)
		{
			if (_arrangement != FigureArrangement.Nest)
			{
				Warning(
					FigureProblems.UnusedWords,
					$"'{FigureSyntax.Outlives}' is not drawn here, because only a block of a '{FigureSyntax.Nest}' sits in another one. Leave it out, and say it in the sentence.",
					line,
					offset,
					FigureSyntax.Outlives.Length);
			}
			else if (_blocks.GetValueOrDefault(said.Names[0].Text) is { } block && !outliving.Contains(block))
			{
				Warning(
					FigureProblems.UnusedWords,
					$"'{FigureSyntax.Outlives}' is not drawn, because '{block.Display}' sits in no block that it could outlive. Leave it out, or write the block under the one that holds it.",
					line,
					offset,
					FigureSyntax.Outlives.Length);
			}
		}
	}

	private readonly void WarnOfUnused(List<FigureDefinition> definitions, HashSet<string> used, string word, string why)
	{
		foreach (var definition in definitions)
		{
			// An edge without a kind is a flow, so a tone for it is used, and the legend never names it.
			var isFlow = word == "kind" && definition.Name == FigureSyntax.Flow;
			if (isFlow ? definition.Words is not null : !used.Contains(definition.Name))
			{
				Problem(
					DiagnosticSeverity.Warning,
					FigureProblems.UnusedWords,
					isFlow ? "The legend never names the kind 'flow', so its words are not drawn. Leave them out."
						: $"The legend has no entry for the {word} '{definition.Name}', because {why}. Use it or leave the line out.",
					definition.Line,
					definition.Column,
					0);
			}
		}
	}

	private static string? Closest(string name, List<string> names) =>
		name.Length > LongestSuggested ? null : Suggestions.Closest(name, names);

	/// <summary>The one name the author may have meant: the nearest in its letters, or else the only one that holds the name or is held by it.</summary>
	private static string? Nearest(string name, List<string> names)
	{
		if (name.Length > LongestSuggested)
		{
			return null;
		}

		if (Closest(name, names) is { } closest)
		{
			return closest;
		}

		string? holder = null;
		foreach (var other in names)
		{
			if (name.Length > 2 && other.Length > 2
				&& (other.Contains(name, StringComparison.OrdinalIgnoreCase) || name.Contains(other, StringComparison.OrdinalIgnoreCase)))
			{
				if (holder is not null)
				{
					return null;
				}

				holder = other;
			}
		}

		return holder;
	}

	private static string Meant(string? name) => name is null ? "" : $" Did you mean '{name}'?";

	/// <summary>An edge as a message shows it, cut when it is long.</summary>
	private static string Shown(string head) => head.Length <= 80 ? head : head[..77] + "...";

	/// <summary>The offset of the first character from <paramref name="start"/> on that is not space, or <paramref name="end"/>.</summary>
	private readonly int Skip(int start, int end)
	{
		while (start < end && PreambleParser.IsSpace(_source[start]))
		{
			start++;
		}

		return Math.Min(start, end);
	}

	/// <summary>The text from <paramref name="start"/> to <paramref name="end"/> without the space around it, or <c>null</c> when nothing is left.</summary>
	private readonly string? TextIn(int start, int end)
	{
		var text = Trim(_source[Math.Min(start, end)..end]);
		return text.IsEmpty ? null : text.ToString();
	}

	/// <summary>The text without the space at its ends.</summary>
	internal static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		var end = text.Length;
		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}

	private static int ColumnOf(FigureLine line, int offset) => offset - line.Start + line.Indent + 1;

	private readonly void Error(string code, string message, FigureLine line) => Error(code, message, line, line.Start, line.End - line.Start);

	private readonly void Error(string code, string message, FigureLine line, int offset, int length) =>
		Problem(DiagnosticSeverity.Error, code, message, line.Line, ColumnOf(line, offset), length);

	private readonly void Warning(string code, string message, FigureLine line, int offset, int length) =>
		Problem(DiagnosticSeverity.Warning, code, message, line.Line, ColumnOf(line, offset), length);

	private readonly void Problem(DiagnosticSeverity severity, string code, string message, int line, int column, int length) =>
		_problems.Add(new MermaidDiagnostic(severity, message, line, column) { Code = code, Length = length });
}
