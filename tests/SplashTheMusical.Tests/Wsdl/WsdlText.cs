using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Wsdl;

namespace SplashTheMusical.Tests.Wsdl;

/// <summary>Small WSDLs for what no case of the corpus has, and the problems the reader finds.</summary>
internal static class WsdlText
{
	/// <summary>The line of the keyword and the start tag, so that the first line of <paramref name="body"/> is line 3.</summary>
	public static string Definitions(string body) =>
		"wsdl\n<w:definitions xmlns:w=\"http://schemas.xmlsoap.org/wsdl/\" xmlns:soap=\"http://schemas.xmlsoap.org/wsdl/soap/\" "
		+ "xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:t=\"urn:t\" xmlns:a=\"urn:a\" xmlns:b=\"urn:b\" targetNamespace=\"urn:t\">\n" + body + "\n</w:definitions>";

	/// <summary>A source with the schemas <paramref name="schemas"/> under <c>types</c>, the first on line 3, and one message with the part <paramref name="part"/> on the last line but one.</summary>
	public static string Schemas(string schemas, string part = "") =>
		Definitions($"<w:types>{schemas}</w:types>\n<w:message name=\"M\">{part}</w:message>");

	public static WsdlDocument? Read(string source, out string[] problems)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var document = WsdlReader.Read(source, new DiagramParseContext(WsdlDocument.Type, 0, ResourceLimits.Default with { RenderDeadline = null }, diagnostics));
		problems = [.. diagnostics.Select(d => d.ToString())];
		return document;
	}
}
