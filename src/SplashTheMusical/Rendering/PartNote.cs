using SplashTheMusical.Animations;

namespace SplashTheMusical.Rendering;

/// <summary>
/// A <c>@note</c> above a statement, with the element the statement draws, by the id and the kind its type's animations
/// name it with. <see cref="PartMarks"/> puts a numbered mark there.
/// </summary>
/// <param name="element">The element. A module gives one that no animation names, such as a class diagram's own note, an id of its drawing.</param>
/// <param name="text">The note, as the source gives it.</param>
/// <param name="name">What the element is called, which is the heading of a note that has none, or <c>null</c>.</param>
/// <param name="part">The part of the element the note is about, as its module numbers them, or <see cref="Whole"/>.</param>
internal sealed class PartNote(AnimationElement element, string text, string? name, int part = PartNote.Whole)
{
	/// <summary>The <see cref="Part"/> of a note about all of its element.</summary>
	public const int Whole = -1;

	public AnimationElement Element { get; } = element;

	public string Text { get; } = text;

	public string? Name { get; } = name;

	public int Part { get; } = part;

	/// <summary>The note as the frame shows it: under its own heading, or under the element's name.</summary>
	public FrameNote ToFrameNote()
	{
		var note = FrameNote.Of(Text);
		return note.Heading is null ? new FrameNote(note.Text, Name) : note;
	}
}
