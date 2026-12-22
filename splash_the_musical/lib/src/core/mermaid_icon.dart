// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidIcon {
	static final MermaidIcon unknown = MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool("<g><rect width=\"80\" height=\"80\" style=\"fill: #087ebf; stroke-width: 0px;\"/><text transform=\"translate(21.16 64.67)\" style=\"fill: #fff; font-family: ArialMT, Arial; font-size: 67.75px;\"><tspan x=\"0\" y=\"0\">?</tspan></text></g>", 80.0, 80.0, 0.0, 0.0, 0, false, false);
	late final String body;
	late final List<SvgViolation> removed;
	double width = 0.0;
	double height = 0.0;
	double left = 0.0;
	double top = 0.0;
	int rotate = 0;
	bool horizontalFlip = false;
	bool verticalFlip = false;
	late final List<IconElement> content;

	MermaidIcon.ofStringDoubleDoubleDoubleDoubleIntBoolBool(String body, double width, double height, double left, double top, int rotate, bool horizontalFlip, bool verticalFlip) {
		if (body == null) {
			throw ArgumentError("ArgumentNullException: body");
		}
		if ((!width.isFinite) || (width <= 0.0)) {
			throw ArgumentError("ArgumentOutOfRangeException: width");
		}
		if ((!height.isFinite) || (height <= 0.0)) {
			throw ArgumentError("ArgumentOutOfRangeException: height");
		}
		if ((!left.isFinite) || (!top.isFinite)) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		(List<IconElement>, String, List<SvgViolation>) t18816_t = IconContent.sanitize(body);
		this.content = t18816_t.$1;
		this.body = t18816_t.$2;
		this.removed = t18816_t.$3;
		this.width = width;
		this.height = height;
		this.left = left;
		this.top = top;
		this.rotate = ((rotate.remainder(4)) + 4).remainder(4);
		this.horizontalFlip = horizontalFlip;
		this.verticalFlip = verticalFlip;
	}

	MermaidIcon.ofMermaidIconDoubleDoubleDoubleDoubleIntBoolBool(MermaidIcon content, double width, double height, double left, double top, int rotate, bool horizontalFlip, bool verticalFlip) {
		List<IconElement> t18817_d = content.content;
		String t18818_d = content.body;
		List<SvgViolation> t18819_d = content.removed;
		this.content = t18817_d;
		this.body = t18818_d;
		this.removed = t18819_d;
		this.width = width;
		this.height = height;
		this.left = left;
		this.top = top;
		this.rotate = ((rotate.remainder(4)) + 4).remainder(4);
		this.horizontalFlip = horizontalFlip;
		this.verticalFlip = verticalFlip;
	}

	(double, double, double, double, String?) drawing() {
		double left = this.left;
		double top = this.top;
		double width = this.width;
		double height = this.height;
		List<String> transforms = <String>[];
		int rotation = this.rotate;
		if (this.horizontalFlip) {
			if (this.verticalFlip) {
				rotation += 2;
			} else {
				transforms.add("translate(${MermaidIcon.n(width + left)} ${MermaidIcon.n(0.0 - top)})");
				transforms.add("scale(-1 1)");
				top = left = 0.0;
			}
		} else if (this.verticalFlip) {
			transforms.add("translate(${MermaidIcon.n(0.0 - left)} ${MermaidIcon.n(height + top)})");
			transforms.add("scale(1 -1)");
			top = left = 0.0;
		}
		rotation = rotation.remainder(4);
		if (rotation == 1) {
			double quarter = (height / 2.0) + top;
			transforms.insert(0, "rotate(90 ${MermaidIcon.n(quarter)} ${MermaidIcon.n(quarter)})");
		} else if (rotation == 2) {
			transforms.insert(0, "rotate(180 ${MermaidIcon.n((width / 2.0) + left)} ${MermaidIcon.n((height / 2.0) + top)})");
		} else if (rotation == 3) {
			double threeQuarters = (width / 2.0) + left;
			transforms.insert(0, "rotate(-90 ${MermaidIcon.n(threeQuarters)} ${MermaidIcon.n(threeQuarters)})");
		}
		if ((rotation.remainder(2)) == 1) {
			double t18820_d = top;
			double t18821_d = left;
			left = t18820_d;
			top = t18821_d;
			double t18822_d = height;
			double t18823_d = width;
			width = t18822_d;
			height = t18823_d;
		}
		return (left, top, width, height, (transforms.length == 0) ? null : StringJoin.joinCharIEnumerable(32, transforms));
	}

	MermaidIcon withAlias(double? width, double? height, double? left, double? top, int rotate, bool horizontalFlip, bool verticalFlip) {
		return MermaidIcon.ofMermaidIconDoubleDoubleDoubleDoubleIntBoolBool(this, width ?? this.width, height ?? this.height, left ?? this.left, top ?? this.top, this.rotate + rotate, this.horizontalFlip != horizontalFlip, this.verticalFlip != verticalFlip);
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
