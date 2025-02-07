namespace YoungGeneral.Expressions
{
    public class ValueExpression : Expression
    {
        public object Value;

        public ValueExpression(object value)
        {
            Value = value;
        }

        public override object Result()
        {
            return Value;
        }
    }
}
