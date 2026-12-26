// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateDataStmt {
	int Kind = 0;
	String Id = "";
	String? Type = null;
	String? Description = null;
	List<String?>? Descriptions = null;
	List<StateDataStmt>? Doc = null;
	StateNote? Note = null;
	bool? Start = null;
	StateDataStmt? State1 = null;
	StateDataStmt? State2 = null;

	StateDataStmt clone() {
		StateDataStmt t15471_new = StateDataStmt();
		t15471_new.Kind = this.Kind;
		t15471_new.Id = this.Id;
		t15471_new.Type = this.Type;
		t15471_new.Description = this.Description;
		t15471_new.Descriptions = this.Descriptions;
		t15471_new.Doc = (this.Doc == null) ? null : StateData.clone(this.Doc!);
		t15471_new.Note = this.Note;
		t15471_new.Start = this.Start;
		t15471_new.State1 = (this.State1 == null) ? null : this.State1!.clone();
		t15471_new.State2 = (this.State2 == null) ? null : this.State2!.clone();
		return t15471_new;
	}
}
