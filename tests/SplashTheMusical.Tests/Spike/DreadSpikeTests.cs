using System.Globalization;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Spike;

// Spike for the collapse prototype: dumps dread's ranks and bands for the shop example under several settings.
public sealed class DreadSpikeTests
{
	[VerifyTest]
	[AllowNoChecks]
	public void DumpsTheShopExample()
	{
		var root = Repository();
		var source = File.ReadAllText(Path.Combine(root, "site", ".vitepress", "theme", "collapse", "shop.mmd"));
		var folder = Path.Combine(root, ".artifacts", "spike");
		Directory.CreateDirectory(folder);
		var summary = new List<string>();
		var document = (SplashTheMusical.Diagrams.Flowchart.FlowchartDocument)Mermaid.Default.Parse(source);
		var declared = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var node in document.Nodes)
		{
			declared.TryAdd(node.Id, declared.Count);
		}

		foreach (var (name, variant, spacing) in new (string, DreadVariant, int)[]
		{
			("baseline", new DreadVariant(), 0),
			("compaction1", new DreadVariant { Compaction = 1 }, 0),
			("nosink", new DreadVariant { NoSinkMove = true }, 0),
			("spacing25", new DreadVariant(), 25),
			("nosink-spacing25-compaction1", new DreadVariant { NoSinkMove = true, Compaction = 1 }, 25),
			("declared", new DreadVariant { Declared = declared }, 0),
			("declared-compaction1", new DreadVariant { Declared = declared, Compaction = 1 }, 0),
			("declared-nosink", new DreadVariant { Declared = declared, NoSinkMove = true }, 0),
			("declared-spacing25", new DreadVariant { Declared = declared }, 25),
			("declared-spacing25-compaction1", new DreadVariant { Declared = declared, Compaction = 1 }, 25),
			("declared-nosink-spacing25-compaction1", new DreadVariant { Declared = declared, NoSinkMove = true, Compaction = 1 }, 25),
			("declared-nosink-spacing20-compaction1", new DreadVariant { Declared = declared, NoSinkMove = true, Compaction = 1 }, 20),
			("latest", new DreadVariant { TurnLatest = true }, 0),
			("latest-declared", new DreadVariant { TurnLatest = true, Declared = declared }, 0),
			("latest-declared-nosink", new DreadVariant { TurnLatest = true, Declared = declared, NoSinkMove = true }, 0),
			("latest-declared-compaction1", new DreadVariant { TurnLatest = true, Declared = declared, Compaction = 1 }, 0),
			("latest-declared-spacing25", new DreadVariant { TurnLatest = true, Declared = declared }, 25),
			("latest-declared-nosink-spacing25-compaction1", new DreadVariant { TurnLatest = true, Declared = declared, NoSinkMove = true, Compaction = 1 }, 25),
			("tight", new DreadVariant { TightAlign = true }, 0),
			("tight-latest-declared", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared }, 0),
			("tight-latest-declared-nosink", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared, NoSinkMove = true }, 0),
			("tight-latest-declared-compaction1", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared, Compaction = 1 }, 0),
			("tight-latest-declared-spacing25", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared }, 25),
			("tight-latest-declared-nosink-spacing25", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared, NoSinkMove = true }, 25),
			("tight-latest-declared-nosink-spacing25-compaction1", new DreadVariant { TightAlign = true, TurnLatest = true, Declared = declared, NoSinkMove = true, Compaction = 1 }, 25),
		})
		{
			var config = new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("dread") };
			if (spacing > 0)
			{
				config["flowchart"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
				{
					["nodeSpacing"] = MermaidValue.FromNumber(spacing),
					["rankSpacing"] = MermaidValue.FromNumber(spacing),
				});
			}

			var mermaid = new Mermaid(layoutEngines: [new DreadVariantEngine(variant)]);
			var svg = mermaid.RenderSvg(source, new RenderOptions { SiteConfig = MermaidValue.FromEntries(config) });
			File.WriteAllText(Path.Combine(folder, $"{name}.svg"), svg);
			File.WriteAllText(Path.Combine(folder, $"{name}.txt"), variant.Dump);
			var at = svg.IndexOf("viewBox=\"", StringComparison.Ordinal);
			summary.Add($"{name}: {svg[(at + 9)..svg.IndexOf('"', at + 9)]}");
		}

		File.WriteAllLines(Path.Combine(folder, "summary.txt"), summary);
	}

	private static string Repository()
	{
		var folder = AppContext.BaseDirectory;
		while (!File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
		{
			folder = Path.GetDirectoryName(folder)!;
		}

		return folder;
	}
}
