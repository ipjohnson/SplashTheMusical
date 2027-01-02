namespace SplashTheMusical.Rendering;

/// <summary>
/// What stands around a diagram's picture, which <see cref="FrameLayout"/> places and draws. Each part is optional, and a
/// blank text counts as none. A text is plain unless <see cref="IsMarked"/>, and a <c>br</c> tag in it starts a line.
/// </summary>
internal sealed class DiagramFrame
{
	/// <summary>Whether backticks in the texts hold code and two asterisks at each side bold words, as in a figure's texts.</summary>
	public bool IsMarked { get; init; }

	public string? Title { get; init; }

	public string? Subtitle { get; init; }

	/// <summary>An entry for each sign the picture uses.</summary>
	public IReadOnlyList<LegendEntry> Legend { get; init; } = [];

	/// <summary>
	/// The texts of the numbered marks. The first is mark 1. A module draws each number in its picture with
	/// <see cref="NumberedMark"/>.
	/// </summary>
	public IReadOnlyList<FrameNote> Marks { get; init; } = [];

	/// <summary>The notes of the whole picture.</summary>
	public IReadOnlyList<FrameNote> Notes { get; init; } = [];

	/// <summary>What the picture was made from, on the line that starts with <c>Source</c>.</summary>
	public IReadOnlyList<string> Sources { get; init; } = [];

	/// <summary>What the picture does not show, on the line that starts with <c>Left out</c>.</summary>
	public IReadOnlyList<string> LeftOut { get; init; } = [];

	/// <summary>Whether a text stands in the title, the subtitle, the notes, the sources or what was left out.</summary>
	public bool HasWords
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Title) || !string.IsNullOrWhiteSpace(Subtitle))
			{
				return true;
			}

			foreach (var note in Notes)
			{
				if (!string.IsNullOrWhiteSpace(note.Text) || !string.IsNullOrWhiteSpace(note.Heading))
				{
					return true;
				}
			}

			return Holds(Sources) || Holds(LeftOut);
		}
	}

	private static bool Holds(IReadOnlyList<string> texts)
	{
		foreach (var text in texts)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The frame with the words of the whole diagram that <paramref name="annotations"/> give.</summary>
	/// <param name="title">The diagram's own title, which an <c>@title</c> takes the place of.</param>
	/// <param name="notes">The notes of a statement that the picture has no place for, after those of the whole diagram.</param>
	public static DiagramFrame Of(
		IReadOnlyList<MermaidAnnotation> annotations,
		string? title,
		IReadOnlyList<LegendEntry> legend,
		IReadOnlyList<FrameNote> marks,
		IReadOnlyList<FrameNote> notes)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		ArgumentNullException.ThrowIfNull(notes);
		string? subtitle = null;
		var all = new List<FrameNote>();
		var sources = new List<string>();
		var leftOut = new List<string>();
		foreach (var annotation in annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value)
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "title":
					title = value;
					break;
				case "subtitle":
					subtitle = value;
					break;
				case "note":
					all.Add(FrameNote.Of(value));
					break;
				case "source":
					sources.Add(value);
					break;
				case "leftout":
					leftOut.Add(value);
					break;
				default:
					break;
			}
		}

		all.AddRange(notes);
		return new DiagramFrame { Title = title, Subtitle = subtitle, Legend = legend, Marks = marks, Notes = all, Sources = sources, LeftOut = leftOut };
	}
}

/// <summary>A note or the text of a numbered mark.</summary>
internal sealed class FrameNote(string text, string? heading = null)
{
	public string Text { get; } = text;

	public string? Heading { get; } = heading;

	/// <summary>
	/// The note of an <c>@note</c>, whose heading is what stands before its first colon. The colon has a space or the end
	/// of the text after it, so the one in <c>10:30</c> is none.
	/// </summary>
	public static FrameNote Of(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		for (var i = 1; i < value.Length; i++)
		{
			if (value[i] == ':' && (i + 1 == value.Length || char.IsWhiteSpace(value[i + 1])))
			{
				return new FrameNote(value[(i + 1)..].Trim(), value[..i].TrimEnd());
			}
		}

		return new FrameNote(value);
	}
}

/// <summary>A part of the picture that is free for the notes, from the picture's own top left.</summary>
internal readonly struct FrameRoom(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
