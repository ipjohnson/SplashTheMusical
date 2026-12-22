using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

public class YamlReaderTests
{
	[VerifyTest]
	[Row("")]
	[Row("\n\n")]
	[Row("# only a comment\n   \n")]
	public void AnEmptyDocumentIsNull(string yaml) => Json(yaml).Should().Be("null");

	[VerifyTest]
	public void ReadsMermaidFrontMatter()
	{
		const string yaml = """
			title: Hello
			displayMode: compact
			config:
			  theme: forest
			  themeVariables:
			    primaryColor: "#ff0000"
			  flowchart:
			    curve: basis
			    htmlLabels: false
			    nodeSpacing: 30
			""";

		Json(yaml).Should().Be(
			"""{"title":"Hello","displayMode":"compact","config":{"theme":"forest","themeVariables":{"primaryColor":"#ff0000"},"flowchart":{"curve":"basis","htmlLabels":false,"nodeSpacing":30}}}""");
	}

	[VerifyTest]
	public void AMappingKeepsItsKeysInSourceOrder()
	{
		var value = Read("z: 1\na: 2\nm: 3");
		value.Entries.Keys.Should().Equal(["z", "a", "m"]);
	}

	[VerifyTest]
	public void AMappingKeyWithoutAValueIsNull() => Json("a:\nb: 1").Should().Be("""{"a":null,"b":1}""");

	[VerifyTest]
	public void QuotedKeysAreUnquoted() => Json("\"a b\": 1\n'c''d': 2").Should().Be("""{"a b":1,"c'd":2}""");

	[VerifyTest]
	public void ReadsABlockSequence() => Json("- a\n- 1\n-\n- true").Should().Be("""["a",1,null,true]""");

	[VerifyTest]
	public void ASequenceMayShareItsKeysIndentation() =>
		Json("items:\n- a\n- b\nnext: 1").Should().Be("""{"items":["a","b"],"next":1}""");

	[VerifyTest]
	public void ASequenceMayBeIndentedUnderItsKey() =>
		Json("items:\n  - a\n  - b").Should().Be("""{"items":["a","b"]}""");

	[VerifyTest]
	public void ReadsCompactMappingsInASequence() =>
		Json("- a: 1\n  b: 2\n- c: 3").Should().Be("""[{"a":1,"b":2},{"c":3}]""");

	[VerifyTest]
	public void ReadsCompactNestedSequences() => Json("- - a\n  - b\n- c").Should().Be("""[["a","b"],"c"]""");

	[VerifyTest]
	public void ReadsAFlowMapping() =>
		Json("""{ shape: rect, label: "Hi", "w": 10 }""").Should().Be("""{"shape":"rect","label":"Hi","w":10}""");

	[VerifyTest]
	public void ReadsAFlowSequence() => Json("[a, 'b', 1.5, [c], {d: e}]").Should().Be("""["a","b",1.5,["c"],{"d":"e"}]""");

	[VerifyTest]
	[Row("[a: 1]", """[{"a":1}]""")]
	[Row("[Run, code: mise run check, before you push.]", """["Run",{"code":"mise run check"},"before you push."]""")]
	[Row("[x, \"q r\": s, 1: y, k:, m: [n]]", """["x",{"q r":"s"},{"1":"y"},{"k":null},{"m":["n"]}]""")]
	[Row("[a : b]", """[{"a":"b"}]""")]
	[Row("[a:b]", """["a:b"]""")]
	public void ReadsASinglePairMappingInAFlowSequence(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	public void AFlowCollectionMaySpanLinesWithCommentsAndATrailingComma() =>
		Json("a: [\n  x, # first\n  y,\n]\nb: { k: v,\n  n }").Should().Be("""{"a":["x","y"],"b":{"k":"v","n":null}}""");

	[VerifyTest]
	[Row("  \tdiamond", "\"diamond\"")]
	[Row("\n\t[a, b]", """["a","b"]""")]
	public void ATabMayIndentADocumentThatIsNotABlockCollection(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	[Row("{:}", """{"null":null}""")]
	[Row("{\n:\n}", """{"null":null}""")]
	[Row("{: a, b: c}", """{"null":"a","b":"c"}""")]
	public void AFlowMappingKeyThatIsMissingIsNull(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	public void AFlowPlainScalarMayHoldAColonWithoutASpace() =>
		Json("[http://a.b, a:b]").Should().Be("""["http://a.b","a:b"]""");

	[VerifyTest]
	[Row("~", "null")]
	[Row("null", "null")]
	[Row("Null", "null")]
	[Row("NULL", "null")]
	[Row("true", "true")]
	[Row("True", "true")]
	[Row("FALSE", "false")]
	[Row("yes", "\"yes\"")]
	[Row("42", "42")]
	[Row("-17", "-17")]
	[Row("+5", "5")]
	[Row("1_000", "1000")]
	[Row("012", "12")]
	[Row("0x1F", "31")]
	[Row("0o17", "15")]
	[Row("0b101", "5")]
	[Row("1.5", "1.5")]
	[Row("-2.5e3", "-2500")]
	[Row("1.", "1")]
	[Row(".5", "0.5")]
	[Row(".inf", "Infinity")]
	[Row("-.Inf", "-Infinity")]
	[Row(".NaN", "NaN")]
	[Row("-.5", "\"-.5\"")]
	[Row("1_", "\"1_\"")]
	[Row("0x", "\"0x\"")]
	[Row("0x1G", "\"0x1G\"")]
	[Row("1e", "\"1e\"")]
	[Row("12px", "\"12px\"")]
	public void ResolvesPlainScalarsWithJsYamlsJsonSchema(string plain, string json) => Json("a: " + plain).Should().Be($$"""{"a":{{json}}}""");

	[VerifyTest]
	public void APlainScalarMayHoldAColonOrAHashWithoutASpace() =>
		Json("url: http://example.com/a#b").Should().Be("""{"url":"http://example.com/a#b"}""");

	[VerifyTest]
	public void ACommentEndsAPlainScalar() => Json("a: b c   # comment\n# another\nd: e").Should().Be("""{"a":"b c","d":"e"}""");

	[VerifyTest]
	public void QuotedScalarsAreStrings() => Json("a: '1'\nb: \"true\"\nc: ''").Should().Be("""{"a":"1","b":"true","c":""}""");

	[VerifyTest]
	public void ASingleQuotedScalarDoublesItsQuote() => Read("a: 'it''s # here'")["a"]!.String.Should().Be("it's # here");

	[VerifyTest]
	public void ADoubleQuotedScalarDecodesItsEscapes() =>
		Read("""a: "q\" b\\ n\n t\t x\x41 u\u00e9 U\U0001F600 s\/ " """)["a"]!.String
			.Should().Be("q\" b\\ n\n t\t xA u\u00e9 U\U0001F600 s/ ");

	[VerifyTest]
	[Row("|\n  a\n   b\n\n  c\n\n", "a\n b\n\nc\n")]
	[Row("|-\n  a\n  b\n\n", "a\nb")]
	[Row("|+\n  a\n  b\n\n", "a\nb\n\n")]
	[Row("|\n\n  a", "\na\n")]
	public void ReadsALiteralBlockScalar(string scalar, string expected) => Read("a: " + scalar)["a"]!.String.Should().Be(expected);

	[VerifyTest]
	[Row(">\n  a\n  b\n\n  c\n", "a b\nc\n")]
	[Row(">-\n  a\n  b\n", "a b")]
	[Row(">\n  a\n    more\n  b\n", "a\n  more\nb\n")]
	[Row(">\n  a\n\n\n  b\n", "a\n\nb\n")]
	public void ReadsAFoldedBlockScalar(string scalar, string expected) => Read("a: " + scalar)["a"]!.String.Should().Be(expected);

	[VerifyTest]
	public void ABlockScalarEndsAtALessIndentedLine() =>
		Json("a: |\n  x\n  y\nb: 1").Should().Be("""{"a":"x\ny\n","b":1}""");

	[VerifyTest]
	public void ABlockScalarInASequence() => Json("- |\n  x\n- y").Should().Be("""["x\n","y"]""");

	[VerifyTest]
	[Row("a: b\n  c", """{"a":"b c"}""")]
	[Row("- b\n  c", """["b c"]""")]
	[Row("- a\n  - b", """["a - b"]""")]
	[Row("a: b\n\n\n  c # d\ne: f", """{"a":"b\n\nc","e":"f"}""")]
	[Row("a:\n  b\n  c\nd: e", """{"a":"b c","d":"e"}""")]
	public void APlainScalarFoldsTheMoreIndentedLinesBelowIt(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	[Row("a: \"b\n c\"", """{"a":"b c"}""")]
	[Row("a: 'b\n c'", """{"a":"b c"}""")]
	[Row("a: \"x  \n\n   y\\\n   z\"", """{"a":"x\nyz"}""")]
	[Row("a: 'x \n\n y''z'", """{"a":"x\ny'z"}""")]
	public void AQuotedScalarFoldsItsLines(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	public void ATopLevelScalarIsItsValue() => Json("hello world").Should().Be("\"hello world\"");

	[VerifyTest]
	[Row("|\n  a", "\"a\\n\"")]
	[Row(">-\n  \n", "\"\"")]
	public void ATopLevelBlockScalarIsReadWhenIndented(string yaml, string json) => Json(yaml).Should().Be(json);

	[VerifyTest]
	public void CrlfLineBreaksAreRead() => Json("a: 1\r\nb:\r\n  - x\r\n").Should().Be("""{"a":1,"b":["x"]}""");

	[VerifyTest]
	[Row("a: &x 1", "Anchors are not supported.", 1, 4, 2)]
	[Row("a: *x", "Aliases are not supported.", 1, 4, 2)]
	[Row("a: [*] -> Idle", "Aliases are not supported. A value that starts with [*], such as a state diagram's route, is quoted: write \"[*] -> Idle\".", 1, 5, 1)]
	[Row("a: !!str 1", "Tags are not supported.", 1, 4, 5)]
	[Row("? a\n: b", "Complex mapping keys are not supported.", 1, 1, 1)]
	[Row("a: {[x]: 1}", "Complex mapping keys are not supported.", 1, 5, 1)]
	[Row("%YAML 1.2\na: 1", "YAML directives are not supported.", 1, 1, 9)]
	[Row("---\na: 1", "Document markers are not supported.", 1, 1, 3)]
	[Row("a: 1\n---\nb: 2", "Document markers are not supported.", 2, 1, 3)]
	[Row("a: 1\n...", "Document markers are not supported.", 2, 1, 3)]
	[Row("[a\n b]", "Plain scalars that continue on the next line are not supported.", 2, 2, 1)]
	[Row("[[a]: 1]", "Complex mapping keys are not supported.", 1, 5, 0)]
	[Row("a: |2\n  x", "Indentation indicators on block scalars are not supported.", 1, 5, 1)]
	[Row("a: >-1\n  x", "Indentation indicators on block scalars are not supported.", 1, 6, 1)]
	public void AnUnsupportedConstructIsAnError(string yaml, string message, int line, int column, int length) =>
		Error(yaml).Should().Be(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length });

	[VerifyTest]
	[Row("a: 1\na: 2", "Duplicate mapping key 'a'.", 2, 1, 1)]
	[Row("{a: 1, a: 2}", "Duplicate mapping key 'a'.", 1, 8, 1)]
	[Row("a:\n\tb: 1", "Tabs cannot be used for indentation.", 2, 2, 0)]
	[Row(" \ta: 1", "Tabs cannot be used for indentation.", 1, 3, 0)]
	[Row("\n\t- a", "Tabs cannot be used for indentation.", 2, 2, 0)]
	[Row("a: [1, 2", "The flow collection has no closing ']'.", 1, 4, 1)]
	[Row("a: {b: 1", "The flow collection has no closing '}'.", 1, 4, 1)]
	[Row("a: [\"1\" 2]", "Expected ',' or ']'.", 1, 9, 1)]
	[Row("a: [1,,2]", "A plain scalar cannot start with ','.", 1, 7, 1)]
	[Row("a: \"b", "The quoted scalar has no closing quote.", 1, 4, 2)]
	[Row("a: \"\\q\"", "Unknown escape sequence '\\q'.", 1, 4, 4)]
	[Row("a: \"\\x4\"", "The escape sequence '\\x' needs 2 hexadecimal digits of a valid character.", 1, 4, 5)]
	[Row("a: b: c", "A mapping value is not allowed here.", 1, 5, 1)]
	[Row("a: \"b\" c", "Unexpected content after the value.", 1, 8, 1)]
	[Row("a: 1\n  b: 2", "Bad indentation of a mapping entry.", 2, 3, 0)]
	[Row("a: b # c\n  d", "Bad indentation of a mapping entry.", 2, 3, 0)]
	[Row("a: - b", "A block sequence cannot start on the line of its key.", 1, 4, 1)]
	[Row("a: 1\nb", "Expected a mapping entry.", 2, 1, 1)]
	[Row("- a\nb: 1", "Unexpected content after the document.", 2, 1, 4)]
	[Row("a: @b", "A plain scalar cannot start with '@'.", 1, 4, 1)]
	[Row("a: `b", "A plain scalar cannot start with '`'.", 1, 4, 1)]
	[Row(">-\nx", "Missing indentation for block scalar.", 2, 1, 0)]
	[Row("|\n\nx", "Missing indentation for block scalar.", 3, 1, 0)]
	[Row(">-", "Missing indentation for block scalar.", 1, 3, 0)]
	[Row(">-\n", "Missing indentation for block scalar.", 2, 1, 0)]
	public void InvalidYamlIsAnError(string yaml, string message, int line, int column, int length) =>
		Error(yaml).Should().Be(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length });

	[VerifyTest]
	public void OnlyTheFirstErrorIsReported()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read("a: &x 1\nb: *y\nc: !t", diagnostics).Should().BeNull();
		diagnostics.Should().ContainSingle();
	}

	[VerifyTest]
	public void DiagnosticsAreOffsetByTheSourcePosition()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read("{ a: &x }", diagnostics, firstLine: 3, firstColumn: 10);
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "Anchors are not supported.", 3, 15) { Length = 2 }]);

		diagnostics.Clear();
		YamlReader.Read("a: 1\nb: &x", diagnostics, firstLine: 2, firstColumn: 10);
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "Anchors are not supported.", 3, 4) { Length = 2 }]);
	}

	[VerifyTest]
	public void NestingDeeperThanTheLimitThrows()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		Json("a: [[1]]", limits).Should().Be("""{"a":[[1]]}""");

		Action act = () => YamlReader.Read("a: [[[1]]]", [], limits);
		act.Should().Throw<MermaidResourceLimitException>()
			.Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));

		Action block = () => YamlReader.Read("a:\n b:\n  c:\n   d: 1", [], limits);
		block.Should().Throw<MermaidResourceLimitException>();
	}

	[VerifyTest]
	public void DeepFlowNestingThrowsBeforeTheStackOverflows()
	{
		var deep = new string('[', 100_000) + new string(']', 100_000);
		Action act = () => YamlReader.Read(deep, []);
		act.Should().Throw<MermaidResourceLimitException>();
	}

	private static MermaidValue Read(string yaml, ResourceLimits? limits = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var value = YamlReader.Read(yaml, diagnostics, limits);
		diagnostics.Should().BeEmpty();
		return value!;
	}

	private static string Json(string yaml, ResourceLimits? limits = null) => ValueJson.Write(Read(yaml, limits));

	private static MermaidDiagnostic Error(string yaml)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read(yaml, diagnostics).Should().BeNull();
		return diagnostics.Should().ContainSingle().Which;
	}
}
