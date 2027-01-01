namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// An entity relationship diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and
/// <c>style</c> statements, and the classes of <c>:::</c> and <c>class</c> outside the allowed ones.
/// </summary>
internal static class ErStrict
{
	public static ErDocument Strip(ErDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new ErDocument());
		Statements(document.Statements, copy.Statements, styler);
		return copy;
	}

	private static void Statements(List<ErStatement> statements, List<ErStatement> kept, StrictStyler styler)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case ErClassDefinition definition:
					styler.Drop("classDef " + string.Join(',', definition.Names));
					break;
				case ErStyle style:
					styler.Drop("style on " + string.Join(',', style.Ids));
					break;
				case ErClassAssignment assignment:
					var classes = styler.Classes(assignment.Classes, string.Join(',', assignment.Ids))!;
					if (classes.Count > 0)
					{
						kept.Add(ReferenceEquals(classes, assignment.Classes) ? assignment : new ErClassAssignment(assignment.Ids, classes) { Annotations = assignment.Annotations });
					}

					break;
				case ErEntity entity:
					var entityClasses = styler.Classes(entity.Classes, entity.Name);
					if (ReferenceEquals(entityClasses, entity.Classes))
					{
						kept.Add(entity);
					}
					else
					{
						var styledEntity = new ErEntity(entity.Name) { Alias = entity.Alias, Classes = entityClasses, Attributes = entity.Attributes, Annotations = entity.Annotations };
						kept.Add(styledEntity);
					}

					break;
				case ErRelationship relationship:
					var classesA = styler.Classes(relationship.ClassesA, relationship.EntityA);
					var classesB = styler.Classes(relationship.ClassesB, relationship.EntityB);
					if (ReferenceEquals(classesA, relationship.ClassesA) && ReferenceEquals(classesB, relationship.ClassesB))
					{
						kept.Add(relationship);
					}
					else
					{
						var styledRelationship = new ErRelationship(relationship.EntityA, relationship.EntityB, relationship.Role)
						{
							CardinalityA = relationship.CardinalityA,
							CardinalityB = relationship.CardinalityB,
							Identifying = relationship.Identifying,
							ClassesA = classesA,
							ClassesB = classesB,
							Annotations = relationship.Annotations,
						};
						kept.Add(styledRelationship);
					}

					break;
				case ErSubgraph subgraph:
					var inner = new ErSubgraph(subgraph.Id) { Title = subgraph.Title, Annotations = subgraph.Annotations };
					Statements(subgraph.Statements, inner.Statements, styler);
					kept.Add(inner);
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}
}
