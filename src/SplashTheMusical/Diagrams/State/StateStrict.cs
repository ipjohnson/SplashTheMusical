namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// A state diagram without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> and <c>style</c>
/// statements, and the classes of <c>:::</c> and <c>class</c> outside the allowed ones.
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
					break;
				case StateClassAssignment assignment:
					if (styler.Class(assignment.ClassName, assignment.Ids) is not null)
					{
						kept.Add(assignment);
					}

					break;
				case StateDeclaration declaration:
					var state = Ref(declaration.State, styler);
					kept.Add(ReferenceEquals(state, declaration.State)
						? declaration
						: new StateDeclaration(state) { Description = declaration.Description });
					break;
				case StateTransition transition:
					var from = Ref(transition.From, styler);
					var to = Ref(transition.To, styler);
					kept.Add(ReferenceEquals(from, transition.From) && ReferenceEquals(to, transition.To)
						? transition
						: new StateTransition(from, to) { Label = transition.Label });
					break;
				case StateClick click:
					var clicked = Ref(click.State, styler);
					kept.Add(ReferenceEquals(clicked, click.State)
						? click
						: new StateClick(clicked, click.Url) { Tooltip = click.Tooltip });
					break;
				case StateBlock { Statements: { } inner } block:
					var blockStatements = new List<StateStatement>(inner.Count);
					Statements(inner, blockStatements, styler);
					kept.Add(new StateBlock(block.Id) { Kind = block.Kind, Description = block.Description, Statements = blockStatements });
					break;
				default:
					kept.Add(statement);
					break;
			}
		}
	}

	private static StateRef Ref(StateRef state, StrictStyler styler) =>
		state.ClassName is { } className && styler.Class(className, state.Id) is null ? new StateRef(state.Id) : state;
}
