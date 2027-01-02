using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The annotations of a treemap, which <c>docs/enhanced-diagrams.md</c> gives: the words of the whole diagram, and
/// <c>@view</c>, whose one value <c>bars</c> draws the treemap as <see cref="TreemapBarsLayoutStep"/> does.
/// </summary>
internal static class TreemapAnnotations
{
	private const string Bars = "bars";

	private static readonly AnnotationWords Words = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A treemap",
		["a statement"],
		[new AnnotationWord("view", AnnotationValue.Some, Bars, 1 << AnnotationWords.Diagram)]);

	/// <summary>Reads the annotations of <paramref name="source"/> into <paramref name="document"/>, which the parser made of it.</summary>
	public static void Read(ReadOnlySpan<char> source, DiagramParseContext context, TreemapDocument document)
	{
		var reader = new AnnotationReader(source, default, context, Words);
		try
		{
			reader.ReadPreamble();
			reader.ReadUnkept();
			reader.Finish(document);
		}
		finally
		{
			reader.Dispose();
		}

		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			var annotation = document.DiagramAnnotations[i];
			if (annotation is { Word: "view", Ignored: false } && annotation.Value != Bars)
			{
				AnnotationReader.RefuseValue(context, Words, annotation);
			}
		}
	}

	/// <summary>Whether the source asks for the treemap as bars.</summary>
	public static bool AsksForBars(TreemapDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			if (document.DiagramAnnotations[i] is { Word: "view", Ignored: false, Value: Bars })
			{
				return true;
			}
		}

		return false;
	}
}
