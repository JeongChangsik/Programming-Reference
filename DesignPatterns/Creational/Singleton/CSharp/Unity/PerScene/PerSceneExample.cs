using UnityEngine;
namespace Patterns.Unity
{
    public sealed class PerSceneExample : MonoBehaviour
    {
        // 활성 씬이 아니라 호출자 소속 씬을 명시한다.
        private void Start() => StageManager.GetInstance(gameObject.scene).StartStage();
    }
}
