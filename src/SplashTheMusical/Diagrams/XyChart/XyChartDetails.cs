using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// What the annotations of an XY chart say, for the enhanced layout. One that <see cref="XyChartAnnotations.Check"/>
/// refuses is left out, also in a document that no source was parsed into.
/// </summary>
internal sealed class XyChartDetails
{
	private readonly List<List<XyChartCallout>> _callouts = [];

	/// <param name="series">A series for each plot of <paramref name="db"/>.</param>
	public XyChartDetails(XyChartDocument document, XyChartDb db, List<XyChartSeries> series)
	{
		var places = new XyChartPlaces(document, db);
		foreach (var annotation in document.DiagramAnnotations)
		{
			if (annotation.Ignored || annotation.Word is not ("target" or "event") || annotation.Value is not { } value || XyChartAnnotations.Read(value, needsText: true) is not { } mark)
			{
				continue;
			}

			if (annotation.Word == "event")
			{
				if (places.PlaceOf(mark) is { } place)
				{
					Events.Add(new XyChartRemark(place, mark.Place, mark.Text!));
				}
			}
			else if (XyChartAnnotations.Number(mark.Place) is { } number && Math.Abs(number) <= XyChartSteps.Largest)
			{
				Targets.Add(new XyChartRemark(number, mark.Place, mark.Text!));
			}
		}

		foreach (var statement in document.Statements)
		{
			if (statement is XyChartPlot)
			{
				var plot = _callouts.Count;
				_callouts.Add(CalloutsOf(statement, places, db.Plots[plot], series[plot].Values));
				AddNotes(statement, series[plot].Name);
			}
			else
			{
				AddNotes(statement, XyChartText.ShownOf((statement as XyChartAxis)?.Title ?? ""));
			}
		}
	}

	/// <summary>The targets, by their value.</summary>
	public List<XyChartRemark> Targets { get; } = [];

	/// <summary>The events, by the index of their category or by their number.</summary>
	public List<XyChartRemark> Events { get; } = [];

	/// <summary>The notes above a statement, which stand under the chart.</summary>
	public List<FrameNote> Notes { get; } = [];

	public bool HasCallouts => _callouts.Exists(c => c.Count > 0);

	/// <summary>The callouts of a plot, one for each value that has any.</summary>
	public List<XyChartCallout> CalloutsOf(int plot) => _callouts[plot];

	/// <summary>The callouts of the plot that <paramref name="statement"/> gives, whose values are <paramref name="values"/>.</summary>
	public static List<XyChartCallout> CalloutsOf(XyChartStatement statement, XyChartPlaces places, XyChartDbPlot plot, List<double?> values)
	{
		var callouts = new List<XyChartCallout>();
		foreach (var annotation in statement.Annotations)
		{
			if (annotation is not { Word: "callout", Ignored: false, Value: { } value } || XyChartAnnotations.Read(value, needsText: false) is not { } mark)
			{
				continue;
			}

			var index = XyChartAnnotations.IsKeyword(mark) ? IndexOf(mark.Place, values) : places.ValueAt(plot, mark);
			if (index < 0 || index >= values.Count || values[index] is null)
			{
				continue;
			}

			var callout = callouts.Find(c => c.Index == index);
			if (callout is null)
			{
				callout = new XyChartCallout(index);
				callouts.Add(callout);
			}

			if (mark.Text is { } text)
			{
				callout.Texts.Add(text);
			}
		}

		return callouts;
	}

	/// <summary>The index of the first value that is the <c>max</c>, <c>min</c>, <c>first</c> or <c>last</c>, or -1.</summary>
	private static int IndexOf(string keyword, List<double?> values)
	{
		var found = -1;
		for (var i = 0; i < values.Count; i++)
		{
			if (values[i] is not { } value)
			{
				continue;
			}

			var best = found < 0 ? value : values[found]!.Value;
			if (found < 0 || keyword == "last" || (keyword == "max" && value > best) || (keyword == "min" && value < best))
			{
				found = i;
			}
		}

		return found;
	}

	/// <summary>A note without a heading has the name of what it stands above.</summary>
	private void AddNotes(XyChartStatement statement, string name)
	{
		foreach (var annotation in statement.Annotations)
		{
			if (annotation is { Word: "note", Ignored: false, Value: { } value })
			{
				var note = FrameNote.Of(value);
				Notes.Add(note.Heading is null && !string.IsNullOrWhiteSpace(name) ? new FrameNote(note.Text, name) : note);
			}
		}
	}
}

/// <summary>A target or an event.</summary>
/// <param name="at">The value of a target. The number of an event, or the index of its category.</param>
/// <param name="name">The value, the number or the category as the source writes it.</param>
internal sealed class XyChartRemark(double at, string name, string text)
{
	public double At { get; } = at;

	public string Name { get; } = name;

	public string Text { get; } = text;
}

/// <summary>A value that its plot calls out.</summary>
internal sealed class XyChartCallout(int index)
{
	public int Index { get; } = index;

	/// <summary>The texts of the callouts that name the value, which may have none.</summary>
	public List<string> Texts { get; } = [];
}
