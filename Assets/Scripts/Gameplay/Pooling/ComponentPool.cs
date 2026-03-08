using System;
using System.Collections.Generic;
using UnityEngine;

namespace HostileTakeover.Gameplay.Pooling
{
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly Stack<T> _available = new Stack<T>();
        private readonly Func<T> _factory;
        private readonly Transform _poolRoot;

        public ComponentPool(Func<T> factory, Transform poolRoot, int preloadCount)
        {
            _factory = factory;
            _poolRoot = poolRoot;

            for (var i = 0; i < preloadCount; i++)
            {
                Release(_factory());
            }
        }

        public T Get()
        {
            var instance = _available.Count > 0 ? _available.Pop() : _factory();
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            if (instance == null)
            {
                return;
            }

            instance.transform.SetParent(_poolRoot, false);
            instance.gameObject.SetActive(false);
            _available.Push(instance);
        }
    }
}
