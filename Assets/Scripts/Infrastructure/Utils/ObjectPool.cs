using System;
using System.Collections.Generic;

namespace Infrastructure.Utils
{
    public class ObjectPool<T> where T : class
    {
        private readonly Stack<T> _objects = new Stack<T>();
        private readonly Func<T> _createFunc;
        private readonly Action<T> _resetAction;
        private readonly int _maxSize;

        public ObjectPool(Func<T> createFunc, Action<T> resetAction = null, int maxSize = 100)
        {
            _createFunc = createFunc ?? throw new ArgumentNullException(nameof(createFunc));
            _resetAction = resetAction;
            _maxSize = maxSize;
        }

        public T Get()
        {
            if (_objects.Count > 0)
            {
                var obj = _objects.Pop();
                return obj;
            }
            
            return _createFunc();
        }

        public void Return(T obj)
        {
            if (obj == null) return;
            if (_objects.Count >= _maxSize) return;

            _resetAction?.Invoke(obj);
            _objects.Push(obj);
        }

        public void Clear()
        {
            _objects.Clear();
        }

        public int Count => _objects.Count;
    }
}
