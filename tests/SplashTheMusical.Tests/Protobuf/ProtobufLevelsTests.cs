using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;
using static SplashTheMusical.Tests.Protobuf.ProtobufCorpus;

namespace SplashTheMusical.Tests.Protobuf;

/// <summary>The rows of the levels of the cases of <c>corpus/protobuf</c>, and of small files for what no case has.</summary>
public class ProtobufLevelsTests
{
	[VerifyTest]
	public void TheTopLevelListsTheServicesTheMessagesAndTheEnums()
	{
		var tree = Tree(Source("orders.proto"));

		(tree.Root.Title, tree.Root.Note).Should().Be(("shop.orders.v1", "proto3 · The orders of a shop."));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"OrderService type service preview 4 RPCs · Takes orders and follows them. refers to OrderService",
			"Order type message preview 8 fields · An order of one customer. refers to Order",
			"Line type message preview 2 fields refers to Line",
			"PlaceRequest type message preview 1 field refers to PlaceRequest",
			"WatchRequest type message preview 1 field refers to WatchRequest",
			"Summary type message preview 1 field refers to Summary",
			"Note type message preview 8 fields refers to Note",
			"imported files preview 2 files drills",
			"file options preview 2 options drills"]);
		Rows(tree, "imported files").Should().Equal(["google/protobuf/timestamp.proto", "shop/money.proto type public preview Prices"]);
		Rows(tree, "file options").Should().Equal([
			"java_package preview = \"com.example.shop\"",
			"(shop.audit) preview = { level: HIGH tags: [\"orders\", 'a \"quoted\" one'] owner { name: \"shop\" } }"]);
	}

	[VerifyTest]
	[Row("", "Protobuf file", "proto2")]
	[Row("edition = \"2023\"; package a;", "a", "edition 2023")]
	[Row("syntax = \"proto2\"; // Old\npackage a.b; // Here", "a.b", "proto2 · Here")]
	public void TheTopLevelNamesThePackageAndTheSyntax(string file, string title, string note)
	{
		var root = Tree("protobuf\n" + file).Root;

		(root.Title, root.Note).Should().Be((title, note));
		root.Rows.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnRpcShowsItsRequestAndResponseAndOpensThem()
	{
		var tree = Tree(Source("orders.proto"));

		Trail(tree, "OrderService").Level.Note.Should().Be("Takes orders and follows them.");
		Rows(tree, "OrderService").Should().Equal([
			"Place type Order preview PlaceRequest · Places an order. drills",
			"Watch badges stream type Order preview WatchRequest · Sends each change drills",
			"Upload chips stream type Summary preview Line drills",
			"Chat chips stream badges stream type Note preview Note drills"]);
		var place = Trail(tree, "OrderService > Place").Level;
		(place.Title, place.CrumbText, place.Note).Should().Be(("OrderService.Place", "Place", "Places an order."));
		LevelRowText.Describe(place.Rows).Should().Equal([
			"request type PlaceRequest refers to PlaceRequest",
			"response type Order refers to Order",
			"(google.api.http) preview = { post: \"/v1/orders\" body: \"*\" }",
			"deprecated preview = false"]);
		Rows(tree, "OrderService > Upload").Should().Equal(["request chips stream type Line refers to Line", "response type Summary refers to Summary"]);
		Trail(tree, "OrderService > Watch > response").Level.Title.Should().Be("Order");
		Trail(tree, "OrderService > Watch > Order").Level.Title.Should().Be("Order");
	}

	[VerifyTest]
	public void AMessageListsItsFieldsWithTheirNumbersAndAOneofAsOneChoice()
	{
		var tree = Tree(Source("orders.proto"));

		Rows(tree, "Order").Should().Equal([
			"1 id type string",
			"2 note type optional string preview What the customer wrote",
			"3 lines type repeated Line preview The lines, in their order. · [packed = false, (shop.column).width = 12] refers to Line",
			"4 by_sku type map<string, Line> deprecated refers to Line",
			"16 placed_at type google.protobuf.Timestamp",
			"payment type oneof preview one of 2 fields · How it is paid. · [(shop.exclusive) = true]",
			"| 5 card type Card refers to Order.Card",
			"| 6 voucher type string preview A code · [json_name = \"voucher\" \"Code\"]",
			"7 state type State refers to Order.State",
			"reserved preview 8, 10 to 12, 100 to max, colour, size · Once the colour",
			"Card type message preview 1 field · Never logged refers to Order.Card",
			"State type enum preview 3 values · Where an order is. refers to Order.State"]);
		var state = Trail(tree, "Order > state").Level;
		(state.Title, state.CrumbText, state.Note).Should().Be(("Order.State", "State", "Where an order is."));
		LevelRowText.Describe(state.Rows).Should().Equal([
			"0 STATE_UNSPECIFIED",
			"1 STATE_OPEN preview [(shop.label) = \"open\"]",
			"-1 STATE_CLOSED",
			"reserved preview -5 to -2, 9 to max, STATE_LOST"]);
	}

	[VerifyTest]
	public void TwoOneofsBesideEachOtherAreTwoChoices()
	{
		var tree = Tree("protobuf\nsyntax = \"proto3\";\nmessage A { oneof b { int32 c = 1; } oneof d { int32 e = 2; int32 f = 3; } int32 g = 4; }");

		Rows(tree, "A").Should().Equal([
			"b type oneof preview one of 1 field",
			"| 1 c type int32",
			"d type oneof preview one of 2 fields",
			"| 2 e type int32",
			"| 3 f type int32",
			"4 g type int32"]);
	}

	[VerifyTest]
	public void Proto2HasGroupsDefaultsRequiredFieldsAndExtensions()
	{
		var tree = Tree(Source("library.proto"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"Book type message preview 6 fields · A book. refers to Book",
			"Loan type message preview 0 fields refers to Loan",
			"Scan type message preview 1 field refers to Scan",
			"Genre type enum preview 3 values refers to Genre",
			"extend Book type extend preview 2 fields · What the archive adds. drills",
			"imported files preview 1 file drills"]);
		Rows(tree, "Book").Should().Equal([
			"1 isbn type string required",
			"2 pages type optional int32 preview = -1 · Unknown when -1",
			"3 weight type optional double preview = inf",
			"4 copy type repeated group Copy preview Each copy. refers to Book.Copy",
			"owner type oneof preview one of 2 fields",
			"| 5 member type string",
			"| 6 branch type group Branch refers to Book.Branch",
			"extensions preview 100 to 199, 500, 1000 to max · [verification = UNVERIFIED]",
			"Copy type message preview 2 fields · Each copy. refers to Book.Copy",
			"Branch type message preview 1 field refers to Book.Branch",
			"extend Loan type extend preview 1 field drills"]);
		Trail(tree, "Genre").Level.Note.Should().Be("[allow_alias = true]");
		Rows(tree, "Genre").Should().Equal(["0 NOVEL", "0 ROMAN", "8 POEMS"]);
		Rows(tree, "extend Book").Should().Equal([
			"100 archive_box type optional string",
			"101 scan type repeated group Scan refers to Scan",
			"extended message type Book refers to Book"]);
		var loan = Trail(tree, "Book > extend Loan");
		LevelRowText.Describe(loan.Level.Rows).Should().Equal(["101 book type optional Book refers to Book", "extended message type Loan refers to Loan"]);
		loan.DepthOf(loan.Level.Rows[0]).Should().Be(1);
	}

	[VerifyTest]
	public void AnEditionShowsWhatIsExportedAndItsFeatures()
	{
		var tree = Tree(Source("museum.proto"));

		tree.Root.Note.Should().Be("edition 2024");
		LevelRowText.Describe(tree.Root.Rows)[0].Should().Be("Exhibit type export message preview 2 fields · What the museum shows. refers to Exhibit");
		Rows(tree, "Exhibit").Should().Equal([
			"1 title type string preview [features.field_presence = LEGACY_REQUIRED]",
			"2 maker type Maker preview [features.message_encoding = DELIMITED] refers to Exhibit.Maker",
			"reserved preview 7, colour, size",
			"Maker type local message preview 1 field refers to Exhibit.Maker",
			"Kind type local enum preview 1 value refers to Exhibit.Kind"]);
	}

	[VerifyTest]
	public void ANestedTypeWithTheNameOfAnOuterOneOpensFromInsideItsMessage()
	{
		var tree = Tree(Source("nested.proto"));

		Rows(tree, "Shelf").Take(6).Should().Equal([
			"1 box type Box preview The box declared in this message. refers to Shelf.Box",
			"2 outer_box type Box preview The box of the file, named from the root. refers to Box",
			"3 package_box type v1.Box preview The same one, named by a part of the package. refers to Box",
			"4 lid type Box.Lid refers to Shelf.Box.Lid",
			"5 size type Size refers to Size",
			"6 kept_for type google.protobuf.Duration"]);
		Rows(tree, "Shelf > box").Take(4).Should().Equal([
			"1 code type string",
			"2 size type Size refers to Shelf.Box.Size",
			"3 inside type repeated Box refers to Shelf.Box",
			"4 lid type Lid refers to Shelf.Box.Lid"]);
		Rows(tree, "Shelf > box > lid").Should().Equal(["1 on type Box refers to Shelf.Box", "2 shelf type Shelf refers to Shelf"]);
		Rows(tree, "Ramp").Should().Equal([
			"1 box type Box refers to Box",
			"2 shelf_box type Shelf.Box refers to Shelf.Box",
			"3 lids type map<int32, Shelf.Box.Lid> refers to Shelf.Box.Lid"]);
		(Trail(tree, "Shelf > box").Level.Title, Trail(tree, "Ramp > box").Level.Title).Should().Be(("Shelf.Box", "Box"));
	}

	/// <summary>The path a field of <c>M</c> with the type refers to, or nothing. <c>M</c> holds <c>N</c> and <c>E</c>, and the file <c>M</c>, <c>N</c> and <c>S</c>.</summary>
	[VerifyTest]
	[Row("a.b", "N", "M.N")]
	[Row("a.b", "M", "M")]
	[Row("a.b", "M.N", "M.N")]
	[Row("a.b", ".a.b.N", "N")]
	[Row("a.b", ".N", null)]
	[Row("a.b", ".b.N", null)]
	[Row("a.b", "b.N", "N")]
	[Row("a.b", "a.b.N", "N")]
	[Row("a.b", "a.N", null)]
	[Row("a.b", "a.b", null)]
	[Row("a.b", "N.M", null)]
	[Row("a.b", "E.N", null)]
	[Row("a.b", "S", null)]
	[Row("a.b", "S.N", null)]
	[Row("a.b", "f", null)]
	[Row("a.b", "ab.N", null)]
	[Row("", "N", "M.N")]
	[Row("", ".N", "N")]
	[Row("", ".M.N", "M.N")]
	[Row("", "a.N", null)]
	// The first part is the package M inside the message's own name, so nothing of the package above it is seen.
	[Row("M.b", "M.b.N", null)]
	[Row("M.b", ".M.b.N", "N")]
	public void ATypeIsLookedUpFromTheInnermostScopeOutwards(string package, string type, string? path)
	{
		var tree = Tree($"protobuf\nsyntax = \"proto3\";\n{(package.Length == 0 ? "" : $"package {package};")}\nmessage M {{ {type} f = 1; message N {{}} enum E {{ Z = 0; }} }}\nmessage N {{}}\nservice S {{}}");

		Trail(tree, "M").Level.Rows[0].Reference.Should().Be(path);
	}

	[VerifyTest]
	public void AFieldWithTheNameOfATypeDoesNotHideIt()
	{
		var tree = Tree("protobuf\nsyntax = \"proto3\";\nmessage M { Line Line = 1; Line.Part part = 2; }\nmessage Line { message Part {} }");

		Rows(tree, "M").Should().Equal(["1 Line type Line refers to Line", "2 part type Line.Part refers to Line.Part"]);
	}

	[VerifyTest]
	public void TwoExtendBlocksOfOneMessageEachOpen()
	{
		var tree = Tree("protobuf\nimport \"b.proto\";\nextend b.C { optional int32 d = 100; }\nextend b.C { optional int32 e = 101; }");

		LevelRowText.Describe(tree.Root.Rows).Take(2).Should().Equal([
			"extend b.C type extend preview 1 field drills",
			"extend b.C key extend b.C 2 type extend preview 1 field drills"]);
		Rows(tree, "extend b.C").Should().Equal(["100 d type optional int32", "extended message type b.C"]);
		Rows(tree, "extend b.C 2").Should().Equal(["101 e type optional int32", "extended message type b.C"]);
	}

	[VerifyTest]
	public void WhatIsDeprecatedIsStruckThrough()
	{
		var tree = Tree("protobuf\nsyntax = \"proto3\";\nservice S { option deprecated = true; rpc R(M) returns (M) { option deprecated = true; } }\nmessage M { option deprecated = true; option (a) = 1; }\nenum E { Z = 0 [deprecated = true, debug_redact = true]; Y = 1 [deprecated = false]; }");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"S type service preview 1 RPC deprecated refers to S",
			"M type message preview 0 fields deprecated refers to M",
			"E type enum preview 2 values refers to E"]);
		Rows(tree, "S").Should().Equal(["R type M preview M deprecated drills"]);
		Trail(tree, "M").Level.Note.Should().Be("[(a) = 1]");
		Rows(tree, "E").Should().Equal(["0 Z preview [debug_redact = true] deprecated", "1 Y preview [deprecated = false]"]);
	}

	[VerifyTest]
	public void AnRpcNamedStreamKeepsItsName()
	{
		var tree = Tree("protobuf\nsyntax = \"proto3\";\nservice S { rpc stream(stream M) returns (stream M); }\nmessage M {}");

		var row = Trail(tree, "S").Level.Rows[0];

		(row.Name, row.Chips[0].Text, row.Badges[0].Text).Should().Be(("stream", "stream ", "stream "));
	}

	/// <summary>Every way a viewer can walk down messages that name each other ends, because a message is on a trail once.</summary>
	[VerifyTest]
	public void EveryWalkOfAViewerEndsWithEachMessageOnceOnItsTrail()
	{
		var tree = Tree(Source("nested.proto"));
		var deepest = 0;

		Walk(LevelTrail.Top(tree));

		deepest.Should().Be(5, "the longest trail has Ramp, a lid, its box, its shelf and the box of the file");
		void Walk(LevelTrail trail)
		{
			deepest = Math.Max(deepest, trail.Depth);
			var types = Enumerable.Range(0, trail.Depth).Select(d => trail.RowAt(d).Reference).OfType<string>().ToList();
			types.Should().HaveCount(types.Distinct().Count());
			foreach (var row in trail.Level.Rows)
			{
				if (trail.DepthOf(row) < 0 && trail.Drill(row) is { } down)
				{
					Walk(down);
				}
			}
		}
	}
}
