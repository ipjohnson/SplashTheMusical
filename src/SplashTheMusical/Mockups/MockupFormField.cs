using SplashTheMusical.Schemas;

namespace SplashTheMusical.Mockups;

/// <summary>How a form asks for a value of a schema.</summary>
internal enum MockupFormKind
{
	Text,
	LongText,
	Number,
	Check,
	Select,

	/// <summary>The fields of an object.</summary>
	Group,

	/// <summary>One item and a button that adds more.</summary>
	List,

	/// <summary>A select of the schemas a value may have, and the fields of one of them.</summary>
	Choice,

	/// <summary>A button, for a schema that is not in the document.</summary>
	Button,
}

/// <summary>
/// What a form needs to know of one value: the schemas that describe it, which are its own, those a <c>$ref</c> leads to
/// and the members of <c>allOf</c>, read as one. A <c>oneOf</c> or an <c>anyOf</c> of one schema and <c>null</c> is that
/// schema.
/// </summary>
internal sealed class MockupFormField
{
	/// <summary>A text whose <c>minLength</c> or <c>maxLength</c> is over this is written in a textarea.</summary>
	private const double LongText = 120;

	/// <summary>The schemas, the value's own first, so a keyword beside a <c>$ref</c> is read before the one it refers to.</summary>
	private readonly List<MermaidValue> _layers = [];

	private readonly List<string> _types = [];

	private string? _external;

	private MockupFormField()
	{
	}

	/// <summary>The fields of an object, with the schemas that describe each, in the order of the document.</summary>
	public List<(string Name, List<MermaidValue> Schemas)> Fields { get; } = [];

	/// <summary>The names <c>required</c> lists, in the order of the document.</summary>
	public List<string> Required { get; } = [];

	/// <summary>The lists of <c>oneOf</c> and <c>anyOf</c> whose schemas describe a value.</summary>
	public List<List<MermaidValue>> Choices { get; } = [];

	/// <summary>The title that the value's own schema gives it. The title of a schema it refers to names every value of that schema, so it is no label.</summary>
	public string? Title { get; private init; }

	/// <summary>The name the first <c>$ref</c> has for its schema, or <c>null</c>.</summary>
	public string? SchemaName { get; private set; }

	/// <summary>The schema that describes the value once each <c>$ref</c> is followed, which a cycle comes back to.</summary>
	public MermaidValue? Target { get; private set; }

	/// <summary>Whether the schema is <c>false</c>, which no value meets.</summary>
	public bool IsNever { get; private set; }

	public MockupFormKind Kind { get; private set; }

	/// <summary>The choices of a <see cref="MockupFormKind.Select"/>, each with the value it stands for.</summary>
	public List<(string Value, string Text)> Options { get; private set; } = [];

	public bool IsReadOnly => Get("readOnly") is { Kind: MermaidValueKind.Boolean, Boolean: true };

	public MermaidValue? Constant => Get("const");

	/// <summary>The value's <c>description</c>, its own before that of a schema it refers to.</summary>
	public string? Description => MockupFormTexts.Paragraph(SchemaValues.Text(Get("description")));

	public MermaidValue? Default => Get("default");

	/// <summary>The first of <c>examples</c>, or OpenAPI's <c>example</c>.</summary>
	public MermaidValue? Example =>
		Get("examples") is { Kind: MermaidValueKind.Sequence } examples && examples.Items.Count > 0 ? examples.Items[0] : Get("example");

	/// <summary>The schemas of an array's first items.</summary>
	public IReadOnlyList<MermaidValue> Places { get; private set; } = [];

	/// <summary>The schema of an array's other items, or <c>null</c> when any item is valid.</summary>
	public MermaidValue? Items { get; private set; }

	/// <summary>Whether the schemas say nothing of the value, or no more than that it is an object.</summary>
	public bool IsSilent =>
		Kind is MockupFormKind.Text or MockupFormKind.LongText && Constant is null && (_types.Count == 0 || _types[0] == "object")
		&& Get("format") is null && Get("pattern") is null && Get("minLength") is null && Get("maxLength") is null;

	/// <summary>The one type the value has, or <c>null</c>.</summary>
	public string? Type => _types.Count == 1 ? _types[0] : null;

	/// <summary>The field that OpenAPI's <c>discriminator</c> names, which tells the schemas of a choice apart.</summary>
	public string? Discriminator => SchemaValues.Text(SchemaValues.Get(Get("discriminator"), "propertyName"));

	/// <summary>The <c>type</c> of the input a <see cref="MockupFormKind.Text"/> is written in, or <c>null</c> for text.</summary>
	public string? InputType => SchemaValues.Text(Get("format")) switch
	{
		"email" or "idn-email" => "email",
		"date" => "date",
		"password" => "password",
		"uri" or "uri-reference" or "iri" or "iri-reference" or "url" => "url",
		"phone" or "tel" => "tel",
		_ => null,
	};

	/// <summary>The value's schemas as one, where <paramref name="schemas"/> are its own. None say that any value is valid.</summary>
	public static MockupFormField Read(IReadOnlyList<MermaidValue> schemas, SchemaReferences references, SchemaNames names)
	{
		string? title = null;
		foreach (var schema in schemas)
		{
			title ??= SchemaValues.FirstLine(SchemaValues.Get(schema, "title"));
		}

		var field = new MockupFormField { Title = title };
		foreach (var schema in schemas)
		{
			field.Collect(schema, field.Target is null, references, names);
		}

		field.Kind = field.KindOf();
		return field;
	}

	/// <param name="direct">Whether the schema is all that describes the value, so it is the <see cref="Target"/> so far.</param>
	private void Collect(MermaidValue schema, bool direct, SchemaReferences references, SchemaNames names)
	{
		if (schema.Kind == MermaidValueKind.Boolean)
		{
			IsNever |= !schema.Boolean;
			return;
		}

		if (schema.Kind != MermaidValueKind.Mapping || IsCollected(schema))
		{
			return;
		}

		if (direct)
		{
			Target = schema;
		}

		_layers.Add(schema);
		if (_types.Count == 0)
		{
			_types.AddRange(SchemaKeywords.Types(schema));
			if (_types.Count == 0 && SchemaKeywords.IsArray(schema))
			{
				_types.Add("array");
			}
		}

		if (Places.Count == 0 && Items is null)
		{
			Places = SchemaKeywords.Prefix(schema);
			Items = SchemaKeywords.Rest(schema);
		}

		foreach (var name in SchemaKeywords.Names(schema["required"]))
		{
			if (!Required.Contains(name))
			{
				Required.Add(name);
			}
		}

		if (SchemaReferences.RefOf(schema) is { } reference)
		{
			SchemaName ??= names.NameOf(reference);
			if (references.Resolve(reference) is { } target)
			{
				Collect(target, direct, references, names);
			}
			else
			{
				_external = reference;
			}
		}

		// The fields of a schema that extends others follow theirs.
		if (schema["allOf"] is { Kind: MermaidValueKind.Sequence } members)
		{
			foreach (var member in members.Items)
			{
				Collect(member, direct && members.Items.Count == 1 && schema["properties"] is null, references, names);
			}
		}

		foreach (var keyword in new[] { "oneOf", "anyOf" })
		{
			if (schema[keyword] is not { Kind: MermaidValueKind.Sequence } list)
			{
				continue;
			}

			var choices = new List<MermaidValue>(list.Items.Count);
			var describes = false;
			foreach (var choice in list.Items)
			{
				if (!IsNull(choice))
				{
					choices.Add(choice);
					describes |= Describes(choice);
				}
			}

			if (choices.Count == 1)
			{
				Collect(choices[0], direct && schema["properties"] is null, references, names);
			}
			else if (describes)
			{
				Choices.Add(choices);
			}
		}

		if (schema["properties"] is { Kind: MermaidValueKind.Mapping } properties)
		{
			foreach (var (name, property) in properties.Entries)
			{
				var index = Fields.FindIndex(f => f.Name == name);
				if (index < 0)
				{
					Fields.Add((name, [property]));
				}
				else
				{
					Fields[index].Schemas.Insert(0, property);
				}
			}
		}
	}

	/// <summary>Whether the value has <paramref name="schema"/> already, which a <c>$ref</c> may come back to.</summary>
	private bool IsCollected(MermaidValue schema)
	{
		foreach (var layer in _layers)
		{
			if (ReferenceEquals(layer, schema))
			{
				return true;
			}
		}

		return false;
	}

	private static bool IsNull(MermaidValue schema) =>
		SchemaValues.Get(schema, "type") is { } type
			? (type.Kind == MermaidValueKind.Null || SchemaValues.Text(type) == "null")
			: SchemaValues.Get(schema, "const") is { Kind: MermaidValueKind.Null };

	/// <summary>Whether a member of <c>oneOf</c> says what the value is, and not only which of its fields it has.</summary>
	private static bool Describes(MermaidValue schema)
	{
		foreach (var keyword in new[] { "$ref", "type", "properties", "enum", "const", "items", "allOf", "oneOf", "anyOf", "format" })
		{
			if (SchemaValues.Get(schema, keyword) is not null)
			{
				return true;
			}
		}

		return false;
	}

	private MockupFormKind KindOf()
	{
		Options = OptionsOf();
		if (Options.Count > 0)
		{
			return MockupFormKind.Select;
		}

		if (Constant is { } constant)
		{
			return constant.Kind == MermaidValueKind.Boolean ? MockupFormKind.Check : MockupFormKind.Text;
		}

		if (Fields.Count > 0)
		{
			return MockupFormKind.Group;
		}

		if (_types.Contains("array") && !_types.Contains("string"))
		{
			return MockupFormKind.List;
		}

		if (Choices.Count > 0)
		{
			return MockupFormKind.Choice;
		}

		if (_types.Count == 0)
		{
			return _external is not null ? MockupFormKind.Button : Required.Count > 0 ? MockupFormKind.Group : IsLong() ? MockupFormKind.LongText : MockupFormKind.Text;
		}

		if (_types.TrueForAll(t => t is "number" or "integer"))
		{
			return MockupFormKind.Number;
		}

		return Type switch
		{
			"boolean" => MockupFormKind.Check,
			"object" => Required.Count > 0 ? MockupFormKind.Group : MockupFormKind.LongText,
			_ => IsLong() ? MockupFormKind.LongText : MockupFormKind.Text,
		};
	}

	private bool IsLong() =>
		Get("format") is null && Get("pattern") is null
		&& (Get("maxLength") is { Kind: MermaidValueKind.Number, Number: > LongText } || Get("minLength") is { Kind: MermaidValueKind.Number, Number: > LongText });

	/// <summary>The values of <c>enum</c>, or those of a <c>oneOf</c> of constants, which may give each a title.</summary>
	private List<(string Value, string Text)> OptionsOf()
	{
		var options = new List<(string Value, string Text)>();
		if (Get("enum") is { Kind: MermaidValueKind.Sequence } values)
		{
			foreach (var text in SchemaKeywords.Names(values))
			{
				options.Add((text, text));
			}

			return options;
		}

		if (Choices.Count == 0)
		{
			return options;
		}

		foreach (var choice in Choices[0])
		{
			if (SchemaValues.Text(SchemaValues.Get(choice, "const")) is not { } value)
			{
				return [];
			}

			options.Add((value, SchemaValues.FirstLine(SchemaValues.Get(choice, "title")) ?? value));
		}

		return options;
	}

	private MermaidValue? Get(string keyword)
	{
		foreach (var layer in _layers)
		{
			if (layer[keyword] is { } value)
			{
				return value;
			}
		}

		return null;
	}
}
