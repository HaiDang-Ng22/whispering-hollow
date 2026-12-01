using UnityEngine;
using BenVang.Player;

namespace BenVang.Gameplay
{
    public sealed class HidingSpot : MonoBehaviour
    {
        private int spotId;

        private void Awake()
        {
            spotId = GetInstanceID();
        }

        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RegisterHidingSpot(spotId, true);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RegisterHidingSpot(spotId, false);
            }
        }
    }
}
