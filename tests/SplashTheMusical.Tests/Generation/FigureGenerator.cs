using CsCheck;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random figures with a main path: names that need quotes and names that do not, blocks with two names, roles and marks
/// of the source and the ones STM knows, hops with an event, a point, both or neither, each form of an edge, and a table or none. Random
/// figures with questions have the same blocks as their outcomes, random ones with tracks have them at their stages, and
/// random maps have them as their groups and their parts.
/// </summary>
internal static class FigureGenerator
{
	private static readonly string[] Names =
	[
		"draft", "handed over", "changes-requested", "日本語", "x1", "any", "any time", "at the depot", "break", "join", "join table", "note", "flow",
		"fail safe", "refund due", "a, b", "x (y)", "[z]", "a -> b", "c->d", "e <-> f", "g: h", "i:", "j + k", "+ l", "m +", "n=o", "> p", "%% q", "path", "8:30", "beside x", "sent as post",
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
			var made = Make(names[i], blocks[i] with { Rows = [] }, tags);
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
