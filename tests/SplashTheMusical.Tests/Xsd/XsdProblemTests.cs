namespace SplashTheMusical.Tests.Xsd;

/// <summary>What the reader of an XML Schema refuses and warns of, each at its place.</summary>
public class XsdProblemTests
{
	private const string Xs = "xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"";

	[VerifyTest]
	[Row("xsd a", "1:5: error: The keyword line holds only 'xsd', and the schema starts on the next line.")]
	[Row("xsd", "1:4: error: An XML Schema starts with the element 'schema' of the namespace 'http://www.w3.org/2001/XMLSchema'.")]
	[Row("xsd\n\n ", "2:1: error: An XML Schema starts with the element 'schema' of the namespace 'http://www.w3.org/2001/XMLSchema'.")]
	[Row("xsd\n<schema/>", "2:1: error: An XML Schema starts with the element 'schema' of the namespace 'http://www.w3.org/2001/XMLSchema', not with 'schema' of no namespace.")]
	[Row("xsd\n<s:schema xmlns:s=\"http://www.w3.org/2000/10/XMLSchema\"/>", "2:1: error: An XML Schema starts with the element 'schema' of the namespace 'http://www.w3.org/2001/XMLSchema', not with 's:schema' of the namespace 'http://www.w3.org/2000/10/XMLSchema'.")]
	[Row("xsd\n<xs:element " + Xs + "/>", "2:1: error: An XML Schema starts with the element 'schema' of the namespace 'http://www.w3.org/2001/XMLSchema', not with 'xs:element' of the namespace 'http://www.w3.org/2001/XMLSchema'.")]
	public void ASourceThatIsNoSchemaIsRefused(string source, string error) => Refuses(source, error);

	[VerifyTest]
	[Row("<xs:element name=\"a\" type=\"xs:string\">\n<xs:element name=\"b\" type=\"xs:string\"/>", "5:1: error: Expected '</xs:element>', the end of the element of line 3, not '</xs:schema>'.")]
	[Row("<xs:element name=\"a\"\n  type=xs:string/>", "4:8: error: Expected a value in quotes, not 'xs:string'.")]
	[Row("<xs:element name=\"a\"/>\n<xsd:element name=\"b\"/>\n<xs:element name=c/>", "4:2: error: The prefix 'xsd' is not declared. An element around its use declares it with 'xmlns:xsd'.")]
	[Row("<xs:annotation><xs:documentation>Salt & pepper</xs:documentation></xs:annotation>", "3:39: error: An '&' starts a reference, such as '&lt;', which ends with ';'. Write '&amp;' for the character '&'.")]
	public void AMalformedSchemaIsRefusedAtItsFirstMistake(string body, string error) => Refuses(XsdText.Schema(body), error);

	[VerifyTest]
	[Row("<xs:elemnt name=\"a\"/>", "3:1: error: 'xs:elemnt' does not stand in 'xs:schema', which holds element, attribute, simpleType, complexType, group and attributeGroup.")]
	[Row("<xs:sequence/>", "3:1: error: 'xs:sequence' does not stand in 'xs:schema', which holds element, attribute, simpleType, complexType, group and attributeGroup.")]
	[Row("<t:element name=\"a\"/>", "3:1: error: 't:element' is no element of XML Schema, whose namespace is 'http://www.w3.org/2001/XMLSchema'. An element of another one stands only in appinfo or documentation.")]
	[Row("<element name=\"a\"/>", "3:1: error: 'element' is no element of XML Schema, whose namespace is 'http://www.w3.org/2001/XMLSchema'. An element of another one stands only in appinfo or documentation.")]
	[Row("<xs:annotation><xs:doc/></xs:annotation>", "3:16: error: 'xs:doc' does not stand in 'xs:annotation', which holds appinfo and documentation.")]
	[Row("<xs:element/>", "3:1: error: The 'element' has no name.")]
	[Row("<xs:element name=\" \"/>", "3:1: error: The 'element' has no name.")]
	[Row("<xs:attribute/>", "3:1: error: The 'attribute' has no name.")]
	[Row("<xs:complexType/>", "3:1: error: The 'complexType' has no name.")]
	[Row("<xs:simpleType><xs:list itemType=\"xs:int\"/></xs:simpleType>", "3:1: error: The 'simpleType' has no name.")]
	[Row("<xs:group><xs:all/></xs:group>", "3:1: error: The 'group' has no name.")]
	[Row("<xs:attributeGroup/>", "3:1: error: The 'attributeGroup' has no name.")]
	[Row("<xs:group name=\"a\"/>", "3:1: error: The group 'a' holds none of all, choice and sequence.")]
	[Row("<xs:group name=\"a\"><xs:element name=\"b\"/></xs:group>", "3:20: error: 'xs:element' does not stand in 'xs:group', which holds all, choice and sequence.")]
	[Row("<xs:attributeGroup name=\"a\"><xs:element name=\"b\"/></xs:attributeGroup>", "3:29: error: 'xs:element' does not stand in 'xs:attributeGroup', which holds attribute, attributeGroup and anyAttribute.")]
	[Row("<xs:element name=\"a\"><xs:sequence/></xs:element>", "3:22: error: 'xs:sequence' does not stand in 'xs:element', which holds simpleType, complexType, alternative, unique, key and keyref.")]
	[Row("<xs:attribute name=\"a\"><xs:complexType/></xs:attribute>", "3:24: error: 'xs:complexType' does not stand in 'xs:attribute', which holds simpleType.")]
	public void AWrongComponentIsRefused(string body, string errors) => Refuses(XsdText.Schema(body), errors.Split('\n'));

	[VerifyTest]
	[Row("<xs:element name=\"b\"/>", "3:26: error: 'xs:element' does not stand in 'xs:complexType', which holds simpleContent, complexContent, group, all, choice, sequence, attribute, attributeGroup and anyAttribute.")]
	[Row("<xs:sequence><xs:attribute name=\"b\"/></xs:sequence>", "3:39: error: 'xs:attribute' does not stand in 'xs:sequence', which holds element, group, choice, sequence, all and any.")]
	[Row("<xs:sequence>\n<xs:element type=\"xs:int\"/></xs:sequence>", "4:1: error: The 'element' needs a 'name' or a 'ref'.")]
	[Row("<xs:sequence>\n<xs:element ref=\"xs:int\"><xs:simpleType/></xs:element></xs:sequence>", "4:26: error: 'xs:simpleType' does not stand in 'xs:element', which holds only an annotation, because it has a 'ref'.")]
	[Row("<xs:sequence>\n<xs:group/></xs:sequence>", "4:1: error: The 'group' needs the attribute 'ref' here.")]
	[Row("<xs:sequence>\n<xs:any><xs:element name=\"b\"/></xs:any></xs:sequence>", "4:9: error: 'xs:element' does not stand in 'xs:any', which holds only an annotation.")]
	[Row("<xs:attribute/>", "3:26: error: The 'attribute' needs a 'name' or a 'ref'.")]
	[Row("<xs:attributeGroup/>", "3:26: error: The 'attributeGroup' needs the attribute 'ref' here.")]
	[Row("<xs:complexContent/>", "3:26: error: The 'complexContent' holds neither a restriction nor an extension, which name its base.")]
	[Row("<xs:simpleContent><xs:list/></xs:simpleContent>", "3:44: error: 'xs:list' does not stand in 'xs:simpleContent', which holds restriction and extension.")]
	[Row("<xs:complexContent><xs:extension/></xs:complexContent>", "3:45: error: The 'extension' needs the attribute 'base'.")]
	[Row("<xs:complexContent>\n<xs:restriction base=\"xs:anyType\"><xs:length value=\"1\"/></xs:restriction></xs:complexContent>", "4:35: error: 'xs:length' does not stand in 'xs:restriction', which holds group, all, choice, sequence, attribute, attributeGroup and anyAttribute.")]
	[Row("<xs:simpleContent>\n<xs:extension base=\"xs:int\"><xs:sequence/></xs:extension></xs:simpleContent>", "4:29: error: 'xs:sequence' does not stand in 'xs:extension', which holds attribute, attributeGroup and anyAttribute.")]
	[Row("<xs:simpleContent>\n<xs:restriction base=\"t:a\"><xs:sequence/></xs:restriction></xs:simpleContent>", "4:28: error: 'xs:sequence' does not stand in 'xs:restriction', which holds simpleType, facets, attribute, attributeGroup and anyAttribute.")]
	public void AWrongPartOfAComplexTypeIsRefused(string content, string errors) =>
		Refuses(XsdText.Schema("<xs:complexType name=\"a\">" + content + "</xs:complexType>"), errors.Split('\n'));

	[VerifyTest]
	[Row("", "3:1: error: The 'simpleType' holds none of restriction, list and union, which give its values.")]
	[Row("<xs:restriction/>", "3:25: error: The 'restriction' needs the attribute 'base' or a 'simpleType' in it.")]
	[Row("<xs:list/>", "3:25: error: The 'list' needs the attribute 'itemType' or a 'simpleType' in it.")]
	[Row("<xs:union memberTypes=\"\"/>", "3:25: error: The 'union' needs the attribute 'memberTypes' or a 'simpleType' in it.")]
	[Row("<xs:list itemType=\"xs:int\"><xs:union/></xs:list>", "3:52: error: 'xs:union' does not stand in 'xs:list', which holds simpleType.")]
	[Row("<xs:union memberTypes=\"xs:int\"><xs:list/></xs:union>", "3:56: error: 'xs:list' does not stand in 'xs:union', which holds simpleType.")]
	[Row("<xs:restriction base=\"xs:int\">\n<xs:max value=\"3\"/></xs:restriction>", "4:1: error: 'xs:max' does not stand in 'xs:restriction', which holds simpleType and facets, such as enumeration and maxLength.")]
	[Row("<xs:restriction base=\"xs:int\">\n<enumeration value=\"3\"/></xs:restriction>", "4:1: error: 'enumeration' is no element of XML Schema, whose namespace is 'http://www.w3.org/2001/XMLSchema'. An element of another one stands only in appinfo or documentation.")]
	[Row("<xs:restriction base=\"xs:int\">\n<xs:enumeration/></xs:restriction>", "4:1: error: The 'enumeration' has no value.")]
	public void AWrongPartOfASimpleTypeIsRefused(string derivation, string error) =>
		Refuses(XsdText.Schema("<xs:simpleType name=\"a\">" + derivation + "</xs:simpleType>"), error);

	[VerifyTest]
	public void EachWrongComponentOfASchemaIsAProblemInTheOrderOfTheSource() =>
		Refuses(
			XsdText.Schema("<xs:element nam=\"a\"/>\n<xs:complexType name=\"b\"><xs:seq/></xs:complexType>\n<xs:simpleType name=\"c\"/>\n<xs:element name=\"d\" type=\"t:none\"/>"),
			"3:1: error: The 'element' has no name.",
			"3:13: warning: The 'element' has no attribute 'nam' here, so it does nothing.",
			"4:26: error: 'xs:seq' does not stand in 'xs:complexType', which holds simpleContent, complexContent, group, all, choice, sequence, attribute, attributeGroup and anyAttribute.",
			"5:1: error: The 'simpleType' holds none of restriction, list and union, which give its values.");

	[VerifyTest]
	[Row("<xs:element name=\"a\" minOccurs=\"0\"/>", "3:22: warning: The 'element' has no attribute 'minOccurs' here, so it does nothing.")]
	[Row("<xs:element name=\"a\" t:b=\"0\"/>")]
	[Row("<xs:element name=\"a b\"/>", "3:19: warning: 'a b' is not a name XML Schema allows. A name starts with a letter or _ and holds letters, digits, '.', '-' and '_'.")]
	[Row("<xs:element name=\"1a\"/>", "3:19: warning: '1a' is not a name XML Schema allows. A name starts with a letter or _ and holds letters, digits, '.', '-' and '_'.")]
	[Row("<xs:element name=\"a\">b</xs:element>", "3:1: warning: The 'element' holds text, which stands only in appinfo or documentation.")]
	[Row("<xs:element name=\"a\" nillable=\"yes\"/>", "3:32: warning: Expected 'true' or 'false' for 'nillable'.")]
	[Row("<xs:element name=\"a\" type=\"\"/>", "3:27: warning: The attribute 'type' names no type.")]
	[Row("<xs:element name=\"a\" type=\"xs:int xs:long\"/>", "3:35: warning: The attribute 'type' holds one name, so only 'xs:int' is taken.")]
	[Row("<xs:element name=\"a\" default=\"1\" fixed=\"2\"/>", "3:34: warning: The 'element' has both a default and a fixed value, and XML Schema allows one of them.")]
	[Row("<xs:element name=\"a\" type=\"xs:int\"><xs:complexType/></xs:element>", "3:36: warning: The 'element' already has a type, so this 'complexType' is not drawn.")]
	[Row("<xs:element name=\"a\"/>\n<xs:element name=\"a\"/>", "4:1: warning: The schema already has the element 'a', so this one is not drawn.")]
	[Row("<xs:complexType name=\"a\"/>\n<xs:simpleType name=\"a\"><xs:list itemType=\"xs:int\"/></xs:simpleType>", "4:1: warning: The schema already has the type 'a', so this one is not drawn.")]
	[Row("<xs:attributeGroup name=\"a\"/>\n<xs:attributeGroup name=\"a\"/>", "4:1: warning: The schema already has the attribute group 'a', so this one is not drawn.")]
	[Row("<xs:simpleType name=\"a\"><xs:list itemType=\"xs:int\"/><xs:union memberTypes=\"xs:int\"/></xs:simpleType>", "3:53: warning: The 'simpleType' already has its 'list', so this 'union' is not drawn.")]
	[Row("<xs:simpleType name=\"a\"><xs:restriction base=\"xs:string\">\n<xs:length value=\"1\"/><xs:length value=\"2\"/></xs:restriction></xs:simpleType>", "4:23: warning: The 'restriction' already has a 'length', so this one is not drawn.")]
	public void WhatALevelCanStillShowIsAWarning(string body, string warnings = "") => Warns(body, warnings);

	[VerifyTest]
	[Row("<xs:sequence/><xs:choice/>", "3:40: warning: The 'complexType' already has its 'sequence', so this 'choice' is not drawn.")]
	[Row("<xs:anyAttribute/><xs:anyAttribute/>", "3:44: warning: The 'complexType' already has an 'anyAttribute', so this one is not drawn.")]
	[Row("<xs:anyAttribute processContents=\"all\"/>", "3:60: warning: Expected 'strict', 'lax' or 'skip' for 'processContents'.")]
	[Row("<xs:attribute name=\"b\" use=\"must\"/>", "3:54: warning: Expected 'optional', 'required' or 'prohibited' for 'use'.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" minOccurs=\"2\"/></xs:sequence>", "4:33: warning: The 'element' occurs at least 2 times and at most 1, which is less.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" minOccurs=\"10\" maxOccurs=\"9\"/></xs:sequence>", "4:33: warning: The 'element' occurs at least 10 times and at most 9, which is less.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" maxOccurs=\"*\"/></xs:sequence>", "4:33: warning: Expected a whole number or 'unbounded' for 'maxOccurs', so 1 is taken.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" minOccurs=\"unbounded\"/></xs:sequence>", "4:33: warning: Expected a whole number for 'minOccurs', so 1 is taken.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" minOccurs=\"-1\"/></xs:sequence>", "4:33: warning: Expected a whole number for 'minOccurs', so 1 is taken.")]
	[Row("<xs:sequence>\n<xs:element name=\"b\" abstract=\"true\"><xs:annotation x=\"1\"/></xs:element></xs:sequence>", "4:22: warning: The 'element' has no attribute 'abstract' here, so it does nothing.\n4:53: warning: The 'annotation' has no attribute 'x' here, so it does nothing.")]
	[Row("<xs:attribute ref=\"t:b\" name=\"c\" type=\"xs:int\"/></xs:complexType><xs:attribute name=\"b\"/><xs:complexType name=\"d\">", "3:50: warning: The 'attribute' has both a 'name' and a 'ref', so the name does nothing.\n3:59: warning: The 'attribute' has the type of what its 'ref' names, so this one does nothing.")]
	public void WhatALevelCanStillShowOfAComplexTypeIsAWarning(string content, string warnings) =>
		Warns("<xs:complexType name=\"a\">" + content + "</xs:complexType>", warnings);

	[VerifyTest]
	[Row("<xs:element name=\"a\" type=\"t:b\"/>", "3:28: warning: The type 't:b' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"t:b\"/><xs:element name=\"c\" type=\"t:b\"/>", "3:28: warning: The type 't:b' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"t:a\"/>", "3:28: warning: The type 't:a' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"xs:strng\"/>", "3:28: warning: XML Schema defines no type 'strng', so 'xs:strng' opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"u:b\"/>", "3:28: warning: The prefix 'u' is not declared, so 'u:b' opens nothing. An element around its use declares it with 'xmlns:u'.")]
	[Row("<xs:element name=\"a\" type=\"u:b\" xmlns:u=\"urn:u\"/>", "3:28: warning: The namespace 'urn:u' of the type 'u:b' is not imported, so it opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"b\"/>", "3:28: warning: The type 'b' has no namespace here, and the schema imports nothing without one, so it opens nothing.")]
	[Row("<xs:element name=\"a\" type=\"b\"/><xs:complexType name=\"b\"/>", "3:28: warning: The type 'b' has no namespace here, and the schema defines one of this name in its target namespace 'urn:t'. Write it with a prefix of that namespace.")]
	[Row("<xs:element name=\"a\" type=\"b\" xmlns=\"urn:t\"/><xs:complexType name=\"b\"/>")]
	[Row("<xs:element name=\"a\" type=\"string\" xmlns=\"http://www.w3.org/2001/XMLSchema\"/>")]
	[Row("<xs:element name=\"a\" substitutionGroup=\"t:b t:a\"/>", "3:41: warning: The element 't:b' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:simpleType name=\"a\"><xs:union memberTypes=\"xs:int  t:b\"/></xs:simpleType>", "3:56: warning: The type 't:b' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:attributeGroup name=\"a\"><xs:attribute ref=\"t:b\"/><xs:attributeGroup ref=\"t:c\"/></xs:attributeGroup>", "3:48: warning: The attribute 't:b' is not defined in this schema, so it opens nothing.\n3:78: warning: The attribute group 't:c' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:group name=\"a\"><xs:sequence><xs:group ref=\"t:b\"/><xs:element ref=\"t:c\"/></xs:sequence></xs:group>", "3:48: warning: The group 't:b' is not defined in this schema, so it opens nothing.\n3:71: warning: The element 't:c' is not defined in this schema, so it opens nothing.")]
	public void ANameThatStandsForNothingIsAWarning(string body, string warnings = "") => Warns(body, warnings);

	[VerifyTest]
	[Row("<xs:include schemaLocation=\"b.xsd\"/>\n<xs:element name=\"a\" type=\"t:b\"/>", "3:1: warning: STM reads one text and fetches nothing, so what 'b.xsd' defines is not drawn.")]
	[Row("<xs:include/>", "3:1: warning: The 'include' has no schemaLocation, and STM reads one text, so what it stands for is not drawn.")]
	[Row("<xs:import namespace=\"urn:u\" schemaLocation=\"u.xsd\"/>\n<xs:element name=\"a\" type=\"u:b\" xmlns:u=\"urn:u\"/>", "3:1: warning: STM reads one text and fetches nothing, so what 'u.xsd' defines is not drawn.")]
	[Row("<xs:import namespace=\"urn:u\"/>", "3:1: warning: STM reads one text and fetches nothing, so what the namespace 'urn:u' defines is not drawn.")]
	[Row("<xs:import/>\n<xs:element name=\"a\" type=\"b\"/>", "3:1: warning: STM reads one text and fetches nothing, so what has no namespace is not drawn.")]
	[Row("<xs:import namespace=\"urn:u\"/>\n<xs:element name=\"a\" type=\"t:b\"/>", "3:1: warning: STM reads one text and fetches nothing, so what the namespace 'urn:u' defines is not drawn.\n4:28: warning: The type 't:b' is not defined in this schema, so it opens nothing.")]
	[Row("<xs:redefine schemaLocation=\"b.xsd\"/>\n<xs:element name=\"a\" type=\"t:b\"/>", "3:1: warning: STM reads one text and fetches nothing, so what 'b.xsd' defines is not drawn.")]
	[Row("<xs:override schemaLocation=\"b.xsd\"><xs:element name=\"a\" type=\"t:b\"/></xs:override>", "3:1: warning: STM reads one text and fetches nothing, so what 'b.xsd' defines is not drawn.")]
	public void AnotherFileIsAWarningAndANameItGivesIsNoProblem(string body, string warnings = "") => Warns(body, warnings);

	[VerifyTest]
	public void ARedefineHoldsNoElement() =>
		Refuses(
			XsdText.Schema("<xs:redefine schemaLocation=\"b.xsd\"><xs:element name=\"a\"/></xs:redefine>"),
			"3:1: warning: STM reads one text and fetches nothing, so what 'b.xsd' defines is not drawn.",
			"3:37: error: 'xs:element' does not stand in 'xs:redefine', which holds simpleType, complexType, group and attributeGroup.");

	[VerifyTest]
	public void ATypeThatIsItsOwnBaseIsAWarningAndHasNoBase()
	{
		const string Extend = "<xs:complexType name=\"{0}\"><xs:complexContent><xs:extension base=\"t:{1}\"/></xs:complexContent></xs:complexType>\n";
		string Type(string name, string above) => string.Format(System.Globalization.CultureInfo.InvariantCulture, Extend, name, above);

		var schema = XsdText.SchemaOf(
			XsdText.Schema(
				Type("a", "b") + Type("b", "c") + Type("c", "b") + Type("d", "d")
				+ "<xs:simpleType name=\"e\"><xs:restriction><xs:simpleType><xs:restriction base=\"t:e\"/></xs:simpleType></xs:restriction></xs:simpleType>"),
			"5:65: warning: The type 'b' is in the end its own base, so this base opens nothing.",
			"6:65: warning: The type 'd' is in the end its own base, so this base opens nothing.",
			"7:78: warning: The type 'e' is in the end its own base, so this base opens nothing.");
		schema.Find(schema.Types, schema.Types.Named("c")!.Base!.Reference!).Should().BeNull();
		schema.Find(schema.Types, schema.Types.Named("b")!.Base!.Reference!)!.Name.Should().Be("c");
	}

	[VerifyTest]
	public void ASourceOverALimitIsRefused()
	{
		var source = XsdText.Schema("<xs:element name=\"a\"><xs:complexType><xs:sequence/></xs:complexType></xs:element>");
		var limits = ResourceLimits.Unlimited;
		Throws<MermaidResourceLimitException>(() => XsdText.Read(source, out _, limits with { MaxInputLength = source.Length - 1 }))
			.LimitName.Should().Be(nameof(ResourceLimits.MaxInputLength));
		Throws<MermaidResourceLimitException>(() => XsdText.Read(source, out _, limits with { MaxRecursionDepth = 3 }))
			.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
		XsdText.Read(source, out _, limits with { MaxInputLength = source.Length, MaxRecursionDepth = 4 }).Should().NotBeNull();
	}

	[VerifyTest]
	public void ACancelledReadStops()
	{
		using var cancellation = new CancellationTokenSource();
		cancellation.Cancel();
		Throws<OperationCanceledException>(() => XsdText.Read(XsdText.Schema(""), out _, cancellation: cancellation.Token));
	}

	/// <summary>An attribute and a name of a list take longer the more there are, so the reader looks at the clock at each.</summary>
	[VerifyTest]
	[Row("", "a{0}=\"\" ", "")]
	[Row("", "xmlns:a{0}=\"u\" ", "")]
	[Row("memberTypes=\"", "xs:int ", "\"")]
	public void EachPartOfALongTagChecksTheDeadline(string before, string part, string after)
	{
		int Looks(int count)
		{
			var clock = new CountingClock();
			var parts = string.Concat(Enumerable.Range(0, count).Select(i => part.Replace("{0}", $"{i}", StringComparison.Ordinal)));
			var source = XsdText.Schema($"<xs:simpleType name=\"b\"><xs:union {before}{parts}{after}/></xs:simpleType>");
			XsdText.Read(source, out _, ResourceLimits.Default with { TimeProvider = clock });
			return clock.Looks;
		}

		(Looks(110) - Looks(10)).Should().BeGreaterThanOrEqualTo(100);
	}

	private static void Refuses(string source, params string[] problems)
	{
		XsdText.Read(source, out var found).Should().BeNull();
		found.Should().Equal(problems);
	}

	private static void Warns(string body, string warnings) => XsdText.SchemaOf(XsdText.Schema(body), warnings.Length == 0 ? [] : warnings.Split('\n'));

	/// <summary>A clock that stands still and counts the looks at it.</summary>
	private sealed class CountingClock : TimeProvider
	{
		public int Looks { get; private set; }

		public override long GetTimestamp()
		{
			Looks++;
			return 0;
		}
	}
}
