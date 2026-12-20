using System.Globalization;
using System.Net;
using System.Text;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>
/// The pages of <c>mise run death-rattle-dazzle-sheet</c>: each case drawn with <c>layout: dread</c> by one labelled
/// build, or by two side by side at one scale, with each drawing's crossings and bends as drawn, its line drawn and
/// whether it passes the gate. A drawing is the SVG STM draws, shown as an image so the SVGs' styles stay apart.
/// </summary>
internal static class DreadSheet
{
	/// <summary>The most a drawing is shown wide, in CSS pixels.</summary>
	public const double MostWidth = 860;

	/// <summary>The most a drawing is shown high, in CSS pixels.</summary>
	public const double MostHeight = 1000;

	/// <summary>The fixture of the cases every layout change shows, a case, a tab and what it is there to show on each line.</summary>
	public static string CasesPath => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "death-rattle-dazzle-sheet-cases.txt");

	/// <summary>The cases of the fixture's text, in order, with what each is there to show, and a problem for each line that is not one.</summary>
	public static List<(string Case, string Why)> Cases(string text, out List<string> problems)
	{
		problems = [];
		var cases = new List<(string, string)>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var raw in text.Split('\n'))
		{
			var line = raw.TrimEnd('\r');
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t');
			if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Trim().Length == 0)
			{
				problems.Add($"not a case, a tab and what it shows: {line}");
			}
			else if (!seen.Add(parts[0]))
			{
				problems.Add($"listed twice: {parts[0]}");
			}
			else
			{
				cases.Add((parts[0], parts[1].Trim()));
			}
		}

		return cases;
	}

	/// <summary>The path of a case's SVG in a label's folder.</summary>
	public static string SvgPath(string folder, string name) => Path.Combine(folder, "svg", name + ".svg");

	/// <summary>The width and height of an SVG's view box, or of its width and height when it has none, or null.</summary>
	public static (double Width, double Height)? Size(string svg)
	{
		var end = svg.IndexOf('>', StringComparison.Ordinal);
		if (end < 0)
		{
			return null;
		}

		var tag = svg[..end];
		if (Attribute(tag, "viewBox") is { } box)
		{
			var parts = box.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length == 4 && double.TryParse(parts[2], CultureInfo.InvariantCulture, out var w) && double.TryParse(parts[3], CultureInfo.InvariantCulture, out var h))
			{
				return (w, h);
			}
		}

		return Attribute(tag, "width") is { } width && Attribute(tag, "height") is { } height
			&& double.TryParse(width, CultureInfo.InvariantCulture, out var ww) && double.TryParse(height, CultureInfo.InvariantCulture, out var hh) ? (ww, hh) : null;
	}

	/// <summary>The scale both drawings of a case are shown at: the largest up to 1 that fits each in the page's room.</summary>
	public static double Scale(params (double Width, double Height)?[] sizes)
	{
		var scale = 1.0;
		foreach (var size in sizes)
		{
			if (size is { } s && s.Width > 0 && s.Height > 0)
			{
				scale = Math.Min(scale, Math.Min(MostWidth / s.Width, MostHeight / s.Height));
			}
		}

		return scale;
	}

	/// <summary>
	/// The page of one or more labelled runs, each case a section with each run's drawing beside the last at the case's
	/// one scale. Each run is its label, its folder's path from the page and its rows by case.
	/// </summary>
	public static string Page(string title, IReadOnlyList<(string Case, string Why)> cases, IReadOnlyList<(string Label, string Folder, string FromPage, IReadOnlyDictionary<string, DreadRow> Rows)> runs)
	{
		var html = new StringBuilder();
		html.Append("<!doctype html>\n<html lang=\"en\">\n<head>\n<meta charset=\"utf-8\">\n");
		html.Append($"<title>{E(title)}</title>\n");
		html.Append("<style>\nbody { font: 14px/1.4 system-ui, sans-serif; margin: 16px; background: #fff; color: #1c2333; }\n");
		html.Append("section { margin: 0 0 24px; padding: 12px; border: 1px solid #d7dbe5; border-radius: 6px; width: max-content; }\n");
		html.Append("h2 { font-size: 16px; margin: 0 0 4px; } p.why { margin: 0 0 8px; color: #4a5266; }\n");
		html.Append(".runs { display: flex; gap: 16px; align-items: flex-start; } figure { margin: 0; }\n");
		html.Append("figcaption { font-size: 13px; margin: 0 0 6px; } figcaption b { font-size: 14px; } .fail { color: #a3261b; } .pass { color: #22663a; }\n");
		html.Append("img { display: block; border: 1px solid #eef0f5; }\n</style>\n</head>\n<body>\n");
		html.Append($"<h1>{E(title)}</h1>\n");
		foreach (var (name, why) in cases)
		{
			var sizes = runs.Select(r => File.Exists(SvgPath(r.Folder, name)) ? Size(File.ReadAllText(SvgPath(r.Folder, name))) : null).ToArray();
			var scale = Scale(sizes);
			html.Append($"<section data-case=\"{E(name)}\">\n<h2>{E(name)}</h2>\n");
			if (why.Length > 0)
			{
				html.Append($"<p class=\"why\">{E(why)}</p>\n");
			}

			html.Append($"<div class=\"runs\">\n");
			for (var i = 0; i < runs.Count; i++)
			{
				var run = runs[i];
				html.Append($"<figure>\n<figcaption><b>{E(run.Label)}</b> {Caption(run.Rows.GetValueOrDefault(name))}, shown at {scale.ToString("0.##", CultureInfo.InvariantCulture)}</figcaption>\n");
				if (sizes[i] is { } size)
				{
					var src = (run.FromPage + "/svg/" + name + ".svg").Replace('\\', '/');
					html.Append($"<img src=\"{E(src)}\" width=\"{Px(size.Width * scale)}\" height=\"{Px(size.Height * scale)}\" alt=\"{E(name)} drawn by {E(run.Label)}\">\n");
				}
				else
				{
					html.Append("<p class=\"fail\">not drawn</p>\n");
				}

				html.Append("</figure>\n");
			}

			html.Append("</div>\n</section>\n");
		}

		html.Append("</body>\n</html>\n");
		return html.ToString();
	}

	/// <summary>A drawing's crossings and bends as drawn, its line drawn and its gate.</summary>
	public static string Caption(DreadRow? row)
	{
		if (row is null)
		{
			return "<span class=\"fail\">no layout</span>";
		}

		if (row.Outcome != DreadRow.Drawn)
		{
			return $"<span class=\"fail\">{(row.Outcome == DreadRow.TooLarge ? "too large, laid out with dagre" : "failed: " + E(row.Detail))}</span>";
		}

		var faults = DreadRow.HardFaults.Concat(DreadRow.SoftFaults).Where(f => row[f] > 0).Select(f => $"{DreadTable.Words(f)} {row[f]:0}").ToList();
		var gate = faults.Count == 0 ? "<span class=\"pass\">passes the gate</span>" : $"<span class=\"fail\">fails the gate: {E(string.Join(", ", faults))}</span>";
		return $"crossings {row[nameof(DreadScore.CrossingsDrawn)]:0}, bends {row[nameof(DreadScore.BendsDrawn)]:0}, line drawn {row[nameof(DreadScore.Ink)]:0} px, {gate}";
	}

	private static string? Attribute(string tag, string name)
	{
		var at = 0;
		while ((at = tag.IndexOf(name + "=\"", at, StringComparison.Ordinal)) >= 0)
		{
			if (at > 0 && tag[at - 1] == ' ')
			{
				var start = at + name.Length + 2;
				var end = tag.IndexOf('"', start);
				return end < 0 ? null : tag[start..end];
			}

			at += name.Length;
		}

		return null;
	}

	private static string Px(double value) => Math.Max(1, Math.Round(value)).ToString(CultureInfo.InvariantCulture);

	private static string E(string text) => WebUtility.HtmlEncode(text);
}
