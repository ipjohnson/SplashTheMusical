using SplashTheMusical.Diagrams.Avro;
using SplashTheMusical.Diagrams.GraphQL;
using SplashTheMusical.Diagrams.Protobuf;
using SplashTheMusical.Diagrams.Sql;
using SplashTheMusical.Diagrams.Wsdl;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Tests.GraphQL;
using SplashTheMusical.Tests.Protobuf;
using SplashTheMusical.Tests.Sql;
using SplashTheMusical.Tests.Wsdl;
using SplashTheMusical.Tests.Xsd;

namespace SplashTheMusical.Tests.Avro;

/// <summary>The types a host adds from <see cref="SchemaModules"/>, and what a host without one gets.</summary>
public class SchemaModulesTests
{
	private const string Missing = "The module of the avro diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Avro in .NET, SchemaModules.avro in Dart, or the export avro of splash-the-musical/schema-modules in JavaScript.";

	private const string GraphQLMissing = "The module of the graphql diagram is missing. Add it to the modules of the Mermaid: SchemaModules.GraphQL in .NET, SchemaModules.graphQL in Dart, or the export graphQL of splash-the-musical/schema-modules in JavaScript.";

	private const string ProtobufMissing = "The module of the protobuf diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Protobuf in .NET, SchemaModules.protobuf in Dart, or the export protobuf of splash-the-musical/schema-modules in JavaScript.";

	private const string SqlMissing = "The module of the sql diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Sql in .NET, SchemaModules.sql in Dart, or the export sql of splash-the-musical/schema-modules in JavaScript.";

	private const string XsdMissing = "The module of the xsd diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Xsd in .NET, SchemaModules.xsd in Dart, or the export xsd of splash-the-musical/schema-modules in JavaScript.";

	private const string WsdlMissing = "The module of the wsdl diagram is missing. Add it to the modules of the Mermaid: SchemaModules.Wsdl in .NET, SchemaModules.wsdl in Dart, or the export wsdl of splash-the-musical/schema-modules in JavaScript.";

	[VerifyTest]
	public void AllHasEachModuleOnceAndTheCoreHasNone()
	{
		SchemaModules.All.Should().Equal([SchemaModules.Avro, SchemaModules.GraphQL, SchemaModules.Protobuf, SchemaModules.Sql, SchemaModules.Xsd, SchemaModules.Wsdl]);
		ReferenceEquals(SchemaModules.Avro, SchemaModules.Avro).Should().BeTrue();
		ReferenceEquals(SchemaModules.GraphQL, SchemaModules.GraphQL).Should().BeTrue();
		ReferenceEquals(SchemaModules.Protobuf, SchemaModules.Protobuf).Should().BeTrue();
		ReferenceEquals(SchemaModules.Sql, SchemaModules.Sql).Should().BeTrue();
		ReferenceEquals(SchemaModules.Xsd, SchemaModules.Xsd).Should().BeTrue();
		ReferenceEquals(SchemaModules.Wsdl, SchemaModules.Wsdl).Should().BeTrue();
		Mermaid.CoreModules.Select(m => m.DiagramType).Intersect(SchemaModules.All.Select(m => m.DiagramType)).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("avro\n{\"type\": \"int\"}", 1, Missing)]
	[Row("avro", 1, Missing)]
	[Row("---\ntitle: Order\n---\navro\n\"string\"", 4, Missing)]
	[Row("avro\n{\"type\": \"record\", \"name\": \"C4Context\", \"doc\": \"C4Container\", \"fields\": []}", 1, Missing)]
	[Row("graphql\ntype C4Container { id: ID }", 1, GraphQLMissing)]
	[Row("protobuf\nmessage C4Container {}", 1, ProtobufMissing)]
	[Row("sql\nCREATE TABLE a (id int);", 1, SqlMissing)]
	[Row("xsd\n<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"/>", 1, XsdMissing)]
	[Row("wsdl\n<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"/>", 1, WsdlMissing)]
	public void ASourceWithoutItsModuleNamesTheModuleToAdd(string source, int line, string message)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeFalse();

		document.Should().BeNull();
		var problem = Single(diagnostics);
		(problem.Severity, problem.Message, problem.Line, problem.Column).Should().Be((DiagnosticSeverity.Error, message, line, 1));
	}

	[VerifyTest]
	public void ADocumentDrawnByAHostWithoutItsModuleNamesTheModuleToAdd()
	{
		var document = AvroCorpus.Stm.Parse("avro\n\"string\"");

		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(document)).Message.Should().Be(Missing);
		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(GraphQLCorpus.Stm.Parse("graphql\nscalar Day"))).Message.Should().Be(GraphQLMissing);
		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(ProtobufCorpus.Stm.Parse("protobuf\nmessage Order {}"))).Message.Should().Be(ProtobufMissing);
		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(SqlCorpus.Stm.Parse("sql\nCREATE TABLE a (id int);"))).Message.Should().Be(SqlMissing);
		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(XsdCorpus.Stm.Parse("xsd\n<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"/>"))).Message.Should().Be(XsdMissing);
		Throws<NotSupportedException>(() => Mermaid.Default.RenderSvg(WsdlCorpus.Stm.Parse("wsdl\n<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"/>"))).Message.Should().Be(WsdlMissing);
	}

	[VerifyTest]
	[Row("avrodite\n{}")]
	[Row("avro-beta\n{}")]
	[Row("sqlite\nCREATE TABLE a (id int);")]
	[Row("CREATE TABLE a (id int);")]
	[Row("type Query { id: ID }")]
	[Row("protobuffer\nmessage Order {}")]
	[Row("syntax = \"proto3\";")]
	[Row("xsd2\n<schema/>")]
	[Row("wsdl2\n<definitions/>")]
	[Row("<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"/>")]
	[Row("<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"/>")]
	[Row("{\"type\": \"record\", \"name\": \"Order\", \"fields\": []}")]
	public void OnlyTheKeywordLineIsTheType(string source)
	{
		new Mermaid(modules: SchemaModules.All).TryParse(source, out _, out var diagnostics).Should().BeFalse();

		Single(diagnostics).Message.Should().Contain("No diagram type detected");
	}

	[VerifyTest]
	public void TheModuleDetectsAndReadsItsType()
	{
		SchemaModules.Avro.Detect("avro\n\"int\"").Should().BeTrue();
		SchemaModules.Avro.Detect("avrodite").Should().BeFalse();
		AvroCorpus.Stm.Parse("avro\n\"int\"").Should().BeOfType<AvroDocument>();
		SchemaModules.GraphQL.Detect("graphql\r\nscalar Day").Should().BeTrue();
		SchemaModules.GraphQL.Detect("graphql-beta").Should().BeFalse();
		GraphQLCorpus.Stm.Parse("graphql\nscalar Day").Should().BeOfType<GraphQLDocument>();
		SchemaModules.Protobuf.Detect("protobuf\r\nmessage Order {}").Should().BeTrue();
		SchemaModules.Protobuf.Detect("protobuf-beta").Should().BeFalse();
		ProtobufCorpus.Stm.Parse("protobuf\nmessage Order {}").Should().BeOfType<ProtobufDocument>();
		SchemaModules.Sql.Detect("sql\r\nCREATE TABLE a (id int);").Should().BeTrue();
		SchemaModules.Sql.Detect("sqlite").Should().BeFalse();
		SqlCorpus.Stm.Parse("sql\nCREATE TABLE a (id int);").Should().BeOfType<SqlDocument>();
		SchemaModules.Xsd.Detect("xsd\r\n<schema/>").Should().BeTrue();
		SchemaModules.Xsd.Detect("xsds").Should().BeFalse();
		XsdCorpus.Stm.Parse("xsd\n<schema xmlns=\"http://www.w3.org/2001/XMLSchema\"/>").Should().BeOfType<XsdDocument>();
		SchemaModules.Wsdl.Detect("wsdl\r\n<definitions/>").Should().BeTrue();
		SchemaModules.Wsdl.Detect("wsdls").Should().BeFalse();
		WsdlCorpus.Stm.Parse("wsdl\n<definitions xmlns=\"http://schemas.xmlsoap.org/wsdl/\"/>").Should().BeOfType<WsdlDocument>();
	}
}
