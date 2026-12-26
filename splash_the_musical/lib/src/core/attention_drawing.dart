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
		(double, double, double, double) t5296_t = states.hasElementOverlays ? StateDrawing.margin : (0.0, 0.0, 0.0, 0.0);
		double top = t5296_t.$1;
		double right = t5296_t.$2;
		double bottom = t5296_t.$3;
		double left = t5296_t.$4;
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
		List<ScopeElement> t5297_l = scope.elements;
		int t5298_n = t5297_l.length;
		for (int t5299_i = 0; t5299_i < t5298_n; t5299_i++) {
			ScopeElement element = t5297_l[t5299_i];
			{
				int t5300_p;
				AttentionPlace? t5301_p = null;
				if ((((t5300_p = element.element.kind) == 0) || (t5300_p == 3)) && ((t5301_p = placeFn(element.element)) != null)) {
					obstacles.add((element.element, t5301_p!.anchor));
					ShapeBounds? t5302_p;
					if ((t5302_p = t5301_p!.foot) != null) {
						obstacles.add((element.element, t5302_p!));
					}
				}
			}
		}
		ShapeBounds extent = ShapeBounds.ofDoubleDoubleDoubleDouble(diagram.x, diagram.y, diagram.x + diagram.width, diagram.y + diagram.height);
		TimeSpan duration = states.lowered.duration;
		List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> callouts = <(ShapeBounds, List<(TimeSpan, TimeSpan)>)>[];
		List<StateOverlay> t5303_l = states.overlays;
		int t5304_n = t5303_l.length;
		for (int t5305_i = 0; t5305_i < t5304_n; t5305_i++) {
			StateOverlay overlay = t5303_l[t5305_i];
			{
				int t5306_s;
				AttentionPlace? t5307_p;
				AttentionPlace? t5309_p;
				AttentionPlace? t5310_p;
				AttentionDrawingIPlaced? placed = (((t5306_s = overlay.kind) == 6) && ((t5307_p = placeFn(overlay.owner)) != null)) ? this.placeCallout(overlay, t5307_p!, clear, obstacles, callouts, AttentionDrawing.shown(overlay, duration), measurer) : ((t5306_s == 7) ? this.placeGroup(overlay, (AnimationElement t5308_v) => placeFn(t5308_v), measurer) : (((t5306_s == 8) && (((t5309_p = placeFn(overlay.members[0])) != null) && ((t5310_p = placeFn(overlay.members[1])) != null))) ? this.placeBecause(overlay, t5309_p!, t5310_p!, clear, obstacles, measurer) : (((t5306_s == 13) && scope.notesBelow) ? this.placeNoteBelow(overlay, (AnimationElement t5311_v) => placeFn(t5311_v), clear, callouts, AttentionDrawing.shown(overlay, duration), measurer) : ((t5306_s == 13) ? this.placeNote(overlay, (AnimationElement t5312_v) => placeFn(t5312_v), clear, callouts, AttentionDrawing.shown(overlay, duration), measurer) : null))));
				if (placed != null) {
					this._placed[overlay.id] = placed!;
					extent = extent.union(placed!.bounds());
				}
			}
		}
		this.margin = (math.max(top, AttentionDrawing.whole(diagram.y - extent.minY)), math.max(right, AttentionDrawing.whole(extent.maxX - (diagram.x + diagram.width))), math.max(bottom, AttentionDrawing.whole(extent.maxY - (diagram.y + diagram.height))), math.max(left, AttentionDrawing.whole(diagram.x - extent.minX)));
		(double, double, double, double) t5313_t = this.margin;
		double marginTop = t5313_t.$1;
		double marginRight = t5313_t.$2;
		double marginBottom = t5313_t.$3;
		double marginLeft = t5313_t.$4;
		SvgViewBox root = SvgViewBox.ofDoubleDoubleDoubleDouble(diagram.x - marginLeft, diagram.y - marginTop, (diagram.width + marginLeft) + marginRight, (diagram.height + marginTop) + marginBottom);
		this.view = AttentionDrawing.viewKeys(states.focus, root, (AnimationElement t5314_v) => placeFn(t5314_v), this.beside, duration);
	}

	ShapeBounds beside(TimeSpan from, TimeSpan to) {
		ShapeBounds box = ShapeBounds.none;
		List<StateOverlay> t5315_l = this._states.overlays;
		int t5316_n = t5315_l.length;
		for (int t5317_i = 0; t5317_i < t5316_n; t5317_i++) {
			StateOverlay overlay = t5315_l[t5317_i];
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
		List<StateOverlay> t5318_l = states.overlays;
		int t5319_n = t5318_l.length;
		for (int t5320_i = 0; t5320_i < t5319_n; t5320_i++) {
			StateOverlay overlay = t5318_l[t5320_i];
			{
				if (!overlay.onElement) {
					return true;
				}
			}
		}
		return false;
	}

	void write(SvgWriter svg) {
		List<StateOverlay> t5321_l = this._states.overlays;
		int t5322_n = t5321_l.length;
		for (int t5323_i = 0; t5323_i < t5322_n; t5323_i++) {
			StateOverlay overlay = t5321_l[t5323_i];
			{
				List<AttentionDrawingIPlaced?> placed = List<AttentionDrawingIPlaced?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, AttentionDrawingIPlaced>(this._placed, overlay.id, placed, null))) || (!(this._all || overlay.shownAtEnd))) {
					continue;
				}
				svg.beginLayer(overlay.id);
				String? classes = (this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0);
				AnimationStylesheet.startGroup(svg, classes);
				svg.startElementSvgName(SvgName.G);
				int t5324_s;
				svg.writeAttributeSvgNameString(SvgName.Class, ((t5324_s = overlay.kind) == 6) ? "stm-attention stm-attention-callout" : ((t5324_s == 7) ? "stm-attention stm-attention-group" : ((t5324_s == 13) ? "stm-attention stm-attention-note" : "stm-attention stm-attention-because")));
				RolePaint paint = this._roles.ofNullableAnimationRole(overlay.role);
				String line = (overlay.role == null) ? this._roles.border : paint.color;
				AttentionDrawingPlacedCallout? callout = null;
				AttentionDrawingPlacedGroup? group = null;
				AttentionDrawingPlacedBecause? because = null;
				AttentionDrawingPlacedNote? note = null;
				AttentionDrawingPlacedNoteBelow? note_2 = null;
				AttentionDrawingIPlaced t5325_s = placed[0]!;
				if ((callout = t5325_s is AttentionDrawingPlacedCallout ? t5325_s as AttentionDrawingPlacedCallout : null) != null) {
					this.writeCallout(svg, callout!, paint, line);
				} else if ((group = t5325_s is AttentionDrawingPlacedGroup ? t5325_s as AttentionDrawingPlacedGroup : null) != null) {
					this.writeGroup(svg, group!, paint, line);
				} else if ((because = t5325_s is AttentionDrawingPlacedBecause ? t5325_s as AttentionDrawingPlacedBecause : null) != null) {
					this.writeBecause(svg, because!, paint, line);
				} else if ((note = t5325_s is AttentionDrawingPlacedNote ? t5325_s as AttentionDrawingPlacedNote : null) != null) {
					this.writeNote(svg, note!, paint, line);
				} else if ((note_2 = t5325_s is AttentionDrawingPlacedNoteBelow ? t5325_s as AttentionDrawingPlacedNoteBelow : null) != null) {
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
		Int32List t5326_a = Int32List.fromList([0, 1, 2, 3]);
		int t5327_o = 0;
		int t5328_n = t5326_a.length;
		for (int t5329_i = 0; t5329_i < t5328_n; t5329_i++) {
			int side = t5326_a[t5327_o + t5329_i];
			{
				ShapeBounds box = (side == 0) ? AttentionDrawing.rect(clear.maxX + 20.0, AttentionDrawing.centerY(anchor) - (height / 2.0), width, height) : ((side == 1) ? AttentionDrawing.rect((clear.minX - 20.0) - width, AttentionDrawing.centerY(anchor) - (height / 2.0), width, height) : ((side == 2) ? AttentionDrawing.rect(AttentionDrawing.centerX(anchor) - (width / 2.0), (clear.minY - 20.0) - height, width, height) : AttentionDrawing.rect(AttentionDrawing.centerX(anchor) - (width / 2.0), clear.maxY + 20.0, width, height)));
				box = AttentionDrawing.stack_(box, side, shown, callouts);
				(ShapePoint, ShapePoint) t5330_t = (side == 0) ? (ShapePoint.ofDoubleDouble(anchor.maxX, AttentionDrawing.centerY(anchor)), ShapePoint.ofDoubleDouble(box.minX, AttentionDrawing.centerY(box))) : ((side == 1) ? (ShapePoint.ofDoubleDouble(anchor.minX, AttentionDrawing.centerY(anchor)), ShapePoint.ofDoubleDouble(box.maxX, AttentionDrawing.centerY(box))) : ((side == 2) ? (ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(anchor), anchor.minY), ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(box), box.maxY)) : (ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(anchor), anchor.maxY), ShapePoint.ofDoubleDouble(AttentionDrawing.centerX(box), box.minY))));
				ShapePoint start = t5330_t.$1;
				ShapePoint end = t5330_t.$2;
				int crossings = 0;
				List<(AnimationElement, ShapeBounds)> t5331_l = obstacles;
				int t5332_n = t5331_l.length;
				for (int t5333_i = 0; t5333_i < t5332_n; t5333_i++) {
					(AnimationElement, ShapeBounds) t5334_e = t5331_l[t5333_i];
					AnimationElement element = t5334_e.$1;
					ShapeBounds obstacle = t5334_e.$2;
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
		(ShapeBounds, ShapePoint, ShapePoint, int) t5335_t = best!;
		ShapeBounds chosen = t5335_t.$1;
		ShapePoint from = t5335_t.$2;
		ShapePoint to = t5335_t.$3;
		callouts.add((chosen, shown));
		ShapeBounds extent = chosen.add(from.x, from.y).add(to.x, to.y);
		return AttentionDrawingPlacedCallout(AttentionDrawing.grow(extent, 2.0), chosen, lines, from, to);
	}

	static ShapeBounds stack_(ShapeBounds box, int side, List<(TimeSpan, TimeSpan)> shown, List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> callouts) {
		for (int pass = 0; pass <= callouts.length; pass++) {
			bool moved = false;
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5336_l = callouts;
			int t5337_n = t5336_l.length;
			for (int t5338_i = 0; t5338_i < t5337_n; t5338_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5339_e = t5336_l[t5338_i];
				ShapeBounds other = t5339_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5339_e.$2;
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
		List<AnimationElement> t5340_l = overlay.members;
		int t5341_n = t5340_l.length;
		for (int t5342_i = 0; t5342_i < t5341_n; t5342_i++) {
			AnimationElement member = t5340_l[t5342_i];
			{
				AttentionPlace? t5343_p;
				if ((t5343_p = places(member)) != null) {
					box = box.union(t5343_p!.box);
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
		List<AnimationElement> t5344_l = overlay.members;
		int t5345_n = t5344_l.length;
		for (int t5346_i = 0; t5346_i < t5345_n; t5346_i++) {
			AnimationElement member = t5344_l[t5346_i];
			{
				AttentionPlace? t5347_p;
				if ((t5347_p = places(member)) != null) {
					span = span.union(t5347_p!.box);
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
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5348_l = beside;
			int t5349_n = t5348_l.length;
			for (int t5350_i = 0; t5350_i < t5349_n; t5350_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5351_e = t5348_l[t5350_i];
				ShapeBounds other = t5351_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5351_e.$2;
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
		List<AnimationElement> t5352_l = overlay.members;
		int t5353_n = t5352_l.length;
		for (int t5354_i = 0; t5354_i < t5353_n; t5354_i++) {
			AnimationElement member = t5352_l[t5354_i];
			{
				AttentionPlace? t5355_p;
				if ((t5355_p = places(member)) != null) {
					span = span.union(t5355_p!.box);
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
			List<(ShapeBounds, List<(TimeSpan, TimeSpan)>)> t5356_l = beside;
			int t5357_n = t5356_l.length;
			for (int t5358_i = 0; t5358_i < t5357_n; t5358_i++) {
				(ShapeBounds, List<(TimeSpan, TimeSpan)>) t5359_e = t5356_l[t5358_i];
				ShapeBounds other = t5359_e.$1;
				List<(TimeSpan, TimeSpan)> times = t5359_e.$2;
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
		(double, double) t5360_t = AttentionDrawing.exit(a, ax, ay, ux, uy);
		double from_1 = t5360_t.$1;
		double from_2 = t5360_t.$2;
		(double, double) t5361_t = AttentionDrawing.exit(b, bx, by, -ux, -uy);
		double to_1 = t5361_t.$1;
		double to_2 = t5361_t.$2;
		double chord = math.sqrt(((to_1 - from_1) * (to_1 - from_1)) + ((to_2 - from_2) * (to_2 - from_2)));
		double least = math.max(24.0, 0.3 * chord);
		double mx = (from_1 + to_1) / 2.0;
		double my = (from_2 + to_2) / 2.0;
		double labelWidth = (overlay.text.length > 0) ? (this.textWidth(overlay.text, measurer) + 14.0) : 0.0;
		double outward = ((((mx - AttentionDrawing.centerX(diagram)) * nx) + ((my - AttentionDrawing.centerY(diagram)) * ny)) >= 0.0) ? 1.0 : (-1.0);
		AttentionDrawingPlacedBecause? best = null;
		int fewest = 2147483647;
		List<(double, double)> bends = <(double, double)>[];
		Float64List t5362_a = Float64List.fromList([1.0, 1.8, 2.6]);
		int t5363_o = 0;
		int t5364_n = t5362_a.length;
		for (int t5365_i = 0; t5365_i < t5364_n; t5365_i++) {
			double f = t5362_a[t5363_o + t5365_i];
			{
				bends.add((outward, least * f));
				bends.add((-outward, least * f));
			}
		}
		List<(double, double)> t5366_l = bends;
		int t5367_n = t5366_l.length;
		for (int t5368_i = 0; t5368_i < t5367_n; t5368_i++) {
			(double, double) t5369_e = t5366_l[t5368_i];
			double sign = t5369_e.$1;
			double bend = t5369_e.$2;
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
				List<(AnimationElement, ShapeBounds)> t5370_l = obstacles;
				int t5371_n = t5370_l.length;
				for (int t5372_i = 0; t5372_i < t5371_n; t5372_i++) {
					(AnimationElement, ShapeBounds) t5373_e = t5370_l[t5372_i];
					AnimationElement element = t5373_e.$1;
					ShapeBounds box = t5373_e.$2;
					{
						if ((element == overlay.members[0]) || (element == overlay.members[1])) {
							continue;
						}
						ShapeBounds? t5374_p;
						if (((t5374_p = label) != null) && AttentionDrawing.intersects(t5374_p!, box)) {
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
					(double, double) t5375_t = (tangent > 0.0) ? (tx / tangent, ty / tangent) : (ux, uy);
					tx = t5375_t.$1;
					ty = t5375_t.$2;
					double baseX = to_1 - (9.0 * tx);
					double baseY = to_2 - (9.0 * ty);
					ShapePoint wing1 = ShapePoint.ofDoubleDouble(baseX - (4.5 * ty), baseY + (4.5 * tx));
					ShapePoint wing2 = ShapePoint.ofDoubleDouble(baseX + (4.5 * ty), baseY - (4.5 * tx));
					ShapeBounds extent = ShapeBounds.of(<ShapePoint>[ShapePoint.ofDoubleDouble(from_1, from_2), ShapePoint.ofDoubleDouble(control_1, control_2), ShapePoint.ofDoubleDouble(to_1, to_2), wing1, wing2]);
					ShapeBounds? t5376_p;
					if ((t5376_p = label) != null) {
						extent = extent.union(t5376_p!);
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
		SvgValueHandler t5377_h = SvgValueHandler.ofIntIntSvgWriter(4, 4, svg);
		t5377_h.appendLiteral("M");
		t5377_h.appendFormattedDouble(callout.start.x);
		t5377_h.appendLiteral(",");
		t5377_h.appendFormattedDouble(callout.start.y);
		t5377_h.appendLiteral("L");
		t5377_h.appendFormattedDouble(callout.end.x);
		t5377_h.appendLiteral(",");
		t5377_h.appendFormattedDouble(callout.end.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5377_h);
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
		ShapeBounds? t5378_p;
		if ((t5378_p = group.label) != null) {
			this.writePill(svg, t5378_p!, group.text, paint, line);
		}
	}

	void writeBecause(SvgWriter svg, AttentionDrawingPlacedBecause because, RolePaint paint, String line) {
		ShapePoint from = because.from;
		ShapePoint control = because.control;
		ShapePoint to = because.to;
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5379_h = SvgValueHandler.ofIntIntSvgWriter(6, 6, svg);
		t5379_h.appendLiteral("M");
		t5379_h.appendFormattedDouble(from.x);
		t5379_h.appendLiteral(",");
		t5379_h.appendFormattedDouble(from.y);
		t5379_h.appendLiteral("Q");
		t5379_h.appendFormattedDouble(control.x);
		t5379_h.appendLiteral(",");
		t5379_h.appendFormattedDouble(control.y);
		t5379_h.appendLiteral(" ");
		t5379_h.appendFormattedDouble(to.x);
		t5379_h.appendLiteral(",");
		t5379_h.appendFormattedDouble(to.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5379_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke-dasharray", "6 4");
		svg.endElement();
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5380_h = SvgValueHandler.ofIntIntSvgWriter(7, 6, svg);
		t5380_h.appendLiteral("M");
		t5380_h.appendFormattedDouble(to.x);
		t5380_h.appendLiteral(",");
		t5380_h.appendFormattedDouble(to.y);
		t5380_h.appendLiteral("L");
		t5380_h.appendFormattedDouble(because.wing1.x);
		t5380_h.appendLiteral(",");
		t5380_h.appendFormattedDouble(because.wing1.y);
		t5380_h.appendLiteral("L");
		t5380_h.appendFormattedDouble(because.wing2.x);
		t5380_h.appendLiteral(",");
		t5380_h.appendFormattedDouble(because.wing2.y);
		t5380_h.appendLiteral("Z");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5380_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, line);
		svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
		svg.endElement();
		ShapeBounds? t5381_p;
		if ((t5381_p = because.label) != null) {
			this.writePill(svg, t5381_p!, because.text, paint, line);
		}
	}

	void writeNoteBelow(SvgWriter svg, AttentionDrawingPlacedNoteBelow note, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5382_h = SvgValueHandler.ofIntIntSvgWriter(5, 5, svg);
		t5382_h.appendLiteral("M");
		t5382_h.appendFormattedDouble(note.left);
		t5382_h.appendLiteral(",");
		t5382_h.appendFormattedDouble(note.y);
		t5382_h.appendLiteral("V");
		t5382_h.appendFormattedDouble(note.y + 6.0);
		t5382_h.appendLiteral("H");
		t5382_h.appendFormattedDouble(note.right);
		t5382_h.appendLiteral("V");
		t5382_h.appendFormattedDouble(note.y);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5382_h);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, line);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		this.writePill(svg, note.label, note.text, paint, line);
	}

	void writeNote(SvgWriter svg, AttentionDrawingPlacedNote note, RolePaint paint, String line) {
		svg.startElementSvgName(SvgName.Path);
		SvgValueHandler t5383_h = SvgValueHandler.ofIntIntSvgWriter(5, 5, svg);
		t5383_h.appendLiteral("M");
		t5383_h.appendFormattedDouble(note.x);
		t5383_h.appendLiteral(",");
		t5383_h.appendFormattedDouble(note.top);
		t5383_h.appendLiteral("H");
		t5383_h.appendFormattedDouble(note.x + 6.0);
		t5383_h.appendLiteral("V");
		t5383_h.appendFormattedDouble(note.bottom);
		t5383_h.appendLiteral("H");
		t5383_h.appendFormattedDouble(note.x);
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.D, t5383_h);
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
		List<String?> t5384_a = StringSplit.splitStringCharBoolBool(text, 32, true, false);
		int t5385_o = 0;
		int t5386_n = t5384_a.length;
		for (int t5387_i = 0; t5387_i < t5386_n; t5387_i++) {
			String word = t5384_a[t5385_o + t5387_i]!;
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
		List<FocusChange> t5388_l = focus;
		int t5389_n = t5388_l.length;
		for (int t5390_i = 0; t5390_i < t5389_n; t5390_i++) {
			FocusChange change = t5388_l[t5390_i];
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
			(double, double, double) t5391_t = focus[i].close ? AttentionDrawing.fit(focus[i].lit, beside(focus[i].at, until), root, places) : (0.0, 0.0, 1.0);
			double x = t5391_t.$1;
			double y = t5391_t.$2;
			double scale = t5391_t.$3;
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
				ViewKey t5392_new = last.copy();
				t5392_new.at = at;
				t5392_new.ease = AnimationEase.linear;
				keys.add(t5392_new);
			}
			keys.add(ViewKey.ofTimeSpanDoubleDoubleDoubleAnimationEase(end, x, y, scale, AnimationEase.easeInOut));
		}
		return keys.any((ViewKey k) => !k.atRest) ? keys : (<ViewKey>[]);
	}

	static (double, double, double) fit(List<AnimationElement> lit, ShapeBounds beside, SvgViewBox root, AttentionPlace? Function(AnimationElement) places) {
		ShapeBounds box = beside;
		List<AnimationElement> t5393_l = lit;
		int t5394_n = t5393_l.length;
		for (int t5395_i = 0; t5395_i < t5394_n; t5395_i++) {
			AnimationElement element = t5393_l[t5395_i];
			{
				AttentionPlace? t5396_p;
				if ((t5396_p = places(element)) != null) {
					box = box.union(t5396_p!.box);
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
		List<(TimeSpan, bool)> t5397_l = overlay.changes;
		int t5398_n = t5397_l.length;
		for (int t5399_i = 0; t5399_i < t5398_n; t5399_i++) {
			(TimeSpan, bool) t5400_e = t5397_l[t5399_i];
			TimeSpan at = t5400_e.$1;
			bool shown = t5400_e.$2;
			{
				if (shown) {
					from = at;
				} else {
					TimeSpan? t5401_p;
					if ((t5401_p = from) != null) {
						spans.add((t5401_p!, at));
						from = null;
					}
				}
			}
		}
		TimeSpan? t5402_p;
		if ((t5402_p = from) != null) {
			spans.add((t5402_p!, TimeSpan.maxValue));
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
		int t5404_p;
		if ((((t5404_p = overlay.kind) == 7) || (t5404_p == 13)) && (overlay.text.length > 0)) {
			return overlay.text;
		}
		List<String?> labels = List<String?>.filled(overlay.members.length, null);
		for (int i = 0; i < labels.length; i++) {
			AnimationElement member = overlay.members[i];
			labels[i] = member.id;
			List<ScopeElement> t5405_l = scope.elements;
			int t5406_n = t5405_l.length;
			for (int t5407_i = 0; t5407_i < t5406_n; t5407_i++) {
				ScopeElement element = t5405_l[t5407_i];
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
