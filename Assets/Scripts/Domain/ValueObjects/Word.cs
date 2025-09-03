using System;

namespace Domain.Entities
{
    
    
    
    public readonly struct Word : IEquatable<Word>
    {
        public string Value { get; }

        public bool IsEmpty => string.IsNullOrEmpty(Value);
        
        public Word(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Word cannot be null or empty", nameof(value));
                
            Value = value.Trim().ToUpperInvariant();
        }
        
        public static implicit operator string(Word word) => word.Value;
        public static implicit operator Word(string value) => new Word(value);
        
        public bool Equals(Word other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }
        
        public override bool Equals(object obj) => obj is Word other && Equals(other);
        
        public override int GetHashCode() => Value?.GetHashCode() ?? 0;
        
        public override string ToString() => Value ?? string.Empty;
        
        public static bool operator ==(Word left, Word right) => left.Equals(right);
        public static bool operator !=(Word left, Word right) => !left.Equals(right);
    }
}

