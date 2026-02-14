using TerminalGameEngine.Input;

namespace TerminalGameEngine.Event;

public class Triggers: ITriggers
{
	private readonly Dictionary<KeyEvent, IInputEvent> _keyBindings     = new();
	private readonly List<InternalScheduledEvent>      _scheduledEvents = new();
	private readonly List<InternalRepeatingEvent>      _repeatingEvents = new();

	// --- Classes Internas para Gerenciamento de Eventos ---
	private class BaseManagedEvent(
		string eventName,
		Func<object, bool> removeAction
	) : IManagedEvent
	{
		public string EventName { get; set; } = eventName;
		public bool   IsActive  { get; set; } = true;

		public void Play()
		{
			IsActive = true;
		}

		public void Pause()
		{
			IsActive = false;
		}

		public void Remove()
		{
			removeAction(this);
		}
	}

	private class InternalInputEvent(KeyEvent keyEvent, string eventName, Func<object, bool> removeAction)
		: BaseManagedEvent(eventName, removeAction), IInputEvent
	{
		public KeyEvent KeyEvent { get; set; } = keyEvent;
	}

	private class InternalScheduledEvent(string eventName, double interval, Func<object, bool> removeAction) : BaseManagedEvent(eventName, removeAction), IScheduleEvent
	{
		public  double Interval { get; set; } = interval;
		private double _remainingTime = interval;

		public bool Tick(double deltaTime)
		{
			if (!IsActive) return false;

			_remainingTime -= deltaTime;
			if (!(_remainingTime <= 0)) return false;
			
			Remove();
			return true;
		}

		public void Reset(double? newInterval = null)
		{
			_remainingTime = Interval = newInterval ?? Interval;
		}
	}

	private class InternalRepeatingEvent(string eventName, double interval, Func<object, bool> removeAction) : BaseManagedEvent(eventName, removeAction), IRepeatingEvent
	{
		public  double Interval      { get; set; } = interval;
		private double _remainingTime = interval;

		public bool Tick(double deltaTime)
		{
			if (!IsActive) return false;

			_remainingTime -= deltaTime;
			if (_remainingTime > 0) return false;
			
			_remainingTime += Interval;
			return true;
		}

		public void Reset(double? newInterval = null)
		{
			_remainingTime = Interval = newInterval ?? Interval;
		}
	}

	// --- Métodos Públicos de IEventScheduler ---
	public IInputEvent Bind(KeyEvent keyEvent, string eventName)
	{
		return _keyBindings[keyEvent] = new InternalInputEvent(keyEvent, eventName, o =>
		{
			if(o != _keyBindings[keyEvent]) return false;
			_keyBindings.Remove(keyEvent);
			return true;
		});
	}

	public IScheduleEvent Schedule(string eventName, double interval)
	{
		var scheduledEvent = new InternalScheduledEvent(eventName, interval, o =>
		{
			if(o is not InternalScheduledEvent e) return false;
			_scheduledEvents.Remove(e);
			return true;
		});
		_scheduledEvents.Add(scheduledEvent);
		return scheduledEvent;
	}

	public IRepeatingEvent Repeat(string eventName, double interval)
	{
		var repeatingEvent = new InternalRepeatingEvent(eventName, interval, o =>
		{
			if(o is not InternalRepeatingEvent e) return false;
			_repeatingEvents.Remove(e);
			return true;
		});
		_repeatingEvents.Add(repeatingEvent);
		return repeatingEvent;
	}

	public IEnumerable<string> Tick(double deltaTime, IEnumerable<KeyEvent> pressedKeysThisFrame)
	{
		var eventsToTrigger = new List<string>();

		// 1. Processa eventos de teclado
		foreach (var keyEvent in pressedKeysThisFrame)
		{
			if (_keyBindings.TryGetValue(keyEvent, out var inputEvent))
			{
				eventsToTrigger.Add(inputEvent.EventName);
			}
		}

		// 2. Processa eventos agendados
		// Itera de trás para frente para remover com segurança os eventos que já foram disparados ou cancelados
		for (var i = _scheduledEvents.Count - 1; i >= 0; i--)
		{
			var scheduledEvent = _scheduledEvents[i];
			if (scheduledEvent.Tick(deltaTime))
			{
				eventsToTrigger.Add(scheduledEvent.EventName);
			}

			if (!scheduledEvent.IsActive) // Se foi disparado ou cancelado
			{
				_scheduledEvents.RemoveAt(i);
			}
		}

		// 3. Processa eventos repetitivos
		// Não remove imediatamente, pois eles continuam ativos até serem cancelados explicitamente
		foreach (var repeatingEvent in _repeatingEvents)
		{
			if (repeatingEvent.IsActive && repeatingEvent.Tick(deltaTime))
			{
				eventsToTrigger.Add(repeatingEvent.EventName);
			}
		}

		// Limpa eventos repetitivos que foram cancelados externamente
		_repeatingEvents.RemoveAll(e => !e.IsActive);

		return eventsToTrigger;
	}
}