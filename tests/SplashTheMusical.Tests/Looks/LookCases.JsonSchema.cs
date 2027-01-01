namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A schema whose top level has a row for a pattern, a condition with what it asks, an enum, a <c>$ref</c> and the
	/// definitions, and a field with a constraint and each badge, so a look colours each part of a level.
	/// </summary>
	public const string JsonSchema =
		"jsonschema\ntitle: Order\nrequired: [number]\nproperties:\n  number: { type: integer, minimum: 1, readOnly: true }\n"
		+ "  state: { enum: [open, sent, null], description: Where the order is }\n  buyer: { $ref: '#/$defs/Person' }\n"
		+ "  note: { type: [string, 'null'], maxLength: 200, deprecated: true }\npatternProperties:\n  ^x-: true\n"
		+ "if: { properties: { state: { const: sent } } }\nthen: { required: [buyer] }\n$defs:\n  Person: { type: object }\n";

	static partial void AddJsonSchema(List<(string Name, string Source)> cases) => cases.Add(("jsonschema", JsonSchema));
}
