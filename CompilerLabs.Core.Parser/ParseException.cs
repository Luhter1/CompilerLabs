namespace CompilerLabs.Core.Parser
{
    public class ParseException : Exception
    {
        public int Line { get; }
        public int Column { get; }

        public ParseException(int line, int column, string message)
            : base($"[Parser Error] {message} (строка {line}, столбец {column})")
        {
            Line = line;
            Column = column;
        }
    }
}
