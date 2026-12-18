using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Layout.Sugiyama;
using SplashTheMusical.Looks;
using SplashTheMusical.Raster;

var services = new ServiceCollection();
// A host's own style cache, here one that keeps up to 16 entries of diagrams with config of their own.
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
services.AddBundledIcons();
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

// An architecture diagram that names an icon of the bundle, which AddBundledIcons registered. Without it STM would draw
// mermaid's unknown icon with a warning.
warnings.Clear();
var cloud = mermaid.RenderSvg("architecture-beta\n  service fn(logos:aws-lambda)[Function]\n", new RenderOptions { Diagnostics = warnings });
if (!cloud.StartsWith("<svg", StringComparison.Ordinal) || warnings.Count > 0)
{
	Console.Error.WriteLine("The architecture diagram did not draw the bundle's icon.");
	return 1;
}

// The sample of site/guide/untrusted-input.md, with the flowchart as its source.
var source = Flowchart;
{
	string limited = Mermaid.Default.RenderSvg(source);

	using var request = new CancellationTokenSource(TimeSpan.FromSeconds(30));
	limited = Mermaid.Default.RenderSvg(source, cancellationToken: request.Token);

	var trusted = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	limited = Mermaid.Default.RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(20) } });

	if (limited != trusted.RenderSvg(source, cancellationToken: request.Token))
	{
		Console.Error.WriteLine("A render with a token or with other limits drew another diagram.");
		return 1;
	}
}

// A token that is cancelled stops the render.
try
{
	mermaid.RenderSvg(source, cancellationToken: new CancellationToken(canceled: true));
	Console.Error.WriteLine("A render with a cancelled token did not stop.");
	return 1;
}
catch (OperationCanceledException)
{
}

// The first sample of site/guide/attribute-output.md.
{
	var attributes = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });

	string flat = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });

	if (flat != attributes.RenderSvg(source)
		|| flat.Contains("<style", StringComparison.Ordinal)
		|| flat.Contains("<marker", StringComparison.Ordinal)
		|| !flat.Contains($"font-family=\"{SvgOutput.Attributes.FontFamily}\"", StringComparison.Ordinal))
	{
		Console.Error.WriteLine("The attribute output kept a style or marker element, or named no font family on its text.");
		return 1;
	}
}

// The first sample of site/guide/looks.md.
{
	var calm = new Mermaid(new MermaidOptions { Look = "calm", Output = SvgOutput.Attributes });

	string light = calm.RenderSvg(source);
	string dark = calm.RenderSvg(source, new RenderOptions { Look = "calm-dark" });

	// The container's IMermaid knows the same looks.
	string injected = mermaid.RenderSvg(source, new RenderOptions { Look = "calm", Output = SvgOutput.Attributes });

	if (light == dark
		|| light != injected
		|| light == Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }))
	{
		Console.Error.WriteLine("The calm looks did not draw the flowchart differently from the mermaid.js look and from each other.");
		return 1;
	}
}

// The "A look from a design" sample of site/guide/looks.md.
{
	var lift = StmLook.Lift.Design;
	var acme = (lift with
	{
		Name = "acme",
		Palette = lift.Palette with { Node = new LookPaint("#fff7ed", "#fdba74"), Line = "#9a3412" },
		Shadow = new LookShadow(0, 4, 10, "#7c2d12", 0.18) { ActiveColor = "#f97316" },
		Sheen = new LookSheen(0.7, 0),
	}).ToLook();

	var branded = new Mermaid(new MermaidOptions { Look = "acme", Output = SvgOutput.Attributes }, looks: [acme]);

	string drawn = branded.RenderSvg(source);
	if (!drawn.Contains("stm-shadow", StringComparison.Ordinal)
		|| !drawn.Contains("url(#mermaid-stm-sheen)", StringComparison.Ordinal)
		|| !drawn.Contains("#fff7ed", StringComparison.Ordinal))
	{
		Console.Error.WriteLine("The look from a design drew no shadow, no sheen or not its node colour.");
		return 1;
	}

	// Or pass the look on the render, to an instance that was never given it.
	string passed = Mermaid.Default.RenderSvg(source, new RenderOptions { DiagramLook = acme, Output = SvgOutput.Attributes });
	if (passed != drawn)
	{
		Console.Error.WriteLine("The look passed on the render drew otherwise than the same look named.");
		return 1;
	}
}

// The flowchart as a PNG with SplashTheMusical.Raster, as docs/raster.md shows, without fonts, so its text is drawn in a
// system font.
{
	var flat = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
	byte[] png = RasterImage.Png(flat, new RasterOptions { Scale = 1 });

	ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
	if (!png.AsSpan().StartsWith(signature) || png.Length < 1000)
	{
		Console.Error.WriteLine("RasterImage.Png drew no PNG of the flowchart.");
		return 1;
	}
}

Console.WriteLine(svg);
return 0;
