using System;

namespace Domain.Entities
{
    
    
    
    public readonly struct WordLength : IEquatable<WordLength>
    {
        public int Value { get; }

        public bool IsEmpty => Value <= 0;
        
        public WordLength(int value)
        {
            if (value <= 0)
                throw new ArgumentException("Word length must be positive", nameof(value));
                
            Value = value;
        }
        
        public static implicit operator int(WordLength wordLength) => wordLength.Value;
        public static implicit operator WordLength(int value) => new WordLength(value);
        
        public bool Equals(WordLength other)
        {
            return Value == other.Value;
        }
        
        public override bool Equals(object obj) => obj is WordLength other && Equals(other);
        
        public override int GetHashCode() => Value.GetHashCode();
        
        public override string ToString() => Value.ToString();
        
        public static bool operator ==(WordLength left, WordLength right) => left.Equals(right);
        public static bool operator !=(WordLength left, WordLength right) => !left.Equals(right);
    }
}

