using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>
/// Maps an XML Schema onto a <see cref="LevelTree"/>. The top level lists the global elements and then the named types.
/// Each named type, group and attribute group, and each global element with a type in place, is a definition that rows
/// refer to, so a type that holds itself goes back up. docs/xsd.md gives the rows of each level.
/// </summary>
internal sealed partial class XsdLevels
{
	/// <summary>The badge of a name that nothing defines.</summary>
	public const string NotDefined = "not defined";

	/// <summary>The badge of a name that another file defines, which STM does not read.</summary>
	public const string OtherFile = "other file";

	private const string Separator = " · ";

	/// <summary>The most characters of a value or of a list of names that a row shows.</summary>
	private const int LongText = 120;

	/// <summary>The most rows a row stands under. A group that would stand deeper opens a level of its own.</summary>
	private const int MaxNesting = 2;

	private readonly XsdSchema _schema;

	// The names of the elements that may stand in for an element, by its name.
	private readonly Dictionary<string, List<string>> _substitutes = new(StringComparer.Ordinal);

	public XsdLevels(XsdSchema schema)
	{
		_schema = schema;
		foreach (var element in schema.Elements.Items)
		{
			foreach (var reference in element.Substitutes)
			{
				if (schema.Elements.Find(reference) is not { } head)
				{
					continue;
				}

				if (!_substitutes.TryGetValue(head.Id, out var names))
				{
					names = [];
					_substitutes.Add(head.Id, names);
				}

				names.Add(element.Name);
			}
		}
	}

	public static LevelTree Build(XsdDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var levels = new XsdLevels(document.Schema);
		var tree = new LevelTree(levels.Root());
		levels.Define(tree);
		return tree;
	}

	/// <summary>Adds the definitions that the rows refer to.</summary>
	public void Define(LevelTree tree)
	{
		// The space in each key but a type's keeps it apart from the names of types.
		foreach (var type in _schema.Types.Items)
		{
			if (HasLevel(type))
			{
				Define(tree, type.Id, () => TypeLevel(type, type.Name, null));
			}
		}

		foreach (var element in _schema.Elements.Items)
		{
			if (element.Type?.Type is { } type && HasLevel(type))
			{
				Define(tree, KeyOf(element), () => TypeLevel(type, element.Name, element.Description));
			}
		}

		foreach (var group in _schema.Groups.Items)
		{
			Define(tree, KeyOf(group), () => GroupLevel(group));
		}

		foreach (var group in _schema.AttributeGroups.Items)
		{
			Define(tree, KeyOf(group), () => AttributeGroupLevel(group));
		}
	}

	// A name that XML Schema does not allow may hold the space of a key, and the first definition of a key is kept.
	private static void Define(LevelTree tree, string key, Func<Level> build)
	{
		if (!tree.Defines(key))
		{
			tree.Define(key, build);
		}
	}

	private static string KeyOf(XsdElement element) => "element " + element.Id;

	private static string KeyOf(XsdGroup group) => "group " + group.Id;

	private static string KeyOf(XsdAttributeGroup group) => "attributeGroup " + group.Id;

	/// <summary>Whether a type has more to show than its name: any but a complex type with no content.</summary>
	private static bool HasLevel(XsdType type) =>
		!type.IsComplex || type.Derivation != XsdDerivation.None || type.Particle is not null
		|| type.Attributes.Items.Count > 0 || type.Attributes.Groups.Count > 0 || type.Attributes.Any is not null;

	/// <summary>The top level, which lists the components of every schema.</summary>
	public Level Root()
	{
		var rows = new List<LevelRow>();
		foreach (var element in _schema.Elements.Items)
		{
			rows.Add(ElementRow(element, element.Id, element.Description, null, 0));
		}

		foreach (var type in _schema.Types.Items)
		{
			rows.Add(new LevelRow
			{
				Name = type.Id,
				Key = _schema.Elements.HasId(type.Id) ? "type " + type.Id : null,
				Chips = Chips(type, type.Id),
				Badges = type.IsAbstract ? [Badge("abstract", type.Id, LevelTone.Grey)] : [],
				Type = WordOf(type),
				Preview = Join(DerivationText(type), TextOf(type.Description) ?? NamesOf(type.Particle)),
				Reference = HasLevel(type) ? type.Id : null,
			});
		}

		foreach (var group in _schema.Groups.Items)
		{
			rows.Add(new LevelRow { Name = KeyOf(group), Preview = Join(NamesOf(group.Particle), TextOf(group.Description)), Reference = KeyOf(group) });
		}

		foreach (var group in _schema.AttributeGroups.Items)
		{
			rows.Add(new LevelRow { Name = KeyOf(group), Preview = Join(NamesOf(group.Attributes), TextOf(group.Description)), Reference = KeyOf(group) });
		}

		foreach (var attribute in _schema.Attributes.Items)
		{
			rows.Add(AttributeRow(attribute, 0));
		}

		return new Level
		{
			Title = "XML Schema",
			Crumb = "Schema",
			Note = Join(NamespacesText(), TextOf(_schema.Description)),
			Rows = rows,
		};
	}

	private string? NamespacesText()
	{
		var text = new StringBuilder();
		foreach (var space in _schema.Namespaces)
		{
			text.Append(text.Length == 0 || space.Length == 0 ? "" : ", ").Append(space);
		}

		return text.Length == 0 ? null : Short(text.ToString());
	}

	/// <param name="around">The description of the element or the attribute that the type stands in, for a type without one.</param>
	private Level TypeLevel(XsdType type, string title, string? around)
	{
		var rows = new List<LevelRow>();
		if (type.IsComplex)
		{
			AddComplex(rows, type);
		}
		else
		{
			AddSimple(rows, type);
		}

		return new Level
		{
			Title = title,
			Note = Join(type.IsAbstract ? "abstract" : null, Join(type.IsMixed ? "text may stand between the elements" : null, TextOf(type.Description ?? around))),
			Rows = rows,
		};
	}

	private Level GroupLevel(XsdGroup group)
	{
		var rows = new List<LevelRow>();
		AddParticle(rows, group.Particle, 0, XsdParticleKind.Sequence);
		return new Level { Title = KeyOf(group), Note = TextOf(group.Description), Rows = rows };
	}

	private Level AttributeGroupLevel(XsdAttributeGroup group)
	{
		var rows = new List<LevelRow>();
		AddAttributes(rows, group.Attributes, 0, null);
		return new Level { Title = KeyOf(group), Note = TextOf(group.Description), Rows = rows };
	}

	/// <summary>Adds the base a simple type restricts or the types it is made of, its facets, and then its enumeration as one choice.</summary>
	private void AddSimple(List<LevelRow> rows, XsdType type)
	{
		switch (type.Derivation)
		{
			case XsdDerivation.List:
				rows.Add(UseRow("list of ", type.Item, 0));
				break;
			case XsdDerivation.Union:
				rows.Add(new LevelRow { Name = "union", Preview = "one of these" });
				var number = 0;
				foreach (var member in type.Members)
				{
					number += member.Type is null ? 0 : 1;
					rows.Add(member.Type is { } inner ? UseRow($"type {number}", member, TextOf(inner), 1) : UseRow("", member, 1));
				}

				break;
			default:
				rows.Add(UseRow("restricts ", type.Base, 0));
				break;
		}

		AddFacets(rows, type, 0);
	}

	private static void AddFacets(List<LevelRow> rows, XsdType type, int nesting)
	{
		foreach (var facet in type.Facets)
		{
			rows.Add(new LevelRow
			{
				Name = facet.Name,
				Nesting = nesting,
				Badges = facet.IsFixed ? [new LevelMark("fixed", LevelTone.Grey)] : [],
				Preview = Join(ValueText(facet.Value), TextOf(facet.Description)),
			});
		}

		if (type.Enumeration.Count == 0)
		{
			return;
		}

		rows.Add(new LevelRow { Name = "enumeration", Nesting = nesting, Preview = "one of these" });
		foreach (var value in type.Enumeration)
		{
			rows.Add(new LevelRow { Name = ValueText(value.Value), Nesting = nesting + 1, Preview = TextOf(value.Description) });
		}
	}

	/// <summary>The row of a type that a simple type is made from, named by <paramref name="word"/> and then the type's name.</summary>
	private LevelRow UseRow(string word, XsdTypeUse? use, int nesting) =>
		use?.Type is { } type ? UseRow(word.TrimEnd(), use, TextOf(type), nesting) : UseRow(word + TypeText(use), use, null, nesting);

	private LevelRow UseRow(string name, XsdTypeUse? use, string? text, int nesting) => new()
	{
		Name = name,
		Nesting = nesting,
		Chips = Chips(Resolve(use), name),
		Badges = OutsideBadges(use?.Reference, use?.Reference is not { } reference || Find(reference) is not null),
		Type = text,
		Reference = ReferenceOf(use),
		Child = ChildOf(use, name, null),
	};

	/// <summary>
	/// Adds the rows of a complex type: those of each type it extends, the farthest first as a document has them, each
	/// under a row with its name, and then its own.
	/// </summary>
	private void AddComplex(List<LevelRow> rows, XsdType type)
	{
		var above = new List<XsdReference>();
		var each = type;
		while (each.Derivation == XsdDerivation.Extension && each.Base?.Reference is { } name && Find(name) is { IsComplex: true } found)
		{
			above.Add(name);
			each = found;
		}

		for (var i = above.Count - 1; i >= 0; i--)
		{
			var extended = Find(above[i])!;
			rows.Add(BaseRow("extends ", above[i], 0));
			AddOwn(rows, extended, 1);
		}

		AddOwn(rows, type, 0);
	}

	private LevelRow BaseRow(string word, XsdReference name, int nesting)
	{
		var type = Find(name);
		return new LevelRow
		{
			Name = word + name.Text,
			Nesting = nesting,
			Badges = OutsideBadges(name, type is not null),
			Preview = TextOf(type?.Description),
			Reference = type is not null && HasLevel(type) ? type.Id : null,
		};
	}

	/// <summary>Adds what a complex type has besides the content of the types it extends: its attributes, and then its text or its elements.</summary>
	private void AddOwn(List<LevelRow> rows, XsdType type, int nesting)
	{
		var text = type.HasSimpleContent ? SimpleBase(type) : null;
		if (type.Base?.Reference is { } name && !IsAnyType(name))
		{
			var found = Find(name);
			if (type.Derivation == XsdDerivation.Restriction)
			{
				rows.Add(BaseRow("restricts ", name, nesting));
				AddInherited(rows, type, nesting + 1);
			}
			else if (found is not { IsComplex: true } && !(type.HasSimpleContent && (found is not null || XsdReader.IsStandard(name))))
			{
				rows.Add(BaseRow("extends ", name, nesting));
			}
		}

		AddAttributes(rows, type.Attributes, nesting, null);

		// A type that extends one with a text has its text there.
		if (type.HasSimpleContent && (type.Derivation == XsdDerivation.Restriction || (text is not null && ReferenceEquals(text, type.Base))))
		{
			const string Name = "text()";
			rows.Add(new LevelRow
			{
				Name = Name,
				Nesting = nesting,
				Chips = type.Enumeration.Count > 0 ? [] : Chips(Resolve(text), Name),
				Badges = OutsideBadges(text?.Reference, text?.Reference is not { } reference || Find(reference) is not null),
				Type = text is null ? null : TypeText(text),
				Reference = ReferenceOf(text),
				Child = ChildOf(text, Name, null),
			});
			AddFacets(rows, type, nesting + 1);
		}

		AddParticle(rows, type.Particle, nesting, XsdParticleKind.Sequence);
	}

	/// <summary>The simple type of the text that a complex type with simple content holds, or <c>null</c> when it is in another file.</summary>
	private XsdTypeUse? SimpleBase(XsdType type)
	{
		var each = type;
		while (true)
		{
			if (each.Content is { } content)
			{
				return content;
			}

			if (each.Base?.Reference is not { } name)
			{
				return null;
			}

			if (Find(name) is not { } found)
			{
				return XsdReader.IsStandard(name) ? each.Base : null;
			}

			if (!found.IsComplex)
			{
				return each.Base;
			}

			each = found;
		}
	}

	/// <summary>Adds the attributes that a restriction keeps from the types above it, without those it gives again or prohibits.</summary>
	private void AddInherited(List<LevelRow> rows, XsdType type, int nesting)
	{
		var taken = new HashSet<string>(StringComparer.Ordinal);
		foreach (var attribute in AllOf(type.Attributes))
		{
			taken.Add(KeyOf(attribute));
		}

		var each = type;
		while (each.Base?.Reference is { } name && Find(name) is { IsComplex: true } found)
		{
			AddAttributes(rows, found.Attributes, nesting, taken);
			each = found;
		}
	}

	/// <param name="taken">The attributes that a type below has, which are left out and added to, or <c>null</c> to add a row for every one.</param>
	private void AddAttributes(List<LevelRow> rows, XsdAttributes attributes, int nesting, HashSet<string>? taken)
	{
		foreach (var attribute in attributes.Items)
		{
			if (taken is null || (taken.Add(KeyOf(attribute)) && attribute.Use != XsdUse.Prohibited))
			{
				rows.Add(AttributeRow(attribute, nesting));
			}
		}

		foreach (var reference in attributes.Groups)
		{
			var group = _schema.AttributeGroups.Find(reference);
			if (taken is not null && group is not null)
			{
				var all = AllOf(group.Attributes);
				if (HoldsAny(all, taken))
				{
					// The type below changes a part of the group, so the rest stands without it.
					foreach (var attribute in all)
					{
						if (taken.Add(KeyOf(attribute)) && attribute.Use != XsdUse.Prohibited)
						{
							rows.Add(AttributeRow(attribute, nesting));
						}
					}

					continue;
				}

				foreach (var attribute in all)
				{
					taken.Add(KeyOf(attribute));
				}
			}

			rows.Add(new LevelRow
			{
				Name = "attributeGroup " + reference.Text,
				Nesting = nesting,
				Badges = OutsideBadges(reference, group is not null),
				Preview = group is null ? null : Join(NamesOf(group.Attributes), TextOf(group.Description)),
				Reference = group is null ? null : KeyOf(group),
			});
		}

		// A restriction does not keep the wildcard of its base.
		if (taken is null && attributes.Any is { } any)
		{
			rows.Add(WildcardRow("any attribute", any, null, nesting));
		}
	}

	private static bool HoldsAny(List<XsdAttribute> attributes, HashSet<string> taken)
	{
		foreach (var attribute in attributes)
		{
			if (taken.Contains(KeyOf(attribute)))
			{
				return true;
			}
		}

		return false;
	}

	private static string KeyOf(XsdAttribute attribute) => attribute.Reference?.Key ?? attribute.Name;

	/// <summary>The attributes, and then those of their groups and of the groups in them, each group once.</summary>
	private List<XsdAttribute> AllOf(XsdAttributes attributes)
	{
		var all = new List<XsdAttribute>(attributes.Items);
		var groups = new List<XsdReference>(attributes.Groups);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < groups.Count; i++)
		{
			if (_schema.AttributeGroups.Find(groups[i]) is { } group && seen.Add(group.Id))
			{
				all.AddRange(group.Attributes.Items);
				groups.AddRange(group.Attributes.Groups);
			}
		}

		return all;
	}

	private LevelRow AttributeRow(XsdAttribute attribute, int nesting)
	{
		var reference = attribute.Reference;
		var declared = reference is null ? attribute : _schema.Attributes.Find(reference);
		var name = "@" + (reference?.Text ?? (attribute.Id.Length > 0 ? attribute.Id : attribute.Name));
		var badges = OutsideBadges(reference, declared is not null);
		if (attribute.Use == XsdUse.Prohibited)
		{
			badges.Add(new LevelMark("prohibited", LevelTone.Red));
		}

		var type = declared?.Type;
		var given = attribute.Default is null && attribute.Fixed is null && declared is not null ? declared : attribute;
		if (type?.Reference is { } typeName)
		{
			badges.AddRange(OutsideBadges(typeName, Find(typeName) is not null));
		}

		return new LevelRow
		{
			Name = name,
			Nesting = nesting,
			Chips = Chips(Resolve(type), name),
			Badges = badges,
			Type = type is not null ? TypeText(type) : declared is null || attribute.Use == XsdUse.Prohibited ? null : "anySimpleType",
			Preview = Join(GivenText(given.Default, given.Fixed), TextOf(attribute.Description ?? declared?.Description)),
			Flags = attribute.Use == XsdUse.Required ? LevelRowFlags.Required : LevelRowFlags.None,
			Reference = ReferenceOf(type),
			Child = ChildOf(type, name, attribute.Description ?? declared?.Description),
		};
	}

	/// <summary>The type of a name in this source, or <c>null</c>.</summary>
	private XsdType? Find(XsdReference name) => _schema.Types.Find(name);

	private XsdType? Resolve(XsdTypeUse? use) => use?.Type ?? (use?.Reference is { } name ? Find(name) : null);

	private string? ReferenceOf(XsdTypeUse? use) => use?.Reference is { } name && Find(name) is { } type && HasLevel(type) ? type.Id : null;

	private Func<Level>? ChildOf(XsdTypeUse? use, string title, string? around) =>
		use?.Type is { } type && HasLevel(type) ? () => TypeLevel(type, title, around) : null;
}
