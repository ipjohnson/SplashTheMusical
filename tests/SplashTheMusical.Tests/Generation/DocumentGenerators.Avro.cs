using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddAvro(List<DocumentGenerator> all) =>
		all.Add(new("avro", AvroGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
