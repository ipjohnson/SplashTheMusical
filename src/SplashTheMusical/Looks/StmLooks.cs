namespace SplashTheMusical.Looks;

/// <summary>The shapes and palettes of <see cref="StmLook"/>'s six looks.</summary>
internal static class StmLooks
{
	public static readonly StmLookShape CalmShape = new(StrokeWidth: 1.5, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 6, RoundRadius: 14, Spacing: 1.2);

	public static readonly StmLookShape PaperShape = new(StrokeWidth: 1, GroupStrokeWidth: 1, GroupDash: "5 3", CornerRadius: 2, RoundRadius: 8, Spacing: 0.85);

	public static readonly StmLookShape SoftShape = new(StrokeWidth: 2.5, GroupStrokeWidth: 1.5, GroupDash: null, CornerRadius: 12, RoundRadius: 22, Spacing: 1.45);

	public static readonly StmLookPalette CalmLight = new()
	{
		Dark = false,
		Background = "#f8fafc",
		Node = new("#ffffff", "#7b8aa3"),
		NodeText = "#1e293b",
		Text = "#1e293b",
		Line = "#64748b",
		Group = new("#eef2f7", "#c5cfdc"),
		GroupTitle = "#475569",
		Note = new("#fdf6e3", "#d9c48a"),
		NoteText = "#3d3522",
		Lifeline = "#a3b1c4",
		Activation = "#e2e8f0",
		RowEven = "#f1f5f9",
		Idle = new("#f1f5f9", "#94a3b8"),
		Active = new("#dbeafe", "#2563eb"),
		Done = new("#dcfce7", "#15803d"),
		Blocked = new("#fee2e2", "#b91c1c"),
	};

	public static readonly StmLookPalette CalmDark = new()
	{
		Dark = true,
		Background = "#0f172a",
		Node = new("#1e293b", "#64748b"),
		NodeText = "#e2e8f0",
		Text = "#e2e8f0",
		Line = "#94a3b8",
		Group = new("#162033", "#334155"),
		GroupTitle = "#a5b4c8",
		Note = new("#3b3420", "#8a7a4a"),
		NoteText = "#f5ecd0",
		Lifeline = "#475569",
		Activation = "#334155",
		RowEven = "#243247",
		Idle = new("#141d2f", "#52627a"),
		Active = new("#172554", "#60a5fa"),
		Done = new("#052e16", "#4ade80"),
		Blocked = new("#450a0a", "#f87171"),
	};

	public static readonly StmLookPalette PaperLight = new()
	{
		Dark = false,
		Background = "#fbf8f2",
		Node = new("#fffdf9", "#4a443b"),
		NodeText = "#2a2520",
		Text = "#2a2520",
		Line = "#5f584d",
		Group = new("#f4efe4", "#b9ad97"),
		GroupTitle = "#5e5444",
		Note = new("#fff4cf", "#c9a94e"),
		NoteText = "#3d3420",
		Lifeline = "#b5aa96",
		Activation = "#ece5d6",
		RowEven = "#f5f0e6",
		Idle = new("#f1ede5", "#a39a8a"),
		Active = new("#e3ecfa", "#2f5aa8"),
		Done = new("#e1f0de", "#3b7a35"),
		Blocked = new("#f9e1dc", "#a8322a"),
	};

	public static readonly StmLookPalette PaperDark = new()
	{
		Dark = true,
		Background = "#1a1815",
		Node = new("#24211d", "#cfc6b6"),
		NodeText = "#eee7da",
		Text = "#eee7da",
		Line = "#a69d8e",
		Group = new("#201d19", "#5a5246"),
		GroupTitle = "#bdb29e",
		Note = new("#3a3220", "#8c7743"),
		NoteText = "#f3e6c4",
		Lifeline = "#5b544a",
		Activation = "#3a362f",
		RowEven = "#2c2924",
		Idle = new("#1d1a17", "#6f675b"),
		Active = new("#1b2a45", "#7aa2e8"),
		Done = new("#1d3320", "#7cc472"),
		Blocked = new("#3d1d19", "#e07a6e"),
	};

	public static readonly StmLookPalette SoftLight = new()
	{
		Dark = false,
		Background = "#fbfaff",
		Node = new("#f1edff", "#8a7fd0"),
		NodeText = "#2b2645",
		Text = "#2b2645",
		Line = "#7a74a0",
		Group = new("#f6f4fe", "#d8d2f3"),
		GroupTitle = "#57507d",
		Note = new("#fff6e0", "#e1c27a"),
		NoteText = "#4a3c1c",
		Lifeline = "#bdb6e0",
		Activation = "#e6e1fb",
		RowEven = "#e9e4fd",
		Idle = new("#f2f2f5", "#a9a7b8"),
		Active = new("#dbeafe", "#2563eb"),
		Done = new("#dcf5e3", "#2f8a4c"),
		Blocked = new("#fde4e4", "#c03a3a"),
	};

	public static readonly StmLookPalette SoftDark = new()
	{
		Dark = true,
		Background = "#17151f",
		Node = new("#262140", "#9d92e6"),
		NodeText = "#ebe8fb",
		Text = "#ebe8fb",
		Line = "#a39dc8",
		Group = new("#1e1b2c", "#433c66"),
		GroupTitle = "#b8b1dd",
		Note = new("#3b3322", "#9c8550"),
		NoteText = "#f5ebcf",
		Lifeline = "#4c456f",
		Activation = "#352f57",
		RowEven = "#2e2850",
		Idle = new("#1f1d2a", "#6e6a85"),
		Active = new("#1a2b52", "#6ea0ff"),
		Done = new("#173826", "#6fd394"),
		Blocked = new("#42181d", "#f2797f"),
	};
}
