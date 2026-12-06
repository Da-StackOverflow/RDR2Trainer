using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;
using System.Runtime.CompilerServices;

namespace ScriptUI
{
	public static unsafe class Native
	{
		#region DLLImport

		private const string Library = "ScriptHookRDR2.dll";

		[DllImport(Library, EntryPoint = "?scriptWait@@YAXK@Z")]
		private static extern void scriptWait(uint time);

		[DllImport(Library, EntryPoint = "?nativeInit@@YAX_K@Z")]
		private static extern void nativeInit(ulong hash);
		[DllImport(Library, EntryPoint = "?nativePush64@@YAX_K@Z")]
		private static extern void nativePush64(ulong val);
		[DllImport(Library, EntryPoint = "?nativeCall@@YAPEA_KXZ")]
		private static extern ulong* nativeCall();

		// Returns pointer to global variable
		// make sure that you check game version before accessing globals because
		// ids may differ between patches
		[DllImport(Library, EntryPoint = "?getGlobalPtr@@YAPEA_KH@Z")]
		private static extern ulong* getGlobalPtr(int globalId);

		// Get entities from internal pools
		// return value represents filled array elements count
		// can be called only in the same thread as natives
		[DllImport(Library, EntryPoint = "?worldGetAllVehicles@@YAHPEAHH@Z")]
		private static extern int worldGetAllVehicles(int* arr, int arrSize);
		[DllImport(Library, EntryPoint = "?worldGetAllPeds@@YAHPEAHH@Z")]
		private static extern int worldGetAllPeds(int* arr, int arrSize);
		[DllImport(Library, EntryPoint = "?worldGetAllObjects@@YAHPEAHH@Z")]
		private static extern int worldGetAllObjects(int* arr, int arrSize);
		[DllImport(Library, EntryPoint = "?worldGetAllPickups@@YAHPEAHH@Z")]
		private static extern int worldGetAllPickups(int* arr, int arrSize);

		#endregion

		private static readonly delegate*<uint, void> _scriptWait = &scriptWait;
		private static readonly delegate*<ulong, void> _initFunc = &nativeInit;
		private static readonly delegate*<ulong, void> _pushArg = &nativePush64;
		private static readonly delegate*<ulong*> _invoke = &nativeCall;
		private static readonly delegate*<int, ulong*> _getGlobalPtr = &getGlobalPtr;
		private static readonly delegate*<int*, int, int> _worldGetAllVehicles = &worldGetAllVehicles;
		private static readonly delegate*<int*, int, int> _worldGetAllPeds = &worldGetAllPeds;
		private static readonly delegate*<int*, int, int> _worldGetAllObjects = &worldGetAllObjects;
		private static readonly delegate*<int*, int, int> _worldGetAllPickups = &worldGetAllPickups;
		
		internal static void Sleep(uint time)
		{
			_scriptWait(time);
		}

		internal static ulong VarString(byte* text)
		{
			_initFunc(0xFA925AC00EB830B9);
			_pushArg(10);
			_pushArg(V(GetBytePtr("LITERAL_STRING")));
			_pushArg(V(text));
			return *_invoke();
		}

		private static readonly Dictionary<string, int> _stringPool = [];
		private static readonly Encoding _encoding = Encoding.UTF8;

		private static IntPtr _buffer = IntPtr.Zero;
		private static int _bufferSize;
		private static int _bufferPosition;

		internal static void Release()
		{
			FreeBuffer();
		}

		private static byte* GetBytePtr(int position)
		{
			if (_bufferSize == 0)
			{
				return null;
			}
			return (byte*)_buffer.ToPointer() + position;
		}

		private static void CreateNewBuffer()
		{
			if(_buffer != IntPtr.Zero)
			{
				_bufferSize *= 2;
				var newBuffer = Marshal.AllocHGlobal(_bufferSize);
				var oldP = (byte*)_buffer.ToPointer();
				var newP = (byte*)newBuffer.ToPointer();
				for (var i = 0; i < _bufferPosition; i++)
				{
					*newP++ = *oldP++;
				}
				Marshal.FreeHGlobal(_buffer);
				_buffer = newBuffer;
				
			}
			else
			{
				_bufferSize = 20480;
				_buffer = Marshal.AllocHGlobal(_bufferSize);
				_bufferPosition = 0;
				_stringPool.Clear();
			}
		}

		internal static void FreeBuffer()
		{
			if (_buffer == IntPtr.Zero)
			{
				return;
			}
			Marshal.FreeHGlobal(_buffer);
			_buffer = IntPtr.Zero;
			_bufferSize = 0;
			_bufferPosition = 0;
		}

		private static int StoreBytes(byte[] bytes)
		{
			if (_buffer == IntPtr.Zero)
			{
				CreateNewBuffer();
			}
			if (_bufferPosition + bytes.Length >= _bufferSize)
			{
				CreateNewBuffer();
			}
			var p = (byte*)_buffer.ToPointer();
			for (var i = 0; i < bytes.Length; i++)
			{
				*(p + _bufferPosition + i) = bytes[i];
			}
			var result = _bufferPosition;
			_bufferPosition += bytes.Length;
			return result;
		}

		internal static byte* GetBytePtr(string s)
		{
			if (_stringPool.TryGetValue(s, out var offset))
			{
				return GetBytePtr(offset);
			}

			offset = StoreBytes(_encoding.GetBytes($"{s}\0"));
			if (offset < 0)
			{
				return null;
			}

			_stringPool.Add(s, offset);
			return GetBytePtr(offset);
		}

		public static ulong* GetGlobalPtr(int globalId)
		{
			return _getGlobalPtr(globalId);
		}
		
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int WorldGetAllVehicles(int* arr, int arrSize)
		{
			return _worldGetAllVehicles(arr, arrSize);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int WorldGetAllPeds(int* arr, int arrSize)
		{
			return _worldGetAllPeds(arr, arrSize);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int WorldGetAllObjects(int* arr, int arrSize)
		{
			return _worldGetAllObjects(arr, arrSize);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int WorldGetAllPickups(int* arr, int arrSize)
		{
			return _worldGetAllPickups(arr, arrSize);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ulong V(void* ptr)
		{
			return (ulong)ptr;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ulong V<T>(T value) where T : unmanaged
		{
			return *(ulong*)&value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static ulong V(string value, bool showAtScreen = false)
		{
			// RDR2 on-screen text natives require MISC::VAR_STRING; other natives take raw C strings.
			return showAtScreen ? VarString(GetBytePtr(value)) : V(GetBytePtr(value));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void Invoke(ulong function, params ulong[] args)
		{
			_initFunc(function);
			foreach (var t in args)
			{
				_pushArg(t);
			}
			_invoke();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static T* PInvoke<T>(ulong function, params ulong[] args) where T : unmanaged
		{
			_initFunc(function);
			foreach (var t in args)
			{
				_pushArg(t);
			}
			return (T*)_invoke();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static T Invoke<T>(ulong function, params ulong[] args) where T : unmanaged
		{
			return *PInvoke<T>(function, args);
		}
	}
}
