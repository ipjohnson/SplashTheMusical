using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// Writes SVG as UTF-8 to a <see cref="PooledBufferWriter"/>, or in .NET to an <see cref="IBufferWriter{T}"/>. It
/// writes only the elements of <see cref="SvgValues.WriterElements"/> and the attributes of
/// <see cref="SvgValues.WriterAttributes"/>, <c>data-*</c> and <c>aria-*</c>, and escapes every text and attribute value,
/// so everything it writes passes <see cref="SvgSanitizer"/> unchanged. Its stylesheet comes only from typed rules, so a value from the diagram source or the config cannot add a
/// rule, leave the SVG's scope or load a resource. Numbers are written as JavaScript writes them, whatever the culture.
/// </summary>
/// <remarks>
/// <para>
/// The writer writes one <c>svg</c> document at a time. Once the root element ends it can start the next. Writing to a
/// buffer with room for the output allocates nothing, except for the diagram's own rules of a <c>style</c> element. A
/// name is looked up once per write, and a value of numbers written through <see cref="SvgValueHandler"/> or an
/// <see cref="ISvgValue"/> is formatted into the writer's own buffer.
/// </para>
/// <para>
/// In <see cref="SvgOutput.Attributes"/>, which <see cref="Mermaid"/> gives it, the writer writes no stylesheet. It
/// holds each start tag until its first child, its text or its end, matches the element against the rules
/// of the <c>style</c> element, and writes the styles as presentation attributes. It writes no <c>filter</c>
/// and refuses an element or attribute outside <see cref="SvgValues.AttributeOutputElements"/> and
/// <see cref="SvgValues.AttributeOutputAttributes"/>.
/// </para>
/// <para>
/// It writes no <c>marker</c> either. It keeps each marker's children as the cascade styles them, and after a
/// <c>path</c>, <c>line</c> or <c>polyline</c> with <c>marker-start</c> or <c>marker-end</c> writes a <c>g</c> of them
/// at that end, turned, scaled and clipped as a browser draws the marker. It refuses <c>marker-mid</c>, and a marker
/// that follows an element that names it.
/// </para>
/// <para>
/// It writes no <c>dominant-baseline</c>, <c>alignment-baseline</c> or <c>dy</c> on text. <see cref="TextPlacement"/>
/// moves each <c>text</c> and <c>tspan</c> to the <c>y</c> of its alphabetic baseline, with the metrics of the render's
/// <see cref="ITextMeasurer"/>, and gives each <c>text</c> the one family <see cref="SvgOutput.FontFamily"/> names.
/// </para>
/// </remarks>
public sealed class SvgWriter
{
	private static readonly SearchValues<char> TextEscapes = SearchValues.Create(Escapes("&<>\r"));

	private static readonly SearchValues<char> AttributeEscapes = SearchValues.Create(Escapes("&<>\"\t\n\r"));

	// What the writer writes to: the document, or in the attribute output the buffer AttributeOutput.Target names.
	private PooledBufferWriter _output;

	// The attribute output's state, RecordFragment's recording, or the copy to an IBufferWriter, which no writer has two
	// of, in one field so the writer of a render has no field more than it had.
	private OutputMode? _mode;
	private static SvgName Image => SvgName.Image;

	private SvgName[] _elements;
	private SvgName[] _attributes;

	// The characters of the value an SvgValueHandler writes.
	private char[] _value;
	private int _depth;
	private int _attributeCount;
	private bool _startTagOpen;
	private string? _rootId;
	private bool _styleWritten;

	// With LookOptions.CompactOutput, the held document, what may be left out of it and the render's output it goes to.
	private readonly CompactOutput? _compact;

	/// <summary>
	/// A writer that writes each document to <paramref name="output"/> when its root element ends. Only .NET has it,
	/// because InauguralSwim's targets have no <see cref="IBufferWriter{T}"/>.
	/// </summary>
	[DotNetOnly]
	public SvgWriter(IBufferWriter<byte> output)
		: this(new PooledBufferWriter(0), scratch: null)
	{
		ArgumentNullException.ThrowIfNull(output);
		var document = _output;
		_mode = new DocumentCopy(() =>
		{
			output.Write(document.WrittenSpan);
			document.Reset();
		});
	}

	private SvgWriter(PooledBufferWriter output, SvgScratch? scratch)
	{
		ArgumentNullException.ThrowIfNull(output);
		_output = output;
		_elements = scratch?.SvgElements ?? new SvgName[16];
		_attributes = scratch?.SvgAttributes ?? new SvgName[16];
		_value = scratch?.SvgValue ?? [];
	}

	/// <param name="measurer">The measurer of the render, whose metrics place text in the attribute output. The default measurer when null.</param>
	/// <param name="scratch">The scratch whose stacks the writer takes, or <c>null</c> for new ones.</param>
	/// <param name="compact">Whether the writer writes <see cref="Looks.LookOptions.CompactOutput"/>.</param>
	/// <param name="layers">In the attribute output, what records the places of the animated elements, or <c>null</c>.</param>
	internal SvgWriter(PooledBufferWriter output, SvgOutput svgOutput, ITextMeasurer? measurer = null, SvgScratch? scratch = null, bool compact = false, LayerRecording? layers = null)
		: this(output, scratch)
	{
		ArgumentNullException.ThrowIfNull(svgOutput);
		var document = output;
		if (compact)
		{
			_compact = scratch?.Compact ?? new CompactOutput();
			_compact.Begin();
			_compact.Output = output;
			_output = document = _compact.Held;
			if (scratch is not null)
			{
				scratch.Compact = _compact;
			}
		}

		if (svgOutput.PresentationAttributes)
		{
			var state = scratch?.Attributes ?? new AttributeOutput();
			state.Start(document, new TextPlacement(measurer ?? TextMeasurer.Default, svgOutput.FontFamily));
			state.Layers = layers;
			_mode = state;
			if (scratch is not null)
			{
				scratch.Attributes = state;
			}
		}
	}

	/// <summary>The buffer an <see cref="SvgValueHandler"/> writes a value in.</summary>
	internal char[] ValueChars => _value;

	/// <summary>The value buffer, grown to at least <paramref name="length"/> characters with what it holds kept.</summary>
	internal char[] ValueBuffer(int length)
	{
		if (_value.Length < length)
		{
			Array.Resize(ref _value, Math.Max(length, Math.Max(64, _value.Length * 2)));
		}

		return _value;
	}

	/// <summary>Whether every element the writer started has ended.</summary>
	public bool IsComplete => _depth == 0;

	/// <summary>Gives the stacks back to the scratch, grown as the document needed them. The writer writes nothing after.</summary>
	internal void GiveStacks(SvgScratch scratch)
	{
		scratch.SvgElements = _elements;
		scratch.SvgAttributes = _attributes;
		scratch.SvgValue = _value;
		_elements = [];
		_attributes = [];
		_value = [];
	}

	/// <summary>
	/// Renders the document <paramref name="write"/> writes through a new buffer and returns it as a string.
	/// </summary>
	/// <exception cref="InvalidOperationException"><paramref name="write"/> left an element open.</exception>
	internal static string Write<TState>(TState state, Action<SvgWriter, TState> write)
	{
		ArgumentNullException.ThrowIfNull(write);
		var buffer = new PooledBufferWriter();
		var writer = new SvgWriter(buffer, scratch: null);
		write(writer, state);
		if (!writer.IsComplete)
		{
			throw new InvalidOperationException("The document has an element that was not ended.");
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan);
	}

	/// <summary>
	/// Whether <see cref="WriteFragment"/> writes, which it does in the stylesheet output unless the output is compact,
	/// which writes each definition through the writer so it can leave out the ones nothing names.
	/// </summary>
	internal bool WritesFragments => _mode is not AttributeOutput && _compact is null;

	/// <summary>
	/// Whether the output plays animation: the stylesheet output does, and the attribute output, which flutter_svg draws
	/// without SMIL or CSS animation, draws the still state and leaves out what only an animation shows.
	/// </summary>
	internal bool WritesAnimation => _mode is not AttributeOutput;

	/// <summary>Whether <see cref="BeginLayer(string)"/> records layers, so a renderer needs its elements' animation ids.</summary>
	internal bool RecordsLayers => _mode is AttributeOutput { Layers: not null };

	/// <summary>
	/// Whether the output takes the attribute <paramref name="name"/>: each of the writer's attributes in the stylesheet
	/// output, and in the attribute output only those it writes or folds. An icon's content, which comes from an icon
	/// pack, leaves out the others, such as a <c>clip-rule</c> outside a <c>clipPath</c>, which draws nothing.
	/// </summary>
	internal bool TakesAttribute(string name)
	{
		var svgName = SvgName.Of(name);
		return svgName.IsDataOrAria
			|| (_mode is AttributeOutput ? svgName.IsAttributeOutputAttribute || svgName.IsFoldedAttribute : svgName.IsWriterAttribute);
	}

	/// <summary>
	/// Starts the elements of the element <paramref name="id"/> names, which an animation can play as one layer: the
	/// elements the renderer writes until <see cref="EndLayer"/>. It records them only in the layered attribute output
	/// of the animation of <see cref="Mermaid.Render(MermaidDocument, RenderOptions?, CancellationToken)"/>, and changes
	/// no output.
	/// </summary>
	internal void BeginLayer(string id)
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.Begin(id);
		}
	}

	/// <summary><see cref="BeginLayer(string)"/> of a sequence diagram's message <c>msg:&lt;n&gt;</c>, from 1.</summary>
	internal void BeginMessageLayer(int number) => BeginNumberedLayer("msg:", number);

	/// <summary>
	/// <see cref="BeginLayer(string)"/> of an element whose id is <paramref name="prefix"/> and a number, such as
	/// <c>note:2</c>, which it makes only when it records layers.
	/// </summary>
	internal void BeginNumberedLayer(string prefix, int number)
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.Begin(prefix + number.ToString(CultureInfo.InvariantCulture));
		}
	}

	/// <summary>Ends the elements <see cref="BeginLayer(string)"/> started.</summary>
	internal void EndLayer()
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.End();
		}
	}

	/// <summary>
	/// Starts the elements of a look's effect inside a layer, such as a shadow, which a painter does not redraw as the
	/// layer's shape. An effect <paramref name="apart"/> from the element's other shapes, in a run of its own, is also
	/// left out of the box a scale is about. It changes no output.
	/// </summary>
	internal void BeginEffect(bool apart)
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.BeginEffect(apart);
		}
	}

	/// <summary>Ends the elements <see cref="BeginEffect"/> started.</summary>
	internal void EndEffect(bool apart)
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.EndEffect(apart);
		}
	}

	/// <summary>
	/// Ends the markers of the layer's shape that a renderer writes as elements beside it, such as the signs at the ends of
	/// a line, so a travel along the shape is drawn over them. It changes no output.
	/// </summary>
	internal void EndMarkers()
	{
		if (_mode is AttributeOutput styles && styles.Layers is { } layers)
		{
			layers.EndMarkers();
		}
	}

	/// <summary>
	/// Records the elements <paramref name="write"/> writes inside a <c>g</c> of the root, with every attribute and text
	/// checked as the writer checks them. <paramref name="write"/> passes <see cref="CssSelector.SvgId"/> where the SVG's
	/// id goes, and <see cref="WriteFragment"/> writes the id there.
	/// </summary>
	/// <exception cref="InvalidOperationException"><paramref name="write"/> left an element open, or ended one it did not start.</exception>
	internal static ScopedMarkup RecordFragment<TState>(TState state, Action<SvgWriter, TState> write)
	{
		ArgumentNullException.ThrowIfNull(write);
		var buffer = new PooledBufferWriter(0);
		var recording = new FragmentRecording();
		var writer = new SvgWriter(buffer, scratch: null) { _mode = recording };
		writer.StartElement("svg");
		writer.StartElement("g");
		writer.CloseStartTag();
		var start = buffer.WrittenCount;
		var holes = recording.Holes = [];
		write(writer, state);
		writer.CloseStartTag();
		if (writer._depth != 2)
		{
			throw new InvalidOperationException("The fragment has an element that was not ended.");
		}

		var offsets = new int[holes.Count];
		for (var i = 0; i < holes.Count; i++)
		{
			offsets[i] = holes[i] - start;
		}

		return new ScopedMarkup(buffer.WrittenSpan[start..].ToArray(), offsets);
	}

	/// <summary>
	/// Writes the elements <see cref="RecordFragment"/> recorded, with the root's id at each of its holes, as children of
	/// the current element. Only the stylesheet output writes fragments.
	/// </summary>
	/// <exception cref="InvalidOperationException">The writer is in the attribute output, or no element is open.</exception>
	internal void WriteFragment(ScopedMarkup fragment, string svgId)
	{
		ArgumentNullException.ThrowIfNull(fragment);
		ArgumentNullException.ThrowIfNull(svgId);
		if (!WritesFragments || _depth == 0 || _elements[_depth - 1].Text is "title" or "desc")
		{
			throw new InvalidOperationException("A fragment is written as children of an element of the stylesheet output.");
		}

		CloseStartTag();
		WriteScoped(fragment, svgId, AttributeEscapes);
	}

	private void WriteScoped(ScopedMarkup markup, string svgId, SearchValues<char> escapes)
	{
		var text = markup.Text.AsSpan();
		var start = 0;
		if (_mode is not FragmentRecording { Holes: not null } && !svgId.AsSpan().ContainsAny(escapes) && Ascii.IsValid(svgId))
		{
			var length = text.Length + (markup.Holes.Length * svgId.Length);
			var destination = _output.GetSpan(length);
			var at = 0;
			foreach (var offset in markup.Holes)
			{
				text[start..offset].CopyTo(destination[at..]);
				at += offset - start;
				Ascii.FromUtf16(svgId, destination[at..], out _);
				at += svgId.Length;
				start = offset;
			}

			text[start..].CopyTo(destination[at..]);
			_output.Advance(length);
			return;
		}

		foreach (var offset in markup.Holes)
		{
			Write(text[start..offset]);
			WriteEscaped(svgId, escapes);
			start = offset;
		}

		Write(text[start..]);
	}

	/// <summary>
	/// Starts the element <paramref name="name"/>. The root is <c>svg</c>, and the writer gives it the SVG namespace.
	/// </summary>
	/// <exception cref="ArgumentException"><paramref name="name"/> is not in the allowlist, or the root is not <c>svg</c>.</exception>
	/// <exception cref="InvalidOperationException">The parent is a <c>title</c> or <c>desc</c>, which hold only text.</exception>
	public void StartElement(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		StartElement(SvgName.Of(name));
	}

	/// <inheritdoc cref="StartElement(string)"/>
	internal void StartElement(SvgName name)
	{
		if (!name.IsWriterElement)
		{
			throw new ArgumentException($"<{name}> is not an element SvgWriter writes.", nameof(name));
		}

		if (_depth == 0 && name.Text != "svg")
		{
			throw new ArgumentException($"The root element is <svg>, not <{name}>.", nameof(name));
		}

		if (_depth > 0 && _elements[_depth - 1].Text is "title" or "desc")
		{
			throw new InvalidOperationException($"<{_elements[_depth - 1]}> holds only text.");
		}

		if (_mode is AttributeOutput styles)
		{
			StartStyledElement(styles, name);
			return;
		}

		CloseStartTag();
		if (_compact is not null)
		{
			if (_depth == 0)
			{
				_compact.Begin();
			}

			_compact.Open(_depth, name.Text, tracked: true);
		}

		Write("<"u8);
		Write(name.Utf8);
		if (_depth == 0)
		{
			Write(" xmlns=\"http://www.w3.org/2000/svg\""u8);
			_rootId = null;
			_styleWritten = false;
		}

		if (_depth == _elements.Length)
		{
			Array.Resize(ref _elements, _depth * 2);
		}

		_elements[_depth++] = name;
		_startTagOpen = true;
		_attributeCount = 0;
	}

	/// <summary>Writes an attribute of the element just started.</summary>
	/// <exception cref="ArgumentException">
	/// <paramref name="name"/> is not in the allowlist or was already written, or <paramref name="value"/> does not fit
	/// the attribute's grammar, such as a <c>fill</c> that is not a colour or a reference to the same document.
	/// </exception>
	/// <exception cref="InvalidOperationException">The element's start tag is already closed.</exception>
	public void WriteAttribute(string name, string value)
	{
		ArgumentNullException.ThrowIfNull(name);
		WriteAttribute(SvgName.Of(name), value);
	}

	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	public void WriteAttribute(string name, ReadOnlySpan<char> value)
	{
		ArgumentNullException.ThrowIfNull(name);
		WriteAttribute(SvgName.Of(name), value);
	}

	/// <summary>Writes a number attribute as JavaScript's <c>String</c> writes the number.</summary>
	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	public void WriteAttribute(string name, double value)
	{
		ArgumentNullException.ThrowIfNull(name);
		WriteAttribute(SvgName.Of(name), value);
	}

	/// <summary>Writes an attribute whose value is an interpolated string, without making the string.</summary>
	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	internal void WriteAttribute(string name, [InterpolatedStringHandlerArgument("")] ref SvgValueHandler value)
	{
		ArgumentNullException.ThrowIfNull(name);
		WriteAttribute(SvgName.Of(name), value.Text);
	}

	/// <summary>Writes an attribute whose value the writer formats into its own buffer.</summary>
	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	internal void WriteAttribute<T>(string name, T value)
		where T : ISvgValue
	{
		ArgumentNullException.ThrowIfNull(name);
		WriteAttribute(SvgName.Of(name), value);
	}

	/// <inheritdoc cref="WriteAttribute{T}(string, T)"/>
	/// <param name="length">The characters to make room for before the first try.</param>
	/// <remarks>
	/// The attribute output formats the value after its document's characters, where the element keeps it, so a long
	/// value is not held twice.
	/// </remarks>
	internal void WriteAttribute<T>(SvgName name, T value, int length = 0)
		where T : ISvgValue
	{
		int written;
		if (_mode is AttributeOutput styles)
		{
			var room = styles.Elements.Room(Math.Max(length, 64));
			while (!value.TryFormat(room, out written))
			{
				room = styles.Elements.Room(room.Length + 64);
			}

			WriteAttribute(name, room[..written]);
			return;
		}

		ValueBuffer(length);
		while (!value.TryFormat(_value, out written))
		{
			ValueBuffer(_value.Length + 64);
		}

		WriteAttribute(name, _value.AsSpan(0, written));
	}

	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	internal void WriteAttribute(SvgName name, string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		if (WriteAttributeCore(name, value))
		{
			_rootId = value;
		}
	}

	/// <inheritdoc cref="WriteAttribute(string, string)"/>
	internal void WriteAttribute(SvgName name, ReadOnlySpan<char> value)
	{
		if (WriteAttributeCore(name, value))
		{
			_rootId = value.ToString();
		}
	}

	/// <inheritdoc cref="WriteAttribute(string, double)"/>
	internal void WriteAttribute(SvgName name, double value)
	{
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		WriteAttribute(name, (ReadOnlySpan<char>)text[..JsNumber.Format(value, text)]);
	}

	/// <inheritdoc cref="WriteAttribute(string, ref SvgValueHandler)"/>
	internal void WriteAttribute(SvgName name, [InterpolatedStringHandlerArgument("")] ref SvgValueHandler value) =>
		WriteAttribute(name, value.Text);

	/// <summary>
	/// Writes an empty <c>image</c> element with <paramref name="href"/> and <c>preserveAspectRatio="none"</c>, as
	/// mermaid's <c>imageSquare</c> draws it. It is the one element the writer gives an <c>href</c>, and the one it
	/// writes outside <see cref="SvgValues.WriterElements"/>.
	/// </summary>
	/// <exception cref="ArgumentException"><paramref name="href"/> is not <see cref="IsDrawableImage">drawable</see>.</exception>
	/// <exception cref="InvalidOperationException">No element is open.</exception>
	internal void WriteImage(string href, bool allowRemote, double width, double height, string transform)
	{
		ArgumentNullException.ThrowIfNull(href);
		ArgumentNullException.ThrowIfNull(transform);
		if (_depth == 0)
		{
			throw new InvalidOperationException("An image must be inside an element.");
		}

		if (!IsDrawableImage(href, allowRemote))
		{
			throw new ArgumentException("The image is not a data URI the sanitizer keeps, or an allowed remote URL.", nameof(href));
		}

		if (_mode is AttributeOutput styles)
		{
			WriteStyledImage(styles, href, width, height, transform);
			return;
		}

		CloseStartTag();
		_compact?.Open(_depth, "image", tracked: true);
		Write("<image href=\""u8);
		WriteEscaped(href, AttributeEscapes);
		Write("\""u8);
		if (_depth == _elements.Length)
		{
			Array.Resize(ref _elements, _depth * 2);
		}

		_elements[_depth++] = Image;
		_startTagOpen = true;
		_attributeCount = 0;
		WriteAttribute("width", width);
		WriteAttribute("height", height);
		WriteAttribute("preserveAspectRatio", "none");
		WriteAttribute("transform", transform);
		EndElement();
	}

	/// <summary>
	/// Whether <see cref="WriteImage"/> draws <paramref name="href"/>: a base64 PNG, or SVG that passes the sanitizer,
	/// as a <c>data:</c> URI, or, when <paramref name="allowRemote"/>, an absolute <c>http</c> or <c>https</c> URL.
	/// </summary>
	internal static bool IsDrawableImage(string href, bool allowRemote) =>
		SvgValues.DecodeImageDataUri(href, svg => !SvgSanitizer.Sanitize(svg).HasViolations) is not null
		|| (allowRemote && IsRemoteImage(href));

	/// <summary>
	/// An absolute <c>http</c> or <c>https</c> URL with a host, without white space or control characters. It is checked
	/// by hand, because <see cref="Uri"/> would add System.Private.Uri to the native AOT <c>stm</c>.
	/// </summary>
	internal static bool IsRemoteImage(string href)
	{
		if (href.Length > 2048 || href.AsSpan().ContainsAny(" \t\r\n\"'<>\\`{}|^") || HasControl(href))
		{
			return false;
		}

		var rest = href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? href.AsSpan(7)
			: href.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ? href.AsSpan(8)
			: [];
		var end = rest.IndexOfAny("/?#");
		var authority = end < 0 ? rest : rest[..end];
		var at = authority.LastIndexOf('@');
		var hostAndPort = authority[(at + 1)..];
		var close = hostAndPort.IndexOf(']');
		var colon = !hostAndPort.StartsWith('[') ? hostAndPort.LastIndexOf(':')
			: close >= 0 && close + 1 < hostAndPort.Length && hostAndPort[close + 1] == ':' ? close + 1
			: -1;
		var host = colon < 0 ? hostAndPort : hostAndPort[..colon];
		var port = colon < 0 ? [] : hostAndPort[(colon + 1)..];
		return host.Length > 0 && !host.ContainsAny("@%") && (host[0] == '[' ? host[^1] == ']' : !host.ContainsAny("[]:"))
			&& port.Length <= 5 && !port.ContainsAnyExcept("0123456789");
	}

	private static bool HasControl(string text)
	{
		foreach (var c in text)
		{
			if (char.IsControl(c))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Writes text inside the current element.</summary>
	/// <exception cref="InvalidOperationException">No element is open.</exception>
	public void WriteText(ReadOnlySpan<char> text)
	{
		if (_depth == 0)
		{
			throw new InvalidOperationException("Text must be inside an element.");
		}

		if (_mode is AttributeOutput styles)
		{
			if (_depth == 1)
			{
				ReleaseRoot(styles);
			}

			styles.HoldsText = !text.IsEmpty;
			CloseStartTag();
			styles.HoldsText = false;
			if (styles.SkipDepth < 0)
			{
				KeepText(text);
				WriteEscaped(text, TextEscapes);
			}

			return;
		}

		CloseStartTag();
		KeepText(text);
		WriteEscaped(text, TextEscapes);
	}

	private void KeepText(ReadOnlySpan<char> text)
	{
		if (_compact is not null && !text.IsEmpty)
		{
			_compact.Keep(_depth - 1);
		}
	}

	/// <summary>Ends the current element, as an empty-element tag when it has no content.</summary>
	/// <exception cref="InvalidOperationException">No element is open.</exception>
	public void EndElement()
	{
		if (_depth == 0)
		{
			throw new InvalidOperationException("No element is open.");
		}

		if (_mode is AttributeOutput styles)
		{
			EndStyledElement(styles);
			return;
		}

		var name = _elements[--_depth];
		if (_startTagOpen)
		{
			Write("/>"u8);
			_startTagOpen = false;
		}
		else
		{
			Write("</"u8);
			Write(name.Utf8);
			Write(">"u8);
		}

		ElementClosed();
	}

	// The element at _depth has ended. At the root's end the held document goes to the render's output, and a writer of
	// an IBufferWriter copies the document to it.
	private void ElementClosed()
	{
		if (_compact is not null)
		{
			_compact.Close(_depth);
			if (_depth == 0)
			{
				_compact.Finish();
			}
		}

		if (_depth == 0 && _mode is DocumentCopy document)
		{
			document.Copy();
		}
	}

	/// <summary>
	/// A <c>style</c> element with <paramref name="rules"/>, scoped to the root's id as <see cref="StyleText"/> writes them.
	/// It is a child of the root, and a document has at most one.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// The current element is not the root, the root has no id, or the document already has a stylesheet.
	/// </exception>
	/// <exception cref="ArgumentException">The root's id is not a CSS identifier.</exception>
	internal void WriteStyle(IEnumerable<CssRule> rules)
	{
		ArgumentNullException.ThrowIfNull(rules);
		CheckStyle();
		if (_mode is AttributeOutput styles)
		{
			EndAttributeStyle(styles, [], rules);
			return;
		}

		var text = StyleText(_rootId!, rules);
		CloseStartTag();
		Write("<style>"u8);
		WriteEscaped(text, TextEscapes);
		Write("</style>"u8);
		_styleWritten = true;
	}

	/// <summary>
	/// A <c>style</c> element with the rules <paramref name="styles"/> holds for every diagram of its type and config,
	/// then <paramref name="own"/>, the diagram's own rules. It is what <see cref="WriteStyle(IEnumerable{CssRule})"/>
	/// writes for the two lists, from the text and the compiled selectors the styles keep.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// The current element is not the root, the root has no id, or the document already has a stylesheet.
	/// </exception>
	/// <exception cref="ArgumentException">The root's id is not a CSS identifier.</exception>
	internal void WriteStyle(MermaidStyles styles, IReadOnlyList<CssRule> own)
	{
		ArgumentNullException.ThrowIfNull(styles);
		ArgumentNullException.ThrowIfNull(own);
		CheckStyle();
		if (_mode is AttributeOutput attributes)
		{
			EndAttributeStyle(attributes, styles.CompiledRules, own);
			return;
		}

		var id = _rootId!;
		if (!CssText.IsIdentifier(id))
		{
			throw new ArgumentException($"'{id}' is not a CSS identifier.", nameof(styles));
		}

		var sheet = styles.Stylesheet;
		CloseStartTag();
		Write("<style>"u8);
		foreach (var part in sheet.Parts)
		{
			WriteScoped(part, id, TextEscapes);
		}

		if (own.Count > 0)
		{
			WriteEscaped(StyleText(id, own), TextEscapes);
		}

		Write("</style>"u8);
		_styleWritten = true;
	}

	// The style element is in the stylesheet output's document, so it is a sibling for the selectors.
	private void EndAttributeStyle(AttributeOutput styles, AttributeStyles.CompiledRules[] shared, IEnumerable<CssRule> own)
	{
		if (!CssText.IsIdentifier(_rootId))
		{
			throw new ArgumentException($"'{_rootId}' is not a CSS identifier.", "rules");
		}

		styles.Styles.SetRules(_rootId!, shared, own);
		styles.Elements.Element("style", styles.Nodes[0]).End();
		_styleWritten = true;
		ReleaseRoot(styles);
		CloseStartTag();
	}

	private void CheckStyle()
	{
		if (_depth != 1)
		{
			throw new InvalidOperationException("The style element is a child of the root.");
		}

		if (_rootId is null)
		{
			throw new InvalidOperationException("The root has no id to scope the stylesheet with.");
		}

		if (_styleWritten)
		{
			throw new InvalidOperationException("The document already has a style element.");
		}
	}

	/// <summary>
	/// The text of the <c>style</c> element <see cref="WriteStyle(IEnumerable{CssRule})"/> writes, before XML escaping: <paramref name="rules"/>
	/// as stylis writes them in mermaid's <c>compileCSS</c>, each selector after <c>#<paramref name="svgId"/></c>, with no
	/// whitespace a browser does not need. A style rule left with no declarations is not written.
	/// </summary>
	/// <exception cref="ArgumentException"><paramref name="svgId"/> is not a CSS identifier.</exception>
	internal static string StyleText(string svgId, IEnumerable<CssRule> rules)
	{
		ArgumentNullException.ThrowIfNull(svgId);
		ArgumentNullException.ThrowIfNull(rules);
		if (!CssText.IsIdentifier(svgId))
		{
			throw new ArgumentException($"'{svgId}' is not a CSS identifier.", nameof(svgId));
		}

		var css = new StringBuilder();
		AppendStyle(css, svgId, rules, null);
		return css.ToString();
	}

	/// <summary>
	/// The <c>style</c> element's text of <paramref name="rules"/> as <see cref="WriteStyle(IEnumerable{CssRule})"/>
	/// writes it, escaped and encoded, with the SVG's id left out. <see cref="WriteStyle(MermaidStyles, IReadOnlyList{CssRule})"/>
	/// writes it for any id.
	/// </summary>
	internal static ScopedMarkup ScopeStyle(IEnumerable<CssRule> rules)
	{
		ArgumentNullException.ThrowIfNull(rules);
		var css = new StringBuilder();
		var holes = new List<int>();
		AppendStyle(css, string.Empty, rules, holes);
		var text = css.ToString();
		var buffer = new PooledBufferWriter(text.Length + 16);
		var writer = new SvgWriter(buffer, scratch: null);
		var offsets = new int[holes.Count];
		var from = 0;
		for (var i = 0; i < holes.Count; i++)
		{
			writer.WriteEscaped(text.AsSpan(from, holes[i] - from), TextEscapes);
			offsets[i] = buffer.WrittenCount;
			from = holes[i];
		}

		writer.WriteEscaped(text.AsSpan(from), TextEscapes);
		return new ScopedMarkup(buffer.WrittenSpan.ToArray(), offsets);
	}

	private static bool HasDeclarations(IReadOnlyList<CssStyleRule> rules)
	{
		foreach (var rule in rules)
		{
			if (rule.Declarations.Count > 0)
			{
				return true;
			}
		}

		return false;
	}

	// With holes, the id is left out and its place recorded.
	private static void AppendStyle(StringBuilder css, string svgId, IEnumerable<CssRule> rules, List<int>? holes)
	{
		foreach (var rule in rules)
		{
			switch (rule)
			{
				case CssStyleRule style when style.Declarations.Count > 0:
					AppendStyleRule(css, svgId, style, holes);
					break;
				case CssMediaRule media when HasDeclarations(media.Rules):
					css.Append(media.Prelude).Append('{');
					foreach (var style in media.Rules)
					{
						if (style.Declarations.Count > 0)
						{
							AppendStyleRule(css, svgId, style, holes);
						}
					}

					css.Append('}');
					break;
				case CssKeyframesRule keyframes:
					css.Append("@keyframes ").Append(keyframes.Name).Append('{');
					foreach (var (frame, declarations) in keyframes.Frames)
					{
						css.Append(frame);
						AppendBlock(css, svgId, declarations, holes);
					}

					css.Append('}');
					break;
			}
		}
	}

	private static void AppendStyleRule(StringBuilder css, string svgId, CssStyleRule style, List<int>? holes)
	{
		for (var i = 0; i < style.Selectors.Count; i++)
		{
			css.Append(i == 0 ? "#" : ",#");
			AppendId(css, svgId, holes);
			if (!style.Selectors[i].IsRoot)
			{
				css.Append(' ');
				var text = style.Selectors[i].Text.AsSpan();
				for (var at = text.IndexOf(CssSelector.SvgId[0]); at >= 0; at = text.IndexOf(CssSelector.SvgId[0]))
				{
					css.Append(text[..at]);
					AppendId(css, svgId, holes);
					text = text[(at + 1)..];
				}

				css.Append(text);
			}
		}

		AppendBlock(css, svgId, style.Declarations, holes);
	}

	private static void AppendId(StringBuilder css, string svgId, List<int>? holes)
	{
		if (holes is null)
		{
			css.Append(svgId);
		}
		else
		{
			holes.Add(css.Length);
		}
	}

	private static void AppendBlock(StringBuilder css, string svgId, IReadOnlyList<CssDeclaration> declarations, List<int>? holes)
	{
		css.Append('{');
		foreach (var declaration in declarations)
		{
			css.Append(declaration.Property).Append(':').Append(declaration.Value);
			if (declaration.ReferenceSuffix is not null)
			{
				css.Append("url(#");
				AppendId(css, svgId, holes);
				css.Append(declaration.ReferenceSuffix).Append(')').Append(declaration.After);
			}

			css.Append(declaration.Important ? "!important;" : ";");
		}

		css.Append('}');
	}

	// Whether the attribute is the root's id, which WriteStyle scopes the stylesheet with.
	private bool WriteAttributeCore(SvgName name, ReadOnlySpan<char> value)
	{
		ArgumentNullException.ThrowIfNull(name);
		if (!_startTagOpen)
		{
			throw new InvalidOperationException($"The attribute '{name}' does not follow a start tag.");
		}

		if (!name.IsWriterAttribute && !name.IsDataOrAria)
		{
			throw new ArgumentException($"'{name}' is not an attribute SvgWriter writes.", nameof(name));
		}

		for (var i = 0; i < _attributeCount; i++)
		{
			if (ReferenceEquals(_attributes[i], name) || string.Equals(_attributes[i].Text, name.Text, StringComparison.Ordinal))
			{
				throw new ArgumentException($"<{_elements[_depth - 1]}> already has the attribute '{name}'.", nameof(name));
			}
		}

		if (!SvgValues.IsAllowedValue(name.Grammar, value))
		{
			throw new ArgumentException($"The value of '{name}' is not one SvgWriter writes.", nameof(value));
		}

		if (_attributeCount == _attributes.Length)
		{
			Array.Resize(ref _attributes, _attributeCount * 2);
		}

		_attributes[_attributeCount++] = name;
		if (_compact is not null && ReferenceEquals(name, SvgName.Id))
		{
			_compact.SetId(_depth - 1, value);
		}

		if (_mode is AttributeOutput styles)
		{
			if (name.Text == "marker-mid")
			{
				throw new ArgumentException("The attribute output does not draw marker-mid.", nameof(name));
			}

			if (styles.SkipDepth < 0 && !name.IsAttributeOutputAttribute && !name.IsDataOrAria && !name.IsFoldedAttribute)
			{
				throw new ArgumentException($"'{name}' is not an attribute of the attribute output.", nameof(name));
			}

			styles.Nodes[_depth - 1].Add(name.Text, value);
			return _depth == 1 && name.Text == "id";
		}

		Write(" "u8);
		Write(name.Utf8);
		Write("=\""u8);
		WriteEscaped(_compact is null ? value : _compact.Value(name.Text, value), AttributeEscapes);
		Write("\""u8);
		return _depth == 1 && name.Text == "id";
	}

	private void CloseStartTag()
	{
		if (_startTagOpen)
		{
			_startTagOpen = false;
			if (_mode is AttributeOutput styles)
			{
				WriteStyledStartTag(styles, _depth - 1, selfClosing: false);
			}
			else
			{
				Write(">"u8);
			}
		}
	}

	private void StartStyledElement(AttributeOutput styles, SvgName svgName)
	{
		var name = svgName.Text;
		if (_depth == 0)
		{
			_rootId = null;
			_styleWritten = false;
			styles.SkipDepth = -1;
			styles.ClipCount = 0;
			styles.Styles.Reset();
			styles.ClearMarkers();
			styles.Unresolved.Clear();
			styles.Elements.Clear();
		}

		// The root's start tag waits through title and desc for the rules, because the root rule styles the root.
		if (_depth == 1 && !_styleWritten && name is "title" or "desc")
		{
			if (_startTagOpen)
			{
				_startTagOpen = false;
				styles.RootWaiting = true;
				Retarget(styles, styles.Waiting ??= new PooledBufferWriter(0));
			}
		}
		else
		{
			ReleaseRoot(styles);
			CloseStartTag();
			styles.Layers?.ElementStarts(_depth, ReferenceEquals(styles.Target, styles.Document));
		}

		if (styles.SkipDepth < 0 && name == "filter")
		{
			styles.SkipDepth = _depth;
		}
		else if (styles.SkipDepth < 0 && name == "marker" && styles.RecordingDepth >= 0)
		{
			throw new InvalidOperationException("The attribute output does not draw a marker inside a marker.");
		}
		else if (styles.SkipDepth < 0 && !svgName.IsAttributeOutputElement && !svgName.IsFoldedElement)
		{
			throw new ArgumentException($"<{name}> is not an element of the attribute output.", nameof(name));
		}

		if (_compact is not null)
		{
			if (_depth == 0)
			{
				_compact.Begin();
			}

			// A marker, a filter and what they hold are not written, and a title or desc waits with the root's start tag.
			var tracked = styles.SkipDepth < 0 && styles.RecordingDepth < 0 && name != "marker" && ReferenceEquals(styles.Target, _compact.Held);
			_compact.Open(_depth, name, tracked);
		}

		if (_depth == _elements.Length)
		{
			Array.Resize(ref _elements, _depth * 2);
		}

		if (_depth == styles.Nodes.Length)
		{
			Array.Resize(ref styles.Nodes, _depth * 2);
			Array.Resize(ref styles.OutputNames, _depth * 2);
			Array.Resize(ref styles.Uses, _depth * 2);
			Array.Resize(ref styles.Matrices, _depth * 2);
			Array.Resize(ref styles.Isolates, _depth * 2);
		}

		styles.Nodes[_depth] = styles.Elements.Element(name, _depth == 0 ? null : styles.Nodes[_depth - 1]);
		styles.Uses[_depth] = null;
		styles.Isolates[_depth] = false;

		// An element's matrix is its parent's until its start tag is written, which for the root waits through title and
		// desc, so a child never reads one that is not set.
		styles.Matrices[_depth] = _depth == 0 ? Affine.Identity : styles.Matrices[_depth - 1];
		_elements[_depth++] = svgName;
		_startTagOpen = true;
		_attributeCount = 0;
	}

	private void EndStyledElement(AttributeOutput styles)
	{
		if (_depth == 1)
		{
			ReleaseRoot(styles);
		}

		var depth = _depth - 1;
		if (_startTagOpen)
		{
			_startTagOpen = false;
			WriteStyledStartTag(styles, depth, selfClosing: true);
		}
		else if (styles.SkipDepth < 0 && styles.RecordingDepth != depth && styles.OutputNames[depth].Length > 0)
		{
			if (styles.Isolates[depth] && styles.TextPending)
			{
				Write(styles.OutputNames[depth] == "text" ? "<tspan x=\"0\"></tspan>"u8 : "<text></text>"u8);
				styles.TextPending = false;
			}

			Write("</"u8);
			WriteAscii(styles.OutputNames[depth]);
			Write(">"u8);
		}

		if (styles.RecordingDepth == depth)
		{
			Retarget(styles, styles.RecordingTarget!);
			styles.RecordingTarget = null;
			styles.RecordingDepth = -1;
		}
		else if (styles.Uses[depth] is { } use)
		{
			styles.Uses[depth] = null;
			WriteMarkerShapes(styles, use, atStart: true);
			WriteMarkerShapes(styles, use, atStart: false);
		}

		styles.Layers?.ElementEnded(depth);
		styles.Nodes[depth].End();
		if (depth == 0)
		{
			styles.Elements.Free(styles.Nodes[0]);
		}

		_depth = depth;
		if (styles.SkipDepth == depth)
		{
			styles.SkipDepth = -1;
		}

		if (styles.DefinitionsDepth == depth)
		{
			styles.DefinitionsDepth = -1;
		}

		ElementClosed();
	}

	// Matches the element at depth against the rules and writes its start tag with the attributes the cascade gives. An
	// element inside a skipped filter is matched by nothing and written as nothing, but stays a sibling for selectors.
	private void WriteStyledStartTag(AttributeOutput styles, int depth, bool selfClosing)
	{
		var node = styles.Nodes[depth];
		node.Complete();
		if (styles.SkipDepth >= 0)
		{
			return;
		}

		// The values the cascade adds follow the element's own, and are dropped once the tag is written.
		var mark = styles.Elements.Length;
		var resolved = styles.Resolved;
		resolved.Clear();
		var name = styles.Styles.Resolve(node, resolved, out var clip);
		styles.OutputNames[depth] = name;
		DrawPendingText(styles, node, depth, name, selfClosing);
		if (styles.Layers is { } layers)
		{
			var toDocument = ReferenceEquals(styles.Target, styles.Document);
			if (toDocument)
			{
				layers.TagStarts(depth);
			}

			WriteResolvedStartTag(styles, node, depth, name, clip, selfClosing);
			layers.TagWritten(depth, name, resolved, node.Style, toDocument);
		}
		else
		{
			WriteResolvedStartTag(styles, node, depth, name, clip, selfClosing);
		}

		styles.Elements.Truncate(mark);
	}

	// vector_graphics draws a text when the next text starts, under the clip and the layer in force then, so over the
	// shapes written between. A text still to be drawn is drawn by an empty text, which a browser draws as nothing, before
	// a drawn shape, before an element that clips or makes a layer, and inside that element before it ends.
	private void DrawPendingText(AttributeOutput styles, CssElement node, int depth, string name, bool selfClosing)
	{
		if (styles.DefinitionsDepth >= 0 || styles.RecordingDepth >= 0)
		{
			return;
		}

		if (name is "defs" or "clipPath" or "mask" or "linearGradient" or "radialGradient")
		{
			styles.DefinitionsDepth = depth;
			return;
		}

		var isolates = node.HasAttribute("clip-path") || (depth > 0 && node.Name == "svg")
			|| (!selfClosing && name is "g" or "svg" && DrawnInLayer(styles.Resolved));
		styles.Isolates[depth] = isolates;
		var draws = name is "rect" or "circle" or "ellipse" or "line" or "polyline" or "polygon" or "path"
			&& node.Style is not { WrittenFill: "none", WrittenStroke: "none" };
		if (styles.TextPending && (isolates || draws))
		{
			Write("<text></text>"u8);
			styles.TextPending = false;
		}
	}

	// vector_graphics draws a group in a layer when its fill-opacity times its opacity, or its opacity where it has no
	// fill-opacity, is above 0 and below 1. The attribute output writes no colour with an alpha and no mix-blend-mode.
	private static bool DrawnInLayer(ResolvedAttributes resolved)
	{
		var opacity = Opacity(resolved, "opacity");
		var layer = Opacity(resolved, "fill-opacity") is { } fill ? fill * (opacity ?? 1) : opacity;
		return layer is > 0 and < 1;

		static double? Opacity(ResolvedAttributes resolved, string name) =>
			resolved.TryGet(name, out var text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value)
				? Math.Clamp(value, 0, 1)
				: null;
	}

	private void WriteResolvedStartTag(AttributeOutput styles, CssElement node, int depth, string name, ViewportClip? clip, bool selfClosing)
	{
		var resolved = styles.Resolved;

		// Every element sets its matrix before any return, because a marker's children read it.
		var own = resolved.TryGet("transform", out var transform) && Affine.Parse(transform) is { } parsed ? parsed : Affine.Identity;
		styles.Matrices[depth] = depth > 0 ? styles.Matrices[depth - 1].Then(own)
			: resolved.ViewBox() is { } viewBox ? Affine.Translate(-viewBox.X, -viewBox.Y) : Affine.Identity;
		if (name == "marker")
		{
			// The marker's children are written to the marker, and drawn where a path names it. The marker keeps its
			// style for the render.
			var marker = styles.ReadMarker(node);
			if (node.OwnsStyle)
			{
				styles.MarkerStyles.Add(node.Style!);
				node.OwnsStyle = false;
			}
			if (styles.Unresolved.Contains(marker.Id))
			{
				throw new InvalidOperationException($"The marker '{marker.Id}' follows an element that names it, so the attribute output cannot draw it there.");
			}

			styles.Markers.TryAdd(marker.Id, marker);
			styles.RecordingDepth = depth;
			styles.RecordingTarget = styles.Target;
			Retarget(styles, marker.Content);
			return;
		}

		styles.Uses[depth] = ReadMarkerUse(styles, node, resolved);
		if (depth == 0)
		{
			// A player paints in viewBox units over the base and the layers, which lands on the lines only at scale 1.
			resolved.SizeToViewBox();
		}

		if (depth == 0 && !node.HasAttribute("viewBox") && (node.HasAttribute("width") || node.HasAttribute("height")))
		{
			// flutter_svg cannot size a root with a width and no height, as the info diagram writes it, and no viewBox,
			// so the missing one gets the size CSS gives a replaced element, as Chromium draws it: 300 by 150.
			if (!node.HasAttribute("width"))
			{
				resolved.Add("width", "300");
			}

			if (!node.HasAttribute("height"))
			{
				resolved.Add("height", "150");
			}
		}

		if (name is "text" or "tspan")
		{
			// An inner tspan is written as its text, which continues its parent's run.
			var inner = name == "tspan" && depth > 0 && styles.OutputNames[depth - 1] is "tspan" or "";
			styles.Text.Place(node, resolved, styles.HoldsText, inner ? Affine.Identity : styles.Matrices[depth]);
			if (inner)
			{
				// flutter_svg applies the transforms twice to a tspan inside a tspan, so one that draws nothing of its own is
				// written as its text alone.
				for (var i = 0; i < resolved.Count; i++)
				{
					var attribute = resolved.Name(i);
					if (attribute is not ("class" or "id") && !SvgValues.IsDataOrAriaName(attribute))
					{
						throw new InvalidOperationException($"The attribute output cannot draw a tspan with '{attribute}' inside a tspan.");
					}
				}

				styles.OutputNames[depth] = "";
				return;
			}
		}

		if (clip is { } box)
		{
			// A nested svg clips its content to its viewport, and the g written in its place does that with a clipPath.
			var id = string.Create(CultureInfo.InvariantCulture, $"{_rootId}-viewport-{++styles.ClipCount}");
			Write("<clipPath"u8);
			WriteRawAttribute("id", id);
			Write("><rect"u8);
			WriteRawNumber("x", box.X);
			WriteRawNumber("y", box.Y);
			WriteRawNumber("width", box.Width);
			WriteRawNumber("height", box.Height);
			Write("/></clipPath>"u8);
			resolved.Add("clip-path", "url(#" + id + ")");
		}

		Write("<"u8);
		WriteAscii(name);
		if (depth == 0)
		{
			Write(" xmlns=\"http://www.w3.org/2000/svg\""u8);
		}

		for (var i = 0; i < resolved.Count; i++)
		{
			var attribute = resolved.Name(i);
			var value = resolved.Value(i);

			// The cascade writes only the attribute output's names and values of the allowlists' grammars. This holds it to them.
			if (!SvgValues.AttributeOutputAttributes.Contains(attribute) && !SvgValues.IsDataOrAriaName(attribute))
			{
				throw new InvalidOperationException($"The attribute output would write '{attribute}', which flutter_svg does not draw.");
			}

			if (!SvgValues.IsAllowedValue(attribute, value))
			{
				throw new InvalidOperationException($"The attribute output gave '{attribute}' a value SvgWriter does not write.");
			}

			WriteRawAttribute(attribute, value, root: depth == 0);
		}

		Write(selfClosing ? "/>"u8 : ">"u8);
		styles.TextPending |= name == "text";
	}

	// The ends of a path, line or polyline with marker-start or marker-end, whose markers are drawn after it ends.
	private static MarkerUse? ReadMarkerUse(AttributeOutput styles, CssElement node, ResolvedAttributes resolved)
	{
		var start = MarkerId(styles, node, "marker-start");
		var end = MarkerId(styles, node, "marker-end");
		if (start is null && end is null)
		{
			return null;
		}

		MarkerEnds? ends = node.Name switch
		{
			"path" => node.TryAttribute("d", out var d) ? MarkerEnds.Path(d) : null,
			"line" => MarkerEnds.Line(Coordinate(node, "x1"), Coordinate(node, "y1"), Coordinate(node, "x2"), Coordinate(node, "y2")),
			"polyline" => node.TryAttribute("points", out var points) ? MarkerEnds.Polyline(points) : null,
			_ => throw new InvalidOperationException($"The attribute output draws the markers of a path, line or polyline, not of <{node.Name}>."),
		};
		string? opacity = null;
		for (var i = 0; i < resolved.Count; i++)
		{
			var attribute = resolved.Name(i);
			if (attribute == "display" && resolved.Value(i).SequenceEqual("none"))
			{
				return null;
			}

			if (attribute == "opacity")
			{
				opacity = resolved.Value(i).ToString();
			}
		}

		foreach (var id in (ReadOnlySpan<string?>)[start, end])
		{
			if (id is not null && !styles.Markers.ContainsKey(id))
			{
				styles.Unresolved.Add(id);
			}
		}

		var width = node.Style!.WrittenStrokeWidth ?? "1";
		if (!double.TryParse(width, NumberStyles.Float, CultureInfo.InvariantCulture, out var strokeWidth))
		{
			throw new InvalidOperationException($"The attribute output cannot scale a marker by the stroke-width '{width}'.");
		}

		return ends is { } found
			? new MarkerUse(start, end, found, strokeWidth, node.AttributeText("transform"), opacity, node.Parent!.Style!)
			: null;

		// The id a marker attribute names, as the recorded marker's own string where there is one.
		static string? MarkerId(AttributeOutput styles, CssElement node, string name)
		{
			if (!node.TryAttribute(name, out var reference) || !reference.StartsWith("url(#", StringComparison.Ordinal) || !reference.EndsWith(')'))
			{
				return null;
			}

			var id = reference[5..^1];
			return styles.Markers.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(id, out var actual, out _) ? actual : id.ToString();
		}

		static double Coordinate(CssElement node, string name) =>
			node.TryAttribute(name, out var text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value) ? value : 0;
	}

	// Draws the marker an end names as a g of its shapes, clipped to its viewport as a browser clips a marker. A marker
	// that no recorded marker has draws nothing.
	private void WriteMarkerShapes(AttributeOutput styles, MarkerUse use, bool atStart)
	{
		if ((atStart ? use.Start : use.End) is not { } id || !styles.Markers.TryGetValue(id, out var marker) || marker.Content.WrittenCount == 0)
		{
			return;
		}

		var values = styles.Elements;
		var mark = values.Length;
		if (!marker.AppendTransform(values, use.Ends, atStart, use.StrokeWidth, use.Transform))
		{
			return;
		}

		var transform = (mark, values.Length - mark);
		var clipStart = values.Append("url(#");
		values.Append(_rootId);
		values.Append("-marker-clip-");
		Span<char> count = stackalloc char[11];
		var shared = 0;
		var written = _compact is not null && _compact.MarkerClips.TryGetValue(id, out shared);
		var number = written ? shared : ++styles.ClipCount;
		_compact?.MarkerClips.TryAdd(id, number);
		number.TryFormat(count, out var digits, default, CultureInfo.InvariantCulture);
		values.Append(count[..digits]);
		values.Append(")");
		var clip = (clipStart, values.Length - clipStart);
		if (!written)
		{
			Write("<clipPath"u8);
			WriteRawAttribute("id", values.Span(clipStart + "url(#".Length, clip.Item2 - "url(#)".Length));
			Write("><rect"u8);
			WriteRawNumber("x", marker.Clip.X);
			WriteRawNumber("y", marker.Clip.Y);
			WriteRawNumber("width", marker.Clip.Width);
			WriteRawNumber("height", marker.Clip.Height);
			Write("/></clipPath>"u8);
		}

		Write("<g"u8);
		var attributes = styles.Resolved;
		attributes.Clear();
		attributes.Add("transform", transform);
		attributes.Add("clip-path", clip);
		if (use.Opacity is { } opacity)
		{
			attributes.Add("opacity", opacity);
		}

		AttributeStyles.Restore(marker.Style, use.Context, attributes);
		for (var i = 0; i < attributes.Count; i++)
		{
			var attribute = attributes.Name(i);
			var value = attributes.Value(i);
			if (!SvgValues.IsAllowedValue(attribute, value))
			{
				throw new InvalidOperationException($"The attribute output gave '{attribute}' a value SvgWriter does not write.");
			}

			WriteRawAttribute(attribute, value);
		}

		Write(">"u8);
		Write(marker.Content.WrittenSpan);
		Write("</g>"u8);
		values.Truncate(mark);
	}

	private void WriteRawNumber(string name, double value)
	{
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		WriteRawAttribute(name, text[..JsNumber.Format(value, text)]);
	}

	// Writes the root's start tag, then the title and desc written while it waited.
	private void ReleaseRoot(AttributeOutput styles)
	{
		if (!styles.RootWaiting)
		{
			return;
		}

		styles.RootWaiting = false;
		Retarget(styles, styles.Document);
		WriteStyledStartTag(styles, 0, selfClosing: false);
		styles.Document.Write(styles.Waiting!.WrittenSpan);
		styles.Waiting.Reset();
	}

	// The attribute output writes to the document, to Waiting or to a marker's content.
	private void Retarget(AttributeOutput styles, PooledBufferWriter target)
	{
		styles.Target = target;
		_output = target;
	}

	private void WriteStyledImage(AttributeOutput styles, string href, double width, double height, string transform)
	{
		ReleaseRoot(styles);
		CloseStartTag();
		var image = styles.Elements.Element("image", styles.Nodes[_depth - 1]);
		image.Complete();
		image.End();
		if (styles.SkipDepth >= 0)
		{
			return;
		}

		// flutter_svg draws a PNG image. An SVG image is written as it is until the attribute output draws it from its
		// content.
		_compact?.Keep(_depth - 1);
		Write("<image"u8);
		WriteRawAttribute("href", href);
		WriteRawNumber("width", width);
		WriteRawNumber("height", height);
		WriteRawAttribute("preserveAspectRatio", "none");
		WriteRawAttribute("transform", transform);
		Write("/>"u8);
	}

	private void WriteRawAttribute(string name, ReadOnlySpan<char> value, bool root = false)
	{
		Write(" "u8);
		WriteAscii(name);
		Write("=\""u8);
		WriteEscaped(_compact is null ? value : _compact.Value(name, value, root), AttributeEscapes);
		Write("\""u8);
	}

	private void Write(ReadOnlySpan<byte> bytes) => _output.Write(bytes);

	// Names come from the allowlists, so every character is ASCII.
	private void WriteAscii(string text)
	{
		var span = _output.GetSpan(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			span[i] = (byte)text[i];
		}

		_output.Advance(text.Length);
	}

	private void WriteEscaped(ReadOnlySpan<char> text, SearchValues<char> escapes)
	{
		while (true)
		{
			var at = text.IndexOfAny(escapes);
			WriteUtf8(at < 0 ? text : text[..at]);
			if (at < 0)
			{
				return;
			}

			if (_mode is FragmentRecording recording && recording.Holes is not null && text[at] == CssSelector.SvgId[0])
			{
				recording.Holes.Add(_output.WrittenCount);
			}
			else
			{
				Write(Entity(text[at]));
			}

			text = text[(at + 1)..];
		}
	}

	// A lone surrogate becomes U+FFFD, the replacement fallback of Encoding.UTF8.
	private void WriteUtf8(ReadOnlySpan<char> text)
	{
		if (!text.IsEmpty)
		{
			var span = _output.GetSpan(Encoding.UTF8.GetMaxByteCount(text.Length));
			_output.Advance(Encoding.UTF8.GetBytes(text, span));
		}
	}

	// Tab, line feed and carriage return are written as references so an attribute keeps them. XML 1.0 has no way to
	// write the other C0 controls, U+FFFE or U+FFFF, so they become U+FFFD.
	private static ReadOnlySpan<byte> Entity(char c) => c switch
	{
		'&' => "&amp;"u8,
		'<' => "&lt;"u8,
		'>' => "&gt;"u8,
		'"' => "&quot;"u8,
		'\t' => "&#9;"u8,
		'\n' => "&#10;"u8,
		'\r' => "&#13;"u8,
		_ => "�"u8,
	};

	private static string Escapes(string markup)
	{
		var builder = new StringBuilder(markup);
		for (var c = '\0'; c < ' '; c++)
		{
			if (c is not ('\t' or '\n' or '\r'))
			{
				builder.Append(c);
			}
		}

		return builder.Append('￾').Append('￿').ToString();
	}

	// The attribute output: the writer's output, which writes to the document, to Waiting while the root's start tag
	// waits through title and desc for the rules, or to a marker's content while it is recorded. It holds the cascade,
	// the elements, output names and marker ends by depth, the recorded markers, the ids named before any marker had
	// them, and the depth of the filter whose content it skips. An SvgScratch keeps one for the next render, which
	// reuses its elements, buffers and caches.
	internal sealed class AttributeOutput : OutputMode
	{
		public readonly AttributeStyles Styles = new();
		public readonly CssDocument Elements = new();
		public readonly ResolvedAttributes Resolved;
		public readonly Dictionary<string, RecordedMarker> Markers = new(StringComparer.Ordinal);
		public readonly HashSet<string> Unresolved = new(StringComparer.Ordinal);

		/// <summary>The recorded markers' own styles, which go back to <see cref="Elements"/> with the markers.</summary>
		public readonly List<ComputedStyle> MarkerStyles = [];
		private TextPlacement? _text;
		private PooledBufferWriter? _document;
		private PooledBufferWriter? _target;
		public PooledBufferWriter? RecordingTarget;
		public int RecordingDepth = -1;
		public CssElement[] Nodes = new CssElement[16];
		public string[] OutputNames = new string[16];
		public MarkerUse?[] Uses = new MarkerUse?[16];

		/// <summary>Each open element's transform to the root's viewport, as flutter_svg composes it.</summary>
		public Affine[] Matrices = new Affine[16];

		/// <summary>
		/// Whether each open element clips what it holds or makes a layer of it in flutter_svg, so text drawn in it is drawn
		/// before it ends.
		/// </summary>
		public bool[] Isolates = new bool[16];

		/// <summary>Whether a text was written that flutter_svg has not drawn yet.</summary>
		public bool TextPending;
		public int SkipDepth = -1;

		/// <summary>The depth of the defs, clipPath, mask or gradient that holds the element being written, or -1.</summary>
		public int DefinitionsDepth = -1;
		public LayerRecording? Layers;
		public bool HoldsText;
		public int ClipCount;
		public bool RootWaiting;
		public PooledBufferWriter? Waiting;

		private readonly List<RecordedMarker> _recorded = [];
		private int _recordedUsed;

		/// <summary>The text placement of the render, which <see cref="Release"/> lets go of.</summary>
		public TextPlacement Text
		{
			get => _text!;
			set => _text = value;
		}

		/// <summary>The document of the render, which <see cref="Release"/> lets go of.</summary>
		public PooledBufferWriter Document
		{
			get => _document!;
			set => _document = value;
		}

		/// <summary>Where the output writes now, which <see cref="Release"/> lets go of.</summary>
		public PooledBufferWriter Target
		{
			get => _target!;
			set => _target = value;
		}

		public AttributeOutput() => Resolved = new(Elements);

		/// <summary>About how many bytes the output keeps between renders.</summary>
		public long RetainedBytes =>
			Elements.RetainedBytes + (Waiting?.Capacity ?? 0) + ((long)Nodes.Length * ((3 * IntPtr.Size) + (6 * sizeof(double)) + sizeof(bool))) + RecordedBytes();

		private long RecordedBytes()
		{
			var bytes = 0L;
			foreach (var recorded in _recorded)
			{
				bytes = checked(bytes + recorded.Content.Capacity + 128);
			}

			return bytes;
		}

		/// <summary>Reads a marker into one a render before this one recorded, where there is one.</summary>
		/// <exception cref="FormatException">An attribute has a value a browser would read and this does not.</exception>
		public RecordedMarker ReadMarker(CssElement node)
		{
			var reuse = _recordedUsed < _recorded.Count ? _recorded[_recordedUsed] : null;
			var marker = RecordedMarker.Read(node, Styles.Intern(node.Id), reuse);
			if (reuse is null)
			{
				_recorded.Add(marker);
			}

			_recordedUsed++;
			return marker;
		}

		/// <summary>Starts a document written to <paramref name="document"/>.</summary>
		public void Start(PooledBufferWriter document, TextPlacement text)
		{
			Document = document;
			Target = document;
			Text = text;
			RecordingTarget = null;
			RecordingDepth = -1;
			SkipDepth = -1;
			DefinitionsDepth = -1;
			Layers = null;
			HoldsText = false;
			TextPending = false;
			ClipCount = 0;
			RootWaiting = false;
			Waiting?.Reset();
			Resolved.Clear();
			Elements.Clear();
			ClearMarkers();
		}

		/// <summary>Drops the recorded markers, whose buffers the next ones take.</summary>
		public void ClearMarkers()
		{
			foreach (var style in MarkerStyles)
			{
				Elements.Free(style);
			}

			MarkerStyles.Clear();
			Markers.Clear();
			_recordedUsed = 0;
		}

		/// <summary>Lets go of the document, its markers and its elements' places, and keeps the buffers.</summary>
		public void Release()
		{
			_document = null;
			_target = null;
			_text = null;
			RecordingTarget = null;
			Layers = null;
			ClearMarkers();
			Unresolved.Clear();
			Resolved.Clear();
			Elements.Clear();
			Array.Clear(Nodes);
			Array.Clear(Uses);
			Waiting?.Reset();
		}
	}

	/// <summary>What a writer does besides writing to its buffer, in one of the modes that derive from it.</summary>
	internal abstract class OutputMode
	{
	}

	// Once the elements of RecordFragment's fragment start, the places of the SVG id marks in the writer's buffer.
	private sealed class FragmentRecording : OutputMode
	{
		public List<int>? Holes { get; set; }
	}

	// What copies a writer's document to the IBufferWriter it was made with, and empties its buffer, when the root ends.
	private sealed class DocumentCopy(Action copy) : OutputMode
	{
		public Action Copy { get; } = copy;
	}

	// The markers an element names, its ends, and what its markers take from it and from its parent.
	internal readonly struct MarkerUse(string? start, string? end, MarkerEnds ends, double strokeWidth, string? transform, string? opacity, ComputedStyle context)
	{
		public string? Start { get; } = start;

		public string? End { get; } = end;

		public MarkerEnds Ends { get; } = ends;

		public double StrokeWidth { get; } = strokeWidth;

		public string? Transform { get; } = transform;

		public string? Opacity { get; } = opacity;

		public ComputedStyle Context { get; } = context;
	}
}
