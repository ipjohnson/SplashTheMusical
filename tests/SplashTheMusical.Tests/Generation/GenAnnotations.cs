using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary>Random annotations that no parser refuses, for the generators of diagrams with notes above their statements.</summary>
internal static class GenAnnotations
{
	/// <summary>
	/// The documents of <paramref name="documents"/>, every second one with annotations of the whole diagram and with what
	/// <paramref name="annotate"/> puts above its statements. It calls its second argument for the annotations of each.
	/// </summary>
	public static Gen<T> WithNotes<T>(this Gen<T> documents, Action<T, Func<MermaidAnnotation[]>> annotate)
		where T : MermaidDocument =>
		documents.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) =>
		{
			if (seed % 2 == 0)
			{
				return document;
			}

			var random = new Random((int)seed);
			document.DiagramAnnotations = Pick(random, new("subtitle", text), new("look", "mermaid"), new("note", text), new("source", text));
			annotate(document, () => Pick(random, new("note", text), new("note", "Made once: Ask @ada first")));
			return document;
		}));

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];
}
