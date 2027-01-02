using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The legend of a figure: the roles, the point, the marks and the kinds that it uses, each in the order of the source's
/// definitions and then of the ones STM knows, and the shapes of a map's parts after the roles. The dashed outline of a
/// block that outlives its holder comes after the marks. Last is the line of a track past a stage that it does not have,
/// or the torn edge of what runs on past the clock or its panel, and the zigzag between two panels.
/// </summary>
/// <remarks>
/// A traced case adds how the answers that were asked and those that were not are drawn.
/// A role is used when a block has its tone from it, so <c>end</c> beside another role is not. A plain block without a
/// role and an edge of the kind <c>flow</c> have no entry.
/// </remarks>
internal static class FigureLegend
{
	/// <summary>The words beside the number of the answer that decided the traced case.</summary>
	public const string Traced = "decides the traced case";

	private const string PointSays = "a rule with more than one answer";
	private const string PassingSays = "Thin line: the track does not have this stage";
	private const string RunsOnSays = "Torn edge: runs on past the end of the picture";
	private const string RunsOnInPanelsSays = "Torn edge: goes on past its panel";
	private const string LeavesOutSays = "Zigzag: time is left out or the scale changes";
	private const double PassingWidth = 28;
	private const double TornWidth = 28;
	private const double TornHeight = 14;
	private const double ZigzagWidth = FigureLanesRenderer.ZigzagApart + (2 * FigureLanesRenderer.ZigzagDepth) + 1;
	private const double OutlivesWidth = 28;
	private const double OutlivesHeight = 16;
	private const double NumberRadius = 6;
	private const double TrailWidth = 34;

	/// <param name="places">The places of a figure with questions, or <c>null</c>.</param>
	/// <param name="passes">Whether the line of a track passes a stage that the track does not have.</param>
	/// <param name="drawn">The places of the figure, of whose lanes only what a panel shows is used.</param>
	public static List<LegendEntry> Of(FigureDocument document, DiagramTones tones, FigureColors colors, FigureQuestionsPlaces? places = null, bool passes = false, FigurePlaces? drawn = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(tones);
		ArgumentNullException.ThrowIfNull(colors);
		var (plain, lanes) = (colors[DiagramTone.Plain], drawn?.Lanes);
		var entries = new List<LegendEntry>();

		// The value of a role says whether all its blocks are ends, which are pills.
		var roles = new Dictionary<string, bool>(StringComparer.Ordinal);
		var marks = new HashSet<string>(StringComparer.Ordinal);
		var mapped = new List<FigureBlock>();
		AddParts(document.Map?.Parts ?? [], mapped);
		foreach (var blocks in new[] { document.Row?.Blocks, document.Path?.Blocks, document.Left?.Blocks, document.Right?.Blocks, document.Outcomes?.Blocks, StationsOf(document), lanes?.Bars.ConvertAll(static bar => bar.Span.Block), mapped, FigureChains.Blocks(document.Nests) })
		{
			foreach (var block in blocks ?? [])
			{
				if (FigureTones.RoleOf(block) is { } role)
				{
					roles[role] = block.End && roles.GetValueOrDefault(role, true);
				}

				if (document.Clock is not null && block.Wait)
				{
					// A wait is hatched in the tone of the role beside it too.
					roles[FigureSyntax.Wait] = false;
				}

				marks.UnionWith(block.Marks);
			}
		}

		foreach (var (name, words) in Used(document.Roles, FigureSyntax.KnownRoleTable, roles.ContainsKey))
		{
			var paint = colors[FigureTones.OfRole(document, name)];
			entries.Add(document.Clock is not null && name == FigureSyntax.Wait ? LegendEntry.Hatch(Text(name, words), paint) : LegendEntry.Box(Text(name, words), paint, roles[name]));
		}

		for (var i = 0; i < FigureSyntax.ShapeTable.Length; i++)
		{
			var shape = (FigureShape)(i + 1);
			if (mapped.Exists(block => block.Shape == shape))
			{
				entries.Add(FigureShapes.Legend(Text(FigureSyntax.ShapeTable[i].Word, FigureSyntax.ShapeTable[i].Says), shape, plain));
			}
		}

		if (HasPoint(document))
		{
			entries.Add(LegendEntry.Diamond(Text("point", document.PointWords?.Words ?? PointSays), plain.Fill, plain.Outline));
		}

		foreach (var (name, words) in Used(document.Marks, [], marks.Contains))
		{
			entries.Add(LegendEntry.Mark(words ?? name, name, plain));
		}

		if (FigureChains.Outliving(document.Nests).Count > 0)
		{
			entries.Add(LegendEntry.Drawing(FigureSyntax.OutlivesSays, OutlivesWidth, (svg, left, middle) =>
				FigurePen.Box(svg, new FigureBox(left, middle - (OutlivesHeight / 2), OutlivesWidth, OutlivesHeight), 3, plain.Fill, plain.Outline, 1.5, "stm-figure-outlives", FigureNestRenderer.OutlivesDash)));
		}

		var kinds = new HashSet<string>(StringComparer.Ordinal);
		void AddKind(string? kind)
		{
			if (kind is not null and not FigureSyntax.Flow)
			{
				_ = kinds.Add(kind);
			}
		}

		document.Left?.Edges.ForEach(edge => AddKind(edge.Kind));
		document.Right?.Edges.ForEach(edge => AddKind(edge.Kind));
		document.Tracks.ForEach(track => track.Edges.ForEach(edge => AddKind(edge.Kind)));
		if (lanes is not null)
		{
			drawn?.Routes.ForEach(route => AddKind(route.Edge.Kind));
		}

		foreach (var (name, words) in Used(document.Kinds, FigureSyntax.KnownKindTable, kinds.Contains))
		{
			entries.Add(LegendEntry.Edge(Text(name, words), tones, FigureTones.OfKind(document, name)));
		}

		AddTrace(entries, tones, colors, places);
		if (passes)
		{
			entries.Add(LegendEntry.Drawing(PassingSays, PassingWidth, (svg, left, middle) =>
			{
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{FrameLayout.Round(left)},{FrameLayout.Round(middle)}L{FrameLayout.Round(left + PassingWidth)},{FrameLayout.Round(middle)}");
				svg.WriteAttribute(SvgName.Fill, "none");
				svg.WriteAttribute(SvgName.Stroke, colors.Line);
				svg.WriteAttribute("stroke-width", FigureRenderer.PassingLine);
				svg.EndElement();
			}));
		}

		if (lanes is not null && (lanes.RunsOn || lanes.Bars.Exists(static bar => bar.IsTornAtStart || bar.IsTornAtEnd)))
		{
			entries.Add(LegendEntry.Drawing(lanes.Headers.Count > 0 ? RunsOnInPanelsSays : RunsOnSays, TornWidth, (svg, left, middle) => ClockBar.WriteTorn(
				svg,
				new ShapeBox(left, middle - (TornHeight / 2), left + TornWidth, middle + (TornHeight / 2)),
				plain.Fill,
				plain.Outline,
				1,
				"stm-legend-torn")));
		}

		if (lanes is not null && lanes.Seams.Count > 0)
		{
			entries.Add(LegendEntry.Drawing(LeavesOutSays, ZigzagWidth, (svg, left, middle) => FigureLanesRenderer.Zigzag(
				svg,
				left + (ZigzagWidth / 2),
				middle - (TornHeight / 2),
				middle + (TornHeight / 2),
				colors.Line,
				"stm-legend-zigzag")));
		}

		return entries;
	}

	/// <summary>The blocks of every track, with the ones beside them.</summary>
	private static List<FigureBlock> StationsOf(FigureDocument document)
	{
		var blocks = new List<FigureBlock>();
		foreach (var track in document.Tracks)
		{
			foreach (var station in track.Stations)
			{
				blocks.Add(station.Block);
				if (station.Beside is { } beside)
				{
					blocks.Add(beside);
				}
			}
		}

		return blocks;
	}

	/// <summary>Adds the blocks of the parts and the groups of a map.</summary>
	private static void AddParts(List<FigureMapPart> parts, List<FigureBlock> blocks)
	{
		foreach (var part in parts)
		{
			blocks.Add(part.Block);
			AddParts(part.Parts, blocks);
		}
	}

	private static void AddTrace(List<LegendEntry> entries, DiagramTones tones, FigureColors colors, FigureQuestionsPlaces? places)
	{
		if (places is null)
		{
			return;
		}

		if (places.Trail.Count > 0)
		{
			entries.Add(LegendEntry.Drawing("Asked in the traced case", TrailWidth, (svg, x, y) =>
			{
				var (from, to) = (x + NumberRadius, x + TrailWidth - NumberRadius);
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{FrameLayout.Round(from)},{FrameLayout.Round(y)}L{FrameLayout.Round(to)},{FrameLayout.Round(y)}");
				svg.WriteAttribute(SvgName.Fill, "none");
				svg.WriteAttribute(SvgName.Stroke, colors.Line);
				svg.WriteAttribute("stroke-width", 2.5);
				svg.EndElement();
				Number(svg, from, y, tones.MarkFill, null);
				Number(svg, to, y, tones.MarkFill, null);
			}));
		}

		if (places.Answers.Count > 0 && places.Answers[^1].State == FigureAnswerState.NotAsked)
		{
			var plain = colors[DiagramTone.Plain];
			entries.Add(LegendEntry.Drawing("Not asked, because an answer above it decided", 2 * NumberRadius, (svg, x, y) => Number(svg, x + NumberRadius, y, plain.Fill, plain.Outline)));
		}
	}

	private static void Number(SvgWriter svg, double x, double y, string fill, string? outline)
	{
		svg.StartElement("circle");
		svg.WriteAttribute("cx", FrameLayout.Round(x));
		svg.WriteAttribute("cy", FrameLayout.Round(y));
		svg.WriteAttribute("r", outline is null ? NumberRadius : NumberRadius - 0.5);
		svg.WriteAttribute(SvgName.Fill, fill);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute("stroke-width", 1);
		}

		svg.EndElement();
	}

	/// <summary>The used names with their words, which are STM's own for a known one that the source gives none.</summary>
	private static List<(string Name, string? Words)> Used(
		List<FigureDefinition> definitions,
		(string Word, DiagramTone Tone, string Says)[] known,
		Func<string, bool> isUsed)
	{
		var used = new List<(string Name, string? Words)>();
		var defined = new HashSet<string>(StringComparer.Ordinal);
		foreach (var definition in definitions)
		{
			if (defined.Add(definition.Name) && isUsed(definition.Name))
			{
				used.Add((definition.Name, definition.Words ?? Says(known, definition.Name)));
			}
		}

		foreach (var (word, _, says) in known)
		{
			if (!defined.Contains(word) && isUsed(word))
			{
				used.Add((word, says));
			}
		}

		return used;
	}

	private static string? Says((string Word, DiagramTone Tone, string Says)[] known, string name)
	{
		foreach (var (word, _, says) in known)
		{
			if (word == name)
			{
				return says;
			}
		}

		return null;
	}

	private static bool HasPoint(FigureDocument document)
	{
		foreach (var hop in document.Path?.Hops ?? [])
		{
			if (hop.Point is not null)
			{
				return true;
			}
		}

		return false;
	}

	private static string Text(string name, string? words)
	{
		var shown = name.Length > 0 ? char.ToUpperInvariant(name[0]) + name[1..] : name;
		return words is null ? shown : $"{shown}: {words}";
	}
}
