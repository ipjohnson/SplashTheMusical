using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places the questions of a figure over their outcomes. Each answer is a row, and a level line runs from it to a dot on
/// its outcome's column. The columns stand in the order of the source and run down to the outcomes' boxes, and under the
/// boxes is a table with a row for each heading that the outcomes' rows have.
/// </summary>
/// <remarks>
/// A column is as wide as its name and its texts need. When the figure is wider than <see cref="MostWidth"/>, the texts
/// take more lines, down to columns as wide as their longest word. A figure that is still wider is drawn whole, with a
/// warning that names the words to shorten.
/// </remarks>
internal sealed class FigureQuestionsPlacer
{
	/// <summary>The width a figure keeps to when its words let it, with its margins: a common screen's, which shows it at full size.</summary>
	public const double MostWidth = 1920;

	private const double Grid = 4;
	private const double WidthStep = 8;
	private const double HeadingGap = 8;

	/// <summary>The room between a row's left end and its number.</summary>
	private const double RowPadding = 8;
	private const double RowPaddingY = 5;
	private const double LeastRowHeight = 28;
	private const double QuestionPaddingY = 5;
	private const double QuestionGap = 8;

	/// <summary>The gap between an answer's words and its line.</summary>
	private const double LineGap = 8;

	/// <summary>
	/// How much wider than it is measured a text may be drawn, as a part of its width. A font STM has no width table for,
	/// such as Trebuchet MS, draws some texts 5% wider.
	/// </summary>
	private const double FontSlack = 0.06;

	/// <summary>The gap between the longest answer and the first outcome's box.</summary>
	private const double LeastLead = 24;
	private const double ColumnGap = 12;
	private const double NoteGap = 16;

	/// <summary>The upright room between the last row and the boxes.</summary>
	private const double BoxGap = 28;

	/// <summary>The least width of a box, which an end's round corners take 48 of.</summary>
	private const double LeastColumn = 104;
	private const double MostColumn = 216;

	private const double CellRight = 6;
	private const double CellPaddingY = 6;
	private const double CellGap = 2;
	private const double MostRowLabel = 120;
	private const double PillPadding = 7;
	private const double LeastPill = 16;
	private const double PillGap = 4;

	private const double FirstWidth = 2.5;
	private const double MostStep = 1.5;
	private const double LastWidth = 14;
	private const double LeastDot = 4;

	/// <summary>The room between a column and the two ends of a line it crosses.</summary>
	private const double CrossingGap = 3;

	/// <summary>The least width of the corner for the traced case and the notes, with their panel.</summary>
	private const double LeastCorner = 232;
	private const double CornerGap = 24;
	private const double PanelPadding = 12;

	/// <summary>A warning names no more words than these.</summary>
	private const int MostNamed = 5;

	/// <summary>The squeezes there are, from the roomiest.</summary>
	private const int Squeezes = 4;

	private readonly FigureDocument _document;
	private readonly DiagramRenderContext _context;
	private readonly FigureTexts _texts;
	private readonly FigureCards _cards;
	private readonly string _fontFamily;
	private readonly DiagramTones _tones;
	private readonly List<FigureBlock> _outcomes;
	private readonly Dictionary<string, int> _columnOf = new(StringComparer.Ordinal);
	private readonly List<TableRow> _table = [];
	private readonly List<FigureRun>? _heading;

	/// <summary>The number of answers, and that of the one that decided the traced case or 0.</summary>
	private readonly int _count;
	private readonly int _decided;
	private readonly int _tracedColumn;

	private FigureQuestionsPlacer(FigureDocument document, DiagramRenderContext context)
	{
		_document = document;
		_context = context;
		_fontFamily = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, _fontFamily, context.Checkpoint);
		_tones = DiagramTones.Of(context);
		_cards = new FigureCards(document, _texts, _tones, _fontFamily, context.TextMeasurer);
		_outcomes = document.Outcomes?.Blocks ?? [];
		for (var i = 0; i < _outcomes.Count; i++)
		{
			foreach (var name in _outcomes[i].Names)
			{
				_ = _columnOf.TryAdd(name.Text, i);
			}
		}

		var (count, decided, traced) = (0, 0, -1);
		foreach (var question in document.Questions?.Questions ?? [])
		{
			foreach (var answer in question.Answers)
			{
				count++;
				if (decided == 0 && document.Trace is { } trace && trace.Answer == answer.Words)
				{
					(decided, traced) = (count, ColumnOf(answer));
				}
			}
		}

		(_count, _decided, _tracedColumn) = (count, decided, traced);

		_heading = FigureTexts.Runs(document.Outcomes?.Heading) is { Count: > 0 } heading ? heading : null;
		ReadTable();
	}

	public static FigureQuestionsPlaces Place(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new FigureQuestionsPlacer(document, context).Place();
	}

	/// <summary>The room before a cell, which starts where the box's name does.</summary>
	private static double CellLeft(FigureBlock outcome) => outcome.End ? FigureCards.EndPadding : FigureCards.Padding;

	private int ColumnOf(FigureAnswer answer) => answer.Outcome.Names.Count > 0 ? _columnOf.GetValueOrDefault(answer.Outcome.Names[0], -1) : -1;

	/// <summary>
	/// Collects the rows of the table: the sentences, a row for each heading in the order they first stand in the source,
	/// the rows without a heading by their order in their outcome, the marks, and the notes.
	/// </summary>
	private void ReadTable()
	{
		var sentences = new TableRow(null, _outcomes.Count);
		var notes = new TableRow(null, _outcomes.Count);
		var marks = new TableRow(null, _outcomes.Count) { IsMarks = true };
		var byHeading = new Dictionary<string, TableRow>(StringComparer.Ordinal);
		var bare = new List<TableRow>();
		var rows = new List<TableRow>();
		for (var i = 0; i < _outcomes.Count; i++)
		{
			var outcome = _outcomes[i];
			sentences.Add(i, FigureTextKind.Sentence, outcome.Sentence);
			var bareAt = 0;
			foreach (var row in outcome.Rows)
			{
				TableRow? target;
				if (row.Heading is { } heading)
				{
					if (!byHeading.TryGetValue(heading, out target))
					{
						target = new TableRow(FigureTexts.Runs(heading), _outcomes.Count);
						byHeading.Add(heading, target);
						rows.Add(target);
					}
				}
				else
				{
					if (bareAt == bare.Count)
					{
						bare.Add(new TableRow(null, _outcomes.Count));
					}

					target = bare[bareAt];
					bareAt++;
				}

				target.Add(i, FigureTextKind.Row, row.Text);
			}

			foreach (var mark in outcome.Marks)
			{
				marks.Add(i, FigureTextKind.Mark, mark);
			}

			foreach (var note in outcome.Notes)
			{
				notes.Add(i, FigureTextKind.Note, note);
			}
		}

		rows.Insert(0, sentences);
		rows.AddRange(bare);
		rows.Add(marks);
		rows.Add(notes);
		foreach (var row in rows)
		{
			if (row.HasTexts)
			{
				_table.Add(row);
			}
		}
	}

	/// <summary>The runs of a text, all of them bold for the answer that decided.</summary>
	private static List<FigureRun> RunsOf(string? text, bool isBold)
	{
		var runs = FigureTexts.Runs(text);
		return isBold ? runs.ConvertAll(static run => ReferenceEquals(run, FigureRun.Break) ? run : new FigureRun(run.Text, run.Code, bold: true)) : runs;
	}

	private static Squeeze SqueezeOf(int index) => index switch
	{
		0 => new Squeeze(300, 180, 5),
		1 => new Squeeze(300, 160, 7),
		2 => new Squeeze(260, 140, 10),
		_ => new Squeeze(232, 120, int.MaxValue),
	};

	private FigureQuestionsPlaces Place()
	{
		var plan = PlanOf(SqueezeOf(0));
		for (var i = 1; i < Squeezes && plan.Width > MostWidth - (2 * FrameLayout.Margin); i++)
		{
			plan = PlanOf(SqueezeOf(i));
		}

		if (plan.Width > MostWidth - (2 * FrameLayout.Margin))
		{
			WarnOfWidth(plan);
		}

		var places = new FigureQuestionsPlaces { Width = plan.Width };
		var rows = PlaceQuestions(places, plan, out var y);
		PlaceOutcomes(places, plan, rows, y);
		return places;
	}

	/// <summary>Measures every text at a squeeze, which gives the width of the picture.</summary>
	private Plan PlanOf(Squeeze squeeze)
	{
		var plan = new Plan { NumberWidth = NumberedMark.Width(Math.Max(1, _count), _fontFamily, _context.TextMeasurer) };
		plan.TextLeft = RowPadding + plan.NumberWidth + RowPadding;
		var (left, notes, number) = (0.0, 0.0, 0);
		foreach (var question in _document.Questions?.Questions ?? [])
		{
			var text = _texts.Wrap(FigureTextKind.Question, FigureTexts.Runs(question.Text), squeeze.Text);
			plan.Questions.Add(text);
			left = Math.Max(left, text.Width);
			foreach (var answer in question.Answers)
			{
				number++;
				var isDecided = number == _decided;
				var words = _texts.Wrap(FigureTextKind.Answer, RunsOf(answer.Words, isDecided), squeeze.Text);
				var note = _texts.Wrap(FigureTextKind.Note, RunsOf(answer.Text, isDecided), squeeze.Note);
				plan.Answers.Add(words);
				plan.Notes.Add(note);
				(left, notes) = (Math.Max(left, words.Width), Math.Max(notes, note.Width));
			}
		}

		plan.Heading = _texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(_document.Questions?.Heading), plan.TextLeft + squeeze.Text);
		plan.OutcomesHeading = _texts.Wrap(FigureTextKind.Heading, _heading ?? [], MostRowLabel);
		plan.LabelWidth = plan.OutcomesHeading.Width;
		foreach (var row in _table)
		{
			var label = _texts.Wrap(FigureTextKind.Heading, row.Label ?? [], MostRowLabel);
			plan.RowLabels.Add(label);
			plan.LabelWidth = Math.Max(plan.LabelWidth, label.Width);
		}

		var corner = (_decided > 0 && _document.Trace?.Text is not null) || _document.Notes.Count > 0 ? LeastCorner + CornerGap : 0;
		var labels = plan.LabelWidth > 0 ? plan.LabelWidth + NoteGap : 0;
		plan.Left = FigureCards.Up(Math.Max(Math.Max(plan.TextLeft + left + LeastLead, plan.Heading.Width), corner + labels), Grid);
		var x = plan.Left;
		for (var i = 0; i < _outcomes.Count; i++)
		{
			var column = ColumnPlanOf(i, squeeze.Lines);
			column.X = x;
			plan.Columns.Add(column);
			x += column.Width + ColumnGap;
		}

		x -= _outcomes.Count > 0 ? ColumnGap : 0;
		plan.NotesLeft = x + NoteGap;
		plan.Width = notes > 0 ? FigureCards.Up(plan.NotesLeft + (notes * (1 + FontSlack)) + RowPadding, Grid) : x;
		return plan;
	}

	/// <summary>The narrowest column in which the name has one line, the sentence no more than <paramref name="lines"/> and every other text two fewer.</summary>
	private ColumnPlan ColumnPlanOf(int index, int lines)
	{
		var least = LeastWidth(index, out _);
		for (var width = FigureCards.Up(Math.Min(least, MostColumn), WidthStep); ; width += WidthStep)
		{
			var plan = Measure(index, width);
			if (width >= MostColumn || lines == int.MaxValue || (plan.Card.Labels[0].Text.Lines.Count <= 1 && plan.MostSentenceLines <= lines && plan.MostRowLines <= lines - 2))
			{
				return plan;
			}
		}
	}

	private ColumnPlan Measure(int index, double width)
	{
		var outcome = _outcomes[index];
		var isTraced = index == _tracedColumn;
		var box = new FigureBlock { Names = outcome.Names, Role = outcome.Role, End = outcome.End, Wait = outcome.Wait, Line = outcome.Line, Column = outcome.Column };
		var plan = new ColumnPlan(_cards.Measure(box, width, isTraced ? _decided : 0, isTraced ? _count : 0), width);
		foreach (var row in _table)
		{
			var cell = new List<FigureLines>();
			foreach (var (kind, runs) in row.Cells[index])
			{
				var text = _texts.Wrap(kind, runs, width - CellLeft(outcome) - CellRight - (row.IsMarks ? 2 * PillPadding : 0));
				cell.Add(text);
				if (kind == FigureTextKind.Sentence)
				{
					plan.MostSentenceLines = Math.Max(plan.MostSentenceLines, text.Lines.Count);
				}
				else if (kind == FigureTextKind.Row)
				{
					plan.MostRowLines = Math.Max(plan.MostRowLines, text.Lines.Count);
				}
			}

			plan.Cells.Add(cell);
		}

		return plan;
	}

	/// <summary>The width at which a column breaks no word, with the word that needs it, which is empty for <see cref="LeastColumn"/>.</summary>
	private double LeastWidth(int index, out string word)
	{
		var outcome = _outcomes[index];
		var padding = (2 * CellLeft(outcome))
			+ (_tones[FigureTones.OfRole(_document, FigureTones.RoleOf(outcome))].Sign == ToneSign.None ? 0 : FigureCards.SignSize + FigureCards.Gap)
			+ (index == _tracedColumn ? NumberedMark.Width(_count, _fontFamily, _context.TextMeasurer) + FigureCards.Gap : 0);
		var least = LeastColumn;
		word = "";
		var name = padding + _texts.WidestWord(FigureTextKind.Name, FigureTexts.Runs(outcome.Names), out var longest);
		if (name > least)
		{
			(least, word) = (name, longest);
		}

		foreach (var row in _table)
		{
			foreach (var (kind, runs) in row.Cells[index])
			{
				var width = CellLeft(outcome) + CellRight + (row.IsMarks ? 2 * PillPadding : 0) + _texts.WidestWord(kind, runs, out longest);
				if (width > least)
				{
					(least, word) = (width, longest);
				}
			}
		}

		return least;
	}

	/// <summary>Places the questions and their answers, and gives where each answer's line stands and where the boxes start.</summary>
	private List<Row> PlaceQuestions(FigureQuestionsPlaces places, Plan plan, out double y)
	{
		var rows = new List<Row>();
		y = 0;
		if (plan.Heading.Lines.Count > 0)
		{
			places.Labels.Add(new FigureLabel(plan.Heading, 0, 0));
			y = FigureCards.Up(plan.Heading.Height + HeadingGap, Grid);
		}

		var at = 0;
		var questions = _document.Questions?.Questions ?? [];
		for (var i = 0; i < questions.Count; i++)
		{
			_context.Checkpoint.Check();
			y += i > 0 ? QuestionGap : 0;
			var text = plan.Questions[i];
			var band = new FigureBox(0, y, plan.Width, FigureCards.Up(text.Height + (2 * QuestionPaddingY), Grid));
			places.Questions.Add(new FigurePlacedQuestion(questions[i], band, new FigureLabel(text, plan.TextLeft, band.MiddleY - (text.Height / 2))));
			y = band.Bottom;
			for (var j = 0; j < questions[i].Answers.Count; j++)
			{
				var (words, note) = (plan.Answers[at], plan.Notes[at]);
				var height = Math.Max(LeastRowHeight, FigureCards.Up(Math.Max(words.Height, note.Height) + (2 * RowPaddingY), FigureCards.HeightStep));

				// The row that decided has an outline, which takes the place of the rules at both sides.
				if (j > 0 && (_decided == 0 || (at != _decided && at + 1 != _decided)))
				{
					places.Rules.Add(new FigureBox(0, y, plan.Width, 0));
				}

				rows.Add(new Row(questions[i].Answers[j], words, note, new FigureBox(0, y, plan.Width, height)));
				y += height;
				at++;
			}
		}

		y = FigureCards.Up(y + BoxGap, Grid);
		return rows;
	}

	private void PlaceOutcomes(FigureQuestionsPlaces places, Plan plan, List<Row> rows, double top)
	{
		var joins = new int[_outcomes.Count];
		foreach (var row in rows)
		{
			if (ColumnOf(row.Answer) is var column and >= 0)
			{
				joins[column]++;
			}
		}

		var boxHeight = Math.Max(0, FigureCards.Up(plan.OutcomesHeading.Height));
		foreach (var column in plan.Columns)
		{
			boxHeight = Math.Max(boxHeight, column.Card.Height);
		}

		for (var i = 0; i < _outcomes.Count; i++)
		{
			var column = plan.Columns[i];
			column.Card.Height = boxHeight;
			var x = column.X + Math.Floor(column.Width / 2);
			places.Columns.Add(new FigureColumn(new FigurePlacedBlock(column.Card, column.X, top), _outcomes[i], x) { IsTraced = i == _tracedColumn });
		}

		PlaceAnswers(places, plan, rows, joins, top);
		var labelLeft = plan.Left - NoteGap - plan.LabelWidth;
		if (plan.OutcomesHeading.Lines.Count > 0)
		{
			places.Labels.Add(new FigureLabel(plan.OutcomesHeading, labelLeft, top + ((boxHeight - plan.OutcomesHeading.Height) / 2)));
		}

		var bottom = PlaceTable(places, plan, labelLeft, top + boxHeight);
		var cornerWidth = Math.Floor((plan.LabelWidth > 0 ? labelLeft : plan.Left) - CornerGap);
		var corner = top;
		if (_decided > 0 && _document.Trace?.Text is { } text && cornerWidth >= LeastCorner)
		{
			corner = PlaceCase(places, text, cornerWidth, top) + CornerGap;
		}

		places.Height = Math.Max(bottom, corner > top ? corner - CornerGap : top);
		places.Corner = new FigureBox(0, corner, cornerWidth, Math.Max(0, places.Height - corner));
	}

	/// <summary>Places the rows with their lines, which cross the columns that have started above them, and the columns' parts.</summary>
	private void PlaceAnswers(FigureQuestionsPlaces places, Plan plan, List<Row> rows, int[] joins, double top)
	{
		var joined = new int[joins.Length];
		var from = new double[joins.Length];
		double WidthOf(int column, int count) => FirstWidth + ((count - 1) * (joins[column] > 1 ? Math.Min(MostStep, (LastWidth - FirstWidth) / (joins[column] - 1)) : 0));
		var numberX = RowPadding + (plan.NumberWidth / 2);
		for (var i = 0; i < rows.Count; i++)
		{
			_context.Checkpoint.Check();
			var (row, number) = (rows[i], i + 1);
			var y = row.Box.MiddleY;
			var words = new FigureLabel(row.Words, plan.TextLeft, y - (row.Words.Height / 2));
			var index = ColumnOf(row.Answer);
			FigureStroke? line = null;
			var dot = 0.0;
			if (index >= 0)
			{
				var x = places.Columns[index].X;
				line = new FigureStroke([new FigurePoint(words.Box.Right + LineGap + (words.Box.Width * FontSlack), y), new FigurePoint(x, y)], hasArrowAtStart: false, hasArrowAtEnd: false);
				for (var other = 0; other < index; other++)
				{
					if (joined[other] > 0)
					{
						var (middle, half) = (places.Columns[other].X, (WidthOf(other, joined[other]) / 2) + CrossingGap);
						line.Gaps.Add(new FigureGap(0, new FigurePoint(middle - half, y), new FigurePoint(middle + half, y)));
					}
				}

				if (joined[index] > 0)
				{
					places.Columns[index].Parts.Add(new FigureColumnPart(from[index], y, WidthOf(index, joined[index])));
				}

				joined[index]++;
				from[index] = y;
				dot = Math.Max(LeastDot, (WidthOf(index, joined[index]) / 2) + 2);
			}

			var state = _decided == 0 ? FigureAnswerState.Listed
				: number < _decided ? FigureAnswerState.Asked
				: number == _decided ? FigureAnswerState.Decided
				: FigureAnswerState.NotAsked;
			places.Answers.Add(new FigurePlacedAnswer(row.Answer, number, state, row.Box)
			{
				NumberBox = new FigureBox(RowPadding, y - (NumberedMark.Height / 2), plan.NumberWidth, NumberedMark.Height),
				Label = words,
				Note = row.Note.Lines.Count > 0 ? new FigureLabel(row.Note, plan.NotesLeft, y - (row.Note.Height / 2)) : null,
				Column = index >= 0 ? places.Columns[index] : null,
				Line = line,
				DotRadius = dot,
			});
			if (number > 1 && number <= _decided)
			{
				var above = places.Answers[i - 1].NumberBox;
				places.Trail.Add(new FigureStroke([new FigurePoint(numberX, above.Bottom), new FigurePoint(numberX, y - (NumberedMark.Height / 2))], hasArrowAtStart: false, hasArrowAtEnd: false));
			}
		}

		for (var i = 0; i < joined.Length; i++)
		{
			if (joined[i] > 0)
			{
				places.Columns[i].Parts.Add(new FigureColumnPart(from[i], top, WidthOf(i, joined[i])));
			}
		}
	}

	/// <summary>Places the rows of the table under the boxes and returns the bottom of the last.</summary>
	private double PlaceTable(FigureQuestionsPlaces places, Plan plan, double labelLeft, double y)
	{
		var right = plan.Columns.Count > 0 ? plan.Columns[^1].X + plan.Columns[^1].Width : plan.Left;
		var ruleLeft = plan.LabelWidth > 0 ? labelLeft : plan.Left;
		for (var i = 0; i < _table.Count; i++)
		{
			_context.Checkpoint.Check();
			if (i > 0)
			{
				places.Rules.Add(new FigureBox(ruleLeft, y, right - ruleLeft, 0));
			}

			var top = y + CellPaddingY;
			var label = plan.RowLabels[i];
			if (label.Lines.Count > 0)
			{
				places.Labels.Add(new FigureLabel(label, labelLeft, top));
			}

			var bottom = top + label.Height;
			for (var j = 0; j < plan.Columns.Count; j++)
			{
				var column = plan.Columns[j];
				bottom = Math.Max(bottom, _table[i].IsMarks
					? PlaceMarks(places.Columns[j], column.Cells[i], column.X, column.X + column.Width - CellRight, top)
					: PlaceCell(places.Columns[j], column.Cells[i], column.X + CellLeft(_outcomes[j]), top));
			}

			y = FigureCards.Up(bottom + CellPaddingY, Grid);
		}

		return y;
	}

	private static double PlaceCell(FigureColumn column, List<FigureLines> texts, double x, double y)
	{
		for (var i = 0; i < texts.Count; i++)
		{
			y += i > 0 ? CellGap : 0;
			column.Cells.Add(new FigureLabel(texts[i], x, y));
			y += texts[i].Height;
		}

		return y;
	}

	/// <summary>Places the marks beside each other, in as many lines as the column needs.</summary>
	private static double PlaceMarks(FigureColumn column, List<FigureLines> marks, double left, double right, double y)
	{
		left += CellLeft(column.Outcome);
		var (x, bottom) = (left, y);
		for (var i = 0; i < marks.Count; i++)
		{
			var mark = marks[i];
			var (pill, height) = (Math.Ceiling(mark.Width) + (2 * PillPadding), Math.Max(LeastPill, mark.Height + 2));
			if (x > left && x + pill > right)
			{
				(x, y) = (left, bottom + PillGap);
			}

			var box = new FigureBox(x, y, pill, height);
			column.Marks.Add(new FigurePlacedMark(column.Outcome.Marks[i], box, new FigureLabel(mark, x + PillPadding, box.MiddleY - (mark.Height / 2))));
			x += pill + PillGap;
			bottom = Math.Max(bottom, box.Bottom);
		}

		return bottom;
	}

	/// <summary>Places the panel of the traced case at the top of the corner and returns its bottom.</summary>
	private double PlaceCase(FigureQuestionsPlaces places, string text, double width, double top)
	{
		var number = NumberedMark.Width(_decided, _fontFamily, _context.TextMeasurer);
		var inside = width - (2 * PanelPadding);
		var heading = _texts.Wrap(FigureTextKind.Question, [new FigureRun(FigureLegend.Traced)], inside - number - LineGap);
		var words = _texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(text), inside);
		var (headingTop, line) = (top + PanelPadding, Math.Max(heading.Height, NumberedMark.Height));
		var wordsTop = headingTop + line + Grid;
		var panel = new FigureBox(0, top, width, FigureCards.Up(wordsTop + words.Height + PanelPadding - top, Grid));
		places.Case = new FigurePlacedCase(
			_decided,
			panel,
			new FigureBox(PanelPadding, headingTop + ((line - NumberedMark.Height) / 2), number, NumberedMark.Height),
			new FigureLabel(heading, PanelPadding + number + LineGap, headingTop + ((line - heading.Height) / 2)),
			new FigureLabel(words, PanelPadding, wordsTop));
		return panel.Bottom;
	}

	private void WarnOfWidth(Plan plan)
	{
		var longest = new List<(string Word, string Outcome, double Width, int Line, int Column)>();
		for (var i = 0; i < _outcomes.Count; i++)
		{
			var width = LeastWidth(i, out var word);
			if (word.Length > 0)
			{
				longest.Add((word, _outcomes[i].Display, Math.Min(width, MostColumn), _outcomes[i].Line, _outcomes[i].Column));
			}
		}

		// The widest first, and of two that are equal the first in the source.
		longest.Sort(static (a, b) => b.Width != a.Width ? b.Width.CompareTo(a.Width) : a.Line != b.Line ? a.Line.CompareTo(b.Line) : a.Column.CompareTo(b.Column));
		var over = plan.Width - (MostWidth - (2 * FrameLayout.Margin));
		var named = new List<string>();
		foreach (var (word, outcome, width, _, _) in longest)
		{
			if (over <= 0 || named.Count == MostNamed)
			{
				break;
			}

			named.Add(word == outcome ? $"'{word}'" : $"'{word}' of '{outcome}'");
			over -= width - LeastColumn;
		}

		var place = longest.Count > 0 ? (longest[0].Line, longest[0].Column) : (_document.Questions?.Line ?? 0, _document.Questions?.Column ?? 0);
		_context.Report(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			$"The figure is {JsNumber.ToString(Math.Ceiling(plan.Width + (2 * FrameLayout.Margin)))} wide, and a screen shows {JsNumber.ToString(MostWidth)} at full size."
				+ (named.Count > 0 ? $" An outcome's longest word sets the width of its column. Shorten {string.Join(", ", named)}." : "")
				+ (over > 0 ? $" It has {JsNumber.ToString(_outcomes.Count)} outcomes. Join those that a reader need not tell apart, or write two figures." : ""),
			place.Item1,
			place.Item2)
		{
			Code = FigureProblems.TooWide,
		});
	}

	/// <summary>How much room the texts get.</summary>
	/// <param name="text">The most width of a question and an answer.</param>
	/// <param name="note">The most width of the text at a row's end.</param>
	/// <param name="lines">The most lines of an outcome's sentence.</param>
	private readonly struct Squeeze(double text, double note, int lines)
	{
		public double Text { get; } = text;

		public double Note { get; } = note;

		public int Lines { get; } = lines;
	}

	/// <summary>The measured texts of a figure and the widths they give.</summary>
	private sealed class Plan
	{
		public double Width { get; set; }

		public double NumberWidth { get; init; }

		/// <summary>Where the questions and the answers start.</summary>
		public double TextLeft { get; set; }

		/// <summary>The width of what stands at the left of the columns.</summary>
		public double Left { get; set; }

		public double LabelWidth { get; set; }

		public double NotesLeft { get; set; }

		public FigureLines Heading { get; set; } = null!;

		public FigureLines OutcomesHeading { get; set; } = null!;

		public List<FigureLines> Questions { get; } = [];

		public List<FigureLines> Answers { get; } = [];

		public List<FigureLines> Notes { get; } = [];

		public List<FigureLines> RowLabels { get; } = [];

		public List<ColumnPlan> Columns { get; } = [];
	}

	private sealed class ColumnPlan(FigureCard card, double width)
	{
		public FigureCard Card { get; } = card;

		public double Width { get; } = width;

		public double X { get; set; }

		/// <summary>The texts of the outcome in each row of the table.</summary>
		public List<List<FigureLines>> Cells { get; } = [];

		public int MostSentenceLines { get; set; }

		public int MostRowLines { get; set; }
	}

	/// <summary>An answer's row before its line is known.</summary>
	private sealed class Row(FigureAnswer answer, FigureLines words, FigureLines note, FigureBox box)
	{
		public FigureAnswer Answer { get; } = answer;

		public FigureLines Words { get; } = words;

		public FigureLines Note { get; } = note;

		public FigureBox Box { get; } = box;
	}

	/// <summary>A row of the table with the texts of each outcome.</summary>
	private sealed class TableRow
	{
		public TableRow(List<FigureRun>? label, int columns)
		{
			Label = label;
			for (var i = 0; i < columns; i++)
			{
				Cells.Add([]);
			}
		}

		public List<FigureRun>? Label { get; }

		public bool IsMarks { get; init; }

		public List<List<(FigureTextKind Kind, List<FigureRun> Runs)>> Cells { get; } = [];

		public bool HasTexts { get; private set; }

		public void Add(int column, FigureTextKind kind, string? text)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}

			Cells[column].Add((kind, kind == FigureTextKind.Mark ? [new FigureRun(text)] : FigureTexts.Runs(text)));
			HasTexts = true;
		}
	}
}
