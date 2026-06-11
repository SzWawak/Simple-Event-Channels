using UnityEngine;

namespace SimpleEventChannels.Events
{
    public struct PlayerHealthUpdatedEvent : IEvent
    {
        public int CurrentHealth { get; }
        public int MaxHealth { get; }

        public PlayerHealthUpdatedEvent(int currentHealth, int maxHealth)
        {
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }
    }


    [CreateAssetMenu(
        fileName = "PlayerHealthUpdated EventChannel",
        menuName = "SimpleEventChannels/EventChannels/PlayerHealthUpdated EventChannel"
    )]
    public class PlayerHealthUpdatedEventChannel : EventChannel<PlayerHealthUpdatedEvent>
    {
        // Custom Raise() overload to simplify raising an event.
        // In this case it's by providing 2 ints instead of manualy creating new PlayerHealthUpdatedEvent struct.
        // (currently unused in demo)
        public void Raise(int currentHealth, int maxHealth) => Raise(new PlayerHealthUpdatedEvent(currentHealth, maxHealth));
    }
}
