using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>The streams of several documents that <see cref="YamlReader.ReadDocuments"/> reads.</summary>
public class YamlDocumentsTests
{
	[VerifyTest]
	[Row("", "[]")]
	[Row("# only a comment\n\n", "[]")]
	[Row("a: 1", """[{"a":1}]""")]
	[Row("---\na: 1", """[{"a":1}]""")]
	[Row("---", "[null]")]
	[Row("---\n...\n", "[null]")]
	[Row("---\n---\n", "[null,null]")]
	[Row("a: 1\n---\nb: 2", """[{"a":1},{"b":2}]""")]
	[Row("a: 1\r\n---\r\nb: 2\r\n", """[{"a":1},{"b":2}]""")]
	[Row("a: 1\n--- \nb: 2", """[{"a":1},{"b":2}]""")]
	[Row("--- # first\na: 1\n--- # second\nb: 2\n", """[{"a":1},{"b":2}]""")]
	[Row("a: 1\n---", """[{"a":1},null]""")]
	[Row("a: 1\n...\n", """[{"a":1}]""")]
	[Row("a: 1\n... # end\n", """[{"a":1}]""")]
	[Row("a: 1\n...\nb: 2", """[{"a":1},{"b":2}]""")]
	[Row("a: 1\n...\n---\nb: 2\n...\n", """[{"a":1},{"b":2}]""")]
	[Row("...\na: 1", """[{"a":1}]""")]
	[Row("- a\n---\n- b", """[["a"],["b"]]""")]
	[Row("a:\n---\nb:", """[{"a":null},{"b":null}]""")]
	[Row("a:\n  b: 1\n---\nc: 2", """[{"a":{"b":1}},{"c":2}]""")]
	[Row("a: |\n  x\n---\nb: 1", """[{"a":"x\n"},{"b":1}]""")]
	[Row("a: plain\n  text\n---\nb: 1", """[{"a":"plain text"},{"b":1}]""")]
	[Row("--- text\n--- [1, 2]\n--- {a: 1}\n--- \"q\"\n", """["text",[1,2],{"a":1},"q"]""")]
	[Row("--- |\n  block\n---\na: 1", """["block\n",{"a":1}]""")]
	[Row("--- folded\n  text\n", """["folded text"]""")]
	public void ReadsEachDocument(string yaml, string json) => Json(Read(yaml)).Should().Be(json);

	[VerifyTest]
	public void ReadsKubernetesManifests()
	{
		const string yaml = """
			apiVersion: v1
			kind: Service
			metadata:
			  name: web
			---
			apiVersion: apps/v1
			kind: Deployment
			metadata:
			  name: web
			spec:
			  replicas: 2
			""";

		var documents = Read(yaml);
		documents.Should().HaveCount(2);
		NotNull(documents[0]["kind"]).String.Should().Be("Service");
		NotNull(NotNull(documents[1]["spec"])["replicas"]).Number.Should().Be(2);
	}

	[VerifyTest]
	public void AnAnchorNamesANodeOnlyInItsOwnDocument()
	{
		var anchors = new YamlAnchors();
		var documents = Read("a: &x 1\nb: *x\n---\nc: &y 2\nd: *y\n", anchors);
		Json(documents).Should().Be("""[{"a":1,"b":1},{"c":2,"d":2}]""");
		anchors.Anchors.Select(a => (a.Name, a.Document)).Should().Equal([("x", 0), ("y", 1)]);

		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.ReadDocuments("a: &x 1\n---\nb: *x", diagnostics, anchors: new YamlAnchors()).Should().BeNull();
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "No anchor '&x' comes before the alias '*x'.", 3, 4) { Length = 2 }]);
	}

	[VerifyTest]
	public void ADocumentsRootMayHaveAnAnchor()
	{
		var anchors = new YamlAnchors();
		var documents = Read("--- &r\na: 1\n---\nb: 2\n--- &s [1]\n", anchors);

		ReferenceEquals(NotNull(anchors.RootAnchor(0)).Node, documents[0]).Should().BeTrue();
		anchors.RootAnchor(1).Should().BeNull();
		NotNull(anchors.RootAnchor(2)).Name.Should().Be("s");
	}

	[VerifyTest]
	public void RecordsThePlaceOfEachDocumentsRoot()
	{
		var spans = new YamlSpans();
		var documents = NotNull(YamlReader.ReadDocuments("a: 1\n---\n- x\n--- text\n", [], firstLine: 5, spans: spans));
		documents.Should().HaveCount(3);
		spans.Documents.Should().Equal([new YamlSpan(5, 1, 1), new YamlSpan(7, 1, 1), new YamlSpan(8, 5, 4)]);
		spans.Item(documents[1], 0).Should().Be(new YamlSpan(7, 3, 1));
	}

	[VerifyTest]
	[Row("a: 1\n--- b: 2", "A block collection cannot start on the line of '---'.", 2, 5, 4)]
	[Row("a: 1\n--- - b", "A block collection cannot start on the line of '---'.", 2, 5, 1)]
	[Row("--- text\nkey: v", "Unexpected content after the document.", 2, 1, 6)]
	[Row("a: 1\n... b", "Unexpected content after the value.", 2, 5, 1)]
	[Row("%YAML 1.2\n---\na: 1", "YAML directives are not supported.", 1, 1, 9)]
	[Row("a: 1\n---\n%YAML 1.2\n---\nb: 1", "YAML directives are not supported.", 3, 1, 9)]
	[Row("a: 1\n---\nb: 2\n  c: 3", "Bad indentation of a mapping entry.", 4, 3, 0)]
	[Row("a: 1\n---\nb: &x 1", "Anchors are not supported.", 3, 4, 2)]
	public void AWrongStreamIsAProblemAtItsPlace(string yaml, string message, int line, int column, int length)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.ReadDocuments(yaml, diagnostics).Should().BeNull();
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length }]);
	}

	[VerifyTest]
	public void ReadRefusesDocumentMarkersWithAnchors()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		YamlReader.Read("a: 1\n---\nb: 2", diagnostics, anchors: new YamlAnchors()).Should().BeNull();
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "Document markers are not supported.", 2, 1) { Length = 3 }]);
	}

	private static List<MermaidValue> Read(string yaml, YamlAnchors? anchors = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var documents = YamlReader.ReadDocuments(yaml, diagnostics, anchors: anchors);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return NotNull(documents);
	}

	private static string Json(List<MermaidValue> documents) => ValueJson.Write(MermaidValue.FromItems(documents));
}
