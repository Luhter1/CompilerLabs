using CompilerLabs.Core.Lexer;

namespace CompilerLabs.Core.Parser.Ast
{
    public class NumberExpression : Expression
    {
        public double Value { get; }

        public NumberExpression(double value)
        {
            Value = value;
        }
    }

    public class StringExpression : Expression
    {
        public string Value { get; }

        public StringExpression(string value)
        {
            Value = value;
        }
    }

    public class VariableExpression : Expression
    {
        public string Name { get; }

        public VariableExpression(string name)
        {
            Name = name;
        }
    }

    public class BinaryExpression : Expression
    {
        public Expression Left { get; }
        public TokenType Operator { get; }
        public Expression Right { get; }

        public BinaryExpression(Expression left, TokenType op, Expression right)
        {
            Left = left;
            Operator = op;
            Right = right;
        }
    }

    public class UnaryExpression : Expression
    {
        public TokenType Operator { get; }
        public Expression Operand { get; }

        public UnaryExpression(TokenType op, Expression operand)
        {
            Operator = op;
            Operand = operand;
        }
    }

    public class AssignExpression : Expression
    {
        public string Name { get; }
        public Expression Value { get; }

        public AssignExpression(string name, Expression value)
        {
            Name = name;
            Value = value;
        }
    }
}
