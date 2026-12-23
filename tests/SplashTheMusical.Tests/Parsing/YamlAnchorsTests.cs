using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The anchors and aliases <see cref="YamlReader"/> reads when it is given a <see cref="YamlAnchors"/>.</summary>
public class YamlAnchorsTests
{
	[VerifyTest]
	[Row("a: &x 1\nb: *x", """{"a":1,"b":1}""")]
	[Row("a: &x 1 # c\nb: *x # c", """{"a":1,"b":1}""")]
	[Row("a: &x \"q\"\nb: *x", """{"a":"q","b":"q"}""")]
	[Row("a: &x |\n  text\nb: *x", """{"a":"text\n","b":"text\n"}""")]
	[Row("a: &x\nb: *x", """{"a":null,"b":null}""")]
	[Row("a: &x [1, 2]\nb: *x", """{"a":[1,2],"b":[1,2]}""")]
	[Row("a: &x\n  k: v\nb: *x", """{"a":{"k":"v"},"b":{"k":"v"}}""")]
	[Row("a: &x\n- 1\nb: *x", """{"a":[1],"b":[1]}""")]
	[Row("- &x a\n- *x", """["a","a"]""")]
	[Row("- &x\n  k: v\n- *x", """[{"k":"v"},{"k":"v"}]""")]
	[Row("[&x 1, *x]", """[1,1]""")]
	[Row("[&x , *x]", """[null,null]""")]
	[Row("{a: &x {b: 1}, c: *x}", """{"a":{"b":1},"c":{"b":1}}""")]
	[Row("{a: &x}", """{"a":null}""")]
	[Row("[&x 1, a: *x]", """[1,{"a":1}]""")]
	[Row("&r\na: 1", """{"a":1}""")]
	[Row("&r [1]", """[1]""")]
	[Row("a: &x 1\nb: &x 2\nc: *x", """{"a":1,"b":2,"c":2}""")]
	[Row("a: &x [&x 1, *x]\nb: *x", """{"a":[1,1],"b":[1,1]}""")]
	[Row("base: &b {a: 1}\nderived:\n  <<: *b\n  c: 2", """{"base":{"a":1},"derived":{"<<":{"a":1},"c":2}}""")]
	public void ReadsAnchorsAndAliases(string yaml, string json) => ValueJson.Write(Read(yaml, new YamlAnchors())).Should().Be(json);

	[VerifyTest]
	public void AnAliasIsItsAnchoredNodeAndIsToldFromItByItsPlace()
	{
		const string yaml = "defaults: &d\n  retries: 3\n  timeout: 30\nprod:\n  name: p\n  settings: *d\n";
		var anchors = new YamlAnchors();
		var root = Read(yaml, anchors);
		var defaults = NotNull(root["defaults"]);
		var prod = NotNull(root["prod"]);

		ReferenceEquals(prod["settings"], defaults).Should().BeTrue();

		var anchor = NotNull(anchors.Anchor(root, 0));
		anchor.Name.Should().Be("d");
		ReferenceEquals(anchor.Node, defaults).Should().BeTrue();
		ReferenceEquals(anchor.Parent, root).Should().BeTrue();
		anchor.Index.Should().Be(0);
		anchor.Document.Should().Be(0);
		anchor.Span.Should().Be(new YamlSpan(1, 11, 2));
		anchors.Alias(root, 0).Should().BeNull();

		var alias = NotNull(anchors.Alias(prod, 1));
		alias.Anchor.Should().BeSameAs(anchor);
		ReferenceEquals(alias.Parent, prod).Should().BeTrue();
		alias.Index.Should().Be(1);
		alias.Span.Should().Be(new YamlSpan(6, 13, 2));
		anchors.Alias(prod, 0).Should().BeNull();
		anchors.Anchor(prod, 1).Should().BeNull();

		anchors.Anchors.Should().HaveCount(1);
		anchors.Aliases.Should().HaveCount(1);
	}

	[VerifyTest]
	public void AnAliasOfAScalarIsToldFromAnEqualScalar()
	{
		var anchors = new YamlAnchors();
		var root = Read("a: &t true\nb: true\nc: *t\n", anchors);

		anchors.Anchor(root, 0).Should().NotBeNull();
		anchors.Anchor(root, 1).Should().BeNull();
		anchors.Alias(root, 1).Should().BeNull();
		NotNull(anchors.Alias(root, 2)).Anchor.Name.Should().Be("t");
	}

	[VerifyTest]
	public void RecordsTheMarksOfFlowCollectionsAndOfTheRoot()
	{
		var anchors = new YamlAnchors();
		var root = Read("&r\nlist: [&x 1, *x, k: *x]\n", anchors);
		var list = NotNull(root["list"]);
		var pair = list.Items[2];

		NotNull(anchors.RootAnchor()).Name.Should().Be("r");
		ReferenceEquals(NotNull(anchors.RootAnchor()).Node, root).Should().BeTrue();
		NotNull(anchors.Anchor(list, 0)).Name.Should().Be("x");
		NotNull(anchors.Alias(list, 1)).Span.Should().Be(new YamlSpan(2, 14, 2));
		NotNull(anchors.Alias(pair, 0)).Span.Should().Be(new YamlSpan(2, 21, 2));
		anchors.Alias(list, 2).Should().BeNull();
	}

	[VerifyTest]
	public void AnAliasHasTheSpanOfItsName()
	{
		var spans = new YamlSpans();
		var root = NotNull(YamlReader.Read("a: &x 1\nb: *x\n", [], spans: spans, anchors: new YamlAnchors()));
		spans.Value(root, 1).Should().Be(new YamlSpan(2, 4, 2));
	}

	[VerifyTest]
	public void ThePlainTextModeKeepsTheTextOfAnAnchoredScalar() =>
		ValueJson.Write(NotNull(YamlReader.Read("a: &x 1.50\nb: *x", [], plainText: true, anchors: new YamlAnchors())))
			.Should().Be("""{"a":"1.50","b":"1.50"}""");

	[VerifyTest]
	[Row("a: *x", "No anchor '&x' comes before the alias '*x'.", 1, 4, 2)]
	[Row("a: *x\nb: &x 1", "No anchor '&x' comes before the alias '*x'.", 1, 4, 2)]
	[Row("a: [*nope]", "No anchor '&nope' comes before the alias '*nope'.", 1, 5, 5)]
	[Row("a: &x [1, *x]", "The alias '*x' is inside the node of its own anchor '&x'.", 1, 11, 2)]
	[Row("a: &x\n  b: *x", "The alias '*x' is inside the node of its own anchor '&x'.", 2, 6, 2)]
	[Row("a: &x {b: [c, *x]}", "The alias '*x' is inside the node of its own anchor '&x'.", 1, 15, 2)]
	[Row("&r\n- *r", "The alias '*r' is inside the node of its own anchor '&r'.", 2, 3, 2)]
	[Row("a: & 1", "An anchor needs a name.", 1, 4, 1)]
	[Row("a: [*]", "An alias needs a name.", 1, 5, 1)]
	[Row("a: &x &y 1", "A node cannot have two anchors.", 1, 7, 2)]
	[Row("a: &x\n  &y 1", "A node cannot have two anchors.", 2, 3, 2)]
	[Row("a: [&x &y 1]", "A node cannot have two anchors.", 1, 8, 2)]
	[Row("a: &x 1\nb: &y *x", "An alias cannot have an anchor.", 2, 7, 2)]
	[Row("a: &x 1\nb: &y\n  *x", "An alias cannot have an anchor.", 3, 3, 2)]
	[Row("&x a: 1", "Anchors on mapping keys are not supported.", 1, 1, 2)]
	[Row("a: 1\n&x b: 2", "Anchors on mapping keys are not supported.", 2, 1, 2)]
	[Row("- &x a: 1", "Anchors on mapping keys are not supported.", 1, 3, 2)]
	[Row("{&x a: 1}", "Anchors on mapping keys are not supported.", 1, 2, 2)]
	[Row("[&x a: 1]", "Anchors on mapping keys are not supported.", 1, 2, 2)]
	[Row("a: &x 1\n*x : 2", "Aliases as mapping keys are not supported.", 2, 1, 2)]
	[Row("- &x 1\n- *x : 2", "Aliases as mapping keys are not supported.", 2, 3, 2)]
	[Row("[&x 1, *x : 2]", "Aliases as mapping keys are not supported.", 1, 8, 2)]
	[Row("{a: &x 1, *x : 2}", "Aliases as mapping keys are not supported.", 1, 11, 2)]
	[Row("a: &x - 1", "A block sequence cannot start on the line of its anchor.", 1, 7, 1)]
	[Row("a: &x 1\nb: *x c", "Unexpected content after the value.", 2, 7, 1)]
	[Row("a: &x !t 1", "Tags are not supported.", 1, 7, 2)]
	public void AWrongAnchorOrAliasIsAProblemAtItsPlace(string yaml, string message, int line, int column, int length) =>
		Error(yaml).Should().Be(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length });

	[VerifyTest]
	public void AProblemIsOffsetByTheSourcePosition()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read("{ a: *x }", diagnostics, firstLine: 3, firstColumn: 10, anchors: new YamlAnchors()).Should().BeNull();
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "No anchor '&x' comes before the alias '*x'.", 3, 15) { Length = 2 }]);
	}

	[VerifyTest]
	[Row("a: &x 1\nb: *x")]
	[Row("a: [&x 1, *x]")]
	public void WithoutAnchorsTheReaderRefusesThemAsBefore(string yaml)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read(yaml, diagnostics).Should().BeNull();
		diagnostics.Should().ContainSingle().Which.Message.Should().Be("Anchors are not supported.");
	}

	[VerifyTest]
	public void AliasesThatRepeatMoreNodesThanTheLimitThrow()
	{
		// Each level repeats the one before it ten times, so a walk of the last would visit about a million nodes.
		var ten = string.Join(", ", Enumerable.Repeat("x", 10));
		var yaml = $"a: &a [{ten}]\n"
			+ $"b: &b [{string.Join(", ", Enumerable.Repeat("*a", 10))}]\n"
			+ $"c: &c [{string.Join(", ", Enumerable.Repeat("*b", 10))}]\n"
			+ $"d: &d [{string.Join(", ", Enumerable.Repeat("*c", 10))}]\n"
			+ $"e: &e [{string.Join(", ", Enumerable.Repeat("*d", 10))}]\n";

		Action act = () => YamlReader.Read(yaml, [], anchors: new YamlAnchors());
		var thrown = act.Should().Throw<MermaidResourceLimitException>().Which;
		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxElements));
		thrown.Diagnostics[0].Line.Should().Be(4);

		var limits = new ResourceLimits { MaxElements = 19 };
		Action small = () => YamlReader.Read("a: &a [1, 2, 3, 4]\nb: *a\nc: *a\nd: *a\ne: *a", [], limits, anchors: new YamlAnchors());
		small.Should().Throw<MermaidResourceLimitException>().Which.Diagnostics[0].Line.Should().Be(5);

		NotNull(YamlReader.Read("a: &a [1, 2, 3, 4]\nb: *a\nc: *a\nd: *a", [], limits, anchors: new YamlAnchors()));
	}

	[VerifyTest]
	public void AnAliasNestsItsNodeWhereItIsForTheDepthLimit()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		NotNull(YamlReader.Read("a: &a [[1]]\nb: *a", [], limits, anchors: new YamlAnchors()));

		Action act = () => YamlReader.Read("a: &a [[1]]\nb: [*a]", [], limits, anchors: new YamlAnchors());
		act.Should().Throw<MermaidResourceLimitException>()
			.Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
	}

	[VerifyTest]
	public void AChainOfAliasesThatNestsDeeperThanTheLimitThrows()
	{
		var yaml = new System.Text.StringBuilder("l0: &l0 [x]\n");
		for (var i = 1; i < 100; i++)
		{
			yaml.Append($"l{i}: &l{i} [*l{i - 1}]\n");
		}

		Action act = () => YamlReader.Read(yaml.ToString(), [], anchors: new YamlAnchors());
		act.Should().Throw<MermaidResourceLimitException>()
			.Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
	}

	private static MermaidValue Read(string yaml, YamlAnchors anchors)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var value = YamlReader.Read(yaml, diagnostics, anchors: anchors);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return NotNull(value);
	}

	private static MermaidDiagnostic Error(string yaml)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read(yaml, diagnostics, anchors: new YamlAnchors()).Should().BeNull();
		return diagnostics.Should().ContainSingle().Which;
	}
}
