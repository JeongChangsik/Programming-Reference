using UnityEngine;
namespace Patterns.Observer.Unity
{
    public sealed class HealthListener : MonoBehaviour
    {
        [SerializeField] private Health source;
        private Health subscribed;
        private void OnEnable()
        {
            subscribed = source;
            if (subscribed != null) subscribed.Changed += OnChanged;
        }
        private void Start()
        {
            // Start에서는 활성 씬 객체의 Awake 초기화가 끝난 상태를 조회한다.
            if (subscribed != null) Debug.Log($"Initial health: {subscribed.Current}", this);
        }
        private void OnDisable()
        {
            // 실제 구독한 소스에서 해제하여 참조 변경 시 누수를 방지한다.
            if (subscribed != null) subscribed.Changed -= OnChanged;
            subscribed = null;
        }
        private void OnChanged(HealthChanged value) => Debug.Log($"Health: {value.Current}", this);
    }
}
