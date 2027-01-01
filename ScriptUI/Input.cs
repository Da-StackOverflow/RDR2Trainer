using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ScriptUI;

public static class Input
{
	private const int KeyCount = 256;
	private const long MaxDownMs = 5000;
	private const int VkShift = 0x10;
	private const int VkNumLock = 0x90;

	private static readonly bool[] _keyStates = new bool[KeyCount];
	private static readonly long[] _keyTimes = new long[KeyCount];

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern short GetKeyState(int vKey);

	static Input()
	{
		for (int i = 0; i < KeyCount; i++)
		{
			_keyStates[i] = false;
			_keyTimes[i] = 0;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void OnKeyDown(uint key)
	{
		if (key >= KeyCount)
		{
			return;
		}
		_keyStates[key] = true;
		_keyTimes[key] = Time.Now;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void OnKeyUp(uint key)
	{
		if (key >= KeyCount)
		{
			return;
		}
		_keyStates[key] = false;
	}

	// Drop keys whose key-up was missed. Arrow keys are force-cleared after
	// MaxDownMs because Shift+numpad can leave GetAsyncKeyState(VK_UP/DOWN/...)
	// stuck down even after the physical key is released.
	public static void Sync()
	{
		long now = Time.Now;
		for (uint key = 1; key < KeyCount; key++)
		{
			if (!_keyStates[key])
			{
				continue;
			}

			bool timedOut = now > _keyTimes[key] + MaxDownMs;
			if (IsArrowKey(key))
			{
				if (timedOut || !AsyncDown(key))
				{
					_keyStates[key] = false;
				}
				continue;
			}

			if (!HardwareDown(key))
			{
				_keyStates[key] = false;
				continue;
			}
			if (timedOut)
			{
				_keyTimes[key] = now;
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsKeyDown(KeyCode keyCode)
	{
		uint key = (uint)keyCode;
		if (key >= KeyCount || !_keyStates[key])
		{
			return false;
		}
		if (Time.Now <= _keyTimes[key] + MaxDownMs)
		{
			return true;
		}
		if (!IsArrowKey(key) && HardwareDown(key))
		{
			_keyTimes[key] = Time.Now;
			return true;
		}
		_keyStates[key] = false;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool AsyncDown(uint key)
	{
		return (GetAsyncKeyState((int)key) & 0x8000) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool IsArrowKey(uint key)
	{
		return key >= 0x25 && key <= 0x28;
	}

	private static bool ShiftDown()
	{
		return AsyncDown(VkShift) || AsyncDown(0xA0) || AsyncDown(0xA1);
	}

	private static bool NumLockOn()
	{
		return (GetKeyState(VkNumLock) & 1) != 0;
	}

	// NumLock on + Shift, or NumLock off without Shift: numpad digits act as navigation.
	private static bool NumpadSendsNavigation()
	{
		return NumLockOn() == ShiftDown();
	}

	private static bool HardwareDown(uint key)
	{
		if (AsyncDown(key))
		{
			return true;
		}
		if (!NumpadSendsNavigation())
		{
			return false;
		}
		int alias = NumLockOffAlias(key);
		return alias != 0 && AsyncDown((uint)alias);
	}

	private static int NumLockOffAlias(uint key)
	{
		switch (key)
		{
			case 0x60: return 0x2D; // Num0 / Insert
			case 0x61: return 0x23; // Num1 / End
			case 0x62: return 0x28; // Num2 / Down
			case 0x63: return 0x22; // Num3 / PageDown
			case 0x64: return 0x25; // Num4 / Left
			case 0x65: return 0x0C; // Num5 / Clear
			case 0x66: return 0x27; // Num6 / Right
			case 0x67: return 0x24; // Num7 / Home
			case 0x68: return 0x26; // Num8 / Up
			case 0x69: return 0x21; // Num9 / PageUp
			case 0x6E: return 0x2E; // Decimal / Delete
			default: return 0;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsAccept()
	{
		return IsKeyDown(KeyCode.Num5) || IsKeyDown(KeyCode.Return);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsBack()
	{
		return IsKeyDown(KeyCode.Num0) || IsKeyDown(KeyCode.Back);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsUp()
	{
		return IsKeyDown(KeyCode.Num8) || IsKeyDown(KeyCode.Up);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsDown()
	{
		return IsKeyDown(KeyCode.Num2) || IsKeyDown(KeyCode.Down);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsLeft()
	{
		return IsKeyDown(KeyCode.Num4) || IsKeyDown(KeyCode.Left);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsRight()
	{
		return IsKeyDown(KeyCode.Num6) || IsKeyDown(KeyCode.Right);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsShift()
	{
		return IsKeyDown(KeyCode.Shift);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsSpace()
	{
		return IsKeyDown(KeyCode.Space);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool MenuSwitchPressed()
	{
		return IsKeyDown(KeyCode.F5);
	}
}
