using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Components;

/// <summary>
/// Componente que cria o visual do board do Tetris.
/// Carrega o visual de um arquivo .sprite.yaml.
/// </summary>
public class TetrisBoard : Component
{
    public string SpritePath { get; set; } = "assets/sprites/board.sprite.yaml";

    public override void OnCreate()
    {
        var image = Image.FromSprite(SpritePath);
        var sprite = new Sprite(image);

        Entity?.AddComponent(sprite);
    }
}
