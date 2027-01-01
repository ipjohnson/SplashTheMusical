using SplashTheMusical.Diagrams.Avro;

namespace SplashTheMusical.Tests.Avro;

/// <summary>The types a host adds from <see cref="SchemaModules"/>, and what a host without one gets.</summary>
public class SchemaModulesTests
{
	private const string Missing = "The module of the avro diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Avro in .NET, SchemaModules.avro in Dart, or the export avro of splash-the-musical/schema-modules in JavaScript.";

	[VerifyTest]
	public void AllHasEachModuleOnceAndTheCoreHasNone()
	{
		SchemaModules.All.Should().Equal([SchemaModules.Avro]);
		ReferenceEquals(SchemaModules.Avro, SchemaModules.Avro).Should().BeTrue();
		Mermaid.CoreModules.Select(m => m.DiagramType).Intersect(SchemaModules.All.Select(m => m.DiagramType)).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("avro\n{\"type\": \"int\"}", 1)]
	[Row("avro", 1)]
	[Row("---\ntitle: Order\n---\navro\n\"string\"", 4)]
	[Row("avro\n{\"type\": \"record\", \"name\": \"C4Context\", \"doc\": \"C4Container\", \"fields\": []}", 1)]
	public void ASourceWithoutItsModuleNamesTheModuleToAdd(string source, int line)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeFalse();

		document.Should().BeNull();
		var problem = Single(diagnostics);
		(problem.Severity, problem.Message, problem.Line, problem.Column).Should().Be((DiagnosticSeverity.Error, Missing, line, 1));
	}

	[VerifyTest]
	public void ADocumentDrawnByAHostWithoutItsModuleNamesTheModuleToAdd()
	{
		var document = AvroCorpus.Stm.Parse("avro\n\"string\"");

		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(document)).Message.Should().Be(Missing);
	}

	[VerifyTest]
	[Row("avrodite\n{}")]
	[Row("avro-beta\n{}")]
	[Row("{\"type\": \"record\", \"name\": \"Order\", \"fields\": []}")]
	public void OnlyTheKeywordLineIsTheType(string source)
	{
		AvroCorpus.Stm.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		Single(diagnostics).Message.Should().Contain("No diagram type detected");
	}

	[VerifyTest]
	public void TheModuleDetectsAndReadsItsType()
	{
		SchemaModules.Avro.Detect("avro\n\"int\"").Should().BeTrue();
		SchemaModules.Avro.Detect("avrodite").Should().BeFalse();
		AvroCorpus.Stm.Parse("avro\n\"int\"").Should().BeOfType<AvroDocument>();
	}
}
