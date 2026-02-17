namespace TerminalGameEngine.Loader;

/// <summary>
/// Modelos para deserializacao de arquivos YAML.
/// Representam a estrutura "crua" do YAML antes de virar objetos C#.
/// </summary>

// ============================================
// Base - campos comuns a todos os tipos
// ============================================

public class YamlBase
{
    public string? Namespace { get; set; }
    public List<string>? Using { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}

// ============================================
// Scene (.scene.yaml)
// ============================================

public class YamlScene : YamlBase
{
    public List<string>? Systems { get; set; }
    public List<YamlEntity>? Entities { get; set; }
}

// ============================================
// Prefab (.prefab.yaml)
// ============================================

public class YamlPrefab : YamlBase
{
    public List<string>? Tags { get; set; }
    public YamlEntityDefinition? Entity { get; set; }
}

// ============================================
// Component (.comp.yaml)
// ============================================

public class YamlComponent : YamlBase
{
    public string? Component { get; set; }
    public string? Extends { get; set; }  // heranca de outro .comp.yaml
    public Dictionary<string, object>? Properties { get; set; }
}

// ============================================
// Entity (usado em scenes e prefabs)
// ============================================

public class YamlEntity
{
    public string? Name { get; set; }
    public YamlPosition? Position { get; set; }
    public string? Prefab { get; set; }
    public YamlOverrides? Overrides { get; set; }
    public List<Dictionary<string, object>>? Components { get; set; }
    public List<YamlEntity>? Children { get; set; }
}

public class YamlEntityDefinition
{
    public List<Dictionary<string, object>>? Components { get; set; }
    public List<YamlEntity>? Children { get; set; }
}

// ============================================
// Tipos auxiliares
// ============================================

public class YamlPosition
{
    public float X { get; set; }
    public float Y { get; set; }
}

public class YamlOverrides
{
    public YamlPosition? Position { get; set; }
    public List<Dictionary<string, object>>? Components { get; set; }
}

public class YamlColor
{
    public int R { get; set; }
    public int G { get; set; }
    public int B { get; set; }
}

// ============================================
// Sprite (.sprite.yaml)
// ============================================

public class YamlSpriteFile
{
    public int? Width { get; set; }       // Validacao: confere contra o grid
    public int? Height { get; set; }      // Validacao: confere contra o grid
    public int? PixelWidth { get; set; }  // Override de pixelWidth por sprite
    public int? OriginX { get; set; }     // Origem X da imagem (ponto de referencia)
    public int? OriginY { get; set; }     // Origem Y da imagem (ponto de referencia)
    public object? Fg { get; set; }       // Foreground padrao: [r,g,b] ou {r:,g:,b:}
    public object? Bg { get; set; }       // Background padrao: [r,g,b] ou {r:,g:,b:}
    public Dictionary<string, YamlSpriteColor>? Colors { get; set; }
    public string? Sprite { get; set; }
}

public class YamlSpriteColor
{
    public string Char { get; set; } = "[]";
    public object? Fg { get; set; }   // [r,g,b] ou {r:,g:,b:}
    public object? Bg { get; set; }   // [r,g,b] ou {r:,g:,b:}
}

// ============================================
// Game Config (game.yaml)
// ============================================

public class YamlGameConfig
{
    public string? Name { get; set; }
    public string? Version { get; set; }
    public string? InitialScene { get; set; }
    public YamlGameSettings? Settings { get; set; }

    // Configuracao declarativa (substitui boilerplate do Program.cs)
    public List<string>? Namespaces { get; set; }    // Namespaces do jogo pra resolver tipos
    public List<string>? Schemas { get; set; }       // Schemas customizados por nome de tipo
    public List<object>? Systems { get; set; }       // string = adicionar, dict = override
}

public class YamlGameSettings
{
    public int Fps { get; set; } = 60;
    public int PixelWidth { get; set; } = 2;
    public string? LogFile { get; set; }      // Redireciona logs pra arquivo (ex: "debug.log")
    public YamlTerminalSettings? Terminal { get; set; }
}

public class YamlTerminalSettings
{
    public int Width { get; set; } = 80;
    public int Height { get; set; } = 24;
}
