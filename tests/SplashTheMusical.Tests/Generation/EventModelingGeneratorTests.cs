using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="EventModelingGenerator"/> reaches every statement, both frame kinds, every entity type and data type,
/// qualified names, sources that name earlier, later and missing frames, data references, each inline delimiter, blocks
/// of only blank lines and blocks with text, and given-when-then blocks with and without <c>when</c>.
/// </summary>
public class EventModelingGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		EventModelingGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (document.Entities.Count > 0)
				{
					parts.Add("entity");
				}

				var names = document.Frames.Select(f => f.Name).ToList();
				for (var i = 0; i < document.Frames.Count; i++)
				{
					var frame = document.Frames[i];
					parts.Add(frame.Kind.ToString());
					parts.Add(frame.EntityType.ToString());
					parts.Add(frame.EntityIdentifier.Contains('.', StringComparison.Ordinal) ? "qualified name" : "plain name");
					if (frame.Name.StartsWith('0'))
					{
						parts.Add("leading zero");
					}

					foreach (var source in frame.SourceFrames)
					{
						var at = names.IndexOf(source);
						parts.Add(at < 0 ? "missing source" : at <= i ? "earlier source" : "later source");
					}

					if (frame.DataReference is not null)
					{
						parts.Add("data reference");
					}

					if (frame.DataType is { } type)
					{
						parts.Add(type.ToString());
					}

					if (frame.DataInline is { } inline)
					{
						parts.Add("inline " + inline[0]);
					}
				}

				foreach (var data in document.Data)
				{
					parts.Add("data");
					parts.Add(data.Block.Split('\n').Skip(1).Any(l => l.Length > 0 && l != "}") ? "filled block" : "blank block");
				}

				if (document.Notes.Count > 0)
				{
					parts.Add("note");
				}

				foreach (var gwt in document.Gwts)
				{
					parts.Add(gwt.When.Count == 0 ? "gwt without when" : "gwt with when");
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"entity", "TimeFrame", "ResetFrame", .. Enum.GetNames<EventModelingEntityType>(), .. Enum.GetNames<EventModelingDataType>(),
			"qualified name", "plain name", "leading zero", "missing source", "earlier source", "later source", "data reference",
			"inline {", "inline \"", "inline '", "data", "filled block", "blank block", "note", "gwt without when", "gwt with when",
		];
		expected.Should().BeSubsetOf(seen);
	}
}
