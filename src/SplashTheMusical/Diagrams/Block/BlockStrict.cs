namespace SplashTheMusical.Diagrams.Block;

/// <summary>
/// A block diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and <c>class</c> statements outside the allowed classes.
/// </summary>
internal static class BlockStrict
{
	public static BlockDocument Strip(BlockDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new BlockDocument());
		Statements(document.Statements, copy.Statements, styler);
		return copy;
	}

	private static void Statements(List<BlockStatement> statements, List<BlockStatement> kept, StrictStyler styler)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case BlockClassDefinition definition:
					styler.Drop("classDef " + definition.Name);
					break;
				case BlockStyle style:
					styler.Drop("style on " + style.Id);
					break;
				case BlockClassAssignment assignment:
					if (styler.Class(assignment.ClassName, string.Join(',', assignment.Ids)) is not null)
					{
						kept.Add(assignment);
					}

					break;
				case BlockComposite composite:
					var inner = new List<BlockStatement>(composite.Statements.Count);
					Statements(composite.Statements, inner, styler);
					kept.Add(new BlockComposite(inner) { Header = composite.Header });
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}
}
