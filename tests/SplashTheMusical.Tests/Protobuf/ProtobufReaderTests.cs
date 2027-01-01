using SplashTheMusical.Diagrams.Protobuf;

namespace SplashTheMusical.Tests.Protobuf;

/// <summary>What the reader of a <c>.proto</c> file gives: each declaration at its place, with its comments.</summary>
public class ProtobufReaderTests
{
	[VerifyTest]
	public void AFileOfProto3IsReadWithItsComments() =>
		Holds(
			"orders.proto",
			""""
			Proto3
			4:1 proto3
			7:1 package shop.orders.v1 - The orders of a shop.
			9:1 import google/protobuf/timestamp.proto
			10:1 import public shop/money.proto - Prices
			24:1 service OrderService - Takes orders and follows them.||Every call needs a customer.
			  26:3 rpc Place(PlaceRequest) returns (Order) - Places an order.
			    27:5 option (google.api.http) = { post: "/v1/orders" body: "*" }
			    31:5 option deprecated = false
			  33:3 rpc Watch(WatchRequest) returns (stream Order) - Sends each change
			  34:3 rpc Upload(stream .shop.orders.v1.Line) returns (Summary)
			  35:3 rpc Chat(stream Note) returns (stream Note)
			12:1 option java_package = "com.example.shop"
			13:1 option (shop.audit) = { level: HIGH tags: ["orders", 'a "quoted" one'] owner { name: "shop" } }
			39:1 message Order - An order of one customer.
			  49:3 oneof payment - How it is paid.
			    50:5 option (shop.exclusive) = true
			  40:3 string id = 1
			  41:3 optional string note = 2 - What the customer|wrote
			  45:3 repeated Line lines = 3 - The lines,|in their order.
			    45:28 option packed = false
			    45:44 option (shop.column).width = 12
			  46:3 map<string, .shop.orders.v1.Line> by_sku = 4
			    46:49 option deprecated = true
			  47:3 google.protobuf.Timestamp placed_at = 16
			  51:5 Card card = 5 in payment
			  52:5 string voucher = 6 in payment - A code
			    52:25 option json_name = "voucher" "Code"
			  54:3 State state = 7
			  55:3 reserved 8 10..12 100..max - Once the colour
			  56:3 reserved colour size
			  67:3 message Card - Never logged
			    67:18 string number = 1
			  59:3 enum State - Where an order is.
			    60:5 STATE_UNSPECIFIED = 0
			    61:5 STATE_OPEN = 1
			      61:21 option (shop.label) = "open"
			    62:5 STATE_CLOSED = -1
			    63:5 reserved -5..-2 9..max
			    64:5 reserved STATE_LOST
			70:1 message Line
			  70:16 string sku = 1
			  70:32 int32 count = 2
			71:1 message PlaceRequest
			  71:24 Order order = 1
			72:1 message WatchRequest
			  72:24 string id = 1
			73:1 message Summary
			  73:19 int32 count = 1
			74:1 message Note
			  76:3 string message = 1 - A keyword may be a field's name.
			  77:3 string syntax = 2
			  78:3 string optional = 3
			  79:3 repeated string repeated = 4
			  80:3 string stream = 5
			  81:3 string max = 6
			  82:3 map other = 7
			  83:3 string reserved = 8
			  84:3 message map
			"""");

	[VerifyTest]
	public void AFileWithoutASyntaxLineIsReadAsProto2WithItsComments() =>
		Holds(
			"library.proto",
			"""
			Proto2
			3:1 package library - A file without a syntax line is proto2.
			5:1 import weak library/old.proto
			8:1 message Book - A book.
			  17:3 oneof owner
			  9:3 required string isbn = 1
			  10:3 optional int32 pages = 2 - Unknown when -1
			    10:29 option default = -1
			  11:3 optional double weight = 3
			    11:31 option default = inf
			  13:3 repeated Copy copy = 4 group - Each copy.
			  18:5 string member = 5 in owner
			  19:5 Branch branch = 6 in owner group
			  21:3 extensions 100..199 500
			  22:3 extensions 1000..max
			    22:27 option verification = UNVERIFIED
			  13:3 message Copy - Each copy.
			    14:5 required int64 shelf = 1
			    15:5 optional bool lent = 2
			  19:5 message Branch
			    19:24 optional string name = 1
			  23:3 extend Loan
			    23:17 optional Book book = 101
			26:1 message Loan
			  26:16 extensions 100..max
			31:3 message Scan
			  31:31 optional bytes image = 1
			34:1 enum Genre
			  35:3 option allow_alias = true
			  36:3 NOVEL = 0
			  37:3 ROMAN = 0
			  38:3 POEMS = 8
			29:1 extend .library.Book - What the archive adds.
			  30:3 optional string archive_box = 100
			  31:3 repeated Scan scan = 101 group
			""");

	[VerifyTest]
	public void AFileOfAnEditionIsReadWithItsComments() =>
		Holds(
			"museum.proto",
			"""
			Edition
			2:1 2024 - The newest one
			4:1 package museum
			6:1 import museum/rooms.proto
			7:1 import option museum/options.proto
			9:1 option features.field_presence = EXPLICIT
			12:1 export message Exhibit - What the museum shows.
			  13:3 string title = 1
			    13:21 option features.field_presence = LEGACY_REQUIRED
			  14:3 Maker maker = 2
			    14:20 option features.message_encoding = DELIMITED
			  15:3 reserved colour size
			  16:3 reserved 7
			  17:3 local message Maker
			    17:25 string name = 1
			  18:3 local enum Kind
			    18:21 KIND_UNSPECIFIED = 0
			""");

	[VerifyTest]
	public void TheDocumentKeepsTheTextAfterTheKeywordLine()
	{
		var document = NotNull(ProtobufText.Read("protobuf \r\nsyntax = 'proto2';\r\n\r\n// A\r\nmessage A {}\r\n", out var problems));

		problems.Should().BeEmpty();
		document.DiagramType.Should().Be("protobuf");
		document.Text.Should().Be("syntax = 'proto2';\r\n\r\n// A\r\nmessage A {}\r\n");
		ProtobufText.Describe(document.File).Should().Equal(["Proto2", "2:1 proto2", "5:1 message A - A"]);
	}

	[VerifyTest]
	[Row("protobuf")]
	[Row("protobuf\n")]
	[Row("protobuf\n// Nothing yet.\n")]
	[Row("protobuf\n;;")]
	public void AFileMayDeclareNothing(string source) => ProtobufText.Describe(ProtobufText.FileOf(source)).Should().Equal(["Proto2"]);

	[VerifyTest]
	public void AMarkOfTheByteOrderBeforeTheFileIsSkipped() =>
		ProtobufText.FileOf("protobuf\n\uFEFFsyntax = \"proto3\";").Syntax.Should().Be(ProtobufSyntax.Proto3);

	[VerifyTest]
	[Row("// Above\nstring id = 1;", "Above")]
	[Row("// One\n//\n//   Two\nstring id = 1;", "One\n\nTwo")]
	[Row("/// A\n//// B\nstring id = 1;", "A\nB")]
	[Row("/** A\n  * B\n  *\n  *\n  * C **/\nstring id = 1;", "A\nB\n\nC")]
	[Row("/* A\r\n * B */\r\nstring id = 1;", "A\nB")]
	[Row("/****\n * A\n ****/ string id = 1;", "A")]
	[Row("/* *A* */\nstring id = 1;", "*A*")]
	[Row("// Far\n\n// Near\nstring id = 1;", "Near")]
	[Row("// Far\n\nstring id = 1;", null)]
	[Row("// A\n/* B */\nstring id = 1;", "B")]
	[Row("/* B */\n// A\nstring id = 1;", "A")]
	[Row("string id = 1; // After", "After")]
	[Row("string id = 1; /* A */ // B\n", "A\nB")]
	[Row("string id = 1; /* A\n B */", "A\nB")]
	[Row("// Above\nstring id = 1; // After\n// Later", "Above\nAfter")]
	[Row("string id = 1;\n// Later", null)]
	[Row("string /* In */ id = /* it */ 1 // x\n;", null)]
	[Row("string id = 1; /* Between */ string no = 2;", null)]
	[Row("/**/ string id = 1; //", null)]
	public void ACommentAboveAFieldAndOneAfterItAreItsDescription(string fields, string? description) =>
		ProtobufText.FileOf($"protobuf\nsyntax = \"proto3\";\nmessage A {{\n{fields}\n}}").Messages[0].Fields[0].Description.Should().Be(description);

	[VerifyTest]
	[Row("message A { // Open\n}", "Open")]
	[Row("// Above\nmessage A { // Open\n  // The end\n} // No", "Above\nOpen")]
	[Row("message A {} // Whole", "Whole")]
	[Row("message A { string id = 1; /* Field */ } // Whole", "Whole")]
	public void ACommentAfterABlockStartsOrAfterABlockOfOneLineIsItsDescription(string message, string description) =>
		ProtobufText.FileOf("protobuf\nsyntax = \"proto3\";\n" + message).Messages[0].Description.Should().Be(description);

	[VerifyTest]
	[Row("1")]
	[Row("-1.5e+3")]
	[Row("+ .5f")]
	[Row("0x1F")]
	[Row("-inf")]
	[Row("true")]
	[Row("shop.Level.HIGH")]
	[Row("\"a\\\"b\\x41\\101\\u00e9\\U0001F600\" 'c'")]
	[Row("{}")]
	[Row("{ a: 1; b <c: [1, 2]> d { e: \"}\" } # f\n}", "{ a: 1; b <c: [1, 2]> d { e: \"}\" } # f }")]
	[Row("{ // note\n  a: 1 /* b */ }", "{ a: 1 }")]
	public void AnOptionKeepsItsValueAsItIsWritten(string value, string? kept = null)
	{
		var file = ProtobufText.FileOf($"protobuf\nsyntax = \"proto3\";\noption (.shop.audit).level.(x) = {value};\nmessage A {{}}");

		file.Options[0].Name.Should().Be("(.shop.audit).level.(x)");
		file.Options[0].Value.Should().Be(kept ?? value);
		file.Messages.Should().HaveCount(1);
	}

	[VerifyTest]
	[Row("syntax")]
	[Row("import")]
	[Row("package")]
	[Row("message")]
	[Row("enum")]
	[Row("service")]
	[Row("extend")]
	[Row("extensions")]
	[Row("oneof")]
	[Row("option")]
	[Row("group")]
	[Row("map")]
	[Row("reserved")]
	[Row("required")]
	[Row("optional")]
	[Row("repeated")]
	[Row("rpc")]
	[Row("returns")]
	[Row("stream")]
	[Row("to")]
	[Row("max")]
	[Row("export")]
	[Row("local")]
	[Row("int32")]
	[Row("inf")]
	[Row("true")]
	public void AKeywordMayBeTheNameOfAFieldAMessageAndAPackage(string word)
	{
		var file = ProtobufText.FileOf($"protobuf\nsyntax = \"proto3\";\npackage {word}.{word};\nmessage {word} {{ string {word} = 1; repeated .{word}.{word} b = 2; }}");

		NotNull(file.Package).Name.Should().Be($"{word}.{word}");
		file.Messages[0].Name.Should().Be(word);
		file.Messages[0].Fields[0].Name.Should().Be(word);
		file.Messages[0].Fields[1].Type.Name.Should().Be($".{word}.{word}");
	}

	[VerifyTest]
	public void TheVisibilityWordsAreTypesOfAFieldBeforeEdition2024()
	{
		var fields = ProtobufText.FileOf("protobuf\nedition = \"2023\";\nmessage A { local.B b = 1; export c = 2; }").Messages[0].Fields;

		fields.Select(f => f.Type.Name).Should().Equal(["local.B", "export"]);
	}

	[VerifyTest]
	public void ATypeKnowsItsPlaceAndWhetherTheLanguageHasIt()
	{
		var fields = ProtobufText.FileOf("protobuf\nsyntax = \"proto3\";\nmessage A {\n  repeated int32 a = 1;\n  map<string, shop . B> b = 2;\n}").Messages[0].Fields;

		fields[0].Type.IsScalar.Should().BeTrue();
		(fields[0].Type.Line, fields[0].Type.Column).Should().Be((4, 12));
		NotNull(fields[1].MapKey).IsScalar.Should().BeTrue();
		fields[1].Type.Name.Should().Be("shop.B");
		fields[1].Type.IsScalar.Should().BeFalse();
		(fields[1].Type.Line, fields[1].Type.Column).Should().Be((5, 15));
	}

	private static void Holds(string name, string declarations) =>
		ProtobufText.Describe(ProtobufText.FileOf(ProtobufText.Corpus(name))).Should().Equal(declarations.ReplaceLineEndings("\n").Split('\n'));

	[VerifyTest]
	public void AKeywordMayBeAPartOfATypeBeforeABlock()
	{
		var file = ProtobufText.FileOf(
			"""
			protobuf
			syntax = "proto3";
			extend a.extend.message.B {
			  string c = 1;
			}
			service S {
			  rpc Get(a.message.B) returns (stream a.extend.B) {
			    option (a.option.b) = { c {} d: [{}, {}] };
			  }
			  rpc Put(a.rpc.B) returns (a.option.B);
			}
			""".ReplaceLineEndings("\n"));

		file.Extends[0].Name.Should().Be("a.extend.message.B");
		file.Services[0].Rpcs.Select(r => $"{r.Request.Name} {r.Response.Name}").Should().Equal(["a.message.B a.extend.B", "a.rpc.B a.option.B"]);
	}
}
