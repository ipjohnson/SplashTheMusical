// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DreadOptions {
	static const int FullSteps = 1000000;
	static const int FullTrades = 400;
	static const int FullChecks = 20000000;
	static const int FullCompares = 400000000;
	static const int FullTries = 20000;
	static const int FullWork = 50000000;
	static const int FullNetChecks = 50000000;
	static const int Scale = -1;
	int stepLimit = -1;
	int tradeLimit = -1;
	int checkLimit = -1;
	int compareLimit = -1;
	int crowdedItems = 1500;
	int crowdedStepLimit = -1;
	int crowdedSlideWork = -1;
	int reach = 1000000;
	bool swapRule = true;
	bool slides = true;
	bool reservePairSpace = false;
	bool clearFrames = true;
	int sideWorkLimit = 20000000;
	int tryLimit = -1;
	int workLimit = -1;
	int netCheckLimit = -1;
	int fullItems = 600;
	int mostItems = 40000;

	int steps(int items) {
		return (this.stepLimit != (-1)) ? this.stepLimit : this.scaled(1000000, items);
	}

	int trades(int items) {
		return (this.tradeLimit != (-1)) ? this.tradeLimit : this.scaled(400, items);
	}

	int checks(int items) {
		return (this.checkLimit != (-1)) ? this.checkLimit : this.scaled(20000000, items);
	}

	int compares(int items) {
		return (this.compareLimit != (-1)) ? this.compareLimit : this.scaled(400000000, items);
	}

	int tries(int items) {
		return (this.tryLimit != (-1)) ? this.tryLimit : this.scaled(20000, items);
	}

	int work(int items) {
		if ((items > this.crowdedItems) && (this.crowdedSlideWork > 0)) {
			return this.crowdedSlideWork;
		}
		return (this.workLimit != (-1)) ? this.workLimit : this.scaled(50000000, items);
	}

	int netChecks(int items) {
		return (this.netCheckLimit != (-1)) ? this.netCheckLimit : this.scaled(50000000, items);
	}

	int scaled(int full, int items) {
		if (items <= this.fullItems) {
			return full;
		}
		double share = (this.fullItems.toDouble()) / (items.toDouble());
		return (((full.toDouble()) * share) * share).floorToDouble().toInt();
	}

	void validate() {
		if (((DreadOptions.negative(this.stepLimit) || DreadOptions.negative(this.tradeLimit)) || DreadOptions.negative(this.checkLimit)) || DreadOptions.negative(this.compareLimit)) {
			throw ArgumentError("A limit of the order search or the swap rule is negative.");
		}
		if ((DreadOptions.negative(this.tryLimit) || DreadOptions.negative(this.workLimit)) || DreadOptions.negative(this.netCheckLimit)) {
			throw ArgumentError("A limit of the slide rules or the tracks is negative.");
		}
		if (((this.crowdedItems < 0) || DreadOptions.negative(this.crowdedStepLimit)) || DreadOptions.negative(this.crowdedSlideWork)) {
			throw ArgumentError("A limit of a crowded graph is negative.");
		}
		if (this.sideWorkLimit < 0) {
			throw ArgumentError("The work limit of the sides is negative.");
		}
		if (this.reach < 0) {
			throw ArgumentError("The reach of the order search is negative.");
		}
		if ((this.fullItems < 0) || (this.mostItems < 0)) {
			throw ArgumentError("A count of items of the limits is negative.");
		}
	}

	static bool negative(int limit) {
		return (limit < 0) && (limit != (-1));
	}
}
