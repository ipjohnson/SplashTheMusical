namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The buffers the stages of one layout share, which a caller keeps between layouts. pele takes its typed arrays from
/// a stack in a module-level buffer. Here each buffer is a field of an object the caller owns, grown when a level
/// needs more, so nothing is kept between calls but what the caller keeps.
/// </summary>
internal sealed class DreadScratch
{
	public int[] Start { get; set; } = [];

	/// <summary>What one layout of a diagram makes, kept for the next.</summary>
	public DreadArena Arena { get; } = new();

	/// <summary>The counter of the crossings of a diagram's routes, which keeps its buffers.</summary>
	public DreadCrossings Crossings { get; } = new();

	public int[] Fill { get; set; } = [];

	public int[] Cursor { get; set; } = [];

	public int[] Out { get; set; } = [];

	public int[] Stack { get; set; } = [];

	public byte[] Fed { get; set; } = [];

	public byte[] State { get; set; } = [];

	public int[] From { get; set; } = [];

	public int[] To { get; set; } = [];

	public int[] Length { get; set; } = [];

	public int[] OutStart { get; set; } = [];

	public int[] InStart { get; set; } = [];

	public int[] OutEdges { get; set; } = [];

	public int[] InEdges { get; set; } = [];

	public int[] Rank { get; set; } = [];

	public int[] InDegree { get; set; } = [];

	public int[] Topo { get; set; } = [];

	public int[] Stamp { get; set; } = [];

	public int[] Spare { get; set; } = [];

	/// <summary>The order of the items as the order stage left it, for each of the layouts a level's choice tries.</summary>
	public int[] KeptOrder { get; set; } = [];

	/// <summary>The offsets of the segments' ends as the items were made with them.</summary>
	public double[] KeptFromOffset { get; set; } = [];

	public double[] KeptToOffset { get; set; } = [];

	public double[] Keys { get; set; } = [];

	/// <summary>The host's way to stop the layout part way, or null for none.</summary>
	public DreadCheck? Check { get; set; }

	/// <summary>The graph of the level being laid out, which <see cref="DreadItems"/> builds.</summary>
	public DreadGraph Graph { get; } = new();

	/// <summary>The order stage's buffers.</summary>
	public DreadOrder Order { get; } = new();

	/// <summary>The place stage's buffers.</summary>
	public DreadPlaces Places { get; } = new();

	/// <summary>The end stage's sides.</summary>
	public DreadEnds Ends { get; } = new();

	/// <summary>The buffers of the stage that brings edges into line.</summary>
	public DreadLines Lines { get; } = new();

	/// <summary>The pieces of the edges and their tracks.</summary>
	public DreadTracks Tracks { get; } = new();

	/// <summary>The route stage's buffers.</summary>
	public DreadRoutes Routes { get; } = new();

	/// <summary><paramref name="buffer"/> when it holds <paramref name="count"/> items, or a longer one. Its items are not cleared.</summary>
	public static int[] Ints(int[] buffer, int count) => buffer.Length >= count ? buffer : new int[Grow(buffer.Length, count)];

	public static double[] Doubles(double[] buffer, int count) => buffer.Length >= count ? buffer : new double[Grow(buffer.Length, count)];

	public static byte[] Bytes(byte[] buffer, int count) => buffer.Length >= count ? buffer : new byte[Grow(buffer.Length, count)];

	private static int Grow(int length, int count) => Math.Max(count, Math.Max(16, length * 2));

	/// <summary>The numbers its buffers have room for, which a host that keeps it between layouts reads to bound what it keeps.</summary>
	public long Size =>
		Start.Length + Fill.Length + Cursor.Length + Out.Length + Stack.Length + Fed.Length + State.Length
		+ From.Length + To.Length + Length.Length + OutStart.Length + InStart.Length + OutEdges.Length
		+ InEdges.Length + Rank.Length + InDegree.Length + Topo.Length + Stamp.Length + Spare.Length
		+ KeptOrder.Length + KeptFromOffset.Length + KeptToOffset.Length + Arena.Size + Crossings.Size
		+ Keys.Length + Graph.Size + Order.Size + Places.Size + Ends.Size + Lines.Size + Tracks.Size
		+ Routes.Size;
}
