using YoungGeneral.Interpreter;

namespace YoungGeneral.Expressions
{
    public class VariableExpression : Expression
    {
        public string VariablePath;

        public VariableExpression(string variablePath)
        {
            VariablePath = variablePath;
        }

        public override object Result()
        {
            return Context.GetValue(VariablePath);
        }
    }
}
