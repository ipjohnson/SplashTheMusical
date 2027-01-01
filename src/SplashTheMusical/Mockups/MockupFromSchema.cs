using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Levels;
using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Writes the form of a JSON Schema, or of a body or schema of an OpenAPI spec, as a mockup, for
/// <see cref="Mockup.FromSchema"/>. It reads the text with the reader of the type <c>jsonschema</c> or <c>openapi</c>,
/// finds the schema a focus names on that type's levels, makes an element for each of its values from what
/// <see cref="MockupFormField"/> says of it, and writes the document with <see cref="MockupWriter"/>. docs/mockup.md's
/// From a schema gives the form.
/// </summary>
internal sealed class MockupFromSchema
{
	/// <summary>The canvas's width when a call gives none, which is a comfortable width for one column of fields.</summary>
	public const double DefaultCanvasWidth = 480;

	/// <summary>The most fieldsets around a field. A group below that is a button.</summary>
	private const int MaxNesting = 3;

	private const double TextSize = 14;
	private const double SmallSize = 12;
	private const double HeadingSize = 22;

	/// <summary>The form's padding on each side, which the style block gives it.</summary>
	private const double Padding = 24;

	/// <summary>The padding and the border of a <c>.panel</c>, on both sides together.</summary>
	private const double PanelFrame = 26;

	/// <summary>The padding of a legend, on both sides together.</summary>
	private const double LegendFrame = 4;

	/// <summary>The padding and the border of an input or a textarea, and of a select with its chevron, on both sides together.</summary>
	private const double FieldFrame = 18;
	private const double SelectFrame = 38;

	/// <summary>The padding and the border of a button, on both sides together.</summary>
	private const double ButtonFrame = 26;

	/// <summary>The gap of a <c>.row</c>, and a check box with that gap after it.</summary>
	private const double RowGap = 8;
	private const double CheckRoom = 24;

	/// <summary>The lines a textarea of the presets shows.</summary>
	private const int LongLines = 3;

	/// <summary>A text measured here and laid out again may differ by a rounding, so each box is taken this much narrower.</summary>
	private const double Rounding = 1;

	/// <summary>The schema the form is of.</summary>
	private readonly MermaidValue _schema;

	/// <summary>What the form is called when its schema has no title, or <c>null</c>.</summary>
	private readonly string? _name;

	/// <summary>The focus that named the schema, or <c>null</c> for the root of a JSON Schema.</summary>
	private readonly string? _focus;

	private readonly SchemaReferences _references;
	private readonly SchemaNames _names;
	private readonly ResourceLimits _limits;
	private readonly Checkpoint _checkpoint;

	/// <summary>The schemas whose fields are around the one being written, which a cycle comes back to.</summary>
	private readonly List<MermaidValue> _open = [];

	/// <summary>The tags of the controls the form has, which the style block gives one width.</summary>
	private readonly List<string> _controls = [];

	private bool _hasFields;
	private bool _hasGroups;
	private int _elements;

	private MockupFromSchema(MermaidValue schema, string? name, string? focus, SchemaReferences references, SchemaNames names, DiagramParseContext context)
	{
		_schema = schema;
		_name = name;
		_focus = focus;
		_references = references;
		_names = names;
		_limits = context.Limits;
		_checkpoint = context.Checkpoint;
	}

	/// <summary>
	/// The mockup of the form of <paramref name="text"/>, or of the schema in it that <paramref name="focus"/> names, or
	/// <c>null</c> with an error in <paramref name="diagnostics"/> when it is no schema or describes no value.
	/// </summary>
	public static string? Convert(string text, string? focus, double canvasWidth, ICollection<MermaidDiagnostic> diagnostics, ResourceLimits limits)
	{
		var found = new List<MermaidDiagnostic>();
		try
		{
			var checkpoint = Checkpoint.Start(limits, CancellationToken.None);
			var start = BodyStart(text);
			var isSpec = DocumentKey.IsFirst(text.AsSpan(start), OpenApiDocument.Type, allowMarker: true);
			var context = new DiagramParseContext(isSpec ? OpenApiDocument.Type : JsonSchemaDocument.Type, start, limits, found, checkpoint);
			var named = string.IsNullOrWhiteSpace(focus) ? null : focus;
			if ((isSpec ? OfSpec(text, named, context) : OfSchema(text, named, context)) is not { } form
				|| form.Form(canvasWidth, context) is not { } element)
			{
				return null;
			}

			var output = new StringBuilder();
			MockupWriter.Write(new MockupDocument { Body = [element], CanvasWidth = canvasWidth, StyleText = form.Style() }, output);
			return output.ToString();
		}
		finally
		{
			foreach (var diagnostic in found)
			{
				diagnostics.Add(diagnostic);
			}
		}
	}

	/// <summary>Where the schema starts, or its keyword line: after the front matter and the blank lines under it.</summary>
	private static int BodyStart(string text)
	{
		var start = PreambleParser.FrontMatterLength(text);
		var keyword = start;
		while (keyword < text.Length && char.IsWhiteSpace(text[keyword]))
		{
			keyword++;
		}

		return JsonSchemaDocument.StartsWithType(text.AsSpan(keyword)) ? keyword : start;
	}

	/// <summary>The form of a JSON Schema's root or of the schema <paramref name="focus"/> names, or <c>null</c> with an error.</summary>
	private static MockupFromSchema? OfSchema(string text, string? focus, DiagramParseContext context)
	{
		if (JsonSchemaReader.Read(text, context) is not { } document)
		{
			return null;
		}

		var schema = document.Schema;
		if (focus is null)
		{
			return new MockupFromSchema(schema.Root, NameOf(schema.Title), null, schema.References, schema.Names, context);
		}

		if (TrailOf(JsonSchemaLevels.Build(schema), focus, context) is not { } trail)
		{
			return null;
		}

		if (trail.Level.Schema is not { } found)
		{
			AddError(context, $"The focus '{focus}' names no schema. It stops at {trail.Level.CrumbText}, which has no schema of its own.");
			return null;
		}

		return new MockupFromSchema(found, NameOf(trail.Level.CrumbText), focus, schema.References, schema.Names, context);
	}

	/// <summary>The form of the body or the schema of an OpenAPI spec that <paramref name="focus"/> names, or <c>null</c> with an error.</summary>
	private static MockupFromSchema? OfSpec(string text, string? focus, DiagramParseContext context)
	{
		if (OpenApiReader.Read(text, context) is not { } document
			|| TrailOf(OpenApiLevels.Build(document), focus, context) is not { } trail)
		{
			return null;
		}

		var spec = new OpenApiSpec(document.Root);
		if (trail.Level.Schema is { } found)
		{
			return new MockupFromSchema(found, NameOf(OpenApiLevels.NameOf(trail)), focus, spec.References, spec.Names, context);
		}

		var message = new StringBuilder(focus is null
			? "An OpenAPI spec holds many schemas, so its form needs a focus that names a body or a schema."
			: $"The focus '{focus}' names no body and no schema. It stops at {trail.Level.CrumbText}, which has no schema of its own.");
		var any = false;
		foreach (var body in OpenApiLevels.Bodies(trail))
		{
			context.Checkpoint.Check();
			if (!MockupFormField.Read([body.Level.Schema!], spec.References, spec.Names).IsSilent)
			{
				message.Append(any ? "" : " The bodies with a form are:").Append("\n  '").Append(body.Focus()).Append('\'');
				any = true;
			}
		}

		if (focus is null && !any)
		{
			message.Append(" It has no body with a form.");
		}

		AddError(context, message.ToString());
		return null;
	}

	/// <summary>The trail of <paramref name="focus"/>, or <c>null</c> with an error that says where it stops.</summary>
	private static LevelTrail? TrailOf(LevelTree tree, string? focus, DiagramParseContext context)
	{
		var trail = LevelTrail.TryResolve(tree, focus, out var why);
		if (trail is null)
		{
			AddError(context, $"The focus '{focus}' names no schema. {why}");
		}

		return trail;
	}

	/// <summary>Adds an error about the focus, which has no place in the text.</summary>
	private static void AddError(DiagramParseContext context, string message) =>
		context.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, 0, 0));

	/// <summary>A schema's name in words, or a summary as it is written. A schema without a name has none.</summary>
	private static string? NameOf(string? name) =>
		name is null || name == ResolvedSchema.Untitled || name.StartsWith('#') ? null : name.Contains(' ') ? name : MockupFormTexts.Words(name);

	private MockupElement? Form(double canvasWidth, DiagramParseContext context)
	{
		var root = Read([_schema]);
		var form = Element("form");
		var width = canvasWidth - (2 * Padding);
		var heading = root.Title
			?? (_focus is null ? null : SchemaValues.FirstLine(SchemaValues.Get(root.Target, "title")) ?? SchemaWords(root))
			?? _name;
		AddHeading(form.Children, heading, root.Description, width);
		if (root.IsSilent || root.Kind == MockupFormKind.Button)
		{
			if (_focus is not null)
			{
				AddError(context, $"The schema at '{_focus}' describes no value, so it has no form.");
				return null;
			}

			if (!AddDefinitions(form.Children, width))
			{
				context.AddError("The root of the schema describes no value, so it has no form. Give it properties, or a $ref to a schema of this document.", 1, 1);
				return null;
			}

			context.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, "The root of the schema describes no value, so the form holds each of its named schemas. Give the root a $ref to one of them for the form of that one alone.", 1, 1));
		}
		else
		{
			var given = new Given(null, null).Or(root);
			if (root.Target is { } target)
			{
				_open.Add(target);
			}

			if (root.Kind is MockupFormKind.Group or MockupFormKind.List or MockupFormKind.Choice)
			{
				AddContents(form.Children, root, given, 0, width);
			}
			else
			{
				AddField(form.Children, root, heading is null ? "Value" : null, false, given, 0, width);
			}
		}

		Add(form.Children, "button", "primary").Text = "Submit";
		return form;
	}

	private void AddHeading(List<MockupElement> into, string? title, string? description, double width)
	{
		if (title is null && description is null)
		{
			return;
		}

		var header = Add(into, "header");
		if (title is not null)
		{
			Add(header.Children, "h2").Text = Shown(title, HeadingSize, width, bold: true);
		}

		if (description is not null)
		{
			Add(header.Children, "p", "muted").Text = Shown(description, TextSize, width);
		}
	}

	/// <summary>Adds each named schema of a root that describes nothing itself, and returns whether it has any.</summary>
	private bool AddDefinitions(List<MockupElement> into, double width)
	{
		var any = false;
		foreach (var place in ResolvedSchema.Places)
		{
			foreach (var (key, _, schema) in _names.In("#/" + place))
			{
				var field = Read([schema]);
				AddField(into, field, field.Title ?? MockupFormTexts.Words(key), false, default, 0, width);
				any = true;
			}
		}

		return any;
	}

	private MockupFormField Read(IReadOnlyList<MermaidValue> schemas)
	{
		_checkpoint.Check();
		return MockupFormField.Read(schemas, _references, _names);
	}

	/// <summary>
	/// Adds a field: its label, its control and its help text, or the fieldset of a group. <paramref name="given"/> is
	/// what the values around it give this one, and <paramref name="nesting"/> the number of fieldsets around it.
	/// </summary>
	private void AddField(List<MockupElement> into, MockupFormField field, string? label, bool required, Given given, int nesting, double width)
	{
		given = given.Or(field);
		switch (field.Kind)
		{
			case MockupFormKind.List:
				AddList(into, field, label, required, given, nesting, width);
				return;
			case MockupFormKind.Group:
				if (Opens(field, nesting))
				{
					AddGroup(into, field, label, required, given, nesting, width);
					return;
				}

				break;
			case MockupFormKind.Choice:
				var choice = ChoiceOf(field.Choices[0], field, given);
				if (IsControl(choice.Chosen.Kind))
				{
					AddChoiceOfControls(into, field, choice, label, required, given, width);
					return;
				}

				if (Opens(field, nesting))
				{
					AddGroup(into, field, label, required, given, nesting, width);
					return;
				}

				break;
			case MockupFormKind.Check:
				AddCheck(into, field, label, required, given, width);
				return;
			case MockupFormKind.Button:
				break;
			default:
				var box = AddBox(into, label, required, width);
				AddControl(box, field, given, width);
				AddHelp(box, field, width);
				return;
		}

		// The schema is out of the document, is around the field already or is nested too deep.
		var closed = AddBox(into, label, required, width);
		AddOpener(closed, field, label, width);
		AddHelp(closed, field, width);
	}

	private static bool IsControl(MockupFormKind kind) =>
		kind is MockupFormKind.Text or MockupFormKind.LongText or MockupFormKind.Number or MockupFormKind.Check or MockupFormKind.Select;

	/// <summary>Whether a fieldset holds the fields of a schema: it is in no fieldset of the same schema, and in fewer than <see cref="MaxNesting"/>.</summary>
	private bool Opens(MockupFormField field, int nesting) => nesting < MaxNesting && !IsOpen(field);

	private bool IsOpen(MockupFormField field)
	{
		foreach (var schema in _open)
		{
			if (ReferenceEquals(schema, field.Target))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The <c>.field</c> of a label, its control and its help text.</summary>
	private List<MockupElement> AddBox(List<MockupElement> into, string? label, bool required, double width)
	{
		_hasFields = true;
		var box = Add(into, "div", "field").Children;
		if (label is not null)
		{
			AddLabel(box, "label", label, required, width);
		}

		return box;
	}

	private void AddLabel(List<MockupElement> into, string tag, string text, bool required, double width)
	{
		var label = Add(into, tag);
		var shown = Shown(text, TextSize, width);
		if (!required)
		{
			label.Text = shown;
			return;
		}

		var mark = Element("span", "fail");
		mark.Text = "*";
		label.Runs = [new MockupRun(shown, null), new MockupRun(null, mark)];
	}

	private void AddHelp(List<MockupElement> into, MockupFormField field, double width)
	{
		if (field.Description is { } description)
		{
			Add(into, "small", "muted").Text = Shown(description, SmallSize, width);
		}
	}

	/// <summary>A button that stands for the schema of <paramref name="field"/> and names it.</summary>
	private void AddOpener(List<MockupElement> into, MockupFormField field, string? label, double width) =>
		AddButton(Add(into, "div", "row").Children, "Add " + NameOf(field, label), width);

	private double AddButton(List<MockupElement> into, string text, double width)
	{
		var shown = MockupFormTexts.Fit(text, TextSize, width - ButtonFrame - Rounding, 1);
		Add(into, "button").Text = MockupFromHtml.Escape(shown);
		return MockupFormTexts.Width(shown, TextSize) + ButtonFrame;
	}

	/// <summary>What a button calls a schema: its title, the name a <c>$ref</c> has for it, the label of its field, or <c>item</c>.</summary>
	private static string NameOf(MockupFormField field, string? label)
	{
		if (label is null && field.Title is { } title)
		{
			return title;
		}

		return SchemaWords(field) is { } name ? MockupFormTexts.Continued(name) : label is not null ? MockupFormTexts.Continued(label) : "item";
	}

	/// <summary>The name of the schema that a field refers to in words, or <c>null</c> when it has none but its place.</summary>
	private static string? SchemaWords(MockupFormField field)
	{
		if (field.SchemaName is not { } name || name == ResolvedSchema.Untitled)
		{
			return null;
		}

		if (name[0] != '#')
		{
			return MockupFormTexts.Words(name);
		}

		foreach (var place in ResolvedSchema.Places)
		{
			if (name.StartsWith($"#/{place}/", StringComparison.Ordinal))
			{
				return MockupFormTexts.Words(name.Substring(name.LastIndexOf('/') + 1));
			}
		}

		return null;
	}

	private void AddCheck(List<MockupElement> into, MockupFormField field, string? label, bool required, Given given, double width)
	{
		var box = AddBox(into, null, false, width);
		var row = Add(box, "div", "row").Children;
		AddControl(row, field, given, width);
		if (label is not null)
		{
			AddLabel(row, "label", label, required, width - CheckRoom);
		}

		AddHelp(box, field, width);
	}

	/// <summary>Adds the control of a value, which shows the value that <paramref name="given"/> has and no other.</summary>
	private MockupElement AddControl(List<MockupElement> into, MockupFormField field, Given given, double width)
	{
		var value = SchemaValues.Text(field.Constant ?? given.Value);
		switch (field.Kind)
		{
			case MockupFormKind.Check:
				var check = Add(into, "input");
				check.Type = "checkbox";
				check.Checked = SchemaValues.Text(given.Value) == "true";
				return check;
			case MockupFormKind.Select:
				return AddSelect(into, field.Options, field.Options.FindIndex(o => o.Value == value), width);
			default:
				break;
		}

		var number = field.Kind == MockupFormKind.Number;
		var type = number ? "number" : field.InputType;
		var room = width - FieldFrame - Rounding;
		var isLong = field.Kind == MockupFormKind.LongText || (type is null && value is not null && MockupFormTexts.Width(value, TextSize) > room);
		var tag = isLong ? "textarea" : "input";
		var control = Add(into, tag);
		control.Type = type;
		Uses(tag);
		if (!string.IsNullOrWhiteSpace(value))
		{
			var fitted = type == "password" ? MockupFormTexts.FitDots(value, TextSize, room) : MockupFormTexts.Fit(value, TextSize, room, isLong ? LongLines : 1);
			var shown = MockupFromHtml.Escape(fitted);

			// The value auto is one STM makes up. The space at the end keeps the word, and is not drawn.
			control.Value = shown == MockupParser.Auto ? shown + " " : shown;
		}

		return control;
	}

	/// <summary>Adds a select that shows the option at <paramref name="selected"/>, or an empty one before the others for -1.</summary>
	private MockupElement AddSelect(List<MockupElement> into, List<(string Value, string Text)> options, int selected, double width)
	{
		var select = Add(into, "select");
		Uses("select");
		if (selected < 0)
		{
			Add(select.Children, "option").Text = "";
		}

		for (var i = 0; i < options.Count; i++)
		{
			var option = Add(select.Children, "option");
			option.Text = MockupFromHtml.Escape(MockupFormTexts.Fit(options[i].Text, TextSize, width - SelectFrame - Rounding, 1));
			option.Selected = i == selected && i > 0;
		}

		return select;
	}

	private void Uses(string control)
	{
		if (!_controls.Contains(control))
		{
			_controls.Add(control);
		}
	}

	/// <summary>Adds the fieldset of a schema, with its label as the legend.</summary>
	private void AddGroup(List<MockupElement> into, MockupFormField field, string? label, bool required, Given given, int nesting, double width)
	{
		_hasGroups = true;
		var group = Add(into, "fieldset", "panel").Children;
		var inner = width - PanelFrame;
		if (label is not null)
		{
			AddLabel(group, "legend", label, required, inner - LegendFrame);
		}

		AddHelp(group, field, inner);
		if (field.Target is { } target)
		{
			_open.Add(target);
		}

		AddContents(group, field, given, nesting + 1, inner);
		if (field.Target is not null)
		{
			_open.RemoveAt(_open.Count - 1);
		}
	}

	/// <summary>Adds what a fieldset or the form itself holds for a schema.</summary>
	private void AddContents(List<MockupElement> into, MockupFormField field, Given given, int nesting, double width)
	{
		if (field.Kind == MockupFormKind.List)
		{
			AddItems(into, field, given, nesting, width);
		}
		else
		{
			AddFields(into, field, isChosen: false, null, [], [], given, nesting, width);
		}
	}

	/// <summary>
	/// Adds the fields of an object, and for each of its choices a select of the schemas with the fields of the chosen
	/// one. When <paramref name="isChosen"/> holds, the object is the one a select shows: the field
	/// <paramref name="discriminator"/> or one of a single value is not repeated, because the select stands for it. The
	/// object around it has the fields <paramref name="known"/>, which are not repeated either and to which this adds its
	/// own, and requires those of <paramref name="demanded"/>.
	/// </summary>
	private void AddFields(List<MockupElement> into, MockupFormField field, bool isChosen, string? discriminator, HashSet<string> known, HashSet<string> demanded, Given given, int nesting, double width)
	{
		var choices = new List<Choice>(field.Choices.Count);
		var required = new HashSet<string>(demanded, StringComparer.Ordinal);
		required.UnionWith(field.Required);
		var selects = new HashSet<string>(StringComparer.Ordinal);
		foreach (var schemas in field.Choices)
		{
			var choice = ChoiceOf(schemas, field, given);
			choices.Add(choice);
			required.UnionWith(choice.Chosen.Required);
			if (choice.Discriminator is { } name)
			{
				selects.Add(name);
			}
		}

		foreach (var (name, schemas) in field.Fields)
		{
			if (!known.Add(name) || name == discriminator || selects.Contains(name))
			{
				continue;
			}

			var member = Read(schemas);
			if (!member.IsNever && !member.IsReadOnly && !(isChosen && member.Constant is not null))
			{
				AddField(into, member, member.Title ?? MockupFormTexts.Words(name), required.Contains(name), given.Of(name), nesting, width);
			}
		}

		foreach (var choice in choices)
		{
			AddChoice(into, choice, known, required, given, nesting, width);
			foreach (var (name, _) in choice.Chosen.Fields)
			{
				known.Add(name);
			}
		}

		// A schema may require a field that it does not describe, which may have any value.
		foreach (var name in field.Required)
		{
			if (known.Add(name) && name != discriminator && !selects.Contains(name))
			{
				AddField(into, Read([]), MockupFormTexts.Words(name), true, given.Of(name), nesting, width);
			}
		}
	}

	/// <summary>Adds the select of a choice, and what the chosen schema asks for under it.</summary>
	private void AddChoice(List<MockupElement> into, Choice choice, HashSet<string> known, HashSet<string> required, Given given, int nesting, double width)
	{
		var chosen = choice.Chosen;
		var field = choice.Field;
		var box = choice.Discriminator is { } name
			? AddBox(into, field?.Title ?? MockupFormTexts.Words(name), required.Contains(name), width)
			: AddBox(into, "Type", false, width);
		AddSelect(box, choice.Options, choice.Index, width);
		AddHelp(box, field?.Description is null ? chosen : field, width);
		if (chosen.IsNever)
		{
			return;
		}

		given = given.Or(chosen);
		if (chosen.Kind is not (MockupFormKind.Group or MockupFormKind.Choice))
		{
			if (!chosen.IsSilent)
			{
				AddField(into, chosen, choice.Options[choice.Index].Text, false, given, nesting, width);
			}

			return;
		}

		if (IsOpen(chosen))
		{
			AddOpener(box, chosen, choice.Options[choice.Index].Text, width);
			return;
		}

		_open.Add(chosen.Target!);
		AddFields(into, chosen, isChosen: true, choice.Discriminator, known, required, given, nesting, width);
		_open.RemoveAt(_open.Count - 1);
	}

	/// <summary>Adds the field of a value that is one of several plain ones: a select of them over the control of the chosen one.</summary>
	private void AddChoiceOfControls(List<MockupElement> into, MockupFormField field, Choice choice, string? label, bool required, Given given, double width)
	{
		var box = AddBox(into, label, required, width);
		AddSelect(box, choice.Options, choice.Index, width);
		AddControl(box, choice.Chosen, given.Or(choice.Chosen), width);
		AddHelp(box, field.Description is null ? choice.Chosen : field, width);
	}

	/// <summary>
	/// The names of the schemas of a choice of <paramref name="around"/>, and the one that <paramref name="given"/> or the
	/// discriminator's own field in <paramref name="around"/> gives the value of, or else the first.
	/// </summary>
	private Choice ChoiceOf(List<MermaidValue> schemas, MockupFormField around, Given given)
	{
		var discriminator = around.Discriminator;
		var fields = new List<MockupFormField>(schemas.Count);
		foreach (var schema in schemas)
		{
			fields.Add(Read([schema]));
		}

		if (discriminator is null)
		{
			foreach (var (name, _) in fields[0].Fields)
			{
				if (fields.TrueForAll(f => ConstantOf(f, name) is not null))
				{
					discriminator = name;
					break;
				}
			}
		}

		var options = new List<(string Value, string Text)>(fields.Count);
		var index = 0;
		var described = new List<MermaidValue>();
		string? value = null;
		if (discriminator is not null)
		{
			described.AddRange(SchemasOf(around, discriminator));
			value = SchemaValues.Text(given.Of(discriminator).Or(Read(described)).Value);
		}

		for (var i = 0; i < fields.Count; i++)
		{
			var field = fields[i];
			var constant = discriminator is null ? null : ConstantOf(field, discriminator);
			var text = field.Title ?? SchemaWords(field) ?? constant
				?? (field.Kind is MockupFormKind.Number ? "Number" : field.Type is "string" ? "Text" : field.Type is { } type ? MockupFormTexts.Words(type) : $"Option {JsNumber.ToString(i + 1)}");
			options.Add((text, text));
			if (index == 0 && value is not null && value == constant)
			{
				index = i;
			}
		}

		if (discriminator is null)
		{
			return new Choice(fields[index], index, options, null, null);
		}

		described.AddRange(SchemasOf(fields[index], discriminator));
		return new Choice(fields[index], index, options, discriminator, Read(described));
	}

	/// <summary>The schemas that describe the field <paramref name="name"/> of an object, or none.</summary>
	private static List<MermaidValue> SchemasOf(MockupFormField field, string name)
	{
		var index = field.Fields.FindIndex(f => f.Name == name);
		return index < 0 ? [] : field.Fields[index].Schemas;
	}

	/// <summary>The one value a schema gives its field <paramref name="name"/>, or <c>null</c>.</summary>
	private string? ConstantOf(MockupFormField field, string name) => SchemaValues.Text(Read(SchemasOf(field, name)).Constant);

	/// <summary>
	/// Adds an array: one item with a button that adds another. An item of one control stands beside the button, and the
	/// fields of another item are in the array's fieldset. An item that its form would hold again, or that is nested too
	/// deep, is the button alone.
	/// </summary>
	private void AddList(List<MockupElement> into, MockupFormField field, string? label, bool required, Given given, int nesting, double width)
	{
		var item = Read(field.Items is { } items ? [items] : []);
		var isPlain = field.Places.Count == 0;
		if (isPlain && IsControl(item.Kind))
		{
			var box = AddBox(into, label, required, width);
			AddItemControl(box, item, given.First, width);
			AddHelp(box, field, width);
			return;
		}

		var opens = field.Places.Count > 0 || (item.Kind != MockupFormKind.Button && !IsOpen(item));
		if (opens && Opens(field, nesting))
		{
			AddGroup(into, field, label, required, given, nesting, width);
			return;
		}

		var closed = AddBox(into, label, required, width);
		AddOpener(closed, item, null, width);
		AddHelp(closed, field, width);
	}

	private void AddItemControl(List<MockupElement> box, MockupFormField item, Given given, double width)
	{
		var row = Add(box, "div", "row").Children;
		var button = MockupFormTexts.Width("Add", TextSize) + ButtonFrame;
		var control = AddControl(row, item, given.Or(item), width - button - RowGap);
		if (item.Kind != MockupFormKind.Check)
		{
			control.Classes.Add("grow");
		}

		AddButton(row, "Add", width);
	}

	/// <summary>Adds what the fieldset of an array holds: a field for each of its first items that has a schema of its own, and one of the others with its button.</summary>
	private void AddItems(List<MockupElement> into, MockupFormField field, Given given, int nesting, double width)
	{
		for (var i = 0; i < field.Places.Count; i++)
		{
			var place = Read([field.Places[i]]);
			if (!place.IsNever)
			{
				AddField(into, place, place.Title ?? $"Item {JsNumber.ToString(i + 1)}", false, given.At(i), nesting, width);
			}
		}

		// A tuple whose schema says nothing of more items is as long as it is written.
		if (field.Places.Count > 0 && field.Items is not { Kind: MermaidValueKind.Mapping })
		{
			return;
		}

		var item = Read(field.Items is { } items ? [items] : []);
		if (item.IsNever)
		{
			return;
		}

		var first = given.At(field.Places.Count).Or(item);
		if (IsControl(item.Kind))
		{
			AddItemControl(AddBox(into, null, false, width), item, first, width);
			return;
		}

		if (item.Kind != MockupFormKind.Button && !IsOpen(item))
		{
			AddHelp(into, item, width);
			if (item.Target is { } target)
			{
				_open.Add(target);
			}

			if (item.Kind == MockupFormKind.List)
			{
				AddList(into, item, item.Title ?? "Item", false, first, nesting, width);
			}
			else
			{
				AddContents(into, item, first, nesting, width);
			}

			if (item.Target is not null)
			{
				_open.RemoveAt(_open.Count - 1);
			}
		}

		AddOpener(into, item, null, width);
	}

	private MockupElement Add(List<MockupElement> into, string tag, string? name = null)
	{
		var element = Element(tag, name);
		into.Add(element);
		return element;
	}

	private MockupElement Element(string tag, string? name = null)
	{
		if (++_elements > _limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _limits.MaxElements);
		}

		var element = new MockupElement { Tag = tag };
		if (name is not null)
		{
			element.Classes.Add(name);
		}

		return element;
	}

	private static string Shown(string text, double size, double width, bool bold = false) =>
		MockupFromHtml.Escape(MockupFormTexts.Fit(text, size, width - Rounding, bold: bold));

	/// <summary>
	/// The rules the presets have no class for: the space between the fields, and one width for every kind of control. A
	/// rule that matches nothing is a warning, so each names only what the form has.
	/// </summary>
	private string Style()
	{
		var css = new StringBuilder("form { padding: 24px; gap: 16px }\n");
		if (_hasGroups)
		{
			css.Append(".panel { margin: 0; gap: 16px }\n");
		}

		if (_hasFields)
		{
			css.Append(".field { gap: 4px }\n");
		}

		if (_controls.Count > 0)
		{
			css.Append(string.Join(", ", _controls)).Append(" { width: 100% }\n");
		}

		return css.ToString();
	}

	/// <summary>A choice of schemas, with the one whose fields the form shows.</summary>
	private sealed class Choice(MockupFormField chosen, int index, List<(string Value, string Text)> options, string? discriminator, MockupFormField? field)
	{
		public MockupFormField Chosen { get; } = chosen;

		public int Index { get; } = index;

		public List<(string Value, string Text)> Options { get; } = options;

		/// <summary>The field whose value tells the schemas apart, which the select stands for, or <c>null</c>.</summary>
		public string? Discriminator { get; } = discriminator;

		/// <summary>What the object around the choice says of <see cref="Discriminator"/>, and then what the chosen schema says.</summary>
		public MockupFormField? Field { get; } = field;
	}

	/// <summary>
	/// What the schemas give as a value: of <c>default</c>, and of the first of <c>examples</c>. A <c>default</c> comes
	/// before an example, and one of a schema around the value before the value's own.
	/// </summary>
	private readonly struct Given(MermaidValue? usual, MermaidValue? example)
	{
		private readonly MermaidValue? _usual = usual;
		private readonly MermaidValue? _example = example;

		public MermaidValue? Value => _usual ?? _example;

		/// <summary>What is given for the first item of an array.</summary>
		public Given First => At(0);

		public Given Or(MockupFormField field) => new(_usual ?? field.Default, _example ?? field.Example);

		public Given Of(string name) => new(SchemaValues.Get(_usual, name), SchemaValues.Get(_example, name));

		public Given At(int index) => new(Item(_usual, index), Item(_example, index));

		private static MermaidValue? Item(MermaidValue? list, int index) =>
			list is { Kind: MermaidValueKind.Sequence } && index < list.Items.Count ? list.Items[index] : null;
	}
}
