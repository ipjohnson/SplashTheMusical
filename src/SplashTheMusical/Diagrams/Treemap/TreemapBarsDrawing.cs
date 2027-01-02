using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>A treemap as bars, as <see cref="TreemapBarsLayoutStep"/> places it on the canvas.</summary>
internal sealed class TreemapBarsDrawing(FrameLayout frame, double cornerRadius)
{
	public FrameLayout Frame { get; } = frame;

	public double CornerRadius { get; } = cornerRadius;

	/// <summary>The bars from top to bottom. A group comes before what it holds.</summary>
	public List<TreemapBar> Bars { get; } = [];

	/// <summary>The bars that an animation names, by their id.</summary>
	public Dictionary<string, TreemapBar> ById { get; } = new(StringComparer.Ordinal);

	/// <summary>The boxes of the texts, those of the frame among them.</summary>
	public List<ShapeBounds> TextBoxes()
	{
		var boxes = new List<ShapeBounds>();
		foreach (var bar in Bars)
		{
			boxes.Add(bar.Name.Box);
			if (bar.Value is { } value)
			{
				boxes.Add(value.Box);
			}

			if (bar.Share is { } share)
			{
				boxes.Add(share.Box);
			}
		}

		foreach (var (_, x, y, width, height) in Frame.TextBoxes())
		{
			boxes.Add(new ShapeBounds(x, y, x + width, y + height));
		}

		return boxes;
	}
}

/// <summary>A bar with its texts: a group, a value, or the small values of a group that are joined.</summary>
internal sealed class TreemapBar(ShapeBounds box, SeriesPaint paint, TreemapBarText name, TreemapBarText? value, TreemapBarText? share)
{
	/// <summary>The id of <see cref="TreemapAnimation"/>, or <c>null</c> for joined values.</summary>
	public string? Id { get; init; }

	public ShapeBounds Box { get; } = box;

	public SeriesPaint Paint { get; } = paint;

	public TreemapBarText Name { get; } = name;

	/// <summary>The value, or <c>null</c> when the config hides the values.</summary>
	public TreemapBarText? Value { get; } = value;

	/// <summary>The share of the whole, or <c>null</c> when the whole is zero.</summary>
	public TreemapBarText? Share { get; } = share;

	/// <summary>The class of the rule of its <c>classDef</c>, whose fill takes the place of <see cref="Paint"/>, or <c>null</c>.</summary>
	public string? RectClass { get; init; }

	/// <summary>The outline of a bar with a <see cref="RectClass"/> that names no <c>stroke</c>.</summary>
	public string? RectOutline { get; init; }

	/// <summary>The value and the share.</summary>
	public ShapeBounds Numbers
	{
		get
		{
			var box = Value?.Box ?? ShapeBounds.None;
			return Share is { } share ? box.Union(share.Box) : box;
		}
	}

	/// <summary>
	/// The bar with its numbers, which a mark rings. It has room at the end for the sign of the mark, and it is a little lower
	/// than the numbers' lines, so the sign does not reach the numbers of the row above.
	/// </summary>
	public ShapeBounds Marked
	{
		get
		{
			const double SignRoom = 4;
			const double Inset = 1;
			var box = Box.Union(Numbers);
			return new ShapeBounds(box.MinX, box.MinY + Inset, box.MaxX + SignRoom, box.MaxY - Inset);
		}
	}

	/// <summary>The bar with all of its texts.</summary>
	public ShapeBounds Row => Box.Union(Name.Box).Union(Numbers);
}

internal enum TreemapBarTextKind
{
	/// <summary>The name of a group.</summary>
	Group,

	/// <summary>The name of a value, and the words of joined values.</summary>
	Name,

	/// <summary>The value of a group.</summary>
	Sum,

	Value,

	Share,
}

/// <summary>A text of a bar. It starts at the left of its box.</summary>
internal sealed class TreemapBarText(TreemapBarTextKind kind, List<string> lines, ShapeBounds box, string color)
{
	public TreemapBarTextKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;

	public string Color { get; } = color;
}
