using System.Buffers;
using System.Text;
using InauguralSwim;

namespace SplashTheMusical;

/// <summary>
/// The overloads of <see cref="IMermaidRenderer"/> that only .NET has, because InauguralSwim's targets have no
/// <see cref="IBufferWriter{T}"/>.
/// </summary>
[DotNetOnly]
public static class MermaidRendererExtensions
{
	/// <summary>Writes the SVG of <paramref name="document"/> to <paramref name="utf8Destination"/> as UTF-8.</summary>
	/// <remarks>
	/// A <see cref="Mermaid"/> writes into <paramref name="utf8Destination"/> as it renders. Another renderer's SVG is
	/// encoded from its string.
	/// </remarks>
	/// <inheritdoc cref="IMermaidRenderer.RenderSvg(MermaidDocument, RenderOptions?, CancellationToken)"/>
	public static void RenderSvg(
		this IMermaidRenderer renderer,
		MermaidDocument document,
		IBufferWriter<byte> utf8Destination,
		RenderOptions? options = null,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(renderer);
		if (renderer is Mermaid mermaid)
		{
			mermaid.RenderSvg(document, utf8Destination, options, cancellationToken);
			return;
		}

		ArgumentNullException.ThrowIfNull(utf8Destination);
		var svg = renderer.RenderSvg(document, options, cancellationToken);
		var bytes = utf8Destination.GetSpan(Encoding.UTF8.GetByteCount(svg));
		utf8Destination.Advance(Encoding.UTF8.GetBytes(svg, bytes));
	}
}
