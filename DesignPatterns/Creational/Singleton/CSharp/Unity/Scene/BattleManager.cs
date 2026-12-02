using UnityEngine;
namespace Patterns.Unity
{
    public sealed class BattleManager : SceneSingleton<BattleManager>
    {
        public void StartBattle() => Debug.Log("Battle Start");
    }
}
