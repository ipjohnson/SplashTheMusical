using System.Text;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Wsdl;

/// <summary>
/// Reads a WSDL 1.1 document, after the keyword line <c>wsdl</c>, into a <see cref="WsdlDocument"/>, by sections 2 to 4 of
/// the W3C's note and the SOAP 1.2 binding for WSDL 1.1. <see cref="XsdReader"/> reads the schemas under <c>types</c>.
/// </summary>
/// <remarks>
/// <para>
/// What a level cannot show is an error: a malformed document, an element of WSDL that does not stand where it is, and a
/// component without the name or the component it needs. A name with no definition is a warning. It does not check the
/// order of the elements, or whether a binding has each operation of its port type.
/// </para>
/// <para>
/// An element of another namespace may stand anywhere, as the note's section 2.1.3 allows. Those of the SOAP and HTTP
/// bindings that give a protocol, an action or an address are read, and any other is not kept.
/// </para>
/// </remarks>
internal sealed class WsdlReader : ComponentReader
{
	public const string Namespace = "http://schemas.xmlsoap.org/wsdl/";

	private const string SoapNamespace = "http://schemas.xmlsoap.org/wsdl/soap/";

	private const string Soap12Namespace = "http://schemas.xmlsoap.org/wsdl/soap12/";

	private const string HttpNamespace = "http://schemas.xmlsoap.org/wsdl/http/";

	// The transport that the note and the SOAP 1.2 binding for WSDL 1.1 give for HTTP, and the name SOAP 1.2 has for it.
	private const string HttpTransport = "http://schemas.xmlsoap.org/soap/http";

	private const string Soap12HttpTransport = "http://www.w3.org/2003/05/soap/bindings/HTTP/";

	private const string NoDefinitions = "A WSDL 1.1 document starts with the element 'definitions' of the namespace '" + Namespace + "'";

	private const string Message = "message";

	private const string PortType = "port type";

	private const string Binding = "binding";

	private readonly WsdlDefinitions _definitions;
	private readonly List<(XsdReference Reference, string Word)> _references = [];
	private readonly List<(XsdReference Reference, XsdKind Kind)> _parts = [];
	private readonly List<MarkupNode> _schemas = [];
	private readonly HashSet<string> _imported = new(StringComparer.Ordinal);

	private WsdlReader(MarkupNode root, PlacedMarkup markup, MarkupProblems problems, DiagramParseContext context)
		: base("WSDL", markup, problems, context) =>
		_definitions = new WsdlDefinitions(Token(root, "name"), Token(root, "targetNamespace") ?? "") { Description = Description(root) };

	public static WsdlDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), WsdlDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var text = source[start..];
		if (text.IsWhiteSpace())
		{
			var (line, column) = TextPosition.Of(source, start);
			context.AddError(NoDefinitions + ".", line, column);
			return null;
		}

		if (PlacedMarkup.Read(source.ToString(), start, context) is not { } markup)
		{
			return null;
		}

		var root = markup.Root;
		if (root.NamespaceName != Namespace || root.LocalName != "definitions")
		{
			var place = markup.PlaceOf(root);
			context.AddError(RefusalOf(root, markup.NameOf(root)), place.Line, place.Column, place.Length);
			return null;
		}

		var problems = new MarkupProblems();
		var reader = new WsdlReader(root, markup, problems, context);
		reader.ReadDefinitions(root);
		reader._definitions.Schema = XsdReader.ReadAll(markup, reader._schemas, problems, context);
		if (!problems.HasError)
		{
			reader.CheckReferences();
		}

		problems.AddTo(context);
		return problems.HasError ? null : new WsdlDocument { Text = text.ToString(), Definitions = reader._definitions };
	}

	private static string RefusalOf(MarkupNode root, string name)
	{
		// WSDL 2.0's is http://www.w3.org/ns/wsdl, and that of each of its drafts starts with http://www.w3.org/ and a year.
		if (root.NamespaceName.StartsWith("http://www.w3.org/", StringComparison.Ordinal) && root.NamespaceName.EndsWith("/wsdl", StringComparison.Ordinal))
		{
			return $"This is a WSDL 2.0 document, and STM reads WSDL 1.1, which starts with the element 'definitions' of the namespace '{Namespace}'.";
		}

		var from = root.NamespaceName.Length == 0 ? "no namespace" : $"the namespace '{root.NamespaceName}'";
		return $"{NoDefinitions}, not with '{name}' of {from}.";
	}

	private void ReadDefinitions(MarkupNode root)
	{
		Attributes(root, "name targetNamespace");
		foreach (var node in Children(root, "import types message portType binding service"))
		{
			switch (node.LocalName)
			{
				case "import":
					Import(node);
					break;
				case "types":
					Types(node);
					break;
				case "message":
					if (NeededName(node) is { } message)
					{
						Add(_definitions.Messages, MessageOf(node, message), Message);
					}

					break;
				case "portType":
					if (NeededName(node) is { } portType)
					{
						Add(_definitions.PortTypes, PortTypeOf(node, portType), PortType);
					}

					break;
				case "binding":
					if (NeededName(node) is { } binding && Needed(node, "type", PortType) is { } type)
					{
						Add(_definitions.Bindings, BindingOf(node, binding, type), Binding);
					}

					break;
				default:
					if (NeededName(node) is { } service)
					{
						Add(_definitions.Services, ServiceOf(node, service), "service");
					}

					break;
			}
		}
	}

	private void Add<T>(XsdTable<T> table, T component, string word) where T : XsdComponent
	{
		if (!table.Add(component, _definitions.TargetNamespace))
		{
			Warn($"The file already has the {word} '{component.Name}', so this one is not drawn.", component.Place);
		}
	}

	private void Import(MarkupNode node)
	{
		Attributes(node, "namespace location");
		Children(node, "");
		var space = Token(node, "namespace") ?? "";
		_imported.Add(space);
		var what = Token(node, "location") is { } location ? $"'{location}'" : $"the namespace '{space}'";
		Warn($"STM reads one text and fetches nothing, so what {what} defines is not drawn.", Markup.PlaceOf(node));
	}

	private void Types(MarkupNode node)
	{
		Attributes(node, "");
		foreach (var child in node.Children)
		{
			if (child.Kind != MarkupKind.Element || (child.NamespaceName == Namespace && child.LocalName == "documentation"))
			{
				continue;
			}

			if (child.NamespaceName == XsdReader.Namespace && child.LocalName == "schema")
			{
				_schemas.Add(child);
			}
			else if (child.NamespaceName is XsdReader.Namespace or Namespace)
			{
				Misplaced(child, node, "schema elements of XML Schema");
			}
			else
			{
				Warn($"STM reads the 'schema' elements of the namespace '{XsdReader.Namespace}' here, so '{Markup.NameOf(child)}' is not drawn.", Markup.PlaceOf(child));
			}
		}
	}

	private WsdlMessage MessageOf(MarkupNode node, string name)
	{
		Attributes(node, "name");
		var message = new WsdlMessage(name, Markup.PlaceOf(node)) { Description = Description(node) };
		foreach (var child in Children(node, "part"))
		{
			Attributes(child, "name element type");
			Children(child, "");
			if (NeededName(child) is not { } part)
			{
				continue;
			}

			var element = OnlyOf(QNames(child, "element"), "element");
			var type = OnlyOf(QNames(child, "type"), "type");
			if (element is not null && type is not null)
			{
				Warn($"The part '{part}' has an element and a type, so only the element is taken.", type.Place);
			}
			else if (element is null && type is null && !IsExtended(child))
			{
				Warn($"The part '{part}' has neither an element nor a type, so it opens nothing.", Markup.PlaceOf(child));
			}

			if ((element ?? type) is { } reference)
			{
				_parts.Add((reference, element is null ? XsdKind.Type : XsdKind.Element));
			}

			message.Parts.Add(new WsdlPart(part, Markup.PlaceOf(child)) { Description = Description(child), Reference = element ?? type, IsElement = element is not null });
		}

		return message;
	}

	/// <summary>Whether an attribute of another namespace describes a part, as section 2.3 of the note allows.</summary>
	private static bool IsExtended(MarkupNode node)
	{
		foreach (var attribute in node.Attributes)
		{
			if (!attribute.IsNamespaceDeclaration && attribute.NamespaceName.Length > 0)
			{
				return true;
			}
		}

		return false;
	}

	private WsdlPortType PortTypeOf(MarkupNode node, string name)
	{
		Attributes(node, "name");
		var portType = new WsdlPortType(name, Markup.PlaceOf(node)) { Description = Description(node) };
		foreach (var child in Children(node, "operation"))
		{
			Attributes(child, "name parameterOrder");
			if (NeededName(child) is { } operation)
			{
				portType.Operations.Add(OperationOf(child, operation));
			}
		}

		return portType;
	}

	private WsdlOperation OperationOf(MarkupNode node, string name)
	{
		var operation = new WsdlOperation(name, Markup.PlaceOf(node)) { Description = Description(node) };
		var hasPart = false;
		foreach (var child in Children(node, "input output fault"))
		{
			hasPart = true;
			Attributes(child, "name message");
			Children(child, "");
			var isFault = child.LocalName == "fault";
			var part = isFault ? NeededName(child) : Name(child) ?? "";
			if (Needed(child, "message", Message) is not { } message || part is null)
			{
				continue;
			}

			var parameter = new WsdlParameter(part, message, Markup.PlaceOf(child)) { Description = Description(child) };
			if (isFault)
			{
				operation.Faults.Add(parameter);
			}
			else if ((child.LocalName == "input" ? operation.Input : operation.Output) is not null)
			{
				Warn($"The operation '{name}' already has an {child.LocalName}, so this one is not drawn.", parameter.Place);
			}
			else if (child.LocalName == "input")
			{
				operation.SendsFirst = operation.Output is not null;
				operation.Input = parameter;
			}
			else
			{
				operation.Output = parameter;
			}
		}

		if (!hasPart)
		{
			Warn($"The operation '{name}' has neither an input nor an output.", operation.Place);
		}

		return operation;
	}

	private WsdlBinding BindingOf(MarkupNode node, string name, XsdReference portType)
	{
		Attributes(node, "name type");
		var binding = new WsdlBinding(name, portType, Markup.PlaceOf(node)) { Description = Description(node) };
		if (Extension(node, "binding") is { } protocol)
		{
			if (protocol.NamespaceName == HttpNamespace)
			{
				binding.Protocol = Token(protocol, "verb") is { } verb ? "HTTP " + verb : "HTTP";
			}
			else
			{
				var transport = Token(protocol, "transport");
				binding.Protocol = protocol.NamespaceName == SoapNamespace ? "SOAP 1.1" : "SOAP 1.2";
				binding.Style = Token(protocol, "style") ?? "document";
				binding.Transport = transport is HttpTransport or Soap12HttpTransport ? "HTTP" : transport;
			}
		}

		foreach (var child in Children(node, "operation"))
		{
			Attributes(child, "name");
			if (NeededName(child) is { } operation)
			{
				binding.Operations.Add(BoundOperationOf(child, operation));
			}
		}

		return binding;
	}

	private WsdlBoundOperation BoundOperationOf(MarkupNode node, string name)
	{
		var operation = new WsdlBoundOperation(name, Markup.PlaceOf(node)) { Description = Description(node) };
		if (Extension(node, "operation") is { } protocol)
		{
			operation.SoapAction = Token(protocol, "soapAction");
			operation.Style = Token(protocol, "style");
			operation.Location = Token(protocol, "location");
		}

		foreach (var child in Children(node, "input output fault"))
		{
			Attributes(child, "name");
			Children(child, "");
			if (child.LocalName == "input")
			{
				operation.InputName = Token(child, "name");
			}
			else if (child.LocalName == "output")
			{
				operation.OutputName = Token(child, "name");
			}
		}

		return operation;
	}

	/// <summary>The element <paramref name="name"/> of a SOAP or the HTTP binding in <paramref name="node"/>, or <c>null</c>.</summary>
	private static MarkupNode? Extension(MarkupNode node, string name)
	{
		foreach (var child in node.Children)
		{
			if (child.Kind == MarkupKind.Element && child.LocalName == name && child.NamespaceName is SoapNamespace or Soap12Namespace or HttpNamespace)
			{
				return child;
			}
		}

		return null;
	}

	private WsdlService ServiceOf(MarkupNode node, string name)
	{
		Attributes(node, "name");
		var service = new WsdlService(name, Markup.PlaceOf(node)) { Description = Description(node) };
		foreach (var child in Children(node, "port"))
		{
			Attributes(child, "name binding");
			Children(child, "");
			var port = NeededName(child);
			if (Needed(child, "binding", Binding) is { } binding && port is not null)
			{
				service.Ports.Add(new WsdlPort(port, binding, Markup.PlaceOf(child)) { Description = Description(child), Address = AddressOf(child) });
			}
		}

		return service;
	}

	/// <summary>The address of a port, which every protocol may give with an element of its own.</summary>
	private static string? AddressOf(MarkupNode port)
	{
		foreach (var child in port.Children)
		{
			if (child.Kind == MarkupKind.Element && child.LocalName == "address" && child.NamespaceName != Namespace && Token(child, "location") is { } location)
			{
				return location;
			}
		}

		return null;
	}

	/// <summary>The name of a component, or <c>null</c> with an error.</summary>
	private string? NeededName(MarkupNode node)
	{
		var name = Name(node);
		if (name is null)
		{
			Error($"The '{node.LocalName}' has no name.", Markup.PlaceOf(node));
		}

		return name;
	}

	/// <summary>The component that the attribute <paramref name="attribute"/> names, or <c>null</c> with an error.</summary>
	private XsdReference? Needed(MarkupNode node, string attribute, string word)
	{
		var reference = OnlyOf(QNames(node, attribute), attribute);
		if (reference is null)
		{
			Error($"The '{node.LocalName}' needs the attribute '{attribute}', which names a {word}.", Markup.PlaceOf(node));
			return null;
		}

		_references.Add((reference, word));
		return reference;
	}

	/// <summary>The child elements of WSDL that are no <c>documentation</c>. One that is none of <paramref name="allowed"/>, which holds names with a space between them, is an error.</summary>
	private List<MarkupNode> Children(MarkupNode node, string allowed)
	{
		var children = new List<MarkupNode>(node.Children.Count);
		foreach (var child in node.Children)
		{
			if (child.Kind != MarkupKind.Element)
			{
				if (child.IsText && !string.IsNullOrWhiteSpace(child.Value))
				{
					Warn($"The '{node.LocalName}' holds text, which stands only in documentation.", Markup.PlaceOf(node));
				}

				continue;
			}

			if (child.NamespaceName.Length == 0)
			{
				Error($"'{Markup.NameOf(child)}' has no namespace. An element of WSDL has the namespace '{Namespace}'.", Markup.PlaceOf(child));
			}
			else if (child.NamespaceName == Namespace && child.LocalName != "documentation")
			{
				if (HoldsWord(allowed, child.LocalName))
				{
					children.Add(child);
				}
				else
				{
					Misplaced(child, node, allowed.Length == 0 ? "only documentation" : allowed.Replace(" ", ", ", StringComparison.Ordinal));
				}
			}
		}

		return children;
	}

	private static string? Description(MarkupNode node)
	{
		StringBuilder? text = null;
		foreach (var child in node.Children)
		{
			if (child.Kind == MarkupKind.Element && child.NamespaceName == Namespace && child.LocalName == "documentation")
			{
				(text ??= new StringBuilder()).Append(child.TextValue()).Append('\n');
			}
		}

		return text is null ? null : TextOf(text);
	}

	/// <summary>Warns of each name that stands for nothing, at its first use. What another file may define is no problem.</summary>
	private void CheckReferences()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (reference, word) in _references)
		{
			Context.Checkpoint.Check(reference.Place.Line, reference.Place.Column);
			if (!Holds(reference.Key, word))
			{
				CheckMissing(reference, word, Holds(XsdReference.KeyOf(_definitions.TargetNamespace, reference.Name), word), seen);
			}
		}

		var schema = _definitions.Schema;
		foreach (var (reference, kind) in _parts)
		{
			Context.Checkpoint.Check(reference.Place.Line, reference.Place.Column);
			if (!schema.Holds(reference.Key, kind) && !schema.OutsideNamespaces.Contains(reference.NamespaceName) && !XsdReader.IsBuiltIn(reference, kind))
			{
				CheckMissing(reference, XsdReader.WordOf(kind), false, seen);
			}
		}
	}

	private bool Holds(string key, string word) => word switch
	{
		Message => _definitions.Messages.Named(key) is not null,
		PortType => _definitions.PortTypes.Named(key) is not null,
		_ => _definitions.Bindings.Named(key) is not null,
	};

	/// <param name="isInTarget">Whether the target namespace has a component of the name, so its prefix is a mistake.</param>
	private void CheckMissing(XsdReference reference, string word, bool isInTarget, HashSet<string> seen)
	{
		if (reference.IsMissing || _imported.Contains(reference.NamespaceName))
		{
			return;
		}

		reference.IsMissing = true;
		if (!seen.Add(word + " " + reference.Key))
		{
			return;
		}

		var space = reference.NamespaceName.Length == 0 ? "has no namespace" : $"is of the namespace '{reference.NamespaceName}'";
		Warn(
			isInTarget
				? $"The {word} '{reference.Text}' {space} here, and the file defines one of this name in its target namespace '{_definitions.TargetNamespace}'. Write it with a prefix of that namespace."
				: $"The {word} '{reference.Text}' is not defined in this file, so it opens nothing.",
			reference.Place);
	}
}
