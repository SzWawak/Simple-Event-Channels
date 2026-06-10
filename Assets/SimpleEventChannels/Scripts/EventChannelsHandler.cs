using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimpleEventChannels
{
    public class EventChannelsHandler : MonoBehaviour
    {
        [SerializeField] private EventChannelBase[] channels;

        [Header("Debug")]
        [SerializeField] private bool notifyOnRaise = false;

        private readonly Dictionary<Type, EventChannelBase> channelsLookup = new();
        
        private void Awake()
        {
            EnsureInitialized();
        }

        public void Raise<T>(T evt) where T : IEvent
        {
            if (TryGetChannel<T>(out EventChannelBase channel))
            {
                if (notifyOnRaise)
                {
                    Debug.Log($"Raised event on {name} from {gameObject.name}.");
                }

                channel.Raise<T>(evt);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried raising on {typeof(T)} but isn't connected to the channel!");
            }
        }

        public void Subscribe<T>(Action<T> handler) where T : IEvent
        {
            if (TryGetChannel<T>(out EventChannelBase channel))
            {
                channel.Subscribe<T>(handler);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried subscribing to {typeof(T)} but isn't connected to the channel!");
            }
        }

        public void Unsubscribe<T>(Action<T> handler) where T : IEvent
        {
            if (TryGetChannel<T>(out EventChannelBase channel))
            {
                channel.Unsubscribe<T>(handler);
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} tried unsubscribing from {typeof(T)} but isn't connected to the channel!");
            }
        }

        private bool TryGetChannel<T>(out EventChannelBase channel)
        {
            EnsureInitialized();
            
            return channelsLookup.TryGetValue(typeof(T), out channel);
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