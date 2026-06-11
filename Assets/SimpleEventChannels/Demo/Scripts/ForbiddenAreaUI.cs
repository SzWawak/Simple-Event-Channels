using SimpleEventChannels.Demo.Events;
using UnityEngine;

namespace SimpleEventChannels.Demo
{
    public class ForbiddenAreaUI : MonoBehaviour
    {
        [SerializeField] private PlayerInForbiddenAreaEventChannel eventChannel = null;
        [SerializeField] private GameObject forbiddenAreaScreen = null;

        private void Start()
        {
            // Initialize channel to assign it from EventChannelsStorage in case it's null
            eventChannel = eventChannel.InitializeChannel();

            // Subscribe HandlePlayerEnteredForbiddenArea on event
            eventChannel.Subscribe<PlayerInForbiddenAreaEvent>(HandlePlayerEnteredForbiddenArea);

            forbiddenAreaScreen.SetActive(false);
        }

        private void OnDestroy()
        {
            // Unsubscribe from event on destroy
            if (eventChannel == null) return;
            eventChannel.Unsubscribe<PlayerInForbiddenAreaEvent>(HandlePlayerEnteredForbiddenArea);
        }

        private void HandlePlayerEnteredForbiddenArea(PlayerInForbiddenAreaEvent evt)
        {
            forbiddenAreaScreen.SetActive(evt.Entered);
        }
    }
}