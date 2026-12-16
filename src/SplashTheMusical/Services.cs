using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical;

/// <summary>Registers STM in a service collection and configures its options.</summary>
public static class Services
{
	/// <summary>
	/// Registers <see cref="IMermaid"/>, its three services and its extension points as singletons. Every registration
	/// is a <c>TryAdd</c>, so a host's own registration wins whether it comes before or after this call, and a second call
	/// adds nothing.
	/// </summary>
	/// <remarks>
	/// The <see cref="Mermaid"/> instance takes <see cref="MermaidOptions"/>, <see cref="ITextMeasurer"/>,
	/// <see cref="IIconProvider"/>, <see cref="IThemeProvider"/>, <see cref="IElkLayoutEngine"/>, <see cref="IMermaidStyleCache"/> and <see cref="MermaidBufferPool"/>
	/// from the container, every <see cref="ILayoutEngine"/>, every <see cref="IDiagramLook"/>, and every <see cref="IDiagramModule"/> besides
	/// <see cref="Mermaid.CoreModules"/>. The style cache is a new <see cref="MermaidStyleCache"/> and the buffer pool a new
	/// <see cref="MermaidBufferPool"/> unless the host registers one. No <see cref="IElkLayoutEngine"/> is registered, so
	/// without a host's engine the layouts <c>elk</c> and <c>elk.box</c> are laid out with dagre.
	/// </remarks>
	public static void AddSplashTheMusical(this IServiceCollection collection)
	{
		ArgumentNullException.ThrowIfNull(collection);
		collection.TryAddSingleton<MermaidOptions>(CreateOptions);
		collection.TryAddSingleton<ITextMeasurer>(TextMeasurer.Default);
		collection.TryAddSingleton<IIconProvider>(IconRegistry.Default);
		collection.TryAddSingleton<IThemeProvider>(MermaidThemes.Default);
		collection.TryAddSingleton<IMermaidStyleCache>(_ => new MermaidStyleCache());

		// A host registers MermaidBufferPool.None to reuse no buffer, or a pool with other limits.
		collection.TryAddSingleton<MermaidBufferPool>(static _ => new MermaidBufferPool());
		// TryAddEnumerable keeps one registration per implementation type, and two core modules share FlowchartModule.
		foreach (var module in Mermaid.CoreModules)
		{
			if (!IsRegistered(collection, module))
			{
				collection.Add(ServiceDescriptor.Singleton<IDiagramModule>(module));
			}
		}

		collection.TryAddSingleton<IMermaid>(CreateMermaid);
		collection.TryAddSingleton<IMermaidParser>(provider => provider.GetRequiredService<IMermaid>());
		collection.TryAddSingleton<IMermaidRenderer>(provider => provider.GetRequiredService<IMermaid>());
		collection.TryAddSingleton<IMermaidWriter>(provider => provider.GetRequiredService<IMermaid>());
	}

	/// <summary>
	/// Adds a step to the <see cref="MermaidOptions"/> <see cref="AddSplashTheMusical"/> registers. The steps run in the
	/// order they were added, from <see cref="MermaidOptions.Default"/>, and may be added before or after it. A
	/// <see cref="MermaidOptions"/> the host registers itself replaces them.
	/// </summary>
	/// <param name="configure">Returns the options from the options so far, such as <c>options => options with { ... }</c>.</param>
	public static IServiceCollection ConfigureMermaid(this IServiceCollection collection, Func<MermaidOptions, MermaidOptions> configure)
	{
		ArgumentNullException.ThrowIfNull(collection);
		ArgumentNullException.ThrowIfNull(configure);
		return collection.AddSingleton(new MermaidOptionsConfiguration(configure));
	}

	private static bool IsRegistered(IServiceCollection collection, IDiagramModule module)
	{
		foreach (var descriptor in collection)
		{
			if (descriptor.ServiceType == typeof(IDiagramModule) && ReferenceEquals(descriptor.ImplementationInstance, module))
			{
				return true;
			}
		}

		return false;
	}

	private static bool IsCoreModule(IDiagramModule module)
	{
		foreach (var core in Mermaid.CoreModules)
		{
			if (EqualityComparer<IDiagramModule>.Default.Equals(core, module))
			{
				return true;
			}
		}

		return false;
	}

	private static MermaidOptions CreateOptions(IServiceProvider provider)
	{
		var options = MermaidOptions.Default;
		foreach (var configuration in provider.GetServices<MermaidOptionsConfiguration>())
		{
			options = configuration.Apply(options);
		}

		return options;
	}

	private static Mermaid CreateMermaid(IServiceProvider provider)
	{
		var added = new List<IDiagramModule>();
		foreach (var module in provider.GetServices<IDiagramModule>())
		{
			if (!IsCoreModule(module))
			{
				added.Add(module);
			}
		}

		return new(
			provider.GetRequiredService<MermaidOptions>(),
			added,
			provider.GetRequiredService<ITextMeasurer>(),
			provider.GetRequiredService<IIconProvider>(),
			provider.GetServices<ILayoutEngine>(),
			provider.GetRequiredService<IThemeProvider>(),
			provider.GetRequiredService<IMermaidStyleCache>(),
			provider.GetRequiredService<MermaidBufferPool>(),
			provider.GetServices<IDiagramLook>(),
			provider.GetService<IElkLayoutEngine>());
	}
}

/// <summary>A step <see cref="Services.ConfigureMermaid"/> adds.</summary>
internal sealed class MermaidOptionsConfiguration(Func<MermaidOptions, MermaidOptions> configure)
{
	public MermaidOptions Apply(MermaidOptions options) =>
		configure(options) ?? throw new InvalidOperationException("A ConfigureMermaid step returned null.");
}
