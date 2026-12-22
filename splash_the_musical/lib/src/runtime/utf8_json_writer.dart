// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

import 'array_buffer_writer.dart';
import 'char_surrogate.dart';
import 'double_to_string.dart';
import 'java_script_encoder.dart';
import 'json_writer_options.dart';
import 'memory_stream.dart';

final class Utf8JsonWriter {
	ArrayBufferWriter? _output = null;
	MemoryStream? _stream = null;
	late final JavaScriptEncoder _encoder;
	bool _indented = false;
	bool _skipValidation = false;
	int _maxDepth = 0;
	final List<bool> _objects = <bool>[];
	Int32List _buffer = Int32List(256);
	int _pending = 0;
	int _committed = 0;
	int _depth = 0;
	int _token = 0;
	bool _separate = false;
	bool _disposed = false;

	Utf8JsonWriter.ofArrayBufferWriter(ArrayBufferWriter bufferWriter) {
		this.initOfArrayBufferWriterJsonWriterOptions(bufferWriter, JsonWriterOptions());
	}

	Utf8JsonWriter.ofArrayBufferWriterJsonWriterOptions(ArrayBufferWriter bufferWriter, JsonWriterOptions options) {
		this.initOfArrayBufferWriterJsonWriterOptions(bufferWriter, options);
	}

	Utf8JsonWriter.ofMemoryStream(MemoryStream utf8Json) {
		this.initOfMemoryStreamJsonWriterOptions(utf8Json, JsonWriterOptions());
	}

	Utf8JsonWriter.ofMemoryStreamJsonWriterOptions(MemoryStream utf8Json, JsonWriterOptions options) {
		this.initOfMemoryStreamJsonWriterOptions(utf8Json, options);
	}

	int get bytesPending {
		return this._pending;
	}

	int get bytesCommitted {
		return this._committed;
	}

	int get currentDepth {
		return this._depth;
	}

	void flush() {
		this.ensureOpen();
		if (this._pending > 0) {
			if (this._output != null) {
				this._output!.write(this._buffer, 0, this._pending);
			} else {
				this._stream!.write(this._buffer, 0, this._pending);
			}
		}
		if (this._stream != null) {
			this._stream!.flush();
		}
		this._committed += this._pending;
		this._pending = 0;
	}

	void dispose() {
		if (this._disposed) {
			return;
		}
		this.flush();
		this._disposed = true;
	}

	void writeStartObject() {
		this.start(true);
	}

	void writeStartObjectString(String propertyName) {
		this.startNamed(propertyName, true);
	}

	void writeStartArray() {
		this.start(false);
	}

	void writeStartArrayString(String propertyName) {
		this.startNamed(propertyName, false);
	}

	void writeEndObject() {
		this.end(true);
	}

	void writeEndArray() {
		this.end(false);
	}

	void writePropertyName(String propertyName) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
	}

	void writeString(String propertyName, String? value) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
		if (value == null) {
			this.literal("null", 11);
		} else {
			this.quoted(value!, 7);
		}
	}

	void writeStringValue(String? value) {
		this.ensureOpen();
		this.beforeValue();
		if (value == null) {
			this.literal("null", 11);
		} else {
			this.quoted(value!, 7);
		}
	}

	void writeNumberStringInt(String propertyName, int value) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
		this.literal(value.toString(), 8);
	}

	void writeNumberStringLong(String propertyName, int value) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
		this.literal(value.toString(), 8);
	}

	void writeNumberStringDouble(String propertyName, double value) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		Utf8JsonWriter.ensureFinite(value);
		this.ensureOpen();
		this.name(propertyName);
		this.literal(DoubleToString.format(value), 8);
	}

	void writeNumberValueInt(int value) {
		this.ensureOpen();
		this.beforeValue();
		this.literal(value.toString(), 8);
	}

	void writeNumberValueLong(int value) {
		this.ensureOpen();
		this.beforeValue();
		this.literal(value.toString(), 8);
	}

	void writeNumberValueDouble(double value) {
		Utf8JsonWriter.ensureFinite(value);
		this.ensureOpen();
		this.beforeValue();
		this.literal(DoubleToString.format(value), 8);
	}

	void writeBoolean(String propertyName, bool value) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
		this.literal(value ? "true" : "false", value ? 9 : 10);
	}

	void writeBooleanValue(bool value) {
		this.ensureOpen();
		this.beforeValue();
		this.literal(value ? "true" : "false", value ? 9 : 10);
	}

	void writeNull(String propertyName) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.name(propertyName);
		this.literal("null", 11);
	}

	void writeNullValue() {
		this.ensureOpen();
		this.beforeValue();
		this.literal("null", 11);
	}

	void start(bool isObject) {
		this.ensureOpen();
		this.ensureDepth();
		if (!this._skipValidation) {
			if (this.inObject && (this._token != 5)) {
				throw StateError("Cannot write the start of an object or array without a property name. Current token type is '${Utf8JsonWriter.tokenName(this._token)}'.");
			}
			if (((!this.inObject) && (this._depth == 0)) && (this._token != 0)) {
				throw StateError("Cannot write the start of an object/array after a single JSON value or outside of an existing closed object/array. Current token type is '${Utf8JsonWriter.tokenName(this._token)}'.");
			}
		}
		if (this._separate) {
			this.byte_(44);
		}
		if ((this._indented && (this._token != 0)) && (this._token != 5)) {
			this.newLine(this._depth);
		}
		this.opened(isObject);
	}

	void startNamed(String propertyName, bool isObject) {
		if (propertyName == null) {
			throw ArgumentError("ArgumentNullException: propertyName");
		}
		this.ensureOpen();
		this.ensureDepth();
		this.name(propertyName);
		this.opened(isObject);
	}

	void opened(bool isObject) {
		this.byte_(isObject ? 123 : 91);
		this._separate = false;
		this._depth++;
		this._objects.add(isObject);
		this._token = isObject ? 1 : 3;
	}

	void end(bool isObject) {
		this.ensureOpen();
		int close = isObject ? 125 : 93;
		if ((!this._skipValidation) && (((this._objects.length == 0) || (this._token == 5)) || (this._objects[this._objects.length - 1] != isObject))) {
			throw StateError((this._token == 5) ? "'${String.fromCharCode(close)}' is invalid following a property name." : "'${String.fromCharCode(close)}' is invalid without a matching open.");
		}
		if ((this._indented && (this._token != 1)) && (this._token != 3)) {
			this.newLine((this._depth == 0) ? 0 : (this._depth - 1));
		}
		this.byte_(close);
		this._separate = true;
		if (this._depth != 0) {
			this._depth--;
		}
		if (this._objects.length > 0) {
			this._objects.removeAt(this._objects.length - 1);
		}
		this._token = isObject ? 2 : 4;
	}

	void beforeValue() {
		if (!this._skipValidation) {
			if (this.inObject && (this._token != 5)) {
				throw StateError("Cannot write a JSON value within an object without a property name. Current token type is '${Utf8JsonWriter.tokenName(this._token)}'.");
			}
			if (((!this.inObject) && (this._depth == 0)) && (this._token != 0)) {
				throw StateError("Cannot write a JSON value after a single JSON value or outside of an existing closed object/array. Current token type is '${Utf8JsonWriter.tokenName(this._token)}'.");
			}
		}
		if (this._separate) {
			this.byte_(44);
		}
		if ((this._indented && (this._token != 5)) && (this._token != 0)) {
			this.newLine(this._depth);
		} else if (this._indented && (this._token == 0)) {
			this.indent(this._depth);
		}
	}

	void name(String propertyName) {
		if ((!this._skipValidation) && ((!this.inObject) || (this._token == 5))) {
			throw StateError((this._token == 5) ? "Cannot write a JSON property name following another property name. A JSON value is missing." : "Cannot write a JSON property within an array or as the first JSON token. Current token type is '${Utf8JsonWriter.tokenName(this._token)}'.");
		}
		if (this._separate) {
			this.byte_(44);
		}
		if (this._indented && (this._token != 0)) {
			this.newLine(this._depth);
		} else if (this._indented) {
			this.indent(this._depth);
		}
		this.quoted(propertyName, 5);
		this.byte_(58);
		if (this._indented) {
			this.byte_(32);
		}
		this._separate = false;
	}

	bool get inObject {
		return (this._objects.length > 0) && this._objects[this._objects.length - 1];
	}

	void ensureOpen() {
		if (this._disposed) {
			throw StateError("ObjectDisposedException: Utf8JsonWriter");
		}
	}

	void ensureDepth() {
		if (this._depth >= this._maxDepth) {
			throw StateError("CurrentDepth (${this._depth}) is equal to or larger than the maximum allowed depth of ${this._maxDepth}. Cannot write the next JSON object or array.");
		}
	}

	static void ensureFinite(double value) {
		if (value.isNaN || value.isInfinite) {
			throw ArgumentError(".NET number values such as positive and negative infinity cannot be written as valid JSON. To make it work when using 'JsonSerializer', consider specifying 'JsonNumberHandling.AllowNamedFloatingPointLiterals' (see https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonnumberhandling).");
		}
	}

	static String tokenName(int token) {
		return (token == 1) ? "StartObject" : ((token == 2) ? "EndObject" : ((token == 3) ? "StartArray" : ((token == 4) ? "EndArray" : ((token == 5) ? "PropertyName" : ((token == 7) ? "String" : ((token == 8) ? "Number" : ((token == 9) ? "True" : ((token == 10) ? "False" : ((token == 11) ? "Null" : "None")))))))));
	}

	void literal(String text, int token) {
		this.room(text.length);
		for (int i = 0; i < text.length; i++) {
			this._buffer[this._pending] = text.codeUnitAt(i) & 0xFF;
			this._pending++;
		}
		this._separate = true;
		this._token = token;
	}

	void quoted(String text, int token) {
		this.byte_(34);
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			if ((CharSurrogate.isHighSurrogate(c) && ((i + 1) < text.length)) && CharSurrogate.isLowSurrogate(text.codeUnitAt(i + 1))) {
				this.escaped(c);
				this.escaped(text.codeUnitAt(i + 1));
				i++;
			} else if (CharSurrogate.isSurrogate(c)) {
				this.escaped(65533);
			} else if (this._encoder.escapes(c)) {
				this.escaped(c);
			} else if (c < 128) {
				this.byte_(c);
			} else if (c < 2048) {
				this.room(2);
				this._buffer[this._pending] = (192 | (c >> 6)) & 0xFF;
				this._buffer[this._pending + 1] = (128 | (c & 63)) & 0xFF;
				this._pending += 2;
			} else {
				this.room(3);
				this._buffer[this._pending] = (224 | (c >> 12)) & 0xFF;
				this._buffer[this._pending + 1] = (128 | ((c >> 6) & 63)) & 0xFF;
				this._buffer[this._pending + 2] = (128 | (c & 63)) & 0xFF;
				this._pending += 3;
			}
		}
		this.byte_(34);
		this._token = token;
		this._separate = token != 5;
	}

	void escaped(int c) {
		this.byte_(92);
		if (c == 8) {
			this.byte_(98);
			return;
		} else if (c == 9) {
			this.byte_(116);
			return;
		} else if (c == 10) {
			this.byte_(110);
			return;
		} else if (c == 12) {
			this.byte_(102);
			return;
		} else if (c == 13) {
			this.byte_(114);
			return;
		} else if (c == 92) {
			this.byte_(92);
			return;
		}
		if ((c == 34) && this._encoder.Relaxed) {
			this.byte_(34);
			return;
		}
		this.byte_(117);
		for (int shift = 12; shift >= 0; shift -= 4) {
			int digit = (c >> shift) & 15;
			this.byte_(((digit < 10) ? (48 + digit) : ((65 + digit) - 10)) & 0xFFFF);
		}
	}

	void newLine(int depth) {
		this.byte_(10);
		this.indent(depth);
	}

	void indent(int depth) {
		this.room(depth * 2);
		for (int i = 0; i < (depth * 2); i++) {
			this._buffer[this._pending] = 32;
			this._pending++;
		}
	}

	void byte_(int c) {
		this.room(1);
		this._buffer[this._pending] = c & 0xFF;
		this._pending++;
	}

	void room(int count) {
		if ((this._buffer.length - this._pending) >= count) {
			return;
		}
		int size = math.max(this._buffer.length * 2, this._pending + count);
		Int32List grown = Int32List(size);
		grown.setRange(0, this._pending, this._buffer, 0);
		this._buffer = grown;
	}

	void initOfArrayBufferWriterJsonWriterOptions(ArrayBufferWriter bufferWriter, JsonWriterOptions options) {
		if (bufferWriter == null) {
			throw ArgumentError("ArgumentNullException: bufferWriter");
		}
		this._output = bufferWriter;
		this._stream = null;
		this._encoder = options.encoder ?? JavaScriptEncoder.default_;
		this._indented = options.indented;
		this._skipValidation = options.skipValidation;
		this._maxDepth = (options.maxDepth == 0) ? 1000 : options.maxDepth;
	}

	void initOfMemoryStreamJsonWriterOptions(MemoryStream utf8Json, JsonWriterOptions options) {
		if (utf8Json == null) {
			throw ArgumentError("ArgumentNullException: utf8Json");
		}
		if (!utf8Json.canWrite) {
			throw ArgumentError("The stream is not writable.");
		}
		this._output = null;
		this._stream = utf8Json;
		this._encoder = options.encoder ?? JavaScriptEncoder.default_;
		this._indented = options.indented;
		this._skipValidation = options.skipValidation;
		this._maxDepth = (options.maxDepth == 0) ? 1000 : options.maxDepth;
	}
}
