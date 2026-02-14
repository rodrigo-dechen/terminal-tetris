namespace TerminalGameEngine.Components;

/// <summary>
/// Regra de colisão: quando colidir com algo que bate nos filtros, dispara o evento.
/// Filtros são combinados com AND — todos os filtros definidos precisam bater.
/// </summary>
public class CollisionRule
{
	public int?    Layer     { get; set; }  // layer do RigidBody do outro
	public string? Entity   { get; set; }  // nome da entity do outro
	public string? Component { get; set; } // se o outro tem esse component (pelo nome do tipo)
	public string? Tag      { get; set; }  // se o outro tem essa tag
	public string  Event    { get; set; }  // evento a disparar

	public CollisionRule(string eventName)
	{
		Event = eventName;
	}

	/// <summary>
	/// Testa se o outro RigidBody bate em todos os filtros definidos nesta regra.
	/// </summary>
	public bool Matches(RigidBody other)
	{
		var otherEntity = other.Entity;
		if (otherEntity == null) return false;

		// Layer — testa se o outro pertence à layer
		if (Layer.HasValue)
		{
			var mask = (ushort)(1 << Layer.Value);
			// Acessa o CollectedIn via o campo interno
			if (!other.CollectedIn[Layer.Value])
				return false;
		}

		// Entity — testa pelo nome
		if (Entity != null)
		{
			if (otherEntity.Name != Entity)
				return false;
		}

		// Tag — testa se a entity do outro tem a tag
		if (Tag != null)
		{
			if (!otherEntity.HasTag(Tag))
				return false;
		}

		// Component — testa se a entity do outro tem o component (pelo nome do tipo)
		if (Component != null)
		{
			var found = false;
			foreach (var comp in otherEntity.Components)
			{
				if (comp.GetType().Name == Component)
				{
					found = true;
					break;
				}
			}
			if (!found) return false;
		}

		return true;
	}
}

/// <summary>
/// Component que escuta colisões e dispara eventos baseado em regras configuráveis.
/// Separado do RigidBody — o RigidBody cuida da física, o CollisionListener cuida das reações.
/// </summary>
public class CollisionListener : Component
{
	private Events? events;

	/// <summary>
	/// Lista de regras: quando colidir com algo que bate nos filtros, dispara o evento.
	/// </summary>
	public List<CollisionRule> Rules { get; set; } = new();

	public override void OnCreate()
	{
		events = Entity?.GetComponent<Events>();
	}

	public override void OnDestroy()
	{
		events = null;
	}

	/// <summary>
	/// Chamado quando a entity deste component colide com outro RigidBody.
	/// Verifica todas as regras e dispara os eventos correspondentes.
	/// </summary>
	public void OnCollisionWith(RigidBody other)
	{
		if (events == null || Rules.Count == 0) return;

		foreach (var rule in Rules)
		{
			if (rule.Matches(other))
			{
				events.actions.Dispatch(rule.Event);
			}
		}
	}

	/// <summary>
	/// Simula colisão como se estivesse deslocado (dx, dy) e dispara os eventos.
	/// Não move a entidade de verdade — apenas simula.
	/// </summary>
	public void TriggerCollisions(float dx, float dy)
	{
		var body = Entity?.GetComponent<RigidBody>();
		if (body == null || Entity?.Scene == null) return;

		var pos = Entity.Position;

		// Move temporariamente
		pos.X += dx;
		pos.Y += dy;

		foreach (var other in Entity.Scene.QueryComponents<RigidBody>())
		{
			if (other.Entity == Entity) continue;
			if (!body.TestingCollisionWith(other)) continue;

			OnCollisionWith(other);
		}

		// Volta à posição original
		pos.X -= dx;
		pos.Y -= dy;
	}
}
