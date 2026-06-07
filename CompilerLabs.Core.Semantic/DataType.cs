using System;

namespace CompilerLabs.Core.Semantic
{
    public readonly struct DataType : IEquatable<DataType>
    {
        public enum TypeKind
        {
            Unknown,
            Number,
            String,
            Bool,
            Function,
            Array
        }

        public TypeKind Kind { get; }

        // Используем класс-обертку для избежания цикла в layout struct'а
        private readonly TypeRef? _elementTypeRef;

        public DataType? ElementType => _elementTypeRef?.Value;

        private DataType(TypeKind kind, DataType? elementType = null)
        {
            Kind = kind;
            _elementTypeRef = elementType.HasValue ? new TypeRef(elementType.Value) : null;
        }

        private sealed class TypeRef
        {
            public DataType Value { get; }
            public TypeRef(DataType value) => Value = value;
        }

        // Статические фабрики для простых типов
        public static DataType Unknown => new(TypeKind.Unknown);
        public static DataType Number => new(TypeKind.Number);
        public static DataType String => new(TypeKind.String);
        public static DataType Bool => new(TypeKind.Bool);
        public static DataType Function => new(TypeKind.Function);

        // Фабрика для массивов
        public static DataType ArrayOf(DataType elementType) => new(TypeKind.Array, elementType);

        // Массив с неизвестным типом элемента
        public static DataType ArrayUnknown => new(TypeKind.Array, Unknown);

        // Удобное свойство: true если это массив любого типа
        public bool IsArray => Kind == TypeKind.Array;

        // Equality
        public bool Equals(DataType other)
        {
            if (Kind != other.Kind) return false;
            if (Kind == TypeKind.Array)
            {
                // Array<Unknown> совместим с любым Array
                if (ElementType == Unknown || other.ElementType == Unknown) return true;
                return ElementType == other.ElementType;
            }
            return true;
        }

        public override bool Equals(object? obj) => obj is DataType other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Kind, ElementType);

        public static bool operator ==(DataType left, DataType right) => left.Equals(right);
        public static bool operator !=(DataType left, DataType right) => !left.Equals(right);

        public override string ToString()
        {
            if (Kind == TypeKind.Array)
                return $"Array<{ElementType}>";
            return Kind.ToString();
        }
    }
}
