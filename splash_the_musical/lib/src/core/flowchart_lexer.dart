// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledList<int> _states = PooledList<int>();
	int _position = 0;
	bool _firstGraph = false;
	bool _done = false;
	int _directionLineEnd = 0;
	int _lastDirection = 0;
	static final Uint16List NodeStringChars = chars("!\"#\$%&'*+.`?\\_/");
	static final Uint16List TextStops = chars("[](){}|\"");
	static final Uint16List TrapTextStops = chars("\\[](){}/");
	static final Uint16List LineTerminators = chars("\n\r\u2028\u2029");
	static final Uint16List UnicodeTextRanges = chars("\u00aa\u00aa\u00b5\u00b5\u00ba\u00ba\u00c0\u00d6\u00d8\u00f6\u00f8\u02c1\u02c6\u02d1\u02e0\u02e4\u02ec\u02ec\u02ee\u02ee\u0370\u0374\u0376\u0377\u037a\u037d\u0386\u0386\u0388\u038a\u038c\u038c\u038e\u03a1\u03a3\u03f5\u03f7\u0481\u048a\u0527\u0531\u0556\u0559\u0559\u0561\u0587\u05d0\u05ea\u05f0\u05f2\u0620\u064a\u066e\u066f\u0671\u06d3\u06d5\u06d5\u06e5\u06e6\u06ee\u06ef\u06fa\u06fc\u06ff\u06ff\u0710\u0710\u0712\u072f\u074d\u07a5\u07b1\u07b1\u07ca\u07ea\u07f4\u07f5\u07fa\u07fa\u0800\u0815\u081a\u081a\u0824\u0824\u0828\u0828\u0840\u0858\u08a0\u08a0\u08a2\u08ac\u0904\u0939\u093d\u093d\u0950\u0950\u0958\u0961\u0971\u0977\u0979\u097f\u0985\u098c\u098f\u0990\u0993\u09a8\u09aa\u09b0\u09b2\u09b2\u09b6\u09b9\u09bd\u09bd\u09ce\u09ce\u09dc\u09dd\u09df\u09e1\u09f0\u09f1\u0a05\u0a0a\u0a0f\u0a10\u0a13\u0a28\u0a2a\u0a30\u0a32\u0a33\u0a35\u0a36\u0a38\u0a39\u0a59\u0a5c\u0a5e\u0a5e\u0a72\u0a74\u0a85\u0a8d\u0a8f\u0a91\u0a93\u0aa8\u0aaa\u0ab0\u0ab2\u0ab3\u0ab5\u0ab9\u0abd\u0abd\u0ad0\u0ad0\u0ae0\u0ae1\u0b05\u0b0c\u0b0f\u0b10\u0b13\u0b28\u0b2a\u0b30\u0b32\u0b33\u0b35\u0b39\u0b3d\u0b3d\u0b5c\u0b5d\u0b5f\u0b61\u0b71\u0b71\u0b83\u0b83\u0b85\u0b8a\u0b8e\u0b90\u0b92\u0b95\u0b99\u0b9a\u0b9c\u0b9c\u0b9e\u0b9f\u0ba3\u0ba4\u0ba8\u0baa\u0bae\u0bb9\u0bd0\u0bd0\u0c05\u0c0c\u0c0e\u0c10\u0c12\u0c28\u0c2a\u0c33\u0c35\u0c39\u0c3d\u0c3d\u0c58\u0c59\u0c60\u0c61\u0c85\u0c8c\u0c8e\u0c90\u0c92\u0ca8\u0caa\u0cb3\u0cb5\u0cb9\u0cbd\u0cbd\u0cde\u0cde\u0ce0\u0ce1\u0cf1\u0cf2\u0d05\u0d0c\u0d0e\u0d10\u0d12\u0d3a\u0d3d\u0d3d\u0d4e\u0d4e\u0d60\u0d61\u0d7a\u0d7f\u0d85\u0d96\u0d9a\u0db1\u0db3\u0dbb\u0dbd\u0dbd\u0dc0\u0dc6\u0e01\u0e30\u0e32\u0e33\u0e40\u0e46\u0e81\u0e82\u0e84\u0e84\u0e87\u0e88\u0e8a\u0e8a\u0e8d\u0e8d\u0e94\u0e97\u0e99\u0e9f\u0ea1\u0ea3\u0ea5\u0ea5\u0ea7\u0ea7\u0eaa\u0eab\u0ead\u0eb0\u0eb2\u0eb3\u0ebd\u0ebd\u0ec0\u0ec4\u0ec6\u0ec6\u0edc\u0edf\u0f00\u0f00\u0f40\u0f47\u0f49\u0f6c\u0f88\u0f8c\u1000\u102a\u103f\u103f\u1050\u1055\u105a\u105d\u1061\u1061\u1065\u1066\u106e\u1070\u1075\u1081\u108e\u108e\u10a0\u10c5\u10c7\u10c7\u10cd\u10cd\u10d0\u10fa\u10fc\u1248\u124a\u124d\u1250\u1256\u1258\u1258\u125a\u125d\u1260\u1288\u128a\u128d\u1290\u12b0\u12b2\u12b5\u12b8\u12be\u12c0\u12c0\u12c2\u12c5\u12c8\u12d6\u12d8\u1310\u1312\u1315\u1318\u135a\u1380\u138f\u13a0\u13f4\u1401\u166c\u166f\u167f\u1681\u169a\u16a0\u16ea\u1700\u170c\u170e\u1711\u1720\u1731\u1740\u1751\u1760\u176c\u176e\u1770\u1780\u17b3\u17d7\u17d7\u17dc\u17dc\u1820\u1877\u1880\u18a8\u18aa\u18aa\u18b0\u18f5\u1900\u191c\u1950\u196d\u1970\u1974\u1980\u19ab\u19c1\u19c7\u1a00\u1a16\u1a20\u1a54\u1aa7\u1aa7\u1b05\u1b33\u1b45\u1b4b\u1b83\u1ba0\u1bae\u1baf\u1bba\u1be5\u1c00\u1c23\u1c4d\u1c4f\u1c5a\u1c7d\u1ce9\u1cec\u1cee\u1cf1\u1cf5\u1cf6\u1d00\u1dbf\u1e00\u1f15\u1f18\u1f1d\u1f20\u1f45\u1f48\u1f4d\u1f50\u1f57\u1f59\u1f59\u1f5b\u1f5b\u1f5d\u1f5d\u1f5f\u1f7d\u1f80\u1fb4\u1fb6\u1fbc\u1fbe\u1fbe\u1fc2\u1fc4\u1fc6\u1fcc\u1fd0\u1fd3\u1fd6\u1fdb\u1fe0\u1fec\u1ff2\u1ff4\u1ff6\u1ffc\u2071\u2071\u207f\u207f\u2090\u209c\u2102\u2102\u2107\u2107\u210a\u2113\u2115\u2115\u2119\u211d\u2124\u2124\u2126\u2126\u2128\u2128\u212a\u212d\u212f\u2139\u213c\u213f\u2145\u2149\u214e\u214e\u2183\u2184\u2c00\u2c2e\u2c30\u2c5e\u2c60\u2ce4\u2ceb\u2cee\u2cf2\u2cf3\u2d00\u2d25\u2d27\u2d27\u2d2d\u2d2d\u2d30\u2d67\u2d6f\u2d6f\u2d80\u2d96\u2da0\u2da6\u2da8\u2dae\u2db0\u2db6\u2db8\u2dbe\u2dc0\u2dc6\u2dc8\u2dce\u2dd0\u2dd6\u2dd8\u2dde\u2e2f\u2e2f\u3005\u3006\u3031\u3035\u303b\u303c\u3041\u3096\u309d\u309f\u30a1\u30fa\u30fc\u30ff\u3105\u312d\u3131\u318e\u31a0\u31ba\u31f0\u31ff\u3400\u4db5\u4e00\u9fcc\ua000\ua48c\ua4d0\ua4fd\ua500\ua60c\ua610\ua61f\ua62a\ua62b\ua640\ua66e\ua67f\ua697\ua6a0\ua6e5\ua717\ua71f\ua722\ua788\ua78b\ua78e\ua790\ua793\ua7a0\ua7aa\ua7f8\ua801\ua803\ua805\ua807\ua80a\ua80c\ua822\ua840\ua873\ua882\ua8b3\ua8f2\ua8f7\ua8fb\ua8fb\ua90a\ua925\ua930\ua946\ua960\ua97c\ua984\ua9b2\ua9cf\ua9cf\uaa00\uaa28\uaa40\uaa42\uaa44\uaa4b\uaa60\uaa76\uaa7a\uaa7a\uaa80\uaaaf\uaab1\uaab1\uaab5\uaab6\uaab9\uaabd\uaac0\uaac0\uaac2\uaac2\uaadb\uaadd\uaae0\uaaea\uaaf2\uaaf4\uab01\uab06\uab09\uab0e\uab11\uab16\uab20\uab26\uab28\uab2e\uabc0\uabe2\uac00\ud7a3\ud7b0\ud7c6\ud7cb\ud7fb\uf900\ufa6d\ufa70\ufad9\ufb00\ufb06\ufb13\ufb17\ufb1d\ufb1d\ufb1f\ufb28\ufb2a\ufb36\ufb38\ufb3c\ufb3e\ufb3e\ufb40\ufb41\ufb43\ufb44\ufb46\ufbb1\ufbd3\ufd3d\ufd50\ufd8f\ufd92\ufdc7\ufdf0\ufdfb\ufe70\ufe74\ufe76\ufefc\uff21\uff3a\uff41\uff5a\uff66\uffbe\uffc2\uffc7\uffca\uffcf\uffd2\uffd7\uffda\uffdc");

	FlowchartLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t10437_o = text_o;
		int t10438_n = text_n;
		this.text_a = text_a;
		this._text_o = t10437_o;
		this._text_n = t10438_n;
		this._states = PooledList<int>.ofInt(8);
		this._states.add(0);
		this._firstGraph = true;
		this._directionLineEnd = -1;
	}

	FlowchartLexer();

	FlowchartLexer._copy(FlowchartLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._states = other._states.copy();
		this._position = other._position;
		this._firstGraph = other._firstGraph;
		this._done = other._done;
		this._directionLineEnd = other._directionLineEnd;
		this._lastDirection = other._lastDirection;
	}

	FlowchartLexer copy() {
		return FlowchartLexer._copy(this);
	}

	static int lex(Uint16List text_a, int text_o, int text_n, PooledList<FlowchartToken> tokens) {
		FlowchartLexer lexer = FlowchartLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				List<FlowchartToken?> token = List<FlowchartToken?>.filled(1, null);
				if (!lexer.next(token)) {
					return lexer._position;
				}
				tokens.add(token[0]!);
				if (token[0]!.kind == 0) {
					return -1;
				}
			}
		} finally {
			lexer._states.dispose();
		}
	}

	int get current {
		return this._states.getItem(this._states.count - 1);
	}

	int get rest {
		return (this._text_o + this._position) * 67108864 + (this._text_n - this._position);
	}

	bool next(List<FlowchartToken?> token) {
		while (true) {
			if (this._done) {
				token[0] = FlowchartToken.ofFlowchartTokenKindIntInt(0, this._text_n, 0);
				return true;
			}
			if (this._position >= this._text_n) {
				this._done = true;
			}
			int start = this._position;
			int t10440_s;
			bool matched = ((t10440_s = this.current) == 0) ? this.matchInitial(token) : ((t10440_s == 1) ? this.matchString(token) : ((t10440_s == 2) ? this.matchMdString(token) : ((t10440_s == 3) ? this.matchLineValue(4, token) : ((t10440_s == 4) ? this.matchLineValue(6, token) : ((t10440_s == 5) ? this.matchAccDescrMultiline(token) : ((t10440_s == 6) ? this.matchDir(token) : ((t10440_s == 7) ? this.matchText(token) : ((t10440_s == 8) ? this.matchEllipseText(token) : ((t10440_s == 9) ? this.matchTrapText(token) : ((t10440_s == 10) ? this.matchEdgeText(45, token) : ((t10440_s == 11) ? this.matchEdgeText(61, token) : ((t10440_s == 12) ? this.matchEdgeText(46, token) : ((t10440_s == 13) ? this.matchClick(token) : ((t10440_s == 14) ? this.matchCallbackName(token) : ((t10440_s == 15) ? this.matchCallbackArgs(token) : ((t10440_s == 16) ? this.matchShapeData(token) : this.matchShapeDataString(token)))))))))))))))));
			if (!matched) {
				if (start >= this._text_n) {
					token[0] = FlowchartToken.ofFlowchartTokenKindIntInt(0, this._text_n, 0);
					return true;
				}
				token[0] = FlowchartToken();
				return false;
			}
			if (token[0]!.kind != 0) {
				return true;
			}
		}
	}

	bool noToken(List<FlowchartToken?> token) {
		token[0] = FlowchartToken.ofFlowchartTokenKindIntInt(0, this._position, 0);
		return true;
	}

	bool emit(int kind, int length, List<FlowchartToken?> token) {
		token[0] = FlowchartToken.ofFlowchartTokenKindIntInt(kind, this._position, length);
		this._position += length;
		return true;
	}

	void push(int state) {
		this._states.add(state);
	}

	void pop() {
		if (this._states.count > 1) {
			this._states.truncate(this._states.count - 1);
		}
	}

	bool matchInitial(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			return this.emit(2, 0, token);
		}
		Int32List length = Int32List(1);
		if ((length[0] = FlowchartLexer.accStatement(rest_a, rest_o, rest_n, "accTitle", 58)) > 0) {
			this.push(3);
			return this.emit(3, length[0], token);
		}
		if ((length[0] = FlowchartLexer.accStatement(rest_a, rest_o, rest_n, "accDescr", 58)) > 0) {
			this.push(4);
			return this.emit(5, length[0], token);
		}
		if ((length[0] = FlowchartLexer.accStatement(rest_a, rest_o, rest_n, "accDescr", 123)) > 0) {
			this._position += length[0];
			this.push(5);
			return this.noToken(token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("@{"), 0, 2)) {
			this.push(16);
			return this.emit(8, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("call"), 0, 4) && ((length[0] = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 4)) > 4)) {
			this._position += length[0];
			this.push(14);
			return this.noToken(token);
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int t10441_s;
		int keyword = (((t10441_s = rest_a[rest_o]) == 115) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "style")) ? 15 : (((t10441_s == 100) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "default")) ? 16 : (((t10441_s == 108) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "linkStyle")) ? 17 : (((t10441_s == 105) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "interpolate")) ? 18 : (((t10441_s == 99) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "classDef")) ? 19 : (((t10441_s == 99) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "class")) ? 20 : 0)))));
		if (keyword != 0) {
			return this.emit(keyword, FlowchartLexer.keywordLength(keyword), token);
		}
		if ((CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("href"), 0, 4) && (rest_n > 4)) && PreambleParser.isSpace(rest_a[rest_o + 4])) {
			return this.emit(21, 5, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("click"), 0, 5) && ((length[0] = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 5)) > 5)) {
			this._position += length[0];
			this.push(13);
			return this.noToken(token);
		}
		if ((length[0] = FlowchartLexer.graphKeyword(rest_a, rest_o, rest_n)) > 0) {
			if (this._firstGraph) {
				this._firstGraph = false;
				this.push(6);
			}
			return this.emit(23, length[0], token);
		}
		if (FlowchartLexer.keyword(rest_a, rest_o, rest_n, "subgraph")) {
			return this.emit(24, "subgraph".length, token);
		}
		if (FlowchartLexer.keyword(rest_a, rest_o, rest_n, "end")) {
			return this.emit(25, FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 3), token);
		}
		List<String?> t10442_a = <String?>["_self", "_blank", "_parent", "_top"];
		int t10443_o = 0;
		int t10444_n = 4;
		for (int t10445_i = 0; t10445_i < t10444_n; t10445_i++) {
			String target = t10442_a[t10443_o + t10445_i]!;
			{
				if (FlowchartLexer.keyword(rest_a, rest_o, rest_n, target)) {
					return this.emit(26, target.length, token);
				}
			}
		}
		Int32List directionKind = Int32List(1);
		if (this.matchDirection(directionKind, length)) {
			return this.emit(directionKind[0], length[0], token);
		}
		if ((length[0] = FlowchartLexer.linkId(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(34, length[0], token);
		}
		if (CharIsAscii.isAsciiDigit(rest_a[rest_o])) {
			length[0] = CharSpan.indexOfAnyExceptInRange(rest_a, rest_o, rest_n, 48, 57);
			return this.emit(35, (length[0] < 0) ? rest_n : length[0], token);
		}
		int t10446_s = rest_a[rest_o];
		if (t10446_s == 35) {
			return this.emit(36, 1, token);
		} else if (t10446_s == 58) {
			return this.emit(CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? 37 : 38, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? 3 : 1, token);
		} else if (t10446_s == 38) {
			return this.emit(39, 1, token);
		} else if (t10446_s == 59) {
			return this.emit(40, 1, token);
		} else if (t10446_s == 44) {
			return this.emit(41, 1, token);
		} else if (t10446_s == 42) {
			return this.emit(42, 1, token);
		}
		if ((length[0] = FlowchartLexer.link(rest_a, rest_o, rest_n, 45)) > 0) {
			return this.emit(43, length[0], token);
		}
		if ((length[0] = FlowchartLexer.startLink(rest_a, rest_o, rest_n, 45)) > 0) {
			this.push(10);
			return this.emit(44, length[0], token);
		}
		if ((length[0] = FlowchartLexer.link(rest_a, rest_o, rest_n, 61)) > 0) {
			return this.emit(43, length[0], token);
		}
		if ((length[0] = FlowchartLexer.startLink(rest_a, rest_o, rest_n, 61)) > 0) {
			this.push(11);
			return this.emit(44, length[0], token);
		}
		if ((length[0] = FlowchartLexer.link(rest_a, rest_o, rest_n, 46)) > 0) {
			return this.emit(43, length[0], token);
		}
		if ((length[0] = FlowchartLexer.startLink(rest_a, rest_o, rest_n, 46)) > 0) {
			this.push(12);
			return this.emit(44, length[0], token);
		}
		if ((length[0] = FlowchartLexer.invisibleLink(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(43, length[0], token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(-"), 0, 2)) {
			this.push(8);
			return this.emit(46, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(["), 0, 2)) {
			return this.pushText(49, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[["), 0, 2)) {
			return this.pushText(51, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[|"), 0, 2)) {
			return this.emit(53, 2, token);
		}
		if (rest_a[rest_o] == 62) {
			return this.pushText(54, 1, token);
		}
		if (this.matchOpeningBrackets(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int t10447_s = rest_a[rest_o];
		if (t10447_s == 60) {
			return this.emit(63, 1, token);
		} else if (t10447_s == 94) {
			return this.emit(64, 1, token);
		} else if ((t10447_s == 92) && ((rest_n > 1) && (rest_a[rest_o + 1] == 124))) {
			return this.emit(65, 2, token);
		} else if ((t10447_s == 118) && FlowchartLexer.keyword(rest_a, rest_o, rest_n, "v")) {
			return this.emit(66, 1, token);
		}
		if ((length[0] = FlowchartLexer.nodeString(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(67, length[0], token);
		}
		if (rest_a[rest_o] == 45) {
			return this.emit(68, 1, token);
		}
		if (FlowchartLexer.isUnicodeText(rest_a[rest_o])) {
			return this.emit(69, 1, token);
		}
		int t10448_s = rest_a[rest_o];
		if (t10448_s == 124) {
			return this.pushText(70, 1, token);
		} else if (t10448_s == 40) {
			return this.pushText(71, 1, token);
		} else if (t10448_s == 91) {
			return this.pushText(73, 1, token);
		} else if (t10448_s == 123) {
			return this.pushText(75, 1, token);
		} else if (t10448_s == 10) {
			return this.emit(77, FlowchartLexer.newLineRun(rest_a, rest_o, rest_n), token);
		}
		length[0] = 0;
		int t10449_p;
		while (((length[0] < rest_n) && ((!((t10449_p = rest_a[rest_o + length[0]]) == 10)) && (!(t10449_p == 13)))) && PreambleParser.isSpace(rest_a[rest_o + length[0]])) {
			length[0]++;
		}
		if (length[0] > 0) {
			return this.emit(78, length[0], token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchQuote(Uint16List rest_a, int rest_o, int rest_n, List<FlowchartToken?> token) {
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 34)) {
			this._position += ((rest_n > 1) && (rest_a[rest_o + 1] == 96)) ? 2 : 1;
			this.push(((rest_n > 1) && (rest_a[rest_o + 1] == 96)) ? 2 : 1);
			return this.noToken(token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchOpeningBrackets(Uint16List rest_a, int rest_o, int rest_n, List<FlowchartToken?> token) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[("), 0, 2)) {
			return this.pushText(55, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("((("), 0, 3)) {
			return this.pushText(57, 3, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[/"), 0, 2)) {
			this.push(9);
			return this.emit(59, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[\\"), 0, 2)) {
			this.push(9);
			return this.emit(61, 2, token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchSharedRules(Uint16List rest_a, int rest_o, int rest_n, bool text, List<FlowchartToken?> token) {
		int length;
		if ((length = FlowchartLexer.invisibleLink(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(43, length, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(-"), 0, 2)) {
			this.push(8);
			return this.emit(46, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("])"), 0, 2)) {
			this.pop();
			return this.emit(50, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(["), 0, 2)) {
			return this.pushText(49, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("]]"), 0, 2)) {
			this.pop();
			return this.emit(52, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[["), 0, 2)) {
			return this.pushText(51, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(")]"), 0, 2)) {
			this.pop();
			return this.emit(56, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[("), 0, 2)) {
			return this.pushText(55, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(")))"), 0, 3)) {
			this.pop();
			return this.emit(58, 3, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("((("), 0, 3)) {
			return this.pushText(57, 3, token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchLastSharedRules(Uint16List rest_a, int rest_o, int rest_n, bool text, List<FlowchartToken?> token) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[/"), 0, 2)) {
			this.push(9);
			return this.emit(59, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[\\"), 0, 2)) {
			this.push(9);
			return this.emit(61, 2, token);
		}
		int t10450_s = rest_a[rest_o];
		if ((t10450_s == 124) && text) {
			this.pop();
			return this.emit(70, 1, token);
		} else if (t10450_s == 124) {
			return this.pushText(70, 1, token);
		} else if ((t10450_s == 41) && text) {
			this.pop();
			return this.emit(72, 1, token);
		} else if (t10450_s == 40) {
			return this.pushText(71, 1, token);
		} else if ((t10450_s == 93) && text) {
			this.pop();
			return this.emit(74, 1, token);
		} else if (t10450_s == 91) {
			return this.pushText(73, 1, token);
		} else if ((t10450_s == 125) && text) {
			this.pop();
			return this.emit(76, 1, token);
		} else if (t10450_s == 123) {
			return this.pushText(75, 1, token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool pushText(int kind, int length, List<FlowchartToken?> token) {
		this.push(7);
		return this.emit(kind, length, token);
	}

	bool matchString(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if (rest_a[rest_o] != 34) {
			int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
			return this.emit(14, (length < 0) ? rest_n : length, token);
		}
		if ((rest_n > 1) && (rest_a[rest_o + 1] == 96)) {
			this._position += 2;
			this.push(2);
			return this.noToken(token);
		}
		this._position++;
		this.pop();
		return this.noToken(token);
	}

	bool matchMdString(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		int length = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 96, 34);
		if (length != 0) {
			return this.emit(13, (length < 0) ? rest_n : length, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
			this._position += 2;
			this.pop();
			return this.noToken(token);
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchLineValue(int kind, List<FlowchartToken?> token) {
		int t10454_p = this.rest;
		Uint16List t10451_a = this.text_a;
		int t10452_o = t10454_p ~/ 67108864;
		int t10453_n = t10454_p % 67108864;
		int length = SpanIndexOf.indexOfCharSpanChar(t10451_a, t10452_o, t10453_n, 10);
		this.pop();
		int t10459_c;
		if (length < 0) {
			int t10458_p = this.rest;
			Uint16List t10455_a = this.text_a;
			int t10456_o = t10458_p ~/ 67108864;
			int t10457_n = t10458_p % 67108864;
			t10459_c = t10457_n;
		} else {
			t10459_c = length;
		}
		return this.emit(kind, t10459_c, token);
	}

	bool matchAccDescrMultiline(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 125)) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 125);
		return this.emit(7, (length < 0) ? rest_n : length, token);
	}

	bool matchDir(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int space = 0;
		int lastBreak = -1;
		while ((space < rest_n) && PreambleParser.isSpace(rest_a[rest_o + space])) {
			if (rest_a[rest_o + space] == 10) {
				lastBreak = space;
			}
			space++;
		}
		if (lastBreak >= 0) {
			this.pop();
			return this.emit(27, lastBreak + 1, token);
		}
		Uint16List direction_a = rest_a;
		int direction_o = rest_o + space;
		int direction_n = rest_n - space;
		int length = (((((FlowchartLexer.keyword(direction_a, direction_o, direction_n, "LR") || FlowchartLexer.keyword(direction_a, direction_o, direction_n, "RL")) || FlowchartLexer.keyword(direction_a, direction_o, direction_n, "TB")) || FlowchartLexer.keyword(direction_a, direction_o, direction_n, "BT")) || FlowchartLexer.keyword(direction_a, direction_o, direction_n, "TD")) || FlowchartLexer.keyword(direction_a, direction_o, direction_n, "BR")) ? 2 : (((direction_n >= 1) && (((direction_a[direction_o] == 60) || (direction_a[direction_o] == 62)) || (direction_a[direction_o] == 94))) ? 1 : (FlowchartLexer.keyword(direction_a, direction_o, direction_n, "v") ? 1 : 0));
		if (length > 0) {
			this.pop();
			return this.emit(28, space + length, token);
		}
		token[0] = FlowchartToken();
		return false;
	}

	bool matchText(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if ((this.matchQuote(rest_a, rest_o, rest_n, token) || this.matchSharedRules(rest_a, rest_o, rest_n, true, token)) || this.matchLastSharedRules(rest_a, rest_o, rest_n, true, token)) {
			return true;
		}
		int length = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, FlowchartLexer.TextStops, 0, FlowchartLexer.TextStops.length);
		if (length == 0) {
			return false;
		}
		return this.emit(48, (length < 0) ? rest_n : length, token);
	}

	bool matchEllipseText(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int link = FlowchartLexer.invisibleLink(rest_a, rest_o, rest_n);
		if (link > 0) {
			return this.emit(43, link, token);
		}
		int t10460_p = 0;
		if (((rest_n > 1) && ((((t10460_p = rest_a[rest_o]) == 45) || (t10460_p == 47)) || (t10460_p == 41))) && (rest_a[rest_o + 1] == 41)) {
			this.pop();
			return this.emit(47, 2, token);
		}
		int t10461_p;
		if ((((((!((t10461_p = rest_a[rest_o]) == 40)) && (!(t10461_p == 41))) && (!(t10461_p == 91))) && (!(t10461_p == 93))) && (!(t10461_p == 123))) && (!(t10461_p == 125))) {
			return this.emit(48, 1, token);
		}
		return this.matchSharedRules(rest_a, rest_o, rest_n, false, token) || this.matchLastSharedRules(rest_a, rest_o, rest_n, false, token);
	}

	bool matchTrapText(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token) || this.matchSharedRules(rest_a, rest_o, rest_n, false, token)) {
			return true;
		}
		int t10462_p = 0;
		if (((rest_n > 1) && (((((((t10462_p = rest_a[rest_o]) == 92) || (t10462_p == 40)) || (t10462_p == 63)) || (t10462_p == 61)) || (t10462_p == 93)) || (t10462_p == 41))) && (rest_a[rest_o + 1] == 93)) {
			this.pop();
			return this.emit(60, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("/]"), 0, 2)) {
			this.pop();
			return this.emit(62, 2, token);
		}
		int t10463_p;
		if (((t10463_p = rest_a[rest_o]) == 47) || (t10463_p == 92)) {
			return this.emit(48, 1, token);
		}
		int run = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, FlowchartLexer.TrapTextStops, 0, FlowchartLexer.TrapTextStops.length);
		if (run != 0) {
			return this.emit(48, (run < 0) ? rest_n : run, token);
		}
		return this.matchLastSharedRules(rest_a, rest_o, rest_n, false, token);
	}

	bool matchEdgeText(int line, List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int link = FlowchartLexer.link(rest_a, rest_o, rest_n, line);
		if (link > 0) {
			this.pop();
			return this.emit(43, link, token);
		}
		int end = 0;
		while (((end < rest_n) && (rest_a[rest_o + end] != 34)) && ((end == 0) || (FlowchartLexer.link(rest_a, rest_o + end, rest_n - end, line) == 0))) {
			if (!FlowchartLexer.isEdgeTextChar(rest_a, rest_o, rest_n, end, line)) {
				break;
			}
			end++;
		}
		if (end == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		return this.emit(45, end, token);
	}

	static bool isEdgeTextChar(Uint16List rest_a, int rest_o, int rest_n, int at, int line) {
		if (rest_a[rest_o + at] != line) {
			return true;
		}
		int follower = (line == 46) ? 45 : line;
		return ((at + 1) >= rest_n) || (rest_a[rest_o + (at + 1)] != follower);
	}

	bool matchClick(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && PreambleParser.isSpace(rest_a[rest_o])) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = 0;
		while ((length < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + length]))) {
			length++;
		}
		return this.emit(22, length, token);
	}

	bool matchCallbackName(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 40)) {
			int close = 1;
			while ((close < rest_n) && PreambleParser.isSpace(rest_a[rest_o + close])) {
				close++;
			}
			this.pop();
			if ((close < rest_n) && (rest_a[rest_o + close] == 41)) {
				this._position += close + 1;
				return this.noToken(token);
			}
			this._position++;
			this.push(15);
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 40);
		return this.emit(11, (length < 0) ? rest_n : length, token);
	}

	bool matchCallbackArgs(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 41)) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 41);
		return this.emit(12, (length < 0) ? rest_n : length, token);
	}

	bool matchShapeData(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		int t10464_s = rest_a[rest_o];
		if (t10464_s == 34) {
			this.push(17);
			return this.emit(9, 1, token);
		} else if (t10464_s == 125) {
			this._position++;
			this.pop();
			return this.noToken(token);
		} else if (t10464_s == 94) {
			token[0] = FlowchartToken();
			return false;
		}
		int length = CharSpan.indexOfAnyCharSpanCharCharChar(rest_a, rest_o, rest_n, 125, 94, 34);
		return this.emit(9, (length < 0) ? rest_n : length, token);
	}

	bool matchShapeDataString(List<FlowchartToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = FlowchartToken();
			return false;
		}
		if (rest_a[rest_o] == 34) {
			this.pop();
			return this.emit(9, 1, token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
		return this.emit(10, (length < 0) ? rest_n : length, token);
	}

	bool matchDirection(Int32List kind, Int32List length) {
		kind[0] = 0;
		length[0] = 0;
		if (this._position > this._directionLineEnd) {
			int t10468_p = this.rest;
			Uint16List t10465_a = this.text_a;
			int t10466_o = t10468_p ~/ 67108864;
			int t10467_n = t10468_p % 67108864;
			int lineEnd = CharSpan.indexOfAnyCharSpanCharSpan(t10465_a, t10466_o, t10467_n, FlowchartLexer.LineTerminators, 0, FlowchartLexer.LineTerminators.length);
			this._directionLineEnd = (lineEnd < 0) ? this._text_n : (this._position + lineEnd);
			int last = CharSpan.lastIndexOfCharSpanCharSpan(this.text_a, this._text_o + this._position, this._directionLineEnd - this._position, chars("direction"), 0, 9);
			this._lastDirection = (last < 0) ? (-1) : (this._position + last);
		}
		if (this._lastDirection < this._position) {
			return false;
		}
		Int32List kinds_a = Int32List.fromList([29, 30, 31, 32, 33]);
		int kinds_o = 0;
		int kinds_n = 5;
		List<String?> names_a = <String?>["TB", "BT", "RL", "LR", "TD"];
		int names_o = 0;
		int names_n = 5;
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + this._position;
		int line_n = this._directionLineEnd - this._position;
		for (int rule = 0; rule < kinds_n; rule++) {
			for (int at = CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, line_n, chars("direction"), 0, 9); at >= 0; at = CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, at, chars("direction"), 0, 9)) {
				int after = (this._position + at) + "direction".length;
				int space = after;
				while ((space < this._text_n) && PreambleParser.isSpace(this.text_a[this._text_o + space])) {
					space++;
				}
				if ((space > after) && CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + space, this._text_n - space, chars(names_a[names_o + rule]!), 0, names_a[names_o + rule]!.length)) {
					int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + space, this._text_n - space, 10);
					kind[0] = kinds_a[kinds_o + rule];
					length[0] = ((end < 0) ? this._text_n : (space + end)) - this._position;
					return true;
				}
			}
		}
		return false;
	}

	static int accStatement(Uint16List rest_a, int rest_o, int rest_n, String name, int mark) {
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(name), 0, name.length)) {
			return 0;
		}
		int at = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, name.length);
		return ((at < rest_n) && (rest_a[rest_o + at] == mark)) ? FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, at + 1) : 0;
	}

	static int spaceRun(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static bool keyword(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length) && (((rest_n == keyword.length) || (!FlowchartText.isWordChar(rest_a[rest_o + keyword.length]))) || (!FlowchartText.isWordChar(keyword.codeUnitAt(keyword.length - 1))));
	}

	static int keywordLength(int kind) {
		return (kind == 15) ? "style".length : ((kind == 16) ? "default".length : ((kind == 17) ? "linkStyle".length : ((kind == 18) ? "interpolate".length : ((kind == 19) ? "classDef".length : "class".length))));
	}

	static int graphKeyword(Uint16List rest_a, int rest_o, int rest_n) {
		List<String?> t10469_a = <String?>["flowchart-elk", "swimlane-beta", "graph", "flowchart"];
		int t10470_o = 0;
		int t10471_n = 4;
		for (int t10472_i = 0; t10472_i < t10471_n; t10472_i++) {
			String keyword = t10469_a[t10470_o + t10472_i]!;
			{
				if (FlowchartLexer.keyword(rest_a, rest_o, rest_n, keyword)) {
					return keyword.length;
				}
			}
		}
		return 0;
	}

	static int linkId(Uint16List rest_a, int rest_o, int rest_n) {
		int run = 0;
		int t10473_p;
		while (((run < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + run]))) && ((((((((!((t10473_p = rest_a[rest_o + run]) == 34)) && (!(t10473_p == 91))) && (!(t10473_p == 93))) && (!(t10473_p == 40))) && (!(t10473_p == 41))) && (!(t10473_p == 123))) && (!(t10473_p == 125))) && (!(t10473_p == 124)))) {
			run++;
		}
		for (int at = run - 1; at >= 1; at--) {
			int t10474_p = 0;
			if (((rest_a[rest_o + at] == 64) && ((at + 1) < rest_n)) && ((!((t10474_p = rest_a[rest_o + (at + 1)]) == 123)) && (!(t10474_p == 34)))) {
				return at + 1;
			}
		}
		return 0;
	}

	static int link(Uint16List rest_a, int rest_o, int rest_n, int line) {
		int at = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		int t10475_p = 0;
		if ((at < rest_n) && ((((t10475_p = rest_a[rest_o + at]) == 120) || (t10475_p == 111)) || (t10475_p == 60))) {
			int length = FlowchartLexer.linkBody(rest_a, rest_o, rest_n, at + 1, line);
			if (length > 0) {
				return length;
			}
		}
		return FlowchartLexer.linkBody(rest_a, rest_o, rest_n, at, line);
	}

	static int linkBody(Uint16List rest_a, int rest_o, int rest_n, int at, int line) {
		int end;
		if (line == 46) {
			int dots = ((((at < rest_n) && (rest_a[rest_o + at] == 45)) && ((at + 1) < rest_n)) && (rest_a[rest_o + (at + 1)] == 46)) ? (at + 1) : at;
			end = dots;
			while ((end < rest_n) && (rest_a[rest_o + end] == 46)) {
				end++;
			}
			if (((end == dots) || (end >= rest_n)) || (rest_a[rest_o + end] != 45)) {
				return 0;
			}
			end++;
			int t10476_p = 0;
			if ((end < rest_n) && ((((t10476_p = rest_a[rest_o + end]) == 120) || (t10476_p == 111)) || (t10476_p == 62))) {
				end++;
			}
			return FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, end);
		}
		end = at;
		while ((end < rest_n) && (rest_a[rest_o + end] == line)) {
			end++;
		}
		int run = end - at;
		int t10477_p = 0;
		if (((run >= 2) && (end < rest_n)) && ((((t10477_p = rest_a[rest_o + end]) == 120) || (t10477_p == 111)) || (t10477_p == 62))) {
			return FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, end + 1);
		}
		return (run >= 3) ? FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, end) : 0;
	}

	static int startLink(Uint16List rest_a, int rest_o, int rest_n, int line) {
		int at = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		int t10478_p = 0;
		if ((at < rest_n) && ((((t10478_p = rest_a[rest_o + at]) == 120) || (t10478_p == 111)) || (t10478_p == 60))) {
			int length = FlowchartLexer.startLinkBody(rest_a, rest_o, rest_n, at + 1, line);
			if (length > 0) {
				return length;
			}
		}
		return FlowchartLexer.startLinkBody(rest_a, rest_o, rest_n, at, line);
	}

	static int startLinkBody(Uint16List rest_a, int rest_o, int rest_n, int at, int line) {
		int second = (line == 46) ? 46 : line;
		int first = (line == 46) ? 45 : line;
		return ((((at + 1) < rest_n) && (rest_a[rest_o + at] == first)) && (rest_a[rest_o + (at + 1)] == second)) ? FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, at + 2) : 0;
	}

	static int invisibleLink(Uint16List rest_a, int rest_o, int rest_n) {
		int at = FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		int end = at;
		while ((end < rest_n) && (rest_a[rest_o + end] == 126)) {
			end++;
		}
		return ((end - at) >= 3) ? FlowchartLexer.spaceRun(rest_a, rest_o, rest_n, end) : 0;
	}

	static int nodeString(Uint16List rest_a, int rest_o, int rest_n) {
		int length = 0;
		while (length < rest_n) {
			int c = rest_a[rest_o + length];
			if (CharIsAscii.isAsciiLetterOrDigit(c) || CharSpan.containsCharSpanChar(FlowchartLexer.NodeStringChars, 0, FlowchartLexer.NodeStringChars.length, c)) {
				length++;
			} else {
				int t10479_p = 0;
				if (((c == 45) && ((length + 1) < rest_n)) && (((!((t10479_p = rest_a[rest_o + (length + 1)]) == 62)) && (!(t10479_p == 45))) && (!(t10479_p == 46)))) {
					length++;
				} else if ((c == 61) && (((length + 1) >= rest_n) || (rest_a[rest_o + (length + 1)] != 61))) {
					length++;
				} else {
					break;
				}
			}
		}
		return length;
	}

	static int newLineRun(Uint16List rest_a, int rest_o, int rest_n) {
		int length = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10);
		return (length < 0) ? rest_n : length;
	}

	static bool isUnicodeText(int c) {
		if (c < 170) {
			return false;
		}
		Uint16List ranges_a = FlowchartLexer.UnicodeTextRanges;
		int ranges_o = 0;
		int ranges_n = FlowchartLexer.UnicodeTextRanges.length;
		int low = 0;
		int high = (ranges_n ~/ 2) - 1;
		while (low <= high) {
			int middle = (low + high) ~/ 2;
			if (c < ranges_a[ranges_o + (middle * 2)]) {
				high = middle - 1;
			} else if (c > ranges_a[ranges_o + ((middle * 2) + 1)]) {
				low = middle + 1;
			} else {
				return true;
			}
		}
		return false;
	}
}
