using System.Text;
using System.Collections.Generic;

namespace Infrastructure.Utils
{
    public static class StringBuilderPool
    {
        private static readonly Stack<StringBuilder> _pool = new Stack<StringBuilder>();
        private const int MaxPoolSize = 20;
        private const int InitialCapacity = 256;

        public static StringBuilder Get()
        {
            if (_pool.Count > 0)
            {
                var sb = _pool.Pop();
                sb.Clear();
                return sb;
            }
            
            return new StringBuilder(InitialCapacity);
        }

        public static void Return(StringBuilder sb)
        {
            if (sb == null) return;
            if (_pool.Count >= MaxPoolSize) return;
            if (sb.Capacity > 8192) return;

            _pool.Push(sb);
        }

        public static string GetStringAndReturn(StringBuilder sb)
        {
            if (sb == null) return string.Empty;
            
            var result = sb.ToString();
            Return(sb);
            return result;
        }
    }
}
