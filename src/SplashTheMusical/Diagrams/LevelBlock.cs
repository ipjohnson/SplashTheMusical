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
	/// The frame <paramref name="block"/>, the config's block <paramref name="key"/>, sets over <see cref="LevelFrame.Default"/>.
	/// A frame that cannot be drawn adds a warning to <paramref name="diagnostics"/> and gives the default.
	/// </summary>
	public static LevelFrame FrameOf(LevelConfig block, string key, ICollection<MermaidDiagnostic>? diagnostics)
	{
		if (!block.SetsFrame)
		{
			return LevelFrame.Default;
		}

		if (Frame(block, out var problem) is { } set)
		{
			return set;
		}

		diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The frame of the {key} block cannot be drawn, so the frame of 640 by 360 with 8 rows is. {problem}", 0, 0));
		return LevelFrame.Default;
	}

	/// <summary>
	/// The frame <paramref name="block"/> sets, with <see cref="LevelFrame.Default"/>'s size where it sets none, or
	/// <c>null</c> with the reason in <paramref name="problem"/> when the frame cannot be drawn.
	/// </summary>
	public static LevelFrame? Frame(LevelConfig block, out string? problem)
	{
		var standard = LevelFrame.Default;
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
