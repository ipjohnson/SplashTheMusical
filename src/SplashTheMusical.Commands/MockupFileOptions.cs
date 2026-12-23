// Mockup is experimental, and swim compiles the unit without the project's NoWarn.
#pragma warning disable STM0001

namespace SplashTheMusical.Commands;

/// <summary>
/// The options that give a mockup's <see cref="MockupRegistry"/> its files: <c>--preset name=file</c>,
/// <c>--library name=file</c>, <c>--default-preset name</c> and <c>--default-library name</c>.
/// </summary>
internal sealed class MockupFileOptions
{
	private readonly List<string> _presetNames = [];
	private readonly List<string> _presetFiles = [];
	private readonly List<string> _libraryNames = [];
	private readonly List<string> _libraryFiles = [];
	private readonly List<string> _defaultLibraries = [];
	private string? _defaultPreset;

	/// <summary>The first of the options given, which a message that they do not apply names, or <c>null</c> when none is.</summary>
	public string? First { get; private set; }

	/// <summary>
	/// Reads the option at <paramref name="i"/> and its value. It returns the number of arguments it read, 0 when the
	/// argument is not one of these options, with the usage error in <paramref name="error"/>'s one element.
	/// </summary>
	public int Take(IReadOnlyList<string> args, int i, string?[] error)
	{
		error[0] = null;
		var arg = args[i];
		if (arg is not ("--preset" or "--library" or "--default-preset" or "--default-library"))
		{
			return 0;
		}

		First ??= arg;
		if (i + 1 >= args.Count)
		{
			error[0] = $"{arg} needs a value";
			return 1;
		}

		var value = args[i + 1];
		if (arg == "--default-preset")
		{
			error[0] = _defaultPreset is null ? null : $"{arg} is given twice";
			_defaultPreset = value;
		}
		else if (arg == "--default-library")
		{
			error[0] = _defaultLibraries.Contains(value) ? $"{arg} gives the library '{value}' twice" : null;
			_defaultLibraries.Add(value);
		}
		else
		{
			var kind = arg.Substring(2);
			var names = kind == "preset" ? _presetNames : _libraryNames;
			var equals = value.IndexOf('=', StringComparison.Ordinal);
			if (equals <= 0 || equals == value.Length - 1)
			{
				error[0] = $"{arg} needs a name and a file, such as {arg} app=design/app.mockup, not '{value}'";
			}
			else if (names.Contains(value.Substring(0, equals)))
			{
				error[0] = $"{arg} gives the {kind} '{value.Substring(0, equals)}' twice";
			}
			else
			{
				names.Add(value.Substring(0, equals));
				(kind == "preset" ? _presetFiles : _libraryFiles).Add(value.Substring(equals + 1));
			}
		}

		return 2;
	}

	/// <summary>
	/// The registry of the files, or <see cref="MockupRegistry.Default"/> when no option is given, or <c>null</c> when a
	/// file has a problem. Each problem and warning of the build is added to <paramref name="problems"/>, or printed to
	/// stderr with the path of its file when it is <c>null</c>.
	/// </summary>
	public MockupRegistry? Build(IStmHost host, List<MermaidDiagnostic>? problems)
	{
		if (First is null)
		{
			return MockupRegistry.Default;
		}

		var presets = Texts(host, _presetNames, _presetFiles);
		var libraries = Texts(host, _libraryNames, _libraryFiles);
		MockupRegistry? registry = null;
		IReadOnlyList<MermaidDiagnostic> found;
		try
		{
			registry = MockupRegistry.Build(presets, libraries, _defaultPreset, _defaultLibraries.Count == 0 ? null : _defaultLibraries);
			found = registry.Warnings;
		}
		catch (MermaidParseException e)
		{
			found = e.Diagnostics;
		}

		foreach (var problem in found)
		{
			if (problems is null)
			{
				host.WriteStderr(InPath(problem).ToString() + "\n");
			}
			else
			{
				problems.Add(problem);
			}
		}

		return registry;
	}

	/// <summary>The path of the file the name of a preset or library was given for, or the name itself when none was.</summary>
	public string PathOf(string name)
	{
		var preset = _presetNames.IndexOf(name);
		if (preset >= 0)
		{
			return _presetFiles[preset];
		}

		var library = _libraryNames.IndexOf(name);
		return library >= 0 ? _libraryFiles[library] : name;
	}

	/// <summary><paramref name="problem"/> with the path of its file in place of the file's name.</summary>
	public MermaidDiagnostic InPath(MermaidDiagnostic problem) =>
		problem.File is { } file ? problem with { File = PathOf(file) } : problem;

	private static Dictionary<string, string>? Texts(IStmHost host, List<string> names, List<string> files)
	{
		if (names.Count == 0)
		{
			return null;
		}

		var texts = new Dictionary<string, string>(StringComparer.Ordinal);
		for (var i = 0; i < names.Count; i++)
		{
			texts[names[i]] = host.ReadText(files[i]);
		}

		return texts;
	}
}
