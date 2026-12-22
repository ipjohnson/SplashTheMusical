// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract interface class IMockupMarks {

	bool begin(MockupNode node, MockupFrame frame);

	void end(bool grouped);

	void finish(MockupLayout layout, List<MockupFrame> frames);

	bool takesText(MockupNode node, MockupFrame frame);

	List<MockupWalkLayer> walk(MockupNode node, MockupFrame frame);

	bool beginLayer(String id);

	String? get pointerId;
}
