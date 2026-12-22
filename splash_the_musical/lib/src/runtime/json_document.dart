// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'json_document_options.dart';
import 'json_element.dart';
import 'json_reader_options.dart';
import 'utf8_json_reader.dart';

final class JsonDocument {
	late final Int32List _data;
	final List<int> _types = <int>[];
	final List<int> _starts = <int>[];
	final List<int> _lengths = <int>[];
	final List<int> _ends = <int>[];
	bool _disposed = false;

	JsonDocument(Int32List utf8Json_a, int utf8Json_o, int utf8Json_n, JsonDocumentOptions options) {
		JsonReaderOptions readerOptions = JsonReaderOptions();
		readerOptions.commentHandling = options.commentHandling;
		readerOptions.maxDepth = (options.maxDepth == 0) ? 64 : options.maxDepth;
		readerOptions.allowTrailingCommas = options.allowTrailingCommas;
		Utf8JsonReader reader = Utf8JsonReader.ofByteSpanJsonReaderOptions(utf8Json_a, utf8Json_o, utf8Json_n, readerOptions.copy());
		List<int> open = <int>[];
		while (reader.read()) {
			int type = reader.tokenType;
			int row = this._types.length;
			this._types.add(type);
			this._starts.add(reader.valueStart);
			this._lengths.add(reader.valueLength);
			this._ends.add(row);
			if ((type == 1) || (type == 3)) {
				open.add(row);
			} else if ((type == 2) || (type == 4)) {
				this._ends[open[open.length - 1]] = row;
				open.removeAt(open.length - 1);
			}
		}
		this._data = reader.Data;
	}

	static JsonDocument parseStringJsonDocumentOptions(String json, JsonDocumentOptions options) {
		Int32List bytes = Int32List(json.length * 3);
		int count = 0;
		for (int i = 0; i < json.length; i++) {
			int unit = json.codeUnitAt(i);
			if (unit < 128) {
				bytes[count] = unit & 0xFF;
				count++;
			} else if (unit < 2048) {
				bytes[count] = (192 | (unit >> 6)) & 0xFF;
				bytes[count + 1] = (128 | (unit & 63)) & 0xFF;
				count += 2;
			} else if ((unit >= 55296) && (unit <= 57343)) {
				if ((((unit > 56319) || ((i + 1) >= json.length)) || (json.codeUnitAt(i + 1) < 56320)) || (json.codeUnitAt(i + 1) > 57343)) {
					throw ArgumentError("Cannot transcode invalid UTF-16 string to UTF-8 JSON text.");
				}
				int point = (65536 + ((unit - 55296) << 10)) + (json.codeUnitAt(i + 1) - 56320);
				bytes[count] = (240 | (point >> 18)) & 0xFF;
				bytes[count + 1] = (128 | ((point >> 12) & 63)) & 0xFF;
				bytes[count + 2] = (128 | ((point >> 6) & 63)) & 0xFF;
				bytes[count + 3] = (128 | (point & 63)) & 0xFF;
				count += 4;
				i++;
			} else {
				bytes[count] = (224 | (unit >> 12)) & 0xFF;
				bytes[count + 1] = (128 | ((unit >> 6) & 63)) & 0xFF;
				bytes[count + 2] = (128 | (unit & 63)) & 0xFF;
				count += 3;
			}
		}
		return JsonDocument(bytes, 0, count, options.copy());
	}

	static JsonDocument parseByteArrayJsonDocumentOptions(Int32List utf8Json, JsonDocumentOptions options) {
		return JsonDocument(utf8Json, 0, utf8Json.length, options.copy());
	}

	JsonElement get rootElement {
		this.refuseDisposed();
		return JsonElement.ofJsonDocumentInt(this, 0);
	}

	void dispose() {
		this._disposed = true;
	}

	int kindAt(int row) {
		this.refuseDisposed();
		int t22104_s = this._types[row];
		if (t22104_s == 1) {
			return 1;
		} else if (t22104_s == 3) {
			return 2;
		} else if (t22104_s == 7) {
			return 3;
		} else if (t22104_s == 8) {
			return 4;
		} else if (t22104_s == 9) {
			return 5;
		} else if (t22104_s == 10) {
			return 6;
		} else {
			return 7;
		}
	}

	int endOf(int row) {
		this.refuseDisposed();
		return this._ends[row];
	}

	String textAt(int row) {
		this.refuseDisposed();
		return Utf8JsonReader.text(this._data, this._starts[row], this._lengths[row], true, true)!;
	}

	double numberAt(int row) {
		this.refuseDisposed();
		return Utf8JsonReader.number(this._data, this._starts[row], this._lengths[row]);
	}

	void refuseDisposed() {
		if (this._disposed) {
			throw StateError("ObjectDisposedException: JsonDocument");
		}
	}
}
