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
		Chars   = chars;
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
			Chars = s;
		}
		else
		{
			Chars = input.ToString() ?? " ";
		}
	}

	public void Draw(int pixelWidth, Pixel? prev = null)
	{
		if(prev == null || prev.Color != Color)
			Terminal.SetForegroundColor(Color);

		if(prev == null || prev.BgColor != BgColor)
			Terminal.SetBackgroundColor(BgColor);

		Terminal.Write(FitToWidth(Chars, pixelWidth));
	}

	/// <summary>
	/// Ajusta uma string pro tamanho desejado usando repeticao ciclica.
	/// "[]" com width 5 → "[][]["
	/// "123" com width 7 → "1231231"
	/// "[]" com width 1 → "["
	/// </summary>
	public static string FitToWidth(string chars, int width)
	{
		if (chars.Length == width) return chars;
		if (chars.Length > width)  return chars[..width];

		// Expande com loop ciclico
		var result = new char[width];
		for (int i = 0; i < width; i++)
		{
			result[i] = chars[i % chars.Length];
		}
		return new string(result);
	}
}
