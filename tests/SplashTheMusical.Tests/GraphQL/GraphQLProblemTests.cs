using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.GraphQL;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.GraphQL;

/// <summary>What <see cref="GraphQLReader"/> refuses, each at its line and column.</summary>
public class GraphQLProblemTests
{
	[VerifyTest]
	[Row("graphql", "1:8: error: Expected a definition, such as type or enum, and found the end of the schema.")]
	[Row("graphql\n# nothing\n", "3:1: error: Expected a definition, such as type or enum, and found the end of the schema.")]
	[Row("graphql type A", "1:9: error: The keyword line holds only 'graphql', and the schema starts on the next line.")]
	public void ASourceWithoutASchemaIsRefused(string source, string problem)
	{
		var (document, problems) = GraphQLSource.Read(source);

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	/// <summary>Each case is followed by a definition with a mistake of its own, which has to be found too.</summary>
	[VerifyTest]
	[Row("tpye A { a: Int }", "2:1", "Expected a definition, such as type or enum, and found 'tpye'.")]
	[Row("\"A.\" 12", "2:6", "Expected a definition, such as type or enum, and found '12'.")]
	[Row("\"A.\" \"B.\" type A", "2:6", "Expected a definition, such as type or enum, and found a string.")]
	[Row("type A { a: Int } }", "2:19", "Expected a definition, such as type or enum, and found '}'.")]
	[Row("type A implements B, C { a: Int }", "2:22", "Expected a definition, such as type or enum, and found 'C'.")]
	[Row("\"A.\" extend type A @b", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend type A", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend A @b(c: 1)", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend type A { a(b: Int!!): Int }", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend type A { a: \"b }", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend directive @a(b: Int) on OBJECT", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend directive @a @b on OBJECT", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend enum A {\ntype B\n}", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("\"A.\" extend type A {\n  a: Int", "2:6", "An extension has no description. Only a definition has one.")]
	[Row("extend } directive @a @b", "2:8", "Expected what to extend, such as type or enum, and found '}'.")]
	[Row("} directive @a @b", "2:1", "Expected a definition, such as type or enum, and found '}'.")]
	[Row("extend A", "2:8", "Expected what to extend, such as type or enum, and found 'A'.")]
	[Row("schema @a", "3:1", "Expected '{', and found 'scalar'.")]
	[Row("schema { }", "2:10", "Expected query, mutation or subscription, and found '}'.")]
	[Row("schema { query: A, sub: B }", "2:20", "Expected query, mutation, subscription or '}', and found 'sub'.")]
	[Row("schema { query A }", "2:16", "Expected ':', and found 'A'.")]
	[Row("schema { query: [A] }", "2:17", "Expected a type, and found '['.")]
	[Row("type { a: Int }", "2:6", "Expected a name, and found '{'.")]
	[Row("type A implements { a: Int }", "2:19", "Expected an interface, and found '{'.")]
	[Row("type A implements B & { a: Int }", "2:23", "Expected an interface, and found '{'.")]
	[Row("type A {}", "2:9", "Expected a field, and found '}'.")]
	[Row("type A { a }", "2:12", "Expected ':', and found '}'.")]
	[Row("type A { a: }", "2:13", "Expected a type, and found '}'.")]
	[Row("type A { a: Int = 5 }", "2:17", "Expected a field or '}', and found '='.")]
	[Row("type A { a: Int!! }", "2:17", "Expected a field or '}', and found '!'.")]
	[Row("type A { a: [Int }", "2:18", "Expected ']', and found '}'.")]
	[Row("type A { a(): Int }", "2:12", "Expected an argument, and found ')'.")]
	[Row("type A { a(b: Int: Int }", "2:18", "Expected an argument or ')', and found ':'.")]
	[Row("type A { a(b: Int = ): Int }", "2:21", "Expected a value, and found ')'.")]
	[Row("type A { a(b: Int = $c): Int }", "2:21", "Expected a value, and found '$'.")]
	[Row("type A { a: Int @ }", "2:19", "Expected the name of a directive, and found '}'.")]
	[Row("type A { a: Int @b() }", "2:20", "Expected an argument, and found ')'.")]
	[Row("type A { a: Int @b(c: 1, 2) }", "2:26", "Expected an argument or ')', and found '2'.")]
	[Row("type A { a: Int @b(c 1) }", "2:22", "Expected ':', and found '1'.")]
	[Row("interface A { a: Int b }", "2:24", "Expected ':', and found '}'.")]
	[Row("union A = | | B", "2:13", "Expected a type, and found '|'.")]
	[Row("union A = B |", "3:1", "'scalar' starts a definition, and the union 'A' before it is not finished.")]
	[Row("enum A { }", "2:10", "Expected an enum value, and found '}'.")]
	[Row("enum A { B true }", "2:12", "Expected an enum value, which true, false and null cannot be, and found 'true'.")]
	[Row("enum A { B: 1 }", "2:11", "Expected an enum value or '}', and found ':'.")]
	[Row("input A { a(b: Int): Int }", "2:12", "Expected ':', and found '('.")]
	[Row("input A { a: Int = [1, }", "2:24", "Expected a value, and found '}'.")]
	[Row("input A { a: Int = {b 1} }", "2:23", "Expected ':', and found '1'.")]
	[Row("input A { a: Int = {1} }", "2:21", "Expected a field of the value or '}', and found '1'.")]
	[Row("directive a on OBJECT", "2:11", "Expected '@', and found 'a'.")]
	[Row("directive @a", "3:1", "Expected 'repeatable' or 'on', and found 'scalar'.")]
	[Row("directive @a repeatable OBJECT", "2:25", "Expected 'on', and found 'OBJECT'.")]
	[Row("directive @a on OBJECT | THING", "2:26", "Expected a directive location, such as OBJECT or FIELD_DEFINITION, and found 'THING'.")]
	[Row("extend schema", "3:1", "Expected a directive or '{' with what the extension adds, and found 'scalar'.")]
	[Row("extend scalar A", "3:1", "Expected a directive that the extension adds, and found 'scalar'.")]
	[Row("extend type A", "3:1", "Expected 'implements', a directive or '{' with what the extension adds, and found 'scalar'.")]
	[Row("extend interface A", "3:1", "Expected 'implements', a directive or '{' with what the extension adds, and found 'scalar'.")]
	[Row("extend union A", "3:1", "Expected a directive or '=' with what the extension adds, and found 'scalar'.")]
	[Row("extend enum A", "3:1", "Expected a directive or '{' with what the extension adds, and found 'scalar'.")]
	[Row("extend input A", "3:1", "Expected a directive or '{' with what the extension adds, and found 'scalar'.")]
	[Row("extend directive @a(b: Int) on OBJECT", "2:20", "Expected a directive that the extension adds, and found '('.")]
	public void AWrongTokenIsOneProblemAtItsPlace(string definition, string place, string problem)
	{
		var problems = GraphQLSource.Problems(definition + "\nscalar Bad Worse");

		problems.Should().Equal([$"{place}: error: {problem}", $"{3 + definition.Count(c => c == '\n')}:12: error: Expected a definition, such as type or enum, and found 'Worse'."]);
	}

	[VerifyTest]
	[Row("\"abc", "2:15", "The string has no closing quote on its line.")]
	[Row("\"abc\\", "2:15", "The string has no closing quote on its line.")]
	[Row("\"abc\\\"", "2:15", "The string has no closing quote on its line.")]
	[Row("\"a\\qb\\w\"", "2:17", "'\\q' is not an escape sequence of GraphQL.")]
	[Row("\"\\u12G4\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\u12\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\u{}\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\u{41\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\u{110000}\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\u{D83D}\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\uDEAD\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("\"\\uD83D\\u0041\"", "2:16", "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character.")]
	[Row("012", "2:15", "'012' is not a number of GraphQL.")]
	[Row("-", "2:15", "'-' is not a number of GraphQL.")]
	[Row("1.", "2:15", "'1.' is not a number of GraphQL.")]
	[Row("1.5.2", "2:15", "'1.5.2' is not a number of GraphQL.")]
	[Row("1e", "2:15", "'1e' is not a number of GraphQL.")]
	[Row("0xF1", "2:15", "'0xF1' is not a number of GraphQL.")]
	[Row("'a'", "2:15", "No token of GraphQL starts with '''.")]
	[Row("caf\u00E9", "2:18", "No token of GraphQL starts with '\u00E9'.")]
	[Row("\uD83D\uDCA9", "2:15", "No token of GraphQL starts with '\uD83D\uDCA9'.")]
	[Row("..", "2:15", "No token of GraphQL starts with '.'.")]
	[Row("\u0007", "2:15", "No token of GraphQL starts with U+0007.")]
	[Row("...", "2:15", "Expected a value, and found '...'.")]
	public void TextThatIsNoTokenIsOneProblemAtItsPlace(string value, string place, string problem) =>
		GraphQLSource.Problems($"scalar A @a(b:{value}\n)\nscalar Bad Worse").Should().Equal(
		[
			$"{place}: error: {problem}",
			"4:12: error: Expected a definition, such as type or enum, and found 'Worse'.",
		]);

	[VerifyTest]
	public void HalfOfASurrogatePairInAStringIsAProblemAtItsPlace()
	{
		GraphQLSource.Problems("\"ab" + '\uD83D' + "\" scalar A").Should().Equal(
			["2:4: error: The string holds half of a surrogate pair, which is not a Unicode character."]);
		GraphQLSource.Problems("\"\"\"\n ab" + '\uDCA9' + "\n\"\"\" scalar A").Should().Equal(
			["3:4: error: The string holds half of a surrogate pair, which is not a Unicode character."]);
	}

	[VerifyTest]
	public void ABlockStringWithoutItsEndIsAProblemWhereItStarts() =>
		GraphQLSource.Problems("scalar A\n  \"\"\"\nB.\n\\\"\"\"\ntype B { }").Should().Equal(
			["3:3: error: The block string has no closing \"\"\"."]);

	[VerifyTest]
	[Row("query { a }", "2:1", "query")]
	[Row("query Orders($id: ID = {a: 1} @b(c: {d: 1})) @e { a(b: {c: 1}) { d } }", "2:1", "query")]
	[Row("query ($id: ID) { a }", "2:1", "query")]
	[Row("query @a { a }", "2:1", "query")]
	[Row("{ a { b } }", "2:1", "query")]
	[Row("\"Buys.\" mutation Buy { a }", "2:9", "mutation")]
	[Row("subscription Sold { a }", "2:1", "subscription")]
	[Row("fragment Lines on Order { type a: input }", "2:1", "fragment")]
	[Row("query Orders {\n  a {\n    type\n  }", "2:1", "query")]
	[Row("query Orders", "2:1", "query")]
	public void AnOperationIsOneProblemThatSaysTheTypeDrawsSchemas(string operation, string place, string what)
	{
		var problems = GraphQLSource.Problems(operation + "\nmutation Next { a }");

		problems.Should().HaveCount(2);
		problems[0].Should().Be($"{place}: error: The diagram type graphql draws a schema, and a {what} is not part of one.");
		problems[1].Should().EndWith("error: The diagram type graphql draws a schema, and a mutation is not part of one.");
	}

	[VerifyTest]
	public void OperationsOnOneLineAreEachAProblem() =>
		GraphQLSource.Problems("query A { a } mutation B { b }\n{ c }\ntype C { c: Int }").Should().Equal(
		[
			"2:1: error: The diagram type graphql draws a schema, and a query is not part of one.",
			"2:15: error: The diagram type graphql draws a schema, and a mutation is not part of one.",
			"3:1: error: The diagram type graphql draws a schema, and a query is not part of one.",
		]);

	[VerifyTest]
	[Row("type A {\n  a: Int\n\n\"B.\"\ntype B {\n  b: Int\n}", "6:1: error: 'type' starts a definition, and the type 'A' before it is not finished.")]
	[Row("type A {\n  a(b: Int\ninput B {\n  b: Int\n}", "4:1: error: 'input' starts a definition, and the type 'A' before it is not finished.")]
	[Row("enum A {\n  B\nextend type B {\n  b: Int\n}", "4:1: error: 'extend' starts a definition, and the enum 'A' before it is not finished.")]
	[Row("schema {\n  query: A\ntype A {\n  b: Int\n}", "4:1: error: Expected query, mutation, subscription or '}', and found 'type'.")]
	[Row("union A =\ntype B {\n  b: Int\n}", "3:1: error: 'type' starts a definition, and the union 'A' before it is not finished.")]
	[Row("type A implements\ntype B {\n  b: Int\n}", "3:1: error: 'type' starts a definition, and the type 'A' before it is not finished.")]
	[Row("union A = B |\ndirective @a on OBJECT", "3:1: error: 'directive' starts a definition, and the union 'A' before it is not finished.")]
	[Row("directive @a(\n  b: Int\ndirective @b on OBJECT", "4:1: error: 'directive' starts a definition, and the directive 'a' before it is not finished.")]
	[Row("type A {\n  a: Int\n", "4:1: error: Expected a field or '}', and found the end of the schema.")]
	public void ADefinitionThatIsNotClosedIsOneProblemAtTheNextOne(string schema, string problem) =>
		GraphQLSource.Problems(schema).Should().Equal([problem]);

	/// <summary>A field or an argument named as a keyword does not end the search for the next definition.</summary>
	[VerifyTest]
	[Row("type A {\n  a Int\n  type: String\n  input(type: Int): Int\n  enum: [Int]\n}")]
	[Row("type A {\ntype Int\ninput: String\nscalar: Int\n}")]
	[Row("type A { a(b Int): Int } type B { b: Int } enum C { D }")]
	[Row("input A { a: B = {c 1, type: {d: 2}} }\nunion C = A")]
	[Row("directive @a(b Int, type: C) on OBJECT\nschema { query: A }")]
	public void OneMistakeIsOneProblem(string schema) => GraphQLSource.Problems(schema).Should().HaveCount(1);

	/// <summary>A token that GraphQL does not have, before each token of a schema with every definition.</summary>
	[VerifyTest]
	public void AWrongTokenAnywhereIsOneProblemAtItsPlace()
	{
		foreach (var token in Tokens(GraphQLReaderTests.Shop))
		{
			GraphQLSource.Problems(GraphQLReaderTests.Shop.Insert(token.Start, "% ")).Should().Equal(
				[$"{token.Line + 1}:{token.Column}: error: No token of GraphQL starts with '%'."]);
		}
	}

	/// <summary>A token left out, a token written twice and a schema that stops before a token, for each token of the schema.</summary>
	[VerifyTest]
	public void AMistakeAtAnyTokenIsAtMostOneProblem()
	{
		const string Shop = GraphQLReaderTests.Shop;
		foreach (var token in Tokens(Shop))
		{
			var text = Shop.Substring(token.Start, token.Length);
			foreach (var schema in new[] { Shop.Remove(token.Start, token.Length), Shop.Insert(token.Start, text + " "), Shop[..token.Start] })
			{
				var (document, problems) = GraphQLSource.Read("graphql\n" + schema);
				problems.Should().HaveCount(document is null ? 1 : 0, $"'{text}' at {token.Line + 1}:{token.Column}: {string.Join('\n', problems)}");
			}
		}
	}

	/// <summary>Each of these words in place of each token of the schema, and before it.</summary>
	[VerifyTest]
	public void AWrongWordAtAnyTokenIsAtMostOneProblem()
	{
		const string Shop = GraphQLReaderTests.Shop;
		string[] words =
		[
			"extend", "schema", "scalar", "type", "interface", "union", "enum", "input", "directive", "implements", "repeatable", "on", "query",
			"mutation", "fragment", "true", "Name", "{", "}", "(", ")", "[", "]", ":", "=", "@", "!", "|", "&", "$", "...", "1", "\"text\"", "\"\"\"text\"\"\"",
		];
		var wrong = new List<string>();
		foreach (var token in Tokens(Shop))
		{
			foreach (var word in words)
			{
				foreach (var schema in new[] { Shop.Remove(token.Start, token.Length).Insert(token.Start, word + " "), Shop.Insert(token.Start, word + " ") })
				{
					var (document, problems) = GraphQLSource.Read("graphql\n" + schema);
					if (problems.Count != (document is null ? 1 : 0))
					{
						wrong.Add($"'{word}' at {token.Line + 1}:{token.Column}, {(schema.Length > Shop.Length + word.Length ? "before" : "for")} '{Shop.Substring(token.Start, token.Length)}': {string.Join(" / ", problems)}");
					}
				}
			}
		}

		wrong.Should().BeEmpty($"{string.Join('\n', wrong)}");
	}

	[VerifyTest]
	public void EachDefinitionWithAMistakeIsAProblem() =>
		GraphQLSource.Problems("type A {\n  a: Int!!\n  b Int\n}\n\"B.\"\nenum B { 1 }\n\ntype C { c: Int }\n\ninput D { d: }\n").Should().Equal(
		[
			"3:10: error: Expected a field or '}', and found '!'.",
			"7:10: error: Expected an enum value, and found '1'.",
			"11:14: error: Expected a type, and found '}'.",
		]);

	/// <summary>The search for the next definition stops at its description, which may be wrong itself.</summary>
	[VerifyTest]
	public void ADescriptionBelongsToTheDefinitionAfterAProblem() =>
		GraphQLSource.Problems("type A { a: }\n\"B.\" enum B { 1 }\n\"B.\"\nextend enum B { C }\ninput D { a: S = \"x\"\nextend type A @b\nenum E { 2 }").Should().Equal(
		[
			"2:13: error: Expected a type, and found '}'.",
			"3:15: error: Expected an enum value, and found '1'.",
			"5:1: error: An extension has no description. Only a definition has one.",
			"7:1: error: 'extend' starts a definition, and the input 'D' before it is not finished.",
			"8:10: error: Expected an enum value, and found '2'.",
		]);

	[VerifyTest]
	public void AProblemCoversItsToken()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		GraphQLReader.Read("graphql\ntpye A", new("graphql", 0, ResourceLimits.Default with { RenderDeadline = null }, diagnostics));

		Single(diagnostics).Length.Should().Be(4);
	}

	[VerifyTest]
	public void ASourceOverALimitIsRefused()
	{
		var limits = ResourceLimits.Default with { RenderDeadline = null };
		const string Lines = "graphql\n# a comment\n\ntype A {\n  a: Int\n}";

		GraphQLSource.Read(Lines, limits with { MaxLines = 3, MaxLineLength = 11, MaxInputLength = Lines.Length }).Problems.Should().BeEmpty();
		Limit(Lines, limits with { MaxLines = 2 }).Should().Be("MaxLines 3");
		Limit(Lines, limits with { MaxLineLength = 10 }).Should().Be("MaxLineLength 11");
		Limit(Lines, limits with { MaxInputLength = Lines.Length - 1 }).Should().Be($"MaxInputLength {Lines.Length}");

		GraphQLSource.Read(Nested("[", "Int", "]", 64), limits).Problems.Should().BeEmpty();
		Limit(Nested("[", "Int", "]", 65), limits).Should().Be("MaxRecursionDepth 65");
		GraphQLSource.Read(Nested("Int = ", "[", "1", "]", 64), limits).Problems.Should().BeEmpty();
		Limit(Nested("Int = ", "[", "1", "]", 65), limits).Should().Be("MaxRecursionDepth 65");
		Limit(Nested("Int = ", "{b: ", "1", "}", 65), limits).Should().Be("MaxRecursionDepth 65");
	}

	[VerifyTest]
	public void ACancelledReadStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => GraphQLSource.Read("graphql\ntype A", token: source.Token));
	}

	private static List<GraphQLToken> Tokens(string schema)
	{
		var tokens = new PooledList<GraphQLToken>(0);
		try
		{
			GraphQLLexer.Lex(schema, 0, new DiagramParseContext(GraphQLDocument.Type, 0, ResourceLimits.Default, []), ref tokens);
			return tokens.ToList();
		}
		finally
		{
			tokens.Dispose();
		}
	}

	private static string Nested(string open, string inner, string close, int depth) => Nested("", open, inner, close, depth);

	private static string Nested(string before, string open, string inner, string close, int depth) =>
		$"graphql\ninput A {{ a: {before}{string.Concat(Enumerable.Repeat(open, depth))}{inner}{string.Concat(Enumerable.Repeat(close, depth))} }}";

	private static string Limit(string source, ResourceLimits limits)
	{
		var exception = Throws<MermaidResourceLimitException>(() => GraphQLSource.Read(source, limits));
		return $"{exception.LimitName} {exception.ObservedValue}";
	}
}
