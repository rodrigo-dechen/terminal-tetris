namespace TerminalGameEngine.Components;

public class RigidBody: Component
{
	private Position? position; // referência ao componente Position da entidade

	private int X  => (position == null? 0: (int) MathF.Round(position.X - OriginX));
	private int X1 => X - OriginX;
	private int X2 => X1 + Width;

	private int Y  => (position == null? 0: (int) MathF.Round(position.Y - OriginY));
	private int Y1 => Y - OriginY;
	private int Y2 => Y1 + Height;

	public int    Width  { get; private set; }
	public int    Height { get; private set; }
	public bool?[] Board  { get; private set; }

	public int OriginX { get; set; } = 0;
	public int OriginY { get; set; } = 0;

	private ushort _collidedWith = 0x0000;
	private ushort _collectedIn  = 0x0000;

	public BitMask CollidedWith => new(ref _collidedWith);
	public BitMask CollectedIn  => new(ref _collectedIn);

	public Action<RigidBody>? OnCollision { get; set; }

	public RigidBody(int width, int height, bool?[]? board = null, int originX = 0, int originY = 0)
	{
		Width   = width;
		Height  = height;
		Board   = board ?? Enumerable.Repeat((bool?) true, width * height).ToArray();
		OriginX = originX;
		OriginY = originY;
	}

	public override void OnCreate()
	{
		position = Entity?.GetComponent<Position>();
	}

	public override void OnDestroy()
	{
		position = null;
	}

	private static int? PixelIndex(int width, int height, int x, int y, int ax = 0, int ay = 0)
	{
		x += ax;
		y += ay;
		if (x < 0 || x >= width || y < 0 || y >= height) return null;
		return y * width + x;
	}

	public bool? this[int x, int y, int ax = 0, int ay = 0]
	{
		get
		{
			var index = PixelIndex(Width, Height, x, y, ax, ay);
			if (!index.HasValue) return null;
			return Board[index.Value];
		}
		set
		{
			if (!value.HasValue) return;
			var index                              = PixelIndex(Width, Height, x, y, ax, ay);
			if (index.HasValue) Board[index.Value] = value.Value;
		}
	}

	public bool? this[int index]
	{
		get => Board[index];
		set
		{
			if (value.HasValue) Board[index] = value.Value;
		}
	}

	public bool? GetGlobalPixel(int globalX, int globalY)
	{
		var localX = globalX - X1;
		var localY = globalY - Y1;
		return this[localX, localY];
	}

	public bool HasGlobalCollisionPixel(int globalX, int globalY)
	{
		var p = GetGlobalPixel(globalX, globalY);
		return p.HasValue && p.Value == true;
	}

	public IEnumerable<(int X, int Y, int PixelIndex)> PixelStreamer()
	{
		if (position == null) yield break;

		for (var y = 0; y < Height; y++){
			for (var x = 0; x < Width; x++){
				var index = PixelIndex(Width, Height, x, y);

				if (index.HasValue) yield return (X1 + x, Y2 + y, index.Value);
			}
		}
	}

	public bool LayerCollision(RigidBody other) =>
		(_collidedWith & other._collectedIn) != 0;

	public bool IntersectCollision(RigidBody other)
	{
		if (position == null || other.position == null) return false;

		return
			X1 < other.X2 &&
			X2 > other.X1 &&
			Y1 < other.Y2 &&
			Y2 > other.Y1;
	}

	public bool BodyCollision(RigidBody other)
	{
		foreach (var (x, y, i) in PixelStreamer()){
			if (this[i] is not {} a) continue;

			if (other.GetGlobalPixel(x, y) is not {} b) continue;

			if (a == true && b == true) return true;
		}

		return false;
	}

	/// <summary>
	/// Mergeia outro RigidBody neste, usando posições globais.
	/// null = transparente (não mexe), true/false = sobrescreve.
	/// Uso: pilha.Merge(peça) ao fixar peça na pilha.
	/// </summary>
	public void Merge(RigidBody other)
	{
		foreach (var (x, y, i) in other.PixelStreamer())
		{
			var pixel = other[i];
			if (pixel is null) continue;

			var localX = x - X1;
			var localY = y - Y1;
			this[localX, localY] = pixel;
		}
	}

	/// <summary>
	/// Mergeia um array bool?[] neste RigidBody, com offset local.
	/// null = transparente (não mexe), true/false = sobrescreve.
	/// Uso: aplicar máscaras (line clear, etc.).
	/// </summary>
	public void Merge(bool?[] mask, int maskWidth, int maskHeight, int ax = 0, int ay = 0)
	{
		for (var y = 0; y < maskHeight; y++)
		for (var x = 0; x < maskWidth; x++)
		{
			var pixel = mask[y * maskWidth + x];
			if (pixel is null) continue;
			this[x, y, ax, ay] = pixel;
		}
	}

	public bool TestingCollisionWith(RigidBody other) =>
		LayerCollision(other) &&
		IntersectCollision(other) &&
		BodyCollision(other);

	/// <summary>
	/// Testa se haveria colisão caso este RigidBody se movesse (dx, dy).
	/// Não move a entidade de verdade — apenas simula.
	/// </summary>
	public bool WouldCollide(float dx, float dy)
	{
		if (position == null || Entity?.Scene == null) return false;

		// Move temporariamente
		position.X += dx;
		position.Y += dy;

		var colidiu = false;

		foreach (var other in Entity.Scene.QueryComponents<RigidBody>())
		{
			if (other.Entity == Entity) continue; // ignora a própria entidade
			if (TestingCollisionWith(other))
			{
				colidiu = true;
				break;
			}
		}

		// Volta à posição original
		position.X -= dx;
		position.Y -= dy;

		return colidiu;
	}

	/// <summary>
	/// Testa se haveria colisão em uma posição absoluta (x, y).
	/// Não move a entidade de verdade — apenas simula.
	/// </summary>
	public bool WouldCollideAt(float x, float y)
	{
		if (position == null) return false;
		return WouldCollide(x - position.X, y - position.Y);
	}

	public void CollidesWith(RigidBody other)
	{
		OnCollision?.Invoke(other);
		other.OnCollision?.Invoke(this);
	}
}

public ref struct BitMask
{
	private ref ushort _value;

	public BitMask(ref ushort value)
	{
		_value = ref value;
	}

	public bool this[int bit]
	{
		get => (_value & (1 << bit)) != 0;
		set
		{
			if (value)
				_value |= (ushort) (1 << bit);
			else
				_value &= (ushort) ~(1 << bit);
		}
	}

	public bool this[int start, int end]
	{
		set
		{
			for (int i = start; i <= end; i++){
				this[i] = value;
			}
		}
	}
}
