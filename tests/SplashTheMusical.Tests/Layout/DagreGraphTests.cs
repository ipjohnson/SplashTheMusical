using AwesomeAssertions;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Tests.Layout;

/// <summary>The graphlib port's iteration order, which follows JavaScript's object key order.</summary>
public class DagreGraphTests
{
	[Test]
	[Arguments("0", 0L)]
	[Arguments("17", 17L)]
	[Arguments("4294967294", 4294967294L)]
	[Arguments("4294967295", -1L)]
	[Arguments("017", -1L)]
	[Arguments("-1", -1L)]
	[Arguments("1.5", -1L)]
	[Arguments("", -1L)]
	[Arguments("a1", -1L)]
	public void ReadsArrayIndexKeys(string key, long expected) => Verify(JsKeys.ArrayIndex(key) == expected);

	[Test]
	public void ListsArrayIndexNamesFirstInNumericOrder()
	{
		var g = new Graph<object, object>();
		foreach (var name in new[] { "b", "10", "a", "2", "02" })
		{
			g.SetNode(name, new object());
		}

		Verify((Names(g, g.Nodes())).SequenceEqual(["2", "10", "b", "a", "02"]));
	}

	[Test]
	public void MovesANodeAddedAgainToTheEnd()
	{
		var g = new Graph<object, object>();
		foreach (var name in new[] { "a", "b", "c" })
		{
			g.SetNode(name, new object());
		}

		g.RemoveNode(g.NodeHandle("a"));
		g.SetNode("a", new object());

		Verify((Names(g, g.Nodes())).SequenceEqual(["b", "c", "a"]));
	}

	[Test]
	public void OrientsUndirectedEdgesByName()
	{
		var g = new Graph<object, object>(directed: false);
		var a = g.SetNode("a", new object());
		var b = g.SetNode("b", new object());
		var c = g.SetNode("c", new object());
		var one = g.SetNode("1", new object());

		var e = g.SetEdge(b, a, new object());
		g.SetEdge(b, c, new object());
		g.SetEdge(b, one, new object());

		Verify(g.EdgeV(e) == a);
		Verify(g.FindEdge(a, b) == e);
		Verify((Names(g, [.. g.Neighbors(b)])).SequenceEqual(["1", "a", "c"]));
	}

	[Test]
	public void AddsAParentListedAfterItsChildWithTheChild()
	{
		var g = DagreLayout.BuildLayoutGraph(new DagreInput(
			new(),
			[new("a", "C", 1, 1), new("b", null, 1, 1), new("C", null, 0, 0)],
			[]));

		Verify((Names(g, g.Nodes())).SequenceEqual(["a", "C", "b"]));
		Verify((Names(g, g.Children())).SequenceEqual(["b", "C"]));
		Verify((Names(g, g.Children(g.NodeHandle("C")))).SequenceEqual(["a"]));
	}

	[Test]
	public void KeepsTheOrderOfManyKeysAcrossRemovals()
	{
		var order = new KeyOrder();
		for (var key = 0; key < 40; key++)
		{
			order.Add(key, -1);
		}

		for (var key = 0; key < 40; key += 2)
		{
			order.Remove(key);
		}

		order.Add(0, -1);
		Verify(!(order.Add(1, -1)));

		var expected = Enumerable.Range(0, 40).Where(key => key % 2 == 1).Append(0).ToArray();
		Verify(order.ToArray().SequenceEqual(expected));
		Verify(order.First() == 1);
	}

	[Test]
	public void KeepsManyArrayIndexKeysInNumericOrderAcrossChanges()
	{
		var order = new KeyOrder();
		var expected = new List<(long Index, int Key)>();
		var others = new List<int>();
		var random = new Random(7);
		for (var step = 0; step < 400; step++)
		{
			var key = random.Next(200);
			var index = key % 3 == 0 ? -1 : key * 7L;
			if (random.Next(4) == 0)
			{
				order.Remove(key);
				expected.RemoveAll(entry => entry.Key == key);
				others.Remove(key);
			}
			else if (order.Add(key, index))
			{
				if (index >= 0)
				{
					expected.Add((index, key));
				}
				else
				{
					others.Add(key);
				}
			}

			// A snapshot after some steps makes the next one merge in only the keys added since.
			if (random.Next(5) == 0)
			{
				var keys = expected.OrderBy(entry => entry.Index).Select(entry => entry.Key).Concat(others).ToArray();
				Verify(order.ToArray().SequenceEqual(keys), $"step {step}");
				int[] walked = [.. order.Walk()];
				Verify(walked.SequenceEqual(keys), $"step {step}");
			}
		}
	}

	[Test]
	public void FailsALoopWhoseKeysChange()
	{
		var g = new Graph<object, object>();
		var a = g.SetNode("a", new object());
		var b = g.SetNode("b", new object());
		g.SetEdge(a, b, new object());

		Throws<InvalidOperationException>(() =>
		{
			foreach (var e in g.WalkEdges())
			{
				g.SetEdge(g.EdgeW(e), g.EdgeV(e), new object());
			}
		});
		Throws<InvalidOperationException>(() =>
		{
			foreach (var e in g.NodeEdges(a))
			{
				g.RemoveEdge(e);
			}
		});
	}

	[Test]
	public void FindsANodeAddedByHandleWhenAskedByName()
	{
		var g = new Graph<object, object>();
		var b = g.AddNode("b", -1, new object());
		var two = g.AddNode("2", 2, new object());
		var a = g.SetNode("a", new object());

		Verify(g.NodeHandle("b") == b);
		Verify(g.HasNode("2"));
		Verify(g.EnsureNode("2") == two);
		Verify((Names(g, g.Nodes())).SequenceEqual(["2", "b", "a"]));

		var c = g.AddNode("c", -1, new object());
		g.RemoveNode(c);
		Verify(!g.HasNode("c"));
		Verify(g.NodeHandle("a") == a);
	}

	[Test]
	public void EmptiesAHandleMapOnStart()
	{
		var map = new HandleMap().Start(4);
		map[1] = 7;
		Verify(map[1] == 7);
		Verify(map[2] == -1);

		map.Start(4);
		Verify(map[1] == -1);
		map.Start(100);
		Verify(map[99] == -1);
	}

	private static IEnumerable<string> Names<TNode, TEdge>(Graph<TNode, TEdge> g, int[] nodes)
		where TNode : class
		where TEdge : class => nodes.Select(g.Name);
}
