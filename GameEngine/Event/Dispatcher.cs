using TerminalGameEngine.Input;

namespace TerminalGameEngine.Event;

public class Dispatcher(Actions actions, Triggers triggers)
{
	private void Dispatch(string eventName)
	{
		if (!actions.EventList.TryGetValue(eventName, out var layers)) return;
		
		// SortedDictionary já garante a ordem crescente das camadas (layers)
		foreach (var layer in layers)
		{
			foreach (var handler in layer.Value)
			{
				handler.Execute();
			}
		}
	}
	
	public void EventDispatcher(double deltaTime, List<KeyEvent> keyList)
	{
		foreach (var eventName in triggers.Tick(deltaTime, keyList))
		{
			Dispatch(eventName);
		}
	}

	public void DispatchGameLoop()
	{
		Dispatch("OnGameLoop");
	}

	public void DispatchGameDraw()
	{
		Dispatch("OnGameDraw");
	}

	public void DispatchLayers()
	{
		Dispatch("GameDrawLayer");
	}
}