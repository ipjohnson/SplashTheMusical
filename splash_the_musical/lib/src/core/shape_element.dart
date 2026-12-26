// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeElement {
	int kind = 0;
	String? class_ = null;
	bool rough = false;
	ShapeRough? roughCall = null;
	int roughOrder = 0;
	RoughDrawable? drawable = null;
	RoughPaint? roughjs = null;
	bool unpainted = false;
	ShapePoint? translate = null;
	String? pathData = null;
	List<ShapePoint>? points = null;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	double rx = 0.0;
	double ry = 0.0;
	String? text = null;
	List<ShapeElement>? children = null;
	List<(String, String)>? attributes = null;

	ShapeElement();

	ShapeElement._copy(ShapeElement other) {
		this.kind = other.kind;
		this.class_ = other.class_;
		this.rough = other.rough;
		this.roughCall = other.roughCall;
		this.roughOrder = other.roughOrder;
		this.drawable = other.drawable;
		this.roughjs = other.roughjs;
		this.unpainted = other.unpainted;
		this.translate = other.translate;
		this.pathData = other.pathData;
		this.points = other.points;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.rx = other.rx;
		this.ry = other.ry;
		this.text = other.text;
		this.children = other.children;
		this.attributes = other.attributes;
	}

	ShapeElement copy() {
		return ShapeElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ShapeElement && this.kind == other.kind && this.class_ == other.class_ && this.rough == other.rough && this.roughCall == other.roughCall && this.roughOrder == other.roughOrder && this.drawable == other.drawable && this.roughjs == other.roughjs && this.unpainted == other.unpainted && this.translate == other.translate && this.pathData == other.pathData && this.points == other.points && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.rx == other.rx || (this.rx.isNaN && other.rx.isNaN)) && (this.ry == other.ry || (this.ry.isNaN && other.ry.isNaN)) && this.text == other.text && this.children == other.children && this.attributes == other.attributes;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.class_, this.rough, this.roughCall, this.roughOrder, this.drawable, this.roughjs, this.unpainted, this.translate, this.pathData, this.points, this.x, this.y, this.width, this.height, this.rx, this.ry, this.text, this.children, this.attributes);

	ShapeBounds bounds() {
		RoughDrawable? drawable = null;
		if ((drawable = this.drawable) != null) {
			return PathBounds.measureRoughDrawable(drawable!);
		}
		int t22199_s = this.kind;
		if (t22199_s == 0) {
			return ShapeBounds.ofDoubleDoubleDoubleDouble(this.x, this.y, this.x + this.width, this.y + this.height);
		} else if (t22199_s == 1) {
			return ShapeBounds.of(this.points!);
		} else if (t22199_s == 2) {
			return PathBounds.measureString(this.pathData!);
		} else if ((t22199_s == 3) && this.rough) {
			return PathBounds.measureRoughDrawable(RoughGenerator.circle(this.x, this.y, this.rx * 2.0, ShapeElement.classicRoughOptions()));
		} else if (t22199_s == 3) {
			return ShapeBounds.ofDoubleDoubleDoubleDouble(this.x - this.rx, this.y - this.rx, this.x + this.rx, this.y + this.rx);
		} else if (t22199_s == 4) {
			return ShapeBounds.ofDoubleDoubleDoubleDouble(this.x - this.rx, this.y - this.ry, this.x + this.rx, this.y + this.ry);
		} else if (t22199_s == 5) {
			return ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(this.x, this.width), math.min(this.y, this.height), math.max(this.x, this.width), math.max(this.y, this.height));
		} else if (t22199_s == 7) {
			ShapeBounds bounds = ShapeBounds.none;
			List<ShapeElement> t22200_l = this.children!;
			int t22201_n = t22200_l.length;
			for (int t22202_i = 0; t22202_i < t22201_n; t22202_i++) {
				ShapeElement child = t22200_l[t22202_i];
				{
					bounds = bounds.union(child.bounds().offset(child.translate));
				}
			}
			return bounds;
		} else {
			return ShapeBounds.none;
		}
	}

	static RoughOptions classicRoughOptions() {
		RoughOptions t22203_new = RoughOptions();
		t22203_new.roughness = 0.0;
		t22203_new.fill = "#fff";
		t22203_new.fillStyle = "solid";
		t22203_new.seed = 0;
		t22203_new.unseeded = () => 0.0;
		return t22203_new;
	}
}
