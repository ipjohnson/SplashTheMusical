using CsCheck;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random Ishikawa diagrams in the form <see cref="IshikawaParser"/> gives them: an effect with up to five causes, nested
/// up to four levels below it, or, one time in twenty, no effect. Texts are <see cref="GenText.Line"/> text, with
/// quotes, brackets, entity codes and HTML line breaks, and texts that hold <c>%%</c> or the word <c>ishikawa</c> after
/// their start.
/// </summary>
/// <remarks>
/// A text is one line, because the lexer reads a line as one <c>TEXT</c>. No text starts with <c>%%</c> or with the word
/// <c>ishikawa</c>, which lex as a comment and the keyword.
/// </remarks>
public static class IshikawaGenerator
{
	private static readonly Gen<string> Text = Gen.Frequency(
		(8, GenText.Line),
		(2, Gen.OneOf("Blurry Photo", "Cause A", "1-3-1", "ishikawas", "Ishikawa_x", "x ishikawa", "a %% b", "100% sure", "-beta", "#quot;effect#quot;")));

	public static Gen<IshikawaDocument> Document { get; } =
		Gen.Frequency(
			(1, Gen.Const(0).Select(_ => new IshikawaDocument())),
			(19, Node(4).Select(root => new IshikawaDocument { Root = root }))).WithNestedNotes();

	/// <summary>A node with up to <paramref name="depth"/> levels below it.</summary>
	private static Gen<IshikawaNode> Node(int depth) =>
		depth == 0
			? Text.Select(text => new IshikawaNode(text))
			: Gen.Frequency(
				(1, Text.Select(text => new IshikawaNode(text))),
				(2, Gen.Select(Text, Node(depth - 1).List[0, 5], (text, children) => new IshikawaNode(text) { Children = children })));
}
