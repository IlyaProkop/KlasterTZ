using System.Collections.Generic;

namespace Application.DTOs
{   
    public struct LevelDto
    {
        public string Id { get; set; }
        public int WordLength { get; set; }
        public List<string> Words { get; set; }
        public List<string> Clusters { get; set; }
        public bool IsCompleted { get; set; }
        public int Index { get; set; }
    }
}
