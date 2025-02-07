using YoungGeneral.Expressions;
using YoungGeneral.Interpreter;

namespace YoungGeneral.Anylizers.CodeUnits;

public class CreateVariableCodeUnit : CodeUnit
{
    public readonly string Name;
    public readonly string Value;
    public readonly string Type;

    public CreateVariableCodeUnit(string name, string value, string type, int defLine) : base(defLine)
    {
        Name = name;
        Value = value;
        Type = type;
    }

    internal override void Interpret()
    {
        Context.AddVariable(Name, Expression.Parse(Value).Result());
    }
}