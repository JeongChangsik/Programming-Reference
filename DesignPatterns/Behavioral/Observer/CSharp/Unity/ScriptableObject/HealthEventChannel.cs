using UnityEngine;
namespace Patterns.Observer.Unity
{
    // 구체적인 비제네릭 에셋 타입으로 Inspector 직렬화를 지원한다.
    [CreateAssetMenu(menuName = "Patterns/Observer/Health Channel")]
    public sealed class HealthEventChannel : EventChannel<HealthChanged> {}
}
