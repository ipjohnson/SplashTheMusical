using SplashTheMusical.Config;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The frame of a type drawn one level at a time from its config block. The config does not reach
/// <c>SplashTheMusical.Levels</c>, whose drawing reaches the documents that reach the config, so the modules check the
/// frame here.
/// </summary>
internal static class LevelBlock
{
	/// <summary>
	/// The frame that <paramref name="block"/>, the config's block <paramref name="key"/>, sets over the default of its
	/// view, and whether the view is the outline. Only a type that <paramref name="hasOutline"/> has the view to choose. A
	/// view of another name and a frame that cannot be drawn each add a warning to <paramref name="diagnostics"/> and give
	/// the default.
	/// </summary>
	public static (LevelFrame Frame, bool Outline) Read(LevelConfig block, string key, bool hasOutline, ICollection<MermaidDiagnostic>? diagnostics)
	{
		var outline = hasOutline && block.View != LevelConfig.LevelsView;
		if (outline && block.View is { } view && view != LevelConfig.OutlineView)
		{
			diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The view '{view}' of the {key} block is not '{LevelConfig.OutlineView}' or '{LevelConfig.LevelsView}', so the outline is drawn.", 0, 0));
		}

		var standard = outline ? LevelFrame.Outline : LevelFrame.Default;
		if (!block.SetsFrame)
		{
			return (standard, outline);
		}

		if (Frame(block, standard, out var problem) is { } set)
		{
			return (set, outline);
		}

		diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The frame of the {key} block cannot be drawn, so the frame of {JsNumber.ToString(standard.Width)} by {JsNumber.ToString(standard.Height)} with {JsNumber.ToString(standard.Rows)} rows is. {problem}", 0, 0));
		return (standard, outline);
	}

	/// <summary>
	/// The frame <paramref name="block"/> sets, with the size of <paramref name="standard"/> where it sets none, or
	/// <c>null</c> with the reason in <paramref name="problem"/> when the frame cannot be drawn.
	/// </summary>
	private static LevelFrame? Frame(LevelConfig block, LevelFrame standard, out string? problem)
	{
		var rows = block.Rows ?? standard.Rows;
		if (rows < 1 || rows > int.MaxValue || Math.Floor(rows) != rows)
		{
			problem = $"Its rows are {JsNumber.ToString(rows)}, and a page holds a whole number of rows from 1.";
			return null;
		}

		var frame = new LevelFrame(block.Width ?? standard.Width, block.Height ?? standard.Height, (int)rows);
		problem = LevelRenderer.Problem(frame);
		return problem is null ? frame : null;
	}
}
