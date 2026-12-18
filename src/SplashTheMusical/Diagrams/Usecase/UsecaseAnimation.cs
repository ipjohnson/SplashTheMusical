using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// What the animation names on a use case diagram, as <see cref="UsecaseModelBuilder"/> resolves it: the actors, the use
/// cases and the JSON tables by id and label, each system boundary as a group of its members, and each relationship by
/// its ends and its label, <c>include</c> or <c>extend</c> for those, or by its <c>id@</c>. Notes and their connectors
/// are no element.
/// </summary>
internal static class UsecaseAnimation
{
	private const string TypeName = "use case diagram";

	public static AnimationScope Scope(UsecaseDocument document)
	{
		var elements = new List<ScopeElement>();
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		if (UsecaseModelBuilder.Build(document) is not { } db)
		{
			return AnimationScope.Graph(TypeName, elements, children);
		}

		foreach (var actor in db.Actors)
		{
			elements.Add(Element(actor.Id, AnimationElementKind.Node, actor.Label.Text, actor.Classes));
		}

		foreach (var useCase in db.UseCases)
		{
			elements.Add(Element(useCase.Id, AnimationElementKind.Node, useCase.Label.Text, useCase.Classes));
		}

		foreach (var json in db.JsonNodes)
		{
			elements.Add(Element(json.Id, AnimationElementKind.Node, json.Id, json.Classes));
		}

		foreach (var boundary in db.Boundaries)
		{
			elements.Add(Element(boundary.Id, AnimationElementKind.Group, boundary.Label.Text, boundary.Classes));
			children.TryAdd(boundary.Id, boundary.Members);
		}

		foreach (var relationship in db.Relationships)
		{
			elements.Add(new ScopeElement(
				new AnimationElement(relationship.Id, AnimationElementKind.Edge),
				relationship.ExplicitId ? relationship.Id : null,
				relationship.Label?.Text ?? "",
				relationship.Source,
				relationship.Target,
				relationship.Classes));
		}

		return AnimationScope.Graph(TypeName, elements, children);
	}

	/// <summary>
	/// What the stylesheet output needs of an element, as <see cref="FlowchartRenderer.TargetOf"/> gives it, but with the
	/// stroke the <c>.relationship-include</c> and <c>.relationship-extend</c> rules of <see cref="UsecaseStyles"/> give an
	/// <c>include</c> or <c>extend</c> relationship without a stroke of its own: <c>usecaseIncludeLine</c> or
	/// <c>usecaseExtendLine</c>, else <c>lineColor</c>.
	/// </summary>
	public static AnimationTarget Target(UsecaseLayout layout, MermaidConfig config, AnimationElement element)
	{
		var target = FlowchartRenderer.TargetOf(layout.Root, layout.Style, element);
		if (element.Kind != AnimationElementKind.Edge
			|| FlowchartRenderer.EdgeOf(layout.Root, element.Id) is not { } edge
			|| !string.IsNullOrWhiteSpace(FlowchartStyles.StrokeColor(edge.PathStyle)))
		{
			return target;
		}

		var variable = HasClass(edge.Classes, "relationship-include") ? "usecaseIncludeLine" : HasClass(edge.Classes, "relationship-extend") ? "usecaseExtendLine" : null;
		if (variable is not null && Theme(config, variable) is { } stroke)
		{
			return target with { Stroke = stroke };
		}

		return target;

		static bool HasClass(string classes, string name)
		{
			foreach (var range in classes.AsSpan().Split(' '))
			{
				if (classes.AsSpan()[range].SequenceEqual(name))
				{
					return true;
				}
			}

			return false;
		}

		static string? Theme(MermaidConfig config, string name) =>
			config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
			&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
			&& SvgValues.IsAllowedPaint(value.String)
				? value.String
				: null;
	}

	private static ScopeElement Element(string id, AnimationElementKind kind, string label, List<string> classes) =>
		new(new AnimationElement(id, kind), id, label, null, null, classes);
}
