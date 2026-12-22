// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadRendererLineRun implements ISvgValue {
	late List<RailroadPath> paths;
	int start = 0;
	int count = 0;

	RailroadRendererLineRun.ofIReadOnlyListIntInt(List<RailroadPath> paths, int start, int count) {
		this.paths = paths;
		this.start = start;
		this.count = count;
	}

	RailroadRendererLineRun();

	RailroadRendererLineRun._copy(RailroadRendererLineRun other) {
		this.paths = other.paths;
		this.start = other.start;
		this.count = other.count;
	}

	RailroadRendererLineRun copy() {
		return RailroadRendererLineRun._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadRendererLineRun && this.paths == other.paths && this.start == other.start && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.paths, this.start, this.count);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		written[0] = 0;
		for (int i = this.start; i < (this.start + this.count); i++) {
			if (i > this.start) {
				if (written[0] >= destination_n) {
					return false;
				}
				destination_a[destination_o + (written[0]++)] = 32;
			}
			Int32List length = Int32List(1);
			if (!this.paths[i].data.tryFormat(destination_a, destination_o + written[0], destination_n - written[0], length)) {
				return false;
			}
			written[0] += length[0];
		}
		return true;
	}
}
