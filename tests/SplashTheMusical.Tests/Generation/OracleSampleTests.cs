using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// The random half of section 7's oracle round trip: <c>mise run oracle-roundtrip</c> runs this with
/// <see cref="FolderVariable"/> set, and it writes <see cref="Count"/> random documents of each generator of
/// <see cref="DocumentGenerators"/> that mermaid.js reads to <c>&lt;folder&gt;/random/&lt;generator&gt;</c>. The oracle must accept every
/// one, which <c>OracleRoundTripTests</c> in the conformance project checks. Otherwise it writes nothing.
/// </summary>
/// <remarks>
/// The documents depend only on the seed, the generators and the writers. <see cref="SeedVariable"/> sets the seed,
/// and it is <see cref="DefaultSeed"/> otherwise, so CI tests the same documents until a change to a generator or a
/// writer changes them. <c>mise run oracle-explore</c>, which runs <c>tools/oracle/roundtrip-explore.sh</c>, tries other
/// seeds.
/// </remarks>
public class OracleSampleTests
{
	public const string FolderVariable = "STM_ROUNDTRIP_DIR";

	public const string SeedVariable = "STM_ORACLE_SEED";

	/// <summary>The seed without <see cref="SeedVariable"/>, so a pull request fails only on what it changes.</summary>
	public const ulong DefaultSeed = 1;

	public const int Count = 100;

	[VerifyTest]
	public void WritesRandomDocumentsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var seed = Seed(Environment.GetEnvironmentVariable(SeedVariable));
		Console.WriteLine($"random documents with {SeedVariable}={seed}");
		var random = Path.Combine(folder, "random");
		if (Directory.Exists(random))
		{
			Directory.Delete(random, recursive: true);
		}

		foreach (var generator in DocumentGenerators.All.Where(g => g.MermaidJsReads))
		{
			var target = Directory.CreateDirectory(Path.Combine(random, generator.Name)).FullName;
			var texts = Texts(generator, seed);
			for (var i = 0; i < texts.Count; i++)
			{
				File.WriteAllText(Path.Combine(target, $"{generator.Name}-{i:D4}.mmd"), texts[i]);
			}

			Directory.GetFiles(target, "*.mmd").Should().HaveCount(Count);
		}

		File.WriteAllText(Path.Combine(random, "seed.txt"), $"{seed}\n");
	}

	[VerifyTest]
	public void TheSameSeedWritesTheSameDocuments()
	{
		foreach (var generator in DocumentGenerators.All)
		{
			Texts(generator, 7).Should().Equal(Texts(generator, 7), generator.Name);
			Texts(generator, 7).SequenceEqual(Texts(generator, 8)).Should().BeFalse(generator.Name);
		}
	}

	[VerifyTest]
	public void ReadsTheSeed()
	{
		Seed(null).Should().Be(DefaultSeed);
		Seed("").Should().Be(DefaultSeed);
		Seed(" 46157044208 ").Should().Be(46157044208UL);
		Throws<ArgumentException>(() => Seed("x1")).Message.Should().Contain(SeedVariable);
	}

	/// <summary>The seed <paramref name="value"/> gives, or <see cref="DefaultSeed"/> when it is empty.</summary>
	public static ulong Seed(string? value) =>
		string.IsNullOrWhiteSpace(value) ? DefaultSeed
		: ulong.TryParse(value.Trim(), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var seed) ? seed
		: throw new ArgumentException($"{SeedVariable} is '{value}', which is not a whole number.", nameof(value));

	/// <summary>The written text of the first <see cref="Count"/> documents of <paramref name="generator"/> with <paramref name="seed"/>.</summary>
	private static List<string> Texts(DocumentGenerator generator, ulong seed)
	{
		var pcg = new PCG(1, seed);
		var texts = new List<string>(Count);
		for (var i = 0; i < Count; i++)
		{
			texts.Add(RoundTripPropertyTests.Mermaid.Write(generator.Documents.Generate(pcg, null, out _)));
		}

		return texts;
	}
}
