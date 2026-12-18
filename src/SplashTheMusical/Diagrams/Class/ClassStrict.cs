namespace SplashTheMusical.Diagrams.Class;

/// <summary>
/// A class diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and the classes of <c>:::</c> and <c>cssClass</c> outside the allowed ones.
/// </summary>
internal static class ClassStrict
{
	public static ClassDocument Strip(ClassDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new ClassDocument { Keyword = document.Keyword });
		Statements(document.Statements, copy.Statements, styler);
		return copy;
	}

	private static void Statements(List<ClassStatement> statements, List<ClassStatement> kept, StrictStyler styler)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case ClassStyleDefinition definition:
					styler.Drop("classDef " + string.Join(',', definition.Names));
					break;
				case ClassStyle style:
					styler.Drop("style on " + style.Id);
					break;
				case ClassCssClass cssClass:
					if (styler.Class(cssClass.ClassName, cssClass.Ids) is not null)
					{
						kept.Add(cssClass);
					}

					break;
				case ClassDefinition { CssClass: not null } definition when styler.Class(definition.CssClass, definition.Name) is null:
					kept.Add(new ClassDefinition(definition.Name)
					{
						Label = definition.Label,
						Annotation = definition.Annotation,
						Members = definition.Members,
						MemberPositions = definition.MemberPositions,
					});
					break;
				case ClassNamespace space:
					var inner = new ClassNamespace(space.Name) { Label = space.Label };
					Statements(space.Statements, inner.Statements, styler);
					kept.Add(inner);
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}
}
