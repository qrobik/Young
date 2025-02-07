namespace YoungGeneral.Anylizers.Alphabet
{
    public class LexemeCheck
    {
        public readonly string Regex;
        public readonly LexemeType CheckType;

        public LexemeCheck(string regex, LexemeType checkType)
        {
            Regex = regex;
            CheckType = checkType;
        }
    }
}
