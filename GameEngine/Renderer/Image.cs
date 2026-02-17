using System;
using System.Collections.Generic;
using TerminalGameEngine;
using TerminalGameEngine.Loader;

namespace TerminalGameEngine.Renderer;

public class Image
{
	private static   Pixel        PixelEmpty = new("  ");
	private readonly List<Pixel?> image      = new();
	public int Width   { get; }
	public int Height  { get; }
	public int OriginX { get; }
	public int OriginY { get; }

	public int Size    => (Width * Height);

	public int X1 => -OriginX;
	public int X2 => X1 + Width - 1;

	public int Y1 => -OriginY;
	public int Y2 => Y1 + Height - 1;

	/// <summary>
	/// Carrega um arquivo .sprite.yaml e retorna um Image.
	/// Uso: var img = Image.FromSprite("assets/sprites/tetromino-t.sprite.yaml");
	/// </summary>
	public static Image FromSprite(string path) => SpriteLoader.Load(path);

	/// <summary>
	/// Carrega um arquivo .sprite.yaml, sobrescrevendo a origin.
	/// Uso: var img = Image.FromSprite("assets/sprites/tetromino-t.sprite.yaml", 1, 2);
	/// </summary>
	public static Image FromSprite(string path, int originX, int originY) => SpriteLoader.Load(path, originX, originY);

	public Image(int originX, int originY, int width, int height, IEnumerable<object?>? image = null)
	{
		if (width <= 0) throw new ArgumentException("Width must be greater than 0");
		if (height <= 0) throw new ArgumentException("Height must be greater than 0");

		Width   = width;
		Height  = height;
		OriginX = originX;
		OriginY = originY;

		var chars = image ?? [];
		Fill(chars);
	}

	public Pixel? GetPixel(int x, int y, int ax = 0, int ay = 0)
	{
		int? index = PixelIndex(Width, Height, x, y, ax, ay);
		return index == null? null: image[index.Value];
	}

	private static Pixel GetEmptyPixel()
	{
		return PixelEmpty;
	}

	public void Clear() => image.Clear();

	public void Fill(IEnumerable<object?> chars)
	{
		Clear();

		var charList = chars.ToList();

		if (charList.Count == 0){
			for (int i = 0; i < Size; i++)
				image.Add(GetEmptyPixel());
			return;
		}

		for (int i = 0; i < Size; i++){
			var obj = charList[i % charList.Count];
			if (obj is null){
				image.Add(null);
			}
			else{
				image.Add(new Pixel(obj));
			}
		}
	}

	public Image Merge(Image other, int ax = 0, int ay = 0)
	{
		var result = new Image(OriginX, OriginY, Width, Height);
		result.Fill(image);

		foreach (var (nx, ny, ni) in PixelStreamer(other.X1, other.Y1, other.X2, other.Y2)){

			var newPixel = other.image[ni];
			if (newPixel is null) continue;

			var oIndex = PixelIndex(Width, Height, nx, ny, ax, ay);
			if (oIndex is null) continue;

			result.image[(int) oIndex] = newPixel;
		}

		return result;
	}

	public void Draw(int pixelWidth = 0)
	{
		if (pixelWidth <= 0) pixelWidth = Game.DefaultPixelWidth;

		var    prevLine  = 0;
		Pixel? prevPixel = null;

		//string line      = "";
		//Terminal.Log("X1: " + X1 + " | Y1: " + Y1  + " | X2: " + X2  + " | Y2: " + Y2);

		foreach (var (x, y, index) in PixelStreamer(X1, Y1, X2, Y2))
		{
			var currentPixel = (image?[index] ?? GetEmptyPixel());
			currentPixel.Draw(pixelWidth, prevPixel);
			prevPixel = currentPixel;

			var currentLine = (int) MathF.Floor(((index + 1) / Width));

			//line += " " + index;

			if (currentLine > prevLine){

				//Terminal.Log("Line: " + line);
				//line = "";

				prevLine = currentLine;
				Terminal.WriteLine();
			}
		}
	}


	private static IEnumerable<(int x, int y, int pixelIndex)> PixelStreamer(
		int x1, int y1, int x2, int y2
	)
	{
		var width  = (x2 - x1 + 1);
		var height = (y2 - y1 + 1);

		for (int iy = 0, py = y1; iy < height; iy++, py++){
			for (int ix = 0, px = x1; ix < width; ix++, px++){
				var index = PixelIndex(width, height, ix, iy);
				if (index.HasValue) yield return (px, py, index.Value);
			}
		}
	}

	private static int? PixelIndex(int width, int height, int x, int y, int ax = 0, int ay = 0)
	{
		x += ax;
		y += ay;

		if (x < 0 || x >= width || y < 0 || y >= height) return null;

		return y * width + x;
	}

	private static (int? x, int? y) PixelPosition(int x, int y, int x1, int y1, int x2, int y2)
	{
		var cx = x + x1;
		var cy = y + y1;

		if (cx < x1 || cx > x2 || cy < y1 || cy > y2) return (null, null);

		return (cx, cy);
	}
}
