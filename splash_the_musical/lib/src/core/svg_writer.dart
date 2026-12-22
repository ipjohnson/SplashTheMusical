// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgWriter {
	static final SearchValues TextEscapes = SearchValues.ofText(SvgWriter.escapes("&<>\r"));
	static final SearchValues AttributeEscapes = SearchValues.ofText(SvgWriter.escapes("&<>\"\t\n\r"));
	late PooledBufferWriter _output;
	SvgWriterOutputMode? _mode = null;
	late List<SvgName?> _elements;
	late List<SvgName?> _attributes;
	late Uint16List _value;
	int _depth = 0;
	int _attributeCount = 0;
	bool _startTagOpen = false;
	String? _rootId = null;
	bool _styleWritten = false;
	CompactOutput? _compact = null;

	SvgWriter.ofPooledBufferWriterSvgScratch(PooledBufferWriter output, SvgScratch? scratch) {
		this.initOfPooledBufferWriterSvgScratch(output, scratch);
	}

	SvgWriter.ofPooledBufferWriterSvgOutputITextMeasurerSvgScratchBoolLayerRecording(PooledBufferWriter output, SvgOutput svgOutput, ITextMeasurer? measurer, SvgScratch? scratch, bool compact, LayerRecording? layers) {
		this.initOfPooledBufferWriterSvgScratch(output, scratch);
		if (svgOutput == null) {
			throw ArgumentError("ArgumentNullException: svgOutput");
		}
		PooledBufferWriter document = output;
		if (compact) {
			this._compact = ((scratch == null) ? null : scratch!.compact) ?? (CompactOutput());
			this._compact!.begin();
			this._compact!.output = output;
			this._output = document = this._compact!.held;
			if (scratch != null) {
				scratch!.compact = this._compact!;
			}
		}
		if (svgOutput.presentationAttributes) {
			SvgWriterAttributeOutput state = ((scratch == null) ? null : scratch!.attributes) ?? (SvgWriterAttributeOutput());
			state.start(document, TextPlacement(measurer ?? TextMeasurer.default_, svgOutput.fontFamily));
			state.Layers = layers;
			this._mode = state;
			if (scratch != null) {
				scratch!.attributes = state;
			}
		}
	}

	static SvgName get image {
		return SvgName.Image;
	}

	Uint16List get valueChars {
		return this._value;
	}

	Uint16List valueBuffer(int length) {
		if (this._value.length < length) {
			int t21386_b = math.max(length, math.max(64, this._value.length * 2));
			if (t21386_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._value.length != t21386_b) {
				Uint16List t21387_resized = Uint16List(t21386_b);
				t21387_resized.setRange(0, (t21386_b < this._value.length) ? t21386_b : this._value.length, this._value, 0);
				this._value = t21387_resized;
			}
		}
		return this._value;
	}

	bool get isComplete {
		return this._depth == 0;
	}

	void giveStacks(SvgScratch scratch) {
		scratch.svgElements = this._elements;
		scratch.svgAttributes = this._attributes;
		scratch.svgValue = this._value;
		this._elements = <SvgName?>[];
		this._attributes = <SvgName?>[];
		this._value = Uint16List.fromList([]);
	}

	static String writeTStateAction<TState>(TState state, void Function(SvgWriter, TState) write) {
		if (write == null) {
			throw ArgumentError("ArgumentNullException: write");
		}
		PooledBufferWriter buffer = PooledBufferWriter(4096);
		SvgWriter writer = SvgWriter.ofPooledBufferWriterSvgScratch(buffer, null);
		write(writer, state);
		if (!writer.isComplete) {
			throw StateError("The document has an element that was not ended.");
		}
		int t21391_p = buffer.writtenSpan;
		Int32List t21388_a = buffer._buffer;
		int t21389_o = t21391_p ~/ 67108864;
		int t21390_n = t21391_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t21388_a, t21389_o, t21390_n);
	}

	bool get writesFragments {
		return (!(this._mode is SvgWriterAttributeOutput)) && (this._compact == null);
	}

	bool get writesAnimation {
		return !(this._mode is SvgWriterAttributeOutput);
	}

	bool get recordsLayers {
		SvgWriterOutputMode? t21394_p;
		return ((t21394_p = this._mode) is SvgWriterAttributeOutput) && ((t21394_p as SvgWriterAttributeOutput).Layers != null);
	}

	bool takesAttribute(String name) {
		SvgName svgName = SvgName.of(name);
		return svgName.isDataOrAria || ((this._mode is SvgWriterAttributeOutput) ? (svgName.isAttributeOutputAttribute || svgName.isFoldedAttribute) : svgName.isWriterAttribute);
	}

	void beginLayer(String id) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t21397_p;
		if (((styles = ((t21397_p = this._mode) is SvgWriterAttributeOutput) ? (t21397_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.begin(id);
		}
	}

	void beginMessageLayer(int number) {
		this.beginNumberedLayer("msg:", number);
	}

	void beginNumberedLayer(String prefix, int number) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t21399_p;
		if (((styles = ((t21399_p = this._mode) is SvgWriterAttributeOutput) ? (t21399_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.begin("${prefix}${number.toString()}");
		}
	}

	void endLayer() {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t21401_p;
		if (((styles = ((t21401_p = this._mode) is SvgWriterAttributeOutput) ? (t21401_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.end();
		}
	}

	void beginEffect(bool apart) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t21403_p;
		if (((styles = ((t21403_p = this._mode) is SvgWriterAttributeOutput) ? (t21403_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.beginEffect(apart);
		}
	}

	void endEffect(bool apart) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t21405_p;
		if (((styles = ((t21405_p = this._mode) is SvgWriterAttributeOutput) ? (t21405_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.endEffect(apart);
		}
	}

	static ScopedMarkup recordFragment<TState>(TState state, void Function(SvgWriter, TState) write) {
		if (write == null) {
			throw ArgumentError("ArgumentNullException: write");
		}
		PooledBufferWriter buffer = PooledBufferWriter(0);
		SvgWriterFragmentRecording recording = SvgWriterFragmentRecording();
		SvgWriter writer = SvgWriter.ofPooledBufferWriterSvgScratch(buffer, null);
		writer._mode = recording;
		writer.startElementString("svg");
		writer.startElementString("g");
		writer.closeStartTag();
		int start = buffer.writtenCount;
		List<int> holes = recording.holes = <int>[];
		write(writer, state);
		writer.closeStartTag();
		if (writer._depth != 2) {
			throw StateError("The fragment has an element that was not ended.");
		}
		Int32List offsets = Int32List(holes.length);
		for (int i = 0; i < holes.length; i++) {
			offsets[i] = holes[i] - start;
		}
		int t21410_p = buffer.writtenSpan;
		Int32List t21407_a = buffer._buffer;
		int t21408_o = t21410_p ~/ 67108864;
		int t21409_n = t21410_p % 67108864;
		return ScopedMarkup(t21407_a.sublist(t21408_o + start, (t21408_o + start) + (t21409_n - start)), offsets);
	}

	void writeFragment(ScopedMarkup fragment, String svgId) {
		if (fragment == null) {
			throw ArgumentError("ArgumentNullException: fragment");
		}
		if (svgId == null) {
			throw ArgumentError("ArgumentNullException: svgId");
		}
		String t21411_p;
		if (((!this.writesFragments) || (this._depth == 0)) || (((t21411_p = this._elements[this._depth - 1]!.text) == "title") || (t21411_p == "desc"))) {
			throw StateError("A fragment is written as children of an element of the stylesheet output.");
		}
		this.closeStartTag();
		this.writeScoped(fragment, svgId, SvgWriter.AttributeEscapes);
	}

	void writeScoped(ScopedMarkup markup, String svgId, SearchValues escapes) {
		Int32List text_a = markup.text;
		int text_o = 0;
		int text_n = markup.text.length;
		int start = 0;
		SvgWriterOutputMode? t21412_p;
		if (((!(((t21412_p = this._mode) is SvgWriterFragmentRecording) && ((t21412_p as SvgWriterFragmentRecording).holes != null))) && (!SearchValues.containsAny(chars(svgId), 0, svgId.length, escapes))) && Ascii.isValidCharSpan(chars(svgId), 0, svgId.length)) {
			int length = text_n + (markup.holes.length * svgId.length);
			int destination_p = this._output.getSpan(length);
			Int32List destination_a = this._output._buffer;
			int destination_o = destination_p ~/ 67108864;
			int destination_n = destination_p % 67108864;
			int at = 0;
			Int32List t21414_a = markup.holes;
			int t21415_o = 0;
			int t21416_n = markup.holes.length;
			for (int t21417_i = 0; t21417_i < t21416_n; t21417_i++) {
				int offset = t21414_a[t21415_o + t21417_i];
				{
					destination_a.setRange(destination_o + at, (destination_o + at) + (offset - start), text_a, text_o + start);
					at += offset - start;
					Ascii.fromUtf16(chars(svgId), 0, svgId.length, destination_a, destination_o + at, destination_n - at, Int32List(1));
					at += svgId.length;
					start = offset;
				}
			}
			destination_a.setRange(destination_o + at, (destination_o + at) + (text_n - start), text_a, text_o + start);
			this._output.advance(length);
			return;
		}
		Int32List t21418_a = markup.holes;
		int t21419_o = 0;
		int t21420_n = markup.holes.length;
		for (int t21421_i = 0; t21421_i < t21420_n; t21421_i++) {
			int offset = t21418_a[t21419_o + t21421_i];
			{
				this.writeByteSpan(text_a, text_o + start, offset - start);
				this.writeEscaped(chars(svgId), 0, svgId.length, escapes);
				start = offset;
			}
		}
		this.writeByteSpan(text_a, text_o + start, text_n - start);
	}

	void startElementString(String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this.startElementSvgName(SvgName.of(name));
	}

	void startElementSvgName(SvgName name) {
		if (!name.isWriterElement) {
			throw ArgumentError("ArgumentException");
		}
		if ((this._depth == 0) && (name.text != "svg")) {
			throw ArgumentError("ArgumentException");
		}
		String t21422_p;
		if ((this._depth > 0) && (((t21422_p = this._elements[this._depth - 1]!.text) == "title") || (t21422_p == "desc"))) {
			throw StateError("<${this._elements[this._depth - 1]!.toString()}> holds only text.");
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21423_p;
		if ((styles = ((t21423_p = this._mode) is SvgWriterAttributeOutput) ? (t21423_p as SvgWriterAttributeOutput?) : null) != null) {
			this.startStyledElement(styles!, name);
			return;
		}
		this.closeStartTag();
		if (this._compact != null) {
			if (this._depth == 0) {
				this._compact!.begin();
			}
			this._compact!.open(this._depth, name.text, true);
		}
		this.writeByteSpan(Int32List.fromList([60]), 0, 1);
		this.writeByteSpan(name.utf8, 0, name.utf8.length);
		if (this._depth == 0) {
			this.writeByteSpan(Int32List.fromList([32, 120, 109, 108, 110, 115, 61, 34, 104, 116, 116, 112, 58, 47, 47, 119, 119, 119, 46, 119, 51, 46, 111, 114, 103, 47, 50, 48, 48, 48, 47, 115, 118, 103, 34]), 0, 35);
			this._rootId = null;
			this._styleWritten = false;
		}
		if (this._depth == this._elements.length) {
			int t21424_b = this._depth * 2;
			if (t21424_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t21424_b) {
				List<SvgName?> t21425_resized = List<SvgName?>.filled(t21424_b, null);
				t21425_resized.setRange(0, (t21424_b < this._elements.length) ? t21424_b : this._elements.length, this._elements, 0);
				this._elements = t21425_resized;
			}
		}
		this._elements[this._depth++] = name;
		this._startTagOpen = true;
		this._attributeCount = 0;
	}

	void writeAttributeStringString(String name, String value) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this.writeAttributeSvgNameString(SvgName.of(name), value);
	}

	void writeAttributeStringCharSpan(String name, Uint16List value_a, int value_o, int value_n) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this.writeAttributeSvgNameCharSpan(SvgName.of(name), value_a, value_o, value_n);
	}

	void writeAttributeStringDouble(String name, double value) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this.writeAttributeSvgNameDouble(SvgName.of(name), value);
	}

	void writeAttributeStringSvgValueHandler(String name, SvgValueHandler value) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		SvgName t21426_b = SvgName.of(name);
		(Uint16List, int, int) t21430_r = value.text;
		Uint16List t21427_a = t21430_r.$1;
		int t21428_o = t21430_r.$2;
		int t21429_n = t21430_r.$3;
		this.writeAttributeSvgNameCharSpan(t21426_b, t21427_a, t21428_o, t21429_n);
	}

	void writeAttributeStringT<T extends ISvgValue>(String name, T value) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		this.writeAttributeSvgNameTInt<T>(SvgName.of(name), value, 0);
	}

	void writeAttributeSvgNameTInt<T extends ISvgValue>(SvgName name, T value, int length) {
		Int32List written = Int32List(1);
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21431_p;
		if ((styles = ((t21431_p = this._mode) is SvgWriterAttributeOutput) ? (t21431_p as SvgWriterAttributeOutput?) : null) != null) {
			int room_p = styles!.Elements.room(math.max(length, 64));
			Uint16List room_a = styles!.Elements._chars;
			int room_o = room_p ~/ 67108864;
			int room_n = room_p % 67108864;
			while (!value.tryFormat(room_a, room_o, room_n, written)) {
				int t21435_p = styles!.Elements.room(room_n + 64);
				Uint16List t21432_a = styles!.Elements._chars;
				int t21433_o = t21435_p ~/ 67108864;
				int t21434_n = t21435_p % 67108864;
				room_a = t21432_a;
				room_o = t21433_o;
				room_n = t21434_n;
			}
			this.writeAttributeSvgNameCharSpan(name, room_a, room_o, written[0]);
			return;
		}
		this.valueBuffer(length);
		while (!value.tryFormat(this._value, 0, this._value.length, written)) {
			this.valueBuffer(this._value.length + 64);
		}
		this.writeAttributeSvgNameCharSpan(name, this._value, 0, written[0]);
	}

	void writeAttributeSvgNameString(SvgName name, String value) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		if (this.writeAttributeCore(name, chars(value), 0, value.length)) {
			this._rootId = value;
		}
	}

	void writeAttributeSvgNameCharSpan(SvgName name, Uint16List value_a, int value_o, int value_n) {
		if (this.writeAttributeCore(name, value_a, value_o, value_n)) {
			this._rootId = String.fromCharCodes(value_a, value_o, value_o + value_n);
		}
	}

	void writeAttributeSvgNameDouble(SvgName name, double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t21436_s = JsNumber.format(value, text_a, text_o, text_n);
			this.writeAttributeSvgNameCharSpan(name, text_a, text_o, t21436_s);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	void writeAttributeSvgNameSvgValueHandler(SvgName name, SvgValueHandler value) {
		(Uint16List, int, int) t21440_r = value.text;
		Uint16List t21437_a = t21440_r.$1;
		int t21438_o = t21440_r.$2;
		int t21439_n = t21440_r.$3;
		this.writeAttributeSvgNameCharSpan(name, t21437_a, t21438_o, t21439_n);
	}

	void writeImage(String href, bool allowRemote, double width, double height, String transform) {
		if (href == null) {
			throw ArgumentError("ArgumentNullException: href");
		}
		if (transform == null) {
			throw ArgumentError("ArgumentNullException: transform");
		}
		if (this._depth == 0) {
			throw StateError("An image must be inside an element.");
		}
		if (!SvgWriter.isDrawableImage(href, allowRemote)) {
			throw ArgumentError("ArgumentException: The image is not a data URI the sanitizer keeps, or an allowed remote URL.");
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21441_p;
		if ((styles = ((t21441_p = this._mode) is SvgWriterAttributeOutput) ? (t21441_p as SvgWriterAttributeOutput?) : null) != null) {
			this.writeStyledImage(styles!, href, width, height, transform);
			return;
		}
		this.closeStartTag();
		if (this._compact != null) {
			this._compact!.open(this._depth, "image", true);
		}
		this.writeByteSpan(Int32List.fromList([60, 105, 109, 97, 103, 101, 32, 104, 114, 101, 102, 61, 34]), 0, 13);
		this.writeEscaped(chars(href), 0, href.length, SvgWriter.AttributeEscapes);
		this.writeByteSpan(Int32List.fromList([34]), 0, 1);
		if (this._depth == this._elements.length) {
			int t21442_b = this._depth * 2;
			if (t21442_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t21442_b) {
				List<SvgName?> t21443_resized = List<SvgName?>.filled(t21442_b, null);
				t21443_resized.setRange(0, (t21442_b < this._elements.length) ? t21442_b : this._elements.length, this._elements, 0);
				this._elements = t21443_resized;
			}
		}
		this._elements[this._depth++] = SvgWriter.image;
		this._startTagOpen = true;
		this._attributeCount = 0;
		this.writeAttributeStringDouble("width", width);
		this.writeAttributeStringDouble("height", height);
		this.writeAttributeStringString("preserveAspectRatio", "none");
		this.writeAttributeStringString("transform", transform);
		this.endElement();
	}

	static bool isDrawableImage(String href, bool allowRemote) {
		return (SvgValues.decodeImageDataUri(href, (String svg) => !SvgSanitizer.sanitizeString(svg).hasViolations) != null) || (allowRemote && SvgWriter.isRemoteImage(href));
	}

	static bool isRemoteImage(String href) {
		if (((href.length > 2048) || CharSpan.containsAnyCharSpanCharSpan(chars(href), 0, href.length, chars(" \t\r\n\"'<>\\`{}|^"), 0, 14)) || SvgWriter.hasControl(href)) {
			return false;
		}
		Uint16List t21445_a;
		int t21446_o;
		int t21447_n;
		if (StringIgnoreCase.startsWithIgnoreCase(href, "http://")) {
			t21445_a = chars(href);
			t21446_o = 7;
			t21447_n = href.length - 7;
		} else {
			bool t21444_t = StringIgnoreCase.startsWithIgnoreCase(href, "https://");
			t21445_a = t21444_t ? chars(href) : (Uint16List.fromList([]));
			t21446_o = t21444_t ? 8 : 0;
			t21447_n = t21444_t ? (href.length - 8) : 0;
		}
		Uint16List rest_a = t21445_a;
		int rest_o = t21446_o;
		int rest_n = t21447_n;
		int end = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, chars("/?#"), 0, 3);
		Uint16List authority_a = rest_a;
		int authority_o = rest_o;
		int authority_n = (end < 0) ? rest_n : end;
		int at = CharSpan.lastIndexOfCharSpanChar(authority_a, authority_o, authority_n, 64);
		Uint16List hostAndPort_a = authority_a;
		int hostAndPort_o = authority_o + (at + 1);
		int hostAndPort_n = authority_n - (at + 1);
		int close = SpanIndexOf.indexOfCharSpanChar(hostAndPort_a, hostAndPort_o, hostAndPort_n, 93);
		int colon = (!CharSpan.startsWithCharSpanChar(hostAndPort_a, hostAndPort_o, hostAndPort_n, 91)) ? CharSpan.lastIndexOfCharSpanChar(hostAndPort_a, hostAndPort_o, hostAndPort_n, 58) : ((((close >= 0) && ((close + 1) < hostAndPort_n)) && (hostAndPort_a[hostAndPort_o + (close + 1)] == 58)) ? (close + 1) : (-1));
		Uint16List host_a = hostAndPort_a;
		int host_o = hostAndPort_o;
		int host_n = (colon < 0) ? hostAndPort_n : colon;
		Uint16List port_a = (colon < 0) ? (Uint16List.fromList([])) : hostAndPort_a;
		int port_o = (colon < 0) ? 0 : (hostAndPort_o + (colon + 1));
		int port_n = (colon < 0) ? 0 : (hostAndPort_n - (colon + 1));
		return ((((host_n > 0) && (!CharSpan.containsAnyCharSpanCharSpan(host_a, host_o, host_n, chars("@%"), 0, 2))) && ((host_a[host_o] == 91) ? (host_a[host_o + (host_n - 1)] == 93) : (!CharSpan.containsAnyCharSpanCharSpan(host_a, host_o, host_n, chars("[]:"), 0, 3)))) && (port_n <= 5)) && (!CharSpan.containsAnyExceptCharSpanCharSpan(port_a, port_o, port_n, chars("0123456789"), 0, 10));
	}

	static bool hasControl(String text) {
		String t21448_l = text;
		int t21449_n = t21448_l.length;
		for (int t21450_i = 0; t21450_i < t21449_n; t21450_i++) {
			int c = t21448_l.codeUnitAt(t21450_i);
			{
				if (CharCategory.isControl(c)) {
					return true;
				}
			}
		}
		return false;
	}

	void writeText(Uint16List text_a, int text_o, int text_n) {
		if (this._depth == 0) {
			throw StateError("Text must be inside an element.");
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21451_p;
		if ((styles = ((t21451_p = this._mode) is SvgWriterAttributeOutput) ? (t21451_p as SvgWriterAttributeOutput?) : null) != null) {
			if (this._depth == 1) {
				this.releaseRoot(styles!);
			}
			styles!.HoldsText = !(text_n == 0);
			this.closeStartTag();
			styles!.HoldsText = false;
			if (styles!.SkipDepth < 0) {
				this.keepText(text_a, text_o, text_n);
				this.writeEscaped(text_a, text_o, text_n, SvgWriter.TextEscapes);
			}
			return;
		}
		this.closeStartTag();
		this.keepText(text_a, text_o, text_n);
		this.writeEscaped(text_a, text_o, text_n, SvgWriter.TextEscapes);
	}

	void keepText(Uint16List text_a, int text_o, int text_n) {
		if ((this._compact != null) && (!(text_n == 0))) {
			this._compact!.keep(this._depth - 1);
		}
	}

	void endElement() {
		if (this._depth == 0) {
			throw StateError("No element is open.");
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21452_p;
		if ((styles = ((t21452_p = this._mode) is SvgWriterAttributeOutput) ? (t21452_p as SvgWriterAttributeOutput?) : null) != null) {
			this.endStyledElement(styles!);
			return;
		}
		SvgName? name = this._elements[--this._depth];
		if (this._startTagOpen) {
			this.writeByteSpan(Int32List.fromList([47, 62]), 0, 2);
			this._startTagOpen = false;
		} else {
			this.writeByteSpan(Int32List.fromList([60, 47]), 0, 2);
			this.writeByteSpan(name!.utf8, 0, name!.utf8.length);
			this.writeByteSpan(Int32List.fromList([62]), 0, 1);
		}
		this.elementClosed();
	}

	void elementClosed() {
		if (this._compact != null) {
			this._compact!.close(this._depth);
			if (this._depth == 0) {
				this._compact!.finish();
			}
		}
		SvgWriterDocumentCopy? document = null;
		SvgWriterOutputMode? t21453_p = null;
		if ((this._depth == 0) && ((document = ((t21453_p = this._mode) is SvgWriterDocumentCopy) ? (t21453_p as SvgWriterDocumentCopy?) : null) != null)) {
			document!.copy();
		}
	}

	void writeStyleIEnumerable(List<CssRule> rules) {
		if (rules == null) {
			throw ArgumentError("ArgumentNullException: rules");
		}
		this.checkStyle();
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21454_p;
		if ((styles = ((t21454_p = this._mode) is SvgWriterAttributeOutput) ? (t21454_p as SvgWriterAttributeOutput?) : null) != null) {
			this.endAttributeStyle(styles!, <AttributeStylesCompiledRules?>[], rules);
			return;
		}
		String text = SvgWriter.styleText(this._rootId!, rules);
		this.closeStartTag();
		this.writeByteSpan(Int32List.fromList([60, 115, 116, 121, 108, 101, 62]), 0, 7);
		this.writeEscaped(chars(text), 0, text.length, SvgWriter.TextEscapes);
		this.writeByteSpan(Int32List.fromList([60, 47, 115, 116, 121, 108, 101, 62]), 0, 8);
		this._styleWritten = true;
	}

	void writeStyleMermaidStylesIReadOnlyList(MermaidStyles styles, List<CssRule> own) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		if (own == null) {
			throw ArgumentError("ArgumentNullException: own");
		}
		this.checkStyle();
		SvgWriterAttributeOutput? attributes = null;
		SvgWriterOutputMode? t21455_p;
		if ((attributes = ((t21455_p = this._mode) is SvgWriterAttributeOutput) ? (t21455_p as SvgWriterAttributeOutput?) : null) != null) {
			this.endAttributeStyle(attributes!, styles.compiledRules, own);
			return;
		}
		String id = this._rootId!;
		if (!CssText.isIdentifier(chars(id), 0, id.length)) {
			throw ArgumentError("ArgumentException");
		}
		ScopedStylesheet sheet = styles.stylesheet;
		this.closeStartTag();
		this.writeByteSpan(Int32List.fromList([60, 115, 116, 121, 108, 101, 62]), 0, 7);
		List<ScopedMarkup?> t21456_a = sheet.parts;
		int t21457_o = 0;
		int t21458_n = sheet.parts.length;
		for (int t21459_i = 0; t21459_i < t21458_n; t21459_i++) {
			ScopedMarkup part_ = t21456_a[t21457_o + t21459_i]!;
			{
				this.writeScoped(part_, id, SvgWriter.TextEscapes);
			}
		}
		if (own.length > 0) {
			Uint16List t21460_a = chars(SvgWriter.styleText(id, own));
			this.writeEscaped(t21460_a, 0, t21460_a.length, SvgWriter.TextEscapes);
		}
		this.writeByteSpan(Int32List.fromList([60, 47, 115, 116, 121, 108, 101, 62]), 0, 8);
		this._styleWritten = true;
	}

	void endAttributeStyle(SvgWriterAttributeOutput styles, List<AttributeStylesCompiledRules?> shared, List<CssRule> own) {
		if (!CssText.isIdentifier(chars(this._rootId ?? ""), 0, (this._rootId ?? "").length)) {
			throw ArgumentError("ArgumentException");
		}
		styles.Styles.setRulesStringAttributeStylesCompiledRulesArrayIEnumerable(this._rootId!, shared, own);
		styles.Elements.element("style", styles.Nodes[0]!).end();
		this._styleWritten = true;
		this.releaseRoot(styles);
		this.closeStartTag();
	}

	void checkStyle() {
		if (this._depth != 1) {
			throw StateError("The style element is a child of the root.");
		}
		if (this._rootId == null) {
			throw StateError("The root has no id to scope the stylesheet with.");
		}
		if (this._styleWritten) {
			throw StateError("The document already has a style element.");
		}
	}

	static String styleText(String svgId, List<CssRule> rules) {
		if (svgId == null) {
			throw ArgumentError("ArgumentNullException: svgId");
		}
		if (rules == null) {
			throw ArgumentError("ArgumentNullException: rules");
		}
		if (!CssText.isIdentifier(chars(svgId), 0, svgId.length)) {
			throw ArgumentError("ArgumentException");
		}
		StringBuffer css = StringBuffer();
		SvgWriter.appendStyle(css, svgId, rules, null);
		return css.toString();
	}

	static ScopedMarkup scopeStyle(List<CssRule> rules) {
		if (rules == null) {
			throw ArgumentError("ArgumentNullException: rules");
		}
		StringBuffer css = StringBuffer();
		List<int> holes = <int>[];
		SvgWriter.appendStyle(css, "", rules, holes);
		String text = css.toString();
		PooledBufferWriter buffer = PooledBufferWriter(text.length + 16);
		SvgWriter writer = SvgWriter.ofPooledBufferWriterSvgScratch(buffer, null);
		Int32List offsets = Int32List(holes.length);
		int from = 0;
		for (int i = 0; i < holes.length; i++) {
			writer.writeEscaped(chars(text), from, holes[i] - from, SvgWriter.TextEscapes);
			offsets[i] = buffer.writtenCount;
			from = holes[i];
		}
		writer.writeEscaped(chars(text), from, text.length - from, SvgWriter.TextEscapes);
		int t21464_p = buffer.writtenSpan;
		Int32List t21461_a = buffer._buffer;
		int t21462_o = t21464_p ~/ 67108864;
		int t21463_n = t21464_p % 67108864;
		return ScopedMarkup(t21461_a.sublist(t21462_o, t21462_o + t21463_n), offsets);
	}

	static bool hasDeclarations(List<CssStyleRule> rules) {
		List<CssStyleRule> t21465_l = rules;
		int t21466_n = t21465_l.length;
		for (int t21467_i = 0; t21467_i < t21466_n; t21467_i++) {
			CssStyleRule rule = t21465_l[t21467_i];
			{
				if (rule.declarations.length > 0) {
					return true;
				}
			}
		}
		return false;
	}

	static void appendStyle(StringBuffer css, String svgId, List<CssRule> rules, List<int>? holes) {
		List<CssRule> t21468_l = rules;
		int t21469_n = t21468_l.length;
		for (int t21470_i = 0; t21470_i < t21469_n; t21470_i++) {
			CssRule rule = t21468_l[t21470_i];
			{
				CssStyleRule? style = null;
				CssMediaRule? media = null;
				CssKeyframesRule? keyframes = null;
				CssRule t21471_s = rule;
				if (((style = t21471_s is CssStyleRule ? t21471_s as CssStyleRule : null) != null) && (style!.declarations.length > 0)) {
					SvgWriter.appendStyleRule(css, svgId, style!, holes);
				} else if (((media = t21471_s is CssMediaRule ? t21471_s as CssMediaRule : null) != null) && SvgWriter.hasDeclarations(media!.rules)) {
					(((css..write(media!.prelude ?? "")))..writeCharCode(123));
					List<CssStyleRule> t21472_l = media!.rules;
					int t21473_n = t21472_l.length;
					for (int t21474_i = 0; t21474_i < t21473_n; t21474_i++) {
						CssStyleRule style = t21472_l[t21474_i];
						{
							if (style.declarations.length > 0) {
								SvgWriter.appendStyleRule(css, svgId, style, holes);
							}
						}
					}
					(css..writeCharCode(125));
				} else if ((keyframes = t21471_s is CssKeyframesRule ? t21471_s as CssKeyframesRule : null) != null) {
					(((((css..write("@keyframes " ?? "")))..write(keyframes!.name ?? "")))..writeCharCode(123));
					List<(String, List<CssDeclaration>)> t21475_l = keyframes!.frames;
					int t21476_n = t21475_l.length;
					for (int t21477_i = 0; t21477_i < t21476_n; t21477_i++) {
						(String, List<CssDeclaration>) t21478_e = t21475_l[t21477_i];
						String frame = t21478_e.$1;
						List<CssDeclaration> declarations = t21478_e.$2;
						{
							(css..write(frame! ?? ""));
							SvgWriter.appendBlock(css, svgId, declarations!, holes);
						}
					}
					(css..writeCharCode(125));
				}
			}
		}
	}

	static void appendStyleRule(StringBuffer css, String svgId, CssStyleRule style, List<int>? holes) {
		for (int i = 0; i < style.selectors.length; i++) {
			(css..write(((i == 0) ? "#" : ",#") ?? ""));
			SvgWriter.appendId(css, svgId, holes);
			if (!style.selectors[i].isRoot) {
				(css..writeCharCode(32));
				Uint16List text_a = chars(style.selectors[i].text);
				int text_o = 0;
				int text_n = text_a.length;
				for (int at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, "\u0001".codeUnitAt(0)); at >= 0; at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, "\u0001".codeUnitAt(0))) {
					(css..write((String.fromCharCodes(text_a, text_o, text_o + at)) ?? ""));
					SvgWriter.appendId(css, svgId, holes);
					int t21479_o = text_o + (at + 1);
					int t21480_n = text_n - (at + 1);
					text_a = text_a;
					text_o = t21479_o;
					text_n = t21480_n;
				}
				(css..write((String.fromCharCodes(text_a, text_o, text_o + text_n)) ?? ""));
			}
		}
		SvgWriter.appendBlock(css, svgId, style.declarations, holes);
	}

	static void appendId(StringBuffer css, String svgId, List<int>? holes) {
		if (holes == null) {
			(css..write(svgId ?? ""));
		} else {
			holes!.add(css.length);
		}
	}

	static void appendBlock(StringBuffer css, String svgId, List<CssDeclaration> declarations, List<int>? holes) {
		(css..writeCharCode(123));
		List<CssDeclaration> t21481_l = declarations;
		int t21482_n = t21481_l.length;
		for (int t21483_i = 0; t21483_i < t21482_n; t21483_i++) {
			CssDeclaration declaration = t21481_l[t21483_i];
			{
				((((css..write(declaration.property ?? "")))..writeCharCode(58))..write(declaration.value ?? ""));
				if (declaration.referenceSuffix != null) {
					(css..write("url(#" ?? ""));
					SvgWriter.appendId(css, svgId, holes);
					((((css..write(declaration.referenceSuffix! ?? "")))..writeCharCode(41))..write(declaration.after ?? ""));
				}
				(css..write((declaration.important ? "!important;" : ";") ?? ""));
			}
		}
		(css..writeCharCode(125));
	}

	bool writeAttributeCore(SvgName name, Uint16List value_a, int value_o, int value_n) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (!this._startTagOpen) {
			throw StateError("The attribute '${name.toString()}' does not follow a start tag.");
		}
		if ((!name.isWriterAttribute) && (!name.isDataOrAria)) {
			throw ArgumentError("ArgumentException");
		}
		for (int i = 0; i < this._attributeCount; i++) {
			if ((identical(this._attributes[i]!, name)) || (this._attributes[i]!.text == name.text)) {
				throw ArgumentError("ArgumentException");
			}
		}
		if (!SvgValues.isAllowedValueSvgValueGrammarCharSpan(name.grammar, value_a, value_o, value_n)) {
			throw ArgumentError("ArgumentException");
		}
		if (this._attributeCount == this._attributes.length) {
			int t21484_b = this._attributeCount * 2;
			if (t21484_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._attributes.length != t21484_b) {
				List<SvgName?> t21485_resized = List<SvgName?>.filled(t21484_b, null);
				t21485_resized.setRange(0, (t21484_b < this._attributes.length) ? t21484_b : this._attributes.length, this._attributes, 0);
				this._attributes = t21485_resized;
			}
		}
		this._attributes[this._attributeCount++] = name;
		if ((this._compact != null) && (identical(name, SvgName.Id))) {
			this._compact!.setId(this._depth - 1, value_a, value_o, value_n);
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t21486_p;
		if ((styles = ((t21486_p = this._mode) is SvgWriterAttributeOutput) ? (t21486_p as SvgWriterAttributeOutput?) : null) != null) {
			if (name.text == "marker-mid") {
				throw ArgumentError("ArgumentException: The attribute output does not draw marker-mid.");
			}
			if ((((styles!.SkipDepth < 0) && (!name.isAttributeOutputAttribute)) && (!name.isDataOrAria)) && (!name.isFoldedAttribute)) {
				throw ArgumentError("ArgumentException");
			}
			styles!.Nodes[this._depth - 1]!.add(name.text, value_a, value_o, value_n);
			return (this._depth == 1) && (name.text == "id");
		}
		this.writeByteSpan(Int32List.fromList([32]), 0, 1);
		this.writeByteSpan(name.utf8, 0, name.utf8.length);
		this.writeByteSpan(Int32List.fromList([61, 34]), 0, 2);
		Uint16List t21491_a;
		int t21492_o;
		int t21493_n;
		if (this._compact == null) {
			t21491_a = value_a;
			t21492_o = value_o;
			t21493_n = value_n;
		} else {
			(Uint16List, int, int) t21490_r = this._compact!.value(name.text, value_a, value_o, value_n, false);
			Uint16List t21487_a = t21490_r.$1;
			int t21488_o = t21490_r.$2;
			int t21489_n = t21490_r.$3;
			t21491_a = t21487_a;
			t21492_o = t21488_o;
			t21493_n = t21489_n;
		}
		this.writeEscaped(t21491_a, t21492_o, t21493_n, SvgWriter.AttributeEscapes);
		this.writeByteSpan(Int32List.fromList([34]), 0, 1);
		return (this._depth == 1) && (name.text == "id");
	}

	void closeStartTag() {
		if (this._startTagOpen) {
			this._startTagOpen = false;
			SvgWriterAttributeOutput? styles = null;
			SvgWriterOutputMode? t21494_p;
			if ((styles = ((t21494_p = this._mode) is SvgWriterAttributeOutput) ? (t21494_p as SvgWriterAttributeOutput?) : null) != null) {
				this.writeStyledStartTag(styles!, this._depth - 1, false);
			} else {
				this.writeByteSpan(Int32List.fromList([62]), 0, 1);
			}
		}
	}

	void startStyledElement(SvgWriterAttributeOutput styles, SvgName svgName) {
		String name = svgName.text;
		if (this._depth == 0) {
			this._rootId = null;
			this._styleWritten = false;
			styles.SkipDepth = -1;
			styles.ClipCount = 0;
			styles.Styles.reset();
			styles.clearMarkers();
			styles.Unresolved.clear();
			styles.Elements.clear();
		}
		if (((this._depth == 1) && (!this._styleWritten)) && ((name == "title") || (name == "desc"))) {
			if (this._startTagOpen) {
				this._startTagOpen = false;
				styles.RootWaiting = true;
				this.retarget(styles, styles.Waiting = styles.Waiting ?? (PooledBufferWriter(0)));
			}
		} else {
			this.releaseRoot(styles);
			this.closeStartTag();
			if (styles.Layers != null) {
				styles.Layers!.elementStarts(this._depth, identical(styles.target, styles.document));
			}
		}
		if ((styles.SkipDepth < 0) && (name == "filter")) {
			styles.SkipDepth = this._depth;
		} else if (((styles.SkipDepth < 0) && (name == "marker")) && (styles.RecordingDepth >= 0)) {
			throw StateError("The attribute output does not draw a marker inside a marker.");
		} else if (((styles.SkipDepth < 0) && (!svgName.isAttributeOutputElement)) && (!svgName.isFoldedElement)) {
			throw ArgumentError("ArgumentException");
		}
		if (this._compact != null) {
			if (this._depth == 0) {
				this._compact!.begin();
			}
			bool tracked = (((styles.SkipDepth < 0) && (styles.RecordingDepth < 0)) && (name != "marker")) && (identical(styles.target, this._compact!.held));
			this._compact!.open(this._depth, name, tracked);
		}
		if (this._depth == this._elements.length) {
			int t21495_b = this._depth * 2;
			if (t21495_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t21495_b) {
				List<SvgName?> t21496_resized = List<SvgName?>.filled(t21495_b, null);
				t21496_resized.setRange(0, (t21495_b < this._elements.length) ? t21495_b : this._elements.length, this._elements, 0);
				this._elements = t21496_resized;
			}
		}
		if (this._depth == styles.Nodes.length) {
			int t21497_b = this._depth * 2;
			if (t21497_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Nodes.length != t21497_b) {
				List<CssElement?> t21498_resized = List<CssElement?>.filled(t21497_b, null);
				t21498_resized.setRange(0, (t21497_b < styles.Nodes.length) ? t21497_b : styles.Nodes.length, styles.Nodes, 0);
				styles.Nodes = t21498_resized;
			}
			int t21499_b = this._depth * 2;
			if (t21499_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.OutputNames.length != t21499_b) {
				List<String?> t21500_resized = List<String?>.filled(t21499_b, null);
				t21500_resized.setRange(0, (t21499_b < styles.OutputNames.length) ? t21499_b : styles.OutputNames.length, styles.OutputNames, 0);
				styles.OutputNames = t21500_resized;
			}
			int t21501_b = this._depth * 2;
			if (t21501_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Uses.length != t21501_b) {
				List<SvgWriterMarkerUse?> t21502_resized = List<SvgWriterMarkerUse?>.filled(t21501_b, null);
				t21502_resized.setRange(0, (t21501_b < styles.Uses.length) ? t21501_b : styles.Uses.length, styles.Uses, 0);
				styles.Uses = t21502_resized;
			}
			int t21503_b = this._depth * 2;
			if (t21503_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Matrices.length != t21503_b) {
				List<Affine?> t21504_resized = List<Affine?>.filled(t21503_b, null);
				t21504_resized.setRange(0, (t21503_b < styles.Matrices.length) ? t21503_b : styles.Matrices.length, styles.Matrices, 0);
				styles.Matrices = t21504_resized;
			}
			int t21505_b = this._depth * 2;
			if (t21505_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Isolates.length != t21505_b) {
				List<bool> t21506_resized = List<bool>.filled(t21505_b, false);
				t21506_resized.setRange(0, (t21505_b < styles.Isolates.length) ? t21505_b : styles.Isolates.length, styles.Isolates, 0);
				styles.Isolates = t21506_resized;
			}
		}
		styles.Nodes[this._depth] = styles.Elements.element(name, (this._depth == 0) ? null : styles.Nodes[this._depth - 1]!);
		styles.Uses[this._depth] = null;
		styles.Isolates[this._depth] = false;
		styles.Matrices[this._depth] = (this._depth == 0) ? Affine.identity : styles.Matrices[this._depth - 1]!;
		this._elements[this._depth++] = svgName;
		this._startTagOpen = true;
		this._attributeCount = 0;
	}

	void endStyledElement(SvgWriterAttributeOutput styles) {
		if (this._depth == 1) {
			this.releaseRoot(styles);
		}
		int depth = this._depth - 1;
		if (this._startTagOpen) {
			this._startTagOpen = false;
			this.writeStyledStartTag(styles, depth, true);
		} else if (((styles.SkipDepth < 0) && (styles.RecordingDepth != depth)) && (styles.OutputNames[depth]!.length > 0)) {
			if (styles.Isolates[depth] && styles.TextPending) {
				this.writeByteSpan((styles.OutputNames[depth]! == "text") ? (Int32List.fromList([60, 116, 115, 112, 97, 110, 32, 120, 61, 34, 48, 34, 62, 60, 47, 116, 115, 112, 97, 110, 62])) : (Int32List.fromList([60, 116, 101, 120, 116, 62, 60, 47, 116, 101, 120, 116, 62])), 0, (styles.OutputNames[depth]! == "text") ? 21 : 13);
				styles.TextPending = false;
			}
			this.writeByteSpan(Int32List.fromList([60, 47]), 0, 2);
			this.writeAscii(styles.OutputNames[depth]!);
			this.writeByteSpan(Int32List.fromList([62]), 0, 1);
		}
		if (styles.RecordingDepth == depth) {
			this.retarget(styles, styles.RecordingTarget!);
			styles.RecordingTarget = null;
			styles.RecordingDepth = -1;
		} else {
			SvgWriterMarkerUse? t21507_p;
			if ((t21507_p = styles.Uses[depth]) != null) {
				styles.Uses[depth] = null;
				this.writeMarkerShapes(styles, t21507_p!, true);
				this.writeMarkerShapes(styles, t21507_p!, false);
			}
		}
		if (styles.Layers != null) {
			styles.Layers!.elementEnded(depth);
		}
		styles.Nodes[depth]!.end();
		if (depth == 0) {
			styles.Elements.freeCssElement(styles.Nodes[0]!);
		}
		this._depth = depth;
		if (styles.SkipDepth == depth) {
			styles.SkipDepth = -1;
		}
		if (styles.DefinitionsDepth == depth) {
			styles.DefinitionsDepth = -1;
		}
		this.elementClosed();
	}

	void writeStyledStartTag(SvgWriterAttributeOutput styles, int depth, bool selfClosing) {
		CssElement? node = styles.Nodes[depth];
		node!.complete();
		if (styles.SkipDepth >= 0) {
			return;
		}
		int mark = styles.Elements.length;
		ResolvedAttributes resolved = styles.Resolved;
		resolved.clear();
		List<ViewportClip?> clip = List<ViewportClip?>.filled(1, null);
		String name = styles.Styles.resolve(node!, resolved, clip);
		styles.OutputNames[depth] = name;
		this.drawPendingText(styles, node!, depth, name, selfClosing);
		LayerRecording? layers = null;
		if ((layers = styles.Layers) != null) {
			bool toDocument = identical(styles.target, styles.document);
			if (toDocument) {
				layers!.tagStarts(depth);
			}
			this.writeResolvedStartTag(styles, node!, depth, name, clip[0], selfClosing);
			layers!.tagWritten(depth, name, resolved, node!.style, toDocument);
		} else {
			this.writeResolvedStartTag(styles, node!, depth, name, clip[0], selfClosing);
		}
		styles.Elements.truncate(mark);
	}

	void drawPendingText(SvgWriterAttributeOutput styles, CssElement node, int depth, String name, bool selfClosing) {
		if ((styles.DefinitionsDepth >= 0) || (styles.RecordingDepth >= 0)) {
			return;
		}
		if (((((name == "defs") || (name == "clipPath")) || (name == "mask")) || (name == "linearGradient")) || (name == "radialGradient")) {
			styles.DefinitionsDepth = depth;
			return;
		}
		bool isolates = (node.hasAttribute("clip-path") || ((depth > 0) && (node.name == "svg"))) || (((!selfClosing) && ((name == "g") || (name == "svg"))) && SvgWriter.drawnInLayer(styles.Resolved));
		styles.Isolates[depth] = isolates;
		ComputedStyle? t21509_p = null;
		bool draws = (((((((name == "rect") || (name == "circle")) || (name == "ellipse")) || (name == "line")) || (name == "polyline")) || (name == "polygon")) || (name == "path")) && (!((((t21509_p = node.style) != null) && (t21509_p!.writtenFill == "none")) && (t21509_p!.writtenStroke == "none")));
		if (styles.TextPending && (isolates || draws)) {
			this.writeByteSpan(Int32List.fromList([60, 116, 101, 120, 116, 62, 60, 47, 116, 101, 120, 116, 62]), 0, 13);
			styles.TextPending = false;
		}
	}

	static bool drawnInLayer(ResolvedAttributes resolved) {
		double? opacityFn(ResolvedAttributes resolved, String name) {
			List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
			Int32List text_o = Int32List(1);
			Int32List text_n = Int32List(1);
			Float64List value = Float64List(1);
			return ((resolved.tryGet(name, text_a, text_o, text_n) && (doubleTryParseSpan(text_a[0]!, text_o[0], text_n[0], 167, value))) && value[0].isFinite) ? MathClamp.clampDoubleDoubleDouble(value[0], 0.0, 1.0) : null;
		}
		double? opacity = opacityFn(resolved, "opacity");
		double? t21512_p;
		double? layer = ((t21512_p = opacityFn(resolved, "fill-opacity")) != null) ? (t21512_p! * (opacity ?? 1.0)) : opacity;
		return ((layer != null) && (layer! > 0.0)) && (layer! < 1.0);
	}

	void writeResolvedStartTag(SvgWriterAttributeOutput styles, CssElement node, int depth, String name, ViewportClip? clip, bool selfClosing) {
		ResolvedAttributes resolved = styles.Resolved;
		List<Uint16List?> transform_a = List<Uint16List?>.filled(1, null);
		Int32List transform_o = Int32List(1);
		Int32List transform_n = Int32List(1);
		Affine? t21513_p = null;
		Affine own = (resolved.tryGet("transform", transform_a, transform_o, transform_n) && ((t21513_p = Affine.parse(transform_a[0]!, transform_o[0], transform_n[0])) != null)) ? t21513_p! : Affine.identity;
		(double, double, double, double)? t21514_p = null;
		styles.Matrices[depth] = (depth > 0) ? styles.Matrices[depth - 1]!.then(own) : (((t21514_p = resolved.viewBox()) != null) ? Affine.translate(-t21514_p!.$1, -t21514_p!.$2) : Affine.identity);
		if (name == "marker") {
			RecordedMarker marker = styles.readMarker(node);
			if (node.ownsStyle) {
				styles.MarkerStyles.add(node.style!);
				node.ownsStyle = false;
			}
			if (styles.Unresolved.contains(marker.id)) {
				throw StateError("The marker '${marker.id}' follows an element that names it, so the attribute output cannot draw it there.");
			}
			dictionaryTryAdd(styles.Markers, marker.id, marker);
			styles.RecordingDepth = depth;
			styles.RecordingTarget = styles.target;
			this.retarget(styles, marker.content);
			return;
		}
		styles.Uses[depth] = SvgWriter.readMarkerUse(styles, node, resolved);
		if (depth == 0) {
			resolved.sizeToViewBox();
		}
		if (((depth == 0) && (!node.hasAttribute("viewBox"))) && (node.hasAttribute("width") || node.hasAttribute("height"))) {
			if (!node.hasAttribute("width")) {
				resolved.addStringCharSpan("width", chars("300"), 0, 3);
			}
			if (!node.hasAttribute("height")) {
				resolved.addStringCharSpan("height", chars("150"), 0, 3);
			}
		}
		if ((name == "text") || (name == "tspan")) {
			String t21515_p;
			bool inner = ((name == "tspan") && (depth > 0)) && (((t21515_p = styles.OutputNames[depth - 1]!) == "tspan") || (t21515_p == ""));
			styles.text.place(node, resolved, styles.HoldsText, inner ? Affine.identity : styles.Matrices[depth]!);
			if (inner) {
				for (int i = 0; i < resolved.count; i++) {
					String attribute = resolved.name(i);
					if ((!((attribute == "class") || (attribute == "id"))) && (!SvgValues.isDataOrAriaName(chars(attribute), 0, attribute.length))) {
						throw StateError("The attribute output cannot draw a tspan with '${attribute}' inside a tspan.");
					}
				}
				styles.OutputNames[depth] = "";
				return;
			}
		}
		if (clip != null) {
			String id = "${this._rootId ?? ""}-viewport-${++styles.ClipCount}";
			this.writeByteSpan(Int32List.fromList([60, 99, 108, 105, 112, 80, 97, 116, 104]), 0, 9);
			this.writeRawAttribute("id", chars(id), 0, id.length, false);
			this.writeByteSpan(Int32List.fromList([62, 60, 114, 101, 99, 116]), 0, 6);
			this.writeRawNumber("x", clip!.x);
			this.writeRawNumber("y", clip!.y);
			this.writeRawNumber("width", clip!.width);
			this.writeRawNumber("height", clip!.height);
			this.writeByteSpan(Int32List.fromList([47, 62, 60, 47, 99, 108, 105, 112, 80, 97, 116, 104, 62]), 0, 13);
			resolved.addStringCharSpan("clip-path", chars("url(#${id})"), 0, "url(#${id})".length);
		}
		this.writeByteSpan(Int32List.fromList([60]), 0, 1);
		this.writeAscii(name);
		if (depth == 0) {
			this.writeByteSpan(Int32List.fromList([32, 120, 109, 108, 110, 115, 61, 34, 104, 116, 116, 112, 58, 47, 47, 119, 119, 119, 46, 119, 51, 46, 111, 114, 103, 47, 50, 48, 48, 48, 47, 115, 118, 103, 34]), 0, 35);
		}
		for (int i = 0; i < resolved.count; i++) {
			String attribute = resolved.name(i);
			(Uint16List, int, int) value_r = resolved.value(i);
			Uint16List value_a = value_r.$1;
			int value_o = value_r.$2;
			int value_n = value_r.$3;
			if ((!SvgValues.AttributeOutputAttributes.contains(attribute)) && (!SvgValues.isDataOrAriaName(chars(attribute), 0, attribute.length))) {
				throw StateError("The attribute output would write '${attribute}', which flutter_svg does not draw.");
			}
			if (!SvgValues.isAllowedValueStringCharSpan(attribute, value_a, value_o, value_n)) {
				throw StateError("The attribute output gave '${attribute}' a value SvgWriter does not write.");
			}
			this.writeRawAttribute(attribute, value_a, value_o, value_n, depth == 0);
		}
		this.writeByteSpan(selfClosing ? (Int32List.fromList([47, 62])) : (Int32List.fromList([62])), 0, selfClosing ? 2 : 1);
		styles.TextPending |= name == "text";
	}

	static SvgWriterMarkerUse? readMarkerUse(SvgWriterAttributeOutput styles, CssElement node, ResolvedAttributes resolved) {
		String? markerId(SvgWriterAttributeOutput styles, CssElement node, String name) {
			List<Uint16List?> reference_a = List<Uint16List?>.filled(1, null);
			Int32List reference_o = Int32List(1);
			Int32List reference_n = Int32List(1);
			if (((!node.tryAttribute(name, reference_a, reference_o, reference_n)) || (!CharSpan.startsWithCharSpanCharSpan(reference_a[0]!, reference_o[0], reference_n[0], chars("url(#"), 0, 5))) || (!CharSpan.endsWithCharSpanChar(reference_a[0]!, reference_o[0], reference_n[0], 41))) {
				return null;
			}
			Uint16List id_a = reference_a[0]!;
			int id_o = reference_o[0] + 5;
			int id_n = (reference_n[0] - 1) - 5;
			List<String?> actual = List<String?>.filled(1, null);
			Map<String, RecordedMarker> t21516_c = styles.Markers;
			String t21517_k = String.fromCharCodes(id_a, id_o, id_o + id_n);
			bool t21518_f = dictionaryTryGetValue<String, RecordedMarker>(t21516_c, t21517_k, List<RecordedMarker?>.filled(1, null), null);
			actual[0] = t21518_f ? t21517_k : null;
			return t21518_f ? actual[0]! : (String.fromCharCodes(id_a, id_o, id_o + id_n));
		}
		double coordinate(CssElement node, String name) {
			List<Uint16List?> text_a = List<Uint16List?>.filled(1, null);
			Int32List text_o = Int32List(1);
			Int32List text_n = Int32List(1);
			Float64List value = Float64List(1);
			return ((node.tryAttribute(name, text_a, text_o, text_n) && (doubleTryParseSpan(text_a[0]!, text_o[0], text_n[0], 167, value))) && value[0].isFinite) ? value[0] : 0.0;
		}
		String? start = markerId(styles, node, "marker-start");
		String? end = markerId(styles, node, "marker-end");
		if ((start == null) && (end == null)) {
			return null;
		}
		List<Uint16List?> d_a = List<Uint16List?>.filled(1, null);
		Int32List d_o = Int32List(1);
		Int32List d_n = Int32List(1);
		List<Uint16List?> points_a = List<Uint16List?>.filled(1, null);
		Int32List points_o = Int32List(1);
		Int32List points_n = Int32List(1);
		String t21519_s;
		MarkerEnds? ends = ((t21519_s = node.name) == "path") ? (node.tryAttribute("d", d_a, d_o, d_n) ? MarkerEnds.path(d_a[0]!, d_o[0], d_n[0]) : null) : ((t21519_s == "line") ? MarkerEnds.line(coordinate(node, "x1"), coordinate(node, "y1"), coordinate(node, "x2"), coordinate(node, "y2")) : ((t21519_s == "polyline") ? (node.tryAttribute("points", points_a, points_o, points_n) ? MarkerEnds.polyline(points_a[0]!, points_o[0], points_n[0]) : null) : (throw StateError("The attribute output draws the markers of a path, line or polyline, not of <${node.name}>."))));
		String? opacity = null;
		for (int i = 0; i < resolved.count; i++) {
			String attribute = resolved.name(i);
			bool t21524_b = attribute == "display";
			if (t21524_b) {
				(Uint16List, int, int) t21523_r = resolved.value(i);
				Uint16List t21520_a = t21523_r.$1;
				int t21521_o = t21523_r.$2;
				int t21522_n = t21523_r.$3;
				t21524_b = CharSpan.sequenceEqual(t21520_a, t21521_o, t21522_n, chars("none"), 0, 4);
			}
			if (t21524_b) {
				return null;
			}
			if (attribute == "opacity") {
				(Uint16List, int, int) t21528_r = resolved.value(i);
				Uint16List t21525_a = t21528_r.$1;
				int t21526_o = t21528_r.$2;
				int t21527_n = t21528_r.$3;
				opacity = String.fromCharCodes(t21525_a, t21526_o, t21526_o + t21527_n);
			}
		}
		List<String?> t21529_a = <String?>[start, end];
		int t21530_o = 0;
		int t21531_n = 2;
		for (int t21532_i = 0; t21532_i < t21531_n; t21532_i++) {
			String? id = t21529_a[t21530_o + t21532_i];
			{
				if ((id != null) && (!styles.Markers.containsKey(id!))) {
					styles.Unresolved.add(id!);
				}
			}
		}
		String width = node.style!.writtenStrokeWidth ?? "1";
		Float64List strokeWidth = Float64List(1);
		if (!(doubleTryParse(width, 167, strokeWidth))) {
			throw StateError("The attribute output cannot scale a marker by the stroke-width '${width}'.");
		}
		return (ends != null) ? (SvgWriterMarkerUse.ofStringStringMarkerEndsDoubleStringStringComputedStyle(start, end, ends!, strokeWidth[0], node.attributeText("transform"), opacity, node.parent!.style!)) : null;
	}

	void writeMarkerShapes(SvgWriterAttributeOutput styles, SvgWriterMarkerUse use, bool atStart) {
		List<RecordedMarker?> marker = List<RecordedMarker?>.filled(1, null);
		String? id = null;
		if ((((id = atStart ? use.start : use.end) == null) || (!(dictionaryTryGetValue<String, RecordedMarker>(styles.Markers, id!, marker, null)))) || (marker[0]!.content.writtenCount == 0)) {
			return;
		}
		CssDocument values = styles.Elements;
		int mark = values.length;
		if (!marker[0]!.appendTransform(values, use.ends, atStart, use.strokeWidth, use.transform)) {
			return;
		}
		int transform_1 = mark;
		int transform_2 = values.length - mark;
		int clipStart = values.append(chars("url(#"), 0, 5);
		values.append(chars(this._rootId ?? ""), 0, (this._rootId ?? "").length);
		values.append(chars("-marker-clip-"), 0, 13);
		int count_n = 11;
		int count_o = stack.allocU16(count_n);
		Uint16List count_a = stack.u16;
		final count_ma = count_a;
		final count_mo = count_o;
		try {
			Int32List shared = Int32List(1);
			shared[0] = 0;
			bool written = (this._compact != null) && (dictionaryTryGetValue<String, int>(this._compact!.markerClips, id!, shared, 0));
			int number = written ? shared[0] : (++styles.ClipCount);
			if (this._compact != null) {
				dictionaryTryAdd(this._compact!.markerClips, id!, number);
			}
			Int32List digits = Int32List(1);
			NumberFormat.tryFormatIntCharSpanOutInt(number, count_a, count_o, count_n, digits);
			values.append(count_a, count_o, digits[0]);
			values.append(chars(")"), 0, 1);
			int clip_1 = clipStart;
			int clip_2 = values.length - clipStart;
			if (!written) {
				this.writeByteSpan(Int32List.fromList([60, 99, 108, 105, 112, 80, 97, 116, 104]), 0, 9);
				int t21537_p = values.span(clipStart + "url(#".length, clip_2 - "url(#)".length);
				Uint16List t21534_a = values._chars;
				int t21535_o = t21537_p ~/ 67108864;
				int t21536_n = t21537_p % 67108864;
				this.writeRawAttribute("id", t21534_a, t21535_o, t21536_n, false);
				this.writeByteSpan(Int32List.fromList([62, 60, 114, 101, 99, 116]), 0, 6);
				this.writeRawNumber("x", marker[0]!.clip.x);
				this.writeRawNumber("y", marker[0]!.clip.y);
				this.writeRawNumber("width", marker[0]!.clip.width);
				this.writeRawNumber("height", marker[0]!.clip.height);
				this.writeByteSpan(Int32List.fromList([47, 62, 60, 47, 99, 108, 105, 112, 80, 97, 116, 104, 62]), 0, 13);
			}
			this.writeByteSpan(Int32List.fromList([60, 103]), 0, 2);
			ResolvedAttributes attributes = styles.Resolved;
			attributes.clear();
			attributes.addStringTupleIntInt("transform", (transform_1, transform_2));
			attributes.addStringTupleIntInt("clip-path", (clip_1, clip_2));
			String? opacity = null;
			if ((opacity = use.opacity) != null) {
				attributes.addStringCharSpan("opacity", chars(opacity!), 0, opacity!.length);
			}
			AttributeStyles.restore(marker[0]!.style, use.context, attributes);
			for (int i = 0; i < attributes.count; i++) {
				String attribute = attributes.name(i);
				(Uint16List, int, int) value_r = attributes.value(i);
				Uint16List value_a = value_r.$1;
				int value_o = value_r.$2;
				int value_n = value_r.$3;
				if (!SvgValues.isAllowedValueStringCharSpan(attribute, value_a, value_o, value_n)) {
					throw StateError("The attribute output gave '${attribute}' a value SvgWriter does not write.");
				}
				this.writeRawAttribute(attribute, value_a, value_o, value_n, false);
			}
			this.writeByteSpan(Int32List.fromList([62]), 0, 1);
			int t21542_p = marker[0]!.content.writtenSpan;
			Int32List t21539_a = marker[0]!.content._buffer;
			int t21540_o = t21542_p ~/ 67108864;
			int t21541_n = t21542_p % 67108864;
			this.writeByteSpan(t21539_a, t21540_o, t21541_n);
			this.writeByteSpan(Int32List.fromList([60, 47, 103, 62]), 0, 4);
			values.truncate(mark);
		} finally {
			stack.freeU16(count_ma, count_mo);
		}
	}

	void writeRawNumber(String name, double value) {
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t21543_s = JsNumber.format(value, text_a, text_o, text_n);
			this.writeRawAttribute(name, text_a, text_o, t21543_s, false);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	void releaseRoot(SvgWriterAttributeOutput styles) {
		if (!styles.RootWaiting) {
			return;
		}
		styles.RootWaiting = false;
		this.retarget(styles, styles.document);
		this.writeStyledStartTag(styles, 0, false);
		int t21547_p = styles.Waiting!.writtenSpan;
		Int32List t21544_a = styles.Waiting!._buffer;
		int t21545_o = t21547_p ~/ 67108864;
		int t21546_n = t21547_p % 67108864;
		styles.document.write(t21544_a, t21545_o, t21546_n);
		styles.Waiting!.reset();
	}

	void retarget(SvgWriterAttributeOutput styles, PooledBufferWriter target) {
		styles.target = target;
		this._output = target;
	}

	void writeStyledImage(SvgWriterAttributeOutput styles, String href, double width, double height, String transform) {
		this.releaseRoot(styles);
		this.closeStartTag();
		CssElement image = styles.Elements.element("image", styles.Nodes[this._depth - 1]!);
		image.complete();
		image.end();
		if (styles.SkipDepth >= 0) {
			return;
		}
		if (this._compact != null) {
			this._compact!.keep(this._depth - 1);
		}
		this.writeByteSpan(Int32List.fromList([60, 105, 109, 97, 103, 101]), 0, 6);
		this.writeRawAttribute("href", chars(href), 0, href.length, false);
		this.writeRawNumber("width", width);
		this.writeRawNumber("height", height);
		this.writeRawAttribute("preserveAspectRatio", chars("none"), 0, 4, false);
		this.writeRawAttribute("transform", chars(transform), 0, transform.length, false);
		this.writeByteSpan(Int32List.fromList([47, 62]), 0, 2);
	}

	void writeRawAttribute(String name, Uint16List value_a, int value_o, int value_n, bool root) {
		this.writeByteSpan(Int32List.fromList([32]), 0, 1);
		this.writeAscii(name);
		this.writeByteSpan(Int32List.fromList([61, 34]), 0, 2);
		Uint16List t21552_a;
		int t21553_o;
		int t21554_n;
		if (this._compact == null) {
			t21552_a = value_a;
			t21553_o = value_o;
			t21554_n = value_n;
		} else {
			(Uint16List, int, int) t21551_r = this._compact!.value(name, value_a, value_o, value_n, root);
			Uint16List t21548_a = t21551_r.$1;
			int t21549_o = t21551_r.$2;
			int t21550_n = t21551_r.$3;
			t21552_a = t21548_a;
			t21553_o = t21549_o;
			t21554_n = t21550_n;
		}
		this.writeEscaped(t21552_a, t21553_o, t21554_n, SvgWriter.AttributeEscapes);
		this.writeByteSpan(Int32List.fromList([34]), 0, 1);
	}

	void writeByteSpan(Int32List bytes_a, int bytes_o, int bytes_n) {
		this._output.write(bytes_a, bytes_o, bytes_n);
	}

	void writeAscii(String text) {
		int span_p = this._output.getSpan(text.length);
		Int32List span_a = this._output._buffer;
		int span_o = span_p ~/ 67108864;
		int span_n = span_p % 67108864;
		for (int i = 0; i < text.length; i++) {
			span_a[span_o + i] = text.codeUnitAt(i) & 0xFF;
		}
		this._output.advance(text.length);
	}

	void writeEscaped(Uint16List text_a, int text_o, int text_n, SearchValues escapes) {
		while (true) {
			int at = SearchValues.indexOfAny(text_a, text_o, text_n, escapes);
			this.writeUtf8(text_a, text_o, (at < 0) ? text_n : at);
			if (at < 0) {
				return;
			}
			SvgWriterFragmentRecording? recording = null;
			SvgWriterOutputMode? t21555_p;
			if ((((recording = ((t21555_p = this._mode) is SvgWriterFragmentRecording) ? (t21555_p as SvgWriterFragmentRecording?) : null) != null) && (recording!.holes != null)) && (text_a[text_o + at] == "\u0001".codeUnitAt(0))) {
				recording!.holes!.add(this._output.writtenCount);
			} else {
				(Int32List, int, int) t21559_r = SvgWriter.entity(text_a[text_o + at]);
				Int32List t21556_a = t21559_r.$1;
				int t21557_o = t21559_r.$2;
				int t21558_n = t21559_r.$3;
				this.writeByteSpan(t21556_a, t21557_o, t21558_n);
			}
			int t21560_o = text_o + (at + 1);
			int t21561_n = text_n - (at + 1);
			text_a = text_a;
			text_o = t21560_o;
			text_n = t21561_n;
		}
	}

	void writeUtf8(Uint16List text_a, int text_o, int text_n) {
		if (!(text_n == 0)) {
			int span_p = this._output.getSpan(Utf8Encoding.uTF8.getMaxByteCount(text_n));
			Int32List span_a = this._output._buffer;
			int span_o = span_p ~/ 67108864;
			int span_n = span_p % 67108864;
			this._output.advance(Utf8Encoding.uTF8.getBytesCharSpanByteSpan(text_a, text_o, text_n, span_a, span_o, span_n));
		}
	}

	static (Int32List, int, int) entity(int c) {
		return ((c == 38) ? (Int32List.fromList([38, 97, 109, 112, 59])) : ((c == 60) ? (Int32List.fromList([38, 108, 116, 59])) : ((c == 62) ? (Int32List.fromList([38, 103, 116, 59])) : ((c == 34) ? (Int32List.fromList([38, 113, 117, 111, 116, 59])) : ((c == 9) ? (Int32List.fromList([38, 35, 57, 59])) : ((c == 10) ? (Int32List.fromList([38, 35, 49, 48, 59])) : ((c == 13) ? (Int32List.fromList([38, 35, 49, 51, 59])) : (Int32List.fromList([239, 191, 189])))))))), 0, (c == 38) ? 5 : ((c == 60) ? 4 : ((c == 62) ? 4 : ((c == 34) ? 6 : ((c == 9) ? 4 : ((c == 10) ? 5 : ((c == 13) ? 5 : 3)))))));
	}

	static String escapes(String markup) {
		StringBuffer builder = StringBuffer(markup ?? "");
		for (int c = 0; c < 32; c++) {
			int t21562_p;
			if (!((((t21562_p = c) == 9) || (t21562_p == 10)) || (t21562_p == 13))) {
				(builder..writeCharCode(c));
			}
		}
		return ((builder..writeCharCode(65534))..writeCharCode(65535)).toString();
	}

	void initOfPooledBufferWriterSvgScratch(PooledBufferWriter output, SvgScratch? scratch) {
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		this._output = output;
		this._elements = (scratch == null) ? (List<SvgName?>.filled(16, null)) : scratch!.svgElements;
		this._attributes = (scratch == null) ? (List<SvgName?>.filled(16, null)) : scratch!.svgAttributes;
		this._value = (scratch == null) ? (Uint16List.fromList([])) : scratch!.svgValue;
	}
}
