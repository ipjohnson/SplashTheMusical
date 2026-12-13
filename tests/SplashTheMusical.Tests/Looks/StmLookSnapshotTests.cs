using System.Globalization;
using System.Text;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// Holds the attribute output of each of <see cref="StmLook.All"/> over <see cref="LookSpread"/> to the SVGs in
/// <c>Fixtures/Looks/&lt;look&gt;</c>. Numbers are compared to two decimals, so a last digit a platform's maths gives
/// does not fail it. <c>STM_WRITE_LOOKS=1</c> rewrites the files.
/// </summary>
public class StmLookSnapshotTests
{
	private const string WriteVariable = "STM_WRITE_LOOKS";

	private static readonly Mermaid Attributes = new(new MermaidOptions { Output = SvgOutput.Attributes });

	// The test checks text, so a busy runner's slow render is no failure.
	private static readonly ResourceLimits NoDeadline = ResourceLimits.Default with { RenderDeadline = null };

	private static string Folder => Repository.Resolve("tests/SplashTheMusical.Tests/Fixtures/Looks");

	public static IEnumerable<string> LookNames() => StmLook.All.Select(l => l.Name);

	[VerifyTest]
	[RowSource(nameof(LookNames))]
	public void EachLookDrawsTheSpreadAsItsSnapshots(string look)
	{
		var write = Environment.GetEnvironmentVariable(WriteVariable) == "1";
		var problems = new List<string>();
		foreach (var (name, source) in LookSpread.Cases(Repository.Resolve("corpus")))
		{
			var svg = SvgDocuments.Checked(Attributes.RenderSvg(source, new RenderOptions { Look = look, Limits = NoDeadline })) + "\n";
			var path = Path.Combine(Folder, look, name.Replace('/', Path.DirectorySeparatorChar) + ".svg");
			if (write)
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path)!);
				File.WriteAllText(path, svg);
				continue;
			}

			if (!File.Exists(path))
			{
				problems.Add($"{path} is missing");
			}
			else if (Normalized(File.ReadAllText(path)) != Normalized(svg))
			{
				problems.Add($"{look} {name} differs from {path}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}\nSTM_WRITE_LOOKS=1 rewrites the snapshots.");
	}

	[VerifyTest]
	public void EverySnapshotIsOfALookAndACase()
	{
		var expected = StmLook.All
			.SelectMany(l => LookSpread.Cases(Repository.Resolve("corpus")).Select(c => Path.Combine(l.Name, c.Name.Replace('/', Path.DirectorySeparatorChar) + ".svg")))
			.Order(StringComparer.Ordinal);
		var actual = Directory.GetFiles(Folder, "*.svg", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(Folder, f)).Order(StringComparer.Ordinal);

		actual.ToList().Should().Equal(expected);
	}

	/// <summary>The text with each number rounded to two decimals and line endings as <c>\n</c>.</summary>
	internal static string Normalized(string svg)
	{
		svg = svg.ReplaceLineEndings("\n");
		var text = new StringBuilder(svg.Length);
		var i = 0;
		while (i < svg.Length)
		{
			if (!char.IsAsciiDigit(svg[i]) || (i > 0 && (char.IsAsciiLetter(svg[i - 1]) || svg[i - 1] == '#')))
			{
				text.Append(svg[i++]);
				continue;
			}

			var start = i;
			while (i < svg.Length && (char.IsAsciiDigit(svg[i]) || svg[i] == '.'))
			{
				i++;
			}

			var number = svg.AsSpan(start, i - start);
			text.Append(double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
				? Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture)
				: number);
		}

		return text.ToString();
	}
}
