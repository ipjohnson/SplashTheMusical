namespace SplashTheMusical.Tests.Figure;

/// <summary>The sources that <see cref="FigurePlacesTests"/> places: the two life cycles of the design, and small ones made for a rule.</summary>
internal static class FigurePlacesSources
{
	public const string PullRequest = """
		figure Life cycle of a pull request
		subtitle: A repository with required checks and a merge queue.

		role work = active: something runs
		role decision = ask: waits on a person
		mark runner: Uses a CI runner
		point: rules are checked

		path: From draft to merged
		  draft: Not ready. No reviewer is asked yet.
		  > marked ready
		  checks [work, runner]: The required checks run on the head commit.
		  > checks passed
		  review [decision]: A reviewer approves or asks for changes.
		  > approved > (merge rules)
		  queued: Waits in the merge queue for its turn.
		  > its turn
		  merging [work, runner]: The queue tests it on the tip of main.
		  > passed on main's tip
		  merged [end]: main holds the change.

		left:
		  changes-requested: Back with the author, who pushes a fix.
		  conflicted: main moved, and the branch no longer merges. The author rebases.
		  review -> changes-requested: changes requested
		  (merge rules) -> review: another approval is needed
		  fail queued -> conflicted: main moved
		  changes-requested, conflicted -> checks: a new push runs the checks again

		right:
		  failing [decision]: A required check failed. The author reruns the job or pushes a fix.
		  closed [end]: Closed without a merge.
		  fail join -> failing
		    checks: check failed
		    merging: failed in the queue
		  failing -> checks: rerun, new push
		  any -> closed: close

		notes:
		  A push to the branch in any state starts the checks again and drops the approvals of the older head.
		  The queue tests each pull request on top of the ones ahead of it.
		  Who may approve and which checks are required are the branch's rules, which the point reads.
		""";

	public const string OnlineOrder = """
		figure Life cycle of an online order
		subtitle: A shop that sends parcels with one carrier and takes goods back for 30 days.

		role work = active: someone works on the order
		role decision = ask: waits on a person
		role stopped = muted: ended with the money back or without a payment
		role end: ended as the customer wanted
		mark stock: Holds the goods in stock
		point: a rule decides

		row: From a visit to an order
		  Visit: Looks at the goods. Nothing is reserved.
		  Basket: Keeps a choice for 14 days.
		  Checkout: Asks for an address and a card.
		  Order: The part this figure follows.
		  note: A visitor may leave at each of the first three. There is no order then, and nothing to cancel.

		path: An order, state by state
		  placed: The shop has the order and asks the bank for the money.
		  > the bank answers > (payment check)
		  paid [stock]: The goods are reserved for this order.
		  > a picker is free
		  picking [work, stock]: Someone fetches the goods from the shelves.
		  > all goods are found
		  packed + labelled [stock]: The parcel is closed and has the carrier's number on it.
		  > the carrier's daily round
		  handed over: The carrier has the parcel. The shop can no longer change it.
		  > first scan
		  on the road: It goes from depot to depot, with a scan at each.
		  > at the last depot > (address check)
		  carried [work]: A driver has it in the van.
		  > the customer signs
		  delivered: The customer may send it back for 30 days.
		  > 30 days pass
		  kept [end]: The order is over.

		left:
		  restock [stock]: Waits for the next delivery to the shop, for 5 days at most.
		  substitute [decision, stock]: The customer is asked whether a similar product will do.
		  second try: The driver comes again on the next working day.
		  parcel shop [decision]: The parcel lies there for 7 days, and the customer fetches it.

		  picking -> restock, substitute: goods are missing
		  restock, substitute -> picking: the goods are there, or the customer agrees
		  carried <-> second try: no one is home
		  fail (address check) -> parcel shop: no such door
		  second try -> parcel shop: no one again
		  parcel shop -> delivered: fetched

		right:
		  payment problem [decision]: The page asks for another card and keeps the basket for an hour.
		  support case [decision]: Someone at the shop decides what happens to the parcel.
		    Comes from: a parcel that is late, lost or damaged
		    Leaves to: a second parcel from the shelves, or the money back
		    Takes: one working day for most, and 10 days when the carrier searches
		    note: The customer gets one name to write to until the case is closed.
		  lost: The carrier has stopped searching and pays the shop.
		  returning [work]: The goods are on their way back and are checked when they arrive.
		  refunded [end, stopped]: The customer has the money back.
		  cancelled [end, stopped]: No goods were sent.

		  fail (payment check) -> payment problem: declined
		  act payment problem -> (payment check): another card
		  fail join -> support case: someone has to look
		    handed over: not scanned for 2 days
		    on the road: not scanned for 5 days
		    carried: damaged
		    -> lost: not found in 10 days
		  act support case -> picking: send it again
		  delivered -> returning: sent back
		  lost, returning -> refunded: money back
		  act support case -> refunded: money back
		  placed, paid, picking, restock, substitute, payment problem -> cancelled: the customer cancels

		notes:
		  Why the goods are held so early: They are reserved when the money is there, and not when the order is placed. A declined card never empties a shelf.
		  The two checks: Each point reads a rule and takes no time. A person sees an order only when a rule says no.
		  A cancel after the parcel is handed over is a return.

		source: The shop's terms of sale, and the carrier's list of scan codes. Both are made up for this figure.
		leftout: An order in several parcels. Each parcel would have the states from picking on for itself.
		""";

	public const string TenRows = """
		figure A parcel locker
		path:
		  filled: The driver leaves a parcel.
		  > a code is sent
		  waiting: The parcel waits for its owner.
		  > the owner comes
		  empty [end]: The door is open.
		right:
		  service desk: Someone looks at the locker.
		    Opens: at eight
		    Closes: at six
		    Takes: one day for most parcels, and three when the owner has no code any more
		    Needs: the number of the parcel
		    Costs: nothing
		    Calls: the driver
		    Writes: to the owner
		    Keeps: the parcel for 7 days
		    Moves: the parcel to a shop
		    Ends: with a signature
		  waiting -> service desk: no code
		""";

	public const string BothSidesOfAPoint = """
		figure A form at a counter
		path:
		  handed in: The form is on the counter.
		  > someone reads it from the first page to the last one > (is every field of the form filled in)
		  stamped [end]: The form is done.
		left:
		  incomplete: A field is empty.
		  (is every field of the form filled in) -> incomplete: a field is empty
		right:
		  refused [end]: It is the wrong form.
		  (is every field of the form filled in) -> refused: wrong form
		""";

	public const string NoSides = "figure A walk\npath:\n  home: It starts here.\n  park: It ends here.\n";

	public const string Foot = """
		figure A loan
		path:
		  asked: Someone wants a book.
		  lent: The book is out.
		  back: The book is on its shelf.
		  closed: Nothing is owed.
		right:
		  lost [end]: It is gone.
		  sold [end]: It is paid.
		  kept aside: A reader asked for it.
		    Until: the end of the week
		  any -> lost: lose it
		""";

	/// <summary>A path of a number of blocks with a block at a side for every third.</summary>
	public static string Long(int count)
	{
		var path = string.Concat(Enumerable.Range(1, count).Select(i => $"  state {i}: What happens in state {i} takes a sentence that wraps to a second line.\n  > event {i}\n"));
		var left = string.Concat(Enumerable.Range(1, count).Where(i => i % 3 == 0).Select(i => $"  wait {i}: It comes back.\n  state {i} -> wait {i}: paused\n  wait {i} -> state 1: again\n"));
		return $"figure Long\npath:\n{path[..path.LastIndexOf("  >", StringComparison.Ordinal)]}left:\n{left}";
	}

	/// <summary>The source with its path along a row.</summary>
	public static string ToTheRight(string source) => source.Insert(source.IndexOf("\npath:", StringComparison.Ordinal), "\ndirection: right");
}
