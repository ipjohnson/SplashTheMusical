using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>
/// The module of the diagram type <c>graphql</c>, STM's own: a GraphQL schema, drawn one level at a time.
/// <see cref="GraphQLLevels"/> maps the schema onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class GraphQLModule : LevelModule<GraphQLDocument>
{
	/// <summary>The instance of <see cref="SchemaModules.GraphQL"/>.</summary>
	internal static GraphQLModule Instance { get; } = new();

	public override string DiagramType => GraphQLDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, GraphQLDocument.Type);

	protected override GraphQLDocument? AsDocument(MermaidDocument document) => document as GraphQLDocument;

	public override GraphQLDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => GraphQLReader.Read(source, context);

	public override void Write(GraphQLDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(GraphQLDocument.Type).Append('\n').Append(document.Text);
	}

	protected override LevelTree Tree(GraphQLDocument document, ResourceLimits limits, Checkpoint checkpoint) => GraphQLLevels.Build(document);
}
