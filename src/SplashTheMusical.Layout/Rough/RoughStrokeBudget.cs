namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// Holds the roughjs drawing of one render to the characters its output may have. It counts the strokes of the
/// pattern fills, whose count grows with the area of the shape, before they are drawn, and it reads the length of each
/// path as it is written. It calls <c>exceeded</c> with the characters the output has at least once they are more than
/// <c>maxChars</c>, and the caller's <c>exceeded</c> throws. It also says whether the render writes its paths through
/// <see cref="RoughLightPath"/>, which sets how few characters a stroke writes. One instance serves one render on one
/// thread, and every <see cref="RoughOptions"/> of the render holds it.
/// </summary>
internal sealed class RoughStrokeBudget
{
	/// <summary>
	/// The fewest characters a stroke of a fill writes, <c>M0 0 C0 0, 0 0, 0 0</c>: each line, dash, zigzag tooth and
	/// dot is at least a move and a curve.
	/// </summary>
	public const int MinCharsPerStroke = 19;

	// An int, as the core's output limit is, so the flag fits in the size the object had without it.
	private readonly int _maxChars;
	private readonly bool _light;
	private readonly Action<long>? _exceeded;
	private long _strokes;

	/// <param name="maxChars">The characters the render's output may have.</param>
	/// <param name="exceeded">Gets the characters the output has at least, past <paramref name="maxChars"/>, and throws, or <c>null</c> for no limit.</param>
	/// <param name="light">Whether the render writes its paths through <see cref="RoughLightPath"/>, as <see cref="Light"/> gives.</param>
	public RoughStrokeBudget(int maxChars, Action<long>? exceeded, bool light = false)
	{
		_maxChars = maxChars;
		_exceeded = exceeded;
		_light = light;
	}

	/// <summary>Counts nothing.</summary>
	public static RoughStrokeBudget None { get; } = new(int.MaxValue, null);

	/// <summary>
	/// Whether the render is in STM's light drawing, whose paths <see cref="RoughLightPath"/> writes, so a stroke of a fill
	/// writes at least <see cref="RoughLightPath.MinCharsPerStroke"/> characters rather than <see cref="MinCharsPerStroke"/>.
	/// </summary>
	public bool Light => _light;

	/// <summary>Counts <paramref name="strokes"/> more strokes, before they are drawn.</summary>
	public void Add(double strokes)
	{
		if (_exceeded is null || !(strokes > 0))
		{
			return;
		}

		_strokes = strokes >= long.MaxValue - _strokes ? long.MaxValue : _strokes + (long)strokes;
		var charsPerStroke = _light ? RoughLightPath.MinCharsPerStroke : MinCharsPerStroke;
		var chars = _strokes >= long.MaxValue / charsPerStroke ? long.MaxValue : _strokes * charsPerStroke;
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
