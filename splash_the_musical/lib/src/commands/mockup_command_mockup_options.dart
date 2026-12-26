// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

final class MockupCommandMockupOptions {
	String mode = "";
	String? input = null;
	bool json = false;
	double width = 800.0;
	final MockupFileOptions files = MockupFileOptions();

	static MockupCommandMockupOptions? parse(List<String> args, List<String?> error) {
		MockupCommandMockupOptions options = MockupCommandMockupOptions();
		String? mode = null;
		String? problem = null;
		String? width = null;
		List<String?> fileError = List<String?>.filled(1, null);
		for (int i = 1; (i < args.length) && (problem == null); i++) {
			String arg = args[i];
			int taken = options.files.take(args, i, fileError);
			if (taken > 0) {
				problem = fileError[0];
				i += taken - 1;
			} else if ((((arg == "--reference") || (arg == "--check")) || (arg == "--components")) || (arg == "--from-html")) {
				problem = (mode == null) ? null : "mockup takes one of --reference, --check, --components and --from-html";
				mode = arg;
			} else if (arg == "--width") {
				problem = (width != null) ? "${arg} is given twice" : (((i + 1) >= args.length) ? "${arg} needs a value" : null);
				width = ((i + 1) < args.length) ? args[++i] : "";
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
		String? first = null;
		String t22926_p;
		String t22927_p;
		String t22928_p;
		problem = problem ?? ((mode == null) ? "mockup needs --reference, --check, --components or --from-html" : (((!(((t22926_p = mode!) == "--check") || (t22926_p == "--from-html"))) && (options.input != null)) ? "mockup ${mode!} takes no input" : ((options.json && (((t22927_p = mode!) == "--reference") || (t22927_p == "--from-html"))) ? "--json applies only to mockup --check and --components" : (((((t22928_p = mode!) == "--reference") || (t22928_p == "--from-html")) && ((first = options.files.first) != null)) ? "${first!} does not apply to mockup ${mode!}" : (((width != null) && (mode! != "--from-html")) ? "--width applies only to mockup --from-html" : (((width != null) && (!MockupCommandMockupOptions.tryWidth(width!, Float64List(1)))) ? "--width needs a number of pixels above 0 and at most 100000, not '${width!}'" : null))))));
		error[0] = problem;
		if (problem != null) {
			return null;
		}
		options.mode = mode!;
		Float64List given = Float64List(1);
		if ((width != null) && MockupCommandMockupOptions.tryWidth(width!, given)) {
			options.width = given[0];
		}
		return options;
	}

	static bool tryWidth(String text, Float64List pixels) {
		return ((doubleTryParse(text, 32, pixels)) && (pixels[0] > 0.0)) && (pixels[0] <= 100000.0);
	}
}
