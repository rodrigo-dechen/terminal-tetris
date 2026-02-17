namespace TerminalGameEngine.Query;

/// <summary>
/// Como este step se relaciona com o anterior na query.
///
/// Analogia CSS:
///   " " (espaço)  = Descendant  → qualquer profundidade
///   ">"           = Child       → filho direto
///   "+"           = Adjacent    → próximo irmão
///   "~"           = Sibling     → todos os irmãos seguintes
///   (primeiro)    = Root        → busca inicial
/// </summary>
public enum Combinator
{
    Root,              // primeiro step da query (sem combinador)
    Descendant,        // espaço — qualquer profundidade
    Child,             // > — filho direto
    AdjacentSibling,   // + — próximo irmão na lista do pai
    GeneralSibling     // ~ — todos os irmãos seguintes
}

/// <summary>
/// Um passo da query: selector + como ele se conecta ao passo anterior.
///
/// Query: "#Table > .wall [RigidBody]"
///
/// Steps:
///   [0] Selector{Name="Table"},           Combinator.Root
///   [1] Selector{Tags=["wall"]},          Combinator.Child
///   [2] Selector{Components=["RigidBody"]}, Combinator.Descendant
/// </summary>
public class SelectorStep
{
    public Selector  Selector   { get; }
    public Combinator Combinator { get; }

    public SelectorStep(Selector selector, Combinator combinator)
    {
        Selector = selector;
        Combinator = combinator;
    }
}
