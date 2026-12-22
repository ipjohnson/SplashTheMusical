// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupStyle {
	int display = 0;
	bool row = false;
	bool directionSet = false;
	List<MockupLength?> gridColumns = <MockupLength?>[];
	int gridColumnSpan = 1;
	bool wrap = false;
	int justify = 0;
	int alignItems = 1;
	int alignSelf = 0;
	double rowGap = 0.0;
	double columnGap = 0.0;
	double grow = 0.0;
	double shrink = 1.0;
	MockupLength basis = MockupLength();
	MockupLength width = MockupLength();
	MockupLength height = MockupLength();
	MockupLength minWidth = MockupLength();
	MockupLength minHeight = MockupLength();
	MockupLength maxWidth = MockupLength();
	MockupLength maxHeight = MockupLength();
	int position = 0;
	final List<MockupLength?> offsets = <MockupLength?>[MockupLength(), MockupLength(), MockupLength(), MockupLength()];
	int? zIndex = null;
	final Float64List padding = Float64List(4);
	final Float64List margin = Float64List(4);
	final List<bool> marginAuto = List<bool>.filled(4, false);
	final Float64List borderWidth = Float64List.fromList([3.0, 3.0, 3.0, 3.0]);
	final Int32List borderStyle = Int32List(4);
	final List<MockupColor?> borderColor = <MockupColor?>[MockupColor.currentColor, MockupColor.currentColor, MockupColor.currentColor, MockupColor.currentColor];
	final List<MockupLength?> radii = <MockupLength?>[MockupLength.ofPwtUnitDouble(1, 0.0), MockupLength.ofPwtUnitDouble(1, 0.0), MockupLength.ofPwtUnitDouble(1, 0.0), MockupLength.ofPwtUnitDouble(1, 0.0)];
	bool overflowHidden = false;
	MockupColor background = MockupColor.transparent;
	double opacity = 1.0;
	bool hasShadow = false;
	double shadowX = 0.0;
	double shadowY = 0.0;
	double shadowSpread = 0.0;
	MockupColor shadowColor = MockupColor();
	MockupLength translateX = MockupLength.ofPwtUnitDouble(1, 0.0);
	MockupLength translateY = MockupLength.ofPwtUnitDouble(1, 0.0);
	bool ellipsis = false;
	bool fixedLayout = false;
	int verticalAlign = 1;
	bool visibilityHidden = false;
	MockupColor color = MockupColor.ofDoubleDoubleDoubleDoubleBool(0.0, 0.0, 0.0, 1.0, false);
	String fontFamily = "sans-serif";
	double fontSize = 16.0;
	double parentFontSize = 16.0;
	double rootFontSize = 16.0;
	int fontWeight = 400;
	bool italic = false;
	double lineHeight = 0.0;
	bool lineHeightIsFactor = false;
	int textAlign = 0;
	bool noWrap = false;
	bool keepsSpaces = false;
	bool uppercase = false;
	int decoration = 0;
	double letterSpacing = 0.0;
	int listStyle = 0;
	Map<String, String> variables = <String, String>{};

	bool get displayNone {
		return this.display == 6;
	}

	set displayNone(bool value) {
		this.display = value ? 6 : ((this.display == 6) ? 0 : this.display);
	}

	bool get inline {
		int t20055_p;
		return ((t20055_p = this.display) == 3) || (t20055_p == 4);
	}

	double borderUsed(int side) {
		return (this.borderStyle[side] == 0) ? 0.0 : this.borderWidth[side];
	}

	MockupColor resolve(MockupColor color) {
		return color.current ? this.color : color;
	}

	MockupStyle inherit() {
		MockupStyle t20056_new = MockupStyle();
		t20056_new.visibilityHidden = this.visibilityHidden;
		t20056_new.color = this.color;
		t20056_new.fontFamily = this.fontFamily;
		t20056_new.fontSize = this.fontSize;
		t20056_new.parentFontSize = this.fontSize;
		t20056_new.rootFontSize = this.rootFontSize;
		t20056_new.fontWeight = this.fontWeight;
		t20056_new.italic = this.italic;
		t20056_new.lineHeight = this.lineHeight;
		t20056_new.lineHeightIsFactor = this.lineHeightIsFactor;
		t20056_new.textAlign = this.textAlign;
		t20056_new.noWrap = this.noWrap;
		t20056_new.keepsSpaces = this.keepsSpaces;
		t20056_new.uppercase = this.uppercase;
		t20056_new.decoration = this.decoration;
		t20056_new.letterSpacing = this.letterSpacing;
		t20056_new.listStyle = this.listStyle;
		t20056_new.variables = this.variables;
		return t20056_new;
	}
}
