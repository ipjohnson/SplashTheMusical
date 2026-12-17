using System.Globalization;
using System.Text;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The graphs of <see cref="DreadLayeredTests"/> as spec text in the format of <see cref="DreadOrderSpecs"/>, whose
/// <c>g</c> lines may give a third field, the length in characters of the group's title. It names no type of STM,
/// because the copy of the research code that printed <see cref="DreadLayeredResearch"/> compiles this file too.
/// </summary>
/// <remarks>
/// A name is <c>hand graph</c>, optionally followed by a direction and a compaction that replace the graph's own, or
/// <c>random seed</c> and <c>random seed crowded</c>, the seeded graphs of <see cref="DreadOrderSpecs.Random"/>.
/// </remarks>
public static class DreadLayeredSpecs
{
	/// <summary>The spec of the graph named <paramref name="name"/>.</summary>
	public static string Of(string name)
	{
		var words = name.Split(' ');
		if (words[0] == "random")
		{
			return DreadOrderSpecs.Of(name);
		}

		var spec = Hand(words[1]);
		var end = spec.IndexOf('\n', StringComparison.Ordinal);
		var head = spec[..end].Split(' ');
		var bar = Array.IndexOf(head, "|");
		if (words.Length > 2)
		{
			head[bar + 1] = words[2];
		}

		if (words.Length > 3)
		{
			head[bar + 2] = words[3];
		}

		head[1] = name;
		return string.Join(' ', head) + spec[end..];
	}

	/// <summary>The length of each group's title in a spec, or 0 for a group of none, by group.</summary>
	public static int[] TitleLengths(string spec)
	{
		var lengths = new List<int>();
		foreach (var line in spec.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			if (line.StartsWith("g ", StringComparison.Ordinal))
			{
				var f = line.Split(' ');
				lengths.Add(f.Length > 2 ? int.Parse(f[2], CultureInfo.InvariantCulture) : 0);
			}
		}

		return [.. lengths];
	}

	/// <summary>The graphs made by hand, by name.</summary>
	public static string Hand(string name) => name switch
	{
		// Three nodes of different widths in a line.
		"chain" => """
			graph chain | TB 0
			n 60 30 0 -1
			n 100 40 1 -1
			n 40 20 2 -1
			e 0 1 0 0 0
			e 1 2 0 0 0

			""",
		// A split and a join, with a third edge from the top to the bottom that passes the middle rank.
		"diamond" => """
			graph diamond | TB 0
			n 80 30 0 -1
			n 60 30 1 -1
			n 120 50 2 -1
			n 80 30 3 -1
			e 0 1 0 0 0
			e 0 2 0 0 0
			e 1 3 0 0 0
			e 2 3 0 0 0
			e 0 3 0 0 0

			""",
		// A loop of three nodes, which the cycle stage turns one edge of, and an exit from it.
		"cycle" => """
			graph cycle | TB 0
			n 60 30 0 -1
			n 60 30 1 -1
			n 60 30 2 -1
			n 60 30 3 -1
			e 0 1 0 0 0
			e 1 2 0 0 0
			e 2 0 0 0 0
			e 2 3 0 0 0

			""",
		// A group of two nodes with edges in from outside, out to outside, and one that passes beside it.
		"group" => """
			graph group | TB 0
			g -1 7
			n 60 30 0 -1
			n 70 30 1 0
			n 70 30 2 0
			n 60 30 3 -1
			n 50 30 4 -1
			e 0 1 0 0 0
			e 1 2 0 0 0
			e 2 3 0 0 0
			e 0 4 0 0 0
			e 4 3 0 0 0
			e 0 3 0 0 0

			""",
		// A group in the last rank whose title is wider than its frame.
		"title" => """
			graph title | LR 0
			g -1 30
			n 60 30 0 -1
			n 40 20 1 0
			e 0 1 0 0 0

			""",
		// Labelled edges into one node, so its ports spread to hold the labels, and a labelled edge that passes a rank.
		"labels" => """
			graph labels | LR 0
			n 60 30 0 -1
			n 60 30 1 -1
			n 60 30 2 -1
			n 80 40 3 -1
			e 0 3 0 40 14
			e 1 3 0 56 21
			e 2 3 0 0 0
			e 0 1 0 0 0
			e 0 2 0 30 14

			""",
		// Edges of one tail and one line style that pass the same ranks, and one dotted edge beside them, so compaction
		// has a trunk to share.
		"fan" => """
			graph fan | TB 0
			n 60 30 0 -1
			n 60 30 1 -1
			n 60 30 2 -1
			n 60 30 3 -1
			n 60 30 4 -1
			n 60 30 5 -1
			n 60 30 6 -1
			e 0 1 0 0 0
			e 1 2 0 0 0
			e 2 3 0 0 0
			e 0 4 0 0 0
			e 0 5 0 0 0
			e 0 6 1 0 0
			e 3 4 0 0 0
			e 3 5 0 0 0
			e 3 6 0 0 0

			""",
		// Two edges from one node to another, whose ports tie on what they lead to.
		"twice" => """
			graph twice | TB 0
			n 60 30 0 -1
			n 60 30 1 -1
			n 60 30 2 -1
			e 0 1 0 0 0
			e 0 1 0 30 14
			e 0 2 0 0 0
			e 2 1 0 0 0

			""",
		_ => throw new ArgumentException($"No graph {name}."),
	};

	/// <summary>The text of a drawing in the format of <see cref="DreadLayeredResearch"/>: in full for a graph made by hand, and its digest for a seeded one.</summary>
	public static string Shorten(string name, string body) =>
		name.StartsWith("hand ", StringComparison.Ordinal) ? $"graph {name}\n{body}" : $"graph {name}\ndigest {DreadOrderSpecs.Digest(body)}\n";

	/// <summary>A double in the text of a drawing: the shortest text that reads back to the same bits.</summary>
	public static string D(double value) => value.ToString("R", CultureInfo.InvariantCulture);

	/// <summary>Appends one line of the text of a drawing.</summary>
	public static void Line(StringBuilder b, string head, params double[] values)
	{
		b.Append(head);
		foreach (var value in values)
		{
			b.Append(' ').Append(D(value));
		}

		b.Append('\n');
	}
}
