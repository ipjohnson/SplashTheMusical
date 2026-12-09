namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// Holds the roughjs drawing of one render to the characters its output may have. It counts the strokes of the
/// pattern fills, whose count grows with the area of the shape, before they are drawn, and it reads the length of each
/// path as it is written. It calls <c>exceeded</c> with the characters the output has at least once they are more than
/// <c>maxChars</c>, and the caller's <c>exceeded</c> throws. One instance serves one render on one thread.
/// </summary>
internal sealed class RoughStrokeBudget
{
	/// <summary>
	/// The fewest characters a stroke of a fill writes, <c>M0 0 C0 0, 0 0, 0 0</c>: each line, dash, zigzag tooth and
	/// dot is at least a move and a curve.
	/// </summary>
	public const int MinCharsPerStroke = 19;

	private readonly long _maxChars;
	private readonly Action<long>? _exceeded;
	private readonly int _charsPerStroke;
	private long _strokes;

	/// <param name="maxChars">The characters the render's output may have.</param>
	/// <param name="exceeded">Gets the characters the output has at least, past <paramref name="maxChars"/>, and throws, or <c>null</c> for no limit.</param>
	/// <param name="charsPerStroke">
	/// The fewest characters a stroke of a fill writes: <see cref="MinCharsPerStroke"/>, or
	/// <see cref="RoughLightPath.MinCharsPerStroke"/> for paths that <see cref="RoughLightPath"/> writes.
	/// </param>
	public RoughStrokeBudget(long maxChars, Action<long>? exceeded, int charsPerStroke = MinCharsPerStroke)
	{
		_maxChars = maxChars;
		_exceeded = exceeded;
		_charsPerStroke = charsPerStroke;
	}

	/// <summary>Counts nothing.</summary>
	public static RoughStrokeBudget None { get; } = new(long.MaxValue, null);

	/// <summary>Counts <paramref name="strokes"/> more strokes, before they are drawn.</summary>
	public void Add(double strokes)
	{
		if (_exceeded is null || !(strokes > 0))
		{
			return;
		}

		_strokes = strokes >= long.MaxValue - _strokes ? long.MaxValue : _strokes + (long)strokes;
		var chars = _strokes >= long.MaxValue / _charsPerStroke ? long.MaxValue : _strokes * _charsPerStroke;
		if (chars > _maxChars)
		{
			_exceeded(chars);
		}
	}

	/// <summary>Checks the length of a path being written, which the output holds whole.</summary>
	public void Path(int length)
	{
		if (_exceeded is not null && length > _maxChars)
		{
			_exceeded(length);
		}
	}
}
