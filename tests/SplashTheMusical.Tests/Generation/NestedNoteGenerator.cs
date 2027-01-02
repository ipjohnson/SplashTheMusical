using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Tests.Generation;

/// <summary>Annotations above the statements of generated documents, and above the whole diagram.</summary>
internal static class NestedNoteGenerator
{
	/// <summary>The documents, every second one with annotations the parser refuses none of.</summary>
	public static Gen<T> WithNestedNotes<T>(this Gen<T> documents)
		where T : MermaidDocument =>
		documents.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) => Annotated(document, seed, text)));

	private static T Annotated<T>(T document, uint seed, string text)
		where T : MermaidDocument
	{
		if (seed % 2 == 0)
		{
			return document;
		}

		var random = new Random((int)seed);
		document.DiagramAnnotations = Pick(random, new("subtitle", text), new("look", "mermaid"), new("note", text), new("source", text));
		foreach (var part in NestedNoteParts.Of(document))
		{
			part.Set(Pick(random, new("note", text), new("note", "Made once: Ask @ada first")));
		}

		return document;
	}

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];
}
