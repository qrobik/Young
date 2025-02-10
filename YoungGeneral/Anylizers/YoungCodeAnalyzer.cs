using YoungGeneral.Anylizers.Alphabet;

namespace YoungGeneral.Anylizers
{
    public abstract class YoungCodeAnalyzer
    {
        public abstract AnylisisInfo Analysis(Lexeme[] code);
    }
}