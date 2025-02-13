using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Expressions;
using YoungGeneral.Interpreter;

namespace YoungGeneral.Anylizers.CodeUnits;

public class CreateVariableCodeUnit : CodeUnit
{
    public readonly string Name;
    public readonly Expression Value;
    public readonly string Type;

    public CreateVariableCodeUnit(LexemeLine line, int defLine) : base(defLine)
    {
        Name = line.GetAt(0).Source;
        Type = line.GetLast().Source;
    }

    internal override void Interpret()
    {
        Context.AddVariable(Name, Value.Result());
    }
}
