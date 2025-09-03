using System.Collections.Generic;

namespace Application.DTOs
{    
    public struct ProgressDto
    {
        public int CompletedLevelsCount { get; set; }
        public List<string> CompletedLevelIds { get; set; }
        public int LastLevelIndex { get; set; }
        public int NextLevelIndex { get; set; }
        public float CompletionPercentage { get; set; }
    }
}
