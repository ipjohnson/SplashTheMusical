using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// What the annotations of a user journey's sections and tasks say, for the enhanced layout. One that
/// <see cref="JourneyAnnotations.Check"/> refuses is left out, also in a document that no source was parsed into.
/// </summary>
internal sealed class JourneyDetails
{
	/// <summary>The names of the lanes, in the order the source names them.</summary>
	public List<string> Lanes { get; } = [];

	/// <summary>The notes above the sections and the tasks. The first has the number 1.</summary>
	public List<FrameNote> Notes { get; } = [];

	/// <summary>The quote, the fix and the cells of the lanes that stand above a task.</summary>
	public JourneyTaskDetails Read(JourneyTask task)
	{
		ArgumentNullException.ThrowIfNull(task);
		var details = new JourneyTaskDetails();
		foreach (var annotation in task.Annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value || string.IsNullOrWhiteSpace(value))
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "quote" when !JourneyAnnotations.IsQuoted(value):
					details.Quote = value;
					break;
				case "fix":
					details.Fix = value;
					break;
				case "lane" when JourneyAnnotations.Lane(value) is { } cell:
					var lane = Lanes.IndexOf(cell.Name);
					if (lane < 0)
					{
						lane = Lanes.Count;
						Lanes.Add(cell.Name);
					}

					details.Cells[lane] = cell.Text;
					break;
				default:
					break;
			}
		}

		return details;
	}

	/// <summary>Adds the notes above a statement to <see cref="Notes"/> and their numbers to <paramref name="numbers"/>.</summary>
	public void AddNotes(JourneyStatement statement, List<int> numbers)
	{
		ArgumentNullException.ThrowIfNull(statement);
		ArgumentNullException.ThrowIfNull(numbers);
		foreach (var annotation in statement.Annotations)
		{
			if (annotation is { Word: "note", Ignored: false, Value: { } value })
			{
				Notes.Add(FrameNote.Of(value));
				numbers.Add(Notes.Count);
			}
		}
	}
}

/// <summary>What the annotations above a task say.</summary>
internal sealed class JourneyTaskDetails
{
	/// <summary>What the person said.</summary>
	public string? Quote { get; set; }

	/// <summary>What would make the step better.</summary>
	public string? Fix { get; set; }

	/// <summary>The task's text in a lane, by the lane's index in <see cref="JourneyDetails.Lanes"/>.</summary>
	public Dictionary<int, string> Cells { get; } = [];
}
