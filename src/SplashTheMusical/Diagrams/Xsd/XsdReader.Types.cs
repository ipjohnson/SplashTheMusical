using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Xsd;

/// <content>
/// The declarations and the types: sections 3.2 to 3.8, 3.10 and 3.16 of XML Schema 1.1 Part 1, and the facets of section
/// 4.3 of Part 2.
/// </content>
internal sealed partial class XsdReader
{
	private const string AttributeNames = "attribute, attributeGroup and anyAttribute";

	private const string ParticleNames = "element, group, choice, sequence, all and any";

	private const string SimpleNames = "restriction, list and union";

	private XsdElement? GlobalElement(MarkupNode node)
	{
		Attributes(node, "name type substitutionGroup default fixed nillable abstract final block id");
		if (GlobalName(node, XsdKind.Element, isRedefine: false) is { } name)
		{
			return ElementOf(node, name);
		}

		return null;
	}

	private XsdElement ElementOf(MarkupNode node, string name)
	{
		var (standard, isFixed) = Values(node);
		return new XsdElement(name, _markup.PlaceOf(node))
		{
			Description = Description(node),
			Substitutes = node.Parent?.LocalName is "sequence" or "choice" or "all" ? [] : References(node, "substitutionGroup", XsdKind.Element),
			Type = TypeOf(node, "type", isElement: true),
			Default = standard,
			Fixed = isFixed,
			IsNillable = Flag(node, "nillable"),
			IsAbstract = Flag(node, "abstract"),
		};
	}

	private (string? Default, string? Fixed) Values(MarkupNode node)
	{
		var standard = node.Attribute("default");
		var isFixed = node.Attribute("fixed");
		if (standard is not null && isFixed is not null)
		{
			Warn($"The '{node.LocalName}' has both a default and a fixed value, and XML Schema allows one of them.", _markup.NamePlaceOf(node, isFixed));
		}

		return (standard?.Value, isFixed?.Value);
	}

	private XsdAttribute? GlobalAttribute(MarkupNode node)
	{
		Attributes(node, "name type default fixed inheritable id");
		return GlobalName(node, XsdKind.Attribute, isRedefine: false) is { } name ? AttributeOf(node, name, null) : null;
	}

	private XsdAttribute AttributeOf(MarkupNode node, string name, XsdReference? reference)
	{
		var (standard, isFixed) = Values(node);
		return new XsdAttribute(name, _markup.PlaceOf(node))
		{
			Description = Description(node),
			Reference = reference,
			Type = reference is null ? TypeOf(node, "type") : null,
			Use = UseOf(node),
			Default = standard,
			Fixed = isFixed,
		};
	}

	private XsdUse UseOf(MarkupNode node)
	{
		switch (node.Attribute("use")?.Value.Trim())
		{
			case null or "optional":
				return XsdUse.Optional;
			case "required":
				return XsdUse.Required;
			case "prohibited":
				return XsdUse.Prohibited;
			default:
				Warn("Expected 'optional', 'required' or 'prohibited' for 'use'.", _markup.PlaceOf(node, node.Attribute("use")!));
				return XsdUse.Optional;
		}
	}

	/// <summary>The type that an element, an attribute or a list names or holds, or <c>null</c> when it has none.</summary>
	private XsdTypeUse? TypeOf(MarkupNode node, string attribute, bool isElement = false)
	{
		var use = Reference(node, attribute, XsdKind.Type) is { } reference ? new XsdTypeUse(reference, null) : null;
		if (use is null && attribute == "type" && node.Attribute(attribute) is { } empty)
		{
			Warn("The attribute 'type' names no type.", _markup.PlaceOf(node, empty));
		}

		foreach (var child in Children(node))
		{
			if (child.LocalName == "simpleType" || (isElement && child.LocalName == "complexType"))
			{
				use = First(use, LocalType(child), child);
			}
			else if (!isElement || child.LocalName is not ("alternative" or "unique" or "key" or "keyref"))
			{
				Misplaced(child, node, isElement ? "simpleType, complexType, alternative, unique, key and keyref" : "simpleType");
			}
		}

		return use;
	}

	/// <summary>The type <paramref name="use"/>, or else <paramref name="local"/>, whose tag is <paramref name="node"/>. Having both is a warning.</summary>
	private XsdTypeUse First(XsdTypeUse? use, XsdType local, MarkupNode node)
	{
		if (use is null)
		{
			return new XsdTypeUse(null, local);
		}

		Warn($"The '{node.Parent!.LocalName}' already has a type, so this '{node.LocalName}' is not drawn.", _markup.PlaceOf(node));
		return use;
	}

	private XsdType LocalType(MarkupNode node)
	{
		Attributes(node, node.LocalName == "simpleType" ? "id" : "mixed defaultAttributesApply id");
		return node.LocalName == "simpleType" ? SimpleType(node, "") : ComplexType(node, "");
	}

	private XsdType SimpleType(MarkupNode node, string name)
	{
		var type = new XsdType(isComplex: false, name, _markup.PlaceOf(node)) { Description = Description(node) };
		MarkupNode? derivation = null;
		var children = Children(node);
		foreach (var child in children)
		{
			if (child.LocalName is not ("restriction" or "list" or "union"))
			{
				Misplaced(child, node, SimpleNames);
			}
			else if (IsOnly(ref derivation, child, node))
			{
				switch (child.LocalName)
				{
					case "restriction":
						type.Derivation = XsdDerivation.Restriction;
						SimpleRestriction(child, type);
						break;
					case "list":
						type.Derivation = XsdDerivation.List;
						Attributes(child, "itemType id");
						type.Item = TypeOf(child, "itemType");
						Needs(type.Item, child, "itemType");
						break;
					default:
						type.Derivation = XsdDerivation.Union;
						Union(child, type);
						break;
				}
			}
		}

		if (children.Count == 0)
		{
			Error($"The 'simpleType' holds none of {SimpleNames}, which give its values.", type.Place);
		}

		return type;
	}

	/// <summary>Whether <paramref name="child"/> is the first of the children of which <paramref name="parent"/> has one. Another is a warning.</summary>
	private bool IsOnly(ref MarkupNode? first, MarkupNode child, MarkupNode parent)
	{
		if (first is null)
		{
			first = child;
			return true;
		}

		Warn($"The '{parent.LocalName}' already has its '{first.LocalName}', so this '{child.LocalName}' is not drawn.", _markup.PlaceOf(child));
		return false;
	}

	private void Needs(XsdTypeUse? use, MarkupNode node, string attribute)
	{
		if (use is null)
		{
			Error($"The '{node.LocalName}' needs the attribute '{attribute}' or a 'simpleType' in it.", _markup.PlaceOf(node));
		}
	}

	private void SimpleRestriction(MarkupNode node, XsdType type)
	{
		Attributes(node, "base id");
		type.Base = Base(node, type);
		foreach (var child in FacetsOf(node, type))
		{
			if (child.LocalName == "simpleType")
			{
				type.Base = First(type.Base, LocalType(child), child);
			}
			else
			{
				Misplaced(child, node, "simpleType and facets, such as enumeration and maxLength");
			}
		}

		Needs(type.Base, node, "base");
	}

	private void Union(MarkupNode node, XsdType type)
	{
		Attributes(node, "memberTypes id");
		foreach (var reference in References(node, "memberTypes", XsdKind.Type))
		{
			type.Members.Add(new XsdTypeUse(reference, null));
		}

		foreach (var child in Children(node))
		{
			if (child.LocalName == "simpleType")
			{
				type.Members.Add(new XsdTypeUse(null, LocalType(child)));
			}
			else
			{
				Misplaced(child, node, "simpleType");
			}
		}

		Needs(type.Members.Count == 0 ? null : type.Members[0], node, "memberTypes");
	}

	private XsdTypeUse? Base(MarkupNode node, XsdType type)
	{
		if (Reference(node, "base", XsdKind.Type) is not { } reference)
		{
			return null;
		}

		// The type that a redefine gives has the one of the other file as its base.
		reference.IsOutside |= type.Name.Length > 0 && IsRedefined(reference, XsdKind.Type);
		return new XsdTypeUse(reference, null);
	}

	/// <summary>
	/// Adds the facets in a <c>restriction</c> to <paramref name="type"/>, and gives its other children. XML Schema 1.1 lets
	/// facets of another namespace stand there, which are left out.
	/// </summary>
	private List<MarkupNode> FacetsOf(MarkupNode node, XsdType type)
	{
		var others = new List<MarkupNode>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var child in node.Children)
		{
			if ((child.Kind == MarkupKind.Element && child.NamespaceName.Length > 0 && child.NamespaceName != Namespace)
				|| !IsSchemaElement(child, node)
				|| child.LocalName is "annotation" or "assertion")
			{
				continue;
			}

			if (!IsFacet(child.LocalName))
			{
				others.Add(child);
				continue;
			}

			var place = _markup.PlaceOf(child);
			var isRepeatable = child.LocalName is "enumeration" or "pattern";
			Attributes(child, isRepeatable ? "value id" : "value fixed id");
			Children(child, "only an annotation");
			if (child.Attribute("value") is not { } value)
			{
				Error($"The '{child.LocalName}' has no value.", place);
			}
			else if (!isRepeatable && !seen.Add(child.LocalName))
			{
				Warn($"The '{node.LocalName}' already has a '{child.LocalName}', so this one is not drawn.", place);
			}
			else
			{
				var facet = new XsdFacet(child.LocalName, value.Value, place) { Description = Description(child), IsFixed = !isRepeatable && Flag(child, "fixed") };
				(child.LocalName == "enumeration" ? type.Enumeration : type.Facets).Add(facet);
			}
		}

		return others;
	}

	private static bool IsFacet(string name) => name is "enumeration" or "pattern" or "length" or "minLength" or "maxLength"
		or "minInclusive" or "maxInclusive" or "minExclusive" or "maxExclusive" or "totalDigits" or "fractionDigits" or "whiteSpace" or "explicitTimezone";

	private XsdType ComplexType(MarkupNode node, string name)
	{
		var type = new XsdType(isComplex: true, name, _markup.PlaceOf(node))
		{
			Description = Description(node),
			IsAbstract = Flag(node, "abstract"),
			IsMixed = Flag(node, "mixed"),
		};
		MarkupNode? content = null;
		foreach (var child in Children(node))
		{
			if (child.LocalName is "simpleContent" or "complexContent")
			{
				if (IsOnly(ref content, child, node))
				{
					Content(child, type);
				}
			}
			else if (!ContentPart(child, node, type, ref content))
			{
				Misplaced(child, node, "simpleContent, complexContent, group, all, choice, sequence, " + AttributeNames);
			}
		}

		return type;
	}

	private void Content(MarkupNode node, XsdType type)
	{
		type.HasSimpleContent = node.LocalName == "simpleContent";
		Attributes(node, type.HasSimpleContent ? "id" : "mixed id");
		if (node.Attribute("mixed") is not null && !type.HasSimpleContent)
		{
			type.IsMixed = Flag(node, "mixed");
		}

		MarkupNode? derivation = null;
		var children = Children(node);
		foreach (var child in children)
		{
			if (child.LocalName is not ("restriction" or "extension"))
			{
				Misplaced(child, node, "restriction and extension");
			}
			else if (IsOnly(ref derivation, child, node))
			{
				Derivation(child, type);
			}
		}

		if (children.Count == 0)
		{
			Error($"The '{node.LocalName}' holds neither a restriction nor an extension, which name its base.", _markup.PlaceOf(node));
		}
	}

	private void Derivation(MarkupNode node, XsdType type)
	{
		Attributes(node, "base id");
		type.Derivation = node.LocalName == "extension" ? XsdDerivation.Extension : XsdDerivation.Restriction;
		type.Base = Base(node, type);
		if (type.Base is null)
		{
			Error($"The '{node.LocalName}' needs the attribute 'base'.", _markup.PlaceOf(node));
		}

		var restrictsValue = type.HasSimpleContent && type.Derivation == XsdDerivation.Restriction;
		MarkupNode? content = null;
		foreach (var child in restrictsValue ? FacetsOf(node, type) : Children(node))
		{
			if (restrictsValue && child.LocalName == "simpleType")
			{
				type.Content = First(type.Content, LocalType(child), child);
			}
			else if (!(type.HasSimpleContent ? AttributePart(child, type.Attributes) : ContentPart(child, node, type, ref content)))
			{
				Misplaced(
					child,
					node,
					(restrictsValue ? "simpleType, facets, " : type.HasSimpleContent ? "" : "group, all, choice, sequence, ") + AttributeNames);
			}
		}
	}

	/// <summary>Reads the group of child elements, an attribute or what is not kept of a complex type's content, or gives <c>false</c>.</summary>
	private bool ContentPart(MarkupNode node, MarkupNode parent, XsdType type, ref MarkupNode? content)
	{
		if (node.LocalName is "group" or "all" or "choice" or "sequence")
		{
			if (IsOnly(ref content, node, parent))
			{
				type.Particle = Particle(node, parent, isNamed: false);
			}

			return true;
		}

		return node.LocalName == "openContent" || AttributePart(node, type.Attributes);
	}

	private bool AttributePart(MarkupNode node, XsdAttributes attributes)
	{
		switch (node.LocalName)
		{
			case "attribute":
				Attributes(node, "name ref type use default fixed form targetNamespace inheritable id");
				if (Named(node, XsdKind.Attribute, out var reference) is { } name)
				{
					attributes.Items.Add(AttributeOf(node, name, reference));
				}

				return true;
			case "attributeGroup":
				Attributes(node, "ref id");
				Children(node, "only an annotation");
				if (NeededReference(node, XsdKind.AttributeGroup) is { } group)
				{
					attributes.Groups.Add(group);
				}

				return true;
			case "anyAttribute":
				Attributes(node, "namespace notNamespace notQName processContents id");
				if (attributes.Any is null)
				{
					attributes.Any = Wildcard(node);
				}
				else
				{
					Warn($"The '{node.Parent!.LocalName}' already has an 'anyAttribute', so this one is not drawn.", _markup.PlaceOf(node));
				}

				return true;
			default:
				return node.LocalName == "assert";
		}
	}

	/// <summary>The name of a local element or attribute, which is the one its <c>ref</c> gives when it has one, or <c>null</c> with an error.</summary>
	private string? Named(MarkupNode node, XsdKind kind, out XsdReference? reference)
	{
		reference = Reference(node, "ref", kind);
		var name = Name(node);
		if (reference is null)
		{
			if (name is null)
			{
				Error($"The '{node.LocalName}' needs a 'name' or a 'ref'.", _markup.PlaceOf(node));
			}

			return name;
		}

		if (name is not null)
		{
			Warn($"The '{node.LocalName}' has both a 'name' and a 'ref', so the name does nothing.", _markup.NamePlaceOf(node, node.Attribute("name")!));
		}

		if (node.Attribute("type") is { } type)
		{
			Warn($"The '{node.LocalName}' has the type of what its 'ref' names, so this one does nothing.", _markup.NamePlaceOf(node, type));
		}

		Children(node, "only an annotation, because it has a 'ref'");
		return reference.Name;
	}

	private XsdReference? NeededReference(MarkupNode node, XsdKind kind)
	{
		var reference = Reference(node, "ref", kind);
		if (reference is null)
		{
			Error($"The '{node.LocalName}' needs the attribute 'ref' here.", _markup.PlaceOf(node));
		}

		return reference;
	}

	private XsdWildcard Wildcard(MarkupNode node)
	{
		Children(node, "only an annotation");
		var process = Token(node, "processContents") ?? "strict";
		if (process is not ("strict" or "lax" or "skip"))
		{
			Warn("Expected 'strict', 'lax' or 'skip' for 'processContents'.", _markup.PlaceOf(node, node.Attribute("processContents")!));
			process = "strict";
		}

		return new XsdWildcard(_markup.PlaceOf(node))
		{
			Description = Description(node),
			Namespaces = Token(node, "namespace") ?? "##any",
			NotNamespaces = Token(node, "notNamespace"),
			Process = process,
		};
	}

	private XsdGroup GroupOf(MarkupNode node, string name)
	{
		Attributes(node, "name id");
		var group = new XsdGroup(name, _markup.PlaceOf(node)) { Description = Description(node) };
		MarkupNode? content = null;
		var children = Children(node);
		foreach (var child in children)
		{
			if (child.LocalName is not ("all" or "choice" or "sequence"))
			{
				Misplaced(child, node, "all, choice and sequence");
			}
			else if (IsOnly(ref content, child, node))
			{
				group.Particle = Particle(child, node, isNamed: true);
			}
		}

		if (children.Count == 0)
		{
			Error($"The group '{name}' holds none of all, choice and sequence.", group.Place);
		}

		return group;
	}

	private XsdAttributeGroup AttributeGroupOf(MarkupNode node, string name)
	{
		Attributes(node, "name id");
		var group = new XsdAttributeGroup(name, _markup.PlaceOf(node)) { Description = Description(node) };
		foreach (var child in Children(node))
		{
			if (child.LocalName == "assert" || !AttributePart(child, group.Attributes))
			{
				Misplaced(child, node, AttributeNames);
			}
		}

		return group;
	}

	/// <summary>A part of a type's content, or <c>null</c> for one that occurs 0 times or has an error.</summary>
	/// <param name="isNamed">Whether <paramref name="parent"/> is a named group, whose content does not say how often it occurs.</param>
	private XsdParticle? Particle(MarkupNode node, MarkupNode parent, bool isNamed)
	{
		var place = _markup.PlaceOf(node);
		XsdParticle particle;
		switch (node.LocalName)
		{
			case "element":
				Attributes(node, "name ref type minOccurs maxOccurs default fixed nillable block form targetNamespace id");
				if (Named(node, XsdKind.Element, out var reference) is not { } name)
				{
					return null;
				}

				particle = new XsdParticle(XsdParticleKind.Element, place) { Reference = reference, Element = reference is null ? ElementOf(node, name) : null };
				break;
			case "group":
				Attributes(node, "ref minOccurs maxOccurs id");
				Children(node, "only an annotation");
				if (NeededReference(node, XsdKind.Group) is not { } group)
				{
					return null;
				}

				particle = new XsdParticle(XsdParticleKind.Group, place) { Reference = group };
				break;
			case "any":
				Attributes(node, "namespace notNamespace notQName processContents minOccurs maxOccurs id");
				particle = new XsdParticle(XsdParticleKind.Any, place) { Wildcard = Wildcard(node) };
				break;
			case "sequence" or "choice" or "all":
				Attributes(node, isNamed ? "id" : "minOccurs maxOccurs id");
				particle = new XsdParticle(
					node.LocalName == "sequence" ? XsdParticleKind.Sequence : node.LocalName == "choice" ? XsdParticleKind.Choice : XsdParticleKind.All,
					place);
				foreach (var child in Children(node))
				{
					if (Particle(child, node, isNamed: false) is { } item)
					{
						particle.Items.Add(item);
					}
				}

				break;
			default:
				Misplaced(node, parent, ParticleNames);
				return null;
		}

		particle.Description = particle.Element is { } element ? element.Description : particle.Wildcard is { } wildcard ? wildcard.Description : Description(node);
		if (!isNamed)
		{
			particle.MinOccurs = Occurs(node, "minOccurs");
			particle.MaxOccurs = Occurs(node, "maxOccurs");
			if (IsMore(particle.MinOccurs, particle.MaxOccurs))
			{
				Warn(
					$"The '{node.LocalName}' occurs at least {particle.MinOccurs} times and at most {particle.MaxOccurs}, which is less.",
					node.Attribute("minOccurs") is { } least ? _markup.PlaceOf(node, least) : place);
			}
		}

		return particle.MaxOccurs == "0" ? null : particle;
	}

	/// <summary>A number of times in digits without a leading zero, or <see cref="XsdParticle.Unbounded"/>. One that cannot be read is a warning, and 1 is taken.</summary>
	private string Occurs(MarkupNode node, string name)
	{
		if (node.Attribute(name) is not { } attribute)
		{
			return "1";
		}

		var value = attribute.Value.Trim();
		if (name == "maxOccurs" && value == XsdParticle.Unbounded)
		{
			return value;
		}

		var digits = value.StartsWith('+') ? value[1..] : value;
		if (digits.Length == 0 || digits.AsSpan().IndexOfAnyExceptInRange('0', '9') >= 0)
		{
			Warn(
				name == "maxOccurs" ? "Expected a whole number or 'unbounded' for 'maxOccurs', so 1 is taken." : "Expected a whole number for 'minOccurs', so 1 is taken.",
				_markup.PlaceOf(node, attribute));
			return "1";
		}

		digits = digits.TrimStart('0');
		return digits.Length == 0 ? "0" : digits;
	}

	private static bool IsMore(string least, string most) =>
		most != XsdParticle.Unbounded && (least.Length != most.Length ? least.Length > most.Length : string.CompareOrdinal(least, most) > 0);
}
