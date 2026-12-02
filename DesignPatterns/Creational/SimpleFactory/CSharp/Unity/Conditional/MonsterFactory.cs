using System;
using UnityEngine;
namespace Patterns.SimpleFactory.Unity
{
    public sealed class MonsterFactory : MonoBehaviour
    {
        [SerializeField] private Orc orc;
        [SerializeField] private Goblin goblin;
        public Monster Create(MonsterType type, Vector3 position)
        {
            Monster prefab;
            switch (type)
            {
                case MonsterType.Orc: prefab = orc; break;
                case MonsterType.Goblin: prefab = goblin; break;
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
            // MonoBehaviour는 new 대신 Instantiate로 엔진 객체와 함께 생성한다.
            return PrefabFactory.Create(prefab, position);
        }
    }
}
