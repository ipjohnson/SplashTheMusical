// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceRenderer {

	static void render(SequenceLayout layout, SvgWriter svg, String svgId, Checkpoint checkpoint, MermaidStyles? styles, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		bool neo = layout.look == "neo";
		LookSheen? sheen = null;
		if ((sheen = layout.sheen) != null) {
			FlowchartEffects.writeSheenGradient(svg, svgId, sheen!);
		}
		for (int i = layout.boxes.length - 1; i >= 0; i--) {
			checkpoint.check(0, 0);
			SequenceRenderer.writeBox(svg, layout.boxes[i], layout.conf);
		}
		for (int i = layout.backgrounds.length - 1; i >= 0; i--) {
			checkpoint.check(0, 0);
			SequenceBackgroundPlace background = layout.backgrounds[i];
			SequenceRenderer.writeRect(svg, background.rect, background.fill ?? layout.rectFill, null, "rect", null, false, null, null);
		}
		int last = layout.actors.length - 1;
		for (int i = last; i >= 0; i--) {
			checkpoint.check(0, 0);
			SequenceActorDrawing? bottom = null;
			if ((bottom = layout.actors[i].bottom) != null) {
				svg.beginLayer(layout.actors[i].name);
				SequenceRenderer.writeActorGroup(svg, layout, layout.actors[i], bottom!, i, last, true, svgId, animation);
				svg.endLayer();
			}
		}
		for (int i = last; i >= 0; i--) {
			checkpoint.check(0, 0);
			svg.beginLayer(layout.actors[i].name);
			SequenceRenderer.writeActorGroup(svg, layout, layout.actors[i], layout.actors[i].top, i, last, false, svgId, animation);
			svg.endLayer();
		}
		if ((styles != null) && svg.writesFragments) {
			svg.writeFragment(styles!.markers<(bool, String)>((neo, layout.theme), (SvgWriter writer, (bool, String) state) => SequenceRenderer.writeMarkers(writer, "\u0001", state.$1, state.$2)), svgId);
		} else {
			SequenceRenderer.writeMarkers(svg, svgId, neo, layout.theme);
		}
		SequenceRenderer.writeMessageItems(svg, layout, neo, checkpoint, svgId, animation);
		for (int i = 0; i <= last; i++) {
			checkpoint.check(0, 0);
			svg.beginLayer(layout.actors[i].name);
			SequenceRenderer.writeFigureSvgWriterSequenceLayoutSequenceActorPlaceSequenceActorDrawingIntBoolStringAnimationStylesheet(svg, layout, layout.actors[i], layout.actors[i].top, i, false, svgId, animation);
			svg.endLayer();
		}
		for (int i = 0; i < layout.messages.length; i++) {
			checkpoint.check(0, 0);
			svg.beginMessageLayer(i + 1);
			String id = SequenceRenderer.messageId(i);
			bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(id, 0));
			SequenceRenderer.writeMessage(svg, layout.messages[i], layout.conf, svgId);
			if (animation != null) {
				animation!.writeTravels(svg, id);
			}
			AnimationStylesheet.endGroup(svg, animated);
			svg.endLayer();
			if (states != null) {
				SequenceMessagePlace message = layout.messages[i];
				states!.writeLink(svg, id, SequenceRenderer.messagePath(message), 2.0, SequenceRenderer.isDotted(message.type) ? "3, 3" : null);
			}
			if (messages != null) {
				messages!.writeLink(svg, id);
			}
		}
		for (int i = 0; i <= last; i++) {
			checkpoint.check(0, 0);
			SequenceActorDrawing? bottom = null;
			if ((bottom = layout.actors[i].bottom) != null) {
				svg.beginLayer(layout.actors[i].name);
				SequenceRenderer.writeFigureSvgWriterSequenceLayoutSequenceActorPlaceSequenceActorDrawingIntBoolStringAnimationStylesheet(svg, layout, layout.actors[i], bottom!, last, true, svgId, animation);
				svg.endLayer();
			}
		}
		if ((states != null) && SequenceRenderer.drawsAny(states!, layout.actors)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<SequenceActorPlace> t15004_l = layout.actors;
			int t15005_n = t15004_l.length;
			for (int t15006_i = 0; t15006_i < t15005_n; t15006_i++) {
				SequenceActorPlace actor = t15004_l[t15006_i];
				{
					SequenceRect shape = actor.top.shape;
					states!.writeOn(svg, actor.name, shape.x + (shape.width / 2.0), shape.y + (shape.height / 2.0), shape.width, shape.height);
				}
			}
			svg.endElement();
		}
		if ((messages != null) && SequenceRenderer.drawsTokens(messages!, layout.messages.length)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-tokens");
			for (int i = 0; i < layout.messages.length; i++) {
				messages!.writeTokens(svg, SequenceRenderer.messageId(i));
			}
			svg.endElement();
		}
		SequenceTitlePlace? title = null;
		if ((title = layout.title) != null) {
			svg.startElementString("text");
			svg.writeAttributeStringDouble("x", title!.x);
			svg.writeAttributeStringDouble("y", -25.0);
			svg.writeText(chars(title!.text), 0, title!.text.length);
			svg.endElement();
		}
	}

	static void writeMessageItems(SvgWriter svg, SequenceLayout layout, bool neo, Checkpoint checkpoint, String svgId, AnimationStylesheet? animation) {
		List<(int, Object, int, int)> items = <(int, Object, int, int)>[];
		for (int i = 0; i < layout.notes.length; i++) {
			items.add((layout.notes[i].id, layout.notes[i], i + 1, items.length));
		}
		List<SequenceActivationPlace> started = SequenceRenderer.byStart(layout.activations);
		for (int i = 0; i < started.length; i++) {
			items.add((started[i].startId, started[i], i + 1, items.length));
		}
		List<SequenceBlockPlace> t15008_l = layout.blocks;
		int t15009_n = t15008_l.length;
		for (int t15010_i = 0; t15010_i < t15009_n; t15010_i++) {
			SequenceBlockPlace block = t15008_l[t15010_i];
			{
				items.add((block.id, block, 0, items.length));
			}
		}
		items.sort(((int, Object, int, int) a, (int, Object, int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$4.compareTo(b.$4));
		List<(int, Object, int, int)> t15011_l = items;
		int t15012_n = t15011_l.length;
		for (int t15013_i = 0; t15013_i < t15012_n; t15013_i++) {
			(int, Object, int, int) t15014_e = t15011_l[t15013_i];
			Object item = t15014_e.$2;
			int number = t15014_e.$3;
			{
				checkpoint.check(0, 0);
				SequenceNotePlace? note = null;
				SequenceActivationPlace? activation = null;
				SequenceBlockPlace? block = null;
				Object t15015_s = item!;
				if ((note = t15015_s is SequenceNotePlace ? t15015_s as SequenceNotePlace : null) != null) {
					svg.beginNumberedLayer("note:", number);
					bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(SequenceRenderer.noteId(number - 1), 0));
					SequenceRenderer.writeNote(svg, note!, layout.conf, neo, layout.cornerRadius, layout, svgId);
					AnimationStylesheet.endGroup(svg, animated);
					svg.endLayer();
				} else if ((activation = t15015_s is SequenceActivationPlace ? t15015_s as SequenceActivationPlace : null) != null) {
					svg.beginNumberedLayer("activation:", number);
					bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(SequenceRenderer.activationId(number - 1), 0));
					svg.startElementString("g");
					SequenceRenderer.writeRect(svg, activation!.rect, "#EDF2AE", "#666", SequenceRenderer.classes("activation${activation!.level.toString()}", activation!.paletteClass), null, neo, null, null);
					svg.endElement();
					AnimationStylesheet.endGroup(svg, animated);
					svg.endLayer();
				} else if ((block = t15015_s is SequenceBlockPlace ? t15015_s as SequenceBlockPlace : null) != null) {
					SequenceRenderer.writeBlock(svg, block!, layout.conf);
				}
			}
		}
	}

	static void writeBox(SvgWriter svg, SequenceBoxPlace box, SequenceConf conf) {
		svg.startElementString("g");
		SequenceRenderer.writeRect(svg, box.rect, box.fill, "rgb(0,0,0, 0.5)", "rect", null, false, null, null);
		SequenceRenderer.writeTspanLabel(svg, box.label, conf.actorFont, "text", 0.0);
		svg.endElement();
	}

	static List<SequenceActivationPlace> byStart(List<SequenceActivationPlace> activations) {
		List<(SequenceActivationPlace, int)> order = <(SequenceActivationPlace, int)>[];
		for (int i = 0; i < activations.length; i++) {
			order.add((activations[i], i));
		}
		order.sort(((SequenceActivationPlace, int) a, (SequenceActivationPlace, int) b) => (a.$1.startId != b.$1.startId) ? a.$1.startId.compareTo(b.$1.startId) : a.$2.compareTo(b.$2));
		List<SequenceActivationPlace> started = <SequenceActivationPlace>[];
		List<(SequenceActivationPlace, int)> t15016_l = order;
		int t15017_n = t15016_l.length;
		for (int t15018_i = 0; t15018_i < t15017_n; t15018_i++) {
			(SequenceActivationPlace, int) t15019_e = t15016_l[t15018_i];
			SequenceActivationPlace activation = t15019_e.$1;
			{
				started.add(activation!);
			}
		}
		return started;
	}

	static bool drawsAny(StateDrawing states, List<SequenceActorPlace> actors) {
		List<SequenceActorPlace> t15020_l = actors;
		int t15021_n = t15020_l.length;
		for (int t15022_i = 0; t15022_i < t15021_n; t15022_i++) {
			SequenceActorPlace actor = t15020_l[t15022_i];
			{
				if (states.drawsString(actor.name)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool drawsTokens(MessageDrawing messages, int count) {
		for (int i = 0; i < count; i++) {
			if (messages.drawsTokens(SequenceRenderer.messageId(i))) {
				return true;
			}
		}
		return false;
	}

	static String messageId(int index) {
		return "msg:${(index + 1).toString()}";
	}

	static String noteId(int index) {
		return "note:${(index + 1).toString()}";
	}

	static String activationId(int index) {
		return "activation:${(index + 1).toString()}";
	}

	static int indexOf(String id, String prefix) {
		Int32List number = Int32List(1);
		return (id.startsWith(prefix) && IntParse.tryParseCharSpanIntOutInt(chars(id), prefix.length, id.length - prefix.length, 0, number)) ? (number[0] - 1) : (-1);
	}

	static String messagePath(SequenceMessagePlace message) {
		return message.selfPath ?? "M${JsNumber.toString_(message.x1)},${JsNumber.toString_(message.lineY)}L${JsNumber.toString_(message.x2)},${JsNumber.toString_(message.lineY)}";
	}

	static int messageIndex(String id) {
		Int32List number = Int32List(1);
		return (id.startsWith("msg:") && IntParse.tryParseCharSpanIntOutInt(chars(id), 4, id.length - 4, 0, number)) ? (number[0] - 1) : (-1);
	}

	static void writeActorGroup(SvgWriter svg, SequenceLayout layout, SequenceActorPlace actor, SequenceActorDrawing drawing, int index, int last, bool footer, String svgId, AnimationStylesheet? animation) {
		SequenceConf conf = layout.conf;
		bool neo = conf.look == "neo";
		String t15023_p;
		bool boxType = ((((t15023_p = actor.type) == "participant") || (t15023_p == "collections")) || (t15023_p == "queue")) || (t15023_p == "database");
		if ((!SequenceRenderer.isKnownType(actor.type)) || (footer && (!boxType))) {
			return;
		}
		String positionClass = footer ? "actor actor-bottom" : "actor actor-top";
		bool animatedFooter = footer && AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(actor.name, 0));
		svg.startElementString("g");
		if (footer && (actor.type == "queue")) {
			svg.writeAttributeStringString("class", positionClass);
		}
		bool animatedBody = false;
		if (!footer) {
			bool animatedLine = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(actor.name, 1));
			double center = actor.x + (actor.width / 2.0);
			svg.startElementString("line");
			SvgValueHandler t15024_h = SvgValueHandler.ofIntIntSvgWriter(5, 1, svg);
			t15024_h.appendLiteral("actor");
			t15024_h.appendFormattedInt(index);
			svg.writeAttributeStringSvgValueHandler("id", t15024_h);
			svg.writeAttributeStringDouble("x1", center);
			svg.writeAttributeStringDouble("y1", actor.lifelineStartY);
			svg.writeAttributeStringDouble("x2", center);
			svg.writeAttributeStringDouble("y2", actor.lifelineEndY);
			svg.writeAttributeStringString("class", "actor-line 200");
			svg.writeAttributeStringString("stroke-width", "0.5px");
			svg.writeAttributeStringString("stroke", "#999");
			svg.writeAttributeStringString("data-et", "life-line");
			svg.writeAttributeStringString("data-id", actor.name);
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animatedLine);
		}
		if (!boxType) {
			svg.endElement();
			return;
		}
		String? shadow = neo ? "url(#${svgId}-drop-shadow)" : null;
		if (!footer) {
			animatedBody = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(actor.name, 0));
			svg.startElementString("g");
			if (actor.type == "queue") {
				svg.writeAttributeStringString("class", positionClass);
			}
			if (neo) {
				svg.writeAttributeStringString("data-look", "neo");
			}
			if ((actor.type == "collections") && neo) {
				svg.writeAttributeStringString("filter", shadow!);
			}
			svg.writeAttributeStringString("data-et", "participant");
			svg.writeAttributeStringString("data-type", actor.type);
			svg.writeAttributeStringString("data-id", actor.name);
		}
		SequenceRect shape = drawing.shape;
		String t15025_s = actor.type;
		if (t15025_s == "participant") {
			double radius = layout.cornerRadius ?? ((neo ? 6 : 3).toDouble());
			LookShadow? lookShadow = null;
			if ((lookShadow = layout.shadow) != null) {
				FlowchartEffects.writeRectShadow(svg, shape.x, shape.y, shape.width, shape.height, radius, lookShadow!);
			}
			SequenceRenderer.writeRect(svg, shape, "#eaeaea", "#666", SequenceRenderer.classes(positionClass, actor.paletteClass), radius, neo, shadow, actor.name);
			if (layout.sheen != null) {
				FlowchartEffects.writeRectSheen(svg, shape.x, shape.y, shape.width, shape.height, radius, svgId);
			}
			SequenceRenderer.writeTspanLabel(svg, drawing.label, conf.actorFont, "actor actor-box", 0.0);
		} else if (t15025_s == "collections") {
			double Offset = 6.0;
			SequenceRenderer.writeRect(svg, shape, "#eaeaea", "#666", SequenceRenderer.classes(positionClass, actor.paletteClass), null, neo, null, actor.name);
			SequenceRect t15027_new = shape.copy();
			t15027_new.x = shape.x - 6.0;
			t15027_new.y = shape.y + 6.0;
			SequenceRenderer.writeRect(svg, t15027_new, "#eaeaea", "#666", SequenceRenderer.classes("actor", actor.paletteClass), null, neo, null, actor.name);
			SequenceRenderer.writeTspanLabel(svg, drawing.label, conf.actorFont, "actor actor-box", 0.0);
		} else if (t15025_s == "queue") {
			double ry = shape.height / 2.0;
			double rx = ry / (2.5 + (shape.height / 50.0));
			double top = shape.y + ry;
			svg.startElementString("g");
			svg.writeAttributeStringT<SvgTranslate>("transform", SequenceRenderer.translate(rx, -(shape.height / 2.0)));
			if (neo) {
				svg.writeAttributeStringString("filter", shadow!);
			}
			SequenceRenderer.writeClass(svg, actor.paletteClass);
			SvgValueHandler t15028_h = SvgValueHandler.ofIntIntSvgWriter(35, 9, svg);
			t15028_h.appendLiteral("M ");
			t15028_h.appendFormattedDouble(shape.x);
			t15028_h.appendLiteral(",");
			t15028_h.appendFormattedDouble(top);
			t15028_h.appendLiteral(" a ");
			t15028_h.appendFormattedDouble(rx);
			t15028_h.appendLiteral(",");
			t15028_h.appendFormattedDouble(ry);
			t15028_h.appendLiteral(" 0 0 0 0,");
			t15028_h.appendFormattedDouble(shape.height);
			t15028_h.appendLiteral(" h ");
			t15028_h.appendFormattedDouble(shape.width - (2.0 * rx));
			t15028_h.appendLiteral(" a ");
			t15028_h.appendFormattedDouble(rx);
			t15028_h.appendLiteral(",");
			t15028_h.appendFormattedDouble(ry);
			t15028_h.appendLiteral(" 0 0 0 0,-");
			t15028_h.appendFormattedDouble(shape.height);
			t15028_h.appendLiteral(" Z");
			SequenceRenderer.writePathSvgWriterSvgValueHandler(svg, t15028_h);
			svg.endElement();
			svg.startElementString("g");
			svg.writeAttributeStringT<SvgTranslate>("transform", SequenceRenderer.translate(shape.width - rx, (-shape.height) / 2.0));
			SequenceRenderer.writeClass(svg, actor.paletteClass);
			SvgValueHandler t15029_h = SvgValueHandler.ofIntIntSvgWriter(16, 5, svg);
			t15029_h.appendLiteral("M ");
			t15029_h.appendFormattedDouble(shape.x);
			t15029_h.appendLiteral(",");
			t15029_h.appendFormattedDouble(top);
			t15029_h.appendLiteral(" a ");
			t15029_h.appendFormattedDouble(rx);
			t15029_h.appendLiteral(",");
			t15029_h.appendFormattedDouble(ry);
			t15029_h.appendLiteral(" 0 0 0 0,");
			t15029_h.appendFormattedDouble(shape.height);
			SequenceRenderer.writePathSvgWriterSvgValueHandler(svg, t15029_h);
			svg.endElement();
			SequenceRenderer.writeTspanLabel(svg, drawing.label, conf.actorFont, "actor actor-box", 0.0);
		} else if (t15025_s == "database") {
			double w = shape.width;
			double rx = w / 2.0;
			double ry = rx / (2.5 + (w / 50.0));
			double h = shape.height;
			double cylinderY = shape.y - ry;
			svg.startElementString("g");
			svg.writeAttributeStringString("class", SequenceRenderer.classes(positionClass, actor.paletteClass));
			if (neo) {
				svg.writeAttributeStringString("filter", shadow!);
			}
			if (actor.paletteClass == null) {
				SequenceRenderer.paint(svg, "stroke", layout.actorBorder);
			}
			svg.writeAttributeStringT<SvgTranslate>("transform", SequenceRenderer.translate(w, ry));
			SvgValueHandler t15030_h = SvgValueHandler.ofIntIntSvgWriter(54, 13, svg);
			t15030_h.appendLiteral("M ");
			t15030_h.appendFormattedDouble(actor.x);
			t15030_h.appendLiteral(",");
			t15030_h.appendFormattedDouble(cylinderY + ry);
			t15030_h.appendLiteral(" a ");
			t15030_h.appendFormattedDouble(rx);
			t15030_h.appendLiteral(",");
			t15030_h.appendFormattedDouble(ry);
			t15030_h.appendLiteral(" 0 0 0 ");
			t15030_h.appendFormattedDouble(w);
			t15030_h.appendLiteral(",0 a ");
			t15030_h.appendFormattedDouble(rx);
			t15030_h.appendLiteral(",");
			t15030_h.appendFormattedDouble(ry);
			t15030_h.appendLiteral(" 0 0 0 -");
			t15030_h.appendFormattedDouble(w);
			t15030_h.appendLiteral(",0 l 0,");
			t15030_h.appendFormattedDouble(h - (2.0 * ry));
			t15030_h.appendLiteral(" a ");
			t15030_h.appendFormattedDouble(rx);
			t15030_h.appendLiteral(",");
			t15030_h.appendFormattedDouble(ry);
			t15030_h.appendLiteral(" 0 0 0 ");
			t15030_h.appendFormattedDouble(w);
			t15030_h.appendLiteral(",0 l 0,-");
			t15030_h.appendFormattedDouble(h - (2.0 * ry));
			SequenceRenderer.writePathSvgWriterSvgValueHandler(svg, t15030_h);
			svg.endElement();
			SequenceRenderer.writeTspanLabel(svg, drawing.label, conf.actorFont, "actor actor-box", 0.0);
		}
		if (!footer) {
			svg.endElement();
			AnimationStylesheet.endGroup(svg, animatedBody);
		}
		svg.endElement();
		AnimationStylesheet.endGroup(svg, animatedFooter);
	}

	static void writeFigureSvgWriterSequenceLayoutSequenceActorPlaceSequenceActorDrawingIntBoolStringAnimationStylesheet(SvgWriter svg, SequenceLayout layout, SequenceActorPlace actor, SequenceActorDrawing drawing, int count, bool footer, String svgId, AnimationStylesheet? animation) {
		String t15031_p;
		if (!(((((t15031_p = actor.type) == "actor") || (t15031_p == "boundary")) || (t15031_p == "control")) || (t15031_p == "entity"))) {
			return;
		}
		bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(actor.name, 0));
		SequenceRenderer.writeFigureSvgWriterSequenceLayoutSequenceActorPlaceSequenceActorDrawingIntBoolString(svg, layout, actor, drawing, count, footer, svgId);
		AnimationStylesheet.endGroup(svg, animated);
	}

	static void writeFigureSvgWriterSequenceLayoutSequenceActorPlaceSequenceActorDrawingIntBoolString(SvgWriter svg, SequenceLayout layout, SequenceActorPlace actor, SequenceActorDrawing drawing, int count, bool footer, String svgId) {
		SequenceConf conf = layout.conf;
		bool neo = conf.look == "neo";
		String shadow = "url(#${svgId}-drop-shadow)";
		String position = footer ? " actor-bottom" : " actor-top";
		double center = actor.x + (actor.width / 2.0);
		SequenceRect shape = drawing.shape;
		double Radius = 22.0;
		String t15032_s;
		double shift = neo ? 0.0 : (((t15032_s = actor.type) == "boundary") ? 21.0 : ((t15032_s == "entity") ? (footer ? 22.0 : 6.0) : 0.0));
		String cnt = count.toString();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", SequenceRenderer.classes("${(actor.type == "entity") ? "actor" : "actor-man"}${position}", actor.paletteClass));
		if (!footer) {
			svg.writeAttributeStringString("data-et", "participant");
			svg.writeAttributeStringString("data-type", actor.type);
			svg.writeAttributeStringString("data-id", actor.name);
		}
		String t15033_p;
		if (neo && (((t15033_p = actor.type) == "boundary") || (t15033_p == "entity"))) {
			svg.writeAttributeStringString("filter", shadow);
		}
		if ((actor.paletteClass == null) && (actor.type != "entity")) {
			SequenceRenderer.paint(svg, "stroke", layout.actorBorder);
			if (actor.type == "control") {
				SequenceRenderer.paint(svg, "fill", layout.actorBackground);
			}
		}
		if (shift != 0.0) {
			svg.writeAttributeStringT<SvgTranslate>("transform", SequenceRenderer.translate(0.0, shift));
		}
		String t15034_s = actor.type;
		if (t15034_s == "actor") {
			double scale = neo ? 0.676923076923077 : 1.0;
			double gy(double offset) => shape.bottom - ((60.0 - offset) * scale);
			double gx(double offset) => center + (offset * scale);
			SequenceRenderer.writeLine(svg, "actor-man-torso${cnt}", center, gy(25.0), center, gy(45.0));
			SequenceRenderer.writeLine(svg, "actor-man-arms${cnt}", gx(-18.0), gy(33.0), gx(18.0), gy(33.0));
			SequenceRenderer.writeLine(svg, null, gx(-18.0), gy(60.0), center, gy(45.0));
			SequenceRenderer.writeLine(svg, null, center, gy(45.0), gx(16.0), gy(60.0));
			SequenceRenderer.writeCircle(svg, center, gy(10.0), 15.0 * scale, actor.width, actor.height, null);
		} else if (t15034_s == "boundary") {
			double iconCenterY = (shape.y - shift) + 22.0;
			SequenceRenderer.writeLine(svg, "actor-man-torso${cnt}", center - 55.0, iconCenterY, center - 15.0, iconCenterY);
			SequenceRenderer.writeLine(svg, "actor-man-arms${cnt}", center - 55.0, iconCenterY - 10.0, center - 55.0, iconCenterY + 10.0);
			SequenceRenderer.writeCircle(svg, center, iconCenterY, 22.0, null, null, null);
		} else if (t15034_s == "control") {
			double cy = shape.y + 22.0;
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", "${svgId}-filled-head-control");
			svg.writeAttributeStringDouble("refX", 11.0);
			svg.writeAttributeStringDouble("refY", 5.8);
			svg.writeAttributeStringDouble("markerWidth", 20.0);
			svg.writeAttributeStringDouble("markerHeight", 28.0);
			svg.writeAttributeStringString("orient", "172.5");
			svg.writeAttributeStringDouble("stroke-width", 1.2);
			SequenceRenderer.writePathSvgWriterString(svg, "M 14.4 5.6 L 7.2 10.4 L 8.8 5.6 L 7.2 0.8 Z");
			svg.endElement();
			svg.endElement();
			SequenceRenderer.writeCircle(svg, center, cy, 22.0, null, null, neo ? shadow : null);
			svg.startElementString("line");
			svg.writeAttributeStringString("marker-end", "url(#${svgId}-filled-head-control)");
			svg.writeAttributeStringT<SvgTranslate>("transform", SequenceRenderer.translate(center, cy - 22.0));
			svg.endElement();
		} else if (t15034_s == "entity") {
			double cy = (shape.y - shift) + 22.0;
			SequenceRenderer.writeCircle(svg, center, cy, 22.0, actor.width, actor.height, null);
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", center - 22.0);
			svg.writeAttributeStringDouble("x2", center + 22.0);
			svg.writeAttributeStringDouble("y1", cy + 22.0);
			svg.writeAttributeStringDouble("y2", cy + 22.0);
			svg.writeAttributeStringDouble("stroke-width", 2.0);
			svg.endElement();
		}
		SequenceRenderer.writeTspanLabel(svg, drawing.label, conf.actorFont, "actor actor-man", shift);
		svg.endElement();
	}

	static void writeMessage(SvgWriter svg, SequenceMessagePlace message, SequenceConf conf, String svgId) {
		(String, bool) t15035_t = SequenceRenderer.anchor(conf.messageAlign);
		String? anchor = t15035_t.$1;
		bool middle = t15035_t.$2;
		List<SequenceTextLine> t15036_l = message.text;
		int t15037_n = t15036_l.length;
		for (int t15038_i = 0; t15038_i < t15037_n; t15038_i++) {
			SequenceTextLine line = t15036_l[t15038_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", line.x);
				svg.writeAttributeStringDouble("y", line.y);
				SequenceRenderer.writeAnchor(svg, anchor!, middle);
				SequenceRenderer.writeFont(svg, conf.messageFont);
				svg.writeAttributeStringString("class", "messageText");
				svg.writeAttributeStringString("dy", "1em");
				Uint16List t15039_a = chars(SequenceRenderer.shown(line.text, "\u200b"));
				svg.writeText(t15039_a, 0, t15039_a.length);
				svg.endElement();
			}
		}
		int type = message.type;
		String? path = null;
		if ((path = message.selfPath) != null) {
			svg.startElementString("path");
			svg.writeAttributeStringString("d", path!);
		} else {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", message.x1);
			svg.writeAttributeStringDouble("y1", message.lineY);
			svg.writeAttributeStringDouble("x2", message.x2);
			svg.writeAttributeStringDouble("y2", message.lineY);
		}
		svg.writeAttributeStringString("class", SequenceRenderer.isDotted(type) ? "messageLine1" : "messageLine0");
		svg.writeAttributeStringString("data-et", "message");
		SvgValueHandler t15041_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t15041_h.appendLiteral("i");
		t15041_h.appendFormattedInt(message.id);
		svg.writeAttributeStringSvgValueHandler("data-id", t15041_h);
		svg.writeAttributeStringString("data-from", message.from);
		svg.writeAttributeStringString("data-to", message.to);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke", "none");
		svg.writeAttributeStringString("fill", "none");
		(String?, String?) t15042_t = SequenceRenderer.markers(type);
		String? start = t15042_t.$1;
		String? end = t15042_t.$2;
		if (end != null) {
			SvgValueHandler t15043_h = SvgValueHandler.ofIntIntSvgWriter(7, 2, svg);
			t15043_h.appendLiteral("url(#");
			t15043_h.appendFormattedString(svgId);
			t15043_h.appendLiteral("-");
			t15043_h.appendFormattedString(end!);
			t15043_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("marker-end", t15043_h);
		}
		if (start != null) {
			SvgValueHandler t15044_h = SvgValueHandler.ofIntIntSvgWriter(7, 2, svg);
			t15044_h.appendLiteral("url(#");
			t15044_h.appendFormattedString(svgId);
			t15044_h.appendLiteral("-");
			t15044_h.appendFormattedString(start!);
			t15044_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("marker-start", t15044_h);
		}
		svg.endElement();
		if (message.centralCircles.length > 0) {
			svg.startElementString("g");
			List<double> t15045_l = message.centralCircles;
			int t15046_n = t15045_l.length;
			for (int t15047_i = 0; t15047_i < t15046_n; t15047_i++) {
				double cx = t15045_l[t15047_i];
				{
					SequenceRenderer.writeCircle(svg, cx, message.lineY, 5.0, 10.0, 10.0, null);
				}
			}
			svg.endElement();
		}
		double? t15048_p;
		if ((t15048_p = message.number) != null) {
			int buffer_n = 32;
			int buffer_o = stack.allocU16(buffer_n);
			Uint16List buffer_a = stack.u16;
			final buffer_ma = buffer_a;
			final buffer_mo = buffer_o;
			try {
				int t15049_s = JsNumber.format(t15048_p!, buffer_a, buffer_o, buffer_n);
				Uint16List text_a = buffer_a;
				int text_o = buffer_o;
				int text_n = t15049_s;
				svg.startElementString("line");
				svg.writeAttributeStringDouble("x1", message.numberX);
				svg.writeAttributeStringDouble("y1", message.lineY);
				svg.writeAttributeStringDouble("x2", message.numberX);
				svg.writeAttributeStringDouble("y2", message.lineY);
				svg.writeAttributeStringDouble("stroke-width", 0.0);
				SvgValueHandler t15050_h = SvgValueHandler.ofIntIntSvgWriter(21, 1, svg);
				t15050_h.appendLiteral("url(#");
				t15050_h.appendFormattedString(svgId);
				t15050_h.appendLiteral("-sequencenumber)");
				svg.writeAttributeStringSvgValueHandler("marker-start", t15050_h);
				svg.endElement();
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", message.numberX);
				svg.writeAttributeStringDouble("y", message.lineY + 4.0);
				svg.writeAttributeStringString("font-family", "sans-serif");
				svg.writeAttributeStringString("font-size", (text_n > 5) ? "7px" : ((text_n > 3) ? "9px" : "12px"));
				svg.writeAttributeStringString("text-anchor", "middle");
				svg.writeAttributeStringString("class", "sequenceNumber");
				svg.writeText(text_a, text_o, text_n);
				svg.endElement();
			} finally {
				stack.freeU16(buffer_ma, buffer_mo);
			}
		}
	}

	static void writeNote(SvgWriter svg, SequenceNotePlace note, SequenceConf conf, bool neo, double? cornerRadius, SequenceLayout layout, String svgId) {
		svg.startElementString("g");
		svg.writeAttributeStringString("data-et", "note");
		SvgValueHandler t15051_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t15051_h.appendLiteral("i");
		t15051_h.appendFormattedInt(note.id);
		svg.writeAttributeStringSvgValueHandler("data-id", t15051_h);
		SequenceRect r = note.rect;
		LookShadow? shadow = null;
		if ((shadow = layout.shadow) != null) {
			LookShadow t15053_new = shadow!.copy();
			t15053_new.opacity = shadow!.opacity * 0.6;
			FlowchartEffects.writeRectShadow(svg, r.x, r.y, r.width, r.height, cornerRadius ?? 0.0, t15053_new);
		}
		SequenceRenderer.writeRect(svg, note.rect, "#EDF2AE", "#666", "note", cornerRadius, neo, null, null);
		if (layout.sheen != null) {
			FlowchartEffects.writeRectSheen(svg, r.x, r.y, r.width, r.height, cornerRadius ?? 0.0, svgId);
		}
		(String, bool) t15054_t = SequenceRenderer.anchor(conf.noteAlign);
		String? anchor = t15054_t.$1;
		bool middle = t15054_t.$2;
		List<SequenceTextLine> t15055_l = note.lines;
		int t15056_n = t15055_l.length;
		for (int t15057_i = 0; t15057_i < t15056_n; t15057_i++) {
			SequenceTextLine line = t15055_l[t15057_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", line.x);
				svg.writeAttributeStringDouble("y", line.y);
				SequenceRenderer.writeAnchor(svg, anchor!, middle);
				SequenceRenderer.writeFont(svg, conf.noteFont);
				svg.writeAttributeStringString("class", "noteText");
				svg.writeAttributeStringString("dy", "1em");
				svg.startElementString("tspan");
				svg.writeAttributeStringDouble("x", line.x);
				Uint16List t15058_a = chars(SequenceRenderer.shown(line.text, "\u200b"));
				svg.writeText(t15058_a, 0, t15058_a.length);
				svg.endElement();
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static void writeBlock(SvgWriter svg, SequenceBlockPlace block, SequenceConf conf) {
		void loopLine(double x1, double y1, double x2, double y2) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", x1);
			svg.writeAttributeStringDouble("y1", y1);
			svg.writeAttributeStringDouble("x2", x2);
			svg.writeAttributeStringDouble("y2", y2);
			svg.writeAttributeStringString("class", "loopLine");
			svg.endElement();
		}
		SequenceRect frame = block.frame;
		svg.startElementString("g");
		svg.writeAttributeStringString("data-et", "control-structure");
		SvgValueHandler t15059_h = SvgValueHandler.ofIntIntSvgWriter(1, 1, svg);
		t15059_h.appendLiteral("i");
		t15059_h.appendFormattedInt(block.id);
		svg.writeAttributeStringSvgValueHandler("data-id", t15059_h);
		loopLine(frame.x, frame.y, frame.right, frame.y);
		loopLine(frame.right, frame.y, frame.right, frame.bottom);
		loopLine(frame.x, frame.bottom, frame.right, frame.bottom);
		loopLine(frame.x, frame.y, frame.x, frame.bottom);
		List<double> t15060_l = block.sections;
		int t15061_n = t15060_l.length;
		for (int t15062_i = 0; t15062_i < t15061_n; t15062_i++) {
			double y = t15060_l[t15062_i];
			{
				loopLine(frame.x, y, frame.right, y);
			}
		}
		SequenceRect box = block.labelBox;
		double Cut = 7.0;
		svg.startElementString("polygon");
		SvgValueHandler t15063_h = SvgValueHandler.ofIntIntSvgWriter(9, 10, svg);
		t15063_h.appendFormattedDouble(box.x);
		t15063_h.appendLiteral(",");
		t15063_h.appendFormattedDouble(box.y);
		t15063_h.appendLiteral(" ");
		t15063_h.appendFormattedDouble(box.right);
		t15063_h.appendLiteral(",");
		t15063_h.appendFormattedDouble(box.y);
		t15063_h.appendLiteral(" ");
		t15063_h.appendFormattedDouble(box.right);
		t15063_h.appendLiteral(",");
		t15063_h.appendFormattedDouble(box.bottom - 7.0);
		t15063_h.appendLiteral(" ");
		t15063_h.appendFormattedDouble(box.right - 8.4);
		t15063_h.appendLiteral(",");
		t15063_h.appendFormattedDouble(box.bottom);
		t15063_h.appendLiteral(" ");
		t15063_h.appendFormattedDouble(box.x);
		t15063_h.appendLiteral(",");
		t15063_h.appendFormattedDouble(box.bottom);
		svg.writeAttributeStringSvgValueHandler("points", t15063_h);
		svg.writeAttributeStringString("class", "labelBox");
		svg.endElement();
		FontSpec font = conf.messageFont;
		SequenceRenderer.writeLines(svg, block.label, "middle", true, font, "labelText", false);
		SequenceRenderer.writeLines(svg, block.title, "middle", false, font, "loopText", true);
		SequenceRenderer.writeLines(svg, block.sectionTitles, "middle", false, font, "sectionTitle", false);
		svg.endElement();
	}

	static void writeLines(SvgWriter svg, List<SequenceTextLine> lines, String anchor, bool middle, FontSpec font, String cls, bool tspan) {
		List<SequenceTextLine> t15064_l = lines;
		int t15065_n = t15064_l.length;
		for (int t15066_i = 0; t15066_i < t15065_n; t15066_i++) {
			SequenceTextLine line = t15064_l[t15066_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", line.x);
				svg.writeAttributeStringDouble("y", line.y);
				SequenceRenderer.writeAnchor(svg, anchor, middle);
				SequenceRenderer.writeFont(svg, font);
				svg.writeAttributeStringString("class", cls);
				String text = SequenceRenderer.shown(line.text, "\u200b");
				if (tspan) {
					svg.startElementString("tspan");
					svg.writeAttributeStringDouble("x", line.x);
					svg.writeText(chars(text), 0, text.length);
					svg.endElement();
				} else {
					svg.writeText(chars(text), 0, text.length);
				}
				svg.endElement();
			}
		}
	}

	static void writeTspanLabel(SvgWriter svg, List<SequenceTextLine> lines, FontSpec font, String cls, double shift) {
		List<SequenceTextLine> t15067_l = lines;
		int t15068_n = t15067_l.length;
		for (int t15069_i = 0; t15069_i < t15068_n; t15069_i++) {
			SequenceTextLine line = t15067_l[t15069_i];
			{
				svg.startElementString("text");
				svg.writeAttributeStringDouble("x", line.x);
				svg.writeAttributeStringDouble("y", (line.y - line.dy) - shift);
				svg.writeAttributeStringString("text-anchor", "middle");
				SequenceRenderer.writeFont(svg, font);
				svg.writeAttributeStringString("dominant-baseline", "central");
				svg.writeAttributeStringString("alignment-baseline", "central");
				svg.writeAttributeStringString("class", cls);
				svg.startElementString("tspan");
				svg.writeAttributeStringDouble("x", line.x);
				svg.writeAttributeStringDouble("dy", line.dy);
				Uint16List t15070_a = chars(SequenceRenderer.shown(line.text, ""));
				svg.writeText(t15070_a, 0, t15070_a.length);
				svg.endElement();
				svg.endElement();
			}
		}
	}

	static void writeRect(SvgWriter svg, SequenceRect rect, String? fill, String? stroke, String cls, double? radius, bool neo, String? filter, String? name) {
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", rect.x);
		svg.writeAttributeStringDouble("y", rect.y);
		SequenceRenderer.paint(svg, "fill", fill);
		SequenceRenderer.paint(svg, "stroke", stroke);
		svg.writeAttributeStringDouble("width", rect.width);
		svg.writeAttributeStringDouble("height", rect.height);
		if (!((name ?? "").isEmpty)) {
			svg.writeAttributeStringString("name", name!);
		}
		if (radius != null) {
			svg.writeAttributeStringDouble("rx", radius!);
			svg.writeAttributeStringDouble("ry", radius!);
		}
		svg.writeAttributeStringString("class", cls);
		if (neo) {
			svg.writeAttributeStringString("data-look", "neo");
		}
		if (filter != null) {
			svg.writeAttributeStringString("filter", filter!);
		}
		svg.endElement();
	}

	static void writeLine(SvgWriter svg, String? id, double x1, double y1, double x2, double y2) {
		svg.startElementString("line");
		if (id != null) {
			svg.writeAttributeStringString("id", id!);
		}
		svg.writeAttributeStringDouble("x1", x1);
		svg.writeAttributeStringDouble("y1", y1);
		svg.writeAttributeStringDouble("x2", x2);
		svg.writeAttributeStringDouble("y2", y2);
		svg.endElement();
	}

	static void writeCircle(SvgWriter svg, double cx, double cy, double r, double? width, double? height, String? filter) {
		svg.startElementString("circle");
		svg.writeAttributeStringDouble("cx", cx);
		svg.writeAttributeStringDouble("cy", cy);
		svg.writeAttributeStringDouble("r", r);
		if ((width != null) && (height != null)) {
			svg.writeAttributeStringDouble("width", width!);
			svg.writeAttributeStringDouble("height", height!);
		}
		if (filter != null) {
			svg.writeAttributeStringString("filter", filter!);
		}
		svg.endElement();
	}

	static void writePathSvgWriterString(SvgWriter svg, String d) {
		svg.startElementString("path");
		svg.writeAttributeStringString("d", d);
		svg.endElement();
	}

	static void writePathSvgWriterSvgValueHandler(SvgWriter svg, SvgValueHandler d) {
		svg.startElementString("path");
		(Uint16List, int, int) t15074_r = d.text;
		Uint16List t15071_a = t15074_r.$1;
		int t15072_o = t15074_r.$2;
		int t15073_n = t15074_r.$3;
		svg.writeAttributeStringCharSpan("d", t15071_a, t15072_o, t15073_n);
		svg.endElement();
	}

	static void writeMarkers(SvgWriter svg, String svgId, bool neo, String theme) {
		void start(String suffix, List<(String, String)?> attributes) {
			svg.startElementString("defs");
			svg.startElementString("marker");
			svg.writeAttributeStringString("id", "${svgId}${suffix}");
			List<(String, String)?> t15075_l = attributes;
			int t15076_n = t15075_l.length;
			for (int t15077_i = 0; t15077_i < t15076_n; t15077_i++) {
				(String, String) t15078_e = t15075_l[t15077_i]!;
				String name = t15078_e.$1;
				String value = t15078_e.$2;
				{
					svg.writeAttributeStringString(name!, value!);
				}
			}
		}
		void path(List<(String, String)?> attributes) {
			svg.startElementString("path");
			List<(String, String)?> t15079_l = attributes;
			int t15080_n = t15079_l.length;
			for (int t15081_i = 0; t15081_i < t15080_n; t15081_i++) {
				(String, String) t15082_e = t15079_l[t15081_i]!;
				String name = t15082_e.$1;
				String value = t15082_e.$2;
				{
					svg.writeAttributeStringString(name!, value!);
				}
			}
			svg.endElement();
		}
		void end() {
			svg.endElement();
			svg.endElement();
		}
		List<(String, String)?> userSpace = <(String, String)?>[("markerUnits", "userSpaceOnUse"), ("markerWidth", "12"), ("markerHeight", "12"), ("orient", "auto-start-reverse")];
		start("-arrowhead", List<(String, String)?>.of(<(String, String)?>[("refX", "7.9"), ("refY", "5"), ...userSpace], growable: false));
		path(<(String, String)?>[("d", "M -1 0 L 10 5 L 0 10 z")]);
		end();
		start("-crosshead", <(String, String)?>[("markerWidth", "15"), ("markerHeight", "8"), ("orient", "auto"), ("refX", "4"), ("refY", "4.5")]);
		path(<(String, String)?>[("fill", "none"), ("stroke", "#000000"), ("stroke-dasharray", "0, 0"), ("stroke-width", "1pt"), ("d", "M 1,2 L 6,7 M 6,2 L 1,7")]);
		end();
		start("-filled-head", <(String, String)?>[("refX", "15.5"), ("refY", "7"), ("markerWidth", "20"), ("markerHeight", "28"), ("orient", "auto")]);
		path(<(String, String)?>[("d", "M 18,7 L9,13 L14,7 L9,1 Z")]);
		end();
		start("-sequencenumber", <(String, String)?>[("refX", "15"), ("refY", "15"), ("markerWidth", "60"), ("markerHeight", "40"), ("orient", "auto")]);
		SequenceRenderer.writeCircle(svg, 15.0, 15.0, 6.0, null, null, null);
		end();
		start("-solidTopArrowHead", List<(String, String)?>.of(<(String, String)?>[("refX", "7.9"), ("refY", "7.25"), ...userSpace], growable: false));
		path(<(String, String)?>[("d", "M 0 0 L 10 8 L 0 8 z")]);
		end();
		start("-solidBottomArrowHead", List<(String, String)?>.of(<(String, String)?>[("refX", "7.9"), ("refY", "0.75"), ...userSpace], growable: false));
		path(<(String, String)?>[("d", "M 0 0 L 10 0 L 0 8 z")]);
		end();
		start("-stickTopArrowHead", List<(String, String)?>.of(<(String, String)?>[("refX", "7.5"), ("refY", "7"), ...userSpace], growable: false));
		path(<(String, String)?>[("d", "M 0 0 L 7 7"), ("stroke", "black"), ("stroke-width", "1.5"), ("fill", "none")]);
		end();
		start("-stickBottomArrowHead", List<(String, String)?>.of(<(String, String)?>[("refX", "7.5"), ("refY", "0"), ...userSpace], growable: false));
		path(<(String, String)?>[("d", "M 0 7 L 7 0"), ("stroke", "black"), ("stroke-width", "1.5"), ("fill", "none")]);
		end();
		if (neo) {
			svg.startElementString("defs");
			svg.startElementString("filter");
			svg.writeAttributeStringString("id", "${svgId}-drop-shadow");
			svg.writeAttributeStringString("height", "130%");
			svg.writeAttributeStringString("width", "130%");
			svg.startElementString("feDropShadow");
			svg.writeAttributeStringString("dx", "4");
			svg.writeAttributeStringString("dy", "4");
			svg.writeAttributeStringDouble("stdDeviation", 0.0);
			svg.writeAttributeStringString("flood-opacity", "0.06");
			svg.writeAttributeStringString("flood-color", ((theme == "redux") || (theme == "redux-color")) ? "#000000" : "#FFFFFF");
			svg.endElement();
			svg.endElement();
			svg.endElement();
		}
	}

	static (String?, String?) markers(int type) {
		return ((type == 0) || (type == 1)) ? (null, "arrowhead") : (((type == 33) || (type == 34)) ? ("arrowhead", "arrowhead") : (((type == 24) || (type == 25)) ? (null, "filled-head") : (((type == 3) || (type == 4)) ? (null, "crosshead") : (((type == 41) || (type == 51)) ? (null, "solidTopArrowHead") : (((type == 42) || (type == 52)) ? (null, "solidBottomArrowHead") : (((type == 43) || (type == 53)) ? (null, "stickTopArrowHead") : (((type == 44) || (type == 54)) ? (null, "stickBottomArrowHead") : (((type == 45) || (type == 55)) ? ("solidBottomArrowHead", null) : (((type == 46) || (type == 56)) ? ("solidTopArrowHead", null) : (((type == 47) || (type == 57)) ? ("stickBottomArrowHead", null) : (((type == 48) || (type == 58)) ? ("stickTopArrowHead", null) : (null, null))))))))))));
	}

	static bool isDotted(int type) {
		return ((((((((((((type == 1) || (type == 4)) || (type == 25)) || (type == 6)) || (type == 34)) || (type == 51)) || (type == 52)) || (type == 53)) || (type == 54)) || (type == 55)) || (type == 56)) || (type == 57)) || (type == 58);
	}

	static bool isKnownType(String type) {
		return (((((((type == "participant") || (type == "collections")) || (type == "queue")) || (type == "database")) || (type == "actor")) || (type == "boundary")) || (type == "control")) || (type == "entity");
	}

	static (String, bool) anchor(String align) {
		return ((align == "left") || (align == "start")) ? ("start", true) : (((align == "middle") || (align == "center")) ? ("middle", true) : (((align == "right") || (align == "end")) ? ("end", true) : (align, false)));
	}

	static void writeAnchor(SvgWriter svg, String anchor, bool middle) {
		svg.writeAttributeStringString("text-anchor", anchor);
		if (middle) {
			svg.writeAttributeStringString("dominant-baseline", "middle");
			svg.writeAttributeStringString("alignment-baseline", "middle");
		}
	}

	static void writeFont(SvgWriter svg, FontSpec font) {
		if (font.family.length > 0) {
			svg.writeAttributeStringString("font-family", font.family);
		}
		SvgValueHandler t15085_h = SvgValueHandler.ofIntIntSvgWriter(2, 1, svg);
		t15085_h.appendFormattedDouble(font.size);
		t15085_h.appendLiteral("px");
		svg.writeAttributeStringSvgValueHandler("font-size", t15085_h);
		SvgValueHandler t15086_h = SvgValueHandler.ofIntIntSvgWriter(0, 1, svg);
		t15086_h.appendFormattedInt(font.weight);
		svg.writeAttributeStringSvgValueHandler("font-weight", t15086_h);
	}

	static void writeClass(SvgWriter svg, String? cls) {
		if (cls != null) {
			svg.writeAttributeStringString("class", cls!);
		}
	}

	static String classes(String classes, String? palette) {
		return (palette == null) ? classes : "${classes} ${palette!}";
	}

	static String shown(String line, String empty) {
		return (line.length == 0) ? empty : FlowchartLabels.htmlTextOf(SequenceDb.restore(line));
	}

	static void paint(SvgWriter svg, String name, String? value) {
		if ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) {
			svg.writeAttributeStringString(name, value!);
		}
	}

	static SvgTranslate translate(double x, double y) {
		return SvgTranslate.ofDoubleDoubleString(x, y, ", ");
	}
}
