using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// What an animation names on a timeline: each period by its text or <c>period:&lt;n&gt;</c>, in the order the timeline
/// draws them, with its events, and each section by its text or <c>section:&lt;n&gt;</c>.
/// </summary>
internal static class TimelineAnimation
{
	public const string PeriodPrefix = "period:";
	public const string SectionPrefix = "section:";

	private const string Hint = "write a period's text, period:<n>, period:<first>..period:<last>, a section's text, section:<n> or nodes";

	public static string PeriodId(int index) => PeriodPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	public static string SectionId(int index) => SectionPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The periods the layout draws, in its order, then the sections.</summary>
	public static AnimationScope Scope(TimelineDocument document)
	{
		var elements = new List<(string, ScopeElement)>();
		foreach (var period in DrawnPeriods(document))
		{
			elements.Add((PeriodPrefix, new ScopeElement(new AnimationElement(PeriodId(elements.Count), AnimationElementKind.Node), null, period.Text.Trim(), null, null, [])));
		}

		for (var i = 0; i < document.Sections.Count; i++)
		{
			elements.Add((SectionPrefix, new ScopeElement(new AnimationElement(SectionId(i), AnimationElementKind.Group), null, document.Sections[i].Text.Trim(), null, null, [])));
		}

		return AnimationScope.Numbered("timeline", "period", Hint, elements, notesBelow: !document.Direction.HasValue || document.Direction.Value != TimelineDirection.TopDown, arrives: true);
	}

	/// <summary>Each period a position, in the order they are drawn, and each section with its first period.</summary>
	public static AnimationOrder Order(TimelineDocument document, AnimationScope scope)
	{
		var positions = new List<List<ScopeElement>>();
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == AnimationElementKind.Node)
			{
				positions.Add([element]);
			}
		}

		var next = 0;
		for (var i = 0; i < document.Sections.Count; i++)
		{
			if (FirstWithId(scope.Elements, SectionId(i)) is { } section && positions.Count > 0)
			{
				positions[Math.Min(next, positions.Count - 1)].Add(section);
			}

			next += document.Sections[i].Periods.Count;
		}

		return new AnimationOrder([.. positions], []);
	}

	/// <summary>
	/// Where a period or a section is drawn: a period's node with its events and lines, anchored at its node, and a
	/// section's node.
	/// </summary>
	public static AttentionPlace? Place(TimelineLayout layout, AnimationElement element)
	{
		var box = ShapeBounds.None;
		var anchor = ShapeBounds.None;
		foreach (var part in layout.Parts)
		{
			if (part.Owner != element.Id)
			{
				continue;
			}

			switch (part)
			{
				case TimelineNode node:
					var bounds = new ShapeBounds(node.X, node.Y, node.X + node.Width, node.Y + node.Height);
					box = box.Union(bounds);
					if (node.Kind != TimelineNodeKind.Event)
					{
						anchor = anchor.Union(bounds);
					}

					break;
				case TimelineLine line:
					box = box.Union(new ShapeBounds(Math.Min(line.X1, line.X2), Math.Min(line.Y1, line.Y2), Math.Max(line.X1, line.X2), Math.Max(line.Y1, line.Y2)));
					break;
			}
		}

		return box.IsEmpty ? null : new AttentionPlace(box, anchor.IsEmpty ? box : anchor);
	}

	/// <summary>
	/// How many periods come before the first one the layout draws. A timeline with sections draws only the sections'
	/// periods, so the periods before its first section have no parts.
	/// </summary>
	public static int Undrawn(TimelineDocument document) => document.Sections.Count > 0 ? document.Periods.Count : 0;

	private static List<TimelinePeriod> DrawnPeriods(TimelineDocument document)
	{
		if (document.Sections.Count == 0)
		{
			return document.Periods;
		}

		var periods = new List<TimelinePeriod>();
		foreach (var section in document.Sections)
		{
			periods.AddRange(section.Periods);
		}

		return periods;
	}

	private static ScopeElement? FirstWithId(IReadOnlyList<ScopeElement> elements, string id)
	{
		foreach (var element in elements)
		{
			if (element.Element.Id == id)
			{
				return element;
			}
		}

		return null;
	}
}
