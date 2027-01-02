using CsCheck;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random figures with a main path: names that need quotes and names that do not, blocks with two names, roles and marks
/// of the source and the ones STM knows, hops with an event, a point, both or neither, and each form of an edge. Random
/// figures with questions have the same blocks as their outcomes.
/// </summary>
internal static class FigureGenerator
{
	private static readonly string[] Names =
	[
		"draft", "handed over", "changes-requested", "日本語", "x1", "any", "any time", "at the depot", "break", "join", "join table", "note", "flow",
		"fail safe", "refund due", "a, b", "x (y)", "[z]", "a -> b", "c->d", "e <-> f", "g: h", "i:", "j + k", "+ l", "m +", "n=o", "> p", "%% q", "path", "8:30",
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
		select Build([.. names.Order(StringComparer.Ordinal)], cuts, tags, blocks, events, points, edges, frame, lists, notes, across);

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
		bool across)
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
