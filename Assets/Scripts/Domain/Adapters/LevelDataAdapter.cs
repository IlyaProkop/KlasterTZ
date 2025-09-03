using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Entities;

namespace Domain.Adapters
{
    public static class LevelDataAdapter
    {
        public static Level FromResourceData(LevelResourceData data, string resourceId = null)
        {
            var effectiveId = string.IsNullOrWhiteSpace(resourceId) ? data.levelId : resourceId;
            var levelId = new LevelId(effectiveId);
            var wordLength = new WordLength(data.wordLength);
            var words = data.words?.Select(w => new Word(w)) ?? Enumerable.Empty<Word>();
            var clusters = data.clusters?.Select(c => new WordCluster(c)) ?? Enumerable.Empty<WordCluster>();
            
            return new Level(levelId, wordLength, words, clusters);
        }
    }    
    
    [Serializable]
    public struct LevelResourceData
    {
        public string levelId;
        public int wordLength;
        public List<string> words;
        public List<string> clusters;

        public void Normalize()
        {
            if (words == null) words = new List<string>();
            if (clusters == null) clusters = new List<string>();
            for (int i = 0; i < words.Count; i++) words[i] = (words[i] ?? string.Empty).Trim();
            for (int i = 0; i < clusters.Count; i++) clusters[i] = (clusters[i] ?? string.Empty).Trim();
        }
    }
}
