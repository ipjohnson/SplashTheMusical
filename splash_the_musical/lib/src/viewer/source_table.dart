// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class SourceTable {
	late final List<String?> types;
	int body = 0;
	bool typeIgnoreCase = false;
	bool ignoreCase = false;
	List<String?> keywords = <String?>[];
	List<String?> textKeywords = <String?>[];
	List<String?> operators = <String?>[];
	String punctuation = "";
	bool colonText = false;
	String quotes = "\"";
	List<String?> lineComments = <String?>[];
	List<String?> blockComments = <String?>[];
	bool wordsAreIds = false;

	SourceTable(List<String?> types, int body) {
		this.types = types;
		this.body = body;
	}
}
