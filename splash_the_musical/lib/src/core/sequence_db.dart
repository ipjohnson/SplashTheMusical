// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceDb {
	final Map<String, int> _actorIndex = <String, int>{};
	bool _autoWrap = false;
	SequenceDbBox? _currentBox = null;
	String? _prevActor = null;
	final List<SequenceDbActor> actors = <SequenceDbActor>[];
	final List<SequenceDbBox> boxes = <SequenceDbBox>[];
	final List<SequenceDbMessage> messages = <SequenceDbMessage>[];
	final Map<String, int> createdActors = <String, int>{};
	final Map<String, int> destroyedActors = <String, int>{};

	SequenceDb(bool autoWrap) {
		this._autoWrap = autoWrap;
	}

	static SequenceDb from(SequenceDocument document, bool autoWrap) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		SequenceDb db = SequenceDb(autoWrap);
		db.apply(document.statements);
		return db;
	}

	SequenceDbActor? actor(String id) {
		Int32List index = Int32List(1);
		return (dictionaryTryGetValue<String, int>(this._actorIndex, id, index, 0)) ? this.actors[index[0]] : null;
	}

	void apply(List<SequenceStatement> statements) {
		List<SequenceStatement> t14591_l = statements;
		int t14592_n = t14591_l.length;
		for (int t14593_i = 0; t14593_i < t14592_n; t14593_i++) {
			SequenceStatement statement = t14591_l[t14593_i];
			{
				SequenceParticipant? participant = null;
				SequenceDestroy? destroy = null;
				SequenceBox? box = null;
				SequenceMessage? message = null;
				SequenceNote? note = null;
				SequenceActivation? activation = null;
				SequenceAutonumber? autonumber = null;
				SequenceActorData? data = null;
				SequenceBlock? block = null;
				SequenceStatement t14594_s = statement;
				if ((participant = t14594_s is SequenceParticipant ? t14594_s as SequenceParticipant : null) != null) {
					String? text = null;
					this.addActorStringNullableTupleStringNullableBoolStringString(participant!.id, ((text = participant!.description) != null) ? (text!, participant!.wrap) : null, (participant!.kind == 1) ? "actor" : "participant", participant!.metadata);
					if (participant!.created) {
						this.createdActors[participant!.id] = this.messages.length;
					}
				} else if ((destroy = t14594_s is SequenceDestroy ? t14594_s as SequenceDestroy : null) != null) {
					this.destroyedActors[destroy!.id] = this.messages.length;
				} else if ((box = t14594_s is SequenceBox ? t14594_s as SequenceBox : null) != null) {
					this._currentBox = SequenceDbBox(box!.title, box!.wrap ?? this._autoWrap, box!.color);
					this.boxes.add(this._currentBox!);
					this.apply(box!.statements);
					this._currentBox = null;
				} else if ((message = t14594_s is SequenceMessage ? t14594_s as SequenceMessage : null) != null) {
					this.applyMessage(message!);
				} else if ((note = t14594_s is SequenceNote ? t14594_s as SequenceNote : null) != null) {
					this.addActorString(note!.actor);
					String second = note!.secondActor ?? note!.actor;
					if (note!.secondActor != null) {
						this.addActorString(second);
					}
					this.add(note!.actor, (note!.placement == 2) ? second : note!.actor, note!.text, note!.wrap, 2, false, 0, note!.placement);
				} else if ((activation = t14594_s is SequenceActivation ? t14594_s as SequenceActivation : null) != null) {
					this.add(activation!.id, null, "", null, activation!.active ? 17 : 18, false, 0, null);
				} else if ((autonumber = t14594_s is SequenceAutonumber ? t14594_s as SequenceAutonumber : null) != null) {
					SequenceDbMessage t14596_new = SequenceDbMessage();
					t14596_new.id = this.messages.length;
					t14596_new.type = 26;
					t14596_new.start = autonumber!.start;
					t14596_new.step = (autonumber!.start == null) ? null : (autonumber!.step ?? 1.0);
					t14596_new.visible = autonumber!.visible;
					this.messages.add(t14596_new);
				} else if ((data = t14594_s is SequenceActorData ? t14594_s as SequenceActorData : null) != null) {
					this.addActorString(data!.actor);
					this.addLinks(data!);
				} else if ((block = t14594_s is SequenceBlock ? t14594_s as SequenceBlock : null) != null) {
					this.applyBlock(block!);
				}
			}
		}
	}

	void applyMessage(SequenceMessage message) {
		this.addActorString(message.from);
		this.addActorString(message.to);
		int t14597_s;
		(bool, int) t14598_t = ((t14597_s = message.modifier) == 1) ? (true, 0) : ((t14597_s == 3) ? (true, 59) : ((t14597_s == 4) ? (false, 60) : ((t14597_s == 5) ? (true, 61) : (false, 0))));
		bool activate = t14598_t.$1;
		int central = t14598_t.$2;
		this.add(message.from, message.to, message.text, message.wrap, message.arrow, activate, central, null);
		int t14599_s = message.modifier;
		if (t14599_s == 1) {
			this.add(message.to, null, "", null, 17, false, 0, null);
		} else if (t14599_s == 2) {
			this.add(message.from, null, "", null, 18, false, 0, null);
		} else if (t14599_s == 3) {
			this.add(message.to, null, "", null, 59, false, 0, null);
		} else if (t14599_s == 4) {
			this.add(message.from, null, "", null, 60, false, 0, null);
		} else if (t14599_s == 5) {
			this.add(message.to, null, "", null, 59, false, 0, null);
			this.add(message.from, null, "", null, 60, false, 0, null);
		}
	}

	void applyBlock(SequenceBlock block) {
		int t14600_s;
		(int, int, int) t14601_t = ((t14600_s = block.kind) == 0) ? (10, 0, 11) : ((t14600_s == 1) ? (22, 0, 23) : ((t14600_s == 2) ? (15, 0, 16) : ((t14600_s == 3) ? (12, 13, 14) : ((t14600_s == 4) ? (19, 20, 21) : ((t14600_s == 5) ? (32, 20, 21) : ((t14600_s == 6) ? (27, 28, 29) : (30, 0, 31)))))));
		int start = t14601_t.$1;
		int divider = t14601_t.$2;
		int end = t14601_t.$3;
		this.add(null, null, block.text, block.wrap, start, false, 0, null);
		this.apply(block.statements);
		List<SequenceBlockSection> t14602_l = block.sections;
		int t14603_n = t14602_l.length;
		for (int t14604_i = 0; t14604_i < t14603_n; t14604_i++) {
			SequenceBlockSection section = t14602_l[t14604_i];
			{
				this.add(null, null, section.text, section.wrap, divider, false, 0, null);
				this.apply(section.statements);
			}
		}
		this.add(null, null, "", null, end, false, 0, null);
	}

	void add(String? from, String? to, String text, bool? wrap, int type, bool activate, int central, int? placement) {
		SequenceDbMessage t14605_new = SequenceDbMessage();
		t14605_new.id = this.messages.length;
		t14605_new.from = from;
		t14605_new.to = to;
		t14605_new.text = text;
		t14605_new.wrap = wrap ?? this._autoWrap;
		t14605_new.type = type;
		t14605_new.activate = activate;
		t14605_new.centralConnection = central;
		t14605_new.placement = placement;
		this.messages.add(t14605_new);
	}

	void addLinks(SequenceActorData data) {
		SequenceDbActor? actor = null;
		if ((actor = this.actor(data.actor)) == null) {
			return;
		}
		String text = StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(data.text, "&equals;", "="), "&amp;", "&");
		if (data.kind == 1) {
			int sep = text.indexOf(String.fromCharCode(64));
			int end = ((sep - 1) < 0) ? math.max(0, (text.length + sep) - 1) : (sep - 1);
			int t14607_s = math.min(end, text.length);
			int t14611_p = StateLexer.trim(chars(text), 0, t14607_s);
			Uint16List t14608_a = chars(text);
			int t14609_o = t14611_p ~/ 67108864;
			int t14610_n = t14611_p % 67108864;
			actor!.addLink(String.fromCharCodes(t14608_a, t14609_o, t14609_o + t14610_n));
			return;
		}
		if (data.kind != 0) {
			return;
		}
		List<String> labels = <String>[];
		try {
			Int32List t14613_a = Utf8Encoding.uTF8.getBytesString(text);
			JsonReaderOptions t14614_new = JsonReaderOptions();
			t14614_new.maxDepth = 64;
			Utf8JsonReader reader = Utf8JsonReader.ofByteSpanJsonReaderOptions(t14613_a, 0, t14613_a.length, t14614_new.copy());
			if (!reader.read()) {
				return;
			}
			int t14615_s = reader.tokenType;
			if (t14615_s == 1) {
				while (reader.read() && (reader.tokenType == 5)) {
					labels.add(reader.getString()!);
					reader.skip();
				}
			} else if (t14615_s == 3) {
				int count = 0;
				while (reader.read() && (reader.tokenType != 4)) {
					reader.skip();
					labels.add(JsNumber.toString_((count++).toDouble()));
				}
			} else if (t14615_s == 7) {
				int length = reader.getString()!.length;
				for (int i = 0; i < length; i++) {
					labels.add(JsNumber.toString_(i.toDouble()));
				}
			} else {
				reader.skip();
			}
			while (reader.read()) {
			}
		} catch (t14612_e) {
			if (t14612_e is JsonException) {
				return;
			} else {
				rethrow;
			}
		}
		List<String> t14616_l = labels;
		int t14617_n = t14616_l.length;
		for (int t14618_i = 0; t14618_i < t14617_n; t14618_i++) {
			String label = t14616_l[t14618_i];
			{
				actor!.addLink(label);
			}
		}
	}

	void addActorString(String id) {
		this.addActorStringNullableTupleStringNullableBoolStringString(id, null, null, null);
	}

	void addActorStringNullableTupleStringNullableBoolStringString(String id, (String, bool?)? description, String? type, String? metadata) {
		SequenceDbBox? assignedBox = this._currentBox;
		MermaidValue? doc = SequenceDb.metadata(metadata);
		MermaidValue? docType = null;
		String? typeText = null;
		if (((docType = (doc == null) ? null : doc!.getItem("type")) != null) && ((typeText = SequenceDb.scalar(docType!)) != null)) {
			type = typeText!;
		}
		MermaidValue? alias = null;
		String? aliasText = null;
		if (((((alias = (doc == null) ? null : doc!.getItem("alias")) != null) && SequenceDb.isTruthy(alias!)) && ((aliasText = SequenceDb.scalar(alias!)) != null)) && ((description == null) || (description!.$1 == id))) {
			String restored = SequenceDb.restore(aliasText!);
			bool? wrap = (description != null) ? description!.$2 : null;
			description = (restored, wrap);
		}
		Int32List existing = Int32List(1);
		if (dictionaryTryGetValue<String, int>(this._actorIndex, id, existing, 0)) {
			SequenceDbActor old = this.actors[existing[0]];
			assignedBox = old.box ?? this._currentBox;
			old.box = assignedBox;
			if (description == null) {
				return;
			}
		}
		if (type == null) {
			description = null;
		}
		SequenceDbActor actor = SequenceDbActor(id, (description == null) ? id : description!.$1, ((description == null) ? null : description!.$2) ?? this._autoWrap, type ?? "participant");
		actor.box = assignedBox;
		actor.prevActor = this._prevActor;
		if (dictionaryTryGetValue<String, int>(this._actorIndex, id, existing, 0)) {
			this.actors[existing[0]] = actor;
		} else {
			this._actorIndex[id] = this.actors.length;
			this.actors.add(actor);
		}
		SequenceDbActor? previous = null;
		if ((this._prevActor != null) && ((previous = this.actor(this._prevActor!)) != null)) {
			previous!.nextActor = id;
		}
		if (this._currentBox != null) {
			this._currentBox!.actorKeys.add(id);
		}
		this._prevActor = id;
	}

	static MermaidValue? metadata(String? metadata) {
		if (metadata == null) {
			return null;
		}
		String encoded = SequenceWriter.encode(metadata!);
		String yaml = encoded.contains(String.fromCharCode(10)) ? "${encoded}\n" : "{\n${encoded}\n}";
		MermaidValue? value = null;
		return (((value = YamlReader.read(chars(yaml), 0, yaml.length, <MermaidDiagnostic>[], ResourceLimits.unlimited, 1, 1, Checkpoint(), null, false)) != null) && (value!.kind == 5)) ? value! : null;
	}

	static String? scalar(MermaidValue value) {
		int t14626_s;
		return ((t14626_s = value.kind) == 3) ? value.string : ((t14626_s == 2) ? JsNumber.toString_(value.number) : ((t14626_s == 1) ? (value.boolean_ ? "true" : "false") : null));
	}

	static bool isTruthy(MermaidValue value) {
		int t14627_s;
		return ((t14627_s = value.kind) == 3) ? (value.string.length > 0) : ((t14627_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t14627_s == 1) ? value.boolean_ : ((t14627_s == 0) ? false : true)));
	}

	static String restore(String text) {
		if (!FlowchartText.hasPlaceholder(chars(text), 0, text.length)) {
			return text;
		}
		PooledChars output = PooledChars.ofInt(text.length);
		try {
			FlowchartText.restore(chars(text), 0, text.length, output);
			int t14632_p = output.asSpan();
			Uint16List t14629_a = output._items ?? emptyU16;
			int t14630_o = t14632_p ~/ 67108864;
			int t14631_n = t14632_p % 67108864;
			return String.fromCharCodes(t14629_a, t14630_o, t14630_o + t14631_n);
		} finally {
			output.dispose();
		}
	}
}
