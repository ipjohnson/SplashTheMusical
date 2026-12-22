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
		List<StateStatement> t15190_l = statements;
		int t15191_n = t15190_l.length;
		for (int t15192_i = 0; t15192_i < t15191_n; t15192_i++) {
			StateStatement statement = t15190_l[t15192_i];
			{
				StateDeclaration? declaration = null;
				StateBlock? block = null;
				StateNote? note = null;
				StateTransition? transition = null;
				StateClassDefinition? definition = null;
				StateStyle? style = null;
				StateClassAssignment? assignment = null;
				StateStatement t15193_s = statement;
				if ((declaration = t15193_s is StateDeclaration ? t15193_s as StateDeclaration : null) != null) {
					this.addState(declaration!.state.id);
				} else if ((block = t15193_s is StateBlock ? t15193_s as StateBlock : null) != null) {
					this.addState(block!.id);
				} else if ((note = t15193_s is StateNote ? t15193_s as StateNote : null) != null) {
					this.addState(note!.id);
				} else if ((transition = t15193_s is StateTransition ? t15193_s as StateTransition : null) != null) {
					this.addRelationEnd(transition!.from);
					this.addRelationEnd(transition!.to);
				} else if ((definition = t15193_s is StateClassDefinition ? t15193_s as StateClassDefinition : null) != null) {
					this.addStyleClass(StringTrim.trimString(definition!.name), definition!.styles);
				} else if ((style = t15193_s is StateStyle ? t15193_s as StateStyle : null) != null) {
					List<String?> t15194_a = StringTrim.trimString(style!.ids).split(String.fromCharCode(44));
					int t15195_o = 0;
					int t15196_n = t15194_a.length;
					for (int t15197_i = 0; t15197_i < t15196_n; t15197_i++) {
						String id = t15194_a[t15195_o + t15197_i]!;
						{
							StateDataDbState state = this.addState(id);
							state.styles.clear();
							List<String?> t15198_a = style!.styles.split(String.fromCharCode(44));
							int t15199_o = 0;
							int t15200_n = t15198_a.length;
							for (int t15201_i = 0; t15201_i < t15200_n; t15201_i++) {
								String declaration = t15198_a[t15199_o + t15201_i]!;
								{
									state.styles.add(StringTrim.trimString(StringReplace.replaceStringStringString(declaration, ";", "")));
								}
							}
						}
					}
				} else if ((assignment = t15193_s is StateClassAssignment ? t15193_s as StateClassAssignment : null) != null) {
					List<String?> t15202_a = StringTrim.trimString(assignment!.ids).split(String.fromCharCode(44));
					int t15203_o = 0;
					int t15204_n = t15202_a.length;
					for (int t15205_i = 0; t15205_i < t15204_n; t15205_i++) {
						String id = t15202_a[t15203_o + t15205_i]!;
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
		int t15210_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15207_a = chars(id);
		int t15208_o = t15210_p ~/ 67108864;
		int t15209_n = t15210_p % 67108864;
		String trimmed = String.fromCharCodes(t15207_a, t15208_o, t15208_o + t15209_n);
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
		List<String?> t15211_a = attributes.split(String.fromCharCode(44));
		int t15212_o = 0;
		int t15213_n = t15211_a.length;
		for (int t15214_i = 0; t15214_i < t15213_n; t15214_i++) {
			String attribute = t15211_a[t15212_o + t15214_i]!;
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
			List<StateStatement> t15215_l = statements;
			int t15216_n = t15215_l.length;
			for (int t15217_i = 0; t15217_i < t15216_n; t15217_i++) {
				StateStatement statement = t15215_l[t15217_i];
				{
					StateBlock? block = null;
					StateStatement t15218_s = statement;
					if ((t15218_s is StateDeclaration) && ((t15218_s as StateDeclaration).description != null)) {
						description[0] = true;
					} else if ((block = t15218_s is StateBlock ? t15218_s as StateBlock : null) != null) {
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
		List<StateStatement> t15221_l = statements;
		int t15222_n = t15221_l.length;
		for (int t15223_i = 0; t15223_i < t15222_n; t15223_i++) {
			StateStatement statement = t15221_l[t15223_i];
			{
				StateDataStmt stmt;
				StateDeclaration? declaration = null;
				StateTransition? transition = null;
				StateBlock? block = null;
				StateNote? note = null;
				StateDirection? direction = null;
				StateStatement t15224_s = statement;
				if ((declaration = t15224_s is StateDeclaration ? t15224_s as StateDeclaration : null) != null) {
					stmt = StateData.state(declaration!.state.id, declaration!.description ?? "");
				} else if ((transition = t15224_s is StateTransition ? t15224_s as StateTransition : null) != null) {
					StateDataStmt t15225_new = StateDataStmt();
					t15225_new.Kind = 2;
					t15225_new.State1 = StateData.state(transition!.from.id, "");
					t15225_new.State2 = StateData.state(transition!.to.id, "");
					t15225_new.Description = transition!.label;
					stmt = t15225_new;
				} else if ((block = t15224_s is StateBlock ? t15224_s as StateBlock : null) != null) {
					stmt = this.block(block!);
				} else if (t15224_s is StateDivider) {
					StateDataStmt t15226_new = StateDataStmt();
					t15226_new.Kind = 1;
					t15226_new.Id = "divider-id-${++this._dividers}";
					t15226_new.Type = "divider";
					stmt = t15226_new;
				} else if ((note = t15224_s is StateNote ? t15224_s as StateNote : null) != null) {
					StateDataStmt t15227_new = StateDataStmt();
					t15227_new.Kind = 1;
					int t15231_p = StateLexer.trim(chars(note!.id), 0, note!.id.length);
					Uint16List t15228_a = chars(note!.id);
					int t15229_o = t15231_p ~/ 67108864;
					int t15230_n = t15231_p % 67108864;
					t15227_new.Id = String.fromCharCodes(t15228_a, t15229_o, t15229_o + t15230_n);
					t15227_new.Type = null;
					t15227_new.Note = note!;
					stmt = t15227_new;
				} else if ((direction = t15224_s is StateDirection ? t15224_s as StateDirection : null) != null) {
					StateDataStmt t15232_new = StateDataStmt();
					t15232_new.Kind = 3;
					t15232_new.Id = direction!.direction;
					stmt = t15232_new;
				} else {
					StateDataStmt t15233_new = StateDataStmt();
					t15233_new.Kind = 4;
					stmt = t15233_new;
				}
				result.add(stmt);
			}
		}
		return result;
	}

	static StateDataStmt state(String id, String description) {
		StateDataStmt t15234_new = StateDataStmt();
		t15234_new.Kind = 1;
		int t15238_p = StateLexer.trim(chars(id), 0, id.length);
		Uint16List t15235_a = chars(id);
		int t15236_o = t15238_p ~/ 67108864;
		int t15237_n = t15238_p % 67108864;
		t15234_new.Id = String.fromCharCodes(t15235_a, t15236_o, t15236_o + t15237_n);
		t15234_new.Type = "default";
		t15234_new.Description = description;
		return t15234_new;
	}

	StateDataStmt block(StateBlock block) {
		if (block.kind != 0) {
			int t15239_s;
			String type = ((t15239_s = block.kind) == 1) ? "fork" : ((t15239_s == 2) ? "join" : "choice");
			StateDataStmt t15240_new = StateDataStmt();
			t15240_new.Kind = 1;
			t15240_new.Id = block.id;
			t15240_new.Type = type;
			return t15240_new;
		}
		List<StateStatement>? children = null;
		if ((children = block.statements) != null) {
			StateDataStmt t15242_new = StateDataStmt();
			t15242_new.Kind = 1;
			t15242_new.Id = block.id;
			t15242_new.Type = "default";
			t15242_new.Description = block.description ?? "";
			t15242_new.Doc = this.statements(children!);
			return t15242_new;
		}
		String? description = null;
		if ((description = block.description) == null) {
			StateDataStmt t15244_new = StateDataStmt();
			t15244_new.Kind = 4;
			return t15244_new;
		}
		int colon = block.id.indexOf(String.fromCharCode(58));
		if (colon < 0) {
			StateDataStmt t15245_new = StateDataStmt();
			t15245_new.Kind = 1;
			t15245_new.Id = block.id;
			t15245_new.Type = "default";
			int t15249_p = StateLexer.trim(chars(description!), 0, description!.length);
			Uint16List t15246_a = chars(description!);
			int t15247_o = t15249_p ~/ 67108864;
			int t15248_n = t15249_p % 67108864;
			t15245_new.Description = String.fromCharCodes(t15246_a, t15247_o, t15247_o + t15248_n);
			return t15245_new;
		}
		int next = block.id.indexOf(String.fromCharCode(58), colon + 1);
		StateDataStmt t15250_new = StateDataStmt();
		t15250_new.Kind = 1;
		t15250_new.Id = block.id.substring(0, colon);
		t15250_new.Type = "default";
		int t15254_p = StateLexer.trim(chars(description!), 0, description!.length);
		Uint16List t15251_a = chars(description!);
		int t15252_o = t15254_p ~/ 67108864;
		int t15253_n = t15254_p % 67108864;
		t15250_new.Descriptions = <String?>[String.fromCharCodes(t15251_a, t15252_o, t15252_o + t15253_n), (next < 0) ? block.id.substring(colon + 1, block.id.length) : block.id.substring(colon + 1, next)];
		return t15250_new;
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
				int t15258_p = StateLexer.trim(chars(node.Id), 0, node.Id.length);
				Uint16List t15255_a = chars(node.Id);
				int t15256_o = t15258_p ~/ 67108864;
				int t15257_n = t15258_p % 67108864;
				node.Id = String.fromCharCodes(t15255_a, t15256_o, t15256_o + t15257_n);
			}
		}
		if (((node.Kind != 0) && (node.Kind != 1)) || (node.Doc == null)) {
			return;
		}
		List<StateDataStmt> doc = <StateDataStmt>[];
		List<StateDataStmt> current = <StateDataStmt>[];
		List<StateDataStmt> t15259_l = node.Doc!;
		int t15260_n = t15259_l.length;
		for (int t15261_i = 0; t15261_i < t15260_n; t15261_i++) {
			StateDataStmt statement = t15259_l[t15261_i];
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
			StateDataStmt t15262_new = StateDataStmt();
			t15262_new.Kind = 1;
			t15262_new.Id = "id-stm-${this._dividers + this._generated}";
			t15262_new.Type = "divider";
			t15262_new.Doc = StateData.clone(current);
			doc.add(t15262_new);
			node.Doc = doc;
		}
		List<StateDataStmt> t15263_l = node.Doc!;
		int t15264_n = t15263_l.length;
		for (int t15265_i = 0; t15265_i < t15264_n; t15265_i++) {
			StateDataStmt child = t15263_l[t15265_i];
			{
				this.translate(node, child, true);
			}
		}
	}

	static List<StateDataStmt> clone(List<StateDataStmt> statements) {
		List<StateDataStmt> clones = <StateDataStmt>[];
		List<StateDataStmt> t15266_l = statements;
		int t15267_n = t15266_l.length;
		for (int t15268_i = 0; t15268_i < t15267_n; t15268_i++) {
			StateDataStmt statement = t15266_l[t15268_i];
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
				StateDataDbNode t15269_new = StateDataDbNode();
				t15269_new.Shape = shape;
				t15269_new.Description = itemId;
				t15269_new.CssClasses = "${classStr} statediagram-state";
				t15269_new.CssStyles = style;
				this._nodeDb[itemId] = node[0] = t15269_new;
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
			List<String>? t15274_p;
			if ((((t15274_p = node[0]!.Descriptions) != null) && (t15274_p!.length == 1)) && (node[0]!.Shape == "rectWithTitle")) {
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
				StateDataNode t15278_new = StateDataNode(groupId);
				t15278_new.shape = "noteGroup";
				t15278_new.label = <String>[note!.text];
				t15278_new.isGroup = true;
				t15278_new.type = "group";
				t15278_new.domId = "state-${itemId}----parent-${count}";
				t15278_new.cssClasses = node[0]!.CssClasses;
				t15278_new.padding = 16.0;
				t15278_new.position = position;
				this.insert(t15278_new);
				StateDataNode t15279_new = StateDataNode(noteId);
				t15279_new.shape = "note";
				int t15283_p = StateLexer.trim(chars(note!.text), 0, note!.text.length);
				Uint16List t15280_a = chars(note!.text);
				int t15281_o = t15283_p ~/ 67108864;
				int t15282_n = t15283_p % 67108864;
				t15279_new.label = <String>[String.fromCharCodes(t15280_a, t15281_o, t15281_o + t15282_n)];
				t15279_new.parentId = groupId;
				t15279_new.noteOf = itemId;
				t15279_new.type = "node";
				t15279_new.domId = "state-${itemId}----note-${count}";
				t15279_new.cssClasses = "statediagram-note";
				t15279_new.padding = null;
				t15279_new.position = position;
				this.insert(t15279_new);
				this.insert(data);
				bool leftOf = note!.position == 0;
				String from = leftOf ? noteId : itemId;
				String to = leftOf ? itemId : noteId;
				StateDataEdge t15284_new = StateDataEdge("${from}-${to}", from, to, "");
				t15284_new.isNoteEdge = true;
				this.edges.add(t15284_new);
			} else {
				this.insert(data);
			}
		}
		List<StateDataStmt>? doc = null;
		if ((doc = item.Doc) != null) {
			List<StateDataStmt> t15286_l = doc!;
			int t15287_n = t15286_l.length;
			for (int t15288_i = 0; t15288_i < t15287_n; t15288_i++) {
				StateDataStmt child = t15286_l[t15288_i];
				{
					if (child.Kind == 1) {
						this.fetch(item, child, !altFlag);
					} else if (child.Kind == 2) {
						this.fetch(item, child.State1!, !altFlag);
						this.fetch(item, child.State2!, !altFlag);
						String arrow = (this._look == "neo") ? "arrow_barb_neo" : "arrow_barb";
						StateDataEdge t15289_new = StateDataEdge("edge${this._graphItemCount}", child.State1!.Id, child.State2!.Id, arrow);
						t15289_new.label = child.Description ?? "";
						this.edges.add(t15289_new);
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
		List<StateDataStmt> t15291_l = item.Doc!;
		int t15292_n = t15291_l.length;
		for (int t15293_i = 0; t15293_i < t15292_n; t15293_i++) {
			StateDataStmt statement = t15291_l[t15293_i];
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
		String t15294_p;
		if ((node.id.length == 0) || (((t15294_p = node.id) == "</join></fork>") || (t15294_p == "</choice>"))) {
			return;
		}
		if (node.cssClasses.length > 0) {
			List<String> compiled = <String>[];
			List<String?> t15295_a = node.cssClasses.split(String.fromCharCode(32));
			int t15296_o = 0;
			int t15297_n = t15295_a.length;
			for (int t15298_i = 0; t15298_i < t15297_n; t15298_i++) {
				String name = t15295_a[t15296_o + t15298_i]!;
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
		List<StateDataNode> t15299_l = this.nodes;
		int t15300_n = t15299_l.length;
		for (int t15301_i = 0; t15301_i < t15300_n; t15301_i++) {
			StateDataNode node = t15299_l[t15301_i];
			{
				if ((node.label.length > 1) && node.isGroup) {
					this.error = this.error ?? "Group nodes can only have label. Remove the additional description for node [${node.id}]";
				}
			}
		}
	}
}
