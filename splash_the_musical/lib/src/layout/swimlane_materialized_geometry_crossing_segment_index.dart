// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingSegmentIndex {
	late final Float64List _horizontalAt;
	late final List<SwimlaneMaterializedGeometryCrossingSegment?> _horizontal;
	late final Int32List _horizontalOwner;
	late final Float64List _verticalAt;
	late final List<SwimlaneMaterializedGeometryCrossingSegment?> _vertical;
	late final Int32List _verticalOwner;

	SwimlaneMaterializedGeometryCrossingSegmentIndex(List<List<SwimlaneMaterializedGeometryCrossingSegment?>?> segmentsByOwner) {
		(Float64List, List<SwimlaneMaterializedGeometryCrossingSegment?>, Int32List) t2405_t = SwimlaneMaterializedGeometryCrossingSegmentIndex.sorted(segmentsByOwner, true);
		this._horizontalAt = t2405_t.$1;
		this._horizontal = t2405_t.$2;
		this._horizontalOwner = t2405_t.$3;
		(Float64List, List<SwimlaneMaterializedGeometryCrossingSegment?>, Int32List) t2406_t = SwimlaneMaterializedGeometryCrossingSegmentIndex.sorted(segmentsByOwner, false);
		this._verticalAt = t2406_t.$1;
		this._vertical = t2406_t.$2;
		this._verticalOwner = t2406_t.$3;
	}

	static (Float64List, List<SwimlaneMaterializedGeometryCrossingSegment?>, Int32List) sorted(List<List<SwimlaneMaterializedGeometryCrossingSegment?>?> segmentsByOwner, bool horizontal) {
		List<SwimlaneMaterializedGeometryCrossingSegment> segments = <SwimlaneMaterializedGeometryCrossingSegment>[];
		List<int> owners = <int>[];
		for (int owner = 0; owner < segmentsByOwner.length; owner++) {
			List<SwimlaneMaterializedGeometryCrossingSegment?> t2407_a = segmentsByOwner[owner]!;
			int t2408_o = 0;
			int t2409_n = segmentsByOwner[owner]!.length;
			for (int t2410_i = 0; t2410_i < t2409_n; t2410_i++) {
				SwimlaneMaterializedGeometryCrossingSegment segment = t2407_a[t2408_o + t2410_i]!;
				{
					if (segment.Horizontal == horizontal) {
						segments.add(segment);
						owners.add(owner);
					}
				}
			}
		}
		Float64List at = Float64List(segments.length);
		Int32List order = Int32List(segments.length);
		for (int index = 0; index < at.length; index++) {
			at[index] = segments[index].At;
			order[index] = index;
		}
		ArraySort.sortDoubleSpanIntSpanBool(at, 0, at.length, order, 0, order.length, false);
		List<SwimlaneMaterializedGeometryCrossingSegment?> sortedSegments = List<SwimlaneMaterializedGeometryCrossingSegment?>.filled(order.length, null);
		Int32List sortedOwners = Int32List(order.length);
		for (int index = 0; index < order.length; index++) {
			sortedSegments[index] = segments[order[index]];
			sortedOwners[index] = owners[order[index]];
		}
		return (at, sortedSegments, sortedOwners);
	}

	int count(List<SwimlaneMaterializedGeometryCrossingSegment?> segments, int skipOwner, int max, Int32List? perOwner, double epsilon) {
		int count = 0;
		List<SwimlaneMaterializedGeometryCrossingSegment?> t2411_a = segments;
		int t2412_o = 0;
		int t2413_n = segments.length;
		for (int t2414_i = 0; t2414_i < t2413_n; t2414_i++) {
			SwimlaneMaterializedGeometryCrossingSegment segment = t2411_a[t2412_o + t2414_i]!;
			{
				(Float64List, List<SwimlaneMaterializedGeometryCrossingSegment?>, Int32List) t2415_t = segment.Horizontal ? (this._verticalAt, this._vertical, this._verticalOwner) : (this._horizontalAt, this._horizontal, this._horizontalOwner);
				Float64List? at = t2415_t.$1;
				List<SwimlaneMaterializedGeometryCrossingSegment?>? others = t2415_t.$2;
				Int32List? owners = t2415_t.$3;
				double low = segment.Min + epsilon;
				double high = segment.Max - epsilon;
				int first = 0;
				int last = at!.length;
				while (first < last) {
					int middle = (((first + last).toUnsigned(32)) >> 1).toSigned(32);
					if (at![middle] > low) {
						last = middle;
					} else {
						first = middle + 1;
					}
				}
				for (int index = first; (index < at!.length) && (at![index] < high); index++) {
					if (((owners![index] != skipOwner) && (segment.At > (others![index]!.Min + epsilon))) && (segment.At < (others![index]!.Max - epsilon))) {
						count++;
						if (perOwner != null) {
							perOwner![owners![index]]++;
						}
						if (count > max) {
							return count;
						}
					}
				}
			}
		}
		return count;
	}
}
