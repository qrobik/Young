namespace YoungGeneral.Anylizers.Alphabet
{
    public class LexemeLine
    {
        public int Length { get; private set; }

        private Lexeme[] _lexemes;

        public LexemeLine(Lexeme[] source, int start, int end)
        {
            _lexemes = source[start..end];
            Length = _lexemes.Length;
        }

        public Lexeme GetAt(int index)
        {
            return _lexemes[index];
        }

        public Lexeme GetLast()
        {
            return _lexemes[_lexemes.Length - 1];
        }
    }
}
