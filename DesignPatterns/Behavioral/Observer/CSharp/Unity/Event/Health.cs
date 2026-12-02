using System;
using UnityEngine;
namespace Patterns.Observer.Unity
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximum = 100;
        public int Current { get; private set; }
        public event Action<HealthChanged> Changed;
        private void Awake() => Current = maximum;
        public void Damage(int amount)
        {
            int previous = Current;
            Current = Mathf.Max(0, Current - Mathf.Max(0, amount));
            if (previous != Current) Changed?.Invoke(new HealthChanged(previous, Current));
        }
    }
}
