using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Avro;
using SplashTheMusical.Diagrams.GraphQL;
using SplashTheMusical.Diagrams.Protobuf;
using SplashTheMusical.Diagrams.Sql;
using SplashTheMusical.Diagrams.Wsdl;
using SplashTheMusical.Diagrams.Xsd;

namespace SplashTheMusical;

/// <summary>
/// The modules of the schema types that <see cref="Mermaid.CoreModules"/> leaves out, so a host that draws none of them
/// does not carry them. A host adds the ones it draws to its <see cref="Mermaid"/>, as in
/// <c>new Mermaid(modules: [SchemaModules.Avro])</c>, or every one with <see cref="All"/>.
/// </summary>
/// <remarks>
/// A source of one of these types in a <see cref="Mermaid"/> without its module is an error that names the module to add.
/// </remarks>
public static class SchemaModules
{
	/// <summary>The diagram type <c>avro</c>: an Avro schema, drawn one level at a time after the keyword line <c>avro</c>.</summary>
	public static IDiagramModule Avro => AvroModule.Instance;

	/// <summary>The diagram type <c>graphql</c>: a GraphQL schema, drawn one level at a time after the keyword line <c>graphql</c>.</summary>
	public static IDiagramModule GraphQL => GraphQLModule.Instance;

	/// <summary>The diagram type <c>protobuf</c>: a <c>.proto</c> file, drawn one level at a time after the keyword line <c>protobuf</c>.</summary>
	public static IDiagramModule Protobuf => ProtobufModule.Instance;

	/// <summary>The diagram type <c>sql</c>: the tables of a SQL file, drawn as an ER diagram after the keyword line <c>sql</c>.</summary>
	public static IDiagramModule Sql => SqlModule.Instance;

	/// <summary>The diagram type <c>xsd</c>: an XML Schema, drawn one level at a time after the keyword line <c>xsd</c>.</summary>
	public static IDiagramModule Xsd => XsdModule.Instance;

	/// <summary>The diagram type <c>wsdl</c>: a WSDL 1.1 document, drawn one level at a time after the keyword line <c>wsdl</c>.</summary>
	public static IDiagramModule Wsdl => WsdlModule.Instance;

	/// <summary>Every module of this class.</summary>
	public static IReadOnlyList<IDiagramModule> All => BuildAll();

	private static IReadOnlyList<IDiagramModule> BuildAll()
	{
		List<IDiagramModule> modules = [Avro, GraphQL, Protobuf, Sql, Xsd, Wsdl];
		return modules.AsReadOnly();
	}
}
