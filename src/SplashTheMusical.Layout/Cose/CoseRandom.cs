using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Cose;

/// <summary>
/// The two random sources a cose-bilkent layout draws from. <see cref="Seed"/> is layout-base's
/// <c>RandomSeed.seed</c>, which <c>scatter</c> reads and moves on by two per node. layout-base keeps it in a static
/// that starts at 1 and is never reset, so in a browser each layout of a page starts where the one before it ended. A
/// caller that wants that passes one instance to each layout in turn. The other source stands in for
/// <c>Math.random</c>, which cose-base calls when it places a pruned tree node and two or more sides are free.
/// </summary>
internal sealed class CoseRandom
{
	private readonly Func<double> _mathRandom;

	/// <param name="seed">The value of <c>RandomSeed.seed</c> the next layout starts from.</param>
	/// <param name="mathRandom">Returns a number in [0, 1) for each call of <c>Math.random</c>. <see cref="Mulberry32"/> of 1 when <c>null</c>.</param>
	public CoseRandom(long seed = 1, Func<double>? mathRandom = null)
	{
		Seed = seed;
		_mathRandom = mathRandom ?? Mulberry32(1);
	}

	/// <summary>The value of <c>RandomSeed.seed</c>: the argument of the next <c>Math.sin</c>.</summary>
	public long Seed { get; private set; }

	/// <summary>The number of <c>Math.random</c> calls made so far.</summary>
	public int MathRandomCalls { get; private set; }

	/// <summary>
	/// mulberry32: a 32-bit seeded generator, as the JavaScript one-liner of that name computes it, which the oracle's
	/// recordings put in the place of <c>Math.random</c>.
	/// </summary>
	public static Func<double> Mulberry32(int seed)
	{
		var state = seed;
		return () =>
		{
			state = unchecked(state + 0x6d2b79f5);
			var t = unchecked((int)((uint)(state ^ (int)((uint)state >> 15)) * (uint)(1 | state)));
			t = unchecked((t + (int)((uint)(t ^ (int)((uint)t >> 7)) * (uint)(61 | t))) ^ t);
			return (uint)(t ^ (int)((uint)t >> 14)) / 4294967296.0;
		};
	}

	/// <summary><c>RandomSeed.nextDouble</c>: the fraction of <c>Math.sin(seed++) * 10000</c>.</summary>
	/// <param name="nodeMath">Whether <c>Math.sin</c> is Node's, as <see cref="CoseOptions.NodeMath"/> says, or Chromium's.</param>
	public double NextDouble(bool nodeMath = false)
	{
		var x = (nodeMath ? JsMath.Sin(Seed) : JsMath.ChromiumSin(Seed)) * 10000;
		Seed++;
		return x - Math.Floor(x);
	}

	public double MathRandom()
	{
		MathRandomCalls++;
		return _mathRandom();
	}
}
