using TerminalGameEngine;
using TerminalGameEngine.Components;
using TerminalGameEngine.Loader;
using TerminalGameEngine.Renderer;

namespace TerminalTetris.Schemas;

// ============================================
// Modelo YAML (.tetromino.yaml)
// ============================================

public class YamlTetrominoFile
{
    public string Type { get; set; } = "";                    // T, I, O, S, Z, J, L
    public object? Color { get; set; }                        // [r,g,b] ou {r:,g:,b:}
    public string Char { get; set; } = "[]";                  // Caractere visual do bloco
    public List<YamlTetrominoRotation>? Rotations { get; set; }
}

public class YamlTetrominoRotation
{
    public string? Sprite { get; set; }                       // Grid visual multiline
    public List<object>? Origin { get; set; }                 // [originX, originY]
}

// ============================================
// Schema Handler
// ============================================

/// <summary>
/// Handler que processa .tetromino.yaml e gera UMA entity com todas as rotações.
///
/// Formato do .tetromino.yaml:
///   type: T
///   color: [128, 0, 128]
///   char: "[]"
///   rotations:
///     - origin: [1, 2]
///       sprite: |
///         . . . .
///         . . . .
///         T T T .
///         . T . .
///
/// Retorna uma entity com:
///   - TetrominoData (tipo, cor, totalRotations)
///   - Sprite (Images[] = todas as rotações como frames)
///
/// Rotacionar = sprite.SetFrame(index)
/// </summary>
public class TetrominoSchema : SchemaHandler<YamlTetrominoFile>
{
    public override string Extension => ".tetromino.yaml";

    public override Entity Process(YamlTetrominoFile data)
    {
        var rotations = data.Rotations ?? new();
        var color = SpriteLoader.ParseRgbColor(data.Color) ?? new RgbColor(255, 255, 255);
        var entity = new Entity();

        // Paleta de cores (compartilhada por todas as rotações)
        var colors = new Dictionary<string, YamlSpriteColor>
        {
            [data.Type] = new YamlSpriteColor
            {
                Char = data.Char,
                Fg = data.Color
            }
        };

        // Monta uma Image por rotação
        var images = new Image[rotations.Count];
        for (int i = 0; i < rotations.Count; i++)
        {
            var rot = rotations[i];
            var originX = rot.Origin?.Count > 0 ? Convert.ToInt32(rot.Origin[0]) : 0;
            var originY = rot.Origin?.Count > 1 ? Convert.ToInt32(rot.Origin[1]) : 0;

            images[i] = SpriteLoader.BuildImage(
                colors,
                rot.Sprite ?? "",
                color,
                new RgbColor(0, 0, 0),
                null, null,
                originX, originY
            );
        }

        // Sprite com todas as rotações como frames
        var sprite = new Sprite(images);
        entity.AddComponent(sprite);

        // TetrominoData
        var tetrominoData = new Components.TetrominoData
        {
            Type = data.Type,
            Color = color,
            RotationIndex = 0,
            TotalRotations = rotations.Count,
        };
        entity.AddComponent(tetrominoData);

        return entity;
    }
}
