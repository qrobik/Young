using System.Text;
using System.Text.RegularExpressions;

namespace YoungGeneral.Anylizers.Alphabet
{
    public static class YoungAlphabeticAnalyzer
    {
        private static LexemeCheck[] _lexemeChecks =
        {
            new("\t", LexemeType.Tabulation),
            new(@"\n|\n\r", LexemeType.NewLine),

            new(@"\p{L}+", LexemeType.Word),

            new("\"(.*)\"", LexemeType.String),
            new(@"\p{N}+\.?\p{N}+", LexemeType.Number),

            new("=", LexemeType.Assign),

            new(@"\+", LexemeType.Plus),
            new("-", LexemeType.Minus),
            new(@"\*", LexemeType.Multiplication),
            new("/", LexemeType.Division),

            new(@"\(", LexemeType.OpenParathesis),
            new(@"\)", LexemeType.CloseParathesis),

            new(":", LexemeType.Colon),
            new("#", LexemeType.Grid)
        };

        public static List<Lexeme> AnalysisCollectioned(string source)
        {
            string cleanedCode = RemoveSpace(source);

            var lexemes = new List<Lexeme>();

            for (int i = 0; i < _lexemeChecks.Length; i++)
            {
                var check = _lexemeChecks[i];
                MatchCollection matches = Regex.Matches(cleanedCode, check.Regex);
                if (matches.Count > 0)
                {
                    if (matches.Count > 1)
                    {
                        foreach (Match match in matches)
                        {
                            lexemes.Add(new Lexeme(match.Value, check.CheckType, match.Index));
                        }
                    }
                    else
                    {
                        Match match = matches[0];
                        lexemes.Add(new Lexeme(match.Value, check.CheckType, match.Index));
                    }
                }
            }

            lexemes.Sort((a, b) => a.DefPosition.CompareTo(b.DefPosition));

            return lexemes;
        }

        public static List<Lexeme> AnalysisStepped(string source)
        {
            var lexemes = new List<Lexeme>();

            for (int index = 0; index < source.Length; )
            {
                if (source[index] == ' ')
                {
                    index++;
                    continue;
                }

                Lexeme lexeme = GetLexeme(source[index..source.Length], index);
                lexemes.Add(lexeme);

                index += lexeme.Source.Length;
            }

            return lexemes;
        }


        public static Lexeme GetLexeme(string input, int posInOriginal)
        {
            for (int i = 0; i < _lexemeChecks.Length; i++)
            {
                Match match = Regex.Match(input, _lexemeChecks[i].Regex);
                if (match.Length > 0)
                {
                    return new Lexeme(match.Value, _lexemeChecks[i].CheckType, posInOriginal);
                }
            }

            throw new ArgumentOutOfRangeException(nameof(input), "Unidentified input, in " + posInOriginal);
        }

        private static string RemoveSpace(string code)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < code.Length; i++)
            {
                if (code[i] == '"')
                {
                    do
                    {
                        sb.Append(code[i]);
                        i++;
                    } while (i < code.Length && code[i] != '"');

                    sb.Append(code[i]);
                }
                else if (code[i] != ' ')
                {
                    sb.Append(code[i]);
                }
            }

            return sb.ToString();
        }
    }
}
