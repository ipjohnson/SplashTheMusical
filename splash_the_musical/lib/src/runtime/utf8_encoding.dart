// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'exceptions.dart';
import 'string_chars.dart';

final class Utf8Encoding {
	bool _emitsIdentifier = false;
	bool _throwsOnInvalid = false;
	bool _ascii = false;

	Utf8Encoding.of() {
		this.initOfBoolBool(false, false);
	}

	Utf8Encoding.ofBool(bool encoderShouldEmitUTF8Identifier) {
		this.initOfBoolBool(encoderShouldEmitUTF8Identifier, false);
	}

	Utf8Encoding.ofBoolBool(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) {
		this.initOfBoolBool(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes);
	}

	Utf8Encoding.ofBoolBoolBool(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes, bool ascii) {
		this.initOfBoolBoolBool(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes, ascii);
	}

	static Utf8Encoding get uTF8 {
		return Utf8Encoding.ofBoolBool(true, false);
	}

	static Utf8Encoding get aSCII {
		return Utf8Encoding.ofBoolBoolBool(false, false, true);
	}

	Int32List getPreamble() {
		return this._emitsIdentifier ? (Int32List.fromList([239, 187, 191])) : (Int32List(0));
	}

	int getMaxByteCount(int charCount) {
		if (charCount < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: charCount");
		}
		int count = ((charCount) + 1) * (this._ascii ? 1 : 3);
		if (count > 2147483647) {
			throw ArgumentError("ArgumentOutOfRangeException: charCount");
		}
		return count.toSigned(32);
	}

	int getMaxCharCount(int byteCount) {
		if ((byteCount < 0) || ((byteCount == 2147483647) && (!this._ascii))) {
			throw ArgumentError("ArgumentOutOfRangeException: byteCount");
		}
		return this._ascii ? byteCount : (byteCount + 1);
	}

	int getByteCountString(String s) {
		return this.byteCount(chars(s), 0, s.length, 2147483647);
	}

	int getByteCountCharSpan(Uint16List chars__a, int chars__o, int chars__n) {
		return this.byteCount(chars__a, chars__o, chars__n, 2147483647);
	}

	Int32List getBytesString(String s) {
		Int32List bytes = Int32List(this.byteCount(chars(s), 0, s.length, 2147483647));
		this.encode(chars(s), 0, s.length, bytes, 0, bytes.length);
		return bytes;
	}

	int getBytesCharSpanByteSpan(Uint16List chars__a, int chars__o, int chars__n, Int32List bytes_a, int bytes_o, int bytes_n) {
		this.byteCount(chars__a, chars__o, chars__n, bytes_n);
		return this.encode(chars__a, chars__o, chars__n, bytes_a, bytes_o, bytes_n);
	}

	String getStringByteArray(Int32List bytes) {
		return this.decode(bytes, 0, bytes.length);
	}

	String getStringByteSpan(Int32List bytes_a, int bytes_o, int bytes_n) {
		return this.decode(bytes_a, bytes_o, bytes_n);
	}

	String getStringOfRun(Int32List bytes, int index, int count) {
		if ((index < 0) || (count < 0)) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		if (index > (bytes.length - count)) {
			throw ArgumentError("ArgumentOutOfRangeException: bytes");
		}
		return this.decode(bytes, index, count);
	}

	int byteCount(Uint16List chars__a, int chars__o, int chars__n, int room) {
		if (this._ascii) {
			if (chars__n > room) {
				throw ArgumentError("The output byte buffer is too small to contain the encoded data.");
			}
			return chars__n;
		}
		int count = 0;
		int i = 0;
		while (i < chars__n) {
			int c = chars__a[chars__o + i];
			if (c <= 127) {
				count += 1;
			} else if (c <= 2047) {
				count += 2;
			} else if ((Utf8Encoding.isHighSurrogate(c) && ((i + 1) < chars__n)) && Utf8Encoding.isLowSurrogate(chars__a[chars__o + (i + 1)])) {
				count += 4;
				i++;
			} else {
				if (Utf8Encoding.isSurrogate(c)) {
					this.refuseSurrogate();
				}
				count += 3;
			}
			if (count > room) {
				throw ArgumentError("The output byte buffer is too small to contain the encoded data.");
			}
			i++;
		}
		return count;
	}

	int encode(Uint16List chars__a, int chars__o, int chars__n, Int32List bytes_a, int bytes_o, int bytes_n) {
		if (this._ascii) {
			for (int k = 0; k < chars__n; k++) {
				bytes_a[bytes_o + k] = (chars__a[chars__o + k] <= 127) ? (chars__a[chars__o + k] & 0xFF) : 63;
			}
			return chars__n;
		}
		int at = 0;
		int i = 0;
		while (i < chars__n) {
			int c = chars__a[chars__o + i];
			if ((Utf8Encoding.isHighSurrogate(chars__a[chars__o + i]) && ((i + 1) < chars__n)) && Utf8Encoding.isLowSurrogate(chars__a[chars__o + (i + 1)])) {
				c = (65536 + ((c - 55296) << 10)) + (chars__a[chars__o + (i + 1)] - 56320);
				i++;
			} else if (Utf8Encoding.isSurrogate(chars__a[chars__o + i])) {
				this.refuseSurrogate();
				c = 65533;
			}
			if (c <= 127) {
				bytes_a[bytes_o + (at++)] = c & 0xFF;
			} else if (c <= 2047) {
				bytes_a[bytes_o + (at++)] = (192 | (c >> 6)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | (c & 63)) & 0xFF;
			} else if (c <= 65535) {
				bytes_a[bytes_o + (at++)] = (224 | (c >> 12)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | ((c >> 6) & 63)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | (c & 63)) & 0xFF;
			} else {
				bytes_a[bytes_o + (at++)] = (240 | (c >> 18)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | ((c >> 12) & 63)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | ((c >> 6) & 63)) & 0xFF;
				bytes_a[bytes_o + (at++)] = (128 | (c & 63)) & 0xFF;
			}
			i++;
		}
		return at;
	}

	String decode(Int32List bytes_a, int bytes_o, int bytes_n) {
		Uint16List chars_ = Uint16List(bytes_n);
		if (this._ascii) {
			for (int k = 0; k < bytes_n; k++) {
				chars_[k] = (bytes_a[bytes_o + k] <= 127) ? (bytes_a[bytes_o + k] & 0xFFFF) : 63;
			}
			return String.fromCharCodes(chars_, 0, chars_.length);
		}
		int written = 0;
		int i = 0;
		while (i < bytes_n) {
			int lead = bytes_a[bytes_o + i];
			if (lead <= 127) {
				chars_[written++] = lead & 0xFFFF;
				i++;
				continue;
			}
			int needed = 0;
			int low = 128;
			int high = 191;
			int value = 0;
			if ((lead >= 194) && (lead <= 223)) {
				needed = 1;
				value = lead & 31;
			} else if ((lead >= 224) && (lead <= 239)) {
				needed = 2;
				value = lead & 15;
				if (lead == 224) {
					low = 160;
				} else if (lead == 237) {
					high = 159;
				}
			} else if ((lead >= 240) && (lead <= 244)) {
				needed = 3;
				value = lead & 7;
				if (lead == 240) {
					low = 144;
				} else if (lead == 244) {
					high = 143;
				}
			}
			int next = i + 1;
			bool valid = needed > 0;
			for (int k = 0; k < needed; k++) {
				if (((next >= bytes_n) || (bytes_a[bytes_o + next] < low)) || (bytes_a[bytes_o + next] > high)) {
					valid = false;
					break;
				}
				value = (value << 6) | (bytes_a[bytes_o + next] & 63);
				low = 128;
				high = 191;
				next++;
			}
			if (!valid) {
				if (this._throwsOnInvalid) {
					throw DecoderFallbackException("DecoderFallbackException: Unable to translate bytes from specified code page to Unicode.");
				}
				chars_[written++] = 65533;
			} else if (value <= 65535) {
				chars_[written++] = value & 0xFFFF;
			} else {
				chars_[written++] = (55296 + ((value - 65536) >> 10)) & 0xFFFF;
				chars_[written++] = (56320 + ((value - 65536) & 1023)) & 0xFFFF;
			}
			i = next;
		}
		return String.fromCharCodes(chars_, 0, written);
	}

	void refuseSurrogate() {
		if (this._throwsOnInvalid) {
			throw EncoderFallbackException("EncoderFallbackException: Unable to translate a Unicode character to specified code page.");
		}
	}

	static bool isHighSurrogate(int c) {
		return (c >= 55296) && (c <= 56319);
	}

	static bool isLowSurrogate(int c) {
		return (c >= 56320) && (c <= 57343);
	}

	static bool isSurrogate(int c) {
		return (c >= 55296) && (c <= 57343);
	}

	void initOfBoolBool(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) {
		this.initOfBoolBoolBool(encoderShouldEmitUTF8Identifier, throwOnInvalidBytes, false);
	}

	void initOfBoolBoolBool(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes, bool ascii) {
		this._emitsIdentifier = encoderShouldEmitUTF8Identifier;
		this._throwsOnInvalid = throwOnInvalidBytes;
		this._ascii = ascii;
	}
}
