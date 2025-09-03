using System;

namespace Domain.Entities
{
    
    
    
    public readonly struct LevelId : IEquatable<LevelId>
    {
        public string Value { get; }

        public bool IsEmpty => string.IsNullOrEmpty(Value);
        
        public LevelId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Level ID cannot be null or empty", nameof(value));
                
            Value = value.Trim();
        }
        
        public static implicit operator string(LevelId levelId) => levelId.Value;
        public static implicit operator LevelId(string value) => new LevelId(value);
        
        public bool Equals(LevelId other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }
        
        public override bool Equals(object obj) => obj is LevelId other && Equals(other);
        
        public override int GetHashCode() => Value?.GetHashCode() ?? 0;
        
        public override string ToString() => Value ?? string.Empty;
        
        public static bool operator ==(LevelId left, LevelId right) => left.Equals(right);
        public static bool operator !=(LevelId left, LevelId right) => !left.Equals(right);
    }
}

