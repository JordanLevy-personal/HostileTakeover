using HostileTakeover.Runtime;
using UnityEngine;

namespace HostileTakeover.Gameplay.Economy
{
    public sealed class PlayerCollector : MonoBehaviour
    {
        private CapitalWallet _wallet;

        public void Initialize(CapitalWallet wallet)
        {
            _wallet = wallet;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var pickup = other.GetComponent<CapitalPickup>();
            if (pickup == null || _wallet == null)
            {
                return;
            }

            pickup.Collect(_wallet);
        }
    }
}
