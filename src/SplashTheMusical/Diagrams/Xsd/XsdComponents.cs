using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>A component of an XML Schema as <see cref="XsdReader"/> read it, at the place of its tag in the source.</summary>
internal abstract class XsdComponent(string name, YamlSpan place)
{
	/// <summary>The name without a namespace. It is empty for a type that stands inside what uses it.</summary>
	public string Name { get; } = name;

	public YamlSpan Place { get; } = place;

	/// <summary>The text of the <c>documentation</c> of its annotation, with a line for each that has text, or <c>null</c>.</summary>
	public string? Description { get; set; }
}

/// <summary>A name that stands for a component, with its namespace from the prefixes that are declared where it is used.</summary>
internal sealed class XsdReference(string text, string namespaceName, string name, YamlSpan place)
{
	/// <summary>The name as the schema writes it, with its prefix.</summary>
	public string Text { get; } = text;

	/// <summary>The namespace, or an empty text for none.</summary>
	public string NamespaceName { get; } = namespaceName;

	/// <summary>The name without its prefix.</summary>
	public string Name { get; } = name;

	public YamlSpan Place { get; } = place;

	/// <summary>
	/// Whether the name stands for nothing in this source even when the source has a component of the name: its prefix is
	/// not declared, a <c>redefine</c> changes the component of another file, or a type is its own base.
	/// </summary>
	public bool IsOutside { get; set; }

	/// <summary>Whether a warning says that the name opens nothing, because no definition of it can be found here or in a file the schema names.</summary>
	public bool IsMissing { get; set; }

	public string Key => KeyOf(NamespaceName, Name);

	/// <summary>A name that is different for each pair of a namespace and a name, such as <c>{urn:shop}Order</c>.</summary>
	public static string KeyOf(string namespaceName, string name) => namespaceName.Length == 0 ? name : $"{{{namespaceName}}}{name}";
}

/// <summary>A type where it is used: by its name, or written in place.</summary>
internal sealed class XsdTypeUse(XsdReference? reference, XsdType? type)
{
	public XsdReference? Reference { get; } = reference;

	public XsdType? Type { get; } = type;
}

internal enum XsdDerivation
{
	/// <summary>A complex type with neither <c>complexContent</c> nor <c>simpleContent</c>.</summary>
	None,
	Restriction,
	Extension,
	List,
	Union,
}

/// <summary>A <c>complexType</c> or a <c>simpleType</c>.</summary>
internal sealed class XsdType(bool isComplex, string name, YamlSpan place) : XsdComponent(name, place)
{
	public bool IsComplex { get; } = isComplex;

	public XsdDerivation Derivation { get; set; }

	/// <summary>The type it restricts or extends.</summary>
	public XsdTypeUse? Base { get; set; }

	/// <summary>The type of a list's items.</summary>
	public XsdTypeUse? Item { get; set; }

	/// <summary>The types of a union, those of <c>memberTypes</c> first.</summary>
	public List<XsdTypeUse> Members { get; } = [];

	/// <summary>The values an <c>enumeration</c> allows, in their order.</summary>
	public List<XsdFacet> Enumeration { get; } = [];

	/// <summary>The other facets, in their order.</summary>
	public List<XsdFacet> Facets { get; } = [];

	public bool IsAbstract { get; set; }

	/// <summary>Whether text may stand between the child elements.</summary>
	public bool IsMixed { get; set; }

	/// <summary>Whether a complex type holds a value of a simple type and no child elements.</summary>
	public bool HasSimpleContent { get; set; }

	/// <summary>The simple type that a restriction of <c>simpleContent</c> gives the value in place.</summary>
	public XsdTypeUse? Content { get; set; }

	/// <summary>The child elements a complex type adds or keeps, without those of its base.</summary>
	public XsdParticle? Particle { get; set; }

	public XsdAttributes Attributes { get; } = new();
}

/// <summary>A facet of a simple type, such as <c>maxLength</c>. An <c>assertion</c> is none.</summary>
internal sealed class XsdFacet(string name, string value, YamlSpan place) : XsdComponent(name, place)
{
	public string Value { get; } = value;

	/// <summary>Whether a type that restricts this one may not change the facet.</summary>
	public bool IsFixed { get; init; }
}

/// <summary>An <c>element</c> that declares one and does not refer to one.</summary>
internal sealed class XsdElement(string name, YamlSpan place) : XsdComponent(name, place)
{
	/// <summary>The type, or <c>null</c> for an element that may hold anything, or what the head of its substitution group holds.</summary>
	public XsdTypeUse? Type { get; set; }

	public string? Default { get; init; }

	public string? Fixed { get; init; }

	public bool IsNillable { get; init; }

	public bool IsAbstract { get; init; }

	/// <summary>The elements it may stand in for. XML Schema 1.0 allows one.</summary>
	public List<XsdReference> Substitutes { get; init; } = [];
}

internal enum XsdParticleKind
{
	Element,
	Any,
	Group,
	Sequence,
	Choice,
	All,
}

/// <summary>A part of a complex type's content, with how often it occurs. One that occurs at most 0 times is left out.</summary>
internal sealed class XsdParticle(XsdParticleKind kind, YamlSpan place) : XsdComponent("", place)
{
	public const string Unbounded = "unbounded";

	public XsdParticleKind Kind { get; } = kind;

	/// <summary>The least number of times, in digits without a leading zero.</summary>
	public string MinOccurs { get; set; } = "1";

	/// <summary>The most times, in digits without a leading zero, or <see cref="Unbounded"/>.</summary>
	public string MaxOccurs { get; set; } = "1";

	/// <summary>The element that stands here, or <c>null</c> when <see cref="Reference"/> names it.</summary>
	public XsdElement? Element { get; set; }

	/// <summary>The element or the group that a <c>ref</c> names.</summary>
	public XsdReference? Reference { get; set; }

	/// <summary>What an <c>any</c> allows.</summary>
	public XsdWildcard? Wildcard { get; set; }

	/// <summary>The parts of a sequence, a choice or an <c>all</c>.</summary>
	public List<XsdParticle> Items { get; } = [];
}

/// <summary>An <c>any</c> or an <c>anyAttribute</c>.</summary>
internal sealed class XsdWildcard(YamlSpan place) : XsdComponent("", place)
{
	/// <summary>The namespaces it allows as the schema writes them, such as <c>##other</c>.</summary>
	public string Namespaces { get; init; } = "##any";

	/// <summary>The namespaces it does not allow, which XML Schema 1.1 adds, or <c>null</c>.</summary>
	public string? NotNamespaces { get; init; }

	/// <summary><c>strict</c>, <c>lax</c> or <c>skip</c>.</summary>
	public string Process { get; init; } = "strict";
}

/// <summary>The attributes of a complex type or of an attribute group.</summary>
internal sealed class XsdAttributes
{
	public List<XsdAttribute> Items { get; } = [];

	/// <summary>The attribute groups whose attributes it has too.</summary>
	public List<XsdReference> Groups { get; } = [];

	public XsdWildcard? Any { get; set; }
}

internal enum XsdUse
{
	Optional,
	Required,

	/// <summary>A restriction takes the attribute of its base away.</summary>
	Prohibited,
}

/// <summary>An <c>attribute</c>. One with a <see cref="Reference"/> has the name that the reference gives, and no type.</summary>
internal sealed class XsdAttribute(string name, YamlSpan place) : XsdComponent(name, place)
{
	public XsdReference? Reference { get; init; }

	/// <summary>The type, or <c>null</c> for any simple type.</summary>
	public XsdTypeUse? Type { get; set; }

	public XsdUse Use { get; init; }

	public string? Default { get; init; }

	public string? Fixed { get; init; }
}

/// <summary>A <c>group</c> of elements that types use by its name.</summary>
internal sealed class XsdGroup(string name, YamlSpan place) : XsdComponent(name, place)
{
	public XsdParticle? Particle { get; set; }
}

/// <summary>An <c>attributeGroup</c> that types use by its name.</summary>
internal sealed class XsdAttributeGroup(string name, YamlSpan place) : XsdComponent(name, place)
{
	public XsdAttributes Attributes { get; } = new();
}

/// <summary>The components of one kind that a schema gives a name, in the order of the source.</summary>
internal sealed class XsdTable<T> where T : XsdComponent
{
	// The index in _items of each name. InauguralSwim refuses an out value of T, so this holds no components.
	private readonly Dictionary<string, int> _byName = new(StringComparer.Ordinal);
	private readonly List<T> _items = [];

	public IReadOnlyList<T> Items => _items;

	/// <summary>Adds <paramref name="component"/>, or gives <c>false</c> when there is one of its name.</summary>
	public bool Add(T component)
	{
		if (!_byName.TryAdd(component.Name, _items.Count))
		{
			return false;
		}

		_items.Add(component);
		return true;
	}

	public T? Named(string name) => _byName.TryGetValue(name, out var index) ? _items[index] : null;
}

/// <summary>An XML Schema: what stands at its top, each kind of component by its name.</summary>
internal sealed class XsdSchema(string targetNamespace)
{
	/// <summary>The namespace of its components, or an empty text for none.</summary>
	public string TargetNamespace { get; } = targetNamespace;

	/// <summary>The text of the annotations before the first component, or <c>null</c>.</summary>
	public string? Description { get; set; }

	public XsdTable<XsdElement> Elements { get; } = new();

	public XsdTable<XsdAttribute> Attributes { get; } = new();

	public XsdTable<XsdType> Types { get; } = new();

	public XsdTable<XsdGroup> Groups { get; } = new();

	public XsdTable<XsdAttributeGroup> AttributeGroups { get; } = new();

	/// <summary>The component of <paramref name="table"/> that <paramref name="reference"/> stands for, or <c>null</c> when this source does not define it.</summary>
	public T? Find<T>(XsdTable<T> table, XsdReference reference) where T : XsdComponent =>
		reference.IsOutside || reference.NamespaceName != TargetNamespace ? null : table.Named(reference.Name);
}
