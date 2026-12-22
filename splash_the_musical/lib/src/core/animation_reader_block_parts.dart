// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderBlockParts {
	AnimationReaderNode? preset = null;
	AnimationReaderNode? steps = null;
	AnimationReaderNode? tracks = null;
	AnimationReaderNode? marks = null;
	AnimationReaderNode? endings = null;
	AnimationReaderNode? highlights = null;
	final Map<String, AnimationReaderNode> options = <String, AnimationReaderNode>{};
	int? role = null;
	AnimationReaderNode? roleNode = null;
	int pointHighlights = 0;
}
