using SimpleEventChannels;
using SimpleEventChannels.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SimpleEventChannels.Demo
{
    public class DeathScreenUI : MonoBehaviour
    {
        [SerializeField] private GameObject deathScreenObject = null;
        [SerializeField] private PlayerDiedEventChannel eventChannel = null;

        private void Start()
        {
            // Initialize channel to assign it from EventChannelsStorage in case it's null
            eventChannel = eventChannel.InitializeChannel();

            // Subscribe HandlePlayerEnteredForbiddenArea on event
            eventChannel.Subscribe<PlayerDiedEvent>(HandlePlayerDeath);

            deathScreenObject.SetActive(false);
        }

        private void OnDestroy()
        {
            // Unsubscribe from event on destroy
            if (eventChannel == null) return;

            eventChannel.Unsubscribe<PlayerDiedEvent>(HandlePlayerDeath);
        }

        public static void ResetDemo()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void HandlePlayerDeath(PlayerDiedEvent evt)
        {
            deathScreenObject.SetActive(true);
        }
    }

}
