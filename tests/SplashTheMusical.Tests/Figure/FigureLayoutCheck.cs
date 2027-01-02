using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// What is wrong with a figure's finished layout, for every arrangement: a text over another text, a line through a block
/// or a text, two lines that run along each other or meet with no gap, and a part off the canvas. Each problem names both
/// parts. The rules between the rows of tracks and of a table are held to the texts and the blocks alone, because every line crosses them.
/// Of a block around others its words are held, in a box that nothing it holds enters. <see cref="FigureNestTests"/> holds its border.
/// Of an edge of a nesting, the borders that its line crosses and the blocks that it starts and ends at are held too.
/// </summary>
internal static class FigureLayoutCheck
{
	private const double Slack = 0.01;

	private const string NotDrawn = " is not drawn";
	private const string NoText = " has no text";

	/// <summary>The least distance between two lines that run side by side.</summary>
	private const double LeastApart = 1 - Slack;

	/// <summary>The least distance between a line and a border that it runs along.</summary>
	private const double LeastBeside = 6;

	/// <summary>Whether the problem is an edge of a nesting that is left out, or its text, which a render may do with a warning.</summary>
	public static bool IsLeftOut(string problem) => problem.EndsWith(NotDrawn, StringComparison.Ordinal) || problem.EndsWith(NoText, StringComparison.Ordinal);

	/// <summary>
	/// The problems of the picture, and of the frame around it: a text of the frame over another one or over a part of the
	/// picture, the panel of the notes over a part of the picture, or either off the canvas.
	/// </summary>
	public static List<string> Problems(FigureLayout layout)
	{
		var (blocks, pictureTexts, lines) = layout.Questions is { } questions
			? (Blocks(questions), Texts(questions), Lines(questions))
			: (Blocks(layout.Places), Texts(layout.Places), Lines(layout.Places));
		var problems = Problems(blocks, pictureTexts, lines, layout.Places.Rules, layout.Places.Width, layout.Places.Height);
		problems.AddRange(LaneProblems(layout.Places));
		problems.AddRange(GroupProblems(layout.Places));
		problems.AddRange(NestProblems(layout.Document, layout.Places));
		FigureBox OnCanvas(FigureBox box) => new(box.X + layout.Left, box.Y + layout.Top, box.Width, box.Height);
		var parts = blocks.Select(block => (block.Name, Box: OnCanvas(block.Box)))
			.Concat(pictureTexts.Select(text => (text.Name, Box: OnCanvas(text.Box))))
			.Concat(lines.Select(line => (line.Name, Box: OnCanvas(line.Box))))
			.Concat((layout.Places.Map?.Groups ?? []).Select(group => (Name: $"the group '{group.Group.Block.Display}'", Box: OnCanvas(group.Block.Box))))
			.Append((Name: "the band", Box: OnCanvas(layout.Band)))
			.ToList();
		var texts = layout.Frame.TextBoxes().Select(text => (Name: $"the frame's text '{text.Text}'", Box: new FigureBox(text.X, text.Y, text.Width, text.Height))).ToList();
		for (var i = 0; i < texts.Count; i++)
		{
			for (var j = i + 1; j < texts.Count; j++)
			{
				if (Overlap(texts[i].Box, texts[j].Box))
				{
					problems.Add($"{texts[i].Name} covers {texts[j].Name}");
				}
			}
		}

		if (layout.Panel is { } panel)
		{
			texts.Add(("the panel of the notes", OnCanvas(panel)));
		}

		foreach (var text in texts)
		{
			if (text.Box.X < -Slack || text.Box.Y < -Slack || text.Box.Right > layout.Width + Slack || text.Box.Bottom > layout.Height + Slack)
			{
				problems.Add($"{text.Name} is off the canvas");
			}

			foreach (var part in parts)
			{
				if (Overlap(text.Box, part.Box))
				{
					problems.Add($"{text.Name} covers {part.Name}");
				}
			}
		}

		foreach (var part in parts)
		{
			if (part.Box.X < -Slack || part.Box.Y < -Slack || part.Box.Right > layout.Width + Slack || part.Box.Bottom > layout.Height + Slack)
			{
				problems.Add($"{part.Name} is off the frame's canvas");
			}
		}

		return problems;
	}

	public static List<string> Problems(FigurePlaces places)
	{
		var problems = Problems(Blocks(places), Texts(places), Lines(places), places.Rules, places.Width, places.Height);
		problems.AddRange(LaneProblems(places));
		problems.AddRange(GroupProblems(places));
		return problems;
	}

	/// <summary>What is wrong inside a bar, where a text has to keep to it and off the hatch, and where a line of the clock meets a text.</summary>
	private static List<string> LaneProblems(FigurePlaces places)
	{
		var problems = new List<string>();
		if (places.Lanes is not { } lanes)
		{
			return problems;
		}

		foreach (var bar in lanes.Bars)
		{
			var held = InBar(bar).ToList();
			for (var i = 0; i < held.Count; i++)
			{
				var (name, box) = held[i];
				var end = bar.Span.Block.Wait ? bar.HatchFrom : bar.Span.End is null ? bar.Box.Right - ClockBar.ToothDepth : bar.Box.Right;
				if (box.X < bar.Box.X || box.Right > end || box.Y < bar.Box.Y || box.Bottom > bar.Box.Bottom)
				{
					problems.Add($"{name} leaves the room in the bar '{bar.Span.Name}'");
				}

				problems.AddRange(held.Skip(i + 1).Where(other => Overlap(box, other.Box)).Select(other => $"{name} covers {other.Name}"));
			}
		}

		foreach (var number in lanes.Numbers.Where(number => number.IsInBar))
		{
			var bar = Single(lanes.Bars, bar => Overlap(bar.Box, number.Box));
			problems.AddRange(InBar(bar).Where(text => Overlap(text.Box, number.Box)).Select(text => $"{text.Name} covers the number {number.Number}"));
			if (number.Box.X < bar.Box.X || number.Box.Right > bar.Box.Right || number.Box.Y < bar.Box.Y || number.Box.Bottom > bar.Box.Bottom)
			{
				problems.Add($"the number {number.Number} leaves the bar '{bar.Span.Name}'");
			}
		}

		var texts = Texts(places).Concat(Blocks(places).Where(block => block.Name.StartsWith("the number", StringComparison.Ordinal)).Select(block => (block.Name, block.Box))).ToList();
		foreach (var piece in lanes.Grid.SelectMany(line => line.Pieces()))
		{
			var box = new FigureBox(piece[0].X, piece[0].Y, 0, piece[1].Y - piece[0].Y);
			problems.AddRange(texts.Where(text => Overlap(text.Item2, box)).Select(text => $"{text.Item1} covers a line of the clock"));
		}

		return problems;
	}

	/// <summary>The sign, the marks and the texts of a span by whether they stand in its bar.</summary>
	private static IEnumerable<(string Name, FigureBox Box)> InBar(FigureLaneBar bar, bool isInside = true)
	{
		if (bar.HoldsName == isInside && bar.Sign is { } sign)
		{
			yield return ($"the sign of '{bar.Span.Name}'", sign);
		}

		foreach (var mark in bar.Marks.Where(_ => bar.HoldsName == isInside))
		{
			yield return ($"the mark '{mark.Name}' of '{bar.Span.Name}'", mark.Box);
		}

		foreach (var label in bar.Labels.Where(label => (label.Text.Kind == FigureTextKind.Span ? bar.HoldsName : bar.HoldsWords) == isInside))
		{
			yield return ($"the text '{Text(label.Text)}'", label.Box);
		}
	}

	/// <summary>The problems of blocks inside blocks, and of the edges between them.</summary>
	public static List<string> Problems(FigureDocument document, FigurePlaces places) => [.. Problems(places), .. NestProblems(document, places)];

	/// <summary>
	/// What is wrong with the edges of a nesting: one that is not drawn or has no text, a line that does not go from the
	/// border of its first block to that of its second one, that crosses the border of a frame which does not hold one of
	/// the two alone, that runs along a border, or that is in a frame which holds neither, and a text on a border.
	/// </summary>
	private static List<string> NestProblems(FigureDocument document, FigurePlaces places)
	{
		var problems = new List<string>();
		if (places.Nest is not { } nest)
		{
			return problems;
		}

		var holders = FigureChains.Holders(document.Nests);
		var blocks = FigureChains.Blocks(document.Nests).SelectMany(block => block.Names.Select(name => (name.Text, Block: block))).ToDictionary(item => item.Text, item => item.Block, StringComparer.Ordinal);
		var boxes = nest.Cards.Concat(nest.Shared).Select(card => (card.Card.Block, card.Box, Opening: FigureNestOpening.None)).Concat(nest.Frames.Select(frame => (frame.Block, frame.Box, frame.Opening))).ToDictionary(item => item.Block);
		foreach (var edge in document.Nests.SelectMany(chain => chain.Edges))
		{
			var name = $"the line of '{Name(edge)}'";
			if (places.Routes.Find(route => ReferenceEquals(route.Edge, edge)) is not { } route)
			{
				problems.Add($"{name}{NotDrawn}");
				continue;
			}

			if ((edge.Text is null) != (route.Chips.Count == 0))
			{
				problems.Add($"{name}{NoText}");
			}

			var (from, to) = (blocks[edge.Stops[0].Ends[0].Names[0]], blocks[edge.Stops[1].Ends[0].Names[0]]);
			var (aroundFrom, aroundTo) = (FigureChains.Around(holders, from), FigureChains.Around(holders, to));
			var points = route.Lines[0].Points;
			foreach (var (end, block) in new[] { (points[0], from), (points[^1], to) })
			{
				var (_, box, opening) = boxes[block];
				var isInside = end.X >= box.X && end.X <= box.Right && end.Y >= box.Y && end.Y <= box.Bottom;
				var isAtSide = (end.X == box.X && opening != FigureNestOpening.Left) || (end.X == box.Right && opening != FigureNestOpening.Right) || end.Y == box.Y || end.Y == box.Bottom;
				if (!isInside || !isAtSide)
				{
					problems.Add($"{name} does not end at the border of '{block.Display}'");
				}
			}

			foreach (var frame in nest.Frames)
			{
				var (box, held) = (frame.Box, (aroundFrom.Contains(frame.Block) ? 1 : 0) + (aroundTo.Contains(frame.Block) ? 1 : 0));
				var borders = new List<FigureBox> { new(box.X, box.Y, box.Width, 0), new(box.X, box.Bottom, box.Width, 0) };
				if (frame.Opening != FigureNestOpening.Left)
				{
					borders.Add(new FigureBox(box.X, box.Y, 0, box.Height));
				}

				if (frame.Opening != FigureNestOpening.Right)
				{
					borders.Add(new FigureBox(box.Right, box.Y, 0, box.Height));
				}

				for (var i = 1; i < points.Count; i++)
				{
					var line = new FigureBox(Math.Min(points[i - 1].X, points[i].X), Math.Min(points[i - 1].Y, points[i].Y), Math.Abs(points[i].X - points[i - 1].X), Math.Abs(points[i].Y - points[i - 1].Y));
					if (held == 0 && Overlap(line, box))
					{
						problems.Add($"{name} is in the frame of '{frame.Block.Display}', which holds neither of its blocks");
					}

					foreach (var border in borders)
					{
						var isAlong = (line.Width > 0) == (border.Width > 0);
						if (isAlong && Overlap(line, border, -LeastBeside))
						{
							problems.Add($"{name} runs along the border of '{frame.Block.Display}'");
						}
						else if (!isAlong && held != 1 && Overlap(line, border, -Slack) && !ReferenceEquals(frame.Block, from) && !ReferenceEquals(frame.Block, to))
						{
							problems.Add($"{name} crosses the border of '{frame.Block.Display}'");
						}
					}
				}

				problems.AddRange(route.Chips.Where(chip => borders.Exists(border => Overlap(chip.Box, border, -Slack))).Select(chip => $"the text '{Text(chip.Label.Text)}' covers the border of '{frame.Block.Display}'"));
			}
		}

		return problems;
	}

	/// <summary>
	/// What is wrong with the groups of a map: one over another that does not stand in it, a part or a group in the one it
	/// does not belong to or over the edge of its own, and one that covers the texts at the top of its group.
	/// </summary>
	private static List<string> GroupProblems(FigurePlaces places)
	{
		var problems = new List<string>();
		if (places.Map is not { } map)
		{
			return problems;
		}

		var all = map.Groups.Select(group => (group.Group.Block, group.Block.Box)).Concat(map.Parts.Select(part => (part.Card.Block, part.Box))).ToList();
		foreach (var group in map.Groups)
		{
			var held = new HashSet<FigureBlock>();
			void Hold(FigureMapPart part)
			{
				foreach (var inner in part.Parts)
				{
					held.Add(inner.Block);
					Hold(inner);
				}
			}

			Hold(group.Group);
			var (name, box) = ($"the group '{group.Group.Block.Display}'", group.Block.Box);
			var texts = group.Block.Card.Labels.Count == 0 ? 0 : group.Block.Card.Labels.Max(label => label.Box.Bottom);
			if (texts > group.Header + Slack)
			{
				problems.Add($"{name} has a text under its top");
			}

			if (box.X < -Slack || box.Y < -Slack || box.Right > places.Width + Slack || box.Bottom > places.Height + Slack)
			{
				problems.Add($"{name} is off the canvas");
			}

			problems.AddRange(Texts(places).Where(text => Overlap(text.Box, box)).Select(text => $"{text.Name} covers {name}"));
			problems.AddRange(map.Routes.SelectMany(route => route.Steps).Where(step => Overlap(step.Mark, box)).Select(step => $"the number {step.Step.Number} covers {name}"));
			foreach (var (block, other) in all)
			{
				if (held.Contains(block))
				{
					if (other.X < box.X + 1 || other.Right > box.Right - 1 || other.Bottom > box.Bottom - 1 || other.Y < box.Y + group.Header - Slack)
					{
						problems.Add($"'{block.Display}' is not inside {name} and under its texts");
					}
				}
				else if (!ReferenceEquals(block, group.Group.Block) && Overlap(box, other)
					&& !map.Groups.Any(outer => ReferenceEquals(outer.Group.Block, block) && outer.Group.Parts.Count > 0 && Holds(outer.Group, group.Group)))
				{
					problems.Add($"{name} covers '{block.Display}'");
				}
			}
		}

		return problems;
	}

	private static bool Holds(FigureMapPart outer, FigureMapPart inner) => outer.Parts.Any(part => ReferenceEquals(part, inner) || Holds(part, inner));

	public static List<string> Problems(FigureQuestionsPlaces places) => Problems(Blocks(places), Texts(places), Lines(places), [], places.Width, places.Height);

	private static List<string> Problems(
		List<(string Name, FigureBox Box, bool IsPoint, double Radius)> blocks,
		List<(string Name, FigureBox Box)> texts,
		List<(string Name, FigureBox Box, int Net, string? Point)> lines,
		List<FigureStroke> rules,
		double width,
		double height)
	{
		var problems = new List<string>();
		void OnCanvas(string name, FigureBox box)
		{
			if (box.X < -Slack || box.Y < -Slack || box.Right > width + Slack || box.Bottom > height + Slack)
			{
				problems.Add($"{name} is off the canvas");
			}
		}

		for (var i = 0; i < blocks.Count; i++)
		{
			OnCanvas(blocks[i].Name, blocks[i].Box);
			for (var j = i + 1; j < blocks.Count; j++)
			{
				if (Overlap(blocks[i].Box, blocks[j].Box))
				{
					problems.Add($"{blocks[i].Name} covers {blocks[j].Name}");
				}
			}
		}

		for (var i = 0; i < texts.Count; i++)
		{
			OnCanvas(texts[i].Name, texts[i].Box);
			for (var j = i + 1; j < texts.Count; j++)
			{
				if (Overlap(texts[i].Box, texts[j].Box))
				{
					problems.Add($"{texts[i].Name} covers {texts[j].Name}");
				}
			}

			foreach (var block in blocks)
			{
				if (Overlap(texts[i].Box, block.Box))
				{
					problems.Add($"{texts[i].Name} covers {block.Name}");
				}
			}

			foreach (var line in lines)
			{
				if (Overlap(texts[i].Box, line.Box))
				{
					problems.Add($"{texts[i].Name} covers {line.Name}");
				}
			}
		}

		foreach (var rule in rules.SelectMany(rule => rule.Pieces()))
		{
			var box = new FigureBox(rule[0].X, rule[0].Y, rule[1].X - rule[0].X, 0);
			OnCanvas("a rule", box);
			problems.AddRange(texts.Concat(blocks.Select(block => (block.Name, block.Box))).Where(part => Overlap(part.Item2, box)).Select(part => $"{part.Item1} covers a rule"));
		}

		for (var i = 0; i < lines.Count; i++)
		{
			var line = lines[i];
			OnCanvas(line.Name, line.Box);
			if (line.Box.Width > 0 && line.Box.Height > 0)
			{
				problems.Add($"{line.Name} is neither level nor upright");
			}

			foreach (var block in blocks)
			{
				if (line.Point != block.Name && Enters(line.Box, block))
				{
					problems.Add($"{line.Name} runs through {block.Name}");
				}
			}

			for (var j = i + 1; j < lines.Count; j++)
			{
				var other = lines[j];
				if (other.Net == line.Net)
				{
					continue;
				}

				var (isLevel, otherIsLevel) = (line.Box.Height == 0, other.Box.Height == 0);
				if (isLevel != otherIsLevel)
				{
					if (Overlap(line.Box, other.Box, -LeastApart))
					{
						problems.Add($"{line.Name} crosses {other.Name} with no gap between them");
					}
				}
				else if (isLevel ? Math.Abs(line.Box.Y - other.Box.Y) < LeastApart && Overlap(line.Box.X, line.Box.Right, other.Box.X, other.Box.Right)
					: Math.Abs(line.Box.X - other.Box.X) < LeastApart && Overlap(line.Box.Y, line.Box.Bottom, other.Box.Y, other.Box.Bottom))
				{
					problems.Add($"{line.Name} runs along {other.Name}");
				}
			}
		}

		return problems;
	}

	private static List<(string Name, FigureBox Box, bool IsPoint, double Radius)> Blocks(FigurePlaces places)
	{
		var blocks = new List<(string, FigureBox, bool, double)>();
		foreach (var block in places.Row.Concat(places.Path).Concat(places.Left).Concat(places.Right).Concat(places.Tracks?.Stations ?? []).Concat(places.Map?.Parts ?? []))
		{
			blocks.Add(($"the block '{block.Card.Block.Display}'", block.Box, false, block.Card.Radius));
		}

		if (places.Nest is { } nest)
		{
			nest.Cards.Concat(nest.Shared).ToList().ForEach(block => blocks.Add(($"the block '{block.Card.Block.Display}'", block.Box, false, block.Card.Radius)));

			// A line may pass a frame's words at their right, so with edges each text, mark and sign is a part of its own.
			foreach (var frame in nest.Frames)
			{
				var (card, at, name) = (frame.Head.Card, frame.Head.Box, $"the words of '{frame.Block.Display}'");
				if (nest.Edges.Count == 0)
				{
					blocks.Add((name, at, false, 0));
					continue;
				}

				foreach (var box in card.Labels.Select(label => label.Box).Concat(card.Marks.Select(mark => mark.Box)).Append(card.SignBox).Where(box => box.Width > 0))
				{
					blocks.Add((name, new FigureBox(at.X + box.X, at.Y + box.Y, box.Width, box.Height), false, 1));
				}
			}
		}

		foreach (var step in (places.Map?.Routes ?? []).SelectMany(route => route.Steps))
		{
			blocks.Add(($"the number {step.Step.Number}", step.Mark, false, step.Mark.Height / 2));
		}

		foreach (var hop in places.Hops)
		{
			if (hop.Diamond is { } diamond)
			{
				blocks.Add(($"the point '({hop.Hop.Point})'", diamond, true, 0));
			}
		}

		if (places.Lanes is { } lanes)
		{
			lanes.Bars.ForEach(bar => blocks.Add(($"the bar '{bar.Span.Name}'", bar.Box, false, 3)));
			lanes.Moments.ForEach(moment => blocks.Add(("the diamond of a moment", moment.Box, true, 0)));
			blocks.AddRange(lanes.Numbers.Where(number => !number.IsInBar).Select(number => ($"the number {number.Number}", number.Box, false, number.Box.Height / 2)));
		}

		return blocks;
	}

	/// <summary>The outcomes' boxes, and the numbers and the marks, which no text, line or other box enters.</summary>
	private static List<(string Name, FigureBox Box, bool IsPoint, double Radius)> Blocks(FigureQuestionsPlaces places)
	{
		var blocks = new List<(string, FigureBox, bool, double)>();
		foreach (var column in places.Columns)
		{
			var name = column.Outcome.Display;
			blocks.Add(($"the box of '{name}'", column.Block.Box, false, column.Block.Card.Radius));
			column.Marks.ForEach(mark => blocks.Add(($"the mark '{mark.Name}' of '{name}'", mark.Box, false, mark.Box.Height / 2)));
		}

		places.Answers.ForEach(answer => blocks.Add(($"the number {answer.Number}", answer.NumberBox, false, answer.NumberBox.Height / 2)));
		return blocks;
	}

	/// <summary>
	/// Every text that no block holds. The panel of the traced case is one, as what stands in it has to be inside it.
	/// </summary>
	private static List<(string Name, FigureBox Box)> Texts(FigureQuestionsPlaces places)
	{
		var texts = new List<(string, FigureBox)>();
		void Add(FigureLabel? label)
		{
			if (label is not null)
			{
				texts.Add(($"the text '{Text(label.Text)}'", label.Box));
			}
		}

		places.Labels.ForEach(Add);
		places.Questions.ForEach(question => Add(question.Label));
		foreach (var answer in places.Answers)
		{
			Add(answer.Label);
			Add(answer.Note);
		}

		places.Columns.ForEach(column => column.Cells.ForEach(Add));
		if (places.Case is { } traced)
		{
			texts.Add(("the traced case", traced.Panel));
		}

		return texts;
	}

	/// <summary>The line of each answer and the parts of its column, which are one net, and the trail.</summary>
	private static List<(string Name, FigureBox Box, int Net, string? Point)> Lines(FigureQuestionsPlaces places)
	{
		var lines = new List<(string, FigureBox, int, string?)>();
		void Add(string name, FigureStroke line, int net)
		{
			foreach (var piece in line.Pieces())
			{
				for (var i = 1; i < piece.Count; i++)
				{
					lines.Add((name, new FigureBox(piece[i - 1].X, piece[i - 1].Y, piece[i].X - piece[i - 1].X, piece[i].Y - piece[i - 1].Y), net, null));
				}
			}
		}

		foreach (var answer in places.Answers)
		{
			if (answer.Line is { } line)
			{
				Add($"the line of answer {answer.Number}", line, places.Columns.IndexOf(answer.Column!));
			}
		}

		for (var i = 0; i < places.Columns.Count; i++)
		{
			foreach (var part in places.Columns[i].Parts)
			{
				lines.Add(($"the column of '{places.Columns[i].Outcome.Display}'", new FigureBox(places.Columns[i].X, part.Top, 0, part.Bottom - part.Top), i, null));
			}
		}

		places.Trail.ForEach(line => Add("the trail", line, -1));
		return lines;
	}

	/// <summary>Every text that no block holds, with the room around the text of an edge.</summary>
	private static List<(string Name, FigureBox Box)> Texts(FigurePlaces places)
	{
		var texts = new List<(string, FigureBox)>();
		void Add(FigureLabel? label, FigureBox? room = null)
		{
			if (label is not null)
			{
				texts.Add(($"the text '{Text(label.Text)}'", room ?? label.Box));
			}
		}

		places.Labels.ForEach(label => Add(label));
		foreach (var hop in places.Hops)
		{
			Add(hop.Event);
			Add(hop.Name);
		}

		places.Stubs.ForEach(stub => stub.Sentences.ForEach(sentence => Add(sentence.Label)));
		places.Routes.ForEach(route => route.Chips.ForEach(chip => Add(chip.Label, chip.Box)));
		foreach (var route in places.Map?.Routes ?? [])
		{
			Add(route.Heading);
			route.Steps.ForEach(step => Add(step.Label));
		}

		places.Lanes?.Bars.ForEach(bar => texts.AddRange(InBar(bar, isInside: false)));
		return texts;
	}

	/// <summary>
	/// Every straight part of every line as it is drawn, without its gaps, with the number of its net. A hop has the name of
	/// the point on it, which it runs through.
	/// </summary>
	private static List<(string Name, FigureBox Box, int Net, string? Point)> Lines(FigurePlaces places)
	{
		var lines = new List<(string, FigureBox, int, string?)>();
		var net = 0;
		void Add(string name, List<FigurePoint> points, string? point = null)
		{
			for (var i = 1; i < points.Count; i++)
			{
				var (from, to) = (points[i - 1], points[i]);
				lines.Add((name, new FigureBox(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)), net, point));
			}
		}

		for (var i = 0; i < places.Hops.Count; i++)
		{
			net++;
			var hop = places.Hops[i];
			Add($"the hop after '{places.Path[i].Card.Block.Display}'", [new(hop.X1, hop.Y1), new(hop.X2, hop.Y2)], $"the point '({hop.Hop.Point})'");
		}

		foreach (var line in places.RowLines)
		{
			net++;
			line.Pieces().ForEach(piece => Add("a line of the row", piece));
		}

		foreach (var line in places.Tracks?.Lines ?? [])
		{
			net++;
			Add("the line of a track", line.Stroke.Points);
		}

		foreach (var way in places.Tracks?.Ways ?? [])
		{
			net++;
			Add("the line to what stands beside a stage", way.Points);
		}

		foreach (var stub in places.Stubs)
		{
			net++;
			Add("the line of a stub", [new(stub.X, stub.Y1), new(stub.X, stub.Y2)]);
		}

		foreach (var route in places.Map?.Routes ?? [])
		{
			net++;
			Add($"the sample of '{route.Route.Name}'", route.Sample.Points);
		}

		foreach (var route in places.Routes)
		{
			net++;
			var name = $"the line of '{Name(route.Edge)}'";
			foreach (var line in route.Lines)
			{
				line.Pieces().ForEach(piece => Add(name, piece));
			}
		}

		return lines;
	}

	private static string Name(FigureEdge edge)
	{
		if (edge is FigureChain { Stops.Count: 0 })
		{
			return $"the moment '{edge.Text}'";
		}

		static string Ends(IEnumerable<FigureEnd> ends) => string.Join(", ", ends.Select(end => end.Kind == FigureEndKind.Any ? "any" : string.Join(" + ", end.Names)));
		return edge is FigureJoin join
			? $"{Ends(join.Members.Select(member => member.End))} -> {Ends(join.Leaving.Select(leaving => leaving.End).Prepend(join.Target!))}"
			: string.Join(" -> ", ((FigureChain)edge).Stops.Select(stop => Ends(stop.Ends)));
	}

	/// <summary>Whether a line enters a block, which has rounded corners, or the diamond of a point. A line ends at the outline.</summary>
	private static bool Enters(FigureBox line, (string Name, FigureBox Box, bool IsPoint, double Radius) block)
	{
		var (box, radius) = (block.Box, block.Radius);
		if (block.IsPoint)
		{
			var (x, y) = (Math.Clamp(box.MiddleX, line.X, line.Right), Math.Clamp(box.MiddleY, line.Y, line.Bottom));
			return Math.Abs(x - box.MiddleX) + Math.Abs(y - box.MiddleY) < (box.Width / 2) - Slack;
		}

		var right = Math.Max(0, Math.Max(box.X + radius - line.Right, line.X - box.Right + radius));
		var down = Math.Max(0, Math.Max(box.Y + radius - line.Bottom, line.Y - box.Bottom + radius));
		return Math.Sqrt((right * right) + (down * down)) < radius - Slack;
	}

	private static bool Overlap(FigureBox a, FigureBox b, double slack = Slack) =>
		a.X < b.Right - slack && b.X < a.Right - slack && a.Y < b.Bottom - slack && b.Y < a.Bottom - slack;

	private static bool Overlap(double low, double high, double otherLow, double otherHigh) => low < otherHigh - Slack && otherLow < high - Slack;

	internal static string Text(FigureLines text) => string.Join(' ', text.Lines.Select(line => string.Concat(line.Runs.Select(run => run.Text))));
}
