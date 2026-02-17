namespace TerminalGameEngine.Loader;

/// <summary>
/// Registro central de schemas customizados.
///
/// O jogo registra handlers (ISchemaHandler) para extensões customizadas.
/// A engine roteia arquivos pro handler correto e gerencia instanciação.
///
/// Dois tipos de handler:
///   - SchemaHandler&lt;T&gt;      → retorna 1 entity  → Instantiate(path)
///   - SchemaCollectionHandler&lt;T&gt; → retorna múltiplas → Instantiate(path, key)
///
/// Uso:
///   // No setup do jogo (Program.cs):
///   SchemaRegistry.Register(new TetrominoSchema());
///
///   // Para instanciar (handler que retorna 1 entity):
///   var entity = SchemaRegistry.Instantiate("assets/tetrominoes/t.tetromino.yaml");
///
///   // Para instanciar (handler que retorna múltiplas):
///   var entity = SchemaRegistry.Instantiate("assets/recipes/sword.recipe.yaml", "basic");
/// </summary>
public static class SchemaRegistry
{
    private static readonly Dictionary<string, ISchemaHandler> Handlers = new();

    /// <summary>
    /// Registra um handler para uma extensão customizada.
    /// </summary>
    public static void Register(ISchemaHandler handler)
    {
        Handlers[handler.Extension] = handler;
    }

    /// <summary>
    /// Instancia UMA entity a partir de um arquivo.
    /// Usa SchemaHandler&lt;T&gt; (handler que retorna 1 entity).
    /// </summary>
    public static Entity Instantiate(string path)
    {
        var handler = FindHandler(path);

        if (handler == null)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Nenhum handler registrado para: {path}");

        if (!handler.IsSingle)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Handler '{handler.Extension}' retorna múltiplas entities. Use Instantiate(path, key).");

        return handler.ProcessSingle(path);
    }

    /// <summary>
    /// Instancia UMA entity específica por chave.
    /// Usa SchemaCollectionHandler&lt;T&gt; (handler que retorna múltiplas entities).
    /// </summary>
    public static Entity Instantiate(string path, string key)
    {
        var handler = FindHandler(path);

        if (handler == null)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Nenhum handler registrado para: {path}");

        if (handler.IsSingle)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Handler '{handler.Extension}' retorna 1 entity. Use Instantiate(path) sem key.");

        var all = handler.ProcessCollection(path);

        if (!all.TryGetValue(key, out var entity))
            throw new KeyNotFoundException(
                $"[SchemaRegistry] Chave '{key}' não encontrada em '{path}'. " +
                $"Chaves disponíveis: {string.Join(", ", all.Keys)}");

        return entity;
    }

    /// <summary>
    /// Lista todas as chaves disponíveis num arquivo (só para CollectionHandler).
    /// </summary>
    public static IEnumerable<string> Keys(string path)
    {
        var handler = FindHandler(path);

        if (handler == null)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Nenhum handler registrado para: {path}");

        if (handler.IsSingle)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Handler '{handler.Extension}' retorna 1 entity. Não tem chaves.");

        return handler.ProcessCollection(path).Keys;
    }

    /// <summary>
    /// Registra um handler pelo nome do tipo.
    /// Resolve via TypeRegistry, instancia com Activator.CreateInstance.
    /// O tipo deve implementar ISchemaHandler e ter construtor sem parametros.
    /// Usado pelo game.yaml para registro declarativo.
    /// </summary>
    public static void RegisterByTypeName(string typeName)
    {
        var type = TypeRegistry.ResolveType(typeName, null, null);
        if (type == null)
            throw new InvalidOperationException(
                $"[SchemaRegistry] Tipo nao encontrado: {typeName}");

        if (!typeof(ISchemaHandler).IsAssignableFrom(type))
            throw new InvalidOperationException(
                $"[SchemaRegistry] Tipo nao implementa ISchemaHandler: {typeName}");

        var handler = (ISchemaHandler)Activator.CreateInstance(type)!;
        Register(handler);
    }

    /// <summary>Verifica se existe um handler para a extensão do arquivo.</summary>
    public static bool CanHandle(string path) => FindHandler(path) != null;

    /// <summary>Remove todos os handlers registrados.</summary>
    public static void Clear() => Handlers.Clear();

    private static ISchemaHandler? FindHandler(string path)
    {
        foreach (var (ext, handler) in Handlers)
        {
            if (path.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                return handler;
        }
        return null;
    }
}
