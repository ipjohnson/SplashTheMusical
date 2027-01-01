using SplashTheMusical.Diagrams.Xsd;

namespace SplashTheMusical.Tests.Xsd;

/// <summary>What the reader of an XML Schema gives: each component at its place, with its description.</summary>
public class XsdReaderTests
{
	[VerifyTest]
	public void ASchemaWithEachKindOfComponentIsRead() =>
		Holds(
			"orders.xsd",
			"""
			schema urn:example:shop - The orders of a shop.||Each order is one document.
			15:3 element order: shop:Order - An order, as the shop sends it.
			22:3 abstract element payment: shop:Payment
			23:3 element card: shop:Card for shop:payment
			24:3 attribute currency: xs:NMTOKEN = 'EUR'
			26:3 complex Order - An order of one customer.|It has a line or more.
			  31:5 sequence
			    32:7 element customer: shop:Party
			    33:7 element note 0..1: xs:string nillable
			    34:7 element line 1..unbounded: shop:Line
			    35:7 choice 0..3
			      36:9 element ref shop:payment
			      37:9 element voucher: in place
			        38:11 simple restriction: xs:string
			          40:15 pattern '[A-Z]{4}'
			          41:15 pattern '\d{4}'
			    46:7 group ref shop:Dates
			    47:7 any ##other lax 0..unbounded
			  49:5 attribute id: xs:ID required
			  50:5 attribute state: in place = 'open'
			    51:7 simple restriction: xs:token
			      53:11 enumeration 'open'
			      54:11 enumeration 'sent' - On its way
			  60:29 attributes of shop:Audit
			  61:5 any attribute ##other skip
			64:3 complex Party
			  65:5 all
			    66:7 element name: xs:string
			    67:7 element partner 0..1: shop:Party
			71:3 complex Line
			  72:5 sequence
			    73:7 element sku: shop:Sku
			    74:7 element price: shop:Money
			  76:5 attribute no: xs:positiveInteger required
			79:3 complex GiftLine extension: shop:Line
			  82:9 sequence
			    83:11 element greeting: xs:string = 'Enjoy'
			  85:9 attribute wrapped: xs:boolean fixed 'true'
			90:3 complex PlainLine restriction: shop:GiftLine
			  93:9 sequence
			    94:11 element sku: shop:Sku
			    95:11 element price: shop:Money
			  98:9 attribute wrapped prohibited
			103:3 simple content complex Money extension: shop:Amount
			  106:9 attribute ref shop:currency required
			111:3 simple content complex Discount restriction: shop:Money
			  114:9 maxInclusive '100'
			  115:9 attribute ref shop:currency required fixed 'EUR'
			120:3 abstract complex Payment
			121:3 mixed complex Card extension: shop:Payment
			127:3 simple Amount restriction: xs:decimal
			  129:7 minInclusive '0'
			  130:7 totalDigits '12'
			  131:7 fractionDigits '2' fixed
			134:3 simple Sku restriction: in place - The number of an article.
			  137:7 base simple restriction: xs:string
			    139:11 whiteSpace 'collapse'
			  142:7 length '8'
			145:3 simple SkuList list: shop:Sku
			148:3 simple Size union of xs:positiveInteger | shop:Sku | in place
			  150:7 member simple restriction: xs:token
			    152:11 enumeration 'small'
			    153:11 enumeration 'large'
			159:3 group Dates
			  160:5 sequence
			    161:7 element placed: xs:dateTime
			    162:7 element sent 0..1: xs:dateTime
			165:3 attribute group Audit
			  166:5 attribute by: xs:string
			  167:5 attribute at: xs:dateTime
			""");

	[VerifyTest]
	public void ASchemaThatNamesOtherFilesIsRead() =>
		Holds(
			"library.xsd",
			"""
			schema urn:example:library
			28:3 element loan: in place
			  29:5 complex
			    30:7 sequence
			      31:9 element book: lib:Book
			      32:9 element member: lib:Member
			      33:9 element ref geo:branch
			9:5 complex Book extension: lib:Book (outside)
			  12:11 sequence
			    13:13 element shelf: geo:Shelf
			    14:13 element sequel 0..1: lib:Book
			  16:11 attribute ref xml:lang
			20:5 group Names
			  21:7 choice
			    22:9 group ref lib:Names (outside)
			    23:9 element pseudonym: string
			""",
			"4:3: warning: STM reads one text and fetches nothing, so what 'members.xsd' defines is not drawn.",
			"5:3: warning: STM reads one text and fetches nothing, so what 'places.xsd' defines is not drawn.",
			"6:3: warning: STM reads one text and fetches nothing, so what the namespace 'http://www.w3.org/XML/1998/namespace' defines is not drawn.",
			"7:3: warning: STM reads one text and fetches nothing, so what 'old/books.xsd' defines is not drawn.");

	[VerifyTest]
	public void ASchemaOfVersion11IsReadWithoutWhatItAdds() =>
		Holds(
			"garden.xsd",
			"""
			schema urn:example:garden
			6:2 element garden: Garden
			7:2 element größe: xsd:decimal
			8:2 complex Garden
			  10:3 sequence
			    11:4 element bed 1..12: Bed
			    12:4 any ##any but ##targetNamespace strict
			16:2 complex Bed
			  17:3 choice 1..unbounded
			    18:4 element plant: xsd:string
			    21:4 sequence
			      22:5 element seed: xsd:string
			      23:5 element sown: xsd:dateTimeStamp
			  26:3 attribute sun: Percent
			28:2 simple Percent restriction: xsd:integer
			  30:4 minExclusive '-1'
			  31:4 maxExclusive '101'
			""");

	[VerifyTest]
	public void ADocumentKeepsItsText()
	{
		var source = XsdText.Corpus("orders.xsd");
		NotNull(XsdText.Read(source, out _)).Text.Should().Be(source["xsd\n".Length..]);
		var crlf = source.ReplaceLineEndings("\r\n");
		NotNull(XsdText.Read(crlf, out _)).Text.Should().Be(crlf["xsd\r\n".Length..]);
	}

	[VerifyTest]
	[Row("\r\n")]
	[Row("\r")]
	public void EachLineBreakGivesTheSameComponents(string lineBreak)
	{
		var source = XsdText.Corpus("orders.xsd");
		XsdText.Describe(XsdText.SchemaOf(source.ReplaceLineEndings(lineBreak))).Should().Equal(XsdText.Describe(XsdText.SchemaOf(source)));
	}

	[VerifyTest]
	public void ANameTakesTheNamespaceOfItsPrefixWhereItStands()
	{
		var schema = XsdText.SchemaOf(
			"""
			xsd
			<t:schema xmlns:t="http://www.w3.org/2001/XMLSchema" xmlns="urn:a" xmlns:b="urn:b" targetNamespace="urn:a">
			<t:import namespace="urn:b"/><t:import namespace="urn:c"/><t:import/>
			<t:element name="e1" type="T"/>
			<t:element name="e2" type="b:T"/>
			<t:element name="e3" type="b:T" xmlns:b="urn:c"/>
			<t:element name="e4" type="T" xmlns=""/>
			<t:element name="e5" type=" t:int "/>
			<t:simpleType name="T"><t:union xmlns:u="urn:a" memberTypes="u:T&#x20;t:string"/></t:simpleType>
			</t:schema>
			""",
			"3:1: warning: STM reads one text and fetches nothing, so what the namespace 'urn:b' defines is not drawn.",
			"3:30: warning: STM reads one text and fetches nothing, so what the namespace 'urn:c' defines is not drawn.",
			"3:59: warning: STM reads one text and fetches nothing, so what has no namespace is not drawn.");
		XsdReference TypeOf(string name) => schema.Elements.Named("{urn:a}" + name)!.Type!.Reference!;

		schema.Elements.Items.Select(e => TypeOf(e.Name).Key).Should()
			.Equal(["{urn:a}T", "{urn:b}T", "{urn:c}T", "T", "{http://www.w3.org/2001/XMLSchema}int"]);
		schema.Types.Find(TypeOf("e1")).Should().BeSameAs(schema.Types.Named("{urn:a}T"));
		schema.Types.Find(TypeOf("e2")).Should().BeNull();
		schema.Types.Find(TypeOf("e4")).Should().BeNull();
		schema.Types.Named("{urn:a}T")!.Members.Select(m => m.Reference!.Key).Should().Equal(["{urn:a}T", "{http://www.w3.org/2001/XMLSchema}string"]);
	}

	[VerifyTest]
	public void ASchemaWithoutANamespaceHasNamesWithoutOne()
	{
		var schema = XsdText.SchemaOf(
			"xsd\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"><xs:element name=\"a\" type=\"T\"/><xs:complexType name=\"T\"/></xs:schema>");
		schema.Types.Find(schema.Elements.Named("a")!.Type!.Reference!).Should().BeSameAs(schema.Types.Named("T"));
	}

	[VerifyTest]
	public void ASimpleContentMayGiveItsValueATypeInPlace() =>
		XsdText.Describe(XsdText.SchemaOf(XsdText.Schema(
			"""
			<xs:complexType name="a"><xs:simpleContent><xs:restriction base="t:b">
			<xs:simpleType><xs:list itemType="xs:int"/></xs:simpleType>
			<xs:maxLength value="3"/><t:note/>
			<xs:assertion test="true()"/>
			</xs:restriction></xs:simpleContent></xs:complexType>
			<xs:complexType name="b" mixed="1"><xs:complexContent mixed="false"><xs:extension base="xs:anyType"/></xs:complexContent></xs:complexType>
			"""))).Should().Equal([
				"schema urn:t",
				"3:1 simple content complex a restriction: t:b",
				"  4:1 content simple list: xs:int",
				"  5:1 maxLength '3'",
				"8:1 complex b extension: xs:anyType"]);

	[VerifyTest]
	public void ADescriptionIsTheTextOfTheAnnotationBeforeTheFirstComponent()
	{
		var schema = XsdText.SchemaOf(XsdText.Schema(
			"""
			<xs:annotation><xs:documentation source="a.html"/></xs:annotation>
			<xs:annotation><xs:appinfo>no</xs:appinfo><xs:documentation><![CDATA[ 1 < 2 ]]>&amp;


			  <p>more</p>
			</xs:documentation></xs:annotation>
			<xs:element name="a"/>
			<xs:annotation><xs:documentation>Part two</xs:documentation></xs:annotation>
			<xs:element name="b"><xs:annotation><xs:documentation> </xs:documentation></xs:annotation></xs:element>
			"""));
		schema.Description.Should().Be("1 < 2 &\n\nmore");
		schema.Elements.Named("{urn:t}b")!.Description.Should().BeNull();
	}

	/// <summary>Cuts each corpus file at every character, and takes each out: the reader ends with a document or an error.</summary>
	[VerifyTest]
	[Row("orders.xsd", 7)]
	[Row("library.xsd", 1)]
	[Row("garden.xsd", 1)]
	public void AnyTextIsReadOrRefused(string file, int step)
	{
		var text = XsdText.Corpus(file);
		for (var i = "xsd\n".Length; i < text.Length; i += step)
		{
			foreach (var source in new[] { text[..i], text.Remove(i, 1) })
			{
				var document = XsdText.Read(source, out var problems);
				problems.Any(p => p.Contains(": error: ", StringComparison.Ordinal)).Should().Be(document is null, $"at {i}: {string.Join('\n', problems)}");
			}
		}
	}

	private static void Holds(string file, string components, params string[] warnings) =>
		XsdText.Describe(XsdText.SchemaOf(XsdText.Corpus(file), warnings)).Should().Equal(components.Split('\n'));
}
