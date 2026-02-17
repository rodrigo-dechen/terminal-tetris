namespace TerminalGameEngine.Query;

/// <summary>
/// Parser manual de query strings CSS para lista de SelectorSteps.
///
/// Sintaxe suportada:
///   #name              → Name
///   .tag               → Tag
///   TypeName           → EntityType (bare name, começa com letra)
///   [Component]        → Component
///   [name^="x"]        → NameStartsWith
///   [name$="x"]        → NameEndsWith
///   [name*="x"]        → NameContains
///   :enabled           → Enabled = true
///   :disabled          → Enabled = false
///   :first-child       → IsFirstChild
///   :last-child        → IsLastChild
///   :nth-child(n)      → NthChild (número, "even" ou "odd")
///   (espaço)           → Combinator.Descendant
///   >                  → Combinator.Child
///   +                  → Combinator.AdjacentSibling
///   ~                  → Combinator.GeneralSibling
///
/// Parser caminha char por char, sem regex.
/// </summary>
public static class SelectorParser
{
    private static readonly HashSet<char> SpecialChars = new() { '#', '.', '[', ':', '>', '+', '~', ' ', '\0' };

    public static List<SelectorStep> Parse(string query)
    {
        var steps = new List<SelectorStep>();
        if (string.IsNullOrWhiteSpace(query)) return steps;

        query = query.Trim();
        var i = 0;
        var current = new Selector();
        var combinator = Combinator.Root;

        while (i < query.Length)
        {
            var ch = query[i];

            switch (ch)
            {
                // #name
                case '#':
                    i++;
                    current.Name = ReadIdentifier(query, ref i);
                    break;

                // .tag
                case '.':
                    i++;
                    current.Tags.Add(ReadIdentifier(query, ref i));
                    break;

                // [Component] ou [name^="x"] ou [name$="x"] ou [name*="x"]
                case '[':
                    i++;
                    ParseBracket(query, ref i, current);
                    break;

                // :pseudo-selector
                case ':':
                    i++;
                    ParsePseudo(query, ref i, current);
                    break;

                // > (child combinator)
                case '>':
                    FlushSelector(steps, ref current, ref combinator);
                    combinator = Combinator.Child;
                    i++;
                    SkipWhitespace(query, ref i);
                    break;

                // + (adjacent sibling)
                case '+':
                    FlushSelector(steps, ref current, ref combinator);
                    combinator = Combinator.AdjacentSibling;
                    i++;
                    SkipWhitespace(query, ref i);
                    break;

                // ~ (general sibling)
                case '~':
                    FlushSelector(steps, ref current, ref combinator);
                    combinator = Combinator.GeneralSibling;
                    i++;
                    SkipWhitespace(query, ref i);
                    break;

                // espaço (descendant combinator ou separador de combinator)
                case ' ':
                    SkipWhitespace(query, ref i);
                    // Se o próximo char é um combinator (>, +, ~), deixa ele tratar
                    if (i < query.Length && (query[i] == '>' || query[i] == '+' || query[i] == '~'))
                        break;
                    // Senão, é descendant
                    FlushSelector(steps, ref current, ref combinator);
                    combinator = Combinator.Descendant;
                    break;

                // Letra = bare name (EntityType)
                default:
                    if (char.IsLetter(ch))
                    {
                        current.EntityType = ReadIdentifier(query, ref i);
                    }
                    else
                    {
                        i++; // ignora caractere desconhecido
                    }
                    break;
            }
        }

        // Flush do último selector
        FlushSelector(steps, ref current, ref combinator);

        return steps;
    }

    /// <summary>
    /// Salva o selector atual como step e cria um novo selector vazio.
    /// Só salva se o selector tem pelo menos um filtro.
    /// </summary>
    private static void FlushSelector(List<SelectorStep> steps, ref Selector current, ref Combinator combinator)
    {
        if (!current.IsEmpty)
        {
            steps.Add(new SelectorStep(current, combinator));
            current = new Selector();
        }
    }

    /// <summary>
    /// Lê um identificador (nome, tag, tipo) até encontrar um char especial.
    /// Ex: "Table" em "#Table > .wall"
    /// </summary>
    private static string ReadIdentifier(string query, ref int i)
    {
        var start = i;
        while (i < query.Length && !SpecialChars.Contains(query[i]))
            i++;
        return query[start..i];
    }

    /// <summary>
    /// Parseia conteúdo dentro de colchetes: [Component] ou [name^="x"].
    /// Consome até o ']' (inclusive).
    /// </summary>
    private static void ParseBracket(string query, ref int i, Selector selector)
    {
        // Lê tudo até ']'
        var start = i;
        while (i < query.Length && query[i] != ']')
            i++;

        var content = query[start..i];

        // Consome o ']'
        if (i < query.Length) i++;

        // Verifica se é atributo name com operador
        if (content.StartsWith("name"))
        {
            // [name^="value"]
            if (content.Contains("^="))
            {
                selector.NameStartsWith = ExtractAttributeValue(content, "^=");
                return;
            }
            // [name$="value"]
            if (content.Contains("$="))
            {
                selector.NameEndsWith = ExtractAttributeValue(content, "$=");
                return;
            }
            // [name*="value"]
            if (content.Contains("*="))
            {
                selector.NameContains = ExtractAttributeValue(content, "*=");
                return;
            }
        }

        // Senão, é nome de Component
        selector.Components.Add(content.Trim());
    }

    /// <summary>
    /// Extrai o valor de um atributo: 'name^="value"' → "value"
    /// Remove aspas se presentes.
    /// </summary>
    private static string ExtractAttributeValue(string content, string op)
    {
        var opIndex = content.IndexOf(op, StringComparison.Ordinal);
        var value = content[(opIndex + op.Length)..].Trim();

        // Remove aspas
        if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
            value = value[1..^1];
        else if (value.Length >= 2 && value[0] == '\'' && value[^1] == '\'')
            value = value[1..^1];

        return value;
    }

    /// <summary>
    /// Parseia pseudo-seletores: :enabled, :disabled, :first-child, :nth-child(n), etc.
    /// </summary>
    private static void ParsePseudo(string query, ref int i, Selector selector)
    {
        var start = i;

        // Lê o nome do pseudo-seletor
        while (i < query.Length && query[i] != '(' && !SpecialChars.Contains(query[i]))
            i++;

        var name = query[start..i];

        // Se tem parênteses, lê o argumento
        string? arg = null;
        if (i < query.Length && query[i] == '(')
        {
            i++; // consome '('
            var argStart = i;
            while (i < query.Length && query[i] != ')')
                i++;
            arg = query[argStart..i];
            if (i < query.Length) i++; // consome ')'
        }

        switch (name)
        {
            case "enabled":
                selector.Enabled = true;
                break;

            case "disabled":
                selector.Enabled = false;
                break;

            case "first-child":
                selector.IsFirstChild = true;
                break;

            case "last-child":
                selector.IsLastChild = true;
                break;

            case "nth-child":
                if (arg != null)
                {
                    if (arg == "even")
                        selector.NthChildEven = true;
                    else if (arg == "odd")
                        selector.NthChildOdd = true;
                    else if (int.TryParse(arg, out var n))
                        selector.NthChild = n;
                }
                break;
        }
    }

    private static void SkipWhitespace(string query, ref int i)
    {
        while (i < query.Length && query[i] == ' ')
            i++;
    }
}
