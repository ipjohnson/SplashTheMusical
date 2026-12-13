using System.Globalization;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The default measurer against the widths Chromium measured in the oracle's bundled font. The labels are SVG texts on
/// one line in mermaid's default font, whose box is as wide as the text's advance: the message texts of the corpus's
/// sequence diagrams, and the task texts and section names of its gantt charts.
/// </summary>
public class TextMeasurementTests
{
	/// <summary>mermaid's default font list. The oracle draws every family in the bundled font.</summary>
	private const string Family = "\"trebuchet ms\", verdana, arial, sans-serif";

	/// <summary>mermaid's default <c>sequence.messageFontSize</c>.</summary>
	private const double MessageFontSize = 16;

	/// <summary>mermaid's default <c>gantt.fontSize</c> and <c>gantt.sectionFontSize</c>.</summary>
	private const double GanttFontSize = 11;

	private const double Tolerance = 0.01;

	private const int MinimumSample = 1000;

	/// <summary>Config keys that change the label font or wrap the text, so a case that sets one is left out.</summary>
	private static readonly string[] FontKeys =
	[
		"wrap",
		"fontSize",
		"themeCSS",
		"sequence.wrap",
		"sequence.fontSize",
		"sequence.fontWeight",
		"sequence.fontFamily",
		"sequence.messageFontSize",
		"sequence.messageFontWeight",
		"sequence.messageFontFamily",
		"gantt.fontSize",
		"gantt.sectionFontSize",
	];

	/// <summary>
	/// The cases with a label the measurer misses by more than <see cref="Tolerance"/>, by the issue of each:
	/// CJK text and the non-breaking hyphen U+2011. The test fails once a listed case measures within it.
	/// </summary>
	private static readonly Dictionary<string, string> Known = new(StringComparer.Ordinal)
	{
		["gantt/gh-mtshiba-mitou-docs-1"] = "#644",
		["gantt/ms-microsoft-fluentui-1"] = "#644",
		["sequence/gh-heisthesisko-azure-se-bootcamp-2"] = "#644",
		["sequence/gh-nullpointexception-i-agent-sphere-1"] = "#644",
	};

	[VerifyTest]
	public void MeasuresTheOracleLabelsWithinOnePercent()
	{
		var sample = SequenceLabels().Concat(GanttLabels()).ToList();
		var misses = sample
			.Select(label => (label, measured: TextMeasurer.Default.Measure(label.Text, new FontSpec(Family, label.Size, label.Weight)).Width))
			.Where(pair => Math.Abs(pair.measured - pair.label.Width) > Tolerance * pair.label.Width)
			.ToList();
		var missed = misses.Select(pair => pair.label.Case.Replace('\\', '/')).ToHashSet(StringComparer.Ordinal);
		var problems = misses
			.Where(pair => !Known.ContainsKey(pair.label.Case.Replace('\\', '/')))
			.Select(pair => string.Create(CultureInfo.InvariantCulture, $"{pair.label.Case}: \"{pair.label.Text}\" is {pair.measured:0.###}, the oracle's {pair.label.Width}"))
			.Concat(Known.Keys.Where(k => !missed.Contains(k)).Select(k => $"{k} measures within {Tolerance:P0} now, so its entry for {Known[k]} can go"))
			.ToList();

		sample.Count.Should().BeGreaterThanOrEqualTo(MinimumSample);
		problems.Should().BeEmpty($"{string.Join("\n", problems)}");
	}

	/// <summary>A host's measurer built from the files the default tables are generated from measures what the default measures.</summary>
	[VerifyTest]
	public void AMeasurerOfTheLiberationSansFilesGivesTheDefaultMetrics()
	{
		var fonts = Path.Combine(CorpusCheck.RepositoryRoot, "tools", "oracle", "fonts");
		var measurer = FontFileTextMeasurer.FromBytes(
			"Liberation Sans",
			[.. new[] { "Regular", "Bold", "Italic", "BoldItalic" }.Select(face => File.ReadAllBytes(Path.Combine(fonts, $"LiberationSans-{face}.ttf")))]);
		var sample = SequenceLabels().Concat(GanttLabels()).ToList();
		var misses = new List<string>();
		foreach (var label in sample)
		{
			foreach (var style in new[] { FontStyle.Normal, FontStyle.Italic })
			{
				var font = new FontSpec(Family, label.Size, label.Weight, style);
				var expected = TextMeasurer.Default.Measure(label.Text, font);
				var measured = measurer.Measure(label.Text, font);
				if (Math.Abs(measured.Width - expected.Width) > 0.01
					|| Math.Abs(measured.Ascent - expected.Ascent) > 0.01
					|| Math.Abs(measured.Descent - expected.Descent) > 0.01)
				{
					misses.Add($"{label.Case}: \"{label.Text}\" {style} is {measured}, the default's {expected}");
				}
			}
		}

		sample.Count.Should().BeGreaterThanOrEqualTo(MinimumSample);
		misses.Should().BeEmpty($"{string.Join("\n", misses)}");
	}

	/// <summary>The message texts whose box the facts name without doubt: the only message between its two actors.</summary>
	private static IEnumerable<Label> SequenceLabels()
	{
		foreach (var (name, facts) in Cases("sequence/"))
		{
			var messages = facts.Facts
				.Select(line => line.Split('\t'))
				.Where(fields => fields[0] == "message" && fields.Length == 6)
				.GroupBy(fields => fields[1] + " --> " + fields[2])
				.Where(group => group.Count() == 1)
				.ToDictionary(group => group.Key, group => group.Single()[5]);
			foreach (var box in facts.Boxes.Select(Box.Parse).Where(box => box.Kind == "message-text"))
			{
				if (messages.TryGetValue(box.Name, out var text) && IsPlain(text))
				{
					yield return new Label(name, text, MessageFontSize, box.Rect.Width);
				}
			}
		}
	}

	/// <summary>
	/// The task texts, named by section and task, and the section names. Milestones and <c>vert</c> markers, the tasks
	/// that take no time, are drawn beside their marker and are left out. mermaid's gantt stylesheet draws the text of a
	/// task with a <c>click</c> in bold.
	/// </summary>
	private static IEnumerable<Label> GanttLabels()
	{
		foreach (var (name, facts) in Cases("gantt/"))
		{
			var clicked = File.ReadLines(Path.Combine(CorpusCheck.CorpusRoot, name + ".mmd"))
				.Select(line => line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
				.Where(words => words.Length >= 2 && words[0] == "click")
				.Select(words => words[1])
				.ToHashSet(StringComparer.Ordinal);
			var tasks = facts.Facts
				.Select(line => line.Split('\t'))
				.Where(fields => fields[0] == "task" && fields.Length >= 6 && fields[4] != fields[5])
				.GroupBy(fields => fields[1] + " / " + fields[2])
				.Where(group => group.Count() == 1)
				.ToDictionary(group => group.Key, group => group.Single());
			foreach (var box in facts.Boxes.Select(Box.Parse))
			{
				if (box.Kind == "task-text" && tasks.TryGetValue(box.Name, out var task) && IsPlain(task[2]))
				{
					var weight = clicked.Contains(task[3]) ? 700 : 400;
					yield return new Label(name, task[2], GanttFontSize, box.Rect.Width, weight);
				}
				else if (box.Kind == "section" && !box.Name.Contains(" #", StringComparison.Ordinal) && IsPlain(box.Name))
				{
					yield return new Label(name, box.Name, GanttFontSize, box.Rect.Width);
				}
			}
		}
	}

	/// <summary>
	/// The accepted cases of a type that set no font key and break no line with a <c>br</c> tag, without the third-party
	/// cases the ledgers list.
	/// </summary>
	private static IEnumerable<(string Name, CaseFacts Facts)> Cases(string folder)
	{
		var listed = LedgerFolder.ListedThirdParty();
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(name => name.Replace('\\', '/').StartsWith(folder, StringComparison.Ordinal) && !listed.Lists(name)))
		{
			var facts = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			var source = File.ReadAllText(Path.Combine(CorpusCheck.CorpusRoot, name + ".mmd"));
			if (facts.Accepted
				&& !source.Contains("<br", StringComparison.OrdinalIgnoreCase)
				&& !source.Contains("wrap", StringComparison.OrdinalIgnoreCase)
				&& !facts.Facts.Any(line => FontKeys.Any(key => line.StartsWith("config\t" + key + "\t", StringComparison.Ordinal))))
			{
				yield return (name, facts);
			}
		}
	}

	/// <summary>True for text with no markup, entity or math, which the facts would not show as drawn.</summary>
	private static bool IsPlain(string text) =>
		text.Length > 0
		&& text.Trim().Length == text.Length
		&& !text.Contains('<', StringComparison.Ordinal)
		&& !text.Contains('#', StringComparison.Ordinal)
		&& !text.Contains('&', StringComparison.Ordinal)
		&& !text.Contains("$$", StringComparison.Ordinal)
		&& !text.Contains("\\n", StringComparison.Ordinal);

	private sealed record Label(string Case, string Text, double Size, double Width, int Weight = 400);
}
