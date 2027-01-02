using CsCheck;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random figures with a main path: names that need quotes and names that do not, blocks with two names, roles and marks
/// of the source and the ones STM knows, hops with an event, a point, both or neither, each form of an edge, and a
/// table or none. Random figures with questions have the same blocks as their outcomes, random ones with tracks have them
/// at their stages, random ones with lanes have them as the spans of a clock of each form, random maps have them as their
/// groups and their parts, and random ones with chains have them inside each other.
/// </summary>
internal static class FigureGenerator
{
	private static readonly string[] Names =
	[
		"draft", "handed over", "changes-requested", "日本語", "x1", "any", "any time", "at the depot", "break", "join", "join table", "note", "flow",
		"fail safe", "refund due", "a, b", "x (y)", "[z]", "a -> b", "c->d", "e <-> f", "g: h", "i:", "j + k", "+ l", "m +", "n=o", "> p", "%% q", "path", "8:30", "beside x", "sent as post",
		"job 7", "shift 10 min", "9", "stuck in line", "c .. d", "day 2027-03-03",
	];

	private static readonly string[] TagNames = ["work", "decision", "stopped", "stock level", "a, b", "c = d", "any", "flow", "role"];

	private static readonly Gen<string?> Text = GenText.Line.OrNull();

	// A text before a colon ends at it, and a line of a path that starts with > is a hop.
	private static readonly Gen<string> Heading = GenText.Line.Select(text => GenText.Without(text, ":>"));

	private static readonly Gen<FigureText> Row =
		from heading in Heading.OrNull()
		from text in GenText.Line
		select new FigureText(heading, heading is null ? GenText.Without(text, ":>") : text);

	private static readonly Gen<DiagramTone> Tone = Gen.Int[0, 6].Select(tone => (DiagramTone)tone);

	private static readonly Gen<(int Roles, FigureDefinition[] Tags)> Tags =
		from names in Gen.OneOf(TagNames).HashSet[0, 5]
		from roles in Gen.Int[0, 5]
		from tones in Tone.Array[names.Count]
		from words in Text.Array[names.Count]
		let ordered = names.Order(StringComparer.Ordinal).ToArray()
		let count = Math.Min(roles, ordered.Length)
		select (count, ordered.Select((name, i) => i < count ? new FigureDefinition(name, tones[i], words[i]) : new FigureDefinition(name, null, words[i] ?? "x")).ToArray());

	private static readonly Gen<(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)> Block =
		Gen.Select(
			Gen.Int[0, 3],
			Gen.Int[0, 9],
			Gen.Int[0, 9].Array[0, 2],
			Text,
			Row.Array[0, 2],
			GenText.Line.Array[0, 1],
			Gen.Int[0, 5],
			(end, role, marks, sentence, rows, notes, code) => (end == 1, end == 2, role, marks, sentence, rows, notes, code == 0));

	private static readonly Gen<(int Form, int Kind, int[] Ends, bool Both, string?[] Texts)> Edge =
		Gen.Select(Gen.Int[0, 5], Gen.Int[0, 5], Gen.Int[0, 99].Array[4], Gen.Bool, Text.Array[4], (form, kind, ends, both, texts) => (form, kind, ends, both, texts));

	// A cell is refused when it holds a bar between spaces, and a backtick may start code that holds one.
	private static readonly Gen<string> Cell = GenText.Line.Select(text => GenText.Without(text, "|`"));

	/// <summary>A table of up to six columns with up to three rows, or none.</summary>
	private static readonly Gen<FigureTable?> Table =
		from columns in Gen.Int[1, 6]
		from rows in Gen.Int[0, 3]
		from cells in Cell.Array[columns * rows]
		from headings in Heading.Array[rows]
		from heading in Text
		select rows == 0 ? null : new FigureTable { Heading = heading, Rows = [.. headings.Select((text, row) => new FigureTableRow(text, [.. cells[(row * columns)..((row + 1) * columns)]]))] };

	public static Gen<FigureDocument> Document { get; } =
		from names in Gen.OneOf(Names).HashSet[2, 9]
		from cuts in Gen.Int[0, 9].Array[3]
		from tags in Tags
		from blocks in Block.Array[names.Count]
		from events in GenText.Line.Select(text => GenText.Without(text, ">()")).OrNull().Array[names.Count]
		from points in Gen.Int[0, 3].Array[names.Count]
		from edges in Edge.Array[0, 5]
		from frame in Text.Array[10]
		from lists in GenText.Line.Array[0, 2].Array[3]
		from notes in Row.Array[0, 3]
		from across in Gen.Bool
		from table in Table
		select Build([.. names.Order(StringComparer.Ordinal)], cuts, tags, blocks, events, points, edges, frame, lists, notes, across, table);

	// The words of a question or an answer may hold anything but a double quote, which a write refuses beside an arrow or a colon.
	private static readonly Gen<string> Words = Gen.Select(GenText.Line, Gen.Int[0, 9], (text, form) => GenText.Without(text, "\"") + form switch
	{
		0 => " -> x",
		1 => ": y",
		2 => ":",
		3 => ", (a) [b]",
		_ => "",
	});

	private static readonly Gen<(string Text, (string Words, int Outcome, bool Both, string? Text)[] Answers)> Question =
		from text in Words
		from answers in Gen.Select(Words, Gen.Int[0, 99], Gen.Bool, Text, (words, outcome, both, note) => (words, outcome, both, note)).Array[1, 4]
		select (text, answers);

	/// <summary>Figures with questions over their outcomes.</summary>
	public static Gen<FigureDocument> Questions { get; } =
		from names in Gen.OneOf(Names).HashSet[1, 6]
		from tags in Tags
		from blocks in Block.Array[names.Count]
		from questions in Question.Array[1, 4]
		from frame in Text.Array[5]
		from notes in Row.Array[0, 2]
		from traced in Gen.Int[0, 30]
		select BuildQuestions([.. names.Order(StringComparer.Ordinal)], tags, blocks, questions, frame, notes, traced);

	private static FigureDocument BuildQuestions(
		string[] names,
		(int Roles, FigureDefinition[] Tags) tags,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		(string Text, (string Words, int Outcome, bool Both, string? Text)[] Answers)[] questions,
		string?[] frame,
		FigureText[] notes,
		int traced)
	{
		var outcomes = names.Select((name, i) => Make(name, blocks[i], tags)).ToList();
		if (outcomes.Count > 2)
		{
			outcomes[0].Names.AddRange(outcomes[1].Names);
			outcomes.RemoveAt(1);
		}

		var document = new FigureDocument
		{
			FigureTitle = frame[0],
			Subtitle = frame[1],
			Roles = [.. tags.Tags[..tags.Roles]],
			Marks = [.. tags.Tags[tags.Roles..]],
			Notes = [.. notes],
			Outcomes = new FigureOutcomes { Heading = frame[2], Blocks = outcomes },
			Questions = new FigureQuestions { Heading = frame[3] },
		};
		var words = new List<string>();
		foreach (var (text, answers) in questions)
		{
			var question = new FigureQuestion(text);
			foreach (var answer in answers.DistinctBy(answer => answer.Words))
			{
				var outcome = outcomes[answer.Outcome % outcomes.Count].Names.ConvertAll(name => name.Text);
				question.Answers.Add(new FigureAnswer(answer.Words, new FigureEnd(FigureEndKind.Block, answer.Both ? outcome : [outcome[^1]]), answer.Text));
				words.Add(answer.Words);
			}

			document.Questions.Questions.Add(question);
		}

		// A trace names words that one answer alone has.
		if (traced < words.Count && words.Count(other => other == words[traced]) == 1)
		{
			document.Trace = new FigureTrace(words[traced], frame[4]);
		}

		return document;
	}

	/// <summary>Figures of one chain or two, with up to eight blocks in both and up to five edges.</summary>
	public static Gen<FigureDocument> Nests { get; } =
		from names in Gen.OneOf(Names).HashSet[4, 20]
		from tags in Tags
		from blocks in Block.Array[names.Count]
		from shared in Gen.Int[0, 8]
		from picks in Gen.Int[0, 99].Array[names.Count * 2]
		from texts in Text.Array[4]
		from edges in Edge.Array[0, 5]
		select BuildNests([.. names.Order(StringComparer.Ordinal)], tags, blocks, shared, picks, texts, edges);

	private static FigureDocument BuildNests(
		string[] names,
		(int Roles, FigureDefinition[] Tags) tags,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		int shared,
		int[] picks,
		string?[] texts,
		(int Form, int Kind, int[] Ends, bool Both, string?[] Texts)[] edges)
	{
		var made = names.Select((name, i) => Make(name, blocks[i], tags)).ToList();
		for (var i = 0; i < made.Count; i++)
		{
			made[i].Outlives = picks[i] % 3 == 0;
		}

		var document = new FigureDocument { FigureTitle = texts[0], Subtitle = texts[1], Roles = [.. tags.Tags[..tags.Roles]], Marks = [.. tags.Tags[tags.Roles..]] };

		// The last blocks are in both chains, each under one of a chain's own. An order that puts them in the order of their
		// names keeps every block whole, because a block holds shared ones that follow each other.
		shared = Math.Min(shared, names.Length - 2);
		var own = names.Length - shared;
		var half = own / 2;
		for (var chain = 0; chain < (shared == 0 && picks[0] % 2 == 0 ? 1 : 2); chain++)
		{
			var nest = new FigureNest { Heading = texts[2 + chain] };
			var inChain = new List<(FigureNested Nested, int Depth)>();
			for (var i = chain == 0 ? 0 : half; i < (chain == 0 ? half : own); i++)
			{
				var nested = new FigureNested(made[i], 0, 0);
				var pick = picks[i] % (inChain.Count + 1);
				var (holder, depth) = pick == inChain.Count || inChain[pick].Depth > 3 ? (null, 0) : (inChain[pick].Nested.Held, inChain[pick].Depth);
				(holder ?? nest.Blocks).Add(nested);
				inChain.Add((nested, depth + 1));
			}

			// A step to a later block of a walk through the chain, and never back, so that what a block holds follows.
			var walk = new List<FigureNested>();
			void Walk(List<FigureNested> blocks)
			{
				foreach (var nested in blocks)
				{
					walk.Add(nested);
					Walk(nested.Held);
				}
			}

			Walk(nest.Blocks);
			var at = 0;
			for (var i = own; i < names.Length; i++)
			{
				at = Math.Min(walk.Count - 1, at + (picks[names.Length + i] % 3));
				walk[at].Held.Add(new FigureNested(made[i], 0, 0));
			}

			document.Nests.Add(nest);
		}

		// An edge whose ends are one block, or one in the other, is left out, and so is one to a block that no chain has.
		var (holders, placed) = (FigureChains.Holders(document.Nests), FigureChains.Blocks(document.Nests));
		document.Kinds.Add(new FigureDefinition("refund", DiagramTone.Other, texts[3]));
		foreach (var edge in edges)
		{
			var (from, to) = (placed[edge.Ends[0] % placed.Count], placed[edge.Ends[1] % placed.Count]);
			if (from != to && !FigureChains.Around(holders, from).Contains(to) && !FigureChains.Around(holders, to).Contains(from))
			{
				static FigureStop Stop(FigureBlock block, bool both = false) => new([new FigureEnd(FigureEndKind.Block, [block.Names[0].Text])], both);
				document.Nests[edge.Form % document.Nests.Count].Edges.Add(new FigureChain
				{
					Kind = edge.Kind switch { 0 => "fail", 1 => "refund", 2 => "act", _ => null },
					Text = edge.Texts[0],
					Stops = [Stop(from), Stop(to, edge.Both)],
				});
			}
		}

		return document;
	}

	/// <summary>Figures of two to six tracks. Each has some of the stages, which stand in groups or in none.</summary>
	public static Gen<FigureDocument> Tracks { get; } =
		from names in Gen.OneOf(Names).HashSet[8, 20]
		from tags in Tags
		from counts in Gen.Int[2, 6].Select(Gen.Int[0, 4], Gen.Int[0, 3])
		from blocks in Block.Array[counts.Item1 * 8]
		from picks in Gen.Int[0, 9].Array[counts.Item1 * 8]
		from edges in Edge.Array[0, 8]
		from texts in Text.Array[24]
		from cells in Cell.Array[counts.Item1 * 3]
		from headings in Heading.Array[3]
		select BuildTracks([.. names.Order(StringComparer.Ordinal)], tags, counts, blocks, picks, edges, texts, cells, headings);

	private static FigureDocument BuildTracks(
		string[] names,
		(int Roles, FigureDefinition[] Tags) tags,
		(int Tracks, int Cut, int Rows) counts,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		int[] picks,
		(int Form, int Kind, int[] Ends, bool Both, string?[] Texts)[] edges,
		string?[] texts,
		string[] cells,
		string[] headings)
	{
		// The first five names are stages, the next two groups, and the others the tracks' own names.
		var stages = names[..5].Select((name, i) => new FigureStage(new FigureName(name, picks[i] == 0), texts[i])).ToList();
		var document = new FigureDocument
		{
			FigureTitle = texts[5],
			Roles = [.. tags.Tags[..tags.Roles]],
			Kinds = [new FigureDefinition("refund", DiagramTone.Other, texts[6])],
			Marks = [.. tags.Tags[tags.Roles..]],
			Stages = new FigureStages { Heading = texts[7] },
			Table = counts.Rows == 0 ? null : new FigureTable
			{
				Heading = texts[8],
				Rows = [.. Enumerable.Range(0, counts.Rows).Select(row => new FigureTableRow(headings[row], [.. cells[(row * counts.Tracks)..((row + 1) * counts.Tracks)]]))],
			},
		};
		if (counts.Cut == 0)
		{
			document.Stages.Stages.AddRange(stages);
		}
		else
		{
			document.Stages.Stages.Add(new FigureStage(new FigureName(names[5]), texts[9]) { Stages = stages[..counts.Cut] });
			document.Stages.Stages.AddRange(picks[5] < 5 ? stages[counts.Cut..] : [new FigureStage(new FigureName(names[6]), texts[10]) { Stages = stages[counts.Cut..] }]);
		}

		for (var i = 0; i < counts.Tracks; i++)
		{
			var track = new FigureTrack(new FigureName("way " + i), texts[11 + i]);
			document.Tracks.Add(track);
			for (var j = 0; j < stages.Count; j++)
			{
				var (at, pick) = ((i * 8) + j, picks[(i * 8) + j]);
				if (pick < 3 && (j < stages.Count - 1 || track.Stations.Count > 0))
				{
					continue;
				}

				var block = Make("x", blocks[at], tags);
				block.Names[0] = pick == 9 ? new FigureName("own " + j, blocks[at].Code) : stages[j].Name;
				track.Stations.Add(new FigureStation(stages[j].Name.Text, block) { Beside = pick == 8 ? Make(names[7] + " b", blocks[(at + 1) % blocks.Length], tags) : null });
			}
		}

		foreach (var (edge, i) in edges.Select((edge, i) => (edge, i)))
		{
			var track = document.Tracks[i % document.Tracks.Count];
			var (from, to) = (edge.Ends[0] % track.Stations.Count, edge.Ends[1] % track.Stations.Count);
			FigureStop Stop(int station, bool own) => new([new FigureEnd(FigureEndKind.Block, [own ? track.Stations[station].Block.Names[0].Text : track.Stations[station].Stage])]);
			if (to != from + 1)
			{
				track.Edges.Add(new FigureChain { Kind = edge.Kind switch { 0 => "fail", 1 => "refund", 2 => "flow", _ => null }, Text = edge.Texts[0], Stops = [Stop(from, edge.Both), Stop(to, edge.Both)] });
			}
		}

		return document;
	}

	private static readonly Gen<(int Lane, int Pick, int Gap, int Length, int Name)> Time =
		Gen.Select(Gen.Int[0, 3], Gen.Int[0, 9], Gen.Int[0, 40], Gen.Int[1, 90], Gen.Int[0, 99], (lane, pick, gap, length, name) => (lane, pick, gap, length, name));

	/// <summary>Figures of one to four lanes on a clock of clock times, of dates or of numbers.</summary>
	public static Gen<FigureDocument> Lanes { get; } =
		from names in Gen.OneOf(Names).HashSet[6, 14]
		from tags in Tags
		from form in Gen.Int[0, 5]
		from times in Time.Array[1, 16]
		from blocks in Block.Array[16]
		from picks in Gen.Int[0, 9].Array[12]
		from texts in Text.Array[24]
		from notes in Row.Array[0, 3]
		select BuildLanes([.. names.Order(StringComparer.Ordinal)], tags, form, times, blocks, picks, texts, notes);

	private static FigureDocument BuildLanes(
		string[] names,
		(int Roles, FigureDefinition[] Tags) tags,
		int form,
		(int Lane, int Pick, int Gap, int Length, int Name)[] times,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		int[] picks,
		string?[] texts,
		FigureText[] notes)
	{
		// A step of time, which is small enough for a day of clock times and uneven enough for seconds and decimals.
		var (timeForm, unit, start, step) = form switch
		{
			0 => (FigureTimeForm.Clock, FigureTimeUnit.Minute, 3_600_000.0, 15_250.0),
			1 => (FigureTimeForm.Date, FigureTimeUnit.Minute, 1_804_032_000_000.0, 60_000.0),
			2 => (FigureTimeForm.Date, FigureTimeUnit.Minute, 1_804_113_000_000.0, 600_000.0),
			_ => (FigureTimeForm.Number, (FigureTimeUnit)(form - 3), 0.0, 15_500.0),
		};
		var document = new FigureDocument
		{
			FigureTitle = texts[0],
			Subtitle = texts[1],
			Roles = [.. tags.Tags[..tags.Roles]],
			Kinds = [new FigureDefinition("refund", DiagramTone.Other, texts[2])],
			Marks = [.. tags.Tags[tags.Roles..]],
		};
		FigureSpan Span(int i, double from, double? to, bool follows)
		{
			var block = Make(names[times[i].Name % names.Length], blocks[i % blocks.Length], tags);
			block.End = false;
			return new FigureSpan(block, from, to, follows);
		}

		// The spans of a row stand one after another, and each lane has one row or two.
		var last = start;
		for (var lane = 0; lane <= times.Max(time => time.Lane); lane++)
		{
			var made = new FigureLane(new FigureName(names[lane], picks[lane] == 0), texts[3 + lane]);
			document.Lanes.Add(made);
			var mine = Enumerable.Range(0, times.Length).Where(i => times[i].Lane == lane).ToList();
			var isNamed = picks[lane] % 2 == 0;
			var parts = isNamed && mine.Count > 1 ? new[] { mine[..(mine.Count / 2)], mine[(mine.Count / 2)..] } : [mine];
			foreach (var (part, number) in parts.Select((part, number) => (part, number)))
			{
				var row = new FigureLaneRow(isNamed ? new FigureName(names[number + 4]) : null, isNamed ? texts[7 + number] : null);
				var at = start;
				foreach (var i in part)
				{
					var follows = row.Spans.Count > 0 && times[i].Pick < 4;
					var from = at + (follows ? 0 : times[i].Gap * step);
					at = from + (times[i].Length * step);
					last = Math.Max(last, at);
					row.Spans.Add(Span(i, from, i == part[^1] && times[i].Pick == 9 ? null : at, follows));
				}

				if (row.Spans.Count > 0)
				{
					made.Rows.Add(row);
				}
			}

			// Most moments are where a span starts or ends, and the lane that one leads to may stand over this one or under it.
			var lanes = times.Max(time => time.Lane) + 1;
			for (var i = made.Rows.Count == 0 ? 0 : 1; i <= picks[lane + 4] % 4; i++)
			{
				var near = mine.Count == 0 ? null : made.Rows[^1].Spans[i % made.Rows[^1].Spans.Count];
				var when = near is null || i == 3 ? start + (picks[lane] * step) : picks[i] % 2 == 0 ? near.Start : near.End ?? near.Start;
				var to = picks[lane + i] % 3 > 0 && lanes > 1 ? names[(lane + 1 + (picks[i] % (lanes - 1))) % lanes] : null;
				made.Moments.Add(new FigureMoment(when, texts[9 + lane + i], picks[lane] switch { 1 => "fail", 2 => "refund", _ => null }, to));
			}

			made.Notes.AddRange(picks[lane] == 3 && texts[13] is { } note ? [note] : Array.Empty<string>());
		}

		last = Math.Max(last, start + (10 * step));
		if (timeForm == FigureTimeForm.Number)
		{
			// The reader takes the clock's unit from its end, which three decimals of it hold.
			last = Math.Ceiling(last / FigureTimes.Thousandth(unit)) * FigureTimes.Thousandth(unit);
		}

		// The reader refuses a tick that stands more than MostTicks times on its clock or its panel.
		static FigureDuration? Tick(double amount, FigureTimeUnit unit, double from, double to)
		{
			var tick = new FigureDuration(amount, unit);
			return (to - from) / tick.Milliseconds <= FigureReader.MostTicks ? tick : null;
		}

		document.Clock = new FigureClock(timeForm, unit, start, picks[8] == 0 ? null : last, picks[9] < 5 ? Tick(30.5, FigureTimeUnit.Minute, start, last) : null);
		if (picks[10] < 6)
		{
			document.Strip = new FigureStrip(new FigureName(names[5]), texts[14]) { Spans = [Span(0, start, start + (3 * step), false), Span(0, start + (3 * step), last, true)] };
			var first = new FigurePanel(start, start + (4 * step), null, texts[15]);
			var isNext = picks[10] == 0;
			var from = start + ((isNext ? 4 : 5) * step);
			var next = new FigurePanel(from, last, Tick(1, FigureTimeUnit.Hour, from, last), texts[16], isNext ? null : texts[17]);
			document.Panels = new FigurePanels { Heading = texts[18], Panels = [first, next] };
		}

		if (picks[11] < 6)
		{
			document.Counts.Add(new FigureCount(new FigureName(names[3]), texts[19], names[0], picks[11] == 0 ? null : picks[11]));
		}

		foreach (var (note, i) in notes.Select((note, i) => (note, i)))
		{
			var lane = document.Lanes[i % document.Lanes.Count];
			var once = lane.Rows.SelectMany(row => row.Spans).GroupBy(span => span.Name).FirstOrDefault(group => group.Count() == 1)?.Key;
			document.Callouts.Add(new FigureCallout(lane.Name.Text, once is null ? start + (i * step) : null, once, note));
		}

		return document;
	}

	/// <summary>Maps of one to eight groups and parts, with groups in groups, with <c>below</c> and with one to three routes.</summary>
	public static Gen<FigureDocument> Map { get; } =
		from names in Gen.OneOf([.. Names, "up below down"]).HashSet[2, 16]
		from tags in Tags
		from blocks in Block.Array[names.Count]
		from depths in Gen.Int[0, 3].Array[names.Count]
		from picks in Gen.Int[0, 9].Array[names.Count]
		from routes in Gen.Select(Gen.Int[0, 99].Array[2, 4], Text).Array[1, 5].Array[1, 3]
		from texts in Text.Array[8]
		from notes in Row.Array[0, 2]
		select BuildMap([.. names.Order(StringComparer.Ordinal)], tags, blocks, depths, picks, routes, texts, notes);

	private static FigureDocument BuildMap(
		string[] names,
		(int Roles, FigureDefinition[] Tags) tags,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		int[] depths,
		int[] picks,
		(int[] Stops, string? Text)[][] routes,
		string?[] texts,
		FigureText[] notes)
	{
		var map = new FigureMap { Heading = texts[0] };
		var document = new FigureDocument
		{
			FigureTitle = texts[1],
			Subtitle = texts[2],
			Roles = [.. tags.Tags[..tags.Roles]],
			Marks = [.. tags.Tags[tags.Roles..]],
			Notes = [.. notes],
			Map = map,
		};

		// Each stands in the last one of the depth over its own, and the last name stands in none, so two parts are in the map.
		var open = new List<FigureMapPart>();
		for (var i = 0; i < names.Length; i++)
		{
			var made = Make(names[i], blocks[i], tags);
			var part = new FigureMapPart(made);
			var depth = i == names.Length - 1 ? 0 : Math.Min(depths[i], open.Count);
			open.RemoveRange(depth, open.Count - depth);
			(depth == 0 ? map.Parts : open[^1].Parts).Add(part);
			if (depth == 0 && picks[i] < 4 && map.Parts.Count > 1)
			{
				part.Below = map.Parts[picks[i] % (map.Parts.Count - 1)].Block.Names[0].Text;
			}

			open.Add(part);
		}

		var ends = new List<FigureMapPart>();
		void AddEnds(List<FigureMapPart> parts)
		{
			foreach (var part in parts)
			{
				if (part.IsGroup)
				{
					AddEnds(part.Parts);
					continue;
				}

				part.Block.Shape = part.Block.End ? FigureShape.Card : (FigureShape)(ends.Count % 3);
				ends.Add(part);
			}
		}

		AddEnds(map.Parts);
		for (var i = 0; i < routes.Length; i++)
		{
			var route = new FigureMapRoute("way " + i, texts[3 + i], 0, 0);
			document.Routes.Add(route);
			foreach (var (stops, text) in routes[i])
			{
				// A step goes to another part, so one that would stay goes to the next.
				var at = stops[0] % ends.Count;
				var step = new List<FigureEnd> { End(at) };
				foreach (var stop in stops[1..])
				{
					at = stop % ends.Count == at ? (at + 1) % ends.Count : stop % ends.Count;
					step.Add(End(at));
				}

				route.Steps.Add(new FigureMapStep(step, text, 0, 0));
			}
		}

		return document;

		FigureEnd End(int part) => new(FigureEndKind.Block, [ends[part].Block.Names[0].Text]);
	}

	private static FigureDocument Build(
		string[] names,
		int[] cuts,
		(int Roles, FigureDefinition[] Tags) tags,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code)[] blocks,
		string?[] events,
		int[] points,
		(int Form, int Kind, int[] Ends, bool Both, string?[] Texts)[] edges,
		string?[] frame,
		string[][] lists,
		FigureText[] notes,
		bool across,
		FigureTable? table)
	{
		var document = new FigureDocument
		{
			Title = frame[0],
			FigureTitle = frame[1],
			Subtitle = frame[2],
			Direction = across ? FigureDirection.Right : FigureDirection.Down,
			PointWords = frame[3] is { } words ? new FigureDefinition("point", null, words) : null,
			Roles = [.. tags.Tags[..tags.Roles], .. frame[4] is { } end ? [new FigureDefinition("end", null, end)] : Array.Empty<FigureDefinition>()],
			Kinds = [new FigureDefinition("refund", DiagramTone.Other, frame[5]), .. across ? [new FigureDefinition("act", DiagramTone.Good)] : Array.Empty<FigureDefinition>()],
			Marks = [.. tags.Tags[tags.Roles..]],
			Sources = [.. lists[0]],
			LeftOut = [.. lists[1]],
			Notes = [.. notes],
			Path = new FigurePath { Heading = frame[6] },
			Table = table,
		};

		// The first name is the path's, and the cuts share out the others.
		var made = names.Select((name, i) => Make(name, blocks[i], tags)).ToList();
		if (made.Count > 3 && cuts[0] < 4)
		{
			made[^2].Names.AddRange(made[^1].Names);
			made.RemoveAt(made.Count - 1);
		}

		var pointNames = new List<string>();
		for (var i = 0; i < made.Count; i++)
		{
			var part = i == 0 ? 0 : cuts[i % 3] % 4;
			if (part == 0)
			{
				if (document.Path.Blocks.Count > 0)
				{
					var point = points[i] == 0 ? names[i] : null;
					document.Path.Hops.Add(new FigureHop(events[i], point));
					pointNames.AddRange(point is null ? [] : [point]);
				}

				document.Path.Blocks.Add(made[i]);
			}
			else if (part == 1)
			{
				(document.Row ??= new FigureRow { Heading = frame[7], Notes = [.. lists[2]] }).Blocks.Add(made[i]);
			}
			else if (part == 2)
			{
				(document.Left ??= new FigureSide { Heading = frame[8] }).Blocks.Add(made[i]);
			}
			else
			{
				(document.Right ??= new FigureSide { Heading = frame[9] }).Blocks.Add(made[i]);
			}
		}

		foreach (var edge in edges)
		{
			var side = edge.Both ? document.Left ??= new FigureSide() : document.Right ??= new FigureSide();
			side.Edges.Add(Make(edge, made, pointNames));
		}

		return document;
	}

	private static FigureBlock Make(
		string name,
		(bool End, bool Wait, int Role, int[] Marks, string? Sentence, FigureText[] Rows, string[] Notes, bool Code) block,
		(int Roles, FigureDefinition[] Tags) tags)
	{
		var marks = tags.Tags[tags.Roles..];
		return new FigureBlock
		{
			Names = [new FigureName(name, block.Code)],
			End = block.End,
			Wait = block.Wait,
			Role = block.Role < tags.Roles ? tags.Tags[block.Role].Name : null,
			Marks = [.. block.Marks.Where(mark => mark < marks.Length).Distinct().Select(mark => marks[mark].Name)],
			Sentence = block.Sentence,
			Rows = [.. block.Rows],
			Notes = [.. block.Notes],
		};
	}

	private static FigureEdge Make((int Form, int Kind, int[] Ends, bool Both, string?[] Texts) edge, List<FigureBlock> blocks, List<string> points)
	{
		var kind = edge.Kind switch { 0 => "fail", 1 => "refund", 2 => "flow", _ => null };
		FigureEnd End(int i)
		{
			if (edge.Ends[i] % 5 == 0 && points.Count > 0)
			{
				return new FigureEnd(FigureEndKind.Point, [points[edge.Ends[i] % points.Count]]);
			}

			var names = blocks[edge.Ends[i] % blocks.Count].Names.ConvertAll(name => name.Text);
			return new FigureEnd(FigureEndKind.Block, edge.Ends[i] % 2 == 0 ? names : [names[^1]]);
		}

		FigureStop Stop(bool both, params FigureEnd[] ends) => new([.. ends], both);
		if (edge.Form == 5)
		{
			return new FigureJoin
			{
				Kind = kind,
				Text = edge.Texts[0],
				Target = End(0),
				Members = [new FigureBranch(End(1), edge.Texts[1]), new FigureBranch(End(2), edge.Texts[2])],
				Leaving = edge.Both ? [new FigureBranch(End(3), edge.Texts[3])] : [],
			};
		}

		return new FigureChain
		{
			Kind = kind,
			Text = edge.Texts[0],
			Stops = edge.Form switch
			{
				0 => [Stop(false, End(0)), Stop(edge.Both, End(1))],
				1 => [Stop(false, End(0), End(1)), Stop(false, End(2))],
				2 => [Stop(false, End(0)), Stop(false, End(1), End(2))],
				3 => [Stop(false, End(0)), Stop(false, End(1)), Stop(edge.Both, End(2))],
				_ => [Stop(false, new FigureEnd(FigureEndKind.Any, [])), Stop(false, End(0))],
			},
		};
	}
}
