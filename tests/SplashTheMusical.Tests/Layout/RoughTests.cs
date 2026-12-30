using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The roughjs port against Fixtures/Rough/ops.txt, which tools/oracle/rough-fixture.mjs writes from roughjs 4.6.6's own
/// generator: each method on short, long and degenerate inputs, under seeds that wrap and seeds of 0, which draw from
/// <c>Math.random</c>, with each option the strokes read, and with solid fills and no stroke.
/// </summary>
public class RoughTests
{
	private static readonly string[] Lines = RoughFixture.Lines("ops.txt");

	[VerifyTest]
	public void TheFixtureIsFromRoughjs466() =>
		Lines[0].Should().Be("# roughjs 4.6.6 drawables. Refresh with: mise run rough-fixture");

	[VerifyTest]
	public void EveryCaseGivesRoughjssDrawable()
	{
		var problems = RoughFixture.Problems(Lines);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ACopyOfTheOptionsKeepsEveryProperty()
	{
		var options = new RoughOptions();
		var settable = typeof(RoughOptions).GetProperties().Where(property => property.CanWrite).ToArray();
		for (var i = 0; i < settable.Length; i++)
		{
			var type = settable[i].PropertyType;
			object value = type == typeof(double) ? 100.0 + i
				: type == typeof(int) ? 100 + i
				: type == typeof(bool) ? !(bool)settable[i].GetValue(options)!
				: type == typeof(string) ? $"text {i}"
				: type == typeof(IReadOnlyList<double>) ? new double[] { i }
				: type == typeof(Func<double>) ? () => 0.5
				: type == typeof(RoughRandom) ? new RoughRandom(i, null)
				: type == typeof(LayoutCheck) ? new LayoutCheck(null)
				: type == typeof(RoughStrokeBudget) ? new RoughStrokeBudget(i, null)
				: throw new NotSupportedException($"This test has no value for {settable[i].Name}, a {type}.");
			settable[i].SetValue(options, value);
		}

		var copy = new RoughOptions(options);

		var lost = settable.Where(property => !Equals(property.GetValue(copy), property.GetValue(options))).Select(property => property.Name).ToArray();
		settable.Should().NotBeEmpty();
		lost.Should().BeEmpty($"{string.Join(", ", lost)}");
	}

	[VerifyTest]
	public void TheGeneratorDrawsWhatTheRendererDrawsWithoutAFill()
	{
		var points = new RoughPoint[] { new(0, 0), new(30, 10), new(60, 0), new(90, 10) };
		Same(RoughGenerator.Line(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Line(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Rectangle(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Rectangle(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Ellipse(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Ellipse(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Polygon(points, Seeded()).Sets[0], RoughRenderer.Polygon(points, Seeded()));
		Same(RoughGenerator.LinearPath(points, Seeded()).Sets[0], RoughRenderer.LinearPath(points, false, Seeded()));
		Same(RoughGenerator.Arc(0, 0, 50, 20, 0, 2, true, Seeded()).Sets[0], RoughRenderer.Arc(0, 0, 50, 20, 0, 2, true, true, Seeded()));
		Same(RoughGenerator.Curve(points, Seeded()).Sets[0], RoughRenderer.Curve(points, Seeded()));
		Same(RoughGenerator.Path("M0 0 L50 20 Q 60 30 70 20 Z", Seeded()).Sets[0], RoughRenderer.SvgPath("M0 0 L50 20 Q 60 30 70 20 Z", Seeded()));

		static RoughOptions Seeded() => new() { Seed = 17 };

		static void Same(RoughOpSet generated, RoughOpSet rendered)
		{
			generated.Type.Should().Be(rendered.Type);
			RoughFixture.Values(generated.Ops).Should().Equal(RoughFixture.Values(rendered.Ops));
		}
	}

	[VerifyTest]
	public void TheRandomIsParkMillerOnInt32()
	{
		var random = new RoughRandom(1, null);
		var first = random.Next();
		random.Seed.Should().Be(48271);
		first.Should().Be(48271 / 2147483648.0);

		var wrapped = new RoughRandom(int.MaxValue, null);
		wrapped.Next();
		wrapped.Seed.Should().Be(unchecked(int.MaxValue * 48271));
	}

	[VerifyTest]
	public void ASeedOf0DrawsFromTheUnseededSource()
	{
		var draws = 0;
		var random = new RoughRandom(0, () => ++draws / 10.0);

		random.Next().Should().Be(0.1);
		random.Next().Should().Be(0.2);
		random.Seed.Should().Be(0);
	}

	[VerifyTest]
	public void ASeedOf0WithoutAnUnseededSourceThrows() =>
		Throws<InvalidOperationException>(() => RoughRenderer.Line(0, 0, 10, 10, new RoughOptions()));

	[VerifyTest]
	public void OptionsDrawOnlyForTheirOwnCall()
	{
		var first = new RoughOptions { Seed = 5 };
		var second = new RoughOptions { Seed = 5 };
		var a = RoughGenerator.Line(0, 0, 40, 40, first);
		var b = RoughGenerator.Line(0, 0, 40, 40, second);

		RoughFixture.Values(a.Sets[0].Ops).Should().Equal(RoughFixture.Values(b.Sets[0].Ops));
		first.EndSeed.Should().Be(second.EndSeed);
		first.EndSeed.Should().NotBe(5);
	}
}
