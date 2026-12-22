// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneNodePair {
	late String srcId;
	late String dstId;
	late SwimlaneNodeBounds srcInfo;
	late SwimlaneNodeBounds dstInfo;
	bool collinearX = false;
	bool collinearY = false;

	SwimlaneNodePair(String SrcId, String DstId, SwimlaneNodeBounds SrcInfo, SwimlaneNodeBounds DstInfo, bool CollinearX, bool CollinearY) {
		this.srcId = SrcId;
		this.dstId = DstId;
		this.srcInfo = SrcInfo;
		this.dstInfo = DstInfo;
		this.collinearX = CollinearX;
		this.collinearY = CollinearY;
	}

	SwimlaneNodePair._copy(SwimlaneNodePair other) {
		this.srcId = other.srcId;
		this.dstId = other.dstId;
		this.srcInfo = other.srcInfo;
		this.dstInfo = other.dstInfo;
		this.collinearX = other.collinearX;
		this.collinearY = other.collinearY;
	}

	SwimlaneNodePair copy() {
		return SwimlaneNodePair._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneNodePair && this.srcId == other.srcId && this.dstId == other.dstId && this.srcInfo == other.srcInfo && this.dstInfo == other.dstInfo && this.collinearX == other.collinearX && this.collinearY == other.collinearY;
	}

	@override
	int get hashCode => Object.hash(this.srcId, this.dstId, this.srcInfo, this.dstInfo, this.collinearX, this.collinearY);
}
