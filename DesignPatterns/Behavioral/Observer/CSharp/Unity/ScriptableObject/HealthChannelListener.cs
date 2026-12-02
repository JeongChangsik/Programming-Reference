using UnityEngine;
namespace Patterns.Observer.Unity
{
    public sealed class HealthChannelListener : MonoBehaviour
    {
        [SerializeField] private HealthEventChannel channel;
        private HealthEventChannel subscribed;
        private void OnEnable()
        {
            subscribed = channel;
            if (subscribed != null) subscribed.Raised += OnRaised;
        }
        private void OnDisable()
        {
            if (subscribed != null) subscribed.Raised -= OnRaised;
            subscribed = null;
        }
        private void OnRaised(HealthChanged value) => Debug.Log($"Channel: {value.Current}", this);
    }
}
