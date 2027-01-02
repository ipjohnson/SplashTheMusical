namespace SplashTheMusical.Diagrams.Class;

/// <summary>
/// A class diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and the classes of <c>:::</c> and <c>cssClass</c> outside the allowed ones. A note above a statement that
/// is dropped stays with the class the statement is about.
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
					KeepAnnotations(style, style.Id, kept);
					break;
				case ClassCssClass cssClass:
					if (styler.Class(cssClass.ClassName, cssClass.Ids) is not null)
					{
						kept.Add(cssClass);
					}
					else
					{
						KeepAnnotations(cssClass, ClassNotes.First(cssClass.Ids), kept);
					}

					break;
				case ClassDefinition { CssClass: not null } definition when styler.Class(definition.CssClass, definition.Name) is null:
					kept.Add(new ClassDefinition(definition.Name)
					{
						Label = definition.Label,
						Annotation = definition.Annotation,
						Members = definition.Members,
						MemberPositions = definition.MemberPositions,
						MemberAnnotations = definition.MemberAnnotations,
						Annotations = definition.Annotations,
					});
					break;
				case ClassNamespace space:
					var inner = new ClassNamespace(space.Name) { Label = space.Label, Annotations = space.Annotations };
					Statements(space.Statements, inner.Statements, styler);
					kept.Add(inner);
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}

	// A class's name on its own draws nothing and adds no class.
	private static void KeepAnnotations(ClassStatement statement, string className, List<ClassStatement> kept)
	{
		if (statement.Annotations.Count > 0 && className.Length > 0)
		{
			kept.Add(new ClassMemberStatement(className) { Annotations = statement.Annotations });
		}
	}
}
