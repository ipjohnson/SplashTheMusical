using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The words of the figure language and the rules for what a name may hold, which <see cref="FigureReader"/> reads by and
/// <see cref="FigureWriter"/> writes by. <c>docs/figure.md</c> gives them.
/// </summary>
internal static class FigureSyntax
{
	/// <summary>The role of a block after which nothing follows.</summary>
	public const string End = "end";

	/// <summary>The role of a block where nothing happens until something else does.</summary>
	public const string Wait = "wait";

	/// <summary>The kind of an edge that names none.</summary>
	public const string Flow = "flow";

	public const string Any = "any";

	public const string Join = "join";

	public const string Note = "note";

	public const string Trace = "trace";

	public const string Track = "track";

	/// <summary>The word before the stage of a station that stands off the track's line.</summary>
	public const string Beside = "beside";

	/// <summary>What stands between a stage and the track's own name for it.</summary>
	public const string As = " as ";

	public const string Map = "map";

	public const string Route = "route";

	/// <summary>What stands between a group of a map and the one it stands under.</summary>
	public const string Below = " below ";

	/// <summary>
	/// The lines with no indent: the word as a message shows it, what stands after it, and what the line says.
	/// <see cref="FigureReference"/> prints them in this order.
	/// </summary>
	public static readonly (string Word, string After, string Says)[] LineTable = BuildLineTable();

	/// <summary>The words of <see cref="LineTable"/>.</summary>
	public static readonly string[] Lines = BuildLines();

	/// <summary>The words of the arrangements that are not built yet, which start a line with no indent too.</summary>
	public static readonly string[] UnbuiltWords = BuildUnbuiltWords();

	/// <summary>The roles STM knows without a <c>role</c> line, each with its tone and what it says.</summary>
	public static readonly (string Word, DiagramTone Tone, string Says)[] KnownRoleTable = BuildKnownRoleTable();

	/// <summary>The words of <see cref="KnownRoleTable"/>.</summary>
	public static readonly string[] KnownRoles = Words(KnownRoleTable);

	/// <summary>The words in the brackets of a part of a map that give it a shape, with what each says, in the order of <see cref="FigureShape"/> after the card.</summary>
	public static readonly (string Word, string Says)[] ShapeTable = BuildShapeTable();

	/// <summary>The kinds STM knows without a <c>kind</c> line, each with its tone and what it says.</summary>
	public static readonly (string Word, DiagramTone Tone, string Says)[] KnownKindTable = BuildKnownKindTable();

	/// <summary>The words of <see cref="KnownKindTable"/>.</summary>
	public static readonly string[] KnownKinds = Words(KnownKindTable);

	/// <summary>The tones by their word in the source with what each says, in the order of <see cref="DiagramTone"/>.</summary>
	public static readonly (string Word, string Says)[] ToneTable = BuildToneTable();

	/// <summary>The words of <see cref="ToneTable"/>.</summary>
	public static readonly string[] Tones = BuildTones();

	/// <summary>The words an indented line may start with. A kind is one too.</summary>
	public static readonly string[] LineStarts = BuildLineStarts();

	private static (string Word, string After, string Says)[] BuildLineTable() =>
	[
		("figure", " <title>", "The first line, in a fence too"),
		("subtitle:", " <one sentence>", "What it covers"),
		("source:", " <file, page or person>", "What it was made from, if a reader can go there. May repeat"),
		("leftout:", " <text>", "What it does not show. May repeat"),
		("direction:", " right", "Runs the path along a row, not down"),
		("role", " <name> = <tone>: <what it says>", "A sort of block. May repeat"),
		("kind", " <word> = <tone>: <what it says>", "A sort of edge. May repeat"),
		("mark", " <name>: <what it says>", "A sign for blocks of any role. May repeat"),
		("point:", " <what it says>", "The legend's words for a point"),
		("row:", " <heading>", "What leads up to a path: blocks in order, and 'note: text' lines"),
		("path:", " <heading>", "The usual way: its blocks in order, with hops"),
		("left:", " <heading>", "Blocks beside the path, and edges. Best for what comes back to the path"),
		("right:", " <heading>", "The same. Best for what goes wrong or ends early"),
		("outcomes:", " <heading>", "Where the answers lead: a block for each. Needs questions:"),
		("questions:", " <heading>", "What is asked, in order, with its answers. Needs outcomes:"),
		("trace", " <answer>: <the case>", "One real case: the words of the answer that decided it, and what it was"),
		("stages:", " <heading>", "What tracks pass, in order: 'name: words', or a group over its stages"),
		("track", " <name>: <one sentence>", "One process: a line for each stage that it has. May repeat"),
		("table:", " <heading>", "Rows under tracks or a path: 'Heading: cell | cell'"),
		("map:", " <heading>", "A system's parts in their groups. Needs a route"),
		("route", " <name>: <what it shows>", "One way through the map: a line for each step. May repeat"),
		("notes:", "", "Notes on the whole figure, each 'Heading: text' or text alone"),
	];

	private static string[] BuildLines()
	{
		var words = new string[LineTable.Length];
		for (var i = 0; i < words.Length; i++)
		{
			words[i] = LineTable[i].Word;
		}

		return words;
	}

	private static string[] Words((string Word, DiagramTone Tone, string Says)[] table)
	{
		var words = new string[table.Length];
		for (var i = 0; i < words.Length; i++)
		{
			words[i] = table[i].Word;
		}

		return words;
	}

	private static string[] BuildUnbuiltWords() =>
		["time", "lane", "strip", "panels", "count", "callout", "nest", "blocks"];

	private static (string Word, string Says)[] BuildShapeTable() => [("store", "things are kept here"), ("folder", "files are kept here")];

	private static (string Word, DiagramTone Tone, string Says)[] BuildKnownRoleTable() =>
	[
		(End, DiagramTone.Good, "nothing follows"),
		(Wait, DiagramTone.Plain, "nothing happens until something else does"),
	];

	private static (string Word, DiagramTone Tone, string Says)[] BuildKnownKindTable() =>
	[
		(Flow, DiagramTone.Plain, "the ordinary way on, which an edge has without a kind"),
		("fail", DiagramTone.Fail, "something went wrong"),
		("act", DiagramTone.Ask, "a person steps in"),
	];

	private static (string Word, string Says)[] BuildToneTable() =>
	[
		("plain", "nothing to point out"),
		("active", "something works here"),
		("ask", "it needs a person"),
		("good", "it ended well, or it passed"),
		("muted", "it is over, off or in the background"),
		("other", "a second kind of work"),
		("fail", "something went wrong"),
	];

	private static string[] BuildTones()
	{
		var words = new string[ToneTable.Length];
		for (var i = 0; i < words.Length; i++)
		{
			words[i] = ToneTable[i].Word;
		}

		return words;
	}

	/// <summary>The arrangement that a line with no indent belongs to by its first word. A <c>table:</c> stands under two of them, and so decides none.</summary>
	public static FigureArrangement ArrangementOf(ReadOnlySpan<char> word) => word switch
	{
		"row" or "path" or "left" or "right" => FigureArrangement.Path,
		"outcomes" or "questions" or "trace" => FigureArrangement.Questions,
		"stages" or Track => FigureArrangement.Tracks,
		Map or Route => FigureArrangement.Map,
		_ => FigureArrangement.None,
	};

	private static string[] BuildLineStarts() => [Any, "at", "break", Join, Note];

	public static DiagramTone? ToneOf(string word)
	{
		var index = Array.IndexOf(Tones, word);
		return index < 0 ? null : (DiagramTone)index;
	}

	public static string WordOf(DiagramTone tone) => Tones[(int)tone];

	/// <summary>The shape that a word in the brackets of a part of a map gives, or <see cref="FigureShape.Card"/> for a word that gives none.</summary>
	public static FigureShape ShapeOf(string word)
	{
		for (var i = 0; i < ShapeTable.Length; i++)
		{
			if (ShapeTable[i].Word == word)
			{
				return (FigureShape)(i + 1);
			}
		}

		return FigureShape.Card;
	}

	/// <summary>The word of a shape that is not the card.</summary>
	public static string WordOf(FigureShape shape) => ShapeTable[(int)shape - 1].Word;

	/// <summary>The text up to its first space.</summary>
	public static ReadOnlySpan<char> FirstWord(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && !IsBlank(text[end]))
		{
			end++;
		}

		return text[..end];
	}

	/// <summary>Whether an indented line that starts with the word is read as something other than a block's name.</summary>
	public static bool StartsLine(ReadOnlySpan<char> word, List<FigureDefinition> kinds)
	{
		foreach (var start in LineStarts)
		{
			if (word.SequenceEqual(start))
			{
				return true;
			}
		}

		return IsKind(word, kinds);
	}

	public static bool IsKind(ReadOnlySpan<char> word, List<FigureDefinition> kinds)
	{
		foreach (var known in KnownKinds)
		{
			if (word.SequenceEqual(known))
			{
				return true;
			}
		}

		foreach (var kind in kinds)
		{
			if (word.SequenceEqual(kind.Name))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>What of an unquoted name its line would read as syntax, or <c>null</c>.</summary>
	public static string? SyntaxIn(ReadOnlySpan<char> name)
	{
		for (var i = 0; i < name.Length; i++)
		{
			switch (name[i])
			{
				case '"':
					return "\"";
				case ',':
					return ",";
				case '(':
					return "(";
				case ')':
					return ")";
				case '[':
					return "[";
				case ']':
					return "]";
				case '-' when i + 1 < name.Length && name[i + 1] == '>':
					return "->";
				case ':' when i + 1 == name.Length || IsBlank(name[i + 1]):
					return ":";
				case '+' when i > 0 && IsBlank(name[i - 1]) && i + 1 < name.Length && IsBlank(name[i + 1]):
					return " + ";
			}
		}

		return null;
	}

	/// <summary>
	/// The offset of the first colon that a space or the end of the text follows, or -1. With
	/// <paramref name="quotes"/>, one inside a quoted name does not count.
	/// </summary>
	public static int ColonIn(ReadOnlySpan<char> text, bool quotes)
	{
		var at = 0;
		while (at < text.Length)
		{
			if (text[at] == ':' && (at + 1 == text.Length || IsBlank(text[at + 1])))
			{
				return at;
			}

			at = quotes ? Next(text, at) : at + 1;
		}

		return -1;
	}

	/// <summary>The offset of the colon that ends the heading of a note or a row of a block, or -1 without a heading.</summary>
	public static int HeadingEnd(ReadOnlySpan<char> text)
	{
		var colon = ColonIn(text, quotes: false);

		// A line that starts with a colon has no heading before it, and so its next colon may end one.
		if (colon == 0)
		{
			var next = ColonIn(text[1..], quotes: false);
			colon = next < 0 ? -1 : next + 1;
		}

		return colon;
	}

	/// <summary>
	/// The cells of a row of a table, which a bar with a space or an end of the text at each side parts. A bar in code is
	/// text.
	/// </summary>
	public static List<string> Cells(ReadOnlySpan<char> text)
	{
		var cells = new List<string>();
		var start = 0;
		var at = 0;
		while (at < text.Length)
		{
			var close = text[at] == '`' ? text[(at + 1)..].IndexOf('`') : -1;
			if (close > 0)
			{
				at += close + 2;
				continue;
			}

			if (text[at] == '|' && (at == 0 || IsBlank(text[at - 1])) && (at + 1 == text.Length || IsBlank(text[at + 1])))
			{
				cells.Add(FigureReader.Trim(text[start..at]).ToString());
				start = at + 1;
			}

			at++;
		}

		cells.Add(FigureReader.Trim(text[start..]).ToString());
		return cells;
	}

	/// <summary>Whether the text is not empty and has no space at either end, as every text a line gives.</summary>
	public static bool IsTrimmed(ReadOnlySpan<char> text) => text.Length > 0 && !IsBlank(text[0]) && !IsBlank(text[^1]);

	/// <summary>The offset of <paramref name="separator"/> outside quoted names from <paramref name="from"/> on, or -1.</summary>
	public static int IndexOutsideQuotes(ReadOnlySpan<char> text, int from, string separator)
	{
		var at = from;
		while (at < text.Length)
		{
			if (text[at..].StartsWith(separator, StringComparison.Ordinal))
			{
				return at;
			}

			at = Next(text, at);
		}

		return -1;
	}

	/// <summary>
	/// The offset of the next <c>-></c> or <c>&lt;-></c> outside quoted names with a space or an end of the text at each
	/// side, or -1. <paramref name="length"/> is 2 for the first and 3 for the second.
	/// </summary>
	public static int ArrowIn(ReadOnlySpan<char> text, int from, out int length)
	{
		var at = from;
		while (at < text.Length)
		{
			length = text[at..].StartsWith("->", StringComparison.Ordinal) ? 2 : text[at..].StartsWith("<->", StringComparison.Ordinal) ? 3 : 0;
			if (length > 0 && (at == 0 || IsBlank(text[at - 1])) && (at + length == text.Length || IsBlank(text[at + length])))
			{
				return at;
			}

			at = Next(text, at);
		}

		length = 0;
		return -1;
	}

	/// <summary>The offset after the character at <paramref name="at"/>, or after the quoted name that starts there.</summary>
	private static int Next(ReadOnlySpan<char> text, int at)
	{
		if (text[at] == '"' && (at == 0 || IsBlank(text[at - 1]) || text[at - 1] is ',' or '[' or '('))
		{
			var close = text[(at + 1)..].IndexOf('"');
			if (close >= 0)
			{
				return at + close + 2;
			}
		}

		return at + 1;
	}

	private static bool IsBlank(char c) => Parsing.PreambleParser.IsSpace(c);
}

/// <summary>How the blocks of a figure stand, which its first line of an arrangement decides.</summary>
internal enum FigureArrangement
{
	None,

	/// <summary>A main path, with the row above it and the blocks at its sides.</summary>
	Path,

	/// <summary>Questions over the outcomes that their answers lead to.</summary>
	Questions,

	/// <summary>Several processes side by side, on the stages that they share.</summary>
	Tracks,

	/// <summary>The parts of a system in their groups, and the routes through them.</summary>
	Map,
}

/// <summary>The codes of a figure's problems.</summary>
internal static class FigureProblems
{
	/// <summary>A source whose first line is the keyword of no diagram type, which <c>stm figure --check</c> gives.</summary>
	public const string NoKeyword = "NoKeyword";

	/// <summary>A line with no indent that starts with a word no figure has.</summary>
	public const string UnknownKey = "UnknownKey";

	/// <summary>
	/// A line of an arrangement that <c>docs/figure.md</c> designs and STM does not have yet, or, as a warning that a render
	/// gives, the routes of a map, which STM reads and does not draw yet.
	/// </summary>
	public const string NotBuilt = "NotBuilt";
	public const string UnknownRole = "UnknownRole";
	public const string UnknownTone = "UnknownTone";
	public const string UnknownKind = "UnknownKind";
	public const string UnknownBlock = "UnknownBlock";
	public const string UnknownPoint = "UnknownPoint";

	/// <summary>An answer that leads to no outcome of the figure.</summary>
	public const string UnknownOutcome = "UnknownOutcome";

	/// <summary>A <c>trace</c> that names no answer.</summary>
	public const string UnknownAnswer = "UnknownAnswer";

	/// <summary>A line of a track that names no stage of the figure, or an edge of a track that names no stage of that track.</summary>
	public const string UnknownStage = "UnknownStage";

	/// <summary>A stage of a track that stands after a later one.</summary>
	public const string StageOrder = "StageOrder";

	/// <summary>A row of a <c>table:</c> that has not one cell for each track or, under a path, not as many as the first row.</summary>
	public const string TableCells = "TableCells";

	/// <summary>A figure that compares one track with nothing.</summary>
	public const string OneTrack = "OneTrack";

	/// <summary>A role or a kind of the author's with no tone.</summary>
	public const string MissingTone = "MissingTone";
	public const string MarkWithoutWords = "MarkWithoutWords";

	/// <summary>A name that stands for two blocks, points, stages, tracks, routes, roles, kinds, marks or answers, or for a role and a mark.</summary>
	public const string DuplicateName = "DuplicateName";

	/// <summary>A line of which a figure has one, given twice.</summary>
	public const string DuplicateLine = "DuplicateLine";
	public const string PathRepeats = "PathRepeats";

	/// <summary>A block with two roles besides <c>end</c> and <c>wait</c>, or with both of these.</summary>
	public const string TwoRoles = "TwoRoles";

	/// <summary>A source with no arrangement, or with an arrangement that lacks a part it needs.</summary>
	public const string NoArrangement = "NoArrangement";

	/// <summary>A source with the lines of two arrangements.</summary>
	public const string TwoArrangements = "TwoArrangements";

	/// <summary>A name that its line reads as syntax.</summary>
	public const string NameNeedsQuotes = "NameNeedsQuotes";

	/// <summary>A line with an indent that no line above it takes, or a tab in an indent.</summary>
	public const string InvalidIndent = "InvalidIndent";

	/// <summary>An edge outside <c>left:</c> and <c>right:</c>.</summary>
	public const string MisplacedEdge = "MisplacedEdge";

	/// <summary>A line whose parts do not have the form of its kind of line.</summary>
	public const string InvalidLine = "InvalidLine";

	public const string NoSentence = "NoSentence";
	public const string LongText = "LongText";
	public const string LongLabel = "LongLabel";

	/// <summary>An edge whose text covers a block, a line or another text wherever it stands, which a render gives.</summary>
	public const string NoRoomForText = "NoRoomForText";

	/// <summary>A figure whose columns need more than <see cref="FigureQuestionsPlacer.MostWidth"/>, which a render gives.</summary>
	public const string TooWide = "TooWide";

	/// <summary>A side block that no edge touches, a point that no edge leaves, an outcome that no answer leads to, or a stage that no track has.</summary>
	public const string Unreached = "Unreached";
	public const string UnusedWords = "UnusedWords";

	/// <summary>A part of a flowchart that the figure it converts to does not have as it was, which <c>stm figure --from-flowchart</c> gives.</summary>
	public const string NotKept = "NotKept";
}
