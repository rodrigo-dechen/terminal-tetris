namespace TerminalGameEngine;

/// <summary>
/// Marca um campo ou propriedade para auto-injecao de dependencia.
/// A engine resolve o component automaticamente antes do OnCreate().
///
/// Regras de resolucao (em ordem):
/// 1. [Auto("name")] → busca component do tipo com esse Name. Nao encontrou = erro.
/// 2. [Auto] → tenta tipo + nome do campo (field name == component.Name, case-insensitive).
/// 3. [Auto] → se so existe 1 component do tipo na Entity, usa ele.
/// 4. [Auto] → se existem multiplos e nenhum bate pelo nome = erro.
/// 5. Se 0 do tipo → null (erro se Required = true).
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class AutoAttribute : Attribute
{
	/// <summary>
	/// Nome explicito do component a buscar. Quando definido, a busca e exata
	/// e nao encontrar e sempre um erro.
	/// </summary>
	public string? Name { get; }

	/// <summary>
	/// Se true, o component DEVE existir na Entity. Nao encontrar gera erro no log.
	/// Default: false (fica null se nenhum do tipo existir).
	/// Nota: quando Name e especificado, required e implicitamente true.
	/// </summary>
	public bool Required { get; set; } = false;

	public AutoAttribute() { }

	public AutoAttribute(string name)
	{
		Name = name;
	}
}
