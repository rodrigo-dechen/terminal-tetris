using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TerminalGameEngine.Loader;

/// <summary>
/// Interface base para handlers de schemas customizados.
/// Usada internamente pelo SchemaRegistry para guardar handlers numa coleção.
///
/// O dev do jogo NÃO implementa essa interface diretamente.
/// Em vez disso, herda de SchemaHandler&lt;T&gt; (retorna 1 entity)
/// ou SchemaCollectionHandler&lt;T&gt; (retorna múltiplas entities).
/// </summary>
public interface ISchemaHandler
{
    /// <summary>
    /// Extensão do arquivo que este handler processa.
    /// Ex: ".tetromino.yaml", ".recipe.yaml", ".item.yaml"
    /// </summary>
    string Extension { get; }

    /// <summary>
    /// Indica se este handler retorna uma entity ou múltiplas.
    /// true = SchemaHandler (1 entity), false = SchemaCollectionHandler (Dictionary).
    /// </summary>
    bool IsSingle { get; }

    /// <summary>
    /// Processa um arquivo YAML e retorna uma entity.
    /// Usado por SchemaHandler&lt;T&gt;.
    /// </summary>
    Entity ProcessSingle(string path);

    /// <summary>
    /// Processa um arquivo YAML e retorna múltiplas entities indexadas por chave.
    /// Usado por SchemaCollectionHandler&lt;T&gt;.
    /// </summary>
    Dictionary<string, Entity> ProcessCollection(string path);
}

/// <summary>
/// Classe base genérica para handlers que retornam UMA entity.
///
/// T = modelo YAML que o handler espera (ex: YamlTetrominoFile).
///
/// A engine cuida de:
///   - Ler o arquivo (File.ReadAllText)
///   - Deserializar para T (YamlDotNet)
///   - Cachear o YAML parseado (não relê o arquivo toda vez)
///
/// O dev só implementa:
///   - Extension (qual extensão este handler processa)
///   - Process(T data) (transformar dados em UMA entity)
///
/// Exemplo:
///   public class TetrominoSchema : SchemaHandler&lt;YamlTetrominoFile&gt;
///   {
///       public override string Extension => ".tetromino.yaml";
///
///       public override Entity Process(YamlTetrominoFile data)
///       {
///           // Retorna 1 entity com todas as rotações como frames do Sprite
///       }
///   }
/// </summary>
public abstract class SchemaHandler<T> : ISchemaHandler
{
    private readonly Dictionary<string, T> _cache = new();

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    public abstract string Extension { get; }
    public bool IsSingle => true;

    /// <summary>
    /// Transforma o modelo YAML (já deserializado) em UMA entity.
    /// O dev implementa só esse método.
    /// </summary>
    public abstract Entity Process(T data);

    public Entity ProcessSingle(string path)
    {
        if (!_cache.TryGetValue(path, out var data))
        {
            var yaml = File.ReadAllText(path);
            data = Deserializer.Deserialize<T>(yaml)!;
            _cache[path] = data;
        }

        return Process(data);
    }

    public Dictionary<string, Entity> ProcessCollection(string path)
        => throw new InvalidOperationException(
            $"[SchemaHandler] '{Extension}' retorna uma entity. Use Instantiate(path) sem key.");

    public void ClearCache() => _cache.Clear();
}

/// <summary>
/// Classe base genérica para handlers que retornam MÚLTIPLAS entities.
///
/// T = modelo YAML que o handler espera.
///
/// Mesma infra do SchemaHandler (cache, deserializer), mas retorna Dictionary.
///
/// Exemplo:
///   public class RecipeSchema : SchemaCollectionHandler&lt;YamlRecipeFile&gt;
///   {
///       public override string Extension => ".recipe.yaml";
///
///       public override Dictionary&lt;string, Entity&gt; Process(YamlRecipeFile data)
///       {
///           // Retorna múltiplas entities indexadas por chave
///       }
///   }
/// </summary>
public abstract class SchemaCollectionHandler<T> : ISchemaHandler
{
    private readonly Dictionary<string, T> _cache = new();

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    public abstract string Extension { get; }
    public bool IsSingle => false;

    /// <summary>
    /// Transforma o modelo YAML em múltiplas entities.
    /// O dev implementa só esse método.
    /// </summary>
    public abstract Dictionary<string, Entity> Process(T data);

    public Entity ProcessSingle(string path)
        => throw new InvalidOperationException(
            $"[SchemaCollectionHandler] '{Extension}' retorna múltiplas entities. Use Instantiate(path, key).");

    public Dictionary<string, Entity> ProcessCollection(string path)
    {
        if (!_cache.TryGetValue(path, out var data))
        {
            var yaml = File.ReadAllText(path);
            data = Deserializer.Deserialize<T>(yaml)!;
            _cache[path] = data;
        }

        return Process(data);
    }

    public void ClearCache() => _cache.Clear();
}
