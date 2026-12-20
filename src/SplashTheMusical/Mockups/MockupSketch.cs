using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Mockups;

/// <summary>
/// A mockup's strokes in the <c>handDrawn</c> look, through STM's port of roughjs: each with roughjs's defaults, the
/// roughness 0.7 mermaid.js gives a node's outline and the render's <c>handDrawnSeed</c>, in the detail
/// <see cref="Looks.LookOptions.HandDrawnDetail"/> asks. The same source and seed give the same strokes.
/// </summary>
internal sealed class MockupSketch(HandDrawn handDrawn) : IMockupSketch
{
	private const double Roughness = 0.7;

	private char[] _outline = new char[256];

	/// <summary>The sketch of a render in the <c>handDrawn</c> look, or <c>null</c> in any other look.</summary>
	public static MockupSketch? For(DiagramRenderContext context) =>
		HandDrawn.For(context.Config, context) is { } handDrawn ? new MockupSketch(handDrawn) : null;

	public IReadOnlyList<string> Outline(MockupOutline outline) => Paths(RoughGenerator.Path(Format(outline), Options()));

	public IReadOnlyList<string> Line(double x1, double y1, double x2, double y2) => Paths(RoughGenerator.Line(x1, y1, x2, y2, Options()));

	private RoughOptions Options() => handDrawn.Defaults() with { Roughness = Roughness };

	private string Format(MockupOutline outline)
	{
		int written;
		while (!outline.TryFormat(_outline, out written))
		{
			_outline = new char[_outline.Length * 2];
		}

		return new string(_outline, 0, written);
	}

	private static List<string> Paths(RoughDrawable drawable)
	{
		var o = drawable.Options;
		var paths = new List<string>(drawable.Sets.Count);
		foreach (var set in drawable.Sets)
		{
			paths.Add(o.Light ? RoughLightPath.Format(set, RoughLightPath.Straight(drawable, set)) : RoughSvg.OpsToPath(set, o.Check, o.Budget));
		}

		return paths;
	}
}
