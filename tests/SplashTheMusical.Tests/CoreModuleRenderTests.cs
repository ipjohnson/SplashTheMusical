using System.Buffers;
using System.Xml.Linq;
using SplashTheMusical.Cli;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

/// <summary>
/// Each core module draws an element of its type's diagram in both outputs, or refuses to draw the type with
/// <see cref="DiagramNotDrawnException"/> and still parses and writes it, so a module that only parses its type cannot
/// return an SVG that draws nothing.
/// </summary>
public class CoreModuleRenderTests
{
	private static readonly HashSet<string> Shapes = new(StringComparer.Ordinal) { "rect", "circle", "ellipse", "polygon", "polyline", "line", "path", "image", "foreignObject" };

	private static readonly HashSet<string> Hidden = new(StringComparer.Ordinal) { "defs", "marker", "style", "title", "desc", "metadata", "clipPath", "mask", "symbol" };

	[Test]
	public void EachCoreModuleDrawsAnElementOrRefusesItsType()
	{
		var problems = new List<string>();
		foreach (var (type, source) in CancellationTests.Sources)
		{
			var document = Mermaid.Default.Parse(source);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				string svg;
				try
				{
					svg = Mermaid.Default.RenderSvg(document, new RenderOptions { Output = output });
				}
				catch (DiagramNotDrawnException e)
				{
					if (e.DiagramType != type)
					{
						problems.Add($"{type}: the refusal names {e.DiagramType}");
					}

					continue;
				}

				if (!DrawsAnElement(svg))
				{
					problems.Add($"{type}: the {(output.PresentationAttributes ? "attribute" : "stylesheet")} output draws nothing");
				}
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	[Test]
	public void ATypeThatIsNotDrawnFailsEveryRenderWithItsNameAndStillParsesAndWrites()
	{
		var refused = 0;
		foreach (var (type, source) in CancellationTests.Sources)
		{
			var document = Mermaid.Default.Parse(source);
			if (!Refuses(document))
			{
				continue;
			}

			refused++;
			var message = $"STM parses and writes the {type} diagram but does not draw it yet.";
			var buffer = new ArrayBufferWriter<byte>();
			Action[] renders =
			[
				() => Mermaid.Default.RenderSvg(source),
				() => Mermaid.Default.RenderSvg(document),
				() => Mermaid.Default.RenderSvg(document, buffer),
				() => Mermaid.Default.RenderSvg(document, new RenderOptions { Output = SvgOutput.Attributes }),
				() => Mermaid.Default.RenderAnimated(document),
			];
			foreach (var render in renders)
			{
				var thrown = Throws<NotSupportedException>(render);
				Verify(() => thrown.Message == message);
			}

			Verify(() => buffer.WrittenCount == 0);
			var written = Mermaid.Default.Write(document);
			Verify(() => Mermaid.Default.Write(Mermaid.Default.Parse(written)) == written);
			Verify(() => Mermaid.Default.Parse(written).DiagramType == type);
		}

		Verify(() => refused > 0);
	}

	[Test]
	public void StmRenderReportsTheRefusal()
	{
		var (type, source) = CancellationTests.Sources.First(s => Refuses(Mermaid.Default.Parse(s.Value)));
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();

		var code = StmCommand.Run(["render"], () => new StringReader(source), stdout, stderr);

		Verify(() => code == 1);
		Verify(() => stdout.ToString().Length == 0);
		Verify(() => stderr.ToString() == $"stm: STM parses and writes the {type} diagram but does not draw it yet.\n");
	}

	private static bool Refuses(MermaidDocument document)
	{
		try
		{
			_ = Mermaid.Default.RenderSvg(document);
			return false;
		}
		catch (DiagramNotDrawnException)
		{
			return true;
		}
	}

	/// <summary>Whether the SVG has a shape, or a text with text, outside the elements a browser does not draw.</summary>
	private static bool DrawsAnElement(string svg) =>
		XDocument.Parse(svg).Root!.Descendants().Any(element =>
			(Shapes.Contains(element.Name.LocalName) || (element.Name.LocalName == "text" && !string.IsNullOrWhiteSpace(element.Value)))
			&& !element.Ancestors().Any(ancestor => Hidden.Contains(ancestor.Name.LocalName)));
}
