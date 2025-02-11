using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Expressions;
using YoungGeneral.Interpreter;

namespace YoungGeneral.Anylizers.CodeUnits;

public class CreateVariableCodeUnit : CodeUnit
{
    public readonly string Name;
    public readonly string Value;
    public readonly string Type;

    public CreateVariableCodeUnit(LexemeLine line, int defLine) : base(defLine)
    {

    }

    internal override void Interpret()
    {
        Context.AddVariable(Name, Expression.Parse(Value).Result());
    }
}