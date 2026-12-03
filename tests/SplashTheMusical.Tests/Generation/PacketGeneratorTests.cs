using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Packet;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="PacketGenerator"/> reaches every statement, the three forms of a block, blocks wider than a row,
/// neighbours with the same label and escaped labels, and makes only blocks <c>populate</c> accepts.
/// </summary>
public class PacketGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var refused = 0;
		PacketGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (PacketParser.BlockError(document.Blocks.ToArray()) is not null)
				{
					Interlocked.Increment(ref refused);
				}

				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				parts.Add(document.Blocks.Count == 0 ? "no blocks" : "blocks");
				for (var i = 0; i < document.Blocks.Count; i++)
				{
					var block = document.Blocks[i];
					parts.Add(block switch
					{
						{ Bits: not null } => "bits",
						{ End: not null } => "range",
						_ => "bit",
					});
					if ((block.Bits ?? (block.End - block.Start + 1) ?? 1) > 32)
					{
						parts.Add("wider than a row");
					}

					if (i > 0 && document.Blocks[i - 1].Label == block.Label)
					{
						parts.Add("same label as the last");
					}

					parts.Add(block.Label.Length == 0 ? "empty label" : "label");
					if (block.Label.AsSpan().IndexOfAny("\"\\\n") >= 0)
					{
						parts.Add("escaped label");
					}
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "no blocks", "blocks", "bits", "range",
			"bit", "wider than a row", "same label as the last", "empty label", "label", "escaped label",
		];
		expected.Should().BeSubsetOf(seen);
		Verify(() => refused == 0);
	}
}
