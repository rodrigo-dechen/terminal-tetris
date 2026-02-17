namespace TerminalGameEngine.Query;

/// <summary>
/// Filtro atômico de um seletor CSS.
/// Representa todos os filtros de UM segmento da query.
///
/// Exemplos de segmentos:
///   #camera           → Name = "camera"
///   .wall             → Tags = ["wall"]
///   [RigidBody]       → Components = ["RigidBody"]
///   [name^="Pos"]     → NameStartsWith = "Pos"
///   :enabled          → Enabled = true
///   :first-child      → IsFirstChild = true
///   :nth-child(2)     → NthChild = 2
///   Tetromino         → EntityType = "Tetromino"
///
/// Múltiplos filtros no mesmo segmento são AND:
///   #Table.active[Sprite] → Name=Table E Tag=active E Component=Sprite
/// </summary>
public class Selector
{
    // === Básicos ===
    public string?      EntityType;                  // bare name: tipo C# da entity
    public string?      Name;                        // #name
    public List<string> Tags       = new();          // .tag (pode ter várias)
    public List<string> Components = new();          // [Component] (pode ter vários)

    // === Atributo name ===
    public string? NameStartsWith;                   // [name^="x"]
    public string? NameEndsWith;                     // [name$="x"]
    public string? NameContains;                     // [name*="x"]

    // === Pseudo-seletores ===
    public bool?  Enabled;                           // :enabled (true) / :disabled (false)
    public int?   NthChild;                          // :nth-child(n) — 1-based
    public bool?  NthChildEven;                      // :nth-child(even)
    public bool?  NthChildOdd;                       // :nth-child(odd)
    public bool   IsFirstChild;                      // :first-child
    public bool   IsLastChild;                       // :last-child

    /// <summary>
    /// Verifica se este selector não tem nenhum filtro definido.
    /// </summary>
    public bool IsEmpty =>
        EntityType == null &&
        Name == null &&
        Tags.Count == 0 &&
        Components.Count == 0 &&
        NameStartsWith == null &&
        NameEndsWith == null &&
        NameContains == null &&
        Enabled == null &&
        NthChild == null &&
        NthChildEven == null &&
        NthChildOdd == null &&
        !IsFirstChild &&
        !IsLastChild;

    /// <summary>
    /// Testa se uma entity bate com TODOS os filtros deste selector (AND).
    ///
    /// childIndex e siblingCount são necessários para pseudo-seletores posicionais
    /// (:first-child, :last-child, :nth-child). São passados pelo EntityQueryEngine
    /// que conhece a posição da entity dentro do pai.
    /// </summary>
    public bool Matches(Entity entity, int? childIndex = null, int? siblingCount = null)
    {
        // Tipo C# da entity (bare name)
        if (EntityType != null && entity.GetType().Name != EntityType)
            return false;

        // Name exato (#name)
        if (Name != null && entity.Name != Name)
            return false;

        // Tags (.tag) — todas precisam bater
        foreach (var tag in Tags)
        {
            if (!entity.HasTag(tag))
                return false;
        }

        // Components ([Component]) — todos precisam existir
        foreach (var compName in Components)
        {
            if (!HasComponentByName(entity, compName))
                return false;
        }

        // Atributo name: starts with
        if (NameStartsWith != null)
        {
            if (entity.Name == null || !entity.Name.StartsWith(NameStartsWith))
                return false;
        }

        // Atributo name: ends with
        if (NameEndsWith != null)
        {
            if (entity.Name == null || !entity.Name.EndsWith(NameEndsWith))
                return false;
        }

        // Atributo name: contains
        if (NameContains != null)
        {
            if (entity.Name == null || !entity.Name.Contains(NameContains))
                return false;
        }

        // :enabled / :disabled — verifica se TODOS os components estão active/inactive
        if (Enabled.HasValue)
        {
            var hasAnyActive = false;
            foreach (var comp in entity.Components)
            {
                if (comp.Active) { hasAnyActive = true; break; }
            }
            if (Enabled.Value != hasAnyActive)
                return false;
        }

        // :first-child
        if (IsFirstChild && childIndex != 0)
            return false;

        // :last-child
        if (IsLastChild && (childIndex == null || siblingCount == null || childIndex != siblingCount - 1))
            return false;

        // :nth-child(n) — 1-based
        if (NthChild.HasValue && (childIndex == null || childIndex + 1 != NthChild.Value))
            return false;

        // :nth-child(even)
        if (NthChildEven == true && (childIndex == null || (childIndex + 1) % 2 != 0))
            return false;

        // :nth-child(odd)
        if (NthChildOdd == true && (childIndex == null || (childIndex + 1) % 2 != 1))
            return false;

        return true;
    }

    /// <summary>
    /// Verifica se a entity tem um component pelo nome do tipo.
    /// Mesmo padrão usado pelo CollisionRule (CollisionListener.cs).
    /// </summary>
    private static bool HasComponentByName(Entity entity, string componentName)
    {
        foreach (var comp in entity.Components)
        {
            if (comp.GetType().Name == componentName)
                return true;
        }
        return false;
    }
}
