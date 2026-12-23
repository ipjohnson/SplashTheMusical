using System.Diagnostics.CodeAnalysis;
using SplashTheMusical.Mockups;

namespace SplashTheMusical;

/// <summary>
/// The presets and the component libraries a mockup is drawn with, each parsed and checked once, as docs/mockup.md's
/// What a host gives a render sets out. A source names them with <c>preset</c> and <c>use</c>. A registry is built on
/// another, and <see cref="Default"/>, STM's own, holds the presets <c>wireframe</c>, <c>clean</c> and <c>none</c> and
/// the library <c>standard</c> of the built-in components.
/// </summary>
/// <remarks>
/// A built registry never changes, so every thread and every <see cref="Mermaid"/> shares one. STM opens no file: the
/// host reads each and gives its text by name.
/// </remarks>
[Experimental(Mockup.DiagnosticId)]
public sealed class MockupRegistry
{
	private MockupRegistry(MockupFiles files, MockupRegistry? baseRegistry)
	{
		Files = files;
		Base = baseRegistry;
	}

	/// <summary>
	/// STM's own registry, with the presets <c>wireframe</c>, the default, <c>clean</c> and <c>none</c>, and the library
	/// <c>standard</c>, whose components every source and every library sees without <c>use</c>, after its own.
	/// </summary>
	public static MockupRegistry Default { get; } = new(MockupFiles.Own, null);

	internal MockupFiles Files { get; }

	/// <summary>The registry this one is built on, or <c>null</c> for <see cref="Default"/>.</summary>
	public MockupRegistry? Base { get; }

	/// <summary>
	/// A hash of the content of every file of the registry and of those it is built on, with the default preset and
	/// libraries, as 16 hexadecimal digits. A host that keeps drawings keys them by the source, the version, the look
	/// and the state.
	/// </summary>
	public string Version => Files.Version;

	/// <summary>The preset of a source that names none.</summary>
	public string DefaultPreset => Files.DefaultPreset;

	/// <summary>The libraries every source gets without <c>use</c>, in the order their rules apply.</summary>
	public IReadOnlyList<string> DefaultLibraries => Files.DefaultLibraries;

	/// <summary>The names of the presets, of the registries this one is built on first, STM's own in their order, and then its own in ordinal order.</summary>
	public IReadOnlyList<string> Presets => Files.PresetNames();

	/// <summary>The names of the libraries, of the registries this one is built on first, and then its own in ordinal order.</summary>
	public IReadOnlyList<string> Libraries => Files.LibraryNames();

	/// <summary>
	/// The components of the libraries, each library's in the order it writes them and the libraries in the order of
	/// <see cref="Libraries"/>. A component a library has from one it uses is listed under the library that defines it.
	/// </summary>
	public IReadOnlyList<MockupComponentInfo> Components
	{
		get
		{
			var components = new List<MockupComponentInfo>();
			foreach (var name in Files.LibraryNames())
			{
				foreach (var component in Files.Library(name)!.File.Components)
				{
					var props = new List<MockupPropInfo>();
					foreach (var prop in component.Props)
					{
						props.Add(new MockupPropInfo(prop.Name, prop.Default));
					}

					components.Add(new MockupComponentInfo(component.Name, name, props, [.. component.Slots]));
				}
			}

			return components;
		}
	}

	/// <summary>
	/// The warnings of the build, each with its <see cref="MermaidDiagnostic.File"/>: a component two libraries that one
	/// library uses both define, where the later in its <c>use</c> wins.
	/// </summary>
	public IReadOnlyList<MermaidDiagnostic> Warnings => Files.Warnings;

	/// <summary>
	/// A registry of <paramref name="presets"/> and <paramref name="libraries"/>, each a name and the text of a file of
	/// the type <c>mockup</c>, built on <paramref name="baseRegistry"/>. A preset holds a <c>style</c> with a rule for
	/// each class of the presets. A library holds <c>style</c>, <c>components</c> and <c>use</c>, and no <c>body</c>.
	/// A file of this registry replaces one of the same name that the registry it is built on has.
	/// </summary>
	/// <param name="presets">The presets by name, or <c>null</c> for none.</param>
	/// <param name="libraries">The libraries by name, or <c>null</c> for none.</param>
	/// <param name="defaultPreset">The preset of a source that names none, or <c>null</c> for the base's.</param>
	/// <param name="defaultLibraries">The libraries every source gets without <c>use</c>, or <c>null</c> for the base's.</param>
	/// <param name="baseRegistry">The registry this one is built on, or <c>null</c> for <see cref="Default"/>.</param>
	/// <exception cref="MermaidParseException">
	/// A file has a problem, a library uses itself, directly or through another, or a default names no file of the
	/// registry. Each problem has the <see cref="MermaidDiagnostic.File"/> it is in, with its line and its column.
	/// </exception>
	public static MockupRegistry Build(
		IReadOnlyDictionary<string, string>? presets = null,
		IReadOnlyDictionary<string, string>? libraries = null,
		string? defaultPreset = null,
		IReadOnlyList<string>? defaultLibraries = null,
		MockupRegistry? baseRegistry = null)
	{
		var under = baseRegistry ?? Default;
		var files = MockupFiles.Build(under.Files, presets, libraries, defaultPreset, defaultLibraries, previous: null);
		return new MockupRegistry(files, under);
	}

	/// <summary>
	/// This registry with the file <paramref name="name"/> given <paramref name="text"/>: the preset or the library of
	/// that name, or a new library. Every other file keeps its parsed form, and a library is checked again only when it
	/// or a library it uses changed, so a host that saves one file pays for that file alone.
	/// </summary>
	/// <exception cref="MermaidParseException">The file has a problem, or makes one in a library that uses it.</exception>
	public MockupRegistry With(string name, string text)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(text);
		return new MockupRegistry(Files.With(name, text), Base ?? this);
	}
}
