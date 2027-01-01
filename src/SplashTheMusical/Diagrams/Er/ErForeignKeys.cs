using System.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>The foreign key column that a relationship is about.</summary>
internal readonly struct ErForeignKey(bool atA, int column)
{
	/// <summary>Whether the column is in the relationship's first entity, and not in its second.</summary>
	public bool AtA { get; } = atA;

	/// <summary>The column's place in <see cref="ErDbEntity.Attributes"/>.</summary>
	public int Column { get; } = column;
}

/// <summary>
/// Finds the foreign key column of each relationship, where the names in the source show which one it is. A column is one
/// only with the key <c>FK</c>.
/// </summary>
/// <remarks>
/// <para>
/// A column names a table in three ways: with the table's name, as <c>customer_id</c> and <c>CUSTOMER</c>, with the name of
/// the table's primary key, as <c>sku</c>, and with the two after each other, as <c>car_plate</c>. A column with more words
/// before the table's name, as <c>billing_address_id</c> and <c>ADDRESS</c>, names it too, unless it is another table's
/// whole name. Case, separators and a plural do not count.
/// </para>
/// <para>
/// The relationship's label decides first, when it is the column's name or the words that the column has before the
/// table's. Without that the column is the one that is left for the one relationship that is left between the two
/// tables. Where two columns fit, or two relationships, none is picked.
/// </para>
/// </remarks>
internal static class ErForeignKeys
{
	/// <summary>The words after a table's name that say that the column refers to it.</summary>
	private static readonly string[] KeyWords = BuildKeyWords();

	private static readonly string[] LeadingWords = BuildLeadingWords();

	/// <summary>Names of primary keys that many tables have, so they name none.</summary>
	private static readonly string[] CommonKeys = BuildCommonKeys();

	private static string[] BuildKeyWords() => ["id", "key", "fk", "ref", "code", "uuid", "guid", "no", "nr", "num", "number"];

	private static string[] BuildLeadingWords() => ["fk", "id", "ref"];

	private static string[] BuildCommonKeys() => ["id", "key", "code", "uuid", "guid", "no", "nr", "num", "number", "name", "pk", "type", "date"];

	/// <summary>The column of each of the db's relationships, by its place, or <c>null</c> where the names do not show one.</summary>
	public static ErForeignKey?[] Of(ErDb db, Checkpoint checkpoint = default)
	{
		ArgumentNullException.ThrowIfNull(db);
		var found = new ErForeignKey?[db.Relationships.Count];
		var tables = new Dictionary<string, Table>(StringComparer.Ordinal);
		var names = new HashSet<string>(StringComparer.Ordinal);
		foreach (var entity in db.Entities)
		{
			checkpoint.Check();
			var table = new Table(entity);
			tables[entity.Id] = table;
			names.UnionWith(table.Names);
		}

		// The relationships between the same two tables share their columns.
		var pairs = new OrderedDictionary<(string, string), List<int>>();
		for (var i = 0; i < db.Relationships.Count; i++)
		{
			var relationship = db.Relationships[i];
			if (relationship.AIsSubgraph || relationship.BIsSubgraph)
			{
				continue;
			}

			var (a, b) = (relationship.EntityA, relationship.EntityB);
			var pair = string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
			if (!pairs.TryGetValue(pair, out var members))
			{
				members = [];
				pairs.Add(pair, members);
			}

			members.Add(i);
		}

		foreach (var (pair, members) in pairs)
		{
			checkpoint.Check();
			var (first, second) = (tables[pair.Item1], tables[pair.Item2]);
			var columns = new List<Candidate>();
			AddColumns(columns, first, second, names);
			if (first != second)
			{
				AddColumns(columns, second, first, names);
			}

			Pick(db, members, columns, found);
		}

		return found;
	}

	private static void Pick(ErDb db, List<int> members, List<Candidate> columns, ErForeignKey?[] found)
	{
		var left = new List<int>();
		foreach (var index in members)
		{
			var label = Key(Words(db.Relationships[index].Source.Role));
			Candidate? named = null;
			var count = 0;
			foreach (var column in columns)
			{
				if (label.Length > 0 && (label == column.Name || (!column.NamesOther && (label == column.Role || label == column.Stem))))
				{
					named = column;
					count++;
				}
			}

			if (count == 1 && !named!.Taken)
			{
				named.Taken = true;
				found[index] = Ending(db.Relationships[index], named);
			}
			else
			{
				left.Add(index);
			}
		}

		if (left.Count != 1)
		{
			return;
		}

		var last = db.Relationships[left[0]];
		var source = last.Source;
		var (manyA, manyB) = (IsMany(source.CardinalityA), IsMany(source.CardinalityB));

		// The foreign key is on the side with many rows, so a column there goes before one on the other side.
		var many = manyA == manyB ? null : manyA ? last.EntityA : last.EntityB;
		Candidate? only = null;
		var (onMany, all) = (0, 0);
		foreach (var column in columns)
		{
			if (column.Taken || !column.NamesTable)
			{
				continue;
			}

			all++;
			if (column.Table.Entity.Id == many)
			{
				onMany++;
				only = column;
			}
			else if (onMany == 0)
			{
				only = column;
			}
		}

		if (only is not null && (onMany == 1 || (onMany == 0 && all == 1)))
		{
			found[left[0]] = Ending(last, only);
		}
	}

	private static ErForeignKey Ending(ErDbRelationship relationship, Candidate column)
	{
		// Both ends of a relationship of a table with itself are at the table. The column is at the end with many rows.
		var atA = relationship.EntityA == relationship.EntityB
			? IsMany(relationship.Source.CardinalityA) && !IsMany(relationship.Source.CardinalityB)
			: relationship.EntityA == column.Table.Entity.Id;
		return new ErForeignKey(atA, column.Index);
	}

	private static bool IsMany(ErCardinality cardinality) => cardinality is ErCardinality.OneOrMore or ErCardinality.ZeroOrMore;

	/// <summary>Adds the foreign keys of <paramref name="from"/> with what each says of <paramref name="to"/>.</summary>
	private static void AddColumns(List<Candidate> columns, Table from, Table to, HashSet<string> tables)
	{
		var attributes = from.Entity.Attributes;
		for (var i = 0; i < attributes.Count; i++)
		{
			if (!Has(attributes[i], "FK"))
			{
				continue;
			}

			var words = Words(attributes[i].Name);
			var candidate = new Candidate(from, i, Key(words));
			Read(candidate, words, to, tables);
			columns.Add(candidate);
		}
	}

	private static void Read(Candidate candidate, List<string> words, Table to, HashSet<string> tables)
	{
		var start = words.Count > 1 && Array.IndexOf(LeadingWords, words[0]) >= 0 ? 1 : 0;
		var end = words.Count;
		while (end - start > 1 && Array.IndexOf(KeyWords, words[end - 1]) >= 0)
		{
			end--;
		}

		candidate.Stem = Key(words, start, end);

		// A column without separators, such as customerid, has its key word in the one word.
		foreach (var name in to.Names)
		{
			if (candidate.Name == name || candidate.Stem == name)
			{
				candidate.NamesTable = true;
				return;
			}

			foreach (var word in KeyWords)
			{
				if (candidate.Name == name + word)
				{
					candidate.NamesTable = true;
					return;
				}
			}
		}

		if (tables.Contains(candidate.Name) || tables.Contains(candidate.Stem))
		{
			candidate.NamesOther = true;
			return;
		}

		foreach (var key in to.PrimaryKeys)
		{
			if (candidate.Name == key && Array.IndexOf(CommonKeys, key) < 0)
			{
				candidate.NamesTable = true;
				return;
			}

			foreach (var name in to.Names)
			{
				if (candidate.Name == name + key)
				{
					candidate.NamesTable = true;
					return;
				}
			}
		}

		for (var i = start + 1; i < end; i++)
		{
			var rest = Key(words, i, end);
			foreach (var name in to.Names)
			{
				if (rest == name)
				{
					candidate.NamesTable = true;
					candidate.Role = Key(words, start, i);
					return;
				}
			}
		}
	}

	internal static bool Has(ErAttribute attribute, string key)
	{
		foreach (var given in attribute.Keys)
		{
			if (string.Equals(given, key, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The words of a name in lower case, which a separator or a capital letter after a small one starts.</summary>
	private static List<string> Words(string name)
	{
		var words = new List<string>();
		var word = new StringBuilder();
		for (var i = 0; i < name.Length; i++)
		{
			var c = name[i];
			var isPart = char.IsLetterOrDigit(c);
			var starts = isPart && i > 0 && IsCapital(c)
				&& (char.IsLower(name[i - 1]) || char.IsAsciiDigit(name[i - 1]) || (IsCapital(name[i - 1]) && i + 1 < name.Length && char.IsLower(name[i + 1])));
			if ((!isPart || starts) && word.Length > 0)
			{
				words.Add(word.ToString());
				word.Clear();
			}

			if (isPart)
			{
				word.Append(char.ToLowerInvariant(c));
			}
		}

		if (word.Length > 0)
		{
			words.Add(word.ToString());
		}

		return words;
	}

	private static bool IsCapital(char c) => char.ToLowerInvariant(c) != c;

	private static string Key(List<string> words) => Key(words, 0, words.Count);

	/// <summary>The words without separators, the last one in the singular.</summary>
	private static string Key(List<string> words, int start, int end)
	{
		var key = new StringBuilder();
		for (var i = start; i < end; i++)
		{
			key.Append(i == end - 1 ? Singular(words[i]) : words[i]);
		}

		return key.ToString();
	}

	private static string Singular(string word)
	{
		bool Ends(string end) => word.Length > end.Length + 1 && word.EndsWith(end, StringComparison.Ordinal);
		if (Ends("ies"))
		{
			return word[..^3] + "y";
		}

		if (Ends("sses") || Ends("xes") || Ends("ches") || Ends("shes"))
		{
			return word[..^2];
		}

		return Ends("s") && !Ends("ss") && !Ends("us") && !Ends("is") ? word[..^1] : word;
	}

	/// <summary>An entity with the names that a column may call it by.</summary>
	private sealed class Table
	{
		public Table(ErDbEntity entity)
		{
			Entity = entity;
			Add(entity.Name);
			Add(entity.Alias);
			foreach (var attribute in entity.Attributes)
			{
				if (Has(attribute, "PK") && Key(Words(attribute.Name)) is { Length: > 0 } key)
				{
					PrimaryKeys.Add(key);
				}
			}
		}

		public ErDbEntity Entity { get; }

		public List<string> Names { get; } = [];

		public List<string> PrimaryKeys { get; } = [];

		// A name with a schema, such as sales.customer, counts without it too.
		private void Add(string name)
		{
			foreach (var part in (ReadOnlySpan<string>)[name, name[(name.LastIndexOf('.') + 1)..]])
			{
				if (Key(Words(part)) is { Length: > 0 } key && !Names.Contains(key))
				{
					Names.Add(key);
				}
			}
		}
	}

	/// <summary>A foreign key column of one of two tables.</summary>
	private sealed class Candidate(Table table, int index, string name)
	{
		public Table Table { get; } = table;

		public int Index { get; } = index;

		public string Name { get; } = name;

		/// <summary>The name without its key words, such as <c>customer</c> of <c>customer_id</c>.</summary>
		public string Stem { get; set; } = name;

		/// <summary>The words before the other table's name, or <c>null</c> without any.</summary>
		public string? Role { get; set; }

		/// <summary>Whether the name says that the column refers to the other table.</summary>
		public bool NamesTable { get; set; }

		/// <summary>Whether the name is that of another table of the diagram.</summary>
		public bool NamesOther { get; set; }

		public bool Taken { get; set; }
	}
}
