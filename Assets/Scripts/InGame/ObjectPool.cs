using System.Collections.Generic;
using UnityEngine;

namespace InGame
{
    // Object Pool Class
    // Initialize를 위해 Active 되기 이전에 Bind가 필요하여 ObjectPool은 GameObject를 전달만 한다.
    public static class ObjectPool
    {
        private static readonly Dictionary<GameObject, Queue<GameObject>> objectPoolMap = new Dictionary<GameObject, Queue<GameObject>>();
        private static readonly Dictionary<GameObject, GameObject> instanceToPrefabMap = new Dictionary<GameObject, GameObject>();

        public static GameObject Get(GameObject prefab)
        {
            if (!objectPoolMap.ContainsKey(prefab))
            {
                objectPoolMap.Add(prefab, new Queue<GameObject>());
            }
            
            Queue<GameObject> pool = objectPoolMap[prefab];

            if (pool.Count == 0)
            {
                return CreateObject(prefab);
            }

            GameObject obj = pool.Dequeue();
            return obj;
        }

        public static void Return(GameObject obj)
        {
            obj.SetActive(false);

            if (instanceToPrefabMap.TryGetValue(obj, out GameObject prefab))
            {
                objectPoolMap[prefab].Enqueue(obj);
            }
            else
            {
                GameObject.Destroy(obj);
            }
        }
        
        private static GameObject CreateObject(GameObject prefab)
        {
            GameObject obj = GameObject.Instantiate(prefab);
            instanceToPrefabMap[obj] = prefab;
            return obj;
        }
    }
}