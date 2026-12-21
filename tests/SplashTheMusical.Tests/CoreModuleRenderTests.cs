using System.Buffers;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;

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

	[VerifyTest]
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

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ATypeThatIsNotDrawnFailsEveryRenderWithItsNameAndStillParsesAndWrites()
	{
		var stm = new Mermaid(modules: [new UndrawnModule()]);
		const string source = "box not drawn\n";
		var document = stm.Parse(source);
		var buffer = new ArrayBufferWriter<byte>();
		Action[] renders =
		[
			() => stm.RenderSvg(source),
			() => stm.RenderSvg(document),
			() => stm.RenderSvg(document, buffer),
			() => stm.RenderSvg(document, new RenderOptions { Output = SvgOutput.Attributes }),
			() => stm.Render(document),
			() => stm.Render(source),
		];
		foreach (var render in renders)
		{
			var thrown = Throws<NotSupportedException>(render);
			thrown.Message.Should().Be("STM parses and writes the box diagram but does not draw it yet.");
		}

		buffer.WrittenCount.Should().Be(0);
		var written = stm.Write(document);
		written.Should().Be(source);
		stm.Parse(written).DiagramType.Should().Be("box");
	}

	/// <summary>A type that parses and writes and refuses to draw, as a core module does before its type draws.</summary>
	private sealed class UndrawnModule : DiagramModule<MermaidTests.BoxDocument, DiagramLayout>
	{
		private readonly MermaidTests.BoxModule _box = new();

		public override string DiagramType => _box.DiagramType;

		public override bool Detect(ReadOnlySpan<char> text) => _box.Detect(text);

		protected override MermaidTests.BoxDocument? AsDocument(MermaidDocument document) => document as MermaidTests.BoxDocument;

		protected override DiagramLayout? AsLayout(DiagramLayout layout) => layout;

		public override MermaidTests.BoxDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => _box.Parse(source, context);

		public override void Write(MermaidTests.BoxDocument document, StringBuilder output) => _box.Write(document, output);

		public override DiagramLayout Layout(MermaidTests.BoxDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

		public override void Render(MermaidTests.BoxDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
	}

	/// <summary>Whether the SVG has a shape, or a text with text, outside the elements a browser does not draw.</summary>
	private static bool DrawsAnElement(string svg) =>
		XDocument.Parse(svg).Root!.Descendants().Any(element =>
			(Shapes.Contains(element.Name.LocalName) || (element.Name.LocalName == "text" && !string.IsNullOrWhiteSpace(element.Value)))
			&& !element.Ancestors().Any(ancestor => Hidden.Contains(ancestor.Name.LocalName)));
}
