using CompilerLabs.Core.Lexer;
using CompilerLabs.Core.Parser.Ast;

namespace CompilerLabs.Core.Parser
{
    public class AstPrinter
    {
        private TextWriter _output;
        private int _indent;

        public AstPrinter(TextWriter output)
        {
            _output = output;
            _indent = 0;
        }

        public void Print(List<Statement> statements)
        {
            foreach (var stmt in statements)
            {
                PrintStatement(stmt);
            }
        }

        private void WriteIndent()
        {
            for (int i = 0; i < _indent; i++)
            {
                _output.Write("  ");
            }
        }

        private void PrintStatement(Statement stmt)
        {
            WriteIndent();

            switch (stmt)
            {
                case VarStatement varStmt:
                    _output.Write($"VarStatement: {varStmt.Name}");
                    if (varStmt.Initializer != null)
                    {
                        _output.WriteLine();
                        _indent++;
                        PrintExpression(varStmt.Initializer);
                        _indent--;
                    }
                    else
                    {
                        _output.WriteLine();
                    }
                    break;

                case PrintStatement printStmt:
                    _output.WriteLine("PrintStatement:");
                    _indent++;
                    PrintExpression(printStmt.Expression);
                    _indent--;
                    break;

                case IfStatement ifStmt:
                    _output.WriteLine("IfStatement:");
                    WriteIndent(); _output.WriteLine("  Condition:");
                    _indent += 2;
                    PrintExpression(ifStmt.Condition);
                    _indent -= 2;
                    WriteIndent(); _output.WriteLine("  Then:");
                    _indent += 2;
                    PrintStatement(ifStmt.ThenBranch);
                    _indent -= 2;
                    if (ifStmt.ElseBranch != null)
                    {
                        WriteIndent(); _output.WriteLine("  Else:");
                        _indent += 2;
                        PrintStatement(ifStmt.ElseBranch);
                        _indent -= 2;
                    }
                    break;

                case WhileStatement whileStmt:
                    _output.WriteLine("WhileStatement:");
                    WriteIndent(); _output.WriteLine("  Condition:");
                    _indent += 2;
                    PrintExpression(whileStmt.Condition);
                    _indent -= 2;
                    WriteIndent(); _output.WriteLine("  Body:");
                    _indent += 2;
                    PrintStatement(whileStmt.Body);
                    _indent -= 2;
                    break;

                case BlockStatement blockStmt:
                    _output.WriteLine("BlockStatement:");
                    _indent++;
                    foreach (var s in blockStmt.Statements)
                    {
                        PrintStatement(s);
                    }
                    _indent--;
                    break;

                case ExpressionStatement exprStmt:
                    _output.WriteLine("ExpressionStatement:");
                    _indent++;
                    PrintExpression(exprStmt.Expression);
                    _indent--;
                    break;
            }
        }

        private void PrintExpression(Expression expr)
        {
            WriteIndent();

            switch (expr)
            {
                case NumberExpression num:
                    _output.WriteLine($"NumberExpression: {num.Value}");
                    break;

                case StringExpression str:
                    _output.WriteLine($"StringExpression: {str.Value}");
                    break;

                case VariableExpression varExpr:
                    _output.WriteLine($"VariableExpression: {varExpr.Name}");
                    break;

                case BinaryExpression binExpr:
                    _output.WriteLine($"BinaryExpression: {OperatorToString(binExpr.Operator)}");
                    _indent++;
                    PrintExpression(binExpr.Left);
                    PrintExpression(binExpr.Right);
                    _indent--;
                    break;

                case UnaryExpression unaryExpr:
                    _output.WriteLine($"UnaryExpression: {OperatorToString(unaryExpr.Operator)}");
                    _indent++;
                    PrintExpression(unaryExpr.Operand);
                    _indent--;
                    break;

                case AssignExpression assignExpr:
                    _output.WriteLine($"AssignExpression: {assignExpr.Name}");
                    _indent++;
                    PrintExpression(assignExpr.Value);
                    _indent--;
                    break;
            }
        }

        private static string OperatorToString(TokenType type)
        {
            return type switch
            {
                TokenType.PLUS => "+",
                TokenType.MINUS => "-",
                TokenType.STAR => "*",
                TokenType.SLASH => "/",
                TokenType.EQ => "=",
                TokenType.EQEQ => "==",
                TokenType.NEQ => "!=",
                TokenType.LT => "<",
                TokenType.GT => ">",
                TokenType.LTEQ => "<=",
                TokenType.GTEQ => ">=",
                TokenType.AND => "&&",
                TokenType.OR => "||",
                TokenType.EXCL => "!",
                _ => type.ToString()
            };
        }
    }
}
