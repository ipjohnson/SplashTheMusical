using CsCheck;
using SplashTheMusical.Diagrams.Packet;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random packet diagrams: a title, the accessibility statements and contiguous blocks in each of the three forms,
/// <c>start</c>, <c>start-end</c> and <c>+bits</c>, some wider than a row and some next to a block of the same label.
/// Labels have quotes, backslashes, line breaks and entity codes, which the writer escapes or keeps, and no HTML tag but
/// <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses. A label with <c>%%</c> loses every
/// <c>%</c>, because <c>removeDirectives</c> takes <c>%%{</c> and the text after it out.
/// </summary>
public static class PacketGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Label = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags).Select(WithoutDirectives)),
		(1, Gen.Const("")),
		(1, Gen.OneOf(Gen.Const("Port"), Gen.Const("Flag"))));

	/// <summary>A form, 0 for <c>start</c>, 1 for <c>start-end</c> and 2 for <c>+bits</c>, a width and a label.</summary>
	private static readonly Gen<(int Form, int Width, string Label)> Block = Gen.Select(Gen.Int[0, 2], Gen.Frequency((4, Gen.Int[1, 16]), (1, Gen.Int[17, 80])), Label);

	public static Gen<PacketDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Block.List[0, 10],
			(title, accTitle, accDescr, blocks) => new PacketDocument
			{
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Blocks = Contiguous(blocks),
			});

	private static List<PacketBlock> Contiguous(List<(int Form, int Width, string Label)> blocks)
	{
		var next = 0;
		var result = new List<PacketBlock>();
		foreach (var (form, width, label) in blocks)
		{
			result.Add(form switch
			{
				0 => new PacketBlock { Start = next, Label = label },
				1 => new PacketBlock { Start = next, End = next + width - 1, Label = label },
				_ => new PacketBlock { Bits = width, Label = label },
			});
			next += form == 0 ? 1 : width;
		}

		return result;
	}

	private static string WithoutDirectives(string label) =>
		label.Contains("%%", StringComparison.Ordinal) ? GenText.Without(label, "%") : label;
}
