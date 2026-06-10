using System;
using UnityEngine;

namespace SimpleEventChannels
{
    public abstract class EventChannel<T> : EventChannelBase where T : IEvent
    {
        [SerializeField] private bool notifyOnRaise = false;

        public event Action<T> OnEvent;

        public sealed override Type GetEventType() => typeof(T);
        
        public override void Raise<TArgs>(TArgs args)
        {
            if (notifyOnRaise)
            {
                Debug.Log($"Raised event on {name}.");
            }

            if (args is T tArgs)
            {
                OnEvent?.Invoke(tArgs);
            }
        }

        public void Raise(T args)
        {
            if (notifyOnRaise)
            {
                Debug.Log($"Raised event on {name}.");
            }

            Raise<T>(args);
        }

        public override IDisposable Subscribe<TArgs>(Action<TArgs> handler)
        {
            if (handler is Action<T> tHandler)
            {
                OnEvent += tHandler;
                return new Subscription(() => OnEvent -= tHandler);
            }

            Debug.LogWarning($"[EventChannel<{typeof(T)}>] Subscribe: handler type mismatch {handler?.GetType()}");
            return null;
        }

        public override void Unsubscribe<TArgs>(Action<TArgs> handler)
        {
            if (handler is Action<T> tHandler)
            {
                OnEvent -= tHandler;
            }
        }
        
        private class Subscription : IDisposable
        {
            private Action _dispose;
            private bool _disposed;
            public Subscription(Action dispose) => _dispose = dispose;
            public void Dispose() { if (_disposed) return; _dispose?.Invoke(); _disposed = true; }
        }
    }
}