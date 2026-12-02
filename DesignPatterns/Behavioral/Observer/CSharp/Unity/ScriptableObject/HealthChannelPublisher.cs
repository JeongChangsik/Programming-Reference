using UnityEngine;
namespace Patterns.Observer.Unity
{
    public sealed class HealthChannelPublisher : MonoBehaviour
    {
        [SerializeField] private Health source;
        [SerializeField] private HealthEventChannel channel;
        private Health subscribed;
        private void OnEnable()
        {
            subscribed = source;
            if (subscribed != null) subscribed.Changed += Forward;
        }
        private void OnDisable()
        {
            if (subscribed != null) subscribed.Changed -= Forward;
            subscribed = null;
        }
        private void Forward(HealthChanged value)
        {
            if (channel != null) channel.Raise(value);
        }
    }
}
