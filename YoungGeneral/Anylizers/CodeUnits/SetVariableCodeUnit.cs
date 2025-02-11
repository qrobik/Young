using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Interpreter;

namespace YoungGeneral.Anylizers.CodeUnits;

public class SetVariableCodeUnit : CodeUnit
{
    public readonly string Name;
    public readonly string Value;

    public SetVariableCodeUnit(LexemeLine line, int defLine) : base(defLine)
    {
        
    }

    internal override void Interpret()
    {
        Context.SetVariable(Name, Convert.ToSingle(Value));
    }
}
