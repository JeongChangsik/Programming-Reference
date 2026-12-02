namespace Patterns.Unity
{
    public abstract class PersistentSingleton<T> : Singleton<T> where T : PersistentSingleton<T>
    {
        // 씬 전환 후에도 유지되지만 게임 종료 후에는 유지되지 않는다.
        protected sealed override bool IsPersistent => true;
    }
}
