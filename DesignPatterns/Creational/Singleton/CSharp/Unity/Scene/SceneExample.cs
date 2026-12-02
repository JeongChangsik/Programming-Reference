using UnityEngine;
namespace Patterns.Unity
{
    public sealed class SceneExample : MonoBehaviour
    {
        // 활성화된 매니저가 씬에 미리 배치되어 있어야 한다.
        private void Start() => BattleManager.Instance.StartBattle();
    }
}
