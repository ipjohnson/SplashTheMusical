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
			ZenUmlDataParticipant t18086_new = ZenUmlDataParticipant("_STARTER_");
			t18086_new.isStarter = true;
			data.participants.add(t18086_new);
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
		List<ZenUmlDeclaration> t18087_l = document.declarations;
		int t18088_n = t18087_l.length;
		for (int t18089_i = 0; t18089_i < t18088_n; t18089_i++) {
			ZenUmlDeclaration declaration = t18087_l[t18089_i];
			{
				ZenUmlGroup? group = null;
				if ((group = declaration is ZenUmlGroup ? declaration as ZenUmlGroup : null) != null) {
					List<ZenUmlParticipant> t18090_l = group!.participants ?? (<ZenUmlParticipant>[]);
					int t18091_n = t18090_l.length;
					for (int t18092_i = 0; t18092_i < t18091_n; t18092_i++) {
						ZenUmlParticipant participant = t18090_l[t18092_i];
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
		List<ZenUmlStatement> t18094_l = statements ?? (<ZenUmlStatement>[]);
		int t18095_n = t18094_l.length;
		for (int t18096_i = 0; t18096_i < t18095_n; t18096_i++) {
			ZenUmlStatement statement = t18094_l[t18096_i];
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
				ZenUmlStatement t18097_s = statement;
				if ((message = t18097_s is ZenUmlMessage ? t18097_s as ZenUmlMessage : null) != null) {
					this.message(message!.from ?? origin);
					this.addEndpoint(message!.from, message!.fromEmoji);
					this.addEndpoint(message!.to, message!.toEmoji);
					this.collectStatements(message!.statements, message!.to ?? owner);
				} else if ((async_ = t18097_s is ZenUmlAsyncMessage ? t18097_s as ZenUmlAsyncMessage : null) != null) {
					this.message(async_!.from ?? origin);
					this.addEndpoint(async_!.from, async_!.fromEmoji);
					this.addEndpoint(async_!.to, async_!.toEmoji);
				} else if ((creation = t18097_s is ZenUmlCreation ? t18097_s as ZenUmlCreation : null) != null) {
					String created = ZenUmlData.creationOwner(creation!);
					this.add(created, null, null, null, null, null, null, false);
					this.message(origin);
					this.collectStatements(creation!.statements, created);
				} else if ((reply = t18097_s is ZenUmlReturnMessage ? t18097_s as ZenUmlReturnMessage : null) != null) {
					this.message(reply!.from);
					this.addEndpoint(reply!.from, reply!.fromEmoji);
					this.addEndpoint(reply!.to, reply!.toEmoji);
				} else if ((return_ = t18097_s is ZenUmlReturn ? t18097_s as ZenUmlReturn : null) != null) {
					this.message(origin);
					if (origin != null) {
						this.add(origin!, null, null, null, null, null, null, false);
					}
					this.collectExpression(return_!.expression);
				} else if ((alt = t18097_s is ZenUmlAlt ? t18097_s as ZenUmlAlt : null) != null) {
					this.collectStatements(alt!.statements, owner);
					List<ZenUmlBranch> t18098_l = alt!.elseIfs;
					int t18099_n = t18098_l.length;
					for (int t18100_i = 0; t18100_i < t18099_n; t18100_i++) {
						ZenUmlBranch branch = t18098_l[t18100_i];
						{
							this.collectStatements(branch.statements, owner);
						}
					}
					this.collectStatements((alt!.else_ == null) ? null : alt!.else_!.statements, owner);
				} else if ((try_ = t18097_s is ZenUmlTry ? t18097_s as ZenUmlTry : null) != null) {
					this.collectStatements(try_!.statements, owner);
					List<ZenUmlBranch> t18101_l = try_!.catches;
					int t18102_n = t18101_l.length;
					for (int t18103_i = 0; t18103_i < t18102_n; t18103_i++) {
						ZenUmlBranch branch = t18101_l[t18103_i];
						{
							this.collectStatements(branch.statements, owner);
						}
					}
					this.collectStatements(try_!.finally_, owner);
				} else if ((fragment = t18097_s is ZenUmlFragment ? t18097_s as ZenUmlFragment : null) != null) {
					this.collectStatements(fragment!.statements, owner);
				} else if ((ref_ = t18097_s is ZenUmlRef ? t18097_s as ZenUmlRef : null) != null) {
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
		List<String> t18104_l = ZenUmlData.expressionParticipants(expression);
		int t18105_n = t18104_l.length;
		for (int t18106_i = 0; t18106_i < t18105_n; t18106_i++) {
			String name = t18104_l[t18106_i];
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
					int t18111_p = tokens.asSpan();
					List<ZenUmlToken?> t18108_a = tokens._items ?? (const <ZenUmlToken?>[]);
					int t18109_o = t18111_p ~/ 67108864;
					int t18110_n = t18111_p % 67108864;
					ZenUmlToken next = ZenUmlData.nextVisible(t18108_a, t18109_o, t18110_n, i + 1);
					if ((next.kind == 62) || ((previous != null) && (previous!.kind == 47))) {
						Uint16List text_a = chars(expression!);
						int text_o = token.start;
						int text_n = token.length;
						int t18112_p;
						names.add((((t18112_p = token.kind) == 63) || (t18112_p == 68)) ? (String.fromCharCodes(text_a, text_o, text_o + text_n)) : ZenUmlText.formatCharSpan(text_a, text_o, text_n));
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
		List<ZenUmlStatement> t18113_l = statements ?? (<ZenUmlStatement>[]);
		int t18114_n = t18113_l.length;
		for (int t18115_i = 0; t18115_i < t18114_n; t18115_i++) {
			ZenUmlStatement statement = t18113_l[t18115_i];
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
				ZenUmlStatement t18116_s = statement;
				if ((message = t18116_s is ZenUmlMessage ? t18116_s as ZenUmlMessage : null) != null) {
					String from = message!.from ?? (parsedOrigin ?? origin);
					String to = message!.to ?? (owner ?? "_STARTER_");
					ZenUmlAssignment? assignment = null;
					ZenUmlDataStatement t18117_new = ZenUmlDataStatement(0, statement);
					t18117_new.from = from;
					t18117_new.to = to;
					t18117_new.label = ZenUmlData.signatureLabel(message!.signature);
					t18117_new.comment = comment;
					t18117_new.assignmentReturn = ((assignment = message!.assignment) != null) ? ZenUmlText.formatCharSpan(chars(assignment!.assignee), 0, assignment!.assignee.length) : null;
					t18117_new.depth = depth;
					this.statements.add(t18117_new);
					this.walk(message!.statements, to, message!.to ?? (owner ?? parsedOrigin), message!.to ?? owner, message!.from ?? parsedOrigin, depth + 1);
				} else if ((async_ = t18116_s is ZenUmlAsyncMessage ? t18116_s as ZenUmlAsyncMessage : null) != null) {
					String from = async_!.from ?? (parsedOrigin ?? origin);
					int t18122_p = ZenUmlText.trim(chars(async_!.content ?? ""), 0, (async_!.content ?? "").length);
					Uint16List t18119_a = chars(async_!.content ?? "");
					int t18120_o = t18122_p ~/ 67108864;
					int t18121_n = t18122_p % 67108864;
					String label = String.fromCharCodes(t18119_a, t18120_o, t18120_o + t18121_n);
					if (async_!.reply) {
						ZenUmlDataStatement t18123_new = ZenUmlDataStatement(3, statement);
						t18123_new.from = from;
						t18123_new.to = async_!.to ?? (returnTo ?? "_STARTER_");
						Uint16List t18124_a = chars(ZenUmlText.formatCharSpan(chars(async_!.content ?? ""), 0, (async_!.content ?? "").length));
						int t18128_p = ZenUmlText.trim(t18124_a, 0, t18124_a.length);
						Uint16List t18125_a = t18124_a;
						int t18126_o = t18128_p ~/ 67108864;
						int t18127_n = t18128_p % 67108864;
						t18123_new.label = String.fromCharCodes(t18125_a, t18126_o, t18126_o + t18127_n);
						t18123_new.comment = comment;
						t18123_new.depth = depth;
						this.statements.add(t18123_new);
					} else {
						ZenUmlDataStatement t18129_new = ZenUmlDataStatement(1, statement);
						t18129_new.from = from;
						t18129_new.to = async_!.to ?? (owner ?? from);
						t18129_new.label = label;
						t18129_new.comment = comment;
						t18129_new.depth = depth;
						this.statements.add(t18129_new);
					}
				} else if ((creation = t18116_s is ZenUmlCreation ? t18116_s as ZenUmlCreation : null) != null) {
					String to = ZenUmlData.creationOwner(creation!);
					String? parameters = null;
					ZenUmlAssignment? assignment = null;
					ZenUmlDataStatement t18130_new = ZenUmlDataStatement(2, statement);
					t18130_new.from = parsedOrigin ?? origin;
					t18130_new.to = to;
					t18130_new.label = "\u00ab${(((parameters = ZenUmlData.parametersLabel(creation!.parameters)) != null) && (parameters!.length > 0)) ? parameters! : "create"}\u00bb";
					t18130_new.comment = comment;
					t18130_new.assignmentReturn = ((assignment = creation!.assignment) != null) ? ZenUmlText.formatCharSpan(chars(assignment!.assignee), 0, assignment!.assignee.length) : null;
					t18130_new.depth = depth;
					this.statements.add(t18130_new);
					this.walk(creation!.statements, to, to, to, parsedOrigin, depth + 1);
				} else if ((reply = t18116_s is ZenUmlReturnMessage ? t18116_s as ZenUmlReturnMessage : null) != null) {
					ZenUmlDataStatement t18134_new = ZenUmlDataStatement(3, statement);
					t18134_new.from = reply!.from;
					t18134_new.to = reply!.to ?? (returnTo ?? "_STARTER_");
					Uint16List t18135_a = chars(ZenUmlText.formatCharSpan(chars(reply!.content ?? ""), 0, (reply!.content ?? "").length));
					int t18139_p = ZenUmlText.trim(t18135_a, 0, t18135_a.length);
					Uint16List t18136_a = t18135_a;
					int t18137_o = t18139_p ~/ 67108864;
					int t18138_n = t18139_p % 67108864;
					t18134_new.label = String.fromCharCodes(t18136_a, t18137_o, t18137_o + t18138_n);
					t18134_new.comment = comment;
					t18134_new.depth = depth;
					this.statements.add(t18134_new);
				} else if ((return_ = t18116_s is ZenUmlReturn ? t18116_s as ZenUmlReturn : null) != null) {
					String? expression = null;
					ZenUmlDataStatement t18140_new = ZenUmlDataStatement(3, statement);
					t18140_new.from = parsedOrigin ?? origin;
					t18140_new.to = returnTo ?? "_STARTER_";
					String t18147_c;
					if ((expression = return_!.expression) != null) {
						Uint16List t18142_a = chars(ZenUmlText.formatCharSpan(chars(expression!), 0, expression!.length));
						int t18146_p = ZenUmlText.trim(t18142_a, 0, t18142_a.length);
						Uint16List t18143_a = t18142_a;
						int t18144_o = t18146_p ~/ 67108864;
						int t18145_n = t18146_p % 67108864;
						t18147_c = String.fromCharCodes(t18143_a, t18144_o, t18144_o + t18145_n);
					} else {
						t18147_c = "";
					}
					t18140_new.label = t18147_c;
					t18140_new.comment = comment;
					t18140_new.depth = depth;
					this.statements.add(t18140_new);
				} else if ((divider = t18116_s is ZenUmlDivider ? t18116_s as ZenUmlDivider : null) != null) {
					ZenUmlDataStatement t18148_new = ZenUmlDataStatement(4, statement);
					t18148_new.label = ZenUmlData.dividerLabel(divider!.text);
					t18148_new.depth = depth;
					this.statements.add(t18148_new);
				} else if ((alt = t18116_s is ZenUmlAlt ? t18116_s as ZenUmlAlt : null) != null) {
					List<String> sections = <String>[];
					List<ZenUmlBranch> t18149_l = alt!.elseIfs;
					int t18150_n = t18149_l.length;
					for (int t18151_i = 0; t18151_i < t18150_n; t18151_i++) {
						ZenUmlBranch branch = t18149_l[t18151_i];
						{
							sections.add(ZenUmlData.conditionLabel(branch.condition));
						}
					}
					if (alt!.else_ != null) {
						sections.add("else");
					}
					this.statements.add(ZenUmlData.fragment(statement, "alt", ZenUmlData.conditionLabel(alt!.condition), sections, comment, depth));
					this.walk(alt!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
					List<ZenUmlBranch> t18152_l = alt!.elseIfs;
					int t18153_n = t18152_l.length;
					for (int t18154_i = 0; t18154_i < t18153_n; t18154_i++) {
						ZenUmlBranch branch = t18152_l[t18154_i];
						{
							this.walk(branch.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}
					}
					this.walk((alt!.else_ == null) ? null : alt!.else_!.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
				} else if ((try_ = t18116_s is ZenUmlTry ? t18116_s as ZenUmlTry : null) != null) {
					List<String> sections = <String>[];
					List<ZenUmlBranch> t18155_l = try_!.catches;
					int t18156_n = t18155_l.length;
					for (int t18157_i = 0; t18157_i < t18156_n; t18157_i++) {
						ZenUmlBranch branch = t18155_l[t18157_i];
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
					List<ZenUmlBranch> t18158_l = try_!.catches;
					int t18159_n = t18158_l.length;
					for (int t18160_i = 0; t18160_i < t18159_n; t18160_i++) {
						ZenUmlBranch branch = t18158_l[t18160_i];
						{
							this.walk(branch.statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}
					}
					this.walk(try_!.finally_, origin, parsedOrigin, owner, returnTo, depth + 1);
				} else if ((fragment = t18116_s is ZenUmlFragment ? t18116_s as ZenUmlFragment : null) != null) {
					int t18161_s;
					String kind = ((t18161_s = fragment!.kind) == 0) ? "loop" : ((t18161_s == 1) ? "opt" : ((t18161_s == 2) ? "par" : ((t18161_s == 3) ? "critical" : "section")));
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
				} else if ((ref_ = t18116_s is ZenUmlRef ? t18116_s as ZenUmlRef : null) != null) {
					this.statements.add(ZenUmlData.fragment(statement, "ref", ZenUmlText.formatCharSpan(chars("ref(${ref_!.text})"), 0, "ref(${ref_!.text})".length), <String>[], comment, depth));
				}
			}
		}
	}

	static ZenUmlDataStatement fragment(ZenUmlStatement statement, String kind, String label, List<String> sections, String? comment, int depth) {
		ZenUmlDataStatement t18164_new = ZenUmlDataStatement(5, statement);
		t18164_new.fragmentKind = kind;
		t18164_new.label = label;
		t18164_new.sections = sections;
		t18164_new.comment = comment;
		t18164_new.depth = depth;
		return t18164_new;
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
			int t18172_p = tokens.asSpan();
			List<ZenUmlToken?> t18169_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18170_o = t18172_p ~/ 67108864;
			int t18171_n = t18172_p % 67108864;
			List<ZenUmlToken?> t18173_a = t18169_a;
			int t18174_o = t18170_o;
			int t18175_n = t18171_n;
			for (int t18176_i = 0; t18176_i < t18175_n; t18176_i++) {
				ZenUmlToken token = t18173_a[t18174_o + t18176_i]!;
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
			Uint16List t18177_a = chars(label.toString());
			int t18181_p = ZenUmlText.trim(t18177_a, 0, t18177_a.length);
			Uint16List t18178_a = t18177_a;
			int t18179_o = t18181_p ~/ 67108864;
			int t18180_n = t18181_p % 67108864;
			return String.fromCharCodes(t18178_a, t18179_o, t18179_o + t18180_n);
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
			int t18186_p = tokens.asSpan();
			List<ZenUmlToken?> t18183_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18184_o = t18186_p ~/ 67108864;
			int t18185_n = t18186_p % 67108864;
			List<ZenUmlToken?> t18187_a = t18183_a;
			int t18188_o = t18184_o;
			int t18189_n = t18185_n;
			for (int t18190_i = 0; t18190_i < t18189_n; t18190_i++) {
				ZenUmlToken token = t18187_a[t18188_o + t18190_i]!;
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
			int t18191_b = token.start;
			int t18192_b = token.length;
			return text.substring(t18191_b, t18191_b + t18192_b);
		}
		int t18193_p = 0;
		if (((tokens.length >= 2) && (((t18193_p = tokens[0].kind) == 63) || (t18193_p == 68))) && (tokens[1].kind == 35)) {
			String value = (tokens.length > 2) ? ZenUmlText.formatCharSpan(chars(text), tokens[2].start, tokens[tokens.length - 1].end - tokens[2].start) : "";
			return "${textFn(tokens[0])}=${value}";
		}
		int t18194_p = 0;
		if (((tokens.length == 2) && ZenUmlData.isName(tokens[0].kind)) && (((t18194_p = tokens[1].kind) == 63) || (t18194_p == 68))) {
			return "${textFn(tokens[0])} ${textFn(tokens[1])}";
		}
		return ZenUmlText.formatCharSpan(chars(text), tokens[0].start, tokens[tokens.length - 1].end - tokens[0].start);
	}

	static String conditionLabel(String? condition) {
		return (condition == null) ? "" : ZenUmlText.formatCharSpan(chars(condition!), 0, condition!.length);
	}

	static String dividerLabel(String text) {
		Uint16List t18195_a = chars(ZenUmlText.formatCharSpan(chars(text), 0, text.length));
		int label_p = ZenUmlText.trim(t18195_a, 0, t18195_a.length);
		Uint16List label_a = t18195_a;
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
		int t18199_p = ZenUmlText.trim(label_a, label_o + start, end - start);
		Uint16List t18196_a = label_a;
		int t18197_o = t18199_p ~/ 67108864;
		int t18198_n = t18199_p % 67108864;
		return String.fromCharCodes(t18196_a, t18197_o, t18197_o + t18198_n);
	}

	static String? commentText(String? raw) {
		if (raw == null) {
			return null;
		}
		int t18203_p = ZenUmlText.trim(chars(raw!), 0, raw!.length);
		Uint16List t18200_a = chars(raw!);
		int t18201_o = t18203_p ~/ 67108864;
		int t18202_n = t18203_p % 67108864;
		List<String?> lines = (String.fromCharCodes(t18200_a, t18201_o, t18201_o + t18202_n)).split(String.fromCharCode(10));
		String? last = lines[lines.length - 1];
		String text = ZenUmlData.stripStyles(last!);
		String joined = "${StringJoin.joinCharStringArray(10, lines.sublist(0, lines.length - 1))}\n${text}";
		int t18207_p = ZenUmlText.trim(chars(joined), 0, joined.length);
		Uint16List t18204_a = chars(joined);
		int t18205_o = t18207_p ~/ 67108864;
		int t18206_n = t18207_p % 67108864;
		String trimmed = String.fromCharCodes(t18204_a, t18205_o, t18205_o + t18206_n);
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
		int? t18208_p;
		return ((t18208_p = lastMatch) != null) ? line.substring(t18208_p!, line.length) : line;
	}

	static List<String> refNames(String text) {
		List<String> names = <String>[];
		PooledList<ZenUmlToken> tokens = PooledList<ZenUmlToken>.ofInt(8);
		try {
			ZenUmlLexer.lex(chars(text), 0, text.length, tokens);
			int t18213_p = tokens.asSpan();
			List<ZenUmlToken?> t18210_a = tokens._items ?? (const <ZenUmlToken?>[]);
			int t18211_o = t18213_p ~/ 67108864;
			int t18212_n = t18213_p % 67108864;
			List<ZenUmlToken?> t18214_a = t18210_a;
			int t18215_o = t18211_o;
			int t18216_n = t18212_n;
			for (int t18217_i = 0; t18217_i < t18216_n; t18217_i++) {
				ZenUmlToken token = t18214_a[t18215_o + t18217_i]!;
				{
					if (ZenUmlData.isName(token.kind)) {
						int t18218_b = token.start;
						int t18219_b = token.length;
						names.add(text.substring(t18218_b, t18218_b + t18219_b));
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
