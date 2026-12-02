using UnityEngine;
namespace Patterns.Unity
{
    public sealed class StageManager : PerSceneSingleton<StageManager>
    {
        public void StartStage() => Debug.Log(gameObject.scene.name);
    }
}
