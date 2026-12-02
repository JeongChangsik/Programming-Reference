using UnityEngine;
namespace Patterns.Strategy.Unity
{
    // Unity 직렬화는 구체적인 비제네릭 에셋 타입을 사용한다.
    public abstract class AttackStrategyAsset : ScriptableObject, IStrategy<AttackInput, float>
    {
        public abstract float Execute(AttackInput input);
    }
}
