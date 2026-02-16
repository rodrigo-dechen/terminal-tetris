using TerminalGameEngine.Renderer;

namespace TerminalGameEngine.Components;

public class Camera : Component
{
    private int _tX = 0;
    private int _tY = 0;
    private int _width = 1;
    private int _height = 1;

    // Buffers reutilizáveis (não cria novos objetos por frame)
    private Pixel?[] _buffer = [];
    private Pixel?[] _prevBuffer = [];

    public int TerminalX
    {
        get => _tX;
        set { _tX = value; EnsureBuffer(); }
    }

    public int TerminalY
    {
        get => _tY;
        set { _tY = value; EnsureBuffer(); }
    }

    public int Width
    {
        get => _width;
        set { _width = value; EnsureBuffer(); }
    }

    public int Height
    {
        get => _height;
        set { _height = value; EnsureBuffer(); }
    }

    /// <summary>
    /// Largura do pixel em caracteres do terminal.
    /// Se nao setado, usa Game.DefaultPixelWidth (configurado em game.yaml).
    /// </summary>
    private int? _pixelWidth;
    public int PixelWidth
    {
        get => _pixelWidth ?? Game.DefaultPixelWidth;
        set => _pixelWidth = value;
    }

    public Camera SetConfigs(int terminalX, int terminalY, int width, int height)
    {
        _tX = terminalX;
        _tY = terminalY;
        _width = width;
        _height = height;
        EnsureBuffer();
        return this;
    }

    private void EnsureBuffer()
    {
        int size = _width * _height;
        if (_buffer.Length != size)
        {
            _buffer = new Pixel?[size];
            _prevBuffer = new Pixel?[size];
        }
    }

    /// <summary>
    /// Limpa o buffer (rápido - só zera referências)
    /// </summary>
    public void Reset()
    {
        EnsureBuffer();
        Array.Clear(_buffer, 0, _buffer.Length);
    }

    /// <summary>
    /// Desenha uma imagem no buffer da camera (sem criar novos objetos)
    /// </summary>
    public void SetImage(Image image, int offsetX, int offsetY)
    {
        EnsureBuffer();

        for (int iy = 0; iy < image.Height; iy++)
        {
            for (int ix = 0; ix < image.Width; ix++)
            {
                int destX = ix + offsetX - image.OriginX;
                int destY = iy + offsetY - image.OriginY;

                if (destX < 0 || destX >= _width || destY < 0 || destY >= _height)
                    continue;

                var pixel = image.GetPixel(ix, iy);
                if (pixel != null)
                {
                    _buffer[destY * _width + destX] = pixel;
                }
            }
        }
    }

    /// <summary>
    /// Renderiza apenas pixels que mudaram
    /// </summary>
    public void Draw()
    {
        EnsureBuffer();

        Pixel? lastPixel = null;
        int lastX = -999;
        int lastY = -999;

        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                int idx = y * _width + x;
                var current = _buffer[idx];
                var previous = _prevBuffer[idx];

                // Só desenha se mudou
                if (!PixelsEqual(current, previous))
                {
                    // Só move cursor se não for sequencial
                    int screenX = _tX + x * PixelWidth;
                    int screenY = _tY + y;

                    if (screenX != lastX + PixelWidth || screenY != lastY)
                    {
                        Terminal.SetCursorPosition(screenX, screenY);
                    }

                    if (current != null)
                    {
                        current.Draw(PixelWidth, lastPixel);
                        lastPixel = current;
                    }
                    else
                    {
                        Terminal.ResetColors();
                        Terminal.Write(new string(' ', PixelWidth));
                        lastPixel = null;
                    }

                    lastX = screenX;
                    lastY = screenY;
                }

                // Copia para comparação no próximo frame
                _prevBuffer[idx] = current;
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
