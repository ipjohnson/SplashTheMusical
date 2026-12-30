namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The lengths the stages use, in px. Their defaults are those of <c>pxProfile.engine</c> in <c>units.ts</c> of
/// <c>@mermaid-js/core</c> 13.0.0, MIT, which are pele's constants.
/// </summary>
internal sealed class DreadMetrics
{
	/// <summary>The room between two ends on one side of a node.</summary>
	public double PortPitch { get; set; } = 16;

	/// <summary>The least room between two ends before the ends of a side are brought closer or share a place.</summary>
	public double MinPitch { get; set; } = 8;

	/// <summary>The room kept clear between a rank and the nearest track.</summary>
	public double TrackMargin { get; set; } = 18;

	/// <summary>The room between two tracks when the gap has to grow to hold them.</summary>
	public double TrackPitch { get; set; } = 10;

	/// <summary>The most the tracks of a gap spread to when it has room to spare.</summary>
	public double TrackSpread { get; set; } = 14;

	/// <summary>The room the levels of a gap keep from its ranks, for a curve to turn in.</summary>
	public double LevelMargin { get; set; } = 28;

	/// <summary>The room between two levels.</summary>
	public double LevelPitch { get; set; } = 12;

	/// <summary>The room a plain curve is taken to keep straight at each end of its gap.</summary>
	public double LevelLead { get; set; } = 12;

	/// <summary>Two plain curves nearer than this, where one runs far across, turn at levels of their own.</summary>
	public double LevelClear { get; set; } = 8;

	/// <summary>Two plain curves nearer than this turn at levels of their own.</summary>
	public double LevelTouch { get; set; } = 4;

	/// <summary>The most a node moves, with whatever it is in line with, to bring one more of its edges into line.</summary>
	public double Snap { get; set; } = 12;

	/// <summary>The most bends with no node in line with them move to bring an edge into line.</summary>
	public double BendSnap { get; set; } = 24;

	/// <summary>The room an end that leans towards where its edge goes keeps from the ends of the part of its side that ends may use.</summary>
	public double LeanClear { get; set; } = 40;

	/// <summary>Two routes that cross this near a node they share are not counted as crossing.</summary>
	public double Fan { get; set; } = 24;

	/// <summary>How far an edge from a node to itself reaches out from the node's side.</summary>
	public double Loop { get; set; } = 26;

	/// <summary>The room between an edge from a node to itself and its label, and between the labels of a group's edges to its own members.</summary>
	public double LoopGap { get; set; } = 6;

	/// <summary>How far right of its node the label of an edge from a node to itself starts.</summary>
	public double LoopLabel { get; set; } = 28;

	/// <summary>The part of a side at each corner that no end uses.</summary>
	public double Corner { get; set; } = 12;

	/// <summary>
	/// The part of a side at each corner that no end uses when the ends of the side have less than
	/// <see cref="PortPitch"/> between them. mermaid 13 has no such rule, so it is <see cref="Corner"/> until
	/// <see cref="Separate"/> sets it.
	/// </summary>
	public double CornerTight { get; set; } = 12;

	/// <summary>The room along an edge before a label at its end.</summary>
	public double EndLabelAlong { get; set; } = 4;

	/// <summary>The room between an edge and a label at its end, and between a route and a group's title.</summary>
	public double EndLabelAcross { get; set; } = 6;

	/// <summary>
	/// Gives every pair of lines side by side the room <paramref name="separation"/>: the ends on one side of a node
	/// and the tracks of a gap. The ends of a side too short for it move closer and nearer the corners, and share a
	/// place only when they would come nearer than 10 px. An arrowhead is 14 px wide.
	/// </summary>
	public void Separate(double separation)
	{
		PortPitch = separation;
		MinPitch = Math.Min(separation, 10);
		CornerTight = 6;
		TrackPitch = separation;
		TrackSpread = separation;
	}
}
