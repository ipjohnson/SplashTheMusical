using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddJsonSchema(List<DocumentGenerator> all) =>
		all.Add(new("jsonschema", JsonSchemaGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
