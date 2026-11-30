using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleEventChannels
{
    public class EventChannelsHandler : MonoBehaviour
    {
        [Tooltip("List of all event channels to be handled by this component.")]
        [SerializeField] private EventChannelBase[] channels;

        [Header("Debug")]
        
        [Tooltip("Log a message to the console everytime the event is raised using this handler.")]
        [SerializeField] private bool notifyOnRaise = false;

        private readonly Dictionary<Type, EventChannelBase> channelsLookup = new();
        
        private void Awake()
        {
            EnsureInitialized();
        }

        /// <summary>
        /// Raise the event.
        /// </summary>
        public void Raise<T>(T evt) where T : IEvent
        {
            if (TryGetChannel<T>(out EventChannel<T> channel))
            {
                if (notifyOnRaise)
                {
                    Debug.Log($"Raised event on {typeof(T)} from {gameObject.name}.");
                }

                channel.Raise(evt);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried raising on {typeof(T)} but isn't connected to the channel!");
            }
        }

        /// <summary>
        /// Subscribe to the event.
        /// </summary>
        public void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            if (TryGetChannel(out EventChannel<T> channel))
            {
                channel.Subscribe(handler);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried subscribing to {typeof(T)} but isn't connected to the channel!");
            }
        }

        /// <summary>
        /// Unsubscribe from the event.
        /// </summary>
        public void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            if (TryGetChannel(out EventChannel<T> channel))
            {
                channel.Unsubscribe(handler);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried unsubscribing from {typeof(T)} but isn't connected to the channel!");
            }
        }

        private bool TryGetChannel<T>(out EventChannel<T> channel) where T : IEvent
        {
            EnsureInitialized();

            if (channelsLookup.TryGetValue(typeof(T), out EventChannelBase channelBase))
            {
                channel = channelBase as EventChannel<T>;
                return channel != null;
            }
            
            channel = null;
            return false;
        }
        
        private void EnsureInitialized()
        {
            if (channelsLookup.Count > 0) return;
            channelsLookup.Clear();

            if (channels == null || channels.Length == 0) return;

            foreach (EventChannelBase ch in channels)
            {
                if (ch == null) continue;
                var evType = ch.GetEventType();
                if (evType == null)
                {
                    Debug.LogWarning($"EventChannelsHandler: channel {ch.name} returned null GetEventType().");
                    continue;
                }

                if (!channelsLookup.ContainsKey(evType))
                    channelsLookup.Add(evType, ch);
                else
                    Debug.LogWarning($"EventChannelsHandler: duplicate channel for {evType} on {name}. Ignoring extra entry ({ch.name}).");
            }
        }
    }
}