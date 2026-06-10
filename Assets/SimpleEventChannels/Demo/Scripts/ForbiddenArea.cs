using SimpleEventChannels.Demo.Events;
using UnityEngine;

namespace SimpleEventChannels.Demo
{
    public class ForbiddenArea : MonoBehaviour
    {
        [SerializeField] private PlayerInForbiddenAreaEventChannel eventChannel = null;

        private void Start()
        {
            // Initialize channel to assign it from EventChannelsStorage in case it's null
            eventChannel = eventChannel.InitializeChannel();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out DemoPlayerController _)) return;

            eventChannel.Raise(new PlayerInForbiddenAreaEvent(true));
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.TryGetComponent(out DemoPlayerController _)) return;

            eventChannel.Raise(new PlayerInForbiddenAreaEvent(false));
        }
    }
}