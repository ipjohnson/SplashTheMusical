using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// Spike for the collapse prototype: what a <see cref="DreadVariantEngine"/> changes, and what it read back from its run.
/// </summary>
internal sealed class DreadVariant
{
	public double Compaction { get; init; }

	/// <summary>Leave out the move of a band's end points to its last rank.</summary>
	public bool NoSinkMove { get; init; }

	/// <summary>Break each cycle at the edge declared last.</summary>
	public bool TurnLatest { get; init; }

	/// <summary>Move later items only as far as their gap needs when a border lines up.</summary>
	public bool TightAlign { get; init; }

	/// <summary>The order the author declared each node in, by node id, in place of the layout graph's order.</summary>
	public Dictionary<string, int>? Declared { get; init; }

	/// <summary>Each node's rank and place from a reference drawing, by node id.</summary>
	public Dictionary<string, (int Rank, double Place)>? Hints { get; init; }

	/// <summary>The weight of leaving a node's reference place, in crossings per place.</summary>
	public double HintWeight { get; init; }

	/// <summary>Each node's rank and place in this run, by node id.</summary>
	public Dictionary<string, (int Rank, double Place)> Captured { get; } = new(StringComparer.Ordinal);

	public string Dump { get; set; } = "";
}

/// <summary>Spike for the collapse prototype: dread with the settings of a <see cref="DreadVariant"/>.</summary>
internal sealed class DreadVariantEngine(DreadVariant variant) : ILayoutEngine
{
	public string Name => GraphLayoutChoice.Dread;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		var input = DreadLayoutEngine.Input(graph, out var slots);
		input.Compaction = variant.Compaction;
		input.NoSinkMove = variant.NoSinkMove;
		input.TurnLatest = variant.TurnLatest;
		input.TightAlign = variant.TightAlign;
		if (variant.Declared is { } declared)
		{
			for (var v = 0; v < input.NodeCount; v++)
			{
				input.NodeDeclared[v] = declared.TryGetValue(graph.Nodes[v].Id, out var order) ? order : -1;
			}
		}
		if (variant.Hints is { } hints)
		{
			input.NodeRankHint = new int[input.NodeCount];
			input.NodePlaceHint = new double[input.NodeCount];
			input.HintWeight = variant.HintWeight;
			for (var v = 0; v < input.NodeCount; v++)
			{
				if (hints.TryGetValue(graph.Nodes[v].Id, out var hint))
				{
					input.NodeRankHint[v] = hint.Rank;
					input.NodePlaceHint[v] = hint.Place;
				}
				else
				{
					input.NodeRankHint[v] = -1;
					input.NodePlaceHint[v] = double.NaN;
				}
			}
		}

		var scratch = new DreadScratch();
		var options = new DreadOptions();
		var refinement = new DreadRefinement(graph, null);
		options.ReservePairSpace = refinement.CanSpreadPairs;
		var result = DreadLayout.Run(input, scratch, options, null);
		Capture(graph, scratch);
		DreadLayoutEngine.Write(graph, result, slots);
		refinement.Apply();
		variant.Dump += string.Create(CultureInfo.InvariantCulture, $"size {graph.Width} x {graph.Height}\n");
	}

	private void Capture(LayoutGraph graph, DreadScratch scratch)
	{
		var text = new StringBuilder();
		var n = graph.Nodes.Count;
		if (scratch.NodeRank.Length < n || scratch.NodeItem.Length < n)
		{
			variant.Dump = "tree path: no ranks";
			return;
		}

		// A place across the rank, as a share of the rank's items, so ranks of different sizes compare.
		for (var v = 0; v < n; v++)
		{
			var rank = scratch.NodeRank[v];
			var item = scratch.NodeItem[v];
			var place = scratch.ItemPlace[item];
			var count = scratch.RankStart[rank + 1] - scratch.RankStart[rank];
			variant.Captured[graph.Nodes[v].Id] = (rank, count <= 1 ? 0.5 : place / (double)(count - 1));
			text.Append(CultureInfo.InvariantCulture, $"node {graph.Nodes[v].Id} rank {rank} place {place}/{count} band {scratch.NodeBand[v]}\n");
		}

		for (var b = 0; b < scratch.BandCount; b++)
		{
			text.Append(CultureInfo.InvariantCulture, $"band {b} {graph.Groups[scratch.BandGroup[b]].Id} parent {scratch.BandParent[b]} ranks {scratch.BandFirst[b]}..{scratch.BandLast[b]}\n");
		}

		for (var e = 0; e < graph.Edges.Count; e++)
		{
			if (scratch.EdgeTurned[e])
			{
				text.Append(CultureInfo.InvariantCulture, $"turned {graph.Nodes[graph.Edges[e].Source].Id} -> {graph.Nodes[graph.Edges[e].Target].Id}\n");
			}
		}

		for (var i = 0; i < n; i++)
		{
			text.Append(CultureInfo.InvariantCulture, $"walk {i} {graph.Nodes[scratch.NodeOrder[i]].Id}\n");
		}

		for (var r = 0; r < scratch.RankCount; r++)
		{
			text.Append(CultureInfo.InvariantCulture, $"rank {r} items {scratch.RankStart[r + 1] - scratch.RankStart[r]}:");
			for (var i = scratch.RankStart[r]; i < scratch.RankStart[r + 1]; i++)
			{
				var item = scratch.RankItems[i];
				var kind = "ndtbg"[scratch.ItemKind[item]];
				var label = scratch.ItemKind[item] == 0 ? graph.Nodes[scratch.ItemNode[item]].Id : kind.ToString();
				var band = scratch.ItemBand[item] < 0 ? "-" : graph.Groups[scratch.BandGroup[scratch.ItemBand[item]]].Id;
				text.Append(CultureInfo.InvariantCulture, $" {label}[{band}]@{scratch.ItemStart[item]:0}+{scratch.ItemBreadth[item]:0}");
			}

			text.Append('\n');
		}

		variant.Dump = text.ToString();
	}
}
