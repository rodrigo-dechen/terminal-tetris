using TerminalGameEngine;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Components;

/// <summary>
/// Dados do tetromino, preenchidos pelo YAML prefab via reflection.
/// Não contém lógica — apenas dados que descrevem a peça.
/// </summary>
public class TetrominoData : Component
{
    /// <summary>Tipo da peça: T, I, O, S, Z, J, L</summary>
    public string Type { get; set; } = "";

    /// <summary>Cor da peça</summary>
    public RgbColor Color { get; set; } = new(255, 255, 255);

    /// <summary>Índice da rotação atual (0, 1, 2, 3)</summary>
    public int RotationIndex { get; set; } = 0;

    /// <summary>Nome do arquivo prefab para a próxima rotação</summary>
    public string NextRotation { get; set; } = "";

    /// <summary>Nome do arquivo prefab para a rotação anterior</summary>
    public string PrevRotation { get; set; } = "";
}
