using System;
using SimpleEventChannels;
using SimpleEventChannels.Events;
using UnityEngine;

namespace SimpleEventChannels.Demo
{
    public class HealthPanelUI : MonoBehaviour
    {
        [SerializeField] private HealthPointUI healthPointPrefab = null;
        [SerializeField] private PlayerHealthUpdatedEventChannel eventChannel = null;

        private void Awake()
        {
            // Initialize channel to assign it from EventChannelsStorage in case it's null
            eventChannel = eventChannel.InitializeChannel();

            // Subscribe HandlePlayerEnteredForbiddenArea on event
            eventChannel.Subscribe<PlayerHealthUpdatedEvent>(HandleHealthUpdated);
        }

        private void OnDestroy()
        {
            // Unsubscribe from event on destroy
            if (eventChannel == null) return;

            eventChannel.Unsubscribe<PlayerHealthUpdatedEvent>(HandleHealthUpdated);
        }

        private void HandleHealthUpdated(PlayerHealthUpdatedEvent evt)
        {
            ClearHealthPoints();

            for (int i = 0; i < evt.MaxHealth; i++)
            {
                HealthPointUI healthPoint = Instantiate(healthPointPrefab, transform);
                healthPoint.Setup(i < evt.CurrentHealth);
            }
        }

        private void ClearHealthPoints()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }
    }
}

