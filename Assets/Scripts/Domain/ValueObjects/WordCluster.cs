using System;

namespace Domain.Entities
{
    
    
    
    public readonly struct WordCluster : IEquatable<WordCluster>
    {
        public string Value { get; }

        public bool IsEmpty => string.IsNullOrEmpty(Value);
        
        public WordCluster(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Word cluster cannot be null or empty", nameof(value));
                
            Value = value.Trim();
        }
        
        public static implicit operator string(WordCluster cluster) => cluster.Value;
        public static implicit operator WordCluster(string value) => new WordCluster(value);
        
        public bool Equals(WordCluster other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }
        
        public override bool Equals(object obj) => obj is WordCluster other && Equals(other);
        
        public override int GetHashCode() => Value?.GetHashCode() ?? 0;
        
        public override string ToString() => Value ?? string.Empty;
        
        public static bool operator ==(WordCluster left, WordCluster right) => left.Equals(right);
        public static bool operator !=(WordCluster left, WordCluster right) => !left.Equals(right);
    }
}

