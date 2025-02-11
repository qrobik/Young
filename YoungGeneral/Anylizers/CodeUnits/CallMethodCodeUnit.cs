using YoungGeneral.Anylizers.Alphabet;

namespace YoungGeneral.Anylizers.CodeUnits;

public class CallMethodCodeUnit : CodeUnit
{
    public readonly string Path;
    public readonly string Params;

    public CallMethodCodeUnit(LexemeLine line, int defLine) : base(defLine)
    {
    }

    internal override void Interpret()
    {
        
    }
}