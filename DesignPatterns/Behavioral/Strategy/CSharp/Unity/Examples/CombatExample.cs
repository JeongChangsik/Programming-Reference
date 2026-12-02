using UnityEngine;
namespace Patterns.Strategy.Unity
{
    public sealed class CombatExample : MonoBehaviour
    {
        [SerializeField] private AttackStrategyAsset melee;
        [SerializeField] private AttackStrategyAsset ranged;
        private void Start()
        {
            if (melee == null || ranged == null) { Debug.LogError("Assign both strategy assets", this); return; }
            var input = new AttackInput(100, 5);
            var context = new StrategyContext<AttackInput, float>(new MeleeAttack());
            Debug.Log(context.Execute(input));
            context.SetStrategy(new RangedAttack());
            Debug.Log(context.Execute(input));
            // 에셋 참조는 Unity의 null 검사 후 인터페이스로 전달한다.
            context.SetStrategy(melee);
            Debug.Log(context.Execute(input));
            context.SetStrategy(ranged);
            Debug.Log(context.Execute(input));
        }
    }
}
