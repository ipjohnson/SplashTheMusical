using CsCheck;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random sankey diagrams in the form <see cref="SankeyParser"/> gives them: both headers, and links between node texts
/// that are bare, need quotes for a <c>"</c>, a <c>,</c> or a line break, or are empty, with values of every size.
/// </summary>
/// <remarks>
/// Text is printable ASCII and line breaks, the only characters a field holds, trimmed and without two line breaks in a
/// row, as the parse leaves it. No text holds <c>%</c>, which starts a comment at the start of a line, <c>#</c>, which
/// starts an entity code, or <c>&lt;</c>, whose tags mermaid.js rewrites. Each link goes from an earlier node of a list
/// of distinct texts to a later one, because mermaid.js fails to draw links that hold a cycle.
/// </remarks>
public static class SankeyGenerator
{
	private static readonly string[] Fragments =
	[
		"a", "Node", "Solar PV", "x1", "Over generation / exports", "it's", "(1)", "[a]", "{b}", "&amp;", "&", "a.b", "$5",
		"-", "_", "@", "!", "?", ":", ";", "=", "*", "`", "~", "^", "|", "\\", "/", "+", ">", "\"", "\"\"", ",", " ", "  ", "\n",
	];

	private static readonly Gen<string> Text = Gen.Frequency(
		(12, Gen.OneOf(Fragments).Array[1, 6].Select(parts => Field(string.Concat(parts)))),
		(1, Gen.Const("")));

	private static readonly Gen<double> Value = Gen.Frequency(
		(6, Gen.Int[0, 1000].Select(i => (double)i)),
		(4, Gen.Int[0, 1_000_000].Select(i => i / 1000.0)),
		(1, Gen.OneOf(Gen.Const(-0.0), Gen.Const(0.1), Gen.Const(1e-7), Gen.Const(123456789012.5), Gen.Const(1e21), Gen.Const(-2.5))));

	private static readonly Gen<List<string>> Nodes = Text.List[2, 8].Select(texts =>
	{
		var nodes = texts.Distinct(StringComparer.Ordinal).ToList();
		nodes.AddRange(["source", "target"]);
		return nodes.Distinct(StringComparer.Ordinal).ToList();
	});

	public static Gen<SankeyDocument> Document { get; } =
		Gen.Select(
			Gen.Bool,
			Nodes,
			Gen.Select(Gen.Int[0, 1000], Gen.Int[0, 1000], Value).Array[1, 12],
			(beta, nodes, links) =>
			{
				var document = new SankeyDocument { Beta = beta };
				foreach (var (from, to, value) in links)
				{
					var source = from % (nodes.Count - 1);
					var target = source + 1 + (to % (nodes.Count - 1 - source));
					document.Links.Add(new SankeyLink(nodes[source], nodes[target], value));
				}

				return document;
			});

	/// <summary>The text trimmed and with each run of line breaks made one, as the parse leaves it.</summary>
	private static string Field(string text)
	{
		while (text.Contains("\n\n", StringComparison.Ordinal))
		{
			text = text.Replace("\n\n", "\n", StringComparison.Ordinal);
		}

		var start = 0;
		var end = text.Length;
		while (start < end && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}
}
