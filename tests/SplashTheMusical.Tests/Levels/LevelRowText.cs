using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.Levels;

/// <summary>The cells of a row and what it opens as one line, such as <c>owner type User nullable refers to User</c>. A number stands before the name, and <c>|</c> for each row it stands under.</summary>
internal static class LevelRowText
{
	public static List<string> Describe(IReadOnlyList<LevelRow> rows) => [.. rows.Select(Describe)];

	private static string Describe(LevelRow row)
	{
		var parts = new List<string> { row.Name };
		if (row.Number is { } number)
		{
			parts.Insert(0, number);
		}

		for (var n = 0; n < row.Nesting; n++)
		{
			parts.Insert(0, "|");
		}

		if (row.Key is { } key)
		{
			parts.Add("key " + key);
		}

		if (row.Chips.Count > 0)
		{
			parts.Add("chips " + string.Join(' ', row.Chips.Select(c => c.Text)));
		}

		if (row.Badges.Count > 0)
		{
			parts.Add("badges " + string.Join(' ', row.Badges.Select(b => b.Text)));
		}

		if (row.Type is { } type)
		{
			parts.Add("type " + type);
		}

		if (row.Preview is { } preview)
		{
			parts.Add("preview " + preview);
		}

		foreach (var (flag, word) in (ReadOnlySpan<(LevelRowFlags, string)>)[(LevelRowFlags.Required, "required"), (LevelRowFlags.ReadOnly, "readOnly"), (LevelRowFlags.WriteOnly, "writeOnly"), (LevelRowFlags.Nullable, "nullable"), (LevelRowFlags.Deprecated, "deprecated")])
		{
			if ((row.Flags & flag) != 0)
			{
				parts.Add(word);
			}
		}

		parts.Add(row.Kind switch
		{
			LevelRowKind.Child => "drills",
			LevelRowKind.Reference => "refers to " + row.Reference,
			_ => "",
		});
		return string.Join(' ', parts).TrimEnd();
	}
}
