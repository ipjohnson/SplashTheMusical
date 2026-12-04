using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The places <see cref="YamlReader"/> records when it is given a <see cref="YamlSpans"/>.</summary>
public class YamlSpansTests
{
	[Test]
	public void RecordsTheKeysValuesAndItemsOfBlockAndFlowCollections()
	{
		const string yaml = "a: 1\nlist:\n  - plain text\n  - { k: \"q\", n: [1, 22] }\nmissing:\nb: |\n  text\n";
		var spans = new YamlSpans();
		var root = YamlReader.Read(yaml, [], firstLine: 3, spans: spans)!;

		Verify(() => spans.Root == new YamlSpan(3, 1, 1));
		Verify(() => spans.Key(root, 0) == new YamlSpan(3, 1, 1) && spans.Value(root, 0) == new YamlSpan(3, 4, 1));
		Verify(() => spans.Key(root, 1) == new YamlSpan(4, 1, 4));

		var list = root["list"]!;
		Verify(() => spans.Value(root, 1) == new YamlSpan(5, 3, 1));
		Verify(() => spans.Item(list, 0) == new YamlSpan(5, 5, 10));
		Verify(() => spans.Item(list, 1) == new YamlSpan(6, 5, 22));

		var map = list.Items[1];
		Verify(() => spans.Key(map, 0) == new YamlSpan(6, 7, 1) && spans.Value(map, 0) == new YamlSpan(6, 10, 3));
		Verify(() => spans.Item(map["n"]!, 1) == new YamlSpan(6, 22, 2));

		Verify(() => spans.Key(root, 2) == new YamlSpan(7, 1, 7) && spans.Value(root, 2).Length == 0);
		Verify(() => spans.Value(root, 3) == new YamlSpan(8, 4, 1));
	}

	[Test]
	public void ShiftsTheColumnsOfUnindentedYaml()
	{
		var spans = new YamlSpans(columnShift: 2);
		var root = YamlReader.Read("a: b\n", [], spans: spans)!;
		Verify(() => spans.Value(root, 0) == new YamlSpan(1, 6, 1));
	}

	[Test]
	public void ReadsWithoutSpansAsBefore()
	{
		var withSpans = YamlReader.Read("a: [1, { b: c }]\nd:\n  - e\n", [], spans: new YamlSpans());
		var without = YamlReader.Read("a: [1, { b: c }]\nd:\n  - e\n", []);
		Verify(() => withSpans!.Equals(without));
	}

	[Test]
	public void ThePreambleKeepsTheAnimationValueAndReadsItAgainWithItsPlace()
	{
		const string source = "---\ntitle: T\nanimation:\n  loop: true\n---\npie\n";
		var document = new Preamble();
		Verify(() => PreambleParser.TryParse(source, document, [], ResourceLimits.Default, out _));
		Verify(() => document.FrontMatterAnimation!["loop"] == MermaidValue.True);

		var read = PreambleParser.ReadAnimation(source, ResourceLimits.Default);
		Verify(() => read is { Span.Line: 4, Span.Column: 3 });
		Verify(() => read!.Value.Value.Equals(document.FrontMatterAnimation));
	}

	[Test]
	public void AnIndentedFrontMatterPlacesTheAnimationInTheSource()
	{
		const string source = "  ---\n  animation:\n    loop: true\n  ---\npie\n";
		var read = PreambleParser.ReadAnimation(source, ResourceLimits.Default);
		Verify(() => read is { Span.Line: 3, Span.Column: 5 });
	}

	private sealed class Preamble : MermaidDocument
	{
		public override string DiagramType => "";
	}
}
