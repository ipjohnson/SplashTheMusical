using System.Globalization;
using System.Text.Json;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Treemap;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="D3Format"/> against the d3-format mermaid bundles, whose output on each specifier and value
/// <c>mise run d3-format-fixture</c> writes to Fixtures/D3Format/formats.txt, and <see cref="TreemapValueFormat"/>
/// against mermaid's <c>valueFormat</c> in node.
/// </summary>
public class D3FormatTests
{
	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "D3Format", "formats.txt"));

	[Test]
	public void EveryFormatIsD3s()
	{
		var problems = new List<string>();
		var checkedLines = 0;
		foreach (var line in Lines.Where(l => l.StartsWith("format\t", StringComparison.Ordinal)))
		{
			var fields = line.Split('\t');
			var specifier = Json(fields[1]);
			var value = double.Parse(fields[2], NumberStyles.Float, CultureInfo.InvariantCulture);
			var actual = D3Format.Create(specifier).Format(value);
			if (actual != Json(fields[3]))
			{
				problems.Add($"{fields[1]} of {fields[2]}: expected {fields[3]}, got \"{actual}\"");
			}

			checkedLines++;
		}

		problems.Take(30).Should().BeEmpty($"{problems.Count} differences:\n{string.Join('\n', problems.Take(30))}");
		checkedLines.Should().BeGreaterThanOrEqualTo(1000);
	}

	[Test]
	public void D3RefusesTheSpecifiersD3Refuses()
	{
		var problems = new List<string>();
		foreach (var line in Lines.Where(l => l.StartsWith("refuse\t", StringComparison.Ordinal)))
		{
			var fields = line.Split('\t');
			var specifier = Json(fields[1]);
			string message;
			try
			{
				_ = D3Format.Create(specifier);
				message = "ok";
			}
			catch (FormatException e)
			{
				message = e.Message;
			}

			if (message != Json(fields[2]))
			{
				problems.Add($"{fields[1]}: expected {fields[2]}, got \"{message}\"");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	[Arguments("$0,0", 1234567, "$1,234,567")]
	[Arguments("$,.2f", 1234.5, "$1.2e+3")]
	[Arguments("$,.2f", 0.5, "$0.5")]
	[Arguments("$.1%", 0.256, "$25.6%")]
	[Arguments("$.2f", 3.14159, "$3.14")]
	[Arguments("$", 1234.5, "$1234.5")]
	[Arguments(".1%", 0.256, "25.6%")]
	[Arguments(".2f", 2.5, "2.50")]
	[Arguments(",", 1234567.891, "1,234,567.891")]
	[Arguments("e", 12345, "1.234500e+4")]
	[Arguments("bad!", 1234567, "1,234,567")]
	[Arguments("", 1234, "1,234")]
	[Arguments("$,", 1234567, "$1,234,567")]
	public void TheValueFormatIsMermaids(string format, double value, string expected) =>
		TreemapValueFormat.For(MermaidValue.FromString(format), int.MaxValue).Format(value).Should().Be(expected);

	[Test]
	public void AValueFormatThatIsNotAStringFallsBackToCommas() =>
		TreemapValueFormat.For(MermaidValue.FromNumber(5), int.MaxValue).Format(1234.5).Should().Be("1,234.5");

	[Test]
	public void ARestD3RefusesAfterADollarFailsTheRenderWithD3sMessage()
	{
		var format = TreemapValueFormat.For(MermaidValue.FromString("$abc"), int.MaxValue);
		var error = Throws<MermaidParseException>(() => format.Format(1));
		error.Diagnostics[0].Message.Should().Be("invalid format: abc");
	}

	[Test]
	public void AWidthPastTheOutputLimitThrowsTheLimit() =>
		Throws<MermaidResourceLimitException>(() => D3Format.Create("99999999999999999999d", 1000).Format(1));

	private static string Json(string text) => JsonDocument.Parse(text).RootElement.GetString()!;
}
