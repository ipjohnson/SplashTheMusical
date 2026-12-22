// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PwtBox {
	List<PwtBox?> children = <PwtBox?>[];
	int content = -1;
	bool hidden = false;
	bool row = false;
	bool wrap = false;
	bool table = false;
	bool rowGroup = false;
	bool caption = false;
	bool legend = false;
	double topSpace = 0.0;
	bool fixedLayout = false;
	int columnSpan = 1;
	int verticalAlign = 1;
	bool grid = false;
	Int32List gridColumnUnits = Int32List.fromList([]);
	Float64List gridColumnValues = Float64List.fromList([]);
	int gridColumnSpan = 1;
	bool inline = false;
	bool inlineLines = false;
	bool anonymous = false;
	bool clips = false;
	int justify = 0;
	int alignItems = 1;
	int alignSelf = 0;
	double rowGap = 0.0;
	double columnGap = 0.0;
	double grow = 0.0;
	double shrink = 1.0;
	int basisUnit = 0;
	double basisValue = 0.0;
	int widthUnit = 0;
	double widthValue = 0.0;
	int heightUnit = 0;
	double heightValue = 0.0;
	int minWidthUnit = 0;
	double minWidthValue = 0.0;
	int minHeightUnit = 0;
	double minHeightValue = 0.0;
	int maxWidthUnit = 0;
	double maxWidthValue = 0.0;
	int maxHeightUnit = 0;
	double maxHeightValue = 0.0;
	double paddingTop = 0.0;
	double paddingRight = 0.0;
	double paddingBottom = 0.0;
	double paddingLeft = 0.0;
	double borderTop = 0.0;
	double borderRight = 0.0;
	double borderBottom = 0.0;
	double borderLeft = 0.0;
	double marginTop = 0.0;
	double marginRight = 0.0;
	double marginBottom = 0.0;
	double marginLeft = 0.0;
	bool marginTopAuto = false;
	bool marginRightAuto = false;
	bool marginBottomAuto = false;
	bool marginLeftAuto = false;
	int position = 0;
	int topUnit = 0;
	double topValue = 0.0;
	int rightUnit = 0;
	double rightValue = 0.0;
	int bottomUnit = 0;
	double bottomValue = 0.0;
	int leftUnit = 0;
	double leftValue = 0.0;
	double x = 0.0;
	double y = 0.0;
	double shiftX = 0.0;
	double shiftY = 0.0;
	double boxWidth = 0.0;
	double boxHeight = 0.0;
	bool placed = false;
	double placedWidth = 0.0;
	bool placedDefinite = false;
	bool hasMinContent = false;
	double minContent = 0.0;
	bool hasMaxContent = false;
	double maxContent = 0.0;

	bool get inFlow {
		return (((!this.hidden) && (this.position != 2)) && (!this.caption)) && (!this.legend);
	}

	bool get heads {
		return ((!this.hidden) && (this.position != 2)) && (this.caption || this.legend);
	}

	double get frameWidth {
		return ((this.paddingLeft + this.paddingRight) + this.borderLeft) + this.borderRight;
	}

	double get frameHeight {
		return (((this.topSpace + this.paddingTop) + this.paddingBottom) + this.borderTop) + this.borderBottom;
	}

	double get contentTop {
		return (this.topSpace + this.borderTop) + this.paddingTop;
	}

	PwtBox? head() {
		for (int i = 0; i < this.children.length; i++) {
			if (this.children[i]!.heads) {
				return this.children[i]!;
			}
		}
		return null;
	}
}
