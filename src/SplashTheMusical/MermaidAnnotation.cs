namespace SplashTheMusical;

/// <summary>
/// An annotation, <c>%% @word value</c>: a comment on a line of its own that tells more about the statement under it, or
/// about the whole diagram. mermaid.js strips it with every other comment. A <see cref="MermaidDocument"/> holds the
/// diagram's own annotations, and a statement's model element holds the ones above the statement.
/// </summary>
/// <remarks>
/// A parse keeps an annotation that has a problem, with a warning, so a write gives the source's text back.
/// <see cref="Ignored"/> tells it apart.
/// </remarks>
public sealed class MermaidAnnotation
{
	/// <param name="word">The word after <c>@</c>, in the letters <c>a</c> to <c>z</c>.</param>
	/// <param name="value">The value on the word's line, or <c>null</c> for a word that has none.</param>
	/// <param name="line">The 1-based line of the <c>@</c> in the source, or 0 for an annotation of no source.</param>
	/// <param name="column">The 1-based column of the <c>@</c>, or 0.</param>
	public MermaidAnnotation(string word, string? value = null, int line = 0, int column = 0)
	{
		ArgumentException.ThrowIfNullOrEmpty(word);
		Word = word;
		Value = value;
		Line = line;
		Column = column;
	}

	/// <summary>The word without its <c>@</c>, such as <c>owner</c>.</summary>
	public string Word { get; }

	/// <summary>The value as written, without the space around it, or <c>null</c> when the word has none.</summary>
	public string? Value { get; }

	/// <summary>The 1-based line of the <c>@</c>, or 0.</summary>
	public int Line { get; }

	/// <summary>The 1-based column of the <c>@</c>, or 0.</summary>
	public int Column { get; }

	/// <summary>
	/// Whether the parse gave a warning for the annotation, so nothing draws it: its word is not one the statement
	/// takes, its value cannot be read, or a later annotation of the same word takes its place.
	/// </summary>
	public bool Ignored { get; internal set; }

	/// <summary>The 1-based column of the value, which a warning about the value names.</summary>
	internal int ValueColumn { get; set; }
}
