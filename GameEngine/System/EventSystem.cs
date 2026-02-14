using TerminalGameEngine.Components;
using TerminalGameEngine.Event;
using TerminalGameEngine.Scenes;
using TerminalGameEngine.Input;

namespace TerminalGameEngine.System;

public class EventSystem: ISystem
{
	public bool Running { get; set; } = true;
	public void Run()   => Running = true;
	public void Pause() => Running = false;

	private InputListener input;

	public EventSystem()
	{
		input = new InputListener();
		_     = input.StartAsync();
	}

	public void Update(Scene scene)
	{
		var keyList   = input.Dispatch();
		var deltaTime = Loop.DeltaTime;
		
		foreach (var ev in scene.QueryComponents<Events>()){
			if(ev.Entity is null) continue;
			(new Dispatcher(ev.actions, ev.triggers)).EventDispatcher(deltaTime, keyList);
		}
	}

	public void Draw(Scene scene) {}
}