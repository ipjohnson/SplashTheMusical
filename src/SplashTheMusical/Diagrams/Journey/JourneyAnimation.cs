using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// What an animation names on a user journey: each task by its text or <c>task:&lt;n&gt;</c> in source order, and each
/// section by its name or <c>section:&lt;n&gt;</c>, a name written again being the same section. The highlight
/// <c>lowest</c> picks the tasks of the lowest score, and <c>biggest</c> those of the highest.
/// </summary>
internal static class JourneyAnimation
{
	public const string TaskPrefix = "task:";
	public const string SectionPrefix = "section:";

	/// <summary>The radius of a task's face, which a mark rings.</summary>
	private const double FaceRadius = 15;

	private const string Hint = "write a task's text, task:<n>, task:<first>..task:<last>, a section's name, section:<n>, nodes, or the highlight lowest or biggest";

	public static string TaskId(int index) => TaskPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The sections' names, each once, in the order they are first written, which number the sections.</summary>
	public static List<string> Sections(JourneyDocument document)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var sections = new List<string>();
		foreach (var statement in document.Statements)
		{
			if (statement is JourneySection section && seen.Add(section.Name))
			{
				sections.Add(section.Name);
			}
		}

		return sections;
	}

	/// <summary>The animation id of the section of <paramref name="name"/>, or <c>null</c>.</summary>
	public static string? SectionId(IReadOnlyList<string> sections, string name)
	{
		for (var i = 0; i < sections.Count; i++)
		{
			if (sections[i] == name)
			{
				return SectionPrefix + (i + 1).ToString(CultureInfo.InvariantCulture);
			}
		}

		return null;
	}

	/// <summary>
	/// The tasks in source order, then the sections, with the tasks the lowest and the highest score pick. A task's follower is
	/// what the enhanced layout draws of it beside its face.
	/// </summary>
	public static AnimationScope Scope(JourneyDocument document)
	{
		var elements = new List<(string, ScopeElement)>();
		var followers = new List<ScopeFollower>();
		var scores = new List<(ScopeElement Task, double Score)>();
		foreach (var statement in document.Statements)
		{
			if (statement is not JourneyTask task)
			{
				continue;
			}

			var element = new ScopeElement(new AnimationElement(TaskId(elements.Count), AnimationElementKind.Node), null, task.Name.Trim(), null, null, []);
			elements.Add((TaskPrefix, element));
			followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.TextsId(element.Element.Id), AnimationElementKind.Node), element));
			if (double.TryParse(task.Score, NumberStyles.Float, CultureInfo.InvariantCulture, out var score) && double.IsFinite(score))
			{
				scores.Add((element, score));
			}
		}

		var sections = Sections(document);
		foreach (var name in sections)
		{
			elements.Add((SectionPrefix, new ScopeElement(new AnimationElement(SectionId(sections, name)!, AnimationElementKind.Group), null, name.Trim(), null, null, [])));
		}

		IReadOnlyList<ScopeElement> Scored(double? score)
		{
			var scored = new List<ScopeElement>();
			foreach (var (task, value) in scores)
			{
				if (score.HasValue && value == score.Value)
				{
					scored.Add(task);
				}
			}

			return scored;
		}

		double? lowest = null;
		double? highest = null;
		foreach (var (_, value) in scores)
		{
			lowest = lowest is { } low && low <= value ? low : value;
			highest = highest is { } high && high >= value ? high : value;
		}

		return AnimationScope.Numbered(
			"user journey",
			"task",
			Hint,
			elements,
			notesBelow: true,
			lowest: Scored(lowest),
			biggest: Scored(highest),
			arrives: true,
			followers: followers);
	}

	/// <summary>Each task a position, in source order, and each section with its first task.</summary>
	public static AnimationOrder Order(JourneyDocument document, AnimationScope scope)
	{
		var positions = new List<List<ScopeElement>>();
		var sections = Sections(document);
		string? section = null;
		var placed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var statement in document.Statements)
		{
			if (statement is JourneySection named)
			{
				section = SectionId(sections, named.Name);
				continue;
			}

			if (statement is JourneyTask && Element(scope, TaskId(positions.Count)) is { } task)
			{
				var position = new List<ScopeElement> { task };
				if (section is not null && placed.Add(section) && Element(scope, section) is { } group)
				{
					position.Add(group);
				}

				positions.Add(position);
			}
		}

		return new AnimationOrder([.. positions], []);
	}

	private static ScopeElement? Element(AnimationScope scope, string id)
	{
		foreach (var element in scope.Elements)
		{
			if (element.Element.Id == id)
			{
				return element;
			}
		}

		return null;
	}

	/// <summary>Where a task or a section is drawn: a task's card with its face and line, anchored at its card, and a section's header.</summary>
	public static AttentionPlace? Place(JourneyLayout layout, IReadOnlyList<string> sections, AnimationElement element)
	{
		var tasks = 0;
		foreach (var part in layout.Drawing.Parts)
		{
			switch (part)
			{
				case JourneyTaskPart task when TaskId(tasks++) == element.Id:
					var card = Box(task.Rect);
					var face = Face(task.Face);
					return new AttentionPlace(card.Union(face).Union(new ShapeBounds(task.Center, task.LineTop, task.Center, task.LineBottom)), card);
				case JourneySectionPart section when SectionId(sections, section.Name) == element.Id:
					var header = Box(section.Rect);
					return new AttentionPlace(header, header);
			}
		}

		return null;
	}

	/// <summary>
	/// Where the enhanced layout draws a task or a section. A task is its face, with its number when the score stands out, and
	/// what stands around it and under it. A section is its band, in the first row that has one.
	/// </summary>
	public static AttentionPlace? Place(JourneyCurveDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		if (drawing.Stops.TryGetValue(element.Id, out var stop))
		{
			var anchor = Ringed(stop);
			return new AttentionPlace(anchor.Union(stop.Foot).Union(stop.Quote), anchor, stop.Foot, under: true, turn: stop.Turn);
		}

		return drawing.Sections.TryGetValue(element.Id, out var bands) ? new AttentionPlace(bands[0].Box, bands[0].Box) : null;
	}

	/// <summary>The fill and the outline of a task's face or a section's band in the enhanced layout.</summary>
	public static AnimationTarget Target(JourneyCurveDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		if (drawing.Stops.TryGetValue(element.Id, out var stop))
		{
			if (stop.Point is not { } point)
			{
				return default;
			}

			var paint = drawing.Colors.Paint(point.Mood);
			return new(JourneyEnhancedRenderer.Colors(point, paint).Ground, paint.Outline, null);
		}

		var plain = drawing.Colors.Tones[Looks.DiagramTone.Plain];
		return drawing.Sections.ContainsKey(element.Id) ? new(plain.Fill, plain.Outline, null) : default;
	}

	/// <summary>The box a mark rings on a task of the enhanced layout: its face with the number of a score that stands out.</summary>
	public static ShapeBounds Ringed(JourneyStop stop) => stop.Head.Union(stop.Score);

	/// <summary>The box a mark rings on a task: its face.</summary>
	public static ShapeBounds Face(JourneyFace face)
	{
		var cx = JourneyFace.Drawn(face.Cx);
		var cy = JourneyFace.Drawn(face.Cy);
		return new ShapeBounds(cx - FaceRadius, cy - FaceRadius, cx + FaceRadius, cy + FaceRadius);
	}

	private static ShapeBounds Box(JourneyRect rect) => new(rect.X, rect.Y, rect.X + rect.Width, rect.Y + rect.Height);
}
