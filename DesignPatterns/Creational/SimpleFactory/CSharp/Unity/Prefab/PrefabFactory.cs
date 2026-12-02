using System;
using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public static class PrefabFactory
    {
        // 컴파일 시 컴포넌트 타입을 유지한다. 호출은 Unity 메인 스레드에서 수행한다.
        public static T Create<T>(T prefab, Vector3 position) where T : Monster
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            return UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
        }
    }
}
