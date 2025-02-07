using System.Text.RegularExpressions;

namespace YoungGeneral.Anylizers.Alphabet
{
    public class YoungAlphabeticAnalyzer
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

        private int _index = 0;

        public List<Lexeme> Analysis(string source)
        {
            var lexemes = new List<Lexeme>();

            while (i < source.Length)
            {
                var lexeme = GetLexeme(source.Substring(_index, source.Length));
                
            }

            return lexemes;
        }

        private Lexeme GetLexeme(string input)
        {
            for (int i = 0; i < _lexemeChecks.Length; i++)
            {
                Match match = Regex.Match(input, _lexemeChecks[i].Regex);
                if (match.Success)
                {
                    var lexeme = new Lexeme(match.Groups[0].Value, _lexemeChecks[i].CheckType, _index);

                    _index += match.Length;
                    return lexeme;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(input), "Unidentified input");
        }
    }
}
