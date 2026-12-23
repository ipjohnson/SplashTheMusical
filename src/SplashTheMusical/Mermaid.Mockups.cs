using SplashTheMusical.Mockups;

namespace SplashTheMusical;

// The mockup type is experimental, and the core passes the registry a call gives on to its parser.
#pragma warning disable STM0001

public sealed partial class Mermaid
{
	/// <summary>The presets and libraries the parse gives a mockup, or <c>null</c> for those the module was built with.</summary>
	private static MockupFiles? MockupFilesOf(ParseOptions? options) => options?.MockupRegistry?.Files;

	/// <inheritdoc cref="MockupFilesOf(ParseOptions?)"/>
	private static MockupFiles? MockupFilesOf(RenderOptions? options) => options?.MockupRegistry?.Files;
}
