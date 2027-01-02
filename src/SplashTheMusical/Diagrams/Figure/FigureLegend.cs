using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The legend of a figure: the roles, the point, the marks and the kinds that it uses, each in the order of the source's
/// definitions and then of the ones STM knows.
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
	private const double NumberRadius = 6;
	private const double TrailWidth = 34;

	/// <param name="places">The places of a figure with questions, or <c>null</c>.</param>
	public static List<LegendEntry> Of(FigureDocument document, DiagramTones tones, FigureColors colors, FigureQuestionsPlaces? places = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(tones);
		ArgumentNullException.ThrowIfNull(colors);
		var plain = colors[DiagramTone.Plain];
		var entries = new List<LegendEntry>();

		// The value of a role says whether all its blocks are ends, which are pills.
		var roles = new Dictionary<string, bool>(StringComparer.Ordinal);
		var marks = new HashSet<string>(StringComparer.Ordinal);
		foreach (var blocks in new[] { document.Row?.Blocks, document.Path?.Blocks, document.Left?.Blocks, document.Right?.Blocks, document.Outcomes?.Blocks })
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
		foreach (var edges in new[] { document.Left?.Edges, document.Right?.Edges })
		{
			foreach (var edge in edges ?? [])
			{
				if (edge.Kind is { } kind and not FigureSyntax.Flow)
				{
					kinds.Add(kind);
				}
			}
		}

		foreach (var (name, words) in Used(document.Kinds, FigureSyntax.KnownKindTable, kinds.Contains))
		{
			entries.Add(LegendEntry.Edge(Text(name, words), tones, FigureTones.OfKind(document, name)));
		}

		AddTrace(entries, tones, colors, places);
		return entries;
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
