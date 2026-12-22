// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketLayout extends DiagramLayout {
	List<(double, double)>? _fields = null;
	List<List<PacketBlockDrawing>> words = <List<PacketBlockDrawing>>[];
	PacketText title = PacketText();
	double? cornerRadius = null;
	double labelFontSize = 0.0;
	double byteFontSize = 0.0;
	double titleFontSize = 0.0;
	PacketDocument? document = null;

	PacketLayout(double width, double? height, SvgViewBox viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}

	List<(double, double)> get fields {
		return this._fields = this._fields ?? ((this.document == null) ? (<(double, double)>[]) : PacketAnimation.fields(this.document!));
	}
}
