namespace SplashTheMusical.Layout.Venn;

/// <summary>
/// The mulberry32 generator, as tools/oracle/venn.mjs runs it in place of <c>Math.random</c>: numbers from 0 up to 1,
/// the same for the same seed.
/// </summary>
internal sealed class Mulberry32(uint seed)
{
	private uint _state = seed;

	public double Next()
	{
		unchecked
		{
			_state += 0x6d2b79f5;
			var t = (_state ^ (_state >> 15)) * (1 | _state);
			t = (t + ((t ^ (t >> 7)) * (61 | t))) ^ t;
			return (t ^ (t >> 14)) / 4294967296.0;
		}
	}
}
