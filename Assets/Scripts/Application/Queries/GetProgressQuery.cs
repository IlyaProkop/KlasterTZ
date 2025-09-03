namespace Application.Queries
{    
    public readonly struct GetProgressQuery
    {
        public bool IncludeCompletedLevels { get; }
        public bool CalculatePercentage { get; }
        
        public GetProgressQuery(bool includeCompletedLevels = true, bool calculatePercentage = true)
        {
            IncludeCompletedLevels = includeCompletedLevels;
            CalculatePercentage = calculatePercentage;
        }
    }
}
