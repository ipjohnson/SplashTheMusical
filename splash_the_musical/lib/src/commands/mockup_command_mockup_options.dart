// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

final class MockupCommandMockupOptions {
	String mode = "";
	String? input = null;
	bool json = false;

	static MockupCommandMockupOptions? parse(List<String> args, List<String?> error) {
		MockupCommandMockupOptions options = MockupCommandMockupOptions();
		String? mode = null;
		String? problem = null;
		for (int i = 1; (i < args.length) && (problem == null); i++) {
			String arg = args[i];
			if ((arg == "--reference") || (arg == "--check")) {
				problem = (mode == null) ? null : "mockup takes one of --reference and --check";
				mode = arg;
			} else if (arg == "--json") {
				problem = options.json ? "${arg} is given twice" : null;
				options.json = true;
			} else if ((arg.length > 1) && (arg.codeUnitAt(0) == 45)) {
				problem = "mockup has no option ${arg}";
			} else {
				problem = (options.input == null) ? null : "mockup takes one input";
				options.input = arg;
			}
		}
		problem = problem ?? ((mode == null) ? "mockup needs --reference or --check" : (((mode! == "--reference") && (options.input != null)) ? "mockup --reference takes no input" : ((options.json && (mode! != "--check")) ? "--json applies only to mockup --check" : null)));
		error[0] = problem;
		if (problem != null) {
			return null;
		}
		options.mode = mode!;
		return options;
	}
}
