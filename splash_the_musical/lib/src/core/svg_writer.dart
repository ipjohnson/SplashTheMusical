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
			int t22332_b = math.max(length, math.max(64, this._value.length * 2));
			if (t22332_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._value.length != t22332_b) {
				Uint16List t22333_resized = Uint16List(t22332_b);
				t22333_resized.setRange(0, (t22332_b < this._value.length) ? t22332_b : this._value.length, this._value, 0);
				this._value = t22333_resized;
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
		int t22337_p = buffer.writtenSpan;
		Int32List t22334_a = buffer._buffer;
		int t22335_o = t22337_p ~/ 67108864;
		int t22336_n = t22337_p % 67108864;
		return Utf8Encoding.uTF8.getStringByteSpan(t22334_a, t22335_o, t22336_n);
	}

	bool get writesFragments {
		return (!(this._mode is SvgWriterAttributeOutput)) && (this._compact == null);
	}

	bool get writesAnimation {
		return !(this._mode is SvgWriterAttributeOutput);
	}

	bool get recordsLayers {
		SvgWriterOutputMode? t22340_p;
		return ((t22340_p = this._mode) is SvgWriterAttributeOutput) && ((t22340_p as SvgWriterAttributeOutput).Layers != null);
	}

	bool takesAttribute(String name) {
		SvgName svgName = SvgName.of(name);
		return svgName.isDataOrAria || ((this._mode is SvgWriterAttributeOutput) ? (svgName.isAttributeOutputAttribute || svgName.isFoldedAttribute) : svgName.isWriterAttribute);
	}

	void beginLayer(String id) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t22343_p;
		if (((styles = ((t22343_p = this._mode) is SvgWriterAttributeOutput) ? (t22343_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.begin(id);
		}
	}

	void beginMessageLayer(int number) {
		this.beginNumberedLayer("msg:", number);
	}

	void beginNumberedLayer(String prefix, int number) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t22345_p;
		if (((styles = ((t22345_p = this._mode) is SvgWriterAttributeOutput) ? (t22345_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.begin("${prefix}${number.toString()}");
		}
	}

	void endLayer() {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t22347_p;
		if (((styles = ((t22347_p = this._mode) is SvgWriterAttributeOutput) ? (t22347_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.end();
		}
	}

	void beginEffect(bool apart) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t22349_p;
		if (((styles = ((t22349_p = this._mode) is SvgWriterAttributeOutput) ? (t22349_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
			layers!.beginEffect(apart);
		}
	}

	void endEffect(bool apart) {
		SvgWriterAttributeOutput? styles = null;
		LayerRecording? layers = null;
		SvgWriterOutputMode? t22351_p;
		if (((styles = ((t22351_p = this._mode) is SvgWriterAttributeOutput) ? (t22351_p as SvgWriterAttributeOutput?) : null) != null) && ((layers = styles!.Layers) != null)) {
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
		int t22356_p = buffer.writtenSpan;
		Int32List t22353_a = buffer._buffer;
		int t22354_o = t22356_p ~/ 67108864;
		int t22355_n = t22356_p % 67108864;
		return ScopedMarkup(t22353_a.sublist(t22354_o + start, (t22354_o + start) + (t22355_n - start)), offsets);
	}

	void writeFragment(ScopedMarkup fragment, String svgId) {
		if (fragment == null) {
			throw ArgumentError("ArgumentNullException: fragment");
		}
		if (svgId == null) {
			throw ArgumentError("ArgumentNullException: svgId");
		}
		String t22357_p;
		if (((!this.writesFragments) || (this._depth == 0)) || (((t22357_p = this._elements[this._depth - 1]!.text) == "title") || (t22357_p == "desc"))) {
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
		SvgWriterOutputMode? t22358_p;
		if (((!(((t22358_p = this._mode) is SvgWriterFragmentRecording) && ((t22358_p as SvgWriterFragmentRecording).holes != null))) && (!SearchValues.containsAny(chars(svgId), 0, svgId.length, escapes))) && Ascii.isValidCharSpan(chars(svgId), 0, svgId.length)) {
			int length = text_n + (markup.holes.length * svgId.length);
			int destination_p = this._output.getSpan(length);
			Int32List destination_a = this._output._buffer;
			int destination_o = destination_p ~/ 67108864;
			int destination_n = destination_p % 67108864;
			int at = 0;
			Int32List t22360_a = markup.holes;
			int t22361_o = 0;
			int t22362_n = markup.holes.length;
			for (int t22363_i = 0; t22363_i < t22362_n; t22363_i++) {
				int offset = t22360_a[t22361_o + t22363_i];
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
		Int32List t22364_a = markup.holes;
		int t22365_o = 0;
		int t22366_n = markup.holes.length;
		for (int t22367_i = 0; t22367_i < t22366_n; t22367_i++) {
			int offset = t22364_a[t22365_o + t22367_i];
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
		String t22368_p;
		if ((this._depth > 0) && (((t22368_p = this._elements[this._depth - 1]!.text) == "title") || (t22368_p == "desc"))) {
			throw StateError("<${this._elements[this._depth - 1]!.toString()}> holds only text.");
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t22369_p;
		if ((styles = ((t22369_p = this._mode) is SvgWriterAttributeOutput) ? (t22369_p as SvgWriterAttributeOutput?) : null) != null) {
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
			int t22370_b = this._depth * 2;
			if (t22370_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t22370_b) {
				List<SvgName?> t22371_resized = List<SvgName?>.filled(t22370_b, null);
				t22371_resized.setRange(0, (t22370_b < this._elements.length) ? t22370_b : this._elements.length, this._elements, 0);
				this._elements = t22371_resized;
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
		SvgName t22372_b = SvgName.of(name);
		(Uint16List, int, int) t22376_r = value.text;
		Uint16List t22373_a = t22376_r.$1;
		int t22374_o = t22376_r.$2;
		int t22375_n = t22376_r.$3;
		this.writeAttributeSvgNameCharSpan(t22372_b, t22373_a, t22374_o, t22375_n);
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
		SvgWriterOutputMode? t22377_p;
		if ((styles = ((t22377_p = this._mode) is SvgWriterAttributeOutput) ? (t22377_p as SvgWriterAttributeOutput?) : null) != null) {
			int room_p = styles!.Elements.room(math.max(length, 64));
			Uint16List room_a = styles!.Elements._chars;
			int room_o = room_p ~/ 67108864;
			int room_n = room_p % 67108864;
			while (!value.tryFormat(room_a, room_o, room_n, written)) {
				int t22381_p = styles!.Elements.room(room_n + 64);
				Uint16List t22378_a = styles!.Elements._chars;
				int t22379_o = t22381_p ~/ 67108864;
				int t22380_n = t22381_p % 67108864;
				room_a = t22378_a;
				room_o = t22379_o;
				room_n = t22380_n;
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
			int t22382_s = JsNumber.format(value, text_a, text_o, text_n);
			this.writeAttributeSvgNameCharSpan(name, text_a, text_o, t22382_s);
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	void writeAttributeSvgNameSvgValueHandler(SvgName name, SvgValueHandler value) {
		(Uint16List, int, int) t22386_r = value.text;
		Uint16List t22383_a = t22386_r.$1;
		int t22384_o = t22386_r.$2;
		int t22385_n = t22386_r.$3;
		this.writeAttributeSvgNameCharSpan(name, t22383_a, t22384_o, t22385_n);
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
		SvgWriterOutputMode? t22387_p;
		if ((styles = ((t22387_p = this._mode) is SvgWriterAttributeOutput) ? (t22387_p as SvgWriterAttributeOutput?) : null) != null) {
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
			int t22388_b = this._depth * 2;
			if (t22388_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t22388_b) {
				List<SvgName?> t22389_resized = List<SvgName?>.filled(t22388_b, null);
				t22389_resized.setRange(0, (t22388_b < this._elements.length) ? t22388_b : this._elements.length, this._elements, 0);
				this._elements = t22389_resized;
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
		Uint16List t22391_a;
		int t22392_o;
		int t22393_n;
		if (StringIgnoreCase.startsWithIgnoreCase(href, "http://")) {
			t22391_a = chars(href);
			t22392_o = 7;
			t22393_n = href.length - 7;
		} else {
			bool t22390_t = StringIgnoreCase.startsWithIgnoreCase(href, "https://");
			t22391_a = t22390_t ? chars(href) : (Uint16List.fromList([]));
			t22392_o = t22390_t ? 8 : 0;
			t22393_n = t22390_t ? (href.length - 8) : 0;
		}
		Uint16List rest_a = t22391_a;
		int rest_o = t22392_o;
		int rest_n = t22393_n;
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
		String t22394_l = text;
		int t22395_n = t22394_l.length;
		for (int t22396_i = 0; t22396_i < t22395_n; t22396_i++) {
			int c = t22394_l.codeUnitAt(t22396_i);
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
		SvgWriterOutputMode? t22397_p;
		if ((styles = ((t22397_p = this._mode) is SvgWriterAttributeOutput) ? (t22397_p as SvgWriterAttributeOutput?) : null) != null) {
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
		SvgWriterOutputMode? t22398_p;
		if ((styles = ((t22398_p = this._mode) is SvgWriterAttributeOutput) ? (t22398_p as SvgWriterAttributeOutput?) : null) != null) {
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
		SvgWriterOutputMode? t22399_p = null;
		if ((this._depth == 0) && ((document = ((t22399_p = this._mode) is SvgWriterDocumentCopy) ? (t22399_p as SvgWriterDocumentCopy?) : null) != null)) {
			document!.copy();
		}
	}

	void writeStyleIEnumerable(List<CssRule> rules) {
		if (rules == null) {
			throw ArgumentError("ArgumentNullException: rules");
		}
		this.checkStyle();
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t22400_p;
		if ((styles = ((t22400_p = this._mode) is SvgWriterAttributeOutput) ? (t22400_p as SvgWriterAttributeOutput?) : null) != null) {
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
		SvgWriterOutputMode? t22401_p;
		if ((attributes = ((t22401_p = this._mode) is SvgWriterAttributeOutput) ? (t22401_p as SvgWriterAttributeOutput?) : null) != null) {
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
		List<ScopedMarkup?> t22402_a = sheet.parts;
		int t22403_o = 0;
		int t22404_n = sheet.parts.length;
		for (int t22405_i = 0; t22405_i < t22404_n; t22405_i++) {
			ScopedMarkup part_ = t22402_a[t22403_o + t22405_i]!;
			{
				this.writeScoped(part_, id, SvgWriter.TextEscapes);
			}
		}
		if (own.length > 0) {
			Uint16List t22406_a = chars(SvgWriter.styleText(id, own));
			this.writeEscaped(t22406_a, 0, t22406_a.length, SvgWriter.TextEscapes);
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
		int t22410_p = buffer.writtenSpan;
		Int32List t22407_a = buffer._buffer;
		int t22408_o = t22410_p ~/ 67108864;
		int t22409_n = t22410_p % 67108864;
		return ScopedMarkup(t22407_a.sublist(t22408_o, t22408_o + t22409_n), offsets);
	}

	static bool hasDeclarations(List<CssStyleRule> rules) {
		List<CssStyleRule> t22411_l = rules;
		int t22412_n = t22411_l.length;
		for (int t22413_i = 0; t22413_i < t22412_n; t22413_i++) {
			CssStyleRule rule = t22411_l[t22413_i];
			{
				if (rule.declarations.length > 0) {
					return true;
				}
			}
		}
		return false;
	}

	static void appendStyle(StringBuffer css, String svgId, List<CssRule> rules, List<int>? holes) {
		List<CssRule> t22414_l = rules;
		int t22415_n = t22414_l.length;
		for (int t22416_i = 0; t22416_i < t22415_n; t22416_i++) {
			CssRule rule = t22414_l[t22416_i];
			{
				CssStyleRule? style = null;
				CssMediaRule? media = null;
				CssKeyframesRule? keyframes = null;
				CssRule t22417_s = rule;
				if (((style = t22417_s is CssStyleRule ? t22417_s as CssStyleRule : null) != null) && (style!.declarations.length > 0)) {
					SvgWriter.appendStyleRule(css, svgId, style!, holes);
				} else if (((media = t22417_s is CssMediaRule ? t22417_s as CssMediaRule : null) != null) && SvgWriter.hasDeclarations(media!.rules)) {
					(((css..write(media!.prelude ?? "")))..writeCharCode(123));
					List<CssStyleRule> t22418_l = media!.rules;
					int t22419_n = t22418_l.length;
					for (int t22420_i = 0; t22420_i < t22419_n; t22420_i++) {
						CssStyleRule style = t22418_l[t22420_i];
						{
							if (style.declarations.length > 0) {
								SvgWriter.appendStyleRule(css, svgId, style, holes);
							}
						}
					}
					(css..writeCharCode(125));
				} else if ((keyframes = t22417_s is CssKeyframesRule ? t22417_s as CssKeyframesRule : null) != null) {
					(((((css..write("@keyframes " ?? "")))..write(keyframes!.name ?? "")))..writeCharCode(123));
					List<(String, List<CssDeclaration>)> t22421_l = keyframes!.frames;
					int t22422_n = t22421_l.length;
					for (int t22423_i = 0; t22423_i < t22422_n; t22423_i++) {
						(String, List<CssDeclaration>) t22424_e = t22421_l[t22423_i];
						String frame = t22424_e.$1;
						List<CssDeclaration> declarations = t22424_e.$2;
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
					int t22425_o = text_o + (at + 1);
					int t22426_n = text_n - (at + 1);
					text_a = text_a;
					text_o = t22425_o;
					text_n = t22426_n;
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
		List<CssDeclaration> t22427_l = declarations;
		int t22428_n = t22427_l.length;
		for (int t22429_i = 0; t22429_i < t22428_n; t22429_i++) {
			CssDeclaration declaration = t22427_l[t22429_i];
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
			int t22430_b = this._attributeCount * 2;
			if (t22430_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._attributes.length != t22430_b) {
				List<SvgName?> t22431_resized = List<SvgName?>.filled(t22430_b, null);
				t22431_resized.setRange(0, (t22430_b < this._attributes.length) ? t22430_b : this._attributes.length, this._attributes, 0);
				this._attributes = t22431_resized;
			}
		}
		this._attributes[this._attributeCount++] = name;
		if ((this._compact != null) && (identical(name, SvgName.Id))) {
			this._compact!.setId(this._depth - 1, value_a, value_o, value_n);
		}
		SvgWriterAttributeOutput? styles = null;
		SvgWriterOutputMode? t22432_p;
		if ((styles = ((t22432_p = this._mode) is SvgWriterAttributeOutput) ? (t22432_p as SvgWriterAttributeOutput?) : null) != null) {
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
		Uint16List t22437_a;
		int t22438_o;
		int t22439_n;
		if (this._compact == null) {
			t22437_a = value_a;
			t22438_o = value_o;
			t22439_n = value_n;
		} else {
			(Uint16List, int, int) t22436_r = this._compact!.value(name.text, value_a, value_o, value_n, false);
			Uint16List t22433_a = t22436_r.$1;
			int t22434_o = t22436_r.$2;
			int t22435_n = t22436_r.$3;
			t22437_a = t22433_a;
			t22438_o = t22434_o;
			t22439_n = t22435_n;
		}
		this.writeEscaped(t22437_a, t22438_o, t22439_n, SvgWriter.AttributeEscapes);
		this.writeByteSpan(Int32List.fromList([34]), 0, 1);
		return (this._depth == 1) && (name.text == "id");
	}

	void closeStartTag() {
		if (this._startTagOpen) {
			this._startTagOpen = false;
			SvgWriterAttributeOutput? styles = null;
			SvgWriterOutputMode? t22440_p;
			if ((styles = ((t22440_p = this._mode) is SvgWriterAttributeOutput) ? (t22440_p as SvgWriterAttributeOutput?) : null) != null) {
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
			int t22441_b = this._depth * 2;
			if (t22441_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._elements.length != t22441_b) {
				List<SvgName?> t22442_resized = List<SvgName?>.filled(t22441_b, null);
				t22442_resized.setRange(0, (t22441_b < this._elements.length) ? t22441_b : this._elements.length, this._elements, 0);
				this._elements = t22442_resized;
			}
		}
		if (this._depth == styles.Nodes.length) {
			int t22443_b = this._depth * 2;
			if (t22443_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Nodes.length != t22443_b) {
				List<CssElement?> t22444_resized = List<CssElement?>.filled(t22443_b, null);
				t22444_resized.setRange(0, (t22443_b < styles.Nodes.length) ? t22443_b : styles.Nodes.length, styles.Nodes, 0);
				styles.Nodes = t22444_resized;
			}
			int t22445_b = this._depth * 2;
			if (t22445_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.OutputNames.length != t22445_b) {
				List<String?> t22446_resized = List<String?>.filled(t22445_b, null);
				t22446_resized.setRange(0, (t22445_b < styles.OutputNames.length) ? t22445_b : styles.OutputNames.length, styles.OutputNames, 0);
				styles.OutputNames = t22446_resized;
			}
			int t22447_b = this._depth * 2;
			if (t22447_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Uses.length != t22447_b) {
				List<SvgWriterMarkerUse?> t22448_resized = List<SvgWriterMarkerUse?>.filled(t22447_b, null);
				t22448_resized.setRange(0, (t22447_b < styles.Uses.length) ? t22447_b : styles.Uses.length, styles.Uses, 0);
				styles.Uses = t22448_resized;
			}
			int t22449_b = this._depth * 2;
			if (t22449_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Matrices.length != t22449_b) {
				List<Affine?> t22450_resized = List<Affine?>.filled(t22449_b, null);
				t22450_resized.setRange(0, (t22449_b < styles.Matrices.length) ? t22449_b : styles.Matrices.length, styles.Matrices, 0);
				styles.Matrices = t22450_resized;
			}
			int t22451_b = this._depth * 2;
			if (t22451_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (styles.Isolates.length != t22451_b) {
				List<bool> t22452_resized = List<bool>.filled(t22451_b, false);
				t22452_resized.setRange(0, (t22451_b < styles.Isolates.length) ? t22451_b : styles.Isolates.length, styles.Isolates, 0);
				styles.Isolates = t22452_resized;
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
			SvgWriterMarkerUse? t22453_p;
			if ((t22453_p = styles.Uses[depth]) != null) {
				styles.Uses[depth] = null;
				this.writeMarkerShapes(styles, t22453_p!, true);
				this.writeMarkerShapes(styles, t22453_p!, false);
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
		ComputedStyle? t22455_p = null;
		bool draws = (((((((name == "rect") || (name == "circle")) || (name == "ellipse")) || (name == "line")) || (name == "polyline")) || (name == "polygon")) || (name == "path")) && (!((((t22455_p = node.style) != null) && (t22455_p!.writtenFill == "none")) && (t22455_p!.writtenStroke == "none")));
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
		double? t22458_p;
		double? layer = ((t22458_p = opacityFn(resolved, "fill-opacity")) != null) ? (t22458_p! * (opacity ?? 1.0)) : opacity;
		return ((layer != null) && (layer! > 0.0)) && (layer! < 1.0);
	}

	void writeResolvedStartTag(SvgWriterAttributeOutput styles, CssElement node, int depth, String name, ViewportClip? clip, bool selfClosing) {
		ResolvedAttributes resolved = styles.Resolved;
		List<Uint16List?> transform_a = List<Uint16List?>.filled(1, null);
		Int32List transform_o = Int32List(1);
		Int32List transform_n = Int32List(1);
		Affine? t22459_p = null;
		Affine own = (resolved.tryGet("transform", transform_a, transform_o, transform_n) && ((t22459_p = Affine.parse(transform_a[0]!, transform_o[0], transform_n[0])) != null)) ? t22459_p! : Affine.identity;
		(double, double, double, double)? t22460_p = null;
		styles.Matrices[depth] = (depth > 0) ? styles.Matrices[depth - 1]!.then(own) : (((t22460_p = resolved.viewBox()) != null) ? Affine.translate(-t22460_p!.$1, -t22460_p!.$2) : Affine.identity);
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
			String t22461_p;
			bool inner = ((name == "tspan") && (depth > 0)) && (((t22461_p = styles.OutputNames[depth - 1]!) == "tspan") || (t22461_p == ""));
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
			Map<String, RecordedMarker> t22462_c = styles.Markers;
			String t22463_k = String.fromCharCodes(id_a, id_o, id_o + id_n);
			bool t22464_f = dictionaryTryGetValue<String, RecordedMarker>(t22462_c, t22463_k, List<RecordedMarker?>.filled(1, null), null);
			actual[0] = t22464_f ? t22463_k : null;
			return t22464_f ? actual[0]! : (String.fromCharCodes(id_a, id_o, id_o + id_n));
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
		String t22465_s;
		MarkerEnds? ends = ((t22465_s = node.name) == "path") ? (node.tryAttribute("d", d_a, d_o, d_n) ? MarkerEnds.path(d_a[0]!, d_o[0], d_n[0]) : null) : ((t22465_s == "line") ? MarkerEnds.line(coordinate(node, "x1"), coordinate(node, "y1"), coordinate(node, "x2"), coordinate(node, "y2")) : ((t22465_s == "polyline") ? (node.tryAttribute("points", points_a, points_o, points_n) ? MarkerEnds.polyline(points_a[0]!, points_o[0], points_n[0]) : null) : (throw StateError("The attribute output draws the markers of a path, line or polyline, not of <${node.name}>."))));
		String? opacity = null;
		for (int i = 0; i < resolved.count; i++) {
			String attribute = resolved.name(i);
			bool t22470_b = attribute == "display";
			if (t22470_b) {
				(Uint16List, int, int) t22469_r = resolved.value(i);
				Uint16List t22466_a = t22469_r.$1;
				int t22467_o = t22469_r.$2;
				int t22468_n = t22469_r.$3;
				t22470_b = CharSpan.sequenceEqual(t22466_a, t22467_o, t22468_n, chars("none"), 0, 4);
			}
			if (t22470_b) {
				return null;
			}
			if (attribute == "opacity") {
				(Uint16List, int, int) t22474_r = resolved.value(i);
				Uint16List t22471_a = t22474_r.$1;
				int t22472_o = t22474_r.$2;
				int t22473_n = t22474_r.$3;
				opacity = String.fromCharCodes(t22471_a, t22472_o, t22472_o + t22473_n);
			}
		}
		List<String?> t22475_a = <String?>[start, end];
		int t22476_o = 0;
		int t22477_n = 2;
		for (int t22478_i = 0; t22478_i < t22477_n; t22478_i++) {
			String? id = t22475_a[t22476_o + t22478_i];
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
				int t22483_p = values.span(clipStart + "url(#".length, clip_2 - "url(#)".length);
				Uint16List t22480_a = values._chars;
				int t22481_o = t22483_p ~/ 67108864;
				int t22482_n = t22483_p % 67108864;
				this.writeRawAttribute("id", t22480_a, t22481_o, t22482_n, false);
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
			int t22488_p = marker[0]!.content.writtenSpan;
			Int32List t22485_a = marker[0]!.content._buffer;
			int t22486_o = t22488_p ~/ 67108864;
			int t22487_n = t22488_p % 67108864;
			this.writeByteSpan(t22485_a, t22486_o, t22487_n);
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
			int t22489_s = JsNumber.format(value, text_a, text_o, text_n);
			this.writeRawAttribute(name, text_a, text_o, t22489_s, false);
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
		int t22493_p = styles.Waiting!.writtenSpan;
		Int32List t22490_a = styles.Waiting!._buffer;
		int t22491_o = t22493_p ~/ 67108864;
		int t22492_n = t22493_p % 67108864;
		styles.document.write(t22490_a, t22491_o, t22492_n);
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
		Uint16List t22498_a;
		int t22499_o;
		int t22500_n;
		if (this._compact == null) {
			t22498_a = value_a;
			t22499_o = value_o;
			t22500_n = value_n;
		} else {
			(Uint16List, int, int) t22497_r = this._compact!.value(name, value_a, value_o, value_n, root);
			Uint16List t22494_a = t22497_r.$1;
			int t22495_o = t22497_r.$2;
			int t22496_n = t22497_r.$3;
			t22498_a = t22494_a;
			t22499_o = t22495_o;
			t22500_n = t22496_n;
		}
		this.writeEscaped(t22498_a, t22499_o, t22500_n, SvgWriter.AttributeEscapes);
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
			SvgWriterOutputMode? t22501_p;
			if ((((recording = ((t22501_p = this._mode) is SvgWriterFragmentRecording) ? (t22501_p as SvgWriterFragmentRecording?) : null) != null) && (recording!.holes != null)) && (text_a[text_o + at] == "\u0001".codeUnitAt(0))) {
				recording!.holes!.add(this._output.writtenCount);
			} else {
				(Int32List, int, int) t22505_r = SvgWriter.entity(text_a[text_o + at]);
				Int32List t22502_a = t22505_r.$1;
				int t22503_o = t22505_r.$2;
				int t22504_n = t22505_r.$3;
				this.writeByteSpan(t22502_a, t22503_o, t22504_n);
			}
			int t22506_o = text_o + (at + 1);
			int t22507_n = text_n - (at + 1);
			text_a = text_a;
			text_o = t22506_o;
			text_n = t22507_n;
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
			int t22508_p;
			if (!((((t22508_p = c) == 9) || (t22508_p == 10)) || (t22508_p == 13))) {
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
