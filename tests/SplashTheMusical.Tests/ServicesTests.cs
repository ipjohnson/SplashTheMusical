using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;
using static SplashTheMusical.Tests.MermaidTests;

namespace SplashTheMusical.Tests;

public class ServicesTests
{
	[VerifyTest]
	public void AddSplashTheMusicalRegistersAMermaidThatRendersADiagram()
	{
		using var provider = Build(services => services.AddSplashTheMusical());

		var mermaid = provider.GetRequiredService<IMermaid>();

		SvgDocuments.Checked(mermaid.RenderSvg("info")).Should().Be(Mermaid.Default.RenderSvg("info"));
		provider.GetRequiredService<IMermaid>().Should().BeSameAs(mermaid);
		provider.GetRequiredService<IMermaidParser>().Should().BeSameAs(mermaid);
		provider.GetRequiredService<IMermaidRenderer>().Should().BeSameAs(mermaid);
		provider.GetRequiredService<IMermaidWriter>().Should().BeSameAs(mermaid);
		provider.GetRequiredService<ITextMeasurer>().Should().BeSameAs(TextMeasurer.Default);
		provider.GetRequiredService<IIconProvider>().Should().BeSameAs(IconRegistry.Default);
		provider.GetRequiredService<IThemeProvider>().Should().BeSameAs(MermaidThemes.Default);
		provider.GetServices<IDiagramModule>().Should().Equal(Mermaid.CoreModules);
		provider.GetRequiredService<MermaidOptions>().Should().Be(MermaidOptions.Default);
	}

	[VerifyTest]
	public void TheMermaidRentsFromTheRegisteredBufferPool()
	{
		using var provider = Build(services => services.AddSplashTheMusical());

		var pool = provider.GetRequiredService<MermaidBufferPool>();

		((Mermaid)provider.GetRequiredService<IMermaid>()).BufferPool.Should().BeSameAs(pool);
		pool.Should().NotBeSameAs(Mermaid.Default.BufferPool);
		pool.MaxRetained.Should().Be(Environment.ProcessorCount);
	}

	[VerifyTest]
	public void AHostBufferPoolReplacesTheDefault()
	{
		using var provider = Build(services => services
			.AddSingleton(MermaidBufferPool.None)
			.AddSplashTheMusical());

		var mermaid = (Mermaid)provider.GetRequiredService<IMermaid>();

		mermaid.BufferPool.Should().BeSameAs(MermaidBufferPool.None);
		mermaid.RenderSvg("flowchart LR\n  a --> b\n").Should().Be(Mermaid.Default.RenderSvg("flowchart LR\n  a --> b\n"));
	}

	[VerifyTest]
	public void AddingSplashTheMusicalAgainAddsNoRegistrations()
	{
		var services = new ServiceCollection();
		services.AddSplashTheMusical();
		var count = services.Count;

		services.AddSplashTheMusical();

		services.Count.Should().Be(count);
	}

	[VerifyTest]
	public void AMeasurerRegisteredBeforeSplashTheMusicalReplacesTheDefault()
	{
		var measurer = new FixedMeasurer(123);
		using var provider = Build(services => services
			.AddSingleton<ITextMeasurer>(measurer)
			.AddSingleton<IDiagramModule>(new BoxModule())
			.AddSplashTheMusical());

		provider.GetServices<ITextMeasurer>().Should().ContainSingle().Which.Should().BeSameAs(measurer);
		AssertBoxIsMeasuredBy(provider, measurer);
	}

	[VerifyTest]
	public void AMeasurerRegisteredAfterSplashTheMusicalReplacesTheDefault()
	{
		var measurer = new FixedMeasurer(123);
		using var provider = Build(services =>
		{
			services.AddSplashTheMusical();
			services.AddSingleton<IDiagramModule>(new BoxModule()).AddSingleton<ITextMeasurer>(measurer);
		});

		AssertBoxIsMeasuredBy(provider, measurer);
	}

	[VerifyTest]
	public void AHostDiagramModuleIsAddedToTheCoreModules()
	{
		var box = new BoxModule();
		using var provider = Build(services =>
		{
			services.AddSplashTheMusical();
			services.AddSingleton<IDiagramModule>(box);
		});

		var mermaid = provider.GetRequiredService<IMermaid>();

		provider.GetServices<IDiagramModule>().Should().Equal([.. Mermaid.CoreModules, box]);
		mermaid.Parse("box Hello").Should().BeOfType<BoxDocument>().Which.Label.Should().Be("Hello");
		SvgDocuments.Checked(mermaid.RenderSvg("box Hello")).Should().Contain("aria-roledescription=\"box\"");
		mermaid.RenderSvg("info").Should().Be(Mermaid.Default.RenderSvg("info"));
	}

	[VerifyTest]
	public void EveryRegisteredLookCanBeNamed()
	{
		const string Source = "flowchart TD\n  A --> B\n";
		using var provider = Build(services =>
		{
			services.AddSplashTheMusical();
			services.AddSingleton<IDiagramLook>(TestLook.Instance);
			services.ConfigureMermaid(options => options with { Look = TestLook.LookName });
		});

		var mermaid = provider.GetRequiredService<IMermaid>();

		mermaid.RenderSvg(Source).Should().Be(new Mermaid(new MermaidOptions { Look = TestLook.LookName }, looks: [TestLook.Instance]).RenderSvg(Source));
		mermaid.RenderSvg(Source, new RenderOptions { Look = MermaidJsLook.Default.Name }).Should().Be(Mermaid.Default.RenderSvg(Source));
	}

	[VerifyTest]
	public void OptionsStepsRunInOrderBeforeAndAfterSplashTheMusical()
	{
		using var provider = Build(services =>
		{
			services
				.ConfigureMermaid(options => options with { LockedKeys = ["theme"] })
				.ConfigureMermaid(options => options with { Limits = options.Limits with { MaxInputLength = 4 } })
				.AddSplashTheMusical();
			services.ConfigureMermaid(options => options with { LockedKeys = [.. options.LockedKeys!, "fontSize"] });
		});

		var options = provider.GetRequiredService<MermaidOptions>();
		options.LockedKeys.Should().Equal(["theme", "fontSize"]);
		options.Limits.MaxInputLength.Should().Be(4);
		Throws<MermaidResourceLimitException>(() => provider.GetRequiredService<IMermaid>().RenderSvg("info\n"));
	}

	[VerifyTest]
	public void AHostStyleCacheReplacesTheDefault()
	{
		var cache = new MermaidStyleCache();
		using var provider = Build(services => services.AddSplashTheMusical());
		using var hosted = Build(services => services.AddSingleton<IMermaidStyleCache>(cache).AddSplashTheMusical());

		provider.GetRequiredService<IMermaidStyleCache>().Should().BeOfType<MermaidStyleCache>().And.NotBeSameAs(cache);
		hosted.GetRequiredService<IMermaid>().RenderSvg("info");

		hosted.GetRequiredService<IMermaidStyleCache>().Should().BeSameAs(cache);
		cache.Count.Should().Be(1);
	}

	[VerifyTest]
	public void AHostMermaidOptionsReplacesTheSteps()
	{
		var host = new MermaidOptions { LockedKeys = ["theme"] };
		using var provider = Build(services =>
		{
			services.ConfigureMermaid(options => options with { LockedKeys = [] }).AddSplashTheMusical();
			services.AddSingleton(host);
		});

		provider.GetRequiredService<MermaidOptions>().Should().BeSameAs(host);
	}

	[VerifyTest]
	public void TheCoreProjectDependsOnlyOnTheDependencyInjectionAbstractions()
	{
		var project = File.ReadAllLines(Path.Combine(Repository(), "src", "SplashTheMusical", "SplashTheMusical.csproj"));

		project.Where(line => line.Contains("PackageReference", StringComparison.Ordinal)).Select(line => line.Trim())
			.Should().Equal([
				"<PackageReference Include=\"Microsoft.Extensions.DependencyInjection.Abstractions\" />",
				"<PackageReference Include=\"InauguralSwim.Annotations\" PrivateAssets=\"all\" />",
			]);
	}

	private static void AssertBoxIsMeasuredBy(ServiceProvider provider, FixedMeasurer measurer)
	{
		var svg = SvgDocuments.Checked(provider.GetRequiredService<IMermaid>().RenderSvg("box Hello"));

		svg.Should().Contain("<rect width=\"123\" height=\"20\"/>");
		measurer.Calls.Should().Be(1);
	}

	private static ServiceProvider Build(Action<IServiceCollection> register)
	{
		var services = new ServiceCollection();
		register(services);
		return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
	}

	private static string Repository()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return folder;
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}
}
