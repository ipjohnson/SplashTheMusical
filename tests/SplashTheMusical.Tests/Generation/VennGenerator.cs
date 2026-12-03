using CsCheck;
using SplashTheMusical.Diagrams.Venn;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random Venn diagrams in the form <see cref="VennParser"/> gives them: one to four sets, then unions of two to four
/// of them, some with a set twice, labels, empty or not, sizes, texts in the area of a subset or of other sets, and
/// styles of sets, unions and texts. Ids are plain identifiers and ids the writer quotes: keywords, spaces, digits,
/// non-ASCII letters and entity codes. Labels and texts are <see cref="GenText.Label"/> text.
/// </summary>
/// <remarks>
/// No text holds <c>"</c>, which no token can hold inside quotes, and text with <c>%%</c> loses every <c>%</c>,
/// because <c>removeDirectives</c> takes <c>%%{</c> and the text after it out. A title has no <c>#</c> or <c>;</c>,
/// which end it. A text id has no <c>;</c>, which <c>encodeEntities</c> drops from a <c>style</c> line that names it
/// after a <c>:</c> and a <c>#</c>. A diagram has a set, because mermaid.js's renderer fails on one without, and a <c>fill</c> is a
/// colour khroma reads, because the renderer darkens it.
/// </remarks>
public static class VennGenerator
{
	private static readonly string[] Ids = ["A", "B", "C", "Frontend", "x-1", "_s2", "settings", "a b", "Café", "日本語", "set", "Title", "5", "#35; x", ""];

	private static readonly string[] Colors = ["#ff6b6b", "#333", "red", "rgb(255, 0, 128)", "rgba(255, 0, 128, 0.5)", "#4ecdc4"];

	private static readonly Gen<string> Text = GenText.Label.Select(t => Clean(t, "\""));

	private static readonly Gen<string?> Label = Gen.Frequency(
		(3, Gen.Const((string?)null)),
		(1, Gen.Const((string?)"")),
		(6, Text.Select(t => (string?)t)));

	private static readonly Gen<double?> Size = Gen.Frequency(
		(3, Gen.Const((double?)null)),
		(2, Gen.Int[0, 30].Select(i => (double?)i)),
		(1, Gen.Int[1, 99].Select(i => (double?)(i / 4.0))));

	private static readonly Gen<string> TextId = Gen.Frequency(
		(4, Gen.OneOf(Ids)),
		(1, Gen.OneOf("42", "-1.5", ".5")),
		(2, GenText.Label.Select(t => Clean(t, "\";"))));

	private static readonly Gen<VennStyleProperty> Property = Gen.Frequency(
		(3, Gen.OneOf(Colors).Select(c => new VennStyleProperty("fill", c))),
		(2, Gen.OneOf([.. Colors, "dark red"]).Select(c => new VennStyleProperty("color", c))),
		(1, Gen.OneOf(Colors).Select(c => new VennStyleProperty("stroke", c))),
		(1, Gen.OneOf("3", "1 px", "0.5").Select(v => new VennStyleProperty("stroke-width", v))),
		(1, Gen.OneOf("0.5", "1").Select(v => new VennStyleProperty("fill-opacity", v))));

	public static Gen<VennDocument> Document { get; } =
		from title in GenText.Line.Select(line => Clean(line, "#;")).OrNull()
		from picked in Gen.Int[0, Ids.Length - 1].Array[1, 4]
		let sets = picked.Distinct().Select(i => Ids[i]).ToArray()
		from setSubsets in Gen.Select(Label, Size, (label, size) => (label, size)).Array[sets.Length]
		from unions in Gen.Select(Gen.Int[0, sets.Length - 1].Array[2, 4], Label, Size, (members, label, size) => new VennSubset([.. members.Select(i => sets[i])], label, size)).List[0, 3]
		let subsets = sets.Select((id, i) => new VennSubset([id], setSubsets[i].label, setSubsets[i].size)).Concat(unions).ToList()
		from texts in Gen.Select(Gen.Int[0, subsets.Count - 1], Gen.Bool, Gen.OneOf(Ids).Array[1, 2], TextId, Label, (area, own, other, id, label) =>
			new VennText(own ? [.. subsets[area].Sets] : [.. other], id, label)).List[0, 5]
		from styles in Gen.Select(Gen.Int[0, subsets.Count + texts.Count - 1], Property.List[1, 3], (target, properties) =>
			new VennStyle(target < subsets.Count ? [.. subsets[target].Sets] : [texts[target - subsets.Count].Id], properties)).List[0, 3]
		select new VennDocument { DiagramTitle = title, Subsets = subsets, Texts = texts, Styles = styles };

	/// <summary>
	/// The text without the characters of <paramref name="removed"/>, then without <c>%</c> when it has <c>%%</c>, then
	/// without tags. Removing a character can join two <c>%</c>, so the <c>%%</c> check follows it. A removal can also
	/// join <c>&lt;</c> to a word and open a tag, which <c>cleanupText</c> reads across lines, so tags go last.
	/// </summary>
	internal static string Clean(string text, string removed)
	{
		var cleaned = GenText.Without(text, removed);
		cleaned = cleaned.Contains("%%", StringComparison.Ordinal) ? GenText.Without(cleaned, "%") : cleaned;
		return GenText.WithoutTags(cleaned);
	}
}
