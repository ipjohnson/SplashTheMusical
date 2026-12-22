// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassData {
	final Stack<String> _namespaceStack = Stack<String>();
	DiagramRenderContext? _context = null;
	final Map<String, ClassDataNode> classes = <String, ClassDataNode>{};
	final List<ClassDataRelation> relations = <ClassDataRelation>[];
	final List<ClassDataNote> notes = <ClassDataNote>[];
	final List<ClassDataInterface> interfaces = <ClassDataInterface>[];
	final Map<String, ClassDataNamespace> namespaces = <String, ClassDataNamespace>{};
	final Map<String, ClassDataStyleClass> styleClasses = <String, ClassDataStyleClass>{};
	String direction = "TB";
	String? error = null;

	ClassData(DiagramRenderContext? context) {
		this._context = context;
	}

	static bool mayFail(ClassDocument document) {
		bool mayFail(List<ClassStatement> statements) {
			List<ClassStatement> t7896_l = statements;
			int t7897_n = t7896_l.length;
			for (int t7898_i = 0; t7898_i < t7897_n; t7898_i++) {
				ClassStatement statement = t7896_l[t7898_i];
				{
					ClassMemberStatement? unreadable = null;
					ClassDefinition? definition = null;
					ClassRelation? relation = null;
					ClassMemberStatement? member = null;
					ClassDefinition? withMembers = null;
					ClassNamespace? space = null;
					ClassStatement t7899_s = statement;
					if (t7899_s is ClassAnnotation) {
						return true;
					} else if ((((unreadable = t7899_s is ClassMemberStatement ? t7899_s as ClassMemberStatement : null) != null) && (unreadable!.member != null)) && ClassMemberText.isUnreadableMethod(FlowchartLabels.sanitizedString(unreadable!.member!))) {
						return true;
					} else if (((definition = t7899_s is ClassDefinition ? t7899_s as ClassDefinition : null) != null) && (ClassData.isBlank(definition!.label) || ClassData.isBlank(definition!.name))) {
						return true;
					} else if (((relation = t7899_s is ClassRelation ? t7899_s as ClassRelation : null) != null) && (ClassData.isBlank(relation!.from) || ClassData.isBlank(relation!.to))) {
						return true;
					} else if (((member = t7899_s is ClassMemberStatement ? t7899_s as ClassMemberStatement : null) != null) && ClassData.isBlank(member!.className)) {
						return true;
					} else if (((withMembers = t7899_s is ClassDefinition ? t7899_s as ClassDefinition : null) != null) && (withMembers!.members != null)) {
						List<String> t7902_l = withMembers!.members!;
						int t7903_n = t7902_l.length;
						for (int t7904_i = 0; t7904_i < t7903_n; t7904_i++) {
							String member = t7902_l[t7904_i];
							{
								if (ClassMemberText.isUnreadableMethod(member)) {
									return true;
								}
							}
						}
					} else if (((space = t7899_s is ClassNamespace ? t7899_s as ClassNamespace : null) != null) && mayFail(space!.statements)) {
						return true;
					}
				}
			}
			return false;
		}
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		return mayFail(document.statements);
	}

	static ClassData from(ClassDocument document, DiagramRenderContext? context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		ClassData data = ClassData(context);
		if (data.readList(document.statements)) {
			for (final ClassDataNode node in data.classes.values) {
				{
					int t7908_p = ClassLexer.trim(chars(node.text), 0, node.text.length);
					Uint16List t7905_a = chars(node.text);
					int t7906_o = t7908_p ~/ 67108864;
					int t7907_n = t7908_p % 67108864;
					if (t7907_n == 0) {
						data.error = "The class ${node.id} has a blank name, which mermaid.js cannot draw.";
						break;
					}
				}
			}
		}
		return data;
	}

	static bool isBlank(String? text) {
		bool t7913_b = text != null;
		if (t7913_b) {
			int t7912_p = ClassLexer.trim(chars(text!), 0, text!.length);
			Uint16List t7909_a = chars(text!);
			int t7910_o = t7912_p ~/ 67108864;
			int t7911_n = t7912_p % 67108864;
			t7913_b = t7911_n == 0;
		}
		return t7913_b;
	}

	bool readList(List<ClassStatement> statements) {
		List<ClassStatement> t7914_l = statements;
		int t7915_n = t7914_l.length;
		for (int t7916_i = 0; t7916_i < t7915_n; t7916_i++) {
			ClassStatement statement = t7914_l[t7916_i];
			{
				if (!this.readClassStatement(statement)) {
					return false;
				}
			}
		}
		return true;
	}

	bool readClassStatement(ClassStatement statement) {
		ClassRelation? relation = null;
		ClassDefinition? definition = null;
		ClassMemberStatement? memberStatement = null;
		ClassAnnotation? annotation = null;
		ClassNamespace? space = null;
		ClassNote? note = null;
		ClassInteraction? interaction = null;
		ClassStyle? style = null;
		ClassStyleDefinition? definition_2 = null;
		ClassCssClass? cssClass = null;
		ClassDirection? direction = null;
		ClassStatement t7917_s = statement;
		if ((relation = t7917_s is ClassRelation ? t7917_s as ClassRelation : null) != null) {
			this.addRelation(relation!);
			return true;
		} else if ((definition = t7917_s is ClassDefinition ? t7917_s as ClassDefinition : null) != null) {
			return this.readDefinition(definition!);
		} else if (((memberStatement = t7917_s is ClassMemberStatement ? t7917_s as ClassMemberStatement : null) != null) && (memberStatement!.member != null)) {
			(int, int) t7919_t = ClassMemberPosition.ofNullableClassMemberPositionString(memberStatement!.memberPosition, memberStatement!.member!);
			int position_1 = t7919_t.$1;
			int position_2 = t7919_t.$2;
			String cleaned = this.sanitizedMember(memberStatement!.member!, ClassData.splitClassName(memberStatement!.className).$1, (position_1, position_2));
			return this.addMember(memberStatement!.className, cleaned, null);
		} else if (t7917_s is ClassMemberStatement) {
			return true;
		} else if ((annotation = t7917_s is ClassAnnotation ? t7917_s as ClassAnnotation : null) != null) {
			List<ClassDataNode?> annotated = List<ClassDataNode?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, ClassDataNode>(this.classes, ClassData.splitClassName(annotation!.className).$1, annotated, null))) {
				this.error = "Cannot read properties of undefined (reading 'annotations')";
				return false;
			}
			annotated[0]!.annotations.add(annotation!.annotation);
			return true;
		} else if ((space = t7917_s is ClassNamespace ? t7917_s as ClassNamespace : null) != null) {
			return this.readNamespace(space!);
		} else if ((note = t7917_s is ClassNote ? t7917_s as ClassNote : null) != null) {
			this.addNote(note!);
			return true;
		} else if ((interaction = t7917_s is ClassInteraction ? t7917_s as ClassInteraction : null) != null) {
			this.readInteraction(interaction!);
			return true;
		} else if ((style = t7917_s is ClassStyle ? t7917_s as ClassStyle : null) != null) {
			List<ClassDataNode?> styled = List<ClassDataNode?>.filled(1, null);
			if (dictionaryTryGetValue<String, ClassDataNode>(this.classes, style!.id, styled, null)) {
				List<String> t7920_l = style!.styles;
				int t7921_n = t7920_l.length;
				for (int t7922_i = 0; t7922_i < t7921_n; t7922_i++) {
					String s = t7920_l[t7922_i];
					{
						listAddRange(styled[0]!.styles, s.split(String.fromCharCode(44)).cast<String>());
					}
				}
			}
			return true;
		} else if ((definition_2 = t7917_s is ClassStyleDefinition ? t7917_s as ClassStyleDefinition : null) != null) {
			this.defineClass(definition_2!);
			return true;
		} else if ((cssClass = t7917_s is ClassCssClass ? t7917_s as ClassCssClass : null) != null) {
			this.setCssClass(cssClass!.ids, cssClass!.className);
			return true;
		} else if ((direction = t7917_s is ClassDirection ? t7917_s as ClassDirection : null) != null) {
			this.direction = direction!.direction;
			return true;
		} else {
			return true;
		}
	}

	bool readDefinition(ClassDefinition definition) {
		this.addClass(definition.name);
		String? label = null;
		if ((label = definition.label) != null) {
			ClassDataNode node = dictionaryGet<String, ClassDataNode>(this.classes, ClassData.splitClassName(definition.name).$1);
			node.label = label!;
			node.text = (node.type.length > 0) ? "${label!}<${node.type}>" : label!;
		}
		String? cssClass = null;
		if ((cssClass = definition.cssClass) != null) {
			this.setCssClass(definition.name, cssClass!);
		}
		String? annotation = null;
		if ((annotation = definition.annotation) != null) {
			(dictionaryGet<String, ClassDataNode>(this.classes, ClassData.splitClassName(definition.name).$1)).annotations.add(annotation!);
		}
		List<String>? members = null;
		if ((members = definition.members) != null) {
			for (int i = 0; i < members!.length; i++) {
				if (!this.addMember(definition.name, members![i], ClassMemberPosition.ofListInt(definition.memberPositions, i))) {
					return false;
				}
			}
		}
		return true;
	}

	bool readNamespace(ClassNamespace space) {
		String id = this.addNamespace(space.name, space.label);
		List<String> classes = <String>[];
		List<String> notes = <String>[];
		List<ClassStatement> t7928_l = space.statements;
		int t7929_n = t7928_l.length;
		for (int t7930_i = 0; t7930_i < t7929_n; t7930_i++) {
			ClassStatement statement = t7928_l[t7930_i];
			{
				int noteCount = this.notes.length;
				if (!this.readClassStatement(statement)) {
					return false;
				}
				ClassDefinition? definition = null;
				ClassStatement t7931_s = statement;
				if ((definition = t7931_s is ClassDefinition ? t7931_s as ClassDefinition : null) != null) {
					classes.add(definition!.name);
				} else if ((t7931_s is ClassNote) && (this.notes.length > noteCount)) {
					notes.add(this.notes[this.notes.length - 1].id);
				}
			}
		}
		ClassDataNamespace target = dictionaryGet<String, ClassDataNamespace>(this.namespaces, id);
		List<String> t7932_l = classes;
		int t7933_n = t7932_l.length;
		for (int t7934_i = 0; t7934_i < t7933_n; t7934_i++) {
			String name = t7932_l[t7934_i];
			{
				ClassDataNode node = dictionaryGet<String, ClassDataNode>(this.classes, ClassData.splitClassName(name).$1);
				node.parent = id;
				target.classes.add(node.id);
			}
		}
		List<String> t7935_l = notes;
		int t7936_n = t7935_l.length;
		for (int t7937_i = 0; t7937_i < t7936_n; t7937_i++) {
			String noteId = t7935_l[t7937_i];
			{
				ClassDataNote note = ListMembers.find<ClassDataNote>(this.notes, (ClassDataNote n) => n.id == noteId)!;
				note.parent = id;
				target.notes.add(noteId);
			}
		}
		this._namespaceStack.pop();
		return true;
	}

	static (String, String) splitClassName(String id) {
		int tilde = id.indexOf(String.fromCharCode(126));
		if (tilde <= 0) {
			return (id, "");
		}
		int next = id.indexOf(String.fromCharCode(126), tilde + 1);
		return (id.substring(0, tilde), (next < 0) ? id.substring(tilde + 1, id.length) : id.substring(tilde + 1, next));
	}

	void addClass(String id) {
		(String, String) t7938_t = ClassData.splitClassName(id);
		String? name = t7938_t.$1;
		String? type = t7938_t.$2;
		if (this.classes.containsKey(name!)) {
			return;
		}
		ClassDataNode node = ClassDataNode(name!);
		node.type = type!;
		node.label = name!;
		node.text = (type!.length > 0) ? "${name!}&lt;${type!}&gt;" : name!;
		this.classes[name!] = node;
	}

	bool addMember(String className, String member, (int, int)? position) {
		this.addClass(className);
		ClassDataNode node = dictionaryGet<String, ClassDataNode>(this.classes, ClassData.splitClassName(className).$1);
		String sanitized(String value) => (position != null) ? this.sanitizedMember(value, node.id, position!) : FlowchartLabels.sanitizedString(value);
		String text = ClassMemberText.trim(member);
		if ((text.startsWith("<<") && text.endsWith(">>")) && (text.length >= 4)) {
			node.annotations.add(sanitized(text.substring(2, text.length - 2)));
		} else if (text.indexOf(String.fromCharCode(41)) > 0) {
			ClassMemberText? method = null;
			if ((method = ClassMemberText.method(sanitized(text))) == null) {
				this.error = "Cannot read properties of undefined (reading 'startsWith')";
				return false;
			}
			node.methods.add(method!);
		} else if (text.length > 0) {
			node.attributes.add(ClassMemberText.attribute(sanitized(text)));
		}
		return true;
	}

	String sanitizedMember(String text, String className, (int, int) position) {
		if ((this._context == null) || (!text.contains(String.fromCharCode(60)))) {
			return FlowchartLabels.sanitizedString(text);
		}
		List<Range> removed = <Range>[];
		String sanitized = FlowchartLabels.sanitizedStringList(text, removed);
		List<Range> t7940_l = removed;
		int t7941_n = t7940_l.length;
		for (int t7942_i = 0; t7942_i < t7941_n; t7942_i++) {
			Range range = t7940_l[t7942_i];
			{
				this._context!.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, ClassData.removedWarning(text, range, className), position.$1, position.$2));
			}
		}
		return sanitized;
	}

	static String removedWarning(String text, Range removed, String className) {
		String message = "${removed.sliceOf(text)} is removed as HTML from a member of class ${className}";
		String? generic = null;
		return ((generic = ClassData.tildeGeneric(text, removed)) != null) ? "${message}; write ${generic!} to show a generic type." : "${message}.";
	}

	static String? tildeGeneric(String text, Range removed) {
		int start = removed.start.getOffset(text.length);
		if (((start + 1) >= text.length) || (!CharIsAscii.isAsciiLetter(text.codeUnitAt(start + 1)))) {
			return null;
		}
		int word = start;
		int t7944_p;
		while ((word > 0) && (CharCategory.isLetterOrDigit(text.codeUnitAt(word - 1)) || (((t7944_p = text.codeUnitAt(word - 1)) == 95) || (t7944_p == 46)))) {
			word--;
		}
		if (word == start) {
			return null;
		}
		int depth = 0;
		for (int i = start; i < text.length; i++) {
			if (text.codeUnitAt(i) == 60) {
				depth++;
			} else if ((text.codeUnitAt(i) == 62) && ((--depth) == 0)) {
				return StringReplace.replaceStringCharChar(StringReplace.replaceStringCharChar(text.substring(word, i + 1), 60, 126), 62, 126);
			}
		}
		return null;
	}

	void addRelation(ClassRelation relation) {
		String id1 = relation.from;
		String id2 = relation.to;
		int type1 = relation.fromEnd;
		int type2 = relation.toEnd;
		if ((type1 == 5) && (type2 == 0)) {
			this.addClass(id2);
			this.interfaces.add(ClassDataInterface("interface${this.interfaces.length}", id1, id2));
			id1 = this.interfaces[this.interfaces.length - 1].id;
		} else if ((type2 == 5) && (type1 == 0)) {
			this.addClass(id1);
			this.interfaces.add(ClassDataInterface("interface${this.interfaces.length}", id2, id1));
			id2 = this.interfaces[this.interfaces.length - 1].id;
		} else {
			this.addClass(id1);
			this.addClass(id2);
		}
		String? from = null;
		String? to = null;
		String? label = null;
		ClassDataRelation t7945_new = ClassDataRelation(ClassData.splitClassName(id1).$1, ClassData.splitClassName(id2).$1);
		t7945_new.title1 = ((from = relation.fromCardinality) != null) ? ClassMemberText.trim(from!) : "none";
		t7945_new.title2 = ((to = relation.toCardinality) != null) ? ClassMemberText.trim(to!) : "none";
		t7945_new.type1 = type1;
		t7945_new.type2 = type2;
		t7945_new.line = relation.line;
		t7945_new.title = ((label = relation.label) != null) ? FlowchartLabels.sanitizedString(label!) : null;
		this.relations.add(t7945_new);
	}

	void addNote(ClassNote note) {
		int index = this.notes.length;
		ClassDataNote t7949_new = ClassDataNote("note${index}", note.text, index);
		t7949_new.class_ = note.className;
		this.notes.add(t7949_new);
	}

	void readInteraction(ClassInteraction interaction) {
		int t7950_s = interaction.kind;
		if ((t7950_s == 0) || (t7950_s == 2)) {
			List<String?> t7951_a = interaction.className.split(String.fromCharCode(44));
			int t7952_o = 0;
			int t7953_n = t7951_a.length;
			for (int t7954_i = 0; t7954_i < t7953_n; t7954_i++) {
				String id = t7951_a[t7952_o + t7954_i]!;
				{
					List<ClassDataNode?> node = List<ClassDataNode?>.filled(1, null);
					if (dictionaryTryGetValue<String, ClassDataNode>(this.classes, ClassData.splitClassName(id).$1, node, null)) {
						node[0]!.haveCallback = true;
					}
				}
			}
			this.setCssClass(interaction.className, "clickable");
		} else {
			List<String?> t7955_a = interaction.className.split(String.fromCharCode(44));
			int t7956_o = 0;
			int t7957_n = t7955_a.length;
			for (int t7958_i = 0; t7958_i < t7957_n; t7958_i++) {
				String id = t7955_a[t7956_o + t7958_i]!;
				{
					List<ClassDataNode?> node = List<ClassDataNode?>.filled(1, null);
					if (dictionaryTryGetValue<String, ClassDataNode>(this.classes, ClassData.splitClassName(ClassData.digitPrefixed(id)).$1, node, null)) {
						node[0]!.link = interaction.target;
						node[0]!.linkTarget = interaction.linkTarget ?? "_blank";
					}
				}
			}
			this.setCssClass(interaction.className, "clickable");
		}
		String? tooltip = null;
		if ((tooltip = interaction.tooltip) != null) {
			List<String?> t7960_a = interaction.className.split(String.fromCharCode(44));
			int t7961_o = 0;
			int t7962_n = t7960_a.length;
			for (int t7963_i = 0; t7963_i < t7962_n; t7963_i++) {
				String id = t7960_a[t7961_o + t7963_i]!;
				{
					List<ClassDataNode?> node = List<ClassDataNode?>.filled(1, null);
					if (dictionaryTryGetValue<String, ClassDataNode>(this.classes, ClassData.splitClassName(id).$1, node, null)) {
						node[0]!.tooltip = tooltip!;
					}
				}
			}
		}
	}

	static String digitPrefixed(String id) {
		return ((id.length > 0) && CharIsAscii.isAsciiDigit(id.codeUnitAt(0))) ? "classId-${id}" : id;
	}

	void setCssClass(String ids, String className) {
		List<String?> t7964_a = ids.split(String.fromCharCode(44));
		int t7965_o = 0;
		int t7966_n = t7964_a.length;
		for (int t7967_i = 0; t7967_i < t7966_n; t7967_i++) {
			String id = t7964_a[t7965_o + t7967_i]!;
			{
				List<ClassDataNode?> node = List<ClassDataNode?>.filled(1, null);
				if (dictionaryTryGetValue<String, ClassDataNode>(this.classes, ClassData.splitClassName(ClassData.digitPrefixed(id)).$1, node, null)) {
					node[0]!.cssClasses = "${node[0]!.cssClasses}${" ${className}"}";
				}
			}
		}
	}

	void defineClass(ClassStyleDefinition definition) {
		List<String> t7968_l = definition.names;
		int t7969_n = t7968_l.length;
		for (int t7970_i = 0; t7970_i < t7969_n; t7970_i++) {
			String id = t7968_l[t7970_i];
			{
				List<ClassDataStyleClass?> styleClass = List<ClassDataStyleClass?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, ClassDataStyleClass>(this.styleClasses, id, styleClass, null))) {
					this.styleClasses[id] = styleClass[0] = ClassDataStyleClass(id);
				}
				List<String> t7971_l = definition.styles;
				int t7972_n = t7971_l.length;
				for (int t7973_i = 0; t7973_i < t7972_n; t7973_i++) {
					String style = t7971_l[t7973_i];
					{
						if (style.contains("color")) {
							int at = style.indexOf("fill");
							styleClass[0]!.textStyles.add((at < 0) ? style : "${style.substring(0, 0 + at)}bgFill${style.substring(at + 4)}");
						}
						styleClass[0]!.styles.add(style);
					}
				}
				for (final ClassDataNode node in this.classes.values) {
					{
						if (node.cssClasses.contains(id)) {
							List<String> t7974_l = definition.styles;
							int t7975_n = t7974_l.length;
							for (int t7976_i = 0; t7976_i < t7975_n; t7976_i++) {
								String style = t7974_l[t7976_i];
								{
									listAddRange(node.styles, style.split(String.fromCharCode(44)).cast<String>());
								}
							}
						}
					}
				}
			}
		}
	}

	String addNamespace(String id, String? label) {
		List<String?> prefix = List<String?>.filled(1, null);
		String qualified = this._namespaceStack.tryPeek(prefix, null) ? "${prefix[0]!}.${id}" : id;
		this._namespaceStack.push(qualified);
		List<ClassDataNamespace?> existing = List<ClassDataNamespace?>.filled(1, null);
		if (dictionaryTryGetValue<String, ClassDataNamespace>(this.namespaces, qualified, existing, null)) {
			existing[0]!.explicit_ = true;
			if (!((label ?? "").isEmpty)) {
				existing[0]!.label = label!;
			}
			return qualified;
		}
		List<String?> parts = qualified.split(String.fromCharCode(46));
		String? ancestor = parts[0];
		String? parent = null;
		for (int i = 0; i < parts.length; i++) {
			if (i > 0) {
				ancestor = "${ancestor!}.${parts[i]!}";
			}
			bool leaf = i == (parts.length - 1);
			List<ClassDataNamespace?> node = List<ClassDataNamespace?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, ClassDataNamespace>(this.namespaces, ancestor!, node, null))) {
				ClassDataNamespace t7977_new = ClassDataNamespace(ancestor!, (leaf && (!((label ?? "").isEmpty))) ? label! : parts[i]!);
				t7977_new.parent = parent;
				t7977_new.explicit_ = leaf;
				this.namespaces[ancestor!] = node[0] = t7977_new;
			} else if (leaf) {
				node[0]!.explicit_ = true;
			}
			List<ClassDataNamespace?> parentNode = List<ClassDataNamespace?>.filled(1, null);
			if ((parent != null) && (dictionaryTryGetValue<String, ClassDataNamespace>(this.namespaces, parent!, parentNode, null))) {
				if (!parentNode[0]!.children.contains(ancestor!)) {
					parentNode[0]!.children.add(ancestor!);
				}
				node[0]!.parent = node[0]!.parent ?? parent!;
			}
			parent = ancestor!;
		}
		return qualified;
	}
}
