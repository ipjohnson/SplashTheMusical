namespace SplashTheMusical.Conformance;

/// <summary>
/// STM draws every corpus case it draws in the stylesheet output in <see cref="SvgOutput.Attributes"/> too, and the
/// sanitizer keeps that output unchanged. It has no style element and no filter.
/// </summary>
public class AttributeOutputCorpusTests
{
	[Test]
	public void EveryCaseDrawsInTheAttributeOutput()
	{
		var provider = new StmSvgs.AttributeOutput();
		var problems = new List<string>();
		var drawn = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot))
		{
			string? svg;
			try
			{
				svg = provider.Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name)).Svg;
			}
			catch (Exception e) when (e is ArgumentException or InvalidOperationException or NotSupportedException)
			{
				problems.Add($"{name}: {e.Message}");
				continue;
			}

			if (svg is null)
			{
				continue;
			}

			drawn++;
			var sanitized = SvgSanitizer.SanitizeRendererOutput(svg);
			if (sanitized.HasViolations || !ReferenceEquals(sanitized.Svg, svg))
			{
				problems.Add($"{name}: the sanitizer changed it ({string.Join(", ", sanitized.Violations)})");
			}

			if (svg.Contains("<style", StringComparison.Ordinal) || svg.Contains("<filter", StringComparison.Ordinal) || svg.Contains(" filter=", StringComparison.Ordinal))
			{
				problems.Add($"{name}: it has a style element or a filter");
			}
		}

		Verify(() => drawn == 2834);
		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}
}
