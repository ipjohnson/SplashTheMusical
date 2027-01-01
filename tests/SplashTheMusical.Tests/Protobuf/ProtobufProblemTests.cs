namespace SplashTheMusical.Tests.Protobuf;

/// <summary>What the reader of a <c>.proto</c> file refuses and warns of: each wrong token is one problem at its place.</summary>
public class ProtobufProblemTests
{
	[VerifyTest]
	[Row("protobuf syntax", "1:10: error: The keyword line holds only 'protobuf', and the schema starts on the next line.")]
	[Row("protobuf\nsyntax \"proto3\";", "2:8: error: Expected '=', not '\"proto3\"'.")]
	[Row("protobuf\nsyntax = proto3;", "2:10: error: Expected \"proto2\" or \"proto3\", not 'proto3'.")]
	[Row("protobuf\nsyntax = \"proto4\";\nmessage A { string id = 1; }", "2:10: error: The syntax is \"proto2\" or \"proto3\", and not 'proto4'. A later version of the language is an edition.")]
	[Row("protobuf\nedition = 2023;", "2:11: error: Expected an edition in quotes, such as \"2023\", not '2023'.")]
	[Row("protobuf\nedition = \"2022\";", "2:11: error: An edition is a year from 2023 on, such as \"2023\", and '2022' is none.")]
	[Row("protobuf\nedition = \"next\";", "2:11: error: An edition is a year from 2023 on, such as \"2023\", and 'next' is none.")]
	[Row("protobuf\npackage a;\nsyntax = \"proto3\";", "3:1: error: The syntax line is the first line of a file, before every other declaration.")]
	public void AWrongFirstLineIsRefusedAtItsPlace(string source, string error) => Refuses(source, error);

	[VerifyTest]
	[Row("import shop;", "3:8: error: Expected the path of a file in quotes, not 'shop'.")]
	[Row("import public;", "3:14: error: Expected the path of a file in quotes, not ';'.")]
	[Row("import \"a.proto\" public;", "3:18: error: Expected ';', not 'public'.")]
	[Row("package 5;", "3:9: error: Expected the name of the package, not '5'.")]
	[Row("package a.;", "3:11: error: Expected a name after the '.', not ';'.")]
	[Row("package a;\npackage b;", "4:1: error: The file has the package 'a' from line 3 on, and a file has one package.")]
	[Row("option = 1;", "3:8: error: Expected the name of an option, not '='.")]
	[Row("option (a = 1;", "3:11: error: Expected ')', not '='.")]
	[Row("option a 1;", "3:10: error: Expected '=', not '1'.")]
	[Row("option a = ;", "3:12: error: Expected the value of the option 'a', not ';'.")]
	[Row("option a = -b;", "3:13: error: Expected a number, not 'b'.")]
	[Row("option a = b.1;", "3:13: error: Expected ';', not '.1'.")]
	[Row("option a = { b: 1 }", "3:20: error: Expected ';', not the end of the file.")]
	[Row("option a = { b { c: 1 }", "3:24: error: The value of the option 'a' of line 3 has no '}' at its end.")]
	[Row("mesage A { string id = 1; }", "3:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not 'mesage'.")]
	[Row("rpc A(B) returns (C);", "3:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not 'rpc'.")]
	[Row("\"message\"", "3:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not '\"message\"'.")]
	[Row("message A {} }", "3:14: error: The '}' has no '{' before it.")]
	[Row("message {}", "3:9: error: Expected the name of the message, not '{'.")]
	[Row("message A;", "3:10: error: Expected '{', not ';'.")]
	[Row("message A : B { string id = 1; }", "3:11: error: Expected '{', not ':'.")]
	[Row("message A\n  string id = 1;\n}", "4:3: error: Expected '{', not 'string'.")]
	[Row("message A string id = 1; }", "3:11: error: Expected '{', not 'string'.")]
	[Row("message A { message B string b = 1; } string c = 2; }", "3:23: error: Expected '{', not 'string'.")]
	[Row("message A\nmessage B { string id = 1; }", "4:1: error: Expected '{', not 'message'.")]
	[Row("message A {\n  string id = 1;\n", "5:1: error: The message 'A' of line 3 has no '}' at its end.")]
	[Row("message A { message B {", "3:24: error: The message 'B' of line 3 has no '}' at its end.")]
	[Row("message A {}\nenum A {}", "4:6: error: The file declares 'A' twice.")]
	[Row("extend int32 {}", "3:8: warning: Expected the message to extend, and 'int32' is no message.", false)]
	[Row("extend { }", "3:8: error: Expected the message to extend, not '{'.")]
	[Row("enum 5 {}", "3:6: error: Expected the name of the enum, not '5'.")]
	[Row("service \"A\" {}", "3:9: error: Expected the name of the service, not '\"A\"'.")]
	[Row("message A { string größe = 1; }", "3:20: error: A name holds only the letters A to Z and a to z, digits and _.")]
	[Row("message A {\u00A0}", "3:12: error: Expected a field or another declaration of the message 'A', not the character U+00A0.")]
	[Row("message 😀 {}", "3:9: error: Expected the name of the message, not the character U+1F600.")]
	[Row("/* A", "3:1: error: The comment has no '*/' at its end.")]
	[Row("message A { /* B }", "3:13: error: The comment has no '*/' at its end.")]
	public void AWrongTokenOfAFileIsOneProblemAtItsPlace(string text, string problem, bool isError = true) => Reports("protobuf\nsyntax = \"proto3\";\n" + text, problem, isError);

	[VerifyTest]
	[Row("5 id = 1;", "4:1: error: Expected a field or another declaration of the message 'A', not '5'.")]
	[Row("repeated = 1;", "4:10: error: Expected the type of the field, not '='.")]
	[Row("string = 1;", "4:8: error: Expected the name of the field, not '='.")]
	[Row("string.b c = 1;", "4:7: error: Expected the name of the field, not '.'.")]
	[Row("string id;", "4:10: error: Expected '=' and the number of the field 'id', not ';'.")]
	[Row("string id = ;", "4:13: error: Expected the number of the field 'id', not ';'.")]
	[Row("string id = -1;", "4:13: error: Expected the number of the field 'id', not '-'.")]
	[Row("string id = 1.5;", "4:13: error: Expected the number of the field 'id', not '1.5'.")]
	[Row("string id = 0;", "4:13: error: Expected the number of the field 'id', which is from 1 to 536870911.")]
	[Row("string id = 536870912;", "4:13: error: Expected the number of the field 'id', which is from 1 to 536870911.")]
	[Row("string id = 99999999999999999999999;", "4:13: error: Expected the number of the field 'id', which is from 1 to 536870911.")]
	[Row("string id = 1a;", "4:13: error: '1a' is not a number.")]
	[Row("string id = 08;", "4:13: error: A number that starts with 0 is octal, and holds only the digits 0 to 7.")]
	[Row("string id = 0xG;", "4:13: error: A number that starts with 0x holds only the digits 0 to 9 and A to F after it.")]
	[Row("string id = 1 2;", "4:15: error: Expected ';', not '2'.")]
	[Row("string id = 1\nstring no = 2;", "5:1: error: Expected ';', not 'string'.")]
	[Row("string id = 1", "5:1: error: Expected ';', not '}'.")]
	[Row("string id = 1 [];", "4:16: error: Expected the name of an option, not ']'.")]
	[Row("string id = 1 [a];", "4:17: error: Expected '=', not ']'.")]
	[Row("string id = 1 [a = 1;", "4:21: error: Expected ',' or ']', not ';'.")]
	[Row("string id = 1 [(a) {b: 1}, c = 2];", "4:20: error: Expected '=', not '{'.")]
	[Row("string id = 1 [a = \"b];", "4:20: error: The string has no \" at its end.")]
	[Row("string id = 1 [\n  a = \"b,\n  c = 1\n];", "5:7: error: The string has no \" at its end.")]
	[Row("string id = 1 [a = { b: 'c };", "4:25: error: The string has no ' at its end.")]
	[Row("string id = 1 [a = { b: 'c\n d { e: 1 } }];", "4:25: error: The string has no ' at its end.")]
	[Row("string id = 1 [a = \"\\q\"];", "4:21: error: A string has no escape '\\q'. Write '\\\\' for a backslash.")]
	[Row("string id = 1 [a = \"b\\x\"];", "4:22: error: The escape '\\x' has a hexadecimal digit after it.")]
	[Row("string id = 1 [a = \"\\u12\"];", "4:21: error: The escape '\\u' has 4 hexadecimal digits after it.")]
	[Row("string id = 1 [a = \"\\U00110000\"];", "4:21: error: The escape '\\U' gives a character of Unicode, which is at most 0010FFFF.")]
	[Row("string id = 1;\nint32 id = 2;", "5:7: error: The message 'A' declares 'id' twice.")]
	[Row("string id = 1;\nmessage id {}", "5:9: error: The message 'A' declares 'id' twice.")]
	[Row("map<string> a = 1;", "4:11: error: Expected ',', not '>'.")]
	[Row("map<, B> a = 1;", "4:5: error: Expected the type of the map's keys, not ','.")]
	[Row("map<string, B a = 1;", "4:15: error: Expected '>', not 'a'.")]
	[Row("map.5 a = 1;", "4:4: error: Expected the name of the field, not '.5'.")]
	[Row("map. = 1;", "4:6: error: Expected a name after the '.', not '='.")]
	[Row("oneof { string id = 1; }", "4:7: error: Expected the name of the oneof, not '{'.")]
	[Row("oneof b { string c = 1; 5 }\nstring d = 2;", "4:25: error: Expected a field or another declaration of the message 'A', not '5'.")]
	[Row("string b = 1;\noneof b { string c = 2; }", "5:7: error: The message 'A' declares 'b' twice.")]
	[Row("reserved;", "4:9: error: Expected a number or a name to reserve, not ';'.")]
	[Row("reserved 1, \"b\";", "4:13: error: Expected a number, not '\"b\"'.")]
	[Row("reserved \"b\", 1;", "4:15: error: Expected a name in quotes, not '1'.")]
	[Row("reserved 1 to;", "4:14: error: Expected the last number of the range or 'max', not ';'.")]
	[Row("reserved 5 to 2;", "4:15: error: The range ends at 2, which is before its first number, 5.")]
	[Row("reserved 0;", "4:10: error: Expected a number or a name to reserve, which is from 1 to 536870911.")]
	public void AWrongTokenOfAMessageIsOneProblemAtItsPlace(string fields, string error) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nmessage A {{\n{fields}\n}}\nmessage B {{}}", error);

	[VerifyTest]
	[Row("5 = 1;", "4:1: error: Expected a value of the enum 'A', not '5'.")]
	[Row("B;", "4:2: error: Expected '=' and the number of the value 'B', not ';'.")]
	[Row("B = C;", "4:5: error: Expected the number of the value 'B', not 'C'.")]
	[Row("B = - 2147483649;", "4:7: error: Expected the number of the value 'B', which is from -2147483648 to 2147483647.")]
	[Row("B = 0 [c = 1;", "4:13: error: Expected ',' or ']', not ';'.")]
	[Row("B = 0;\nB = 1;", "5:1: error: The enum 'A' declares 'B' twice.")]
	public void AWrongTokenOfAnEnumIsOneProblemAtItsPlace(string values, string error) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nenum A {{\n{values}\n}}\nmessage M {{}}", error);

	[VerifyTest]
	[Row("string id = 1;", "4:1: error: Expected an 'rpc' or an 'option' of the service 'S', not 'string'.")]
	[Row("rpc (A) returns (B);", "4:5: error: Expected the name of the rpc, not '('.")]
	[Row("rpc Get A returns (B);", "4:9: error: Expected '(', not 'A'.")]
	[Row("rpc Get() returns (B);", "4:9: error: Expected the message of the request, not ')'.")]
	[Row("rpc Get(stream) returns (B);", "4:15: error: Expected the message of the request, not ')'.")]
	[Row("rpc Get(A B) returns (B);", "4:11: error: Expected ')', not 'B'.")]
	[Row("rpc Get(A) return (B);", "4:12: error: Expected 'returns', not 'return'.")]
	[Row("rpc Get(A) returns;", "4:19: error: Expected '(', not ';'.")]
	[Row("rpc Get(A) returns (B) { deprecated = true; }", "4:26: error: Expected an 'option' of the rpc 'Get', not 'deprecated'.")]
	[Row("rpc Get(A) returns (B)\nrpc Put(A) returns (B);", "5:1: error: Expected ';', not 'rpc'.")]
	[Row("rpc Get(A) returns (B);\nrpc Get(A) returns (B);", "5:5: error: The service 'S' declares 'Get' twice.")]
	public void AWrongTokenOfAServiceIsOneProblemAtItsPlace(string rpcs, string error) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nservice S {{\n{rpcs}\n}}\nmessage M {{}}", error);

	[VerifyTest]
	[Row("syntax = \"proto2\";", "string id = 1;", "4:1: warning: A field of proto2 has 'optional', 'required' or 'repeated' before its type. A file without a syntax line is proto2.")]
	[Row("", "group B = 1 {}", "4:1: warning: A field of proto2 has 'optional', 'required' or 'repeated' before its type. A file without a syntax line is proto2.")]
	[Row("", "optional group b = 1 {}", "4:16: warning: The name of the group 'b' does not start with a capital letter.")]
	[Row("", "optional map<string, B> b = 1;", "4:1: warning: A map has no label, such as 'optional'.")]
	[Row("", "oneof a { required B b = 1; }", "4:11: warning: A field of a oneof has no label, such as 'required'.")]
	[Row("", "oneof a { map<int32, B> b = 1; }", "4:11: warning: A map may not be a field of a oneof.")]
	[Row("", "extend B { map<bool, B> b = 1; }", "4:12: warning: A map may not be a field of an 'extend' block.")]
	[Row("", "map<B, B> b = 1;", "4:5: warning: The keys of a map are strings, integers or bools.")]
	[Row("", "map<double, B> b = 1;", "4:5: warning: The keys of a map are strings, integers or bools.")]
	[Row("", "reserved b;", "4:10: warning: A reserved name is in quotes before editions.")]
	[Row("", "enum B { C = 0; }\nenum D { C = 0; }", "5:10: warning: The name 'C' is taken around the enum 'D', where protobuf puts the names of its values.")]
	[Row("syntax = \"proto3\";", "required string id = 1;", "4:1: warning: Proto3 has no 'required'.")]
	[Row("syntax = \"proto3\";", "repeated group B = 1 {}", "4:10: warning: Proto3 has no groups. A message declared beside the field takes the place of one.")]
	[Row("syntax = \"proto3\";", "extensions 4 to max;", "4:1: warning: A message of proto3 has no 'extensions'.")]
	[Row("edition = \"2023\";", "optional string id = 1;", "4:1: warning: Editions have no 'optional'. The feature field_presence takes its place.")]
	[Row("edition = \"2023\";", "group B = 1 {}", "4:1: warning: Editions have no groups. A message declared beside the field takes the place of one.")]
	[Row("edition = \"2023\";", "reserved \"b\";", "4:10: warning: A reserved name has no quotes in an edition.")]
	public void WhatTheSyntaxDoesNotAllowAndALevelCanShowIsAWarning(string syntax, string fields, string warning) =>
		ProtobufText.FileOf($"protobuf\n{syntax}\nmessage A {{\n{fields}\n}}", warning).Messages.Should().HaveCount(1);

	[VerifyTest]
	[Row("proto3", "import option \"a\";", "3:8: warning: 'import option' needs edition 2024 or later.")]
	[Row("proto3", "local message A {}", "3:1: warning: 'local' needs edition 2024 or later.")]
	[Row("2024", "import weak \"a\";", "3:8: warning: Edition 2024 and later have no 'import weak'. They have 'import option'.")]
	[Row("proto3", "service A { rpc Get(string) returns (B); }", "3:21: warning: Expected the message of the request, and 'string' is no message.")]
	public void WhatTheSyntaxDoesNotAllowInAFileIsAWarning(string syntax, string text, string warning) =>
		ProtobufText.FileOf($"protobuf\n{(syntax == "2024" ? "edition" : "syntax")} = \"{syntax}\";\n{text}", warning);

	[VerifyTest]
	public void AVisibilityStandsBeforeAMessageOrAnEnum() =>
		Refuses("protobuf\nedition = \"2024\";\nmessage A { local B b = 1; string c = 2; }", "3:19: error: Expected 'message' or 'enum' after 'local', not 'B'.");

	[VerifyTest]
	public void TheReaderGoesOnAtTheNextDeclarationAfterEachProblem() =>
		Refuses(
			"""
			protobuf
			syntax = "proto3";
			import "a.proto
			package shop
			mesage Early { string id = 1; }
			message Order {
			  string id 1;
			  Line line = x;
			  message Inner { string = 1; }
			  string note = 4;
			  enum State { OPEN = ; CLOSED = 1 }
			}
			service Orders {
			  rpc Get(Order) returns Order;
			  rpc Put(Order) returns (Order) { option a = ; }
			  get();
			}
			enum Last { A = b; }
			""".ReplaceLineEndings("\n"),
			"3:8: error: The string has no \" at its end.",
			"5:1: error: Expected ';', not 'mesage'.",
			"7:13: error: Expected '=' and the number of the field 'id', not '1'.",
			"8:15: error: Expected the number of the field 'line', not 'x'.",
			"9:26: error: Expected the name of the field, not '='.",
			"11:23: error: Expected the number of the value 'OPEN', not ';'.",
			"11:36: error: Expected ';', not '}'.",
			"14:26: error: Expected '(', not 'Order'.",
			"15:47: error: Expected the value of the option 'a', not ';'.",
			"16:3: error: Expected an 'rpc' or an 'option' of the service 'Orders', not 'get'.",
			"18:17: error: Expected the number of the value 'A', not 'b'.");

	/// <summary>A string with no end holds the rest of its line, and with it the ends of what the line is in.</summary>
	[VerifyTest]
	[Row("import \"a;\n= 5;\nmessage A {}", "3:8: error: The string has no \" at its end.\n4:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not '='.")]
	[Row("message A {\n  reserved \"b;\n  5;\n}", "4:12: error: The string has no \" at its end.\n5:3: error: Expected a field or another declaration of the message 'A', not '5'.")]
	[Row("enum E {\n  A = 0 [x = \"b];\n  = 5;\n  B = 1;\n}", "4:14: error: The string has no \" at its end.\n5:3: error: Expected a value of the enum 'E', not '='.")]
	[Row("option a = { b: \"c;\n  d: 1 };\nmessage A {}", "3:17: error: The string has no \" at its end.")]
	[Row("option a = { b: \"c;\n};\nmessage A {}", "3:17: error: The string has no \" at its end.")]
	[Row("option a = {\n  b { c: \"d }\n  e: 1\n};\nmessage A {}", "4:10: error: The string has no \" at its end.")]
	[Row("option a = {\n  get: \"/orders/{id}\n};\nmessage A {}", "4:8: error: The string has no \" at its end.")]
	[Row("option a = { get: \"/orders/{id} };\nmessage A {}", "3:19: error: The string has no \" at its end.")]
	[Row("option a = {\n  b: \"c\n  d: \"e\n  f: 1 };\nmessage A {}", "4:6: error: The string has no \" at its end.\n5:6: error: The string has no \" at its end.")]
	[Row("message A { string b = 1 [c = \"d]; }\nmessage A2 {}", "3:31: error: The string has no \" at its end.")]
	[Row("message A { string b = 1 [c = \"d]; } // e\nmessage A2 {}", "3:31: error: The string has no \" at its end.")]
	[Row("message A { string b = 1 [c = \"d]; }", "3:31: error: The string has no \" at its end.")]
	[Row("message A { string b = 1 [c = { d: \"e }]; }\nmessage A2 {}", "3:36: error: The string has no \" at its end.")]
	[Row("message A { message B { reserved \"b; } }\nmessage A2 {}", "3:34: error: The string has no \" at its end.")]
	[Row("message A {\n  string b = 1 [c = \"d]; // e\n  string b2 = 2;\n}", "4:21: error: The string has no \" at its end.")]
	[Row("service S {\n  rpc A(B) returns (C) { option a = \"b; }\n  rpc D(B) returns (C);\n}", "4:37: error: The string has no \" at its end.")]
	public void AStringWithNoEndIsOneProblem(string text, string errors) =>
		Refuses("protobuf\nsyntax = \"proto3\";\n" + text, errors.Split('\n'));

	[VerifyTest]
	[Row("message A {\n  string a = \n  string b 2;\n}", "5:3: error: Expected the number of the field 'a', not 'string'.\n5:12: error: Expected '=' and the number of the field 'b', not '2'.")]
	[Row("message A {\n  string a\n  B b = ;\n}", "5:3: error: Expected '=' and the number of the field 'a', not 'B'.\n5:9: error: Expected the number of the field 'b', not ';'.")]
	[Row("message A {\n  string a\n  b = 5;\n}", "5:3: error: Expected '=' and the number of the field 'a', not 'b'.")]
	[Row("message A {\n  string a = 1\n  b = 5;\n}", "5:3: error: Expected ';', not 'b'.")]
	[Row("message A {\n  string a = 1 [\n    b = 1\n    c = 2\n  ];\n}", "6:5: error: Expected ',' or ']', not 'c'.")]
	[Row("enum E {\n  A =\n  B = C;\n}", "5:3: error: Expected the number of the value 'A', not 'B'.\n5:7: error: Expected the number of the value 'B', not 'C'.")]
	[Row("enum E {\n  A = 0\n  B = C;\n}", "5:3: error: Expected ';', not 'B'.\n5:7: error: Expected the number of the value 'B', not 'C'.")]
	public void TheReaderGoesOnAtTheLineAfterAnUnfinishedDeclaration(string text, string errors) =>
		Refuses("protobuf\nsyntax = \"proto3\";\n" + text, errors.Split('\n'));

	[VerifyTest]
	[Row("enum E { Foo = 0; }\nmessage Foo {}", "4:9: warning: A value of an enum has the name 'Foo' already, and protobuf puts the names of an enum's values around the enum.")]
	[Row("message Foo {}\nenum E { Foo = 0; }", "4:10: warning: The name 'Foo' is taken around the enum 'E', where protobuf puts the names of its values.")]
	public void AValueWithTheNameOfAMessageIsAWarningInEitherOrder(string text, string warning) =>
		ProtobufText.FileOf("protobuf\nsyntax = \"proto3\";\n" + text, warning).Messages.Should().HaveCount(1);

	/// <summary>A wrong first line that names its syntax gives it, and after any other one nothing depends on the syntax.</summary>
	[VerifyTest]
	[Row("syntax = proto3;", "2:10: error: Expected \"proto2\" or \"proto3\", not 'proto3'.")]
	[Row("syntax \"proto3\";", "2:8: error: Expected '=', not '\"proto3\"'.")]
	[Row("syntax = \"proto3;", "2:10: error: The string has no \" at its end.")]
	[Row("syntax = \"proto3", "2:10: error: The string has no \" at its end.")]
	[Row("syntax = \"proto3\" 5;", "2:19: error: Expected ';', not '5'.")]
	[Row("syntax = \"proto4\";", "2:10: error: The syntax is \"proto2\" or \"proto3\", and not 'proto4'. A later version of the language is an edition.")]
	[Row("syntax = ;", "2:10: error: Expected \"proto2\" or \"proto3\", not ';'.")]
	[Row("syntax = \"2024\";", "2:10: error: The syntax is \"proto2\" or \"proto3\", and not '2024'. A later version of the language is an edition.")]
	[Row("sintax = \"proto3\";", "2:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not 'sintax'.")]
	[Row("= \"proto3\";", "2:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not '='.")]
	[Row("} syntax = \"proto3\";", "2:1: error: The '}' has no '{' before it.")]
	[Row("edition = 2023;", "2:11: error: Expected an edition in quotes, such as \"2023\", not '2023'.")]
	[Row("edition = 2024;", "2:11: error: Expected an edition in quotes, such as \"2023\", not '2024'.")]
	[Row("edition: \"2024\";", "2:8: error: Expected '=', not ':'.")]
	[Row("edition = \"2022\";", "2:11: error: An edition is a year from 2023 on, such as \"2023\", and '2022' is none.")]
	[Row("package a; syntax = \"proto3\";", "2:12: error: The syntax line is the first line of a file, before every other declaration.")]
	[Row("message C { string id = 1; } syntax = \"proto3\";", "2:30: error: The syntax line is the first line of a file, before every other declaration.")]
	[Row("package a; syntax = ;", "2:12: error: The syntax line is the first line of a file, before every other declaration.")]
	public void AWrongFirstLineIsTheOnlyProblemOfAFileWithFields(string line, string error) =>
		Refuses($"protobuf\n{line}\nmessage A {{\n  string id = 1;\n  string b = 2;\n}}", error);

	[VerifyTest]
	[Row("edition = 2024;", "2:11: error: Expected an edition in quotes, such as \"2023\", not '2024'.")]
	[Row("edition = ;", "2:11: error: Expected an edition in quotes, such as \"2023\", not ';'.")]
	[Row("package a; edition = \"2024\";", "2:12: error: The edition line is the first line of a file, before every other declaration.")]
	public void AWrongEditionLineIsTheOnlyProblemOfAFileOfEdition2024(string line, string error) =>
		Refuses($"protobuf\n{line}\nimport option \"b\";\nexport message A {{\n  string id = 1;\n  reserved b;\n  local enum E {{ X = 0; }}\n}}", error);

	[VerifyTest]
	[Row("syntax = ;", "optional string id = 1;\n  required string b = 2;\n  extensions 4 to max;\n  reserved \"c\";\n  repeated group D = 3 { string e = 1; }\n  local f = 6;", "2:10: error: Expected \"proto2\" or \"proto3\", not ';'.")]
	[Row("syntax = proto3;", "required string id = 1;", "2:10: error: Expected \"proto2\" or \"proto3\", not 'proto3'.\n4:3: warning: Proto3 has no 'required'.")]
	[Row("edition = 2023;", "optional string id = 1;", "2:11: error: Expected an edition in quotes, such as \"2023\", not '2023'.\n4:3: warning: Editions have no 'optional'. The feature field_presence takes its place.")]
	[Row("package a; syntax = \"proto3\";", "required string id = 1;", "2:12: error: The syntax line is the first line of a file, before every other declaration.\n4:3: warning: Proto3 has no 'required'.")]
	public void WhatTheSyntaxDoesNotAllowNeedsALineThatNamesIt(string line, string fields, string problems) =>
		Refuses($"protobuf\n{line}\nmessage A {{\n  {fields}\n}}", problems.Split('\n'));

	[VerifyTest]
	public void AVisibilityInAMessageNeedsEdition2024()
	{
		var message = ProtobufText.FileOf("protobuf\nsyntax = \"proto3\";\nmessage A { local enum E { X = 0; } local message = 1; }", "3:13: warning: 'local' needs edition 2024 or later.").Messages[0];

		message.Enums[0].Visibility.Should().Be("local");
		message.Fields[0].Name.Should().Be("message");
	}

	[VerifyTest]
	[Row("message A (\n  string id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not '('.")]
	[Row("message A (\nstring id = 1;\nstring b = 2;\n}", "3:11: error: Expected '{', not '('.")]
	[Row("message A (\nmessage B {}\nstring b = 2;\n}", "3:11: error: Expected '{', not '('.")]
	[Row("message A : // b\n  .c.D id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not ':'.")]
	[Row("message A :\nstring id = 1;\nstring b = 2;\n}", "3:11: error: Expected '{', not ':'.")]
	[Row("message A begin\n  string id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not 'begin'.")]
	[Row("message A \"\n  string id = 1;\n  string b = 2;\n}", "3:11: error: The string has no \" at its end.")]
	[Row("message A ;\n  string id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not ';'.")]
	[Row("message A }\n  string id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not '}'.")]
	[Row("message A ;\nmessage B {\n  string id = 1;\n}", "3:11: error: Expected '{', not ';'.")]
	[Row("message A :\nmessage B {}", "3:11: error: Expected '{', not ':'.")]
	[Row("message A {\n  message B;\n  string c = 1;\n}\nservice S {}", "4:12: error: Expected '{', not ';'.")]
	[Row("message A {\n  message B }\n}", "4:13: error: Expected '{', not '}'.")]
	[Row("option a = (\n  b: 1\n  c { d: 2 }\n};\nmessage A {}", "3:12: error: Expected '{', not '('.")]
	[Row("option a = ;\n  b: 1\n};\nmessage A {}", "3:12: error: Expected '{', not ';'.")]
	[Row("option a = 5 b: 1 };\nmessage A {}", "3:12: error: Expected '{', not '5'.")]
	[Row("option a = (\n  b: 1\n", "3:12: error: Expected the value of the option 'a', not '('.")]
	[Row("message A {\n  string b = 1 [c = ( d: 1 }];\n  string e = 2;\n}", "4:21: error: Expected '{', not '('.")]
	[Row("message A ; string id = 1; string b = 2; }", "3:11: error: Expected '{', not ';'.")]
	[Row("message A (\n}", "3:11: error: Expected '{', not '('.")]
	[Row("message A }\n}", "3:11: error: Expected '{', not '}'.")]
	[Row("message A ( }", "3:11: error: Expected '{', not '('.")]
	[Row("message A ( string id = 1; string b = 2; }", "3:11: error: Expected '{', not '('.")]
	[Row("message A ( message B {} string b = 2; }", "3:11: error: Expected '{', not '('.")]
	[Row("message A begin string id = 1; string b = 2; }", "3:11: error: Expected '{', not 'begin'.")]
	[Row("enum A begin X = 0; Y = 1; }", "3:8: error: Expected '{', not 'begin'.")]
	[Row("message A ; }", "3:11: error: Expected '{', not ';'.")]
	[Row("message A : B {\n  string id = 1;\n  string b = 2;\n}", "3:11: error: Expected '{', not ':'.")]
	[Row("message A {\n  oneof b (\n    string c = 1;\n    string d = 2;\n  }\n  string e = 3;\n}", "4:11: error: Expected '{', not '('.")]
	[Row("extend A (\n  string id = 1;\n  string b = 2;\n}", "3:10: error: Expected '{', not '('.")]
	[Row("extend shop.Item ,\n  string column = 50000;\n}", "3:18: error: Expected '{', not ','.")]
	[Row("extend shop.Item <\n  string column = 50000;\n}", "3:18: error: Expected '{', not '<'.")]
	[Row("extend google.protobuf.FieldOptions <\n  string column = 50000;\n}", "3:37: error: Expected '{', not '<'.")]
	[Row("enum A (\n  X = 0;\n  Y = 1;\n}", "3:8: error: Expected '{', not '('.")]
	[Row("enum A ( X = 0; Y = 1; }", "3:8: error: Expected '{', not '('.")]
	[Row("service A (\n  rpc B(C) returns (D);\n  rpc E(C) returns (D);\n}", "3:11: error: Expected '{', not '('.")]
	[Row("service A {\n  rpc B(C) returns (D) (\n    option deprecated = true;\n  }\n  rpc E(C) returns (D);\n}", "4:24: error: Expected '{', not '('.")]
	[Row("service A {\n  rpc B(C) returns (D) (\n  }\n  rpc E(C) returns (D);\n}", "4:24: error: Expected '{', not '('.")]
	[Row("service A {\n  rpc B(C) returns (D) (}\n  rpc E(C) returns (D);\n}", "4:24: error: Expected '{', not '('.")]
	[Row("message A\n(\n  string id = 1;\n  string b = 2;\n}", "4:1: error: Expected '{', not '('.")]
	[Row("message A\n5\n  string id = 1;\n  string b = 2;\n}", "4:1: error: Expected '{', not '5'.")]
	[Row("message A\n\"b\"\n  string id = 1;\n  string b = 2;\n}", "4:1: error: Expected '{', not '\"b\"'.")]
	[Row("message A\nfoo\n  string id = 1;\n  string b = 2;\n}", "4:1: error: Expected '{', not 'foo'.")]
	[Row("message A\n;\n  string id = 1;\n  string b = 2;\n}", "4:1: error: Expected '{', not ';'.")]
	[Row("message A\n  string id = 1;\n  string b = 2;\n}", "4:3: error: Expected '{', not 'string'.")]
	[Row("message A\n  map<string, .c.D> id = 1;\n  string b = 2;\n}", "4:3: error: Expected '{', not 'map'.")]
	[Row("message A\n  option c = 1;\n  string b = 2;\n}", "4:3: error: Expected '{', not 'option'.")]
	[Row("message A string id = 1; string b = 2; }", "3:11: error: Expected '{', not 'string'.")]
	[Row("enum E\n(\n  A = 0;\n  B = 1;\n}", "4:1: error: Expected '{', not '('.")]
	[Row("enum E\nfoo\n  A = 0;\n  B = 1;\n}", "4:1: error: Expected '{', not 'foo'.")]
	[Row("enum E\n  A = 0;\n  B = 1;\n}", "4:3: error: Expected '{', not 'A'.")]
	[Row("service S\n(\n  rpc B(C) returns (D);\n  rpc E(C) returns (D);\n}", "4:1: error: Expected '{', not '('.")]
	[Row("service S\n{\n  rpc B(C) returns (D)\n  (\n    option deprecated = true;\n  }\n  rpc E(C) returns (D);\n}", "6:3: error: Expected '{', not '('.")]
	[Row("service S {\n  rpc B(C) returns (D) ;\n    option deprecated = true;\n  }\n  rpc E(C) returns (D);\n}", "4:24: error: Expected '{', not ';'.")]
	[Row("message A\n{\n  oneof b\n  (\n    string c = 1;\n    string d = 2;\n  }\n  string e = 3;\n}", "6:3: error: Expected '{', not '('.")]
	[Row("message A\n{\n  message B\n  foo\n    string c = 1;\n  }\n  string e = 3;\n}", "6:3: error: Expected '{', not 'foo'.")]
	[Row("message A (\n  string id = 1;\n}\nmessage B\n(\n  string id = 1;\n}", "3:11: error: Expected '{', not '('.\n7:1: error: Expected '{', not '('.")]
	[Row("option a = {\n  b ( c: 1 }\n  d: 2\n};\nmessage A {}", "5:3: error: Expected the end of the value, not 'd'.")]
	[Row("service A {\n  rpc B(C) returns (D) :\n  option deprecated = true;\n  rpc E(C) returns (D);\n}", "4:24: error: Expected ';', not ':'.")]
	public void AWrongTokenInPlaceOfABraceIsTheOnlyProblem(string text, string error) =>
		Refuses("protobuf\nsyntax = \"proto3\";\n" + text, error.Split('\n'));

	[VerifyTest]
	[Row("[")]
	[Row("(")]
	[Row(";")]
	[Row("foo")]
	public void AWrongTokenInPlaceOfTheBraceOfAGroupIsTheOnlyProblem(string wrong)
	{
		Refuses(
			$"protobuf\nmessage A {{\n  repeated group B = 1 {wrong}\n    optional string c = 1;\n    optional string d = 2;\n  }}\n  oneof e {{ string f = 3; }}\n}}",
			$"3:24: error: Expected '{{', not '{wrong}'.");
		Refuses($"protobuf\nmessage A {{\n  repeated group B = 1 {wrong} }}\n  optional string c = 2;\n}}", $"3:24: error: Expected '{{', not '{wrong}'.");
	}

	/// <summary>A statement that ends at its own <c>;</c> leaves no <c>}</c> over, whatever word it starts with.</summary>
	[VerifyTest]
	[Row("message id = 1;", "4:14: error: Expected '{', not '='.")]
	[Row("enum id = 1;", "4:11: error: Expected '{', not '='.")]
	[Row("oneof id = 1;", "4:12: error: Expected '{', not '='.")]
	[Row("extend id = 1;", "4:13: error: Expected '{', not '='.")]
	[Row("message string id = 1;", "4:18: error: Expected '{', not 'id'.")]
	public void AWrongKeywordTakesNoBraceOfAnotherBlock(string field, string error) =>
		Refuses(
			$"protobuf\nsyntax = \"proto3\";\nmessage A {{\n  {field}\n  oneof b {{\n    string c = 2;\n  }}\n  string d = 3;\n}}\nmessage B {{}}",
			error);

	/// <summary>A later <c>{</c> that is wrong does not make an rpc's <c>;</c> wrong.</summary>
	[VerifyTest]
	[Row("rpc B(C) returns (D);\n}")]
	[Row("rpc B(C) returns (D); }")]
	[Row("rpc B(C) returns (D);\noption deprecated = true;\n}")]
	public void TheEndOfAnRpcBeforeAWrongBraceIsRight(string rpc) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nservice S {{\n{rpc}\nmessage A (\nstring id = 1;\n}}", $"{5 + rpc.Count(c => c == '\n')}:11: error: Expected '{{', not '('.");

	/// <summary>A wrong <c>{</c> opens no block, and a wrong <c>}</c> that the statement goes on after ends none.</summary>
	[VerifyTest]
	[Row("string { = 1;", "4:8: error: Expected the name of the field, not '{'.")]
	[Row("string id { 1;", "4:11: error: Expected '=' and the number of the field 'id', not '{'.")]
	[Row("string id = {;", "4:13: error: Expected the number of the field 'id', not '{'.")]
	[Row("{ id = 1;", "4:1: error: Expected a field or another declaration of the message 'A', not '{'.")]
	[Row("string } = 1;", "4:8: error: Expected the name of the field, not '}'.")]
	[Row("string id } 1;", "4:11: error: Expected '=' and the number of the field 'id', not '}'.")]
	[Row("string id = };", "4:13: error: Expected the number of the field 'id', not '}'.")]
	public void AWrongBraceInAStatementIsTheOnlyProblem(string field, string error) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nmessage A {{\n{field}\n  string b = 2;\n}}\nmessage B {{ string c = 1; }}", error);

	[VerifyTest]
	[Row("string id ; 1;", "4:11: error: Expected '=' and the number of the field 'id', not ';'.")]
	[Row("reserved 1, ; to max;", "4:13: error: Expected a number, not ';'.")]
	[Row("string ; = 1;", "4:8: error: Expected the name of the field, not ';'.")]
	[Row("message ; B { string c = 1; }", "4:9: error: Expected the name of the message, not ';'.")]
	[Row("string id = ; string b = ; int32 c = 2;", "4:13: error: Expected the number of the field 'id', not ';'.\n4:26: error: Expected the number of the field 'b', not ';'.")]
	[Row("enum E { X ; 0; Y = ; Z = 2; }", "4:12: error: Expected '=' and the number of the value 'X', not ';'.\n4:21: error: Expected the number of the value 'Y', not ';'.")]
	[Row("Money money = 5 [\n  deprecated = true;\n  (x) = { a: 1 }\n];\nstring b = 6;", "5:20: error: Expected ',' or ']', not ';'.")]
	[Row("Money money = 5 [\n  (x) = { a: [1]; b: 2 };\n  deprecated = true\n];\nstring b = 6;", "5:25: error: Expected ',' or ']', not ';'.")]
	[Row("enum E {\n  X = 0 [\n    (x) = 1;\n    deprecated = true\n  ];\n  Y = 1;\n}", "6:12: error: Expected ',' or ']', not ';'.")]
	[Row("string a = 1 [deprecated = true;\nstring b = 2 [deprecated = true];\nstring c 3;", "4:32: error: Expected ',' or ']', not ';'.\n6:10: error: Expected '=' and the number of the field 'c', not '3'.")]
	[Row("enum E {\n  X = 0 [deprecated = true;\n  Y = 1 [deprecated = true];\n  Z 2;\n}", "5:27: error: Expected ',' or ']', not ';'.\n7:5: error: Expected '=' and the number of the value 'Z', not '2'.")]
	public void AWrongSemicolonDoesNotEndItsStatement(string fields, string errors) =>
		Refuses($"protobuf\nsyntax = \"proto3\";\nmessage A {{\n{fields}\n}}", errors.Split('\n'));

	[VerifyTest]
	[Row("foo string id = 1;", "3:12: error: Expected '=' and the number of the field 'string', not 'id'.")]
	[Row("reserved b, \"c\";", "3:13: error: Expected a name, not '\"c\"'.")]
	public void AStatementThatIsNotReadHasNoWarning(string field, string error) =>
		Refuses($"protobuf\nmessage A {{\n{field}\n}}", error);

	/// <summary>
	/// A wrong token in place of any one token is at most one problem, however the file breaks its lines. Left out are a
	/// <c>}</c>, whose block goes on then, and a <c>;</c> for the <c>{</c> of an rpc where the indentation does not show
	/// that its options follow.
	/// </summary>
	[VerifyTest]
	[Row("orders.proto", "as written")]
	[Row("library.proto", "as written")]
	[Row("museum.proto", "as written")]
	[Row("options", "as written")]
	[Row("orders.proto", "braces on their own lines")]
	[Row("library.proto", "braces on their own lines")]
	[Row("museum.proto", "braces on their own lines")]
	[Row("options", "braces on their own lines")]
	[Row("library.proto", "no indentation")]
	[Row("museum.proto", "no indentation")]
	[Row("options", "no indentation")]
	[Row("library.proto", "one line")]
	[Row("museum.proto", "one line")]
	[Row("options", "one line")]
	public void AWrongTokenInPlaceOfAnyOtherIsOneProblem(string name, string layout)
	{
		var source = LaidOut(name == "options" ? Options : ProtobufText.Corpus(name), layout);
		NotNull(ProtobufText.Read(source, out _));
		var failures = new List<string>();
		foreach (var token in TokensOf(source))
		{
			var text = source.Substring(token.Start, token.Length);
			if (text == "}")
			{
				continue;
			}

			var isRpc = text == "{" && source[..token.Start].Split('\n', ';', '{', '}')[^1].TrimStart().StartsWith("rpc ", StringComparison.Ordinal);
			foreach (var wrong in (string[])["?", "(", ")", "[", "]", "<", ">", ",", ".", ":", "=", ";", "5", "\"x\"", "foo", "message", "é", "\"x"])
			{
				// A block with the keyword of another one holds statements that are each wrong.
				if ((wrong == "message" && text is "enum" or "service" or "oneof") || (wrong == "\"x" && (isRpc || layout == "one line")))
				{
					continue;
				}

				// A keyword that starts a line starts a declaration, and the ';' after it is then wrong.
				if (wrong == "message" && text == "]" && source[..token.Start].TrimEnd(' ').EndsWith('\n'))
				{
					continue;
				}

				ProtobufText.Read(source.Remove(token.Start, token.Length).Insert(token.Start, $" {wrong} "), out var problems);
				if (problems.Length > 1)
				{
					failures.Add($"{token.Line}:{token.Column} '{text}' -> '{wrong}':\n    {string.Join("\n    ", problems)}");
				}
			}
		}

		failures.Should().BeEmpty($"{string.Join('\n', failures)}");
	}

	/// <summary>Values in braces within values, and blocks within blocks.</summary>
	private const string Options =
		"""
		protobuf
		message Shelf {
		  option (shop.view) = {
		    title { text: "Shelf" }
		    parts: [{ id: 1 }, { id: 2 }]
		    footer {
		      link { url: "/shelves/{id}" }
		      note: "end"
		    }
		    last: true
		  };
		  option (shop.none) = {};
		  optional string id = 1 [(shop.rule) = { length { max: 8 } }, deprecated = true];
		  optional group Size = 2 [deprecated = true] {
		    optional group Depth = 1 {
		      required int32 cm = 1;
		    }
		    optional int32 rows = 2;
		  }
		  message Row {
		    message Slot {}
		    extend Shelf {
		      optional Slot slot = 100;
		    }
		    oneof kind {
		      Slot one = 1;
		    }
		    optional bool full = 3;
		  }
		  optional Row row = 3;
		  optional Row last = 4 [
		    deprecated = true,
		    (shop.rule) = { length { max: 8 } },
		    lazy = true
		  ];
		}
		service Shelves {
		  option (shop.auth) = { scope: "read" };
		  rpc Get(Shelf) returns (Shelf) {
		    option (shop.http) = {
		      get: "/shelves/{id}"
		      also { get: "/rows/{id}" }
		    };
		  }
		  rpc Put(Shelf) returns (Shelf) {
		    option deprecated = true;
		  }
		  rpc Drop(Shelf) returns (Shelf);
		}
		""";

	private static string LaidOut(string source, string layout)
	{
		var lines = source.Split('\n');
		return layout switch
		{
			"braces on their own lines" => string.Join('\n', lines.Select(l => l.EndsWith(" {", StringComparison.Ordinal) ? $"{l[..^2]}\n{l[..^l.TrimStart().Length]}{{" : l)),
			"no indentation" => string.Join('\n', lines.Select(l => l.TrimStart())),
			"one line" => "protobuf\n" + string.Join(' ', TokensOf(source).Select(t => source.Substring(t.Start, t.Length))),
			_ => source,
		};
	}

	private static List<SplashTheMusical.Diagrams.Protobuf.ProtobufToken> TokensOf(string source)
	{
		var tokens = new List<SplashTheMusical.Diagrams.Protobuf.ProtobufToken>();
		var lexer = new SplashTheMusical.Diagrams.Protobuf.ProtobufLexer(source, "protobuf\n".Length);
		lexer.Next();
		while (lexer.Current.Kind != SplashTheMusical.Diagrams.Protobuf.ProtobufTokenKind.End)
		{
			tokens.Add(lexer.Current);
			lexer.Next();
		}

		return tokens;
	}

	[VerifyTest]
	public void AProblemCoversItsToken()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new SplashTheMusical.Diagrams.DiagramParseContext("protobuf", 0, ResourceLimits.Default, diagnostics);
		SplashTheMusical.Diagrams.Protobuf.ProtobufReader.Read("protobuf\nmesage A {}\npackage \"ab;", context).Should().BeNull();

		diagnostics.Select(d => (d.Line, d.Column, d.Length)).Should().Equal([(2, 1, 6), (3, 9, 4)]);
	}

	[VerifyTest]
	public void ALongTokenIsCutInAProblem()
	{
		ProtobufText.Read("protobuf\n" + new string('a', 100), out var problems).Should().BeNull();

		problems.Should().Equal([$"2:1: error: Expected a declaration, such as 'message', 'enum' or 'service', not '{new string('a', 40)}…'."]);
	}

	[VerifyTest]
	public void ASourceOverALimitIsRefused()
	{
		var limits = ResourceLimits.Default with { RenderDeadline = null };
		const string Nested = "protobuf\nmessage A { message B { message C {} } }";
		const string Lines = "protobuf\npackage a;\nimport \"b\";\nimport \"c\";";

		NotNull(ProtobufText.Read(Nested, out _, limits with { MaxRecursionDepth = 3 }));
		Limit(Nested, limits with { MaxRecursionDepth = 2 }).Should().Be("MaxRecursionDepth");
		NotNull(ProtobufText.Read(Lines, out _, limits with { MaxLines = 3 }));
		Limit(Lines, limits with { MaxLines = 2 }).Should().Be("MaxLines");
		Limit(Lines, limits with { MaxLineLength = 10 }).Should().Be("MaxLineLength");
		Limit(Lines, limits with { MaxInputLength = 20 }).Should().Be("MaxInputLength");
	}

	/// <summary>The time to read a name is linear in its dots, in a right source and in one with a <c>}</c> too many.</summary>
	[VerifyTest]
	[Trait("Category", "Deadline")]
	[Row("extend ", " {}")]
	[Row("extend ", " {} }")]
	[Row("service S { rpc A(", ") returns (B); }")]
	[Row("service S { rpc A(", ") returns (B); } }")]
	public void ALongNameIsReadWithinTheDeadline(string before, string after)
	{
		var name = string.Concat(Enumerable.Repeat("a.", 20_000)) + "a";
		ProtobufText.Read($"protobuf\nsyntax = \"proto3\";\n{before}{name}{after}", out var problems, ResourceLimits.Default with { MaxLineLength = int.MaxValue });

		problems.Should().HaveCount(after.EndsWith("} }", StringComparison.Ordinal) ? 1 : 0);
	}

	[VerifyTest]
	public void ACancelledReadStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => ProtobufText.Read("protobuf\npackage a;", out _, cancellation: source.Token));
	}

	/// <summary>A text cut at any place, or with any one token taken out, ends with a document or with an error.</summary>
	[VerifyTest]
	[Row("orders.proto")]
	[Row("library.proto")]
	[Row("museum.proto")]
	public void ADamagedFileIsReadOrRefused(string name)
	{
		var source = ProtobufText.Corpus(name);
		for (var at = "protobuf\n".Length; at < source.Length; at++)
		{
			foreach (var damaged in (string[])[source[..at], source.Remove(at, 1), source.Insert(at, "{"), source.Insert(at, "\""), source.Insert(at, " \"b;\n 5;"), source.Insert(at, " = \"}; }\n =")])
			{
				var document = ProtobufText.Read(damaged, out var problems);
				(document is null).Should().Be(problems.Any(p => p.Contains(": error: ", StringComparison.Ordinal)), damaged);
			}
		}
	}

	private static string Limit(string source, ResourceLimits limits) =>
		Throws<MermaidResourceLimitException>(() => ProtobufText.Read(source, out _, limits)).LimitName;

	private static void Refuses(string source, params string[] errors)
	{
		var document = ProtobufText.Read(source, out var problems);
		problems.Should().Equal(errors);
		document.Should().BeNull();
	}

	private static void Reports(string source, string problem, bool isError)
	{
		if (isError)
		{
			Refuses(source, problem);
		}
		else
		{
			ProtobufText.FileOf(source, problem);
		}
	}
}
