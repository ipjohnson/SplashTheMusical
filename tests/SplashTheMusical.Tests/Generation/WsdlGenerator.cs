using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams.Wsdl;
using SplashTheMusical.Diagrams.Xsd;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random WSDLs, read by the parser as a host's text would be: schemas, messages, port types, bindings and services, whose
/// references are names from a small list, so they name each other, another file or nothing. Names repeat, as those of
/// overloaded operations do. Some documents get a front matter title.
/// </summary>
internal static class WsdlGenerator
{
	private static readonly Gen<string> Name = Gen.OneOf("t:N0", "t:N1", "t:N2", "N1", "o:Far", "none:N1");

	private static readonly Gen<string> Type = Gen.OneOf("xs:string", "a:T0", "b:T0", "b:T1", "o:Far", "a:none");

	private static readonly Gen<string> Note = GenText.Line.Select(t => $"<w:documentation>{t.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal)}</w:documentation>").OrNull().Select(t => t ?? "");

	private static readonly Gen<string> Schema =
		from space in Gen.OneOf("urn:a", "urn:b")
		from import in Gen.OneOf("", "<xs:import namespace='urn:b'/>", "<xs:import namespace='urn:o' schemaLocation='o.xsd'/>")
		from types in Type.Array[0, 3]
		select $"<xs:schema targetNamespace='{space}'>{import}{string.Concat(types.Select((t, i) => $"<xs:element name='E{i}' type='{t}'/><xs:complexType name='T{i}'><xs:sequence><xs:element name='f' type='{t}'/></xs:sequence></xs:complexType>"))}</xs:schema>";

	private static readonly Gen<string> Part =
		from type in Type
		from form in Gen.Int[0, 3]
		from note in Note
		select form switch
		{
			0 => $"<w:part name='p' element='{type.Replace(":T", ":E", StringComparison.Ordinal)}'>{note}</w:part>",
			1 => "<w:part name='q'/>",
			_ => $"<w:part name='p' type='{type}'/>",
		};

	private static readonly Gen<string> Operation =
		from input in Name
		from output in Name
		from form in Gen.Int[0, 5]
		from name in Gen.OneOf("O", "P", "binding", "one-way")
		from note in Note
		select $"<w:operation name='{name}'>{note}" + form switch
		{
			0 => $"<w:input message='{input}'/>",
			1 => $"<w:output message='{output}'/>",
			2 => $"<w:output message='{output}'/><w:input name='I' message='{input}'/>",
			3 => "",
			_ => $"<w:input message='{input}'/><w:output message='{output}'/><w:fault name='F' message='{input}'/>",
		} + "</w:operation>";

	private static readonly Gen<string> Protocol = Gen.OneOf(
		"", "<soap:binding style='rpc' transport='urn:mail'/>", "<soap:binding/>", "<http:binding verb='POST'/>", "<o:binding/>");

	// {#} is the number of the component among those of its kind.
	private static readonly Gen<string> Component =
		from note in Note
		from name in Name
		from parts in Part.Array[0, 3]
		from operations in Operation.Array[0, 3]
		from protocol in Protocol
		from form in Gen.Int[0, 5]
		select form switch
		{
			0 or 1 => $"<w:message name='N#'>{note}{string.Concat(parts)}</w:message>",
			2 => $"<w:portType name='N#'>{note}{string.Concat(operations)}</w:portType>",
			3 => $"<w:binding name='N#' type='{name}'>{note}{protocol}<w:operation name='O'><soap:operation soapAction='urn:o' style='document'/><w:input/></w:operation></w:binding>",
			_ => $"<w:service name='N#'>{note}<w:port name='p' binding='{name}'><soap:address location='https://shop.example'/></w:port><w:port name='p' binding='t:N1'/></w:service>",
		};

	public static Gen<WsdlDocument> Document { get; } =
		from schemas in Schema.Array[0, 3]
		from components in Component.Array[0, 8]
		from start in Gen.OneOf("", "<?xml version='1.0'?>\n", "<!-- A service -->\r\n")
		from import in Gen.OneOf("", "<w:import namespace='urn:o' location='far.wsdl'/>")
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\r\n\n")
		select Parse(
			$"wsdl\n{start}<w:definitions xmlns:w='{WsdlReader.Namespace}' xmlns:xs='{XsdReader.Namespace}' xmlns:soap='http://schemas.xmlsoap.org/wsdl/soap/' xmlns:http='http://schemas.xmlsoap.org/wsdl/http/' "
			+ $"xmlns:t='urn:t' xmlns:a='urn:a' xmlns:b='urn:b' xmlns:o='urn:o' targetNamespace='urn:t'>\n{import}<w:types>{string.Concat(schemas)}</w:types>\n{Numbered(components)}\n</w:definitions>{end}",
			title);

	private static string Numbered(string[] parts) =>
		string.Join("\n", parts.Select((p, i) => p.Replace("N#'", "N" + (i % 4).ToString(CultureInfo.InvariantCulture) + "'", StringComparison.Ordinal)));

	private static WsdlDocument Parse(string text, string? title)
	{
		var document = (WsdlDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
