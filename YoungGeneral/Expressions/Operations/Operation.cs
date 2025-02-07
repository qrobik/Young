namespace YoungGeneral.Expressions.Operations
{
    public class Operation
    {
        private static Operation[] _operations =
        {
            new("+", (left, right) =>
            {
                return Convert.ToSingle(left.Result()) + Convert.ToSingle(right.Result());
            })
        };

        public string Sign;
        public Func<Expression, Expression, object> Operate;

        public Operation(string sign, Func<Expression, Expression, object> operate)
        {
            Sign = sign;
            Operate = operate;
        }

        public static Operation FindOperationWithSign(string sign)
        {
            for (int i = 0; i < _operations.Length; i++)
            {
                if (_operations[i].Sign == sign)
                {
                    return _operations[i];
                }
            }

            throw new ArgumentOutOfRangeException(nameof(sign), "the operator is invalid.");
        }
    }
}
