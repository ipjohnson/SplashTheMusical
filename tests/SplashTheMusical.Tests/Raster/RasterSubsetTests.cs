using SplashTheMusical.Benchmarks;
using SplashTheMusical.Raster;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Raster;

/// <summary>
/// Every element and attribute the attribute output can write is one the drawer draws or one docs/raster.md lists as not
/// drawn, so a name SvgValues gains fails here until the drawer knows it.
/// </summary>
public class RasterSubsetTests
{
	[VerifyTest]
	public void TheDrawerKnowsEveryElementOfTheAttributeOutput()
	{
		RasterSubset.DrawnElements.Overlaps(RasterSubset.NotDrawnElements).Should().BeFalse();
		VerifyEquivalent(Union(RasterSubset.DrawnElements, RasterSubset.NotDrawnElements), SvgValues.AttributeOutputElements.ToHashSet());
	}

	[VerifyTest]
	public void TheDrawerKnowsEveryAttributeOfTheAttributeOutput()
	{
		RasterSubset.DrawnAttributes.Overlaps(RasterSubset.NotDrawnAttributes).Should().BeFalse();
		VerifyEquivalent(Union(RasterSubset.DrawnAttributes, RasterSubset.NotDrawnAttributes), SvgValues.AttributeOutputAttributes.ToHashSet());
	}

	[VerifyTest]
	public void TheDocumentListsWhatIsNotDrawn()
	{
		var document = File.ReadAllText(Path.Combine(Repository.Root(), "docs", "raster.md"));
		var section = document[document.IndexOf("## What it does not draw", StringComparison.Ordinal)..];
		var missing = new List<string>();
		foreach (var name in Union(RasterSubset.NotDrawnElements, RasterSubset.NotDrawnAttributes))
		{
			if (!section.Contains($"`{name}`", StringComparison.Ordinal))
			{
				missing.Add(name);
			}
		}

		missing.Should().BeEmpty($"{string.Join('\n', missing)}");
	}

	private static HashSet<string> Union(IEnumerable<string> first, IEnumerable<string> second)
	{
		var union = first.ToHashSet(StringComparer.Ordinal);
		union.UnionWith(second);
		return union;
	}
}
