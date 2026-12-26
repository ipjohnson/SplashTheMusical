// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateData {
	static const String Root = "root";
	static const String NoteSuffix = "----note";
	static const String ParentSuffix = "----parent";
	static const String StateClass = "statediagram-state";
	static const String ClusterClass = "statediagram-cluster";
	static const String ClusterAltClass = "statediagram-cluster-alt";
	static const String NoteClass = "statediagram-note";
	final Map<String, StateDataDbNode> _nodeDb = <String, StateDataDbNode>{};
	final Map<String, int> _nodeIndex = <String, int>{};
	final Map<String, StateDataDbState> _states = <String, StateDataDbState>{};
	final Map<String, StateStyleClass> _classes = <String, StateStyleClass>{};
	final Map<String, int?> _containerColorIndex = <String, int?>{};
	String? _look = null;
	int _graphItemCount = 0;
	int _dividers = 0;
	int _generated = 0;
	int _nextColorIndex = 0;
	final List<StateDataNode> nodes = <StateDataNode>[];
	final List<StateDataEdge> edges = <StateDataEdge>[];
	String rootDirection = "TB";
	String? error = null;

	StateData(String? look) {
		this._look = look;
	}

	int get classCount {
		return this._classes.length;
	}

	StateStyleClass classAt(int index) {
		return (orderedDictionaryGetAt<String, StateStyleClass>(this._classes, index)).$2;
	}

	int get generatedIds {
		return this._generated;
	}

	static StateData from(StateDocument document, String? look) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		StateData data = StateData(look);
		StateDataStmt root = StateDataStmt();
		root.Kind = 0;
		root.Id = "root";
		root.Doc = data.statements(document.statements);
		data.translate(root, root, true);
		data.extract(document.statements);
		data.rootDirection = StateData.direction(root);
		data.fetch(null, root, true);
		data.labels();
		return data;
	}

	void extract(List<StateStatement> statements) {
		List<StateStatement> t15359_l = statements;
		int t15360_n = t15359_l.length;
		for (int t15361_i = 0; t15361_i < t15360_n; t15361_i++) {
			StateStatement statement = t15359_l[t15361_i];
			{
				StateDeclaration? declaration = null;
				StateBlock? block = null;
				StateNote? note = null;
				StateTransition? transition = null;
				StateClassDefinition? definition = null;
				StateStyle? style = null;
				StateClassAssignment? assignment = null;
				StateStatement t15362_s = statement;
				if ((declaration = t15362_s is StateDeclaration ? t15362_s as StateDeclaration : null) != null) {
					this.addState(declaration!.state.id);
				} else if ((block = t15362_s is StateBlock ? t15362_s as StateBlock : null) != null) {
					this.addState(block!.id);
				} else if ((note = t15362_s is StateNote ? t15362_s as StateNote : null) != null) {
					this.addState(note!.id);
				} else if ((transition = t15362_s is StateTransition ? t15362_s as StateTransition : null) != null) {
					this.addRelationEnd(transition!.from);
					this.addRelationEnd(transition!.to);
				} else if ((definition = t15362_s is StateClassDefinition ? t15362_s as StateClassDefinition : null) != null) {
					this.addStyleClass(StringTrim.trimString(definition!.name), definition!.styles);
				} else if ((style = t15362_s is StateStyle ? t15362_s as StateStyle : null) != null) {
					List<String?> t15363_a = StringTrim.trimString(style!.ids).split(String.fromCharCode(44));
					int t15364_o = 0;
					int t15365_n = t15363_a.length;
					for (int t15366_i = 0; t15366_i < t15365_n; t15366_i++) {
						String id = t15363_a[t15364_o + t15366_i]!;
						{
							StateDataDbState state = this.addState(id);
							state.styles.clear();
							List<String?> t15367_a = style!.styles.split(String.fromCharCode(44));
							int t15368_o = 0;
							int t15369_n = t15367_a.length;
							for (int t15370_i = 0; t15370_i < t15369_n; t15370_i++) {
								String declaration = t15367_a[t15368_o + t15370_i]!;
								{
									state.styles.add(StringTrim.trimString(StringReplace.replaceStringStringString(declaration, ";", "")));
								}
							}
						}
					}
				} else if ((assignment = t15362_s is StateClassAssignment ? t15362_s as StateClassAssignment : null) != null) {
					List<String?> t15371_a = StringTrim.trimString(assignment!.ids).split(String.fromCharCode(44));
					int t15372_o = 0;
					int t15373_n = t15371_a.length;
					for (int t15374_i = 0; t15374_i < t15373_n; t15374_i++) {
						String id = t15371_a[t15372_o + t15374_i]!;
						{
							this.addState(id).classes.add(StringTrim.trimString(assignment!.className));
						}
					}
				}
			}
		}
	}

	void addRelationEnd(StateRef end) {
		if (end.id == "[*]") {
			return;
		}
		StateDataDbState state = this.addState(end.id);
		String? className = null;
		if ((className = end.className) != null) {
			state.classes.add(StringTrim.trimString(className!));
		}
	}

	StateDataDbState addState(String id) {
		int t15379_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15376_a = chars(id);
		int t15377_o = t15379_p ~/ 67108864;
		int t15378_n = t15379_p % 67108864;
		String trimmed = String.fromCharCodes(t15376_a, t15377_o, t15377_o + t15378_n);
		List<StateDataDbState?> state = List<StateDataDbState?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, StateDataDbState>(this._states, trimmed, state, null))) {
			this._states[trimmed] = state[0] = StateDataDbState();
		}
		return state[0]!;
	}

	void addStyleClass(String id, String attributes) {
		List<StateStyleClass?> found = List<StateStyleClass?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, StateStyleClass>(this._classes, id, found, null))) {
			this._classes[id] = found[0] = StateStyleClass(id);
		}
		if (attributes.length == 0) {
			return;
		}
		List<String?> t15380_a = attributes.split(String.fromCharCode(44));
		int t15381_o = 0;
		int t15382_n = t15380_a.length;
		for (int t15383_i = 0; t15383_i < t15382_n; t15383_i++) {
			String attribute = t15380_a[t15381_o + t15383_i]!;
			{
				int semicolon = attribute.indexOf(String.fromCharCode(59));
				String fixedAttribute = StringTrim.trimString((semicolon < 0) ? attribute : StringRemove.removeStringIntInt(attribute, semicolon, 1));
				if (attribute.contains("color")) {
					found[0]!.textStyles.add(StateData.replaceFirst(StateData.replaceFirst(fixedAttribute, "fill", "bgFill"), "color", "fill"));
				}
				found[0]!.styles.add(fixedAttribute);
			}
		}
	}

	static String replaceFirst(String text, String find, String replacement) {
		int at = text.indexOf(find);
		return (at < 0) ? text : "${text.substring(0, 0 + at)}${replacement}${text.substring(at + find.length)}";
	}

	static bool mayFail(StateDocument document) {
		void scan(List<StateStatement> statements, List<bool> composite, List<bool> description) {
			List<StateStatement> t15384_l = statements;
			int t15385_n = t15384_l.length;
			for (int t15386_i = 0; t15386_i < t15385_n; t15386_i++) {
				StateStatement statement = t15384_l[t15386_i];
				{
					StateBlock? block = null;
					StateStatement t15387_s = statement;
					if ((t15387_s is StateDeclaration) && ((t15387_s as StateDeclaration).description != null)) {
						description[0] = true;
					} else if ((block = t15387_s is StateBlock ? t15387_s as StateBlock : null) != null) {
						description[0] |= block!.description != null;
						List<StateStatement>? children = null;
						if ((children = block!.statements) != null) {
							composite[0] = true;
							scan(children!, composite, description);
						}
					}
				}
			}
		}
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<bool> composite = List<bool>.filled(1, false);
		composite[0] = false;
		List<bool> description = List<bool>.filled(1, false);
		description[0] = false;
		scan(document.statements, composite, description);
		return composite[0] && description[0];
	}

	List<StateDataStmt> statements(List<StateStatement> statements) {
		List<StateDataStmt> result = <StateDataStmt>[];
		List<StateStatement> t15390_l = statements;
		int t15391_n = t15390_l.length;
		for (int t15392_i = 0; t15392_i < t15391_n; t15392_i++) {
			StateStatement statement = t15390_l[t15392_i];
			{
				StateDataStmt stmt;
				StateDeclaration? declaration = null;
				StateTransition? transition = null;
				StateBlock? block = null;
				StateNote? note = null;
				StateDirection? direction = null;
				StateStatement t15393_s = statement;
				if ((declaration = t15393_s is StateDeclaration ? t15393_s as StateDeclaration : null) != null) {
					stmt = StateData.state(declaration!.state.id, declaration!.description ?? "");
				} else if ((transition = t15393_s is StateTransition ? t15393_s as StateTransition : null) != null) {
					StateDataStmt t15394_new = StateDataStmt();
					t15394_new.Kind = 2;
					t15394_new.State1 = StateData.state(transition!.from.id, "");
					t15394_new.State2 = StateData.state(transition!.to.id, "");
					t15394_new.Description = transition!.label;
					stmt = t15394_new;
				} else if ((block = t15393_s is StateBlock ? t15393_s as StateBlock : null) != null) {
					stmt = this.block(block!);
				} else if (t15393_s is StateDivider) {
					StateDataStmt t15395_new = StateDataStmt();
					t15395_new.Kind = 1;
					t15395_new.Id = "divider-id-${++this._dividers}";
					t15395_new.Type = "divider";
					stmt = t15395_new;
				} else if ((note = t15393_s is StateNote ? t15393_s as StateNote : null) != null) {
					StateDataStmt t15396_new = StateDataStmt();
					t15396_new.Kind = 1;
					int t15400_p = StateLexer.trim(chars(note!.id), 0, note!.id.length);
					Uint16List t15397_a = chars(note!.id);
					int t15398_o = t15400_p ~/ 67108864;
					int t15399_n = t15400_p % 67108864;
					t15396_new.Id = String.fromCharCodes(t15397_a, t15398_o, t15398_o + t15399_n);
					t15396_new.Type = null;
					t15396_new.Note = note!;
					stmt = t15396_new;
				} else if ((direction = t15393_s is StateDirection ? t15393_s as StateDirection : null) != null) {
					StateDataStmt t15401_new = StateDataStmt();
					t15401_new.Kind = 3;
					t15401_new.Id = direction!.direction;
					stmt = t15401_new;
				} else {
					StateDataStmt t15402_new = StateDataStmt();
					t15402_new.Kind = 4;
					stmt = t15402_new;
				}
				result.add(stmt);
			}
		}
		return result;
	}

	static StateDataStmt state(String id, String description) {
		StateDataStmt t15403_new = StateDataStmt();
		t15403_new.Kind = 1;
		int t15407_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15404_a = chars(id);
		int t15405_o = t15407_p ~/ 67108864;
		int t15406_n = t15407_p % 67108864;
		t15403_new.Id = String.fromCharCodes(t15404_a, t15405_o, t15405_o + t15406_n);
		t15403_new.Type = "default";
		t15403_new.Description = description;
		return t15403_new;
	}

	StateDataStmt block(StateBlock block) {
		if (block.kind != 0) {
			int t15408_s;
			String type = ((t15408_s = block.kind) == 1) ? "fork" : ((t15408_s == 2) ? "join" : "choice");
			StateDataStmt t15409_new = StateDataStmt();
			t15409_new.Kind = 1;
			t15409_new.Id = block.id;
			t15409_new.Type = type;
			return t15409_new;
		}
		List<StateStatement>? children = null;
		if ((children = block.statements) != null) {
			StateDataStmt t15411_new = StateDataStmt();
			t15411_new.Kind = 1;
			t15411_new.Id = block.id;
			t15411_new.Type = "default";
			t15411_new.Description = block.description ?? "";
			t15411_new.Doc = this.statements(children!);
			return t15411_new;
		}
		String? description = null;
		if ((description = block.description) == null) {
			StateDataStmt t15413_new = StateDataStmt();
			t15413_new.Kind = 4;
			return t15413_new;
		}
		int colon = block.id.indexOf(String.fromCharCode(58));
		if (colon < 0) {
			StateDataStmt t15414_new = StateDataStmt();
			t15414_new.Kind = 1;
			t15414_new.Id = block.id;
			t15414_new.Type = "default";
			int t15418_p = StateLexer.trim(chars(description!), 0, description!.length);
			Uint16List t15415_a = chars(description!);
			int t15416_o = t15418_p ~/ 67108864;
			int t15417_n = t15418_p % 67108864;
			t15414_new.Description = String.fromCharCodes(t15415_a, t15416_o, t15416_o + t15417_n);
			return t15414_new;
		}
		int next = block.id.indexOf(String.fromCharCode(58), colon + 1);
		StateDataStmt t15419_new = StateDataStmt();
		t15419_new.Kind = 1;
		t15419_new.Id = block.id.substring(0, colon);
		t15419_new.Type = "default";
		int t15423_p = StateLexer.trim(chars(description!), 0, description!.length);
		Uint16List t15420_a = chars(description!);
		int t15421_o = t15423_p ~/ 67108864;
		int t15422_n = t15423_p % 67108864;
		t15419_new.Descriptions = <String?>[String.fromCharCodes(t15420_a, t15421_o, t15421_o + t15422_n), (next < 0) ? block.id.substring(colon + 1, block.id.length) : block.id.substring(colon + 1, next)];
		return t15419_new;
	}

	void translate(StateDataStmt parent, StateDataStmt node, bool first) {
		if (node.Kind == 2) {
			this.translate(parent, node.State1!, true);
			this.translate(parent, node.State2!, false);
			return;
		}
		if (node.Kind == 1) {
			if (node.Id == "[*]") {
				node.Id = "${parent.Id}${first ? "_start" : "_end"}";
				node.Start = first;
			} else {
				int t15427_p = StateLexer.trim(chars(node.Id), 0, node.Id.length);
				Uint16List t15424_a = chars(node.Id);
				int t15425_o = t15427_p ~/ 67108864;
				int t15426_n = t15427_p % 67108864;
				node.Id = String.fromCharCodes(t15424_a, t15425_o, t15425_o + t15426_n);
			}
		}
		if (((node.Kind != 0) && (node.Kind != 1)) || (node.Doc == null)) {
			return;
		}
		List<StateDataStmt> doc = <StateDataStmt>[];
		List<StateDataStmt> current = <StateDataStmt>[];
		List<StateDataStmt> t15428_l = node.Doc!;
		int t15429_n = t15428_l.length;
		for (int t15430_i = 0; t15430_i < t15429_n; t15430_i++) {
			StateDataStmt statement = t15428_l[t15430_i];
			{
				if (statement.Type == "divider") {
					StateDataStmt region = statement.clone();
					region.Doc = StateData.clone(current);
					doc.add(region);
					current = <StateDataStmt>[];
				} else {
					current.add(statement);
				}
			}
		}
		if ((doc.length > 0) && (current.length > 0)) {
			this._generated++;
			StateDataStmt t15431_new = StateDataStmt();
			t15431_new.Kind = 1;
			t15431_new.Id = "id-stm-${this._dividers + this._generated}";
			t15431_new.Type = "divider";
			t15431_new.Doc = StateData.clone(current);
			doc.add(t15431_new);
			node.Doc = doc;
		}
		List<StateDataStmt> t15432_l = node.Doc!;
		int t15433_n = t15432_l.length;
		for (int t15434_i = 0; t15434_i < t15433_n; t15434_i++) {
			StateDataStmt child = t15432_l[t15434_i];
			{
				this.translate(node, child, true);
			}
		}
	}

	static List<StateDataStmt> clone(List<StateDataStmt> statements) {
		List<StateDataStmt> clones = <StateDataStmt>[];
		List<StateDataStmt> t15435_l = statements;
		int t15436_n = t15435_l.length;
		for (int t15437_i = 0; t15437_i < t15436_n; t15437_i++) {
			StateDataStmt statement = t15435_l[t15437_i];
			{
				clones.add(statement.clone());
			}
		}
		return clones;
	}

	void fetch(StateDataStmt? parent, StateDataStmt item, bool altFlag) {
		String itemId = item.Id;
		StateDataDbState? dbState = this._states[itemId];
		String classStr = (dbState == null) ? "" : StringJoin.joinCharIEnumerable(32, dbState!.classes);
		List<String> style = (dbState == null) ? (<String>[]) : (<String>[...dbState!.styles]);
		bool userStyled = (StringTrim.trimString(classStr).length > 0) || (style.length > 0);
		if (itemId != "root") {
			String? shape = "rect";
			if (item.Start ?? false) {
				shape = "stateStart";
			} else if (!(item.Start ?? true)) {
				shape = "stateEnd";
			}
			if (item.Type != "default") {
				shape = item.Type;
			}
			List<StateDataDbNode?> node = List<StateDataDbNode?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, StateDataDbNode>(this._nodeDb, itemId, node, null))) {
				StateDataDbNode t15438_new = StateDataDbNode();
				t15438_new.Shape = shape;
				t15438_new.Description = itemId;
				t15438_new.CssClasses = "${classStr} statediagram-state";
				t15438_new.CssStyles = style;
				this._nodeDb[itemId] = node[0] = t15438_new;
			}
			if ((item.Descriptions != null) || (!((item.Description ?? "").isEmpty))) {
				List<String>? list = null;
				if ((list = node[0]!.Descriptions) != null) {
					node[0]!.Shape = "rectWithTitle";
					StateData.addDescription(list!, item);
				} else {
					String? existing = null;
					String? sanitized = null;
					if (((existing = node[0]!.Description) != null) && (((sanitized = FlowchartLabels.sanitizedString(existing!)) != null) && (sanitized!.length > 0))) {
						node[0]!.Shape = "rectWithTitle";
						node[0]!.Descriptions = (sanitized! == itemId) ? (<String>[]) : (<String>[existing!]);
						node[0]!.Description = null;
						StateData.addDescription(node[0]!.Descriptions!, item);
					} else {
						node[0]!.Shape = "rect";
						node[0]!.Description = item.Description;
						node[0]!.Descriptions = (item.Descriptions == null) ? null : (<String>[...item.Descriptions!.cast<String>()]);
					}
				}
			}
			List<String>? t15443_p;
			if ((((t15443_p = node[0]!.Descriptions) != null) && (t15443_p!.length == 1)) && (node[0]!.Shape == "rectWithTitle")) {
				node[0]!.Shape = (node[0]!.Type == "group") ? "roundedWithTitle" : "rect";
			}
			if ((node[0]!.Type == null) && (item.Doc != null)) {
				node[0]!.Type = "group";
				node[0]!.Direction = StateData.direction(item);
				node[0]!.Shape = (item.Type == "divider") ? "divider" : "roundedWithTitle";
				node[0]!.ColorIndex = this.colorSlot(node[0]!.Shape!, itemId, parent, userStyled);
				node[0]!.CssClasses = "${node[0]!.CssClasses} statediagram-cluster ${altFlag ? "statediagram-cluster-alt" : ""}";
			}
			String count = this._graphItemCount.toString();
			List<String>? descriptions = null;
			StateDataNode data = StateDataNode(itemId);
			data.shape = node[0]!.Shape;
			data.label = (node[0]!.Shape == "divider") ? (<String>[""]) : (((descriptions = node[0]!.Descriptions) != null) ? (<String>[...descriptions!]) : (<String>[node[0]!.Description ?? ""]));
			data.isGroup = node[0]!.Type == "group";
			data.type = node[0]!.Type;
			data.direction = node[0]!.Direction;
			data.parentId = ((parent != null) && (parent!.Id != "root")) ? parent!.Id : null;
			data.domId = "state-${itemId}-${count}";
			data.cssClasses = node[0]!.CssClasses;
			data.cssStyles = node[0]!.CssStyles;
			data.colorIndex = node[0]!.ColorIndex;
			data.padding = 8.0;
			StateNote? note = null;
			if ((note = item.Note) != null) {
				String noteId = "${itemId}----note-${count}";
				String groupId = "${itemId}----parent";
				this._graphItemCount++;
				String position = (note!.position == 0) ? "left of" : "right of";
				StateDataNode t15447_new = StateDataNode(groupId);
				t15447_new.shape = "noteGroup";
				t15447_new.label = <String>[note!.text];
				t15447_new.isGroup = true;
				t15447_new.type = "group";
				t15447_new.domId = "state-${itemId}----parent-${count}";
				t15447_new.cssClasses = node[0]!.CssClasses;
				t15447_new.padding = 16.0;
				t15447_new.position = position;
				this.insert(t15447_new);
				StateDataNode t15448_new = StateDataNode(noteId);
				t15448_new.shape = "note";
				int t15452_p = StateLexer.trim(chars(note!.text), 0, note!.text.length);
				Uint16List t15449_a = chars(note!.text);
				int t15450_o = t15452_p ~/ 67108864;
				int t15451_n = t15452_p % 67108864;
				t15448_new.label = <String>[String.fromCharCodes(t15449_a, t15450_o, t15450_o + t15451_n)];
				t15448_new.parentId = groupId;
				t15448_new.noteOf = itemId;
				t15448_new.type = "node";
				t15448_new.domId = "state-${itemId}----note-${count}";
				t15448_new.cssClasses = "statediagram-note";
				t15448_new.padding = null;
				t15448_new.position = position;
				this.insert(t15448_new);
				this.insert(data);
				bool leftOf = note!.position == 0;
				String from = leftOf ? noteId : itemId;
				String to = leftOf ? itemId : noteId;
				StateDataEdge t15453_new = StateDataEdge("${from}-${to}", from, to, "");
				t15453_new.isNoteEdge = true;
				this.edges.add(t15453_new);
			} else {
				this.insert(data);
			}
		}
		List<StateDataStmt>? doc = null;
		if ((doc = item.Doc) != null) {
			List<StateDataStmt> t15455_l = doc!;
			int t15456_n = t15455_l.length;
			for (int t15457_i = 0; t15457_i < t15456_n; t15457_i++) {
				StateDataStmt child = t15455_l[t15457_i];
				{
					if (child.Kind == 1) {
						this.fetch(item, child, !altFlag);
					} else if (child.Kind == 2) {
						this.fetch(item, child.State1!, !altFlag);
						this.fetch(item, child.State2!, !altFlag);
						String arrow = (this._look == "neo") ? "arrow_barb_neo" : "arrow_barb";
						StateDataEdge t15458_new = StateDataEdge("edge${this._graphItemCount}", child.State1!.Id, child.State2!.Id, arrow);
						t15458_new.label = child.Description ?? "";
						this.edges.add(t15458_new);
						this._graphItemCount++;
					}
				}
			}
		}
	}

	static void addDescription(List<String> list, StateDataStmt item) {
		List<String?>? descriptions = null;
		if ((descriptions = item.Descriptions) != null) {
			listAddRange(list, descriptions!.cast<String>());
		} else {
			list.add(item.Description!);
		}
	}

	static String direction(StateDataStmt item) {
		String direction = "TB";
		List<StateDataStmt> t15460_l = item.Doc!;
		int t15461_n = t15460_l.length;
		for (int t15462_i = 0; t15462_i < t15461_n; t15462_i++) {
			StateDataStmt statement = t15460_l[t15462_i];
			{
				if (statement.Kind == 3) {
					direction = statement.Id;
				}
			}
		}
		return direction;
	}

	int? colorSlot(String shape, String itemId, StateDataStmt? parent, bool userStyled) {
		List<int?> inherited = List<int?>.filled(1, null);
		if (((shape == "divider") && (parent != null)) && (dictionaryTryGetValue<String, int?>(this._containerColorIndex, parent!.Id, inherited, null))) {
			this._containerColorIndex[itemId] = inherited[0];
			return inherited[0];
		}
		int slot = this._nextColorIndex++;
		int? effective = userStyled ? null : slot;
		this._containerColorIndex[itemId] = effective;
		return effective;
	}

	void insert(StateDataNode node) {
		String t15463_p;
		if ((node.id.length == 0) || (((t15463_p = node.id) == "</join></fork>") || (t15463_p == "</choice>"))) {
			return;
		}
		if (node.cssClasses.length > 0) {
			List<String> compiled = <String>[];
			List<String?> t15464_a = node.cssClasses.split(String.fromCharCode(32));
			int t15465_o = 0;
			int t15466_n = t15464_a.length;
			for (int t15467_i = 0; t15467_i < t15466_n; t15467_i++) {
				String name = t15464_a[t15465_o + t15467_i]!;
				{
					List<StateStyleClass?> definition = List<StateStyleClass?>.filled(1, null);
					if (dictionaryTryGetValue<String, StateStyleClass>(this._classes, name, definition, null)) {
						listAddRange(compiled, definition[0]!.styles);
					}
				}
			}
			node.cssCompiledStyles = compiled;
		}
		Int32List index = Int32List(1);
		if (dictionaryTryGetValue<String, int>(this._nodeIndex, node.id, index, 0)) {
			StateDataNode existing = this.nodes[index[0]];
			node.parentId = node.parentId ?? existing.parentId;
			this.nodes[index[0]] = node;
			return;
		}
		this._nodeIndex[node.id] = this.nodes.length;
		this.nodes.add(node);
	}

	void labels() {
		List<StateDataNode> t15468_l = this.nodes;
		int t15469_n = t15468_l.length;
		for (int t15470_i = 0; t15470_i < t15469_n; t15470_i++) {
			StateDataNode node = t15468_l[t15470_i];
			{
				if ((node.label.length > 1) && node.isGroup) {
					this.error = this.error ?? "Group nodes can only have label. Remove the additional description for node [${node.id}]";
				}
			}
		}
	}
}
