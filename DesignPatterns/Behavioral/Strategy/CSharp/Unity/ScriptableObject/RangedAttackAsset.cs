using UnityEngine;
namespace Patterns.Strategy.Unity
{
    [CreateAssetMenu(menuName = "Patterns/Strategy/Ranged")]
    public sealed class RangedAttackAsset : AttackStrategyAsset
    {
        [SerializeField, Min(0)] private float range = 10;
        [SerializeField, Min(0)] private float multiplier = 0.8f;
        public override float Execute(AttackInput input) => input.Distance <= range ? input.Power * multiplier : 0;
    }
}
