using SplashTheMusical.Diagrams;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Conformance.Figures;

/// <summary>
/// Writes STM's SVG of each case of <c>corpus/figure</c> to <c>figure/&lt;case&gt;.svg</c> under a folder of
/// <see cref="StmSvgs"/>, beside the corpus's other types, so the flutter probe's <c>cases/figure.txt</c> finds them. As
/// with <see cref="Mockups.MockupSvgs"/>, the oracle's rasters and the same-picture test read only the corpus's facts and
/// do not see these.
/// </summary>
public static class FigureSvgs
{
	/// <summary>Writes every case that STM draws in <paramref name="output"/>, in <see cref="CompactLook"/> when <paramref name="compact"/>, and gives the number written.</summary>
	public static int Write(string folder, SvgOutput output, bool compact)
	{
		var stm = new Mermaid(
			new MermaidOptions { Limits = ResourceLimits.Unlimited, Output = output, Look = compact ? CompactLook.LookName : null },
			looks: [CompactLook.Instance]);
		var target = Path.Combine(folder, "figure");
		Directory.CreateDirectory(target);
		var written = 0;
		foreach (var file in Directory.EnumerateFiles(Path.Combine(CorpusCheck.CorpusRoot, "figure"), "*.figure"))
		{
			try
			{
				File.WriteAllText(Path.Combine(target, Path.GetFileNameWithoutExtension(file) + ".svg"), stm.RenderSvg(File.ReadAllText(file)));
				written++;
			}
			catch (DiagramNotDrawnException)
			{
			}
		}

		return written;
	}
}
