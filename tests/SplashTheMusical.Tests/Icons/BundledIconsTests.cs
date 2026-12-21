using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Cli;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Tests.Icons;

public class BundledIconsTests
{
	/// <summary>The folder <see cref="WritesThePacksWhenAsked"/> writes the packs to.</summary>
	private const string PacksFolderVariable = "STM_ICON_PACKS_DIR";

	private const string Architecture = """
		architecture-beta
		  service fn(logos:aws-lambda)[Function]
		  service db(database)[Database]
		""";

	private const string HostPack = """
		{ "prefix": "logos", "icons": { "aws-lambda": { "body": "<rect width=\"7\" height=\"7\"/>" } } }
		""";

	[VerifyTest]
	[Row("material-symbols:inbox")]
	[Row("material-symbols:inbox-outline")]
	[Row("material-symbols:settings")]
	[Row("logos:aws-lambda")]
	[Row("logos:google-cloud")]
	[Row("logos:kubernetes")]
	[Row("fa:car")]
	[Row("fas:car")]
	[Row("fa:bell")]
	[Row("fab:github")]
	public void TheBundleHoldsAnIconOfEachPrefix(string name)
	{
		BundledIcons.Default.GetIcon(name).Should().NotBeNull();
	}

	[VerifyTest]
	public void TheBundlesPrefixesAreTheOnesItAnswers()
	{
		BundledIcons.Prefixes.ToList().Should().Equal(["material-symbols", "logos", "fa", "fas", "fab"]);
	}

	[VerifyTest]
	public void EveryNameTheGeneratedListGivesIsAnIconAndSanitizingRemovesNothing()
	{
		var path = Path.Combine(Repository.Root(), "src", "SplashTheMusical.IconPacks", "Generated", "icons.txt");
		var problems = new List<string>();
		foreach (var name in File.ReadAllLines(path))
		{
			if (BundledIcons.Default.GetIcon(name) is not { } icon)
			{
				problems.Add($"{name} is not in the bundle");
			}
			else if (icon.Removed.Count > 0)
			{
				problems.Add($"{name} lost {string.Join(", ", icon.Removed)}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ANameOutsideTheBundleIsNotAnIcon()
	{
		BundledIcons.Default.GetIcon("material-symbols:no-such-icon").Should().BeNull();
		BundledIcons.Default.GetIcon("fa:fa-car").Should().BeNull();
		BundledIcons.Default.GetIcon("other:car").Should().BeNull();
		BundledIcons.Default.GetIcon("car").Should().BeNull();
	}

	[VerifyTest]
	public void TheWrappedProviderAnswersFirst()
	{
		var host = IconRegistry.Default.With(IconPack.FromIconifyJson(HostPack));
		var icons = new BundledIcons(host);

		icons.GetIcon("logos:aws-lambda")!.Body.Should().Be("""<rect width="7" height="7"/>""");
		icons.GetIcon("logos:kubernetes").Should().NotBeNull();
		ReferenceEquals(BundledIcons.Default.GetIcon("mermaid-architecture:database"), IconRegistry.Default.GetIcon("mermaid-architecture:database")).Should().BeTrue();
		ReferenceEquals(icons.Fallback, host).Should().BeTrue();
	}

	[VerifyTest]
	public void APackIsDecodedOnTheFirstLookupOfOneOfItsPrefixes()
	{
		var packs = new BundlePacks();
		var icons = new BundledIcons(null, packs);

		icons.GetIcon("mermaid-architecture:database").Should().NotBeNull();
		icons.GetIcon("other:car").Should().BeNull();
		Decoded(packs).Should().BeEmpty();

		icons.GetIcon("fas:car").Should().NotBeNull();
		Decoded(packs).Should().Equal(["fa", "fas"]);

		icons.GetIcon("logos:aws").Should().NotBeNull();
		Decoded(packs).Should().Equal(["logos", "fa", "fas"]);
	}

	[VerifyTest]
	public void ARenderWithTheBundleDrawsTheIconsItNames()
	{
		var warnings = new List<MermaidDiagnostic>();
		new Mermaid(icons: BundledIcons.Default).RenderSvg(Architecture, new RenderOptions { Diagnostics = warnings });
		warnings.Should().BeEmpty();

		new Mermaid().RenderSvg(Architecture, new RenderOptions { Diagnostics = warnings });
		warnings.Should().HaveCount(1);
		warnings[0].Message.Should().Contain("'logos:aws-lambda'");
	}

	[VerifyTest]
	public void StmRenderDrawsTheBundlesIcons()
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();

		var code = StmCommand.Run(["render"], () => new StringReader(Architecture), stdout, stderr);

		code.Should().Be(0);
		stderr.ToString().Should().BeEmpty();
		stdout.ToString().Should().Be(new Mermaid(icons: BundledIcons.Default).RenderSvg(Architecture) + "\n");
	}

	[VerifyTest]
	public void AddBundledIconsWrapsTheProviderRegisteredBeforeIt()
	{
		using (var provider = Build(services =>
		{
			services.AddBundledIcons();
			services.AddSplashTheMusical();
			services.AddBundledIcons();
		}))
		{
			ReferenceEquals(provider.GetRequiredService<IIconProvider>(), BundledIcons.Default).Should().BeTrue();
		}

		using (var provider = Build(services =>
		{
			services.AddSplashTheMusical();
			services.AddBundledIcons();
		}))
		{
			ReferenceEquals(provider.GetRequiredService<IIconProvider>(), BundledIcons.Default).Should().BeTrue();
			provider.GetServices<IIconProvider>().Should().HaveCount(1);
		}

		var host = IconRegistry.Default.With(IconPack.FromIconifyJson(HostPack));
		using (var provider = Build(services =>
		{
			services.AddSingleton<IIconProvider>(_ => host);
			services.AddSplashTheMusical();
			services.AddBundledIcons();
			services.AddBundledIcons();
		}))
		{
			var icons = provider.GetRequiredService<IIconProvider>();
			NotNull(icons as BundledIcons);
			ReferenceEquals(((BundledIcons)icons).Fallback, host).Should().BeTrue();
			icons.GetIcon("logos:aws-lambda")!.Body.Should().Be("""<rect width="7" height="7"/>""");
		}
	}

	/// <summary>
	/// Writes the packs of the npm package <c>splash-the-musical-icons</c> to the folder <c>STM_ICON_PACKS_DIR</c> names,
	/// as <c>tools/packages/transpiled.sh</c> asks, and does nothing without it.
	/// </summary>
	[VerifyTest]
	[AllowNoChecks]
	public void WritesThePacksWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(PacksFolderVariable) is { Length: > 0 } folder)
		{
			WritePacks(Path.GetFullPath(folder, Repository.Root()));
		}
	}

	[VerifyTest]
	public void TheWrittenPacksHoldTheBundlesIconsUnderItsPrefixes()
	{
		var folder = Path.Combine(Path.GetTempPath(), $"stm-icon-packs-{Guid.NewGuid():N}");
		try
		{
			WritePacks(folder);

			var index = File.ReadAllText(Path.Combine(folder, "packs.json"));
			index.Should().Be("""{"material-symbols":"material-symbols.json","logos":"logos.json","fa":"fa.json","fas":"fa.json","fab":"fab.json"}""" + "\n");
			var problems = new List<string>();
			foreach (var prefix in BundledIcons.Prefixes)
			{
				var pack = IconBundleData.PackOf(prefix);
				var written = IconPack.FromIconifyJson(File.ReadAllBytes(Path.Combine(folder, PackFile(pack))));
				var decoded = BundlePacks.Decode(pack);
				if (!written.Names.ToHashSet().SetEquals(decoded.Names))
				{
					problems.Add($"{PackFile(pack)} does not hold the names of the pack of {prefix}");
				}
			}

			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			Directory.GetFiles(folder).Select(file => Path.GetFileName(file)).Order(StringComparer.Ordinal).ToList()
				.Should().Equal(["fa.json", "fab.json", "logos.json", "material-symbols.json", "packs.json"]);
		}
		finally
		{
			Directory.Delete(folder, true);
		}
	}

	[VerifyTest]
	public void AddBundledIconsRefusesAProviderRegisteredByType()
	{
		var services = new ServiceCollection();
		services.AddSingleton<IIconProvider, TypedProvider>();

		Throws<InvalidOperationException>(() => services.AddBundledIcons());
	}

	/// <summary>
	/// Writes each pack's Iconify JSON as <c>&lt;its first prefix&gt;.json</c>, and <c>packs.json</c>, which names the
	/// file of each prefix in the order of <see cref="BundledIcons.Prefixes"/>.
	/// </summary>
	private static void WritePacks(string folder)
	{
		Directory.CreateDirectory(folder);
		var index = new List<string>();
		foreach (var prefix in BundledIcons.Prefixes)
		{
			var pack = IconBundleData.PackOf(prefix);
			if (PackFile(pack) == $"{prefix}.json")
			{
				File.WriteAllBytes(Path.Combine(folder, PackFile(pack)), BundlePacks.Json(pack));
			}

			index.Add($"\"{prefix}\":\"{PackFile(pack)}\"");
		}

		File.WriteAllText(Path.Combine(folder, "packs.json"), "{" + string.Join(',', index) + "}\n");
	}

	/// <summary>The file of a pack, named by its first prefix.</summary>
	private static string PackFile(int pack)
	{
		foreach (var prefix in BundledIcons.Prefixes)
		{
			if (IconBundleData.PackOf(prefix) == pack)
			{
				return $"{prefix}.json";
			}
		}

		throw new ArgumentOutOfRangeException(nameof(pack));
	}

	private static List<string> Decoded(BundlePacks packs)
	{
		var decoded = new List<string>();
		foreach (var prefix in BundledIcons.Prefixes)
		{
			if (packs.IsDecoded(prefix))
			{
				decoded.Add(prefix);
			}
		}

		return decoded;
	}

	private static ServiceProvider Build(Action<IServiceCollection> register)
	{
		var services = new ServiceCollection();
		register(services);
		return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
	}

	private sealed class TypedProvider : IIconProvider
	{
		public MermaidIcon? GetIcon(string name) => null;
	}
}
