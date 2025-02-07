using YoungGeneral.Interpreter;

namespace YoungGeneral.Anylizers.CodeUnits;

public class SetVariableCodeUnit : CodeUnit
{
    public readonly string Name;
    public readonly string Value;

    public SetVariableCodeUnit(string name, string value, int defLine) : base(defLine)
    {
        Name = name;
        Value = value;
    }

    internal override void Interpret()
    {
        Context.SetVariable(Name, Convert.ToSingle(Value));
    }
}
