using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// A parsed figure, STM's own type that <c>docs/figure.md</c> designs: the frame's words, the roles, kinds and marks, and
/// one arrangement, which is a main path with the row above it and the blocks at its sides, questions over their outcomes,
/// tracks on shared stages, lanes on one clock, a map with its routes, or chains of blocks inside blocks. Each text is as
/// the source wrote it.
/// </summary>
/// <remarks>A <c>Line</c> and a <c>Column</c> are where the source wrote the part, from 1, and 0 for a part no parse made.</remarks>
internal sealed class FigureDocument : MermaidDocument
{
	public const string Type = "figure";

	public override string DiagramType => Type;

	/// <summary>
	/// Whether the text starts with the keyword <c>figure</c> and then a space or its end. A colon after it is taken too,
	/// so that the reader says how the line is written.
	/// </summary>
	public static bool StartsWithType(ReadOnlySpan<char> text) =>
		text.StartsWith(Type, StringComparison.Ordinal)
		&& (text.Length == Type.Length || text[Type.Length] == ':' || char.IsWhiteSpace(text[Type.Length]));

	/// <summary>The title on the keyword line, or <c>null</c>. <see cref="MermaidDocument.Title"/> is the front matter's.</summary>
	public string? FigureTitle { get; set; }

	/// <summary>The title a drawing shows: the keyword line's, or else the front matter's.</summary>
	public string? ShownTitle => FigureTitle ?? Title;

	public string? Subtitle { get; set; }

	/// <summary>The title for a screen reader. A figure has no <c>accTitle</c> line, so it is the one the drawing shows.</summary>
	internal override string? ReadTitle => AccessibilityTitle ?? FigureTexts.Plain(ShownTitle);

	/// <summary>The description for a screen reader, which is the subtitle.</summary>
	internal override string? ReadDescription => AccessibilityDescription ?? FigureTexts.Plain(Subtitle);

	/// <summary>What the figure was made from, one for each <c>source:</c>.</summary>
	public List<string> Sources { get; init; } = [];

	/// <summary>What the figure does not show, one for each <c>leftout:</c>.</summary>
	public List<string> LeftOut { get; init; } = [];

	public FigureDirection Direction { get; set; }

	/// <summary>The <c>role</c> lines. <c>end</c> and <c>wait</c> are roles without one.</summary>
	public List<FigureDefinition> Roles { get; init; } = [];

	/// <summary>The <c>kind</c> lines. <c>flow</c>, <c>fail</c> and <c>act</c> are kinds without one.</summary>
	public List<FigureDefinition> Kinds { get; init; } = [];

	/// <summary>The <c>mark</c> lines. A mark has no tone.</summary>
	public List<FigureDefinition> Marks { get; init; } = [];

	/// <summary>The words of <c>point:</c>, which the legend gives the diamond of a point.</summary>
	public FigureDefinition? PointWords { get; set; }

	public FigureRow? Row { get; set; }

	/// <summary>The main path, or <c>null</c> for a figure of another arrangement.</summary>
	public FigurePath? Path { get; set; }

	public FigureSide? Left { get; set; }

	public FigureSide? Right { get; set; }

	/// <summary>Where the answers lead. A parse gives it with <see cref="Questions"/>, or neither.</summary>
	public FigureOutcomes? Outcomes { get; set; }

	public FigureQuestions? Questions { get; set; }

	/// <summary>The one real case that is followed through the questions, or <c>null</c>.</summary>
	public FigureTrace? Trace { get; set; }

	/// <summary>The stages that the tracks pass. A parse gives them with one track at least, or neither.</summary>
	public FigureStages? Stages { get; set; }

	/// <summary>The processes that are compared, in the order of the source.</summary>
	public List<FigureTrack> Tracks { get; init; } = [];

	/// <summary>
	/// The chains of blocks inside blocks, in the order of the source. A parse gives two at most. A block that stands in
	/// both is one <see cref="FigureBlock"/>.
	/// </summary>
	public List<FigureNest> Nests { get; init; } = [];

	/// <summary>What compares the tracks in words, or the table under a path, or <c>null</c>.</summary>
	public FigureTable? Table { get; set; }

	/// <summary>The clock that the lanes share. A parse gives it with one lane at least, or neither.</summary>
	public FigureClock? Clock { get; set; }

	/// <summary>The one row to scale over the lanes, or <c>null</c>.</summary>
	public FigureStrip? Strip { get; set; }

	/// <summary>The parts of the clock that are drawn, each with a scale of its own, or <c>null</c> for one scale through all of it.</summary>
	public FigurePanels? Panels { get; set; }

	/// <summary>The lanes, in the order of the source.</summary>
	public List<FigureLane> Lanes { get; init; } = [];

	public List<FigureCount> Counts { get; init; } = [];

	/// <summary>The callouts, which are numbered in this order.</summary>
	public List<FigureCallout> Callouts { get; init; } = [];

	/// <summary>The parts of a system in their groups. A parse gives it with one route at least, or neither.</summary>
	public FigureMap? Map { get; set; }

	/// <summary>The ways through the map, in the order of the source, which numbers their steps through all of them.</summary>
	public List<FigureMapRoute> Routes { get; init; } = [];

	/// <summary>The rows of <c>notes:</c>.</summary>
	public List<FigureText> Notes { get; init; } = [];

	/// <summary>
	/// The parts that STM reads and writes and does not draw yet, by the word that starts each, with the place of the first
	/// one. No render leaves one out in silence.
	/// </summary>
	internal List<FigurePartNotDrawn> PartsNotDrawn()
	{
		var parts = new List<FigurePartNotDrawn>();
		if (Strip is { } strip)
		{
			parts.Add(new FigurePartNotDrawn(FigureSyntax.Strip, strip.Line, strip.Column));
		}

		if (Panels is { } panels)
		{
			parts.Add(new FigurePartNotDrawn(FigureSyntax.Panels, panels.Line, panels.Column));
		}

		if (Counts.Count > 0)
		{
			parts.Add(new FigurePartNotDrawn(FigureSyntax.Count, Counts[0].Line, Counts[0].Column));
		}

		if (Callouts.Count > 0)
		{
			parts.Add(new FigurePartNotDrawn(FigureSyntax.Callout, Callouts[0].Line, Callouts[0].Column));
		}

		return parts;
	}
}

/// <summary>A part of a figure that STM does not draw yet: the word that starts it and its place in the source.</summary>
internal sealed class FigurePartNotDrawn(string word, int line, int column)
{
	public string Word { get; } = word;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>The way a path runs.</summary>
internal enum FigureDirection
{
	Down,
	Right,
}

/// <summary>A role, a kind or a mark the source defines, or the words of <c>point:</c>.</summary>
internal sealed class FigureDefinition(string name, DiagramTone? tone = null, string? words = null, int line = 0, int column = 0)
{
	public string Name { get; } = name;

	/// <summary>The tone the line gives, or <c>null</c>. A role or a kind without one is one STM knows, and keeps its tone.</summary>
	public DiagramTone? Tone { get; } = tone;

	/// <summary>What the legend says of it, or <c>null</c> for its name alone.</summary>
	public string? Words { get; } = words;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A note, or a row under a block's sentence.</summary>
/// <param name="heading">What stands before the first colon, or <c>null</c> without one.</param>
internal sealed class FigureText(string? heading, string text, int line = 0, int column = 0)
{
	public string? Heading { get; } = heading;

	public string Text { get; } = text;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A name of a block.</summary>
/// <param name="code">Whether the source wrote it in backticks, for the monospaced face. An edge names it with or without them.</param>
internal sealed class FigureName(string text, bool code = false)
{
	public string Text { get; } = text;

	public bool Code { get; } = code;
}

/// <summary>What a part of a map is drawn as.</summary>
internal enum FigureShape
{
	Card,

	/// <summary><c>store</c>: things are kept there.</summary>
	Store,

	/// <summary><c>folder</c>: files are kept there.</summary>
	Folder,
}

/// <summary>A block: one state, step or part, or two that a reader need not tell apart.</summary>
internal sealed class FigureBlock
{
	/// <summary>Its name, or the names that <c> + </c> joins. Each stands once in a figure.</summary>
	public List<FigureName> Names { get; init; } = [];

	/// <summary>The role that gives it its tone, other than <c>end</c> and <c>wait</c>, or <c>null</c>.</summary>
	public string? Role { get; set; }

	/// <summary>Whether it has the role <c>end</c>, which may stand beside <see cref="Role"/>.</summary>
	public bool End { get; set; }

	/// <summary>Whether it has the role <c>wait</c>, which may stand beside <see cref="Role"/>.</summary>
	public bool Wait { get; set; }

	/// <summary>Whether it has the word <c>outlives</c>. Only a block inside another one of a <c>nest</c> is drawn by it.</summary>
	public bool Outlives { get; set; }

	public List<string> Marks { get; init; } = [];

	/// <summary>The shape that <c>store</c> or <c>folder</c> gives a part of a map.</summary>
	public FigureShape Shape { get; set; }

	public string? Sentence { get; set; }

	/// <summary>The rows under the sentence, without its notes.</summary>
	public List<FigureText> Rows { get; init; } = [];

	public List<string> Notes { get; init; } = [];

	public int Line { get; init; }

	public int Column { get; init; }

	/// <summary>The names as a message shows them, such as <c>packed + labelled</c>.</summary>
	internal string Display => string.Join(" + ", Names.ConvertAll(static name => name.Text));
}

/// <summary>The short sequence above the path, whose blocks are joined in their order.</summary>
internal sealed class FigureRow
{
	public string? Heading { get; set; }

	public List<FigureBlock> Blocks { get; init; } = [];

	/// <summary>The <c>note:</c> lines beside the row.</summary>
	public List<string> Notes { get; init; } = [];
}

/// <summary>The main path, in the order it runs.</summary>
internal sealed class FigurePath
{
	public string? Heading { get; set; }

	public List<FigureBlock> Blocks { get; init; } = [];

	/// <summary>The hop from each block to the next, so one fewer than <see cref="Blocks"/>. A hop with no line has no event and no point.</summary>
	public List<FigureHop> Hops { get; init; } = [];
}

/// <summary>The way from a block of the path to the next one.</summary>
internal sealed class FigureHop(string? happening = null, string? point = null, int line = 0, int column = 0)
{
	/// <summary>What makes it go on, or <c>null</c>.</summary>
	public string? Event { get; } = happening;

	/// <summary>The name of the point on it, which an edge names in round brackets, or <c>null</c>.</summary>
	public string? Point { get; } = point;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>The blocks at one side of the path, and the edges drawn there.</summary>
internal sealed class FigureSide
{
	public string? Heading { get; set; }

	public List<FigureBlock> Blocks { get; init; } = [];

	public List<FigureEdge> Edges { get; init; } = [];
}

/// <summary>The outcomes of a figure's questions, in the order of the source.</summary>
internal sealed class FigureOutcomes
{
	public string? Heading { get; set; }

	/// <summary>The outcomes. What a row of one says stands beside the rows of the others with its heading.</summary>
	public List<FigureBlock> Blocks { get; init; } = [];
}

/// <summary>The questions, in the order they are asked.</summary>
internal sealed class FigureQuestions
{
	public string? Heading { get; set; }

	public List<FigureQuestion> Questions { get; init; } = [];

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>A question with the answers that lead somewhere.</summary>
internal sealed class FigureQuestion(string text, int line = 0, int column = 0)
{
	public string Text { get; } = text;

	public List<FigureAnswer> Answers { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>An answer, which is a row of the figure.</summary>
/// <param name="outcome">The outcome it leads to, of the kind <see cref="FigureEndKind.Block"/>.</param>
/// <param name="text">What stands at the end of its row, or <c>null</c>.</param>
internal sealed class FigureAnswer(string words, FigureEnd outcome, string? text = null, int line = 0, int column = 0)
{
	/// <summary>The answer as a reader sees it. They stand once in their question, and once in the figure when a <see cref="FigureTrace"/> names them.</summary>
	public string Words { get; } = words;

	public FigureEnd Outcome { get; } = outcome;

	public string? Text { get; } = text;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>One real case: the answers above the one that decided were asked, and those under it were not.</summary>
/// <param name="answer">The <see cref="FigureAnswer.Words"/> of the answer that decided.</param>
/// <param name="text">What the case was, or <c>null</c>.</param>
internal sealed class FigureTrace(string answer, string? text = null, int line = 0, int column = 0)
{
	public string Answer { get; } = answer;

	public string? Text { get; } = text;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>What every track of a figure passes, in order.</summary>
internal sealed class FigureStages
{
	public string? Heading { get; set; }

	/// <summary>The stages, and the groups that hold stages.</summary>
	public List<FigureStage> Stages { get; init; } = [];

	/// <summary>Each stage in the order the tracks pass them, without the groups.</summary>
	public List<FigureStage> InOrder()
	{
		var stages = new List<FigureStage>();
		foreach (var stage in Stages)
		{
			if (stage.Stages.Count == 0)
			{
				stages.Add(stage);
			}
			else
			{
				stages.AddRange(stage.Stages);
			}
		}

		return stages;
	}
}

/// <summary>A stage, or a group when it has stages of its own. Its name stands once among the stages and the groups.</summary>
/// <param name="words">What the stage is, or <c>null</c>.</param>
internal sealed class FigureStage(FigureName name, string? words = null, int line = 0, int column = 0)
{
	public FigureName Name { get; } = name;

	public string? Words { get; } = words;

	/// <summary>The stages of a group, which hold no other.</summary>
	public List<FigureStage> Stages { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A process that passes the stages.</summary>
internal sealed class FigureTrack(FigureName name, string? sentence = null, int line = 0, int column = 0)
{
	public FigureName Name { get; } = name;

	public string? Sentence { get; } = sentence;

	/// <summary>The stages that it has, in their order. It passes every other one by.</summary>
	public List<FigureStation> Stations { get; init; } = [];

	/// <summary>
	/// The edges that do not go on to the next station. Each has two stops of one <see cref="FigureEndKind.Block"/>, which
	/// names a stage or the track's own name for it.
	/// </summary>
	public List<FigureChain> Edges { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>What a track does at a stage.</summary>
/// <param name="stage">The text of the stage's name.</param>
/// <param name="block">The block, whose one name is the track's own for the stage, or else the stage's.</param>
internal sealed class FigureStation(string stage, FigureBlock block)
{
	public string Stage { get; } = stage;

	public FigureBlock Block { get; } = block;

	/// <summary>Where the track goes from here and comes back from, such as a wait, or <c>null</c>. One that is an end does not come back.</summary>
	public FigureBlock? Beside { get; set; }
}

/// <summary>A chain, which says what sits inside what.</summary>
internal sealed class FigureNest
{
	public string? Heading { get; set; }

	/// <summary>The blocks that sit in no other one of the chain.</summary>
	public List<FigureNested> Blocks { get; init; } = [];

	/// <summary>
	/// The edges under the chain's line. Each has two stops of one <see cref="FigureEndKind.Block"/>, which name two blocks
	/// of any chain, and neither holds the other.
	/// </summary>
	public List<FigureChain> Edges { get; init; } = [];

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>A block where it stands in a chain. What <c>blocks:</c> says of it is in the block.</summary>
internal sealed class FigureNested(FigureBlock block, int line = 0, int column = 0)
{
	public FigureBlock Block { get; } = block;

	/// <summary>The blocks that sit in it.</summary>
	public List<FigureNested> Held { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>The rows under a figure of tracks, which compare them in words, or under one with a path.</summary>
internal sealed class FigureTable
{
	public string? Heading { get; set; }

	public List<FigureTableRow> Rows { get; init; } = [];
}

/// <summary>A row of a <see cref="FigureTable"/>.</summary>
/// <param name="cells">A text for each track, in the order of the tracks. Under a path, every row has as many as the first.</param>
internal sealed class FigureTableRow(string heading, List<string> cells, int line = 0, int column = 0)
{
	public string Heading { get; } = heading;

	public List<string> Cells { get; } = cells;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A time that something takes in a lane or in the strip.</summary>
/// <param name="block">
/// Whose time it is, with its role, its marks and its texts. It has one name, which may stand in several lanes, and no
/// <c>end</c>.
/// </param>
/// <param name="end">The end, or <c>null</c> for a span that runs on past the picture.</param>
/// <param name="follows">Whether the source gives no start, because it is the end of the span above it.</param>
internal sealed class FigureSpan(FigureBlock block, double start, double? end, bool follows = false)
{
	public FigureBlock Block { get; } = block;

	public double Start { get; } = start;

	public double? End { get; } = end;

	public bool Follows { get; } = follows;

	internal string Name => Block.Names[0].Text;
}

/// <summary>One row over the lanes, to scale from its first start to its last end.</summary>
internal sealed class FigureStrip(FigureName name, string? sentence = null, int line = 0, int column = 0)
{
	public FigureName Name { get; } = name;

	public string? Sentence { get; } = sentence;

	/// <summary>The parts of the strip, none of which runs into another.</summary>
	public List<FigureSpan> Spans { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>The parts of the clock that a figure opens.</summary>
internal sealed class FigurePanels
{
	public string? Heading { get; set; }

	/// <summary>The panels in the order of their times, none of which runs into the next.</summary>
	public List<FigurePanel> Panels { get; init; } = [];

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>A part of the clock with a scale of its own.</summary>
/// <param name="tick">The distance between two ticks, or <c>null</c> when the drawing picks it.</param>
/// <param name="words">What the part shows, or <c>null</c>.</param>
/// <param name="gap">What is not drawn between the panel above and this one, or <c>null</c>.</param>
internal sealed class FigurePanel(double start, double end, FigureDuration? tick = null, string? words = null, string? gap = null, int line = 0, int column = 0)
{
	public double Start { get; } = start;

	public double End { get; } = end;

	public FigureDuration? Tick { get; } = tick;

	public string? Words { get; } = words;

	public string? Break { get; } = gap;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>What runs at the same place on the clock, such as a machine or a queue.</summary>
internal sealed class FigureLane(FigureName name, string? sentence = null, int line = 0, int column = 0)
{
	public FigureName Name { get; } = name;

	public string? Sentence { get; } = sentence;

	/// <summary>
	/// The rows that the source names, or one without a name that holds every span of the lane. None when the lane has moments
	/// alone.
	/// </summary>
	public List<FigureLaneRow> Rows { get; init; } = [];

	public List<FigureMoment> Moments { get; init; } = [];

	/// <summary>The <c>note:</c> lines beside the lane.</summary>
	public List<string> Notes { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A row of a lane.</summary>
/// <param name="name">
/// Its name, or <c>null</c> for the spans of a lane without rows. No span of a named row runs into another. In the other, only
/// spans of one name do not, and the drawing gives those that overlap rows of their own.
/// </param>
/// <param name="words">What the row is, or <c>null</c>.</param>
internal sealed class FigureLaneRow(FigureName? name = null, string? words = null, int line = 0, int column = 0)
{
	public FigureName? Name { get; } = name;

	public string? Words { get; } = words;

	/// <summary>The spans, in the order of the source.</summary>
	public List<FigureSpan> Spans { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A time that is marked in a lane, or a line from it to another lane, which says that one caused the other.</summary>
/// <param name="kind">The kind as written, or <c>null</c>.</param>
/// <param name="target">The text of the name of the lane it leads to, or <c>null</c>.</param>
internal sealed class FigureMoment(double time, string? text = null, string? kind = null, string? target = null, int line = 0, int column = 0)
{
	public double Time { get; } = time;

	public string? Text { get; } = text;

	public string? Kind { get; } = kind;

	public string? Target { get; } = target;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A line of how many spans of a lane run at each time.</summary>
/// <param name="words">What the line says, or what its limit means, or <c>null</c>.</param>
/// <param name="lane">The text of the name of the lane whose spans are counted.</param>
/// <param name="limit">The number that is pointed out, or <c>null</c>.</param>
internal sealed class FigureCount(FigureName name, string? words, string lane, int? limit = null, int line = 0, int column = 0)
{
	public FigureName Name { get; } = name;

	public string? Words { get; } = words;

	public string Lane { get; } = lane;

	public int? Limit { get; } = limit;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A numbered mark in a lane, whose text stands under the picture. It has either a time or a span.</summary>
/// <param name="lane">The text of the lane's name.</param>
/// <param name="span">The name of the span it is about, which stands once in the lane, or <c>null</c>.</param>
internal sealed class FigureCallout(string lane, double? time, string? span, FigureText text, int line = 0, int column = 0)
{
	public string Lane { get; } = lane;

	public double? Time { get; } = time;

	public string? Span { get; } = span;

	public FigureText Text { get; } = text;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>The parts of a system, which stand in groups.</summary>
internal sealed class FigureMap
{
	public string? Heading { get; set; }

	/// <summary>The groups of the map itself, and the parts that stand in none, in the order of the source.</summary>
	public List<FigureMapPart> Parts { get; init; } = [];

	/// <summary>The blocks of the groups and the parts, a group's before those of what it holds.</summary>
	public List<FigureBlock> Blocks()
	{
		var blocks = new List<FigureBlock>();
		Add(Parts, blocks);
		return blocks;
	}

	private static void Add(List<FigureMapPart> parts, List<FigureBlock> blocks)
	{
		foreach (var part in parts)
		{
			blocks.Add(part.Block);
			Add(part.Parts, blocks);
		}
	}
}

/// <summary>A part of a map, or a group when it has parts of its own. Its name stands once among the parts and the groups.</summary>
/// <param name="block">What is said of it. Its rows stand in <c>blocks:</c>, because a line under it is a part inside it.</param>
internal sealed class FigureMapPart(FigureBlock block)
{
	public FigureBlock Block { get; } = block;

	/// <summary>A name of the group of the map that this one stands under, or <c>null</c>. Only what stands in no group has one.</summary>
	public string? Below { get; set; }

	/// <summary>The parts and the groups inside a group, in the order of the source, which is the order they stand in.</summary>
	public List<FigureMapPart> Parts { get; init; } = [];

	public bool IsGroup => Parts.Count > 0;
}

/// <summary>A way through a map.</summary>
/// <param name="words">What it shows, or <c>null</c>.</param>
internal sealed class FigureMapRoute(string name, string? words = null, int line = 0, int column = 0)
{
	public string Name { get; } = name;

	public string? Words { get; } = words;

	public List<FigureMapStep> Steps { get; init; } = [];

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A step of a route, which has one number.</summary>
/// <param name="stops">The parts that it goes through, two at least. Each is of the kind <see cref="FigureEndKind.Block"/>.</param>
/// <param name="text">What happens, or <c>null</c>.</param>
internal sealed class FigureMapStep(List<FigureEnd> stops, string? text = null, int line = 0, int column = 0)
{
	public List<FigureEnd> Stops { get; } = stops;

	public string? Text { get; } = text;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>What one end of an edge names.</summary>
internal enum FigureEndKind
{
	Block,
	Point,

	/// <summary><c>any</c>: every state that has not ended.</summary>
	Any,
}

/// <summary>One end of an edge.</summary>
/// <param name="names">
/// The names as the edge gives them: one or more of one block's, or the point's. None for <see cref="FigureEndKind.Any"/>.
/// </param>
internal sealed class FigureEnd(FigureEndKind kind, List<string> names, int line = 0, int column = 0)
{
	public FigureEndKind Kind { get; } = kind;

	public List<string> Names { get; } = names;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>A line of a side that says an edge: a <see cref="FigureChain"/> or a <see cref="FigureJoin"/>.</summary>
internal abstract class FigureEdge
{
	/// <summary>The kind as written, or <c>null</c> for an edge without one, which is a <c>flow</c>.</summary>
	public string? Kind { get; init; }

	/// <summary>The text on the line, or <c>null</c>.</summary>
	public string? Text { get; init; }

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>
/// An edge with its ends on one line, such as <c>a, b -> c: text</c>. Each stop after the first is reached from the one
/// before it, so <c>a -> b -> c</c> is two edges with one text.
/// </summary>
internal sealed class FigureChain : FigureEdge
{
	public List<FigureStop> Stops { get; init; } = [];
}

/// <summary>One stop of a <see cref="FigureChain"/>: the ends that commas join there.</summary>
/// <param name="both">Whether the line into this stop has an arrow at each end, as <c>&lt;-></c> gives it.</param>
internal sealed class FigureStop(List<FigureEnd> ends, bool both = false)
{
	public List<FigureEnd> Ends { get; } = ends;

	public bool Both { get; } = both;
}

/// <summary>Several edges in one line, each with a text of its own, and the edges that leave the line for another target.</summary>
internal sealed class FigureJoin : FigureEdge
{
	public FigureEnd? Target { get; init; }

	/// <summary>The sources, in the order of their rows.</summary>
	public List<FigureBranch> Members { get; init; } = [];

	/// <summary>The rows that start with <c>-></c>, each with its target.</summary>
	public List<FigureBranch> Leaving { get; init; } = [];
}

/// <summary>A row of a <see cref="FigureJoin"/>.</summary>
internal sealed class FigureBranch(FigureEnd end, string? text)
{
	public FigureEnd End { get; } = end;

	public string? Text { get; } = text;
}
