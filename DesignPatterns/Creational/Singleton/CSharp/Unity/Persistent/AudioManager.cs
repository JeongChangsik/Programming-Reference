using UnityEngine;
namespace Patterns.Unity
{
    public sealed class AudioManager : PersistentSingleton<AudioManager>
    {
        public float Volume { get; private set; } = 1f;
        public void SetVolume(float value) => Volume = Mathf.Clamp01(value);
    }
}
