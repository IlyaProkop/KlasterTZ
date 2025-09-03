using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public class Level
    {
        public LevelId Id { get; }
        public WordLength WordLength { get; }
        public IReadOnlyList<Word> Words { get; }
        public IReadOnlyList<WordCluster> Clusters { get; }
        
        public Level(LevelId id, WordLength wordLength, IEnumerable<Word> words, IEnumerable<WordCluster> clusters)
        {
            if (id.IsEmpty) throw new ArgumentException("Level id is empty", nameof(id));
            if (wordLength.IsEmpty) throw new ArgumentException("WordLength must be positive", nameof(wordLength));
            if (words == null) throw new ArgumentNullException(nameof(words));
            if (clusters == null) throw new ArgumentNullException(nameof(clusters));

            Id = id;
            WordLength = wordLength;
            Words = words.ToList().AsReadOnly();
            Clusters = clusters.ToList().AsReadOnly();
            
            ValidateLevel();
        }
        
        private void ValidateLevel()
        {
            if (!Words.Any())
                throw new ArgumentException("Level must contain at least one word", nameof(Words));
                
            if (!Clusters.Any())
                throw new ArgumentException("Level must contain at least one cluster", nameof(Clusters));
                
            if (Words.Any(word => word.Value.Length != WordLength.Value))
                throw new ArgumentException("All words must match the specified word length");
        }
        
        public bool IsValidSolution(IEnumerable<string> proposedOrder)
        {
            if (proposedOrder == null) return false;
            
            var orderList = proposedOrder.ToList();
            if (orderList.Count != Words.Count) return false;            
            
            var wordValues = Words.Select(w => w.Value).ToHashSet();
            if (!orderList.All(wordValues.Contains)) return false;
            
            return IsOrderMatchingClusters(orderList);
        }
        
        private bool IsOrderMatchingClusters(List<string> order)
        {
            return true;
        }
    }
}
