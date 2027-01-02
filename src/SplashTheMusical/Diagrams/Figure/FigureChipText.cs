namespace SplashTheMusical.Diagrams.Figure;

/// <summary>The text of an edge or of a moment with the sign of its kind before it, measured as the chip it stands on.</summary>
internal sealed class FigureChipText
{
	private const double PaddingX = 5;
	private const double PaddingY = 1;

	/// <summary>The part of a text's width that a coloured chip leaves free at each side, for a font that draws it wider than STM measures it.</summary>
	private const double Slack = 0.05;

	private readonly FigureLines _lines;
	private readonly double _signRoom;
	private readonly double _padding;

	public FigureChipText(FigureLines lines, bool hasSign)
	{
		ArgumentNullException.ThrowIfNull(lines);
		_lines = lines;
		_signRoom = hasSign ? FigureTones.SignRoom : 0;
		_padding = PaddingX + (hasSign ? Math.Ceiling(lines.Width * Slack) : 0);
		Width = Math.Ceiling(lines.Width) + _signRoom + (2 * _padding);
		Height = lines.Height + (2 * PaddingY);
	}

	public double Width { get; }

	public double Height { get; }

	/// <summary>The chip with its left and its top at a point.</summary>
	public FigureChip At(double x, double y)
	{
		var label = new FigureLabel(_lines, x + _padding + _signRoom, y + PaddingY);
		return new FigureChip(label, new FigureBox(x, y, Width, Height), _signRoom > 0 ? FigureTones.SignBefore(_lines, label.X, label.Y) : null);
	}
}
