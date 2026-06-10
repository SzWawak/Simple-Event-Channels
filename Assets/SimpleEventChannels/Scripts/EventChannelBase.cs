using System;
using UnityEngine;

namespace SimpleEventChannels
{
    public abstract class EventChannelBase : ScriptableObject
    {
        public abstract Type GetEventType();

        public abstract void Raise<TArgs>(TArgs args);

        public abstract IDisposable Subscribe<TArgs>(Action<TArgs> handler);

        public abstract void Unsubscribe<TArgs>(Action<TArgs> handler);
    }

    public static class EventChannelExtensions
    {
        public static T InitializeChannel<T>(this T channel) where T : EventChannelBase
        {
            if (channel != null)
                return channel;

            Debug.LogWarning($"At least one event channel of type {typeof(T).Name} is not assigned");

            EventChannelsStorage storage = Resources.Load<EventChannelsStorage>("EventChannelsStorage");

            if (storage == null)
            {
                Debug.LogError("Event channels storage is inaccessible!");
                return null;
            }

            if (!storage.TryGetEventChannel(out T foundChannel))
            {
                Debug.LogError("Event channel is not present in event channels storage!");
                return null;
            }

            return foundChannel;
        }
    }
}