// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class PlayerTiming {
	static const double Epsilon = 0.0001;
	late PlayerTimeline _timeline;
	int _phase = 0;
	double _now = 0.0;
	double _time = 0.0;
	double _from = 0.0;
	double _since = 0.0;
	double _until = 0.0;
	int _shown = 0;
	bool reducedMotion = false;

	PlayerTiming(PlayerTimeline timeline, double now, bool reducedMotion, bool? autoplay) {
		this._timeline = timeline;
		this._now = now;
		this._time = timeline.duration;
		this.reducedMotion = reducedMotion;
		if (autoplay ?? timeline.autoplay) {
			this.play(now);
		}
	}

	PlayerTimeline get timeline {
		return this._timeline;
	}

	bool get isPlaying {
		return this._phase != 0;
	}

	double get time {
		return this._time;
	}

	int get currentStep {
		return this._timeline.stepAt(this._time);
	}

	bool get canGoPrevious {
		return this.previousEnd(this._time) >= 0;
	}

	bool get canGoNext {
		return this.nextEnd(this._time) >= 0;
	}

	double tick(double now) {
		this.advance(now);
		return this._time;
	}

	void play(double now) {
		this.advance(now);
		if (this.isPlaying) {
			return;
		}
		double time = (this._time >= (this._timeline.duration - 0.0001)) ? 0.0 : this._time;
		if (this.reducedMotion) {
			this.show(this.reducedStart(time), this._now);
		} else {
			this.run(time, this._now);
		}
	}

	void pause(double now) {
		this.advance(now);
		this._phase = 0;
	}

	void toggle(double now) {
		this.advance(now);
		if (this.isPlaying) {
			this.pause(now);
		} else {
			this.play(now);
		}
	}

	void seek(double time) {
		double t = (time.isNaN || time.isInfinite) ? 0.0 : time;
		this._phase = 0;
		this._time = math.min(math.max(t, 0.0), this._timeline.duration);
	}

	void goToStep(int index) {
		if ((index >= 0) && (index < this._timeline.steps.length)) {
			this.seek(this._timeline.steps[index].end);
		}
	}

	bool nextStep(double now) {
		this.advance(now);
		int index = this.nextEnd(this._time);
		if (index < 0) {
			return false;
		}
		this.seek(this._timeline.steps[index].end);
		return true;
	}

	bool previousStep(double now) {
		this.advance(now);
		int index = this.previousEnd(this._time);
		if (index < 0) {
			return false;
		}
		this.seek(this._timeline.steps[index].end);
		return true;
	}

	void setReducedMotion(bool value, double now) {
		if (value == this.reducedMotion) {
			return;
		}
		this.pause(now);
		this.reducedMotion = value;
	}

	void chooseEnding(PlayerTimeline ending, double now) {
		this.advance(now);
		bool playing = this.isPlaying;
		bool atEnd = (!playing) && (this._time >= (this._timeline.duration - 0.0001));
		double shared = (ending.ending >= 0) ? ending.endings[ending.ending].begin : 0.0;
		this._timeline = ending;
		this._phase = 0;
		this._time = atEnd ? ending.duration : math.min(math.min(this._time, shared), ending.duration);
		if (playing) {
			if (this.reducedMotion) {
				this.show(this.reducedStart(this._time), this._now);
			} else {
				this.run(this._time, this._now);
			}
		}
	}

	void advance(double now) {
		if (now > this._now) {
			this._now = now;
		}
		double restarted = double.nan;
		while (true) {
			int t21991_s = this._phase;
			if (t21991_s == 1) {
				double time = this._from + (this._now - this._since);
				if (time < this._timeline.duration) {
					this._time = time;
					return;
				}
				this.finish(this._since + (this._timeline.duration - this._from));
			} else if (t21991_s == 2) {
				if (this._now < this._until) {
					return;
				}
				if ((this._shown + 1) < this._timeline.steps.length) {
					this.show(this._shown + 1, this._until);
				} else {
					this.finish(this._until);
				}
			} else if (t21991_s == 3) {
				if ((this._now < this._until) || (this._until == restarted)) {
					return;
				}
				restarted = this._until;
				if (this.reducedMotion) {
					this.show(this.loopStart(), this._until);
				} else {
					this.run(this._timeline.intro, this._until);
				}
			} else {
				return;
			}
		}
	}

	void run(double time, double at) {
		this._phase = 1;
		this._from = time;
		this._since = at;
		this._time = time;
	}

	void show(int index, double at) {
		PlayerStep step = this._timeline.steps[index];
		this._phase = 2;
		this._shown = index;
		this._time = step.end;
		this._until = at + (step.end - step.begin);
	}

	void finish(double at) {
		this._time = this._timeline.duration;
		if (this._timeline.loop) {
			this._phase = 3;
			this._until = at + this._timeline.hold;
		} else {
			this._phase = 0;
		}
	}

	int reducedStart(double time) {
		if (time <= 0.0001) {
			return 0;
		}
		int index = this.nextEnd(time);
		return (index < 0) ? 0 : index;
	}

	int loopStart() {
		List<PlayerStep> steps = this._timeline.steps;
		for (int i = 0; i < steps.length; i++) {
			if (steps[i].begin >= (this._timeline.intro - 0.0001)) {
				return i;
			}
		}
		return 0;
	}

	int nextEnd(double time) {
		List<PlayerStep> steps = this._timeline.steps;
		for (int i = 0; i < steps.length; i++) {
			if (steps[i].end > (time + 0.0001)) {
				return i;
			}
		}
		return -1;
	}

	int previousEnd(double time) {
		List<PlayerStep> steps = this._timeline.steps;
		for (int i = steps.length - 1; i >= 0; i--) {
			if (steps[i].end < (time - 0.0001)) {
				return i;
			}
		}
		return -1;
	}
}
