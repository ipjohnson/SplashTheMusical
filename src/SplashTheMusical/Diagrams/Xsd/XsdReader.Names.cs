using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>The kinds of components that have names of their own, so a type and an element may have the same one.</summary>
internal enum XsdKind
{
	Element,
	Attribute,
	Type,
	Group,
	AttributeGroup,
}

/// <content>The names that stand for components, by QName resolution in section 3.17.6.2 of XML Schema 1.1 Part 1.</content>
internal sealed partial class XsdReader
{
	/// <summary>
	/// The types that XML Schema itself defines: those of sections 3.2 to 3.4 of Part 2, and <c>anyType</c> and
	/// <c>error</c> of Part 1.
	/// </summary>
	private const string BuiltInTypes =
		"anyType anySimpleType anyAtomicType error string boolean decimal float double duration dateTime time date gYearMonth gYear "
		+ "gMonthDay gDay gMonth hexBinary base64Binary anyURI QName NOTATION normalizedString token language NMTOKEN NMTOKENS Name "
		+ "NCName ID IDREF IDREFS ENTITY ENTITIES integer nonPositiveInteger negativeInteger long int short byte nonNegativeInteger "
		+ "unsignedLong unsignedInt unsignedShort unsignedByte positiveInteger yearMonthDuration dayTimeDuration dateTimeStamp";

	private static string WordOf(XsdKind kind) => kind switch
	{
		XsdKind.Element => "element",
		XsdKind.Attribute => "attribute",
		XsdKind.Type => "type",
		XsdKind.Group => "group",
		_ => "attribute group",
	};

	/// <summary>The component that the attribute <paramref name="attribute"/> names, or <c>null</c> when it is not there or empty.</summary>
	private XsdReference? Reference(MarkupNode node, string attribute, XsdKind kind)
	{
		var references = References(node, attribute, kind);
		if (references.Count > 1)
		{
			Warn($"The attribute '{attribute}' holds one name, so only '{references[0].Text}' is taken.", references[1].Place);
		}

		return references.Count == 0 ? null : references[0];
	}

	/// <summary>The components that the names in the attribute <paramref name="attribute"/> stand for.</summary>
	private List<XsdReference> References(MarkupNode node, string attribute, XsdKind kind)
	{
		var references = new List<XsdReference>();
		if (node.Attribute(attribute) is not { } names)
		{
			return references;
		}

		var value = names.Value;
		var at = 0;
		while (at < value.Length)
		{
			if (IsSpace(value[at]))
			{
				at++;
				continue;
			}

			_context.Checkpoint.Check();
			var start = at;
			while (at < value.Length && !IsSpace(value[at]))
			{
				at++;
			}

			var text = value[start..at];
			var colon = text.IndexOf(':');
			var prefix = colon < 0 ? "" : text[..colon];
			var space = NamespaceOf(node, prefix);
			var reference = new XsdReference(text, space ?? "", text[(colon + 1)..], _markup.PlaceOf(node, names, start, at - start));
			reference.IsOutside = space is null || (kind != XsdKind.Type && IsRedefined(reference, kind));
			if (space is null)
			{
				reference.IsMissing = true;
				Warn($"The prefix '{prefix}' is not declared, so '{text}' opens nothing. An element around its use declares it with 'xmlns:{prefix}'.", reference.Place);
			}
			else
			{
				_references.Add((reference, kind));
			}

			references.Add(reference);
		}

		return references;
	}

	/// <summary>Whether <paramref name="reference"/> is the name of the component that the <c>redefine</c> being read changes.</summary>
	private bool IsRedefined(XsdReference reference, XsdKind kind) => kind == _redefinedKind && reference.Key == _redefinedKey;

	private static bool IsSpace(char c) => c is ' ' or '\t' or '\r' or '\n';

	/// <summary>
	/// The namespace <paramref name="prefix"/> stands for at <paramref name="node"/>, or <c>null</c> for one that is not
	/// declared. An empty prefix gives the default namespace, or an empty text without one.
	/// </summary>
	private static string? NamespaceOf(MarkupNode node, string prefix)
	{
		for (var around = node; around is not null; around = around.Parent)
		{
			foreach (var attribute in around.Attributes)
			{
				if (attribute.IsNamespaceDeclaration && (prefix.Length == 0 ? attribute.Prefix.Length == 0 : attribute.Prefix.Length > 0 && attribute.LocalName == prefix))
				{
					return attribute.Value;
				}
			}
		}

		return prefix.Length == 0 ? "" : prefix == "xml" ? SvgMarkup.XmlNamespace : null;
	}

	/// <summary>Warns of each name that stands for nothing, at its first use. What another file may define is no problem.</summary>
	private void CheckReferences()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (reference, kind) in _references)
		{
			_context.Checkpoint.Check(reference.Place.Line, reference.Place.Column);
			if (reference.IsOutside || Defines(reference, kind))
			{
				continue;
			}

			reference.IsMissing = true;
			if (seen.Add(WordOf(kind) + " " + reference.Key))
			{
				Warn(MissingText(reference, kind), reference.Place);
			}
		}
	}

	private bool Defines(XsdReference reference, XsdKind kind)
	{
		var space = reference.NamespaceName;
		return Holds(reference.Name, kind) && space == _schema.TargetNamespace
			|| (space == _schema.TargetNamespace && _includes)
			|| _imported.Contains(space)
			|| (space == Namespace && kind == XsdKind.Type && HoldsWord(BuiltInTypes, reference.Name))
			|| space == InstanceNamespace;
	}

	/// <summary>Whether <paramref name="reference"/> names what every schema may use without a file that defines it: a type of XML Schema, or an attribute such as <c>xml:lang</c>.</summary>
	public static bool IsStandard(XsdReference reference) =>
		reference.NamespaceName is Namespace or InstanceNamespace or SvgMarkup.XmlNamespace && !reference.IsMissing;

	/// <summary>Whether the schema has a component of <paramref name="kind"/> with the name <paramref name="name"/>.</summary>
	private bool Holds(string name, XsdKind kind) => kind switch
	{
		XsdKind.Element => _schema.Elements.Named(name) is not null,
		XsdKind.Attribute => _schema.Attributes.Named(name) is not null,
		XsdKind.Type => _schema.Types.Named(name) is not null,
		XsdKind.Group => _schema.Groups.Named(name) is not null,
		_ => _schema.AttributeGroups.Named(name) is not null,
	};

	private string MissingText(XsdReference reference, XsdKind kind)
	{
		var space = reference.NamespaceName;
		var word = WordOf(kind);
		if (space == _schema.TargetNamespace)
		{
			return $"The {word} '{reference.Text}' is not defined in this schema, so it opens nothing.";
		}

		if (space == Namespace)
		{
			return $"XML Schema defines no {word} '{reference.Name}', so '{reference.Text}' opens nothing.";
		}

		if (space.Length > 0)
		{
			return $"The namespace '{space}' of the {word} '{reference.Text}' is not imported, so it opens nothing.";
		}

		return Holds(reference.Name, kind)
			? $"The {word} '{reference.Text}' has no namespace here, and the schema defines one of this name in its target namespace '{_schema.TargetNamespace}'. Write it with a prefix of that namespace."
			: $"The {word} '{reference.Text}' has no namespace here, and the schema imports nothing without one, so it opens nothing.";
	}

	/// <summary>Warns of each type that is in the end its own base, and cuts the circle there.</summary>
	private void CheckBases()
	{
		var done = new HashSet<string>(StringComparer.Ordinal);
		var path = new HashSet<string>(StringComparer.Ordinal);
		foreach (var type in _schema.Types.Items)
		{
			path.Clear();
			var each = type;
			while (each is not null && !done.Contains(each.Name))
			{
				path.Add(each.Name);
				done.Add(each.Name);
				var above = BaseOf(each);
				var next = above is null ? null : _schema.Find(_schema.Types, above);
				if (next is not null && path.Contains(next.Name))
				{
					above!.IsOutside = true;
					above.IsMissing = true;
					Warn($"The type '{next.Name}' is in the end its own base, so this base opens nothing.", above.Place);
					next = null;
				}

				each = next;
			}
		}
	}

	/// <summary>The name of the type that <paramref name="type"/> or the types written in place in it restrict or extend.</summary>
	private static XsdReference? BaseOf(XsdType type)
	{
		var above = type.Base;
		while (above?.Type is { } inner)
		{
			above = inner.Base;
		}

		return above?.Reference;
	}
}
