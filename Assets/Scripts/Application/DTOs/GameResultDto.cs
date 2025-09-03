using System.Collections.Generic;

namespace Application.DTOs
{    
    public struct GameResultDto
    {
        public string LevelId { get; set; }
        public bool IsSuccess { get; set; }
        public int Score { get; set; }
        public float TimeSpent { get; set; }
        public List<string> Solution { get; set; }
        public string ErrorMessage { get; set; }
    }
}
