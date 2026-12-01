using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Layout.Sugiyama;

/// <summary>Registers the layout <c>sugiyama</c> in a service collection.</summary>
public static class SugiyamaServices
{
	/// <summary>
	/// Registers a <see cref="SugiyamaLayoutEngine"/> as an <see cref="ILayoutEngine"/>, which the <see cref="Mermaid"/>
	/// that <see cref="Services.AddSplashTheMusical"/> registers takes from the container. A diagram uses it when its
	/// <c>layout</c> is <c>sugiyama</c>. It may be called before or after <see cref="Services.AddSplashTheMusical"/>, and
	/// a second call adds nothing.
	/// </summary>
	public static IServiceCollection AddSugiyamaLayout(this IServiceCollection collection)
	{
		ArgumentNullException.ThrowIfNull(collection);
		collection.TryAddEnumerable(ServiceDescriptor.Singleton<ILayoutEngine, SugiyamaLayoutEngine>(static _ => new SugiyamaLayoutEngine()));
		return collection;
	}
}
