using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;
using static SplashTheMusical.Tests.Xsd.XsdCorpus;

namespace SplashTheMusical.Tests.Xsd;

/// <summary>The rows of the levels of the cases of <c>corpus/xsd</c>, and of small schemas for what no case has.</summary>
public class XsdLevelsTests
{
	private static LevelTree Small(string body) => Tree(XsdText.Schema(body));

	[VerifyTest]
	public void TheTopLevelListsTheElementsTheTypesAndThenTheRest()
	{
		var tree = Tree(Source("orders.xsd"));

		(tree.Root.Title, tree.Root.CrumbText, tree.Root.Note).Should().Be(("XML Schema", "Schema", "urn:example:shop · The orders of a shop."));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"order badges element type shop:Order preview An order, as the shop sends it. refers to Order",
			"payment badges element abstract type shop:Payment preview substitutes: card",
			"card badges element type shop:Card preview substitute for shop:payment refers to Card",
			"Order type complexType preview An order of one customer. It has a line or more. refers to Order",
			"Party type complexType preview name, partner refers to Party",
			"Line type complexType preview sku, price refers to Line",
			"GiftLine type complexType preview extends shop:Line · greeting refers to GiftLine",
			"PlainLine type complexType preview restricts shop:GiftLine · sku, price refers to PlainLine",
			"Money type complexType preview extends shop:Amount refers to Money",
			"Discount type complexType preview restricts shop:Money refers to Discount",
			"Payment badges abstract type complexType",
			"Card type complexType preview extends shop:Payment refers to Card",
			"Amount type simpleType preview restricts xs:decimal refers to Amount",
			"Sku type simpleType preview restricts xs:string · The number of an article. refers to Sku",
			"SkuList type simpleType preview list of shop:Sku refers to SkuList",
			"Size type simpleType preview union of xs:positiveInteger, shop:Sku, xs:token refers to Size",
			"group Dates preview placed, sent refers to group Dates",
			"attributeGroup Audit preview @by, @at refers to attributeGroup Audit",
			"@currency type xs:NMTOKEN preview = EUR"]);
	}

	[VerifyTest]
	public void ATypeListsItsAttributesItsElementsAndAChoiceAsOneChoice()
	{
		var tree = Tree(Source("orders.xsd"));

		Trail(tree, "order").Level.Title.Should().Be("Order");
		Trail(tree, "Order").Level.Note.Should().Be("An order of one customer. It has a line or more.");
		Rows(tree, "Order").Should().Equal([
			"@id type xs:ID required",
			"@state chips open sent type xs:token preview = open drills",
			"attributeGroup shop:Audit preview @by, @at refers to attributeGroup Audit",
			"any attribute preview ##other · skip",
			"1 customer type shop:Party refers to Party",
			"0..1 note type xs:string nullable",
			"1..* line type shop:Line refers to Line",
			"0..3 choice preview one of these each time",
			"| 1 shop:payment badges abstract type shop:Payment preview substitutes: card",
			"| 1 voucher type xs:string drills",
			"1 group shop:Dates preview placed, sent refers to group Dates",
			"0..* any element preview ##other · lax"]);
		Rows(tree, "Party").Should().Equal([
			"1 all preview in any order",
			"| 1 name type xs:string",
			"| 0..1 partner type shop:Party refers to Party"]);
		Rows(tree, "group Dates").Should().Equal(["1 placed type xs:dateTime", "0..1 sent type xs:dateTime"]);
		Rows(tree, "attributeGroup Audit").Should().Equal(["@by type xs:string", "@at type xs:dateTime"]);
	}

	[VerifyTest]
	public void AnExtensionShowsTheFieldsOfEachTypeAboveItFarthestFirst()
	{
		Rows(Tree(Source("orders.xsd")), "GiftLine").Should().Equal([
			"extends shop:Line refers to Line",
			"| @no type xs:positiveInteger required",
			"| 1 sku type shop:Sku refers to Sku",
			"| 1 price type shop:Money refers to Money",
			"@wrapped type xs:boolean preview always true",
			"1 greeting type xs:string preview = Enjoy"]);
		Rows(Tree(Source("nested.xsd")), "Painting").Should().Equal([
			"extends Exhibit refers to Exhibit",
			"| attributeGroup Record preview @no, attributeGroup Audit refers to attributeGroup Record",
			"| 1 title type xs:string",
			"| 1 choice preview one of these",
			"| | 1 maker type xs:string",
			"| | 1 sequence key sequence 1 preview school, century drills",
			"extends Work refers to Work",
			"| 0..* material type xs:string",
			"1 choice preview one of these",
			"| 1 canvas type xs:string",
			"| 1 sequence preview in this order",
			"| | 1 wall type xs:string",
			"| | 0..1 choice key choice 1 preview fresco | (layer, layers) drills",
			"| | 0..2 choice key choice 2 preview varnish | wax drills"]);
	}

	[VerifyTest]
	public void AGroupThatStandsTooDeepOpensALevelOfItsOwn()
	{
		var tree = Tree(Source("nested.xsd"));

		var second = Trail(tree, "Painting > choice 2").Level;
		(second.Title, second.Note).Should().Be(("choice", "one of these each time"));
		LevelRowText.Describe(second.Rows).Should().Equal(["1 varnish type xs:string", "1 wax type xs:string"]);
		Rows(tree, "Painting > choice 1").Should().Equal([
			"1 fresco type xs:boolean",
			"1 sequence preview in this order",
			"| 1 layer type xs:string",
			"| 1 layers type xs:int"]);
	}

	[VerifyTest]
	public void ARestrictionShowsItsOwnContentAndTheAttributesItKeeps()
	{
		Rows(Tree(Source("orders.xsd")), "PlainLine").Should().Equal([
			"restricts shop:GiftLine refers to GiftLine",
			"| @no type xs:positiveInteger required",
			"@wrapped badges prohibited",
			"1 sku type shop:Sku refers to Sku",
			"1 price type shop:Money refers to Money"]);
		Rows(Tree(Source("nested.xsd")), "LoanedWork").Should().Equal([
			"restricts Work refers to Work",
			"| @at type xs:date",
			"@by badges prohibited",
			"@no type xs:string required",
			"1 title type xs:string",
			"1 maker type xs:string"]);
	}

	[VerifyTest]
	public void AnExtensionOfARestrictionShowsWhatTheRestrictionKeeps()
	{
		var tree = Small("""
			<xs:complexType name='A'><xs:sequence><xs:element name='a'/></xs:sequence><xs:attribute name='x'/><xs:attribute name='y'/><xs:attributeGroup ref='t:G'/><xs:anyAttribute/></xs:complexType>
			<xs:complexType name='B'><xs:complexContent><xs:restriction base='t:A'><xs:sequence/><xs:attribute name='y' use='prohibited'/></xs:restriction></xs:complexContent></xs:complexType>
			<xs:complexType name='C'><xs:complexContent><xs:extension base='t:B'><xs:attribute name='z'/></xs:extension></xs:complexContent></xs:complexType>
			<xs:complexType name='D'><xs:complexContent><xs:restriction base='t:C'/></xs:complexContent></xs:complexType>
			<xs:attributeGroup name='G'><xs:attribute name='g'/></xs:attributeGroup>
			""");

		Rows(tree, "C").Should().Equal([
			"extends t:B refers to B",
			"| restricts t:A refers to A",
			"| | @x type anySimpleType",
			"| | attributeGroup t:G preview @g refers to attributeGroup G",
			"| @y badges prohibited",
			"@z type anySimpleType"]);
		Rows(tree, "D").Should().Equal([
			"restricts t:C refers to C",
			"| @z type anySimpleType",
			"| @x type anySimpleType",
			"| attributeGroup t:G preview @g refers to attributeGroup G"]);
	}

	[VerifyTest]
	public void ATypeWithSimpleContentShowsItsText()
	{
		var tree = Tree(Source("orders.xsd"));

		Rows(tree, "Money").Should().Equal(["@shop:currency type xs:NMTOKEN preview = EUR required", "text() type shop:Amount refers to Amount"]);
		Rows(tree, "Discount").Should().Equal([
			"restricts shop:Money refers to Money",
			"@shop:currency type xs:NMTOKEN preview always EUR required",
			"text() type shop:Amount refers to Amount",
			"| maxInclusive preview 100"]);
		Trail(tree, "Order > line > price > text()").Level.Title.Should().Be("Amount");
	}

	[VerifyTest]
	public void SimpleContentOfAnotherTypeWithSimpleContentKeepsItsText()
	{
		var tree = Small("""
			<xs:complexType name='A'><xs:simpleContent><xs:extension base='xs:string'/></xs:simpleContent></xs:complexType>
			<xs:complexType name='B'><xs:simpleContent><xs:extension base='t:A'><xs:attribute name='b'/></xs:extension></xs:simpleContent></xs:complexType>
			<xs:complexType name='C'><xs:simpleContent><xs:restriction base='t:B'><xs:simpleType><xs:list itemType='xs:int'/></xs:simpleType><xs:enumeration value='1'/></xs:restriction></xs:simpleContent></xs:complexType>
			<xs:complexType name='D'><xs:simpleContent><xs:restriction base='t:Nowhere'><xs:length value='1'/></xs:restriction></xs:simpleContent></xs:complexType>
			<xs:complexType name='E'><xs:simpleContent><xs:extension base='t:Nowhere'/></xs:simpleContent></xs:complexType>
			""");

		Rows(tree, "B").Should().Equal([
			"extends t:A refers to A",
			"| text() type xs:string",
			"@b type anySimpleType"]);
		Rows(tree, "C").Should().Equal([
			"restricts t:B refers to B",
			"| @b type anySimpleType",
			"text() type list of xs:int drills",
			"| enumeration preview one of these",
			"| | 1"]);
		Rows(tree, "D").Should().Equal([
			"restricts t:Nowhere badges not defined",
			"text()",
			"| length preview 1"]);
		Rows(tree, "E").Should().Equal(["extends t:Nowhere badges not defined"]);
	}

	[VerifyTest]
	public void ASimpleTypeShowsItsBaseItsFacetsAndItsValues()
	{
		var tree = Tree(Source("orders.xsd"));

		Rows(tree, "Amount").Should().Equal([
			"restricts xs:decimal",
			"minInclusive preview 0",
			"totalDigits preview 12",
			"fractionDigits badges fixed preview 2"]);
		Rows(tree, "Sku").Should().Equal(["restricts type xs:string drills", "length preview 8"]);
		Rows(tree, "Sku > restricts").Should().Equal(["restricts xs:string", "whiteSpace preview collapse"]);
		Rows(tree, "SkuList").Should().Equal(["list of shop:Sku refers to Sku"]);
		Rows(tree, "Size").Should().Equal([
			"union preview one of these",
			"| xs:positiveInteger",
			"| shop:Sku refers to Sku",
			"| type 1 chips small large type xs:token drills"]);
		Rows(tree, "Size > type 1").Should().Equal([
			"restricts xs:token",
			"enumeration preview one of these",
			"| small",
			"| large"]);
		Rows(tree, "Order > @state").Should().Equal([
			"restricts xs:token",
			"enumeration preview one of these",
			"| open",
			"| sent preview On its way"]);
	}

	[VerifyTest]
	public void AnElementWithATypeInPlaceOpensThatType()
	{
		var tree = Tree(Source("nested.xsd"));

		var museum = Trail(tree, "museum").Level;
		(museum.Title, museum.Note).Should().Be(("museum", "A museum, whose type stands in the element."));
		LevelRowText.Describe(museum.Rows).Should().Equal(["1 address type complexType drills", "1..* room type complexType refers to element room"]);
		Rows(tree, "museum > address").Should().Equal(["1..2 street type xs:string", "1 town type xs:string"]);
	}

	[VerifyTest]
	public void AnElementThatHoldsItselfGoesBackUp()
	{
		var tree = Tree(Source("nested.xsd"));

		var room = Trail(tree, "museum > room");

		LevelRowText.Describe(room.Level.Rows).Should().Equal([
			"@name type xs:string required",
			"0..* room type complexType preview A room inside this one. refers to element room",
			"0..* exhibit type Painting refers to Painting"]);
		room.DepthOf(room.Level.Rows[1]).Should().Be(2);
	}

	[VerifyTest]
	public void AnElementAndATypeOfOneNameEachOpen()
	{
		var tree = Small("<xs:element name='A'><xs:complexType><xs:attribute name='x'/></xs:complexType></xs:element>\n<xs:complexType name='A'><xs:attribute name='y'/></xs:complexType>");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["A badges element type complexType refers to element A", "A key type A type complexType refers to A"]);
		Trail(tree, "A").Level.Rows[0].Name.Should().Be("@x");
		Trail(tree, "type A").Level.Rows[0].Name.Should().Be("@y");
	}

	[VerifyTest]
	public void ANameOfAnotherFileHasABadgeAndOpensNothing()
	{
		var tree = Tree(Source("library.xsd"));

		Rows(tree, "Book").Should().Equal([
			"extends lib:Book badges other file",
			"@xml:lang",
			"1 shelf badges other file type geo:Shelf",
			"0..1 sequel type lib:Book refers to Book"]);
		Rows(tree, "loan").Should().Equal([
			"1 book type lib:Book refers to Book",
			"1 member badges other file type lib:Member",
			"1 geo:branch badges other file"]);
	}

	[VerifyTest]
	public void ANameThatNothingDefinesHasABadgeAtEachUse()
	{
		var tree = Small("""
			<xs:complexType name='A'><xs:sequence>
				<xs:element name='a' type='t:No'/><xs:element name='b' type='t:No'/><xs:element ref='t:no'/><xs:group ref='t:no'/><xs:element name='c' type='q:No'/>
			</xs:sequence><xs:attribute ref='t:no'/><xs:attribute name='d' type='xs:strin'/><xs:attributeGroup ref='t:no'/></xs:complexType>
			""");

		Rows(tree, "A").Should().Equal([
			"@t:no badges not defined",
			"@d badges not defined type xs:strin",
			"attributeGroup t:no badges not defined",
			"1 a badges not defined type t:No",
			"1 b badges not defined type t:No",
			"1 t:no badges not defined",
			"1 group t:no badges not defined",
			"1 c badges not defined type q:No"]);
	}

	/// <summary>A group in a group stands alone only when it says something.</summary>
	[VerifyTest]
	[Row("<xs:sequence><xs:sequence><xs:element name='a'/></xs:sequence><xs:element name='b'/></xs:sequence>", "1 a|1 b")]
	[Row("<xs:sequence><xs:choice><xs:element name='a'/></xs:choice></xs:sequence>", "1 a")]
	[Row("<xs:sequence minOccurs='0'><xs:element name='a'/></xs:sequence>", "0..1 sequence|| 1 a")]
	[Row("<xs:choice><xs:choice><xs:element name='a'/><xs:element name='b'/></xs:choice><xs:element name='c'/></xs:choice>", "1 choice|| 1 a|| 1 b|| 1 c")]
	[Row("<xs:choice><xs:choice minOccurs='0'><xs:element name='a'/><xs:element name='b'/></xs:choice><xs:element name='c'/></xs:choice>", "1 choice|| 0..1 choice|| | 1 a|| | 1 b|| 1 c")]
	[Row("<xs:choice><xs:sequence/><xs:element name='c' maxOccurs='0'/></xs:choice>", "")]
	[Row("<xs:all><xs:element name='a'/><xs:element name='b' minOccurs='0'/></xs:all>", "1 all|| 1 a|| 0..1 b")]
	public void AGroupHasARowOnlyWhenItSaysSomething(string content, string rows) =>
		string.Join('|', Rows(Small($"<xs:complexType name='A'>{content}<xs:attribute name='x'/></xs:complexType>"), "A").Skip(1)
			.Select(r => r.Split(" type ")[0].Split(" preview ")[0])).Should().Be(rows);

	[VerifyTest]
	[Row("", "1")]
	[Row("minOccurs='0'", "0..1")]
	[Row("minOccurs='0' maxOccurs='unbounded'", "0..*")]
	[Row("maxOccurs='unbounded'", "1..*")]
	[Row("minOccurs='2' maxOccurs='2'", "2")]
	[Row("minOccurs='2' maxOccurs='5'", "2..5")]
	[Row("minOccurs='1234567' maxOccurs='unbounded'", "123456…..*")]
	public void AnElementShowsHowOftenItOccurs(string occurs, string number) =>
		Trail(Small($"<xs:complexType name='A'><xs:sequence><xs:element name='a' {occurs}/></xs:sequence></xs:complexType>"), "A").Level.Rows[0].Number.Should().Be(number);

	[VerifyTest]
	public void ASubstituteHasTheTypeOfItsHeadAndEachNamesTheOther()
	{
		var tree = Small("""
			<xs:element name='head'><xs:complexType><xs:attribute name='x'/></xs:complexType></xs:element>
			<xs:element name='one' substitutionGroup='t:head'/><xs:element name='two' substitutionGroup='t:one'/>
			<xs:element name='loop' substitutionGroup='t:pool'/><xs:element name='pool' substitutionGroup='t:loop'/>
			""");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"head badges element type complexType preview substitutes: one refers to element head",
			"one badges element type complexType preview substitute for t:head · substitutes: two refers to element head",
			"two badges element type complexType preview substitute for t:one refers to element head",
			"loop badges element type anyType preview substitute for t:pool · substitutes: pool",
			"pool badges element type anyType preview substitute for t:loop · substitutes: loop"]);
	}

	[VerifyTest]
	public void TypesThatLeadBackToThemselvesEnd()
	{
		var tree = Small("""
			<xs:complexType name='A'><xs:simpleContent><xs:restriction base='t:B'><xs:simpleType><xs:restriction base='t:A'/></xs:simpleType></xs:restriction></xs:simpleContent></xs:complexType>
			<xs:complexType name='B'><xs:simpleContent><xs:extension base='t:B'/></xs:simpleContent></xs:complexType>
			<xs:attributeGroup name='G'><xs:attributeGroup ref='t:H'/></xs:attributeGroup>
			<xs:attributeGroup name='H'><xs:attributeGroup ref='t:G'/><xs:attribute name='h'/></xs:attributeGroup>
			<xs:complexType name='C'><xs:attributeGroup ref='t:G'/></xs:complexType>
			<xs:complexType name='D'><xs:complexContent><xs:restriction base='t:C'><xs:attribute name='h'/></xs:restriction></xs:complexContent></xs:complexType>
			""");

		Rows(tree, "A").Should().Equal(["restricts t:B refers to B", "text() type t:A drills"]);
		Rows(tree, "B").Should().Equal(["extends t:B badges not defined"]);
		Rows(tree, "D").Should().Equal(["restricts t:C refers to C", "@h type anySimpleType"]);
	}

	[VerifyTest]
	public void AnEmptyTypeOpensNothingAndAnAbstractOrMixedOneSaysSo()
	{
		var tree = Tree(Source("orders.xsd"));

		tree.Defines("Payment").Should().BeFalse();
		Trail(tree, "Card").Level.Note.Should().Be("text may stand between the elements");
		Rows(tree, "Card").Should().Equal(["extends shop:Payment"]);
		var small = Small("<xs:complexType name='A' abstract='true' mixed='true'><xs:attribute name='x'/></xs:complexType>");
		Trail(small, "A").Level.Note.Should().Be("abstract · text may stand between the elements");
	}

	[VerifyTest]
	public void ANameWithASpaceThatIsTheKeyOfAnotherLevelDoesNotStopTheDrawing()
	{
		const string Part = "<xs:complexType{0}><xs:attribute name='{1}'/></xs:complexType>";
		var tree = Small($"<xs:element name='a'>{Part.Replace("{0}", "", StringComparison.Ordinal).Replace("{1}", "x", StringComparison.Ordinal)}</xs:element>"
			+ Part.Replace("{0}", " name='element a'", StringComparison.Ordinal).Replace("{1}", "y", StringComparison.Ordinal));

		Rows(tree, "element a").Should().Equal(["@y type anySimpleType"]);
	}
}
