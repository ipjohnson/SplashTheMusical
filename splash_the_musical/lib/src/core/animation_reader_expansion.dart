// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderExpansion {
	late List<AnimationReaderGeneratedTrack> tracks;
	late List<AnimationReaderNode> marks;
	late TimeSpan intro;
	int shared = 0;
	late TimeSpan end;

	AnimationReaderExpansion(List<AnimationReaderGeneratedTrack> Tracks, List<AnimationReaderNode> Marks, TimeSpan Intro, int Shared, TimeSpan End) {
		this.tracks = Tracks;
		this.marks = Marks;
		this.intro = Intro;
		this.shared = Shared;
		this.end = End;
	}

	AnimationReaderExpansion._copy(AnimationReaderExpansion other) {
		this.tracks = other.tracks;
		this.marks = other.marks;
		this.intro = other.intro;
		this.shared = other.shared;
		this.end = other.end;
	}

	AnimationReaderExpansion copy() {
		return AnimationReaderExpansion._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderExpansion && this.tracks == other.tracks && this.marks == other.marks && this.intro == other.intro && this.shared == other.shared && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.tracks, this.marks, this.intro, this.shared, this.end);
}
