namespace YoungGeneral.Anylizers.Alphabet
{
    public class Lexeme
    {
        public readonly string Source;
        public readonly LexemeType Type;
        public readonly int DefPosition;

        public Lexeme(string source, LexemeType type, int defPosition)
        {
            Source = source;
            Type = type;
            DefPosition = defPosition;
        }
    }
}
