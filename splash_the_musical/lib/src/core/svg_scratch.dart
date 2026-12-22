// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

base class SvgScratch {
	List<SvgName?> svgElements = List<SvgName?>.filled(16, null);
	List<SvgName?> svgAttributes = List<SvgName?>.filled(16, null);
	Uint16List svgValue = Uint16List.fromList([]);
	SvgWriterAttributeOutput? attributes = null;
	CompactOutput? compact = null;

	int get svgRetainedBytes {
		return ((((this.svgElements.length + this.svgAttributes.length) * 8) + ((this.svgValue.length) * 2)) + ((this.attributes == null) ? 0 : this.attributes!.retainedBytes)) + ((this.compact == null) ? 0 : this.compact!.retainedBytes);
	}

	void releaseSvg() {
		this.svgElements.fillRange(0, this.svgElements.length, null);
		this.svgAttributes.fillRange(0, this.svgAttributes.length, null);
		if (this.attributes != null) {
			this.attributes!.release();
		}
		if (this.compact != null) {
			this.compact!.release();
		}
	}

	void trimSvg() {
		this.svgElements = List<SvgName?>.filled(16, null);
		this.svgAttributes = List<SvgName?>.filled(16, null);
		this.svgValue = Uint16List.fromList([]);
		this.attributes = null;
		this.compact = null;
	}
}
