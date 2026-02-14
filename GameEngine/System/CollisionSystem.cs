using TerminalGameEngine.Components;

namespace TerminalGameEngine.System;

public class CollisionSystem: ISystem
{
	private readonly HashSet<RigidBody> Bodies = new();

	public bool Running             { get; set; } = true;
	public void Run()               => Running = true;
	public void Pause()             => Running = false;

	public void Update(Scene scene)
	{
		var bodyList = scene.QueryComponents<RigidBody>().ToList();

		TestCollisions(bodyList);
	}
	
	public void Draw(Scene   scene) {}


	public void AddBody(RigidBody    rigidBody) => Bodies.Add(rigidBody);
	public void RemoveBody(RigidBody rigidBody) => Bodies.Remove(rigidBody);


	public void AddBodies(IEnumerable<RigidBody> bodies)
	{
		foreach (var body in bodies) Bodies.Add(body);
	}

	public void RemoveBodies(IEnumerable<RigidBody> bodies)
	{
		foreach (var body in bodies) Bodies.Remove(body);
	}


	private IEnumerable<(RigidBody a, RigidBody b)> LoopDifferentBodies(List<RigidBody> bodyList)
	{
		var total = bodyList.Count;

		for (var i = 0; i < total; i++)
		for (var j = i + 1; j < total; j++){
			var a = bodyList[i];
			var b = bodyList[j];

			if (a.Entity == b.Entity) continue; // Mesma entidade
			if (a == b) continue; // Mesmo body

			yield return (a, b);
		}
	}

	/// <summary>
	/// Notifica os CollisionListeners de uma entity sobre a colisão com outro RigidBody.
	/// </summary>
	private static void NotifyListeners(RigidBody self, RigidBody other)
	{
		var listener = self.Entity?.GetComponent<CollisionListener>();
		listener?.OnCollisionWith(other);
	}

	public void TestCollisions(List<RigidBody> bodyList)
	{
		foreach (var (a, b) in LoopDifferentBodies(bodyList)){
			var aHitsB = a.LayerCollision(b);
			var bHitsA = b.LayerCollision(a);

			// Se nao colidem em nenhuma camada, nao colidem
			if (!aHitsB && !bHitsA) continue;

			// Se a area não coincidirem, nao colidem
			if (!a.IntersectCollision(b)) continue;

			// Se nao colidem em nenhum pixel, nao colidem
			if (!a.BodyCollision(b)) continue;

			if (aHitsB) a.CollidesWith(b);
			if (bHitsA) b.CollidesWith(a);

			// Notifica CollisionListeners
			NotifyListeners(a, b);
			NotifyListeners(b, a);
		}
	}
}