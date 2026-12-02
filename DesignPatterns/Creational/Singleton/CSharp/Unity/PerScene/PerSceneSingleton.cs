using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Patterns.Unity
{
    public abstract class PerSceneSingleton<T> : MonoBehaviour where T : PerSceneSingleton<T>
    {
        // 이름이 같은 씬도 동시에 로드될 수 있으므로 handle을 키로 사용한다.
        // 메인 스레드 전제. 씬 이동 없이 소속 씬에 머무르는 객체만 지원한다.
        private static readonly Dictionary<int, T> instances = new Dictionary<int, T>();
        private int registeredHandle;
        public static T GetInstance(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) return null;
            if (!instances.TryGetValue(scene.handle, out var value)) return null;
            if (value != null) return value;
            instances.Remove(scene.handle);
            return null;
        }
        protected virtual void Awake()
        {
            registeredHandle = gameObject.scene.handle;
            // Awake 중에는 scene.isLoaded가 아직 false일 수 있어 직접 조회한다.
            if (instances.TryGetValue(registeredHandle, out var existing) &&
                existing != null && existing != this)
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }
            instances[registeredHandle] = (T)this;
        }
        protected virtual void OnDestroy()
        {
            if (instances.TryGetValue(registeredHandle, out var value) &&
                ReferenceEquals(value, this))
                instances.Remove(registeredHandle);
        }
    }
}
