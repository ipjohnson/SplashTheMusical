using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SplashTheMusical.Native;

/// <summary>
/// The functions of <c>bindings/c/stm.h</c>, which gives their contract. No exception leaves one, because an unhandled
/// exception here ends the host's process.
/// </summary>
internal static unsafe class Exports
{
	/// <summary>It goes up when a function or a struct of <c>stm.h</c> changes so that an old caller breaks.</summary>
	private const int AbiVersion = 1;

	[StructLayout(LayoutKind.Sequential)]
	internal struct Buffer
	{
		public byte* Data;

		public nuint Length;
	}

	[UnmanagedCallersOnly(EntryPoint = "stm_abi_version", CallConvs = [typeof(CallConvCdecl)])]
	public static int GetAbiVersion() => AbiVersion;

	/// <summary>The bytes of a <c>u8</c> literal end with a zero and never move.</summary>
	[UnmanagedCallersOnly(EntryPoint = "stm_version", CallConvs = [typeof(CallConvCdecl)])]
	public static byte* GetVersion() => (byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(StmVersion.Utf8));

	[UnmanagedCallersOnly(EntryPoint = "stm_render", CallConvs = [typeof(CallConvCdecl)])]
	public static int Render(byte* source, nuint sourceLength, byte* options, nuint optionsLength, Buffer* svg, Buffer* report)
	{
		if (svg is not null)
		{
			*svg = default;
		}

		if (report is not null)
		{
			*report = default;
		}

		try
		{
			var outcome = svg is null || !IsText(source, sourceLength) || !IsText(options, optionsLength)
				? NativeRenderer.Failed(RenderStatus.ArgumentError, "A pointer is null, or a length is past 2,147,483,647.", [])
				: NativeRenderer.Render(new ReadOnlySpan<byte>(source, (int)sourceLength), new ReadOnlySpan<byte>(options, (int)optionsLength));
			if (report is not null)
			{
				*report = Copy(outcome.Report.Span);
			}

			if (outcome.Status == RenderStatus.Drawn)
			{
				*svg = Copy(outcome.Svg.Span);
			}

			return (int)outcome.Status;
		}
		catch (Exception)
		{
			return (int)RenderStatus.InternalError;
		}
	}

	[UnmanagedCallersOnly(EntryPoint = "stm_free", CallConvs = [typeof(CallConvCdecl)])]
	public static void Free(Buffer* buffer)
	{
		if (buffer is not null)
		{
			NativeMemory.Free(buffer->Data);
			*buffer = default;
		}
	}

	private static bool IsText(byte* data, nuint length) => length <= int.MaxValue && (data is not null || length == 0);

	/// <summary>The text with a zero after it, which the length does not count.</summary>
	private static Buffer Copy(ReadOnlySpan<byte> text)
	{
		var data = (byte*)NativeMemory.Alloc((nuint)text.Length + 1);
		text.CopyTo(new Span<byte>(data, text.Length));
		data[text.Length] = 0;
		return new Buffer { Data = data, Length = (nuint)text.Length };
	}
}
