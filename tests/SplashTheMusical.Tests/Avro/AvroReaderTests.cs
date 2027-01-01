namespace SplashTheMusical.Tests.Avro;

/// <summary>What the reader of an Avro schema refuses and warns of, each at its line and column.</summary>
public class AvroReaderTests
{
	[VerifyTest]
	[Row("avro", "1:5: error: An Avro schema is the name of a type, an object with a type, or a list of the types of a union.")]
	[Row("avro {\"type\": \"int\"}", "1:6: error: The keyword line holds only 'avro', and the schema starts on the next line.")]
	[Row("avro\n{\"type\": \"int\",}", "2:16: error: Expected a string key.")]
	[Row("avro\n12", "2:1: error: An Avro schema is the name of a type, an object with a type, or a list of the types of a union.")]
	[Row("avro\n{\n  \"name\": \"Order\"\n}", "2:1: error: A schema that is an object has a type, which is the name of a type, such as \"record\" or \"string\".")]
	[Row("avro\n{\"type\": {\"type\": \"int\"}}", "2:10: error: A schema that is an object has a type, which is the name of a type, such as \"record\" or \"string\".")]
	[Row("avro\n\"shop.Order\"", "2:1: error: The type 'shop.Order' is not defined before this use. Avro defines a type where it is first used.")]
	[Row("avro\n{\"type\": \"record\", \"fields\": []}", "2:1: error: The record has no name.")]
	[Row("avro\n{\"type\": \"record\", \"name\": \"Order\"}", "2:1: error: The record 'Order' has no fields, which are a list.")]
	[Row("avro\n{\"type\": \"enum\", \"name\": \"Size\"}", "2:1: error: The enum 'Size' has no symbols, which are a list.")]
	[Row("avro\n{\"type\": \"enum\", \"name\": \"Size\", \"symbols\": [\"S\", \"S\", 3]}", "2:51: error: The enum 'Size' has the symbol 'S' twice.\n2:56: error: A symbol of the enum 'Size' is a name in quotes.")]
	[Row("avro\n{\"type\": \"fixed\", \"name\": \"Hash\", \"size\": 1.5}", "2:43: error: The fixed type 'Hash' has no size, which is its number of bytes.")]
	[Row("avro\n{\"type\": \"array\"}", "2:1: error: The array has no items, which is the schema of each of its values.")]
	[Row("avro\n{\"type\": \"map\"}", "2:1: error: The map has no values, which is the schema of each of its values.")]
	[Row("avro\n[\"int\", [\"string\"]]", "2:9: error: A union may not hold another union.")]
	[Row("avro\n[\"int\", {\"type\": \"int\", \"logicalType\": \"date\"}]", "2:9: error: The union holds the type 'int' twice.")]
	public void ASchemaThatCannotBeDrawnIsRefusedAtItsPlace(string source, string errors)
	{
		AvroCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeFalse();

		document.Should().BeNull();
		string.Join('\n', diagnostics).Should().Be(errors);
	}

	[VerifyTest]
	[Row("3", "3:1: error: A field of the record 'shop.Order' is an object of its name and type.")]
	[Row("{\"type\": \"int\"}", "3:1: error: A field of the record 'shop.Order' has no name.")]
	[Row("{\"name\": \"id\"}", "3:1: error: The field 'id' has no type.")]
	[Row("{\"name\": \"id\", \"type\": \"int\"}, {\"name\": \"id\", \"type\": \"int\"}", "3:41: error: The record 'shop.Order' has the field 'id' twice.")]
	[Row("{\"name\": \"line\", \"type\": \"Line\"}", "3:26: error: The type 'shop.Line' is not defined before this use. Avro defines a type where it is first used.")]
	[Row("{\"name\": \"a\", \"type\": \"Late\"}, {\"name\": \"b\", \"type\": {\"type\": \"fixed\", \"name\": \"Late\", \"size\": 1}}", "3:23: error: The type 'shop.Late' is not defined before this use. Avro defines a type where it is first used.")]
	[Row("{\"name\": \"a\", \"type\": {\"type\": \"fixed\", \"name\": \"Order\", \"size\": 1}}", "3:49: error: The type 'shop.Order' is defined twice.")]
	public void AFieldThatCannotBeDrawnIsRefusedAtItsPlace(string fields, string error)
	{
		AvroCorpus.Stm.TryParse(Record(fields), out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.ToString()).Should().Equal([error]);
	}

	[VerifyTest]
	[Row("{\"name\": \"f\", \"type\": \"int\", \"default\": \"1\"}", "3:41: warning: The default of the field 'f' is not a value of its type, int.")]
	[Row("{\"name\": \"f\", \"type\": \"int\", \"default\": 3000000000}", "3:41: warning: The default of the field 'f' is not a value of its type, int.")]
	[Row("{\"name\": \"f\", \"type\": \"long\", \"default\": 1.5}", "3:42: warning: The default of the field 'f' is not a value of its type, long.")]
	[Row("{\"name\": \"f\", \"type\": [\"null\", \"string\"], \"default\": \"a\"}", "3:54: warning: The default of the field 'f' is not of null, the first type of its union, as Avro before 1.12 needs it to be.")]
	[Row("{\"name\": \"f\", \"type\": [\"null\", \"string\"], \"default\": 1}", "3:54: warning: The default of the field 'f' is not a value of its type, null | string.")]
	[Row("{\"name\": \"f\", \"type\": {\"type\": \"enum\", \"name\": \"E\", \"symbols\": [\"A\"]}, \"default\": \"B\"}", "3:83: warning: The default of the field 'f' is not a value of its type, E.")]
	[Row("{\"name\": \"f\", \"type\": {\"type\": \"enum\", \"name\": \"E\", \"symbols\": [\"A\"], \"default\": \"B\"}}", "3:82: warning: The default of the enum 'shop.E' is not one of its symbols.")]
	[Row("{\"name\": \"f\", \"type\": \"int\", \"order\": \"upward\"}", "3:39: warning: The order of the field 'f' is not ascending, descending or ignore.")]
	[Row("{\"name\": \"first-name\", \"type\": \"int\"}", "3:10: warning: 'first-name' is not a name Avro allows. A name starts with a letter or _ and holds only letters, digits and _.")]
	[Row("{\"name\": \"f\", \"type\": {\"type\": \"fixed\", \"name\": \"long\", \"size\": 1}}", "3:49: warning: The fixed type 'shop.long' has the name of a primitive type, which Avro does not allow.")]
	[Row("{\"name\": \"f\", \"type\": \"int\", \"type\": \"long\"}", "3:30: warning: The key \"type\" repeats the key at line 3, column 15.")]
	public void WhatAvroRefusesAndALevelCanShowIsAWarning(string field, string warning) =>
		AvroCorpus.Tree(Record(field), warning).Root.Rows.Should().HaveCount(1);

	[VerifyTest]
	[Row("\"double\"", "1")]
	[Row("\"float\"", "\"NaN\"")]
	[Row("\"bytes\"", "\"\\u00FF\"")]
	[Row("\"boolean\"", "true")]
	[Row("\"null\"", "null")]
	[Row("{\"type\": \"map\", \"values\": \"int\"}", "{\"a\": 1}")]
	[Row("{\"type\": \"array\", \"items\": \"int\"}", "[1]")]
	[Row("\"Order\"", "{}")]
	[Row("[\"string\", \"null\"]", "\"a\"")]
	public void ADefaultOfItsTypeIsNoProblem(string type, string value) =>
		AvroCorpus.Tree(Record($"{{\"name\": \"f\", \"type\": {type}, \"default\": {value}}}")).Root.Rows[0].Preview.Should().Be("= " + value);

	[VerifyTest]
	public void ANameWithNoNamespaceIsTakenWhereItsNamespaceHasNoSuchType()
	{
		const string Source = "avro\n[{\"type\": \"fixed\", \"name\": \"Hash\", \"size\": 4},\n{\"type\": \"record\", \"name\": \"shop.Order\", \"fields\": [{\"name\": \"hash\", \"type\": \"Hash\"}]}]";

		var tree = AvroCorpus.Tree(
			Source,
			"3:78: warning: The name 'Hash' stands for 'shop.Hash' here, which is not defined. The type 'Hash', which has no namespace, is taken, as Avro's Java reader takes it.");

		AvroCorpus.Rows(tree, "shop.Order").Should().Equal(["hash type Hash preview 4 bytes refers to Hash"]);
	}

	private static string Record(string fields) => "avro\n{\"type\": \"record\", \"name\": \"Order\", \"namespace\": \"shop\", \"fields\": [\n" + fields + "]}";
}
