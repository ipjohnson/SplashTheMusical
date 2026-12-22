// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingSegment {
	bool Horizontal = false;
	double At = 0.0;
	double Min = 0.0;
	double Max = 0.0;

	SwimlaneMaterializedGeometryCrossingSegment.ofBoolDoubleDoubleDouble(bool horizontal, double at, double min, double max) {
		this.Horizontal = horizontal;
		this.At = at;
		this.Min = min;
		this.Max = max;
	}

	SwimlaneMaterializedGeometryCrossingSegment();

	SwimlaneMaterializedGeometryCrossingSegment._copy(SwimlaneMaterializedGeometryCrossingSegment other) {
		this.Horizontal = other.Horizontal;
		this.At = other.At;
		this.Min = other.Min;
		this.Max = other.Max;
	}

	SwimlaneMaterializedGeometryCrossingSegment copy() {
		return SwimlaneMaterializedGeometryCrossingSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingSegment && this.Horizontal == other.Horizontal && (this.At == other.At || (this.At.isNaN && other.At.isNaN)) && (this.Min == other.Min || (this.Min.isNaN && other.Min.isNaN)) && (this.Max == other.Max || (this.Max.isNaN && other.Max.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.Horizontal, this.At, this.Min, this.Max);

	static SwimlaneMaterializedGeometryCrossingSegment ofSwimlaneSegment(SwimlaneSegment segment) {
		return segment.horizontal ? (SwimlaneMaterializedGeometryCrossingSegment.ofBoolDoubleDoubleDouble(true, segment.a.y, math.min(segment.a.x, segment.b.x), math.max(segment.a.x, segment.b.x))) : (SwimlaneMaterializedGeometryCrossingSegment.ofBoolDoubleDoubleDouble(false, segment.a.x, math.min(segment.a.y, segment.b.y), math.max(segment.a.y, segment.b.y)));
	}

	static List<SwimlaneMaterializedGeometryCrossingSegment?> ofList(List<SwimlaneSegment> segments) {
		List<SwimlaneMaterializedGeometryCrossingSegment?> result = List<SwimlaneMaterializedGeometryCrossingSegment?>.filled(segments.length, null);
		for (int index = 0; index < result.length; index++) {
			result[index] = SwimlaneMaterializedGeometryCrossingSegment.ofSwimlaneSegment(segments[index]);
		}
		return result;
	}

	static List<SwimlaneMaterializedGeometryCrossingSegment?> ofPoints(List<SwimlanePoint> points) {
		int t2391_c = math.max(0, points.length - 1);
		List<SwimlaneMaterializedGeometryCrossingSegment> result = <SwimlaneMaterializedGeometryCrossingSegment>[];
		for (int i = 0; i < (points.length - 1); i++) {
			SwimlanePoint a = points[i];
			SwimlanePoint b = points[i + 1];
			if (SwimlaneGeometry.isHorizontalSegment(a, b, 0.001)) {
				result.add(SwimlaneMaterializedGeometryCrossingSegment.ofBoolDoubleDoubleDouble(true, a.y, math.min(a.x, b.x), math.max(a.x, b.x)));
			} else if (SwimlaneGeometry.isVerticalSegment(a, b, 0.001)) {
				result.add(SwimlaneMaterializedGeometryCrossingSegment.ofBoolDoubleDoubleDouble(false, a.x, math.min(a.y, b.y), math.max(a.y, b.y)));
			}
		}
		return List<SwimlaneMaterializedGeometryCrossingSegment?>.of(<SwimlaneMaterializedGeometryCrossingSegment?>[...result], growable: false);
	}

	static List<SwimlaneMaterializedGeometryCrossingSegment?> ofDirection(List<SwimlaneMaterializedGeometryCrossingSegment?> segments, bool horizontal) {
		List<SwimlaneMaterializedGeometryCrossingSegment> result = <SwimlaneMaterializedGeometryCrossingSegment>[];
		List<SwimlaneMaterializedGeometryCrossingSegment?> t2392_a = segments;
		int t2393_o = 0;
		int t2394_n = segments.length;
		for (int t2395_i = 0; t2395_i < t2394_n; t2395_i++) {
			SwimlaneMaterializedGeometryCrossingSegment segment = t2392_a[t2393_o + t2395_i]!;
			{
				if (segment.Horizontal == horizontal) {
					result.add(segment);
				}
			}
		}
		return List<SwimlaneMaterializedGeometryCrossingSegment?>.of(<SwimlaneMaterializedGeometryCrossingSegment?>[...result], growable: false);
	}

	bool strictlyCrosses(SwimlaneMaterializedGeometryCrossingSegment other, double epsilon) {
		return ((((this.Horizontal != other.Horizontal) && (other.At > (this.Min + epsilon))) && (other.At < (this.Max - epsilon))) && (this.At > (other.Min + epsilon))) && (this.At < (other.Max - epsilon));
	}

	static int countCrossings(List<SwimlaneMaterializedGeometryCrossingSegment?> horizontal, List<SwimlaneMaterializedGeometryCrossingSegment?> vertical, int count, int max, double epsilon) {
		List<SwimlaneMaterializedGeometryCrossingSegment?> t2396_a = horizontal;
		int t2397_o = 0;
		int t2398_n = horizontal.length;
		for (int t2399_i = 0; t2399_i < t2398_n; t2399_i++) {
			SwimlaneMaterializedGeometryCrossingSegment h = t2396_a[t2397_o + t2399_i]!;
			{
				double low = h.Min + epsilon;
				double high = h.Max - epsilon;
				List<SwimlaneMaterializedGeometryCrossingSegment?> t2400_a = vertical;
				int t2401_o = 0;
				int t2402_n = vertical.length;
				for (int t2403_i = 0; t2403_i < t2402_n; t2403_i++) {
					SwimlaneMaterializedGeometryCrossingSegment v = t2400_a[t2401_o + t2403_i]!;
					{
						if (((((v.At > low) && (v.At < high)) && (h.At > (v.Min + epsilon))) && (h.At < (v.Max - epsilon))) && ((++count) > max)) {
							return count;
						}
					}
				}
			}
		}
		return count;
	}
}
