namespace TerminalGameEngine.Renderer;

/// <summary>
/// Double buffer para renderização otimizada.
/// Só escreve pixels que mudaram entre frames.
/// </summary>
public class ScreenBuffer
{
    private readonly int _width;
    private readonly int _height;

    // Buffer atual e anterior para comparação
    private readonly Pixel?[] _current;
    private readonly Pixel?[] _previous;

    // Estatísticas
    public int TotalPixels => _width * _height;
    public int DirtyPixels { get; private set; }

    public ScreenBuffer(int width, int height)
    {
        _width = width;
        _height = height;
        _current = new Pixel?[width * height];
        _previous = new Pixel?[width * height];
    }

    /// <summary>
    /// Define um pixel no buffer (não desenha ainda)
    /// </summary>
    public void SetPixel(int x, int y, Pixel? pixel)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height) return;
        _current[y * _width + x] = pixel;
    }

    /// <summary>
    /// Limpa o buffer atual
    /// </summary>
    public void Clear()
    {
        Array.Clear(_current, 0, _current.Length);
    }

    /// <summary>
    /// Renderiza apenas os pixels que mudaram
    /// </summary>
    public void Render(int offsetX = 0, int offsetY = 0, int pixelWidth = 0)
    {
        if (pixelWidth <= 0) pixelWidth = Game.DefaultPixelWidth;

        DirtyPixels = 0;
        Pixel? lastPixel = null;
        int lastX = -999, lastY = -999;

        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                int idx = y * _width + x;
                var current = _current[idx];
                var previous = _previous[idx];

                // Só desenha se mudou
                if (!PixelsEqual(current, previous))
                {
                    DirtyPixels++;

                    // Só move cursor se não for sequencial
                    if (x != lastX + 1 || y != lastY)
                    {
                        Terminal.SetCursorPosition(offsetX + x * pixelWidth, offsetY + y);
                    }

                    if (current != null)
                    {
                        current.Draw(pixelWidth, lastPixel);
                        lastPixel = current;
                    }
                    else
                    {
                        // Pixel vazio
                        Terminal.ResetColors();
                        Terminal.Write(new string(' ', pixelWidth));
                        lastPixel = null;
                    }

                    lastX = x;
                    lastY = y;
                }

                // Copia atual para anterior
                _previous[idx] = current;
            }
        }
    }

    private static bool PixelsEqual(Pixel? a, Pixel? b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;
        return a.Chars == b.Chars && a.Color == b.Color && a.BgColor == b.BgColor;
    }
}
