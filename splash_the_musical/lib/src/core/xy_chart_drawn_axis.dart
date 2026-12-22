// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class XyChartDrawnAxis {
	late final XyChartAxisTheme _theme;
	late final String _title;
	double _rotation = 0.0;
	XyChartBounds _rect = XyChartBounds();
	bool _showTitle = false;
	bool _showLabel = false;
	bool _showTick = false;
	bool _showAxisLine = false;
	double _titleTextHeight = 0.0;
	late final XyChartAxisSettings settings;
	late final XyChartTextMeasure measure;
	String position = "left";
	double outerPadding = 0.0;
	double rangeStart = 0.0;
	double rangeEnd = 10.0;

	XyChartDrawnAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, String title, XyChartTextMeasure measure) {
		this.settings = settings;
		this._theme = theme;
		this._title = title;
		this.measure = measure;
		double t17781_p;
		this._rotation = (((t17781_p = settings.labelRotation) >= (-90.0)) && (t17781_p <= 90.0)) ? ((settings.labelRotation * 3.141592653589793) / 180.0) : 0.0;
	}

	List<String> get tickTexts;

	double tickPosition(int index);

	double scaleCategory(String category);

	double scaleNumber(double? value);

	void recalculateScale();

	void setRange(double start, double end) {
		this.rangeStart = start;
		this.rangeEnd = end;
		String t17782_p;
		if (((t17782_p = this.position) == "left") || (t17782_p == "right")) {
			this._rect.Height = end - start;
		} else {
			this._rect.Width = end - start;
		}
		this.recalculateScale();
	}

	(double, double) getRange() {
		return (this.rangeStart + this.outerPadding, this.rangeEnd - this.outerPadding);
	}

	void setAxisPosition(String position) {
		this.position = position;
		this.setRange(this.rangeStart, this.rangeEnd);
	}

	double tickDistance() {
		(double, double) t17783_t = this.getRange();
		double start = t17783_t.$1;
		double end = t17783_t.$2;
		return (start - end).abs() / (this.tickTexts.length.toDouble());
	}

	(double, double) labelDimension() {
		return this.measure.max(this.tickTexts, this.settings.labelFontSize);
	}

	void recalculateOuterPaddingToDrawBar() {
		if ((0.7 * this.tickDistance()) > (this.outerPadding * 2.0)) {
			this.outerPadding = ((0.7 * this.tickDistance()) / 2.0).floorToDouble();
		}
		this.recalculateScale();
	}

	void calculateSpaceIfDrawnHorizontally(double width, double height) {
		double availableHeight = height;
		if (this.settings.showAxisLine && (availableHeight > this.settings.axisLineWidth)) {
			availableHeight -= this.settings.axisLineWidth;
			this._showAxisLine = true;
		}
		if (this.settings.showLabel) {
			(double, double) t17785_t = this.labelDimension();
			double spaceRequired_1 = t17785_t.$1;
			double spaceRequired_2 = t17785_t.$2;
			this.outerPadding = math.min(spaceRequired_1 / 2.0, 0.2 * width);
			double heightRequired = spaceRequired_2;
			if ((this.position == "bottom") && (this._rotation != 0.0)) {
				heightRequired = math.max(heightRequired, (JsMath.sin(this._rotation) * spaceRequired_1).abs() + (JsMath.cos(this._rotation) * spaceRequired_2).abs());
			}
			heightRequired += this.settings.labelPadding * 2.0;
			if (heightRequired <= availableHeight) {
				availableHeight -= heightRequired;
				this._showLabel = true;
			}
		}
		if (this.settings.showTick && (availableHeight >= this.settings.tickLength)) {
			this._showTick = true;
			availableHeight -= this.settings.tickLength;
		}
		if (this.settings.showTitle && (this._title.length > 0)) {
			(double, double) t17786_t = this.measure.max(<String>[this._title], this.settings.titleFontSize);
			double spaceRequired_1 = t17786_t.$1;
			double spaceRequired_2 = t17786_t.$2;
			double heightRequired = spaceRequired_2 + (this.settings.titlePadding * 2.0);
			this._titleTextHeight = spaceRequired_2;
			if (heightRequired <= availableHeight) {
				availableHeight -= heightRequired;
				this._showTitle = true;
			}
		}
		this._rect.Width = width;
		this._rect.Height = height - availableHeight;
	}

	void calculateSpaceIfDrawnVertical(double width, double height) {
		double availableWidth = width;
		if (this.settings.showAxisLine && (availableWidth > this.settings.axisLineWidth)) {
			availableWidth -= this.settings.axisLineWidth;
			this._showAxisLine = true;
		}
		if (this.settings.showLabel) {
			(double, double) t17787_t = this.labelDimension();
			double spaceRequired_1 = t17787_t.$1;
			double spaceRequired_2 = t17787_t.$2;
			this.outerPadding = math.min(spaceRequired_2 / 2.0, 0.2 * height);
			double widthRequired = spaceRequired_1 + (this.settings.labelPadding * 2.0);
			if (widthRequired <= availableWidth) {
				availableWidth -= widthRequired;
				this._showLabel = true;
			}
		}
		if (this.settings.showTick && (availableWidth >= this.settings.tickLength)) {
			this._showTick = true;
			availableWidth -= this.settings.tickLength;
		}
		if (this.settings.showTitle && (this._title.length > 0)) {
			(double, double) t17788_t = this.measure.max(<String>[this._title], this.settings.titleFontSize);
			double spaceRequired_1 = t17788_t.$1;
			double spaceRequired_2 = t17788_t.$2;
			double widthRequired = spaceRequired_2 + (this.settings.titlePadding * 2.0);
			this._titleTextHeight = spaceRequired_2;
			if (widthRequired <= availableWidth) {
				availableWidth -= widthRequired;
				this._showTitle = true;
			}
		}
		this._rect.Width = width - availableWidth;
		this._rect.Height = height;
	}

	(double, double) calculateSpace(double width, double height) {
		String t17789_p;
		if (((t17789_p = this.position) == "left") || (t17789_p == "right")) {
			this.calculateSpaceIfDrawnVertical(width, height);
		} else {
			this.calculateSpaceIfDrawnHorizontally(width, height);
		}
		this.recalculateScale();
		return (this._rect.Width, this._rect.Height);
	}

	void setBoundingBoxXY(double x, double y) {
		this._rect.X = x;
		this._rect.Y = y;
	}

	double offsetByRotation(bool height) {
		if (this._rotation == 0.0) {
			return 0.0;
		}
		(double, double) t17790_t = this.labelDimension();
		double dimension_1 = t17790_t.$1;
		double dimension_2 = t17790_t.$2;
		return (JsMath.sin(this._rotation) * (height ? dimension_2 : dimension_1)) / 2.0;
	}

	List<XyChartShape> drawables() {
		String t17791_s;
		return ((t17791_s = this.position) == "left") ? this.leftAxis() : ((t17791_s == "bottom") ? this.bottomAxis() : ((t17791_s == "top") ? this.topAxis() : (<XyChartShape>[])));
	}

	List<XyChartShape> leftAxis() {
		List<XyChartShape> shapes = <XyChartShape>[];
		XyChartAxisSettings s = this.settings;
		if (this._showAxisLine) {
			double x = (this._rect.X + this._rect.Width) - (s.axisLineWidth / 2.0);
			shapes.add(XyChartShape.ofPaths(<String>["left-axis", "axisl-line"], <XyChartPath>[XyChartDrawnAxis.line(x, this._rect.Y, x, this._rect.Y + this._rect.Height, " ", this._theme.axisLineColor, s.axisLineWidth)]));
		}
		if (this._showLabel) {
			double x = (((this._rect.X + this._rect.Width) - (this._showLabel ? s.labelPadding : 0.0)) - (this._showTick ? s.tickLength : 0.0)) - (this._showAxisLine ? s.axisLineWidth : 0.0);
			shapes.add(XyChartShape.ofTexts(<String>["left-axis", "label"], this.ticks<XyChartText>((String text, double position) => XyChartText(text, x, position, this._theme.labelColor, s.labelFontSize, 0.0, "middle", "right"))));
		}
		if (this._showTick) {
			double x = (this._rect.X + this._rect.Width) - (this._showAxisLine ? s.axisLineWidth : 0.0);
			shapes.add(XyChartShape.ofPaths(<String>["left-axis", "ticks"], this.ticks<XyChartPath>((String _, double position) => XyChartDrawnAxis.line(x, position, x - s.tickLength, position, "", this._theme.tickColor, s.tickWidth))));
		}
		if (this._showTitle) {
			shapes.add(XyChartShape.ofTexts(<String>["left-axis", "title"], <XyChartText>[XyChartText(this._title, this._rect.X + s.titlePadding, this._rect.Y + (this._rect.Height / 2.0), this._theme.titleColor, s.titleFontSize, 270.0, "top", "center")]));
		}
		return shapes;
	}

	List<XyChartShape> bottomAxis() {
		List<XyChartShape> shapes = <XyChartShape>[];
		XyChartAxisSettings s = this.settings;
		if (this._showAxisLine) {
			double y = this._rect.Y + (s.axisLineWidth / 2.0);
			shapes.add(XyChartShape.ofPaths(<String>["bottom-axis", "axis-line"], <XyChartPath>[XyChartDrawnAxis.line(this._rect.X, y, this._rect.X + this._rect.Width, y, "", this._theme.axisLineColor, s.axisLineWidth)]));
		}
		if (this._showLabel) {
			double dx = this.offsetByRotation(true);
			double y = (((this._rect.Y + s.labelPadding) + (this._showTick ? s.tickLength : 0.0)) + (this._showAxisLine ? s.axisLineWidth : 0.0)) + this.offsetByRotation(false).abs();
			double rotation = (this._rotation * 180.0) / 3.141592653589793;
			shapes.add(XyChartShape.ofTexts(<String>["bottom-axis", "label"], this.ticks<XyChartText>((String text, double position) => XyChartText(text, position + dx, y, this._theme.labelColor, s.labelFontSize, rotation, "top", "center"))));
		}
		if (this._showTick) {
			double y = this._rect.Y + (this._showAxisLine ? s.axisLineWidth : 0.0);
			shapes.add(XyChartShape.ofPaths(<String>["bottom-axis", "ticks"], this.ticks<XyChartPath>((String _, double position) => XyChartDrawnAxis.line(position, y, position, y + s.tickLength, "", this._theme.tickColor, s.tickWidth))));
		}
		if (this._showTitle) {
			shapes.add(XyChartShape.ofTexts(<String>["bottom-axis", "title"], <XyChartText>[XyChartText(this._title, this.rangeStart + ((this.rangeEnd - this.rangeStart) / 2.0), ((this._rect.Y + this._rect.Height) - s.titlePadding) - this._titleTextHeight, this._theme.titleColor, s.titleFontSize, 0.0, "top", "center")]));
		}
		return shapes;
	}

	List<XyChartShape> topAxis() {
		List<XyChartShape> shapes = <XyChartShape>[];
		XyChartAxisSettings s = this.settings;
		if (this._showAxisLine) {
			double y = (this._rect.Y + this._rect.Height) - (s.axisLineWidth / 2.0);
			shapes.add(XyChartShape.ofPaths(<String>["top-axis", "axis-line"], <XyChartPath>[XyChartDrawnAxis.line(this._rect.X, y, this._rect.X + this._rect.Width, y, "", this._theme.axisLineColor, s.axisLineWidth)]));
		}
		if (this._showLabel) {
			double y = (this._rect.Y + (this._showTitle ? (this._titleTextHeight + (s.titlePadding * 2.0)) : 0.0)) + s.labelPadding;
			shapes.add(XyChartShape.ofTexts(<String>["top-axis", "label"], this.ticks<XyChartText>((String text, double position) => XyChartText(text, position, y, this._theme.labelColor, s.labelFontSize, 0.0, "top", "center"))));
		}
		if (this._showTick) {
			double y = this._rect.Y;
			double line = this._showAxisLine ? s.axisLineWidth : 0.0;
			shapes.add(XyChartShape.ofPaths(<String>["top-axis", "ticks"], this.ticks<XyChartPath>((String _, double position) => XyChartDrawnAxis.line(position, (y + this._rect.Height) - line, position, ((y + this._rect.Height) - s.tickLength) - line, "", this._theme.tickColor, s.tickWidth))));
		}
		if (this._showTitle) {
			shapes.add(XyChartShape.ofTexts(<String>["top-axis", "title"], <XyChartText>[XyChartText(this._title, this._rect.X + (this._rect.Width / 2.0), this._rect.Y + s.titlePadding, this._theme.titleColor, s.titleFontSize, 0.0, "top", "center")]));
		}
		return shapes;
	}

	List<T> ticks<T>(T Function(String, double) element) {
		List<String> texts = this.tickTexts;
		List<T> list = <T>[];
		for (int i = 0; i < texts.length; i++) {
			list.add(element(texts[i], this.tickPosition(i)));
		}
		return list;
	}

	static XyChartPath line(double x1, double y1, double x2, double y2, String end, String? stroke, double strokeWidth) {
		return XyChartPath("M ${JsNumber.toString_(x1)},${JsNumber.toString_(y1)} L ${JsNumber.toString_(x2)},${JsNumber.toString_(y2)}${end}", null, stroke, strokeWidth, <PathPoint>[PathPoint.ofDoubleDouble(x1, y1), PathPoint.ofDoubleDouble(x2, y2)]);
	}
}
