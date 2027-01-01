using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>
/// Reads an XML Schema, after the keyword line <c>xsd</c>, into an <see cref="XsdDocument"/>, by the XML representations
/// that XML Schema 1.1 Part 1 and Part 2 give of each component, which those of 1.0 are a part of. An element is XML
/// Schema's by its namespace, whatever its prefix.
/// </summary>
/// <remarks>
/// <para>
/// What a level cannot show is an error: a malformed document, an element that does not stand where it is, and a component
/// without the name or the type it needs. What XML Schema refuses and a level can still show is a warning, such as a name
/// with no definition. It does not check the order of an element's children, whether a restriction allows less than its
/// base, or a value against its type.
/// </para>
/// <para>
/// It reads past identity constraints, notations, and XML Schema 1.1's assertions, alternatives and open content, and
/// does not keep them.
/// </para>
/// </remarks>
internal sealed partial class XsdReader
{
	public const string Namespace = "http://www.w3.org/2001/XMLSchema";

	private const string InstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	private const string NoSchema = "An XML Schema starts with the element 'schema' of the namespace '" + Namespace + "'";

	private readonly PlacedMarkup _markup;
	private readonly DiagramParseContext _context;
	private readonly XsdSchema _schema;
	private readonly List<MermaidDiagnostic> _problems = [];
	private readonly List<(XsdReference Reference, XsdKind Kind)> _references = [];
	private readonly HashSet<string> _imported = new(StringComparer.Ordinal);

	// Whether an include, a redefine or an override gives the target namespace components of another file.
	private bool _includes;

	// The component a redefine changes, whose own name stands for the one of the other file.
	private string? _redefinedKey;
	private XsdKind _redefinedKind;
	private bool _failed;

	private XsdReader(PlacedMarkup markup, string targetNamespace, DiagramParseContext context)
	{
		_markup = markup;
		_context = context;
		_schema = new XsdSchema(targetNamespace);
	}

	public static XsdDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), XsdDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var text = source[start..];
		if (text.IsWhiteSpace())
		{
			var (line, column) = TextPosition.Of(source, start);
			context.AddError(NoSchema + ".", line, column);
			return null;
		}

		if (PlacedMarkup.Read(source.ToString(), start, context) is not { } markup)
		{
			return null;
		}

		return Read(markup, markup.Root, context) is { } schema ? new XsdDocument { Text = text.ToString(), Schema = schema } : null;
	}

	/// <summary>The schema of the element <paramref name="root"/>, or <c>null</c> with an error.</summary>
	public static XsdSchema? Read(PlacedMarkup markup, MarkupNode root, DiagramParseContext context)
	{
		if (root.NamespaceName != Namespace || root.LocalName != "schema")
		{
			var place = markup.PlaceOf(root);
			var from = root.NamespaceName.Length == 0 ? "no namespace" : $"the namespace '{root.NamespaceName}'";
			context.AddError($"{NoSchema}, not with '{markup.NameOf(root)}' of {from}.", place.Line, place.Column, place.Length);
			return null;
		}

		var reader = new XsdReader(markup, root.Attribute("targetNamespace")?.Value.Trim() ?? "", context);
		reader.ReadSchema(root);
		if (!reader._failed)
		{
			reader.CheckReferences();
			reader.CheckBases();
		}

		reader._problems.Sort(InSourceOrder);
		foreach (var problem in reader._problems)
		{
			context.Add(problem);
		}

		return reader._failed ? null : reader._schema;
	}

	private static int InSourceOrder(MermaidDiagnostic a, MermaidDiagnostic b)
	{
		var order = a.Line.CompareTo(b.Line);
		order = order != 0 ? order : a.Column.CompareTo(b.Column);
		return order != 0 ? order : string.CompareOrdinal(a.Message, b.Message);
	}

	private void ReadSchema(MarkupNode root)
	{
		Attributes(root, "targetNamespace version finalDefault blockDefault attributeFormDefault elementFormDefault defaultAttributes xpathDefaultNamespace id");
		var description = new StringBuilder();
		var hasComponent = false;
		foreach (var child in root.Children)
		{
			if (!IsSchemaElement(child, root))
			{
				continue;
			}

			switch (child.LocalName)
			{
				case "annotation":
					if (!hasComponent)
					{
						Describe(child, description);
					}

					break;
				case "include" or "import" or "redefine" or "override":
					Outside(child);
					break;
				case "defaultOpenContent":
					break;
				default:
					hasComponent = true;
					Component(child, root, null);
					break;
			}
		}

		_schema.Description = TextOf(description);
	}

	/// <summary>Reads a component at the top of the schema, or in <paramref name="redefine"/>.</summary>
	private void Component(MarkupNode node, MarkupNode parent, MarkupNode? redefine)
	{
		var isRedefine = redefine?.LocalName == "redefine";
		switch (node.LocalName)
		{
			case "element" when !isRedefine:
				Add(_schema.Elements, GlobalElement(node), XsdKind.Element);
				break;
			case "attribute" when !isRedefine:
				Add(_schema.Attributes, GlobalAttribute(node), XsdKind.Attribute);
				break;
			case "simpleType":
				if (GlobalName(node, XsdKind.Type, isRedefine) is { } simple)
				{
					Attributes(node, "name final id");
					Add(_schema.Types, SimpleType(node, simple), XsdKind.Type);
				}

				break;
			case "complexType":
				if (GlobalName(node, XsdKind.Type, isRedefine) is { } complex)
				{
					Attributes(node, "name mixed abstract final block defaultAttributesApply id");
					Add(_schema.Types, ComplexType(node, complex), XsdKind.Type);
				}

				break;
			case "group":
				if (GlobalName(node, XsdKind.Group, isRedefine) is { } group)
				{
					Add(_schema.Groups, GroupOf(node, group), XsdKind.Group);
				}

				break;
			case "attributeGroup":
				if (GlobalName(node, XsdKind.AttributeGroup, isRedefine) is { } attributes)
				{
					Add(_schema.AttributeGroups, AttributeGroupOf(node, attributes), XsdKind.AttributeGroup);
				}

				break;
			case "notation" when !isRedefine:
				break;
			default:
				Misplaced(node, parent, isRedefine ? "simpleType, complexType, group and attributeGroup" : "element, attribute, simpleType, complexType, group and attributeGroup");
				break;
		}

		_redefinedKey = null;
	}

	private void Add<T>(XsdTable<T> table, T? component, XsdKind kind) where T : XsdComponent
	{
		if (component is not null && !table.Add(component))
		{
			Warn($"The schema already has the {WordOf(kind)} '{component.Name}', so this one is not drawn.", component.Place);
		}
	}

	/// <summary>The name of a component at the top, or <c>null</c> with an error.</summary>
	private string? GlobalName(MarkupNode node, XsdKind kind, bool isRedefine)
	{
		if (Name(node) is not { } name)
		{
			Error($"The '{node.LocalName}' has no name.", _markup.PlaceOf(node));
			return null;
		}

		if (isRedefine)
		{
			_redefinedKey = XsdReference.KeyOf(_schema.TargetNamespace, name);
			_redefinedKind = kind;
		}

		return name;
	}

	/// <summary>Warns of another file, and reads what a <c>redefine</c> or an <c>override</c> gives in its place.</summary>
	private void Outside(MarkupNode node)
	{
		Attributes(node, node.LocalName == "import" ? "namespace schemaLocation id" : "schemaLocation id");
		var location = Token(node, "schemaLocation");
		if (node.LocalName == "import")
		{
			var space = Token(node, "namespace");
			_imported.Add(space ?? "");
			var what = location is not null ? $"what '{location}' defines" : space is null ? "what has no namespace" : $"what the namespace '{space}' defines";
			Warn($"STM reads one text and fetches nothing, so {what} is not drawn.", _markup.PlaceOf(node));
			Children(node, "no element");
			return;
		}

		_includes = true;
		Warn(
			location is null
				? $"The '{node.LocalName}' has no schemaLocation, and STM reads one text, so what it stands for is not drawn."
				: $"STM reads one text and fetches nothing, so what '{location}' defines is not drawn.",
			_markup.PlaceOf(node));
		if (node.LocalName == "include")
		{
			Children(node, "no element");
			return;
		}

		foreach (var child in node.Children)
		{
			if (IsSchemaElement(child, node) && child.LocalName != "annotation")
			{
				Component(child, node, node);
			}
		}
	}

	/// <summary>
	/// The child elements of <paramref name="node"/> that are XML Schema's and no <c>annotation</c>. Text and an element of
	/// another namespace are a problem.
	/// </summary>
	/// <param name="holds">What a problem says the element holds.</param>
	private List<MarkupNode> Children(MarkupNode node, string? holds = null)
	{
		var children = new List<MarkupNode>(node.Children.Count);
		foreach (var child in node.Children)
		{
			if (!IsSchemaElement(child, node) || child.LocalName == "annotation")
			{
				continue;
			}

			if (holds is null)
			{
				children.Add(child);
			}
			else
			{
				Misplaced(child, node, holds);
			}
		}

		return children;
	}

	private bool IsSchemaElement(MarkupNode child, MarkupNode parent)
	{
		if (child.Kind == MarkupKind.Element)
		{
			if (child.NamespaceName == Namespace)
			{
				return true;
			}

			Error(
				$"'{_markup.NameOf(child)}' is no element of XML Schema, whose namespace is '{Namespace}'. An element of another one stands only in appinfo or documentation.",
				_markup.PlaceOf(child));
		}
		else if (child.IsText && !string.IsNullOrEmpty(child.Value.Trim([' ', '\t', '\r', '\n'])))
		{
			Warn($"The '{parent.LocalName}' holds text, which stands only in appinfo or documentation.", _markup.PlaceOf(parent));
		}

		return false;
	}

	private void Misplaced(MarkupNode node, MarkupNode parent, string holds) =>
		Error($"'{_markup.NameOf(node)}' does not stand in '{_markup.NameOf(parent)}', which holds {holds}.", _markup.PlaceOf(node));

	/// <summary>The text of the annotation of <paramref name="node"/>, or <c>null</c>.</summary>
	private string? Description(MarkupNode node)
	{
		StringBuilder? text = null;
		foreach (var child in node.Children)
		{
			if (child.Kind == MarkupKind.Element && child.NamespaceName == Namespace && child.LocalName == "annotation")
			{
				Describe(child, text ??= new StringBuilder());
			}
		}

		return text is null ? null : TextOf(text);
	}

	private void Describe(MarkupNode annotation, StringBuilder text)
	{
		Attributes(annotation, "id");
		foreach (var child in annotation.Children)
		{
			if (!IsSchemaElement(child, annotation))
			{
				continue;
			}

			if (child.LocalName == "documentation")
			{
				text.Append(child.TextValue()).Append('\n');
			}
			else if (child.LocalName != "appinfo")
			{
				Misplaced(child, annotation, "appinfo and documentation");
			}
		}
	}

	/// <summary>The lines of <paramref name="text"/> without the space around each, and with one empty line at most between two, or <c>null</c>.</summary>
	private static string? TextOf(StringBuilder text)
	{
		var all = text.ToString();
		var result = new StringBuilder();
		var isEmpty = false;
		var start = 0;
		while (start < all.Length)
		{
			var end = all.IndexOf('\n', start);
			end = end < 0 ? all.Length : end;
			var line = all.AsSpan(start, end - start).Trim();
			start = end + 1;
			if (line.IsEmpty)
			{
				isEmpty = true;
				continue;
			}

			if (result.Length > 0)
			{
				result.Append(isEmpty ? "\n\n" : "\n");
			}

			result.Append(line);
			isEmpty = false;
		}

		return result.Length == 0 ? null : result.ToString();
	}

	/// <summary>Warns of each attribute of <paramref name="node"/> that is not one of <paramref name="allowed"/>, which holds names with a space between them.</summary>
	private void Attributes(MarkupNode node, string allowed)
	{
		foreach (var attribute in node.Attributes)
		{
			_context.Checkpoint.Check();
			if (!attribute.IsNamespaceDeclaration && attribute.NamespaceName.Length == 0 && !HoldsWord(allowed, attribute.LocalName))
			{
				Warn($"The '{node.LocalName}' has no attribute '{attribute.LocalName}' here, so it does nothing.", _markup.NamePlaceOf(node, attribute));
			}
		}
	}

	private static bool HoldsWord(string words, string word)
	{
		var at = words.IndexOf(word, StringComparison.Ordinal);
		while (at >= 0)
		{
			var end = at + word.Length;
			if ((at == 0 || words[at - 1] == ' ') && (end == words.Length || words[end] == ' '))
			{
				return true;
			}

			at = words.IndexOf(word, end, StringComparison.Ordinal);
		}

		return false;
	}

	/// <summary>The value of an attribute without the space around it, or <c>null</c> when it is not there or empty.</summary>
	private static string? Token(MarkupNode node, string name) => node.Attribute(name)?.Value.Trim() is { Length: > 0 } value ? value : null;

	private bool Flag(MarkupNode node, string name)
	{
		switch (node.Attribute(name)?.Value.Trim())
		{
			case null or "false" or "0":
				return false;
			case "true" or "1":
				return true;
			default:
				Warn($"Expected 'true' or 'false' for '{name}'.", _markup.PlaceOf(node, node.Attribute(name)!));
				return false;
		}
	}

	/// <summary>The name a component gives itself, or <c>null</c>. One that is no NCName of Namespaces in XML is a warning.</summary>
	private string? Name(MarkupNode node)
	{
		if (Token(node, "name") is not { } name)
		{
			return null;
		}

		for (var i = 0; i < name.Length; i++)
		{
			var c = name[i];
			if (!(c >= '\u0080' || char.IsAsciiLetter(c) || c == '_' || (i > 0 && (char.IsAsciiDigit(c) || c is '-' or '.'))))
			{
				Warn($"'{name}' is not a name XML Schema allows. A name starts with a letter or _ and holds letters, digits, '.', '-' and '_'.", _markup.PlaceOf(node, node.Attribute("name")!));
				break;
			}
		}

		return name;
	}

	private void Error(string message, YamlSpan place)
	{
		_failed = true;
		_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, place.Line, place.Column) { Length = place.Length });
	}

	private void Warn(string message, YamlSpan place) =>
		_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, place.Line, place.Column) { Length = place.Length });
}
