using CompilerLabs.Core.Lexer;
using CompilerLabs.Core.Parser.Ast;

namespace CompilerLabs.Core.Parser
{
    public class Parser
    {
        private readonly IReadOnlyList<Token> _tokens;
        private int _position;

        public Parser(IReadOnlyList<Token> tokens)
        {
            _tokens = tokens;
            _position = 0;
        }

        // === Helper Methods ===

        private Token Peek()
        {
            return _tokens[_position];
        }

        private Token Previous()
        {
            return _tokens[_position - 1];
        }

        private bool IsAtEnd()
        {
            return Peek().Type == TokenType.EOF;
        }

        private Token Advance()
        {
            if (!IsAtEnd())
                _position++;
            return Previous();
        }

        private bool Match(params TokenType[] types)
        {
            foreach (var type in types)
            {
                if (Peek().Type == type)
                {
                    Advance();
                    return true;
                }
            }
            return false;
        }

        private Token Consume(TokenType type, string errorMessage)
        {
            if (Peek().Type == type)
                return Advance();

            var current = Peek();
            throw new ParseException(current.Line, current.Column, errorMessage);
        }

        // === Public API ===

        public List<Statement> Parse()
        {
            var statements = new List<Statement>();

            while (!IsAtEnd())
            {
                statements.Add(ParseStatement());
            }

            return statements;
        }

        // === Statement Parsing ===

        private Statement ParseStatement()
        {
            if (Match(TokenType.VAR)) return ParseVarDeclaration();
            if (Match(TokenType.PRINT)) return ParsePrintStatement();
            if (Match(TokenType.IF)) return ParseIfStatement();
            if (Match(TokenType.WHILE)) return ParseWhileStatement();
            if (Match(TokenType.LBRACE)) return ParseBlock();

            return ParseExpressionStatement();
        }

        private Statement ParseVarDeclaration()
        {
            Token nameToken = Consume(TokenType.ID, "Ожидается имя переменной");

            Expression? initializer = null;
            if (Match(TokenType.EQ))
            {
                initializer = ParseExpression();
            }

            Consume(TokenType.SEMICOLON, "Ожидается ';' в конце объявления переменной");

            return new VarStatement(nameToken.Value, initializer);
        }

        private Statement ParsePrintStatement()
        {
            Expression value = ParseExpression();
            Consume(TokenType.SEMICOLON, "Ожидается ';' после print");

            return new PrintStatement(value);
        }

        private Statement ParseIfStatement()
        {
            Consume(TokenType.LPAREN, "Ожидается '(' после if");
            Expression condition = ParseExpression();
            Consume(TokenType.RPAREN, "Ожидается ')' после условия");

            Statement thenBranch = ParseStatement();

            Statement? elseBranch = null;
            if (Match(TokenType.ELSE))
            {
                elseBranch = ParseStatement();
            }

            return new IfStatement(condition, thenBranch, elseBranch);
        }

        private Statement ParseWhileStatement()
        {
            Consume(TokenType.LPAREN, "Ожидается '(' после while");
            Expression condition = ParseExpression();
            Consume(TokenType.RPAREN, "Ожидается ')' после условия");

            Statement body = ParseStatement();

            return new WhileStatement(condition, body);
        }

        private Statement ParseBlock()
        {
            var statements = new List<Statement>();

            while (!IsAtEnd() && Peek().Type != TokenType.RBRACE)
            {
                statements.Add(ParseStatement());
            }

            Consume(TokenType.RBRACE, "Ожидается '}' в конце блока");

            return new BlockStatement(statements);
        }

        private Statement ParseExpressionStatement()
        {
            Expression expr = ParseExpression();
            Consume(TokenType.SEMICOLON, "Ожидается ';' после выражения");

            return new ExpressionStatement(expr);
        }

        // === Expression Parsing (Precedence Chain) ===

        private Expression ParseExpression()
        {
            return ParseAssignment();
        }

        private Expression ParseAssignment()
        {
            Expression expr = ParseLogicalOr();

            if (Match(TokenType.EQ))
            {
                Token equals = Previous();
                Expression value = ParseAssignment();

                if (expr is VariableExpression varExpr)
                {
                    return new AssignExpression(varExpr.Name, value);
                }

                throw new ParseException(equals.Line, equals.Column, "Некорректная цель присваивания");
            }

            return expr;
        }

        private Expression ParseLogicalOr()
        {
            Expression expr = ParseLogicalAnd();

            while (Match(TokenType.OR))
            {
                Token op = Previous();
                Expression right = ParseLogicalAnd();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseLogicalAnd()
        {
            Expression expr = ParseEquality();

            while (Match(TokenType.AND))
            {
                Token op = Previous();
                Expression right = ParseEquality();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseEquality()
        {
            Expression expr = ParseComparison();

            while (Match(TokenType.EQEQ, TokenType.NEQ))
            {
                Token op = Previous();
                Expression right = ParseComparison();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseComparison()
        {
            Expression expr = ParseTerm();

            while (Match(TokenType.LT, TokenType.GT, TokenType.LTEQ, TokenType.GTEQ))
            {
                Token op = Previous();
                Expression right = ParseTerm();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseTerm()
        {
            Expression expr = ParseFactor();

            while (Match(TokenType.PLUS, TokenType.MINUS))
            {
                Token op = Previous();
                Expression right = ParseFactor();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseFactor()
        {
            Expression expr = ParseUnary();

            while (Match(TokenType.STAR, TokenType.SLASH))
            {
                Token op = Previous();
                Expression right = ParseUnary();
                expr = new BinaryExpression(expr, op.Type, right);
            }

            return expr;
        }

        private Expression ParseUnary()
        {
            if (Match(TokenType.EXCL, TokenType.MINUS))
            {
                Token op = Previous();
                Expression operand = ParseUnary();
                return new UnaryExpression(op.Type, operand);
            }

            return ParsePrimary();
        }

        private Expression ParsePrimary()
        {
            if (Match(TokenType.NUMBER))
            {
                return new NumberExpression(double.Parse(Previous().Value));
            }

            if (Match(TokenType.STRING))
            {
                return new StringExpression(Previous().Value);
            }

            if (Match(TokenType.ID))
            {
                return new VariableExpression(Previous().Value);
            }

            if (Match(TokenType.LPAREN))
            {
                Expression expr = ParseExpression();
                Consume(TokenType.RPAREN, "Ожидается ')' после выражения");
                return expr;
            }

            Token current = Peek();
            throw new ParseException(current.Line, current.Column, $"Неожиданный токен: '{current.Value}'");
        }
    }
}
