namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A diagram of each type of <see cref="NestedNoteParts"/> in the writer's own form, with notes above its statements.</summary>
public static class NestedNoteSources
{
	public static string[] Types { get; } = ["kanban", "mindmap", "treeView", "ishikawa", "eventmodeling", "zenuml"];

	public static string Of(string type) => type switch
	{
		"kanban" => Kanban,
		"mindmap" => Mindmap,
		"treeView" => TreeView,
		"ishikawa" => Ishikawa,
		"eventmodeling" => EventModeling,
		_ => ZenUml,
	};

	/// <summary>The source without its annotations.</summary>
	public static string Plain(string type) => WithoutAnnotations(Of(type));

	public static string WithoutAnnotations(string source) =>
		string.Join('\n', source.Split('\n').Where(line => !line.TrimStart().StartsWith("%% @", StringComparison.Ordinal)));

	private const string Kanban = """
		%% @note The board is wiped on Sunday
		kanban
		  %% @note Nothing here has a baker yet
		  todo[To do]
		    %% @note Ask the mill first
		    %% @note Twelve sacks: no more
		    flour[Order flour]
		    [Clean the oven]
		    ::icon(mdi mdi-broom)
		  doing[In the oven]
		    %% @note The oven is full at six
		    rye[Rye loaf]@{ ticket: "BR-7", priority: "High" }
		  done[Sold]
		    %% @note Done twice a week
		    [Clean the oven]

		""";

	private const string Mindmap = """
		%% @note Every loaf of the shop
		mindmap
		  %% @note A loaf needs a day
		  root((Loaf))
		    %% @note Grown within ten miles
		    Flour
		      Rye
		      %% @note Milled on Tuesdays
		      [Wheat]
		    Water
		      %% @note Never above 30 degrees
		      ))Warm((
		    %% @note Fed each morning
		    %% @note Older: than the shop
		    )Starter(
		    Salt
		    :::small

		""";

	private const string TreeView = """
		%% @note The shop's own files
		treeView-beta
		title Recipes
		%% @note Every recipe of the shop
		recipes/
		    %% @note Kept cold
		    rye.md ## Three days
		    wheat.md
		    old/
		        %% @note From the last baker
		        %% @note Nobody: can read it
		        spelt.md

		""";

	private const string Ishikawa = """
		%% @note Counted in May
		ishikawa-beta
		  %% @note Five loaves of the last forty
		  Loaves too flat
		  %% @note Checked with a second scale
		  Oven
		    Door leaks
		    %% @note The thermometer is old
		    Runs cold
		  Flour
		    %% @note Since the new mill
		    %% @note Less: than twelve percent
		    Too little protein

		""";

	private const string EventModeling = """
		%% @note One week of orders
		eventmodeling
		    %% @note Sold only on market days
		    entity Loaf
		    entity Order
		    %% @note The customer picks the loaf
		    tf 01 ui OrderForm
		    tf 02 cmd PlaceOrder ->> 01
		    %% @note Kept for a year
		    %% @note Read: by the till
		    tf 03 evt Order ->> 02 [[order]]
		    rf 04 rmo OpenOrders
		    %% @note The fields of the form
		    data order {
		  "loaf": "rye"
		}
		    %% @note Asked at the till
		    note 02 {
		Asks the oven
		}
		    %% @note The rule of the shop
		    gwt 02
		        given
		            evt Loaf
		        then
		            evt Order

		""";

	private const string ZenUml = """
		%% @note One order of the morning
		zenuml
		  title The order of a loaf
		  %% @note Pays when the loaf is ready
		  @Actor Customer
		  %% @note The front room
		  group Shop {
		    %% @note Open from six
		    Till
		    Oven
		  }
		  %% @note Most orders come before eight
		  // rings the bell
		  Customer->Till.order(loaf) {
		    %% @note Skipped when one is left
		    if(none left) {
		      %% @note Forty minutes
		      %% @note Longer: on Monday
		      loaf = Oven.bake()
		    } else {
		      Till: count again
		    }
		    %% @note Still warm
		    return loaf
		  }
		  %% @note The shop closes here
		  == closed ==

		""";
}
