using UnityEngine;

namespace SimpleEventChannels.Events
{
    public struct PlayerDiedEvent : IEvent
    {
    }


    [CreateAssetMenu(
        fileName = "PlayerDied EventChannel",
        menuName = "SimpleEventChannels/EventChannels/PlayerDied EventChannel"
    )]
    public class PlayerDiedEventChannel : EventChannel<PlayerDiedEvent>
    {

    }
}
