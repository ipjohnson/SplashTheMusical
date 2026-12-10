using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The <c>d</c> of one op set, the text of <see cref="RoughSvg.OpsToPath"/>, written into the writer's buffer. It ticks
/// <paramref name="check"/> once per op and gives <paramref name="budget"/> the path's length before each op.
/// </summary>
internal readonly struct RoughPathData(RoughOpSet drawing, LayoutCheck check, RoughStrokeBudget budget) : ISvgValue
{
	/// <summary>The characters to make room for before the first try: a curve with its six numbers in full is about this long.</summary>
	public const int CharsPerOp = 64;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		foreach (var item in drawing.Ops)
		{
			check.Tick();
			budget.Path(text.Length);
			if (text.Overflowed)
			{
				break;
			}

			switch (item.Kind)
			{
				case RoughOpKind.Move:
					text.Append("M");
					text.Append(item.X);
					text.Append(" ");
					text.Append(item.Y);
					text.Append(" ");
					break;
				case RoughOpKind.BCurveTo:
					text.Append("C");
					text.Append(item.X1);
					text.Append(" ");
					text.Append(item.Y1);
					text.Append(", ");
					text.Append(item.X2);
					text.Append(" ");
					text.Append(item.Y2);
					text.Append(", ");
					text.Append(item.X);
					text.Append(" ");
					text.Append(item.Y);
					text.Append(" ");
					break;
				case RoughOpKind.LineTo:
					text.Append("L");
					text.Append(item.X);
					text.Append(" ");
					text.Append(item.Y);
					text.Append(" ");
					break;
			}
		}

		text.TrimEnd(' ');
		written = text.Length;
		return !text.Overflowed;
	}

	public override string ToString() => SvgText.Format(this);
}

/// <summary>
/// The <c>d</c> of one op set in the light drawing, the text of <see cref="RoughLightPath.TryFormat"/>, written into the
/// writer's buffer.
/// </summary>
internal readonly struct RoughLightPathData(RoughOpSet drawing, bool straight, LayoutCheck check, RoughStrokeBudget budget) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written) =>
		RoughLightPath.TryFormat(drawing, straight, destination, check, budget, out written);

	public override string ToString() => SvgText.Format(this);
}
