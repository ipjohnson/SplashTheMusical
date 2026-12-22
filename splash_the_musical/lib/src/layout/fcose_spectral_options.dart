// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseSpectralOptions {
	int sampleSize = 25;
	double nodeSeparation = 75.0;
	double piTol = 1E-07;
	bool greedySampling = true;
	double idealEdgeLength = double.nan;

	static FcoseSpectralOptions mermaid(double nodeSeparation) {
		FcoseSpectralOptions t1110_new = FcoseSpectralOptions();
		t1110_new.nodeSeparation = nodeSeparation;
		return t1110_new;
	}
}
