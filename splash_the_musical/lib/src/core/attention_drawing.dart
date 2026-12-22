// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawing {
	static const double FontSize = 12.0;
	static const double LineHeight = 15.0;
	static const double WrapWidth = 160.0;
	static const double PadX = 8.0;
	static const double PadY = 5.0;
	static const double Clearance = 20.0;
	static const double StackGap = 6.0;
	static const double GroupPadding = 10.0;
	static const double PillHeight = 18.0;
	static const double PillPadding = 7.0;
	static const double ArrowLength = 9.0;
	static const double BracketDepth = 6.0;
	static const double BracketGap = 6.0;
	static const double ViewPadding = 24.0;
	static const double MaxZoom = 3.0;
	static const double Edge = 2.0;
	static final TimeSpan ViewMove = TimeSpan.fromMillisecondsLong(400);
	late final AnimationStates _states;
	late final AnimationRoles _roles;
	late final String _fontFamily;
	bool _all = false;
	final Map<String, AttentionDrawingIPlaced> _placed = <String, AttentionDrawingIPlaced>{};
	(double, double, double, double) margin = (0.0, 0.0, 0.0, 0.0);
	late final List<ViewKey> view;
	AnimationStylesheet? sheet = null;

	AttentionDrawing(AnimationStates states, AnimationScope scope, AttentionPlace? Function(AnimationElement) places, SvgViewBox diagram, AnimationRoles roles, ITextMeasurer measurer, String fontFamily, bool all) {
		this._states = states;
		this._roles = roles;
		this._fontFamily = fontFamily;
		this._all = all;
		(double, double, double, double) t5271_t = states.hasElementOverlays ? StateDrawing.margin : (0.0, 0.0, 0.0, 0.0);
		double top = t5271_t.$1;
		double right = t5271_t.$2;
		double bottom = t5271_t.$3;
		double left = t5271_t.$4;
		ShapeBounds clear = ShapeBounds.ofDoubleDoubleDoubleDouble(diagram.x - left, diagram.y - top, (diagram.x + diagram.width) + right, (diagram.y + diagram.height) + bottom);
		Map<AnimationElement, AttentionPlace?> cache = <AnimationElement, AttentionPlace?>{};
		AttentionPlace? placeFn(AnimationElement element) {
			List<AttentionPlace?> place = List<AttentionPlace?>.filled(1, null);
			if (!(dictionaryTryGetValue<AnimationElement, AttentionPlace?>(cache, element, place, null))) {
				cache[element] = place[0] = places(element);
			}
			return place[0];
		}
		List<(AnimationElement, ShapeBounds)> obstacles = <(AnimationElement, ShapeBounds)>[];
		List<ScopeElement> t5272_l = scope.elements;
		int t5273_n = t5272_l.length;
		for (int t5274_i = 0; t5274_i < t5273_n; t5274_i++) {
			ScopeElement element = t5272_l[t5274_i];
			{
				int t5275_p;
				AttentionPlace? t5276_p = null;
				if ((((t5275_p = element.element.kind) == 0) || (t5275_p == 3)) && ((t5276_p = placeFn(element.element)) != null)) {
					obstacles.add((element.element, t5276_p!.anchor));
					ShapeBounds? t5277_p;
					if ((t5277_p = t5276_p!.foot) != null) {
						obstacles.add((element.element, t5277_p!));
					}
				}
			}
		}
		ShapeBounds extent = ShapeBounds.ofDoubleDoubleDoubleDouble(diagram.x, diagram.y, diagram.x + diagram.width, diagram.y + diagram.height);
		TimeSpan duration = states.lowered.duration;
		List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> callouts = <(ShapeBounds, List<(TimeSpan, TimeSpan)>)>[];
		List<StateOverlay> t5278_l = states.overlays;
		int t5279_n = t5278_l.length;
		for (int t5280_i = 0; t5280_i < t5279_n; t5280_i++) {
			StateOverlay overlay = t5278_l[t5280_i];
			{
				int t5281_s;
				AttentionPlace? t5282_p;
				AttentionPlace? t5284_p;
				AttentionPlace? t5285_p;
				AttentionDrawingIPlaced? placed = (((t5281_s = overlay.kind) == 6) && ((t5282_p = placeFn(overlay.owner)) != null)) ? this.placeCallout(overlay, t5282_p!, clear, obstacles, callouts, AttentionDrawing.shown(overlay, duration), measurer) : ((t5281_s == 7) ? this.placeGroup(overlay, (AnimationElement t5283_v) => placeFn(t5283_v), measurer) : (((t5281_s == 8) && (((t5284_p = placeFn(overlay.members[0])) != null) && ((t5285_p = placeFn(overlay.members[1])) != null))) ? this.placeBecause(overlay, t5284_p!, t5285_p!, clear, obstacles, measurer) : (((t5281_s == 13) && scope.notesBelow) ? this.placeNoteBelow(overlay, (AnimationElement t5286_v) => placeFn(t5286_v), clear, callouts, AttentionDrawing.shown(overlay, duration), measurer) : ((t5281_s == 13) ? this.placeNote(overlay, (AnimationElement t5287_v) => placeFn(t5287_v), clear, callouts, AttentionDrawing.shown(overlay, duration), measurer) : null))));
				if (placed != null) {
					this._placed[overlay.id] = placed!;
					extent = extent.union(placed!.bounds());
				}
			}
		}
		this.margin = (math.max(top, AttentionDrawing.whole(diagram.y - extent.minY)), math.max(right, AttentionDrawing.whole(extent.maxX - (diagram.x + diagram.width))), math.max(bottom, AttentionDrawing.whole(extent.maxY - (diagram.y + diagram.height))), math.max(left, AttentionDrawing.whole(diagram.x - extent.minX)));
		(double, double, double, double) t5288_t = this.margin;
		double marginTop = t5288_t.$1;
		double marginRight = t5288_t.$2;
		double marginBottom = t5288_t.$3;
		double marginLeft = t5288_t.$4;
		SvgViewBox root = SvgViewBox.ofDoubleDoubleDoubleDouble(diagram.x - marginLeft, diagram.y - marginTop, (diagram.width + marginLeft) + marginRight, (diagram.height + marginTop) + marginBottom);
		this.view = AttentionDrawing.viewKeys(states.focus, root, (AnimationElement t5289_v) => placeFn(t5289_v), this.beside, duration);
	}

	ShapeBounds beside(TimeSpan from, TimeSpan to) {
		ShapeBounds box = ShapeBounds.none;
		List<StateOverlay> t5290_l = this._states.overlays;
		int t5291_n = t5290_l.length;
		for (int t5292_i = 0; t5292_i < t5291_n; t5292_i++) {
			StateOverlay overlay = t5290_l[t5292_i];
			{
				List<AttentionDrawingIPlaced?> placed = List<AttentionDrawingIPlaced?>.filled(1, null);
				if ((dictionaryTryGetValue<String, AttentionDrawingIPlaced>(this._placed, overlay.id, placed, null)) && AttentionDrawing.overlaps(AttentionDrawing.shown(overlay, this._states.lowered.duration), <(TimeSpan, TimeSpan)>[(from, to)])) {
					box = box.union(placed[0]!.bounds());
				}
			}
		}
		return box;
	}

	static bool draws(AnimationStates states) {
		if (states.movesView) {
			return true;
		}
		List<StateOverlay> t5293_l = states.overlays;
		int t5294_n = t5293_l.length;
		for (int t5295_i = 0; t5295_i < t5294_n; t5295_i++) {
			StateOverlay overlay = t5293_l[t5295_i];
			{
				if (!overlay.onElement) {
					return true;
				}
			}
		}
		return false;
	}

	void write(SvgWriter svg) {
		List<StateOverlay> t5296_l = this._states.overlays;
		int t5297_n = t5296_l.length;
		for (int t5298_i = 0; t5298_i < t5297_n; t5298_i++) {
			StateOverlay overlay = t5296_l[t5298_i];
			{
				List<AttentionDrawingIPlaced?> placed = List<AttentionDrawingIPlaced?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, AttentionDrawingIPlaced>(this._placed, overlay.id, placed, null))) || (!(this._all || overlay.shownAtEnd))) {
					continue;
				}
				svg.beginLayer(overlay.id);
				String? classes = (this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0);
				AnimationStylesheet.startGroup(svg, classes);
				svg.startElementSvgName(SvgName.G);
				int t5299_s;
				svg.writeAttributeSvgNameString(SvgName.Class, ((t5299_s = overlay.kind) == 6) ? "stm-attention stm-attention-callout" : ((t5299_s == 7) ? "stm-attention stm-attention-group" : ((t5299_s == 13) ? "stm-attention stm-attention-note" : "stm-attention stm-attention-because")));
				RolePaint paint = this._roles.ofNullableAnimationRole(overlay.role);
				String line = (overlay.role == null) ? this._roles.border : paint.color;
				AttentionDrawingPlacedCallout? callout = null;
				AttentionDrawingPlacedGroup? group = null;
				AttentionDrawingPlacedBecause? because = null;
				AttentionDrawingPlacedNote? note = null;
				AttentionDrawingPlacedNoteBelow? note_2 = null;
				AttentionDrawingIPlaced t5300_s = placed[0]!;
				if ((callout = t5300_s is AttentionDrawingPlacedCallout ? t5300_s as AttentionDrawingPlacedCallout : null) != null) {
					this.writeCallout(svg, callout!, paint, line);
				} else if ((group = t5300_s is AttentionDrawingPlacedGroup ? t5300_s as AttentionDrawingPlacedGroup : null) != null) {
					this.writeGroup(svg, group!, paint, line);
				} else if ((because = t5300_s is AttentionDrawingPlacedBecause ? t5300_s as AttentionDrawingPlacedBecause : null) != null) {
					this.writeBecause(svg, because!, paint, line);
				} else if ((note = t5300_s is AttentionDrawingPlacedNote ? t5300_s as AttentionDrawingPlacedNote : null) != null) {
					this.writeNote(svg, note!, paint, line);
				} else if ((note_2 = t5300_s is AttentionDrawingPlacedNoteBelow ? t5300_s as AttentionDrawingPlacedNoteBelow : null) != null) {
					this.writeNoteBelow(svg, note_2!, paint, line);
				}
				svg.endElement();
				AnimationStylesheet.endGroup(svg, classes != null);
				svg.endLayer();
			}
		}
	}

	AttentionDrawingIPlaced placeCallout(StateOverlay overlay, AttentionPlace place, ShapeBounds clear, List<(AnimationElement, ShapeBounds)> obstacles, List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> callouts, List<(TimeSpan, TimeSpan)> shown, ITextMeasurer measurer) {
		List<String> lines = this.wrap(overlay.text, measurer);
		double widest = this.textWidth(lines[0], measurer);
		for (int i = 1; i < lines.length; i++) {
			double lineWidth = this.textWidth(lines[i], measurer);
			if (lineWidth > widest) {
				widest = lineWidth;
			}
		}
		double width = widest + 16.0;
		double height = ((lines.length.toDouble()) * 15.0) + 10.0;
		ShapeBounds anchor = place.anchor;
		(ShapeBounds, ShapePoint, ShapePoint, int)? best = null;
		Int32List t5301_a = Int32List.fromList([0, 1, 2, 3]);
		int t5302_o = 0;
		int t5303_n = t5301_a.length;
		for (int t5304_i = 0; t5304_i < t5303_n; t5304_i++) {
			int side = t5301_a[t5302_o + t5304_i];
			{
				ShapeBounds box = (side == 0) ? AttentionDrawing.rect(clear.maxX + 20.0, AttentionDrawing.centerY(anchor) - (height / 2.0), width, height) : ((side == 1) ? AttentionDrawing.rect((clear.minX - 20.0) - width, AttentionDrawing.centerY(anchor) - (height / 2.0), width, height) : ((side == 2) ? AttentionDrawing.rect(AttentionDrawing.centerX(anchor) - (width / 2.0), (clear.minY - 20.0) - height, width, height) : AttentionDrawing.rect(AttentionDrawing.centerX(anchor) - (width / 2.0), clear.maxY + 20.0, width, height)));
				box = AttentionDrawing.stack_(box, side, shown, callouts);
				(ShapePoint, ShapePoint) t5305_t = (side == 0) ? (ShapePoint.ofDoubleDouble(anchor.maxX, AttentionDrawing.centerY(anchor)), ShapePoint.ofDoubleDouble(box.minX, AttentionDrawing.centerY(box))) : ((side == 1) ? (ShapePoint.ofDoubleDouble(anchor.minX, AttentionDrawing.centerY(anchor)), ShapePoint.ofDoubleDouble(box.maxX, AttentionDrawing.centerY(box))) : ((side == 2) ? (ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(anchor), anchor.minY), ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(box), box.maxY)) : (ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(anchor), anchor.maxY), ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(box), box.minY))));
				ShapePoint start = t5305_t.$1;
				ShapePoint end = t5305_t.$2;
				int crossings = 0;
				List<(AnimationElement, ShapeBounds)> t5306_l = obstacles;
				int t5307_n = t5306_l.length;
				for (int t5308_i = 0; t5308_i < t5307_n; t5308_i++) {
					(AnimationElement, ShapeBounds) t5309_e = t5306_l[t5308_i];
					AnimationElement element = t5309_e.$1;
					ShapeBounds obstacle = t5309_e.$2;
					{
						if ((!(element == overlay.owner)) && AttentionDrawing.crosses(start, end, obstacle)) {
							crossings++;
						}
					}
				}
				if ((best == null) || (crossings < best!.$4)) {
					best = (box, start, end, crossings);
				}
				if (crossings == 0) {
					break;
				}
			}
		}
		(ShapeBounds, ShapePoint, ShapePoint, int) t5310_t = best!;
		ShapeBounds chosen = t5310_t.$1;
		ShapePoint from = t5310_t.$2;
		ShapePoint to = t5310_t.$3;
		callouts.add((chosen, shown));
		ShapeBounds extent = chosen.add(from.x, from.y).add(to.x, to.y);
		return AttentionDrawingPlacedCallout(AttentionDrawing.grow(extent, 2.0), chosen, lines, from, to);
	}

	static ShapeBounds stack_(ShapeBounds box, int side, List<(TimeSpan, TimeSpan)> shown, List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> callouts) {
		for (int pass = 0; pass <= callouts.length; pass++) {
			bool moved = false;
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5311_l = callouts;
			int t5312_n = t5311_l.length;
			for (int t5313_i = 0; t5313_i < t5312_n; t5313_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5314_e = t5311_l[t5313_i];
				ShapeBounds other = t5314_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5314_e.$2;
				{
					if ((!AttentionDrawing.overlaps(shown, times!)) || (!AttentionDrawing.intersects(AttentionDrawing.grow(box, 3.0), AttentionDrawing.grow(other, 3.0)))) {
						continue;
					}
					box = ((side == 0) || (side == 1)) ? AttentionDrawing.rect(box.minX, other.maxY + 6.0, box.width, box.height) : AttentionDrawing.rect(other.maxX + 6.0, box.minY, box.width, box.height);
					moved = true;
				}
			}
			if (!moved) {
				break;
			}
		}
		return box;
	}

	AttentionDrawingIPlaced? placeGroup(StateOverlay overlay, AttentionPlace? Function(AnimationElement) places, ITextMeasurer measurer) {
		ShapeBounds box = ShapeBounds.none;
		List<AnimationElement> t5315_l = overlay.members;
		int t5316_n = t5315_l.length;
		for (int t5317_i = 0; t5317_i < t5316_n; t5317_i++) {
			AnimationElement member = t5315_l[t5317_i];
			{
				AttentionPlace? t5318_p;
				if ((t5318_p = places(member)) != null) {
					box = box.union(t5318_p!.box);
				}
			}
		}
		if (box.isEmpty) {
			return null;
		}
		ShapeBounds outline = AttentionDrawing.grow(box, 10.0);
		ShapeBounds? label = null;
		ShapeBounds extent = outline;
		if (overlay.text.length > 0) {
			double width = this.textWidth(overlay.text, measurer) + 14.0;
			label = AttentionDrawing.rect(outline.minX + 10.0, outline.minY - 9.0, width, 18.0);
			extent = extent.union(label!);
		}
		return AttentionDrawingPlacedGroup(AttentionDrawing.grow(extent, 2.0), outline, label, overlay.text);
	}

	AttentionDrawingIPlaced? placeNoteBelow(StateOverlay overlay, AttentionPlace? Function(AnimationElement) places, ShapeBounds clear, List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> beside, List<(TimeSpan, TimeSpan)> shown, ITextMeasurer measurer) {
		ShapeBounds span = ShapeBounds.none;
		List<AnimationElement> t5319_l = overlay.members;
		int t5320_n = t5319_l.length;
		for (int t5321_i = 0; t5321_i < t5320_n; t5321_i++) {
			AnimationElement member = t5319_l[t5321_i];
			{
				AttentionPlace? t5322_p;
				if ((t5322_p = places(member)) != null) {
					span = span.union(t5322_p!.box);
				}
			}
		}
		if (span.isEmpty) {
			return null;
		}
		double pill = this.textWidth(overlay.text, measurer) + 14.0;
		double middle = AttentionDrawing.centerX(span);
		double height = 30.0;
		ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(span.minX, middle - (pill / 2.0)), clear.maxY + 20.0, math.max(span.maxX, middle + (pill / 2.0)), (clear.maxY + 20.0) + height);
		for (int pass = 0; pass <= beside.length; pass++) {
			bool moved = false;
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5323_l = beside;
			int t5324_n = t5323_l.length;
			for (int t5325_i = 0; t5325_i < t5324_n; t5325_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5326_e = t5323_l[t5325_i];
				ShapeBounds other = t5326_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5326_e.$2;
				{
					if (AttentionDrawing.overlaps(shown, times!) && AttentionDrawing.intersects(AttentionDrawing.grow(box, 3.0), AttentionDrawing.grow(other, 3.0))) {
						box = AttentionDrawing.rect(box.minX, other.maxY + 6.0, box.width, box.height);
						moved = true;
					}
				}
			}
			if (!moved) {
				break;
			}
		}
		beside.add((box, shown));
		ShapeBounds label = AttentionDrawing.rect(middle - (pill / 2.0), (box.minY + 6.0) + 6.0, pill, 18.0);
		return AttentionDrawingPlacedNoteBelow(AttentionDrawing.grow(box, 2.0), box.minY, span.minX, span.maxX, label, overlay.text);
	}

	AttentionDrawingIPlaced? placeNote(StateOverlay overlay, AttentionPlace? Function(AnimationElement) places, ShapeBounds clear, List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> beside, List<(TimeSpan, TimeSpan)> shown, ITextMeasurer measurer) {
		ShapeBounds span = ShapeBounds.none;
		List<AnimationElement> t5327_l = overlay.members;
		int t5328_n = t5327_l.length;
		for (int t5329_i = 0; t5329_i < t5328_n; t5329_i++) {
			AnimationElement member = t5327_l[t5329_i];
			{
				AttentionPlace? t5330_p;
				if ((t5330_p = places(member)) != null) {
					span = span.union(t5330_p!.box);
				}
			}
		}
		if (span.isEmpty) {
			return null;
		}
		double width = (12.0 + this.textWidth(overlay.text, measurer)) + 14.0;
		double middle = AttentionDrawing.centerY(span);
		ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(clear.maxX + 20.0, math.min(span.minY, middle - 9.0), (clear.maxX + 20.0) + width, math.max(span.maxY, middle + 9.0));
		for (int pass = 0; pass <= beside.length; pass++) {
			bool moved = false;
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5331_l = beside;
			int t5332_n = t5331_l.length;
			for (int t5333_i = 0; t5333_i < t5332_n; t5333_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5334_e = t5331_l[t5333_i];
				ShapeBounds other = t5334_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5334_e.$2;
				{
					if (AttentionDrawing.overlaps(shown, times!) && AttentionDrawing.intersects(AttentionDrawing.grow(box, 3.0), AttentionDrawing.grow(other, 3.0))) {
						box = AttentionDrawing.rect(other.maxX + 6.0, box.minY, box.width, box.height);
						moved = true;
					}
				}
			}
			if (!moved) {
				break;
			}
		}
		beside.add((box, shown));
		ShapeBounds label = AttentionDrawing.rect((box.minX + 6.0) + 6.0, middle - 9.0, (box.width - 6.0) - 6.0, 18.0);
		return AttentionDrawingPlacedNote(AttentionDrawing.grow(box, 2.0), box.minX, span.minY, span.maxY, label, overlay.text);
	}

	AttentionDrawingIPlaced? placeBecause(StateOverlay overlay, AttentionPlace cause, AttentionPlace effect, ShapeBounds diagram, List<(AnimationElement, ShapeBounds)> obstacles, ITextMeasurer measurer) {
		ShapeBounds a = cause.anchor;
		ShapeBounds b = effect.anchor;
		double ax = AttentionDrawing.centerX(a);
		double ay = AttentionDrawing.centerY(a);
		double bx = AttentionDrawing.centerX(b);
		double by = AttentionDrawing.centerY(b);
		double length = math.sqrt(((bx - ax) * (bx - ax)) + ((by - ay) * (by - ay)));
		if (!(length > 1.0)) {
			return null;
		}
		double ux = (bx - ax) / length;
		double uy = (by - ay) / length;
		double nx = -uy;
		double ny = ux;
		(double, double) t5335_t = AttentionDrawing.exit(a, ax, ay, ux, uy);
		double from_1 = t5335_t.$1;
		double from_2 = t5335_t.$2;
		(double, double) t5336_t = AttentionDrawing.exit(b, bx, by, -ux, -uy);
		double to_1 = t5336_t.$1;
		double to_2 = t5336_t.$2;
		double chord = math.sqrt(((to_1 - from_1) * (to_1 - from_1)) + ((to_2 - from_2) * (to_2 - from_2)));
		double least = math.max(24.0, 0.3 * chord);
		double mx = (from_1 + to_1) / 2.0;
		double my = (from_2 + to_2) / 2.0;
		double labelWidth = (overlay.text.length > 0) ? (this.textWidth(overlay.text, measurer) + 14.0) : 0.0;
		double outward = ((((mx - AttentionDrawing.centerX(diagram)) * nx) + ((my - AttentionDrawing.centerY(diagram)) * ny)) >= 0.0) ? 1.0 : (-1.0);
		AttentionDrawingPlacedBecause? best = null;
		int fewest = 2147483647;
		List<(double, double)> bends = <(double, double)>[];
		Float64List t5337_a = Float64List.fromList([1.0, 1.8, 2.6]);
		int t5338_o = 0;
		int t5339_n = t5337_a.length;
		for (int t5340_i = 0; t5340_i < t5339_n; t5340_i++) {
			double f = t5337_a[t5338_o + t5340_i];
			{
				bends.add((outward, least * f));
				bends.add((-outward, least * f));
			}
		}
		List<(double, double)> t5341_l = bends;
		int t5342_n = t5341_l.length;
		for (int t5343_i = 0; t5343_i < t5342_n; t5343_i++) {
			(double, double) t5344_e = t5341_l[t5343_i];
			double sign = t5344_e.$1;
			double bend = t5344_e.$2;
			{
				double control_1 = mx + (((sign * 2.0) * bend) * nx);
				double control_2 = my + (((sign * 2.0) * bend) * ny);
				double px = mx + ((sign * bend) * nx);
				double py = my + ((sign * bend) * ny);
				ShapeBounds? label = null;
				if (labelWidth > 0.0) {
					double away = (((nx.abs() * labelWidth) / 2.0) + ((ny.abs() * 18.0) / 2.0)) + 4.0;
					double lx = px + ((sign * away) * nx);
					double ly = py + ((sign * away) * ny);
					label = AttentionDrawing.rect(lx - (labelWidth / 2.0), ly - 9.0, labelWidth, 18.0);
				}
				int hits = 0;
				List<(AnimationElement, ShapeBounds)> t5345_l = obstacles;
				int t5346_n = t5345_l.length;
				for (int t5347_i = 0; t5347_i < t5346_n; t5347_i++) {
					(AnimationElement, ShapeBounds) t5348_e = t5345_l[t5347_i];
					AnimationElement element = t5348_e.$1;
					ShapeBounds box = t5348_e.$2;
					{
						if ((element == overlay.members[0]) || (element == overlay.members[1])) {
							continue;
						}
						ShapeBounds? t5349_p;
						if (((t5349_p = label) != null) && AttentionDrawing.intersects(t5349_p!, box)) {
							hits++;
						}
						for (int i = 1; i < 8; i++) {
							double t = (i.toDouble()) / 8.0;
							double x = ((((1.0 - t) * (1.0 - t)) * from_1) + (((2.0 * (1.0 - t)) * t) * control_1)) + ((t * t) * to_1);
							double y = ((((1.0 - t) * (1.0 - t)) * from_2) + (((2.0 * (1.0 - t)) * t) * control_2)) + ((t * t) * to_2);
							if ((((x > box.minX) && (x < box.maxX)) && (y > box.minY)) && (y < box.maxY)) {
								hits++;
								break;
							}
						}
					}
				}
				if (hits < fewest) {
					double tx = to_1 - control_1;
					double ty = to_2 - control_2;
					double tangent = math.sqrt((tx * tx) + (ty * ty));
					(double, double) t5350_t = (tangent > 0.0) ? (tx / tangent, ty / tangent) : (ux, uy);
					tx = t5350_t.$1;
					ty = t5350_t.$2;
					double baseX = to_1 - (9.0 * tx);
					double baseY = to_2 - (9.0 * ty);
					ShapePoint wing1 = ShapePoint.ofDoubleDouble(baseX - (4.5 * ty), baseY + (4.5 * tx));
					ShapePoint wing2 = ShapePoint.ofDoubleDouble(baseX + (4.5 * ty), baseY - (4.5 * tx));
					ShapeBounds extent = ShapeBounds.of(<ShapePoint>[ShapePoint.ofDoubleDouble(from_1, from_2), ShapePoint.ofDoubleDouble(control_1, control_2), ShapePoint.ofDoubleDouble(to_1, to_2), wing1, wing2]);
					ShapeBounds? t5351_p;
					if ((t5351_p = label) != null) {
						extent = extent.union(t5351_p!);
					}
					best = AttentionDrawingPlacedBecause(AttentionDrawing.grow(extent, 2.0), ShapePoint.ofDoubleDouble(from_1, from_2), ShapePoint.ofDoubleDouble(control_1, control_2), ShapePoint.ofDoubleDouble(to_1, to_2), wing1, wing2, label, overlay.text);
					fewest = hits;
				}
				if (hits == 0) {
					break;
				}
			}
		}
		return best;
	}

	void writeCallout(SvgWriter svg, AttentionDrawingPlacedCallout callout, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5352_h = SvgValueHandler.ofIntIntSvgWriter(4, 4, svg);
		t5352_h.appendLiteral("M");
		t5352_h.appendFormattedDouble(callout.start.x);
		t5352_h.appendLiteral(",");
		t5352_h.appendFormattedDouble(callout.start.y);
		t5352_h.appendLiteral("L");
		t5352_h.appendFormattedDouble(callout.end.x);
		t5352_h.appendLiteral(",");
		t5352_h.appendFormattedDouble(callout.end.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5352_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		svg.startElementString("circle");
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-attention-anchor");
		svg.writeAttributeStringDouble("cx", callout.start.x);
		svg.writeAttributeStringDouble("cy", callout.start.y);
		svg.writeAttributeStringDouble("r", 3.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, line);
		svg.endElement();
		ShapeBounds box = callout.box;
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, box.minX);
		svg.writeAttributeSvgNameDouble(SvgName.Y, box.minY);
		svg.writeAttributeSvgNameDouble(SvgName.Width, box.width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, box.height);
		svg.writeAttributeStringDouble("rx", 4.0);
		svg.writeAttributeStringDouble("ry", 4.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		svg.endElement();
		for (int i = 0; i < callout.lines.length; i++) {
			this.writeText(svg, callout.lines[i], AttentionDrawing.centerX(box), (box.minY + 5.0) + (15.0 * ((i.toDouble()) + 0.5)), paint.on);
		}
	}

	void writeGroup(SvgWriter svg, AttentionDrawingPlacedGroup group, RolePaint paint, String line) {
		ShapeBounds outline = group.outline;
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, outline.minX);
		svg.writeAttributeSvgNameDouble(SvgName.Y, outline.minY);
		svg.writeAttributeSvgNameDouble(SvgName.Width, outline.width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, outline.height);
		svg.writeAttributeStringDouble("rx", 8.0);
		svg.writeAttributeStringDouble("ry", 8.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke-dasharray", "6 4");
		svg.endElement();
		ShapeBounds? t5353_p;
		if ((t5353_p = group.label) != null) {
			this.writePill(svg, t5353_p!, group.text, paint, line);
		}
	}

	void writeBecause(SvgWriter svg, AttentionDrawingPlacedBecause because, RolePaint paint, String line) {
		ShapePoint from = because.from;
		ShapePoint control = because.control;
		ShapePoint to = because.to;
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5354_h = SvgValueHandler.ofIntIntSvgWriter(6, 6, svg);
		t5354_h.appendLiteral("M");
		t5354_h.appendFormattedDouble(from.x);
		t5354_h.appendLiteral(",");
		t5354_h.appendFormattedDouble(from.y);
		t5354_h.appendLiteral("Q");
		t5354_h.appendFormattedDouble(control.x);
		t5354_h.appendLiteral(",");
		t5354_h.appendFormattedDouble(control.y);
		t5354_h.appendLiteral(" ");
		t5354_h.appendFormattedDouble(to.x);
		t5354_h.appendLiteral(",");
		t5354_h.appendFormattedDouble(to.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5354_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke-dasharray", "6 4");
		svg.endElement();
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5355_h = SvgValueHandler.ofIntIntSvgWriter(7, 6, svg);
		t5355_h.appendLiteral("M");
		t5355_h.appendFormattedDouble(to.x);
		t5355_h.appendLiteral(",");
		t5355_h.appendFormattedDouble(to.y);
		t5355_h.appendLiteral("L");
		t5355_h.appendFormattedDouble(because.wing1.x);
		t5355_h.appendLiteral(",");
		t5355_h.appendFormattedDouble(because.wing1.y);
		t5355_h.appendLiteral("L");
		t5355_h.appendFormattedDouble(because.wing2.x);
		t5355_h.appendLiteral(",");
		t5355_h.appendFormattedDouble(because.wing2.y);
		t5355_h.appendLiteral("Z");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5355_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, line);
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		svg.endElement();
		ShapeBounds? t5356_p;
		if ((t5356_p = because.label) != null) {
			this.writePill(svg, t5356_p!, because.text, paint, line);
		}
	}

	void writeNoteBelow(SvgWriter svg, AttentionDrawingPlacedNoteBelow note, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5357_h = SvgValueHandler.ofIntIntSvgWriter(5, 5, svg);
		t5357_h.appendLiteral("M");
		t5357_h.appendFormattedDouble(note.left);
		t5357_h.appendLiteral(",");
		t5357_h.appendFormattedDouble(note.y);
		t5357_h.appendLiteral("V");
		t5357_h.appendFormattedDouble(note.y + 6.0);
		t5357_h.appendLiteral("H");
		t5357_h.appendFormattedDouble(note.right);
		t5357_h.appendLiteral("V");
		t5357_h.appendFormattedDouble(note.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5357_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		this.writePill(svg, note.label, note.text, paint, line);
	}

	void writeNote(SvgWriter svg, AttentionDrawingPlacedNote note, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5358_h = SvgValueHandler.ofIntIntSvgWriter(5, 5, svg);
		t5358_h.appendLiteral("M");
		t5358_h.appendFormattedDouble(note.x);
		t5358_h.appendLiteral(",");
		t5358_h.appendFormattedDouble(note.top);
		t5358_h.appendLiteral("H");
		t5358_h.appendFormattedDouble(note.x + 6.0);
		t5358_h.appendLiteral("V");
		t5358_h.appendFormattedDouble(note.bottom);
		t5358_h.appendLiteral("H");
		t5358_h.appendFormattedDouble(note.x);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5358_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		this.writePill(svg, note.label, note.text, paint, line);
	}

	void writePill(SvgWriter svg, ShapeBounds pill, String text, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, pill.minX);
		svg.writeAttributeSvgNameDouble(SvgName.Y, pill.minY);
		svg.writeAttributeSvgNameDouble(SvgName.Width, pill.width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, pill.height);
		svg.writeAttributeStringDouble("rx", 9.0);
		svg.writeAttributeStringDouble("ry", 9.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		svg.endElement();
		this.writeText(svg, text, AttentionDrawing.centerX(pill), AttentionDrawing.centerY(pill), paint.on);
	}

	void writeText(SvgWriter svg, String text, double x, double y, String fill) {
		svg.startElementSvgName(SvgName.TextElement);
		svg.writeAttributeSvgNameDouble(SvgName.X, x);
		svg.writeAttributeSvgNameDouble(SvgName.Y, y);
		svg.writeAttributeSvgNameString(SvgName.TextAnchor, "middle");
		svg.writeAttributeStringString("dominant-baseline", "central");
		svg.writeAttributeSvgNameDouble(SvgName.FontSize, 12.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, fill);
		svg.writeText(chars(text), 0, text.length);
		svg.endElement();
	}

	List<String> wrap(String text, ITextMeasurer measurer) {
		List<String> lines = <String>[];
		String current = "";
		List<String?> t5359_a = StringSplit.splitStringCharBoolBool(text, 32, true, false);
		int t5360_o = 0;
		int t5361_n = t5359_a.length;
		for (int t5362_i = 0; t5362_i < t5361_n; t5362_i++) {
			String word = t5359_a[t5360_o + t5362_i]!;
			{
				String joined = (current.length == 0) ? word : "${current} ${word}";
				if ((current.length > 0) && (this.textWidth(joined, measurer) > 160.0)) {
					lines.add(current);
					current = word;
				} else {
					current = joined;
				}
			}
		}
		lines.add(current);
		return lines;
	}

	double textWidth(String text, ITextMeasurer measurer) {
		return measurer.measure(chars(text), 0, text.length, FontSpec.ofStringDoubleIntFontStyle(this._fontFamily, 12.0, 400, 0)).width;
	}

	static List<ViewKey> viewKeys(List<FocusChange> focus, SvgViewBox root, AttentionPlace? Function(AnimationElement) places, ShapeBounds Function(TimeSpan, TimeSpan) beside, TimeSpan duration) {
		bool close = false;
		List<FocusChange> t5363_l = focus;
		int t5364_n = t5363_l.length;
		for (int t5365_i = 0; t5365_i < t5364_n; t5365_i++) {
			FocusChange change = t5363_l[t5365_i];
			{
				close |= change.close;
			}
		}
		if (!close) {
			return <ViewKey>[];
		}
		List<ViewKey> keys = <ViewKey>[];
		for (int i = 0; i < focus.length; i++) {
			TimeSpan until = ((i + 1) < focus.length) ? focus[i + 1].at : TimeSpan.maxValue;
			(double, double, double) t5366_t = focus[i].close ? AttentionDrawing.fit(focus[i].lit, beside(focus[i].at, until), root, places) : (0.0, 0.0, 1.0);
			double x = t5366_t.$1;
			double y = t5366_t.$2;
			double scale = t5366_t.$3;
			if (i == 0) {
				keys.add(ViewKey.ofTimeSpanDoubleDoubleDoubleAnimationEase(TimeSpan.zero, x, y, scale, AnimationEase.linear));
				continue;
			}
			ViewKey last = keys[keys.length - 1];
			if (((last.x == x) && (last.y == y)) && (last.scale == scale)) {
				continue;
			}
			TimeSpan at = focus[i].at;
			TimeSpan limit = ((i + 1) < focus.length) ? focus[i + 1].at : duration;
			TimeSpan end = TimeSpan.lessThan(TimeSpan.addition(at, AttentionDrawing.ViewMove), limit) ? TimeSpan.addition(at, AttentionDrawing.ViewMove) : limit;
			if (TimeSpan.lessThanOrEqual(end, at)) {
				continue;
			}
			if (TimeSpan.lessThan(last.at, at)) {
				ViewKey t5367_new = last.copy();
				t5367_new.at = at;
				t5367_new.ease = AnimationEase.linear;
				keys.add(t5367_new);
			}
			keys.add(ViewKey.ofTimeSpanDoubleDoubleDoubleAnimationEase(end, x, y, scale, AnimationEase.easeInOut));
		}
		return keys.any((ViewKey k) => !k.atRest) ? keys : (<ViewKey>[]);
	}

	static (double, double, double) fit(List<AnimationElement> lit, ShapeBounds beside, SvgViewBox root, AttentionPlace? Function(AnimationElement) places) {
		ShapeBounds box = beside;
		List<AnimationElement> t5368_l = lit;
		int t5369_n = t5368_l.length;
		for (int t5370_i = 0; t5370_i < t5369_n; t5370_i++) {
			AnimationElement element = t5368_l[t5370_i];
			{
				AttentionPlace? t5371_p;
				if ((t5371_p = places(element)) != null) {
					box = box.union(t5371_p!.box);
				}
			}
		}
		if (box.isEmpty) {
			return (0.0, 0.0, 1.0);
		}
		box = AttentionDrawing.grow(box, 24.0);
		double scale = math.min(3.0, math.min(root.width / box.width, root.height / box.height));
		if (!(scale > 1.0001)) {
			return (0.0, 0.0, 1.0);
		}
		scale = MathRound.roundDoubleInt(scale, 4);
		double width = root.width / scale;
		double height = root.height / scale;
		double left = MathClamp.clampDoubleDoubleDouble(AttentionDrawing.centerX(box) - (width / 2.0), root.x, (root.x + root.width) - width);
		double top = MathClamp.clampDoubleDoubleDouble(AttentionDrawing.centerY(box) - (height / 2.0), root.y, (root.y + root.height) - height);
		return (MathRound.roundDoubleInt(root.x - (scale * left), 3), MathRound.roundDoubleInt(root.y - (scale * top), 3), scale);
	}

	static List<(TimeSpan, TimeSpan)> shown(StateOverlay overlay, TimeSpan duration) {
		List<(TimeSpan, TimeSpan)> spans = <(TimeSpan, TimeSpan)>[];
		TimeSpan? from = overlay.initial ? TimeSpan.zero : null;
		List<(TimeSpan, bool)> t5372_l = overlay.changes;
		int t5373_n = t5372_l.length;
		for (int t5374_i = 0; t5374_i < t5373_n; t5374_i++) {
			(TimeSpan, bool) t5375_e = t5372_l[t5374_i];
			TimeSpan at = t5375_e.$1;
			bool shown = t5375_e.$2;
			{
				if (shown) {
					from = at;
				} else {
					TimeSpan? t5376_p;
					if ((t5376_p = from) != null) {
						spans.add((t5376_p!, at));
						from = null;
					}
				}
			}
		}
		TimeSpan? t5377_p;
		if ((t5377_p = from) != null) {
			spans.add((t5377_p!, TimeSpan.maxValue));
		}
		return spans;
	}

	static bool overlaps(List<(TimeSpan, TimeSpan)> a, List<(TimeSpan, TimeSpan)> b) {
		return a.any(((TimeSpan, TimeSpan) x) => b.any(((TimeSpan, TimeSpan) y) => TimeSpan.lessThan(x.$1, y.$2) && TimeSpan.lessThan(y.$1, x.$2)));
	}

	static (double, double) exit(ShapeBounds box, double cx, double cy, double ux, double uy) {
		double tx = (ux.abs() > 1E-09) ? ((box.width / 2.0) / ux.abs()) : double.infinity;
		double ty = (uy.abs() > 1E-09) ? ((box.height / 2.0) / uy.abs()) : double.infinity;
		double t = math.min(tx, ty);
		return t.isFinite ? (cx + (t * ux), cy + (t * uy)) : (cx, cy);
	}

	static bool crosses(ShapePoint a, ShapePoint b, ShapeBounds box) {
		ShapeBounds inner = AttentionDrawing.grow(box, -1.0);
		if (inner.isEmpty) {
			return false;
		}
		double low = 0.0;
		double high = 1.0;
		bool clip(double p, double q) {
			if (p == 0.0) {
				return q >= 0.0;
			}
			double r = q / p;
			if (p < 0.0) {
				low = math.max(low, r);
			} else {
				high = math.min(high, r);
			}
			return low <= high;
		}
		double dx = b.x - a.x;
		double dy = b.y - a.y;
		return (((clip(-dx, a.x - inner.minX) && clip(dx, inner.maxX - a.x)) && clip(-dy, a.y - inner.minY)) && clip(dy, inner.maxY - a.y)) && (low < high);
	}

	static double whole(double margin) {
		return (margin < 0.01) ? 0.0 : margin.ceilToDouble();
	}

	static bool intersects(ShapeBounds a, ShapeBounds b) {
		return (((a.minX < b.maxX) && (b.minX < a.maxX)) && (a.minY < b.maxY)) && (b.minY < a.maxY);
	}

	static ShapeBounds rect(double x, double y, double width, double height) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + width, y + height);
	}

	static ShapeBounds grow(ShapeBounds box, double by) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(box.minX - by, box.minY - by, box.maxX + by, box.maxY + by);
	}

	static double centerX(ShapeBounds box) {
		return (box.minX + box.maxX) / 2.0;
	}

	static double centerY(ShapeBounds box) {
		return (box.minY + box.maxY) / 2.0;
	}

	static String name(AnimationScope scope, StateOverlay overlay) {
		int t5379_p;
		if ((((t5379_p = overlay.kind) == 7) || (t5379_p == 13)) && (overlay.text.length > 0)) {
			return overlay.text;
		}
		List<String?> labels = List<String?>.filled(overlay.members.length, null);
		for (int i = 0; i < labels.length; i++) {
			AnimationElement member = overlay.members[i];
			labels[i] = member.id;
			List<ScopeElement> t5380_l = scope.elements;
			int t5381_n = t5380_l.length;
			for (int t5382_i = 0; t5382_i < t5381_n; t5382_i++) {
				ScopeElement element = t5380_l[t5382_i];
				{
					if (element.element == member) {
						labels[i] = element.label;
						break;
					}
				}
			}
		}
		return StringJoin.joinStringStringArray((overlay.kind == 7) ? ", " : " \u2192 ", labels);
	}
}
