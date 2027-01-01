namespace SplashTheMusical.Tests.Wsdl;

/// <summary>What the reader of a WSDL refuses and warns of, each at its place.</summary>
public class WsdlProblemTests
{
	private const string Start = "A WSDL 1.1 document starts with the element 'definitions' of the namespace 'http://schemas.xmlsoap.org/wsdl/'";

	[VerifyTest]
	[Row("wsdl", "1:5: error: " + Start + ".")]
	[Row("wsdl\n <!-- a -->", "2:12: error: The text holds no element.")]
	[Row("wsdl\n<definitions/>", "2:1: error: " + Start + ", not with 'definitions' of no namespace.")]
	[Row("wsdl\n<s:schema xmlns:s=\"http://www.w3.org/2001/XMLSchema\"/>", "2:1: error: " + Start + ", not with 's:schema' of the namespace 'http://www.w3.org/2001/XMLSchema'.")]
	[Row("wsdl\n<!DOCTYPE a>\n<a/>", "2:1: error: STM does not read a document type declaration, '<!DOCTYPE'.")]
	public void ASourceThatIsNoWsdlIsRefused(string source, string error) => Refuses(source, error);

	[VerifyTest]
	[Row("http://www.w3.org/ns/wsdl")]
	[Row("http://www.w3.org/2006/01/wsdl")]
	public void Wsdl2IsAProblemThatSaysWhichVersionIsRead(string space) =>
		Refuses(
			$"wsdl\n<description xmlns=\"{space}\"/>",
			"2:1: error: This is a WSDL 2.0 document, and STM reads WSDL 1.1, which starts with the element 'definitions' of the namespace 'http://schemas.xmlsoap.org/wsdl/'.");

	[VerifyTest]
	[Row("<w:message/>", "3:1: error: The 'message' has no name.")]
	[Row("<w:message name=\"m\"><w:part type=\"xs:int\"/></w:message>", "3:21: error: The 'part' has no name.")]
	[Row("<w:binding name=\"b\"/>", "3:1: error: The 'binding' needs the attribute 'type', which names a port type.")]
	[Row("<w:service name=\"s\"><w:port name=\"p\"/></w:service>", "3:21: error: The 'port' needs the attribute 'binding', which names a binding.")]
	[Row("<w:portType name=\"p\"><w:operation name=\"o\"><w:input/></w:operation></w:portType>", "3:44: error: The 'input' needs the attribute 'message', which names a message.")]
	[Row("<w:portType name=\"p\"><w:operation name=\"o\"><w:fault message=\"t:m\"/></w:operation></w:portType>", "3:44: error: The 'fault' has no name.")]
	[Row("<w:port name=\"p\" binding=\"t:b\"/>", "3:1: error: 'w:port' does not stand in 'w:definitions', which holds import, types, message, portType, binding, service.")]
	[Row("<message name=\"m\"/>", "3:1: error: 'message' has no namespace. An element of WSDL has the namespace 'http://schemas.xmlsoap.org/wsdl/'.")]
	[Row("<w:types><xs:element name=\"e\"/></w:types>", "3:10: error: 'xs:element' does not stand in 'w:types', which holds schema elements of XML Schema.")]
	[Row("<w:types><xs:schema><xs:element/></xs:schema></w:types>", "3:21: error: The 'element' has no name.")]
	[Row("<w:message name=\"m\">", "4:1: error: Expected '</w:message>', the end of the element of line 3, not '</w:definitions>'.")]
	public void AComponentThatNoLevelCanShowIsRefused(string body, string error) => Refuses(WsdlText.Definitions(body), error);

	[VerifyTest]
	[Row("<w:message name=\"m\" nam=\"a\"/>", "3:21: warning: The 'message' has no attribute 'nam' here, so it does nothing.")]
	[Row("<w:message name=\"m\"/><w:message name=\"m\"/>", "3:22: warning: The file already has the message 'm', so this one is not drawn.")]
	[Row("<w:message name=\"m\">text</w:message>", "3:1: warning: The 'message' holds text, which stands only in documentation.")]
	[Row("<w:message name=\"m\"><w:part name=\"p\"/></w:message>", "3:21: warning: The part 'p' has neither an element nor a type, so it opens nothing.")]
	[Row("<w:message name=\"m\"><w:part name=\"p\" a:kind=\"c\"/></w:message>", "")]
	[Row("<w:message name=\"m\"><w:part name=\"p\" type=\"xs:int\" element=\"a:e\"/></w:message>", "3:44: warning: The part 'p' has an element and a type, so only the element is taken.\n3:61: warning: The element 'a:e' is not defined in this file, so it opens nothing.")]
	[Row("<w:message name=\"m\"><w:part name=\"p\" type=\"c:T\"/></w:message>", "3:44: warning: The prefix 'c' is not declared, so 'c:T' opens nothing. An element around its use declares it with 'xmlns:c'.")]
	[Row("<w:portType name=\"p\"><w:operation name=\"o\"/></w:portType>", "3:22: warning: The operation 'o' has neither an input nor an output.")]
	[Row("<w:message name=\"m\"/><w:portType name=\"p\"><w:operation name=\"o\"><w:input message=\"t:m\"/><w:input message=\"t:m\"/></w:operation></w:portType>", "3:89: warning: The operation 'o' already has an input, so this one is not drawn.")]
	[Row("<w:message name=\"m\"/><w:portType name=\"p\"><w:operation name=\"o\"><w:input message=\"m\"/></w:operation></w:portType>", "3:83: warning: The message 'm' has no namespace here, and the file defines one of this name in its target namespace 'urn:t'. Write it with a prefix of that namespace.")]
	[Row("<w:portType name=\"p\"><w:operation name=\"o\"><w:input message=\"t:m\"/><w:output message=\"t:m\"/></w:operation></w:portType>", "3:62: warning: The message 't:m' is not defined in this file, so it opens nothing.")]
	[Row("<w:binding name=\"b\" type=\"a:p\"/>", "3:27: warning: The port type 'a:p' is not defined in this file, so it opens nothing.")]
	[Row("<w:import namespace=\"urn:a\" location=\"a.wsdl\"/><w:binding name=\"b\" type=\"a:p\"/>", "3:1: warning: STM reads one text and fetches nothing, so what 'a.wsdl' defines is not drawn.")]
	[Row("<w:import namespace=\"urn:a\"/>", "3:1: warning: STM reads one text and fetches nothing, so what the namespace 'urn:a' defines is not drawn.")]
	[Row("<w:types><a:grammar/></w:types>", "3:10: warning: STM reads the 'schema' elements of the namespace 'http://www.w3.org/2001/XMLSchema' here, so 'a:grammar' is not drawn.")]
	[Row("<a:policy><a:b/></a:policy><w:documentation><b>Bold</b></w:documentation>", "")]
	public void WhatALevelCanStillShowIsAWarning(string body, string warnings)
	{
		WsdlText.Read(WsdlText.Definitions(body), out var found).Should().NotBeNull();
		found.Should().Equal(warnings.Length == 0 ? [] : warnings.Split('\n'));
	}

	private const string A = "<xs:schema targetNamespace=\"urn:a\"><xs:element name=\"e\" type=\"b:T\"/></xs:schema>";

	private const string B = "<xs:schema targetNamespace=\"urn:b\"><xs:simpleType name=\"T\"><xs:list itemType=\"xs:int\"/></xs:simpleType></xs:schema>";

	[VerifyTest]
	public void ASchemaFindsTheTypesOfAnotherOneByAnImportWithoutALocation()
	{
		Problems(A.Replace("<xs:element", "<xs:import namespace=\"urn:b\"/><xs:element", StringComparison.Ordinal) + B).Should().BeEmpty();
		Problems(A + B).Should().Equal(["3:72: warning: The namespace 'urn:b' of the type 'b:T' is not imported. STM finds the type, and XML Schema needs an 'import' of its namespace in this schema."]);
		Problems(A).Should().Equal(["3:72: warning: The namespace 'urn:b' of the type 'b:T' is not imported, so it opens nothing."]);
		Problems(A.Replace("<xs:element", "<xs:import namespace=\"urn:b\"/><xs:element", StringComparison.Ordinal).Replace("b:T", "b:U", StringComparison.Ordinal) + B)
			.Should().Equal(["3:102: warning: The schema of the namespace 'urn:b' defines no type 'U', so 'b:U' opens nothing."]);
		Problems(A.Replace("<xs:element", "<xs:import namespace=\"urn:b\" schemaLocation=\"b.xsd\"/><xs:element", StringComparison.Ordinal).Replace("b:T", "b:U", StringComparison.Ordinal) + B)
			.Should().Equal(["3:45: warning: STM reads one text and fetches nothing, so what 'b.xsd' defines is not drawn."]);
	}

	private static string[] Problems(string schemas)
	{
		WsdlText.Read(WsdlText.Schemas(schemas), out var found).Should().NotBeNull();
		return found;
	}

	private static void Refuses(string source, params string[] problems)
	{
		WsdlText.Read(source, out var found).Should().BeNull();
		found.Should().Equal(problems);
	}
}
