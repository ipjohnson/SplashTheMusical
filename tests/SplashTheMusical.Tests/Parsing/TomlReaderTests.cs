using System.Globalization;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

public class TomlReaderTests
{
	[VerifyTest]
	[Row("")]
	[Row("\n\n")]
	[Row("# only a comment\n  \t\n")]
	[Row("\uFEFF")]
	public void AnEmptyDocumentIsAnEmptyRootTable(string toml)
	{
		var root = Read(toml);
		root.Kind.Should().Be(TomlValueKind.Table);
		root.Origin.Should().Be(TomlTableOrigin.Root);
		root.Entries.Should().BeEmpty();
	}

	[VerifyTest]
	public void ATableKeepsItsKeysInSourceOrder() =>
		Shape("z = 1\na = 2\nm = 3").Should().Be("""{"z":1,"a":2,"m":3}""");

	[VerifyTest]
	[Row("key = 1", """{"key":1}""")]
	[Row("bare_key-1 = 1", """{"bare_key-1":1}""")]
	[Row("1234 = 1", """{"1234":1}""")]
	[Row("\"quoted key\" = 1", """{"quoted key":1}""")]
	[Row("\"\\u00E9t\\u00E9\" = 1", """{"été":1}""")]
	[Row("'literal \\key' = 1", """{"literal \\key":1}""")]
	[Row("\"\" = 1", """{"":1}""")]
	[Row("\"a.b\" = 1", """{"a.b":1}""")]
	[Row("a=1", """{"a":1}""")]
	[Row("\ta\t=\t1\t", """{"a":1}""")]
	public void ReadsBareAndQuotedKeys(string toml, string shape) => Shape(toml).Should().Be(shape);

	[VerifyTest]
	[Row("a.b.c = 1\na.b.d = 2\na . e = 3", """{"a":{"b":{"c":1,"d":2},"e":3}}""")]
	[Row("site.\"google.com\" = true", """{"site":{"google.com":true}}""")]
	[Row("3.14159 = 'pi'", """{"3":{"14159":"pi"}}""")]
	[Row("a.'b c'.\"d\" = 1", """{"a":{"b c":{"d":1}}}""")]
	public void ADottedKeyMakesTables(string toml, string shape) => Shape(toml).Should().Be(shape);

	[VerifyTest]
	public void ATableOfADottedKeyIsDotted()
	{
		var a = NotNull(Read("a.b = 1")["a"]);
		a.Origin.Should().Be(TomlTableOrigin.Dotted);
		a.TypeName.Should().Be("table");
	}

	[VerifyTest]
	[Row("[a]\nb = 1\n[c.d]\ne = 2", """{"a":{"b":1},"c":{"d":{"e":2}}}""")]
	[Row("x = 1\n[a]\nx = 2", """{"x":1,"a":{"x":2}}""")]
	[Row("[ a . \"b c\" ]\nd = 1", """{"a":{"b c":{"d":1}}}""")]
	[Row("[a] # c\n\tb = 1\n", """{"a":{"b":1}}""")]
	[Row("[a.b]\n[a]\nc = 1", """{"a":{"b":{},"c":1}}""")]
	[Row("[a.b.c]\n[a.b]\nd = 1", """{"a":{"b":{"c":{},"d":1}}}""")]
	[Row("a.b = 1\n[a.c]\nd = 2", """{"a":{"b":1,"c":{"d":2}}}""")]
	[Row("[a]\nb.c = 1\n[a.b.d]\ne = 2", """{"a":{"b":{"c":1,"d":{"e":2}}}}""")]
	[Row("[a]\nb.c = 1\nb.d = 2", """{"a":{"b":{"c":1,"d":2}}}""")]
	public void ReadsTables(string toml, string shape) => Shape(toml).Should().Be(shape);

	[VerifyTest]
	[Row("[[a]]\nb = 1\n[[a]]\nb = 2", """{"a":[{"b":1},{"b":2}]}""")]
	[Row("[[ a ]] # c\n", """{"a":[{}]}""")]
	[Row("[[a]]\n[a.b]\nc = 1\n[[a]]\n[[a.d]]\ne = 1", """{"a":[{"b":{"c":1}},{"d":[{"e":1}]}]}""")]
	[Row("[[a.b]]\n[[a.b]]\n[a]\nc = 1", """{"a":{"b":[{},{}],"c":1}}""")]
	[Row("[[a]]\n[[a.b]]\nc = 1\n[[a.b]]\nc = 2", """{"a":[{"b":[{"c":1},{"c":2}]}]}""")]
	public void ReadsArraysOfTables(string toml, string shape) => Shape(toml).Should().Be(shape);

	[VerifyTest]
	public void HeadersGiveTheirTablesOriginsAndPlaces()
	{
		var root = Read("[a.b]\nx = 1\n[a]\n[[c]]\n[[c]]");

		var a = NotNull(root["a"]);
		a.Origin.Should().Be(TomlTableOrigin.Header);
		(a.KeyLine, a.KeyColumn, a.Line, a.Column).Should().Be((3, 2, 3, 1));

		var b = NotNull(a["b"]);
		b.Origin.Should().Be(TomlTableOrigin.Header);
		(b.KeyLine, b.KeyColumn, b.Line, b.Column).Should().Be((1, 4, 1, 1));

		var c = NotNull(root["c"]);
		c.IsArrayOfTables.Should().BeTrue();
		c.TypeName.Should().Be("array of tables");
		(c.KeyLine, c.KeyColumn, c.Line, c.Column).Should().Be((4, 3, 4, 1));
		c.Items.Should().HaveCount(2);
		(c.Items[1].Line, c.Items[1].Column).Should().Be((5, 1));
		c.Items[1].Origin.Should().Be(TomlTableOrigin.Header);
	}

	[VerifyTest]
	public void AHeaderOnlyNamesTheTablesBeforeItsLastKey()
	{
		var a = NotNull(Read("[a.b]")["a"]);
		a.Origin.Should().Be(TomlTableOrigin.Implicit);
		(a.KeyLine, a.KeyColumn).Should().Be((1, 2));
	}

	[VerifyTest]
	public void ValuesAndKeysKeepTheirPlaces()
	{
		var root = Read("# c\nname = \"x\"\n  list = [\n    1,\n    'two',\n  ]\nt = { a.b = 3 }");

		var name = NotNull(root["name"]);
		(name.KeyLine, name.KeyColumn, name.Line, name.Column).Should().Be((2, 1, 2, 8));

		var list = NotNull(root["list"]);
		(list.KeyLine, list.KeyColumn, list.Line, list.Column).Should().Be((3, 3, 3, 10));
		(list.Items[0].Line, list.Items[0].Column).Should().Be((4, 5));
		(list.Items[1].Line, list.Items[1].Column).Should().Be((5, 5));
		list.Items[0].KeyLine.Should().Be(0);

		var a = NotNull(NotNull(root["t"])["a"]);
		(a.KeyLine, a.KeyColumn).Should().Be((7, 7));
		var b = NotNull(a["b"]);
		(b.KeyLine, b.KeyColumn, b.Line, b.Column).Should().Be((7, 9, 7, 13));
	}

	[VerifyTest]
	public void PlacesAreOffsetByTheSourcePosition()
	{
		var root = NotNull(TomlReader.Read("a = 1\nb = 2", [], firstLine: 3, firstColumn: 10));
		(NotNull(root["a"]).Line, NotNull(root["a"]).Column).Should().Be((3, 14));
		(NotNull(root["b"]).Line, NotNull(root["b"]).Column).Should().Be((4, 5));
	}

	[VerifyTest]
	[Row("a = \"\"", "")]
	[Row("a = ''", "")]
	[Row("a = \"tab\there\"", "tab\there")]
	[Row("a = \"\\b\\t\\n\\f\\r\\\"\\\\\"", "\b\t\n\f\r\"\\")]
	[Row("a = \"\\u00E9 \\U0001F600 \\U00000041\"", "é \U0001F600 A")]
	[Row("a = 'C:\\Users\\nodejs\\templates'", "C:\\Users\\nodejs\\templates")]
	[Row("a = '<\\i\\c*\\s*>'", "<\\i\\c*\\s*>")]
	[Row("a = 'Tom \"Dubs\" Preston'", "Tom \"Dubs\" Preston")]
	[Row("a = \"\"\"\nRoses are red\nViolets are blue\"\"\"", "Roses are red\nViolets are blue")]
	[Row("a = \"\"\"\r\none\r\ntwo\"\"\"", "one\ntwo")]
	[Row("a = \"\"\"no first newline\n\"\"\"", "no first newline\n")]
	[Row("a = \"\"\"\nThe quick brown \\\n\n\n  fox jumps \\   \n  over.\"\"\"", "The quick brown fox jumps over.")]
	[Row("a = \"\"\"Here are two quotes: \"\". Simple.\"\"\"", "Here are two quotes: \"\". Simple.")]
	[Row("a = \"\"\"\"one quote\"\"\"\"", "\"one quote\"")]
	[Row("a = \"\"\"two quotes\"\"\"\"\"", "two quotes\"\"")]
	[Row("a = \"\"\"esc \\\"\\\"\\\" \\u00E9\"\"\"", "esc \"\"\" é")]
	[Row("a = '''\nThe first newline is\ntrimmed in raw strings.\n   All other whitespace\n   is preserved. \\n\n'''", "The first newline is\ntrimmed in raw strings.\n   All other whitespace\n   is preserved. \\n\n")]
	[Row("a = '''I [dw]on't need \\d{2} apples'''", "I [dw]on't need \\d{2} apples")]
	[Row("a = ''''That,' she said, 'is still pointless.''''", "'That,' she said, 'is still pointless.'")]
	[Row("a = '''x\\\n  y'''", "x\\\n  y")]
	public void ReadsStrings(string toml, string text)
	{
		var value = Value(toml);
		value.Kind.Should().Be(TomlValueKind.String);
		value.Text.Should().Be(text);
	}

	[VerifyTest]
	[Row("a = 42", 42L)]
	[Row("a = +99", 99L)]
	[Row("a = 0", 0L)]
	[Row("a = +0", 0L)]
	[Row("a = -0", 0L)]
	[Row("a = -17", -17L)]
	[Row("a = 1_000", 1000L)]
	[Row("a = 5_349_221", 5349221L)]
	[Row("a = 1_2_3_4_5", 12345L)]
	[Row("a = 0xDEADBEEF", 3735928559L)]
	[Row("a = 0xdead_beef", 3735928559L)]
	[Row("a = 0x00ff", 255L)]
	[Row("a = 0o755", 493L)]
	[Row("a = 0o01_23", 83L)]
	[Row("a = 0b11010110", 214L)]
	[Row("a = 0b1_0", 2L)]
	[Row("a = 9223372036854775807", long.MaxValue)]
	[Row("a = -9223372036854775808", long.MinValue)]
	[Row("a = 0x7FFFFFFFFFFFFFFF", long.MaxValue)]
	[Row("a = 0o777777777777777777777", long.MaxValue)]
	public void ReadsIntegers(string toml, long integer)
	{
		var value = Value(toml);
		value.Kind.Should().Be(TomlValueKind.Integer);
		value.Integer.Should().Be(integer);
	}

	[VerifyTest]
	[Row("a = +1.0", 1.0)]
	[Row("a = 3.1415", 3.1415)]
	[Row("a = -0.01", -0.01)]
	[Row("a = 5e+22", 5e+22)]
	[Row("a = 1e06", 1e06)]
	[Row("a = -2E-2", -2E-2)]
	[Row("a = 6.626e-34", 6.626e-34)]
	[Row("a = 224_617.445_991_228", 224617.445991228)]
	[Row("a = 9_224_617.445_991_228_313", 9224617.445991228313)]
	[Row("a = 1e1_0", 1e10)]
	[Row("a = 0.0", 0.0)]
	[Row("a = 0e0", 0.0)]
	[Row("a = inf", double.PositiveInfinity)]
	[Row("a = +inf", double.PositiveInfinity)]
	[Row("a = -inf", double.NegativeInfinity)]
	public void ReadsFloats(string toml, double number)
	{
		var value = Value(toml);
		value.Kind.Should().Be(TomlValueKind.Float);
		value.Float.Should().Be(number);
	}

	[VerifyTest]
	[Row("a = nan")]
	[Row("a = +nan")]
	[Row("a = -nan")]
	public void ReadsNan(string toml)
	{
		var value = Value(toml);
		value.Kind.Should().Be(TomlValueKind.Float);
		double.IsNaN(value.Float).Should().BeTrue();
	}

	[VerifyTest]
	public void ANegativeZeroFloatKeepsItsSign() => double.IsNegative(Value("a = -0.0").Float).Should().BeTrue();

	[VerifyTest]
	[Row("a = true", true)]
	[Row("a = false", false)]
	public void ReadsBooleans(string toml, bool boolean)
	{
		var value = Value(toml);
		value.Kind.Should().Be(TomlValueKind.Boolean);
		value.Boolean.Should().Be(boolean);
		value.TypeName.Should().Be("boolean");
	}

	[VerifyTest]
	[Row("a = 1979-05-27T07:32:00Z", "offset date-time", 1979, 5, 27, 7, 32, 0, 0, 0)]
	[Row("a = 1979-05-27T00:32:00-07:00", "offset date-time", 1979, 5, 27, 0, 32, 0, 0, -420)]
	[Row("a = 1979-05-27T00:32:00.999999+05:30", "offset date-time", 1979, 5, 27, 0, 32, 0, 999999000, 330)]
	[Row("a = 1979-05-27 07:32:00Z", "offset date-time", 1979, 5, 27, 7, 32, 0, 0, 0)]
	[Row("a = 1979-05-27t07:32:00z", "offset date-time", 1979, 5, 27, 7, 32, 0, 0, 0)]
	[Row("a = 1979-05-27T07:32:00", "local date-time", 1979, 5, 27, 7, 32, 0, 0, 0)]
	[Row("a = 1979-05-27 00:32:00.5", "local date-time", 1979, 5, 27, 0, 32, 0, 500000000, 0)]
	[Row("a = 1979-05-27", "local date", 1979, 5, 27, 0, 0, 0, 0, 0)]
	[Row("a = 2000-02-29", "local date", 2000, 2, 29, 0, 0, 0, 0, 0)]
	[Row("a = 1979-05-27 # a date and a comment", "local date", 1979, 5, 27, 0, 0, 0, 0, 0)]
	[Row("a = 07:32:00", "local time", 0, 0, 0, 7, 32, 0, 0, 0)]
	[Row("a = 23:59:60.1234567891", "local time", 0, 0, 0, 23, 59, 60, 123456789, 0)]
	public void ReadsDatesAndTimes(
		string toml, string typeName, int year, int month, int day, int hour, int minute, int second, int nanosecond, int offset)
	{
		var value = Value(toml);
		value.IsDateTime.Should().BeTrue();
		value.TypeName.Should().Be(typeName);
		value.DateTime.Should().Be(new TomlDateTime(year, month, day, hour, minute, second, nanosecond, offset));
	}

	[VerifyTest]
	public void ADateOrTimeKeepsItsSourceText() =>
		Value("a = 1979-05-27 07:32:00.999-07:00 # c").Text.Should().Be("1979-05-27 07:32:00.999-07:00");

	[VerifyTest]
	[Row("a = []", "[]")]
	[Row("a = [ 1, 2, 3 ]", "[1,2,3]")]
	[Row("a = [1,2,]", "[1,2]")]
	[Row("a = [ \"red\", 'yellow', \"\"\"green\"\"\" ]", """["red","yellow","green"]""")]
	[Row("a = [ [ 1, 2 ], [3, 4, 5] ]", "[[1,2],[3,4,5]]")]
	[Row("a = [ 0.1, 2, \"x\", 1979-05-27, { b = 1 } ]", """[0.1,2,"x",<local date 1979-05-27>,{"b":1}]""")]
	[Row("a = [\n  1, # one\n  # alone\n  2\n  ,\n]", "[1,2]")]
	[Row("a = [\r\n  1,\r\n  2\r\n]", "[1,2]")]
	public void ReadsArrays(string toml, string shape) => Write(NotNull(Read(toml)["a"])).Should().Be(shape);

	[VerifyTest]
	[Row("a = {}", "{}")]
	[Row("a = { first = \"Tom\", last = \"Preston-Werner\" }", """{"first":"Tom","last":"Preston-Werner"}""")]
	[Row("a = { x = 1, y = 2 }", """{"x":1,"y":2}""")]
	[Row("a = { type.name = \"pug\", type.age = 3 }", """{"type":{"name":"pug","age":3}}""")]
	[Row("a = { b = { c = [1, { d = true }] } }", """{"b":{"c":[1,{"d":true}]}}""")]
	[Row("a = { b = \"\"\"one\ntwo\"\"\", c = [\n1] }", """{"b":"one\ntwo","c":[1]}""")]
	public void ReadsInlineTables(string toml, string shape) => Write(NotNull(Read(toml)["a"])).Should().Be(shape);

	[VerifyTest]
	public void AnInlineTableIsInline()
	{
		var a = Value("a = { b = 1 }");
		a.Origin.Should().Be(TomlTableOrigin.Inline);
		a.TypeName.Should().Be("inline table");
	}

	[VerifyTest]
	public void ReadsADocumentWithCommentsAndCrlf() =>
		Shape("# head\r\ntitle = \"TOML\" # trailing\r\n\r\nowner.name = 'Tom'\r\nowner.dob = 1979-05-27T07:32:00-08:00\r\n")
			.Should()
			.Be("""{"title":"TOML","owner":{"name":"Tom","dob":<offset date-time 1979-05-27T07:32:00-08:00>}}""");

	[VerifyTest]
	[Row("a = \"b", "The string has no closing '\"' on its line.", 1, 5, 2)]
	[Row("a = \"b\nc\"", "The string has no closing '\"' on its line.", 1, 5, 2)]
	[Row("a = 'b", "The literal string has no closing \"'\" on its line.", 1, 5, 2)]
	[Row("a = \"\"\"b", "The multi-line string has no closing '\"\"\"'.", 1, 5, 3)]
	[Row("a = '''b", "The multi-line literal string has no closing \"'''\".", 1, 5, 3)]
	[Row("a = \"\\q\"", "'\\q' is not an escape of TOML. The escapes are \\b, \\t, \\n, \\f, \\r, \\\", \\\\, \\uXXXX and \\UXXXXXXXX.", 1, 6, 2)]
	[Row("a = \"\\x41\"", "'\\x' is not an escape of TOML. The escapes are \\b, \\t, \\n, \\f, \\r, \\\", \\\\, \\uXXXX and \\UXXXXXXXX.", 1, 6, 2)]
	[Row("a = \"\"\"\\ x\"\"\"", "'\\ ' is not an escape of TOML. The escapes are \\b, \\t, \\n, \\f, \\r, \\\", \\\\, \\uXXXX and \\UXXXXXXXX.", 1, 8, 2)]
	[Row("a = \"\\", "A backslash must start an escape, such as \\n, \\\" or \\u00E9.", 1, 6, 1)]
	[Row("a = \"\\u12\"", "'\\u' needs 4 hexadecimal digits.", 1, 6, 4)]
	[Row("a = \"\\U0001F60\"", "'\\U' needs 8 hexadecimal digits.", 1, 6, 9)]
	[Row("a = \"\\uD800\"", "'\\uD800' is not a Unicode scalar value.", 1, 6, 6)]
	[Row("a = \"\\U00110000\"", "'\\U00110000' is not a Unicode scalar value.", 1, 6, 10)]
	[Row("a = \"b\u0001c\"", "A basic string cannot hold the control character U+0001. Write it as \\u0001.", 1, 7, 1)]
	[Row("a = \"\"\"b\u007Fc\"\"\"", "A multi-line string cannot hold the control character U+007F. Write it as \\u007F.", 1, 9, 1)]
	[Row("a = 'b\u0007'", "A literal string cannot hold the control character U+0007.", 1, 7, 1)]
	[Row("a = '''b\u0000'''", "A multi-line literal string cannot hold the control character U+0000.", 1, 9, 1)]
	[Row("a = 1 # b\u007F", "A comment cannot hold the control character U+007F.", 1, 10, 1)]
	[Row("a = \"\"\"b\"\"\"\"\"\"", "A multi-line string cannot hold three quotes in a row, and at most two may come before its closing quotes.", 1, 9, 6)]
	[Row("a = \"\"\"b\rc\"\"\"", "A carriage return must be followed by a line feed.", 1, 9, 1)]
	public void InvalidStringsAreErrors(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	[Row("= 1", "Expected a key, but found '='.", 1, 1, 1)]
	[Row("a b = 1", "Expected '=' after the key, but found 'b'.", 1, 3, 1)]
	[Row("a", "Expected '=' after the key, but found the end of the document.", 1, 2, 0)]
	[Row("a\n= 1", "Expected '=' after the key, but found the end of the line.", 1, 2, 0)]
	[Row("a. = 1", "Expected a key, but found '='.", 1, 4, 1)]
	[Row("\"\"\"a\"\"\" = 1", "A multi-line string cannot be a key.", 1, 1, 3)]
	[Row("é = 1", "Expected a key, but found 'é'.", 1, 1, 1)]
	[Row("a = 1\na = 2", "The key 'a' is already defined on line 1.", 2, 1, 1)]
	[Row("a = 1\n\"a\" = 2", "The key 'a' is already defined on line 1.", 2, 1, 3)]
	[Row("a.b = 1\na.b = 2", "The key 'b' is already defined on line 1.", 2, 3, 1)]
	[Row("a.b = 1\na = 2", "The key 'a' is already defined on line 1.", 2, 1, 1)]
	[Row("a = 1\na.b = 2", "The value of 'a' on line 1 is not a table, so a dotted key cannot add to it.", 2, 1, 1)]
	[Row("a = {b = 1}\na.c = 2", "The inline table 'a' on line 1 cannot be extended.", 2, 1, 1)]
	[Row("a = {b = 1, b = 2}", "The key 'b' is already defined on line 1.", 1, 13, 1)]
	[Row("a = {b = {c = 1}, b.d = 2}", "The inline table 'b' on line 1 cannot be extended.", 1, 19, 1)]
	public void InvalidKeysAreErrors(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	[Row("[a]\n[a]", "The table 'a' is already defined on line 1.", 2, 2, 1)]
	[Row("[a.b]\n[ a . b ]", "The table 'a . b' is already defined on line 1.", 2, 7, 1)]
	[Row("[a]\nb = 1\n[a.b]", "The key 'b' is already defined on line 2.", 3, 4, 1)]
	[Row("a.b = 1\n[a.b]", "The key 'b' is already defined on line 1.", 2, 4, 1)]
	[Row("a.b.c = 1\n[a.b]", "The table 'a.b' was made by dotted keys on line 1, so a header cannot define it again.", 2, 4, 1)]
	[Row("[a]\nb.c = 1\n[a.b]", "The table 'a.b' was made by dotted keys on line 2, so a header cannot define it again.", 3, 4, 1)]
	[Row("a = {}\n[a]", "The key 'a' is already defined on line 1.", 2, 2, 1)]
	[Row("a = {}\n[a.b]", "The inline table 'a' on line 1 cannot be extended.", 2, 2, 1)]
	[Row("a = {b = {}}\n[a.b.c]", "The inline table 'a' on line 1 cannot be extended.", 2, 2, 1)]
	[Row("a = 1\n[a.b]", "The value of 'a' on line 1 is not a table, so a header cannot add a table to it.", 2, 2, 1)]
	[Row("a = [{}]\n[a.b]", "The array 'a' on line 1 is not an array of tables, so a header cannot add a table to it.", 2, 2, 1)]
	[Row("[[a]]\n[a]", "'a' is an array of tables from line 1, so '[a]' cannot define it as a table.", 2, 2, 1)]
	[Row("a = []\n[[a]]", "The array 'a' on line 1 is not an array of tables, so '[[a]]' cannot add to it.", 2, 3, 1)]
	[Row("[a]\n[[a]]", "'a' is a table from line 1, so '[[a]]' cannot make it an array of tables.", 2, 3, 1)]
	[Row("[a.b]\n[[a]]", "'a' is a table from line 1, so '[[a]]' cannot make it an array of tables.", 2, 3, 1)]
	[Row("a = 1\n[[a]]", "The key 'a' is already defined on line 1.", 2, 3, 1)]
	[Row("a = {}\n[[a]]", "The key 'a' is already defined on line 1.", 2, 3, 1)]
	[Row("[a.b]\n[a]\nb = 1", "The key 'b' is already defined on line 1.", 3, 1, 1)]
	[Row("[a.b]\n[a]\nb.c = 1", "The table 'b' was made by a header on line 1, so a dotted key cannot add to it.", 3, 1, 1)]
	[Row("[[a.b]]\n[a]\nb.c = 1", "The value of 'b' on line 1 is not a table, so a dotted key cannot add to it.", 3, 1, 1)]
	public void RedefiningATableIsAnError(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	[Row("[]", "Expected a key, but found ']'.", 1, 2, 1)]
	[Row("[a.]", "Expected a key, but found ']'.", 1, 4, 1)]
	[Row("[ [a]]", "Expected a key, but found '['.", 1, 3, 1)]
	[Row("[a", "Expected ']' to close the table header, but found the end of the document.", 1, 3, 0)]
	[Row("[a\n]", "Expected ']' to close the table header, but found the end of the line.", 1, 3, 0)]
	[Row("[a b]", "Expected ']' to close the table header, but found 'b'.", 1, 4, 1)]
	[Row("[[a]", "Expected ']]' to close the header of the array of tables, but found the end of the document.", 1, 5, 0)]
	[Row("[[a] ]", "Expected ']]' to close the header of the array of tables, but found ' '.", 1, 5, 1)]
	[Row("[a]]", "Only a comment may follow a table header on its line.", 1, 4, 1)]
	[Row("[a] b = 1", "Only a comment may follow a table header on its line.", 1, 5, 5)]
	public void AMalformedHeaderIsAnError(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	[Row("a =", "Expected a value, but found the end of the document.", 1, 4, 0)]
	[Row("a = \n", "Expected a value, but found the end of the line.", 1, 5, 0)]
	[Row("a = # c", "Expected a value, but found '#'.", 1, 5, 1)]
	[Row("a = 1 2", "Only a comment may follow a value on its line.", 1, 7, 1)]
	[Row("a = \"b\" c  ", "Only a comment may follow a value on its line.", 1, 9, 1)]
	[Row("a = 1\rb = 2", "A carriage return must be followed by a line feed.", 1, 6, 1)]
	[Row("a = yes", "'yes' is not a value. A string needs quotes, and the booleans are true and false.", 1, 5, 3)]
	[Row("a = True", "'True' is not a value. A string needs quotes, and the booleans are true and false.", 1, 5, 4)]
	[Row("a = Inf", "'Inf' is not a value. A string needs quotes, and the booleans are true and false.", 1, 5, 3)]
	[Row("a = truex", "'truex' is not a value. A string needs quotes, and the booleans are true and false.", 1, 5, 5)]
	public void InvalidValuesAreErrors(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	[Row("a = 0123", "The number '0123' cannot have leading zeros.")]
	[Row("a = -01", "The number '-01' cannot have leading zeros.")]
	[Row("a = 0_0", "The number '0_0' cannot have leading zeros.")]
	[Row("a = 01.5", "The number '01.5' cannot have leading zeros.")]
	[Row("a = 1__2", "An underscore in the number '1__2' must have a digit on each side.")]
	[Row("a = 1_", "An underscore in the number '1_' must have a digit on each side.")]
	[Row("a = 1_.5", "An underscore in the number '1_.5' must have a digit on each side.")]
	[Row("a = 1.5_", "An underscore in the number '1.5_' must have a digit on each side.")]
	[Row("a = 1e_5", "An underscore in the number '1e_5' must have a digit on each side.")]
	[Row("a = 0x_1", "An underscore in the number '0x_1' must have a digit on each side.")]
	[Row("a = _1", "'_1' is not a number.")]
	[Row("a = +", "'+' is not a number.")]
	[Row("a = 0X10", "'0X10' is not a number.")]
	[Row("a = 1.2.3", "'1.2.3' is not a number.")]
	[Row("a = 1e5.5", "'1e5.5' is not a number.")]
	[Row("a = +0x10", "The integer '+0x10' cannot have a sign, because it is hexadecimal, octal or binary.")]
	[Row("a = -0b1", "The integer '-0b1' cannot have a sign, because it is hexadecimal, octal or binary.")]
	[Row("a = 0x", "'0x' is not a hexadecimal integer.")]
	[Row("a = 0xG", "'0xG' is not a hexadecimal integer.")]
	[Row("a = 0o8", "'0o8' is not an octal integer.")]
	[Row("a = 0b2", "'0b2' is not a binary integer.")]
	[Row("a = 9223372036854775808", "The integer '9223372036854775808' is outside the range of a 64-bit signed integer.")]
	[Row("a = -9223372036854775809", "The integer '-9223372036854775809' is outside the range of a 64-bit signed integer.")]
	[Row("a = 0x8000000000000000", "The integer '0x8000000000000000' is outside the range of a 64-bit signed integer.")]
	[Row("a = .5", "The float '.5' needs a digit before its '.'.")]
	[Row("a = -.5", "The float '-.5' needs a digit before its '.'.")]
	[Row("a = 1.", "The float '1.' needs a digit after its '.'.")]
	[Row("a = 1.e5", "The float '1.e5' needs a digit after its '.'.")]
	[Row("a = 1e", "The exponent of '1e' has no digits.")]
	[Row("a = 1e+", "The exponent of '1e+' has no digits.")]
	public void InvalidNumbersAreErrors(string toml, string message)
	{
		var number = toml[4..];
		Error(toml).Should().Be(Problem(message, 1, 5, number.Length));
	}

	[VerifyTest]
	[Row("a = 1979-13-01", "The month of '1979-13-01' is not from 01 to 12.")]
	[Row("a = 1979-00-01", "The month of '1979-00-01' is not from 01 to 12.")]
	[Row("a = 1979-02-29", "The day of '1979-02-29' is not in its month.")]
	[Row("a = 1900-02-29", "The day of '1900-02-29' is not in its month.")]
	[Row("a = 1979-04-31", "The day of '1979-04-31' is not in its month.")]
	[Row("a = 1979-01-00", "The day of '1979-01-00' is not in its month.")]
	[Row("a = 1979-05-27T24:00:00", "The time of '1979-05-27T24:00:00' is out of range.")]
	[Row("a = 07:60:00", "The time of '07:60:00' is out of range.")]
	[Row("a = 07:00:61", "The time of '07:00:61' is out of range.")]
	[Row("a = 1979-05-27T07:32:00+24:00", "The offset of '1979-05-27T07:32:00+24:00' is out of range.")]
	[Row("a = 07:32:00Z", "The local time '07:32:00Z' cannot have an offset or anything else after it.")]
	[Row("a = 07:32", "'07:32' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-5-27", "'1979-5-27' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27T", "'1979-05-27T' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27X07:32:00", "'1979-05-27X07:32:00' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27T07:32:00.", "'1979-05-27T07:32:00.' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27T07:32:00+07", "'1979-05-27T07:32:00+07' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27T07:32:00ZZ", "'1979-05-27T07:32:00ZZ' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	[Row("a = 1979-05-27 07:32", "'1979-05-27 07:32' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.")]
	public void InvalidDatesAndTimesAreErrors(string toml, string message)
	{
		var text = toml[4..];
		Error(toml).Should().Be(Problem(message, 1, 5, text.Length));
	}

	[VerifyTest]
	[Row("a = [1, 2", "The array has no closing ']'.", 1, 5, 1)]
	[Row("a = [\n1,\n", "The array has no closing ']'.", 1, 5, 1)]
	[Row("a = [1 2]", "Expected ',' or ']' after an item of the array, but found '2'.", 1, 8, 1)]
	[Row("a = [1,,2]", "Expected a value, but found ','.", 1, 8, 1)]
	[Row("a = [,]", "Expected a value, but found ','.", 1, 6, 1)]
	[Row("a = [\n# c\u0001\n]", "A comment cannot hold the control character U+0001.", 2, 4, 1)]
	[Row("a = {b = 1,}", "An inline table cannot have a trailing comma.", 1, 12, 1)]
	[Row("a = {b = 1\n}", "An inline table must close on the line where its last value ends.", 1, 5, 1)]
	[Row("a = {\nb = 1}", "An inline table must close on the line where its last value ends.", 1, 5, 1)]
	[Row("a = {b = 1 # c\n}", "An inline table must close on the line where its last value ends.", 1, 5, 1)]
	[Row("a = {b = 1, \nc = 2}", "An inline table must close on the line where its last value ends.", 1, 5, 1)]
	[Row("a = {b = 1 c = 2}", "Expected ',' or '}' after a value of the inline table, but found 'c'.", 1, 12, 1)]
	[Row("a = {b}", "Expected '=' after the key, but found '}'.", 1, 7, 1)]
	[Row("a = {,}", "Expected a key, but found ','.", 1, 6, 1)]
	public void InvalidArraysAndInlineTablesAreErrors(string toml, string message, int line, int column, int length) =>
		Error(toml).Should().Be(Problem(message, line, column, length));

	[VerifyTest]
	public void OnlyTheFirstErrorIsReported()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		TomlReader.Read("a = yes\nb = no\nc = 0123", diagnostics).Should().BeNull();
		diagnostics.Should().ContainSingle();
	}

	[VerifyTest]
	public void ProblemsAreOffsetByTheSourcePosition()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		TomlReader.Read("a = yes", diagnostics, firstLine: 3, firstColumn: 10);
		diagnostics.Should().Equal([Problem("'yes' is not a value. A string needs quotes, and the booleans are true and false.", 3, 14, 3)]);

		diagnostics.Clear();
		TomlReader.Read("a = 1\nb = no", diagnostics, firstLine: 3, firstColumn: 10);
		diagnostics.Should().Equal([Problem("'no' is not a value. A string needs quotes, and the booleans are true and false.", 4, 5, 2)]);
	}

	[VerifyTest]
	public void NestingDeeperThanTheLimitThrows()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		Shape("a = [[{ b = 1 }]]", limits).Should().Be("""{"a":[[{"b":1}]]}""");
		Shape("a.b.c = 1", limits).Should().Be("""{"a":{"b":{"c":1}}}""");

		Action arrays = () => TomlReader.Read("a = [[[[1]]]]", [], limits);
		arrays.Should().Throw<MermaidResourceLimitException>()
			.Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));

		Action dotted = () => TomlReader.Read("a.b.c.d.e = 1", [], limits);
		dotted.Should().Throw<MermaidResourceLimitException>();

		Action inline = () => TomlReader.Read("a = { b = { c = { d = { e = 1 } } } }", [], limits);
		inline.Should().Throw<MermaidResourceLimitException>();
	}

	[VerifyTest]
	public void HeadersCountTowardTheNestingLimit()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		Shape("[a.b.c]\nd = 1", limits).Should().Be("""{"a":{"b":{"c":{"d":1}}}}""");
		Shape("[[a]]\n[a.b]", limits).Should().Be("""{"a":[{"b":{}}]}""");

		Action header = () => TomlReader.Read("[a.b.c.d]", [], limits);
		header.Should().Throw<MermaidResourceLimitException>();

		Action dotted = () => TomlReader.Read("[a.b.c]\nd.e = 1", [], limits);
		dotted.Should().Throw<MermaidResourceLimitException>();

		Action arrays = () => TomlReader.Read("[[a]]\n[[a.b]]", [], limits);
		arrays.Should().Throw<MermaidResourceLimitException>();
	}

	[VerifyTest]
	public void DeepNestingThrowsBeforeTheStackOverflows()
	{
		var deep = "a = " + new string('[', 100_000) + new string(']', 100_000);
		Action act = () => TomlReader.Read(deep, []);
		act.Should().Throw<MermaidResourceLimitException>();
	}

	[VerifyTest]
	public void ACancelledCheckpointStopsTheRead()
	{
		using var cancellation = new CancellationTokenSource();
		cancellation.Cancel();
		var checkpoint = Checkpoint.Start(ResourceLimits.Default, cancellation.Token);
		Action act = () => TomlReader.Read("a = 1", [], checkpoint: checkpoint);
		act.Should().Throw<OperationCanceledException>();
		Action header = () => TomlReader.Read("[a]", [], checkpoint: checkpoint);
		header.Should().Throw<OperationCanceledException>();
	}

	[VerifyTest]
	public void AValueOfAnotherKindThrowsOnTheWrongAccessor()
	{
		var value = Value("a = 1");
		Action text = () => _ = value.Text;
		text.Should().Throw<InvalidOperationException>().Which.Message.Should().Be("The TOML value's kind is Integer, not String.");
		Action items = () => _ = value.Items;
		items.Should().Throw<InvalidOperationException>();
		Action entries = () => _ = value.Entries;
		entries.Should().Throw<InvalidOperationException>();
	}

	private static MermaidDiagnostic Problem(string message, int line, int column, int length) =>
		new(DiagnosticSeverity.Error, message, line, column) { Length = length };

	private static TomlValue Read(string toml, ResourceLimits? limits = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var value = TomlReader.Read(toml, diagnostics, limits);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return NotNull(value);
	}

	/// <summary>The value of the key <c>a</c>.</summary>
	private static TomlValue Value(string toml) => NotNull(Read(toml)["a"]);

	private static string Shape(string toml, ResourceLimits? limits = null) => Write(Read(toml, limits));

	private static MermaidDiagnostic Error(string toml)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		TomlReader.Read(toml, diagnostics).Should().BeNull();
		return diagnostics.Should().ContainSingle().Which;
	}

	/// <summary>
	/// Writes a value as compact JSON, with a float that has no fraction written with <c>.0</c> and a date or time as
	/// <c>&lt;type text&gt;</c>, so a test can compare a whole tree with one string.
	/// </summary>
	private static string Write(TomlValue value)
	{
		var builder = new StringBuilder();
		Write(builder, value);
		return builder.ToString();
	}

	private static void Write(StringBuilder builder, TomlValue value)
	{
		switch (value.Kind)
		{
			case TomlValueKind.String:
				WriteString(builder, value.Text);
				break;
			case TomlValueKind.Integer:
				builder.Append(value.Integer.ToString(CultureInfo.InvariantCulture));
				break;
			case TomlValueKind.Float:
				var number = value.Float.ToString("R", CultureInfo.InvariantCulture);
				builder.Append(number);
				if (double.IsFinite(value.Float) && number.IndexOfAny(['.', 'E']) < 0)
				{
					builder.Append(".0");
				}

				break;
			case TomlValueKind.Boolean:
				builder.Append(value.Boolean ? "true" : "false");
				break;
			case TomlValueKind.Array:
				builder.Append('[');
				for (var i = 0; i < value.Items.Count; i++)
				{
					if (i > 0)
					{
						builder.Append(',');
					}

					Write(builder, value.Items[i]);
				}

				builder.Append(']');
				break;
			case TomlValueKind.Table:
				builder.Append('{');
				for (var i = 0; i < value.Entries.Count; i++)
				{
					if (i > 0)
					{
						builder.Append(',');
					}

					var (key, item) = value.EntryAt(i);
					WriteString(builder, key);
					builder.Append(':');
					Write(builder, item);
				}

				builder.Append('}');
				break;
			default:
				builder.Append('<').Append(value.TypeName).Append(' ').Append(value.Text).Append('>');
				break;
		}
	}

	private static void WriteString(StringBuilder builder, string text)
	{
		builder.Append('"');
		foreach (var c in text)
		{
			switch (c)
			{
				case '"':
					builder.Append("\\\"");
					break;
				case '\\':
					builder.Append("\\\\");
					break;
				case '\n':
					builder.Append("\\n");
					break;
				default:
					builder.Append(c);
					break;
			}
		}

		builder.Append('"');
	}
}
