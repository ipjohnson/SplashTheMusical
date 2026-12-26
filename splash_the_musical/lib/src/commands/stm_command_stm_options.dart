// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

final class StmCommandStmOptions {
	String? input = null;
	String? output = null;
	String? look = null;
	String? theme = null;
	String? config = null;
	String? ending = null;
	String? state = null;
	String? focus = null;
	bool attributes = false;
	bool animated = false;
	bool bundle = false;
	bool png = false;
	double? scale = null;
	final List<String> fonts = <String>[];
	final List<String> dataNames = <String>[];
	final List<String> dataFiles = <String>[];
	final MockupFileOptions files = MockupFileOptions();

	static StmCommandStmOptions? parse(String command, List<String> args, List<String?> error) {
		StmCommandStmOptions options = StmCommandStmOptions();
		String? scaleText = null;
		bool render = command == "render";
		List<String?> value = List<String?>.filled(1, null);
		String? problem = null;
		List<String?> fileError = List<String?>.filled(1, null);
		for (int i = 1; (i < args.length) && (problem == null); i++) {
			String arg = args[i];
			int taken = options.files.take(args, i, fileError);
			if (taken > 0) {
				problem = fileError[0];
				i += taken - 1;
			} else if (((arg == "-o") || (arg == "--output")) && (command != "parse")) {
				problem = StmCommandStmOptions.next(args, i, options.output, value);
				options.output = value[0];
				i++;
			} else if (render && (((((((arg == "--look") || (arg == "--theme")) || (arg == "--config")) || (arg == "--ending")) || (arg == "--state")) || (arg == "--focus")) || (arg == "--scale"))) {
				String? current = (arg == "--look") ? options.look : ((arg == "--theme") ? options.theme : ((arg == "--config") ? options.config : ((arg == "--ending") ? options.ending : ((arg == "--state") ? options.state : ((arg == "--focus") ? options.focus : scaleText)))));
				problem = StmCommandStmOptions.next(args, i, current, value);
				i++;
				if (arg == "--look") {
					options.look = value[0];
				} else if (arg == "--theme") {
					options.theme = value[0];
				} else if (arg == "--config") {
					options.config = value[0];
				} else if (arg == "--ending") {
					options.ending = value[0];
				} else if (arg == "--state") {
					options.state = value[0];
				} else if (arg == "--focus") {
					options.focus = value[0];
				} else {
					scaleText = value[0];
				}
			} else if (render && (arg == "--font")) {
				problem = StmCommandStmOptions.next(args, i, null, value);
				i++;
				String? font = null;
				if ((font = value[0]) != null) {
					options.fonts.add(font!);
				}
			} else if (render && (arg == "--data")) {
				problem = StmCommandStmOptions.next(args, i, null, value);
				i++;
				String? given = null;
				if ((given = value[0]) != null) {
					int equals = given!.indexOf(String.fromCharCode(61));
					if ((equals <= 0) || (equals == (given!.length - 1))) {
						problem = "--data needs a set's name and a file, such as --data user=user.json, not '${given!}'";
					} else if (options.dataNames.contains(given!.substring(0, 0 + equals))) {
						problem = "--data gives the set '${given!.substring(0, 0 + equals)}' twice";
					} else {
						options.dataNames.add(given!.substring(0, 0 + equals));
						options.dataFiles.add(given!.substring(equals + 1));
					}
				}
			} else if (render && ((((arg == "--attributes") || (arg == "--animated")) || (arg == "--bundle")) || (arg == "--png"))) {
				bool given = (arg == "--attributes") ? options.attributes : ((arg == "--animated") ? options.animated : ((arg == "--bundle") ? options.bundle : options.png));
				problem = given ? "${arg} is given twice" : null;
				if (arg == "--attributes") {
					options.attributes = true;
				} else if (arg == "--animated") {
					options.animated = true;
				} else if (arg == "--bundle") {
					options.bundle = true;
				} else {
					options.png = true;
				}
			} else if ((arg.length > 1) && (arg.codeUnitAt(0) == 45)) {
				problem = "${command} has no option ${arg}";
			} else {
				problem = (options.input == null) ? null : "${command} takes one input";
				options.input = arg;
			}
		}
		String? output = options.output;
		if ((((problem == null) && options.animated) && (!options.bundle)) && ((output == null) || (output == "-"))) {
			problem = "--animated needs -o with the folder it writes the SVGs and the manifest to";
		}
		bool png = options.png || ((output != null) && StringIgnoreCase.endsWithIgnoreCase(output!, ".png"));
		options.png = png;
		problem = problem ?? ((png && (options.animated || options.bundle)) ? "a PNG is one picture, so it is not written with --animated or --bundle" : ((png && ((output == null) || (output == "-"))) ? "--png needs -o with the file it writes the PNG to" : (((scaleText != null) && (!png)) ? "--scale applies only to a PNG: give --png or an -o that ends in .png" : (((options.fonts.length > 0) && (!png)) ? "--font applies only to a PNG: give --png or an -o that ends in .png" : null))));
		if ((problem == null) && (scaleText != null)) {
			Float64List scale = Float64List(1);
			if (((doubleTryParse(scaleText!, 167, scale)) && (scale[0] > 0.0)) && scale[0].isFinite) {
				options.scale = scale[0];
			} else {
				problem = "--scale needs a positive number, not '${scaleText!}'";
			}
		}
		error[0] = problem;
		return (problem == null) ? options : null;
	}

	static String? next(List<String> args, int i, String? current, List<String?> value) {
		value[0] = current;
		if ((i + 1) >= args.length) {
			return "${args[i]} needs a value";
		}
		if (current != null) {
			return "${args[i]} is given twice";
		}
		value[0] = args[i + 1];
		return null;
	}
}
