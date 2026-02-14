using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Components;

/// <summary>
/// Componente que cria o visual do board do Tetris.
/// Mais fácil criar em C# do que em YAML por causa da estrutura do Image.
/// </summary>
public class TetrisBoard : Component
{
    public int BoardWidth { get; set; } = 12;
    public int BoardHeight { get; set; } = 22;

    public override void OnCreate()
    {

        var dot = new Pixel(" .");
        var left = new Pixel("<!");
        var right = new Pixel("!>");

        // Cria a linha padrão do board
        var pixels = new List<Pixel>();
        for (int y = 0; y < BoardHeight; y++)
        {
            pixels.Add(left);
            for (int x = 1; x < BoardWidth - 1; x++)
            {
                pixels.Add(dot);
            }
            pixels.Add(right);
        }

        var image = new Image(0, 0, BoardWidth, BoardHeight, pixels);
        var sprite = new Sprite(image);

        Entity?.AddComponent(sprite);
    }
}
