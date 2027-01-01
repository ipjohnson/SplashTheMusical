using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddProtobuf(List<DocumentGenerator> all) =>
		all.Add(new("protobuf", ProtobufGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
