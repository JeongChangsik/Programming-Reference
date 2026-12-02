using System;
using System.Collections.Generic;
using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public sealed class MonsterRegistry
    {
        private readonly Dictionary<MonsterType, Monster> prefabs = new Dictionary<MonsterType, Monster>();
        // 등록과 생성은 메인 스레드 전제. 중복 등록은 Add에서 거부한다.
        public void Register(MonsterType type, Monster prefab)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            prefabs.Add(type, prefab);
        }
        public Monster Create(MonsterType type, Vector3 position) =>
            PrefabFactory.Create(prefabs[type], position);
    }
}
