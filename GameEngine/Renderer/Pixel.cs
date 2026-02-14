using TerminalGameEngine;

namespace TerminalGameEngine.Renderer;

public class Pixel
{
	public string   Chars { get; }
	public RgbColor Color;
	public RgbColor BgColor;

	public Pixel(string chars, RgbColor? color = null, RgbColor? bgColor = null)
	{
		Color   = color ?? new RgbColor(255, 255, 255);
		BgColor = bgColor ?? new RgbColor(0, 0, 0);
		Chars   = chars.Length == 1 ? new string(chars[0], 2) : chars;
	}

	public Pixel(object? input, RgbColor? color = null, RgbColor? bgColor = null)
	{
		Color   = color ?? new RgbColor(255, 255, 255);
		BgColor = bgColor ?? new RgbColor(0, 0, 0);

		if (input is null)
		{
			Chars = "  ";
		}
		else if (input is Pixel p)
		{
			Chars   = p.Chars;
			Color   = p.Color;
			BgColor = p.BgColor;
		}
		else if (input is string s)
		{
			Chars = s.Length == 1 ? new string(s[0], 2) : s;
		}
		else
		{
			var str = input.ToString() ?? " ";
			Chars = str.Length == 1 ? new string(str[0], 2) : str;
		}
	}

	public void Draw(Pixel? prev = null)
	{
		if(prev == null || prev.Color != Color)
			Terminal.SetForegroundColor(Color);

		if(prev == null || prev.BgColor != BgColor)
			Terminal.SetBackgroundColor(BgColor);

		Terminal.Write(Chars);

		//Terminal.ResetColors();
	}
}
