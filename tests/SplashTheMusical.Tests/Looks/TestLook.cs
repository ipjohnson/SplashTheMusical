using SplashTheMusical.Looks;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// A look for the tests, which no mermaid.js setting draws: its own theme, wider ranks in a flowchart, a serif font,
/// a class <c>done</c>, and opaque and separate edge labels. The conformance project compiles this file too, for the same-picture test.
/// </summary>
public sealed class TestLook : IDiagramLook
{
	public const string LookName = "test";

	/// <summary>The theme the look's config names, which <see cref="Themes"/> answers to.</summary>
	public const string ThemeName = "test-look";

	public const string PrimaryColor = "#ffe08a";

	public const string PrimaryBorderColor = "#8a6d00";

	public const string LineColor = "#3d6fb6";

	public const string FontFamily = "Georgia,serif";

	public const double RankSpacing = 140;

	public const string DoneFill = "#2e7d32";

	/// <summary><see cref="DoneFill"/> as the stylesheet writes a class's colour.</summary>
	public const string DoneFillRgb = "rgb(46, 125, 50)";

	public static TestLook Instance { get; } = new();

	public string Name => LookName;

	public MermaidValue? ConfigDefaults { get; } = Mapping(
		("theme", MermaidValue.FromString(ThemeName)),
		("fontFamily", MermaidValue.FromString(FontFamily)),
		("flowchart", Mapping(("rankSpacing", MermaidValue.FromNumber(RankSpacing)))));

	public IThemeProvider? Themes => TestThemes.Instance;

	public IReadOnlyList<LookClass> Classes { get; } = [new LookClass("done", ["fill:" + DoneFill, "stroke:#1b5e20"])];

	public LookOptions Options { get; } = new() { OpaqueEdgeLabels = true, SeparateEdgeLabels = true };

	public static MermaidValue Mapping(params (string Key, MermaidValue Value)[] entries)
	{
		var mapping = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, value) in entries)
		{
			mapping[key] = value;
		}

		return MermaidValue.FromEntries(mapping);
	}

	/// <summary>The <c>base</c> theme with the look's colours under the config's theme variables.</summary>
	private sealed class TestThemes : IThemeProvider
	{
		public static TestThemes Instance { get; } = new();

		public bool HasTheme(string name) => name == ThemeName;

		public MermaidValue GetThemeVariables(string name, MermaidValue? overrides)
		{
			if (name != ThemeName)
			{
				throw new ArgumentException($"No theme is named '{name}'.", nameof(name));
			}

			var variables = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
			{
				["primaryColor"] = MermaidValue.FromString(PrimaryColor),
				["primaryBorderColor"] = MermaidValue.FromString(PrimaryBorderColor),
				["lineColor"] = MermaidValue.FromString(LineColor),
				["packet"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
				{
					["blockFillColor"] = MermaidValue.FromString(PrimaryColor),
					["blockStrokeColor"] = MermaidValue.FromString(PrimaryBorderColor),
				}),

				["treeView"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
				{
					["lineColor"] = MermaidValue.FromString(LineColor),
					["highlightBg"] = MermaidValue.FromString(PrimaryColor),
					["highlightStroke"] = MermaidValue.FromString(PrimaryBorderColor),
				}),

				// The base theme gives the Cynefin domains fixed backgrounds that no other variable changes.
				["cynefin"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
				{
					["complexBg"] = MermaidValue.FromString(PrimaryColor),
					["confusionBg"] = MermaidValue.FromString(PrimaryColor),
				}),

				// The base theme gives the event modeling boxes and lanes fixed colours that no other variable changes.
				["emCommandFill"] = MermaidValue.FromString(PrimaryColor),
				["emCommandStroke"] = MermaidValue.FromString(PrimaryBorderColor),
				["emSwimlaneBackgroundStroke"] = MermaidValue.FromString(PrimaryBorderColor),

				// The base theme gives the architecture diagram fixed colours that no other variable changes.
				["archGroupBorderColor"] = MermaidValue.FromString(PrimaryColor),
			};
			if (overrides is { Kind: MermaidValueKind.Mapping })
			{
				foreach (var (key, value) in overrides.Entries)
				{
					variables[key] = value;
				}
			}

			return MermaidThemes.Default.GetThemeVariables("base", MermaidValue.FromEntries(variables));
		}
	}
}
