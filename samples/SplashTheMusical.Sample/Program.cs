using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Layout.Sugiyama;

var services = new ServiceCollection();
// A host's own style cache, here one that keeps up to 16 entries of diagrams with config of their own.
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

var mermaid = provider.GetRequiredService<IMermaid>();
var svg = mermaid.RenderSvg("info");
if (!svg.StartsWith("<svg", StringComparison.Ordinal) || !svg.Contains("aria-roledescription=\"info\"", StringComparison.Ordinal))
{
	Console.Error.WriteLine("The info diagram did not render.");
	return 1;
}

// Styles resolved once and passed to later renders of documents of the same type and config.
var document = mermaid.Parse("---\nconfig:\n  theme: dark\n---\npie\n  \"a\": 1\n");
var styles = mermaid.ResolveStyles(document);
var pie = mermaid.RenderSvg(document, new RenderOptions { Styles = styles });
if (styles.Config.Theme != "dark" || pie != mermaid.RenderSvg(document))
{
	Console.Error.WriteLine("The pie chart did not render with the styles passed in.");
	return 1;
}

// A flowchart that asks for the layout sugiyama, which AddSugiyamaLayout registered. Without the engine STM would fall
// back to the dagre port with a warning.
const string Flowchart = "flowchart LR\n  a[Start] --> b{Choice}\n  b -->|yes| c[Done]\n  subgraph g [Group]\n    c\n  end\n";
var warnings = new List<MermaidDiagnostic>();
var sugiyama = mermaid.RenderSvg("---\nconfig:\n  layout: sugiyama\n---\n" + Flowchart, new RenderOptions { Diagnostics = warnings });
if (!sugiyama.StartsWith("<svg", StringComparison.Ordinal) || warnings.Count > 0 || sugiyama == mermaid.RenderSvg(Flowchart))
{
	Console.Error.WriteLine("The flowchart was not laid out with sugiyama.");
	return 1;
}

Console.WriteLine(svg);
return 0;
