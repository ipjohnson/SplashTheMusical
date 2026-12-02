using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes STM's two outputs of flowcharts and of the diagrams of <see cref="LookCases"/> in <see cref="TestLook"/>, as a
/// corpus of their own, for <c>tools/oracle/same-picture.mjs</c>, and each in the mermaid.js look to <c>mermaid-svg</c>
/// beside them. mermaid.js has no such look, so the cases are not in the corpus.
/// </summary>
public class LookSvgsTests
{
	/// <summary>The environment variable that names the folder <c>mise run same-picture-looks</c> writes to.</summary>
	public const string FolderVariable = "STM_LOOK_SVG_DIR";

	/// <summary>The cases, by the name each has under the folder's <c>corpus</c>, <c>svg</c> and <c>attribute-svg</c>.</summary>
	public static readonly (string Name, string Source)[] Cases =
	[
		("test-look/flowchart", "flowchart TD\n  A[Start] --> B{Ready?}\n  B -->|yes| C([Done])\n  B -->|no| D[(Store)]\n  D -.-> A\n  class A,C done\n"),
		("test-look/flowchart-classdef", "flowchart LR\n  A[Start] ==> B[Done]\n  B --> C((End))\n  class B done\n  classDef done fill:#f9f,stroke:#333,stroke-width:4px\n"),
		("test-look/flowchart-subgraph", "flowchart TD\n  subgraph one [Group]\n    A[Start] --> B[Next]\n  end\n  B --> C[Done]\n  class C done\n"),
		.. LookCases.All.Select(c => ("test-look/" + c.Name, c.Source)),
	];

	private static readonly Mermaid Stylesheet = new(new MermaidOptions { Look = TestLook.LookName, Limits = ResourceLimits.Unlimited }, looks: [TestLook.Instance]);

	private static readonly Mermaid Attributes = new(
		new MermaidOptions { Look = TestLook.LookName, Limits = ResourceLimits.Unlimited, Output = SvgOutput.Attributes },
		looks: [TestLook.Instance]);

	[Test]
	public void TheTestLookChangesEachCase()
	{
		foreach (var (name, source) in Cases)
		{
			var svg = Stylesheet.RenderSvg(source);
			Verify(svg != Mermaid.Default.RenderSvg(source), $"{name} draws as in the mermaid.js look");
			Verify(svg.Contains(TestLook.PrimaryColor, StringComparison.Ordinal), $"{name} lacks the look's primary colour");
		}
	}

	/// <summary><c>mise run same-picture-looks</c> runs this with <see cref="FolderVariable"/> set. Otherwise it writes nothing.</summary>
	[Test]
	public void WritesTheTestLookWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		foreach (var (name, source) in Cases)
		{
			Write(Path.Combine(folder, "corpus", name + ".mmd"), source);
			Write(Path.Combine(folder, "corpus", name + ".facts.txt"), "accept\tyes\n");
			Write(Path.Combine(folder, "svg", name + ".svg"), Stylesheet.RenderSvg(source));
			Write(Path.Combine(folder, "attribute-svg", name + ".svg"), Attributes.RenderSvg(source));
			Write(Path.Combine(folder, "mermaid-svg", name + ".svg"), Mermaid.Default.RenderSvg(source));
		}

		Verify(() => Directory.GetFiles(folder, "*.svg", SearchOption.AllDirectories).Length == Cases.Length * 3);
	}

	private static void Write(string path, string text)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, text);
	}
}
