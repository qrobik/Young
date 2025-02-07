using YoungGeneral.Anylizers;

namespace YoungGeneral.Interpreter
{
    public class YoungInterpreter
    {
        public void Interpret(CodeUnit[] codeUnits)
        {
            for (int i = 0; i < codeUnits.Length; i++)
            {
                codeUnits[i].Interpret();
            }
        }
    }
}