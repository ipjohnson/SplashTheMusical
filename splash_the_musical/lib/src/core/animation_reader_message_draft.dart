// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderMessageDraft {
	AnimationToken? token = null;
	String? tokenName = null;
	String? becomes = null;
	int? role = null;
	int ends = 0;
	double speed = 1.0;
	bool each = false;
	int? rate = null;
	bool always = false;
	(double, double) window = (0.0, 1.0);

	AnimationReaderMessageDraft with_(AnimationToken? token, (double, double) window) {
		AnimationReaderMessageDraft t4728_new = AnimationReaderMessageDraft();
		t4728_new.token = token;
		t4728_new.role = this.role;
		t4728_new.speed = this.speed;
		t4728_new.each = this.each;
		t4728_new.window = window;
		return t4728_new;
	}
}
