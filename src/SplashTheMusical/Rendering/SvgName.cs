using System.Collections.Frozen;
using System.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// An element or attribute name as <see cref="SvgWriter"/> writes it: its text, its UTF-8 and which of the lists of
/// <see cref="SvgValues"/> hold it, read once when the name is made. The names of <see cref="SvgValues.Elements"/>,
/// <see cref="SvgValues.Attributes"/> and the <c>data-*</c> and <c>aria-*</c> names the renderers write are made once,
/// and <see cref="Of"/> finds them, so a write looks a name up at most once.
/// </summary>
internal sealed class SvgName
{
	private static readonly FrozenDictionary<string, SvgName> Known = Build();

	// The names a renderer writes for each element, which it passes as these instead of looking each one up.
	public static readonly SvgName G = Known["g"];
	public static readonly SvgName TextElement = Known["text"];
	public static readonly SvgName Tspan = Known["tspan"];
	public static readonly SvgName Path = Known["path"];
	public static readonly SvgName Rect = Known["rect"];
	public static readonly SvgName Class = Known["class"];
	public static readonly SvgName Id = Known["id"];
	public static readonly SvgName Transform = Known["transform"];
	public static readonly SvgName X = Known["x"];
	public static readonly SvgName Y = Known["y"];
	public static readonly SvgName Width = Known["width"];
	public static readonly SvgName Height = Known["height"];
	public static readonly SvgName D = Known["d"];
	public static readonly SvgName Fill = Known["fill"];
	public static readonly SvgName Stroke = Known["stroke"];
	public static readonly SvgName TextAnchor = Known["text-anchor"];
	public static readonly SvgName FontSize = Known["font-size"];
	public static readonly SvgName DataId = Known["data-id"];
	public static readonly SvgName DataLook = Known["data-look"];

	// The names rough.js's elements and the writer's images write.
	internal static readonly SvgName StrokeWidth = Of("stroke-width");
	internal static readonly SvgName FillRule = Of("fill-rule");
	internal static readonly SvgName StrokeDashArray = Of("stroke-dasharray");
	internal static readonly SvgName StrokeDashOffset = Of("stroke-dashoffset");
	internal static readonly SvgName Image = Of("image");

	private SvgName(string text)
	{
		Text = text;
		Utf8 = Encoding.UTF8.GetBytes(text);
		IsWriterElement = SvgValues.WriterElements.Contains(text);
		IsWriterAttribute = SvgValues.WriterAttributes.Contains(text);
		IsDataOrAria = SvgValues.IsDataOrAriaName(text);
		IsAttributeOutputElement = SvgValues.AttributeOutputElements.Contains(text);
		IsAttributeOutputAttribute = SvgValues.AttributeOutputAttributes.Contains(text);
		IsFoldedElement = SvgValues.AttributeOutputFoldedElements.Contains(text);
		IsFoldedAttribute = SvgValues.AttributeOutputFoldedAttributes.Contains(text);
		Grammar = SvgValues.GrammarOf(text);
	}

	public string Text { get; }

	/// <summary>The name in UTF-8. Every name the writer writes is ASCII.</summary>
	public byte[] Utf8 { get; }

	/// <summary>Whether <see cref="SvgValues.WriterElements"/> holds the name.</summary>
	public bool IsWriterElement { get; }

	/// <summary>Whether <see cref="SvgValues.WriterAttributes"/> holds the name.</summary>
	public bool IsWriterAttribute { get; }

	/// <summary>Whether the name is a <c>data-*</c> or <c>aria-*</c> name the writer writes.</summary>
	public bool IsDataOrAria { get; }

	/// <summary>Whether <see cref="SvgValues.AttributeOutputElements"/> holds the name.</summary>
	public bool IsAttributeOutputElement { get; }

	/// <summary>Whether <see cref="SvgValues.AttributeOutputAttributes"/> holds the name.</summary>
	public bool IsAttributeOutputAttribute { get; }

	/// <summary>Whether <see cref="SvgValues.AttributeOutputFoldedElements"/> holds the name.</summary>
	public bool IsFoldedElement { get; }

	/// <summary>Whether <see cref="SvgValues.AttributeOutputFoldedAttributes"/> holds the name.</summary>
	public bool IsFoldedAttribute { get; }

	/// <summary>The grammar <see cref="SvgValues.IsAllowedValue(SvgValueGrammar, ReadOnlySpan{char})"/> holds the attribute's value to.</summary>
	public SvgValueGrammar Grammar { get; }

	/// <summary>The name of <paramref name="text"/>: the one made for it once, or a new one for a name no list holds.</summary>
	public static SvgName Of(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		return Known.TryGetValue(text, out var name) ? name : new SvgName(text);
	}

	public override string ToString() => Text;

	private static FrozenDictionary<string, SvgName> Build()
	{
		string[] dataAndAria =
		[
			"aria-describedby", "aria-hidden", "aria-labelledby", "aria-roledescription", "data-color-id", "data-edge", "data-et", "data-from", "data-id",
			"data-look", "data-participant", "data-point", "data-points", "data-step", "data-store", "data-to", "data-type", "data-venn-sets",
		];
		var names = new Dictionary<string, SvgName>(StringComparer.Ordinal);
		foreach (var text in SvgValues.Elements)
		{
			names.TryAdd(text, new SvgName(text));
		}

		foreach (var text in SvgValues.Attributes)
		{
			names.TryAdd(text, new SvgName(text));
		}

		foreach (var text in dataAndAria)
		{
			names.TryAdd(text, new SvgName(text));
		}

		return names.ToFrozenDictionary(StringComparer.Ordinal);
	}
}
