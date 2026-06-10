using UnityEngine;

namespace SimpleEventChannels.Demo.Events
{
    public struct PlayerInForbiddenAreaEvent : IEvent
    {
        public bool Entered { get; }

        public PlayerInForbiddenAreaEvent(bool entered)
        {
            Entered = entered;
        }
    }


    [CreateAssetMenu(
        fileName = "PlayerInForbiddenArea EventChannel", 
        menuName = "SimpleEventChannels/EventChannels/PlayerInForbiddenArea EventChannel"
    )]
    public class PlayerInForbiddenAreaEventChannel : EventChannel<PlayerInForbiddenAreaEvent>
    {
        
    }
}
