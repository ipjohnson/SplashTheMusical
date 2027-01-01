using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A user journey in the enhanced layout as its SVG gives it: its rows with their texts, faces, marks, curves, cards and cells.</summary>
public sealed class JourneyPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	private readonly SchemeColor _background;
	private readonly List<(int Mood, SchemeColor Fill)> _areas = [];

	public JourneyPicture(string svg, string background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the journey: {string.Join(", ", result.Violations)}");
		}

		var root = XDocument.Parse(svg).Root!;
		_background = SchemeColor.FromKhroma(background);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in root.Descendants())
		{
			switch (Class(element))
			{
				case "stm-journey-row":
					Rows.Add(new Row(element));
					break;
				case "stm-journey-good" or "stm-journey-bad":
					_areas.Add((Class(element) == "stm-journey-good" ? 1 : -1, SchemeColor.FromKhroma((string)element.Attribute("fill")!)));
					break;
				default:
					if (element.Name.LocalName == "text" && element.Value.Length > 0 && element.Ancestors().All(a => Class(a) is not ("stm-journey-row" or "stm-journey-person")))
					{
						FrameTexts.Add(new Text(element));
					}

					break;
			}
		}

		foreach (var person in root.Descendants().Where(e => Class(e) == "stm-frame-sample"))
		{
			Legend.Add(new Mark(person.Elements().Single()));
		}
	}

	public double Width { get; }

	public double Height { get; }

	public List<Row> Rows { get; } = [];

	/// <summary>The texts of the frame without the initials in its legend.</summary>
	public List<Text> FrameTexts { get; } = [];

	/// <summary>The people of the legend.</summary>
	public List<Mark> Legend { get; } = [];

	public IEnumerable<Face> Faces => Rows.SelectMany(r => r.Faces);

	public Face FaceOf(int task) => Faces.Single(f => f.Id == JourneyAnimation.TaskId(task));

	/// <summary>The texts of a class, such as <c>stm-journey-task</c>, each text's own lines joined with a space.</summary>
	public List<string> Words(string type) =>
		[.. FrameTexts.Concat(Rows.SelectMany(r => r.Texts)).Where(t => t.Name == type).Select(t => string.Join(' ', t.Lines))];

	/// <summary>
	/// The place of each task in the order of the source: the middle of its column, and the top and the bottom of its face
	/// or of the words that say it has no score.
	/// </summary>
	public List<(Row Row, double X, double Top, double Bottom)> Places =>
		[.. Rows.SelectMany(r => r.Faces.Select(f => (r, f.X, f.Box.Top, f.Box.Bottom))
			.Concat(r.Texts.Where(t => t.Name == "stm-journey-missing").Select(t => (r, X: t.Center, t.Box.Top, t.Box.Bottom)))
			.OrderBy(p => p.X))];

	/// <summary>
	/// One line for each text that is cut, has too little contrast or stands over a line, a face, a mark, a band or another
	/// text, for each face, mark, card or cell that is cut or over another, for each card or cell over the curve or a line, for
	/// each text past its card or cell, and for each part of a curve that leaves the heights of its two ends.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		foreach (var row in Rows)
		{
			Check(row, problems);
		}

		for (var i = 1; i < Rows.Count; i++)
		{
			if (Rows[i].Top < Rows[i - 1].Bottom)
			{
				problems.Add($"Row {i} starts at {Rows[i].Top}, over the end of the one before at {Rows[i - 1].Bottom}");
			}
		}

		CheckTexts(FrameTexts, Legend.ConvertAll(m => m.Box), problems);
		foreach (var mark in Legend.Concat(Rows.SelectMany(r => r.Marks)))
		{
			CheckContrast(mark.Initials, SchemeColor.FromKhroma(mark.Box.Fill), problems);
		}

		return problems;
	}

	/// <summary>
	/// One line for each task, section and person of the source that the picture lacks, for each face that is not at its
	/// score or has the wrong mood, for each part of the curve that does not join the faces of two tasks, and for each quote,
	/// fix, cell of a lane and note that is missing, has other words or is not at its own task or section.
	/// </summary>
	public List<string> SourceProblems(JourneyDocument document)
	{
		var problems = new List<string>();
		var tasks = document.Statements.OfType<JourneyTask>().ToList();
		var scores = tasks.ConvertAll(t => JsDate.ToNumber(t.Score)).ConvertAll(s => Math.Abs(s) <= 1e300 ? s : (double?)null);
		var texts = Rows.SelectMany(r => r.Texts).ToList();
		var names = texts.Where(t => t.Name == "stm-journey-task").ToList();
		var written = tasks.Where(t => !string.IsNullOrWhiteSpace(t.Name)).ToList();
		if (names.Count != written.Count)
		{
			problems.Add($"{names.Count} names for {written.Count} tasks");
		}

		if (texts.Count(t => t.Name == "stm-journey-missing") != scores.Count(s => s is null))
		{
			problems.Add("A task without a score does not say so");
		}

		foreach (var section in document.Statements.OfType<JourneySection>().Select(s => s.Name).Distinct())
		{
			var id = JourneyAnimation.SectionId(JourneyAnimation.Sections(document), section);
			if (!Rows.Exists(r => r.Bands.Exists(b => b.Id == id)))
			{
				problems.Add($"The section {section} is missing");
			}
		}

		var people = tasks.SelectMany(t => t.People).Where(p => p.Length > 0).Distinct().ToList();
		if (!Legend.Select(m => m.Person).ToHashSet().SetEquals(people.Select(p => EntityCodes.Decode(p))) || Legend.Select(m => m.Initials.Lines[0]).Distinct().Count() != Legend.Count)
		{
			problems.Add($"The legend has {string.Join(", ", Legend.Select(m => $"{m.Initials.Lines[0]} {m.Person}"))} for {string.Join(", ", people)}");
		}

		if (Rows.Sum(r => r.Marks.Count) != tasks.Sum(t => t.People.Where(p => p.Length > 0).Distinct().Count()))
		{
			problems.Add("A task does not have a mark for each of its people");
		}

		for (var i = 0; i < tasks.Count; i++)
		{
			var face = Faces.SingleOrDefault(f => f.Id == JourneyAnimation.TaskId(i));
			if (face is null != scores[i] is null)
			{
				problems.Add($"Task {i} of {scores[i]} has {(face is null ? "no" : "a")} face");
				continue;
			}

			if (face is null || scores[i] is not { } score)
			{
				continue;
			}

			var row = Rows.Single(r => r.Faces.Contains(face));
			if (Math.Abs(row.HeightOf(score) - face.Y) > 0.1)
			{
				problems.Add($"Task {i} of {score} is at {face.Y} and not at {row.HeightOf(score)}");
			}

			if (face.Mood != Math.Sign(score - 3))
			{
				problems.Add($"Task {i} of {score} has the mood {face.Mood}");
			}

			if (i + 1 < tasks.Count && scores[i + 1] is { } next)
			{
				CheckJoined(row, face, FaceOf(i + 1), score, next, problems);
			}
		}

		CheckDetails(document, tasks, problems);
		return problems;
	}

	/// <summary>The value that counts of an annotation that a statement may have once.</summary>
	private static string? ValueOf(JourneyStatement statement, string word) => statement.Annotations.LastOrDefault(a => a.Word == word && !a.Ignored)?.Value;

	/// <summary>The text without its spaces, because a line may end in a long word.</summary>
	private static string Solid(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));

	private void CheckDetails(JourneyDocument document, List<JourneyTask> tasks, List<string> problems)
	{
		var places = Places;
		if (places.Count != tasks.Count)
		{
			problems.Add($"{places.Count} places for {tasks.Count} tasks");
			return;
		}

		var cells = tasks.ConvertAll(t => t.Annotations.Where(a => a.Word == "lane" && !a.Ignored).Select(a => JourneyAnnotations.Lane(a.Value!)!.Value).ToList());
		var lanes = cells.SelectMany(c => c.Select(l => l.Name)).Distinct().ToList();
		foreach (var row in Rows)
		{
			var names = row.Texts.Where(t => t.Name == "stm-journey-lane").OrderBy(t => t.Box.Top).ToList();
			if (!names.Select(t => Solid(string.Concat(t.Lines))).SequenceEqual(places.Exists(p => p.Row == row) || lanes.Count > 0 ? lanes.Select(Solid) : []))
			{
				problems.Add($"A row has the lanes {string.Join(", ", names)} for {string.Join(", ", lanes)}");
			}
		}

		for (var i = 0; i < tasks.Count; i++)
		{
			var (row, x, top, bottom) = places[i];
			CheckQuote(row, x, top, bottom, ValueOf(tasks[i], "quote"), i, problems);
			var under = row.Panels.Where(p => p.Name != "stm-journey-quote-card" && p.Left < x && p.Right > x).OrderBy(p => p.Top).ToList();
			var floor = row.Curves.SelectMany(c => c).SelectMany(p => new[] { p.Y1, p.Y2 }).Concat(row.Faces.Select(f => f.Box.Bottom)).Append(bottom).Max();
			if (under.Exists(p => p.Top <= floor || Math.Abs(((p.Left + p.Right) / 2) - x) > Slack))
			{
				problems.Add($"Task {i} has a fix or a cell that is not under the curve and its name");
			}

			var fixes = under.Where(p => p.Name == "stm-journey-fix-card").Select(p => WordsIn(row, p)).ToList();
			if (!fixes.SequenceEqual(ValueOf(tasks[i], "fix") is { } fix ? ["Fix" + Solid(fix)] : []))
			{
				problems.Add($"Task {i} has the fixes {string.Join(", ", fixes)}");
			}

			// A cell without a text has the drawing of an empty one.
			var drawn = under.Where(p => p.Name != "stm-journey-fix-card").Select(p => p.Name == "stm-journey-cell-empty" ? WordsIn(row, p) + "(empty)" : WordsIn(row, p)).ToList();
			var expected = lanes.Select(l => cells[i].Exists(c => c.Name == l) ? Solid(cells[i].Last(c => c.Name == l).Text) : "(empty)").ToList();
			if (!drawn.SequenceEqual(expected))
			{
				problems.Add($"Task {i} has the cells {string.Join(", ", drawn)} and not {string.Join(", ", expected)}");
			}
		}

		if (Rows.Sum(r => r.Panels.Count) != tasks.Count * lanes.Count + tasks.Sum(t => (ValueOf(t, "quote") is null ? 0 : 1) + (ValueOf(t, "fix") is null ? 0 : 1)))
		{
			problems.Add("A card or a cell belongs to no task");
		}

		CheckNotes(document, places, problems);
	}

	private static string WordsIn(Row row, Box box) =>
		string.Concat(row.Texts.Where(t => box.Meets(t.Box)).OrderBy(t => t.Box.Top).Select(t => Solid(string.Concat(t.Lines))));

	/// <summary>A quote is a card over or under its task's point, with a line from it to the point or to the score beside that.</summary>
	private static void CheckQuote(Row row, double x, double top, double bottom, string? quote, int task, List<string> problems)
	{
		var stems = row.Stems.Where(s => Math.Abs(s.Left - x) < Slack).ToList();
		if (stems.Count != (quote is null ? 0 : 1))
		{
			problems.Add($"Task {task} has {stems.Count} lines to a quote");
			return;
		}

		if (quote is null)
		{
			return;
		}

		var stem = stems[0];
		var above = stem.Bottom <= top;
		var end = above ? stem.Top : stem.Bottom;
		var card = row.Panels.Find(p => p.Name == "stm-journey-quote-card" && p.Left < x && p.Right > x && Math.Abs((above ? p.Bottom : p.Top) - end) < Slack);
		if (card is null || WordsIn(row, card) != Solid($"“{quote.Replace("<br>", "", StringComparison.Ordinal)}”"))
		{
			problems.Add($"Task {task} has the quote {(card is null ? "nowhere" : WordsIn(row, card))} and not {quote}");
		}

		// The number of a score that stands out is between the face and the line.
		var gap = above ? top - stem.Bottom : stem.Top - bottom;
		if (gap < 0 || gap > 20 || stem.Bottom - stem.Top < 5)
		{
			problems.Add($"The line from {stem} to the point of task {task} leaves {gap}");
		}
	}

	/// <summary>The numbers follow the source, and each stands under its task's name or in the band where its section starts.</summary>
	private void CheckNotes(JourneyDocument document, List<(Row Row, double X, double Top, double Bottom)> places, List<string> problems)
	{
		var (number, task) = (0, 0);
		foreach (var statement in document.Statements)
		{
			var isTask = statement is JourneyTask;
			for (var i = statement.Annotations.Count(a => a.Word == "note" && !a.Ignored); i > 0; i--)
			{
				number++;
				var name = number.ToString(CultureInfo.InvariantCulture);
				var marks = Rows.SelectMany(r => r.Notes.Where(n => n.Name == name).Select(n => (Row: r, Box: n, X: (n.Left + n.Right) / 2))).ToList();
				var isPlaced = marks.Count == 1 && (isTask
					? marks[0].Row == places[task].Row && marks[0].Box.Top > places[task].Bottom && places.Where(p => p.Row == marks[0].Row).MinBy(p => Math.Abs(p.X - marks[0].X)).X == places[task].X
					: marks[0].Row.Bands.Exists(b => b.Opens && b.Box.Holds(marks[0].Box) && b.Id == JourneyAnimation.SectionId(JourneyAnimation.Sections(document), ((JourneySection)statement).Name)));
				if (!isPlaced)
				{
					problems.Add($"The note {name} has {marks.Count} marks, which are not at its {(isTask ? "task" : "section")}");
				}
			}

			task += isTask ? 1 : 0;
		}

		if (Rows.Sum(r => r.Notes.Count) != number)
		{
			problems.Add($"{Rows.Sum(r => r.Notes.Count)} marks for {number} notes");
		}
	}

	private void CheckJoined(Row row, Face face, Face after, double score, double next, List<string> problems)
	{
		var other = Rows.Single(r => r.Faces.Contains(after));
		var from = row.Curves.SelectMany(c => c).SingleOrDefault(p => Near(p.X1, face.X) && Near(p.Y1, face.Y));
		var to = other.Curves.SelectMany(c => c).SingleOrDefault(p => Near(p.X2, after.X) && Near(p.Y2, after.Y));
		if (from is null || to is null)
		{
			problems.Add($"{face.Id} and {after.Id} are not joined");
			return;
		}

		if (row == other)
		{
			if (from != to)
			{
				problems.Add($"The curve from {face.Id} does not end at {after.Id}");
			}

			return;
		}

		// A cut stands at one score in both rows, between the scores of the two tasks.
		var (end, start) = (row.Curves[^1][^1].Y2 - row.HeightOf(score), other.Curves[0][0].Y1 - other.HeightOf(score));
		var whole = row.HeightOf(next) - row.HeightOf(score);
		if (Math.Abs(end - start) > 0.1 || end * whole < -0.1 || Math.Abs(end) > Math.Abs(whole) + 0.1)
		{
			problems.Add($"The curve leaves a row {end} from {score} and comes back {start} from it, on the way to {next}");
		}
	}

	private void Check(Row row, List<string> problems)
	{
		var boxes = row.Faces.ConvertAll(f => f.Box);
		boxes.AddRange(row.Marks.ConvertAll(m => m.Box));
		boxes.AddRange(row.Notes);
		CheckPanels(row, problems);
		var faces = boxes.Count;
		boxes.AddRange(row.Panels);
		for (var i = 0; i < boxes.Count; i++)
		{
			CheckCut(boxes[i], problems);
			for (var k = i + 1; k < boxes.Count; k++)
			{
				if (boxes[i].Meets(boxes[k]))
				{
					problems.Add($"{boxes[i]} is over {boxes[k]}");
				}
			}
		}

		foreach (var mark in row.Marks)
		{
			if (mark.Initials.Box.Left < mark.Box.Left || mark.Initials.Box.Right > mark.Box.Right)
			{
				problems.Add($"{mark.Initials} is wider than its mark");
			}
		}

		CheckTexts(row.Texts, boxes[..faces], problems);
		foreach (var text in row.Texts)
		{
			var band = row.Bands.Find(b => b.Box.Meets(text.Box));
			if (text.Name == "stm-journey-section" ? band is null || !band.Box.Holds(text.Box) : band is not null)
			{
				problems.Add($"{text} is not where the bands leave it");
			}

			if (text.Name == "stm-journey-section")
			{
				CheckContrast(text, SchemeColor.FromKhroma(band?.Box.Fill ?? _background.Hex), problems);
			}
			else
			{
				var panel = row.Panels.Find(p => p.Meets(text.Box));
				if (PanelOf(text.Name) is { } type ? panel is null || panel.Name != type || !panel.Holds(text.Box) : panel is not null)
				{
					problems.Add($"{text} is not in its card or is over {panel}");
				}

				CheckContrast(text, panel is null ? _background : SchemeColor.FromKhroma(panel.Fill), problems);
			}

			if (text.Name == "stm-journey-score")
			{
				// The area of the other mood is at the other side of the score 3.
				var mood = row.Faces.MinBy(f => Math.Abs(f.X - ((text.Box.Left + text.Box.Right) / 2)))!.Mood;
				_areas.Where(a => a.Mood * mood >= 0).ToList().ForEach(a => CheckContrast(text, a.Fill, problems));
			}

			foreach (var (name, line) in row.Lines.Where(l => text.Box.Meets(l.Line)))
			{
				problems.Add($"{text} is over {name} at {line}");
			}

			if (row.Curves.Any(c => c.Any(p => Enumerable.Range(0, 41).Any(i => text.Box.Holds(p.At(i / 40.0))))))
			{
				problems.Add($"{text} is over the curve");
			}
		}

		foreach (var piece in row.Curves.SelectMany(c => c))
		{
			var (low, high) = (Math.Min(piece.Y1, piece.Y2) - Slack, Math.Max(piece.Y1, piece.Y2) + Slack);
			if (Enumerable.Range(0, 41).Select(i => piece.At(i / 40.0).Y).Any(y => y < low || y > high))
			{
				problems.Add($"{piece} leaves the heights of its ends");
			}

			if (Math.Max(piece.X1, piece.X2) > Width || Math.Min(piece.X1, piece.X2) < 0)
			{
				problems.Add($"{piece} is cut at {Width}");
			}
		}
	}

	/// <summary>The class of the card or the cell that a text stands in, or <c>null</c> when it stands on the picture.</summary>
	private static string? PanelOf(string text) => text switch
	{
		"stm-journey-quote" => "stm-journey-quote-card",
		"stm-journey-fix" or "stm-journey-fix-heading" => "stm-journey-fix-card",
		"stm-journey-cell" => "stm-journey-cell-box",
		_ => null,
	};

	private static void CheckPanels(Row row, List<string> problems)
	{
		foreach (var panel in row.Panels)
		{
			problems.AddRange(row.Lines.Where(l => panel.Meets(l.Line)).Select(l => $"{panel} is over {l.Name} at {l.Line}"));
			problems.AddRange(row.Bands.Where(b => b.Box.Meets(panel)).Select(b => $"{panel} is over the band {b.Id}"));
			if (row.Curves.Exists(c => c.Exists(p => Enumerable.Range(0, 101).Any(i => panel.Holds(p.At(i / 100.0))))))
			{
				problems.Add($"{panel} is over the curve");
			}
		}

		foreach (var stem in row.Stems)
		{
			problems.AddRange(row.Faces.Where(f => f.Box.Meets(stem)).Select(f => $"{stem} is over {f.Box}"));
		}

		foreach (var note in row.Notes)
		{
			problems.AddRange(row.Lines.Where(l => note.Meets(l.Line)).Select(l => $"The mark {note} is over {l.Name} at {l.Line}"));
			problems.AddRange(row.Bands.Where(b => b.Box.Meets(note) && !b.Box.Holds(note)).Select(b => $"The mark {note} leaves its band"));
		}
	}

	private void CheckTexts(List<Text> texts, List<Box> boxes, List<string> problems)
	{
		for (var i = 0; i < texts.Count; i++)
		{
			CheckCut(texts[i].Box, problems);
			problems.AddRange(texts.Skip(i + 1).Where(t => t.Box.Meets(texts[i].Box)).Select(t => $"{texts[i]} is over {t}"));
			problems.AddRange(boxes.Where(b => b.Meets(texts[i].Box)).Select(b => $"{texts[i]} is over {b}"));
		}
	}

	private void CheckCut(Box box, List<string> problems)
	{
		if (box.Left < -Slack || box.Top < -Slack || box.Right > Width + Slack || box.Bottom > Height + Slack)
		{
			problems.Add($"{box} is cut at {Width} by {Height}");
		}
	}

	private static void CheckContrast(Text text, SchemeColor ground, List<string> problems)
	{
		if (SchemeColor.Contrast(SchemeColor.FromKhroma(text.Color), ground) < 4.5)
		{
			problems.Add($"{text} in {text.Color} on {ground.Hex} has too little contrast");
		}
	}

	private static bool Near(double a, double b) => Math.Abs(a - b) < 0.03;

	private static string Class(XElement element) => ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture);

	private static List<double> Numbers(string path) =>
		[.. path.Split(['M', 'L', 'C', 'A', 'Q', 'Z', ',', ' '], StringSplitOptions.RemoveEmptyEntries).Select(Parse)];

	public sealed class Row
	{
		internal Row(XElement element)
		{
			foreach (var part in element.Elements())
			{
				var type = Class(part);
				switch (type)
				{
					case "stm-journey-curve":
						var numbers = Numbers((string)part.Attribute("d")!);
						Curves.Add([.. Enumerable.Range(0, (numbers.Count - 2) / 6).Select(i => new Piece([.. numbers.Skip(i * 6).Take(8)]))]);
						break;
					case "stm-journey-step" or "stm-journey-border" or "stm-journey-drop" or "stm-journey-stem":
						var ends = Numbers((string)part.Attribute("d")!);
						Lines.Add((type, new Box(type, ends[0], ends[1], ends[2], ends[3], "")));
						break;
					case "stm-journey-quote-card" or "stm-journey-fix-card" or "stm-journey-cell-box" or "stm-journey-cell-empty":
						Panels.Add(BoxOf(type, part, 0.5));
						break;
					case "stm-mark":
						var number = part.Elements().Single(e => e.Name.LocalName == "text" && e.Value.Length > 0).Value;
						Notes.Add(BoxOf(number, part.Elements().First(e => e.Name.LocalName == "rect"), 0));
						break;
					case "stm-journey-band":
						var corners = Numbers((string)part.Attribute("d")!);
						Bands.Add(new Band(
							(string)part.Attribute("data-id")!,
							new Box(type, corners[27], corners[1], corners[9], corners[19], (string)part.Attribute("fill")!),
							corners[0] > corners[27],
							corners[2] < corners[9]));
						break;
					case "stm-journey-onward":
						IsOnward = true;
						break;
					case "stm-journey-point":
						Faces.Add(new Face(part));
						break;
					case "stm-journey-person":
						Marks.Add(new Mark(part));
						break;
					default:
						if (part.Name.LocalName == "text" && part.Value.Length > 0)
						{
							Texts.Add(new Text(part));
						}

						break;
				}
			}
		}

		public List<Text> Texts { get; } = [];

		public List<Face> Faces { get; } = [];

		public List<Mark> Marks { get; } = [];

		public List<Band> Bands { get; } = [];

		public List<List<Piece>> Curves { get; } = [];

		/// <summary>The lines of the scores, those between two sections and those from a face to its task, with their class.</summary>
		public List<(string Name, Box Line)> Lines { get; } = [];

		/// <summary>The lines from a point to its quote, which are in <see cref="Lines"/> too.</summary>
		public IEnumerable<Box> Stems => Lines.Where(l => l.Name == "stm-journey-stem").Select(l => l.Line);

		/// <summary>The cards of the quotes and the fixes and the cells of the lanes, by their class.</summary>
		public List<Box> Panels { get; } = [];

		/// <summary>The numbered marks, each by its number.</summary>
		public List<Box> Notes { get; } = [];

		public bool IsOnward { get; }

		public double Top => Bands.Select(b => b.Box.Top).Concat(Texts.Select(t => t.Box.Top)).Concat(Panels.Select(p => p.Top)).Min();

		public double Bottom => Marks.Select(m => m.Box.Bottom).Concat(Panels.Select(p => p.Bottom)).Concat(Notes.Select(n => n.Bottom)).Concat(Texts.Select(t => t.Box.Bottom)).Concat(Lines.Select(l => l.Line.Bottom)).Max();

		/// <summary>The box of a rect whose outline reaches <paramref name="outline"/> over its sides.</summary>
		private static Box BoxOf(string name, XElement rect, double outline)
		{
			var (left, top) = (Number(rect, "x") - outline, Number(rect, "y") - outline);
			return new Box(name, left, top, left + Number(rect, "width") + (2 * outline), top + Number(rect, "height") + (2 * outline), (string)rect.Attribute("fill")! is var fill && fill == "none" ? "" : fill);
		}

		/// <summary>The height of a score, by the numbers at the left.</summary>
		public double HeightOf(double score)
		{
			var axis = Texts.Where(t => t.Name == "stm-journey-axis").ToList();
			var (low, high) = (Parse(axis[0].Lines[0]), Parse(axis[^1].Lines[0]));
			return axis[0].Middle + ((axis[^1].Middle - axis[0].Middle) * ((score - low) / (high - low)));
		}
	}

	public sealed record Box(string Name, double Left, double Top, double Right, double Bottom, string Fill)
	{
		public bool Meets(Box other) =>
			Left < other.Right - Slack && other.Left < Right - Slack && Top < other.Bottom - Slack && other.Top < Bottom - Slack;

		public bool Holds(Box other) => Left <= other.Left && Right >= other.Right && Top <= other.Top && Bottom >= other.Bottom;

		public bool Holds((double X, double Y) point) => point.X > Left && point.X < Right && point.Y > Top && point.Y < Bottom;

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	/// <param name="Opens">Whether its left corners are round, as where a section starts.</param>
	/// <param name="Closes">Whether its right corners are round, as where a section ends.</param>
	public sealed record Band(string Id, Box Box, bool Opens, bool Closes);

	/// <summary>A cubic curve, by its eight numbers.</summary>
	public sealed class Piece(double[] numbers)
	{
		public double X1 => numbers[0];

		public double Y1 => numbers[1];

		public double X2 => numbers[6];

		public double Y2 => numbers[7];

		public (double X, double Y) At(double t)
		{
			var u = 1 - t;
			double Of(int first) => (u * u * u * numbers[first]) + (3 * u * u * t * numbers[first + 2]) + (3 * u * t * t * numbers[first + 4]) + (t * t * t * numbers[first + 6]);
			return (Of(0), Of(1));
		}

		public override string ToString() => string.Join(' ', numbers.Select(n => n.ToString(CultureInfo.InvariantCulture)));
	}

	public sealed class Face
	{
		internal Face(XElement element)
		{
			Id = (string)element.Attribute("data-id")!;
			var place = ((string)element.Attribute("transform")!)["translate(".Length..^1].Split(',');
			(X, Y) = (Parse(place[0]), Parse(place[1]));
			var circle = element.Elements().First();
			Radius = Number(circle, "r") + (Number(circle, "stroke-width") / 2);
			IsFull = (string)circle.Attribute("fill")! == (string)circle.Attribute("stroke")!;
			var mouth = Numbers((string)element.Elements().Single(e => e.Name.LocalName == "path").Attribute("d")!);
			Mood = Math.Sign(mouth[3] - mouth[1]);
		}

		public string Id { get; }

		public double X { get; }

		public double Y { get; }

		public double Radius { get; }

		public bool IsFull { get; }

		/// <summary>1 for a smile, -1 for a sad face and 0 for a straight mouth.</summary>
		public int Mood { get; }

		public Box Box => new(Id, X - Radius, Y - Radius, X + Radius, Y + Radius, "");
	}

	public sealed class Mark
	{
		internal Mark(XElement element)
		{
			Person = element.Elements().Single(e => e.Name.LocalName == "title").Value;
			var rect = element.Elements().Single(e => e.Name.LocalName == "rect");
			var (left, top) = (Number(rect, "x") - 0.5, Number(rect, "y") - 0.5);
			Box = new Box("mark of " + Person, left, top, left + Number(rect, "width") + 1, top + Number(rect, "height") + 1, (string)rect.Attribute("fill")!);
			// The attribute output writes an empty text for flutter_svg after a title.
			Initials = new Text(element.Elements().Single(e => e.Name.LocalName == "text" && e.Value.Length > 0));
		}

		public string Person { get; }

		public Box Box { get; }

		public Text Initials { get; }
	}

	public sealed class Text
	{
		internal Text(XElement element)
		{
			Name = Class(element);
			Color = (string)element.Attribute("fill")!;
			var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
			var parts = spans.Count > 0 ? spans : [element];
			var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
			var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
			var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
			foreach (var part in parts)
			{
				var metrics = TextMeasurer.Default.Measure(part.Value, font);
				var x = Number(part, "x") - ((string?)element.Attribute("text-anchor") switch { "middle" => metrics.Width / 2, "end" => metrics.Width, _ => 0 });
				var y = Number(part, "y");
				(left, top) = (Math.Min(left, x), Math.Min(top, y - metrics.Ascent));
				(right, bottom) = (Math.Max(right, x + metrics.Width), Math.Max(bottom, y + metrics.Descent));
			}

			Lines = [.. parts.Select(p => p.Value)];
			Box = new Box($"\"{string.Join('|', Lines)}\"", left, top, right, bottom, "");
		}

		public string Name { get; }

		public string Color { get; }

		public List<string> Lines { get; }

		public Box Box { get; }

		public double Middle => (Box.Top + Box.Bottom) / 2;

		public double Center => (Box.Left + Box.Right) / 2;

		public override string ToString() => Box.ToString();
	}
}

/// <summary>A look that draws user journeys in the enhanced layout, in the colours of another look.</summary>
public sealed class EnhancedJourneyLook(string name = "enhanced-journey", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedJourneyLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["journey"] };
}
