namespace TerminalGameEngine.Query;

/// <summary>
/// Extension methods que adicionam Query() e Find() em:
///   - IEntityManager (Scene e Entity)
///   - IEnumerable&lt;Entity&gt; (resultado de outra query)
///
/// Uso: adicionar "using TerminalGameEngine.Query;" no arquivo.
///
/// Exemplos:
///   // A partir da Scene
///   scene.Query("#pilha").First();
///   scene.Find().ByName("pilha").First();
///
///   // A partir de uma Entity
///   table.Query("[RigidBody]").ToList();
///   table.Find().HasComponent&lt;RigidBody&gt;().All();
///
///   // Encadear queries
///   scene.Query("#Table > .wall").Query("[RigidBody]").ToList();
///   scene.Find().ByTag("wall").All().Find().HasComponent&lt;Sprite&gt;().All();
/// </summary>
public static class EntityQueryExtensions
{
    // ==========================================
    // IEntityManager (Scene e Entity)
    // ==========================================

    /// <summary>
    /// Busca entities usando query CSS.
    /// Busca entre os filhos e descendentes deste IEntityManager.
    /// </summary>
    public static IEnumerable<Entity> Query(this IEntityManager manager, string query)
    {
        return EntityQueryEngine.Query(manager.Entities, query);
    }

    /// <summary>
    /// Inicia uma busca fluent entre os filhos e descendentes.
    /// </summary>
    public static EntityFinder Find(this IEntityManager manager)
    {
        return new EntityFinder(manager.Entities);
    }

    // ==========================================
    // IEnumerable<Entity> (resultado de outra query)
    // ==========================================

    /// <summary>
    /// Filtra uma coleção de entities usando query CSS.
    /// Busca entre as entities da coleção e seus descendentes.
    /// </summary>
    public static IEnumerable<Entity> Query(this IEnumerable<Entity> entities, string query)
    {
        return EntityQueryEngine.Query(entities, query);
    }

    /// <summary>
    /// Inicia uma busca fluent a partir de uma coleção de entities.
    /// </summary>
    public static EntityFinder Find(this IEnumerable<Entity> entities)
    {
        return new EntityFinder(entities);
    }
}
