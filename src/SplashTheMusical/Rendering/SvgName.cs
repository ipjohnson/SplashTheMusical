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
			"aria-describedby", "aria-labelledby", "aria-roledescription", "data-color-id", "data-edge", "data-et", "data-from", "data-id",
			"data-look", "data-participant", "data-point", "data-points", "data-store", "data-to", "data-type",
		];
		var names = new Dictionary<string, SvgName>(StringComparer.Ordinal);
		foreach (var text in SvgValues.Elements.Concat(SvgValues.Attributes).Concat(dataAndAria))
		{
			names.TryAdd(text, new SvgName(text));
		}

		return names.ToFrozenDictionary(StringComparer.Ordinal);
	}
}
