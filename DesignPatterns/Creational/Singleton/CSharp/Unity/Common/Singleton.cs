using UnityEngine;
namespace Patterns.Unity
{
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        // Unity API는 메인 스레드 전제. lock은 엔진 API를 안전하게 만들지 않는다.
        private static T instance;
        // Unity의 파괴된 객체는 null처럼 비교된다.
        public static T Instance => instance == null ? null : instance;
        protected abstract bool IsPersistent { get; }
        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Destroy는 지연되므로 먼저 비활성화한다. 전용 GameObject에 배치한다.
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }
            if (IsPersistent && transform.parent != null)
            {
                Debug.LogError("Persistent singleton must be a root object.", this);
                enabled = false;
                return;
            }
            instance = (T)this;
            if (IsPersistent) DontDestroyOnLoad(gameObject);
        }
        protected virtual void OnDestroy()
        {
            // 중복 객체 파괴 시 정상 인스턴스를 지우지 않는다.
            if (ReferenceEquals(instance, this)) instance = null;
        }
    }
}
