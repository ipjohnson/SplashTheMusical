// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErBoxSettings {
	double diagramPadding = 0.0;
	double entityPadding = 0.0;
	double minEntityWidth = 0.0;
	String? rowOdd = null;
	String? rowEven = null;
	String? nodeBorder = null;
	bool scalePadding = false;
	late FontSpec configFont;

	ErBoxSettings(double DiagramPadding, double EntityPadding, double MinEntityWidth, String? RowOdd, String? RowEven, String? NodeBorder, bool ScalePadding, FontSpec ConfigFont) {
		this.diagramPadding = DiagramPadding;
		this.entityPadding = EntityPadding;
		this.minEntityWidth = MinEntityWidth;
		this.rowOdd = RowOdd;
		this.rowEven = RowEven;
		this.nodeBorder = NodeBorder;
		this.scalePadding = ScalePadding;
		this.configFont = ConfigFont;
	}

	ErBoxSettings._copy(ErBoxSettings other) {
		this.diagramPadding = other.diagramPadding;
		this.entityPadding = other.entityPadding;
		this.minEntityWidth = other.minEntityWidth;
		this.rowOdd = other.rowOdd;
		this.rowEven = other.rowEven;
		this.nodeBorder = other.nodeBorder;
		this.scalePadding = other.scalePadding;
		this.configFont = other.configFont;
	}

	ErBoxSettings copy() {
		return ErBoxSettings._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ErBoxSettings && (this.diagramPadding == other.diagramPadding || (this.diagramPadding.isNaN && other.diagramPadding.isNaN)) && (this.entityPadding == other.entityPadding || (this.entityPadding.isNaN && other.entityPadding.isNaN)) && (this.minEntityWidth == other.minEntityWidth || (this.minEntityWidth.isNaN && other.minEntityWidth.isNaN)) && this.rowOdd == other.rowOdd && this.rowEven == other.rowEven && this.nodeBorder == other.nodeBorder && this.scalePadding == other.scalePadding && this.configFont == other.configFont;
	}

	@override
	int get hashCode => Object.hash(this.diagramPadding, this.entityPadding, this.minEntityWidth, this.rowOdd, this.rowEven, this.nodeBorder, this.scalePadding, this.configFont);
}
