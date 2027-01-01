using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;
using static SplashTheMusical.Tests.Wsdl.WsdlCorpus;

namespace SplashTheMusical.Tests.Wsdl;

/// <summary>The rows of the levels of the cases of <c>corpus/wsdl</c>, and of small documents for what no case has.</summary>
public class WsdlLevelsTests
{
	private static LevelTree Small(string body) => Tree(WsdlText.Definitions(body));

	[VerifyTest]
	public void AServiceOpensItsPortsAPortItsOperationsAndAnOperationItsMessages()
	{
		var tree = Tree(Source("orders.wsdl"));

		(tree.Root.Title, tree.Root.Note).Should().Be(("Orders", "urn:example:shop:orders · The orders of a shop."));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"OrderService type service preview 3 ports · Takes the orders of the shop. drills",
			"XML Schema type types preview 3 elements · 5 types drills"]);
		Rows(tree, "OrderService").Should().Equal([
			"OrdersPort chips SOAP 1.1 type tns:OrdersSoap preview https://shop.example/orders drills",
			"OrdersPort12 chips SOAP 1.2 type tns:OrdersSoap12 preview https://shop.example/orders/12 · For clients of SOAP 1.2. drills",
			"OrdersGetPort chips HTTP GET type tns:OrdersGet preview https://shop.example/orders/get drills"]);
		Trail(tree, "OrderService > OrdersPort").Level.Note.Should().Be("Places an order and takes it back.");
		Rows(tree, "OrderService > OrdersPort").Should().Equal([
			"address preview https://shop.example/orders",
			"binding type tns:OrdersSoap preview SOAP 1.1 · document · over HTTP",
			"PlaceOrder preview tns:PlaceOrderRequest, tns:PlaceOrderResponse · Places an order of one customer. drills",
			"CancelOrder chips one-way preview tns:CancelOrder drills"]);
		Trail(tree, "OrderService > OrdersPort > PlaceOrder").Level.Title.Should().Be("Orders.PlaceOrder");
		Rows(tree, "OrderService > OrdersPort > PlaceOrder").Should().Equal([
			"input type tns:PlaceOrderRequest preview shop:PlaceOrder drills",
			"output type tns:PlaceOrderResponse preview The number of the order. drills",
			"fault SoldOut type tns:SoldOutFault preview shop:SoldOut drills",
			"soapAction preview urn:example:shop:orders/PlaceOrder"]);
		Rows(tree, "OrderService > OrdersPort > CancelOrder").Should().Equal([
			"input type tns:CancelOrder preview number, refund drills",
			"soapAction preview urn:example:shop:orders/CancelOrder",
			"style preview rpc"]);
		Rows(tree, "OrderService > OrdersGetPort > CancelOrder").Should().Equal([
			"input type tns:CancelOrder preview number, refund drills",
			"location preview /cancel"]);
	}

	[VerifyTest]
	public void APartOpensItsElementOrItsTypeInAnyOfTheSchemas()
	{
		var tree = Tree(Source("orders.wsdl"));

		Rows(tree, "OrderService > OrdersPort > PlaceOrder > input").Should().Equal(["body badges element type shop:PlaceOrder preview An order to place. refers to Order"]);
		Rows(tree, "OrderService > OrdersPort > PlaceOrder > input > body").Should().Equal([
			"@currency chips EUR USD type money:Currency preview = EUR refers to Currency",
			"1 customer type xs:string",
			"1..* line type shop:Line refers to Line"]);
		Rows(tree, "OrderService > OrdersPort > PlaceOrder > output > body").Should().Equal(["1 number type xs:int", "1 total type money:Amount refers to Amount"]);
		Rows(tree, "OrderService > OrdersPort > PlaceOrder > output > body > total").Should().Equal(["@currency chips EUR USD type money:Currency refers to Currency", "text() type xs:decimal"]);
		Rows(tree, "OrderService > OrdersPort > CancelOrder > input").Should().Equal(["number type xs:int", "refund type money:Amount refers to Amount"]);
	}

	[VerifyTest]
	public void TheSchemasAreOneLevelAndANameOfTwoNamespacesShowsTheSecond()
	{
		var tree = Tree(Source("orders.wsdl"));

		Trail(tree, "XML Schema").Level.Note.Should().Be("urn:example:shop, urn:example:money");
		Rows(tree, "XML Schema").Should().Equal([
			"PlaceOrder badges element type shop:Order preview An order to place. refers to Order",
			"OrderPlaced badges element type complexType refers to element OrderPlaced",
			"SoldOut badges element type complexType refers to element SoldOut",
			"Order type complexType preview customer, line refers to Order",
			"Line type complexType preview sku, price refers to Line",
			"Amount type complexType preview extends xs:decimal refers to Amount",
			"Currency chips EUR USD type simpleType preview restricts xs:token refers to Currency",
			"{urn:example:money}Line type simpleType preview restricts xs:string refers to {urn:example:money}Line"]);
		Rows(tree, "XML Schema > {urn:example:money}Line").Should().Equal(["restricts xs:string"]);
	}

	[VerifyTest]
	public void ElementsOfOneNameInTwoNamespacesOpenTheirOwnFields()
	{
		var tree = Tree(Source("long-rows.wsdl"));
		const string Input = "Short > Short > address > input";

		Rows(tree, Input + " > aPartWhoseNameIsLongerThanTheRowItStandsInAndThenGoesOnForAWhileLonger").Should().Equal(["1 street type xs:string"]);
		Rows(tree, Input + " > element").Should().Equal(["1 email type xs:string"]);
	}

	[VerifyTest]
	public void AFileWithoutAServiceListsItsPortTypesWithTheKindOfEachOperation()
	{
		var tree = Tree(Source("loans.wsdl"));

		tree.Root.Title.Should().Be("WSDL");
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"Loans type portType preview 3 operations drills",
			"Reminders type portType preview 2 operations · What the library sends. drills"]);
		Rows(tree, "Loans").Should().Equal([
			"Lend preview tns:BookNumber, tns:Loan drills",
			"Lend key Lend 2 preview tns:MemberNumber, tns:Loan drills",
			"Return chips one-way preview tns:BookNumber drills"]);
		Rows(tree, "Loans > Lend 2").Should().Equal([
			"input type tns:MemberNumber preview ByMember · xs:int drills",
			"output type tns:Loan preview isbn, due drills"]);
		Rows(tree, "Reminders").Should().Equal([
			"Overdue chips notification preview tns:Loan drills",
			"Renew chips solicit-response preview tns:Loan, tns:Loan drills"]);
		Rows(tree, "Reminders > Renew").Should().Equal([
			"output type tns:Loan preview isbn, due drills",
			"input type tns:Loan preview isbn, due drills",
			"fault Reserved type tns:Ping preview no parts"]);
	}

	[VerifyTest]
	public void WhatAnotherFileDefinesHasABadge()
	{
		var tree = Tree(Source("split.wsdl"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"GardenService type service preview 2 ports drills",
			"Sprinkler type portType preview 1 operation drills"]);
		Rows(tree, "GardenService").Should().Equal([
			"Beds chips SOAP 1.1 type tns:BedsSoap preview mailto:garden@shop.example drills",
			"Paths badges other file type garden:PathsSoap drills"]);
		Rows(tree, "GardenService > Beds").Should().Equal([
			"address preview mailto:garden@shop.example",
			"binding type tns:BedsSoap preview SOAP 1.1 · rpc · over urn:example:mail",
			"port type badges other file type garden:Beds",
			"Plant preview urn:example:garden/Plant",
			"Dig"]);
		Rows(tree, "GardenService > Paths").Should().Equal(["binding badges other file type garden:PathsSoap"]);
		Rows(tree, "Sprinkler > Water").Should().Equal([
			"input type tns:Water preview plant, bed drills",
			"output badges other file type garden:Watered"]);
		Rows(tree, "Sprinkler > Water > input").Should().Equal(["plant badges element other file type plants:Plant", "bed badges other file type garden:Bed"]);
	}

	[VerifyTest]
	public void ABindingWithoutAServiceIsListedWhenItsPortTypeIsInAnotherFile()
	{
		var tree = Small("<w:import namespace='urn:a' location='a.wsdl'/><w:binding name='B' type='a:P'><w:operation name='O'/></w:binding>");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["B type binding preview 1 operation drills"]);
		Rows(tree, "B").Should().Equal(["binding", "port type badges other file type a:P", "O"]);
	}

	[VerifyTest]
	public void AFileOfMessagesOrOfTypesAloneListsThem()
	{
		LevelRowText.Describe(Small("<w:message name='A'><w:part name='p' type='xs:int'/></w:message><w:message name='B'/>").Root.Rows)
			.Should().Equal(["A type message preview xs:int drills", "B type message preview no parts"]);
		LevelRowText.Describe(Small("<w:types><xs:schema><xs:element name='a'/></xs:schema></w:types>").Root.Rows)
			.Should().Equal(["XML Schema type types preview 1 element drills"]);
		Small("").Root.Rows.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheNamesOfTheInputAndTheOutputTellWhichOfTwoOperationsABindingMeans()
	{
		var tree = Small(
			"""
			<w:message name="M"/>
			<w:portType name="P">
			<w:operation name="O"><w:input message="t:M"/><w:output message="t:M"/></w:operation>
			<w:operation name="O"><w:input name="Two" message="t:M"/><w:output message="t:M"/></w:operation>
			<w:operation name="S"><w:output message="t:M"/><w:input message="t:M"/></w:operation>
			</w:portType>
			<w:binding name="B" type="t:P">
			<w:operation name="O"><soap:operation soapAction="two"/><w:input name="Two"/><w:output name="OResponse"/></w:operation>
			<w:operation name="O"><soap:operation soapAction="one"/><w:input name="ORequest"/><w:output/></w:operation>
			<w:operation name="S"><soap:operation soapAction="solicit"/><w:output name="SSolicit"/><w:input name="SResponse"/></w:operation>
			</w:binding>
			<w:service name="V"><w:port name="p" binding="t:B"/></w:service>
			""");

		Rows(tree, "V > p > O")[2].Should().Be("soapAction preview one");
		Rows(tree, "V > p > O 2")[2].Should().Be("soapAction preview two");
		Rows(tree, "V > p > S")[2].Should().Be("soapAction preview solicit");
	}

	[VerifyTest]
	public void RowsOfOneNameHaveKeysThatTellThemApart()
	{
		var tree = Small(
			"<w:portType name='A'><w:operation name='binding'><w:input message='t:M'/></w:operation></w:portType><w:message name='M'/>"
			+ "<w:binding name='A' type='t:A'/><w:portType name='S'/><w:service name='S'><w:port name='p' binding='t:A'/></w:service>");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["S type service preview 1 port drills", "S key S 2 type portType preview 0 operations drills"]);
		Rows(tree, "S > p").Should().Equal(["binding key binding 2 type t:A", "binding chips one-way preview t:M drills"]);
	}

	[VerifyTest]
	public void TheSchemasOfOneNamespaceAreOne()
	{
		var tree = Tree(WsdlText.Schemas(
			"<xs:schema targetNamespace='urn:a'><xs:element name='e' type='a:T'/></xs:schema><xs:schema targetNamespace='urn:a'><xs:complexType name='T'><xs:attribute name='x'/></xs:complexType></xs:schema>",
			"<w:part name='p' element='a:e'/>"));

		Rows(tree, "M > p").Should().Equal(["@x type anySimpleType"]);
		Trail(tree, "XML Schema").Level.Note.Should().Be("urn:a");
	}
}
