// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupMadeUp {
	static final List<(int, List<String?>)?> KindWords = MockupMadeUp.buildKindWords();
	static final List<String?> FirstNames = MockupMadeUp.buildFirstNames();
	static final List<String?> LastNames = MockupMadeUp.buildLastNames();
	static final List<String?> Companies = MockupMadeUp.buildCompanies();
	static final List<String?> Streets = MockupMadeUp.buildStreets();
	static final List<String?> Cities = MockupMadeUp.buildCities();
	static final List<String?> Countries = MockupMadeUp.buildCountries();
	static final List<String?> Amounts = MockupMadeUp.buildAmounts();
	static final List<String?> Statuses = MockupMadeUp.buildStatuses();
	static final List<String?> Passwords = MockupMadeUp.buildPasswords();
	static final List<String?> Texts = MockupMadeUp.buildTexts();
	static final List<String?> Months = MockupMadeUp.buildMonths();

	static List<(int, List<String?>)?> buildKindWords() {
		return <(int, List<String?>)?>[(5, <String?>["email", "e mail"]), (6, <String?>["phone", "mobile", "tel", "telephone"]), (16, <String?>["password"]), (4, <String?>["user", "username", "user name", "handle"]), (2, <String?>["first", "given", "firstname"]), (3, <String?>["last", "family", "surname", "lastname"]), (7, <String?>["company", "organisation", "organization", "team"]), (11, <String?>["url", "website", "web site", "link"]), (8, <String?>["address", "street"]), (9, <String?>["city"]), (10, <String?>["country"]), (12, <String?>["date", "due", "birthday"]), (14, <String?>["price", "amount", "total", "cost"]), (13, <String?>["count", "quantity", "age"]), (15, <String?>["status", "state"]), (17, <String?>["title", "subject", "description", "notes", "note", "message"]), (1, <String?>["name", "full name", "display name"])];
	}

	static List<String?> buildFirstNames() {
		return <String?>["Alex", "Sam", "Jordan", "Taylor", "Casey", "Riley", "Jamie", "Avery", "Quinn", "Drew", "Robin", "Charlie", "Emery", "Rowan", "Harper", "Elliot", "Finley", "Hayden", "Jesse", "Kai", "Logan", "Micah", "Noel", "Reese", "Sage", "Skyler", "Blair", "Dana", "Ellis", "Frankie", "Maya", "Liam", "Noah", "Emma", "Olivia", "Lucas", "Mia", "Ethan", "Ava", "Leo", "Zoe", "Omar", "Priya", "Chen", "Aisha", "Mateo", "Sofia", "Yuki", "Nina", "Ivan"];
	}

	static List<String?> buildLastNames() {
		return <String?>["Morgan", "Lee", "Patel", "Garcia", "Kim", "Nguyen", "Smith", "Johnson", "Brown", "Davis", "Miller", "Wilson", "Moore", "Clark", "Lewis", "Walker", "Hall", "Young", "Allen", "King", "Wright", "Scott", "Green", "Baker", "Adams", "Nelson", "Hill", "Campbell", "Mitchell", "Roberts", "Carter", "Phillips", "Evans", "Turner", "Torres", "Collins", "Edwards", "Stewart", "Flores", "Morris", "Murphy", "Rivera", "Cook", "Rogers", "Reed", "Bailey", "Bell", "Cooper", "Ward", "Fischer"];
	}

	static List<String?> buildCompanies() {
		return <String?>["Northwind Labs", "Bluefield Works", "Cedar Studio", "Harbor and Hill", "Lumen Supply", "Brightpath Goods", "Ironleaf Systems", "Quiet Fox Design", "Tidewater Group", "Maple Row Foods", "Copper Kettle Co", "Fieldstone Partners", "Kitebird Studio", "Oakmoss Works", "Red Lantern Labs", "Silverpine Labs", "Stonebridge Works", "Summit Row", "Westbay Tools", "Yellowfin Media"];
	}

	static List<String?> buildStreets() {
		return <String?>["Elm Street", "Oak Avenue", "Maple Road", "Cedar Lane", "Pine Street", "Birch Way", "Willow Court", "Harbor Road", "Mill Lane", "Park Avenue", "River Road", "Hill Street", "Station Road", "Church Lane", "Bridge Street", "Garden Way", "Orchard Road", "Lake Drive", "Meadow Lane", "Spring Street"];
	}

	static List<String?> buildCities() {
		return <String?>["Portland", "Austin", "Denver", "Leeds", "Bristol", "Lyon", "Porto", "Utrecht", "Ghent", "Turku", "Graz", "Bergen", "Malmo", "Cork", "Halifax", "Hobart", "Dunedin", "Kyoto", "Busan", "Tartu"];
	}

	static List<String?> buildCountries() {
		return <String?>["Canada", "Ireland", "Portugal", "Norway", "Finland", "Japan", "Chile", "Kenya", "Iceland", "Austria", "Belgium", "Denmark", "Estonia", "Ghana", "India", "Mexico", "Peru", "Spain", "Sweden", "Uruguay"];
	}

	static List<String?> buildAmounts() {
		return <String?>["\$1,204.00", "\$48.50", "\$320.00", "\$12.99", "\$2,750.00", "\$89.00", "\$640.25", "\$15.00", "\$1,080.00", "\$230.40", "\$5.75", "\$410.00", "\$3,199.00", "\$72.10", "\$960.00", "\$27.30", "\$1,500.00", "\$118.00", "\$64.95", "\$845.60"];
	}

	static List<String?> buildStatuses() {
		return <String?>["Active", "Pending", "Paused"];
	}

	static List<String?> buildPasswords() {
		return <String?>["maple-4821", "river-7350", "cedar-1964", "amber-5032", "stone-8817", "cloud-2409", "otter-6173", "frost-3586", "lemon-9241", "quill-0758", "tiger-4426", "brick-1395", "ocean-7062", "plume-5814", "grove-2637", "spark-9180", "delta-3471", "maize-6209", "comet-8543", "flint-0926"];
	}

	static List<String?> buildTexts() {
		return <String?>["Review the draft before Friday", "Send the notes to the team", "Plan the next release", "Update the welcome page", "Fix the sign in on mobile", "Book a room for the review", "Write the guide for new users", "Check the numbers for March", "Move the old files to the archive", "Ask for feedback on the design", "Clean up the test data", "Share the plan with the board", "Order new parts for the lab", "Call back about the invoice", "Draft the summer schedule", "Test the import on a large file", "Tidy the shared folder", "Prepare the slides for Monday", "Read the support tickets", "Sort the backlog by priority"];
	}

	static List<String?> buildMonths() {
		return <String?>["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
	}

	static int ofType(String? type) {
		return (type == "email") ? 5 : ((type == "tel") ? 6 : ((type == "number") ? 13 : ((type == "date") ? 12 : ((type == "password") ? 16 : ((type == "url") ? 11 : 0)))));
	}

	static int ofWords(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return 0;
		}
		int t19998_b = text_n + 2;
		StringBuffer words = (StringBuffer()..writeCharCode(32));
		int previous = 0;
		Uint16List t19999_a = text_a;
		int t20000_o = text_o;
		int t20001_n = text_n;
		for (int t20002_i = 0; t20002_i < t20001_n; t20002_i++) {
			int c = t19999_a[t20000_o + t20002_i];
			{
				if (!CharCategory.isLetterOrDigit(c)) {
					if (words.toString().codeUnitAt(words.length - 1) != 32) {
						(words..writeCharCode(32));
					}
				} else {
					if (CharIsAscii.isAsciiLetterUpper(c) && CharIsAscii.isAsciiLetterLower(previous)) {
						(words..writeCharCode(32));
					}
					(words..writeCharCode(InvariantCase.toLowerInvariantChar(c)));
				}
				previous = c;
			}
		}
		if (words.toString().codeUnitAt(words.length - 1) != 32) {
			(words..writeCharCode(32));
		}
		String spaced = words.toString();
		List<(int, List<String?>)?> t20003_l = MockupMadeUp.KindWords;
		int t20004_n = t20003_l.length;
		for (int t20005_i = 0; t20005_i < t20004_n; t20005_i++) {
			(int, List<String?>) t20006_e = t20003_l[t20005_i]!;
			int kind = t20006_e.$1;
			List<String?> names = t20006_e.$2;
			{
				List<String?> t20007_a = names!;
				int t20008_o = 0;
				int t20009_n = names!.length;
				for (int t20010_i = 0; t20010_i < t20009_n; t20010_i++) {
					String name = t20007_a[t20008_o + t20010_i]!;
					{
						if (MockupMadeUp.hasWord(spaced, name)) {
							return kind;
						}
					}
				}
			}
		}
		return 0;
	}

	static bool hasWord(String spaced, String name) {
		int at = spaced.indexOf(name);
		while (at >= 0) {
			if (((spaced.codeUnitAt(at - 1) == 32) && ((at + name.length) < spaced.length)) && (spaced.codeUnitAt(at + name.length) == 32)) {
				return true;
			}
			at = spaced.indexOf(name, at + 1);
		}
		return false;
	}

	static String field(Uint16List field_a, int field_o, int field_n, int person, int seed) {
		int kind = MockupMadeUp.ofWords(field_a, field_o, field_n);
		return (kind == 0) ? MockupMadeUp.unknown(MockupMadeUp.caption(field_a, field_o, field_n), person) : MockupMadeUp.value(kind, person, seed);
	}

	static String unknown(String label, int person) {
		return "${(label.length == 0) ? "Field" : label} ${person.toString()}";
	}

	static String caption(Uint16List field_a, int field_o, int field_n) {
		StringBuffer caption = StringBuffer();
		Uint16List t20011_a = field_a;
		int t20012_o = field_o;
		int t20013_n = field_n;
		for (int t20014_i = 0; t20014_i < t20013_n; t20014_i++) {
			int c = t20011_a[t20012_o + t20014_i];
			{
				(caption..writeCharCode((c == 95) ? 32 : c));
			}
		}
		String text = StringTrim.trimString(caption.toString());
		return (text.length == 0) ? text : "${String.fromCharCode(InvariantCase.toUpperInvariantChar(text.codeUnitAt(0)))}${text.substring(1, text.length)}";
	}

	static String value(int kind, int person, int seed) {
		String? first = MockupMadeUp.FirstNames[MockupMadeUp.index(person, seed, 7, 11, 0, MockupMadeUp.FirstNames.length)];
		String? last = MockupMadeUp.LastNames[MockupMadeUp.index(person, seed, 13, 3, 0, MockupMadeUp.LastNames.length)];
		int step = kind;
		return (kind == 1) ? "${first!} ${last!}" : ((kind == 2) ? first! : ((kind == 3) ? last! : ((kind == 4) ? MockupMadeUp.userName(first!, last!) : ((kind == 5) ? "${InvariantCase.toLowerInvariantString(first!)}.${InvariantCase.toLowerInvariantString(last!)}@example.com" : ((kind == 6) ? "+1 555 01${NumberFormat.toDecimal(MockupMadeUp.index(person, seed, 37, 53, 11, 100), 2)}" : ((kind == 7) ? MockupMadeUp.Companies[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Companies.length)]! : ((kind == 8) ? "${(1 + MockupMadeUp.index(person, seed, 29, 7, 11, 198)).toString()} ${MockupMadeUp.Streets[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Streets.length)]!}" : ((kind == 9) ? MockupMadeUp.Cities[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Cities.length)]! : ((kind == 10) ? MockupMadeUp.Countries[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Countries.length)]! : ((kind == 11) ? "https://example.com/${MockupMadeUp.userName(first!, last!)}" : ((kind == 12) ? "${MockupMadeUp.Months[MockupMadeUp.index(person, seed, 5, 7, 2, MockupMadeUp.Months.length)]!} ${(1 + MockupMadeUp.index(person, seed, 11, 5, 13, 28)).toString()}, 2027" : ((kind == 13) ? (1 + MockupMadeUp.index(person, seed, 17, 23, 41, 99)).toString() : ((kind == 14) ? MockupMadeUp.Amounts[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Amounts.length)]! : ((kind == 15) ? MockupMadeUp.Statuses[MockupMadeUp.index(person, seed, 1, 2, 0, MockupMadeUp.Statuses.length)]! : ((kind == 16) ? MockupMadeUp.Passwords[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Passwords.length)]! : ((kind == 17) ? MockupMadeUp.Texts[MockupMadeUp.index(person, seed, 7, 11, step, MockupMadeUp.Texts.length)]! : MockupMadeUp.unknown("", person)))))))))))))))));
	}

	static String userName(String first, String last) {
		return "${InvariantCase.toLowerInvariantString(first)}${String.fromCharCode(InvariantCase.toLowerInvariantChar(last.codeUnitAt(0)))}";
	}

	static int index(int person, int seed, int byPerson, int bySeed, int offset, int length) {
		return (((((((person - 1).remainder(length)) * byPerson) + (((seed - 1).remainder(length)) * bySeed)) + offset).remainder(length)) + length).remainder(length);
	}
}
