namespace SplashTheMusical.Diagrams.Requirement;

/// <summary>
/// A requirement diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and the classes of <c>:::</c> and <c>class</c> outside the allowed ones.
/// </summary>
internal static class RequirementStrict
{
	public static RequirementDocument Strip(RequirementDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new RequirementDocument());
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case RequirementClassDefinition definition:
					styler.Drop("classDef " + string.Join(',', definition.Names));
					break;
				case RequirementStyle style:
					styler.Drop("style on " + string.Join(',', style.Ids));
					break;
				case RequirementClassAssignment assignment:
					var classes = styler.Classes(assignment.Classes, string.Join(',', assignment.Ids))!;
					if (classes.Count > 0)
					{
						copy.Statements.Add(ReferenceEquals(classes, assignment.Classes) ? assignment : new RequirementClassAssignment(assignment.Ids, classes));
					}

					break;
				case RequirementDefinition requirement:
					var requirementClasses = styler.Classes(requirement.Classes, requirement.Name);
					copy.Statements.Add(ReferenceEquals(requirementClasses, requirement.Classes)
						? requirement
						: new RequirementDefinition(requirement.Name, requirement.Kind)
						{
							Id = requirement.Id,
							Text = requirement.Text,
							Risk = requirement.Risk,
							VerifyMethod = requirement.VerifyMethod,
							Classes = requirementClasses,
						});
					break;
				case RequirementElement element:
					var elementClasses = styler.Classes(element.Classes, element.Name);
					copy.Statements.Add(ReferenceEquals(elementClasses, element.Classes)
						? element
						: new RequirementElement(element.Name) { Type = element.Type, DocRef = element.DocRef, Classes = elementClasses });
					break;
				default:
					copy.Statements.Add(statement);
					break;
			}
		}

		return copy;
	}
}
