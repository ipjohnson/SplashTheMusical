using System.Reflection;
using System.Runtime.CompilerServices;

namespace SplashTheMusical.Tests.Memory;

/// <summary>
/// The objects a set of roots keeps alive, found by walking their fields, and an estimate of their bytes on a 64-bit
/// runtime: a 16-byte header, the fields rounded up to 8 bytes, and at least 24 bytes an object.
/// </summary>
/// <remarks>
/// Objects every render shares whatever its styles are left out: types, delegates, interned strings, which are the
/// literals of the code, and the objects <paramref name="isShared"/> names, such as the modules and the theme provider.
/// </remarks>
internal sealed class RetainedSize(Func<object, bool> isShared)
{
	private static readonly Dictionary<Type, FieldInfo[]> Fields = [];

	private readonly Dictionary<object, long> _sizes = new(ReferenceEqualityComparer.Instance);

	/// <summary>The objects the roots reach, each with its bytes.</summary>
	public Dictionary<object, long> Reach(IEnumerable<object> roots)
	{
		var seen = new Dictionary<object, long>(ReferenceEqualityComparer.Instance);
		var stack = new Stack<object>(roots);
		while (stack.TryPop(out var item))
		{
			if (seen.ContainsKey(item) || Skipped(item))
			{
				continue;
			}

			seen[item] = Size(item);
			foreach (var child in Children(item))
			{
				stack.Push(child);
			}
		}

		return seen;
	}

	private bool Skipped(object item) =>
		item is Type or Delegate or Pointer or MemberInfo or System.Reflection.Assembly
		|| (item is string text && ReferenceEquals(string.IsInterned(text), text))
		|| isShared(item);

	private long Size(object item)
	{
		if (_sizes.TryGetValue(item, out var known))
		{
			return known;
		}

		long size;
		if (item is string text)
		{
			size = Round(22 + (2L * text.Length));
		}
		else if (item is Array array)
		{
			var element = array.GetType().GetElementType()!;
			size = Round(24 + (array.LongLength * SlotSize(element)));
		}
		else
		{
			size = Math.Max(24, Round(16 + FieldsSize(item.GetType())));
		}

		_sizes[item] = size;
		return size;
	}

	private static long Round(long bytes) => (bytes + 7) & ~7L;

	private static long SlotSize(Type type) =>
		!type.IsValueType ? 8
		: type.IsPrimitive || type.IsEnum ? Marshal(type)
		: Round(FieldsSize(type));

	private static long FieldsSize(Type type)
	{
		long total = 0;
		foreach (var field in FieldsOf(type))
		{
			total += SlotSize(field.FieldType);
		}

		return total;
	}

	private static long Marshal(Type type)
	{
		var primitive = type.IsEnum ? Enum.GetUnderlyingType(type) : type;
		return primitive == typeof(bool) || primitive == typeof(byte) || primitive == typeof(sbyte) ? 1
			: primitive == typeof(char) || primitive == typeof(short) || primitive == typeof(ushort) ? 2
			: primitive == typeof(int) || primitive == typeof(uint) || primitive == typeof(float) ? 4
			: 8;
	}

	private static FieldInfo[] FieldsOf(Type type)
	{
		lock (Fields)
		{
			if (Fields.TryGetValue(type, out var known))
			{
				return known;
			}

			var fields = new List<FieldInfo>();
			for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
			{
				fields.AddRange(current.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly));
			}

			return Fields[type] = [.. fields];
		}
	}

	private static IEnumerable<object> Children(object item)
	{
		if (item is string)
		{
			yield break;
		}

		if (item is Array array)
		{
			var element = array.GetType().GetElementType()!;
			if (element.IsPrimitive || element.IsEnum || element.IsPointer)
			{
				yield break;
			}

			foreach (var value in array)
			{
				if (value is null)
				{
					continue;
				}

				if (element.IsValueType)
				{
					foreach (var inner in ValueChildren(value))
					{
						yield return inner;
					}
				}
				else
				{
					yield return value;
				}
			}

			yield break;
		}

		foreach (var inner in ValueChildren(item))
		{
			yield return inner;
		}
	}

	// The references in the fields of an object or a boxed struct, with structs walked in place.
	private static IEnumerable<object> ValueChildren(object item)
	{
		foreach (var field in FieldsOf(item.GetType()))
		{
			var type = field.FieldType;
			if (type.IsPrimitive || type.IsEnum || type.IsPointer || type == typeof(IntPtr) || type == typeof(UIntPtr) || type.IsByRefLike)
			{
				continue;
			}

			var value = field.GetValue(item);
			if (value is null)
			{
				continue;
			}

			if (type.IsValueType)
			{
				foreach (var inner in ValueChildren(value))
				{
					yield return inner;
				}
			}
			else
			{
				yield return value;
			}
		}
	}
}
