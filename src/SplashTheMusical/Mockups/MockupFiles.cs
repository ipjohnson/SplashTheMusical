using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>What a file of a registry is: a preset, which styles the tags and the classes, or a library of components.</summary>
internal enum MockupFileKind
{
	Preset,
	Library,
}

/// <summary>
/// The parsed form of one preset or library: its top <c>style</c>, its components and the libraries its <c>use</c>
/// names. It depends on its text alone, so a registry built from another keeps it while its text is the same.
/// </summary>
internal sealed class MockupFile(string name, string text, MockupFileKind kind)
{
	public string Name { get; } = name;

	public string Text { get; } = text;

	public MockupFileKind Kind { get; } = kind;

	/// <summary>The rules of its top <c>style</c>, which reach every element of a drawing.</summary>
	public List<MockupRule> Rules { get; init; } = [];

	/// <summary>Its components, in the order it writes them, each with <see cref="MockupComponent.File"/> its name.</summary>
	public List<MockupComponent> Components { get; init; } = [];

	/// <summary>The libraries its <c>use</c> names, in order.</summary>
	public List<MockupNamed> Uses { get; init; } = [];

	/// <summary>The preset whose custom properties the canvas starts with under it: <c>clean</c>'s, or else <c>wireframe</c>'s.</summary>
	public string Palette { get; init; } = MockupPresets.Default;
}

/// <summary>
/// A library as a registry resolves it: the libraries whose rules reach a drawing that uses it, those it uses before
/// it, and the components a use in its bodies, or in a source that uses it, names.
/// </summary>
internal sealed class MockupLibrary(MockupFile file, List<MockupFile> order, Dictionary<string, MockupComponent> components, List<string> names, MockupLibrary? builtIn)
{
	public MockupFile File { get; } = file;

	/// <summary>The libraries it uses, each once and each after those it uses, and then itself.</summary>
	public List<MockupFile> Order { get; } = order;

	/// <summary>Its components and those of the libraries it uses, by name: its own win, and a later library's.</summary>
	public Dictionary<string, MockupComponent> Components { get; } = components;

	/// <summary>The names of <see cref="Components"/> in the order each was first given.</summary>
	public List<string> Names { get; } = names;

	/// <summary>The library <c>standard</c> of the registry, whose components a body finds after its own and those it uses, or <c>null</c> in <c>standard</c> itself.</summary>
	public MockupLibrary? BuiltIn { get; } = builtIn;

	public MockupComponent? Find(string name) => Components.TryGetValue(name, out var component) ? component : BuiltIn?.Find(name);
}

/// <summary>
/// The data of a <see cref="MockupRegistry"/>: its own files, the files of the registries under it with its own over
/// them, each library resolved, and its defaults. It never changes after it is built.
/// </summary>
internal sealed class MockupFiles
{
	private readonly Dictionary<string, MockupFile> _ownPresets;
	private readonly Dictionary<string, MockupFile> _ownLibraries;
	private readonly Dictionary<string, MockupFile> _presets;
	private readonly Dictionary<string, MockupLibrary> _libraries;

	private MockupFiles(
		MockupFiles? under,
		Dictionary<string, MockupFile> ownPresets,
		Dictionary<string, MockupFile> ownLibraries,
		Dictionary<string, MockupFile> presets,
		Dictionary<string, MockupLibrary> libraries,
		string defaultPreset,
		string[] defaultLibraries,
		List<MermaidDiagnostic> warnings)
	{
		Under = under;
		_ownPresets = ownPresets;
		_ownLibraries = ownLibraries;
		_presets = presets;
		_libraries = libraries;
		DefaultPreset = defaultPreset;
		DefaultLibraries = defaultLibraries;
		Warnings = warnings;
		Version = VersionOf(under, ownPresets, ownLibraries, defaultPreset, defaultLibraries);
	}

	/// <summary>STM's own: the presets <c>wireframe</c>, <c>clean</c> and <c>none</c>, and the library <c>standard</c>.</summary>
	public static MockupFiles Own { get; } = MakeOwn();

	private static MockupFiles MakeOwn()
	{
		var presets = new Dictionary<string, MockupFile>(StringComparer.Ordinal);
		foreach (var name in MockupPresets.Names)
		{
			presets[name] = MockupPresets.Own(name)!;
		}

		var limits = ResourceLimits.Default;
		var checkpoint = Checkpoint.Start(limits, default);
		var problems = new List<MermaidDiagnostic>();
		var libraries = new Dictionary<string, MockupFile>(StringComparer.Ordinal);
		var resolved = new Dictionary<string, MockupLibrary>(StringComparer.Ordinal);
		var warnings = new List<MermaidDiagnostic>();
		if (ParseFile(MockupStandard.Name, MockupStandard.Text, MockupFileKind.Library, limits, checkpoint, problems) is { } standard)
		{
			libraries[MockupStandard.Name] = standard;
			Resolve(MockupStandard.Name, libraries, resolved, [], null, false, new MockupParseContext(0, limits, checkpoint, problems), warnings);
		}

		foreach (var problem in problems)
		{
			if (problem.Severity == DiagnosticSeverity.Error)
			{
				throw new InvalidOperationException($"STM's library standard has a problem: {problem}");
			}
		}

		return new MockupFiles(null, presets, libraries, new(presets, StringComparer.Ordinal), resolved, MockupPresets.Default, [], warnings);
	}

	public MockupFiles? Under { get; }

	public string Version { get; }

	public string DefaultPreset { get; }

	public string[] DefaultLibraries { get; }

	public List<MermaidDiagnostic> Warnings { get; }

	public MockupFile? Preset(string name) => _presets.TryGetValue(name, out var preset) ? preset : null;

	public MockupLibrary? Library(string name) => _libraries.TryGetValue(name, out var library) ? library : null;

	/// <summary>The names of the presets: those of the layers under this one first, STM's own in their order, and then this layer's in ordinal order.</summary>
	public string[] PresetNames() => Names(Under?.PresetNames() ?? [.. MockupPresets.Names], _ownPresets, _presets);

	/// <summary>The names of the libraries, those of the layers under this one first and then this layer's, in ordinal order.</summary>
	public string[] LibraryNames() => Names(Under?.LibraryNames() ?? [], _ownLibraries, _libraries);

	private static string[] Names<T>(string[] under, Dictionary<string, MockupFile> own, Dictionary<string, T> all)
	{
		var names = new List<string>();
		foreach (var name in under)
		{
			if (all.ContainsKey(name))
			{
				names.Add(name);
			}
		}

		foreach (var name in Sorted(own))
		{
			if (!names.Contains(name))
			{
				names.Add(name);
			}
		}

		return [.. names];
	}

	/// <summary>The keys of <paramref name="map"/> in ordinal order, or none for <c>null</c>.</summary>
	private static string[] Sorted<T>(IReadOnlyDictionary<string, T>? map)
	{
		var sorted = new List<string>();
		if (map is null)
		{
			return [];
		}

		foreach (var (name, _) in map)
		{
			sorted.Add(name);
		}

		sorted.Sort(StringComparer.Ordinal);
		return [.. sorted];
	}

	/// <summary>The files given, each parsed and checked, over <paramref name="under"/>'s, or a problem for each that is wrong.</summary>
	/// <param name="previous">A registry of the same layer whose parsed files and resolved libraries are kept where they did not change.</param>
	public static MockupFiles Build(
		MockupFiles under,
		IReadOnlyDictionary<string, string>? presets,
		IReadOnlyDictionary<string, string>? libraries,
		string? defaultPreset,
		IReadOnlyList<string>? defaultLibraries,
		MockupFiles? previous)
	{
		var limits = ResourceLimits.Default;
		var checkpoint = Checkpoint.Start(limits, default);
		var problems = new List<MermaidDiagnostic>();
		var ownPresets = new Dictionary<string, MockupFile>(StringComparer.Ordinal);
		var ownLibraries = new Dictionary<string, MockupFile>(StringComparer.Ordinal);
		foreach (var name in Sorted(presets))
		{
			if (Parsed(name, presets![name], MockupFileKind.Preset, previous?._ownPresets, limits, checkpoint, problems) is { } file)
			{
				ownPresets[name] = file;
			}
		}

		foreach (var name in Sorted(libraries))
		{
			if (ownPresets.ContainsKey(name))
			{
				problems.Add(Problem(MockupProblems.InvalidValue, $"'{name}' is given as a preset and as a library. Give each file a name of its own.", name));
				continue;
			}

			if (Parsed(name, libraries![name], MockupFileKind.Library, previous?._ownLibraries, limits, checkpoint, problems) is { } file)
			{
				ownLibraries[name] = file;
			}
		}

		var allPresets = new Dictionary<string, MockupFile>(under._presets, StringComparer.Ordinal);
		var libraryFiles = new Dictionary<string, MockupFile>(StringComparer.Ordinal);
		foreach (var (name, library) in under._libraries)
		{
			libraryFiles[name] = library.File;
		}

		foreach (var (name, file) in ownPresets)
		{
			allPresets[name] = file;
			libraryFiles.Remove(name);
		}

		foreach (var (name, file) in ownLibraries)
		{
			libraryFiles[name] = file;
			allPresets.Remove(name);
		}

		var preset = defaultPreset ?? under.DefaultPreset;
		if (!allPresets.ContainsKey(preset))
		{
			problems.Add(Problem(MockupProblems.UnknownPreset, $"The default preset '{preset}' is not a preset of the registry. The presets are {MockupProblems.List(Names(under.PresetNames(), ownPresets, allPresets))}.", null));
			preset = MockupPresets.Default;
		}

		string[] defaults = defaultLibraries is null ? under.DefaultLibraries : [.. defaultLibraries];
		foreach (var name in defaults)
		{
			if (!libraryFiles.ContainsKey(name))
			{
				problems.Add(Problem(MockupProblems.UnknownLibrary, $"The default library '{name}' is not a library of the registry. {LibrariesSentence(Names(under.LibraryNames(), ownLibraries, libraryFiles))}", null));
			}
		}

		var warnings = new List<MermaidDiagnostic>();
		var resolved = new Dictionary<string, MockupLibrary>(StringComparer.Ordinal);
		var path = new List<string>();
		var context = new MockupParseContext(0, limits, checkpoint, problems);
		if (libraryFiles.ContainsKey(MockupStandard.Name))
		{
			Resolve(MockupStandard.Name, libraryFiles, resolved, path, previous ?? under, previous is not null, context, warnings);
		}

		foreach (var name in Sorted(libraryFiles))
		{
			Resolve(name, libraryFiles, resolved, path, previous ?? under, previous is not null, context, warnings);
		}

		foreach (var problem in problems)
		{
			if (problem.Severity == DiagnosticSeverity.Error)
			{
				problems.AddRange(warnings);
				throw new MermaidParseException(problems);
			}
		}

		return new MockupFiles(under, ownPresets, ownLibraries, allPresets, resolved, preset, defaults, warnings);
	}

	/// <summary>This layer with the file <paramref name="name"/> given <paramref name="text"/>, keeping every other file.</summary>
	public MockupFiles With(string name, string text)
	{
		if (Under is null)
		{
			// STM's own layer is not parsed from files, so the file is a layer of its own over it.
			Dictionary<string, string> one = new(StringComparer.Ordinal) { [name] = text };
			return _presets.ContainsKey(name) ? Build(this, one, null, null, null, null) : Build(this, null, one, null, null, null);
		}

		var presets = Texts(_ownPresets);
		var libraries = Texts(_ownLibraries);
		if (_ownPresets.ContainsKey(name) || (!_ownLibraries.ContainsKey(name) && Under.Preset(name) is not null))
		{
			presets[name] = text;
		}
		else
		{
			libraries[name] = text;
		}

		return Build(Under, presets, libraries, DefaultPreset, DefaultLibraries, this);
	}

	private static Dictionary<string, string> Texts(Dictionary<string, MockupFile> files)
	{
		var texts = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var (name, file) in files)
		{
			texts[name] = file.Text;
		}

		return texts;
	}

	/// <summary>The file parsed, or the parsed form <paramref name="kept"/> holds of the same text, or <c>null</c> with its problems.</summary>
	private static MockupFile? Parsed(
		string name,
		string text,
		MockupFileKind kind,
		Dictionary<string, MockupFile>? kept,
		ResourceLimits limits,
		Checkpoint checkpoint,
		List<MermaidDiagnostic> problems)
	{
		ArgumentNullException.ThrowIfNull(text);
		if (kept is not null && kept.TryGetValue(name, out var same) && same.Text == text)
		{
			return same;
		}

		if (!CssText.IsIdentifier(name))
		{
			problems.Add(Problem(MockupProblems.InvalidValue, $"'{name}' is not a name of a {(kind == MockupFileKind.Preset ? "preset" : "library")}. A name is letters, digits, '-' and '_', such as app or design-system, so that a source can write it.", name));
			return null;
		}

		var found = new List<MermaidDiagnostic>();
		var file = ParseFile(name, text, kind, limits, checkpoint, found);
		foreach (var problem in found)
		{
			problems.Add(MockupProblems.InFile(problem, name));
		}

		return file;
	}

	/// <summary>A file of the type <c>mockup</c>: its front matter is read and dropped, and its body read as a preset's or a library's.</summary>
	private static MockupFile? ParseFile(string name, string text, MockupFileKind kind, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> problems)
	{
		if (!PreambleParser.TryParse(text, new MockupDocument(), problems, limits, out var bodyStart, checkpoint))
		{
			return null;
		}

		DiagramDetector.Detect(text, bodyStart, out var keyword);
		if (!MockupDocument.StartsWithType(text.AsSpan(keyword)))
		{
			var (line, column) = PlaceOf(text, keyword);
			problems.Add(MockupProblems.Error(MockupProblems.Yaml, $"A {KindName(kind)} is a file of the type mockup, so it starts with the line 'mockup', and its {(kind == MockupFileKind.Preset ? "'style'" : "'style', 'components' and 'use'")} come after it.", line, column));
			return null;
		}

		return MockupParser.ParseFile(name, text, kind, new MockupParseContext(keyword, limits, checkpoint, problems));
	}

	public static string KindName(MockupFileKind kind) => kind == MockupFileKind.Preset ? "preset" : "library";

	private static (int Line, int Column) PlaceOf(string text, int offset)
	{
		var line = 1;
		var lineStart = 0;
		for (var i = 0; i < offset && i < text.Length; i++)
		{
			if (text[i] == '\n')
			{
				line++;
				lineStart = i + 1;
			}
		}

		return (line, offset - lineStart + 1);
	}

	/// <summary>
	/// Resolves the library <paramref name="name"/>: follows its <c>use</c>, refuses a library that uses itself, gathers
	/// the components it sees and checks its bodies against them. A library whose files are the ones
	/// <paramref name="previous"/> resolved it from is kept, with no check, and with its warnings when
	/// <paramref name="sameLayer"/> says the previous is a build of this layer and not the one under it.
	/// </summary>
	private static MockupLibrary? Resolve(
		string name,
		Dictionary<string, MockupFile> files,
		Dictionary<string, MockupLibrary> resolved,
		List<string> path,
		MockupFiles? previous,
		bool sameLayer,
		MockupParseContext context,
		List<MermaidDiagnostic> warnings)
	{
		if (resolved.TryGetValue(name, out var done))
		{
			return done;
		}

		context.Checkpoint.Check();
		var file = files[name];
		path.Add(name);
		var order = new List<MockupFile>();
		var components = new Dictionary<string, MockupComponent>(StringComparer.Ordinal);
		var names = new List<string>();
		var found = new List<MermaidDiagnostic>();
		foreach (var use in file.Uses)
		{
			if (!files.ContainsKey(use.Name))
			{
				context.Diagnostics.Add(Problem(MockupProblems.UnknownLibrary, $"'{use.Name}' is not a library. {LibrariesSentence(Sorted(files))}", name, use));
				continue;
			}

			var at = path.IndexOf(use.Name);
			if (at >= 0)
			{
				var through = path.GetRange(at + 1, path.Count - at - 1);
				context.Diagnostics.Add(Problem(
					MockupProblems.InvalidValue,
					through.Count == 0
						? $"The library '{use.Name}' uses itself, and a library may not. Write its components in it, and name in 'use' only the libraries it draws from."
						: $"The library '{use.Name}' uses itself through {MockupProblems.List([.. through])}, and a library may not. Move what both need into a library that uses neither.",
					name,
					use));
				continue;
			}

			if (Resolve(use.Name, files, resolved, path, previous, sameLayer, context, warnings) is not { } used)
			{
				continue;
			}

			Merge(used, order, components, names, name, use, found);
		}

		foreach (var component in file.Components)
		{
			if (components.TryAdd(component.Name, component))
			{
				names.Add(component.Name);
			}
			else
			{
				components[component.Name] = component;
			}
		}

		order.Add(file);
		path.RemoveAt(path.Count - 1);
		var builtIn = name != MockupStandard.Name && resolved.TryGetValue(MockupStandard.Name, out var standard) ? standard : null;
		if (previous?.Library(name) is { } kept && SameFiles(kept.Order, order) && ReferenceEquals(kept.BuiltIn, builtIn))
		{
			resolved[name] = kept;
			if (sameLayer)
			{
				warnings.AddRange(KeptWarnings(previous, name));
			}

			return kept;
		}

		var library = new MockupLibrary(file, order, components, names, builtIn);
		MockupParser.CheckLibrary(library, context);
		warnings.AddRange(found);
		resolved[name] = library;
		return library;
	}

	private static List<MermaidDiagnostic> KeptWarnings(MockupFiles previous, string name)
	{
		var kept = new List<MermaidDiagnostic>();
		foreach (var warning in previous.Warnings)
		{
			if (warning.File == name)
			{
				kept.Add(warning);
			}
		}

		return kept;
	}

	private static bool SameFiles(List<MockupFile> first, List<MockupFile> second)
	{
		if (first.Count != second.Count)
		{
			return false;
		}

		for (var i = 0; i < first.Count; i++)
		{
			if (!ReferenceEquals(first[i], second[i]))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Adds what <paramref name="used"/> gives to a file or a source that names it at <paramref name="at"/>: its files
	/// to <paramref name="order"/>, each once, and its components over the ones before it, with a warning for a name an
	/// earlier library defines too.
	/// </summary>
	/// <param name="user">The library that names it, or <c>null</c> for the source.</param>
	public static void Merge(
		MockupLibrary used,
		List<MockupFile> order,
		Dictionary<string, MockupComponent> components,
		List<string> names,
		string? user,
		MockupNamed at,
		List<MermaidDiagnostic> warnings)
	{
		foreach (var file in used.Order)
		{
			if (!order.Contains(file))
			{
				order.Add(file);
			}
		}

		foreach (var name in used.Names)
		{
			var component = used.Components[name];
			if (!components.TryGetValue(name, out var earlier))
			{
				components[name] = component;
				names.Add(name);
				continue;
			}

			if (!ReferenceEquals(earlier, component))
			{
				var who = user is null ? "the source" : $"the library '{user}'";
				warnings.Add(Problem(
					MockupProblems.Shadowed,
					$"{name} is a component of the libraries '{earlier.File}' and '{component.File}', and {who} draws the one of '{component.File}', the later in 'use'. Rename one, or name only the library whose {name} you mean.",
					user,
					at,
					DiagnosticSeverity.Warning));
				components[name] = component;
			}
		}
	}

	public static string LibrariesSentence(string[] names) =>
		names.Length == 0 ? "The registry has no libraries. A host gives them by name." : $"The libraries are {MockupProblems.List(names)}.";

	private static MermaidDiagnostic Problem(string code, string message, string? file, MockupNamed at = default, DiagnosticSeverity severity = DiagnosticSeverity.Error) =>
		new MermaidDiagnostic(severity, message, at.Line, at.Column) { Code = code, File = file };

	/// <summary>Two FNV-1a hashes of every file's kind, name and text, of the defaults and of the version under it.</summary>
	private static string VersionOf(MockupFiles? under, Dictionary<string, MockupFile> presets, Dictionary<string, MockupFile> libraries, string defaultPreset, string[] defaultLibraries)
	{
		var first = 2166136261u;
		var second = 3735928559u;
		void Add(string text)
		{
			foreach (var c in text)
			{
				first = unchecked((first ^ c) * 16777619u);
				second = unchecked((second ^ c) * 16777619u);
			}

			first = unchecked((first ^ 0xFFFFu) * 16777619u);
			second = unchecked((second ^ 0xFFFEu) * 16777619u);
		}

		Add(under?.Version ?? "");
		foreach (var name in Sorted(presets))
		{
			Add("preset");
			Add(name);
			Add(presets[name].Text);
		}

		foreach (var name in Sorted(libraries))
		{
			Add("library");
			Add(name);
			Add(libraries[name].Text);
		}

		Add(defaultPreset);
		foreach (var name in defaultLibraries)
		{
			Add(name);
		}

		return Hex(first) + Hex(second);
	}

	private static string Hex(uint value)
	{
		var digits = new char[8];
		for (var i = 7; i >= 0; i--)
		{
			digits[i] = "0123456789abcdef"[(int)(value & 0xF)];
			value >>= 4;
		}

		return new string(digits);
	}
}
