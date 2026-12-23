using System.Diagnostics.CodeAnalysis;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Mockups;

namespace SplashTheMusical;

/// <summary>
/// The entry point of the diagram type <c>mockup</c>: a picture of a screen, written as a tree of HTML-like elements
/// in YAML and styled with a subset of CSS. The type is STM's own, so <see cref="Mermaid.Default"/> refuses its keyword.
/// </summary>
/// <remarks>
/// The type is a prototype. This version reads <c>body</c>, <c>style</c>, <c>preset</c>, <c>canvas</c> and
/// <c>states</c>, and draws boxes, text, controls, images and icons with flex layout. Its syntax and this API may change
/// in any release until the attribute is removed.
/// </remarks>
[Experimental(DiagnosticId)]
public static class Mockup
{
	/// <summary>The id of the diagnostic a use of the type gives, which a project that uses it suppresses.</summary>
	public const string DiagnosticId = "STM0001";

	/// <summary>The module of the type, for a <see cref="Mermaid"/> a host builds with its own options.</summary>
	public static IDiagramModule Module => MockupModule.Instance;

	/// <summary>
	/// A module of the type whose sources take their presets and libraries from <paramref name="registry"/>, unless a
	/// call's <see cref="ParseOptions.MockupRegistry"/> or <see cref="RenderOptions.MockupRegistry"/> gives another.
	/// </summary>
	public static IDiagramModule ModuleWith(MockupRegistry registry)
	{
		ArgumentNullException.ThrowIfNull(registry);
		return ReferenceEquals(registry, MockupRegistry.Default) ? MockupModule.Instance : new MockupModule(registry.Files);
	}

	/// <summary>An instance with the default options that reads mockups besides every type <see cref="Mermaid.Default"/> reads.</summary>
	public static Mermaid Default { get; } = new(modules: [MockupModule.Instance]);

	/// <summary>
	/// The format on one page, for an agent's instructions: the file, the forms of an element, every tag, attribute,
	/// selector and property the parser takes with their values, the presets' classes, the defaults, and a worked example.
	/// It is the text <c>stm mockup --reference</c> prints, with a line break after each line.
	/// </summary>
	public static string Reference => MockupReference.Text;
}
