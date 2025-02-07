using YoungGeneral.Expressions.Operations;

namespace YoungGeneral.Expressions
{
    public class DoubleSidedExpression : Expression
    {
        public Operation Operation;

        public Expression LeftOperand;
        public Expression RightOperand;

        public DoubleSidedExpression(Operation operation, Expression leftOperand, Expression rightOperand)
        {
            Operation = operation;
            LeftOperand = leftOperand;
            RightOperand = rightOperand;
        }

        public override object Result()
        {
            return Operation.Operate(LeftOperand, RightOperand);
        }
    }
}
