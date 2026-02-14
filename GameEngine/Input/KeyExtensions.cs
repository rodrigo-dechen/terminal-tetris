using SharpHook.Data;

namespace TerminalGameEngine.Input;

public static class KeyExtensions
{
	private static readonly Dictionary<Key, KeyCode> KeyToKeyCodeMap = new(){
		[Key.A] = KeyCode.VcA,
		[Key.B] = KeyCode.VcB,
		[Key.C] = KeyCode.VcC,
		[Key.D] = KeyCode.VcD,
		[Key.E] = KeyCode.VcE,
		[Key.F] = KeyCode.VcF,
		[Key.G] = KeyCode.VcG,
		[Key.H] = KeyCode.VcH,
		[Key.I] = KeyCode.VcI,
		[Key.J] = KeyCode.VcJ,
		[Key.K] = KeyCode.VcK,
		[Key.L] = KeyCode.VcL,
		[Key.M] = KeyCode.VcM,
		[Key.N] = KeyCode.VcN,
		[Key.O] = KeyCode.VcO,
		[Key.P] = KeyCode.VcP,
		[Key.Q] = KeyCode.VcQ,
		[Key.R] = KeyCode.VcR,
		[Key.S] = KeyCode.VcS,
		[Key.T] = KeyCode.VcT,
		[Key.U] = KeyCode.VcU,
		[Key.V] = KeyCode.VcV,
		[Key.W] = KeyCode.VcW,
		[Key.X] = KeyCode.VcX,
		[Key.Y] = KeyCode.VcY,
		[Key.Z] = KeyCode.VcZ,

		[Key.Num0] = KeyCode.Vc0,
		[Key.Num1] = KeyCode.Vc1,
		[Key.Num2] = KeyCode.Vc2,
		[Key.Num3] = KeyCode.Vc3,
		[Key.Num4] = KeyCode.Vc4,
		[Key.Num5] = KeyCode.Vc5,
		[Key.Num6] = KeyCode.Vc6,
		[Key.Num7] = KeyCode.Vc7,
		[Key.Num8] = KeyCode.Vc8,
		[Key.Num9] = KeyCode.Vc9,

		[Key.NumPad0]        = KeyCode.VcNumPad0,
		[Key.NumPad1]        = KeyCode.VcNumPad1,
		[Key.NumPad2]        = KeyCode.VcNumPad2,
		[Key.NumPad3]        = KeyCode.VcNumPad3,
		[Key.NumPad4]        = KeyCode.VcNumPad4,
		[Key.NumPad5]        = KeyCode.VcNumPad5,
		[Key.NumPad6]        = KeyCode.VcNumPad6,
		[Key.NumPad7]        = KeyCode.VcNumPad7,
		[Key.NumPad8]        = KeyCode.VcNumPad8,
		[Key.NumPad9]        = KeyCode.VcNumPad9,
		[Key.NumPadAdd]      = KeyCode.VcNumPadAdd,
		[Key.NumPadSubtract] = KeyCode.VcNumPadSubtract,
		[Key.NumPadMultiply] = KeyCode.VcNumPadMultiply,
		[Key.NumPadDivide]   = KeyCode.VcNumPadDivide,
		[Key.NumPadEnter]    = KeyCode.VcNumPadEnter,
		[Key.NumPadDecimal]  = KeyCode.VcNumPadDecimal,

		[Key.Space]     = KeyCode.VcSpace,
		[Key.Enter]     = KeyCode.VcEnter,
		[Key.Escape]    = KeyCode.VcEscape,
		[Key.Backspace] = KeyCode.VcBackspace,
		[Key.Tab]       = KeyCode.VcTab,
		[Key.CapsLock]  = KeyCode.VcCapsLock,

		[Key.Left]  = KeyCode.VcLeft,
		[Key.Right] = KeyCode.VcRight,
		[Key.Up]    = KeyCode.VcUp,
		[Key.Down]  = KeyCode.VcDown,

		[Key.Insert]   = KeyCode.VcInsert,
		[Key.Delete]   = KeyCode.VcDelete,
		[Key.Home]     = KeyCode.VcHome,
		[Key.End]      = KeyCode.VcEnd,
		[Key.PageUp]   = KeyCode.VcPageUp,
		[Key.PageDown] = KeyCode.VcPageDown,

		[Key.LeftShift]  = KeyCode.VcLeftShift,
		[Key.RightShift] = KeyCode.VcRightShift,
		[Key.LeftCtrl]   = KeyCode.VcLeftControl,
		[Key.RightCtrl]  = KeyCode.VcRightControl,
		[Key.LeftAlt]    = KeyCode.VcLeftAlt,
		[Key.RightAlt]   = KeyCode.VcRightAlt,

		[Key.ScrollLock]  = KeyCode.VcScrollLock,
		[Key.NumLock]     = KeyCode.VcNumLock,
		[Key.PrintScreen] = KeyCode.VcPrintScreen,
		[Key.Pause]       = KeyCode.VcPause,

		[Key.F1]  = KeyCode.VcF1,
		[Key.F2]  = KeyCode.VcF2,
		[Key.F3]  = KeyCode.VcF3,
		[Key.F4]  = KeyCode.VcF4,
		[Key.F5]  = KeyCode.VcF5,
		[Key.F6]  = KeyCode.VcF6,
		[Key.F7]  = KeyCode.VcF7,
		[Key.F8]  = KeyCode.VcF8,
		[Key.F9]  = KeyCode.VcF9,
		[Key.F10] = KeyCode.VcF10,
		[Key.F11] = KeyCode.VcF11,
		[Key.F12] = KeyCode.VcF12,
		[Key.F13] = KeyCode.VcF13,
		[Key.F14] = KeyCode.VcF14,
		[Key.F15] = KeyCode.VcF15,
		[Key.F16] = KeyCode.VcF16,
		[Key.F17] = KeyCode.VcF17,
		[Key.F18] = KeyCode.VcF18,
		[Key.F19] = KeyCode.VcF19,
		[Key.F20] = KeyCode.VcF20,
		[Key.F21] = KeyCode.VcF21,
		[Key.F22] = KeyCode.VcF22,
		[Key.F23] = KeyCode.VcF23,
		[Key.F24] = KeyCode.VcF24,

		[Key.VolumeUp]   = KeyCode.VcVolumeUp,
		[Key.VolumeDown] = KeyCode.VcVolumeDown,
		[Key.Mute]       = KeyCode.VcVolumeMute,

		[Key.PlayPause]     = KeyCode.VcMediaPlay,
		[Key.NextTrack]     = KeyCode.VcMediaNext,
		[Key.PreviousTrack] = KeyCode.VcMediaPrevious,

		[Key.ContextMenu] = KeyCode.VcContextMenu,
		[Key.Super]       = KeyCode.VcLeftMeta,
		[Key.Meta]        = KeyCode.VcRightMeta,
		[Key.Windows]     = KeyCode.VcLeftMeta,
		[Key.Command]     = KeyCode.VcRightMeta,

		[Key.Minus]        = KeyCode.VcMinus,
		[Key.Equals]       = KeyCode.VcEquals,
		[Key.LeftBracket]  = KeyCode.VcOpenBracket,
		[Key.RightBracket] = KeyCode.VcCloseBracket,
		[Key.Backslash]    = KeyCode.VcBackslash,
		[Key.Semicolon]    = KeyCode.VcSemicolon,
		[Key.Quote]        = KeyCode.VcQuote,
		[Key.Comma]        = KeyCode.VcComma,
		[Key.Period]       = KeyCode.VcPeriod,
		[Key.Slash]        = KeyCode.VcSlash,
		[Key.Grave]        = KeyCode.VcBackQuote,
		
		[Key.None]        = KeyCode.VcUndefined,
	};

	private static readonly Dictionary<KeyCode, Key> KeyCodeToKeyMap = KeyToKeyCodeMap
		.GroupBy(pair => pair.Value)
		.ToDictionary(group => group.Key, group => group.First().Key);

	public static KeyCode ToKeyCode(this Key key)
		=> KeyToKeyCodeMap.TryGetValue(key, out var code)? code: KeyToKeyCodeMap[Key.None];

	public static Key ToGameKey(this KeyCode code)
		=> KeyCodeToKeyMap.GetValueOrDefault(code, Key.None);

	public static KeyEvent Down(this    Key key) => new(key, KeyState.Down);
	public static KeyEvent Pressed(this Key key) => new(key, KeyState.Pressed);
	public static KeyEvent Up(this      Key key) => new(key, KeyState.Up);
}