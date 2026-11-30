using System.Collections.Generic;
using UnityEngine;

namespace SimpleEventChannels.Demo
{
    public class GroundCheck : MonoBehaviour
    {
        public bool IsGrounded { get; private set; } = true;

        private readonly HashSet<Collider> groundColliders = new();

        private void OnTriggerEnter(Collider other)
        {
            if (groundColliders.Contains(other)) return;

            groundColliders.Add(other);
            UpdateGrounded();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!groundColliders.Contains(other)) return;

            groundColliders.Remove(other);
            UpdateGrounded();
        }

        private void UpdateGrounded() => IsGrounded = groundColliders.Count > 0;
    }
}
