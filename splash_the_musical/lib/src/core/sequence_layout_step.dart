// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayoutStep {
	static const double SequenceNumberRadius = 6.0;
	static const double CentralConnectionBaseOffset = 4.0;
	static const double CentralConnectionBidirectionalOffset = 6.0;
	late final SequenceConf _conf;
	late final ITextMeasurer _measurer;
	final Map<String, SequenceLayoutStepActorModel> _actors = <String, SequenceLayoutStepActorModel>{};
	final List<SequenceLayoutStepActivation> _activations = <SequenceLayoutStepActivation>[];
	final List<SequenceLayoutStepLoopModel> _sequenceItems = <SequenceLayoutStepLoopModel>[];
	final List<SequenceNotePlace> _notes = <SequenceNotePlace>[];
	final List<SequenceBlockPlace> _blocks = <SequenceBlockPlace>[];
	final List<SequenceBackgroundPlace> _backgrounds = <SequenceBackgroundPlace>[];
	final List<SequenceActivationPlace> _drawnActivations = <SequenceActivationPlace>[];
	late final SequencePalette _palette;
	Checkpoint _checkpoint = Checkpoint();
	final Map<String, int> _actorIndex = <String, int>{};
	double? _startX = null;
	double? _startY = null;
	double? _stopX = null;
	double? _stopY = null;
	double _verticalPos = 0.0;
	static const double HalfXHeight = 0.26416015625;
	static const double GlyphBandHeight = 44.0;
	static const double GlyphLabelGap = 6.0;
	static const double LabelLifelineGap = 6.0;
	static const double ActorTypeWidth = 36.0;
	static const double ActorGlyphTop = -5.0;
	static const double ActorGlyphBottom = 60.0;
	static const double ActorGlyphHeight = 65.0;
	static final double MaxSafeInteger = 9007199254740991.toDouble();

	SequenceLayoutStep(SequenceConf conf, ITextMeasurer measurer, SequencePalette palette, Checkpoint checkpoint) {
		this._conf = conf;
		this._measurer = measurer;
		this._palette = palette;
		this._checkpoint = checkpoint;
	}

	static SequenceLayout run(SequenceDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		SequenceDb db = SequenceDb.from(document, config.wrap ?? (config.sequence.wrap ?? false));
		String? title = document.diagramTitle ?? document.title;
		return (SequenceLayoutStep(SequenceConf.from(config), context.textMeasurer, SequencePalette(config), context.checkpoint)).draw(db, ((title ?? "").isEmpty) ? null : title!, config, context.look);
	}

	SequenceLayout draw(SequenceDb db, String? title, MermaidConfig config, LookOptions look) {
		SequenceConf conf = this._conf;
		List<SequenceDbActor> t14633_l = db.actors;
		int t14634_n = t14633_l.length;
		for (int t14635_i = 0; t14635_i < t14634_n; t14635_i++) {
			SequenceDbActor actor = t14633_l[t14635_i];
			{
				this._checkpoint.check(0, 0);
				this._actors[actor.name] = SequenceLayoutStepActorModel(actor);
			}
		}
		List<SequenceLayoutStepBoxModel> boxes = <SequenceLayoutStepBoxModel>[];
		List<SequenceDbBox> t14636_l = db.boxes;
		int t14637_n = t14636_l.length;
		for (int t14638_i = 0; t14638_i < t14637_n; t14638_i++) {
			SequenceDbBox box = t14636_l[t14638_i];
			{
				boxes.add(SequenceLayoutStepBoxModel(box));
			}
		}
		Map<SequenceDbBox, SequenceLayoutStepBoxModel> boxOf = <SequenceDbBox, SequenceLayoutStepBoxModel>{};
		List<SequenceLayoutStepBoxModel> t14639_l = boxes;
		int t14640_n = t14639_l.length;
		for (int t14641_i = 0; t14641_i < t14640_n; t14641_i++) {
			SequenceLayoutStepBoxModel box = t14639_l[t14641_i];
			{
				boxOf[box.source] = box;
			}
		}
		for (final SequenceLayoutStepActorModel actor in this._actors.values) {
			{
				SequenceDbBox? source = null;
				actor.box = ((source = actor.source.box) != null) ? (dictionaryGet<SequenceDbBox, SequenceLayoutStepBoxModel>(boxOf, source!)) : null;
			}
		}
		List<SequenceLayoutStepMessageModel> messages = <SequenceLayoutStepMessageModel>[];
		List<SequenceDbMessage> t14643_l = db.messages;
		int t14644_n = t14643_l.length;
		for (int t14645_i = 0; t14645_i < t14644_n; t14645_i++) {
			SequenceDbMessage message = t14643_l[t14645_i];
			{
				messages.add(SequenceLayoutStepMessageModel(message));
			}
		}
		Map<String, double> maxMessageWidthPerActor = this.maxMessageWidthPerActor(messages);
		conf.height = this.calculateActorMargins(maxMessageWidthPerActor, boxes);
		bool hasBoxes = boxes.length > 0;
		if (hasBoxes) {
			this.bump(conf.boxMargin);
			if (boxes.any((SequenceLayoutStepBoxModel b) => !((b.name ?? "").isEmpty))) {
				this.bump(boxes[0].textMaxHeight);
			}
		}
		List<String> actorKeys = List.of(<String>[...(this._actors.keys)]);
		if (conf.hideUnusedParticipants) {
			Set<String> used = <String>{};
			List<SequenceLayoutStepMessageModel> t14646_l = messages;
			int t14647_n = t14646_l.length;
			for (int t14648_i = 0; t14648_i < t14647_n; t14648_i++) {
				SequenceLayoutStepMessageModel message = t14646_l[t14648_i];
				{
					String? from = null;
					if ((from = message.source.from) != null) {
						used.add(from!);
					}
					String? to = null;
					if ((to = message.source.to) != null) {
						used.add(to!);
					}
				}
			}
			ListMembers.removeAll<String>(actorKeys, (String key) => !used.contains(key));
		}
		for (int i = 0; i < actorKeys.length; i++) {
			this._actorIndex[actorKeys[i]] = i;
		}
		List<SequenceLayoutStepBoxModel> drawnBoxes = this.addActorRenderingData(actorKeys, db.createdActors);
		Map<int, SequenceLayoutStepLoopWidth> loopWidths = this.calculateLoopBounds(messages);
		double sequenceIndex = 1.0;
		double sequenceIndexStep = 1.0;
		bool sequenceVisible = false;
		int index = 0;
		List<SequenceLayoutStepMessageModel> t14651_l = messages;
		int t14652_n = t14651_l.length;
		for (int t14653_i = 0; t14653_i < t14652_n; t14653_i++) {
			SequenceLayoutStepMessageModel message = t14651_l[t14653_i];
			{
				this._checkpoint.check(0, 0);
				SequenceDbMessage msg = message.source;
				int type = msg.type;
				if (type == 2) {
					this.drawNote(message);
				} else if (((type == 17) || (type == 59)) || (type == 60)) {
					this.newActivation(msg);
				} else if (type == 18) {
					this.activeEnd(msg, this._verticalPos);
				} else if (((((((type == 10) || (type == 15)) || (type == 12)) || (type == 19)) || (type == 32)) || (type == 27)) || (type == 30)) {
					this.adjustLoopHeightForWrap(loopWidths, message, conf.boxMargin, conf.boxMargin + conf.boxTextMargin, (SequenceLayoutStepMessageModel m) => this.newLoop(m, msg, null));
				} else if (((type == 13) || (type == 20)) || (type == 28)) {
					this.adjustLoopHeightForWrap(loopWidths, message, conf.boxMargin + conf.boxTextMargin, conf.boxMargin, this.addSectionToLoop);
				} else if (type == 22) {
					this.adjustLoopHeightForWrap(loopWidths, message, conf.boxMargin, conf.boxMargin, (SequenceLayoutStepMessageModel m) => this.newLoop(null, null, ((m.text ?? "").isEmpty) ? null : SequenceDb.restore(m.text)));
				} else if (type == 23) {
					SequenceLayoutStepLoopModel loop = this.endLoop();
					this._backgrounds.add(SequenceBackgroundPlace(SequenceLayoutStep.frame(loop), loop.fill));
					this.bump((loop.stopY ?? double.nan) - this._verticalPos);
				} else if ((((((type == 11) || (type == 16)) || (type == 14)) || (type == 21)) || (type == 29)) || (type == 31)) {
					SequenceLayoutStepLoopModel loop = this.endLoop();
					this._blocks.add(this.drawLoop(loop, SequenceLayoutStep.blockLabel(type), msg));
					this.bump((loop.stopY ?? double.nan) - this._verticalPos);
				} else if (type == 26) {
					double? t14654_p;
					sequenceIndex = (((t14654_p = msg.start) != null) && (t14654_p! != 0.0)) ? t14654_p! : sequenceIndex;
					double? t14655_p;
					sequenceIndexStep = (((t14655_p = msg.step) != null) && (t14655_p! != 0.0)) ? t14655_p! : sequenceIndexStep;
					sequenceVisible = msg.visible;
				} else {
					if (message.built) {
						message.startY = this._verticalPos;
						message.sequenceIndex = sequenceIndex;
						message.sequenceVisible = sequenceVisible;
						double lineY = this.boundMessage(message);
						message.lineY = lineY;
						this.adjustCreatedDestroyedData(message, lineY, index, db);
					}
				}
				if (SequenceLayoutStep.isSignal(type)) {
					sequenceIndex = MathRound.roundIn((sequenceIndex + sequenceIndexStep) * 100.0, 0, 1) / 100.0;
				}
				index++;
			}
		}
		List<SequenceActorPlace> placed = <SequenceActorPlace>[];
		List<SequenceActorDrawing> tops = <SequenceActorDrawing>[];
		List<String> t14656_l = actorKeys;
		int t14657_n = t14656_l.length;
		for (int t14658_i = 0; t14658_i < t14657_n; t14658_i++) {
			String key = t14656_l[t14658_i];
			{
				tops.add(this.drawActor(dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key), false));
			}
		}
		List<SequenceActorDrawing?> bottoms = <SequenceActorDrawing?>[];
		if (conf.mirrorActors) {
			double maxHeight = 0.0;
			this.bump(conf.boxMargin * 2.0);
			List<String> t14659_l = actorKeys;
			int t14660_n = t14659_l.length;
			for (int t14661_i = 0; t14661_i < t14660_n; t14661_i++) {
				String key = t14659_l[t14661_i];
				{
					this._checkpoint.check(0, 0);
					SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key);
					actor.stopY = actor.stopY ?? this._verticalPos;
					SequenceActorDrawing drawing = this.drawActor(actor, true);
					bottoms.add(drawing);
					maxHeight = math.max(maxHeight, actor.footerHeight);
				}
			}
			this.bump(maxHeight + conf.boxMargin);
		}
		for (int i = 0; i < actorKeys.length; i++) {
			SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, actorKeys[i]);
			SequenceActorPlace t14662_new = SequenceActorPlace(actor.name, actor.type, actor.x, actor.width, actor.height, actor.startY, actor.stopY, tops[i], conf.mirrorActors ? bottoms[i] : null);
			t14662_new.lifelineStartY = actor.lifelineStartY;
			double? t14663_p = null;
			t14662_new.lifelineEndY = conf.mirrorActors ? (actor.stopY ?? double.nan) : (((t14663_p = actor.stopY) != null) ? (t14663_p! + (actor.height / 2.0)) : 2000.0);
			t14662_new.paletteClass = this._palette.actor(i);
			placed.add(t14662_new);
		}
		List<SequenceMessagePlace> messagePlaces = <SequenceMessagePlace>[];
		List<SequenceLayoutStepMessageModel> t14664_l = messages;
		int t14665_n = t14664_l.length;
		for (int t14666_i = 0; t14666_i < t14665_n; t14666_i++) {
			SequenceLayoutStepMessageModel message = t14664_l[t14666_i];
			{
				this._checkpoint.check(0, 0);
				double? t14667_p;
				if ((t14667_p = message.lineY) != null) {
					messagePlaces.add(this.placeMessage(message, t14667_p!));
				}
			}
		}
		List<SequenceBoxPlace> boxPlaces = <SequenceBoxPlace>[];
		List<SequenceLayoutStepBoxModel> t14668_l = drawnBoxes;
		int t14669_n = t14668_l.length;
		for (int t14670_i = 0; t14670_i < t14669_n; t14670_i++) {
			SequenceLayoutStepBoxModel box = t14668_l[t14670_i];
			{
				box.height = this._verticalPos - box.y;
				this.insert(box.x, box.y, box.x + box.width, box.height);
				double padding = conf.boxMargin * 2.0;
				double startX = box.x - padding;
				double startY = box.y - (padding * 0.25);
				SequenceRect rect = SequenceRect.ofDoubleDoubleDoubleDouble(startX, startY, box.width + (2.0 * padding), box.height + (padding * 0.75));
				SequenceBoxPlace t14671_new = SequenceBoxPlace(box.name, rect, this.boxLabel(box));
				t14671_new.fill = box.source.fill;
				boxPlaces.add(t14671_new);
			}
		}
		if (hasBoxes) {
			this.bump(conf.boxMargin);
		}
		(double, double) t14672_t = this.actorsPopup(actorKeys);
		double popupWidth = t14672_t.$1;
		double popupHeight = t14672_t.$2;
		double boundsStartX = this._startX ?? 0.0;
		double boundsStartY = this._startY ?? 0.0;
		double boundsStopX = this._stopX ?? 0.0;
		double boundsStopY = this._stopY ?? 0.0;
		double height = math.max(boundsStopY - boundsStartY, popupHeight) + (2.0 * conf.diagramMarginY);
		if (conf.mirrorActors) {
			height = (height - conf.boxMargin) + conf.bottomMarginAdj;
		}
		double width = math.max(boundsStopX - boundsStartX, popupWidth) + (2.0 * conf.diagramMarginX);
		int extraVertForTitle = (title == null) ? 0 : 40;
		int extraHeightForNeoActors = ((this._actors.length > 0) && (conf.look == "neo")) ? 30 : 0;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(boundsStartX - conf.diagramMarginX, -(conf.diagramMarginY + (extraVertForTitle.toDouble())), width, (height + (extraVertForTitle.toDouble())) + (extraHeightForNeoActors.toDouble()));
		SequenceTitlePlace? titlePlace = (title == null) ? null : (SequenceTitlePlace(title!, ((boundsStopX - boundsStartX) / 2.0) - (2.0 * conf.diagramMarginX)));
		SequenceLayoutParts parts = SequenceLayoutParts(this._notes, this._blocks, this._backgrounds, this._drawnActivations, titlePlace);
		SequenceLayout t14673_new = SequenceLayout(width, height, viewBox, conf.look, placed, boxPlaces, messagePlaces, parts, SequenceStyles.styling(config, this._palette));
		t14673_new.conf = conf;
		t14673_new.cornerRadius = look.cornerRadius;
		t14673_new.shadow = look.shadow;
		t14673_new.sheen = look.sheen;
		return t14673_new;
	}

	static String blockLabel(int endType) {
		return (endType == 11) ? "loop" : ((endType == 16) ? "opt" : ((endType == 14) ? "alt" : ((endType == 21) ? "par" : ((endType == 29) ? "critical" : "break"))));
	}

	void newActivation(SequenceDbMessage msg) {
		List<SequenceLayoutStepActorModel?> actor = List<SequenceLayoutStepActorModel?>.filled(1, null);
		if ((msg.from == null) || (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, msg.from!, actor, null)))) {
			return;
		}
		int stacked = this.activationsOf(msg.from!);
		double x = (actor[0]!.x + (actor[0]!.width / 2.0)) + ((((stacked - 1).toDouble()) * this._conf.activationWidth) / 2.0);
		SequenceLayoutStepActivation t14674_new = SequenceLayoutStepActivation(msg.from!, x, x + this._conf.activationWidth);
		t14674_new.startY = this._verticalPos + 2.0;
		t14674_new.startId = msg.id;
		this._activations.add(t14674_new);
	}

	int activationsOf(String? actor) {
		int count = 0;
		List<SequenceLayoutStepActivation> t14675_l = this._activations;
		int t14676_n = t14675_l.length;
		for (int t14677_i = 0; t14677_i < t14676_n; t14677_i++) {
			SequenceLayoutStepActivation activation = t14675_l[t14677_i];
			{
				if (activation.actor == actor) {
					count++;
				}
			}
		}
		return count;
	}

	SequenceLayoutStepActivation? endActivation(String? actor) {
		int last = ListMembers.findLastIndex<SequenceLayoutStepActivation>(this._activations, (SequenceLayoutStepActivation a) => a.actor == actor);
		if (last < 0) {
			last = this._activations.length - 1;
		}
		if (last < 0) {
			return null;
		}
		SequenceLayoutStepActivation activation = this._activations[last];
		this._activations.removeAt(last);
		return activation;
	}

	void activeEnd(SequenceDbMessage msg, double verticalPos) {
		SequenceLayoutStepActivation? activation = null;
		if ((activation = this.endActivation(msg.from)) == null) {
			return;
		}
		if ((activation!.startY + 18.0) > verticalPos) {
			activation!.startY = verticalPos - 6.0;
			verticalPos += 12.0;
		}
		int level = this.activationsOf(msg.from).remainder(3);
		SequenceRect rect = SequenceRect.ofDoubleDoubleDoubleDouble(activation!.startX, activation!.startY, activation!.stopX - activation!.startX, verticalPos - activation!.startY);
		SequenceActivationPlace t14679_new = SequenceActivationPlace(activation!.actor, rect, level);
		t14679_new.startId = activation!.startId;
		t14679_new.paletteClass = this._palette.activation(dictionaryGetValueOrDefault<String, int>(this._actorIndex, activation!.actor, 0));
		this._drawnActivations.add(t14679_new);
		this.insert(activation!.startX, verticalPos - 10.0, activation!.stopX, verticalPos);
	}

	void adjustLoopHeightForWrap(Map<int, SequenceLayoutStepLoopWidth> loopWidths, SequenceLayoutStepMessageModel message, double preMargin, double postMargin, void Function(SequenceLayoutStepMessageModel) addLoop) {
		SequenceConf conf = this._conf;
		this.bump(preMargin);
		double heightAdjust = postMargin;
		List<SequenceLayoutStepLoopWidth?> loop = List<SequenceLayoutStepLoopWidth?>.filled(1, null);
		if ((message.text.length > 0) && (dictionaryTryGetValue<int, SequenceLayoutStepLoopWidth>(loopWidths, message.source.id, loop, null))) {
			message.text = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString("[${message.text}]", loop[0]!.width - (2.0 * conf.wrapPadding), conf.messageFont, this._measurer, this._checkpoint, "<br/>");
			TextDimensions dims = this.dimensions(message.text, conf.messageFont);
			heightAdjust = postMargin + math.max(dims.height, conf.labelBoxHeight);
		}
		addLoop(message);
		this.bump(heightAdjust);
	}

	void newLoop(SequenceLayoutStepMessageModel? title, SequenceDbMessage? start, String? fill) {
		SequenceLayoutStepLoopModel t14680_new = SequenceLayoutStepLoopModel(this._verticalPos);
		t14680_new.title = (title == null) ? null : title!.text;
		t14680_new.start = start;
		t14680_new.fill = fill;
		this._sequenceItems.add(t14680_new);
	}

	SequenceLayoutStepLoopModel endLoop() {
		SequenceLayoutStepLoopModel loop = this._sequenceItems[this._sequenceItems.length - 1];
		this._sequenceItems.removeAt(this._sequenceItems.length - 1);
		return loop;
	}

	void addSectionToLoop(SequenceLayoutStepMessageModel message) {
		SequenceLayoutStepLoopModel loop = this._sequenceItems[this._sequenceItems.length - 1];
		loop.sections.add(this._verticalPos);
		loop.sectionTitles.add(message);
	}

	static SequenceRect frame(SequenceLayoutStepLoopModel loop) {
		return SequenceRect.fromEdges(loop.startX ?? double.nan, loop.startY ?? double.nan, loop.stopX ?? double.nan, loop.stopY ?? double.nan);
	}

	SequenceBlockPlace drawLoop(SequenceLayoutStepLoopModel loop, String labelText, SequenceDbMessage end) {
		SequenceConf conf = this._conf;
		SequenceRect frame = SequenceLayoutStep.frame(loop);
		double labelWidth = math.max(conf.labelBoxWidth, 50.0);
		double labelHeight = conf.labelBoxHeight + (((conf.look == "neo") ? 15 : 0).toDouble());
		if ((labelHeight == 0.0) || labelHeight.isNaN) {
			labelHeight = 20.0;
		}
		double startX = loop.startX ?? double.nan;
		double stopX = loop.stopX ?? double.nan;
		double startY = loop.startY ?? double.nan;
		SequenceRect labelBox = SequenceRect.ofDoubleDoubleDoubleDouble(startX, startY, labelWidth, labelHeight);
		FontSpec font = conf.messageFont;
		List<SequenceTextLine> label = this.drawText(labelText, startX, startY + (labelHeight / 2.0), labelWidth, "middle", "middle", conf.boxTextMargin, null, font);
		List<SequenceTextLine> title = this.drawText(loop.title ?? "", (startX + (conf.labelBoxWidth / 2.0)) + ((stopX - startX) / 2.0), (startY + conf.boxMargin) + conf.boxTextMargin, null, "middle", "middle", conf.boxTextMargin, null, font);
		List<SequenceTextLine> sectionTitles = <SequenceTextLine>[];
		for (int i = 0; i < loop.sectionTitles.length; i++) {
			String text = loop.sectionTitles[i].text;
			if (text.length > 0) {
				listAddRange(sectionTitles, this.drawText(text, startX + ((stopX - startX) / 2.0), (loop.sections[i] + conf.boxMargin) + conf.boxTextMargin, null, "middle", "middle", conf.boxTextMargin, null, font));
			}
		}
		SequenceRect bounds = frame.union(labelBox);
		List<double> t14681_l = loop.sections;
		int t14682_n = t14681_l.length;
		for (int t14683_i = 0; t14683_i < t14682_n; t14683_i++) {
			double sectionY = t14681_l[t14683_i];
			{
				bounds = bounds.union(SequenceRect.fromEdges(startX, sectionY, stopX, sectionY));
			}
		}
		List<List<SequenceTextLine>?> t14684_a = <List<SequenceTextLine>?>[label, title, sectionTitles];
		int t14685_o = 0;
		int t14686_n = t14684_a.length;
		for (int t14687_i = 0; t14687_i < t14686_n; t14687_i++) {
			List<SequenceTextLine> lines = t14684_a[t14685_o + t14687_i]!;
			{
				List<SequenceTextLine> t14688_l = lines;
				int t14689_n = t14688_l.length;
				for (int t14690_i = 0; t14690_i < t14689_n; t14690_i++) {
					SequenceTextLine line = t14688_l[t14690_i];
					{
						bounds = bounds.union(line.box);
					}
				}
			}
		}
		SequenceDbMessage? start = loop.start;
		return SequenceBlockPlace(end.id, labelText, (start == null) ? 0 : start!.type, (start == null) ? "" : start!.text, frame, loop.sections, labelBox, label, title, sectionTitles, bounds);
	}

	List<SequenceTextLine> drawText(String text, double x, double y, double? width, String? anchor, String? valign, double textMargin, String? dy, FontSpec font) {
		double textHeight = 0.0;
		bool middle = false;
		String? textAnchor = anchor;
		if ((anchor != null) && (width != null)) {
			String t14691_s = anchor!;
			if ((t14691_s == "left") || (t14691_s == "start")) {
				x = SequenceLayoutStep.jsRound(x + textMargin);
				textAnchor = "start";
				middle = true;
			} else if ((t14691_s == "middle") || (t14691_s == "center")) {
				x = SequenceLayoutStep.jsRound(x + (width! / 2.0));
				textAnchor = "middle";
				middle = true;
			} else if ((t14691_s == "right") || (t14691_s == "end")) {
				x = SequenceLayoutStep.jsRound((x + width!) - textMargin);
				textAnchor = "end";
				middle = true;
			}
		}
		List<SequenceTextLine> lines = <SequenceTextLine>[];
		int i = 0;
		MermaidTextLineEnumerator t14692_e = MermaidText.splitBreaks(chars(text), 0, text.length).getEnumerator();
		while (t14692_e.moveNext()) {
			Uint16List part__a = t14692_e.current_a;
			int part__o = t14692_e.current_o;
			int part__n = t14692_e.current_n;
			{
				String line = String.fromCharCodes(part__a, part__o, part__o + part__n);
				double lineY = ((valign != null) && (textMargin > 0.0)) ? (((valign! == "top") || (valign! == "start")) ? SequenceLayoutStep.jsRound(y + textMargin) : (((valign! == "middle") || (valign! == "center")) ? SequenceLayoutStep.jsRound(y + (((2.0 * textHeight) + textMargin) / 2.0)) : (((valign! == "bottom") || (valign! == "end")) ? SequenceLayoutStep.jsRound((y + (2.0 * textHeight)) + textMargin) : y))) : y;
				double shift = (dy == "1em") ? font.size : ((textMargin == 0.0) ? ((i.toDouble()) * font.size) : 0.0);
				(double, double, double) t14693_t = this.drawnLine((line.length == 0) ? "\u200b" : line, font);
				double lineWidth = t14693_t.$1;
				double ascent = t14693_t.$2;
				double height = t14693_t.$3;
				double baseline = (lineY + shift) + (middle ? (font.size * 0.26416015625) : 0.0);
				String? t14694_s;
				double left = ((t14694_s = textAnchor) == "middle") ? (x - (lineWidth / 2.0)) : ((t14694_s == "end") ? (x - lineWidth) : x);
				lines.add(SequenceTextLine(line, x, lineY, SequenceRect.ofDoubleDoubleDoubleDouble(left, baseline - ascent, lineWidth, height)));
				if ((valign != null) && (textMargin > 0.0)) {
					textHeight += height;
				}
				i++;
			}
		}
		return lines;
	}

	void drawNote(SequenceLayoutStepMessageModel message) {
		SequenceConf conf = this._conf;
		SequenceLayoutStepNoteModel note = message.note!;
		this.bump(conf.boxMargin);
		note.startY = this._verticalPos;
		double t14695_p;
		double width = (((t14695_p = note.width) == 0.0) || t14695_p.isNaN) ? conf.width : note.width;
		List<SequenceTextLine> lines = this.drawText(note.message, note.startX, note.startY, width, conf.noteAlign, "center", conf.noteMargin, "1em", conf.noteFont);
		double linesHeight = 0.0;
		List<SequenceTextLine> t14696_l = lines;
		int t14697_n = t14696_l.length;
		for (int t14698_i = 0; t14698_i < t14697_n; t14698_i++) {
			SequenceTextLine line = t14696_l[t14698_i];
			{
				linesHeight += line.box.height;
			}
		}
		double textHeight = SequenceLayoutStep.jsRound(linesHeight);
		double height = textHeight + (2.0 * conf.noteMargin);
		this.bump(height);
		SequenceRect rect = SequenceRect.ofDoubleDoubleDoubleDouble(note.startX, note.startY, width, height);
		this.insert(note.startX, note.startY, note.startX + width, note.startY + height);
		SequenceRect bounds = rect;
		List<SequenceTextLine> t14699_l = lines;
		int t14700_n = t14699_l.length;
		for (int t14701_i = 0; t14701_i < t14700_n; t14701_i++) {
			SequenceTextLine line = t14699_l[t14701_i];
			{
				bounds = bounds.union(line.box);
			}
		}
		this._notes.add(SequenceNotePlace(message.source.id, message.source.text, rect, lines, bounds));
	}

	void adjustCreatedDestroyedData(SequenceLayoutStepMessageModel message, double lineY, int index, SequenceDb db) {
		double adjustmentFn(SequenceLayoutStepActorModel actor, double extra) {
			String t14702_p;
			return ((((((t14702_p = actor.type) == "actor") || (t14702_p == "control")) || (t14702_p == "entity")) || (t14702_p == "database")) ? 18.0 : (actor.width / 2.0)) + extra;
		}
		SequenceConf conf = this._conf;
		SequenceDbMessage msg = message.source;
		void receiver(SequenceLayoutStepActorModel actor, double adjustment) {
			if (actor.x < (dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.from!)).x) {
				this.insert(message.stopX - adjustment, message.startY, message.startX, (message.stopY + (actor.height / 2.0)) + conf.noteMargin);
				message.stopX += adjustment;
			} else {
				this.insert(message.startX, message.startY, message.stopX + adjustment, (message.stopY + (actor.height / 2.0)) + conf.noteMargin);
				message.stopX -= adjustment;
			}
		}
		void sender(SequenceLayoutStepActorModel actor, double adjustment) {
			if (actor.x < (dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.to!)).x) {
				this.insert(message.startX - adjustment, message.startY, message.stopX, (message.stopY + (actor.height / 2.0)) + conf.noteMargin);
				message.startX += adjustment;
			} else {
				this.insert(message.stopX, message.startY, message.startX + adjustment, (message.stopY + (actor.height / 2.0)) + conf.noteMargin);
				message.startX -= adjustment;
			}
		}
		Int32List created = Int32List(1);
		String? to = null;
		if ((((to = msg.to) != null) && (dictionaryTryGetValue<String, int>(db.createdActors, to!, created, 0))) && (created[0] == index)) {
			SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, to!);
			receiver(actor, adjustmentFn(actor, 3.0));
			actor.startY = lineY - (actor.height / 2.0);
			this.bump(actor.height / 2.0);
		} else {
			Int32List fromDestroyed = Int32List(1);
			String? from = null;
			if ((((from = msg.from) != null) && (dictionaryTryGetValue<String, int>(db.destroyedActors, from!, fromDestroyed, 0))) && (fromDestroyed[0] == index)) {
				SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, from!);
				if (conf.mirrorActors) {
					sender(actor, adjustmentFn(actor, 0.0));
				}
				actor.stopY = lineY - (actor.height / 2.0);
				this.bump(actor.height / 2.0);
			} else {
				Int32List toDestroyed = Int32List(1);
				String? target = null;
				if ((((target = msg.to) != null) && (dictionaryTryGetValue<String, int>(db.destroyedActors, target!, toDestroyed, 0))) && (toDestroyed[0] == index)) {
					SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, target!);
					if (conf.mirrorActors) {
						receiver(actor, adjustmentFn(actor, 3.0));
					}
					actor.stopY = lineY - (actor.height / 2.0);
					this.bump(actor.height / 2.0);
				}
			}
		}
	}

	(double, double) actorsPopup(List<String> actorKeys) {
		SequenceConf conf = this._conf;
		double maxWidth = 0.0;
		double maxHeight = 0.0;
		List<String> t14706_l = actorKeys;
		int t14707_n = t14706_l.length;
		for (int t14708_i = 0; t14708_i < t14707_n; t14708_i++) {
			String key = t14706_l[t14708_i];
			{
				this._checkpoint.check(0, 0);
				SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key);
				List<String> links = actor.source.links;
				if (links.length == 0) {
					continue;
				}
				double minMenuWidth = 0.0;
				List<String> t14709_l = links;
				int t14710_n = t14709_l.length;
				for (int t14711_i = 0; t14711_i < t14710_n; t14711_i++) {
					String label = t14709_l[t14711_i];
					{
						minMenuWidth = math.max(minMenuWidth, (this.dimensions(label, conf.actorFont).width + (2.0 * conf.wrapPadding)) + (2.0 * conf.boxMargin));
					}
				}
				double rectHeight = ((actor.type == "collections") && (conf.look == "neo")) ? (actor.height - 6.0) : actor.height;
				double menuWidth = (actor.width > minMenuWidth) ? actor.width : minMenuWidth;
				maxHeight = math.max(maxHeight, (rectHeight + 20.0) + ((30 * links.length).toDouble()));
				maxWidth = math.max(maxWidth, menuWidth + actor.x);
			}
		}
		return (maxWidth, maxHeight);
	}

	Map<String, double> maxMessageWidthPerActor(List<SequenceLayoutStepMessageModel> messages) {
		SequenceConf conf = this._conf;
		Map<String, double> widths = <String, double>{};
		void max(String? key, double width) {
			key = key ?? "undefined";
			widths[key!] = math.max(dictionaryGetValueOrDefault<String, double>(widths, key!, 0.0), width);
		}
		List<SequenceLayoutStepMessageModel> t14712_l = messages;
		int t14713_n = t14712_l.length;
		for (int t14714_i = 0; t14714_i < t14713_n; t14714_i++) {
			SequenceLayoutStepMessageModel message = t14712_l[t14714_i];
			{
				this._checkpoint.check(0, 0);
				SequenceDbMessage msg = message.source;
				List<SequenceLayoutStepActorModel?> actor = List<SequenceLayoutStepActorModel?>.filled(1, null);
				if ((((msg.to == null) || (msg.from == null)) || (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, msg.to!, actor, null)))) || (!this._actors.containsKey(msg.from!))) {
					continue;
				}
				if (((msg.placement != null) && (msg.placement! == 0)) && (actor[0]!.prevActor == null)) {
					continue;
				}
				if (((msg.placement != null) && (msg.placement! == 1)) && (actor[0]!.nextActor == null)) {
					continue;
				}
				bool isNote = msg.placement != null;
				FontSpec font = isNote ? conf.noteFont : conf.messageFont;
				String text = message.text;
				String wrapped = msg.wrap ? MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, conf.width - (2.0 * conf.wrapPadding), font, this._measurer, this._checkpoint, "<br/>") : text;
				double messageWidth = this.dimensions(wrapped, font).width + (2.0 * conf.wrapPadding);
				if ((!isNote) && (msg.from! == actor[0]!.nextActor)) {
					max(msg.to!, messageWidth);
				} else if ((!isNote) && (msg.from! == actor[0]!.prevActor)) {
					max(msg.from!, messageWidth);
				} else if ((!isNote) && (msg.from! == msg.to!)) {
					max(msg.from!, messageWidth / 2.0);
					max(msg.to!, messageWidth / 2.0);
				} else if ((msg.placement != null) && (msg.placement! == 1)) {
					max(msg.from!, messageWidth);
				} else if ((msg.placement != null) && (msg.placement! == 0)) {
					max(actor[0]!.prevActor, messageWidth);
				} else if ((msg.placement != null) && (msg.placement! == 2)) {
					if (actor[0]!.prevActor != null) {
						max(actor[0]!.prevActor!, messageWidth / 2.0);
					}
					if (actor[0]!.nextActor != null) {
						max(msg.from!, messageWidth / 2.0);
					}
				}
			}
		}
		return widths;
	}

	double calculateActorMargins(Map<String, double> actorToMessageWidth, List<SequenceLayoutStepBoxModel> boxes) {
		SequenceConf conf = this._conf;
		double maxHeight = 0.0;
		for (final SequenceLayoutStepActorModel actor in this._actors.values) {
			{
				if (actor.wrap) {
					actor.description = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(actor.description, conf.width - (2.0 * conf.wrapPadding), conf.actorFont, this._measurer, this._checkpoint, "<br/>");
				}
				TextDimensions dims = this.dimensions(actor.description, conf.actorFont);
				actor.width = actor.wrap ? conf.width : math.max(conf.width, dims.width + (2.0 * conf.wrapPadding));
				actor.textHeight = dims.height;
				actor.height = (conf.look == "neo") ? math.max(SequenceLayoutStep.actorStackHeight(dims.height), conf.height) : (actor.wrap ? math.max(dims.height, conf.height) : conf.height);
				maxHeight = math.max(maxHeight, actor.height);
			}
		}
		for (final MapEntry(key: key, value: messageWidth) in actorToMessageWidth.entries) {
			{
				List<SequenceLayoutStepActorModel?> actor = List<SequenceLayoutStepActorModel?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, key, actor, null))) {
					continue;
				}
				List<SequenceLayoutStepActorModel?> next = List<SequenceLayoutStepActorModel?>.filled(1, null);
				if ((actor[0]!.nextActor == null) || (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, actor[0]!.nextActor!, next, null)))) {
					actor[0]!.margin = math.max((messageWidth + conf.actorMargin) - (actor[0]!.width / 2.0), conf.actorMargin);
					continue;
				}
				actor[0]!.margin = math.max(((messageWidth + conf.actorMargin) - (actor[0]!.width / 2.0)) - (next[0]!.width / 2.0), conf.actorMargin);
			}
		}
		double maxBoxHeight = 0.0;
		List<SequenceLayoutStepBoxModel> t14716_l = boxes;
		int t14717_n = t14716_l.length;
		for (int t14718_i = 0; t14718_i < t14717_n; t14718_i++) {
			SequenceLayoutStepBoxModel box = t14716_l[t14718_i];
			{
				double totalWidth = 0.0;
				List<String> t14719_l = box.actorKeys;
				int t14720_n = t14719_l.length;
				for (int t14721_i = 0; t14721_i < t14720_n; t14721_i++) {
					String key = t14719_l[t14721_i];
					{
						totalWidth += (dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key)).width + (dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key)).margin;
					}
				}
				totalWidth += conf.boxMargin * 8.0;
				totalWidth -= 2.0 * conf.boxTextMargin;
				if (box.wrap && (box.name != null)) {
					box.name = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(box.name!, totalWidth - (2.0 * conf.wrapPadding), conf.messageFont, this._measurer, this._checkpoint, "<br/>");
				}
				TextDimensions dims = this.dimensions(box.name ?? "", conf.messageFont);
				maxBoxHeight = math.max(dims.height, maxBoxHeight);
				double minWidth = math.max(totalWidth, dims.width + (2.0 * conf.wrapPadding));
				box.margin = conf.boxTextMargin;
				if (totalWidth < minWidth) {
					box.margin += (minWidth - totalWidth) / 2.0;
				}
			}
		}
		List<SequenceLayoutStepBoxModel> t14722_l = boxes;
		int t14723_n = t14722_l.length;
		for (int t14724_i = 0; t14724_i < t14723_n; t14724_i++) {
			SequenceLayoutStepBoxModel box = t14722_l[t14724_i];
			{
				box.textMaxHeight = maxBoxHeight;
			}
		}
		return math.max(maxHeight, conf.height);
	}

	List<SequenceLayoutStepBoxModel> addActorRenderingData(List<String> actorKeys, Map<String, int> createdActors) {
		SequenceConf conf = this._conf;
		List<SequenceLayoutStepBoxModel> drawn = <SequenceLayoutStepBoxModel>[];
		double prevWidth = 0.0;
		double prevMargin = 0.0;
		SequenceLayoutStepBoxModel? prevBox = null;
		double maxHeight = 0.0;
		List<String> t14725_l = actorKeys;
		int t14726_n = t14725_l.length;
		for (int t14727_i = 0; t14727_i < t14726_n; t14727_i++) {
			String key = t14725_l[t14727_i];
			{
				this._checkpoint.check(0, 0);
				SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, key);
				SequenceLayoutStepBoxModel? box = actor.box;
				if ((prevBox != null) && (prevBox! != box)) {
					drawn.add(prevBox!);
					prevMargin += conf.boxMargin + prevBox!.margin;
				}
				if ((box != null) && (box! != prevBox)) {
					box!.x = prevWidth + prevMargin;
					box!.y = 0.0;
					prevMargin += box!.margin;
				}
				double t14728_p;
				actor.width = math.max((((t14728_p = actor.width) == 0.0) || t14728_p.isNaN) ? conf.width : actor.width, conf.width);
				double t14729_p;
				actor.height = math.max((((t14729_p = actor.height) == 0.0) || t14729_p.isNaN) ? conf.height : actor.height, conf.height);
				double t14730_p;
				actor.margin = (((t14730_p = actor.margin) == 0.0) || t14730_p.isNaN) ? conf.actorMargin : actor.margin;
				maxHeight = math.max(maxHeight, actor.height);
				Int32List created = Int32List(1);
				if ((dictionaryTryGetValue<String, int>(createdActors, actor.name, created, 0)) && (created[0] != 0)) {
					prevMargin += actor.width / 2.0;
				}
				actor.x = prevWidth + prevMargin;
				actor.startY = this._verticalPos;
				this.insert(actor.x, 0.0, actor.x + actor.width, actor.height);
				prevWidth += actor.width + prevMargin;
				if (actor.box != null) {
					actor.box!.width = (prevWidth + box!.margin) - actor.box!.x;
				}
				prevMargin = actor.margin;
				prevBox = actor.box;
			}
		}
		if (prevBox != null) {
			drawn.add(prevBox!);
		}
		this.bump(maxHeight);
		return drawn;
	}

	Map<int, SequenceLayoutStepLoopWidth> calculateLoopBounds(List<SequenceLayoutStepMessageModel> messages) {
		SequenceConf conf = this._conf;
		Map<int, SequenceLayoutStepLoopWidth> loops = <int, SequenceLayoutStepLoopWidth>{};
		List<SequenceLayoutStepLoopWidth> stack_ = <SequenceLayoutStepLoopWidth>[];
		List<SequenceLayoutStepMessageModel> t14731_l = messages;
		int t14732_n = t14731_l.length;
		for (int t14733_i = 0; t14733_i < t14732_n; t14733_i++) {
			SequenceLayoutStepMessageModel message = t14731_l[t14733_i];
			{
				this._checkpoint.check(0, 0);
				SequenceDbMessage msg = message.source;
				int t14734_s = msg.type;
				if (((((((t14734_s == 10) || (t14734_s == 12)) || (t14734_s == 15)) || (t14734_s == 19)) || (t14734_s == 32)) || (t14734_s == 27)) || (t14734_s == 30)) {
					stack_.add(SequenceLayoutStepLoopWidth(msg.id));
				} else if (((t14734_s == 13) || (t14734_s == 20)) || (t14734_s == 28)) {
					if ((msg.text.length > 0) && (stack_.length > 0)) {
						loops[stack_[stack_.length - 1].id] = stack_[stack_.length - 1];
						loops[msg.id] = stack_[stack_.length - 1];
					}
				} else if ((((((t14734_s == 11) || (t14734_s == 14)) || (t14734_s == 16)) || (t14734_s == 21)) || (t14734_s == 29)) || (t14734_s == 31)) {
					if (stack_.length > 0) {
						loops[stack_[stack_.length - 1].id] = stack_[stack_.length - 1];
						stack_.removeAt(stack_.length - 1);
					}
				} else if (t14734_s == 17) {
					List<SequenceLayoutStepActorModel?> actor = List<SequenceLayoutStepActorModel?>.filled(1, null);
					if ((msg.from != null) && (dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, msg.from!, actor, null))) {
						int stacked = this.activationsOf(msg.from!);
						double x = (actor[0]!.x + (actor[0]!.width / 2.0)) + ((((stacked - 1).toDouble()) * conf.activationWidth) / 2.0);
						this._activations.add(SequenceLayoutStepActivation(msg.from!, x, x + conf.activationWidth));
					}
				} else if (t14734_s == 18) {
					this.endActivation(msg.from);
				}
				if (msg.placement != null) {
					SequenceLayoutStepNoteModel note = this.buildNoteModel(message);
					message.note = note;
					List<SequenceLayoutStepLoopWidth> t14735_l = stack_;
					int t14736_n = t14735_l.length;
					for (int t14737_i = 0; t14737_i < t14736_n; t14737_i++) {
						SequenceLayoutStepLoopWidth current = t14735_l[t14737_i];
						{
							current.from = math.min(current.from, note.startX);
							current.to = math.max(current.to, note.startX + note.width);
							current.width = math.max(current.width, (current.from - current.to).abs()) - conf.labelBoxWidth;
						}
					}
				} else if (SequenceLayoutStep.isSignal(msg.type)) {
					this.buildMessageModel(message);
					if (SequenceLayoutStep.isTruthy(message.startX) && SequenceLayoutStep.isTruthy(message.stopX)) {
						List<SequenceLayoutStepLoopWidth> t14738_l = stack_;
						int t14739_n = t14738_l.length;
						for (int t14740_i = 0; t14740_i < t14739_n; t14740_i++) {
							SequenceLayoutStepLoopWidth current = t14738_l[t14740_i];
							{
								if (message.startX == message.stopX) {
									SequenceLayoutStepActorModel from = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.from!);
									SequenceLayoutStepActorModel to = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.to!);
									current.from = math.min(math.min(from.x - (message.width / 2.0), from.x - (from.width / 2.0)), current.from);
									current.to = math.max(math.max(to.x + (message.width / 2.0), to.x + (from.width / 2.0)), current.to);
									current.width = math.max(current.width, (current.to - current.from).abs()) - conf.labelBoxWidth;
								} else {
									current.from = math.min(message.startX, current.from);
									current.to = math.max(message.stopX, current.to);
									current.width = math.max(current.width, message.width) - conf.labelBoxWidth;
								}
							}
						}
					}
				}
			}
		}
		this._activations.clear();
		return loops;
	}

	static bool isTruthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	SequenceLayoutStepNoteModel buildNoteModel(SequenceLayoutStepMessageModel message) {
		SequenceConf conf = this._conf;
		SequenceDbMessage msg = message.source;
		SequenceLayoutStepActorModel from = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.from!);
		SequenceLayoutStepActorModel to = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, msg.to!);
		double startX = from.x;
		double stopX = to.x;
		String text = message.text;
		FontSpec font = conf.noteFont;
		bool shouldWrap = msg.wrap && (text.length > 0);
		TextDimensions dims = this.dimensions(shouldWrap ? MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, conf.width, font, this._measurer, this._checkpoint, "<br/>") : text, font);
		SequenceLayoutStepNoteModel note = SequenceLayoutStepNoteModel();
		note.width = shouldWrap ? conf.width : math.max(conf.width, dims.width + (2.0 * conf.noteMargin));
		note.startX = from.x;
		note.message = text;
		if ((msg.placement != null) && (msg.placement! == 1)) {
			note.width = shouldWrap ? math.max(conf.width, dims.width) : math.max((from.width / 2.0) + (to.width / 2.0), dims.width + (2.0 * conf.noteMargin));
			note.startX = startX + ((from.width + conf.actorMargin) / 2.0);
		} else if ((msg.placement != null) && (msg.placement! == 0)) {
			note.width = shouldWrap ? math.max(conf.width, dims.width + (2.0 * conf.noteMargin)) : math.max((from.width / 2.0) + (to.width / 2.0), dims.width + (2.0 * conf.noteMargin));
			note.startX = (startX - note.width) + ((from.width - conf.actorMargin) / 2.0);
		} else if (msg.to == msg.from) {
			dims = this.dimensions(shouldWrap ? MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, math.max(conf.width, from.width), font, this._measurer, this._checkpoint, "<br/>") : text, font);
			note.width = shouldWrap ? math.max(conf.width, from.width) : math.max(math.max(from.width, conf.width), dims.width + (2.0 * conf.noteMargin));
			note.startX = startX + ((from.width - note.width) / 2.0);
		} else {
			note.width = ((startX + (from.width / 2.0)) - (stopX + (to.width / 2.0))).abs() + conf.actorMargin;
			note.startX = (startX < stopX) ? ((startX + (from.width / 2.0)) - (conf.actorMargin / 2.0)) : ((stopX + (to.width / 2.0)) - (conf.actorMargin / 2.0));
		}
		if (shouldWrap) {
			note.message = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, note.width - (2.0 * conf.wrapPadding), font, this._measurer, this._checkpoint, "<br/>");
		}
		return note;
	}

	(double, double) activationBounds(String name) {
		SequenceLayoutStepActorModel actor = dictionaryGet<String, SequenceLayoutStepActorModel>(this._actors, name);
		double center = actor.x + (actor.width / 2.0);
		double left = center - 1.0;
		double right = center + 1.0;
		List<SequenceLayoutStepActivation> t14741_l = this._activations;
		int t14742_n = t14741_l.length;
		for (int t14743_i = 0; t14743_i < t14742_n; t14743_i++) {
			SequenceLayoutStepActivation activation = t14741_l[t14743_i];
			{
				if (activation.actor == name) {
					left = math.min(left, activation.startX);
					right = math.max(right, activation.stopX);
				}
			}
		}
		return (left, right);
	}

	void buildMessageModel(SequenceLayoutStepMessageModel message) {
		SequenceConf conf = this._conf;
		SequenceDbMessage msg = message.source;
		int type = msg.type;
		(double, double) t14744_t = this.activationBounds(msg.from!);
		double fromLeft = t14744_t.$1;
		double fromRight = t14744_t.$2;
		(double, double) t14745_t = this.activationBounds(msg.to!);
		double toLeft = t14745_t.$1;
		double toRight = t14745_t.$2;
		bool isArrowToRight = fromLeft <= toLeft;
		double adjust(double value) => isArrowToRight ? (-value) : value;
		double startX = isArrowToRight ? fromRight : fromLeft;
		double stopX = isArrowToRight ? toLeft : toRight;
		bool bidirectional = (type == 33) || (type == 34);
		if (conf.look == "neo") {
			double offset = 3.0;
			if (type != 5) {
				stopX += isArrowToRight ? (-3.0) : 3.0;
			}
			if (bidirectional) {
				startX += isArrowToRight ? 3.0 : (-3.0);
			}
		}
		startX += SequenceLayoutStep.centralConnectionOffset(msg, isArrowToRight);
		bool isArrowToActivation = (toLeft - toRight).abs() > 2.0;
		if (msg.from == msg.to) {
			stopX = startX;
		} else {
			if (msg.activate && (!isArrowToActivation)) {
				stopX += adjust((conf.activationWidth / 2.0) - 1.0);
			}
			if (!SequenceLayoutStep.isUnshortened(type)) {
				stopX += adjust(3.0);
			}
			if ((((((type == 33) || (type == 34)) || (type == 55)) || (type == 56)) || (type == 45)) || (type == 46)) {
				startX -= adjust(3.0);
			}
		}
		double boundedWidth = (startX - stopX).abs();
		if (msg.wrap && (message.text.length > 0)) {
			message.text = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(message.text, math.max(boundedWidth + (2.0 * conf.wrapPadding), conf.width), conf.messageFont, this._measurer, this._checkpoint, "<br/>");
		}
		double textWidth = msg.wrap ? 0.0 : (this.dimensions(message.text, conf.messageFont).width + (2.0 * conf.wrapPadding));
		message.width = math.max(math.max(textWidth, boundedWidth + (2.0 * conf.wrapPadding)), conf.width);
		message.startX = startX;
		message.stopX = stopX;
		message.fromBounds = math.min(math.min(fromLeft, fromRight), math.min(toLeft, toRight));
		message.toBounds = math.max(math.max(fromLeft, fromRight), math.max(toLeft, toRight));
		message.built = true;
	}

	double boundMessage(SequenceLayoutStepMessageModel message) {
		SequenceConf conf = this._conf;
		this.bump(10.0);
		int lines = 0;
		MermaidTextLineEnumerator t14746_e = MermaidText.splitBreaks(chars(message.text), 0, message.text.length).getEnumerator();
		while (t14746_e.moveNext()) {
			Uint16List __a = t14746_e.current_a;
			int __o = t14746_e.current_o;
			int __n = t14746_e.current_n;
			{
				lines++;
			}
		}
		TextDimensions dims = this.dimensions(message.text, conf.messageFont);
		double lineHeight = dims.height / (lines.toDouble());
		message.height += lineHeight;
		this.bump(lineHeight);
		double totalOffset = dims.height - 10.0;
		double lineStartY;
		if (message.startX == message.stopX) {
			lineStartY = this._verticalPos + totalOffset;
			if (!conf.rightAngles) {
				totalOffset += conf.boxMargin;
				lineStartY = this._verticalPos + totalOffset;
			}
			totalOffset += 30.0;
			double dx = math.max(dims.width / 2.0, conf.width / 2.0);
			this.insert(message.startX - dx, (this._verticalPos - 10.0) + totalOffset, message.stopX + dx, (this._verticalPos + 30.0) + totalOffset);
		} else {
			totalOffset += conf.boxMargin;
			lineStartY = this._verticalPos + totalOffset;
			this.insert(message.startX, lineStartY - 10.0, message.stopX, lineStartY);
		}
		this.bump(totalOffset);
		message.height += totalOffset;
		message.stopY = message.startY + message.height;
		this.insert(message.fromBounds, message.startY, message.toBounds, message.stopY);
		return lineStartY;
	}

	SequenceMessagePlace placeMessage(SequenceLayoutStepMessageModel message, double lineY) {
		SequenceConf conf = this._conf;
		SequenceDbMessage msg = message.source;
		int type = msg.type;
		double startX = message.startX;
		double stopX = message.stopX;
		FontSpec font = conf.messageFont;
		TextDimensions dims = this.dimensions(message.text, font);
		double textX = math.min(startX, stopX);
		double textWidth = (stopX - startX).abs();
		String t14747_s;
		(double, int) t14748_t = (((t14747_s = conf.messageAlign) == "left") || (t14747_s == "start")) ? (SequenceLayoutStep.jsRound(textX + conf.wrapPadding), -1) : (((t14747_s == "right") || (t14747_s == "end")) ? (SequenceLayoutStep.jsRound((textX + textWidth) - conf.wrapPadding), 1) : (((t14747_s == "middle") || (t14747_s == "center")) ? (SequenceLayoutStep.jsRound(textX + (textWidth / 2.0)), 0) : (textX, -1)));
		double anchorX = t14748_t.$1;
		int anchor = t14748_t.$2;
		List<SequenceTextLine> text = <SequenceTextLine>[];
		double textY = message.startY + 10.0;
		double drawnHeight = 0.0;
		MermaidTextLineEnumerator t14749_e = MermaidText.splitBreaks(chars(message.text), 0, message.text.length).getEnumerator();
		while (t14749_e.moveNext()) {
			Uint16List line_a = t14749_e.current_a;
			int line_o = t14749_e.current_o;
			int line_n = t14749_e.current_n;
			{
				double y = SequenceLayoutStep.jsRound(textY + (((2.0 * drawnHeight) + conf.wrapPadding) / 2.0));
				SequenceRect box = this.messageTextBox(String.fromCharCodes(line_a, line_o, line_o + line_n), anchorX, y, anchor, font);
				text.add(SequenceTextLine(String.fromCharCodes(line_a, line_o, line_o + line_n), anchorX, y, box));
				drawnHeight += box.height;
			}
		}
		bool visible = message.sequenceVisible || conf.showSequenceNumbers;
		bool reverse = SequenceLayoutStep.isReverse(type);
		bool bidirectional = (type == 33) || (type == 34);
		bool central = msg.centralConnection != 0;
		int t14750_p;
		bool centralAtSource = ((t14750_p = msg.centralConnection) == 61) || (t14750_p == 60);
		SequenceRect lineBox = SequenceRect();
		String? selfPath = null;
		double x1 = startX;
		double x2 = stopX;
		if (startX == stopX) {
			double lineStartX = startX + (((visible && (reverse || bidirectional)) ? 10 : 0).toDouble());
			double rightX = startX + math.max(conf.width / 2.0, dims.width / 2.0);
			lineBox = conf.rightAngles ? SequenceRect.fromEdges(math.min(lineStartX, startX), lineY, math.max(lineStartX, rightX), lineY + 25.0) : SequenceLayoutStep.cubicBounds(lineStartX, lineY, lineStartX + 60.0, lineY - 10.0, startX + 60.0, lineY + 30.0, startX, lineY + 20.0);
			selfPath = conf.rightAngles ? "M  ${SequenceLayoutStep.n(lineStartX)},${SequenceLayoutStep.n(lineY)} H ${SequenceLayoutStep.n(rightX)} V ${SequenceLayoutStep.n(lineY + 25.0)} H ${SequenceLayoutStep.n(startX)}" : "M ${SequenceLayoutStep.n(lineStartX)},${SequenceLayoutStep.n(lineY)} C ${SequenceLayoutStep.n(lineStartX + 60.0)},${SequenceLayoutStep.n(lineY - 10.0)} ${SequenceLayoutStep.n(startX + 60.0)},${SequenceLayoutStep.n(lineY + 30.0)} ${SequenceLayoutStep.n(startX)},${SequenceLayoutStep.n(lineY + 20.0)}";
		} else {
			if (visible) {
				if (bidirectional) {
					x1 = (startX < stopX) ? (startX + 12.0) : (((startX - 6.0) + ((central ? (-5) : 0).toDouble())) + (centralAtSource ? (-7.5) : 0.0));
				} else if (reverse) {
					if (stopX > startX) {
						x2 = stopX - 12.0;
					} else {
						x2 = stopX - 6.0;
						x1 += centralAtSource ? (-7.5) : 0.0;
					}
					x2 += (central ? 15 : 0).toDouble();
				} else {
					x1 = startX + 6.0;
				}
			}
			lineBox = SequenceRect.fromEdges(math.min(x1, x2), lineY, math.max(x1, x2), lineY);
		}
		bool leftToRight = startX <= stopX;
		double numberX = (startX == stopX) ? (message.fromBounds + 1.0) : (reverse ? (leftToRight ? (message.toBounds - 1.0) : (message.fromBounds + 1.0)) : (leftToRight ? (message.fromBounds + 1.0) : (message.toBounds - 1.0)));
		SequenceMessagePlace t14751_new = SequenceMessagePlace(msg.id, msg.from!, msg.to!, type, startX, stopX, lineY, lineBox, text, visible ? message.sequenceIndex : null);
		t14751_new.x1 = x1;
		t14751_new.x2 = x2;
		t14751_new.selfPath = selfPath;
		t14751_new.numberX = numberX;
		t14751_new.centralCircles = this.centralCircles(msg, message.sequenceVisible, reverse);
		return t14751_new;
	}

	List<double> centralCircles(SequenceDbMessage msg, bool numbered, bool reverse) {
		List<SequenceLayoutStepActorModel?> from = List<SequenceLayoutStepActorModel?>.filled(1, null);
		List<SequenceLayoutStepActorModel?> to = List<SequenceLayoutStepActorModel?>.filled(1, null);
		if (((((msg.centralConnection == 0) || (msg.from == null)) || (msg.to == null)) || (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, msg.from!, from, null)))) || (!(dictionaryTryGetValue<String, SequenceLayoutStepActorModel>(this._actors, msg.to!, to, null)))) {
			return <double>[];
		}
		double CircleOffset = 16.5;
		double fromCenter = from[0]!.x + (from[0]!.width / 2.0);
		double toCenter = to[0]!.x + (to[0]!.width / 2.0);
		bool leftToRight = fromCenter <= toCenter;
		double offset(bool reversed) => (leftToRight ? 16.5 : (-16.5)) * ((reversed ? (-1) : 1).toDouble());
		if (numbered) {
			int t14752_s = msg.centralConnection;
			if ((t14752_s == 59) && reverse) {
				toCenter += offset(true);
			} else if ((t14752_s == 60) && (!reverse)) {
				fromCenter += offset(false);
			} else if (t14752_s == 61) {
				if (reverse) {
					toCenter += offset(true);
				} else {
					fromCenter += offset(false);
				}
			}
		}
		int t14753_s;
		return ((t14753_s = msg.centralConnection) == 59) ? (<double>[toCenter]) : ((t14753_s == 60) ? (<double>[fromCenter]) : ((t14753_s == 61) ? (<double>[fromCenter, toCenter]) : (<double>[])));
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}

	SequenceRect messageTextBox(String line, double x, double y, int anchor, FontSpec font) {
		(double, double, double) t14754_t = this.drawnLine((line.length == 0) ? "\u200b" : line, font);
		double width = t14754_t.$1;
		double ascent = t14754_t.$2;
		double height = t14754_t.$3;
		double baseline = (y + font.size) + (font.size * 0.26416015625);
		double left = (anchor == 0) ? (x - (width / 2.0)) : ((anchor == 1) ? (x - width) : x);
		return SequenceRect.ofDoubleDoubleDoubleDouble(left, baseline - ascent, width, height);
	}

	(double, double, double) drawnLine(String line, FontSpec font) {
		String shown = FlowchartLabels.htmlTextOf(SequenceDb.restore(line));
		TextMetrics metrics = this._measurer.measure(chars(shown), 0, shown.length, font);
		double ascent = SequenceLayoutStep.jsRound(metrics.ascent);
		return ((metrics.width * 64.0).ceilToDouble() / 64.0, ascent, ascent + SequenceLayoutStep.jsRound(metrics.descent));
	}

	List<SequenceTextLine> byTspan(String content, double x, double y, double width, double height) {
		FontSpec font = this._conf.actorFont;
		List<String> lines = <String>[];
		MermaidTextLineEnumerator t14755_e = MermaidText.splitBreaks(chars(content), 0, content.length).getEnumerator();
		while (t14755_e.moveNext()) {
			Uint16List line_a = t14755_e.current_a;
			int line_o = t14755_e.current_o;
			int line_n = t14755_e.current_n;
			{
				lines.add(String.fromCharCodes(line_a, line_o, line_o + line_n));
			}
		}
		List<SequenceTextLine> result = <SequenceTextLine>[];
		double centerX = x + (width / 2.0);
		for (int i = 0; i < lines.length; i++) {
			double dy = ((i.toDouble()) * font.size) - ((font.size * ((lines.length - 1).toDouble())) / 2.0);
			double lineY = y + (height / 2.0);
			(double, double, double) t14756_t = this.drawnLine(lines[i], font);
			double boxWidth = t14756_t.$1;
			double boxHeight = t14756_t.$3;
			SequenceRect box = SequenceRect.ofDoubleDoubleDoubleDouble(centerX - (boxWidth / 2.0), (lineY + dy) - (boxHeight / 2.0), boxWidth, boxHeight);
			SequenceTextLine t14757_new = SequenceTextLine(lines[i], centerX, lineY + dy, box);
			t14757_new.dy = dy;
			result.add(t14757_new);
		}
		return result;
	}

	List<SequenceTextLine> boxLabel(SequenceLayoutStepBoxModel box) {
		return ((box.name ?? "").isEmpty) ? (<SequenceTextLine>[]) : this.byTspan(box.name!, box.x, (box.y + this._conf.boxTextMargin) + (box.textMaxHeight / 2.0), box.width, 0.0);
	}

	SequenceActorDrawing drawActor(SequenceLayoutStepActorModel actor, bool footer) {
		SequenceConf conf = this._conf;
		bool neo = conf.look == "neo";
		double actorY = footer ? actor.stopY! : actor.startY;
		double center = actor.x + (actor.width / 2.0);
		double x = actor.x;
		double width = actor.width;
		double height = actor.height;
		double glyphBottom = 0.0;
		double labelCenter = 0.0;
		if (neo) {
			if (footer) {
				glyphBottom = (actorY + 6.0) + 44.0;
				labelCenter = (glyphBottom + 6.0) + (actor.textHeight / 2.0);
			} else {
				double lifelineStart = actorY + height;
				labelCenter = (lifelineStart - 6.0) - (actor.textHeight / 2.0);
				glyphBottom = ((lifelineStart - 6.0) - actor.textHeight) - 6.0;
			}
		}
		if (!footer) {
			String t14758_s;
			actor.lifelineStartY = (((identical(t14758_s = actor.type, t14758_s)) || true) && neo) ? (actorY + height) : (((t14758_s == "control") || (t14758_s == "entity")) ? (actorY + 75.0) : (((t14758_s == "boundary") || (t14758_s == "actor")) ? (actorY + 80.0) : ((t14758_s == "database") ? ((actorY + height) + (2.0 * conf.boxTextMargin)) : (actorY + height))));
		}
		SequenceRect shape = SequenceRect();
		List<SequenceTextLine> label;
		double shift = 0.0;
		String t14759_s = actor.type;
		if (t14759_s == "actor") {
			double scale = neo ? 0.676923076923077 : 1.0;
			double gy(double offset) => neo ? (glyphBottom - ((60.0 - offset) * scale)) : (actorY + offset);
			shape = SequenceRect.fromEdges(center - (18.0 * scale), gy(10.0) - (15.0 * scale), center + (18.0 * scale), gy(60.0));
			if (!neo) {
				actor.height = 65.0;
			}
			label = this.byTspan(actor.description, x, neo ? (labelCenter - (actor.height / 2.0)) : (actorY + 35.0), width, actor.height);
			actor.footerHeight = actor.height;
		} else if (t14759_s == "boundary") {
			double radius = 22.0;
			double iconCenterY = neo ? (glyphBottom - 22.0) : (actorY + 12.0);
			shape = SequenceRect.fromEdges(center - 55.0, iconCenterY - 22.0, center + 22.0, iconCenterY + 22.0);
			if (!neo) {
				actor.height = shape.height + conf.labelBoxHeight;
			}
			label = this.byTspan(actor.description, x, neo ? (labelCenter - (height / 2.0)) : (actorY + 15.0), width, height);
			shift = neo ? 0.0 : 21.0;
			actor.footerHeight = actor.height;
		} else if (t14759_s == "control") {
			double r = 22.0;
			double cy = neo ? (glyphBottom - 22.0) : (actorY + 32.0);
			shape = SequenceRect.fromEdges(center - 22.0, cy - 22.0, center + 22.0, cy + 22.0);
			if (!neo) {
				actor.height = shape.height + (2.0 * conf.labelBoxHeight);
			}
			label = this.byTspan(actor.description, x, neo ? (labelCenter - (height / 2.0)) : ((actorY + 22.0) + ((footer ? 5 : 12).toDouble())), width, height);
			actor.footerHeight = actor.height;
		} else if (t14759_s == "entity") {
			double r = 22.0;
			double cy = neo ? (glyphBottom - 22.0) : (actorY + ((footer ? 10 : 25).toDouble()));
			shape = SequenceRect.fromEdges(center - 22.0, cy - 22.0, center + 22.0, cy + 22.0);
			if (!neo) {
				actor.height = shape.height + conf.labelBoxHeight;
			}
			label = this.byTspan(actor.description, x, neo ? (labelCenter - (height / 2.0)) : (actorY + ((footer ? 15 : 30).toDouble())), width, height);
			shift = neo ? 0.0 : (footer ? 22.0 : 6.0);
			actor.footerHeight = actor.height;
		} else if (t14759_s == "database") {
			double w = width / 3.0;
			double rx = w / 2.0;
			double ry = rx / (2.5 + (w / 50.0));
			double h = neo ? 44.0 : (width / 3.0);
			double cylinderY = neo ? ((glyphBottom - h) - ry) : actorY;
			shape = SequenceRect.fromEdges(x + w, cylinderY + ry, x + (2.0 * w), (cylinderY + h) + ry);
			label = this.byTspan(actor.description, x, neo ? (labelCenter - (height / 2.0)) : (actorY + 35.0), width, height);
			if (!neo) {
				actor.height = h + conf.labelBoxHeight;
			}
			actor.footerHeight = actor.height;
		} else if (t14759_s == "collections") {
			{
				double offset = 6.0;
				double rectHeight = neo ? (height - 6.0) : height;
				shape = SequenceRect.ofDoubleDoubleDoubleDouble(x, actorY, width, rectHeight);
				label = this.byTspan(actor.description, x - 6.0, actorY + 6.0, width, rectHeight);
				actor.footerHeight = neo ? height : rectHeight;
				SequenceActorDrawing drawing = SequenceActorDrawing(shape, SequenceLayoutStep.union(shape.union(SequenceRect.ofDoubleDoubleDoubleDouble(x - 6.0, actorY + 6.0, width, rectHeight)), label), label);
				return drawing;
			}
		} else if (t14759_s == "queue") {
			shape = SequenceRect.ofDoubleDoubleDoubleDouble(x, actorY, width, height);
			label = this.byTspan(actor.description, x, actorY, width, height);
			actor.footerHeight = height;
		} else {
			shape = SequenceRect.ofDoubleDoubleDoubleDouble(x, actorY, width, height);
			label = this.byTspan(actor.description, x, actorY, width, height);
			actor.footerHeight = height;
		}
		SequenceRect bounds = SequenceLayoutStep.union(shape, label);
		if (shift != 0.0) {
			SequenceRect t14760_new = shape.copy();
			t14760_new.y = shape.y + shift;
			shape = t14760_new;
			SequenceRect t14761_new = bounds.copy();
			t14761_new.y = bounds.y + shift;
			bounds = t14761_new;
			List<SequenceTextLine> shifted = <SequenceTextLine>[];
			List<SequenceTextLine> t14762_l = label;
			int t14763_n = t14762_l.length;
			for (int t14764_i = 0; t14764_i < t14763_n; t14764_i++) {
				SequenceTextLine line = t14762_l[t14764_i];
				{
					SequenceRect box = line.box.copy();
					box.y = line.box.y + shift;
					SequenceTextLine moved = line.copy();
					moved.y = line.y + shift;
					moved.box = box;
					shifted.add(moved);
				}
			}
			label = shifted;
		}
		return SequenceActorDrawing(shape, bounds, label);
	}

	static SequenceRect union(SequenceRect shape, List<SequenceTextLine> label) {
		SequenceRect bounds = shape;
		List<SequenceTextLine> t14765_l = label;
		int t14766_n = t14765_l.length;
		for (int t14767_i = 0; t14767_i < t14766_n; t14767_i++) {
			SequenceTextLine line = t14765_l[t14767_i];
			{
				if ((line.box.width > 0.0) || (line.box.height > 0.0)) {
					bounds = bounds.union(line.box);
				}
			}
		}
		return bounds;
	}

	static SequenceRect cubicBounds(double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3) {
		(double, double) t14768_t = SequenceLayoutStep.cubicExtent(x0, x1, x2, x3);
		double minX = t14768_t.$1;
		double maxX = t14768_t.$2;
		(double, double) t14769_t = SequenceLayoutStep.cubicExtent(y0, y1, y2, y3);
		double minY = t14769_t.$1;
		double maxY = t14769_t.$2;
		return SequenceRect.fromEdges(minX, minY, maxX, maxY);
	}

	static (double, double) cubicExtent(double p0, double p1, double p2, double p3) {
		double min = math.min(p0, p3);
		double max = math.max(p0, p3);
		void at(double t) {
			if ((t > 0.0) && (t < 1.0)) {
				double u = 1.0 - t;
				double value = (((((u * u) * u) * p0) + ((((3.0 * u) * u) * t) * p1)) + ((((3.0 * u) * t) * t) * p2)) + (((t * t) * t) * p3);
				min = math.min(min, value);
				max = math.max(max, value);
			}
		}
		double a = (((-p0) + (3.0 * p1)) - (3.0 * p2)) + p3;
		double b = 2.0 * ((p0 - (2.0 * p1)) + p2);
		double c = p1 - p0;
		if (a.abs() < 1E-12) {
			if (b.abs() > 1E-12) {
				at((-c) / b);
			}
		} else {
			double discriminant = (b * b) - ((4.0 * a) * c);
			if (discriminant >= 0.0) {
				double root = math.sqrt(discriminant);
				at(((-b) + root) / (2.0 * a));
				at(((-b) - root) / (2.0 * a));
			}
		}
		return (min, max);
	}

	static double centralConnectionOffset(SequenceDbMessage msg, bool isArrowToRight) {
		double offset = 0.0;
		int t14770_p;
		bool atSource = ((t14770_p = msg.centralConnection) == 60) || (t14770_p == 61);
		if (atSource) {
			offset += 4.0;
			int t14771_p;
			if (((t14771_p = msg.type) == 33) || (t14771_p == 34)) {
				offset += isArrowToRight ? 0.0 : (-6.0);
			}
		}
		return offset;
	}

	static bool isUnshortened(int type) {
		int t14772_p;
		return ((((((((((((((t14772_p = type) == 5) || (t14772_p == 6)) || (t14772_p == 43)) || (t14772_p == 44)) || (t14772_p == 53)) || (t14772_p == 54)) || (t14772_p == 55)) || (t14772_p == 56)) || (t14772_p == 47)) || (t14772_p == 48)) || (t14772_p == 57)) || (t14772_p == 58)) || (t14772_p == 45)) || (t14772_p == 46);
	}

	static bool isReverse(int type) {
		return ((type >= 45) && (type <= 48)) || ((type >= 55) && (type <= 58));
	}

	static bool isSignal(int type) {
		return (((((((((((type == 0) || (type == 1)) || (type == 3)) || (type == 4)) || (type == 5)) || (type == 6)) || (type == 24)) || (type == 25)) || (type == 33)) || (type == 34)) || ((type >= 41) && (type <= 48))) || ((type >= 51) && (type <= 58));
	}

	TextDimensions dimensions(String text, FontSpec font) {
		return MermaidText.calculateTextDimensions(chars(text), 0, text.length, font, this._measurer);
	}

	static double jsRound(double value) {
		return (value + 0.5).floorToDouble();
	}

	void bump(double bump) {
		this._verticalPos += bump;
		if (!this._verticalPos.isNaN) {
			double? t14773_p;
			this._stopY = (((t14773_p = this._stopY) != null) && (!t14773_p!.isNaN)) ? math.max(t14773_p!, this._verticalPos) : this._verticalPos;
		}
	}

	static double update(double? current, double value, double Function(double, double) pick) {
		return (current != null) ? pick(value, current!) : value;
	}

	void insert(double startX, double startY, double stopX, double stopY) {
		double left = SequenceLayoutStep.jsMin(startX, stopX);
		double right = SequenceLayoutStep.jsMax(startX, stopX);
		double top = SequenceLayoutStep.jsMin(startY, stopY);
		double bottom = SequenceLayoutStep.jsMax(startY, stopY);
		this._startX = SequenceLayoutStep.update(this._startX, left, (double t14774_v, double t14775_v) => math.min(t14774_v, t14775_v));
		this._startY = SequenceLayoutStep.update(this._startY, top, (double t14776_v, double t14777_v) => math.min(t14776_v, t14777_v));
		this._stopX = SequenceLayoutStep.update(this._stopX, right, (double t14778_v, double t14779_v) => math.max(t14778_v, t14779_v));
		this._stopY = SequenceLayoutStep.update(this._stopY, bottom, (double t14780_v, double t14781_v) => math.max(t14780_v, t14781_v));
		this.updateBounds(left, top, right, bottom);
	}

	void updateBounds(double startX, double startY, double stopX, double stopY) {
		double boxMargin = this._conf.boxMargin;
		int count = 0;
		int items = this._sequenceItems.length;
		List<SequenceLayoutStepLoopModel> t14782_l = this._sequenceItems;
		int t14783_n = t14782_l.length;
		for (int t14784_i = 0; t14784_i < t14783_n; t14784_i++) {
			SequenceLayoutStepLoopModel item = t14782_l[t14784_i];
			{
				count++;
				double margin = (((items - count) + 1).toDouble()) * boxMargin;
				item.startY = SequenceLayoutStep.update(item.startY, startY - margin, (double t14785_v, double t14786_v) => math.min(t14785_v, t14786_v));
				item.stopY = SequenceLayoutStep.update(item.stopY, stopY + margin, (double t14787_v, double t14788_v) => math.max(t14787_v, t14788_v));
				this._startX = SequenceLayoutStep.update(this._startX, startX - margin, (double t14789_v, double t14790_v) => math.min(t14789_v, t14790_v));
				this._stopX = SequenceLayoutStep.update(this._stopX, stopX + margin, (double t14791_v, double t14792_v) => math.max(t14791_v, t14792_v));
				item.startX = SequenceLayoutStep.update(item.startX, startX - margin, (double t14793_v, double t14794_v) => math.min(t14793_v, t14794_v));
				item.stopX = SequenceLayoutStep.update(item.stopX, stopX + margin, (double t14795_v, double t14796_v) => math.max(t14795_v, t14796_v));
				this._startY = SequenceLayoutStep.update(this._startY, startY - margin, (double t14797_v, double t14798_v) => math.min(t14797_v, t14798_v));
				this._stopY = SequenceLayoutStep.update(this._stopY, stopY + margin, (double t14799_v, double t14800_v) => math.max(t14799_v, t14800_v));
			}
		}
		List<SequenceLayoutStepActivation> t14801_l = this._activations;
		int t14802_n = t14801_l.length;
		for (int t14803_i = 0; t14803_i < t14802_n; t14803_i++) {
			SequenceLayoutStepActivation activation = t14801_l[t14803_i];
			{
				count++;
				double margin = (((items - count) + 1).toDouble()) * boxMargin;
				activation.startY = math.min(startY - margin, activation.startY);
				this._startX = SequenceLayoutStep.update(this._startX, startX - margin, (double t14804_v, double t14805_v) => math.min(t14804_v, t14805_v));
				this._stopX = SequenceLayoutStep.update(this._stopX, stopX + margin, (double t14806_v, double t14807_v) => math.max(t14806_v, t14807_v));
			}
		}
	}

	static double jsMin(double a, double b) {
		return a.isNaN ? b : (b.isNaN ? a : math.min(a, b));
	}

	static double jsMax(double a, double b) {
		return a.isNaN ? b : (b.isNaN ? a : math.max(a, b));
	}

	static double actorStackHeight(double textHeight) {
		return (50.0 + textHeight) + 6.0;
	}
}
