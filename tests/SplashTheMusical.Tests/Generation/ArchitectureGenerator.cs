using CsCheck;
using SplashTheMusical.Diagrams.Architecture;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random architecture diagrams that <c>architectureDb.ts</c> and the renderer's cytoscape accept: nested groups, each
/// declared after its parent, services with an icon, an icon text or neither, junctions, edges between two different
/// services or junctions with every side, arrowhead and title, <c>{group}</c> ends only between nodes of two different
/// groups, no two edges with the same ends in the same order, and alignments of different nodes that no edge touches,
/// because fcose fails on an alignment that the edges' sides contradict. Ids come from a pool
/// the lexer reads as ids, with <c>-</c>, <c>_</c>, digits and a keyword at the start. Titles have quotes, brackets,
/// line breaks and entity codes, and no backslash where only a quoted title reads them back, so the writer can write
/// each. Text with <c>%%</c> loses every <c>%</c>, because <c>removeDirectives</c> takes <c>%%{</c> and the text after
/// it out.
/// </summary>
public static class ArchitectureGenerator
{
	private static readonly string[] Ids = ["a", "b", "db", "api", "x1", "_n", "1b", "my-service", "web_2", "cache", "queue", "inside", "groups", "c-3"];

	private static readonly string[] Icons = ["server", "database", "disk", "internet", "cloud", "logos:aws", "mdi:home-x"];

	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Title = Gen.Frequency(
		(8, GenText.Label.Select(WritableTitle)),
		(1, Gen.Const("")),
		(1, Gen.OneOf(Gen.Const("\"quoted\""), Gen.Const("'single'"), Gen.Const("a [b]"))));

	private static readonly Gen<string> IconText = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags).Select(WithoutDirectives)),
		(1, Gen.Const("")));

	public static Gen<ArchitectureDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Gen.Int[0, 3],
			Gen.Int[0, 5],
			Gen.Int[0, 2],
			Gen.Int.Positive.Array[64],
			Gen.Select(Title.Array[12], IconText.Array[5]),
			(title, accTitle, accDescr, groups, services, junctions, choices, text) =>
				Build(title, accTitle, accDescr, groups, services, junctions, new Choices(choices), text.Item1, text.Item2));

	private static ArchitectureDocument Build(string? title, string? accTitle, string? accDescr, int groups, int services, int junctions, Choices choices, string[] titles, string[] iconTexts)
	{
		var document = new ArchitectureDocument { DiagramTitle = title, AccessibilityTitle = accTitle, AccessibilityDescription = accDescr };
		var ids = new List<string>(Ids);
		var nextTitle = 0;
		string Id() => Take(ids, choices.Next(ids.Count));
		string? OptionalTitle() => choices.Next(3) == 0 ? null : titles[nextTitle++ % titles.Length];
		string? Parent() => document.Groups.Count == 0 || choices.Next(2) == 0 ? null : document.Groups[choices.Next(document.Groups.Count)].Id;
		for (var i = 0; i < groups; i++)
		{
			document.Groups.Add(new ArchitectureGroup(Id())
			{
				Icon = choices.Next(3) == 0 ? null : Icons[choices.Next(Icons.Length)],
				Title = OptionalTitle(),
				Parent = Parent(),
			});
		}

		for (var i = 0; i < services; i++)
		{
			var service = new ArchitectureService(Id()) { Parent = Parent() };
			switch (choices.Next(3))
			{
				case 0:
					service.Icon = Icons[choices.Next(Icons.Length)];
					break;
				case 1:
					service.IconText = iconTexts[i % iconTexts.Length];
					break;
			}

			service.Title = OptionalTitle();
			document.Services.Add(service);
		}

		for (var i = 0; i < junctions; i++)
		{
			document.Junctions.Add(new ArchitectureJunction(Id()) { Parent = Parent() });
		}

		var nodes = document.Services.Select(s => (s.Id, s.Parent)).Concat(document.Junctions.Select(j => (j.Id, j.Parent))).ToList();
		var pairs = new HashSet<(string, string)>();
		var edges = nodes.Count < 2 ? 0 : choices.Next(6);
		for (var i = 0; i < edges; i++)
		{
			var (lhs, lhsParent) = nodes[choices.Next(nodes.Count)];
			var (rhs, rhsParent) = nodes[choices.Next(nodes.Count)];
			if (lhs == rhs || !pairs.Add((lhs, rhs)))
			{
				continue;
			}

			var crossesGroups = lhsParent is not null && rhsParent is not null && lhsParent != rhsParent;
			document.Edges.Add(new ArchitectureEdge(lhs, Direction(choices), rhs, Direction(choices))
			{
				LhsInto = choices.Next(2) == 0,
				RhsInto = choices.Next(2) == 0,
				LhsGroup = crossesGroups && choices.Next(2) == 0,
				RhsGroup = crossesGroups && choices.Next(2) == 0,
				Title = choices.Next(3) == 0 ? titles[nextTitle++ % titles.Length] : null,
			});
		}

		var members = nodes.Select(n => n.Id).Where(id => !pairs.Any(p => p.Item1 == id || p.Item2 == id)).ToList();
		if (members.Count >= 2 && choices.Next(2) == 0)
		{
			var alignment = new ArchitectureAlignment(choices.Next(2) == 0 ? ArchitectureAlignmentDirection.Row : ArchitectureAlignmentDirection.Column);
			var count = 2 + choices.Next(Math.Min(3, members.Count) - 1);
			for (var i = 0; i < count; i++)
			{
				alignment.Members.Add(Take(members, choices.Next(members.Count)));
			}

			document.Alignments.Add(alignment);
		}

		return document;
	}

	private static ArchitectureDirection Direction(Choices choices) => (ArchitectureDirection)choices.Next(4);

	private static string Take(List<string> items, int index)
	{
		var item = items[index];
		items.RemoveAt(index);
		return item;
	}

	private static string WithoutDirectives(string text) =>
		text.Contains("%%", StringComparison.Ordinal) ? GenText.Without(text, "%") : text;

	/// <summary>
	/// The title without tags, <c>%%</c>, or backslashes where the writer quotes it. Each step can undo another, as taking
	/// the backslash out of <c>%\%</c> leaves <c>%%</c>, so they repeat until the text holds.
	/// </summary>
	private static string WritableTitle(string text)
	{
		while (true)
		{
			var next = GenText.WithoutTags(text);
			next = WithoutDirectives(next);
			next = next.Length == 0 ? next : Writable(next);
			if (next == text)
			{
				return text;
			}

			text = next;
		}
	}

	/// <summary>
	/// The title without backslashes when the writer quotes it: one with a bracket or a line break, or one that starts
	/// with a quote.
	/// </summary>
	private static string Writable(string title)
	{
		var quoted = title.AsSpan().IndexOfAny("[]\n") >= 0 || title[0] is '"' or '\'';
		return quoted && title.Contains('\\', StringComparison.Ordinal) ? GenText.Without(title, "\\") : title;
	}

	/// <summary>Reads the generated numbers in turn as choices among a number of options.</summary>
	private sealed class Choices(int[] values)
	{
		private int _at;

		public int Next(int options) => options <= 1 ? 0 : values[_at++ % values.Length] % options;
	}
}
