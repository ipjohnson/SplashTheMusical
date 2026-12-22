// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PositionScratch {
	final List<Float64List?> _xss = <Float64List?>[Float64List.fromList([]), Float64List.fromList([]), Float64List.fromList([]), Float64List.fromList([])];
	Int32List _root = Int32List.fromList([]);
	Int32List _align = Int32List.fromList([]);
	Int32List _pos = Int32List.fromList([]);
	Float64List _balanced = Float64List.fromList([]);
	final Set<(int, int)> conflicts = <(int, int)>{};
	final List<int> neighbors = <int>[];
	final BrandesKopfBlockGraph blocks = BrandesKopfBlockGraph();

	int get size {
		int size = (((this._root.length + this._align.length) + this._pos.length) + this._balanced.length) + this.blocks.size;
		List<Float64List?> t791_a = this._xss;
		int t792_o = 0;
		int t793_n = this._xss.length;
		for (int t794_i = 0; t794_i < t793_n; t794_i++) {
			Float64List xs = t791_a[t792_o + t794_i]!;
			{
				size += xs.length;
			}
		}
		return size;
	}

	(Int32List, Int32List, Int32List) alignment(int size) {
		if (this._root.length < size) {
			int length = math.max(size, this._root.length * 2);
			this._root = Int32List(length);
			this._align = Int32List(length);
			this._pos = Int32List(length);
		} else {
			this._root.fillRange(0, size, 0);
			this._align.fillRange(0, size, 0);
			this._pos.fillRange(0, size, 0);
		}
		return (this._root, this._align, this._pos);
	}

	Float64List xs(int alignment, int size) {
		Float64List xs = PositionScratch.naNs(this._xss[alignment]!, size);
		this._xss[alignment] = xs;
		return xs;
	}

	Float64List balanced(int size) {
		this._balanced = PositionScratch.naNs(this._balanced, size);
		return this._balanced;
	}

	static Float64List naNs(Float64List array, int size) {
		if (array.length < size) {
			array = Float64List(math.max(size, array.length * 2));
		}
		array.fillRange(0, size, double.nan);
		return array;
	}
}
