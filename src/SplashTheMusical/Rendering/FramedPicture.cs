using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The frame of a diagram whose module draws none itself: the title, the subtitle, the notes, the sources and what was
/// left out that the document's annotations give, around the picture the module's layout gives.
/// </summary>
internal sealed class FramedPicture
{
	// The height CSS gives an svg element without one, which a layout that gives no height leaves it to.
	private const double DefaultHeight = 150;

	private readonly FrameLayout _frame;
	private readonly SvgViewBox _picture;
	private readonly string _clipId;
	private readonly double _moveX;
	private readonly double _moveY;

	/// <summary>Places <paramref name="frame"/> around the picture of <paramref name="layout"/>.</summary>
	public FramedPicture(DiagramFrame frame, DiagramLayout layout, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);

		// A layout without a view box, as an info diagram's, draws from the origin.
		var picture = layout.ViewBox ?? new SvgViewBox(0, 0, layout.Width, layout.Height ?? DefaultHeight);
		_picture = picture;
		_clipId = context.SvgId + "-framed-picture";
		_frame = FrameLayout.Of(frame, picture.Width, picture.Height, context);
		_moveX = FrameLayout.Round(_frame.PictureX - picture.X);
		_moveY = FrameLayout.Round(_frame.PictureY - picture.Y);
		Root = new DiagramLayout(_frame.Width, layout.Height is null ? null : _frame.Height)
		{
			ViewBox = new SvgViewBox(0, 0, _frame.Width, _frame.Height),
		};
	}

	/// <summary>The size of the root element.</summary>
	public DiagramLayout Root { get; }

	/// <summary>
	/// The frame of <paramref name="document"/>, or <c>null</c> when it has no word of the frame, when
	/// <paramref name="module"/> draws them itself, and in a look that keeps mermaid.js's drawing of every type.
	/// </summary>
	public static DiagramFrame? FrameOf(MermaidDocument document, IDiagramModule module, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		if (document.DiagramAnnotations.Count == 0 || context.Look.EnhancedTypes.Count == 0 || (module is DiagramModuleBase own && own.DrawsFrame(document, context)))
		{
			return null;
		}

		var frame = DiagramFrame.Of(document.DiagramAnnotations, null, [], [], []);
		return frame.HasWords ? frame : null;
	}

	/// <summary>
	/// Starts the group the module draws its picture in. What a picture draws past its own canvas is cut off, as the root
	/// of a diagram without a frame cuts it off, so it covers no text of the frame.
	/// </summary>
	public void StartPicture(SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("clipPath");
		svg.WriteAttribute(SvgName.Id, _clipId);
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, _picture.X);
		svg.WriteAttribute(SvgName.Y, _picture.Y);
		svg.WriteAttribute(SvgName.Width, _picture.Width);
		svg.WriteAttribute(SvgName.Height, _picture.Height);
		svg.EndElement();
		svg.EndElement();
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-framed-picture");
		svg.WriteAttribute(SvgName.Transform, $"translate({_moveX},{_moveY})");
		svg.WriteAttribute("clip-path", $"url(#{_clipId})");
	}

	/// <summary>Ends the group of <see cref="StartPicture"/> and writes the frame.</summary>
	public void EndPicture(SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.EndElement();
		_frame.Write(svg);
	}
}
