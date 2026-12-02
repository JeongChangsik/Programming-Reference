using UnityEngine;
namespace Patterns.Strategy.Unity
{
    [CreateAssetMenu(menuName = "Patterns/Strategy/Melee")]
    public sealed class MeleeAttackAsset : AttackStrategyAsset
    {
        [SerializeField, Min(0)] private float range = 2;
        // 공유 에셋에는 설정만 저장하고 캐릭터별 상태는 입력으로 받는다.
        public override float Execute(AttackInput input) => input.Distance <= range ? input.Power : 0;
    }
}
