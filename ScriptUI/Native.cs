using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System;

namespace ScriptUI
{
	public unsafe static class Native
	{
		#region DLLImport

		private const string Libiary = "ScriptHookRDR2.dll";

		[DllImport(Libiary, EntryPoint = "?scriptWait@@YAXK@Z")]
		private static extern void scriptWait(uint time);

		[DllImport(Libiary, EntryPoint = "?nativeInit@@YAX_K@Z")]
		private static extern void nativeInit(ulong hash);
		[DllImport(Libiary, EntryPoint = "?nativePush64@@YAX_K@Z")]
		private static extern void nativePush64(ulong val);
		[DllImport(Libiary, EntryPoint = "?nativeCall@@YAPEA_KXZ")]
		private static extern ulong* nativeCall();

		// Returns pointer to global variable
		// make sure that you check game version before accessing globals because
		// ids may differ between patches
		[DllImport(Libiary, EntryPoint = "getGlobalPtr@@YAPEA_KH@Z")]
		private static extern ulong* getGlobalPtr(int globalId);

		// Get entities from internal pools
		// return value represents filled array elements count
		// can be called only in the same thread as natives
		[DllImport(Libiary, EntryPoint = "?worldGetAllVehicles@@YAHPEAHH@Z")]
		private static extern int worldGetAllVehicles(int* arr, int arrSize);
		[DllImport(Libiary, EntryPoint = "?worldGetAllPeds@@YAHPEAHH@Z")]
		private static extern int worldGetAllPeds(int* arr, int arrSize);
		[DllImport(Libiary, EntryPoint = "?worldGetAllObjects@@YAHPEAHH@Z")]
		private static extern int worldGetAllObjects(int* arr, int arrSize);
		[DllImport(Libiary, EntryPoint = "?worldGetAllPickups@@YAHPEAHH@Z")]
		private static extern int worldGetAllPickups(int* arr, int arrSize);

		#endregion

		private delegate void DThreadSleep(uint time);
		private delegate void DInitFunc(ulong hash);
		private delegate void DPushArg(ulong val);
		private delegate ulong* DInvoke();
		private delegate ulong* DGetGamePtr(int globalId);
		private delegate int DWorldGetAllVehicles(int* arr, int arrSize);
		private delegate int DWorldGetAllPeds(int* arr, int arrSize);
		private delegate int DWorldGetAllObjects(int* arr, int arrSize);
		private delegate int DWorldGetAllPickups(int* arr, int arrSize);

		private static Action<uint> _ThreadSleep;
		private static Action<ulong> _InitFunc;
		private static Action<ulong> _PushArg;
		private static DInvoke _Invoke;
		private static DGetGamePtr _GetGamePtr;
		private static DWorldGetAllVehicles _WorldGetAllVehicles;
		private static DWorldGetAllPeds _WorldGetAllPeds;
		private static DWorldGetAllObjects _WorldGetAllObjects;
		private static DWorldGetAllPickups _WorldGetAllPickups;

		static Native()
		{
			_ThreadSleep += scriptWait;
			_InitFunc += nativeInit;
			_PushArg += nativePush64;
			_Invoke += nativeCall;
			_GetGamePtr += getGlobalPtr;
			_WorldGetAllVehicles += worldGetAllVehicles;
			_WorldGetAllPeds += worldGetAllPeds;
			_WorldGetAllObjects += worldGetAllObjects;
			_WorldGetAllPickups += worldGetAllPickups;
		}

		internal static void Sleep(uint time)
		{
			_ThreadSleep(time);
		}

		internal static ulong VarString(byte* text)
		{
			nativeInit(0xFA925AC00EB830B9);
			nativePush64(10);
			nativePush64(V("LITERAL_STRING"));
			nativePush64(V(text));
			return *nativeCall();
		}

		private static readonly Dictionary<string, int> _stringPool = [];
		private static readonly Encoding _encoding = Encoding.UTF8;

		private static IntPtr _buffer = IntPtr.Zero;
		private static int _bufferSize;
		private static int _bufferPosition;

		internal static void Release()
		{
			FreeBuffer();
			_ThreadSleep -= scriptWait;
			_InitFunc -= nativeInit;
			_PushArg -= nativePush64;
			_Invoke -= nativeCall;
			_GetGamePtr -= getGlobalPtr;
			_WorldGetAllVehicles -= worldGetAllVehicles;
			_WorldGetAllPeds -= worldGetAllPeds;
			_WorldGetAllObjects -= worldGetAllObjects;
			_WorldGetAllPickups -= worldGetAllPickups;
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
				for (int i = 0; i < _bufferPosition; i++)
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
				var ptr = (byte*)_buffer.ToPointer();
				var bytes = _encoding.GetBytes("LITERAL_STRING\0");
				for (int i = 0; i < bytes.Length; i++)
				{
					*ptr++ = bytes[i];
					++_bufferPosition;
				}
			}
		}

		internal static void FreeBuffer()
		{
			if(_buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(_buffer);
				_buffer = IntPtr.Zero;
				_bufferSize = 0;
				_bufferPosition = 0;
			}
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
			for (int i = 0; i < bytes.Length; i++)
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
				return default;
			}

			_stringPool.Add(s, offset);
			return GetBytePtr(offset);
		}

		public static ulong* GetGlobalPtr(int globalId)
		{
			return _GetGamePtr(globalId);
		}

		internal static ulong V(void* ptr)
		{
			return (ulong)ptr;
		}

		internal static ulong V<T>(T value) where T : unmanaged
		{
			return *(ulong*)&value;
		}

		internal static ulong V(string value, bool draw = false)
		{
			if (draw)
			{
				return V(GetBytePtr(value));
			}
			return VarString(GetBytePtr(value));
		}

		internal static void Invoke(ulong function, params ulong[] args)
		{
			_InitFunc(function);
			for (int i = 0; i < args.Length; i++)
			{
				_PushArg(args[i]);
			}
			_Invoke();
		}

		internal static T* PInvoke<T>(ulong function, params ulong[] args) where T : unmanaged
		{
			_InitFunc(function);
			for (int i = 0; i < args.Length; i++)
			{
				_PushArg(args[i]);
			}
			return (T*)_Invoke();
		}

		internal static T Invoke<T>(ulong function, params ulong[] args) where T : unmanaged
		{
			return *PInvoke<T>(function, args);
		}
	}
}
