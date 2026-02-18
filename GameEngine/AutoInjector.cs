using System.Reflection;

namespace TerminalGameEngine;

/// <summary>
/// Resolve e injeta dependencias marcadas com [Auto] em components.
/// Chamado automaticamente pela engine antes de OnCreate().
/// </summary>
internal static class AutoInjector
{
	private const BindingFlags MemberFlags =
		BindingFlags.Public    |
		BindingFlags.NonPublic |
		BindingFlags.Instance  |
		BindingFlags.DeclaredOnly;

	// Cache: evita reflection repetida para o mesmo tipo de component
	private static readonly Dictionary<Type, List<AutoMember>> Cache = new();

	private record AutoMember(
		MemberInfo    Info,
		Type          MemberType,
		string        MemberName,
		AutoAttribute Attribute,
		Action<object, object?> Setter
	);

	/// <summary>
	/// Injeta todas as dependencias [Auto] de um component.
	/// </summary>
	public static void Inject(Component component)
	{
		var entity = component.Entity;
		if (entity == null) return;

		var members = GetAutoMembers(component.GetType());

		foreach (var member in members)
		{
			var resolved = Resolve(entity, component, member);
			member.Setter(component, resolved);
		}
	}

	/// <summary>
	/// Descobre (ou retorna do cache) os membros [Auto] de um tipo.
	/// Caminha a hierarquia de classes ate Component.
	/// </summary>
	private static List<AutoMember> GetAutoMembers(Type type)
	{
		if (Cache.TryGetValue(type, out var cached))
			return cached;

		var members = new List<AutoMember>();
		var currentType = type;

		while (currentType != null && currentType != typeof(Component))
		{
			// Fields
			foreach (var field in currentType.GetFields(MemberFlags))
			{
				var attr = field.GetCustomAttribute<AutoAttribute>();
				if (attr == null) continue;

				if (!typeof(Component).IsAssignableFrom(field.FieldType))
				{
					Terminal.Log($"[Auto] Erro: '{field.Name}' em {type.Name} " +
					             $"e do tipo {field.FieldType.Name}, que nao herda de Component.");
					continue;
				}

				members.Add(new AutoMember(
					field,
					field.FieldType,
					field.Name,
					attr,
					(target, value) => field.SetValue(target, value)
				));
			}

			// Properties
			foreach (var prop in currentType.GetProperties(MemberFlags))
			{
				var attr = prop.GetCustomAttribute<AutoAttribute>();
				if (attr == null || !prop.CanWrite) continue;

				if (!typeof(Component).IsAssignableFrom(prop.PropertyType))
				{
					Terminal.Log($"[Auto] Erro: '{prop.Name}' em {type.Name} " +
					             $"e do tipo {prop.PropertyType.Name}, que nao herda de Component.");
					continue;
				}

				members.Add(new AutoMember(
					prop,
					prop.PropertyType,
					prop.Name,
					attr,
					(target, value) => prop.SetValue(target, value)
				));
			}

			currentType = currentType.BaseType;
		}

		Cache[type] = members;
		return members;
	}

	/// <summary>
	/// Algoritmo de resolucao:
	/// 1. [Auto("name")] → busca exata por tipo + Name. Nao encontrou = erro.
	/// 2. [Auto] → tenta tipo + nome do campo (case-insensitive).
	/// 3. [Auto] → se so 1 do tipo, usa ele.
	/// 4. [Auto] → se multiplos e nenhum bate = erro.
	/// 5. Se 0 do tipo → null (erro se Required = true).
	/// </summary>
	private static Component? Resolve(Entity entity, Component self, AutoMember member)
	{
		var attr       = member.Attribute;
		var memberType = member.MemberType;
		var memberName = member.MemberName;
		var entityName = entity.Name ?? "(sem nome)";

		// Coleta candidatos do tipo (exclui o proprio component)
		var candidates = entity.Components
			.Where(c => c != self && memberType.IsInstanceOfType(c))
			.ToList();

		// Regra 1: nome explicito
		if (attr.Name != null)
		{
			var match = candidates.FirstOrDefault(c => c.Name == attr.Name);
			if (match == null)
			{
				Terminal.Log($"[Auto] Erro: Component '{attr.Name}' do tipo " +
				             $"{memberType.Name} nao encontrado na Entity '{entityName}'.");
			}
			return match;
		}

		// Regras 2-4: resolucao automatica
		switch (candidates.Count)
		{
			case 0:
				// Regra 5: nenhum candidato
				if (attr.Required)
				{
					Terminal.Log($"[Auto] Erro: Nenhum {memberType.Name} encontrado " +
					             $"na Entity '{entityName}' (campo '{memberName}' e required).");
				}
				return null;

			case 1:
				// Regra 3: exatamente um — usa ele
				return candidates[0];

			default:
				// Regra 2: tenta match por nome do campo
				var byName = candidates.FirstOrDefault(
					c => string.Equals(c.Name, memberName, StringComparison.OrdinalIgnoreCase)
				);
				if (byName != null) return byName;

				// Regra 4: multiplos, nenhum match — erro
				Terminal.Log($"[Auto] Erro: Multiplos {memberType.Name} na Entity " +
				             $"'{entityName}' e nenhum tem Name '{memberName}'. " +
				             $"Defina Name nos components ou use [Auto(\"name\")].");
				return null;
		}
	}
}
