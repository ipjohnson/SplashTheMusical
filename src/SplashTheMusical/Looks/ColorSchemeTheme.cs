using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// The theme of a <see cref="ColorSchemeLook"/>: mermaid's <c>base</c> theme, given the variables
/// <see cref="Variables"/> derives from the scheme as its theme variables. <c>base</c> derives the rest from them, and
/// a theme variable of the config wins over the scheme's of the same name.
/// </summary>
internal sealed class ColorSchemeTheme(string themeName, SchemePalette palette) : IThemeProvider
{
	private readonly OrderedDictionary<string, MermaidValue> _variables = Variables(palette);

	public bool HasTheme(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		return string.Equals(name, themeName, StringComparison.Ordinal);
	}

	/// <inheritdoc/>
	/// <exception cref="MermaidFormatException">A colour of <paramref name="overrides"/> the theme reads is not a colour.</exception>
	public MermaidValue GetThemeVariables(string name, MermaidValue? overrides)
	{
		if (!HasTheme(name))
		{
			throw new ArgumentException($"No theme is named '{name}'.", nameof(name));
		}

		if (overrides is { Kind: MermaidValueKind.Null })
		{
			return MermaidThemes.Default.GetThemeVariables("base", overrides);
		}

		var variables = new OrderedDictionary<string, MermaidValue>(_variables, StringComparer.Ordinal);
		if (overrides is { Kind: MermaidValueKind.Mapping })
		{
			foreach (var (key, value) in overrides.Entries)
			{
				Merge(variables, key, value);
			}
		}

		return MermaidThemes.Default.GetThemeVariables("base", MermaidValue.FromEntries(variables));
	}

	/// <summary>
	/// The theme variables the scheme sets: those <c>base</c> derives from, and those it sets to fixed colours of a light
	/// page or derives in a way that leaves text unreadable.
	/// </summary>
	internal static OrderedDictionary<string, MermaidValue> Variables(SchemePalette p)
	{
		var text = p.Text.Hex;
		var border = p.Border.Hex;
		var line = p.Line.Hex;
		var background = p.Background.Hex;
		var surface = p.Surface.Hex;
		var cluster = p.Cluster.Hex;
		var accent = p.Accent.Hex;
		var muted = p.Muted.Hex;
		var series = new SchemeColor[p.Series.Length];
		for (var i = 0; i < series.Length; i++)
		{
			series[i] = SchemeColor.Mix(p.Series[i], p.Background, 0.75);
		}

		var crit = SchemeColor.Mix(p.Blocked, p.Background, 0.3);
		var task = SchemeColor.Mix(p.Accent, p.Background, 0.25);
		var done = SchemeColor.Mix(p.Muted, p.Background, 0.25);
		var taskText = SchemeColor.Readable(p.Text, [p.Secondary, task, done, crit, p.Background]).Hex;

		var v = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		void Set(string key, string color) => v[key] = MermaidValue.FromString(color);

		v["darkMode"] = MermaidValue.FromBoolean(p.Dark);
		Set("background", background);
		Set("primaryColor", surface);
		Set("primaryBorderColor", border);
		Set("primaryTextColor", text);
		Set("secondaryColor", p.Secondary.Hex);
		Set("secondaryBorderColor", accent);
		Set("secondaryTextColor", text);
		Set("tertiaryColor", cluster);
		Set("tertiaryBorderColor", p.ClusterBorder.Hex);
		Set("tertiaryTextColor", text);
		Set("noteBkgColor", p.Note.Hex);
		Set("noteBorderColor", p.NoteBorder.Hex);
		Set("noteTextColor", text);
		Set("lineColor", line);
		Set("arrowheadColor", line);
		Set("defaultLinkColor", line);
		Set("textColor", text);
		Set("titleColor", text);
		Set("mainBkg", surface);
		Set("nodeBkg", surface);
		Set("nodeBorder", border);
		Set("nodeTextColor", text);
		Set("clusterBkg", cluster);
		Set("clusterBorder", p.ClusterBorder.Hex);
		Set("edgeLabelBackground", background);
		Set("actorBkg", surface);
		Set("actorBorder", border);
		Set("actorTextColor", text);
		Set("actorLineColor", p.ClusterBorder.Hex);
		Set("signalColor", line);
		Set("signalTextColor", text);
		Set("labelBoxBkgColor", surface);
		Set("labelBoxBorderColor", border);
		Set("labelTextColor", text);
		Set("loopTextColor", text);
		Set("activationBkgColor", p.Secondary.Hex);
		Set("activationBorderColor", accent);
		Set("sequenceNumberColor", SchemeColor.Readable(p.Background, [p.Line]).Hex);
		Set("stateBkg", surface);
		Set("stateLabelColor", text);
		Set("labelBackgroundColor", background);
		Set("transitionColor", line);
		Set("transitionLabelColor", text);
		Set("compositeBackground", background);
		Set("compositeTitleBackground", surface);
		Set("compositeBorder", border);
		Set("altBackground", cluster);
		Set("specialStateColor", line);
		Set("errorBkgColor", cluster);
		Set("errorTextColor", text);
		Set("classText", text);
		Set("rowOdd", p.RowOdd.Hex);
		Set("rowEven", p.RowEven.Hex);
		Set("attributeBackgroundColorOdd", p.RowOdd.Hex);
		Set("attributeBackgroundColorEven", p.RowEven.Hex);
		Set("requirementBackground", surface);
		Set("requirementBorderColor", border);
		Set("requirementTextColor", text);
		Set("relationColor", line);
		Set("relationLabelBackground", background);
		Set("relationLabelColor", text);
		Set("personBkg", surface);
		Set("personBorder", border);
		Set("rectBkgColor", cluster);
		Set("gridColor", SchemeColor.Mix(p.Foreground, p.Background, 0.15).Hex);
		Set("sectionBkgColor", cluster);
		Set("altSectionBkgColor", background);
		Set("sectionBkgColor2", surface);
		Set("excludeBkgColor", SchemeColor.Mix(p.Muted, p.Background, 0.08).Hex);
		Set("taskBkgColor", p.Secondary.Hex);
		Set("taskBorderColor", accent);
		Set("activeTaskBkgColor", task.Hex);
		Set("activeTaskBorderColor", accent);
		Set("doneTaskBkgColor", done.Hex);
		Set("doneTaskBorderColor", muted);
		Set("critBkgColor", crit.Hex);
		Set("critBorderColor", p.Blocked.Hex);
		Set("todayLineColor", p.Blocked.Hex);
		Set("vertLineColor", accent);
		Set("taskTextColor", taskText);
		Set("taskTextOutsideColor", text);
		Set("taskTextLightColor", taskText);
		Set("taskTextDarkColor", taskText);
		Set("taskTextClickableColor", accent);
		for (var i = 0; i < series.Length; i++)
		{
			Set("pie" + (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), series[i].Hex);
		}

		Set("pieTitleTextColor", text);
		Set("pieSectionTextColor", SchemeColor.Readable(p.Text, series).Hex);
		Set("pieLegendTextColor", text);
		Set("pieStrokeColor", background);
		Set("pieOuterStrokeColor", border);
		Set("quadrant1Fill", surface);
		Set("quadrant2Fill", cluster);
		Set("quadrant3Fill", p.RowEven.Hex);
		Set("quadrant4Fill", p.RowOdd.Hex);
		Set("quadrant1TextFill", text);
		Set("quadrant2TextFill", text);
		Set("quadrant3TextFill", text);
		Set("quadrant4TextFill", text);
		Set("quadrantPointFill", accent);
		Set("quadrantPointTextFill", text);
		Set("quadrantXAxisTextFill", text);
		Set("quadrantYAxisTextFill", text);
		Set("quadrantInternalBorderStrokeFill", border);
		Set("quadrantExternalBorderStrokeFill", border);
		Set("quadrantTitleFill", text);
		var chart = DiagramTones.SeriesOf(p.Background, p.Accent);
		v["xyChart"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["backgroundColor"] = MermaidValue.FromString(background),
			["plotColorPalette"] = MermaidValue.FromString(string.Join(',', chart)),
			["dataLabelColor"] = MermaidValue.FromString(DiagramTones.SeriesText(p.Text, chart)),
			[OutsideLabel] = MermaidValue.FromString(text),
		});
		v["packet"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["startByteColor"] = MermaidValue.FromString(text),
			["endByteColor"] = MermaidValue.FromString(text),
			["labelColor"] = MermaidValue.FromString(text),
			["titleColor"] = MermaidValue.FromString(text),
			["blockStrokeColor"] = MermaidValue.FromString(border),
			["blockFillColor"] = MermaidValue.FromString(surface),
		});
		v["cynefin"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["boundaryColor"] = MermaidValue.FromString(line),
			["cliffColor"] = MermaidValue.FromString(p.Blocked.Hex),
			["arrowColor"] = MermaidValue.FromString(line),
			["complexBg"] = MermaidValue.FromString(series[4].Hex),
			["complicatedBg"] = MermaidValue.FromString(series[0].Hex),
			["chaoticBg"] = MermaidValue.FromString(series[2].Hex),
			["clearBg"] = MermaidValue.FromString(series[5].Hex),
			["confusionBg"] = MermaidValue.FromString(series[6].Hex),
			["textColor"] = MermaidValue.FromString(text),
			["labelColor"] = MermaidValue.FromString(text),
		});
		return v;
	}

	/// <summary>
	/// The colour of an XY chart's value above its bar, where <c>dataLabelColor</c> is not readable on the background.
	/// Only STM's looks and colour schemes set it. Their <c>dataLabelColor</c> is readable on a bar, so it is dark on a
	/// dark background too.
	/// </summary>
	internal const string OutsideLabel = "dataLabelOutsideColor";

	/// <summary>
	/// Sets a theme variable of the config over a look's. A mapping such as <c>xyChart</c> keeps the look's keys the
	/// config does not name.
	/// </summary>
	internal static void Merge(OrderedDictionary<string, MermaidValue> variables, string key, MermaidValue value)
	{
		if (value.Kind != MermaidValueKind.Mapping || !variables.TryGetValue(key, out var own) || own.Kind != MermaidValueKind.Mapping)
		{
			variables[key] = value;
			return;
		}

		var merged = new OrderedDictionary<string, MermaidValue>(own.Entries, StringComparer.Ordinal);
		foreach (var (name, item) in value.Entries)
		{
			merged[name] = item;
		}

		variables[key] = MermaidValue.FromEntries(merged);
	}
}
