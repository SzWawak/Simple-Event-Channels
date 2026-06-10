using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SimpleEventChannels
{
    [CreateAssetMenu(fileName = "EventChannelsStorage", menuName = "SimpleEventChannels/EventChannelsStorage")]
    public class EventChannelsStorage : ScriptableObject
    {
        [SerializeField] private List<EventChannelBase> eventChannels = new();

        public bool TryGetEventChannel<T>(out T eventChannel) where T : EventChannelBase
        {
            eventChannel = eventChannels.FirstOrDefault(c => c is T) as T;
            return eventChannel != null;
        }
    }
}

