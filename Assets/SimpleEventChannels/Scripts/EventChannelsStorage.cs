using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SimpleEventChannels
{
    [CreateAssetMenu(fileName = "EventChannelsStorage", menuName = "SimpleEventChannels/EventChannelsStorage")]
    public class EventChannelsStorage : ScriptableObject
    {
        [Tooltip("List of all event channels to look from in case of null referance.")]
        [SerializeField] private List<EventChannelBase> eventChannels = new();

        /// <summary>
        /// Method returns true if EventChannel T is available in the storage.
        /// </summary>
        public bool TryGetEventChannel<T>(out T eventChannel) where T : EventChannelBase
        {
            eventChannel = eventChannels.FirstOrDefault(c => c is T) as T;
            return eventChannel != null;
        }
    }
}

