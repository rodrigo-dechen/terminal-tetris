using TerminalGameEngine;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Components;

/// <summary>
/// Dados do tetromino, preenchidos pelo TetrominoSchema.
/// Não contém lógica — apenas dados que descrevem a peça.
///
/// Rotação: sprite.SetFrame(index) troca o visual.
/// Índices são circulares: 0 → 1 → 2 → 3 → 0
/// </summary>
public class TetrominoData : Component
{
    /// <summary>Tipo da peça: T, I, O, S, Z, J, L</summary>
    public string Type { get; set; } = "";

    /// <summary>Cor da peça</summary>
    public RgbColor Color { get; set; } = new(255, 255, 255);

    /// <summary>Índice da rotação atual (0, 1, 2, 3)</summary>
    public int RotationIndex { get; set; } = 0;

    /// <summary>Total de rotações disponíveis</summary>
    public int TotalRotations { get; set; } = 1;
}
