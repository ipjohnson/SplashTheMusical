using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Cli;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Tests.Icons;

public class BundledIconsTests
{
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

	[VerifyTest]
	public void AddBundledIconsRefusesAProviderRegisteredByType()
	{
		var services = new ServiceCollection();
		services.AddSingleton<IIconProvider, TypedProvider>();

		Throws<InvalidOperationException>(() => services.AddBundledIcons());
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
