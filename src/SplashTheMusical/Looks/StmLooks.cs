namespace SplashTheMusical.Looks;

/// <summary>The shapes and palettes of <see cref="StmLook"/>'s own looks.</summary>
internal static class StmLooks
{
	public static readonly LookShape CalmShape = new(StrokeWidth: 1.5, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 6, RoundRadius: 14, Spacing: 1.2);

	public static readonly LookShape PaperShape = new(StrokeWidth: 1, GroupStrokeWidth: 1, GroupDash: "5 3", CornerRadius: 2, RoundRadius: 8, Spacing: 0.85);

	public static readonly LookShape SoftShape = new(StrokeWidth: 2.5, GroupStrokeWidth: 1.5, GroupDash: null, CornerRadius: 12, RoundRadius: 22, Spacing: 1.45);

	public static readonly LookPalette CalmLight = new()
	{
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

	public static readonly LookPalette CalmDark = new()
	{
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

	public static readonly LookPalette PaperLight = new()
	{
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

	public static readonly LookPalette PaperDark = new()
	{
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

	public static readonly LookPalette SoftLight = new()
	{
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

	public static readonly LookPalette SoftDark = new()
	{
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

	public static readonly LookShape LiftShape = new(StrokeWidth: 1, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 10, RoundRadius: 18, Spacing: 1.3);

	public static readonly LookShape StudioShape = new(StrokeWidth: 1.5, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 12, RoundRadius: 20, Spacing: 1.35);

	public static readonly LookShape MidnightShape = new(StrokeWidth: 1, GroupStrokeWidth: 1, GroupDash: null, CornerRadius: 10, RoundRadius: 18, Spacing: 1.3);

	public static readonly LookShape NeonShape = new(StrokeWidth: 2, GroupStrokeWidth: 1, GroupDash: "4 4", CornerRadius: 8, RoundRadius: 16, Spacing: 1.4);

	public static readonly LookPalette LiftLight = new()
	{
		Background = "#f4f6fa",
		Node = new("#ffffff", "#dde3ec"),
		NodeText = "#1f2937",
		Text = "#374151",
		Line = "#94a3b8",
		Group = new("#eaeef5", "#dde3ec"),
		GroupTitle = "#475569",
		Note = new("#fffbeb", "#fde68a"),
		NoteText = "#78350f",
		Lifeline = "#cbd5e1",
		Activation = "#e2e8f0",
		RowEven = "#f8fafc",
		Idle = new("#f8fafc", "#cbd5e1"),
		Active = new("#ffffff", "#3b82f6"),
		Done = new("#ecfdf5", "#34d399"),
		Blocked = new("#fef2f2", "#f87171"),
	};

	public static readonly LookPalette StudioLight = new()
	{
		Background = "#f5f5ff",
		Node = new("#e0e3ff", "#818cf8"),
		NodeText = "#1e1b4b",
		Text = "#312e81",
		Line = "#6366f1",
		Group = new("#ecedff", "#c7cbfb"),
		GroupTitle = "#4338ca",
		Note = new("#fef3c7", "#f59e0b"),
		NoteText = "#78350f",
		Lifeline = "#a5b4fc",
		Activation = "#c7d2fe",
		RowEven = "#eef0ff",
		Idle = new("#eef0f6", "#a1a8c3"),
		Active = new("#c7d2fe", "#4f46e5"),
		Done = new("#bbf7d0", "#16a34a"),
		Blocked = new("#fecaca", "#dc2626"),
	};

	public static readonly LookPalette MidnightDark = new()
	{
		Background = "#0b1020",
		Node = new("#18213a", "#2e3b5e"),
		NodeText = "#e6ebf5",
		Text = "#c3cbe0",
		Line = "#5b6b92",
		Group = new("#10172b", "#232e4b"),
		GroupTitle = "#8b98ba",
		Note = new("#2a2414", "#6b5a2a"),
		NoteText = "#f4e7c3",
		Lifeline = "#2e3b5e",
		Activation = "#232e4b",
		RowEven = "#1d2744",
		Idle = new("#141b30", "#3a4566"),
		Active = new("#1a2f5c", "#60a5fa"),
		Done = new("#0f2e25", "#34d399"),
		Blocked = new("#3a141c", "#f87171"),
	};

	public static readonly LookPalette NeonDark = new()
	{
		Background = "#07060d",
		Node = new("#151225", "#a855f7"),
		NodeText = "#f5f3ff",
		Text = "#e9d5ff",
		Line = "#22d3ee",
		Group = new("#0d0b18", "#3b2d63"),
		GroupTitle = "#c4b5fd",
		Note = new("#231a05", "#facc15"),
		NoteText = "#fef9c3",
		Lifeline = "#3b2d63",
		Activation = "#2a1f4a",
		RowEven = "#1c1830",
		Idle = new("#110f1c", "#4c4566"),
		Active = new("#0b2530", "#22d3ee"),
		Done = new("#06251a", "#4ade80"),
		Blocked = new("#2c0a14", "#fb7185"),
	};
}
