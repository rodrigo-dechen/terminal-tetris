using TerminalGameEngine.Renderer;

namespace TerminalGameEngine.Components;

public class Sprite: Component
{
	private Image[] images = [];

	public Image[] Images
	{
		get => images;
		set => images = value;
	}

	/// <summary>
	/// Propriedade write-only para YAML: "image:" (singular) seta o primeiro frame.
	/// Em YAML: image: { colors: ..., sprite: ... }
	/// </summary>
	public Image? Image
	{
		set { if (value != null) Images = [value]; }
	}

	public int     Index   { get; private set; } = 0;
	public float   OriginX { get; set; }         = 0;
	public float   OriginY { get; set; }         = 0;

	private bool visible = true;

	// Construtor vazio para YAML
	public Sprite() {}

	// Construtor com imagens para código
	public Sprite(params Image[] images)
	{
		this.images = images;
	}

	public Image? Current => Images.Length > 0 ? Images[Index] : null;

	public void SetFrame(int index)
	{
		if (index >= 0 && index < Images.Length)
			Index = index;
	}
	
	public void Show() => visible = true;
	public void Hide() => visible = false;

	public bool Visible
	{
		get => visible;
		set => visible = value;
	}
}