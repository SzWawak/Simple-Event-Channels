using UnityEngine;

namespace SimpleEventChannels.Demo
{
    public class HealthPointUI : MonoBehaviour
    {
        [SerializeField] private GameObject fillObject = null;

        public void Setup(bool value)
        {
            fillObject.SetActive(value);
        }
    }
}

