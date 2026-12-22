// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDb {
	late String direction;
	final List<UsecaseDbActor> actors = <UsecaseDbActor>[];
	final List<UsecaseDbUseCase> useCases = <UsecaseDbUseCase>[];
	final List<UsecaseDbBoundary> boundaries = <UsecaseDbBoundary>[];
	final List<UsecaseDbRelationship> relationships = <UsecaseDbRelationship>[];
	final List<UsecaseDbNote> notes = <UsecaseDbNote>[];
	final List<UsecaseDbJson> jsonNodes = <UsecaseDbJson>[];
	final Map<String, List<String>> classDefs = <String, List<String>>{};
}
