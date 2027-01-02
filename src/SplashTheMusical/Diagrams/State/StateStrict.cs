namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// A state diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and the classes of <c>:::</c> and <c>class</c> outside the allowed ones. A note above a statement that is
/// dropped stays with the state the statement is about.
/// </summary>
internal static class StateStrict
{
	public static StateDocument Strip(StateDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new StateDocument { Keyword = document.Keyword });
		Statements(document.Statements, copy.Statements, styler);
		return copy;
	}

	private static void Statements(List<StateStatement> statements, List<StateStatement> kept, StrictStyler styler)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case StateClassDefinition definition:
					styler.Drop("classDef " + definition.Name);
					break;
				case StateStyle style:
					styler.Drop("style on " + style.Ids);
					KeepAnnotations(style, kept);
					break;
				case StateClassAssignment assignment:
					if (styler.Class(assignment.ClassName, assignment.Ids) is not null)
					{
						kept.Add(assignment);
					}
					else
					{
						KeepAnnotations(assignment, kept);
					}

					break;
				case StateDeclaration declaration:
					var state = Ref(declaration.State, styler);
					if (ReferenceEquals(state, declaration.State))
					{
						kept.Add(declaration);
					}
					else
					{
						var styledDeclaration = new StateDeclaration(state) { Description = declaration.Description, Annotations = declaration.Annotations };
						kept.Add(styledDeclaration);
					}

					break;
				case StateTransition transition:
					var from = Ref(transition.From, styler);
					var to = Ref(transition.To, styler);
					if (ReferenceEquals(from, transition.From) && ReferenceEquals(to, transition.To))
					{
						kept.Add(transition);
					}
					else
					{
						var styledTransition = new StateTransition(from, to) { Label = transition.Label, Annotations = transition.Annotations };
						kept.Add(styledTransition);
					}

					break;
				case StateClick click:
					var clicked = Ref(click.State, styler);
					if (ReferenceEquals(clicked, click.State))
					{
						kept.Add(click);
					}
					else
					{
						var styledClick = new StateClick(clicked, click.Url) { Tooltip = click.Tooltip, Annotations = click.Annotations };
						kept.Add(styledClick);
					}

					break;
				case StateBlock { Statements: not null } block:
					var blockStatements = new List<StateStatement>(block.Statements.Count);
					Statements(block.Statements, blockStatements, styler);
					kept.Add(new StateBlock(block.Id) { Kind = block.Kind, Description = block.Description, Statements = blockStatements, Annotations = block.Annotations });
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}

	// A `state id` without a description or braces draws nothing and adds no state.
	private static void KeepAnnotations(StateStatement statement, List<StateStatement> kept)
	{
		if (statement.Annotations.Count > 0 && StateNotes.StateOf(statement) is { } id)
		{
			kept.Add(new StateBlock(id) { Annotations = statement.Annotations });
		}
	}

	private static StateRef Ref(StateRef state, StrictStyler styler) =>
		state.ClassName is { } className && styler.Class(className, state.Id) is null ? new StateRef(state.Id) : state;
}
