using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The places <see cref="YamlReader"/> records when it is given a <see cref="YamlSpans"/>.</summary>
public class YamlSpansTests
{
	[VerifyTest]
	public void RecordsTheKeysValuesAndItemsOfBlockAndFlowCollections()
	{
		const string yaml = "a: 1\nlist:\n  - plain text\n  - { k: \"q\", n: [1, 22] }\nmissing:\nb: |\n  text\n";
		var spans = new YamlSpans();
		var root = YamlReader.Read(yaml, [], firstLine: 3, spans: spans)!;

		spans.Root.Should().Be(new YamlSpan(3, 1, 1));
		spans.Key(root, 0).Should().Be(new YamlSpan(3, 1, 1));
		spans.Value(root, 0).Should().Be(new YamlSpan(3, 4, 1));
		spans.Key(root, 1).Should().Be(new YamlSpan(4, 1, 4));

		var list = root["list"]!;
		spans.Value(root, 1).Should().Be(new YamlSpan(5, 3, 1));
		spans.Item(list, 0).Should().Be(new YamlSpan(5, 5, 10));
		spans.Item(list, 1).Should().Be(new YamlSpan(6, 5, 22));

		var map = list.Items[1];
		spans.Key(map, 0).Should().Be(new YamlSpan(6, 7, 1));
		spans.Value(map, 0).Should().Be(new YamlSpan(6, 10, 3));
		spans.Item(map["n"]!, 1).Should().Be(new YamlSpan(6, 22, 2));

		spans.Key(root, 2).Should().Be(new YamlSpan(7, 1, 7));
		spans.Value(root, 2).Length.Should().Be(0);
		spans.Value(root, 3).Should().Be(new YamlSpan(8, 4, 1));
	}

	[VerifyTest]
	public void KeepsTheSpansOfEachOfTwoEqualCollections()
	{
		var spans = new YamlSpans();
		var root = YamlReader.Read("a: [1, 2]\nb:   [1,   2]\n", [], spans: spans)!;
		var (a, b) = (root["a"]!, root["b"]!);

		a.Equals(b).Should().BeTrue();
		spans.Item(a, 1).Should().Be(new YamlSpan(1, 8, 1));
		spans.Item(b, 1).Should().Be(new YamlSpan(2, 12, 1));
	}

	[VerifyTest]
	public void GivesTheEmptySpanForACollectionItDidNotRead()
	{
		var spans = new YamlSpans();
		YamlReader.Read("a: [1, 2]\n", [], spans: spans);
		var equal = YamlReader.Read("[1, 2]\n", [])!;

		spans.Item(equal, 0).Should().Be(default(YamlSpan));
		spans.Key(equal, 0).Should().Be(default(YamlSpan));
		spans.Value(equal, 0).Should().Be(default(YamlSpan));
	}

	[VerifyTest]
	public void ShiftsTheColumnsOfUnindentedYaml()
	{
		var spans = new YamlSpans(columnShift: 2);
		var root = YamlReader.Read("a: b\n", [], spans: spans)!;
		spans.Value(root, 0).Should().Be(new YamlSpan(1, 6, 1));
	}

	[VerifyTest]
	public void ReadsWithoutSpansAsBefore()
	{
		var withSpans = YamlReader.Read("a: [1, { b: c }]\nd:\n  - e\n", [], spans: new YamlSpans());
		var without = YamlReader.Read("a: [1, { b: c }]\nd:\n  - e\n", []);
		withSpans!.Equals(without).Should().BeTrue();
	}

	[VerifyTest]
	public void ThePreambleKeepsTheAnimationValueAndReadsItAgainWithItsPlace()
	{
		const string source = "---\ntitle: T\nanimation:\n  loop: true\n---\npie\n";
		var document = new Preamble();
		PreambleParser.TryParse(source, document, [], ResourceLimits.Default, out _).Should().BeTrue();
		document.FrontMatterAnimation!["loop"].Should().BeSameAs(MermaidValue.True);

		var read = PreambleParser.ReadAnimation(source, ResourceLimits.Default);
		(read is { Span.Line: 4, Span.Column: 3 }).Should().BeTrue();
		read!.Value.Value.Equals(document.FrontMatterAnimation).Should().BeTrue();
	}

	[VerifyTest]
	public void AnIndentedFrontMatterPlacesTheAnimationInTheSource()
	{
		const string source = "  ---\n  animation:\n    loop: true\n  ---\npie\n";
		var read = PreambleParser.ReadAnimation(source, ResourceLimits.Default);
		(read is { Span.Line: 3, Span.Column: 5 }).Should().BeTrue();
	}

	private sealed class Preamble : MermaidDocument
	{
		public override string DiagramType => "";
	}
}
