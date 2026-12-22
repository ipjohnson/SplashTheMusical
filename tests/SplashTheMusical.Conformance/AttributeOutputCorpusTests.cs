namespace SplashTheMusical.Conformance;

/// <summary>
/// STM draws every corpus case it draws in the stylesheet output in <see cref="SvgOutput.Attributes"/> too, and the
/// sanitizer keeps that output unchanged. It has no style element, no filter, no marker and no marker attribute, no
/// baseline attribute and no dy in em, and each text names the one family Liberation Sans, which no other element
/// names. An empty text, which the output writes so that flutter_svg draws the text before it, names none.
/// With <see cref="ResultsFile.AttributeVariable"/> set it writes each case's SVG hash, which CI compares between the
/// JIT run and the native run.
/// </summary>
public class AttributeOutputCorpusTests
{
	[VerifyTest]
	public void EveryCaseDrawsInTheAttributeOutput()
	{
		var provider = new StmSvgs.AttributeOutput();
		var stylesheet = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var outcomes = new List<(string, string)>();
		var drawn = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			var drawsWithStylesheet = stylesheet.Facts(source).Svg is not null;
			string? svg;
			try
			{
				svg = provider.Facts(source).Svg;
			}
			catch (Exception e) when (e is ArgumentException or InvalidOperationException or NotSupportedException)
			{
				problems.Add($"{name}: {e.Message}");
				outcomes.Add((name, $"throws\t{e.GetType().Name}: {e.Message}"));
				continue;
			}

			if (svg is null)
			{
				if (drawsWithStylesheet)
				{
					problems.Add($"{name}: drawn in the stylesheet output and not in the attribute output");
				}

				outcomes.Add((name, "not drawn"));
				continue;
			}

			drawn++;
			outcomes.Add((name, ResultsFile.SvgOutcome(svg)));
			var sanitized = SvgSanitizer.SanitizeRendererOutput(svg);
			if (sanitized.HasViolations || !ReferenceEquals(sanitized.Svg, svg))
			{
				problems.Add($"{name}: the sanitizer changed it ({string.Join(", ", sanitized.Violations)})");
			}

			if (svg.Contains("<style", StringComparison.Ordinal) || svg.Contains("<filter", StringComparison.Ordinal) || svg.Contains(" filter=", StringComparison.Ordinal))
			{
				problems.Add($"{name}: it has a style element or a filter");
			}

			if (svg.Contains("<marker", StringComparison.Ordinal) || svg.Contains(" marker-", StringComparison.Ordinal))
			{
				problems.Add($"{name}: it has a marker element or a marker attribute");
			}

			if (svg.Contains("-baseline=", StringComparison.Ordinal) || HasDyInEm(svg))
			{
				problems.Add($"{name}: it has a baseline attribute or a dy in em");
			}

			var texts = Count(svg, "<text ") + Count(svg, "<text>") - Count(svg, "<text></text>");
			if (Count(svg, " font-family=\"Liberation Sans\"") != texts || Count(svg, " font-family=") != texts)
			{
				problems.Add($"{name}: its {texts} texts do not each name Liberation Sans alone");
			}
		}

		ResultsFile.WriteAttributesIfRequested(outcomes);
		drawn.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static bool HasDyInEm(string svg)
	{
		for (var at = svg.IndexOf(" dy=\"", StringComparison.Ordinal); at >= 0; at = svg.IndexOf(" dy=\"", at + 1, StringComparison.Ordinal))
		{
			var start = at + 5;
			var end = svg.IndexOf('"', start);
			if (svg.AsSpan(start, end - start).EndsWith("em", StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	private static int Count(string text, string value)
	{
		var count = 0;
		for (var at = text.IndexOf(value, StringComparison.Ordinal); at >= 0; at = text.IndexOf(value, at + value.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}
}
