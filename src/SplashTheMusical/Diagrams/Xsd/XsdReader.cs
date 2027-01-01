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
internal sealed partial class XsdReader : ComponentReader
{
	public const string Namespace = "http://www.w3.org/2001/XMLSchema";

	private const string InstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	private const string NoSchema = "An XML Schema starts with the element 'schema' of the namespace '" + Namespace + "'";

	private readonly XsdSchema _schema;

	// The target namespace of the element this reads, which the other schemas of the source do not have to share.
	private readonly string _target;
	private readonly List<(XsdReference Reference, XsdKind Kind)> _references = [];
	private readonly HashSet<string> _imported = new(StringComparer.Ordinal);

	// The component a redefine changes, whose own name stands for the one of the other file.
	private string? _redefinedKey;
	private XsdKind _redefinedKind;

	private XsdReader(XsdSchema schema, string target, PlacedMarkup markup, MarkupProblems problems, DiagramParseContext context)
		: base("XML Schema", markup, problems, context)
	{
		_schema = schema;
		_target = target;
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

		var root = markup.Root;
		if (root.NamespaceName != Namespace || root.LocalName != "schema")
		{
			var place = markup.PlaceOf(root);
			var from = root.NamespaceName.Length == 0 ? "no namespace" : $"the namespace '{root.NamespaceName}'";
			context.AddError($"{NoSchema}, not with '{markup.NameOf(root)}' of {from}.", place.Line, place.Column, place.Length);
			return null;
		}

		var problems = new MarkupProblems();
		var schema = ReadAll(markup, [root], problems, context);
		problems.AddTo(context);
		return problems.HasError ? null : new XsdDocument { Text = text.ToString(), Schema = schema };
	}

	/// <summary>
	/// The components of every <c>schema</c> element of <paramref name="roots"/>. A schema of several refers to the
	/// components of another by an <c>import</c> of its namespace without a <c>schemaLocation</c>, as those in the
	/// <c>types</c> of a WSDL do.
	/// </summary>
	public static XsdSchema ReadAll(PlacedMarkup markup, List<MarkupNode> roots, MarkupProblems problems, DiagramParseContext context)
	{
		var schema = new XsdSchema();
		var readers = new List<XsdReader>(roots.Count);
		foreach (var root in roots)
		{
			var target = root.Attribute("targetNamespace")?.Value.Trim() ?? "";
			if (!schema.Namespaces.Contains(target))
			{
				schema.Namespaces.Add(target);
			}

			readers.Add(new XsdReader(schema, target, markup, problems, context));
		}

		for (var i = 0; i < readers.Count; i++)
		{
			readers[i].ReadSchema(roots[i]);
		}

		if (!problems.HasError && readers.Count > 0)
		{
			foreach (var reader in readers)
			{
				reader.CheckReferences();
			}

			readers[0].CheckBases();
		}

		return schema;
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

		_schema.Description ??= TextOf(description);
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
		if (component is not null && !table.Add(component, _target))
		{
			Warn($"The schema already has the {WordOf(kind)} '{component.Name}', so this one is not drawn.", component.Place);
		}
	}

	/// <summary>The name of a component at the top, or <c>null</c> with an error.</summary>
	private string? GlobalName(MarkupNode node, XsdKind kind, bool isRedefine)
	{
		if (Name(node) is not { } name)
		{
			Error($"The '{node.LocalName}' has no name.", Markup.PlaceOf(node));
			return null;
		}

		if (isRedefine)
		{
			_redefinedKey = XsdReference.KeyOf(_target, name);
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
			Children(node, "no element");
			if (location is null && (space ?? "") != _target && _schema.Namespaces.Contains(space ?? ""))
			{
				return;
			}

			_schema.OutsideNamespaces.Add(space ?? "");
			var what = location is not null ? $"what '{location}' defines" : space is null ? "what has no namespace" : $"what the namespace '{space}' defines";
			Warn($"STM reads one text and fetches nothing, so {what} is not drawn.", Markup.PlaceOf(node));
			return;
		}

		_schema.OutsideNamespaces.Add(_target);
		Warn(
			location is null
				? $"The '{node.LocalName}' has no schemaLocation, and STM reads one text, so what it stands for is not drawn."
				: $"STM reads one text and fetches nothing, so what '{location}' defines is not drawn.",
			Markup.PlaceOf(node));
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
				$"'{Markup.NameOf(child)}' is no element of XML Schema, whose namespace is '{Namespace}'. An element of another one stands only in appinfo or documentation.",
				Markup.PlaceOf(child));
		}
		else if (child.IsText && !string.IsNullOrEmpty(child.Value.Trim([' ', '\t', '\r', '\n'])))
		{
			Warn($"The '{parent.LocalName}' holds text, which stands only in appinfo or documentation.", Markup.PlaceOf(parent));
		}

		return false;
	}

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

	private bool Flag(MarkupNode node, string name)
	{
		switch (node.Attribute(name)?.Value.Trim())
		{
			case null or "false" or "0":
				return false;
			case "true" or "1":
				return true;
			default:
				Warn($"Expected 'true' or 'false' for '{name}'.", Markup.PlaceOf(node, node.Attribute(name)!));
				return false;
		}
	}
}
