using System;
using UnityEngine;

namespace SimpleEventChannels
{
    public abstract class EventChannel<T> : EventChannelBase where T : IEvent
    {
        [Tooltip("Log a message to the console everytime the event is raised on this event channel.")]
        [SerializeField] private bool notifyOnRaise = false;

        public event Action<T> OnEvent;

        public sealed override Type GetEventType() => typeof(T);
        
        /// <summary>
        /// Raise an event on the event channel.
        /// </summary>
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

        /// <summary>
        /// Subscribe to the event on the event channel. Subscription can be used as IDisposable.
        /// </summary>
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

        /// <summary>
        /// Unsubscribe from the event on the event channel.
        /// </summary>
        public override void Unsubscribe<TArgs>(Action<TArgs> handler)
        {
            if (handler is Action<T> tHandler)
            {
                OnEvent -= tHandler;
            }
        }
        
        private class Subscription : IDisposable
        {
            private readonly Action _dispose;
            private bool _disposed;
            public Subscription(Action dispose) => _dispose = dispose;

            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }

            protected virtual void Dispose(bool disposing)
            {
                if (_disposed) return;

                if (disposing)
                {
                    _dispose?.Invoke();
                }

                _disposed = true;
            }
        }
    }
}