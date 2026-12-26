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
		List<SequenceStatement> t14760_l = statements;
		int t14761_n = t14760_l.length;
		for (int t14762_i = 0; t14762_i < t14761_n; t14762_i++) {
			SequenceStatement statement = t14760_l[t14762_i];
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
				SequenceStatement t14763_s = statement;
				if ((participant = t14763_s is SequenceParticipant ? t14763_s as SequenceParticipant : null) != null) {
					String? text = null;
					this.addActorStringNullableTupleStringNullableBoolStringString(participant!.id, ((text = participant!.description) != null) ? (text!, participant!.wrap) : null, (participant!.kind == 1) ? "actor" : "participant", participant!.metadata);
					if (participant!.created) {
						this.createdActors[participant!.id] = this.messages.length;
					}
				} else if ((destroy = t14763_s is SequenceDestroy ? t14763_s as SequenceDestroy : null) != null) {
					this.destroyedActors[destroy!.id] = this.messages.length;
				} else if ((box = t14763_s is SequenceBox ? t14763_s as SequenceBox : null) != null) {
					this._currentBox = SequenceDbBox(box!.title, box!.wrap ?? this._autoWrap, box!.color);
					this.boxes.add(this._currentBox!);
					this.apply(box!.statements);
					this._currentBox = null;
				} else if ((message = t14763_s is SequenceMessage ? t14763_s as SequenceMessage : null) != null) {
					this.applyMessage(message!);
				} else if ((note = t14763_s is SequenceNote ? t14763_s as SequenceNote : null) != null) {
					this.addActorString(note!.actor);
					String second = note!.secondActor ?? note!.actor;
					if (note!.secondActor != null) {
						this.addActorString(second);
					}
					this.add(note!.actor, (note!.placement == 2) ? second : note!.actor, note!.text, note!.wrap, 2, false, 0, note!.placement);
				} else if ((activation = t14763_s is SequenceActivation ? t14763_s as SequenceActivation : null) != null) {
					this.add(activation!.id, null, "", null, activation!.active ? 17 : 18, false, 0, null);
				} else if ((autonumber = t14763_s is SequenceAutonumber ? t14763_s as SequenceAutonumber : null) != null) {
					SequenceDbMessage t14765_new = SequenceDbMessage();
					t14765_new.id = this.messages.length;
					t14765_new.type = 26;
					t14765_new.start = autonumber!.start;
					t14765_new.step = (autonumber!.start == null) ? null : (autonumber!.step ?? 1.0);
					t14765_new.visible = autonumber!.visible;
					this.messages.add(t14765_new);
				} else if ((data = t14763_s is SequenceActorData ? t14763_s as SequenceActorData : null) != null) {
					this.addActorString(data!.actor);
					this.addLinks(data!);
				} else if ((block = t14763_s is SequenceBlock ? t14763_s as SequenceBlock : null) != null) {
					this.applyBlock(block!);
				}
			}
		}
	}

	void applyMessage(SequenceMessage message) {
		this.addActorString(message.from);
		this.addActorString(message.to);
		int t14766_s;
		(bool, int) t14767_t = ((t14766_s = message.modifier) == 1) ? (true, 0) : ((t14766_s == 3) ? (true, 59) : ((t14766_s == 4) ? (false, 60) : ((t14766_s == 5) ? (true, 61) : (false, 0))));
		bool activate = t14767_t.$1;
		int central = t14767_t.$2;
		this.add(message.from, message.to, message.text, message.wrap, message.arrow, activate, central, null);
		int t14768_s = message.modifier;
		if (t14768_s == 1) {
			this.add(message.to, null, "", null, 17, false, 0, null);
		} else if (t14768_s == 2) {
			this.add(message.from, null, "", null, 18, false, 0, null);
		} else if (t14768_s == 3) {
			this.add(message.to, null, "", null, 59, false, 0, null);
		} else if (t14768_s == 4) {
			this.add(message.from, null, "", null, 60, false, 0, null);
		} else if (t14768_s == 5) {
			this.add(message.to, null, "", null, 59, false, 0, null);
			this.add(message.from, null, "", null, 60, false, 0, null);
		}
	}

	void applyBlock(SequenceBlock block) {
		int t14769_s;
		(int, int, int) t14770_t = ((t14769_s = block.kind) == 0) ? (10, 0, 11) : ((t14769_s == 1) ? (22, 0, 23) : ((t14769_s == 2) ? (15, 0, 16) : ((t14769_s == 3) ? (12, 13, 14) : ((t14769_s == 4) ? (19, 20, 21) : ((t14769_s == 5) ? (32, 20, 21) : ((t14769_s == 6) ? (27, 28, 29) : (30, 0, 31)))))));
		int start = t14770_t.$1;
		int divider = t14770_t.$2;
		int end = t14770_t.$3;
		this.add(null, null, block.text, block.wrap, start, false, 0, null);
		this.apply(block.statements);
		List<SequenceBlockSection> t14771_l = block.sections;
		int t14772_n = t14771_l.length;
		for (int t14773_i = 0; t14773_i < t14772_n; t14773_i++) {
			SequenceBlockSection section = t14771_l[t14773_i];
			{
				this.add(null, null, section.text, section.wrap, divider, false, 0, null);
				this.apply(section.statements);
			}
		}
		this.add(null, null, "", null, end, false, 0, null);
	}

	void add(String? from, String? to, String text, bool? wrap, int type, bool activate, int central, int? placement) {
		SequenceDbMessage t14774_new = SequenceDbMessage();
		t14774_new.id = this.messages.length;
		t14774_new.from = from;
		t14774_new.to = to;
		t14774_new.text = text;
		t14774_new.wrap = wrap ?? this._autoWrap;
		t14774_new.type = type;
		t14774_new.activate = activate;
		t14774_new.centralConnection = central;
		t14774_new.placement = placement;
		this.messages.add(t14774_new);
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
			int t14776_s = math.min(end, text.length);
			int t14780_p = StateLexer.trim(chars(text), 0, t14776_s);
			Uint16List t14777_a = chars(text);
			int t14778_o = t14780_p ~/ 67108864;
			int t14779_n = t14780_p % 67108864;
			actor!.addLink(String.fromCharCodes(t14777_a, t14778_o, t14778_o + t14779_n));
			return;
		}
		if (data.kind != 0) {
			return;
		}
		List<String> labels = <String>[];
		try {
			Int32List t14782_a = Utf8Encoding.uTF8.getBytesString(text);
			JsonReaderOptions t14783_new = JsonReaderOptions();
			t14783_new.maxDepth = 64;
			Utf8JsonReader reader = Utf8JsonReader.ofByteSpanJsonReaderOptions(t14782_a, 0, t14782_a.length, t14783_new.copy());
			if (!reader.read()) {
				return;
			}
			int t14784_s = reader.tokenType;
			if (t14784_s == 1) {
				while (reader.read() && (reader.tokenType == 5)) {
					labels.add(reader.getString()!);
					reader.skip();
				}
			} else if (t14784_s == 3) {
				int count = 0;
				while (reader.read() && (reader.tokenType != 4)) {
					reader.skip();
					labels.add(JsNumber.toString_((count++).toDouble()));
				}
			} else if (t14784_s == 7) {
				int length = reader.getString()!.length;
				for (int i = 0; i < length; i++) {
					labels.add(JsNumber.toString_(i.toDouble()));
				}
			} else {
				reader.skip();
			}
			while (reader.read()) {
			}
		} catch (t14781_e) {
			if (t14781_e is JsonException) {
				return;
			} else {
				rethrow;
			}
		}
		List<String> t14785_l = labels;
		int t14786_n = t14785_l.length;
		for (int t14787_i = 0; t14787_i < t14786_n; t14787_i++) {
			String label = t14785_l[t14787_i];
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
		return (((value = YamlReader.read(chars(yaml), 0, yaml.length, <MermaidDiagnostic>[], ResourceLimits.unlimited, 1, 1, Checkpoint(), null, false, null)) != null) && (value!.kind == 5)) ? value! : null;
	}

	static String? scalar(MermaidValue value) {
		int t14795_s;
		return ((t14795_s = value.kind) == 3) ? value.string : ((t14795_s == 2) ? JsNumber.toString_(value.number) : ((t14795_s == 1) ? (value.boolean_ ? "true" : "false") : null));
	}

	static bool isTruthy(MermaidValue value) {
		int t14796_s;
		return ((t14796_s = value.kind) == 3) ? (value.string.length > 0) : ((t14796_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t14796_s == 1) ? value.boolean_ : ((t14796_s == 0) ? false : true)));
	}

	static String restore(String text) {
		if (!FlowchartText.hasPlaceholder(chars(text), 0, text.length)) {
			return text;
		}
		PooledChars output = PooledChars.ofInt(text.length);
		try {
			FlowchartText.restore(chars(text), 0, text.length, output);
			int t14801_p = output.asSpan();
			Uint16List t14798_a = output._items ?? emptyU16;
			int t14799_o = t14801_p ~/ 67108864;
			int t14800_n = t14801_p % 67108864;
			return String.fromCharCodes(t14798_a, t14799_o, t14799_o + t14800_n);
		} finally {
			output.dispose();
		}
	}
}
