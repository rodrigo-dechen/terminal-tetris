namespace TerminalGameEngine.Event;

public class Actions : IActions, IEventLister
{
	// O dicionário unificado: EventName -> (SortedDictionary de EventLayer -> Lista de Handlers)
	public Dictionary<string, SortedDictionary<int, List<IEventHandler>>> EventList { get; } = new();
    
	
	public IEventHandler On(string eventName, Action handler)
	{
		var subscription = new Subscription(eventName, handler, RemoveAction()); // Cria a instância
		AddHandlerInternal(subscription);
		return subscription;
	}

	public IEventHandler Once(string eventName, Action handler)
	{
		var subscription = new OnceSubscription(eventName, handler, RemoveAction());
		AddHandlerInternal(subscription);
		return subscription;
	}
    
	public IEventHandler Layer(int drawLayer, Action handler)
	{
		var layerSubscription = new LayerSubscription(drawLayer, handler, RemoveAction());
		AddHandlerInternal(layerSubscription);
		return layerSubscription;
	}

	/// <summary>
	/// Dispara um evento pelo nome — executa todos os handlers registrados para esse evento.
	/// </summary>
	public void Dispatch(string eventName)
	{
		if (!EventList.TryGetValue(eventName, out var layers)) return;

		foreach (var layer in layers)
		{
			foreach (var handler in layer.Value)
			{
				handler.Execute();
			}
		}
	}

	public void Off(string eventName, Action handler)
	{
		if (!EventList.TryGetValue(eventName, out var layerList)) return;
		List<IEventHandler> removeHandlers = new();

		foreach (var eventHandler in layerList.Values.SelectMany(handlerList => handlerList))
		{
			if (eventHandler is not BaseEventHandler baseHandler) continue;

			if (baseHandler.GetHandler() != handler) continue;

			removeHandlers.Add(eventHandler);
		}

		foreach (var handlerToRemove in removeHandlers)
		{
			layerList[handlerToRemove.EventLayer].Remove(handlerToRemove);

			if (layerList[handlerToRemove.EventLayer].Count > 0) continue;

			layerList.Remove(handlerToRemove.EventLayer);
		}
	}

	
	
	
	private SortedDictionary<int, List<IEventHandler>> GetLayerListForEventHandler(IEventHandler eventHandler)
	{
		if (!EventList.TryGetValue(eventHandler.EventName, out var layerList))
		{
			return EventList[eventHandler.EventName] = new();
		}

		return layerList;
	}

	private List<IEventHandler> GetHandlerListForEventHandler(IEventHandler eventHandler)
	{
		var layerList = GetLayerListForEventHandler(eventHandler);

		if (!layerList.TryGetValue(eventHandler.EventLayer, out var HandlerList))
		{
			return layerList[eventHandler.EventLayer] = new();
		}

		return HandlerList;
	}

	private void AddHandlerInternal(IEventHandler handler)
	{
		var layeredHandlers = GetHandlerListForEventHandler(handler);

		layeredHandlers.Add(handler);
	}

	private Func<IEventHandler, bool> RemoveAction()
	{
		return (IEventHandler handler) =>
		{
			var handlerList = GetHandlerListForEventHandler(handler);
			handlerList.Remove(handler);

			if (handlerList.Count != 0) return true;

			var layerList = GetLayerListForEventHandler(handler);
			layerList.Remove(handler.EventLayer);
			return true;
		};
	}

	
	
	
	
	private abstract class BaseEventHandler(
		string                    eventName,
		Action             handler,
		Func<IEventHandler, bool> remove,
		int                       eventLayer = 0
	) : IEventHandler
	{
		protected readonly Action handler = handler;
		internal         bool          IsPausedInternal { get; private set; } = false;
		public           string        EventName        { get; }              = eventName;
		public           int           EventLayer       { get; }              = eventLayer;

		
		public void Execute()
		{
			if (!IsPausedInternal) handler.Invoke();
		}

		internal Action GetHandler() => handler;

		public void Play()
		{
			IsPausedInternal = false;
		}

		public void Pause()
		{
			IsPausedInternal = true;
		}

		public void Remove()
		{
			remove(this);
		}
	}

	private class Subscription(string eventName, Action handler, Func<IEventHandler, bool> remove)
		: BaseEventHandler(eventName, handler, remove);

	private class OnceSubscription(string eventName, Action handler, Func<IEventHandler, bool> remove)
		: BaseEventHandler(eventName, handler, remove)
	{
		public new void Execute()
		{
			if (!IsPausedInternal)
			{
				handler.Invoke();
				Remove();
			}
		}
	}
    
	private class LayerSubscription(int drawLayer, Action handler, Func<IEventHandler, bool> remove)
		: BaseEventHandler("GameDrawLayer", handler, remove, drawLayer)
	{
		public new void Execute()
		{
			if (!IsPausedInternal)
			{
				handler.Invoke();
				Remove();
			}
		}
	}
	
	
}