using TerminalGameEngine.Components;
using TerminalGameEngine.Scenes;

namespace TerminalGameEngine.System;

public class RenderSystem: ISystem
{
	public bool Running { get; set; } = true;
	public void Run() => Running = true;
	public void Pause() => Running = false;
	
	public void Update(Scene scene) {}

	public void Draw(Scene scene)
	{
		//Terminal.Log("DrawSystem.Draw");

		var cameras = scene.QueryComponents<Camera>().ToList();

		foreach (var camera in cameras){
			camera.Reset();
		}
		
		foreach (var sprite in scene.QueryComponents<Sprite>()){
			if(sprite.Entity is null) continue;	
			if(!sprite.Visible) continue;	
			
			foreach (var camera in cameras){
				if(camera.Entity is null) continue;	
				
				foreach (var image in sprite.Images){
					
					var x = (int) (sprite.Entity.Position.X - camera.Entity.Position.X);
					var y = (int) (sprite.Entity.Position.Y - camera.Entity.Position.Y);
					//Terminal.Log($"Image position: x={x}, y={y}");
					
					camera.SetImage(image, x, y);
				}
			}
		}

		foreach (var camera in cameras){
			camera.Draw();
		}
	}
}