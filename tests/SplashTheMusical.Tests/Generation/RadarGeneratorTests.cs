using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Radar;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="RadarGenerator"/> reaches every statement, both kinds of entries, every option and every kind of label and value.</summary>
public class RadarGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		RadarGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>
				{
					document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" },
					document.Axes.Count == 0 ? "no axes" : "axes",
					document.Curves.Count == 0 ? "no curves" : "curves",
				};
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				AddOption(parts, "showLegend", document.ShowLegend);
				AddOption(parts, "ticks", document.Ticks);
				AddOption(parts, "max", document.Max);
				AddOption(parts, "min", document.Min);
				AddOption(parts, "graticule", document.Graticule);
				foreach (var axis in document.Axes)
				{
					parts.Add(Label(axis.Label));
				}

				foreach (var curve in document.Curves)
				{
					parts.Add(Label(curve.Label));
					if (curve.Entries[0].Axis is null)
					{
						parts.Add("entries by position");
					}
					else
					{
						parts.Add("entries by axis");
						if (curve.Entries.Count > document.Axes.Select(a => a.Name).Distinct().Count())
						{
							parts.Add("extra entries");
						}

						if (!curve.Entries.Select(e => e.Axis).Take(document.Axes.Count).SequenceEqual(document.Axes.Select(a => a.Name)))
						{
							parts.Add("entries out of order");
						}
					}

					foreach (var entry in curve.Entries)
					{
						parts.Add(entry.Value switch
						{
							0 => "zero",
							> 1e21 or < 1e-6 => "exponent",
							_ when entry.Value % 1 != 0 => "decimal",
							_ => "whole",
						});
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
			"no title", "empty title", "title", "no axes", "axes", "no curves", "curves", "accTitle", "accDescr", "accDescr block",
			"showLegend", "ticks", "max", "min", "graticule", "no label", "empty label", "label", "escaped label", "entries by position",
			"entries by axis", "extra entries", "entries out of order", "zero", "exponent", "decimal", "whole",
		];
		expected.Should().BeSubsetOf(seen);
	}

	private static void AddOption<T>(List<string> parts, string name, T? value)
		where T : struct
	{
		if (value is not null)
		{
			parts.Add(name);
		}
	}

	private static string Label(string? label) => label switch
	{
		null => "no label",
		"" => "empty label",
		_ when label.AsSpan().IndexOfAny("\"\\\n") >= 0 => "escaped label",
		_ => "label",
	};
}
