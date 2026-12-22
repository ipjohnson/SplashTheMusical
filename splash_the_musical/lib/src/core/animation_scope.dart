// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationScope {
	final List<ScopeElement> _elements = <ScopeElement>[];
	final Map<String, ScopeElement> _bySourceId = <String, ScopeElement>{};
	final List<ScopeElement> _starts = <ScopeElement>[];
	final List<ScopeElement> _ends = <ScopeElement>[];
	final Map<String, String> _pseudoParent = <String, String>{};
	final Map<String, List<ScopeElement>> _prefixed = <String, List<ScopeElement>>{};
	String? _endWord = null;
	String? _hint = null;
	final List<ScopeElement> _numbered = <ScopeElement>[];
	final List<ScopeElement> _landing = <ScopeElement>[];
	ScopeWords? _words = null;
	String? _stateName = null;
	Set<String>? _exact = null;
	int _messages = 0;
	int _notes = 0;
	int _activations = 0;
	static const String StartOrEnd = "[*]";
	late final String typeName;
	bool animated = false;
	String? title = null;
	bool sequence = false;
	List<ScreenState> states = <ScreenState>[];
	bool stateMachine = false;
	bool lands = false;
	bool arrives = false;
	static const String CommitPrefix = "commit:";
	Map<String, List<String>> children = <String, List<String>>{};
	List<ScopeElement> entries = <ScopeElement>[];
	AnimationPlan? plan = null;
	bool notesBelow = false;
	List<ScopeElement> lowest = <ScopeElement>[];
	List<ScopeElement> biggest = <ScopeElement>[];
	Map<String, List<ScopeBranch>> branches = <String, List<ScopeBranch>>{};
	AnimationBoard? board = null;
	List<ScopeElement> regions = <ScopeElement>[];
	List<ScopeFollower> followers = <ScopeFollower>[];
	List<ScopeElement> layers = <ScopeElement>[];
	Map<String, ScopeElement>? _layers = null;
	Map<String, double> values = <String, double>{};

	AnimationScope(String typeName, bool animated) {
		this.typeName = typeName;
		this.animated = animated;
	}

	bool get screen {
		return this._words is ScreenWords;
	}

	String? whereOf(ScopeElement element) {
		List<String?> where = List<String?>.filled(1, null);
		ScreenWords? screen = null;
		ScopeWords? t4754_p;
		return (((screen = ((t4754_p = this._words) is ScreenWords) ? (t4754_p as ScreenWords?) : null) != null) && (dictionaryTryGetValue<String, String>(screen!.where, element.element.id, where, null))) ? where[0]! : null;
	}

	String? captionOf(ScopeElement element) {
		List<String?> caption = List<String?>.filled(1, null);
		ScreenWords? screen = null;
		ScopeWords? t4755_p;
		return (((screen = ((t4755_p = this._words) is ScreenWords) ? (t4755_p as ScreenWords?) : null) != null) && (dictionaryTryGetValue<String, String>(screen!.captions, element.element.id, caption, null))) ? caption[0]! : null;
	}

	ScreenState? stateOfFrame(AnimationElement element) {
		List<ScreenState> t4756_l = this.states;
		int t4757_n = t4756_l.length;
		for (int t4758_i = 0; t4758_i < t4757_n; t4758_i++) {
			ScreenState state = t4756_l[t4758_i];
			{
				if (state.frame.element == element) {
					return state;
				}
			}
		}
		return null;
	}

	bool get numbersLinks {
		return this._numbered.length > 0;
	}

	List<List<ScopeElement>> levels(ScopeElement node, Set<String>? stop) {
		List<List<ScopeElement>> levels = <List<ScopeElement>>[];
		List<ScopeElement> current = <ScopeElement>[node];
		Set<String> seen = <String>{node.element.id};
		while (true) {
			List<ScopeElement> next = <ScopeElement>[];
			List<ScopeElement> t4759_l = current;
			int t4760_n = t4759_l.length;
			for (int t4761_i = 0; t4761_i < t4760_n; t4761_i++) {
				ScopeElement parent = t4759_l[t4761_i];
				{
					List<List<ScopeBranch>?> branches = List<List<ScopeBranch>?>.filled(1, null);
					if ((((!(parent == node)) && (stop != null)) && stop!.contains(parent.element.id)) || (!(dictionaryTryGetValue<String, List<ScopeBranch>>(this.branches, parent.element.id, branches, null)))) {
						continue;
					}
					List<ScopeBranch> t4762_l = branches[0]!;
					int t4763_n = t4762_l.length;
					for (int t4764_i = 0; t4764_i < t4763_n; t4764_i++) {
						ScopeBranch branch = t4762_l[t4764_i];
						{
							if (seen.add(branch.child.element.id)) {
								next.add(branch.child);
								ScopeElement? link = null;
								if ((link = branch.link) != null) {
									next.add(link!);
								}
							}
						}
					}
				}
			}
			if (next.length == 0) {
				return levels;
			}
			levels.add(next);
			current = next.where((ScopeElement e) => e.element.kind == 0).toList();
		}
	}

	AnimationScope withLayers(List<ScopeElement> layers) {
		if (layers == null) {
			throw ArgumentError("ArgumentNullException: layers");
		}
		Map<String, ScopeElement> byId = <String, ScopeElement>{};
		List<ScopeElement> t4766_l = layers;
		int t4767_n = t4766_l.length;
		for (int t4768_i = 0; t4768_i < t4767_n; t4768_i++) {
			ScopeElement layer = t4766_l[t4768_i];
			{
				dictionaryTryAdd(byId, layer.element.id, layer);
			}
		}
		this.layers = layers;
		this._layers = byId;
		List<ScreenState> t4769_l = this.states;
		int t4770_n = t4769_l.length;
		for (int t4771_i = 0; t4771_i < t4770_n; t4771_i++) {
			ScreenState state = t4769_l[t4771_i];
			{
				state.scope.layers = layers;
				state.scope._layers = byId;
			}
		}
		return this;
	}

	ScopeElement? layer(String id) {
		List<ScopeElement?> layer = List<ScopeElement?>.filled(1, null);
		return ((this._layers != null) && (dictionaryTryGetValue<String, ScopeElement>(this._layers!, id, layer, null))) ? layer[0]! : null;
	}

	List<ScopeElement> get elements {
		return this._elements;
	}

	List<String> get sourceIds {
		return List.of(<String>[...(this._bySourceId.keys)]);
	}

	List<String> get classNames {
		Set<String> seen = <String>{};
		List<String> names = <String>[];
		List<ScopeElement> t4772_l = this._elements;
		int t4773_n = t4772_l.length;
		for (int t4774_i = 0; t4774_i < t4773_n; t4774_i++) {
			ScopeElement element = t4772_l[t4774_i];
			{
				List<String> t4775_l = element.classes;
				int t4776_n = t4775_l.length;
				for (int t4777_i = 0; t4777_i < t4776_n; t4777_i++) {
					String name = t4775_l[t4777_i];
					{
						if (seen.add(name)) {
							names.add(name);
						}
					}
				}
			}
		}
		return names;
	}

	static AnimationScope none(String diagramType) {
		return AnimationScope(diagramType, false);
	}

	static AnimationScope ofFlowchartDocument(FlowchartDocument document) {
		AnimationScope scope = AnimationScope("flowchart", true);
		List<FlowchartNode> t4778_l = document.nodes;
		int t4779_n = t4778_l.length;
		for (int t4780_i = 0; t4780_i < t4779_n; t4780_i++) {
			FlowchartNode node = t4778_l[t4780_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 0), node.id, node.label, null, null, node.classes));
			}
		}
		List<FlowchartSubgraph> t4781_l = document.subgraphs;
		int t4782_n = t4781_l.length;
		for (int t4783_i = 0; t4783_i < t4782_n; t4783_i++) {
			FlowchartSubgraph subgraph = t4781_l[t4783_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(subgraph.id, 1), subgraph.id, subgraph.title, null, null, subgraph.classes));
			}
		}
		List<FlowchartEdge> t4784_l = document.edges;
		int t4785_n = t4784_l.length;
		for (int t4786_i = 0; t4786_i < t4785_n; t4786_i++) {
			FlowchartEdge edge = t4784_l[t4786_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(edge.id, 2), edge.isUserDefinedId ? edge.id : null, edge.label, edge.start, edge.end, edge.classes));
			}
		}
		return scope;
	}

	static AnimationScope ofClassData(ClassData data) {
		AnimationScope scope = AnimationScope("class diagram", true);
		for (final ClassDataNode node in data.classes.values) {
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 0), node.id, node.label, null, null, AnimationScope.words(node.cssClasses).cast<String>()));
			}
		}
		List<ClassDataInterface> t4787_l = data.interfaces;
		int t4788_n = t4787_l.length;
		for (int t4789_i = 0; t4789_i < t4788_n; t4789_i++) {
			ClassDataInterface face = t4787_l[t4789_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(face.id, 0), face.id, face.label, null, null, <String>[]));
			}
		}
		for (final ClassDataNamespace space in data.namespaces.values) {
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(space.id, 1), space.id, space.label, null, null, <String>[]));
			}
		}
		int count = 0;
		List<ClassDataRelation> t4790_l = data.relations;
		int t4791_n = t4790_l.length;
		for (int t4792_i = 0; t4792_i < t4791_n; t4792_i++) {
			ClassDataRelation relation = t4790_l[t4792_i];
			{
				count++;
				String id = ClassLayoutStep.relationId(relation, count);
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 2), null, relation.title ?? "", relation.id1, relation.id2, <String>[]));
			}
		}
		return scope;
	}

	static AnimationScope ofErDb(ErDb db) {
		AnimationScope scope = AnimationScope("ER diagram", true);
		List<ErDbEntity> t4793_l = db.entities;
		int t4794_n = t4793_l.length;
		for (int t4795_i = 0; t4795_i < t4794_n; t4795_i++) {
			ErDbEntity entity = t4793_l[t4795_i];
			{
				if (!db.isSubgraph(entity.name)) {
					String label = (entity.alias.length > 0) ? entity.alias : entity.name;
					scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(entity.id, 0), entity.name, label, null, null, AnimationScope.words(entity.cssClasses).cast<String>()));
				}
			}
		}
		List<ErDbSubgraph> t4796_l = db.subgraphs;
		int t4797_n = t4796_l.length;
		for (int t4798_i = 0; t4798_i < t4797_n; t4798_i++) {
			ErDbSubgraph subgraph = t4796_l[t4798_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(subgraph.id, 1), subgraph.id, subgraph.title, null, null, subgraph.classes));
			}
		}
		for (int i = 0; i < db.relationships.length; i++) {
			ErDbRelationship relationship = db.relationships[i];
			ErRelationship source = relationship.source;
			scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(ErData.edgeId(relationship, i), 2), null, source.role, source.entityA, source.entityB, <String>[]));
		}
		return scope;
	}

	static AnimationScope ofRequirementDb(RequirementDb db) {
		AnimationScope scope = AnimationScope("requirement diagram", true);
		List<List<RequirementDbNode>?> t4799_a = <List<RequirementDbNode>?>[db.requirements, db.elements];
		int t4800_o = 0;
		int t4801_n = t4799_a.length;
		for (int t4802_i = 0; t4802_i < t4801_n; t4802_i++) {
			List<RequirementDbNode> nodes = t4799_a[t4800_o + t4802_i]!;
			{
				List<RequirementDbNode> t4803_l = nodes;
				int t4804_n = t4803_l.length;
				for (int t4805_i = 0; t4805_i < t4804_n; t4805_i++) {
					RequirementDbNode node = t4803_l[t4805_i];
					{
						scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(node.name, 0), node.name, node.name, null, null, node.classes));
					}
				}
			}
		}
		for (int i = 0; i < db.relationships.length; i++) {
			RequirementRelationship relationship = db.relationships[i];
			scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(RequirementData.edgeId(relationship, i), 2), null, RequirementData.relationshipName(relationship.type), relationship.source, relationship.target, <String>[]));
		}
		return scope;
	}

	static List<String?> words(String classes) {
		return StringSplit.splitStringCharBoolBool(classes, 32, true, false);
	}

	static AnimationScope ofSequenceDocument(SequenceDocument document) {
		AnimationScope scope = AnimationScope("sequence diagram", true);
		scope.sequence = true;
		List<ScopeElement> participants = <ScopeElement>[];
		List<ScopeElement> messages = <ScopeElement>[];
		Set<String> seen = <String>{};
		void participantFn(String id, String? description) {
			if (seen.add(id)) {
				participants.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 3), id, description ?? id, null, null, <String>[]));
			}
		}
		void walk(List<SequenceStatement> statements) {
			List<SequenceStatement> t4806_l = statements;
			int t4807_n = t4806_l.length;
			for (int t4808_i = 0; t4808_i < t4807_n; t4808_i++) {
				SequenceStatement statement = t4806_l[t4808_i];
				{
					SequenceParticipant? participant = null;
					SequenceMessage? message = null;
					SequenceNote? note = null;
					SequenceActivation? activation = null;
					SequenceBox? box = null;
					SequenceBlock? block = null;
					SequenceStatement t4809_s = statement;
					if ((participant = t4809_s is SequenceParticipant ? t4809_s as SequenceParticipant : null) != null) {
						participantFn(participant!.id, participant!.description);
					} else if ((message = t4809_s is SequenceMessage ? t4809_s as SequenceMessage : null) != null) {
						participantFn(message!.from, null);
						participantFn(message!.to, null);
						String id = "msg:${(messages.length + 1).toString()}";
						messages.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 4), null, message!.text, message!.from, message!.to, <String>[]));
					} else if ((note = t4809_s is SequenceNote ? t4809_s as SequenceNote : null) != null) {
						participantFn(note!.actor, null);
						if (note!.secondActor != null) {
							participantFn(note!.secondActor!, null);
						}
					} else if ((activation = t4809_s is SequenceActivation ? t4809_s as SequenceActivation : null) != null) {
						participantFn(activation!.id, null);
					} else if ((box = t4809_s is SequenceBox ? t4809_s as SequenceBox : null) != null) {
						walk(box!.statements);
					} else if ((block = t4809_s is SequenceBlock ? t4809_s as SequenceBlock : null) != null) {
						walk(block!.statements);
						List<SequenceBlockSection> t4810_l = block!.sections;
						int t4811_n = t4810_l.length;
						for (int t4812_i = 0; t4812_i < t4811_n; t4812_i++) {
							SequenceBlockSection section = t4810_l[t4812_i];
							{
								walk(section.statements);
							}
						}
					}
				}
			}
		}
		walk(document.statements);
		List<ScopeElement> t4813_l = participants;
		int t4814_n = t4813_l.length;
		for (int t4815_i = 0; t4815_i < t4814_n; t4815_i++) {
			ScopeElement participant = t4813_l[t4815_i];
			{
				scope.add(participant);
			}
		}
		List<ScopeElement> t4816_l = messages;
		int t4817_n = t4816_l.length;
		for (int t4818_i = 0; t4818_i < t4817_n; t4818_i++) {
			ScopeElement message = t4816_l[t4818_i];
			{
				scope.add(message);
			}
		}
		Map<String, String> labels = <String, String>{};
		List<ScopeElement> t4819_l = participants;
		int t4820_n = t4819_l.length;
		for (int t4821_i = 0; t4821_i < t4820_n; t4821_i++) {
			ScopeElement participant = t4819_l[t4821_i];
			{
				dictionaryAdd(labels, participant.element.id, participant.label);
			}
		}
		SequenceDb db = SequenceDb.from(document, false);
		int notes = 0;
		int signals = 0;
		List<(String, int, String?)> open = <(String, int, String?)>[];
		List<(String, int, String?)> ended = <(String, int, String?)>[];
		String? last = null;
		List<SequenceDbMessage> t4822_l = db.messages;
		int t4823_n = t4822_l.length;
		for (int t4824_i = 0; t4824_i < t4823_n; t4824_i++) {
			SequenceDbMessage message = t4822_l[t4824_i];
			{
				int t4825_s = message.type;
				if (t4825_s == 2) {
					String id = "note:${(++notes).toString()}";
					ScopeElement t4826_new = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 6), null, message.text, null, null, <String>[]);
					t4826_new.with_ = last;
					scope.add(t4826_new);
				} else if (((t4825_s == 17) || (t4825_s == 59)) || (t4825_s == 60)) {
					String? actor = null;
					if (((actor = message.from) != null) && (db.actor(actor!) != null)) {
						open.add((actor!, message.id, last));
					}
				} else if (t4825_s == 18) {
					int index = ListMembers.findLastIndex<(String, int, String?)>(open, ((String, int, String?) a) => a.$1 == message.from);
					index = (index < 0) ? (open.length - 1) : index;
					if (index >= 0) {
						ended.add(open[index]);
						open.removeAt(index);
					}
				} else if (SequenceLayoutStep.isSignal(t4825_s)) {
					last = "msg:${(++signals).toString()}";
				}
			}
		}
		List<(String, int, String?, int)> started = <(String, int, String?, int)>[];
		List<(String, int, String?)> t4828_l = ended;
		int t4829_n = t4828_l.length;
		for (int t4830_i = 0; t4830_i < t4829_n; t4830_i++) {
			(String, int, String?) t4831_e = t4828_l[t4830_i];
			String actor = t4831_e.$1;
			int start = t4831_e.$2;
			String? after = t4831_e.$3;
			{
				started.add((actor!, start, after, started.length));
			}
		}
		started.sort(((String, int, String?, int) a, (String, int, String?, int) b) => (a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$4.compareTo(b.$4));
		int activation = 0;
		List<(String, int, String?, int)> t4832_l = started;
		int t4833_n = t4832_l.length;
		for (int t4834_i = 0; t4834_i < t4833_n; t4834_i++) {
			(String, int, String?, int) t4835_e = t4832_l[t4834_i];
			String actor = t4835_e.$1;
			String? after = t4835_e.$3;
			{
				String id = "activation:${(++activation).toString()}";
				ScopeElement t4836_new = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 7), null, dictionaryGetValueOrDefault<String, String>(labels, actor!, actor!), null, null, <String>[]);
				t4836_new.with_ = after;
				scope.add(t4836_new);
			}
		}
		return scope;
	}

	static AnimationScope messages(String typeName, List<ScopeElement> elements) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope.sequence = true;
		List<ScopeElement> t4837_l = elements;
		int t4838_n = t4837_l.length;
		for (int t4839_i = 0; t4839_i < t4838_n; t4839_i++) {
			ScopeElement element = t4837_l[t4839_i];
			{
				scope.add(element);
			}
		}
		return scope;
	}

	static AnimationScope numberedStringStringStringIEnumerableBoolAnimationPlanIReadOnlyListIReadOnlyListIReadOnlyListIReadOnlyDictionaryBoolIReadOnlyList(String typeName, String endWord, String hint, List<(String, ScopeElement)> elements, bool notesBelow, AnimationPlan? plan, List<ScopeElement>? lowest, List<ScopeElement>? biggest, List<ScopeElement>? regions, Map<String, double>? values, bool arrives, List<ScopeFollower>? followers) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope.followers = followers ?? (<ScopeFollower>[]);
		scope.notesBelow = notesBelow;
		scope.arrives = arrives;
		scope.plan = plan;
		scope.lowest = lowest ?? (<ScopeElement>[]);
		scope.biggest = biggest ?? (<ScopeElement>[]);
		scope.regions = regions ?? (<ScopeElement>[]);
		scope.values = values ?? (<String, double>{});
		scope._endWord = endWord;
		scope._hint = hint;
		List<(String, ScopeElement)> t4840_l = elements;
		int t4841_n = t4840_l.length;
		for (int t4842_i = 0; t4842_i < t4841_n; t4842_i++) {
			(String, ScopeElement) t4843_e = t4840_l[t4842_i];
			String prefix = t4843_e.$1;
			ScopeElement element = t4843_e.$2;
			{
				scope.add(element!);
				List<List<ScopeElement>?> list = List<List<ScopeElement>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<ScopeElement>>(scope._prefixed, prefix!, list, null))) {
					scope._prefixed[prefix!] = list[0] = <ScopeElement>[];
				}
				list[0]!.add(element!);
			}
		}
		return scope;
	}

	static AnimationScope graph(String typeName, List<ScopeElement> elements, Map<String, List<String>> children, ScopeWords? words, bool numbered, Map<String, List<ScopeBranch>>? branches, AnimationBoard? board, List<ScopeElement>? biggest, List<ScopeElement>? lowest) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope.children = children;
		scope._words = words;
		scope.branches = branches ?? (<String, List<ScopeBranch>>{});
		scope.board = board;
		scope.biggest = biggest ?? (<ScopeElement>[]);
		scope.lowest = lowest ?? (<ScopeElement>[]);
		List<ScopeElement> t4844_l = elements;
		int t4845_n = t4844_l.length;
		for (int t4846_i = 0; t4846_i < t4845_n; t4846_i++) {
			ScopeElement element = t4844_l[t4846_i];
			{
				scope.add(element);
				if (numbered && (element.element.kind == 2)) {
					scope._numbered.add(element);
				}
			}
		}
		return scope;
	}

	static AnimationScope boxes(String typeName, List<ScopeElement> elements, Map<String, List<ScopeBranch>> branches, ScreenWords words) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope._words = words;
		scope._hint = "write an element's id, its text or class:<name>";
		scope.branches = branches;
		List<ScopeElement> t4847_l = elements;
		int t4848_n = t4847_l.length;
		for (int t4849_i = 0; t4849_i < t4848_n; t4849_i++) {
			ScopeElement element = t4847_l[t4849_i];
			{
				scope.add(element);
			}
		}
		return scope;
	}

	static AnimationScope screens(String typeName, List<ScreenStateDraft> states, Map<String, List<ScopeBranch>> branches, ScreenWords words) {
		String Hint = "write an element's id, its text or class:<name>";
		AnimationScope all = AnimationScope(typeName, true);
		all._words = words;
		all._hint = "write an element's id, its text or class:<name>";
		all.branches = branches;
		Set<String> exact = <String>{};
		for (int i = 0; i < states.length; i++) {
			List<ScopeElement> t4850_l = states[i].elements;
			int t4851_n = t4850_l.length;
			for (int t4852_i = 0; t4852_i < t4851_n; t4852_i++) {
				ScopeElement element = t4850_l[t4852_i];
				{
					ScopeElement t4853_c;
					if (i == 0) {
						t4853_c = element;
					} else {
						ScopeElement t4854_new = element.copy();
						t4854_new.sourceId = element.element.id;
						t4853_c = t4854_new;
					}
					all.add(t4853_c);
					if (i > 0) {
						exact.add(element.element.id);
					}
				}
			}
		}
		List<ScreenStateDraft> t4855_l = states;
		int t4856_n = t4855_l.length;
		for (int t4857_i = 0; t4857_i < t4856_n; t4857_i++) {
			ScreenStateDraft state = t4855_l[t4857_i];
			{
				all.add(state.frame);
				exact.add(state.frame.element.id);
			}
		}
		List<ScreenState> list = <ScreenState>[];
		List<ScreenStateDraft> t4858_l = states;
		int t4859_n = t4858_l.length;
		for (int t4860_i = 0; t4860_i < t4859_n; t4860_i++) {
			ScreenStateDraft state = t4858_l[t4860_i];
			{
				AnimationScope scope = AnimationScope(typeName, true);
				scope._words = words;
				scope._hint = "write an element's id, its text or class:<name>";
				scope.branches = branches;
				scope._stateName = state.name;
				scope._exact = exact;
				List<ScopeElement> t4861_l = state.elements;
				int t4862_n = t4861_l.length;
				for (int t4863_i = 0; t4863_i < t4862_n; t4863_i++) {
					ScopeElement element = t4861_l[t4863_i];
					{
						scope.add(element);
					}
				}
				for (final String id in exact) {
					{
						List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
						if (dictionaryTryGetValue<String, ScopeElement>(all._bySourceId, id, element, null)) {
							dictionaryTryAdd(scope._bySourceId, id, element[0]!);
						}
					}
				}
				list.add(ScreenState(state.name, state.frame, scope));
			}
		}
		all._exact = exact;
		all.states = list;
		List<ScreenState> t4864_l = list;
		int t4865_n = t4864_l.length;
		for (int t4866_i = 0; t4866_i < t4865_n; t4866_i++) {
			ScreenState state = t4864_l[t4866_i];
			{
				state.scope.states = list;
			}
		}
		return all;
	}

	List<String> statesDrawing(String name) {
		List<String> drawing = <String>[];
		List<ScreenState> t4867_l = this.states;
		int t4868_n = t4867_l.length;
		for (int t4869_i = 0; t4869_i < t4868_n; t4869_i++) {
			ScreenState state = t4867_l[t4869_i];
			{
				AnimationScope other = state.scope;
				if (state.name == this._stateName) {
					continue;
				}
				List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
				bool found = (dictionaryTryGetValue<String, ScopeElement>(other._bySourceId, name, element, null)) && (!this._exact!.contains(element[0]!.sourceId ?? ""));
				if (found || other._elements.any((ScopeElement e) => AnimationScope.labelled(e, name))) {
					drawing.add(state.name);
				}
			}
		}
		return drawing;
	}

	static AnimationScope landing(String typeName, List<ScopeElement> elements, Map<String, List<String>> children, ScopeWords words, bool notesBelow) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope.children = children;
		scope._words = words;
		scope.lands = true;
		scope.notesBelow = notesBelow;
		List<ScopeElement> t4870_l = elements;
		int t4871_n = t4870_l.length;
		for (int t4872_i = 0; t4872_i < t4871_n; t4872_i++) {
			ScopeElement element = t4870_l[t4872_i];
			{
				scope.add(element);
				if (element.element.kind == 0) {
					scope._landing.add(element);
				}
			}
		}
		return scope;
	}

	static AnimationScope ofStateDocument(StateDocument document) {
		StateData data = StateData.from(document, null);
		Map<String, List<String>> children = <String, List<String>>{};
		List<ScopeElement> entries = <ScopeElement>[];
		AnimationScope scope = AnimationScope("state diagram", true);
		scope.stateMachine = true;
		scope.children = children;
		scope.entries = entries;
		List<StateDataNode> t4873_l = data.nodes;
		int t4874_n = t4873_l.length;
		for (int t4875_i = 0; t4875_i < t4874_n; t4875_i++) {
			StateDataNode node = t4873_l[t4875_i];
			{
				String? t4876_p;
				if (((t4876_p = node.shape) == "note") || (t4876_p == "noteGroup")) {
					continue;
				}
				String? t4877_p;
				bool pseudo = ((t4877_p = node.shape) == "stateStart") || (t4877_p == "stateEnd");
				List<String> classes = <String>[];
				List<String?> t4878_a = StringSplit.splitStringCharBoolBool(node.cssClasses, 32, true, false);
				int t4879_o = 0;
				int t4880_n = t4878_a.length;
				for (int t4881_i = 0; t4881_i < t4880_n; t4881_i++) {
					String c = t4878_a[t4879_o + t4881_i]!;
					{
						if (!c.startsWith("statediagram-")) {
							classes.add(c);
						}
					}
				}
				String label = pseudo ? "[*]" : ((node.shape == "divider") ? "" : node.label[0]);
				ScopeElement element = ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, node.isGroup ? 1 : 0), node.id, label, null, null, classes);
				scope.add(element);
				if (pseudo) {
					((node.shape == "stateStart") ? scope._starts : scope._ends).add(element);
					scope._pseudoParent[node.id] = node.parentId ?? "root";
				}
				String? parent = null;
				if ((parent = node.parentId) != null) {
					String? t4883_p;
					if (((t4883_p = node.shape) == "stateStart") || (t4883_p == "divider")) {
						entries.add(ScopeElement(AnimationElement.ofStringAnimationElementKind("${parent!}->${node.id}", 2), null, "", parent!, node.id, <String>[]));
					}
					List<List<String>?> members = List<List<String>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<String>>(children, parent!, members, null))) {
						children[parent!] = members[0] = <String>[];
					}
					members[0]!.add(node.id);
				}
			}
		}
		List<StateDataEdge> t4884_l = data.edges;
		int t4885_n = t4884_l.length;
		for (int t4886_i = 0; t4886_i < t4885_n; t4886_i++) {
			StateDataEdge edge = t4884_l[t4886_i];
			{
				if (!edge.isNoteEdge) {
					scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(edge.id, 2), null, edge.label, edge.start, edge.end, <String>[]));
				}
			}
		}
		return scope;
	}

	String? resolve(String target, List<ScopeElement> elements, List<String?> suggestion, List<ScopeElement>? replies) {
		suggestion[0] = null;
		if (!this.animated) {
			return "the ${this.typeName} diagram has no animation targets yet";
		}
		if (target == "nodes") {
			this.addWhere(elements, (ScopeElement e) {
				int t4887_p;
				return ((t4887_p = e.element.kind) == 0) || (t4887_p == 3);
			});
			return (elements.length > 0) ? null : "the ${this.typeName} has no nodes";
		}
		if (target == "edges") {
			this.addWhere(elements, (ScopeElement e) {
				int t4888_p;
				return ((t4888_p = e.element.kind) == 2) || (t4888_p == 4);
			});
			return (elements.length > 0) ? null : "the ${this.typeName} has no edges";
		}
		if (target.startsWith("class:")) {
			String name = target.substring("class:".length, target.length);
			this.addWhere(elements, (ScopeElement e) => AnimationScope.hasClass(e, name));
			if (elements.length > 0) {
				return null;
			}
			String? closest = null;
			suggestion[0] = ((closest = Suggestions.closest(name, this.classNames)) != null) ? "class:${closest!}" : null;
			return this.screen ? "no element of the ${this.typeName} has the class '${name}': write class: and a class an element's key gives, such as button.primary" : "no element of the ${this.typeName} has the class '${name}': write class: and a class that classDef or ::: gives";
		}
		if (target.startsWith("msg:")) {
			if (this._messages == 0) {
				return "the ${this.typeName} has no messages: write msg:<n> only on a sequence diagram";
			}
			int range = target.indexOf("..");
			if (range < 0) {
				return this.numberedStringStringIntStringList(target, "msg:", this._messages, "message", elements);
			}
			int first = AnimationScope.number(chars(target), "msg:".length, range - "msg:".length, this._messages);
			Uint16List t4890_a = chars(target);
			int t4891_p = CharSpan.trimCharSpan(t4890_a, range + 2, target.length - (range + 2));
			int t4892_o = t4891_p ~/ 67108864;
			int t4893_n = t4891_p % 67108864;
			Uint16List rest_a = t4890_a;
			int rest_o = t4892_o;
			int rest_n = t4893_n;
			int last = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("msg:"), 0, 4) ? AnimationScope.number(rest_a, rest_o + "msg:".length, rest_n - "msg:".length, this._messages) : (-1);
			if ((first < 0) || (last < first)) {
				return "'${target}' names no range of messages: write msg:<first>..msg:<last> with the first from 1 to the last and the last up to ${this._messages}";
			}
			for (int n = first; n <= last; n++) {
				String id = "msg:${n.toString()}";
				this.addWhere(elements, (ScopeElement e) => (e.element.id == id) && (e.element.kind == 4));
			}
			return null;
		}
		if (target.startsWith("note:")) {
			return (this._notes == 0) ? "the ${this.typeName} has no notes: write note:<n> only on a sequence diagram with notes" : this.numberedStringStringIntStringList(target, "note:", this._notes, "note", elements);
		}
		if (target.startsWith("activation:")) {
			return (this._activations == 0) ? "the ${this.typeName} has no activations: write activation:<n> only on a diagram that draws activations" : this.numberedStringStringIntStringList(target, "activation:", this._activations, "activation", elements);
		}
		for (final MapEntry(key: prefix, value: numbered) in this._prefixed.entries) {
			{
				if (target.startsWith(prefix)) {
					return AnimationScope.numberedRange(target, prefix, numbered, elements);
				}
			}
		}
		List<String?> landed = List<String?>.filled(1, null);
		if (this.landed(target, elements, landed)) {
			return landed[0];
		}
		(String, String)? t4895_p = null;
		if (((this._numbered.length > 0) && ((t4895_p = AnimationScope.numberRange(target)) != null)) && (!this._bySourceId.containsKey(StringTrim.trimString(target)))) {
			int first = AnimationScope.number(chars(t4895_p!.$1), 0, t4895_p!.$1.length, this._numbered.length);
			int last = (t4895_p!.$2.length == 0) ? first : AnimationScope.number(chars(t4895_p!.$2), 0, t4895_p!.$2.length, this._numbered.length);
			if ((first < 0) || (last < first)) {
				return (t4895_p!.$2.length == 0) ? "'${StringTrim.trimString(target)}' names no ${this.linkWord}: write a number from 1 to ${this._numbered.length}" : "'${StringTrim.trimString(target)}' names no range of ${this.linkWord}s: write <first>..<last> with the first from 1 to the last and the last up to ${this._numbered.length}";
			}
			for (int n = first; n <= last; n++) {
				elements.add(this._numbered[n - 1]);
			}
			return null;
		}
		if (AnimationScope.isRoute(target)) {
			List<ScopeRoute?> route = List<ScopeRoute?>.filled(1, null);
			String? message = this.route(target, route, suggestion, false);
			if (route[0] == null) {
				return message;
			}
			Set<AnimationElement> named = <AnimationElement>{};
			List<ScopeHop> t4896_l = route[0]!.hops;
			int t4897_n = t4896_l.length;
			for (int t4898_i = 0; t4898_i < t4897_n; t4898_i++) {
				ScopeHop hop = t4896_l[t4898_i];
				{
					List<ScopeElement> t4899_l = hop.links;
					int t4900_n = t4899_l.length;
					for (int t4901_i = 0; t4901_i < t4900_n; t4901_i++) {
						ScopeElement link = t4899_l[t4901_i];
						{
							if (named.add(link.element)) {
								elements.add(link);
								if (hop.reply) {
									if (replies != null) {
										replies!.add(link);
									}
								}
							}
						}
					}
				}
			}
			return null;
		}
		String plain = StringTrim.trimString(target);
		List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
		if (dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, plain, element, null)) {
			elements.add(element[0]!);
			return null;
		}
		ScopeElement? layer = null;
		if ((layer = this.layer(plain)) != null) {
			elements.add(layer!);
			return null;
		}
		if (this.stateMachine && (plain == "[*]")) {
			List<String?> message = List<String?>.filled(1, null);
			this.end(plain, message, List<String?>.filled(1, null));
			return message[0];
		}
		List<ScopeElement> labelled = this._elements.where((ScopeElement e) => (e.element.kind != 7) && AnimationScope.labelled(e, plain)).toList();
		if (labelled.length == 1) {
			elements.add(labelled[0]);
			return null;
		}
		if (labelled.length > 1) {
			return this.ambiguous(plain, labelled);
		}
		List<String>? drawing = null;
		if ((this._stateName != null) && (((drawing = this.statesDrawing(plain)) != null) && (drawing!.length > 0))) {
			return "'${plain}' is not drawn in the state ${this._stateName!}: its in draws it in ${AnimationScope.list(drawing!)}. Write state: ${drawing![0]} on this step or a step before it";
		}
		suggestion[0] = Suggestions.closest(plain, this.names);
		if (this._hint != null) {
			return "'${plain}' names no ${this.endWord} of the ${this.typeName}: ${this._hint!}. ${this.has()}";
		}
		return this.sequence ? "'${plain}' names no participant or message: write a participant's id or label, a message's or a note's text, msg:<n>, msg:<first>..msg:<last>, note:<n>, activation:<n>, nodes, edges or a route such as A -> B. ${this.has()}" : (this.stateMachine ? "'${plain}' names no state or transition of the ${this.typeName}: write a state's id or label, a transition's event, class:<name>, nodes, edges or a route such as A -> B. ${this.has()}" : (this.lands ? "'${plain}' names no ${((this._words == null) ? null : this._words!.kinds) ?? ""} of the ${this.typeName}: write an id or a label the source gives, commit:<n>, a range such as commit:1..commit:${this._landing.length}, nodes, edges or a route such as A -> B. ${this.has()}" : "'${plain}' names no ${(this._words == null) ? "node, subgraph or edge" : this._words!.kinds} of the ${this.typeName}: write an id or a label the source gives, ${(this._numbered.length > 0) ? "a ${this.linkWord}'s number, a range such as 1..${this._numbered.length}, " : ""}class:<name>, nodes, edges or a route such as A -> B. ${this.has()}"));
	}

	String? pair(String target, List<ScopeElement> elements, List<String?> suggestion) {
		suggestion[0] = null;
		if (!this.animated) {
			return "the ${this.typeName} diagram has no animation targets yet";
		}
		List<String?> parts = StringSplit.splitOnText(target, "->", false, false);
		if (parts.length != 2) {
			return "'${target}' is not a route of two ${this.endWord}s: write the cause and its effect, such as Cron -> DB";
		}
		List<String?> names = List<String?>.filled(parts.length, null);
		for (int i = 0; i < parts.length; i++) {
			names[i] = StringTrim.trimString(StringTrim.trimEndStringChar(StringTrim.trimString(parts[i]!), 45));
		}
		if (names.cast<String>().any((String n) => n.length == 0)) {
			return "'${target}' has an arrow without a name on one side: write the cause and its effect, such as Cron -> DB";
		}
		List<String?> message = List<String?>.filled(1, null);
		ScopeElement? from = null;
		if ((from = this.end(names[0]!, message, suggestion)) == null) {
			return message[0];
		}
		ScopeElement? to = null;
		if ((to = this.end(names[1]!, message, suggestion)) == null) {
			return message[0];
		}
		if (from! == to!) {
			return "'${target}' runs from ${names[0]!} to itself: name two ${this.endWord}s";
		}
		elements.add(from!);
		elements.add(to!);
		return null;
	}

	ScopeElement? find(String sourceId) {
		return this._bySourceId[sourceId];
	}

	String labelOf(String sourceId) {
		ScopeElement? element = this.find(sourceId);
		return (element == null) ? sourceId : element!.label;
	}

	bool namesByLabel(String target) {
		return (((((((((!((target == "nodes") || (target == "edges"))) && (!target.startsWith("class:"))) && (!target.startsWith("msg:"))) && (!target.startsWith("note:"))) && (!target.startsWith("activation:"))) && (!this.hasPrefix(target))) && (!AnimationScope.isRoute(target))) && (!((this._numbered.length > 0) && (AnimationScope.numberRange(target) != null)))) && (!(this.lands && target.contains("..")))) && (!this._bySourceId.containsKey(StringTrim.trimString(target)));
	}

	bool landed(String target, List<ScopeElement> elements, List<String?> message) {
		message[0] = null;
		String text = StringTrim.trimString(target);
		if ((((!this.lands) || this._bySourceId.containsKey(text)) || AnimationScope.isRoute(text)) || this._elements.any((ScopeElement e) => AnimationScope.labelled(e, text))) {
			return false;
		}
		int range = text.indexOf("..");
		if (range < 0) {
			if (!text.startsWith("commit:")) {
				return false;
			}
			int n = AnimationScope.number(chars(text), "commit:".length, text.length - "commit:".length, this._landing.length);
			if (n < 0) {
				message[0] = "'${text}' names no ${this.endWord}: write commit:<n> with n from 1 to ${this._landing.length}";
				return true;
			}
			elements.add(this._landing[n - 1]);
			return true;
		}
		int first = this.landingIndex(text.substring(0, range));
		int last = this.landingIndex(text.substring(range + 2, text.length));
		if ((first < 0) || (last < first)) {
			message[0] = "'${text}' names no range of ${this.endWord}s: write <first>..<last>, each an id, a label or commit:<n> from 1 to ${this._landing.length}, with the first landing before the last";
			return true;
		}
		for (int i = first; i <= last; i++) {
			elements.add(this._landing[i]);
		}
		return true;
	}

	int landingIndex(String name) {
		name = StringTrim.trimString(name);
		if (name.startsWith("commit:")) {
			int n = AnimationScope.number(chars(name), "commit:".length, name.length - "commit:".length, this._landing.length);
			return (n < 0) ? (-1) : (n - 1);
		}
		List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
		int t4909_p = 0;
		if ((dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, name, element, null)) && ((t4909_p = ListMembers.findIndex<ScopeElement>(this._landing, (ScopeElement t4908_e) => t4908_e == element[0]!)) >= 0)) {
			return t4909_p;
		}
		List<ScopeElement> labelled = this._landing.where((ScopeElement e) => AnimationScope.labelled(e, name)).toList();
		return (labelled.length == 1) ? ListMembers.findIndex<ScopeElement>(this._landing, (ScopeElement t4910_e) => t4910_e == labelled[0]) : (-1);
	}

	static bool isRoute(String target) {
		return target.contains("->");
	}

	ScopeElement? end(String name, List<String?> message, List<String?> suggestion) {
		message[0] = null;
		suggestion[0] = null;
		if (!this.animated) {
			message[0] = "the ${this.typeName} diagram has no animation targets yet";
			return null;
		}
		name = StringTrim.trimString(name);
		List<ScopeElement?> element = List<ScopeElement?>.filled(1, null);
		if ((dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, name, element, null)) && AnimationScope.isEnd(element[0]!)) {
			return element[0]!;
		}
		if (this.stateMachine && (name == "[*]")) {
			message[0] = "[*] names a start or end state only in a route, by the transition it takes, such as \"[*] -> Idle\": write a route, quoted because it starts with [";
			return null;
		}
		List<ScopeElement> labelled = this._elements.where((ScopeElement e) => AnimationScope.isEnd(e) && AnimationScope.labelled(e, name)).toList();
		if (labelled.length == 1) {
			return labelled[0];
		}
		if (labelled.length > 1) {
			message[0] = this.ambiguous(name, labelled);
			return null;
		}
		List<ScopeElement> ends = this._elements.where(AnimationScope.isEnd).toList();
		List<String> candidates = <String>[];
		List<ScopeElement> t4912_l = ends;
		int t4913_n = t4912_l.length;
		for (int t4914_i = 0; t4914_i < t4913_n; t4914_i++) {
			ScopeElement end = t4912_l[t4914_i];
			{
				if (AnimationScope.key(end).length > 0) {
					candidates.add(AnimationScope.key(end));
				}
			}
		}
		List<ScopeElement> t4915_l = ends;
		int t4916_n = t4915_l.length;
		for (int t4917_i = 0; t4917_i < t4916_n; t4917_i++) {
			ScopeElement end = t4915_l[t4917_i];
			{
				if (end.label.length > 0) {
					candidates.add(end.label);
				}
			}
		}
		suggestion[0] = Suggestions.closest(name, candidates);
		message[0] = "'${name}' names no ${this.endWord} of the ${this.typeName}: write the id or the label of one of its ${this.endWord}s, ${AnimationScope.list(ends.map((ScopeElement e) => this.display(AnimationScope.key(e))).toList())}";
		return null;
	}

	String? route(String target, List<ScopeRoute?> route, List<String?> suggestion, bool missing) {
		route[0] = null;
		suggestion[0] = null;
		if (!this.animated) {
			return "the ${this.typeName} diagram has no animation targets yet";
		}
		Uint16List t4918_a = chars(target);
		int t4919_p = CharSpan.trimCharSpan(t4918_a, 0, target.length);
		int t4920_o = t4919_p ~/ 67108864;
		int t4921_n = t4919_p % 67108864;
		Uint16List rest_a = t4918_a;
		int rest_o = t4920_o;
		int rest_n = t4921_n;
		String? text = null;
		if ((rest_n > 1) && (rest_a[rest_o + (rest_n - 1)] == 34)) {
			int open = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o, rest_n - 1, 34);
			if ((open < 0) || CharSpan.containsCharSpanCharSpan(rest_a, rest_o + open, rest_n - open, chars("->"), 0, 2)) {
				return "the text of '${target}' has no opening quote: write it at the route's end, such as A -> B \"GET /orders\"";
			}
			text = String.fromCharCodes(rest_a, rest_o + (open + 1), (rest_o + (open + 1)) + ((rest_n - 1) - (open + 1)));
			int t4922_p = CharSpan.trimEndCharSpan(rest_a, rest_o, open);
			int t4923_o = t4922_p ~/ 67108864;
			int t4924_n = t4922_p % 67108864;
			int t4925_o = t4923_o;
			int t4926_n = t4924_n;
			rest_a = rest_a;
			rest_o = t4925_o;
			rest_n = t4926_n;
		}
		List<String> parts = <String>[];
		int start = 0;
		for (int i = 0; i < rest_n; i++) {
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + i, rest_n - i, chars("-->"), 0, 3) || CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + i, rest_n - i, chars("->"), 0, 2)) {
				parts.add(String.fromCharCodes(rest_a, rest_o + start, (rest_o + start) + (i - start)));
				i += (rest_a[rest_o + (i + 1)] == 45) ? 2 : 1;
				start = i + 1;
			}
		}
		parts.add(String.fromCharCodes(rest_a, rest_o + start, (rest_o + start) + (rest_n - start)));
		List<ScopeHop> hops = <ScopeHop>[];
		ScopeElement? from = null;
		String? fromName = null;
		for (int i = 0; i < parts.length; i++) {
			List<Uint16List?> part__a = List<Uint16List?>.filled(1, null);
			Int32List part__o = Int32List(1);
			Int32List part__n = Int32List(1);
			Uint16List t4927_a = chars(parts[i]);
			int t4928_p = CharSpan.trimCharSpan(t4927_a, 0, parts[i].length);
			int t4929_o = t4928_p ~/ 67108864;
			int t4930_n = t4928_p % 67108864;
			int t4931_o = t4929_o;
			int t4932_n = t4930_n;
			part__a[0] = t4927_a;
			part__o[0] = t4931_o;
			part__n[0] = t4932_n;
			String? label = null;
			String? read = null;
			if ((i > 0) && ((read = AnimationScope.readText(part__a, part__o, part__n, true) ?? AnimationScope.readText(part__a, part__o, part__n, false)) != null)) {
				label = read!;
			}
			if (CharSpan.containsCharSpanChar(part__a[0]!, part__o[0], part__n[0], 124)) {
				return "'${StringTrim.trimString(parts[i])}' is not a name of a route: write a hop's text once, between two |, such as A -> B |miss|";
			}
			if (part__n[0] == 0) {
				return "'${target}' has an arrow without a name ${(i == 0) ? "before" : "after"} it: write a route such as A -> B -> C";
			}
			String name = String.fromCharCodes(part__a[0]!, part__o[0], part__o[0] + part__n[0]);
			List<String?> message = List<String?>.filled(1, null);
			if (this.stateMachine && (name == "[*]")) {
				ScopeElement? pseudo = null;
				if ((pseudo = this.pseudo((i == 0) ? null : from, ((i == 0) && (parts.length > 1)) ? parts[1] : null)) == null) {
					ScopeElement? endState = ListMembers.find<ScopeElement>(this._elements, AnimationScope.isEnd);
					return "the ${this.typeName} has no [*] state: write a route of the states it has, such as ${((endState == null) ? null : endState!.sourceId) ?? "A"} -> B";
				}
				name = pseudo!.sourceId!;
			}
			ScopeElement? end = null;
			if ((end = this.end(name, message, suggestion)) == null) {
				return message[0];
			}
			name = this.display(name);
			ScopeHop? hop = null;
			if ((from != null) && ((hop = this.hop(from!, end!, label, fromName!, name, message)) != null)) {
				hops.add(hop!);
			} else if ((from != null) && missing) {
				hops.add(ScopeHop(from!, end!, <ScopeElement>[], false, label));
			} else if (from != null) {
				return message[0];
			}
			from = end!;
			fromName = name;
		}
		route[0] = ScopeRoute(hops, text);
		return null;
	}

	ScopeElement? pseudo(ScopeElement? before, String? next) {
		ScopeElement? topLevel(List<ScopeElement> states) => ListMembers.find<ScopeElement>(states, (ScopeElement s) => (dictionaryGet<String, String>(this._pseudoParent, s.element.id)) == "root") ?? ((states.length > 0) ? states[0] : null);
		if (before != null) {
			return ListMembers.find<ScopeElement>(this._ends, (ScopeElement e) => this.links(before!, e).length > 0) ?? topLevel(this._ends);
		}
		List<Uint16List?> part__a = List<Uint16List?>.filled(1, null);
		Int32List part__o = Int32List(1);
		Int32List part__n = Int32List(1);
		Uint16List t4937_a = chars(next ?? "");
		int t4938_p = CharSpan.trimCharSpan(t4937_a, 0, (next ?? "").length);
		int t4939_o = t4938_p ~/ 67108864;
		int t4940_n = t4938_p % 67108864;
		int t4941_o = t4939_o;
		int t4942_n = t4940_n;
		part__a[0] = t4937_a;
		part__o[0] = t4941_o;
		part__n[0] = t4942_n;
		AnimationScope.readText(part__a, part__o, part__n, true) ?? AnimationScope.readText(part__a, part__o, part__n, false);
		ScopeElement? after = ((part__n[0] == 0) || CharSpan.sequenceEqual(part__a[0]!, part__o[0], part__n[0], chars("[*]"), 0, 3)) ? null : this.end(String.fromCharCodes(part__a[0]!, part__o[0], part__o[0] + part__n[0]), List<String?>.filled(1, null), List<String?>.filled(1, null));
		return ((after == null) ? null : ListMembers.find<ScopeElement>(this._starts, (ScopeElement s) => this.links(s, after!).length > 0)) ?? topLevel(this._starts);
	}

	String display(String id) {
		return this._pseudoParent.containsKey(id) ? "[*]" : id;
	}

	ScopeHop? hop(ScopeElement from, ScopeElement to, String? text, String fromName, String toName, List<String?> message) {
		message[0] = null;
		List<ScopeElement> forward = this.links(from, to);
		List<ScopeElement> back = this.links(to, from);
		List<ScopeElement> forwardText = forward.where((ScopeElement l) => (text == null) || AnimationScope.labelled(l, text!)).toList();
		if (forwardText.length > 0) {
			return ScopeHop(from, to, forwardText, false, text);
		}
		List<ScopeElement> backText = back.where((ScopeElement l) => (text == null) || AnimationScope.labelled(l, text!)).toList();
		if (backText.length > 0) {
			return ScopeHop(from, to, backText, true, text);
		}
		List<ScopeElement>? through = null;
		if ((this.stateMachine && ((forward.length + back.length) == 0)) && (((through = this.through(from, to, text)) != null) && (through!.length > 0))) {
			return ScopeHop(from, to, through!, false, text);
		}
		if ((forward.length + back.length) > 0) {
			Set<String> seen = <String>{};
			List<String> texts = <String>[];
			List<List<ScopeElement>?> t4945_a = <List<ScopeElement>?>[forward, back];
			int t4946_o = 0;
			int t4947_n = t4945_a.length;
			for (int t4948_i = 0; t4948_i < t4947_n; t4948_i++) {
				List<ScopeElement> links = t4945_a[t4946_o + t4948_i]!;
				{
					List<ScopeElement> t4949_l = links;
					int t4950_n = t4949_l.length;
					for (int t4951_i = 0; t4951_i < t4950_n; t4951_i++) {
						ScopeElement link = t4949_l[t4951_i];
						{
							String label = StringTrim.trimString(link.label);
							if (seen.add(label)) {
								texts.add((label.length > 0) ? "'${label}'" : "no text");
							}
						}
					}
				}
			}
			message[0] = "${fromName} has no ${this.linkWord} to ${toName} with the text '${text ?? ""}'. Its ${this.linkWord}s with ${toName} have ${AnimationScope.list(texts)}";
			return null;
		}
		message[0] = this.noLink(from, fromName, toName);
		return null;
	}

	List<ScopeElement> through(ScopeElement from, ScopeElement to, String? text) {
		List<ScopeElement?> composite = List<ScopeElement?>.filled(1, null);
		List<ScopeElement> sources = (from.element.kind == 1) ? this._starts.where((ScopeElement s) => (dictionaryGet<String, String>(this._pseudoParent, s.element.id)) == from.element.id).toList() : (((ListMembers.findIndex<ScopeElement>(this._ends, (ScopeElement t4952_e) => t4952_e == from) >= 0) && (dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, dictionaryGet<String, String>(this._pseudoParent, from.element.id), composite, null))) ? (<ScopeElement>[composite[0]!]) : (<ScopeElement>[]));
		List<ScopeElement> through = <ScopeElement>[];
		List<ScopeElement> t4953_l = sources;
		int t4954_n = t4953_l.length;
		for (int t4955_i = 0; t4955_i < t4954_n; t4955_i++) {
			ScopeElement source = t4953_l[t4955_i];
			{
				List<ScopeElement> t4956_l = this.links(source, to);
				int t4957_n = t4956_l.length;
				for (int t4958_i = 0; t4958_i < t4957_n; t4958_i++) {
					ScopeElement link = t4956_l[t4958_i];
					{
						if ((text == null) || AnimationScope.labelled(link, text!)) {
							through.add(link);
						}
					}
				}
			}
		}
		return through;
	}

	String noLink(ScopeElement from, String fromName, String toName) {
		List<String> outgoing = <String>[];
		List<String> incoming = <String>[];
		Set<String> seenOut = <String>{};
		Set<String> seenIn = <String>{};
		List<ScopeElement> t4959_l = this._elements;
		int t4960_n = t4959_l.length;
		for (int t4961_i = 0; t4961_i < t4960_n; t4961_i++) {
			ScopeElement e = t4959_l[t4961_i];
			{
				if ((AnimationScope.isLink(e) && (e.from == from.sourceId)) && seenOut.add(this.display(e.to!))) {
					outgoing.add(this.display(e.to!));
				}
			}
		}
		List<ScopeElement> t4962_l = this._elements;
		int t4963_n = t4962_l.length;
		for (int t4964_i = 0; t4964_i < t4963_n; t4964_i++) {
			ScopeElement e = t4962_l[t4964_i];
			{
				if ((AnimationScope.isLink(e) && (e.to == from.sourceId)) && seenIn.add(this.display(e.from!))) {
					incoming.add(this.display(e.from!));
				}
			}
		}
		String has = ((outgoing.length == 0) && (incoming.length == 0)) ? "${fromName} has no ${this.linkWord}s" : ((incoming.length == 0) ? "${fromName} has ${this.linkWord}s to ${AnimationScope.list(outgoing)}" : ((outgoing.length == 0) ? "${fromName} has ${this.linkWord}s from ${AnimationScope.list(incoming)}" : "${fromName} has ${this.linkWord}s to ${AnimationScope.list(outgoing)}, and from ${AnimationScope.list(incoming)}"));
		return "${fromName} has no ${this.linkWord} to ${toName}. ${has}";
	}

	String nameOf(ScopeElement element) {
		String? id = null;
		if ((id = element.sourceId) != null) {
			return id!;
		}
		if (((element.element.kind == 4) || (element.from == null)) || (element.to == null)) {
			return element.element.id;
		}
		String hop = "${element.from!}-->${element.to!}";
		int parallel = 0;
		List<ScopeElement> t4966_l = this._elements;
		int t4967_n = t4966_l.length;
		for (int t4968_i = 0; t4968_i < t4967_n; t4968_i++) {
			ScopeElement e = t4966_l[t4968_i];
			{
				if ((AnimationScope.isLink(e) && (e.from == element.from!)) && (e.to == element.to!)) {
					parallel++;
				}
			}
		}
		return (((parallel > 1) && (StringTrim.trimString(element.label).length > 0)) && (!element.label.contains(String.fromCharCode(124)))) ? "${hop} |${StringTrim.trimString(element.label)}|" : hop;
	}

	String? numberedStringStringIntStringList(String target, String prefix, int count, String what, List<ScopeElement> elements) {
		if (AnimationScope.number(chars(target), prefix.length, target.length - prefix.length, count) < 0) {
			return "'${target}' names no ${what}: write ${prefix}<n> with n from 1 to ${count}";
		}
		this.addWhere(elements, (ScopeElement e) => e.element.id == target);
		return null;
	}

	static int number(Uint16List text_a, int text_o, int text_n, int count) {
		Int32List n = Int32List(1);
		return (((((text_n > 0) && (text_a[text_o] != 48)) && IntParse.tryParseCharSpanIntOutInt(text_a, text_o, text_n, 0, n)) && (n[0] >= 1)) && (n[0] <= count)) ? n[0] : (-1);
	}

	static String? readText(List<Uint16List?> part__a, Int32List part__o, Int32List part__n, bool atStart) {
		if ((part__n[0] < 2) || (part__a[0]![part__o[0] + (atStart ? 0 : (part__n[0] - 1))] != 124)) {
			return null;
		}
		String text;
		if (atStart) {
			int close = SpanIndexOf.indexOfCharSpanChar(part__a[0]!, part__o[0] + 1, part__n[0] - 1, 124) + 1;
			if (close == 0) {
				return null;
			}
			Uint16List t4969_a = part__a[0]!;
			int t4970_p = CharSpan.trimCharSpan(t4969_a, part__o[0] + 1, close - 1);
			int t4971_o = t4970_p ~/ 67108864;
			int t4972_n = t4970_p % 67108864;
			text = String.fromCharCodes(t4969_a, t4971_o, t4971_o + t4972_n);
			Uint16List t4973_a = part__a[0]!;
			int t4974_p = CharSpan.trimCharSpan(t4973_a, part__o[0] + (close + 1), part__n[0] - (close + 1));
			int t4975_o = t4974_p ~/ 67108864;
			int t4976_n = t4974_p % 67108864;
			int t4977_o = t4975_o;
			int t4978_n = t4976_n;
			part__a[0] = t4973_a;
			part__o[0] = t4977_o;
			part__n[0] = t4978_n;
		} else {
			int open = CharSpan.lastIndexOfCharSpanChar(part__a[0]!, part__o[0], part__n[0] - 1, 124);
			if (open < 0) {
				return null;
			}
			Uint16List t4979_a = part__a[0]!;
			int t4980_p = CharSpan.trimCharSpan(t4979_a, part__o[0] + (open + 1), (part__n[0] - 1) - (open + 1));
			int t4981_o = t4980_p ~/ 67108864;
			int t4982_n = t4980_p % 67108864;
			text = String.fromCharCodes(t4979_a, t4981_o, t4981_o + t4982_n);
			Uint16List t4983_a = part__a[0]!;
			int t4984_p = CharSpan.trimCharSpan(t4983_a, part__o[0], open);
			int t4985_o = t4984_p ~/ 67108864;
			int t4986_n = t4984_p % 67108864;
			int t4987_o = t4985_o;
			int t4988_n = t4986_n;
			part__a[0] = t4983_a;
			part__o[0] = t4987_o;
			part__n[0] = t4988_n;
		}
		return text;
	}

	List<ScopeElement> links(ScopeElement from, ScopeElement to) {
		return this._elements.where((ScopeElement e) => (AnimationScope.isLink(e) && (e.from == from.sourceId)) && (e.to == to.sourceId)).toList();
	}

	String ambiguous(String name, List<ScopeElement> labelled) {
		return this.screen ? "'${name}' is the text of ${AnimationScope.list(labelled.map(this.describe).toList())}: give the one you mean an id, such as button#save, and write the id" : "'${name}' is the label of ${AnimationScope.list(labelled.map(this.nameOf).toList())}: write one of these instead";
	}

	String describe(ScopeElement element) {
		return this.whereOf(element) ?? "'${element.sourceId ?? element.element.id}'";
	}

	String has() {
		if (this.screen) {
			List<String> names = <String>[];
			List<ScopeElement> t4989_l = this._elements;
			int t4990_n = t4989_l.length;
			for (int t4991_i = 0; t4991_i < t4990_n; t4991_i++) {
				ScopeElement element = t4989_l[t4991_i];
				{
					String? exact = null;
					if ((((exact = element.sourceId) != null) && (this._exact != null)) && this._exact!.contains(exact!)) {
						continue;
					}
					String? id = null;
					if ((this.whereOf(element) == null) && ((id = element.sourceId) != null)) {
						names.add(id!);
					} else {
						String? text = null;
						if (((text = StringTrim.trimString(element.label)) != null) && (text!.length > 0)) {
							names.add(text!);
						}
					}
				}
			}
			return (names.length == 0) ? "The ${this.typeName} has no element with an id or a text" : "Its ids and texts are ${AnimationScope.list(names)}";
		}
		List<String> ends = this._elements.where(AnimationScope.isEnd).toList().map((ScopeElement e) => this.display(AnimationScope.key(e))).toList();
		return (ends.length == 0) ? "The ${this.typeName} has no ${this.endWord}s" : "Its ${this.endWord}s are ${AnimationScope.list(ends)}";
	}

	List<String> get names {
		List<String> names = <String>[];
		for (final MapEntry(key: id, value: element) in this._bySourceId.entries) {
			{
				if ((!this.screen) || ((this.whereOf(element) == null) && ((this._exact == null) || (!this._exact!.contains(id))))) {
					names.add(id);
				}
			}
		}
		List<ScopeElement> t4997_l = this._elements;
		int t4998_n = t4997_l.length;
		for (int t4999_i = 0; t4999_i < t4998_n; t4999_i++) {
			ScopeElement element = t4997_l[t4999_i];
			{
				String label = StringTrim.trimString(element.label);
				if (label.length > 0) {
					names.add(label);
				}
			}
		}
		return names;
	}

	static bool hasClass(ScopeElement element, String name) {
		for (int i = 0; i < element.classes.length; i++) {
			if (element.classes[i] == name) {
				return true;
			}
		}
		return false;
	}

	bool hasPrefix(String target) {
		for (final String prefix in this._prefixed.keys) {
			{
				if (target.startsWith(prefix)) {
					return true;
				}
			}
		}
		return false;
	}

	String get endWord {
		return this._endWord ?? ((this._words == null) ? (this.sequence ? "participant" : (this.stateMachine ? "state" : "node")) : this._words!.end);
	}

	static String key(ScopeElement element) {
		return element.sourceId ?? element.element.id;
	}

	static String? numberedRange(String target, String prefix, List<ScopeElement> numbered, List<ScopeElement> elements) {
		String what = StringTrim.trimEndStringChar(prefix, 58);
		int range = target.indexOf("..");
		int t5000_s = ((range < 0) ? target.length : range) - prefix.length;
		Uint16List t5001_a = chars(target);
		int t5002_p = CharSpan.trimCharSpan(t5001_a, prefix.length, t5000_s);
		int t5003_o = t5002_p ~/ 67108864;
		int t5004_n = t5002_p % 67108864;
		int first = AnimationScope.number(t5001_a, t5003_o, t5004_n, numbered.length);
		int last = first;
		if (range >= 0) {
			Uint16List t5005_a = chars(target);
			int t5006_p = CharSpan.trimCharSpan(t5005_a, range + 2, target.length - (range + 2));
			int t5007_o = t5006_p ~/ 67108864;
			int t5008_n = t5006_p % 67108864;
			Uint16List rest_a = t5005_a;
			int rest_o = t5007_o;
			int rest_n = t5008_n;
			last = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(prefix), 0, prefix.length) ? AnimationScope.number(rest_a, rest_o + prefix.length, rest_n - prefix.length, numbered.length) : (-1);
		}
		if ((first < 0) || (last < first)) {
			return (range < 0) ? "'${target}' names no ${what}: write ${prefix}<n> with n from 1 to ${numbered.length}" : "'${target}' names no range of ${what}s: write ${prefix}<first>..${prefix}<last> with the first from 1 to the last and the last up to ${numbered.length}";
		}
		for (int n = first; n <= last; n++) {
			elements.add(numbered[n - 1]);
		}
		return null;
	}

	String get linkWord {
		return (this._words == null) ? (this.sequence ? "message" : (this.stateMachine ? "transition" : "edge")) : this._words!.link;
	}

	static (String, String)? numberRange(String target) {
		String text = StringTrim.trimString(target);
		int range = text.indexOf("..");
		String first = (range < 0) ? text : StringTrim.trimString(text.substring(0, range));
		String last = (range < 0) ? "" : StringTrim.trimString(text.substring(range + 2, text.length));
		return ((((first.length > 0) && AnimationScope.digits(first)) && AnimationScope.digits(last)) && ((range < 0) || (last.length > 0))) ? (first, last) : null;
	}

	static bool digits(String text) {
		String t5009_l = text;
		int t5010_n = t5009_l.length;
		for (int t5011_i = 0; t5011_i < t5010_n; t5011_i++) {
			int c = t5009_l.codeUnitAt(t5011_i);
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool labelled(ScopeElement element, String text) {
		return StringTrim.trimString(element.label) == StringTrim.trimString(text);
	}

	static bool isEnd(ScopeElement element) {
		int t5012_p;
		return (((t5012_p = element.element.kind) == 0) || (t5012_p == 1)) || (t5012_p == 3);
	}

	static bool isLink(ScopeElement element) {
		int t5013_p;
		return ((((t5013_p = element.element.kind) == 2) || (t5013_p == 4)) && (element.from != null)) && (element.to != null);
	}

	static String list(List<String> names) {
		Set<String> seen = <String>{};
		List<String> all = <String>[];
		List<String> t5014_l = names;
		int t5015_n = t5014_l.length;
		for (int t5016_i = 0; t5016_i < t5015_n; t5016_i++) {
			String name = t5014_l[t5016_i];
			{
				if (seen.add(name)) {
					all.add(name);
				}
			}
		}
		List<String> shown = ListMembers.getRange<String>(all, 0, math.min(all.length, 8));
		if (all.length > shown.length) {
			return "${StringJoin.joinStringIEnumerable(", ", shown)} and ${(all.length - shown.length).toString()} more";
		}
		int t5017_s;
		return ((t5017_s = shown.length) == 0) ? "none" : ((t5017_s == 1) ? shown[0] : "${StringJoin.joinStringIEnumerable(", ", ListMembers.getRange<String>(shown, 0, shown.length - 1))} and ${shown[shown.length - 1]}");
	}

	void add(ScopeElement element) {
		this._elements.add(element);
		int t5018_s = element.element.kind;
		if (t5018_s == 4) {
			this._messages++;
		} else if (t5018_s == 6) {
			this._notes++;
		} else if (t5018_s == 7) {
			this._activations++;
		}
		if (element.sourceId != null) {
			dictionaryTryAdd(this._bySourceId, element.sourceId!, element);
		}
	}

	void addWhere(List<ScopeElement> into, bool Function(ScopeElement) match) {
		List<ScopeElement> t5019_l = this._elements;
		int t5020_n = t5019_l.length;
		for (int t5021_i = 0; t5021_i < t5020_n; t5021_i++) {
			ScopeElement element = t5019_l[t5021_i];
			{
				if (match(element)) {
					into.add(element);
				}
			}
		}
	}
}
