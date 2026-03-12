using InGame.Interface;
using InGame.Manager;
using UnityEngine;

namespace InGame
{
    // Spawner Class
    // 팩토리 패턴의 큰 필요성이 없어 Interface 기반 Bind만 구현
    public static class InGameSpawner
    {
        public static GameObject Spawn(GameObject prefab)
        {
            GameObject obj = ObjectPool.Get(prefab);

            obj.SetActive(true);

            return obj;
        }
        
        public static GameObject Spawn(GameObject prefab, InGameContext inGameContext)
        {
            GameObject obj = ObjectPool.Get(prefab);

            if(obj.TryGetComponent(out IInGameContextUser stageContextUser))
            {
                stageContextUser.Bind(inGameContext);
            }

            obj.SetActive(true);

            return obj;
        }
    }
}