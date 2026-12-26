// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataNode {
	static const int LongText = 60;
	int kind = 0;
	late final String type;
	String text = "";
	bool isString = false;
	List<DataEntry> entries = <DataEntry>[];
	String? anchor = null;
	String? definition = null;
	DataNode? target = null;

	DataNode(int kind, String type) {
		this.kind = kind;
		this.type = type;
	}

	bool get isCollection {
		int t8598_p;
		return (((t8598_p = this.kind) == 0) || (t8598_p == 1)) || (t8598_p == 2);
	}

	bool get isLong {
		return this.isString && ((this.text.length > 60) || this.text.contains(String.fromCharCode(10)));
	}

	bool get opens {
		return (this.isCollection && (this.entries.length > 0)) || this.isLong;
	}

	static DataNode scalar(String type, String text, bool isString) {
		DataNode t8599_new = DataNode(3, type);
		t8599_new.text = text;
		t8599_new.isString = isString;
		return t8599_new;
	}

	static DataNode map(String type, List<DataEntry> entries) {
		DataNode t8600_new = DataNode(0, type);
		t8600_new.entries = entries;
		return t8600_new;
	}

	static DataNode list(String type, List<DataEntry> items) {
		DataNode t8601_new = DataNode(1, type);
		t8601_new.entries = items;
		return t8601_new;
	}

	static DataNode documents(List<DataEntry> documents) {
		DataNode t8602_new = DataNode(2, "stream");
		t8602_new.entries = documents;
		return t8602_new;
	}

	static DataNode alias(String name, DataNode target) {
		DataNode t8603_new = DataNode(4, target.type);
		t8603_new.text = name;
		t8603_new.target = target;
		return t8603_new;
	}
}
