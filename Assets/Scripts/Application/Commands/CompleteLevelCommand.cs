using System.Collections.Generic;

namespace Application.Commands
{   
    public readonly struct CompleteLevelCommand
    {
        public string LevelId { get; }
        public int LevelIndex { get; }
        public List<string> Solution { get; }
        public float TimeSpent { get; }
        
        public CompleteLevelCommand(string levelId, int levelIndex, List<string> solution, float timeSpent)
        {
            LevelId = levelId;
            LevelIndex = levelIndex;
            Solution = solution ?? new List<string>();
            TimeSpent = timeSpent;
        }
    }
}
