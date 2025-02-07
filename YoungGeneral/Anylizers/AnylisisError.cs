namespace YoungGeneral.Anylizers
{
    public class AnylisisError
    {
        private const string FullMessagePattern = "{0}\n in {1} at {2}: {3}"; 

        public readonly string Message;
        public readonly string File;

        public readonly int Line;
        public readonly int Symbol;

        public AnylisisError(string file, string message, int line, int symbol)
        {
            Message = message;
            File = file;

            Line = line;
            Symbol = symbol;
        }

        public static string FullMessage(AnylisisError warn) 
            => string.Format(FullMessagePattern, warn.Message, warn.File, warn.Line, warn.Symbol);

        public override string ToString()
            => FullMessage(this);
    }
}