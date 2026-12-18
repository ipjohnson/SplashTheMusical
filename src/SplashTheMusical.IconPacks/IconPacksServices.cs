using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Icons;

namespace SplashTheMusical.IconPacks;

/// <summary>Registers the bundle's icons in a service collection.</summary>
public static class IconPacksServices
{
	/// <summary>
	/// Registers <see cref="BundledIcons"/> as the <see cref="IIconProvider"/>, over the provider registered before it, or
	/// over <see cref="IconRegistry.Default"/> when none is. The <see cref="Mermaid"/> that
	/// <see cref="Services.AddSplashTheMusical"/> registers takes it from the container. Call it after a host registers a
	/// provider of its own. A second call adds nothing.
	/// </summary>
	/// <exception cref="InvalidOperationException">The provider registered before it is registered by type, which the bundle cannot wrap.</exception>
	public static IServiceCollection AddBundledIcons(this IServiceCollection collection)
	{
		ArgumentNullException.ThrowIfNull(collection);
		var at = -1;
		for (var i = collection.Count - 1; i >= 0; i--)
		{
			if (collection[i].ServiceType == typeof(IIconProvider))
			{
				at = i;
				break;
			}
		}

		if (at < 0)
		{
			collection.Add(ServiceDescriptor.Singleton<IIconProvider>(BundledIcons.Default));
			return collection;
		}

		var existing = collection[at];
		if (existing.ImplementationInstance is BundledIcons || existing.ImplementationFactory?.Target is BundledFactory)
		{
			return collection;
		}

		collection[at] = existing switch
		{
			{ ImplementationInstance: IIconProvider instance } => ServiceDescriptor.Singleton<IIconProvider>(
				ReferenceEquals(instance, IconRegistry.Default) ? BundledIcons.Default : new BundledIcons(instance)),
			{ ImplementationFactory: { } factory } => ServiceDescriptor.Singleton<IIconProvider>(new BundledFactory(factory).Create),
			_ => throw new InvalidOperationException(
				"The IIconProvider registered before AddBundledIcons is registered by type. Register it as an instance or a factory."),
		};
		return collection;
	}

	private sealed class BundledFactory(Func<IServiceProvider, object> inner)
	{
		public IIconProvider Create(IServiceProvider provider) => new BundledIcons((IIconProvider)inner(provider));
	}
}
