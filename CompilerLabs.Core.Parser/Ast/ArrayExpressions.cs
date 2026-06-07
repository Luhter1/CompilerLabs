using System.Collections.Generic;

namespace CompilerLabs.Core.Parser.Ast
{
    /// <summary>
    /// Литерал массива: [1, 2, 3] или []
    /// </summary>
    public class ArrayLiteralExpression : Expression
    {
        public List<Expression> Elements { get; }

        public ArrayLiteralExpression(List<Expression> elements, int line, int column)
            : base(line, column)
        {
            Elements = elements;
        }
    }

    /// <summary>
    /// Доступ по индексу: a[0], a[i + 1]
    /// </summary>
    public class IndexExpression : Expression
    {
        public Expression Array { get; }
        public Expression Index { get; }

        public IndexExpression(Expression array, Expression index, int line, int column)
            : base(line, column)
        {
            Array = array;
            Index = index;
        }
    }

    /// <summary>
    /// Свойство length: a.length
    /// </summary>
    public class LengthExpression : Expression
    {
        public Expression Array { get; }

        public LengthExpression(Expression array, int line, int column)
            : base(line, column)
        {
            Array = array;
        }
    }

    /// <summary>
    /// Присваивание по индексу: a[0] = 42;
    /// </summary>
    public class IndexAssignExpression : Expression
    {
        public IndexExpression Target { get; }
        public Expression Value { get; }

        public IndexAssignExpression(IndexExpression target, Expression value, int line, int column)
            : base(line, column)
        {
            Target = target;
            Value = value;
        }
    }
}
