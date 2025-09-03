namespace Application.Queries
{   
    public readonly struct GetLevelQuery
    {
        public string LevelId { get; }
        public int? LevelIndex { get; }
        
        public GetLevelQuery(string levelId)
        {
            LevelId = levelId;
            LevelIndex = null;
        }
        
        public GetLevelQuery(int levelIndex)
        {
            LevelId = null;
            LevelIndex = levelIndex;
        }
    }
}
