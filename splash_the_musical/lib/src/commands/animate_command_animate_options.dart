// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

final class AnimateCommandAnimateOptions {
	String mode = "";
	String? input = null;
	bool json = false;

	static AnimateCommandAnimateOptions? parse(List<String> args, List<String?> error) {
		AnimateCommandAnimateOptions options = AnimateCommandAnimateOptions();
		String? mode = null;
		String? problem = null;
		for (int i = 1; (i < args.length) && (problem == null); i++) {
			String arg = args[i];
			if (((arg == "--expand") || (arg == "--resolve")) || (arg == "--check")) {
				problem = (mode == null) ? null : "animate takes one of --expand, --resolve and --check";
				mode = arg;
			} else if (arg == "--json") {
				problem = options.json ? "${arg} is given twice" : null;
				options.json = true;
			} else if ((arg.length > 1) && (arg.codeUnitAt(0) == 45)) {
				problem = "animate has no option ${arg}";
			} else {
				problem = (options.input == null) ? null : "animate takes one input";
				options.input = arg;
			}
		}
		problem = problem ?? ((mode == null) ? "animate needs --expand, --resolve or --check" : ((options.json && (mode! != "--check")) ? "--json applies only to animate --check" : null));
		error[0] = problem;
		if (problem != null) {
			return null;
		}
		options.mode = mode!;
		return options;
	}
}
