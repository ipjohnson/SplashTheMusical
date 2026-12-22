// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class ResolveConflictsResolved {
	List<int> vs = <int>[];
	int i = 0;
	double? barycenter = null;
	double weight = 0.0;
	int indegree = 0;
	final List<ResolveConflictsResolved> in_ = <ResolveConflictsResolved>[];
	final List<ResolveConflictsResolved> out_ = <ResolveConflictsResolved>[];
	bool merged = false;

	void reset(List<int> vs, int v, int i) {
		this.vs = vs;
		vs.add(v);
		this.i = i;
		this.barycenter = null;
		this.weight = 0.0;
		this.indegree = 0;
		this.in_.clear();
		this.out_.clear();
		this.merged = false;
	}
}
