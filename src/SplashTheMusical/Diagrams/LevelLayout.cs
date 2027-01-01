using SplashTheMusical.Levels;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams;

/// <summary>The level a render draws, with the way down to it, its page and filter, and the frame it is drawn in.</summary>
internal sealed class LevelLayout : DiagramLayout
{
	internal LevelLayout(LevelView view)
		: this(view, view.Height)
	{
	}

	/// <summary>A drawing of <paramref name="height"/>, which an outline that lies over others takes from the frame.</summary>
	internal LevelLayout(LevelView view, double height)
		: base(view.Frame.Width, height)
	{
		View = view;
		ViewBox = new SvgViewBox(0, 0, view.Frame.Width, height);
	}

	public LevelView View { get; }

	/// <summary>
	/// The levels an animation's drill steps show, the top level first, which the render draws as layers, or
	/// <c>null</c> when it shows one level.
	/// </summary>
	public IReadOnlyList<LevelTrail>? Played { get; init; }

	/// <summary>The index in <see cref="Played"/> of the level shown at the end of the cycle, which <see cref="View"/> shows.</summary>
	public int Final { get; init; }
}
