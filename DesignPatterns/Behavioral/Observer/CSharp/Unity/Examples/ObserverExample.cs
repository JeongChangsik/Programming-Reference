using UnityEngine;
namespace Patterns.Observer.Unity
{
    public sealed class ObserverExample : MonoBehaviour
    {
        [SerializeField] private Health health;
        private void Start()
        {
            if (health != null) health.Damage(20);
        }
    }
}
