namespace Patterns.Unity
{
    public abstract class SceneSingleton<T> : Singleton<T> where T : SceneSingleton<T>
    {
        // 소속 씬 언로드 시 파괴된다. Additive 씬별 독립 인스턴스는 아니다.
        protected sealed override bool IsPersistent => false;
    }
}
