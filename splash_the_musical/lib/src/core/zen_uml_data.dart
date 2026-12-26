// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlData {
	static const String DefaultStarter = "_STARTER_";
	final Map<String, ZenUmlDataParticipant> _byName = <String, ZenUmlDataParticipant>{};
	final List<ZenUmlDataParticipant> _collected = <ZenUmlDataParticipant>[];
	bool _someMessageHasNoSender = false;
	int _messages = 0;
	String? title = null;
	String? starter = null;
	final List<ZenUmlDataParticipant> participants = <ZenUmlDataParticipant>[];
	final List<ZenUmlDataStatement> statements = <ZenUmlDataStatement>[];

	ZenUmlData(ZenUmlDocument document) {
		String? title = null;
		this.title = (((title = document.diagramTitle) != null) && (title!.length > 0)) ? title! : null;
		String? starter = null;
		this.starter = (((starter = (document.starter == null) ? null : document.starter!.name) != null) && (starter!.length > 0)) ? starter! : null;
	}

	static ZenUmlData from(ZenUmlDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		ZenUmlData data = ZenUmlData(document);
		data.collect(document);
		data.walk(document.statements, "_STARTER_", data.starter, null, data.starter, 0);
		if (((data._messages == 0) && (data._collected.length == 0)) || data._someMessageHasNoSender) {
			ZenUmlDataParticipant t18253_new = ZenUmlDataParticipant("_STARTER_");
			t18253_new.isStarter = true;
			data.participants.add(t18253_new);
		}
		listAddRange(data.participants, data._collected);
		return data;
	}

	void add(String name, String? type, String? stereotype, String? emoji, String? label, String? color, String? groupId, bool isStarter) {
		if (name.length == 0) {
			return;
		}
		List<ZenUmlDataParticipant?> participant = List<ZenUmlDataParticipant?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, ZenUmlDataParticipant>(this._byName, name, participant, null))) {
			participant[0] = ZenUmlDataParticipant(name);
			this._byName[name] = participant[0]!;
			this._collected.add(participant[0]!);
		}
		participant[0]!.merge(type, stereotype, emoji, label, color, groupId, isStarter);
	}

	void collect(ZenUmlDocument document) {
		List<ZenUmlDeclaration> t18254_l = document.declarations;
		int t18255_n = t18254_l.length;
		for (int t18256_i = 0; t18256_i < t18255_n; t18256_i++) {
			ZenUmlDeclaration declaration = t18254_l[t18256_i];
			{
				ZenUmlGroup? group = null;
				if ((group = declaration is ZenUmlGroup ? declaration as ZenUmlGroup : null) != null) {
					List<ZenUmlParticipant> t18257_l = group!.participants ?? (<ZenUmlParticipant>[]);
					int t18258_n = t18257_l.length;
					for (int t18259_i = 0; t18259_i < t18258_n; t18259_i++) {
						ZenUmlParticipant participant = t18257_l[t18259_i];
						{
							this.declare(participant, group!.name);
						}
					}
				} else {
					this.declare(declaration as ZenUmlParticipant, null);
				}
			}
		}
		String? starter = null;
		if ((starter = this.starter) != null) {
			this.add(starter!, null, null, null, null, null, null, true);
		}
		this.collectStatements(document.statements, null);
	}

	void declare(ZenUmlParticipant participant, String? groupId) {
		String name = ((participant.name ?? "").isEmpty) ? "Missing `Participant`" : participant.name!;
		this.add(name, participant.type, participant.stereotype, participant.emoji, participant.label, participant.color, groupId, false);
	}

	void collectStatements(List<ZenUmlStatement>? statements, String? owner) {
		List<ZenUmlStatement> t18261_l = statements ?? (<ZenUmlStatement>[]);
		int t18262_n = t18261_l.length;
		for (int t18263_i = 0; t18263_i < t18262_n; t18263_i++) {
			ZenUmlStatement statement = t18261_l[t18263_i];
			{
				String? origin = owner ?? this.starter;
				ZenUmlMessage? message = null;
				ZenUmlAsyncMessage? async_ = null;
				ZenUmlCreation? creation = null;
				ZenUmlReturnMessage? reply = null;
				ZenUmlReturn? return_ = null;
				ZenUmlAlt? alt = null;
				ZenUmlTry? try_ = null;
				ZenUmlFragment? fragment = null;
				ZenUmlRef? ref_ = null;
				ZenUmlStatement t18264_s = statement;
				if ((message = t18264_s is ZenUmlMessage ? t18264_s as ZenUmlMessage : null) != null) {
					this.message(message!.from ?? origin);
					this.addEndpoint(message!.from, message!.fromEmoji);
					this.addEndpoint(message!.to, message!.toEmoji);
					this.collectStatements(message!.statements, message!.to ?? owner);
				} else if ((async_ = t18264_s is ZenUmlAsyncMessage ? t18264_s as ZenUmlAsyncMessage : null) != null) {
					this.message(async_!.from ?? origin);
					this.addEndpoint(async_!.from, async_!.fromEmoji);
					this.addEndpoint(async_!.to, async_!.toEmoji);
				} else if ((creation = t18264_s is ZenUmlCreation ? t18264_s as ZenUmlCreation : null) != null) {
					String created = ZenUmlData.creationOwner(creation!);
					this.add(created, null, null, null, null, null, null, false);
					this.message(origin);
					this.collectStatements(creation!.statements, created);
				} else if ((reply = t18264_s is ZenUmlReturnMessage ? t18264_s as ZenUmlReturnMessage : null) != null) {
					this.message(reply!.from);
					this.addEndpoint(reply!.from, reply!.fromEmoji);
					this.addEndpoint(reply!.to, reply!.toEmoji);
				} else if ((return_ = t18264_s is ZenUmlReturn ? t18264_s as ZenUmlReturn : null) != null) {
					this.message(origin);
					if (origin != null) {
						this.add(origin!, null, null, null, null, null, null, false);
					}
					this.collectExpression(return_!.expression);
				} else if ((alt = t18264_s is ZenUmlAlt ? t18264_s as ZenUmlAlt : null) != null) {
					this.collectStatements(alt!.statements, owner);
					List<ZenUmlBranch> t18265_l = alt!.elseIfs;
					int t18266_n = t18265_l.length;
					for (int t18267_i = 0; t18267_i < t18266_n; t18267_i++) {
						ZenUmlBranch branch = t18265_l[t18267_i];
						{
							this.collectStatements(branch.statements, owner);
						}
					}
					this.collectStatements((alt!.else_ == null) ? null : alt!.else_!.statements, owner);
				} else if ((try_ = t18264_s is ZenUmlTry ? t18264_s as ZenUmlTry : null) != null) {
					this.collectStatements(try_!.statements, owner);
					List<ZenUmlBranch> t18268_l = try_!.catches;
					int t18269_n = t18268_l.length;
					for (int t18270_i = 0; t18270_i < t18269_n; t18270_i++) {
						ZenUmlBranch branch = t18268_l[t18270_i];
						{
							this.collectStatements(branch.statements, owner);
						}
					}
					this.collectStatements(try_!.finally_, owner);
				} else if ((fragment = t18264_s is ZenUmlFragment ? t18264_s as ZenUmlFragment : null) != null) {
					this.collectStatements(fragment!.statements, owner);
				} else if ((ref_ = t18264_s is ZenUmlRef ? t18264_s as ZenUmlRef : null) != null) {
					List<String> names = ZenUmlData.refNames(ref_!.text);
					for (int i = 1; i < names.length; i++) {
						this.add(names[i], null, null, null, null, null, null, false);
					}
				}
			}
		}
	}

	void message(String? from) {
		this._messages++;
		this._someMessageHasNoSender |= (from ?? "").isEmpty;
	}

	void addEndpoint(String? name, String? emoji) {
		if (name != null) {
			this.add(name!, null, null, emoji, null, null, null, false);
		}
	}

	void collectExpression(String? expression) {
		List<String> t18271_l = ZenUmlData.expressionParticipants(expression);
		int t18272_n = t18271_l.length;
		for (int t18273_i = 0; t18273_i < t18272_n; t18273_i++) {
			String name = t18271_l[t18273_i];
			{
				this.add(name, null, null, null, null, null, null, false);
			}
		}
	}

	static List<String> expressionParticipants(String? expression) {
		List<String> names = <String>[];
		if (expression == null) {
			return names;
		}
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(16);
		try {
			ZenUmlLexer.lex(chars(expression!), 0, expression!.length, tokens);
			int depth = 0;
			ZenUmlToken? previous = null;
			for (int i = 0; i < tokens.count; i++) {
				ZenUmlToken token = tokens.getItem(i);
				if (!token.isVisible) {
					continue;
				}
				if (token.kind == 36) {
					depth++;
				} else if (token.kind == 37) {
					depth--;
				} else if (((depth == 0) && ZenUmlData.isName(token.kind)) && ((!(previous != null)) || (previous!.kind != 62))) {
					int t18278_p = tokens.asSpan();
					List<ZenUmlToken?> t18275_a = tokens._items ?? (const <ZenUmlToken?>[]);
					int t18276_o = t18278_p ~/ 67108864;
					int t18277_n = t18278_p % 67108864;
					ZenUmlToken next = ZenUmlData.nextVisible(t18275_a, t18276_o, t18277_n, i + 1);
					if ((next.kind == 62) || ((previous != null) && (previous!.kind == 47))) {
						Uint16List text_a = chars(expression!);
						int text_o = token.start;
						int text_n = token.length;
						int t18279_p;
						names.add((((t18279_p = token.kind) == 63) || (t18279_p == 68)) ? (String.fromCharCodes(text_a, text_o, text_o + text_n)) : ZenUmlText.formatCharSpan(text_a, text_o, text_n));
					}
				}
				previous = token;
			}
		} finally {
			tokens.dispose();
		}
		return names;
	}

	void walk(List<ZenUmlStatement>? statements, String origin, String? parsedOrigin, String? owner, String? returnTo, int depth) {
		List<ZenUmlStatement> t18280_l = statements ?? (<ZenUmlStatement>[]);
		int t18281_n = t18280_l.length;
		for (int t18282_i = 0; t18282_i < t18281_n; t18282_i++) {
			ZenUmlStatement statement = t18280_l[t18282_i];
			{
				String? comment = ZenUmlData.commentText(statement.comment);
				ZenUmlMessage? message = null;
				ZenUmlAsyncMessage? async_ = null;
				ZenUmlCreation? creation = null;
				ZenUmlReturnMessage? reply = null;
				ZenUmlReturn? return_ = null;
				ZenUmlDivider? divider = null;
				ZenUmlAlt? alt = null;
				ZenUmlTry? try_ = null;
				ZenUmlFragment? fragment = null;
				ZenUmlRef? ref_ = null;
				ZenUmlStatement t18283_s = statement;
				if ((message = t18283_s is ZenUmlMessage ? t18283_s as ZenUmlMessage : null) != null) {
					String from = message!.from ?? (parsedOrigin ?? origin);
					String to = message!.to ?? (owner ?? "_STARTER_");
					ZenUmlAssignment? assignment = null;
					ZenUmlDataStatement t18284_new = ZenUmlDataStatement(0, statement);
					t18284_new.from = from;
					t18284_new.to = to;
					t18284_new.label = ZenUmlData.signatureLabel(message!.signature);
					t18284_new.comment = comment;
					t18284_new.assignmentReturn = ((assignment = message!.assignment) != null) ? ZenUmlText.formatCharSpan(chars(assignment!.assignee), 0, assignment!.assignee.length) : null;
					t18284_new.depth = depth;
					this.statements.add(t18284_new);
					this.walk(message!.statements, to, message!.to ?? (owner ?? parsedOrigin), message!.to ?? owner, message!.from ?? parsedOrigin, depth + 1);
				} else if ((async_ = t18283_s is ZenUmlAsyncMessage ? t18283_s as ZenUmlAsyncMessage : null) != null) {
					String from = async_!.from ?? (parsedOrigin ?? origin);
					int t18289_p = ZenUmlText.trim(chars(async_!.content ?? ""), 0, (async_!.content ?? "").length);
					Uint16List t18286_a = chars(async_!.content ?? "");
					int t18287_o = t18289_p ~/ 67108864;
					int t18288_n = t18289_p % 67108864;
					String label = String.fromCharCodes(t18286_a, t18287_o, t18287_o + t18288_n);
					if (async_!.reply) {
						ZenUmlDataStatement t18290_new = ZenUmlDataStatement(3, statement);
						t18290_new.from = from;
						t18290_new.to = async_!.to ?? (returnTo ?? "_STARTER_");
						Uint16List t18291_a = chars(ZenUmlText.formatCharSpan(chars(async_!.content ?? ""), 0, (async_!.content ?? "").length));
						int t18295_p = ZenUmlText.trim(t18291_a, 0, t18291_a.length);
						Uint16List t18292_a = t18291_a;
						int t18293_o = t18295_p ~/ 67108864;
						int t18294_n = t18295_p % 67108864;
						t18290_new.label = String.fromCharCodes(t18292_a, t18293_o, t18293_o + t18294_n);
						t18290_new.comment = comment;
						t18290_new.depth = depth;
						this.statements.add(t18290_new);
					} else {
						ZenUmlDataStatement t18296_new = ZenUmlDataStatement(1, statement);
						t18296_new.from = from;
						t18296_new.to = async_!.to ?? (owner ?? from);
						t18296_new.label = label;
						t18296_new.comment = comment;
						t18296_new.depth = depth;
						this.statements.add(t18296_new);
					}
				} else if ((creation = t18283_s is ZenUmlCreation ? t18283_s as ZenUmlCreation : null) != null) {
					String to = ZenUmlData.creationOwner(creation!);
					String? parameters = null;
					ZenUmlAssignment? assignment = null;
					ZenUmlDataStatement t18297_new = ZenUmlDataStatement(2, statement);
					t18297_new.from = parsedOrigin ?? origin;
					t18297_new.to = to;
					t18297_new.label = "\u00ab${(((parameters = ZenUmlData.parametersLabel(creation!.parameters)) != null) && (parameters!.length > 0)) ? parameters! : "create"}\u00bb";
					t18297_new.comment = comment;
					t18297_new.assignmentReturn = ((assignment = creation!.assignment) != null) ? ZenUmlText.formatCharSpan(chars(assignment!.assignee), 0, assignment!.assignee.length) : null;
					t18297_new.depth = depth;
					this.statements.add(t18297_new);
					this.walk(creation!.statements, to, to, to, parsedOrigin, depth + 1);
				} else if ((reply = t18283_s is ZenUmlReturnMessage ? t18283_s as ZenUmlReturnMessage : null) != null) {
					ZenUmlDataStatement t18301_new = ZenUmlDataStatement(3, statement);
					t18301_new.from = reply!.from;
					t18301_new.to = reply!.to ?? (returnTo ?? "_STARTER_");
					Uint16List t18302_a = chars(ZenUmlText.formatCharSpan(chars(reply!.content ?? ""), 0, (reply!.content ?? "").length));
					int t18306_p = ZenUmlText.trim(t18302_a, 0, t18302_a.length);
					Uint16List t18303_a = t18302_a;
					int t18304_o = t18306_p ~/ 67108864;
					int t18305_n = t18306_p % 67108864;
					t18301_new.label = String.fromCharCodes(t18303_a, t18304_o, t18304_o + t18305_n);
					t18301_new.comment = comment;
					t18301_new.depth = depth;
					this.statements.add(t18301_new);
				} else if ((return_ = t18283_s is ZenUmlReturn ? t18283_s as ZenUmlReturn : null) != null) {
					String? expression = null;
					ZenUmlDataStatement t18307_new = ZenUmlDataStatement(3, statement);
					t18307_new.from = parsedOrigin ?? origin;
					t18307_new.to = returnTo ?? "_STARTER_";
					String t18314_c;
					if ((expression = return_!.expression) != null) {
						Uint16List t18309_a = chars(ZenUmlText.formatCharSpan(chars(expression!), 0, expression!.length));
						int t18313_p = ZenUmlText.trim(t18309_a, 0, t18309_a.length);
						Uint16List t18310_a = t18309_a;
						int t18311_o = t18313_p ~/ 67108864;
						int t18312_n = t18313_p % 67108864;
						t18314_c = String.fromCharCodes(t18310_a, t18311_o, t18311_o + t18312_n);
					} else {
						t18314_c = "";
					}
					t18307_new.label = t18314_c;
					t18307_new.comment = comment;
					t18307_new.depth = depth;
					this.statements.add(t18307_new);
				} else if ((divider = t18283_s is ZenUmlDivider ? t18283_s as ZenUmlDivider : null) != null) {
					ZenUmlDataStatement t18315_new = ZenUmlDataStatement(4, statement);
					t18315_new.label = ZenUmlData.dividerLabel(divider!.text);
					t18315_new.depth = depth;
					this.statements.add(t18315_new);
				} else if ((alt = t18283_s is ZenUmlAlt ? t18283_s as ZenUmlAlt : null) != null) {
					List<String> sections = <String>[];
					List<ZenUmlBranch> t18316_l = alt!.elseIfs;
					int t18317_n = t18316_l.length;
					for (int t18318_i = 0; t18318_i < t18317_n; t18318_i++) {
						ZenUmlBranch branch = t18316_l[t18318_i];
						{
							sections.add(ZenUmlData.conditionLabel(branch.condition));
						}
					}
					if (alt!.else_ != null) {
						sections.add("else");
					}
					this.statements.add(ZenUmlData.fragment(statement, "alt", ZenUmlData.conditionLabel(alt!.condition), sections, comment, depth));
					this.walk(alt!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
					List<ZenUmlBranch> t18319_l = alt!.elseIfs;
					int t18320_n = t18319_l.length;
					for (int t18321_i = 0; t18321_i < t18320_n; t18321_i++) {
						ZenUmlBranch branch = t18319_l[t18321_i];
						{
							this.walk(branch.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}
					}
					this.walk((alt!.else_ == null) ? null : alt!.else_!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
				} else if ((try_ = t18283_s is ZenUmlTry ? t18283_s as ZenUmlTry : null) != null) {
					List<String> sections = <String>[];
					List<ZenUmlBranch> t18322_l = try_!.catches;
					int t18323_n = t18322_l.length;
					for (int t18324_i = 0; t18324_i < t18323_n; t18324_i++) {
						ZenUmlBranch branch = t18322_l[t18324_i];
						{
							String parameters = ZenUmlData.parametersLabel(branch.condition);
							sections.add((parameters.length > 0) ? "catch(${parameters})" : "catch");
						}
					}
					if (try_!.finally_ != null) {
						sections.add("finally");
					}
					this.statements.add(ZenUmlData.fragment(statement, "tcf", "", sections, comment, depth));
					this.walk(try_!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
					List<ZenUmlBranch> t18325_l = try_!.catches;
					int t18326_n = t18325_l.length;
					for (int t18327_i = 0; t18327_i < t18326_n; t18327_i++) {
						ZenUmlBranch branch = t18325_l[t18327_i];
						{
							this.walk(branch.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}
					}
					this.walk(try_!.finally_, origin, parsedOrigin, owner, returnTo, depth + 1);
				} else if ((fragment = t18283_s is ZenUmlFragment ? t18283_s as ZenUmlFragment : null) != null) {
					int t18328_s;
					String kind = ((t18328_s = fragment!.kind) == 0) ? "loop" : ((t18328_s == 1) ? "opt" : ((t18328_s == 2) ? "par" : ((t18328_s == 3) ? "critical" : "section")));
					String label = (fragment!.kind == 4) ? "" : ZenUmlData.conditionLabel(fragment!.condition);
					List<String> sections = <String>[];
					List<ZenUmlStatement>? inner = null;
					if ((fragment!.kind == 2) && (((inner = fragment!.statements) != null) && (inner!.length > 1))) {
						for (int i = 1; i < inner!.length; i++) {
							sections.add("");
						}
					}
					this.statements.add(ZenUmlData.fragment(statement, kind, label, sections, comment, depth));
					this.walk(fragment!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
				} else if ((ref_ = t18283_s is ZenUmlRef ? t18283_s as ZenUmlRef : null) != null) {
					this.statements.add(ZenUmlData.fragment(statement, "ref", ZenUmlText.formatCharSpan(chars("ref(${ref_!.text})"), 0, "ref(${ref_!.text})".length), <String>[], comment, depth));
				}
			}
		}
	}

	static ZenUmlDataStatement fragment(ZenUmlStatement statement, String kind, String label, List<String> sections, String? comment, int depth) {
		ZenUmlDataStatement t18331_new = ZenUmlDataStatement(5, statement);
		t18331_new.fragmentKind = kind;
		t18331_new.label = label;
		t18331_new.sections = sections;
		t18331_new.comment = comment;
		t18331_new.depth = depth;
		return t18331_new;
	}

	static String creationOwner(ZenUmlCreation creation) {
		String? constructor_ = null;
		if (!(((constructor_ = creation.constructor_) != null) && (constructor_!.length > 0))) {
			return "Missing Constructor";
		}
		ZenUmlAssignment? assignment = null;
		return ((assignment = creation.assignment) != null) ? "${ZenUmlText.formatCharSpan(chars(assignment!.assignee), 0, assignment!.assignee.length)}:${constructor_!}" : constructor_!;
	}

	static String signatureLabel(String? signature) {
		if (signature == null) {
			return "";
		}
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(16);
		try {
			ZenUmlLexer.lex(chars(signature!), 0, signature!.length, tokens);
			StringBuffer label = StringBuffer();
			int depth = 0;
			int start = -1;
			int end = 0;
			int t18339_p = tokens.asSpan();
			List<ZenUmlToken?> t18336_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18337_o = t18339_p ~/ 67108864;
			int t18338_n = t18339_p % 67108864;
			List<ZenUmlToken?> t18340_a = t18336_a;
			int t18341_o = t18337_o;
			int t18342_n = t18338_n;
			for (int t18343_i = 0; t18343_i < t18342_n; t18343_i++) {
				ZenUmlToken token = t18340_a[t18341_o + t18343_i]!;
				{
					if ((!token.isVisible) || (token.kind == 0)) {
						continue;
					}
					if (((depth == 0) && (token.kind == 62)) && (start >= 0)) {
						(((label..write(ZenUmlText.formatCharSpan(chars(signature!), start, end - start) ?? "")))..writeCharCode(46));
						start = -1;
						continue;
					}
					if (start < 0) {
						start = token.start;
					}
					end = token.end;
					depth += (token.kind == 36) ? 1 : ((token.kind == 37) ? (-1) : 0);
				}
			}
			if (start >= 0) {
				(label..write(ZenUmlText.formatCharSpan(chars(signature!), start, end - start) ?? ""));
			}
			Uint16List t18344_a = chars(label.toString());
			int t18348_p = ZenUmlText.trim(t18344_a, 0, t18344_a.length);
			Uint16List t18345_a = t18344_a;
			int t18346_o = t18348_p ~/ 67108864;
			int t18347_n = t18348_p % 67108864;
			return String.fromCharCodes(t18345_a, t18346_o, t18346_o + t18347_n);
		} finally {
			tokens.dispose();
		}
	}

	static String parametersLabel(String? parameters) {
		if ((parameters ?? "").isEmpty) {
			return "";
		}
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(16);
		try {
			ZenUmlLexer.lex(chars(parameters!), 0, parameters!.length, tokens);
			List<ZenUmlToken> visible = <ZenUmlToken>[];
			int t18353_p = tokens.asSpan();
			List<ZenUmlToken?> t18350_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18351_o = t18353_p ~/ 67108864;
			int t18352_n = t18353_p % 67108864;
			List<ZenUmlToken?> t18354_a = t18350_a;
			int t18355_o = t18351_o;
			int t18356_n = t18352_n;
			for (int t18357_i = 0; t18357_i < t18356_n; t18357_i++) {
				ZenUmlToken token = t18354_a[t18355_o + t18357_i]!;
				{
					if (token.isVisible && (token.kind != 0)) {
						visible.add(token);
					}
				}
			}
			List<String> parts = <String>[];
			int depth = 0;
			int first = 0;
			for (int i = 0; i <= visible.length; i++) {
				if (i < visible.length) {
					int kind = visible[i].kind;
					depth += (kind == 36) ? 1 : ((kind == 37) ? (-1) : 0);
					if ((kind != 34) || (depth != 0)) {
						continue;
					}
				}
				if (i > first) {
					parts.add(ZenUmlData.parameter(parameters!, ListMembers.getRange<ZenUmlToken>(visible, first, i - first)));
				}
				first = i + 1;
			}
			return StringJoin.joinCharIEnumerable(44, parts);
		} finally {
			tokens.dispose();
		}
	}

	static String parameter(String text, List<ZenUmlToken> tokens) {
		String textFn(ZenUmlToken token) {
			int t18358_b = token.start;
			int t18359_b = token.length;
			return text.substring(t18358_b, t18358_b + t18359_b);
		}
		int t18360_p = 0;
		if (((tokens.length >= 2) && (((t18360_p = tokens[0].kind) == 63) || (t18360_p == 68))) && (tokens[1].kind == 35)) {
			String value = (tokens.length > 2) ? ZenUmlText.formatCharSpan(chars(text), tokens[2].start, tokens[tokens.length - 1].end - tokens[2].start) : "";
			return "${textFn(tokens[0])}=${value}";
		}
		int t18361_p = 0;
		if (((tokens.length == 2) && ZenUmlData.isName(tokens[0].kind)) && (((t18361_p = tokens[1].kind) == 63) || (t18361_p == 68))) {
			return "${textFn(tokens[0])} ${textFn(tokens[1])}";
		}
		return ZenUmlText.formatCharSpan(chars(text), tokens[0].start, tokens[tokens.length - 1].end - tokens[0].start);
	}

	static String conditionLabel(String? condition) {
		return (condition == null) ? "" : ZenUmlText.formatCharSpan(chars(condition!), 0, condition!.length);
	}

	static String dividerLabel(String text) {
		Uint16List t18362_a = chars(ZenUmlText.formatCharSpan(chars(text), 0, text.length));
		int label_p = ZenUmlText.trim(t18362_a, 0, t18362_a.length);
		Uint16List label_a = t18362_a;
		int label_o = label_p ~/ 67108864;
		int label_n = label_p % 67108864;
		int start = 0;
		while ((start < label_n) && (label_a[label_o + start] == 61)) {
			start++;
		}
		int end = label_n;
		while ((end > start) && (label_a[label_o + (end - 1)] == 61)) {
			end--;
		}
		int t18366_p = ZenUmlText.trim(label_a, label_o + start, end - start);
		Uint16List t18363_a = label_a;
		int t18364_o = t18366_p ~/ 67108864;
		int t18365_n = t18366_p % 67108864;
		return String.fromCharCodes(t18363_a, t18364_o, t18364_o + t18365_n);
	}

	static String? commentText(String? raw) {
		if (raw == null) {
			return null;
		}
		int t18370_p = ZenUmlText.trim(chars(raw!), 0, raw!.length);
		Uint16List t18367_a = chars(raw!);
		int t18368_o = t18370_p ~/ 67108864;
		int t18369_n = t18370_p % 67108864;
		List<String?> lines = (String.fromCharCodes(t18367_a, t18368_o, t18368_o + t18369_n)).split(String.fromCharCode(10));
		String? last = lines[lines.length - 1];
		String text = ZenUmlData.stripStyles(last!);
		String joined = "${StringJoin.joinCharStringArray(10, lines.sublist(0, lines.length - 1))}\n${text}";
		int t18374_p = ZenUmlText.trim(chars(joined), 0, joined.length);
		Uint16List t18371_a = chars(joined);
		int t18372_o = t18374_p ~/ 67108864;
		int t18373_n = t18374_p % 67108864;
		String trimmed = String.fromCharCodes(t18371_a, t18372_o, t18372_o + t18373_n);
		return (trimmed.length > 0) ? trimmed : null;
	}

	static String stripStyles(String line) {
		int at = 0;
		int? lastMatch = null;
		while (at < line.length) {
			int c = line.codeUnitAt(at);
			int close = (c == 60) ? 62 : ((c == 40) ? 41 : ((c == 91) ? 93 : 0));
			if (close != 0) {
				int end = line.indexOf(String.fromCharCode(close), at + 1);
				if (end < 0) {
					at++;
					continue;
				}
				lastMatch = end + 1;
				at = end + 1;
			} else if ((((c == 62) || (c == 41)) || (c == 93)) || PreambleParser.isSpace(c)) {
				at++;
			} else {
				if (lastMatch != null) {
					lastMatch = at;
				}
				break;
			}
		}
		int? t18375_p;
		return ((t18375_p = lastMatch) != null) ? line.substring(t18375_p!, line.length) : line;
	}

	static List<String> refNames(String text) {
		List<String> names = <String>[];
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(8);
		try {
			ZenUmlLexer.lex(chars(text), 0, text.length, tokens);
			int t18380_p = tokens.asSpan();
			List<ZenUmlToken?> t18377_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18378_o = t18380_p ~/ 67108864;
			int t18379_n = t18380_p % 67108864;
			List<ZenUmlToken?> t18381_a = t18377_a;
			int t18382_o = t18378_o;
			int t18383_n = t18379_n;
			for (int t18384_i = 0; t18384_i < t18383_n; t18384_i++) {
				ZenUmlToken token = t18381_a[t18382_o + t18384_i]!;
				{
					if (ZenUmlData.isName(token.kind)) {
						int t18385_b = token.start;
						int t18386_b = token.length;
						names.add(text.substring(t18385_b, t18385_b + t18386_b));
					}
				}
			}
		} finally {
			tokens.dispose();
		}
		return names;
	}

	static ZenUmlToken nextVisible(List<ZenUmlToken?> tokens_a, int tokens_o, int tokens_n, int from) {
		for (int i = from; i < tokens_n; i++) {
			if (tokens_a[tokens_o + i]!.isVisible) {
				return tokens_a[tokens_o + i]!;
			}
		}
		return ZenUmlToken();
	}

	static bool isName(int kind) {
		return (((kind == 63) || (kind == 68)) || (kind == 69)) || (kind == 70);
	}
}
