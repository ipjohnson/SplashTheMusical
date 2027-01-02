using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The legend of a figure: the roles, the point, the marks and the kinds that it uses, each in the order of the source's
/// definitions and then of the ones STM knows. Last is the line of a track past a stage that it does not have.
/// </summary>
/// <remarks>
/// A role is used when a block has its tone from it, so <c>end</c> beside another role is not. A plain block without a
/// role and an edge of the kind <c>flow</c> have no entry.
/// </remarks>
internal static class FigureLegend
{
	private const string PointSays = "a rule with more than one answer";

	private const string PassingSays = "Thin line: the track does not have this stage";

	private const double PassingWidth = 28;

	/// <param name="passing">The colour of the line of a track that passes a stage by, or <c>null</c> when none does.</param>
	public static List<LegendEntry> Of(FigureDocument document, DiagramTones tones, TonePaint plain, string? passing = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(tones);
		var entries = new List<LegendEntry>();

		// The value of a role says whether all its blocks are ends, which are pills.
		var roles = new Dictionary<string, bool>(StringComparer.Ordinal);
		var marks = new HashSet<string>(StringComparer.Ordinal);
		foreach (var blocks in new[] { document.Row?.Blocks, document.Path?.Blocks, document.Left?.Blocks, document.Right?.Blocks, StationsOf(document) })
		{
			foreach (var block in blocks ?? [])
			{
				if (FigureTones.RoleOf(block) is { } role)
				{
					roles[role] = block.End && roles.GetValueOrDefault(role, true);
				}

				marks.UnionWith(block.Marks);
			}
		}

		foreach (var (name, words) in Used(document.Roles, FigureSyntax.KnownRoleTable, roles.ContainsKey))
		{
			entries.Add(LegendEntry.Box(Text(name, words), FigureTones.OfRole(document, name) is var tone and not DiagramTone.Plain ? tones[tone] : plain, roles[name]));
		}

		if (HasPoint(document))
		{
			entries.Add(LegendEntry.Diamond(Text("point", document.PointWords?.Words ?? PointSays), plain.Fill, plain.Outline));
		}

		foreach (var (name, words) in Used(document.Marks, [], marks.Contains))
		{
			entries.Add(LegendEntry.Mark(words ?? name, name, plain));
		}

		var kinds = new HashSet<string>(StringComparer.Ordinal);
		void AddKind(FigureEdge edge)
		{
			if (edge.Kind is { } kind and not FigureSyntax.Flow)
			{
				_ = kinds.Add(kind);
			}
		}

		document.Left?.Edges.ForEach(AddKind);
		document.Right?.Edges.ForEach(AddKind);
		document.Tracks.ForEach(track => track.Edges.ForEach(AddKind));

		foreach (var (name, words) in Used(document.Kinds, FigureSyntax.KnownKindTable, kinds.Contains))
		{
			entries.Add(LegendEntry.Edge(Text(name, words), tones, FigureTones.OfKind(document, name)));
		}

		if (passing is not null)
		{
			entries.Add(LegendEntry.Drawing(PassingSays, PassingWidth, (svg, left, middle) =>
			{
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{FrameLayout.Round(left)},{FrameLayout.Round(middle)}L{FrameLayout.Round(left + PassingWidth)},{FrameLayout.Round(middle)}");
				svg.WriteAttribute(SvgName.Fill, "none");
				svg.WriteAttribute(SvgName.Stroke, passing);
				svg.WriteAttribute("stroke-width", FigureRenderer.PassingLine);
				svg.EndElement();
			}));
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
