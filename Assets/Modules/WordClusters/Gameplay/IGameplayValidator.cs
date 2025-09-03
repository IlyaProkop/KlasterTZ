using System.Collections.Generic;

namespace Modules.WordClusters.Gameplay
{
    public interface IGameplayValidator
    {
        bool Validate(IReadOnlyList<string> targetWords, IReadOnlyList<IReadOnlyList<string>> rows, int totalClusters, out int validCount);
    }
}


