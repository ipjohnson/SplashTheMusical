using System.Globalization;
using System.Text;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The seeded graphs of <see cref="DreadOrderTests"/> as spec text, and the digest of a long order text. It names no type
/// of STM, because the copy of the research code that printed <see cref="DreadOrderResearch"/> compiles this file too.
/// </summary>
/// <remarks>
/// A spec's first line is <c>graph name | direction compaction</c> with any <c>limit=value</c> after it. Then each
/// <c>g parent</c> line is a group, each <c>n width height declared group</c> line a node, and each
/// <c>e from to line labelWidth labelHeight</c> line an edge, whose label is shown when its width is not 0.
/// </remarks>
public static class DreadOrderSpecs
{
	private static readonly string[] Directions = ["TB", "BT", "LR", "RL"];

	private static readonly string[] Compactions = ["0", "0.5", "1"];

	/// <summary>
	/// The spec of a graph named <c>hand name</c> or <c>random seed</c>, with <c>crowded</c> after the seed for a
	/// crowded one, and then any <c>limit=value</c>, which the spec's first line gains.
	/// </summary>
	public static string Of(string name)
	{
		var words = name.Split(' ');
		var extra = 2;
		string spec;
		if (words[0] == "hand")
		{
			spec = Hand(words[1]);
		}
		else
		{
			var crowded = words.Length > 2 && words[2] == "crowded";
			extra = crowded ? 3 : 2;
			spec = Random(int.Parse(words[1], CultureInfo.InvariantCulture), crowded);
		}

		var end = spec.IndexOf('\n', StringComparison.Ordinal);
		var head = new StringBuilder(spec[..end]);
		for (var i = extra; i < words.Length; i++)
		{
			head.Append(' ').Append(words[i]);
		}

		return head.Append(spec[end..]).ToString();
	}

	/// <summary>The graphs made by hand, by name.</summary>
	public static string Hand(string name) => name switch
	{
		// Two edges that cross in declared order.
		"cross" => """
			graph cross | TB 0
			n 40 20 0 -1
			n 40 20 1 -1
			n 40 20 2 -1
			n 40 20 3 -1
			e 0 3 0 0 0
			e 1 2 0 0 0

			""",
		// Three sources whose targets are declared in reverse, and a chain below them.
		"weave" => """
			graph weave | LR 0
			n 60 30 0 -1
			n 60 30 1 -1
			n 60 30 2 -1
			n 60 30 3 -1
			n 60 30 4 -1
			n 60 30 5 -1
			n 60 30 6 -1
			n 60 30 7 -1
			e 0 5 0 0 0
			e 1 4 0 0 0
			e 2 3 0 0 0
			e 5 6 0 0 0
			e 4 7 0 0 0
			e 3 7 0 0 0
			e 5 7 0 0 0

			""",
		// A long edge from 4 to 5 whose dummies start left of the chain from 0 to 3, which it ends right of.
		"long" => """
			graph long | TB 0
			n 50 20 0 -1
			n 50 20 2 -1
			n 50 20 3 -1
			n 50 20 5 -1
			n 50 20 1 -1
			n 50 20 4 -1
			e 0 1 0 0 0
			e 1 2 0 0 0
			e 2 3 0 0 0
			e 4 1 0 0 0
			e 4 5 0 30 14
			e 2 5 0 0 0

			""",
		// Two groups that share ranks 1 and 2, the first with a node and a dummy in rank 1, a loose node beside them, and
		// edges that cross between them.
		"bands" => """
			graph bands | TB 0
			g -1
			g -1
			n 50 20 0 -1
			n 50 20 2 0
			n 50 20 4 0
			n 50 20 1 1
			n 50 20 3 1
			n 50 20 5 -1
			e 0 1 0 0 0
			e 0 3 0 0 0
			e 1 2 0 0 0
			e 3 4 0 0 0
			e 0 2 0 0 0
			e 3 2 0 0 0
			e 1 4 0 0 0
			e 5 4 0 0 0

			""",
		// S's long edges to A and B leave side by side, and the chains from L and R hold B left of A at the end, so the two
		// edges cross. A single move of a dummy only moves the crossing along.
		"swap" => """
			graph swap | TB 0
			n 50 20 0 -1
			n 50 20 10 -1
			n 50 20 20 -1
			n 50 20 30 -1
			n 50 20 40 -1
			n 50 20 50 -1
			n 50 20 60 -1
			n 50 20 70 -1
			n 50 20 80 -1
			n 50 20 90 -1
			e 1 8 0 0 0
			e 1 7 0 0 0
			e 1 9 0 0 0
			e 0 3 0 0 0
			e 3 4 0 0 0
			e 4 7 0 0 0
			e 2 5 0 0 0
			e 5 6 0 0 0
			e 6 8 0 0 0

			""",
		_ => throw new ArgumentException($"No graph {name}."),
	};

	/// <summary>
	/// A graph of 3 to 24 nodes, or of 160 to 199 nodes when <paramref name="crowded"/>, with up to three groups, cycles,
	/// self loops, labels and three line styles, all drawn from <paramref name="seed"/>. No two nodes share a declared
	/// offset, because the cycle stage breaks such a tie otherwise than the research code's unstable sort may.
	/// </summary>
	public static string Random(int seed, bool crowded)
	{
		var state = unchecked((uint)seed * 2654435761u + 12345u);
		int Next(int below)
		{
			state = unchecked(state * 1664525u + 1013904223u);
			return (int)((state >> 8) % (uint)below);
		}

		var nodes = crowded ? 160 + Next(40) : 3 + Next(22);
		var groups = Next(4);
		var edges = nodes + Next(2 * nodes);
		var b = new StringBuilder();
		b.Append(CultureInfo.InvariantCulture, $"graph random {seed}{(crowded ? " crowded" : "")} | {Directions[Next(4)]} {Compactions[Next(3)]}\n");
		for (var g = 0; g < groups; g++)
		{
			b.Append(CultureInfo.InvariantCulture, $"g {(g > 0 && Next(3) == 0 ? Next(g) : -1)}\n");
		}

		// Declared offsets in a shuffled order, no two equal, as a source's offsets are.
		var offsets = new int[nodes];
		for (var v = 0; v < nodes; v++)
		{
			offsets[v] = 10 * v;
		}

		for (var v = nodes - 1; v > 0; v--)
		{
			var w = Next(v + 1);
			(offsets[v], offsets[w]) = (offsets[w], offsets[v]);
		}

		for (var v = 0; v < nodes; v++)
		{
			var width = 40 + Next(80);
			var height = 20 + Next(30);
			var declared = Next(10) == 0 ? -1 : offsets[v];
			var group = groups > 0 && Next(3) == 0 ? Next(groups) : -1;
			b.Append(CultureInfo.InvariantCulture, $"n {width} {height} {declared} {group}\n");
		}

		for (var e = 0; e < edges; e++)
		{
			var from = Next(nodes);
			var to = Next(nodes);
			var line = Next(3);
			var labelled = Next(4) == 0;
			var labelWidth = labelled ? 20 + Next(40) : 0;
			var labelHeight = labelled ? 12 + Next(10) : 0;
			b.Append(CultureInfo.InvariantCulture, $"e {from} {to} {line} {labelWidth} {labelHeight}\n");
		}

		return b.ToString();
	}

	/// <summary>The FNV-1a hash of the UTF-16 units of <paramref name="text"/>, in hexadecimal.</summary>
	public static string Digest(string text)
	{
		var hash = 14695981039346656037ul;
		foreach (var unit in text)
		{
			hash = unchecked((hash ^ unit) * 1099511628211ul);
		}

		return hash.ToString("x16", CultureInfo.InvariantCulture);
	}
}
