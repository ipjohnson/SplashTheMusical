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

	/// <summary>The periods outside a section, then each section's, as the layout draws them, then the sections.</summary>
	public static AnimationScope Scope(TimelineDocument document)
	{
		var elements = new List<(string, ScopeElement)>();
		foreach (var period in Periods(document))
		{
			elements.Add((PeriodPrefix, new ScopeElement(new AnimationElement(PeriodId(elements.Count), AnimationElementKind.Node), null, period.Text.Trim(), null, null, [])));
		}

		for (var i = 0; i < document.Sections.Count; i++)
		{
			elements.Add((SectionPrefix, new ScopeElement(new AnimationElement(SectionId(i), AnimationElementKind.Group), null, document.Sections[i].Text.Trim(), null, null, [])));
		}

		return AnimationScope.Numbered("timeline", "period", Hint, elements, notesBelow: document.Direction != TimelineDirection.TopDown);
	}

	/// <summary>Each period a position, in the order they are drawn, and each section with its first period.</summary>
	public static AnimationOrder Order(TimelineDocument document, AnimationScope scope)
	{
		var periods = scope.Elements.Where(e => e.Element.Kind == AnimationElementKind.Node).ToList();
		var positions = periods.Select(p => new List<ScopeElement> { p }).ToList();
		var next = document.Periods.Count;
		for (var i = 0; i < document.Sections.Count; i++)
		{
			if (scope.Elements.FirstOrDefault(e => e.Element.Id == SectionId(i)) is { } section && positions.Count > 0)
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

	private static IEnumerable<TimelinePeriod> Periods(TimelineDocument document) =>
		document.Periods.Concat(document.Sections.SelectMany(s => s.Periods));
}
