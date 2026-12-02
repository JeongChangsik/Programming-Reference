using UnityEngine;
namespace Patterns.Unity
{
    public sealed class PersistentExample : MonoBehaviour
    {
        private void Start() => AudioManager.Instance.SetVolume(0.5f);
    }
}
