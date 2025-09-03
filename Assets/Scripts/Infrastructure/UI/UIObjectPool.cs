using System.Collections.Generic;
using UnityEngine;
using Infrastructure.Utils;

namespace Infrastructure.UI
{
    public class UIObjectPool : MonoBehaviour
    {
        private readonly Dictionary<string, ObjectPool<GameObject>> _pools = new Dictionary<string, ObjectPool<GameObject>>();
        private readonly Dictionary<string, GameObject> _prefabCache = new Dictionary<string, GameObject>();
        
        public T Get<T>(string prefabPath) where T : Component
        {
            var gameObject = GetGameObject(prefabPath);
            return gameObject.GetComponent<T>();
        }
        
        public GameObject GetGameObject(string prefabPath)
        {
            if (!_pools.ContainsKey(prefabPath))
            {
                CreatePool(prefabPath);
            }
            
            var pooledObject = _pools[prefabPath].Get();
            pooledObject.SetActive(true);
            return pooledObject;
        }
        
        public void Return(GameObject obj, string prefabPath)
        {
            if (obj == null) return;
            
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            
            if (_pools.ContainsKey(prefabPath))
            {
                _pools[prefabPath].Return(obj);
            }
            else
            {
                Destroy(obj);
            }
        }
        
        private void CreatePool(string prefabPath)
        {
            if (!_prefabCache.ContainsKey(prefabPath))
            {
                var prefab = UnityEngine.Resources.Load<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Debug.LogError($"Prefab not found: {prefabPath}");
                    return;
                }
                _prefabCache[prefabPath] = prefab;
            }
            
            var prefabTemplate = _prefabCache[prefabPath];
            var pool = new ObjectPool<GameObject>(
                () => Instantiate(prefabTemplate, transform),
                obj => ResetObject(obj),
                maxSize: 10
            );
            
            _pools[prefabPath] = pool;
        }
        
        private void ResetObject(GameObject obj)
        {
            obj.transform.SetParent(transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
        }
        
        public void ClearAll()
        {
            foreach (var pool in _pools.Values)
            {
                pool.Clear();
            }
            _pools.Clear();
            _prefabCache.Clear();
        }
    }
}
