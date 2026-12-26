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
	LevelDrill? drill = null;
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
		ScopeWords? t4770_p;
		return (((screen = ((t4770_p = this._words) is ScreenWords) ? (t4770_p as ScreenWords?) : null) != null) && (dictionaryTryGetValue<String, String>(screen!.where, element.element.id, where, null))) ? where[0]! : null;
	}

	String? captionOf(ScopeElement element) {
		List<String?> caption = List<String?>.filled(1, null);
		ScreenWords? screen = null;
		ScopeWords? t4771_p;
		return (((screen = ((t4771_p = this._words) is ScreenWords) ? (t4771_p as ScreenWords?) : null) != null) && (dictionaryTryGetValue<String, String>(screen!.captions, element.element.id, caption, null))) ? caption[0]! : null;
	}

	ScreenState? stateOfFrame(AnimationElement element) {
		List<ScreenState> t4772_l = this.states;
		int t4773_n = t4772_l.length;
		for (int t4774_i = 0; t4774_i < t4773_n; t4774_i++) {
			ScreenState state = t4772_l[t4774_i];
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
			List<ScopeElement> t4775_l = current;
			int t4776_n = t4775_l.length;
			for (int t4777_i = 0; t4777_i < t4776_n; t4777_i++) {
				ScopeElement parent = t4775_l[t4777_i];
				{
					List<List<ScopeBranch>?> branches = List<List<ScopeBranch>?>.filled(1, null);
					if ((((!(parent == node)) && (stop != null)) && stop!.contains(parent.element.id)) || (!(dictionaryTryGetValue<String, List<ScopeBranch>>(this.branches, parent.element.id, branches, null)))) {
						continue;
					}
					List<ScopeBranch> t4778_l = branches[0]!;
					int t4779_n = t4778_l.length;
					for (int t4780_i = 0; t4780_i < t4779_n; t4780_i++) {
						ScopeBranch branch = t4778_l[t4780_i];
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
		List<ScopeElement> t4782_l = layers;
		int t4783_n = t4782_l.length;
		for (int t4784_i = 0; t4784_i < t4783_n; t4784_i++) {
			ScopeElement layer = t4782_l[t4784_i];
			{
				dictionaryTryAdd(byId, layer.element.id, layer);
			}
		}
		this.layers = layers;
		this._layers = byId;
		List<ScreenState> t4785_l = this.states;
		int t4786_n = t4785_l.length;
		for (int t4787_i = 0; t4787_i < t4786_n; t4787_i++) {
			ScreenState state = t4785_l[t4787_i];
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
		List<ScopeElement> t4788_l = this._elements;
		int t4789_n = t4788_l.length;
		for (int t4790_i = 0; t4790_i < t4789_n; t4790_i++) {
			ScopeElement element = t4788_l[t4790_i];
			{
				List<String> t4791_l = element.classes;
				int t4792_n = t4791_l.length;
				for (int t4793_i = 0; t4793_i < t4792_n; t4793_i++) {
					String name = t4791_l[t4793_i];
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
		List<FlowchartNode> t4794_l = document.nodes;
		int t4795_n = t4794_l.length;
		for (int t4796_i = 0; t4796_i < t4795_n; t4796_i++) {
			FlowchartNode node = t4794_l[t4796_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(node.id, 0), node.id, node.label, null, null, node.classes));
			}
		}
		List<FlowchartSubgraph> t4797_l = document.subgraphs;
		int t4798_n = t4797_l.length;
		for (int t4799_i = 0; t4799_i < t4798_n; t4799_i++) {
			FlowchartSubgraph subgraph = t4797_l[t4799_i];
			{
				scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(subgraph.id, 1), subgraph.id, subgraph.title, null, null, subgraph.classes));
			}
		}
		List<FlowchartEdge> t4800_l = document.edges;
		int t4801_n = t4800_l.length;
		for (int t4802_i = 0; t4802_i < t4801_n; t4802_i++) {
			FlowchartEdge edge = t4800_l[t4802_i];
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
		List<ClassDataInterface> t4803_l = data.interfaces;
		int t4804_n = t4803_l.length;
		for (int t4805_i = 0; t4805_i < t4804_n; t4805_i++) {
			ClassDataInterface face = t4803_l[t4805_i];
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
		List<ClassDataRelation> t4806_l = data.relations;
		int t4807_n = t4806_l.length;
		for (int t4808_i = 0; t4808_i < t4807_n; t4808_i++) {
			ClassDataRelation relation = t4806_l[t4808_i];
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
		List<ErDbEntity> t4809_l = db.entities;
		int t4810_n = t4809_l.length;
		for (int t4811_i = 0; t4811_i < t4810_n; t4811_i++) {
			ErDbEntity entity = t4809_l[t4811_i];
			{
				if (!db.isSubgraph(entity.name)) {
					String label = (entity.alias.length > 0) ? entity.alias : entity.name;
					scope.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(entity.id, 0), entity.name, label, null, null, AnimationScope.words(entity.cssClasses).cast<String>()));
				}
			}
		}
		List<ErDbSubgraph> t4812_l = db.subgraphs;
		int t4813_n = t4812_l.length;
		for (int t4814_i = 0; t4814_i < t4813_n; t4814_i++) {
			ErDbSubgraph subgraph = t4812_l[t4814_i];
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
		List<List<RequirementDbNode>?> t4815_a = <List<RequirementDbNode>?>[db.requirements, db.elements];
		int t4816_o = 0;
		int t4817_n = t4815_a.length;
		for (int t4818_i = 0; t4818_i < t4817_n; t4818_i++) {
			List<RequirementDbNode> nodes = t4815_a[t4816_o + t4818_i]!;
			{
				List<RequirementDbNode> t4819_l = nodes;
				int t4820_n = t4819_l.length;
				for (int t4821_i = 0; t4821_i < t4820_n; t4821_i++) {
					RequirementDbNode node = t4819_l[t4821_i];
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
			List<SequenceStatement> t4822_l = statements;
			int t4823_n = t4822_l.length;
			for (int t4824_i = 0; t4824_i < t4823_n; t4824_i++) {
				SequenceStatement statement = t4822_l[t4824_i];
				{
					SequenceParticipant? participant = null;
					SequenceMessage? message = null;
					SequenceNote? note = null;
					SequenceActivation? activation = null;
					SequenceBox? box = null;
					SequenceBlock? block = null;
					SequenceStatement t4825_s = statement;
					if ((participant = t4825_s is SequenceParticipant ? t4825_s as SequenceParticipant : null) != null) {
						participantFn(participant!.id, participant!.description);
					} else if ((message = t4825_s is SequenceMessage ? t4825_s as SequenceMessage : null) != null) {
						participantFn(message!.from, null);
						participantFn(message!.to, null);
						String id = "msg:${(messages.length + 1).toString()}";
						messages.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 4), null, message!.text, message!.from, message!.to, <String>[]));
					} else if ((note = t4825_s is SequenceNote ? t4825_s as SequenceNote : null) != null) {
						participantFn(note!.actor, null);
						if (note!.secondActor != null) {
							participantFn(note!.secondActor!, null);
						}
					} else if ((activation = t4825_s is SequenceActivation ? t4825_s as SequenceActivation : null) != null) {
						participantFn(activation!.id, null);
					} else if ((box = t4825_s is SequenceBox ? t4825_s as SequenceBox : null) != null) {
						walk(box!.statements);
					} else if ((block = t4825_s is SequenceBlock ? t4825_s as SequenceBlock : null) != null) {
						walk(block!.statements);
						List<SequenceBlockSection> t4826_l = block!.sections;
						int t4827_n = t4826_l.length;
						for (int t4828_i = 0; t4828_i < t4827_n; t4828_i++) {
							SequenceBlockSection section = t4826_l[t4828_i];
							{
								walk(section.statements);
							}
						}
					}
				}
			}
		}
		walk(document.statements);
		List<ScopeElement> t4829_l = participants;
		int t4830_n = t4829_l.length;
		for (int t4831_i = 0; t4831_i < t4830_n; t4831_i++) {
			ScopeElement participant = t4829_l[t4831_i];
			{
				scope.add(participant);
			}
		}
		List<ScopeElement> t4832_l = messages;
		int t4833_n = t4832_l.length;
		for (int t4834_i = 0; t4834_i < t4833_n; t4834_i++) {
			ScopeElement message = t4832_l[t4834_i];
			{
				scope.add(message);
			}
		}
		Map<String, String> labels = <String, String>{};
		List<ScopeElement> t4835_l = participants;
		int t4836_n = t4835_l.length;
		for (int t4837_i = 0; t4837_i < t4836_n; t4837_i++) {
			ScopeElement participant = t4835_l[t4837_i];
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
		List<SequenceDbMessage> t4838_l = db.messages;
		int t4839_n = t4838_l.length;
		for (int t4840_i = 0; t4840_i < t4839_n; t4840_i++) {
			SequenceDbMessage message = t4838_l[t4840_i];
			{
				int t4841_s = message.type;
				if (t4841_s == 2) {
					String id = "note:${(++notes).toString()}";
					ScopeElement t4842_new = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 6), null, message.text, null, null, <String>[]);
					t4842_new.with_ = last;
					scope.add(t4842_new);
				} else if (((t4841_s == 17) || (t4841_s == 59)) || (t4841_s == 60)) {
					String? actor = null;
					if (((actor = message.from) != null) && (db.actor(actor!) != null)) {
						open.add((actor!, message.id, last));
					}
				} else if (t4841_s == 18) {
					int index = ListMembers.findLastIndex<(String, int, String?)>(open, ((String, int, String?) a) => a.$1 == message.from);
					index = (index < 0) ? (open.length - 1) : index;
					if (index >= 0) {
						ended.add(open[index]);
						open.removeAt(index);
					}
				} else if (SequenceLayoutStep.isSignal(t4841_s)) {
					last = "msg:${(++signals).toString()}";
				}
			}
		}
		List<(String, int, String?, int)> started = <(String, int, String?, int)>[];
		List<(String, int, String?)> t4844_l = ended;
		int t4845_n = t4844_l.length;
		for (int t4846_i = 0; t4846_i < t4845_n; t4846_i++) {
			(String, int, String?) t4847_e = t4844_l[t4846_i];
			String actor = t4847_e.$1;
			int start = t4847_e.$2;
			String? after = t4847_e.$3;
			{
				started.add((actor!, start, after, started.length));
			}
		}
		started.sort(((String, int, String?, int) a, (String, int, String?, int) b) => (a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$4.compareTo(b.$4));
		int activation = 0;
		List<(String, int, String?, int)> t4848_l = started;
		int t4849_n = t4848_l.length;
		for (int t4850_i = 0; t4850_i < t4849_n; t4850_i++) {
			(String, int, String?, int) t4851_e = t4848_l[t4850_i];
			String actor = t4851_e.$1;
			String? after = t4851_e.$3;
			{
				String id = "activation:${(++activation).toString()}";
				ScopeElement t4852_new = ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 7), null, dictionaryGetValueOrDefault<String, String>(labels, actor!, actor!), null, null, <String>[]);
				t4852_new.with_ = after;
				scope.add(t4852_new);
			}
		}
		return scope;
	}

	static AnimationScope messages(String typeName, List<ScopeElement> elements) {
		AnimationScope scope = AnimationScope(typeName, true);
		scope.sequence = true;
		List<ScopeElement> t4853_l = elements;
		int t4854_n = t4853_l.length;
		for (int t4855_i = 0; t4855_i < t4854_n; t4855_i++) {
			ScopeElement element = t4853_l[t4855_i];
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
		List<(String, ScopeElement)> t4856_l = elements;
		int t4857_n = t4856_l.length;
		for (int t4858_i = 0; t4858_i < t4857_n; t4858_i++) {
			(String, ScopeElement) t4859_e = t4856_l[t4858_i];
			String prefix = t4859_e.$1;
			ScopeElement element = t4859_e.$2;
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
		List<ScopeElement> t4860_l = elements;
		int t4861_n = t4860_l.length;
		for (int t4862_i = 0; t4862_i < t4861_n; t4862_i++) {
			ScopeElement element = t4860_l[t4862_i];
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
		List<ScopeElement> t4863_l = elements;
		int t4864_n = t4863_l.length;
		for (int t4865_i = 0; t4865_i < t4864_n; t4865_i++) {
			ScopeElement element = t4863_l[t4865_i];
			{
				scope.add(element);
			}
		}
		return scope;
	}

	static AnimationScope drilled(String typeName, LevelDrill drill) {
		AnimationScope t4866_new = AnimationScope(typeName, true);
		t4866_new.drill = drill;
		t4866_new._words = ScopeWords("level", "link", "level");
		t4866_new._hint = "name a level with drill: and its trail, such as drill: '/plans > GET', or level: and its trail";
		return t4866_new;
	}

	static AnimationScope screens(String typeName, List<ScreenStateDraft> states, Map<String, List<ScopeBranch>> branches, ScreenWords words) {
		String Hint = "write an element's id, its text or class:<name>";
		AnimationScope all = AnimationScope(typeName, true);
		all._words = words;
		all._hint = "write an element's id, its text or class:<name>";
		all.branches = branches;
		Set<String> exact = <String>{};
		for (int i = 0; i < states.length; i++) {
			List<ScopeElement> t4867_l = states[i].elements;
			int t4868_n = t4867_l.length;
			for (int t4869_i = 0; t4869_i < t4868_n; t4869_i++) {
				ScopeElement element = t4867_l[t4869_i];
				{
					ScopeElement t4870_c;
					if (i == 0) {
						t4870_c = element;
					} else {
						ScopeElement t4871_new = element.copy();
						t4871_new.sourceId = element.element.id;
						t4870_c = t4871_new;
					}
					all.add(t4870_c);
					if (i > 0) {
						exact.add(element.element.id);
					}
				}
			}
		}
		List<ScreenStateDraft> t4872_l = states;
		int t4873_n = t4872_l.length;
		for (int t4874_i = 0; t4874_i < t4873_n; t4874_i++) {
			ScreenStateDraft state = t4872_l[t4874_i];
			{
				all.add(state.frame);
				exact.add(state.frame.element.id);
			}
		}
		List<ScreenState> list = <ScreenState>[];
		List<ScreenStateDraft> t4875_l = states;
		int t4876_n = t4875_l.length;
		for (int t4877_i = 0; t4877_i < t4876_n; t4877_i++) {
			ScreenStateDraft state = t4875_l[t4877_i];
			{
				AnimationScope scope = AnimationScope(typeName, true);
				scope._words = words;
				scope._hint = "write an element's id, its text or class:<name>";
				scope.branches = branches;
				scope._stateName = state.name;
				scope._exact = exact;
				List<ScopeElement> t4878_l = state.elements;
				int t4879_n = t4878_l.length;
				for (int t4880_i = 0; t4880_i < t4879_n; t4880_i++) {
					ScopeElement element = t4878_l[t4880_i];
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
		List<ScreenState> t4881_l = list;
		int t4882_n = t4881_l.length;
		for (int t4883_i = 0; t4883_i < t4882_n; t4883_i++) {
			ScreenState state = t4881_l[t4883_i];
			{
				state.scope.states = list;
			}
		}
		return all;
	}

	List<String> statesDrawing(String name) {
		List<String> drawing = <String>[];
		List<ScreenState> t4884_l = this.states;
		int t4885_n = t4884_l.length;
		for (int t4886_i = 0; t4886_i < t4885_n; t4886_i++) {
			ScreenState state = t4884_l[t4886_i];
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
		List<ScopeElement> t4887_l = elements;
		int t4888_n = t4887_l.length;
		for (int t4889_i = 0; t4889_i < t4888_n; t4889_i++) {
			ScopeElement element = t4887_l[t4889_i];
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
		List<StateDataNode> t4890_l = data.nodes;
		int t4891_n = t4890_l.length;
		for (int t4892_i = 0; t4892_i < t4891_n; t4892_i++) {
			StateDataNode node = t4890_l[t4892_i];
			{
				String? t4893_p;
				if (((t4893_p = node.shape) == "note") || (t4893_p == "noteGroup")) {
					continue;
				}
				String? t4894_p;
				bool pseudo = ((t4894_p = node.shape) == "stateStart") || (t4894_p == "stateEnd");
				List<String> classes = <String>[];
				List<String?> t4895_a = StringSplit.splitStringCharBoolBool(node.cssClasses, 32, true, false);
				int t4896_o = 0;
				int t4897_n = t4895_a.length;
				for (int t4898_i = 0; t4898_i < t4897_n; t4898_i++) {
					String c = t4895_a[t4896_o + t4898_i]!;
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
					String? t4900_p;
					if (((t4900_p = node.shape) == "stateStart") || (t4900_p == "divider")) {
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
		List<StateDataEdge> t4901_l = data.edges;
		int t4902_n = t4901_l.length;
		for (int t4903_i = 0; t4903_i < t4902_n; t4903_i++) {
			StateDataEdge edge = t4901_l[t4903_i];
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
		LevelDrill? drill = null;
		if (((drill = this.drill) != null) && StringTrim.trimString(target).startsWith("level:")) {
			String focus = StringTrim.trimString(target).substring("level:".length);
			List<String?> why = List<String?>.filled(1, null);
			LevelTrail? trail = null;
			if ((trail = drill!.resolve(focus, why)) != null) {
				elements.add(LevelDrill.elementOf(trail!));
				return null;
			}
			return "'${StringTrim.trimString(target)}' names no level of the ${this.typeName}: ${why[0] ?? ""}";
		}
		if (target == "nodes") {
			this.addWhere(elements, (ScopeElement e) {
				int t4906_p;
				return ((t4906_p = e.element.kind) == 0) || (t4906_p == 3);
			});
			return (elements.length > 0) ? null : "the ${this.typeName} has no nodes";
		}
		if (target == "edges") {
			this.addWhere(elements, (ScopeElement e) {
				int t4907_p;
				return ((t4907_p = e.element.kind) == 2) || (t4907_p == 4);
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
			Uint16List t4909_a = chars(target);
			int t4910_p = CharSpan.trimCharSpan(t4909_a, range + 2, target.length - (range + 2));
			int t4911_o = t4910_p ~/ 67108864;
			int t4912_n = t4910_p % 67108864;
			Uint16List rest_a = t4909_a;
			int rest_o = t4911_o;
			int rest_n = t4912_n;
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
		(String, String)? t4914_p = null;
		if (((this._numbered.length > 0) && ((t4914_p = AnimationScope.numberRange(target)) != null)) && (!this._bySourceId.containsKey(StringTrim.trimString(target)))) {
			int first = AnimationScope.number(chars(t4914_p!.$1), 0, t4914_p!.$1.length, this._numbered.length);
			int last = (t4914_p!.$2.length == 0) ? first : AnimationScope.number(chars(t4914_p!.$2), 0, t4914_p!.$2.length, this._numbered.length);
			if ((first < 0) || (last < first)) {
				return (t4914_p!.$2.length == 0) ? "'${StringTrim.trimString(target)}' names no ${this.linkWord}: write a number from 1 to ${this._numbered.length}" : "'${StringTrim.trimString(target)}' names no range of ${this.linkWord}s: write <first>..<last> with the first from 1 to the last and the last up to ${this._numbered.length}";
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
			List<ScopeHop> t4915_l = route[0]!.hops;
			int t4916_n = t4915_l.length;
			for (int t4917_i = 0; t4917_i < t4916_n; t4917_i++) {
				ScopeHop hop = t4915_l[t4917_i];
				{
					List<ScopeElement> t4918_l = hop.links;
					int t4919_n = t4918_l.length;
					for (int t4920_i = 0; t4920_i < t4919_n; t4920_i++) {
						ScopeElement link = t4918_l[t4920_i];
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
		int t4928_p = 0;
		if ((dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, name, element, null)) && ((t4928_p = ListMembers.findIndex<ScopeElement>(this._landing, (ScopeElement t4927_e) => t4927_e == element[0]!)) >= 0)) {
			return t4928_p;
		}
		List<ScopeElement> labelled = this._landing.where((ScopeElement e) => AnimationScope.labelled(e, name)).toList();
		return (labelled.length == 1) ? ListMembers.findIndex<ScopeElement>(this._landing, (ScopeElement t4929_e) => t4929_e == labelled[0]) : (-1);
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
		List<ScopeElement> t4931_l = ends;
		int t4932_n = t4931_l.length;
		for (int t4933_i = 0; t4933_i < t4932_n; t4933_i++) {
			ScopeElement end = t4931_l[t4933_i];
			{
				if (AnimationScope.key(end).length > 0) {
					candidates.add(AnimationScope.key(end));
				}
			}
		}
		List<ScopeElement> t4934_l = ends;
		int t4935_n = t4934_l.length;
		for (int t4936_i = 0; t4936_i < t4935_n; t4936_i++) {
			ScopeElement end = t4934_l[t4936_i];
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
		Uint16List t4937_a = chars(target);
		int t4938_p = CharSpan.trimCharSpan(t4937_a, 0, target.length);
		int t4939_o = t4938_p ~/ 67108864;
		int t4940_n = t4938_p % 67108864;
		Uint16List rest_a = t4937_a;
		int rest_o = t4939_o;
		int rest_n = t4940_n;
		String? text = null;
		if ((rest_n > 1) && (rest_a[rest_o + (rest_n - 1)] == 34)) {
			int open = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o, rest_n - 1, 34);
			if ((open < 0) || CharSpan.containsCharSpanCharSpan(rest_a, rest_o + open, rest_n - open, chars("->"), 0, 2)) {
				return "the text of '${target}' has no opening quote: write it at the route's end, such as A -> B \"GET /orders\"";
			}
			text = String.fromCharCodes(rest_a, rest_o + (open + 1), (rest_o + (open + 1)) + ((rest_n - 1) - (open + 1)));
			int t4941_p = CharSpan.trimEndCharSpan(rest_a, rest_o, open);
			int t4942_o = t4941_p ~/ 67108864;
			int t4943_n = t4941_p % 67108864;
			int t4944_o = t4942_o;
			int t4945_n = t4943_n;
			rest_a = rest_a;
			rest_o = t4944_o;
			rest_n = t4945_n;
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
			Uint16List t4946_a = chars(parts[i]);
			int t4947_p = CharSpan.trimCharSpan(t4946_a, 0, parts[i].length);
			int t4948_o = t4947_p ~/ 67108864;
			int t4949_n = t4947_p % 67108864;
			int t4950_o = t4948_o;
			int t4951_n = t4949_n;
			part__a[0] = t4946_a;
			part__o[0] = t4950_o;
			part__n[0] = t4951_n;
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
		Uint16List t4956_a = chars(next ?? "");
		int t4957_p = CharSpan.trimCharSpan(t4956_a, 0, (next ?? "").length);
		int t4958_o = t4957_p ~/ 67108864;
		int t4959_n = t4957_p % 67108864;
		int t4960_o = t4958_o;
		int t4961_n = t4959_n;
		part__a[0] = t4956_a;
		part__o[0] = t4960_o;
		part__n[0] = t4961_n;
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
			List<List<ScopeElement>?> t4964_a = <List<ScopeElement>?>[forward, back];
			int t4965_o = 0;
			int t4966_n = t4964_a.length;
			for (int t4967_i = 0; t4967_i < t4966_n; t4967_i++) {
				List<ScopeElement> links = t4964_a[t4965_o + t4967_i]!;
				{
					List<ScopeElement> t4968_l = links;
					int t4969_n = t4968_l.length;
					for (int t4970_i = 0; t4970_i < t4969_n; t4970_i++) {
						ScopeElement link = t4968_l[t4970_i];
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
		List<ScopeElement> sources = (from.element.kind == 1) ? this._starts.where((ScopeElement s) => (dictionaryGet<String, String>(this._pseudoParent, s.element.id)) == from.element.id).toList() : (((ListMembers.findIndex<ScopeElement>(this._ends, (ScopeElement t4971_e) => t4971_e == from) >= 0) && (dictionaryTryGetValue<String, ScopeElement>(this._bySourceId, dictionaryGet<String, String>(this._pseudoParent, from.element.id), composite, null))) ? (<ScopeElement>[composite[0]!]) : (<ScopeElement>[]));
		List<ScopeElement> through = <ScopeElement>[];
		List<ScopeElement> t4972_l = sources;
		int t4973_n = t4972_l.length;
		for (int t4974_i = 0; t4974_i < t4973_n; t4974_i++) {
			ScopeElement source = t4972_l[t4974_i];
			{
				List<ScopeElement> t4975_l = this.links(source, to);
				int t4976_n = t4975_l.length;
				for (int t4977_i = 0; t4977_i < t4976_n; t4977_i++) {
					ScopeElement link = t4975_l[t4977_i];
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
		List<ScopeElement> t4978_l = this._elements;
		int t4979_n = t4978_l.length;
		for (int t4980_i = 0; t4980_i < t4979_n; t4980_i++) {
			ScopeElement e = t4978_l[t4980_i];
			{
				if ((AnimationScope.isLink(e) && (e.from == from.sourceId)) && seenOut.add(this.display(e.to!))) {
					outgoing.add(this.display(e.to!));
				}
			}
		}
		List<ScopeElement> t4981_l = this._elements;
		int t4982_n = t4981_l.length;
		for (int t4983_i = 0; t4983_i < t4982_n; t4983_i++) {
			ScopeElement e = t4981_l[t4983_i];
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
		List<ScopeElement> t4985_l = this._elements;
		int t4986_n = t4985_l.length;
		for (int t4987_i = 0; t4987_i < t4986_n; t4987_i++) {
			ScopeElement e = t4985_l[t4987_i];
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
			Uint16List t4988_a = part__a[0]!;
			int t4989_p = CharSpan.trimCharSpan(t4988_a, part__o[0] + 1, close - 1);
			int t4990_o = t4989_p ~/ 67108864;
			int t4991_n = t4989_p % 67108864;
			text = String.fromCharCodes(t4988_a, t4990_o, t4990_o + t4991_n);
			Uint16List t4992_a = part__a[0]!;
			int t4993_p = CharSpan.trimCharSpan(t4992_a, part__o[0] + (close + 1), part__n[0] - (close + 1));
			int t4994_o = t4993_p ~/ 67108864;
			int t4995_n = t4993_p % 67108864;
			int t4996_o = t4994_o;
			int t4997_n = t4995_n;
			part__a[0] = t4992_a;
			part__o[0] = t4996_o;
			part__n[0] = t4997_n;
		} else {
			int open = CharSpan.lastIndexOfCharSpanChar(part__a[0]!, part__o[0], part__n[0] - 1, 124);
			if (open < 0) {
				return null;
			}
			Uint16List t4998_a = part__a[0]!;
			int t4999_p = CharSpan.trimCharSpan(t4998_a, part__o[0] + (open + 1), (part__n[0] - 1) - (open + 1));
			int t5000_o = t4999_p ~/ 67108864;
			int t5001_n = t4999_p % 67108864;
			text = String.fromCharCodes(t4998_a, t5000_o, t5000_o + t5001_n);
			Uint16List t5002_a = part__a[0]!;
			int t5003_p = CharSpan.trimCharSpan(t5002_a, part__o[0], open);
			int t5004_o = t5003_p ~/ 67108864;
			int t5005_n = t5003_p % 67108864;
			int t5006_o = t5004_o;
			int t5007_n = t5005_n;
			part__a[0] = t5002_a;
			part__o[0] = t5006_o;
			part__n[0] = t5007_n;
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
			List<ScopeElement> t5008_l = this._elements;
			int t5009_n = t5008_l.length;
			for (int t5010_i = 0; t5010_i < t5009_n; t5010_i++) {
				ScopeElement element = t5008_l[t5010_i];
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
		List<ScopeElement> t5016_l = this._elements;
		int t5017_n = t5016_l.length;
		for (int t5018_i = 0; t5018_i < t5017_n; t5018_i++) {
			ScopeElement element = t5016_l[t5018_i];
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
		int t5019_s = ((range < 0) ? target.length : range) - prefix.length;
		Uint16List t5020_a = chars(target);
		int t5021_p = CharSpan.trimCharSpan(t5020_a, prefix.length, t5019_s);
		int t5022_o = t5021_p ~/ 67108864;
		int t5023_n = t5021_p % 67108864;
		int first = AnimationScope.number(t5020_a, t5022_o, t5023_n, numbered.length);
		int last = first;
		if (range >= 0) {
			Uint16List t5024_a = chars(target);
			int t5025_p = CharSpan.trimCharSpan(t5024_a, range + 2, target.length - (range + 2));
			int t5026_o = t5025_p ~/ 67108864;
			int t5027_n = t5025_p % 67108864;
			Uint16List rest_a = t5024_a;
			int rest_o = t5026_o;
			int rest_n = t5027_n;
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
		String t5028_l = text;
		int t5029_n = t5028_l.length;
		for (int t5030_i = 0; t5030_i < t5029_n; t5030_i++) {
			int c = t5028_l.codeUnitAt(t5030_i);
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
		int t5031_p;
		return (((t5031_p = element.element.kind) == 0) || (t5031_p == 1)) || (t5031_p == 3);
	}

	static bool isLink(ScopeElement element) {
		int t5032_p;
		return ((((t5032_p = element.element.kind) == 2) || (t5032_p == 4)) && (element.from != null)) && (element.to != null);
	}

	static String list(List<String> names) {
		Set<String> seen = <String>{};
		List<String> all = <String>[];
		List<String> t5033_l = names;
		int t5034_n = t5033_l.length;
		for (int t5035_i = 0; t5035_i < t5034_n; t5035_i++) {
			String name = t5033_l[t5035_i];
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
		int t5036_s;
		return ((t5036_s = shown.length) == 0) ? "none" : ((t5036_s == 1) ? shown[0] : "${StringJoin.joinStringIEnumerable(", ", ListMembers.getRange<String>(shown, 0, shown.length - 1))} and ${shown[shown.length - 1]}");
	}

	void add(ScopeElement element) {
		this._elements.add(element);
		int t5037_s = element.element.kind;
		if (t5037_s == 4) {
			this._messages++;
		} else if (t5037_s == 6) {
			this._notes++;
		} else if (t5037_s == 7) {
			this._activations++;
		}
		if (element.sourceId != null) {
			dictionaryTryAdd(this._bySourceId, element.sourceId!, element);
		}
	}

	void addWhere(List<ScopeElement> into, bool Function(ScopeElement) match) {
		List<ScopeElement> t5038_l = this._elements;
		int t5039_n = t5038_l.length;
		for (int t5040_i = 0; t5040_i < t5039_n; t5040_i++) {
			ScopeElement element = t5038_l[t5040_i];
			{
				if (match(element)) {
					into.add(element);
				}
			}
		}
	}
}
