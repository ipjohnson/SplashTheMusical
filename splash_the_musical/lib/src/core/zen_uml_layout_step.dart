// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLayoutStep {
	static const String Starter = "_STARTER_";
	static const String FontFamily = "Helvetica, Verdana, serif";
	static const double FragmentPaddingX = 10.0;
	static const double FragmentMinWidth = 100.0;
	static const double Margin = 20.0;
	static const double ArrowHeadWidth = 10.0;
	static const double OccurrenceWidth = 15.0;
	static const double OccurrenceBarSideWidth = 7.0;
	static const double MinParticipantWidth = 80.0;
	static const double ParticipantIconWidth = 40.0;
	static const double LifelineWidth = 1.0;
	static const double OccurrenceEmptyHeight = 24.0;
	static const double StatementMarginY = 16.0;
	static const double FragmentHeaderHeight = 25.0;
	static const double FragmentPaddingBottom = 10.0;
	static const double ParticipantTopSpace = 28.0;
	static const double ParticipantBoxPadding = 16.0;
	static const double ParticipantIconRowWidth = 28.0;
	static const double ParticipantEmojiWidth = 20.0;
	static const double ParticipantVisualHeight = 40.0;
	static const double ParticipantMaxWidth = 250.0;
	static const double ReturnVisualHeight = 16.0;
	static const double CommentFontAscent = 15.0;
	static const double FrameHeaderHeight = 28.0;
	static const double ContentPaddingTop = 6.0;
	static const double FramePadding = 10.0;
	late final ZenUmlDocument _document;
	late final ZenUmlData _data;
	late final ITextMeasurer _measurer;
	Checkpoint _checkpoint = Checkpoint();
	String? _starter = null;
	final Map<ZenUmlStatement, ZenUmlDataStatement> _drawn = <ZenUmlStatement, ZenUmlDataStatement>{};
	final Map<ZenUmlStatement, (double, double)> _coordinates = <ZenUmlStatement, (double, double)>{};
	final Map<String, double> _creationTops = <String, double>{};
	late final List<ZenUmlDataParticipant> _ordered;
	final Map<String, int> _index = <String, int>{};
	final Map<String, double> _widths = <String, double>{};
	final List<ZenUmlLayoutStepOwnableMessage> _messages = <ZenUmlLayoutStepOwnableMessage>[];
	final List<CssRule> _elementRules = <CssRule>[];
	Float64List _positions = Float64List.fromList([]);

	ZenUmlLayoutStep(ZenUmlDocument document, ITextMeasurer measurer, Checkpoint checkpoint) {
		this._document = document;
		this._measurer = measurer;
		this._checkpoint = checkpoint;
		this._data = ZenUmlData.from(document);
		this._starter = this._data.starter;
		this._ordered = this._data.participants;
		for (int i = 0; i < this._ordered.length; i++) {
			dictionaryTryAdd(this._index, this._ordered[i].name, i);
		}
		List<ZenUmlDataStatement> t18226_l = this._data.statements;
		int t18227_n = t18226_l.length;
		for (int t18228_i = 0; t18228_i < t18227_n; t18228_i++) {
			ZenUmlDataStatement statement = t18226_l[t18228_i];
			{
				checkpoint.check(0, 0);
				dictionaryTryAdd(this._drawn, statement.statement, statement);
			}
		}
	}

	static ZenUmlLayout run(ZenUmlDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return (ZenUmlLayoutStep(document, context.textMeasurer, context.checkpoint)).layout(context.config);
	}

	ZenUmlLayoutStepScope get root {
		return ZenUmlLayoutStepScope.ofStringStringBool(null, this._starter, false);
	}

	static String? origin(ZenUmlLayoutStepScope scope, String? starter) {
		return scope.owner ?? starter;
	}

	String? originOf(ZenUmlLayoutStepScope scope) {
		return ZenUmlLayoutStep.origin(scope, this._starter);
	}

	ZenUmlLayout layout(MermaidConfig config) {
		this.collectMessagesListZenUmlLayoutStepScopeList(this._document.statements, this.root, this._messages);
		this.solvePositions();
		String origin = (this._messages.length == 0) ? "_STARTER_" : (this._messages[0].from ?? "_STARTER_");
		double totalHeight = this.layoutBlock(this._document.statements, origin, 56.0, this.root, null);
		List<ZenUmlLayoutStepStatementInfo> infos = <ZenUmlLayoutStepStatementInfo>[];
		this.walkBlock(this._document.statements, "_STARTER_", <String, int>{}, "", 0, null, 0, this.root, infos);
		(double, double) t18229_t = ZenUmlLayoutStep.border(this.firstFrame(this._document.statements, this.root));
		double frameBorder_1 = t18229_t.$1;
		double frameBorder_2 = t18229_t.$2;
		List<ZenUmlParticipantGeometry> participants = this.buildParticipants();
		ZenUmlLayoutStepBuilt built = this.buildMessages(infos, participants);
		double maxOccurrenceBottom = 0.0;
		double maxOtherY = 0.0;
		List<ZenUmlOccurrenceGeometry> t18230_l = built.occurrences;
		int t18231_n = t18230_l.length;
		for (int t18232_i = 0; t18232_i < t18231_n; t18232_i++) {
			ZenUmlOccurrenceGeometry o = t18230_l[t18232_i];
			{
				maxOccurrenceBottom = math.max(maxOccurrenceBottom, o.y + o.height);
			}
		}
		List<ZenUmlMessageGeometry> t18233_l = built.messages;
		int t18234_n = t18233_l.length;
		for (int t18235_i = 0; t18235_i < t18234_n; t18235_i++) {
			ZenUmlMessageGeometry m = t18233_l[t18235_i];
			{
				maxOtherY = math.max(maxOtherY, m.y);
			}
		}
		List<ZenUmlSelfCallGeometry> t18236_l = built.selfCalls;
		int t18237_n = t18236_l.length;
		for (int t18238_i = 0; t18238_i < t18237_n; t18238_i++) {
			ZenUmlSelfCallGeometry s = t18236_l[t18238_i];
			{
				maxOtherY = math.max(maxOtherY, s.y + s.height);
			}
		}
		List<ZenUmlCreationGeometry> t18239_l = built.creations;
		int t18240_n = t18239_l.length;
		for (int t18241_i = 0; t18241_i < t18240_n; t18241_i++) {
			ZenUmlCreationGeometry c = t18239_l[t18241_i];
			{
				maxOtherY = math.max(maxOtherY, c.message.y + 40.0);
			}
		}
		List<ZenUmlFragmentGeometry> t18242_l = built.fragments;
		int t18243_n = t18242_l.length;
		for (int t18244_i = 0; t18244_i < t18243_n; t18244_i++) {
			ZenUmlFragmentGeometry f = t18242_l[t18244_i];
			{
				maxOtherY = math.max(maxOtherY, f.y + f.height);
			}
		}
		List<ZenUmlDividerGeometry> t18245_l = built.dividers;
		int t18246_n = t18245_l.length;
		for (int t18247_i = 0; t18247_i < t18246_n; t18247_i++) {
			ZenUmlDividerGeometry d = t18245_l[t18247_i];
			{
				maxOtherY = math.max(maxOtherY, d.y);
			}
		}
		double diagramHeight = math.max(math.max(totalHeight + 28.0, maxOccurrenceBottom + 13.0), math.max(maxOtherY + 13.0, built.maxReturnBottom));
		double lifelineBottom = (diagramHeight + 40.0) - 28.0;
		List<ZenUmlLifelineGeometry> lifelines = <ZenUmlLifelineGeometry>[];
		List<ZenUmlParticipantGeometry> t18248_l = participants;
		int t18249_n = t18248_l.length;
		for (int t18250_i = 0; t18250_i < t18249_n; t18250_i++) {
			ZenUmlParticipantGeometry p = t18248_l[t18250_i];
			{
				lifelines.add(ZenUmlLifelineGeometry(p.name, p.x, p.y + p.height, lifelineBottom));
			}
		}
		String leftParticipant = (this._ordered.length > 0) ? this._ordered[0].name : "";
		String rightParticipant = (this._ordered.length > 0) ? this._ordered[this._ordered.length - 1].name : "";
		double participantWidth = (this.distance(leftParticipant, rightParticipant) + this.half(leftParticipant)) + this.half(rightParticipant);
		double diagramWidth = math.max(participantWidth, 100.0) + this.selfMessageExtra(this._messages, rightParticipant);
		double LabelPad = 10.0;
		List<ZenUmlMessageGeometry> t18251_l = built.messages;
		int t18252_n = t18251_l.length;
		for (int t18253_i = 0; t18253_i < t18252_n; t18253_i++) {
			ZenUmlMessageGeometry m = t18251_l[t18253_i];
			{
				diagramWidth = math.max(diagramWidth, (((m.fromX + m.toX) / 2.0) + (this.canvasWidth(m.label) / 2.0)) + 10.0);
			}
		}
		List<ZenUmlReturnGeometry> t18254_l = built.returns;
		int t18255_n = t18254_l.length;
		for (int t18256_i = 0; t18256_i < t18255_n; t18256_i++) {
			ZenUmlReturnGeometry r = t18254_l[t18256_i];
			{
				diagramWidth = math.max(diagramWidth, (((r.fromX + r.toX) / 2.0) + (this.canvasWidth(r.label) / 2.0)) + 10.0);
			}
		}
		List<ZenUmlCreationGeometry> t18257_l = built.creations;
		int t18258_n = t18257_l.length;
		for (int t18259_i = 0; t18259_i < t18258_n; t18259_i++) {
			ZenUmlCreationGeometry c = t18257_l[t18259_i];
			{
				diagramWidth = math.max(diagramWidth, (((c.message.fromX + c.message.toX) / 2.0) + (this.canvasWidth(c.message.label) / 2.0)) + 10.0);
			}
		}
		List<ZenUmlFragmentGeometry> t18260_l = built.fragments;
		int t18261_n = t18260_l.length;
		for (int t18262_i = 0; t18262_i < t18261_n; t18262_i++) {
			ZenUmlFragmentGeometry f = t18260_l[t18262_i];
			{
				f.x -= frameBorder_1;
			}
		}
		List<ZenUmlCommentGeometry> t18263_l = built.comments;
		int t18264_n = t18263_l.length;
		for (int t18265_i = 0; t18265_i < t18264_n; t18265_i++) {
			ZenUmlCommentGeometry c = t18263_l[t18265_i];
			{
				if (c.fragmentComment) {
					c.x -= frameBorder_1;
				}
			}
		}
		Map<ZenUmlFragmentGeometry, int> nestDepths = <ZenUmlFragmentGeometry, int>{};
		List<ZenUmlFragmentGeometry> t18266_l = built.fragments;
		int t18267_n = t18266_l.length;
		for (int t18268_i = 0; t18268_i < t18267_n; t18268_i++) {
			ZenUmlFragmentGeometry inner = t18266_l[t18268_i];
			{
				int depth = 0;
				List<ZenUmlFragmentGeometry> t18269_l = built.fragments;
				int t18270_n = t18269_l.length;
				for (int t18271_i = 0; t18271_i < t18270_n; t18271_i++) {
					ZenUmlFragmentGeometry outer = t18269_l[t18271_i];
					{
						if (((((!(identical(outer, inner))) && (outer.x <= inner.x)) && (outer.y <= inner.y)) && ((outer.x + outer.width) >= (inner.x + inner.width))) && ((outer.y + outer.height) >= (inner.y + inner.height))) {
							depth++;
						}
					}
				}
				nestDepths[inner] = depth;
				inner.x += (depth.toDouble()) * 10.0;
			}
		}
		double contentRightEdge = diagramWidth + frameBorder_2;
		List<ZenUmlFragmentGeometry> t18272_l = built.fragments;
		int t18273_n = t18272_l.length;
		for (int t18274_i = 0; t18274_i < t18273_n; t18274_i++) {
			ZenUmlFragmentGeometry f = t18272_l[t18274_i];
			{
				double targetRight = contentRightEdge - (((dictionaryGet<ZenUmlFragmentGeometry, int>(nestDepths, f)).toDouble()) * 10.0);
				double currentRight = f.x + f.width;
				if ((currentRight >= (targetRight - 20.0)) && (currentRight < targetRight)) {
					f.width = targetRight - f.x;
				}
			}
		}
		List<ZenUmlGroupGeometry> groups = ZenUmlLayoutStep.buildGroups(participants, diagramHeight);
		double contentX = 11.0 + frameBorder_1;
		double viewWidth = (((diagramWidth + contentX) + 10.0) + frameBorder_2) + 1.0;
		double viewHeight = ((diagramHeight + 20.0) + 28.0) - 1.0;
		double contentY = 34.0;
		String? title = this._data.title;
		bool useMaxWidth = config.sequence.useMaxWidth ?? true;
		ZenUmlLayout layout = ZenUmlLayout(viewWidth, useMaxWidth ? null : viewHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, viewWidth, viewHeight), this._elementRules);
		layout.contentX = contentX;
		layout.contentY = contentY;
		layout.title = title;
		layout.participants = participants;
		layout.lifelines = lifelines;
		layout.messages = built.messages;
		layout.selfCalls = built.selfCalls;
		layout.occurrences = built.occurrences;
		layout.creations = built.creations;
		layout.returns = built.returns;
		layout.fragments = built.fragments;
		layout.dividers = built.dividers;
		layout.comments = built.comments;
		layout.groups = groups;
		layout.sent = ZenUmlLayoutStep.order(infos);
		listAddRange(layout.boxes, ZenUmlBoxes.of(layout, this._measurer));
		return layout;
	}

	static List<ZenUmlSent> sent(ZenUmlDocument document, Checkpoint checkpoint) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		ZenUmlLayoutStep step = ZenUmlLayoutStep(document, FontTableTextMeasurer(), checkpoint);
		List<ZenUmlLayoutStepStatementInfo> infos = <ZenUmlLayoutStepStatementInfo>[];
		step.walkBlock(document.statements, "_STARTER_", <String, int>{}, "", 0, null, 0, step.root, infos);
		return ZenUmlLayoutStep.order(infos);
	}

	static List<ZenUmlSent> order(List<ZenUmlLayoutStepStatementInfo> statements) {
		Map<String, int> children = <String, int>{};
		List<ZenUmlLayoutStepStatementInfo> t18275_l = statements;
		int t18276_n = t18275_l.length;
		for (int t18277_i = 0; t18277_i < t18276_n; t18277_i++) {
			ZenUmlLayoutStepStatementInfo s = t18275_l[t18277_i];
			{
				int lastDot = s.number.lastIndexOf(String.fromCharCode(46));
				String parent = (lastDot >= 0) ? s.number.substring(0, lastDot) : "";
				int ordinal = IntParse.parseCharSpanInt(chars(s.number), lastDot + 1, s.number.length - (lastDot + 1), 7);
				children[parent] = math.max(dictionaryGetValueOrDefault<String, int>(children, parent, 0), ordinal);
			}
		}
		List<ZenUmlSent> sent = <ZenUmlSent>[];
		Stack<(String, ZenUmlSent)> waiting = Stack<(String, ZenUmlSent)>();
		List<ZenUmlLayoutStepStatementInfo> t18278_l = statements;
		int t18279_n = t18278_l.length;
		for (int t18280_i = 0; t18280_i < t18279_n; t18280_i++) {
			ZenUmlLayoutStepStatementInfo info = t18278_l[t18280_i];
			{
				int t18281_p;
				if (!(((((t18281_p = info.kind) == 0) || (t18281_p == 1)) || (t18281_p == 2)) || (t18281_p == 3))) {
					continue;
				}
				while ((waiting.count > 0) && (!info.number.startsWith("${waiting.peek().$1}."))) {
					sent.add(waiting.pop().$2);
				}
				int t18282_p;
				bool occurs = ((t18282_p = info.kind) == 0) || (t18282_p == 2);
				sent.add(ZenUmlSent(info.number, info.from, info.to, info.drawn.label, occurs));
				String? assignee = null;
				if ((occurs && ((assignee = info.drawn.assignmentReturn) != null)) && ((info.kind == 2) || (!info.isSelf))) {
					String number = "${info.number}.${((dictionaryGetValueOrDefault<String, int>(children, info.number, 0)) + 1).toString()}";
					waiting.push((info.number, ZenUmlSent(number, info.to, info.from, assignee!, false)));
				}
			}
		}
		while (waiting.count > 0) {
			sent.add(waiting.pop().$2);
		}
		return sent;
	}

	double canvasWidth(String text) {
		int t18287_p = ZenUmlText.trim(chars(text), 0, text.length);
		Uint16List t18284_a = chars(text);
		int t18285_o = t18287_p ~/ 67108864;
		int t18286_n = t18287_p % 67108864;
		return ZenUmlLayoutStep.jsRound(this._measurer.measure(t18284_a, t18285_o, t18286_n, FontSpec.ofStringDoubleIntFontStyle("Helvetica, Verdana, serif", 16.0, 400, 0)).width);
	}

	double fontWidth(String text, double size) {
		int measured_p = ZenUmlText.trim(chars(text), 0, text.length);
		Uint16List measured_a = chars(text);
		int measured_o = measured_p ~/ 67108864;
		int measured_n = measured_p % 67108864;
		return (measured_n == 0) ? 0.0 : this._measurer.measure(measured_a, measured_o, measured_n, FontSpec.ofStringDoubleIntFontStyle("Helvetica, Verdana, serif", size, 400, 0)).width;
	}

	static double jsRound(double value) {
		return (value + 0.5).floorToDouble();
	}

	ZenUmlDataParticipant? participant(String? name) {
		Int32List i = Int32List(1);
		return ((name != null) && (dictionaryTryGetValue<String, int>(this._index, name!, i, 0))) ? this._ordered[i[0]] : null;
	}

	double participantWidth(ZenUmlDataParticipant participant) {
		Float64List cached = Float64List(1);
		if (dictionaryTryGetValue<String, double>(this._widths, participant.name, cached, 0.0)) {
			return cached[0];
		}
		double iconWidth = (participant.type != null) ? 40.0 : 0.0;
		int emojiWidth = ((participant.emoji ?? "").isEmpty) ? 0 : 24;
		double labelWidth = this.canvasWidth(participant.displayName);
		double width = math.max((labelWidth + iconWidth) + (emojiWidth.toDouble()), 80.0) + 20.0;
		this._widths[participant.name] = width;
		return width;
	}

	double half(String? name) {
		ZenUmlDataParticipant? p = null;
		return ((p = this.participant(name)) != null) ? (this.participantWidth(p!) / 2.0) : 0.0;
	}

	double position(String? name) {
		Int32List i = Int32List(1);
		if (((name ?? "").isEmpty) || (!(dictionaryTryGetValue<String, int>(this._index, name!, i, 0)))) {
			return 0.0;
		}
		return this.half(this._ordered[0].name) + this._positions[i[0]];
	}

	double distance(String left, String right) {
		return this.position(right) - this.position(left);
	}

	double coordinatesWidth() {
		return (this._ordered.length == 0) ? 200.0 : math.max(this.position(this._ordered[this._ordered.length - 1].name) + this.half(this._ordered[this._ordered.length - 1].name), 200.0);
	}

	double messageWidth(ZenUmlLayoutStepOwnableMessage message) {
		double width = this.canvasWidth(message.signature);
		return message.creation ? (width + this.half(message.to)) : width;
	}

	void solvePositions() {
		int n = this._ordered.length;
		DoubleMatrix matrix = DoubleMatrix(n, n);
		for (int j = 1; j < n; j++) {
			matrix.setItem(j - 1, j, this.half(this._ordered[j - 1].name) + this.half(this._ordered[j].name));
		}
		List<ZenUmlLayoutStepOwnableMessage> t18289_l = this._messages;
		int t18290_n = t18289_l.length;
		for (int t18291_i = 0; t18291_i < t18290_n; t18291_i++) {
			ZenUmlLayoutStepOwnableMessage message = t18289_l[t18291_i];
			{
				this._checkpoint.check(0, 0);
				String from = message.from ?? "_STARTER_";
				Int32List indexFrom = Int32List(1);
				Int32List indexTo = Int32List(1);
				if (((message.to == null) || (!(dictionaryTryGetValue<String, int>(this._index, from, indexFrom, 0)))) || (!(dictionaryTryGetValue<String, int>(this._index, message.to!, indexTo, 0)))) {
					continue;
				}
				int left = math.min(indexFrom[0], indexTo[0]);
				int right = math.max(indexFrom[0], indexTo[0]);
				matrix.setItem(left, right, math.max((this.messageWidth(message) + 10.0) + 15.0, matrix.getItem(left, right)));
			}
		}
		this._positions = ZenUmlLayoutStep.findOptimal(matrix, n);
	}

	static Float64List findOptimal(DoubleMatrix matrix, int n) {
		double epsilon = math.sqrt(2.220446049250313E-16);
		List<List<(int, double)>?> edges = List<List<(int, double)>?>.filled(n, null);
		for (int j = 0; j < n; j++) {
			edges[j] = <(int, double)>[];
			for (int i = 0; i < j; i++) {
				if (matrix.getItem(i, j) > 0.0) {
					edges[j]!.add((i, matrix.getItem(i, j)));
				}
			}
		}
		Float64List gapPosition = Float64List(math.max(n - 1, 0));
		Float64List gapVelocity = Float64List(math.max(n - 1, 0));
		gapVelocity.fillRange(0, gapVelocity.length, 1.0);
		Int32List argument = Int32List(n);
		Float64List position = Float64List(n);
		Float64List velocity = Float64List(n);
		for (int iteration = 0; ; iteration++) {
			double delta = double.infinity;
			bool lessThanFn(double xp, double xv, double yp, double yv) {
				double d = xp - yp;
				bool lessThan = (d < (-epsilon)) || ((d.abs() <= epsilon) && (xv < yv));
				if (lessThan) {
					double t18292_d = yp;
					double t18293_d = yv;
					double t18294_d = xp;
					double t18295_d = xv;
					xp = t18292_d;
					xv = t18293_d;
					yp = t18294_d;
					yv = t18295_d;
				}
				if (xv < yv) {
					delta = math.min(delta, (xp - yp) / (yv - xv));
				}
				return lessThan;
			}
			double maxP = 0.0;
			double maxV = 0.0;
			for (int j = 0; j < n; j++) {
				int arg = -1;
				if (j > 0) {
					maxP += gapPosition[j - 1];
					maxV += gapVelocity[j - 1];
				}
				List<(int, double)> t18296_l = edges[j]!;
				int t18297_n = t18296_l.length;
				for (int t18298_i = 0; t18298_i < t18297_n; t18298_i++) {
					(int, double) t18299_e = t18296_l[t18298_i];
					int from = t18299_e.$1;
					double length = t18299_e.$2;
					{
						double xp = position[from] + length;
						double xv = velocity[from];
						if (lessThanFn(maxP, maxV, xp, xv)) {
							arg = from;
							maxP = xp;
							maxV = xv;
						}
					}
				}
				argument[j] = arg;
				position[j] = maxP;
				velocity[j] = maxV;
			}
			if ((delta == double.infinity) || (iteration > (((4 * n) * n) + 100))) {
				return position;
			}
			if (velocity[n - 1] > 0.0) {
				int k = n - 1;
				while (k > 0) {
					if (argument[k] >= 0) {
						k = argument[k];
					} else {
						k--;
						gapVelocity[k] = 0.0;
					}
				}
			} else {
				for (int i = 0; i < gapPosition.length; i++) {
					gapPosition[i] += gapVelocity[i] * delta;
				}
			}
		}
	}

	double selfMessageExtra(List<ZenUmlLayoutStepOwnableMessage> messages, String rightParticipant) {
		double extra = 0.0;
		List<ZenUmlLayoutStepOwnableMessage> t18300_l = messages;
		int t18301_n = t18300_l.length;
		for (int t18302_i = 0; t18302_i < t18301_n; t18302_i++) {
			ZenUmlLayoutStepOwnableMessage m = t18300_l[t18302_i];
			{
				this._checkpoint.check(0, 0);
				if (m.from == m.to) {
					extra = math.max(extra, (this.messageWidth(m) - this.distance(m.from ?? "_STARTER_", rightParticipant)) - this.half(rightParticipant));
				}
			}
		}
		return extra;
	}

	static List<List<ZenUmlStatement>?> blocks(ZenUmlStatement statement) {
		List<List<ZenUmlStatement>?> blocks = <List<ZenUmlStatement>?>[];
		ZenUmlMessage? m = null;
		ZenUmlCreation? c = null;
		ZenUmlAlt? alt = null;
		ZenUmlTry? tcf = null;
		ZenUmlFragment? f = null;
		ZenUmlStatement t18303_s = statement;
		if ((m = t18303_s is ZenUmlMessage ? t18303_s as ZenUmlMessage : null) != null) {
			blocks.add(m!.statements);
		} else if ((c = t18303_s is ZenUmlCreation ? t18303_s as ZenUmlCreation : null) != null) {
			blocks.add(c!.statements);
		} else if ((alt = t18303_s is ZenUmlAlt ? t18303_s as ZenUmlAlt : null) != null) {
			blocks.add(alt!.statements);
			List<ZenUmlBranch> t18304_l = alt!.elseIfs;
			int t18305_n = t18304_l.length;
			for (int t18306_i = 0; t18306_i < t18305_n; t18306_i++) {
				ZenUmlBranch branch = t18304_l[t18306_i];
				{
					blocks.add(branch.statements);
				}
			}
			blocks.add((alt!.else_ == null) ? null : alt!.else_!.statements);
		} else if ((tcf = t18303_s is ZenUmlTry ? t18303_s as ZenUmlTry : null) != null) {
			blocks.add(tcf!.statements);
			List<ZenUmlBranch> t18307_l = tcf!.catches;
			int t18308_n = t18307_l.length;
			for (int t18309_i = 0; t18309_i < t18308_n; t18309_i++) {
				ZenUmlBranch branch = t18307_l[t18309_i];
				{
					blocks.add(branch.statements);
				}
			}
			blocks.add(tcf!.finally_);
		} else if ((f = t18303_s is ZenUmlFragment ? t18303_s as ZenUmlFragment : null) != null) {
			blocks.add(f!.statements);
		}
		return blocks;
	}

	ZenUmlLayoutStepScope inner(ZenUmlStatement statement, ZenUmlLayoutStepScope scope) {
		ZenUmlMessage? m = null;
		ZenUmlCreation? c = null;
		return ((m = statement is ZenUmlMessage ? statement as ZenUmlMessage : null) != null) ? (ZenUmlLayoutStepScope.ofStringStringBool(m!.to ?? scope.owner, m!.from ?? this.originOf(scope), true)) : (((c = statement is ZenUmlCreation ? statement as ZenUmlCreation : null) != null) ? (ZenUmlLayoutStepScope.ofStringStringBool(ZenUmlData.creationOwner(c!), this.originOf(scope), true)) : scope);
	}

	static bool isFragment(ZenUmlStatement statement) {
		return (((statement is ZenUmlAlt) || (statement is ZenUmlTry)) || (statement is ZenUmlFragment)) || (statement is ZenUmlRef);
	}

	void collectMessagesListZenUmlLayoutStepScopeList(List<ZenUmlStatement>? statements, ZenUmlLayoutStepScope scope, List<ZenUmlLayoutStepOwnableMessage> into) {
		List<ZenUmlStatement> t18310_l = statements ?? (<ZenUmlStatement>[]);
		int t18311_n = t18310_l.length;
		for (int t18312_i = 0; t18312_i < t18311_n; t18312_i++) {
			ZenUmlStatement statement = t18310_l[t18312_i];
			{
				this._checkpoint.check(0, 0);
				this.collectMessagesZenUmlStatementZenUmlLayoutStepScopeList(statement, scope, into);
			}
		}
	}

	void collectMessagesZenUmlStatementZenUmlLayoutStepScopeList(ZenUmlStatement statement, ZenUmlLayoutStepScope scope, List<ZenUmlLayoutStepOwnableMessage> into) {
		String? origin = this.originOf(scope);
		ZenUmlMessage? m = null;
		ZenUmlAsyncMessage? a = null;
		ZenUmlCreation? c = null;
		ZenUmlReturn? r = null;
		ZenUmlReturnMessage? r_2 = null;
		ZenUmlStatement t18313_s = statement;
		if ((m = t18313_s is ZenUmlMessage ? t18313_s as ZenUmlMessage : null) != null) {
			String? from = m!.from ?? origin;
			String? owner = m!.to ?? scope.owner;
			String signature = ZenUmlData.signatureLabel(m!.signature);
			ZenUmlAssignment? assignment = null;
			if ((from == owner) && ((assignment = m!.assignment) != null)) {
				signature = "${assignment!.type ?? ""}${assignment!.assignee}= = ${signature}";
			}
			into.add(ZenUmlLayoutStepOwnableMessage(from, owner, signature, false));
		} else if ((a = t18313_s is ZenUmlAsyncMessage ? t18313_s as ZenUmlAsyncMessage : null) != null) {
			into.add(ZenUmlLayoutStepOwnableMessage(a!.from ?? origin, a!.to ?? scope.owner, ZenUmlText.formatCharSpan(chars(a!.content ?? ""), 0, (a!.content ?? "").length), false));
		} else if ((c = t18313_s is ZenUmlCreation ? t18313_s as ZenUmlCreation : null) != null) {
			String owner = ZenUmlData.creationOwner(c!);
			String parameters = ZenUmlData.parametersLabel(c!.parameters);
			String signature = "\u00ab${(parameters.length > 0) ? parameters : "create"}\u00bb";
			ZenUmlAssignment? assignment = null;
			if ((origin == owner) && ((assignment = c!.assignment) != null)) {
				signature = "${assignment!.type ?? ""}${assignment!.assignee}= = ${signature}";
			}
			into.add(ZenUmlLayoutStepOwnableMessage(origin, owner, signature, true));
		} else if ((r = t18313_s is ZenUmlReturn ? t18313_s as ZenUmlReturn : null) != null) {
			into.add(ZenUmlLayoutStepOwnableMessage(origin, scope.returnTo ?? scope.owner, ZenUmlText.formatCharSpan(chars(r!.expression ?? ""), 0, (r!.expression ?? "").length), false));
		} else if ((r_2 = t18313_s is ZenUmlReturnMessage ? t18313_s as ZenUmlReturnMessage : null) != null) {
			into.add(ZenUmlLayoutStepOwnableMessage(r_2!.from, r_2!.to ?? scope.owner, ZenUmlText.formatCharSpan(chars(r_2!.content ?? ""), 0, (r_2!.content ?? "").length), false));
		}
		ZenUmlLayoutStepScope inner = this.inner(statement, scope);
		List<List<ZenUmlStatement>?> t18316_l = ZenUmlLayoutStep.blocks(statement);
		int t18317_n = t18316_l.length;
		for (int t18318_i = 0; t18318_i < t18317_n; t18318_i++) {
			List<ZenUmlStatement>? block = t18316_l[t18318_i];
			{
				this.collectMessagesListZenUmlLayoutStepScopeList(block, inner, into);
			}
		}
	}

	Set<String> localNames(ZenUmlStatement statement, ZenUmlLayoutStepScope scope) {
		Set<String> names = <String>{this.originOf(scope) ?? "_STARTER_"};
		this.collectNames(statement, scope, names);
		return names;
	}

	void collectNames(ZenUmlStatement statement, ZenUmlLayoutStepScope scope, Set<String> names) {
		void add(String? name) {
			if (!((name ?? "").isEmpty)) {
				names.add(name!);
			}
		}
		ZenUmlMessage? m = null;
		ZenUmlAsyncMessage? a = null;
		ZenUmlCreation? c = null;
		ZenUmlReturn? r = null;
		ZenUmlReturnMessage? r_2 = null;
		ZenUmlRef? ref_ = null;
		ZenUmlStatement t18319_s = statement;
		if ((m = t18319_s is ZenUmlMessage ? t18319_s as ZenUmlMessage : null) != null) {
			add(m!.from);
			add(m!.to);
		} else if ((a = t18319_s is ZenUmlAsyncMessage ? t18319_s as ZenUmlAsyncMessage : null) != null) {
			add(a!.from);
			add(a!.to);
		} else if ((c = t18319_s is ZenUmlCreation ? t18319_s as ZenUmlCreation : null) != null) {
			add(ZenUmlData.creationOwner(c!));
		} else if ((r = t18319_s is ZenUmlReturn ? t18319_s as ZenUmlReturn : null) != null) {
			add(this.originOf(scope));
			add(scope.returnTo);
			List<String> t18320_l = ZenUmlData.expressionParticipants(r!.expression);
			int t18321_n = t18320_l.length;
			for (int t18322_i = 0; t18322_i < t18321_n; t18322_i++) {
				String name = t18320_l[t18322_i];
				{
					add(name);
				}
			}
		} else if ((r_2 = t18319_s is ZenUmlReturnMessage ? t18319_s as ZenUmlReturnMessage : null) != null) {
			add(r_2!.from);
			add(r_2!.to ?? scope.returnTo);
			add(r_2!.to);
		} else if ((ref_ = t18319_s is ZenUmlRef ? t18319_s as ZenUmlRef : null) != null) {
			List<String> refNames = ZenUmlData.refNames(ref_!.text);
			for (int i = 1; i < refNames.length; i++) {
				add(refNames[i]);
			}
		}
		ZenUmlLayoutStepScope inner = this.inner(statement, scope);
		List<List<ZenUmlStatement>?> t18323_l = ZenUmlLayoutStep.blocks(statement);
		int t18324_n = t18323_l.length;
		for (int t18325_i = 0; t18325_i < t18324_n; t18325_i++) {
			List<ZenUmlStatement>? block = t18323_l[t18325_i];
			{
				List<ZenUmlStatement> t18326_l = block ?? (<ZenUmlStatement>[]);
				int t18327_n = t18326_l.length;
				for (int t18328_i = 0; t18328_i < t18327_n; t18328_i++) {
					ZenUmlStatement child = t18326_l[t18328_i];
					{
						this.collectNames(child, inner, names);
					}
				}
			}
		}
	}

	String findLeftParticipant(ZenUmlStatement statement, ZenUmlLayoutStepScope scope) {
		Set<String> local = this.localNames(statement, scope);
		List<ZenUmlDataParticipant> t18329_l = this._ordered;
		int t18330_n = t18329_l.length;
		for (int t18331_i = 0; t18331_i < t18330_n; t18331_i++) {
			ZenUmlDataParticipant p = t18329_l[t18331_i];
			{
				if (local.contains(p.name)) {
					return p.name;
				}
			}
		}
		return this.originOf(scope) ?? "_STARTER_";
	}

	(String, String) leftRight(Set<String> local) {
		String left = "";
		String right = "";
		List<ZenUmlDataParticipant> t18332_l = this._ordered;
		int t18333_n = t18332_l.length;
		for (int t18334_i = 0; t18334_i < t18333_n; t18334_i++) {
			ZenUmlDataParticipant p = t18332_l[t18334_i];
			{
				if (local.contains(p.name)) {
					if (left.length == 0) {
						left = p.name;
					}
					right = p.name;
				}
			}
		}
		return (left, right);
	}

	ZenUmlLayoutStepFrame? firstFrame(List<ZenUmlStatement>? statements, ZenUmlLayoutStepScope scope) {
		List<ZenUmlStatement> t18335_l = statements ?? (<ZenUmlStatement>[]);
		int t18336_n = t18335_l.length;
		for (int t18337_i = 0; t18337_i < t18336_n; t18337_i++) {
			ZenUmlStatement statement = t18335_l[t18337_i];
			{
				this._checkpoint.check(0, 0);
				if (ZenUmlLayoutStep.isFragment(statement)) {
					return this.frameOf(statement, scope);
				}
				ZenUmlLayoutStepScope inner = this.inner(statement, scope);
				List<List<ZenUmlStatement>?> t18338_l = ZenUmlLayoutStep.blocks(statement);
				int t18339_n = t18338_l.length;
				for (int t18340_i = 0; t18340_i < t18339_n; t18340_i++) {
					List<ZenUmlStatement>? block = t18338_l[t18340_i];
					{
						ZenUmlLayoutStepFrame? frame = null;
						if ((frame = this.firstFrame(block, inner)) != null) {
							return frame!;
						}
					}
				}
			}
		}
		return null;
	}

	ZenUmlLayoutStepFrame frameOf(ZenUmlStatement fragment, ZenUmlLayoutStepScope scope) {
		(String, String) t18342_t = this.leftRight(this.localNames(fragment, scope));
		String? left = t18342_t.$1;
		String? right = t18342_t.$2;
		ZenUmlLayoutStepFrame frame = ZenUmlLayoutStepFrame();
		frame.left = left!;
		frame.right = right!;
		List<List<ZenUmlStatement>?> t18343_l = ZenUmlLayoutStep.blocks(fragment);
		int t18344_n = t18343_l.length;
		for (int t18345_i = 0; t18345_i < t18344_n; t18345_i++) {
			List<ZenUmlStatement>? block = t18343_l[t18345_i];
			{
				this.childFrames(block, this.inner(fragment, scope), frame.children);
			}
		}
		return frame;
	}

	void childFrames(List<ZenUmlStatement>? statements, ZenUmlLayoutStepScope scope, List<ZenUmlLayoutStepFrame> into) {
		List<ZenUmlStatement> t18346_l = statements ?? (<ZenUmlStatement>[]);
		int t18347_n = t18346_l.length;
		for (int t18348_i = 0; t18348_i < t18347_n; t18348_i++) {
			ZenUmlStatement statement = t18346_l[t18348_i];
			{
				this._checkpoint.check(0, 0);
				if (ZenUmlLayoutStep.isFragment(statement)) {
					into.add(this.frameOf(statement, scope));
					continue;
				}
				ZenUmlLayoutStepScope inner = this.inner(statement, scope);
				List<List<ZenUmlStatement>?> t18349_l = ZenUmlLayoutStep.blocks(statement);
				int t18350_n = t18349_l.length;
				for (int t18351_i = 0; t18351_i < t18350_n; t18351_i++) {
					List<ZenUmlStatement>? block = t18349_l[t18351_i];
					{
						this.childFrames(block, inner, into);
					}
				}
			}
		}
	}

	static (double, double) border(ZenUmlLayoutStepFrame? frame) {
		int longestPath(ZenUmlLayoutStepFrame frame, bool left) {
			int max = 0;
			List<ZenUmlLayoutStepFrame> t18352_l = frame.children;
			int t18353_n = t18352_l.length;
			for (int t18354_i = 0; t18354_i < t18353_n; t18354_i++) {
				ZenUmlLayoutStepFrame child = t18352_l[t18354_i];
				{
					if ((left && (child.left != frame.left)) || ((!left) && (child.right != frame.right))) {
						continue;
					}
					max = math.max(max, longestPath(child, left));
				}
			}
			return (frame.children.length == 0) ? 1 : (max + 1);
		}
		if (frame == null) {
			return (0.0, 0.0);
		}
		return (10.0 * (longestPath(frame!, true).toDouble()), 10.0 * (longestPath(frame!, false).toDouble()));
	}

	double commentHeight(ZenUmlStatement statement) {
		String? raw = null;
		int t18360_c;
		if (((raw = statement.comment) != null) && (ZenUmlData.commentText(raw!) != null)) {
			int t18359_p = ZenUmlText.trim(chars(raw!), 0, raw!.length);
			Uint16List t18356_a = chars(raw!);
			int t18357_o = t18359_p ~/ 67108864;
			int t18358_n = t18359_p % 67108864;
			t18360_c = (String.fromCharCodes(t18356_a, t18357_o, t18357_o + t18358_n)).split(String.fromCharCode(10)).length * 20;
		} else {
			t18360_c = 0;
		}
		return t18360_c.toDouble();
	}

	double layoutBlock(List<ZenUmlStatement>? statements, String origin, double startTop, ZenUmlLayoutStepScope scope, String? parentKind) {
		if (!((statements != null) && (statements!.length > 0))) {
			return startTop;
		}
		double cursor = startTop + 16.0;
		for (int i = 0; i < statements!.length; i++) {
			if ((parentKind == "par") && (i != 0)) {
				cursor += 1.0;
			}
			ZenUmlStatement statement = statements![i];
			double height = this.measure(statement, cursor, origin, scope, statements!);
			this._coordinates[statement] = (cursor, height);
			cursor += height + 16.0;
		}
		return cursor;
	}

	double measure(ZenUmlStatement statement, double top, String origin, ZenUmlLayoutStepScope scope, List<ZenUmlStatement> block) {
		double comment = this.commentHeight(statement);
		String? originOf = this.originOf(scope);
		ZenUmlCreation? c = null;
		ZenUmlMessage? m = null;
		ZenUmlAsyncMessage? a = null;
		ZenUmlFragment? f = null;
		ZenUmlAlt? alt = null;
		ZenUmlTry? tcf = null;
		ZenUmlStatement t18362_s = statement;
		if ((c = t18362_s is ZenUmlCreation ? t18362_s as ZenUmlCreation : null) != null) {
			{
				String participant = ZenUmlData.creationOwner(c!);
				this._creationTops[participant] = (top + comment) - 8.0;
				double cursor = (top + comment) + 40.0;
				List<ZenUmlStatement>? t18363_p;
				if (((t18363_p = c!.statements) != null) && (t18363_p!.length > 0)) {
					cursor = this.layoutBlock(c!.statements!, this.findLeftParticipant(c!, scope), cursor, this.inner(c!, scope), "creation") + 2.0;
				} else {
					cursor += 22.0;
				}
				if (c!.assignment != null) {
					cursor += 12.0;
				}
				return cursor - top;
			}
		} else if ((m = t18362_s is ZenUmlMessage ? t18362_s as ZenUmlMessage : null) != null) {
			{
				String source = m!.from ?? (originOf ?? "_STARTER_");
				String target = m!.to ?? (scope.owner ?? "_STARTER_");
				bool isSelf = source == target;
				double cursor = (top + comment) + ((isSelf ? 30 : 16).toDouble());
				List<ZenUmlStatement>? t18365_p;
				if (((t18365_p = m!.statements) != null) && (t18365_p!.length > 0)) {
					cursor = this.layoutBlock(m!.statements!, this.findLeftParticipant(m!, scope), cursor, this.inner(m!, scope), "sync") + 2.0;
				} else {
					cursor += 22.0;
				}
				if ((m!.assignment != null) && (!isSelf)) {
					cursor += 12.0;
				}
				return cursor - top;
			}
		} else if (((a = t18362_s is ZenUmlAsyncMessage ? t18362_s as ZenUmlAsyncMessage : null) != null) && (a!.reply == false)) {
			{
				String source = a!.from ?? (originOf ?? origin);
				String target = a!.to ?? (scope.owner ?? source);
				return comment + (((source == target) ? 44 : 16).toDouble());
			}
		} else if (((t18362_s is ZenUmlAsyncMessage) || (t18362_s is ZenUmlReturn)) || (t18362_s is ZenUmlReturnMessage)) {
			{
				(String, String) t18368_t = this.returnEnds(statement, scope);
				String? source = t18368_t.$1;
				String? target = t18368_t.$2;
				double cursor = top + comment;
				if (source! == target!) {
					cursor += 20.0;
				} else if ((!(identical(block[block.length - 1], statement))) || (!scope.inOccurrence)) {
					cursor += 16.0;
				}
				return cursor - top;
			}
		} else if (t18362_s is ZenUmlDivider) {
			return 40.0;
		} else if ((f = t18362_s is ZenUmlFragment ? t18362_s as ZenUmlFragment : null) != null) {
			{
				double cursor = ((top + 1.0) + 25.0) + comment;
				if ((f!.kind != 4) && (f!.condition != null)) {
					cursor += 20.0;
				}
				List<ZenUmlStatement>? t18369_p;
				if (((t18369_p = f!.statements) != null) && (t18369_p!.length > 0)) {
					cursor = this.layoutBlock(f!.statements!, this.findLeftParticipant(f!, scope), cursor, scope, (f!.kind == 2) ? "par" : null);
				}
				return ((cursor + 10.0) + 1.0) - top;
			}
		} else if ((alt = t18362_s is ZenUmlAlt ? t18362_s as ZenUmlAlt : null) != null) {
			{
				String left = this.findLeftParticipant(alt!, scope);
				double cursor = (((top + 1.0) + 25.0) + comment) + 20.0;
				cursor = this.layoutBlock(alt!.statements, left, cursor, scope, null);
				List<ZenUmlBranch> t18371_l = alt!.elseIfs;
				int t18372_n = t18371_l.length;
				for (int t18373_i = 0; t18373_i < t18372_n; t18373_i++) {
					ZenUmlBranch branch = t18371_l[t18373_i];
					{
						cursor = this.layoutBlock(branch.statements, left, cursor + 29.0, scope, null);
					}
				}
				List<ZenUmlStatement>? otherwise = null;
				if (((otherwise = (alt!.else_ == null) ? null : alt!.else_!.statements) != null) && (otherwise!.length > 0)) {
					cursor = this.layoutBlock(otherwise!, left, cursor + 29.0, scope, null);
				}
				return ((cursor + 10.0) + 1.0) - top;
			}
		} else if ((tcf = t18362_s is ZenUmlTry ? t18362_s as ZenUmlTry : null) != null) {
			{
				String left = this.findLeftParticipant(tcf!, scope);
				double cursor = ((top + 1.0) + 25.0) + comment;
				cursor = this.layoutBlock(tcf!.statements, left, cursor, scope, null);
				List<ZenUmlBranch> t18376_l = tcf!.catches;
				int t18377_n = t18376_l.length;
				for (int t18378_i = 0; t18378_i < t18377_n; t18378_i++) {
					ZenUmlBranch branch = t18376_l[t18378_i];
					{
						cursor = this.layoutBlock(branch.statements, left, cursor + 29.0, scope, null);
					}
				}
				List<ZenUmlStatement>? finallyBlock = null;
				if (((finallyBlock = tcf!.finally_) != null) && (finallyBlock!.length > 0)) {
					cursor = this.layoutBlock(finallyBlock!, left, cursor + 29.0, scope, null);
				}
				return ((cursor + 10.0) + 1.0) - top;
			}
		} else if (t18362_s is ZenUmlRef) {
			return (comment + 25.0) + 10.0;
		} else {
			return 0.0;
		}
	}

	(String, String) returnEnds(ZenUmlStatement statement, ZenUmlLayoutStepScope scope) {
		ZenUmlAsyncMessage? a = null;
		ZenUmlReturnMessage? r = null;
		return ((a = statement is ZenUmlAsyncMessage ? statement as ZenUmlAsyncMessage : null) != null) ? (a!.from ?? (this.originOf(scope) ?? "_STARTER_"), a!.to ?? (scope.returnTo ?? "_STARTER_")) : (((r = statement is ZenUmlReturnMessage ? statement as ZenUmlReturnMessage : null) != null) ? (r!.from, r!.to ?? (scope.returnTo ?? "_STARTER_")) : (this.originOf(scope) ?? "_STARTER_", scope.returnTo ?? "_STARTER_"));
	}

	void walkBlock(List<ZenUmlStatement>? statements, String currentOrigin, Map<String, int> occurrences, String parentNumber, int depth, String? parentBlockKind, int indexOffset, ZenUmlLayoutStepScope scope, List<ZenUmlLayoutStepStatementInfo> into) {
		int index = 0;
		List<ZenUmlStatement> t18382_l = statements ?? (<ZenUmlStatement>[]);
		int t18383_n = t18382_l.length;
		for (int t18384_i = 0; t18384_i < t18383_n; t18384_i++) {
			ZenUmlStatement statement = t18382_l[t18384_i];
			{
				int depthOf(String name) => dictionaryGetValueOrDefault<String, int>(occurrences, name, 0);
				this._checkpoint.check(0, 0);
				index++;
				String ordinal = (indexOffset + index).toString();
				String number = (parentNumber.length > 0) ? "${parentNumber}.${ordinal}" : ordinal;
				List<ZenUmlDataStatement?> drawn = List<ZenUmlDataStatement?>.filled(1, null);
				if (!(dictionaryTryGetValue<ZenUmlStatement, ZenUmlDataStatement>(this._drawn, statement, drawn, null))) {
					continue;
				}
				int t18385_s = drawn[0]!.kind;
				if (t18385_s == 0) {
					List<ZenUmlStatement>? block = (statement as ZenUmlMessage).statements;
					bool hasBlock = (block != null) && (block!.length > 0);
					ZenUmlLayoutStepStatementInfo t18387_new = ZenUmlLayoutStepStatementInfo();
					t18387_new.statement = statement;
					t18387_new.drawn = drawn[0]!;
					t18387_new.from = drawn[0]!.from;
					t18387_new.to = drawn[0]!.to;
					t18387_new.isSelf = drawn[0]!.from == drawn[0]!.to;
					t18387_new.hasBlock = hasBlock;
					t18387_new.senderDepth = depthOf(drawn[0]!.from);
					t18387_new.targetHasOccurrence = occurrences.containsKey(drawn[0]!.to);
					t18387_new.targetDepth = depthOf(drawn[0]!.to);
					t18387_new.number = number;
					t18387_new.depth = depth;
					t18387_new.parentBlockKind = parentBlockKind;
					t18387_new.scope = scope;
					into.add(t18387_new);
					if (hasBlock) {
						Map<String, int> inner = Map<String, int>.of(occurrences);
						inner[drawn[0]!.to] = (dictionaryGetValueOrDefault<String, int>(inner, drawn[0]!.to, 0)) + 1;
						this.walkBlock(block, drawn[0]!.to, inner, number, depth + 1, "sync", 0, this.inner(statement, scope), into);
					}
				} else if (t18385_s == 1) {
					ZenUmlLayoutStepStatementInfo t18388_new = ZenUmlLayoutStepStatementInfo();
					t18388_new.statement = statement;
					t18388_new.drawn = drawn[0]!;
					t18388_new.from = drawn[0]!.from;
					t18388_new.to = drawn[0]!.to;
					t18388_new.isSelf = drawn[0]!.from == drawn[0]!.to;
					t18388_new.senderDepth = depthOf(drawn[0]!.from);
					t18388_new.targetHasOccurrence = occurrences.containsKey(drawn[0]!.to);
					t18388_new.number = number;
					t18388_new.depth = depth;
					t18388_new.scope = scope;
					into.add(t18388_new);
				} else if (t18385_s == 2) {
					List<ZenUmlStatement>? block = (statement as ZenUmlCreation).statements;
					bool hasBlock = (block != null) && (block!.length > 0);
					ZenUmlLayoutStepStatementInfo t18390_new = ZenUmlLayoutStepStatementInfo();
					t18390_new.statement = statement;
					t18390_new.drawn = drawn[0]!;
					t18390_new.from = drawn[0]!.from;
					t18390_new.to = drawn[0]!.to;
					t18390_new.hasBlock = hasBlock;
					t18390_new.senderDepth = depthOf(drawn[0]!.from);
					t18390_new.targetHasOccurrence = occurrences.containsKey(drawn[0]!.to);
					t18390_new.number = number;
					t18390_new.depth = depth;
					t18390_new.parentBlockKind = parentBlockKind;
					t18390_new.scope = scope;
					into.add(t18390_new);
					if (hasBlock) {
						Map<String, int> inner = Map<String, int>.of(occurrences);
						inner[drawn[0]!.to] = (dictionaryGetValueOrDefault<String, int>(inner, drawn[0]!.to, 0)) + 1;
						this.walkBlock(block, (drawn[0]!.to.length > 0) ? drawn[0]!.to : currentOrigin, inner, number, depth + 1, "creation", 0, this.inner(statement, scope), into);
					}
				} else if (t18385_s == 3) {
					ZenUmlLayoutStepStatementInfo t18391_new = ZenUmlLayoutStepStatementInfo();
					t18391_new.statement = statement;
					t18391_new.drawn = drawn[0]!;
					t18391_new.from = drawn[0]!.from;
					t18391_new.to = drawn[0]!.to;
					t18391_new.isSelf = drawn[0]!.from == drawn[0]!.to;
					t18391_new.senderDepth = depthOf(drawn[0]!.from);
					t18391_new.targetDepth = depthOf(drawn[0]!.to);
					t18391_new.number = number;
					t18391_new.depth = depth;
					t18391_new.parentBlockKind = parentBlockKind;
					t18391_new.scope = scope;
					into.add(t18391_new);
				} else if (t18385_s == 4) {
					ZenUmlLayoutStepStatementInfo t18392_new = ZenUmlLayoutStepStatementInfo();
					t18392_new.statement = statement;
					t18392_new.drawn = drawn[0]!;
					t18392_new.number = number;
					t18392_new.depth = depth;
					t18392_new.scope = scope;
					into.add(t18392_new);
				} else if (t18385_s == 5) {
					ZenUmlLayoutStepStatementInfo t18393_new = ZenUmlLayoutStepStatementInfo();
					t18393_new.statement = statement;
					t18393_new.drawn = drawn[0]!;
					t18393_new.from = currentOrigin;
					t18393_new.senderDepth = depthOf(currentOrigin);
					t18393_new.number = number;
					t18393_new.depth = depth;
					t18393_new.scope = scope;
					into.add(t18393_new);
					this.walkFragment(statement, currentOrigin, occurrences, number, depth, scope, into);
				}
			}
		}
	}

	void walkFragment(ZenUmlStatement statement, String origin, Map<String, int> occurrences, String number, int depth, ZenUmlLayoutStepScope scope, List<ZenUmlLayoutStepStatementInfo> into) {
		int offset = 0;
		bool first = true;
		List<List<ZenUmlStatement>?> t18394_l = ZenUmlLayoutStep.blocks(statement);
		int t18395_n = t18394_l.length;
		for (int t18396_i = 0; t18396_i < t18395_n; t18396_i++) {
			List<ZenUmlStatement>? block = t18394_l[t18396_i];
			{
				if ((block != null) && (block!.length > 0)) {
					int start = into.length;
					this.walkBlock(block!, origin, occurrences, number, depth + 1, null, offset, scope, into);
					if ((!first) && (into.length > start)) {
						into[start].sectionReset = true;
					}
					offset += block!.length;
				}
				first = false;
			}
		}
	}

	ZenUmlLayoutStepReturnDebt computeReturnDebt(List<ZenUmlLayoutStepStatementInfo> statements) {
		void pop<T>(List<T> list) {
			if (list.length > 0) {
				list.removeAt(list.length - 1);
			}
		}
		ZenUmlLayoutStepReturnDebt result = ZenUmlLayoutStepReturnDebt();
		List<double> debt = <double>[0.0];
		List<double> directDebt = <double>[0.0];
		List<ZenUmlLayoutStepStatementInfo?> owners = <ZenUmlLayoutStepStatementInfo?>[null];
		List<int?> ownerKinds = <int?>[null];
		List<bool> hasNonReturn = <bool>[false];
		List<bool> hasAssignment = <bool>[false];
		List<double?> shift = <double?>[0.0];
		double shiftFn(int d) => (d < shift.length) ? (shift[d] ?? 0.0) : 0.0;
		void setShift(int d, double value) {
			while (shift.length <= d) {
				shift.add(null);
			}
			shift[d] = value;
		}
		int maxDepth = 0;
		void close(bool popShift) {
			double closed = debt[maxDepth];
			ZenUmlLayoutStepStatementInfo? owner = owners[maxDepth];
			int? ownerKind = ownerKinds[maxDepth];
			double direct = directDebt[maxDepth];
			double occurrenceInner = (closed - direct) + math.max(direct - 16.0, 0.0);
			if ((owner != null) && (occurrenceInner > 0.0)) {
				result.inner[owner!] = occurrenceInner;
			}
			bool assigned = hasAssignment[maxDepth];
			pop(debt);
			pop(directDebt);
			pop(owners);
			pop(ownerKinds);
			pop(hasNonReturn);
			pop(hasAssignment);
			if (popShift) {
				pop(shift);
			}
			maxDepth--;
			if (((owner != null) && (ownerKind != null)) && (ownerKind! == 0)) {
				debt[maxDepth] += occurrenceInner + ((assigned ? 4 : 0).toDouble());
			}
		}
		List<ZenUmlLayoutStepStatementInfo> t18398_l = statements;
		int t18399_n = t18398_l.length;
		for (int t18400_i = 0; t18400_i < t18399_n; t18400_i++) {
			ZenUmlLayoutStepStatementInfo info = t18398_l[t18400_i];
			{
				int depth = info.depth;
				while (maxDepth > depth) {
					close(true);
				}
				while (maxDepth < depth) {
					maxDepth++;
					debt.add(0.0);
					directDebt.add(0.0);
					owners.add(null);
					ownerKinds.add(null);
					hasNonReturn.add(false);
					hasAssignment.add(false);
					shift.add(0.0);
				}
				if (info.sectionReset && (depth < debt.length)) {
					debt[depth] = 0.0;
					directDebt[depth] = 0.0;
				}
				double total = 0.0;
				for (int d = 0; d <= depth; d++) {
					total += ((d < debt.length) ? debt[d] : 0.0) + shiftFn(d);
				}
				result.adjust[info] = total;
				if ((info.kind == 3) && (!info.isSelf)) {
					List<(double, double)?> coordinate = List<(double, double)?>.filled(1, null);
					if (!((dictionaryTryGetValue<ZenUmlStatement, (double, double)>(this._coordinates, info.statement, coordinate, (0.0, 0.0))) && (coordinate[0]!.$2 > 0.0))) {
						bool isFirst = directDebt[depth] == 0.0;
						debt[depth] += 16.0;
						directDebt[depth] += 16.0;
						if ((isFirst && (total != 0.0)) && (info.parentBlockKind == "sync")) {
							setShift(depth, shiftFn(depth) + 1.0);
						}
					}
				} else if ((info.kind != 3) && (depth < hasNonReturn.length)) {
					hasNonReturn[depth] = true;
				}
				int t18401_p;
				if ((((t18401_p = info.kind) == 0) || (t18401_p == 2)) && info.hasBlock) {
					ZenUmlStatement t18402_p;
					bool assigned = (((t18402_p = info.statement) is ZenUmlMessage) && ((t18402_p as ZenUmlMessage).assignment != null)) && (!info.isSelf);
					if ((depth + 1) > maxDepth) {
						maxDepth = depth + 1;
						debt.add(0.0);
						directDebt.add(0.0);
						owners.add(info);
						ownerKinds.add(info.kind);
						hasNonReturn.add(false);
						hasAssignment.add(assigned);
					} else {
						owners[depth + 1] = info;
						ownerKinds[depth + 1] = info.kind;
						debt[depth + 1] = 0.0;
						directDebt[depth + 1] = 0.0;
						hasNonReturn[depth + 1] = false;
						hasAssignment[depth + 1] = assigned;
					}
				}
			}
		}
		while (maxDepth > 0) {
			close(false);
		}
		return result;
	}

	List<ZenUmlParticipantGeometry> buildParticipants() {
		List<ZenUmlParticipantGeometry> result = <ZenUmlParticipantGeometry>[];
		List<ZenUmlDataParticipant> t18404_l = this._ordered;
		int t18405_n = t18404_l.length;
		for (int t18406_i = 0; t18406_i < t18405_n; t18406_i++) {
			ZenUmlDataParticipant m = t18404_l[t18406_i];
			{
				this._checkpoint.check(0, 0);
				bool isStarter = m.name == "_STARTER_";
				double width;
				double? textWidth = null;
				double? stereotypeWidth = null;
				if (!isStarter) {
					textWidth = this.fontWidth(m.displayName, 16.0);
					double iconWidth = (m.type != null) ? 28.0 : 0.0;
					double emojiWidth = ((m.emoji ?? "").isEmpty) ? 0.0 : 20.0;
					if (!((m.stereotype ?? "").isEmpty)) {
						stereotypeWidth = this.fontWidth("\u00ab${m.stereotype!}\u00bb", 16.0);
					}
					double? t18407_p;
					double stereotypeBox = ((t18407_p = stereotypeWidth) != null) ? (t18407_p! + 8.0) : 0.0;
					width = math.min(math.max(math.max(((textWidth! + 16.0) + iconWidth) + emojiWidth, stereotypeBox), 80.0), 250.0);
				} else {
					width = math.min(math.min((this.half(m.name) * 2.0) - 20.0, 250.0), 80.0);
				}
				Float64List creationTop = Float64List(1);
				double y = (dictionaryTryGetValue<String, double>(this._creationTops, m.name, creationTop, 0.0)) ? math.max(28.0, creationTop[0] + 8.0) : 28.0;
				String? colorClass = null;
				CssDeclaration? fill = null;
				if ((!((m.color ?? "").isEmpty)) && ((fill = CssDeclaration.fromThemeStringStringBool("fill", m.color!.startsWith(String.fromCharCode(35)) ? m.color! : "#${m.color!}", false)) != null)) {
					colorClass = "stm-style-${this._elementRules.length.toString()}";
					this._elementRules.add(CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".${colorClass!}"), <CssDeclaration?>[fill!], 0, 1));
				}
				ZenUmlParticipantGeometry t18409_new = ZenUmlParticipantGeometry();
				t18409_new.name = m.name;
				t18409_new.label = m.displayName;
				t18409_new.x = this.position(m.name);
				t18409_new.y = y;
				t18409_new.width = width;
				t18409_new.height = 40.0;
				t18409_new.isStarter = isStarter;
				t18409_new.labelWidth = textWidth;
				t18409_new.type = m.type;
				t18409_new.stereotype = ((m.stereotype ?? "").isEmpty) ? null : m.stereotype!;
				t18409_new.stereotypeWidth = stereotypeWidth;
				t18409_new.color = m.color;
				t18409_new.colorClass = colorClass;
				t18409_new.emoji = ((m.emoji ?? "").isEmpty) ? null : m.emoji!;
				t18409_new.groupId = m.groupId;
				result.add(t18409_new);
			}
		}
		return result;
	}

	static List<ZenUmlGroupGeometry> buildGroups(List<ZenUmlParticipantGeometry> participants, double diagramHeight) {
		double OutlineMargin = -2.0;
		List<ZenUmlGroupGeometry> groups = <ZenUmlGroupGeometry>[];
		List<String> order = <String>[];
		Map<String, List<ZenUmlParticipantGeometry>> members = <String, List<ZenUmlParticipantGeometry>>{};
		List<ZenUmlParticipantGeometry> t18410_l = participants;
		int t18411_n = t18410_l.length;
		for (int t18412_i = 0; t18412_i < t18411_n; t18412_i++) {
			ZenUmlParticipantGeometry p = t18410_l[t18412_i];
			{
				String? id = null;
				if ((id = p.groupId) == null) {
					continue;
				}
				List<List<ZenUmlParticipantGeometry>?> list = List<List<ZenUmlParticipantGeometry>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<ZenUmlParticipantGeometry>>(members, id!, list, null))) {
					list[0] = <ZenUmlParticipantGeometry>[];
					members[id!] = list[0]!;
					order.add(id!);
				}
				list[0]!.add(p);
			}
		}
		List<String> t18414_l = order;
		int t18415_n = t18414_l.length;
		for (int t18416_i = 0; t18416_i < t18415_n; t18416_i++) {
			String id = t18414_l[t18416_i];
			{
				double minLeft = double.infinity;
				double maxRight = double.negativeInfinity;
				double minY = double.infinity;
				List<ZenUmlParticipantGeometry> t18417_l = dictionaryGet<String, List<ZenUmlParticipantGeometry>>(members, id);
				int t18418_n = t18417_l.length;
				for (int t18419_i = 0; t18419_i < t18418_n; t18419_i++) {
					ZenUmlParticipantGeometry m = t18417_l[t18419_i];
					{
						minLeft = math.min(minLeft, m.x - (m.width / 2.0));
						maxRight = math.max(maxRight, m.x + (m.width / 2.0));
						minY = math.min(minY, m.y);
					}
				}
				double y = (minY - 20.0) + 1.5;
				groups.add(ZenUmlGroupGeometry(id, minLeft + (-2.0), y, (maxRight - minLeft) - (-4.0), math.max(0.0, (diagramHeight - y) + 13.0)));
			}
		}
		return groups;
	}

	ZenUmlLayoutStepBuilt buildMessages(List<ZenUmlLayoutStepStatementInfo> statements, List<ZenUmlParticipantGeometry> participants) {
		ZenUmlLayoutStepBuilt built = ZenUmlLayoutStepBuilt();
		double diagramWidth = this.coordinatesWidth();
		Map<String, int> blockChildCount = <String, int>{};
		List<ZenUmlLayoutStepStatementInfo> t18420_l = statements;
		int t18421_n = t18420_l.length;
		for (int t18422_i = 0; t18422_i < t18421_n; t18422_i++) {
			ZenUmlLayoutStepStatementInfo s = t18420_l[t18422_i];
			{
				this._checkpoint.check(0, 0);
				int lastDot = s.number.lastIndexOf(String.fromCharCode(46));
				String parent = (lastDot >= 0) ? s.number.substring(0, lastDot) : "";
				int ordinal = IntParse.parseCharSpanInt(chars(s.number), lastDot + 1, s.number.length - (lastDot + 1), 7);
				if (ordinal > (dictionaryGetValueOrDefault<String, int>(blockChildCount, parent, 0))) {
					blockChildCount[parent] = ordinal;
				}
			}
		}
		ZenUmlLayoutStepReturnDebt debt = this.computeReturnDebt(statements);
		List<ZenUmlReturnGeometry> returns = <ZenUmlReturnGeometry>[];
		List<ZenUmlLayoutStepStatementInfo> t18423_l = statements;
		int t18424_n = t18423_l.length;
		for (int t18425_i = 0; t18425_i < t18424_n; t18425_i++) {
			ZenUmlLayoutStepStatementInfo info = t18423_l[t18425_i];
			{
				List<(double, double)?> coord = List<(double, double)?>.filled(1, null);
				if (!(dictionaryTryGetValue<ZenUmlStatement, (double, double)>(this._coordinates, info.statement, coord, (0.0, 0.0)))) {
					continue;
				}
				double adjust = dictionaryGetValueOrDefault<ZenUmlLayoutStepStatementInfo, double>(debt.adjust, info, 0.0);
				String? commentText = (info.kind == 4) ? null : info.drawn.comment;
				int t18430_c;
				if (commentText != null) {
					int t18429_p = ZenUmlText.trim(chars(info.statement.comment!), 0, info.statement.comment!.length);
					Uint16List t18426_a = chars(info.statement.comment!);
					int t18427_o = t18429_p ~/ 67108864;
					int t18428_n = t18429_p % 67108864;
					t18430_c = (String.fromCharCodes(t18426_a, t18427_o, t18427_o + t18428_n)).split(String.fromCharCode(10)).length * 20;
				} else {
					t18430_c = 0;
				}
				int commentHeight = t18430_c;
				if ((commentText != null) && (info.kind != 5)) {
					String commentParticipant = info.from;
					if ((((info.kind == 2) && (info.from.length > 0)) && (info.to.length > 0)) && (this.position(info.from) > this.position(info.to))) {
						commentParticipant = info.to;
					}
					double commentX = (commentParticipant.length > 0) ? this.position(commentParticipant) : 10.0;
					double offset = (info.senderDepth >= 1) ? 8.0 : 1.0;
					int t18434_p = ZenUmlText.trim(chars(commentText!), 0, commentText!.length);
					Uint16List t18431_a = chars(commentText!);
					int t18432_o = t18434_p ~/ 67108864;
					int t18433_n = t18434_p % 67108864;
					int codePadding = CharSpan.startsWithCharSpanCharSpan(t18431_a, t18432_o, t18433_n, chars("`"), 0, 1) ? 2 : 0;
					ZenUmlCommentGeometry t18435_new = ZenUmlCommentGeometry();
					t18435_new.x = (commentX + offset) + (codePadding.toDouble());
					t18435_new.y = (coord[0]!.$1 + adjust) + 15.0;
					t18435_new.lines = ZenUmlText.markdownLines(commentText!);
					built.comments.add(t18435_new);
				}
				String number = info.number;
				int t18436_s = info.kind;
				if ((t18436_s == 0) || (t18436_s == 1)) {
					double fromX = this.position(info.from);
					double toX = this.position(info.to);
					int messageHeight = info.isSelf ? 30 : 16;
					double messageY = (((coord[0]!.$1 + adjust) + (commentHeight.toDouble())) + (messageHeight.toDouble())) - 0.5;
					if ((info.senderDepth >= 1) && (!info.isSelf)) {
						int depth = info.senderDepth;
						fromX = (fromX < toX) ? (fromX + ((depth.toDouble()) * 7.0)) : ((fromX - 7.0) + (((depth - 1).toDouble()) * 7.0));
					}
					int? t18437_p;
					int targetDepth = (((t18437_p = info.targetDepth) != null) && (t18437_p! > 0)) ? info.targetDepth! : (info.targetHasOccurrence ? 1 : 0);
					double nestingOffset = (targetDepth.toDouble()) * 7.0;
					bool isAsync = info.kind == 1;
					if (info.isSelf) {
						double selfX = (info.senderDepth >= 1) ? ((fromX + 7.0) + (((info.senderDepth - 1).toDouble()) * 7.0)) : fromX;
						built.selfCalls.add(ZenUmlSelfCallGeometry(selfX, coord[0]!.$1 + (commentHeight.toDouble()), isAsync ? 28.0 : 15.0, (isAsync ? 44 : messageHeight).toDouble(), info.drawn.label, isAsync, number, info.from));
					} else {
						bool isLtr = fromX < toX;
						double arrowToX = (!isAsync) ? (isLtr ? ((toX - 7.0) + nestingOffset) : ((toX + 7.0) + nestingOffset)) : ((targetDepth > 0) ? (isLtr ? (toX - nestingOffset) : (toX + nestingOffset)) : toX);
						built.messages.add(ZenUmlMessageGeometry(fromX, arrowToX, messageY, info.drawn.label, isAsync, arrowToX < fromX, number, info.from, info.to));
					}
					if (!isAsync) {
						double occX = toX - 7.0;
						double occY = messageY - 1.5;
						double occHeight = (((coord[0]!.$2 - (messageHeight.toDouble())) - (commentHeight.toDouble())) + 2.0) + (dictionaryGetValueOrDefault<ZenUmlLayoutStepStatementInfo, double>(debt.inner, info, 0.0));
						String? assignee = info.drawn.assignmentReturn;
						if (((assignee != null) && (!info.isSelf)) && info.hasBlock) {
							occHeight += 4.0;
						}
						double returnArrowY = (occY + occHeight) - 2.0;
						if (occHeight > 0.0) {
							built.occurrences.add(ZenUmlOccurrenceGeometry(occX, occY, 15.0, occHeight, info.to, number));
							if ((assignee != null) && (!info.isSelf)) {
								bool isLtr = fromX < toX;
								double returnFromX = isLtr ? (((toX - 7.0) + nestingOffset) + 1.0) : (((toX + 7.0) + nestingOffset) + 1.0);
								double senderX = fromX;
								if (info.senderDepth == 0) {
									senderX += isLtr ? 2.0 : 1.0;
								} else if (isLtr) {
									senderX += 2.0;
								}
								returns.add(ZenUmlReturnGeometry(returnFromX, senderX, returnArrowY, assignee!, fromX < toX, false, "${number}.${((dictionaryGetValueOrDefault<String, int>(blockChildCount, number, 0)) + 1).toString()}", info.to, info.from));
								built.maxReturnBottom = math.max(built.maxReturnBottom, returnArrowY + 46.0);
							}
						}
					}
				} else if (t18436_s == 2) {
					double fromX = this.position(info.from);
					double toX = this.position(info.to);
					if (info.senderDepth >= 1) {
						double occOffset = 7.0 + (((info.senderDepth - 1).toDouble()) * 7.0);
						fromX = (fromX < toX) ? (fromX + occOffset) : (fromX - occOffset);
					}
					ZenUmlParticipantGeometry? target = ListMembers.find<ZenUmlParticipantGeometry>(participants, (ZenUmlParticipantGeometry p) => p.name == info.to);
					double messageY = (target != null) ? (target!.y + 20.0) : (coord[0]!.$1 + 20.0);
					if (target != null) {
						built.creations.add(ZenUmlCreationGeometry(target!, ZenUmlMessageGeometry(fromX, toX, messageY, info.drawn.label, true, toX < fromX, number, info.from, info.to)));
					}
					double occX = toX - 7.0;
					double occY = (target != null) ? ((target!.y + 40.0) - 2.0) : (coord[0]!.$1 + 38.0);
					double occHeight = math.max((coord[0]!.$1 + coord[0]!.$2) - occY, 24.0);
					built.occurrences.add(ZenUmlOccurrenceGeometry(occX, occY, 15.0, occHeight, info.to, number));
					String? assignee = null;
					if ((assignee = info.drawn.assignmentReturn) != null) {
						double occBottom = (occY + occHeight) - 2.0;
						double rawFromX = this.position(info.from);
						bool isLtr = rawFromX < toX;
						double senderNest = (math.max(info.senderDepth - 1, 0).toDouble()) * 7.0;
						double senderX = (info.senderDepth >= 1) ? ((rawFromX + senderNest) + (isLtr ? 9.0 : (-7.0))) : rawFromX;
						double createdX = isLtr ? ((toX - 7.0) + 1.0) : ((toX + 7.0) + 1.0);
						returns.add(ZenUmlReturnGeometry(createdX, senderX, occBottom, assignee!, createdX > senderX, false, "${number}.${((dictionaryGetValueOrDefault<String, int>(blockChildCount, number, 0)) + 1).toString()}", info.to, info.from));
						built.maxReturnBottom = math.max(built.maxReturnBottom, occBottom + 46.0);
					}
				} else if (t18436_s == 5) {
					(ZenUmlFragmentGeometry, ZenUmlCommentGeometry?) t18439_t = this.buildFragment(info, coord[0]!.$1 + adjust, coord[0]!.$2, commentHeight.toDouble(), commentText);
					ZenUmlFragmentGeometry? fragment = t18439_t.$1;
					ZenUmlCommentGeometry? comment = t18439_t.$2;
					built.fragments.add(fragment!);
					if (comment != null) {
						built.comments.add(comment!);
					}
				} else if (t18436_s == 3) {
					double rawFromX = this.position(info.from);
					double rawToX = this.position(info.to);
					bool isReverse = rawToX < rawFromX;
					int fromLayers = info.senderDepth;
					double fromX;
					if (isReverse) {
						fromX = (fromLayers == 0) ? rawFromX : (((fromLayers <= 1) ? rawFromX : (rawFromX + (7.0 * ((fromLayers - 1).toDouble())))) - 7.0);
					} else {
						fromX = (rawFromX + (7.0 * (fromLayers.toDouble()))) + 1.0;
					}
					int toLayers = info.targetDepth ?? 0;
					double toX;
					if (isReverse) {
						toX = (rawToX + (7.0 * (toLayers.toDouble()))) + 1.0;
					} else {
						toX = (toLayers == 0) ? rawToX : (((toLayers <= 1) ? rawToX : (rawToX + (7.0 * ((toLayers - 1).toDouble())))) - 7.0);
					}
					double returnY = (coord[0]!.$1 + adjust) + ((coord[0]!.$2 == 0.0) ? 16.5 : 15.5);
					returns.add(ZenUmlReturnGeometry(fromX, toX, returnY, info.drawn.label, isReverse, info.isSelf, number, info.from, info.to));
					built.maxReturnBottom = math.max(built.maxReturnBottom, returnY + ((coord[0]!.$2 == 0.0) ? 45.5 : 44.5));
				} else if (t18436_s == 4) {
					built.dividers.add(ZenUmlDividerGeometry((coord[0]!.$1 + adjust) + (coord[0]!.$2 / 2.0), diagramWidth, info.drawn.label, this.fontWidth(info.drawn.label, 14.0)));
				}
			}
		}
		double MinReturnGap = 16.0;
		List<ZenUmlReturnGeometry> sorted = List.of(returns);
		JsSort.sort<ZenUmlReturnGeometry>(sorted, (ZenUmlReturnGeometry a, ZenUmlReturnGeometry b) => NumberCompare.compareToDoubleDouble(a.y, b.y).toDouble());
		for (int i = 1; i < sorted.length; i++) {
			if ((sorted[i].y - sorted[i - 1].y) < 16.0) {
				ZenUmlReturnGeometry moved = sorted[i].copy();
				moved.y = sorted[i - 1].y + 16.0;
				sorted[i] = moved;
			}
		}
		built.returns = sorted;
		List<ZenUmlOccurrenceGeometry> occurrences = built.occurrences;
		List<ZenUmlOccurrenceGeometry> shifted = <ZenUmlOccurrenceGeometry>[];
		for (int i = 0; i < occurrences.length; i++) {
			ZenUmlOccurrenceGeometry inner = occurrences[i];
			int depth = 0;
			for (int j = 0; j < occurrences.length; j++) {
				ZenUmlOccurrenceGeometry outer = occurrences[j];
				if ((((i != j) && (outer.participant == inner.participant)) && (outer.y <= inner.y)) && ((outer.y + outer.height) >= (inner.y + inner.height))) {
					depth++;
				}
			}
			if (depth > 0) {
				ZenUmlOccurrenceGeometry moved = inner.copy();
				moved.x = inner.x + ((depth.toDouble()) * 7.0);
				shifted.add(moved);
			} else {
				shifted.add(inner);
			}
		}
		occurrences.clear();
		listAddRange(occurrences, shifted);
		return built;
	}

	(ZenUmlFragmentGeometry, ZenUmlCommentGeometry?) buildFragment(ZenUmlLayoutStepStatementInfo info, double top, double height, double commentHeight, String? commentText) {
		ZenUmlStatement statement = info.statement;
		Set<String> local = this.localNames(statement, info.scope);
		(String, String) t18440_t = this.leftRight(local);
		String? left = t18440_t.$1;
		String? right = t18440_t.$2;
		(double, double) t18441_t = ZenUmlLayoutStep.border(this.frameOf(statement, info.scope));
		double border_1 = t18441_t.$1;
		double border_2 = t18441_t.$2;
		double width;
		double x;
		if ((left!.length > 0) && (right!.length > 0)) {
			double participantWidth = (this.distance(left!, right!) + this.half(left!)) + this.half(right!);
			List<ZenUmlLayoutStepOwnableMessage> messages = <ZenUmlLayoutStepOwnableMessage>[];
			this.collectMessagesZenUmlStatementZenUmlLayoutStepScopeList(statement, info.scope, messages);
			width = ((math.max(participantWidth, 100.0) + border_1) + border_2) + this.selfMessageExtra(messages, right!);
			x = this.position(left!) - this.half(left!);
		} else {
			width = math.max(100.0, this.coordinatesWidth());
			x = 0.0;
		}
		List<ZenUmlSectionGeometry> sections = <ZenUmlSectionGeometry>[];
		List<(String, List<ZenUmlStatement>?)> labels = ZenUmlLayoutStep.sectionLabels(statement);
		if (labels.length > 1) {
			double sectionY = top;
			for (int i = 0; i < labels.length; i++) {
				(String, List<ZenUmlStatement>?) t18442_t = labels[i];
				String? label = t18442_t.$1;
				List<ZenUmlStatement>? block = t18442_t.$2;
				List<(double, double)?> innerCoord = List<(double, double)?>.filled(1, null);
				if (((i > 0) && ((block != null) && (block!.length > 0))) && (dictionaryTryGetValue<ZenUmlStatement, (double, double)>(this._coordinates, block![0], innerCoord, (0.0, 0.0)))) {
					sectionY = (((innerCoord[0]!.$1 - 20.0) - 8.0) - 8.0) - 1.0;
				}
				sections.add(this.section(label!, sectionY));
			}
		}
		ZenUmlFragment? par = null;
		List<ZenUmlStatement>? inner = null;
		if ((((((par = statement is ZenUmlFragment ? statement as ZenUmlFragment : null) != null) && (par!.kind == 2)) && ((inner = par!.statements) != null)) && (inner!.length > 1)) && (sections.length == 0)) {
			ZenUmlSectionGeometry t18446_new = ZenUmlSectionGeometry();
			t18446_new.y = top;
			sections.add(t18446_new);
			for (int i = 1; i < inner!.length; i++) {
				List<(double, double)?> innerCoord = List<(double, double)?>.filled(1, null);
				if (dictionaryTryGetValue<ZenUmlStatement, (double, double)>(this._coordinates, inner![i], innerCoord, (0.0, 0.0))) {
					ZenUmlSectionGeometry t18447_new = ZenUmlSectionGeometry();
					t18447_new.y = innerCoord[0]!.$1 - 1.0;
					t18447_new.contentInsetLeft = border_1 + this.half(left!);
					sections.add(t18447_new);
				}
			}
		}
		ZenUmlFragmentGeometry fragment = ZenUmlFragmentGeometry();
		fragment.kind = info.drawn.fragmentKind!;
		fragment.label = info.drawn.label;
		fragment.labelWidth = (info.drawn.label.length > 0) ? this.fontWidth(info.drawn.label, 14.0) : null;
		fragment.x = x;
		fragment.y = top;
		fragment.width = width;
		fragment.height = height;
		fragment.headerY = (top + 1.0) + commentHeight;
		fragment.sections = sections;
		fragment.number = info.number;
		ZenUmlCommentGeometry? comment = null;
		if (commentText != null) {
			ZenUmlCommentGeometry t18448_new = ZenUmlCommentGeometry();
			t18448_new.x = x + 1.0;
			t18448_new.y = (top + 1.0) + 15.0;
			t18448_new.lines = ZenUmlText.markdownLines(commentText!);
			t18448_new.fragmentComment = true;
			comment = t18448_new;
		}
		return (fragment, comment);
	}

	static List<(String, List<ZenUmlStatement>?)> sectionLabels(ZenUmlStatement statement) {
		List<(String, List<ZenUmlStatement>?)> sections = <(String, List<ZenUmlStatement>?)>[];
		ZenUmlAlt? alt = null;
		if ((alt = statement is ZenUmlAlt ? statement as ZenUmlAlt : null) != null) {
			sections.add(("Alt", alt!.statements));
			List<ZenUmlBranch> t18449_l = alt!.elseIfs;
			int t18450_n = t18449_l.length;
			for (int t18451_i = 0; t18451_i < t18450_n; t18451_i++) {
				ZenUmlBranch branch = t18449_l[t18451_i];
				{
					sections.add(("[ ${ZenUmlData.conditionLabel(branch.condition)} ]", branch.statements));
				}
			}
			ZenUmlBranch? otherwise = null;
			if ((otherwise = alt!.else_) != null) {
				sections.add(("[else]", otherwise!.statements));
			}
		} else {
			ZenUmlTry? tcf = null;
			if ((tcf = statement is ZenUmlTry ? statement as ZenUmlTry : null) != null) {
				sections.add(("Try", tcf!.statements));
				List<ZenUmlBranch> t18453_l = tcf!.catches;
				int t18454_n = t18453_l.length;
				for (int t18455_i = 0; t18455_i < t18454_n; t18455_i++) {
					ZenUmlBranch branch = t18453_l[t18455_i];
					{
						sections.add(("catch ${ZenUmlData.parametersLabel(branch.condition)}", branch.statements));
					}
				}
				if (tcf!.finally_ != null) {
					sections.add(("finally", tcf!.finally_!));
				}
			}
		}
		return sections;
	}

	ZenUmlSectionGeometry section(String label, double y) {
		bool bracketed = ((label.length >= 2) && (label.codeUnitAt(0) == 91)) && (label.codeUnitAt(label.length - 1) == 93);
		String? t18460_c;
		if (bracketed) {
			int t18459_p = ZenUmlText.trim(chars(label), 1, label.length - 2);
			Uint16List t18456_a = chars(label);
			int t18457_o = t18459_p ~/ 67108864;
			int t18458_n = t18459_p % 67108864;
			t18460_c = String.fromCharCodes(t18456_a, t18457_o, t18457_o + t18458_n);
		} else {
			t18460_c = null;
		}
		String? inner = t18460_c;
		int space = label.indexOf(String.fromCharCode(32));
		bool split = ((space > 0) && (!label.startsWith("finally"))) && (!label.startsWith(String.fromCharCode(91)));
		ZenUmlSectionGeometry t18461_new = ZenUmlSectionGeometry();
		t18461_new.label = label;
		t18461_new.y = y;
		t18461_new.labelWidth = (label.length > 0) ? this.fontWidth(label, 14.0) : null;
		t18461_new.innerLabel = inner;
		t18461_new.innerLabelWidth = (inner == null) ? null : this.fontWidth(inner!, 14.0);
		t18461_new.keyword = split ? label.substring(0, space) : null;
		t18461_new.keywordWidth = split ? this.fontWidth(label.substring(0, space), 14.0) : null;
		t18461_new.detail = split ? label.substring(space + 1, label.length) : null;
		t18461_new.detailWidth = split ? this.fontWidth(label.substring(space + 1, label.length), 14.0) : null;
		return t18461_new;
	}
}
