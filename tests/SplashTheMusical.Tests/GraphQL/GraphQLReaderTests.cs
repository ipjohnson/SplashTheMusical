using SplashTheMusical.Conformance;
using SplashTheMusical.Diagrams.GraphQL;

namespace SplashTheMusical.Tests.GraphQL;

/// <summary>What <see cref="GraphQLReader"/> keeps of a schema.</summary>
public class GraphQLReaderTests
{
	/// <summary>Every definition of the type system language, and every extension.</summary>
	internal const string Shop = """"
		# The schema of a shop.
		"A shop."
		schema @link(url: "https://shop.example/v1") {
		  query: Query
		  mutation: Mutation
		  subscription: Subscription
		}

		"""
		A moment in time,
		  in UTC.
		"""
		scalar DateTime @specifiedBy(url: "https://shop.example/time")
		scalar Money

		"What a customer bought."
		type Order implements Node & Priced @key(fields: "id") {
		  id: ID!
		  "The lines, newest first."
		  lines(first: Int = 10, "Where to go on." after: String @deprecated): [Line!]!
		  note: String @deprecated(reason: "Use lines.")
		}
		type Empty
		interface Node { id: ID! }
		interface Priced implements & Node { id: ID!, total: Money }
		union Item = | Book | Game
		union Nothing
		enum Size {
		  "Small."
		  SMALL
		  LARGE @deprecated
		}
		input OrderInput @oneOf { id: ID = "a", size: Size = SMALL }
		"Marks a key."
		directive @key("The fields." fields: String! = "id") @meta repeatable on | OBJECT | INTERFACE
		directive @meta on DIRECTIVE_DEFINITION

		extend schema @link(url: "b") { query: Root }
		extend scalar Money @cents
		extend type Order implements Dated { at: DateTime }
		extend type Order @shared
		extend type Order implements & Kept
		extend interface Node { at: DateTime }
		extend union Item @open = Toy
		extend enum Size { HUGE }
		extend input OrderInput { note: String }
		extend directive @key @cents
		"""";

	[VerifyTest]
	public void ASchemaWithEveryDefinitionKeepsEachPartAndItsPlace() =>
		LineAssert.Equal(
			GraphQLSource.Describe(GraphQLSource.Definitions(Shop)),
			"""
			4:1+6 Schema @link(url: "https://shop.example/v1") # A shop.
			  5:3+5 query: Query (Query 5:10+5)
			  6:3+8 mutation: Mutation (Mutation 6:13+8)
			  7:3+12 subscription: Subscription (Subscription 7:17+12)
			14:8+8 Scalar DateTime @specifiedBy(url: "https://shop.example/time") # A moment in time,|  in UTC.
			15:8+5 Scalar Money
			18:6+5 Object Order implements Node 18:23+4, Priced 18:30+6 @key(fields: "id") # What a customer bought.
			  19:3+2 id: ID! (ID 19:7+2)
			  21:3+5 lines: [Line!]! (Line 21:73+4) # The lines, newest first.
			    21:9+5 first: Int (Int 21:16+3) = 10
			    21:44+5 after: String (String 21:51+6) @deprecated # Where to go on.
			  22:3+4 note: String (String 22:9+6) @deprecated(reason: "Use lines.")
			24:6+5 Object Empty
			25:11+4 Interface Node
			  25:18+2 id: ID! (ID 25:22+2)
			26:11+6 Interface Priced implements Node 26:31+4
			  26:38+2 id: ID! (ID 26:42+2)
			  26:47+5 total: Money (Money 26:54+5)
			27:7+4 Union Item = Book 27:16+4, Game 27:23+4
			28:7+7 Union Nothing
			29:6+4 Enum Size
			  31:3+5 SMALL # Small.
			  32:3+5 LARGE @deprecated
			34:7+10 Input OrderInput @oneOf
			  34:27+2 id: ID (ID 34:31+2) = "a"
			  34:41+4 size: Size (Size 34:47+4) = SMALL
			36:12+3 Directive key repeatable on OBJECT, INTERFACE @meta # Marks a key.
			  36:30+6 fields: String! (String 36:38+6) = "id" # The fields.
			37:12+4 Directive meta on DIRECTIVE_DEFINITION
			39:8+6 extend Schema @link(url: "b")
			  39:33+5 query: Root (Root 39:40+4)
			40:15+5 extend Scalar Money @cents
			41:13+5 extend Object Order implements Dated 41:30+5
			  41:38+2 at: DateTime (DateTime 41:42+8)
			42:13+5 extend Object Order @shared
			43:13+5 extend Object Order implements Kept 43:32+4
			44:18+4 extend Interface Node
			  44:25+2 at: DateTime (DateTime 44:29+8)
			45:14+4 extend Union Item = Toy 45:27+3 @open
			46:13+4 extend Enum Size
			  46:20+4 HUGE
			47:14+10 extend Input OrderInput
			  47:27+4 note: String (String 47:33+6)
			48:19+3 extend Directive key @cents
			""".Split('\n'));

	[VerifyTest]
	[Row("type type { type: type input(input: input): input enum: enum }", "2:6+4 Object type\n  2:13+4 type: type (type 2:19+4)\n  2:24+5 input: input (input 2:45+5)\n    2:30+5 input: input (input 2:37+5)\n  2:51+4 enum: enum (enum 2:57+4)")]
	[Row("type implements implements implements", "2:6+10 Object implements implements implements 2:28+10")]
	[Row("enum enum {\ntype\ninterface\nschema @a\non repeatable query }", "2:6+4 Enum enum\n  3:1+4 type\n  4:1+9 interface\n  5:1+6 schema @a\n  6:1+2 on\n  6:4+10 repeatable\n  6:15+5 query")]
	[Row("enum E {\ntype B\nunion C\n}", "2:6+1 Enum E\n  3:1+4 type\n  3:6+1 B\n  4:1+5 union\n  4:7+1 C")]
	[Row("union union = type | union type extend", "2:7+5 Union union = type 2:15+4, union 2:22+5\n2:33+6 Object extend")]
	[Row("union A =\ntype type\nB", "2:7+1 Union A = type 3:1+4\n4:1+1 Object B")]
	[Row("directive @on(on: on) on OBJECT directive @repeatable repeatable on ENUM", "2:12+2 Directive on on OBJECT\n  2:15+2 on: on (on 2:19+2)\n2:44+10 Directive repeatable repeatable on ENUM")]
	public void AKeywordMayBeAName(string schema, string expected) =>
		LineAssert.Equal(GraphQLSource.Describe(GraphQLSource.Definitions(schema)), expected.Split('\n'));

	[VerifyTest]
	[Row("type,A,implements,B,{,,a,:,Int,,b(c:Int,,d:Int,):Int,}")]
	[Row("\uFEFFtype A#{\r\nimplements # B\rB\t{ a: Int b(c: Int d: Int): Int } # end")]
	public void ACommaACommentAndAByteOrderMarkAreSpace(string schema)
	{
		var type = Single(GraphQLSource.Definitions(schema));

		type.Name.Should().Be("A");
		Single(type.Interfaces).Name.Should().Be("B");
		type.Fields.Select(f => f.Name).Should().Equal(["a", "b"]);
		type.Fields[1].Arguments.Select(a => a.Name).Should().Equal(["c", "d"]);
	}

	[VerifyTest]
	[Row("graphql\rtype A { a: Int }", "2:6+1")]
	[Row("graphql \t\r\n\r\ntype A { a: Int }", "3:6+1")]
	[Row("graphql\n\"\"\"\r\na\rb\n\"\"\" type A { a: Int }", "5:10+1")]
	public void EachLineBreakCountsOnce(string source, string place)
	{
		var document = NotNull(GraphQLSource.Read(source).Document);

		GraphQLSource.Describe(document.Definitions)[0].Should().StartWith(place);
	}

	[VerifyTest]
	[Row("Int", "Int")]
	[Row("Int !", "Int!")]
	[Row("[ Int ]", "[Int]")]
	[Row("[ [ Int ! ] ! ]", "[[Int!]!]")]
	[Row("[[Int]]!", "[[Int]]!")]
	public void ATypeIsWrittenWithoutSpace(string type, string text)
	{
		var field = Single(Single(GraphQLSource.Definitions($"type A {{ a: {type} }}")).Fields);

		field.Type.Text.Should().Be(text);
		field.Type.Name.Should().Be("Int");
	}

	[VerifyTest]
	[Row("0", "0")]
	[Row("-0", "-0")]
	[Row("-12", "-12")]
	[Row("1.50", "1.50")]
	[Row("6.0221413e23", "6.0221413e23")]
	[Row("1E-7", "1E-7")]
	[Row("2e+3", "2e+3")]
	[Row("true", "true")]
	[Row("null", "null")]
	[Row("SMALL", "SMALL")]
	[Row("[]", "[]")]
	[Row("{}", "{}")]
	[Row("[1 2,,3 # three\n]", "[1, 2, 3]")]
	[Row("{a:1 b:[{c:\"d\"}],}", "{a: 1, b: [{c: \"d\"}]}")]
	[Row("\"a\\tb\"", "\"a\\tb\"")]
	[Row("\"\"\"\n  a\t\"b\"\n  \\c\n\"\"\"", "\"a\\t\\\"b\\\"\\n\\\\c\"")]
	[Row("\"\"\"a\u0001\"\"\"", "\"a\\u0001\"")]
	public void AValueIsWrittenOnOneLine(string value, string text)
	{
		var field = Single(Single(GraphQLSource.Definitions($"input A {{ a: B = {value} }}")).Fields);

		NotNull(field.Default).Text.Should().Be(text);
	}

	[VerifyTest]
	[Row("\"\"", "")]
	[Row("\"a # b, c\"", "a # b, c")]
	[Row("\"\\\" \\\\ \\/ \\b \\f \\n \\r \\t\"", "\" \\ / \b \f \n \r \t")]
	[Row("\"\\u0041\\u{42}\\u{00043}\"", "ABC")]
	[Row("\"\\uD83D\\uDCA9\\u{1F4A9}\uD83D\uDCA9\"", "\uD83D\uDCA9\uD83D\uDCA9\uD83D\uDCA9")]
	[Row("\"\"\"\"\"\"", "")]
	[Row("\"\"\"a \\n \"b\" \\\"\"\" c\"\"\"", "a \\n \"b\" \"\"\" c")]
	[Row("\"\"\"\\\"\"\"\"\"\"", "\"\"\"")]
	// The first example of the specification's section on block strings.
	[Row("\"\"\"\n    Hello,\n      World!\n\n    Yours,\n      GraphQL.\n  \"\"\"", "Hello,\n  World!\n\nYours,\n  GraphQL.")]
	[Row("\"\"\"  a\n    b\n   c\"\"\"", "  a\n b\nc")]
	[Row("\"\"\"\r\n\ta\r\t b\r\n \n\n\"\"\"", "a\n b")]
	[Row("\"\"\"\n    a\n \n    b\n      \n    c\"\"\"", "a\n\nb\n  \nc")]
	[Row("\"\"\"\n  \n\t\n\"\"\"", "")]
	public void AStringHoldsItsValue(string text, string value)
	{
		GraphQLSource.Definitions(text + " scalar A")[0].Description.Should().Be(value);
		Single(Single(GraphQLSource.Definitions($"scalar A @a(b: {text})")).Directives).Arguments[0].Value.Content.Should().Be(value);
	}
}
