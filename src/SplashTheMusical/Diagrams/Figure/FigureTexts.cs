using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>What a text of a figure says, which decides its font.</summary>
internal enum FigureTextKind
{
	Name,
	Sentence,
	Row,

	/// <summary>A note about one block, or one beside the row above the path.</summary>
	Note,

	/// <summary>The name of a mark.</summary>
	Mark,

	/// <summary>The heading of a part, such as <c>left:</c>.</summary>
	Heading,

	/// <summary>What makes a hop go on.</summary>
	Event,

	/// <summary>The name of a point.</summary>
	Point,

	/// <summary>The sentence of a stub.</summary>
	Stub,

	/// <summary>The text of an edge.</summary>
	Edge,

	/// <summary>A question, over its answers.</summary>
	Question,

	/// <summary>The words of an answer.</summary>
	Answer,

	/// <summary>The name of a stage, and what a row of the table compares.</summary>
	Stage,

	/// <summary>A cell of the table.</summary>
	Cell,

	/// <summary>The name of a route, which is bold, and what it shows.</summary>
	Route,

	/// <summary>What happens at a step of a route.</summary>
	Step,

	/// <summary>The name of a span.</summary>
	Span,

	/// <summary>The label of a tick of the clock.</summary>
	Tick,

	/// <summary>A larger unit over the ticks, such as the day.</summary>
	ClockHead,
}

/// <summary>A part of a text in one face.</summary>
internal sealed class FigureRun(string text, bool code = false, bool bold = false)
{
	/// <summary>The run that starts a new line.</summary>
	public static readonly FigureRun Break = new("\n");

	public string Text { get; } = text;

	/// <summary>Whether it is in the monospaced face.</summary>
	public bool Code { get; } = code;

	public bool Bold { get; } = bold;
}

/// <summary>A line of a text, with the runs from left to right. A space between two runs is at the end or the start of one.</summary>
internal sealed class FigureTextLine(List<FigureRun> runs, double width)
{
	public List<FigureRun> Runs { get; } = runs;

	public double Width { get; } = width;
}

/// <summary>A text broken into lines.</summary>
internal sealed class FigureLines(FigureTextKind kind, List<FigureTextLine> lines, double lineHeight)
{
	public FigureTextKind Kind { get; } = kind;

	public List<FigureTextLine> Lines { get; } = lines;

	public double LineHeight { get; } = lineHeight;

	/// <summary>The width of the widest line.</summary>
	public double Width
	{
		get
		{
			var widest = 0.0;
			foreach (var line in Lines)
			{
				widest = Math.Max(widest, line.Width);
			}

			return widest;
		}
	}

	public double Height => Lines.Count * LineHeight;
}

/// <summary>Reads the code and the bold words of a figure's texts, measures them and breaks them into lines.</summary>
internal sealed class FigureTexts(ITextMeasurer measurer, string fontFamily, Checkpoint checkpoint)
{
	private const string CodeFamily = "monospace";

	/// <summary>The runs of a text, in which backticks hold code and two asterisks at each side hold bold words.</summary>
	/// <param name="bold">Whether the whole text is bold.</param>
	public static List<FigureRun> Runs(string? text, bool bold = false)
	{
		var runs = new List<FigureRun>();
		if (text is null)
		{
			return runs;
		}

		foreach (var part in MermaidText.SplitBreaks(text))
		{
			if (runs.Count > 0)
			{
				runs.Add(FigureRun.Break);
			}

			AddRuns(runs, part, bold);
		}

		return runs;
	}

	/// <summary>The text without the signs of its code and its bold words, or <c>null</c> for a blank one.</summary>
	public static string? Plain(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}

		return string.Concat(Runs(text).ConvertAll(static run => ReferenceEquals(run, FigureRun.Break) ? " " : run.Text));
	}

	/// <summary>The runs of a block's name, or of its names with a plus between them.</summary>
	public static List<FigureRun> Runs(List<FigureName> names)
	{
		var runs = new List<FigureRun>();
		foreach (var name in names)
		{
			if (runs.Count > 0)
			{
				runs.Add(new FigureRun(" + "));
			}

			runs.Add(new FigureRun(name.Text, name.Code));
		}

		return runs;
	}

	/// <summary>The font of a kind of text, for the runs that are neither code nor bold.</summary>
	public static FontSpec Font(FigureTextKind kind, string fontFamily) =>
		new(fontFamily, Size(kind), kind is FigureTextKind.Name or FigureTextKind.Heading or FigureTextKind.Point or FigureTextKind.Question or FigureTextKind.Stage or FigureTextKind.Span or FigureTextKind.ClockHead ? 700 : 400);

	/// <summary>The font of a run in a text of <paramref name="font"/>.</summary>
	public static FontSpec Face(in FontSpec font, FigureRun run) => new(run.Code ? CodeFamily : font.Family, font.Size, run.Bold ? 700 : font.Weight);

	public double LineHeight(FigureTextKind kind)
	{
		var size = Size(kind);
		return Math.Ceiling(Math.Max(size * 1.4, measurer.Measure("x", new FontSpec(fontFamily, size)).Height));
	}

	/// <summary>
	/// The text in lines as wide as <paramref name="width"/> at most. A word that is wider is broken between two
	/// characters. A blank text has no lines.
	/// </summary>
	public FigureLines Wrap(FigureTextKind kind, List<FigureRun> runs, double width) =>
		new(kind, Wrap(Font(kind, fontFamily), runs, width), LineHeight(kind));

	/// <inheritdoc cref="Wrap(FigureTextKind, List{FigureRun}, double)"/>
	public List<FigureTextLine> Wrap(FontSpec font, List<FigureRun> runs, double width)
	{
		var lines = new List<FigureTextLine>();
		var line = new List<FigureRun>();
		var word = new List<FigureRun>();
		void EndLine()
		{
			if (line.Count > 0)
			{
				lines.Add(new FigureTextLine(line, Width(font, line)));
				line = [];
			}
		}

		void EndWord()
		{
			if (word.Count == 0)
			{
				return;
			}

			checkpoint.Check();
			if (line.Count > 0)
			{
				var longer = Joined(line, word);
				if (Width(font, longer) <= width)
				{
					(line, word) = (longer, []);
					return;
				}

				EndLine();
			}

			while (Width(font, word) > width && Split(font, word, width) is { } parts)
			{
				lines.Add(new FigureTextLine(parts.First, Width(font, parts.First)));
				word = parts.After;
			}

			(line, word) = (word, []);
		}

		foreach (var run in runs)
		{
			if (ReferenceEquals(run, FigureRun.Break))
			{
				EndWord();
				EndLine();
				continue;
			}

			var at = 0;
			while (at < run.Text.Length)
			{
				var start = at;
				while (at < run.Text.Length && !char.IsWhiteSpace(run.Text[at]))
				{
					at++;
				}

				if (at > start)
				{
					word.Add(at - start == run.Text.Length ? run : new FigureRun(run.Text[start..at], run.Code, run.Bold));
				}

				if (at < run.Text.Length)
				{
					EndWord();
					at++;
				}
			}
		}

		EndWord();
		EndLine();
		return lines;
	}

	/// <summary>The width of the widest word, which a text has to have to break no word.</summary>
	public double WidestWord(FigureTextKind kind, List<FigureRun> runs) => WidestWord(kind, runs, out _);

	/// <inheritdoc cref="WidestWord(FigureTextKind, List{FigureRun})"/>
	/// <param name="word">The word, which is empty for a blank text.</param>
	public double WidestWord(FigureTextKind kind, List<FigureRun> runs, out string word)
	{
		var widest = 0.0;
		word = "";
		var font = Font(kind, fontFamily);
		foreach (var run in runs)
		{
			var start = 0;
			for (var at = 0; at <= run.Text.Length; at++)
			{
				if (at == run.Text.Length || char.IsWhiteSpace(run.Text[at]))
				{
					var width = at > start ? measurer.Measure(run.Text.AsSpan(start, at - start), Face(font, run)).Width : 0;
					if (width > widest)
					{
						(widest, word) = (width, run.Text[start..at]);
					}

					start = at + 1;
				}
			}
		}

		return widest;
	}

	private static double Size(FigureTextKind kind) => kind switch
	{
		FigureTextKind.Name or FigureTextKind.Route => 14,
		FigureTextKind.Mark or FigureTextKind.Note or FigureTextKind.Tick or FigureTextKind.ClockHead => 11,
		_ => 12,
	};

	private static void AddRuns(List<FigureRun> runs, ReadOnlySpan<char> text, bool bold)
	{
		var all = bold;
		var start = 0;
		var at = 0;
		while (at < text.Length)
		{
			var length = CodeLength(text[at..]);
			if (length > 0)
			{
				AddRun(runs, text[start..at], false, bold);
				AddRun(runs, text[(at + 1)..(at + length - 1)], true, bold);
				at += length;
				start = at;
			}
			else if (!all && text[at..].StartsWith("**", StringComparison.Ordinal) && (bold || HasEnd(text[(at + 2)..])))
			{
				AddRun(runs, text[start..at], false, bold);
				bold = !bold;
				at += 2;
				start = at;
			}
			else
			{
				at++;
			}
		}

		AddRun(runs, text[start..], false, bold);
	}

	private static void AddRun(List<FigureRun> runs, ReadOnlySpan<char> text, bool code, bool bold)
	{
		if (text.Length > 0)
		{
			runs.Add(new FigureRun(text.ToString(), code, bold));
		}
	}

	/// <summary>The length of the code that the text starts with, its backticks included, or 0.</summary>
	private static int CodeLength(ReadOnlySpan<char> text)
	{
		if (text[0] != '`')
		{
			return 0;
		}

		var close = text[1..].IndexOf('`');
		return close > 0 ? close + 2 : 0;
	}

	/// <summary>Whether two asterisks outside code end the bold words that the text starts with.</summary>
	private static bool HasEnd(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length)
		{
			if (at > 0 && text[at..].StartsWith("**", StringComparison.Ordinal))
			{
				return true;
			}

			at += Math.Max(1, CodeLength(text[at..]));
		}

		return false;
	}

	private double Width(in FontSpec font, List<FigureRun> runs)
	{
		var width = 0.0;
		foreach (var run in runs)
		{
			width += measurer.Measure(run.Text, Face(font, run)).Width;
		}

		return width;
	}

	/// <summary>The line, a space and then the word, with one run where the line's last and the word's first have one face.</summary>
	private static List<FigureRun> Joined(List<FigureRun> line, List<FigureRun> word)
	{
		var joined = new List<FigureRun>(line);
		var last = joined[^1];
		var next = word[0];
		if (last.Code == next.Code && last.Bold == next.Bold)
		{
			joined[^1] = new FigureRun(string.Concat(last.Text, " ", next.Text), last.Code, last.Bold);
		}
		else
		{
			// The space stands in the run that is not code, where it has the width of the text's own space.
			if (last.Code && !next.Code)
			{
				next = new FigureRun(" " + next.Text, next.Code, next.Bold);
			}
			else
			{
				joined[^1] = new FigureRun(last.Text + " ", last.Code, last.Bold);
			}

			joined.Add(next);
		}

		for (var i = 1; i < word.Count; i++)
		{
			joined.Add(word[i]);
		}

		return joined;
	}

	/// <summary>The longest start of the word that fits, which is one character at least, and the rest, or <c>null</c> for a word of one character.</summary>
	private (List<FigureRun> First, List<FigureRun> After)? Split(in FontSpec font, List<FigureRun> word, double width)
	{
		var first = new List<FigureRun>();
		var used = 0.0;
		for (var i = 0; i < word.Count; i++)
		{
			var run = word[i];
			var face = Face(font, run);
			var end = 0;
			while (end < run.Text.Length)
			{
				checkpoint.Check();
				var next = end + (char.IsHighSurrogate(run.Text[end]) && end + 1 < run.Text.Length ? 2 : 1);
				if ((end > 0 || i > 0) && used + measurer.Measure(run.Text.AsSpan(0, next), face).Width > width)
				{
					var rest = new List<FigureRun> { new(run.Text[end..], run.Code, run.Bold) };
					for (var j = i + 1; j < word.Count; j++)
					{
						rest.Add(word[j]);
					}

					if (end > 0)
					{
						first.Add(new FigureRun(run.Text[..end], run.Code, run.Bold));
					}

					return (first, rest);
				}

				end = next;
			}

			first.Add(run);
			used += measurer.Measure(run.Text, face).Width;
		}

		return null;
	}
}
