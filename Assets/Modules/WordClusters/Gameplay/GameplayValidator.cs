using System.Collections.Generic;
using Infrastructure.Utils;

namespace Modules.WordClusters.Gameplay
{
    public class GameplayValidator : IGameplayValidator
    {
        private readonly HashSet<string> _targetWordsCache = new HashSet<string>();
        private readonly HashSet<string> _currentValidCache = new HashSet<string>();

        public bool Validate(IReadOnlyList<string> targetWords, IReadOnlyList<IReadOnlyList<string>> rows, int totalClusters, out int validCount)
        {
            _targetWordsCache.Clear();
            _currentValidCache.Clear();
            
            for (int i = 0; i < targetWords.Count; i++)
            {
                _targetWordsCache.Add(targetWords[i]);
            }
            
            int placed = 0;
            
            for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                var row = rows[rowIndex];
                placed += row.Count;
                
                if (row.Count == 0) continue;
                
                var sb = StringBuilderPool.Get();
                try
                {
                    for (int i = 0; i < row.Count; i++)
                    {
                        sb.Append(row[i]);
                    }
                    
                    var concat = sb.ToString();
                    if (!string.IsNullOrEmpty(concat) && _targetWordsCache.Contains(concat))
                    {
                        _currentValidCache.Add(concat);
                    }
                }
                finally
                {
                    StringBuilderPool.Return(sb);
                }
            }
            
            validCount = _currentValidCache.Count;
            return placed == totalClusters && validCount == targetWords.Count;
        }
    }
}


