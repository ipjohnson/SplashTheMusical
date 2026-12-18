using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Conformance.Mockups;

/// <summary>
/// Writes STM's SVG of each case of <c>corpus/mockup</c> to <c>mockup/&lt;case&gt;.svg</c> under a folder of
/// <see cref="StmSvgs"/>, beside the corpus's other types, so the flutter probe's <c>cases/mockup.txt</c> finds them.
/// <see cref="StmSvgs.Write"/> reads only <c>.mmd</c> cases, and the oracle's rasters and the same-picture test read
/// only the cases of the corpus's facts, so neither sees these.
/// </summary>
public static class MockupSvgs
{
	/// <summary>Writes every case in <paramref name="output"/>, in <see cref="CompactLook"/> when <paramref name="compact"/>, and gives the number written.</summary>
	public static int Write(string folder, SvgOutput output, bool compact)
	{
		var stm = new Mermaid(
			new MermaidOptions { Limits = ResourceLimits.Unlimited, Output = output, Look = compact ? CompactLook.LookName : null },
			[Mockup.Module],
			looks: [CompactLook.Instance]);
		var target = Path.Combine(folder, "mockup");
		Directory.CreateDirectory(target);
		var written = 0;
		foreach (var file in Directory.EnumerateFiles(Path.Combine(CorpusCheck.CorpusRoot, "mockup"), "*.mockup"))
		{
			File.WriteAllText(Path.Combine(target, Path.GetFileNameWithoutExtension(file) + ".svg"), stm.RenderSvg(File.ReadAllText(file)));
			written++;
		}

		return written;
	}
}
