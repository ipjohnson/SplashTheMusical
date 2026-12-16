
namespace SplashTheMusical.Diagrams.C4;

/// <summary>
/// A C4 diagram without the styling <see cref="StrictStyling"/> drops: its <c>UpdateElementStyle</c> and
/// <c>UpdateRelStyle</c> statements. <c>UpdateLayoutConfig</c> stays.
/// </summary>
internal static class C4Strict
{
	public static C4Document Strip(C4Document document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new C4Document { Kind = document.Kind, DiagramTitle = document.DiagramTitle });
		Statements(document.Statements, copy.Statements, styler);
		return copy;
	}

	private static void Statements(List<C4Statement> statements, List<C4Statement> kept, StrictStyler styler)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case C4Update { Kind: C4UpdateKind.ElementStyle } update:
					styler.Drop("UpdateElementStyle" + Target(update, 1));
					break;
				case C4Update { Kind: C4UpdateKind.RelStyle } update:
					styler.Drop("UpdateRelStyle" + Target(update, 2));
					break;
				case C4Boundary boundary:
					var inner = new C4Boundary(boundary.Kind, boundary.Arguments);
					Statements(boundary.Statements, inner.Statements, styler);
					kept.Add(inner);
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}

	/// <summary>The positional arguments before the first named one, the element or the ends of the relation.</summary>
	private static string Target(C4Update update, int count)
	{
		var names = new List<string>();
		foreach (var argument in update.Arguments)
		{
			if (argument.Name is not null)
			{
				break;
			}

			names.Add(argument.Value);
		}

		if (names.Count == 0)
		{
			return "";
		}

		if (names.Count > count)
		{
			names.RemoveRange(count, names.Count - count);
		}

		return " on " + string.Join(',', names);
	}
}
