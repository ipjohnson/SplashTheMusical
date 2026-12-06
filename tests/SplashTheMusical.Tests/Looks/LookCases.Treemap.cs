namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A treemap with nested sections, a cut section label, a hidden leaf label and a class on a section and a leaf.</summary>
	public const string Treemap = "treemap-beta\ntitle Budget\n\"Engineering and platform operations\"\n  \"Backend\": 40\n  \"Frontend\": 25:::hot\n  \"Tools\"\n    \"CI\": 6\n    \"A label too long for its leaf\": 1\n\"Sales\":::team\n  \"North\": 12\n  \"South\": 9\nclassDef hot fill:#f96,color:#000,stroke:#333,stroke-width:2px\nclassDef team stroke:#333,stroke-dasharray:5 5\n";

	static partial void AddTreemap(List<(string Name, string Source)> cases) => cases.Add(("treemap", Treemap));
}
