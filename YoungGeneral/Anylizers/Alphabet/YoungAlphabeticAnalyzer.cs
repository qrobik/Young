using System.Text.RegularExpressions;

namespace YoungGeneral.Anylizers.Alphabet
{
    public static class YoungAlphabeticAnalyzer
    {
        private static LexemeCheck[] _lexemeChecks =
        {
            new(@"\p{L}+", LexemeType.Word),

            new("\"(.*)\"", LexemeType.String),
            new(@"\p{N}+\.?\p{N}+", LexemeType.Number),

            new(@"=", LexemeType.Assign),

            new(@"+", LexemeType.Plus),
            new(@"-", LexemeType.Minus),
            new(@"*", LexemeType.Multiplication),
            new(@"/", LexemeType.Division),

            new(@"(", LexemeType.OpenParathesis),
            new(@")", LexemeType.CloseParathesis)
        };

        public static List<Lexeme> Analysis(string source)
        {
            var lexemes = new List<Lexeme>();

            int index = 0;
            while (index < source.Length)
            {
                var lexeme = GetLexeme(source.Substring(index, source.Length), index);

                index += lexeme.Source.Length;
            }

            return lexemes;
        }

        public static Lexeme GetLexeme(string input, int posInOriginal)
        {
            for (int i = 0; i < _lexemeChecks.Length; i++)
            {
                Match match = Regex.Match(input, _lexemeChecks[i].Regex);
                if (match.Success)
                {
                    return new Lexeme(match.Value, _lexemeChecks[i].CheckType, posInOriginal);
                }
            }

            throw new ArgumentOutOfRangeException(nameof(input), "Unidentified input, in " + posInOriginal);
        }
    }
}
