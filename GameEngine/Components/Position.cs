namespace TerminalGameEngine.Components;

public class Position(): Component
{
	public PositionLocal Local { get; } = new();

	public float X
	{
		get => GetGlobal().X;
		set => SetGlobal(value, Y);
	}

	public float Y
	{
		get => GetGlobal().Y;
		set => SetGlobal(X, value);
	}
	
	public int aX
	{
		get => (int) MathF.Round(X);
	}

	public int aY
	{
		get => (int) MathF.Round(Y);
	}

	private (float X, float Y) GetGlobal()
	{
		float gx = Local.X;
		float gy = Local.Y;

		var current = Entity?.Parent;
		while (current != null){
			var position = current.GetComponent<Position>();

			if (position != null){
				gx += position.Local.X;
				gy += position.Local.Y;
			}

			current = current.Parent;
		}

		return (gx, gy);
	}

	private void SetGlobal(float x, float y)
	{
		var parent = Entity?.Parent;

		if (parent == null){
			Local.X = x;
			Local.Y = y;
		}
		else{
			var parentGlobal = parent.GetComponent<Position>()!.GetGlobal();
			Local.X = (x - parentGlobal.X);
			Local.Y = (y - parentGlobal.Y);
		}
	}

	public class PositionLocal
	{
		public float X { get; set; }
		public float Y { get; set; }

		public override string ToString() => $"Local({X}, {Y})";
	}

	public override string ToString()
	{
		var (gx, gy) = GetGlobal();
		return $"Global({gx}, {gy}) / {Local}";
	}
}