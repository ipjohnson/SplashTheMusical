// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupLibrary {
	late final MockupFile file;
	late final List<MockupFile> order;
	late final Map<String, MockupComponent> components;
	late final List<String> names;
	MockupLibrary? builtIn = null;

	MockupLibrary(MockupFile file, List<MockupFile> order, Map<String, MockupComponent> components, List<String> names, MockupLibrary? builtIn) {
		this.file = file;
		this.order = order;
		this.components = components;
		this.names = names;
		this.builtIn = builtIn;
	}

	MockupComponent? find(String name) {
		List<MockupComponent?> component = List<MockupComponent?>.filled(1, null);
		return (dictionaryTryGetValue<String, MockupComponent>(this.components, name, component, null)) ? component[0]! : ((this.builtIn == null) ? null : this.builtIn!.find(name));
	}
}
