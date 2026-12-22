// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'double_parse.dart';
import 'exceptions.dart';
import 'json_reader_options.dart';

final class Utf8JsonReader {
	late final Int32List Data;
	int _maxDepth = 0;
	int _commentHandling = 0;
	bool _allowTrailingCommas = false;
	int _position = 0;
	int _state = 0;
	late String _containers;
	int _tokenType = 0;
	int _valueStart = 0;
	int _valueLength = 0;
	bool _escaped = false;

	Utf8JsonReader.of() {
		this.Data = Int32List.fromList([]);
		this._maxDepth = 64;
		this._containers = "";
	}

	Utf8JsonReader.ofByteSpanJsonReaderOptions(Int32List jsonData_a, int jsonData_o, int jsonData_n, JsonReaderOptions options) {
		this.Data = jsonData_a.sublist(jsonData_o, jsonData_o + jsonData_n);
		this._maxDepth = (options.maxDepth == 0) ? 64 : options.maxDepth;
		this._commentHandling = options.commentHandling;
		this._allowTrailingCommas = options.allowTrailingCommas;
		this._containers = "";
	}

	Utf8JsonReader._copy(Utf8JsonReader other) {
		this.Data = other.Data;
		this._maxDepth = other._maxDepth;
		this._commentHandling = other._commentHandling;
		this._allowTrailingCommas = other._allowTrailingCommas;
		this._position = other._position;
		this._state = other._state;
		this._containers = other._containers;
		this._tokenType = other._tokenType;
		this._valueStart = other._valueStart;
		this._valueLength = other._valueLength;
		this._escaped = other._escaped;
	}

	Utf8JsonReader copy() {
		return Utf8JsonReader._copy(this);
	}

	int get tokenType {
		return this._tokenType;
	}

	int get currentDepth {
		return ((this._tokenType == 1) || (this._tokenType == 3)) ? (this._containers.length - 1) : this._containers.length;
	}

	int get valueSpan {
		return this._valueStart * 67108864 + this._valueLength;
	}

	int get valueStart {
		return this._valueStart;
	}

	int get valueLength {
		return this._valueLength;
	}

	bool read() {
		while (true) {
			while ((this._position < this.Data.length) && Utf8JsonReader.isWhiteSpace(this.Data[this._position])) {
				this._position++;
			}
			if (this._position >= this.Data.length) {
				if (this._containers.length > 0) {
					throw JsonException("Expected depth to be zero at the end of the JSON payload. There is an open JSON object or array that should be closed.");
				}
				if (this._tokenType == 0) {
					throw JsonException("The input does not contain any JSON tokens. Expected the input to start with a valid JSON token, when isFinalBlock is true.");
				}
				return false;
			}
			int next = this.Data[this._position];
			if ((next == 47) && (this._commentHandling != 0)) {
				this.readComment();
				if (this._commentHandling == 2) {
					if (this._state == 4) {
						this._state = 7;
					}
					return true;
				}
				continue;
			}
			int t22134_s = this._state;
			if ((t22134_s == 0) || (t22134_s == 3)) {
				this.readValue(next);
				return true;
			} else if (t22134_s == 1) {
				if (next == 125) {
					this.close(next);
				} else {
					this.readPropertyName(next);
				}
				return true;
			} else if (t22134_s == 2) {
				if (next == 93) {
					this.close(next);
				} else {
					this.readValue(next);
				}
				return true;
			} else if ((t22134_s == 4) || (t22134_s == 7)) {
				if (next == 44) {
					this._position++;
					this._state = 5;
					continue;
				}
				if ((next == 125) || (next == 93)) {
					this.close(next);
					return true;
				}
				if (this._state == 4) {
					throw JsonException("'${Utf8JsonReader.shown(next)}' is invalid after a value. Expected either ',', '}', or ']'.");
				}
				if (this._containers.codeUnitAt(this._containers.length - 1) == 123) {
					this.readPropertyName(next);
				} else {
					this.readValue(next);
				}
				return true;
			} else if (t22134_s == 5) {
				bool inObject = this._containers.codeUnitAt(this._containers.length - 1) == 123;
				if ((inObject && (next == 125)) || ((!inObject) && (next == 93))) {
					if (!this._allowTrailingCommas) {
						throw JsonException("The JSON ${inObject ? "object" : "array"} contains a trailing comma at the end which is not supported in this mode. Change the reader options.");
					}
					this.close(next);
				} else if (inObject) {
					this.readPropertyName(next);
				} else {
					this.readValue(next);
				}
				return true;
			} else {
				throw JsonException("'${Utf8JsonReader.shown(next)}' is invalid after a single JSON value. Expected end of data.");
			}
		}
	}

	void skip() {
		if (this._tokenType == 5) {
			this.read();
		}
		if ((this._tokenType == 1) || (this._tokenType == 3)) {
			int depth = this.currentDepth;
			do {
				this.read();
			} while (depth < this.currentDepth);
		}
	}

	bool trySkip() {
		this.skip();
		return true;
	}

	String? getString() {
		if (this._tokenType == 11) {
			return null;
		}
		if ((this._tokenType != 7) && (this._tokenType != 5)) {
			throw StateError("Cannot get the value of a token type '${Utf8JsonReader.tokenName(this._tokenType)}' as a string.");
		}
		return Utf8JsonReader.text(this.Data, this._valueStart, this._valueLength, true, true)!;
	}

	bool valueTextEquals(String? text) {
		if ((this._tokenType != 7) && (this._tokenType != 5)) {
			throw StateError("Cannot compare the value of a token type '${Utf8JsonReader.tokenName(this._tokenType)}' to text.");
		}
		String other = text ?? "";
		if ((this._valueLength < other.length) || ((this._valueLength ~/ (this._escaped ? 6 : 3)) > other.length)) {
			return false;
		}
		int bytes = Utf8JsonReader.utf8Length(other);
		if ((bytes < 0) || (this._escaped && ((this._valueLength < bytes) || ((this._valueLength ~/ 6) > bytes)))) {
			return false;
		}
		String? value = Utf8JsonReader.text(this.Data, this._valueStart, this._valueLength, false, true);
		return (value != null) && (value! == other);
	}

	bool getBoolean() {
		if (this._tokenType == 9) {
			return true;
		}
		if (this._tokenType == 10) {
			return false;
		}
		throw StateError("Cannot get the value of a token type '${Utf8JsonReader.tokenName(this._tokenType)}' as a boolean.");
	}

	double getDouble() {
		this.requireNumber();
		return Utf8JsonReader.number(this.Data, this._valueStart, this._valueLength);
	}

	bool tryGetDouble(Float64List value) {
		this.requireNumber();
		value[0] = Utf8JsonReader.number(this.Data, this._valueStart, this._valueLength);
		return true;
	}

	int getInt32() {
		Int32List value = Int32List(1);
		if (!this.tryGetInt32(value)) {
			throw FormatException("Either the JSON value is not in a supported format, or is out of bounds for an Int32.");
		}
		return value[0];
	}

	bool tryGetInt32(Int32List value) {
		this.requireNumber();
		value[0] = 0;
		int i = this._valueStart;
		int end = this._valueStart + this._valueLength;
		bool negative = this.Data[i] == 45;
		if (negative) {
			i++;
		}
		int read = 0;
		for (; i < end; i++) {
			int c = this.Data[i];
			if ((c < 48) || (c > 57)) {
				return false;
			}
			int digit = c - 48;
			if ((read < (-214748364)) || ((read == (-214748364)) && (digit > 8))) {
				return false;
			}
			read = (read * 10) - digit;
		}
		if ((!negative) && (read == (-2147483648))) {
			return false;
		}
		value[0] = negative ? read : (-read);
		return true;
	}

	static String tokenName(int type) {
		if (type == 1) {
			return "StartObject";
		} else if (type == 2) {
			return "EndObject";
		} else if (type == 3) {
			return "StartArray";
		} else if (type == 4) {
			return "EndArray";
		} else if (type == 5) {
			return "PropertyName";
		} else if (type == 6) {
			return "Comment";
		} else if (type == 7) {
			return "String";
		} else if (type == 8) {
			return "Number";
		} else if (type == 9) {
			return "True";
		} else if (type == 10) {
			return "False";
		} else if (type == 11) {
			return "Null";
		} else {
			return "None";
		}
	}

	static double number(Int32List data, int start, int length) {
		Uint16List chars_ = Uint16List(length);
		for (int i = 0; i < length; i++) {
			chars_[i] = data[start + i] & 0xFFFF;
		}
		return doubleParse(String.fromCharCodes(chars_, 0, length), 167);
	}

	static String? text(Int32List data, int start, int length, bool strictUtf8, bool strictSurrogates) {
		Uint16List chars_ = Uint16List(length);
		int count = 0;
		int i = start;
		int end = start + length;
		while (i < end) {
			int b = data[i];
			if (b == 92) {
				int escape = data[i + 1];
				if (escape != 117) {
					chars_[count] = Utf8JsonReader.escaped(escape);
					count++;
					i += 2;
					continue;
				}
				int unit = Utf8JsonReader.hex(data, i + 2);
				i += 6;
				if ((unit >= 56320) && (unit <= 57343)) {
					return Utf8JsonReader.invalid(strictSurrogates, "Cannot read invalid UTF-16 JSON text as string. Invalid surrogate value: '0x${Utf8JsonReader.hexOf(unit)}'.");
				}
				if ((unit >= 55296) && (unit <= 56319)) {
					if ((((i + 6) > end) || (data[i] != 92)) || (data[i + 1] != 117)) {
						return Utf8JsonReader.invalid(strictSurrogates, "Cannot read incomplete UTF-16 JSON text as string with missing low surrogate.");
					}
					int low = Utf8JsonReader.hex(data, i + 2);
					if ((low < 56320) || (low > 57343)) {
						return Utf8JsonReader.invalid(strictSurrogates, "Cannot read invalid UTF-16 JSON text as string. Invalid surrogate value: '0x${Utf8JsonReader.hexOf(low)}'.");
					}
					chars_[count] = unit & 0xFFFF;
					chars_[count + 1] = low & 0xFFFF;
					count += 2;
					i += 6;
					continue;
				}
				chars_[count] = unit & 0xFFFF;
				count++;
				continue;
			}
			if (b < 128) {
				chars_[count] = b & 0xFFFF;
				count++;
				i++;
				continue;
			}
			int following;
			int point;
			if ((b >= 194) && (b <= 223)) {
				following = 1;
				point = b & 31;
			} else if ((b >= 224) && (b <= 239)) {
				following = 2;
				point = b & 15;
			} else if ((b >= 240) && (b <= 244)) {
				following = 3;
				point = b & 7;
			} else {
				return Utf8JsonReader.invalid(strictUtf8, "Cannot transcode invalid UTF-8 JSON text to UTF-16 string.");
			}
			for (int k = 1; k <= following; k++) {
				if (((i + k) >= end) || ((data[i + k] & 192) != 128)) {
					return Utf8JsonReader.invalid(strictUtf8, "Cannot transcode invalid UTF-8 JSON text to UTF-16 string.");
				}
				point = (point << 6) | (data[i + k] & 63);
			}
			if (((following == 2) && ((point < 2048) || ((point >= 55296) && (point <= 57343)))) || ((following == 3) && ((point < 65536) || (point > 1114111)))) {
				return Utf8JsonReader.invalid(strictUtf8, "Cannot transcode invalid UTF-8 JSON text to UTF-16 string.");
			}
			if (point >= 65536) {
				chars_[count] = (55296 + ((point - 65536) >> 10)) & 0xFFFF;
				chars_[count + 1] = (56320 + ((point - 65536) & 1023)) & 0xFFFF;
				count += 2;
			} else {
				chars_[count] = point & 0xFFFF;
				count++;
			}
			i += following + 1;
		}
		return String.fromCharCodes(chars_, 0, count);
	}

	static String? invalid(bool strict, String message) {
		if (strict) {
			throw StateError(message);
		}
		return null;
	}

	static int utf8Length(String text) {
		int length = 0;
		for (int i = 0; i < text.length; i++) {
			int unit = text.codeUnitAt(i);
			if (unit < 128) {
				length++;
			} else if (unit < 2048) {
				length += 2;
			} else if ((unit < 55296) || (unit > 57343)) {
				length += 3;
			} else if ((((unit <= 56319) && ((i + 1) < text.length)) && (text.codeUnitAt(i + 1) >= 56320)) && (text.codeUnitAt(i + 1) <= 57343)) {
				length += 4;
				i++;
			} else {
				return -1;
			}
		}
		return length;
	}

	static int escaped(int escape) {
		if (escape == 98) {
			return 8;
		} else if (escape == 102) {
			return 12;
		} else if (escape == 110) {
			return 10;
		} else if (escape == 114) {
			return 13;
		} else if (escape == 116) {
			return 9;
		} else {
			return escape & 0xFFFF;
		}
	}

	static int hex(Int32List data, int at) {
		int value = 0;
		for (int k = 0; k < 4; k++) {
			value = (value << 4) | Utf8JsonReader.hexDigit(data[at + k]);
		}
		return value;
	}

	static int hexDigit(int b) {
		if ((b >= 48) && (b <= 57)) {
			return b - 48;
		}
		if ((b >= 97) && (b <= 102)) {
			return (b - 97) + 10;
		}
		if ((b >= 65) && (b <= 70)) {
			return (b - 65) + 10;
		}
		return -1;
	}

	static String hexOf(int unit) {
		return "${String.fromCharCode("0123456789ABCDEF".codeUnitAt((unit >> 12) & 15))}${String.fromCharCode("0123456789ABCDEF".codeUnitAt((unit >> 8) & 15))}${String.fromCharCode("0123456789ABCDEF".codeUnitAt((unit >> 4) & 15))}${String.fromCharCode("0123456789ABCDEF".codeUnitAt(unit & 15))}";
	}

	static String shown(int b) {
		return ((b >= 32) && (b < 127)) ? "${String.fromCharCode(b & 0xFFFF)}" : "0x${String.fromCharCode("0123456789ABCDEF".codeUnitAt(b >> 4))}${String.fromCharCode("0123456789ABCDEF".codeUnitAt(b & 15))}";
	}

	static bool isWhiteSpace(int b) {
		return (((b == 32) || (b == 9)) || (b == 10)) || (b == 13);
	}

	static bool isDigit(int b) {
		return (b >= 48) && (b <= 57);
	}

	void requireNumber() {
		if (this._tokenType != 8) {
			throw StateError("Cannot get the value of a token type '${Utf8JsonReader.tokenName(this._tokenType)}' as a number.");
		}
	}

	void readValue(int next) {
		if (next == 123) {
			this.open(next, 1, 1);
			return;
		} else if (next == 91) {
			this.open(next, 3, 2);
			return;
		} else if (next == 34) {
			int start = this._position + 1;
			int end = this.scanString(start);
			this.token(7, start, end - start);
			this._position = end + 1;
			this.ended();
			return;
		} else if (next == 116) {
			this.readLiteral("true", 9);
			return;
		} else if (next == 102) {
			this.readLiteral("false", 10);
			return;
		} else if (next == 110) {
			this.readLiteral("null", 11);
			return;
		}
		if ((next == 45) || Utf8JsonReader.isDigit(next)) {
			this.readNumber();
			return;
		}
		throw JsonException("'${Utf8JsonReader.shown(next)}' is an invalid start of a value.");
	}

	void open(int bracket, int type, int state) {
		if (this._containers.length >= this._maxDepth) {
			throw JsonException("The maximum configured depth of ${this._maxDepth} has been exceeded. Cannot read next JSON ${(bracket == 123) ? "object" : "array"}.");
		}
		this._containers = "${this._containers}${(bracket == 123) ? "{" : "["}";
		this.token(type, this._position, 1);
		this._position++;
		this._state = state;
	}

	void close(int bracket) {
		int open = this._containers.codeUnitAt(this._containers.length - 1);
		if ((bracket == 125) != (open == 123)) {
			throw JsonException("'${Utf8JsonReader.shown(bracket)}' is invalid without a matching open.");
		}
		int t22135_b = this._containers.length - 1;
		this._containers = this._containers.substring(0, 0 + t22135_b);
		this.token((bracket == 125) ? 2 : 4, this._position, 1);
		this._position++;
		this.ended();
	}

	void ended() {
		this._state = (this._containers.length == 0) ? 6 : 4;
	}

	void token(int type, int start, int length) {
		this._tokenType = type;
		this._valueStart = start;
		this._valueLength = length;
	}

	void readPropertyName(int next) {
		if (next != 34) {
			throw JsonException("'${Utf8JsonReader.shown(next)}' is an invalid start of a property name. Expected a '\"'.");
		}
		int start = this._position + 1;
		int end = this.scanString(start);
		int after = end + 1;
		while ((after < this.Data.length) && Utf8JsonReader.isWhiteSpace(this.Data[after])) {
			after++;
		}
		if (after >= this.Data.length) {
			throw JsonException("Expected a value, but instead reached end of data.");
		}
		if (this.Data[after] != 58) {
			throw JsonException("'${Utf8JsonReader.shown(this.Data[after])}' is invalid after a property name. Expected a ':'.");
		}
		this.token(5, start, end - start);
		this._position = after + 1;
		this._state = 3;
	}

	int scanString(int start) {
		bool escaped = false;
		int i = start;
		while (true) {
			if (i >= this.Data.length) {
				throw JsonException("Expected end of string, but instead reached end of data.");
			}
			int c = this.Data[i];
			if (c == 34) {
				break;
			}
			if (c < 32) {
				throw JsonException("'${Utf8JsonReader.shown(c)}' is invalid within a JSON string. The string should be correctly escaped.");
			}
			if (c == 92) {
				escaped = true;
				i++;
				if (i >= this.Data.length) {
					throw JsonException("Expected end of string, but instead reached end of data.");
				}
				int escape = this.Data[i];
				if (escape == 117) {
					for (int k = 1; k <= 4; k++) {
						if ((i + k) >= this.Data.length) {
							throw JsonException("Expected end of string, but instead reached end of data.");
						}
						if (Utf8JsonReader.hexDigit(this.Data[i + k]) < 0) {
							throw JsonException("'${Utf8JsonReader.shown(this.Data[i + k])}' is not a hex digit following '\\u' within a JSON string. The string should be correctly escaped.");
						}
					}
					i += 4;
				} else if ((((((((escape != 34) && (escape != 92)) && (escape != 47)) && (escape != 98)) && (escape != 102)) && (escape != 110)) && (escape != 114)) && (escape != 116)) {
					throw JsonException("'${Utf8JsonReader.shown(escape)}' is an invalid escapable character within a JSON string. The string should be correctly escaped.");
				}
			}
			i++;
		}
		this._escaped = escaped;
		return i;
	}

	void readLiteral(String literal, int type) {
		for (int k = 0; k < literal.length; k++) {
			if (((this._position + k) >= this.Data.length) || (this.Data[this._position + k] != literal.codeUnitAt(k))) {
				throw JsonException("The literal is not '${literal}', an invalid JSON literal.");
			}
		}
		this.token(type, this._position, literal.length);
		this._position += literal.length;
		this.ended();
	}

	void readNumber() {
		int start = this._position;
		int i = start;
		if (this.Data[i] == 45) {
			i++;
		}
		i = this.digits(i, true);
		if ((i < this.Data.length) && (this.Data[i] == 46)) {
			i = this.digits(i + 1, false);
		}
		if ((i < this.Data.length) && ((this.Data[i] == 101) || (this.Data[i] == 69))) {
			i++;
			if ((i < this.Data.length) && ((this.Data[i] == 43) || (this.Data[i] == 45))) {
				i++;
			}
			i = this.digits(i, false);
		}
		if (i < this.Data.length) {
			int c = this.Data[i];
			if (!((((Utf8JsonReader.isWhiteSpace(c) || (c == 44)) || (c == 125)) || (c == 93)) || (c == 47))) {
				throw JsonException("'${Utf8JsonReader.shown(c)}' is an invalid end of a number. Expected a delimiter.");
			}
		} else if (this._containers.length > 0) {
			throw JsonException("'${Utf8JsonReader.shown(this.Data[i - 1])}' is an invalid end of a number. Expected a delimiter.");
		}
		this.token(8, start, i - start);
		this._position = i;
		this.ended();
	}

	int digits(int i, bool integer) {
		if (i >= this.Data.length) {
			throw JsonException("Expected a digit ('0'-'9'), but instead reached end of data.");
		}
		if (!Utf8JsonReader.isDigit(this.Data[i])) {
			throw JsonException("'${Utf8JsonReader.shown(this.Data[i])}' is invalid within a number. Expected a digit ('0'-'9').");
		}
		if (integer && (this.Data[i] == 48)) {
			if (((i + 1) < this.Data.length) && Utf8JsonReader.isDigit(this.Data[i + 1])) {
				throw JsonException("Invalid leading zero before '${Utf8JsonReader.shown(this.Data[i + 1])}'.");
			}
			return i + 1;
		}
		while ((i < this.Data.length) && Utf8JsonReader.isDigit(this.Data[i])) {
			i++;
		}
		return i;
	}

	void readComment() {
		int start = this._position;
		if (((start + 1) >= this.Data.length) || ((this.Data[start + 1] != 47) && (this.Data[start + 1] != 42))) {
			throw JsonException("'/' is an invalid start of a value.");
		}
		int i = start + 2;
		int end;
		if (this.Data[start + 1] == 47) {
			while (((i < this.Data.length) && (this.Data[i] != 10)) && (this.Data[i] != 13)) {
				this.refuseSeparator(i);
				i++;
			}
			end = i;
			this._position = i;
		} else {
			while (true) {
				if ((i + 1) >= this.Data.length) {
					throw JsonException("Expected end of comment, but instead reached end of data.");
				}
				if ((this.Data[i] == 42) && (this.Data[i + 1] == 47)) {
					break;
				}
				i++;
			}
			end = i;
			this._position = i + 2;
		}
		if (this._commentHandling == 2) {
			this.token(6, start + 2, (end - start) - 2);
		}
	}

	void refuseSeparator(int i) {
		if ((((this.Data[i] == 226) && ((i + 2) < this.Data.length)) && (this.Data[i + 1] == 128)) && ((this.Data[i + 2] == 168) || (this.Data[i + 2] == 169))) {
			throw JsonException("Found invalid line or paragraph separator character while reading a comment.");
		}
	}
}
