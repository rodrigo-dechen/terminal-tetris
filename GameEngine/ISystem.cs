namespace TerminalGameEngine;

public interface ISystem
{
	public bool Running { get; set; }
	public void Run();
	public void Pause();
	
	public void Update(Scene scene);
	public void Draw(Scene   scene);
}