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

	public static string WordOf(XsdKind kind) => kind switch
	{
		XsdKind.Element => "element",
		XsdKind.Attribute => "attribute",
		XsdKind.Type => "type",
		XsdKind.Group => "group",
		_ => "attribute group",
	};

	/// <summary>The component that the attribute <paramref name="attribute"/> names, or <c>null</c> when it is not there or empty.</summary>
	private XsdReference? Reference(MarkupNode node, string attribute, XsdKind kind) => OnlyOf(References(node, attribute, kind), attribute);

	/// <summary>The components that the names in the attribute <paramref name="attribute"/> stand for.</summary>
	private List<XsdReference> References(MarkupNode node, string attribute, XsdKind kind)
	{
		var references = QNames(node, attribute);
		foreach (var reference in references)
		{
			if (!reference.IsMissing)
			{
				reference.IsOutside = kind != XsdKind.Type && IsRedefined(reference, kind);
				_references.Add((reference, kind));
			}
		}

		return references;
	}

	/// <summary>Whether <paramref name="reference"/> is the name of the component that the <c>redefine</c> being read changes.</summary>
	private bool IsRedefined(XsdReference reference, XsdKind kind) => kind == _redefinedKind && reference.Key == _redefinedKey;

	/// <summary>Warns of each name that stands for nothing, at its first use. What another file may define is no problem.</summary>
	private void CheckReferences()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (reference, kind) in _references)
		{
			Context.Checkpoint.Check(reference.Place.Line, reference.Place.Column);
			var space = reference.NamespaceName;
			if (reference.IsOutside || space == InstanceNamespace || IsBuiltIn(reference, kind))
			{
				continue;
			}

			var isHere = _schema.Holds(reference.Key, kind);
			if (space == _target || _imported.Contains(space))
			{
				if (isHere || _schema.OutsideNamespaces.Contains(space))
				{
					continue;
				}
			}
			else if (isHere)
			{
				if (seen.Add("namespace " + space))
				{
					Warn($"The namespace '{space}' of the {WordOf(kind)} '{reference.Text}' is not imported. STM finds the {WordOf(kind)}, and XML Schema needs an 'import' of its namespace in this schema.", reference.Place);
				}

				continue;
			}

			reference.IsMissing = true;
			if (seen.Add(WordOf(kind) + " " + reference.Key))
			{
				Warn(MissingText(reference, kind), reference.Place);
			}
		}
	}

	/// <summary>Whether <paramref name="reference"/> names a type that XML Schema itself defines.</summary>
	public static bool IsBuiltIn(XsdReference reference, XsdKind kind) =>
		reference.NamespaceName == Namespace && kind == XsdKind.Type && HoldsWord(BuiltInTypes, reference.Name);

	/// <summary>Whether <paramref name="reference"/> names what every schema may use without a file that defines it: a type of XML Schema, or an attribute such as <c>xml:lang</c>.</summary>
	public static bool IsStandard(XsdReference reference) =>
		reference.NamespaceName is Namespace or InstanceNamespace or SvgMarkup.XmlNamespace && !reference.IsMissing;

	private string MissingText(XsdReference reference, XsdKind kind)
	{
		var space = reference.NamespaceName;
		var word = WordOf(kind);
		if (space == _target)
		{
			return $"The {word} '{reference.Text}' is not defined in this schema, so it opens nothing.";
		}

		if (space == Namespace)
		{
			return $"XML Schema defines no {word} '{reference.Name}', so '{reference.Text}' opens nothing.";
		}

		if (_imported.Contains(space))
		{
			return $"The schema of the namespace '{space}' defines no {word} '{reference.Name}', so '{reference.Text}' opens nothing.";
		}

		if (space.Length > 0)
		{
			return $"The namespace '{space}' of the {word} '{reference.Text}' is not imported, so it opens nothing.";
		}

		return _schema.Holds(XsdReference.KeyOf(_target, reference.Name), kind)
			? $"The {word} '{reference.Text}' has no namespace here, and the schema defines one of this name in its target namespace '{_target}'. Write it with a prefix of that namespace."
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
			while (each is not null && !done.Contains(each.Id))
			{
				path.Add(each.Id);
				done.Add(each.Id);
				var above = BaseOf(each);
				var next = above is null ? null : _schema.Types.Find(above);
				if (next is not null && path.Contains(next.Id))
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
