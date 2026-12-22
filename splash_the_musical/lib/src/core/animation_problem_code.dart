// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationProblemCode {
	static const int UnknownTarget = 1;
	static const int UnknownReference = 2;
	static const int ReferenceCycle = 3;
	static const int PropertyNotApplicable = 4;
	static const int InvalidValue = 5;
	static const int OptionNotApplicable = 6;
	static const int OverlappingTracks = 7;
	static const int LimitExceeded = 8;
}
