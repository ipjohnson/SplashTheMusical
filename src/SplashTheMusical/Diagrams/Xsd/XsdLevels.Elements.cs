using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Xsd;

/// <content>The rows of elements and of the groups they stand in, and the texts that every row shares.</content>
internal sealed partial class XsdLevels
{
	/// <summary>
	/// Adds the rows of a part of a type's content. A group of one part, a sequence in a sequence and a choice in a choice
	/// say nothing that the group around them does not, so they are only the rows of their parts. Any other group is a row
	/// with its parts under it.
	/// </summary>
	/// <param name="within">The kind of the group around the part, which is a sequence at the top of a type.</param>
	private void AddParticle(List<LevelRow> rows, XsdParticle? particle, int nesting, XsdParticleKind within)
	{
		if (particle is null)
		{
			return;
		}

		switch (particle.Kind)
		{
			case XsdParticleKind.Element:
				rows.Add(ElementRow(particle, nesting));
				return;
			case XsdParticleKind.Any:
				rows.Add(WildcardRow("any element", particle.Wildcard!, OccursText(particle), nesting));
				return;
			case XsdParticleKind.Group:
				var reference = particle.Reference!;
				var group = _schema.Groups.Find(reference);
				rows.Add(new LevelRow
				{
					Name = "group " + reference.Text,
					Number = OccursText(particle),
					Nesting = nesting,
					Badges = OutsideBadges(reference, group is not null),
					Preview = Join(NamesOf(group?.Particle), TextOf(particle.Description ?? group?.Description)),
					Reference = group is null ? null : KeyOf(group),
				});
				return;
		}

		if (particle.Items.Count == 0)
		{
			return;
		}

		if (particle.MinOccurs == "1" && particle.MaxOccurs == "1"
			&& (particle.Items.Count == 1 || (particle.Kind == within && within != XsdParticleKind.All)))
		{
			AddItems(rows, particle, nesting, within);
			return;
		}

		var word = WordOf(particle.Kind);
		if (nesting < MaxNesting)
		{
			rows.Add(new LevelRow { Name = word, Number = OccursText(particle), Nesting = nesting, Preview = Join(MeaningOf(particle), TextOf(particle.Description)) });
			AddItems(rows, particle, nesting + 1, particle.Kind);
			return;
		}

		// Only such rows have a key here. Its number tells them apart, and the space keeps it apart from an element's name.
		var number = 1;
		foreach (var row in rows)
		{
			number += row.Key is not null && row.Name == word ? 1 : 0;
		}

		rows.Add(new LevelRow
		{
			Name = word,
			Key = $"{word} {number}",
			Number = OccursText(particle),
			Nesting = nesting,
			Preview = Join(NamesOf(particle), TextOf(particle.Description)),
			Child = () => PartLevel(particle, word),
		});
	}

	private void AddItems(List<LevelRow> rows, XsdParticle group, int nesting, XsdParticleKind within)
	{
		foreach (var item in group.Items)
		{
			AddParticle(rows, item, nesting, within);
		}
	}

	/// <summary>The level of a group that stands too deep for the level it is on.</summary>
	private Level PartLevel(XsdParticle group, string word)
	{
		var rows = new List<LevelRow>();
		AddItems(rows, group, 0, group.Kind);
		return new Level { Title = word, Note = Join(MeaningOf(group), TextOf(group.Description)), Rows = rows };
	}

	private static string WordOf(XsdParticleKind kind) => kind switch
	{
		XsdParticleKind.Choice => "choice",
		XsdParticleKind.All => "all",
		_ => "sequence",
	};

	private static string MeaningOf(XsdParticle group) => group.Kind switch
	{
		XsdParticleKind.Choice => group.MaxOccurs == "1" ? "one of these" : "one of these each time",
		XsdParticleKind.All => "in any order",
		_ => "in this order",
	};

	private LevelRow ElementRow(XsdParticle particle, int nesting)
	{
		if (particle.Element is { } own)
		{
			return ElementRow(own, own.Name, own.Description, particle, nesting);
		}

		var reference = particle.Reference!;
		return _schema.Elements.Find(reference) is { } element
			? ElementRow(element, reference.Text, particle.Description ?? element.Description, particle, nesting)
			: new LevelRow
			{
				Name = reference.Text,
				Number = OccursText(particle),
				Nesting = nesting,
				Badges = OutsideBadges(reference, false),
				Preview = TextOf(particle.Description),
			};
	}

	/// <param name="name">The name as the place that uses the element writes it.</param>
	/// <param name="particle">Where the element stands in a type, or <c>null</c> for its row on the top level.</param>
	private LevelRow ElementRow(XsdElement element, string name, string? description, XsdParticle? particle, int nesting)
	{
		var owner = OwnerOfType(element);
		var use = owner.Type;
		var isGlobal = owner.Id.Length > 0;
		var badges = particle is null ? [Badge("element", name, LevelTone.Blue)] : new List<LevelMark>();
		if (element.IsAbstract)
		{
			badges.Add(Badge("abstract", name, LevelTone.Grey));
		}

		if (use?.Reference is { } typeName)
		{
			badges.AddRange(OutsideBadges(typeName, Find(typeName) is not null));
		}

		return new LevelRow
		{
			Name = name,
			Number = particle is null ? null : OccursText(particle),
			Nesting = nesting,
			Chips = Chips(Resolve(use), name),
			Badges = badges,
			Type = TypeText(use),
			Preview = Join(Join(GivenText(element.Default, element.Fixed), SubstitutionText(element)), TextOf(description)),
			Flags = element.IsNillable ? LevelRowFlags.Nullable : LevelRowFlags.None,
			Reference = isGlobal ? ReferenceOf(owner) : ReferenceOf(use),
			Child = isGlobal ? null : ChildOf(use, element.Name, description),
		};
	}

	/// <summary>The level that an element at the top of a schema opens: its type's, or its own for a type in place.</summary>
	private string? ReferenceOf(XsdElement element) =>
		element.Type?.Type is { } type ? HasLevel(type) ? KeyOf(element) : null : ReferenceOf(element.Type);

	/// <summary>The row of a part of a WSDL message, which opens the element or the type that <paramref name="reference"/> names.</summary>
	/// <param name="key">The text a focus names the row by, or <c>null</c> for <paramref name="name"/>.</param>
	public LevelRow PartRow(string name, string? key, XsdReference reference, bool isElement, string? description)
	{
		var element = isElement ? _schema.Elements.Find(reference) : null;
		var owner = element is null ? null : OwnerOfType(element);
		var type = isElement ? Resolve(owner?.Type) : Find(reference);
		var badges = isElement ? [Badge("element", name, LevelTone.Blue)] : new List<LevelMark>();
		badges.AddRange(OutsideBadges(reference, element is not null || type is not null));
		if (owner?.Type?.Reference is { } typeName)
		{
			badges.AddRange(OutsideBadges(typeName, type is not null));
		}

		return new LevelRow
		{
			Name = name,
			Key = key,
			Chips = Chips(type, name),
			Badges = badges,
			Type = reference.Text,
			Preview = TextOf(description ?? element?.Description ?? type?.Description) ?? NamesOf(type?.Particle),
			Reference = owner is not null ? ReferenceOf(owner) : type is not null && HasLevel(type) ? type.Id : null,
		};
	}

	/// <summary>The element whose type <paramref name="element"/> has: itself, or for one without a type the head of its substitution group.</summary>
	private XsdElement OwnerOfType(XsdElement element)
	{
		var each = element;
		for (var i = 0; each.Type is null && i < _schema.Elements.Items.Count; i++)
		{
			if (each.Substitutes.Count == 0 || _schema.Elements.Find(each.Substitutes[0]) is not { } head)
			{
				break;
			}

			each = head;
		}

		return each;
	}

	private string? SubstitutionText(XsdElement element)
	{
		string? text = null;
		if (element.Substitutes.Count > 0)
		{
			var names = new StringBuilder("substitute for ");
			for (var i = 0; i < element.Substitutes.Count; i++)
			{
				names.Append(i == 0 ? "" : ", ").Append(element.Substitutes[i].Text);
			}

			text = Short(names.ToString());
		}

		return element.Id.Length > 0 && _substitutes.TryGetValue(element.Id, out var others)
			? Join(text, Short("substitutes: " + string.Join(", ", others)))
			: text;
	}

	private static LevelRow WildcardRow(string name, XsdWildcard any, string? number, int nesting) => new()
	{
		Name = name,
		Number = number,
		Nesting = nesting,
		Preview = Join(
			Join(any.NotNamespaces is { } not ? "not " + not : any.Namespaces == "##any" ? null : any.Namespaces, any.Process == "strict" ? null : any.Process),
			TextOf(any.Description)),
	};

	/// <summary>How often a part may occur, such as <c>1</c>, <c>0..1</c> or <c>1..*</c>.</summary>
	private static string OccursText(XsdParticle particle)
	{
		if (particle.MinOccurs == particle.MaxOccurs)
		{
			return Digits(particle.MinOccurs);
		}

		return $"{Digits(particle.MinOccurs)}..{(particle.MaxOccurs == XsdParticle.Unbounded ? "*" : Digits(particle.MaxOccurs))}";
	}

	// XML Schema sets no most digits, and the column of a level is as wide as its longest number.
	private static string Digits(string number) => number.Length > 6 ? number[..6] + "…" : number;

	/// <summary>The names of the elements of a part as one text, such as <c>placed, sent</c> or <c>card | voucher</c>, or <c>null</c> for none.</summary>
	private static string? NamesOf(XsdParticle? particle)
	{
		if (particle is null)
		{
			return null;
		}

		var text = new StringBuilder();
		AddNames(text, particle);
		return text.Length == 0 ? null : Short(text.ToString());
	}

	private static void AddNames(StringBuilder text, XsdParticle particle)
	{
		switch (particle.Kind)
		{
			case XsdParticleKind.Element:
				text.Append(particle.Element?.Name ?? particle.Reference!.Text);
				return;
			case XsdParticleKind.Any:
				text.Append("any element");
				return;
			case XsdParticleKind.Group:
				text.Append("group ").Append(particle.Reference!.Text);
				return;
		}

		var isFirst = true;
		foreach (var item in particle.Items)
		{
			if (text.Length > LongText)
			{
				return;
			}

			if (!isFirst)
			{
				text.Append(particle.Kind == XsdParticleKind.Choice ? " | " : ", ");
			}

			isFirst = false;
			var isGroup = item.Items.Count > 1;
			text.Append(isGroup ? "(" : "");
			AddNames(text, item);
			text.Append(isGroup ? ")" : "");
		}
	}

	private static string? NamesOf(XsdAttributes attributes)
	{
		var text = new StringBuilder();
		foreach (var attribute in attributes.Items)
		{
			text.Append(text.Length == 0 ? "@" : ", @").Append(attribute.Reference?.Text ?? attribute.Name);
		}

		foreach (var group in attributes.Groups)
		{
			text.Append(text.Length == 0 ? "" : ", ").Append("attributeGroup ").Append(group.Text);
		}

		return text.Length == 0 ? null : Short(text.ToString());
	}

	private static string WordOf(XsdType type) => type.IsComplex ? "complexType" : "simpleType";

	/// <summary>The type as a row shows it: its name as the schema writes it, or what a type in place is made from.</summary>
	private static string TypeText(XsdTypeUse? use)
	{
		if (use?.Reference is { } name)
		{
			return name.Text;
		}

		return use?.Type is { } type ? TextOf(type) : "anyType";
	}

	private static string TextOf(XsdType type) =>
		!type.IsComplex && type.Derivation == XsdDerivation.Restriction ? TypeText(type.Base) : DerivationText(type) ?? WordOf(type);

	/// <summary>What a type is made from, such as <c>extends shop:Line</c>, or <c>null</c> for a complex type with its own content alone.</summary>
	private static string? DerivationText(XsdType type)
	{
		switch (type.Derivation)
		{
			case XsdDerivation.Extension:
				return "extends " + TypeText(type.Base);
			case XsdDerivation.Restriction:
				return type.Base?.Reference is { } name && IsAnyType(name) ? null : "restricts " + TypeText(type.Base);
			case XsdDerivation.List:
				return "list of " + TypeText(type.Item);
			case XsdDerivation.Union:
				var text = new StringBuilder("union of ");
				for (var i = 0; i < type.Members.Count && text.Length <= LongText; i++)
				{
					text.Append(i == 0 ? "" : ", ").Append(TypeText(type.Members[i]));
				}

				return Short(text.ToString());
			default:
				return null;
		}
	}

	private static bool IsAnyType(XsdReference name) => name.NamespaceName == XsdReader.Namespace && name.Name == "anyType";

	/// <summary>The values of the enumeration of a type, or of the nearest type it restricts that has one, as chips of a row named <paramref name="name"/>.</summary>
	private List<LevelMark> Chips(XsdType? type, string name)
	{
		var each = type;
		while (each is not null && each.Enumeration.Count == 0 && each.Derivation is XsdDerivation.Restriction or XsdDerivation.Extension
			&& (each.HasSimpleContent || !each.IsComplex))
		{
			// A simple type has a simple base. Another one is a fault of the schema, and could lead back here.
			var next = Resolve(each.Content ?? each.Base);
			each = next is { IsComplex: true } && !each.IsComplex ? null : next;
		}

		var chips = new List<LevelMark>();
		if (each is not null)
		{
			foreach (var value in each.Enumeration)
			{
				chips.Add(chips.Count == 0 ? Badge(ValueText(value.Value), name, LevelTone.Neutral) : new LevelMark(ValueText(value.Value)));
			}
		}

		return chips;
	}

	/// <summary>A mark of a row named <paramref name="name"/>. A first mark with the text of the name would stand in the name's place, so a space keeps it apart.</summary>
	public static LevelMark Badge(string text, string name, LevelTone tone) => new(text == name ? text + " " : text, tone);

	/// <summary>The badge of a name that this source does not define, or none.</summary>
	public static List<LevelMark> OutsideBadges(XsdReference? name, bool isFound) =>
		name is null || isFound || XsdReader.IsStandard(name)
			? []
			: [name.IsMissing ? new LevelMark(NotDefined, LevelTone.Amber) : new LevelMark(OtherFile, LevelTone.Grey)];

	private static string? GivenText(string? standard, string? isFixed) =>
		isFixed is not null ? "always " + ValueText(isFixed) : standard is not null ? "= " + ValueText(standard) : null;

	/// <summary>A value on one line, in quotes when it is empty or has a space at an end, which a reader would not see.</summary>
	private static string ValueText(string value)
	{
		var line = value.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');
		return Short(line.Length == 0 || line[0] == ' ' || line[^1] == ' ' ? $"\"{line}\"" : line);
	}

	/// <summary>The first paragraph of a description as one line, or <c>null</c>.</summary>
	public static string? TextOf(string? description)
	{
		if (description is null)
		{
			return null;
		}

		var end = description.IndexOf("\n\n", StringComparison.Ordinal);
		return (end < 0 ? description : description[..end]).Replace('\n', ' ');
	}

	public static string Short(string text)
	{
		if (text.Length <= LongText)
		{
			return text;
		}

		return text[..(char.IsHighSurrogate(text[LongText - 1]) ? LongText - 1 : LongText)] + "…";
	}

	public static string? Join(string? first, string? second) =>
		first is not null && second is not null ? first + Separator + second : first ?? second;
}
