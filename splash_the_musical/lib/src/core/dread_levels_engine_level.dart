// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLevelsEngineLevel {
	int group = 0;
	final List<int> items = <int>[];
	final List<DreadLevelsEngineStub> stubs = <DreadLevelsEngineStub>[];
	final List<DreadLevelsEngineLine> lines = <DreadLevelsEngineLine>[];
	final Map<String, int> lineOf = <String, int>{};
	final Map<String, int> stubOf = <String, int>{};
	final Map<int, (double, double, double, double)> boxes = <int, (double, double, double, double)>{};
	final Map<int, double> kept = <int, double>{};
	int direction = 0;
	double width = 0.0;
	double height = 0.0;
	double frameWidth = 0.0;
	double frameHeight = 0.0;
	double insetX = 0.0;
	double insetY = 0.0;
	double originX = 0.0;
	double originY = 0.0;
}
