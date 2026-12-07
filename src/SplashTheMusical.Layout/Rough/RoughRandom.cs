namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// roughjs's <c>Random</c> in <c>math.ts</c>: the Park–Miller generator with multiplier 48271 on 32-bit integers, as
/// <c>Math.imul</c> gives them. A seed of 0 draws from <c>Math.random</c> instead, which the caller gives as
/// <paramref name="unseeded"/>.
/// </summary>
internal sealed class RoughRandom(int seed, Func<double>? unseeded)
{
	/// <summary>The seed after the last draw, as <c>Random.seed</c> holds it.</summary>
	public int Seed { get; private set; } = seed;

	public double Next()
	{
		if (Seed != 0)
		{
			Seed = unchecked(48271 * Seed);
			return (Seed & int.MaxValue) / 2147483648.0;
		}

		return unseeded is { } random
			? random()
			: throw new InvalidOperationException("roughjs draws from Math.random when the seed is 0, and RoughOptions.Unseeded is not set.");
	}
}
