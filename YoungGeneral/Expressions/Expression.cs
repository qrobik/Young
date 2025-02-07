using System.Text.RegularExpressions;
using YoungGeneral.Expressions.Operations;

namespace YoungGeneral.Expressions
{
    public abstract class Expression
    {
        public enum ExpressionPattern
        {
            DoubleSided,
            Value,
            Variable
        }

        private static Dictionary<ExpressionPattern, string> _patterns = new Dictionary<ExpressionPattern, string>
        {
            { ExpressionPattern.DoubleSided, @"(?<left>.+)(?<oper>\+)(?<right>.+)" },
            { ExpressionPattern.Variable, @"(\p{L}+)" },
            { ExpressionPattern.Value, @"(\.?\p{N})+" },
        };

        public static Expression Parse(string input)
        {
            for (int i = 0; i < _patterns.Count; i++)
            {
                ExpressionPattern pattern = (ExpressionPattern)i;

                Match match = Regex.Match(input, _patterns[pattern]);
                if (match.Success)
                {
                    switch (pattern)
                    {
                        case ExpressionPattern.DoubleSided:
                            var left = Parse(match.Groups["left"].Value);
                            var right = Parse(match.Groups["right"].Value);
                            var operation = Operation.FindOperationWithSign(match.Groups["oper"].Value);

                            return new DoubleSidedExpression(operation, left, right);

                        case ExpressionPattern.Value:
                            return new ValueExpression(match.Value);

                        case ExpressionPattern.Variable:
                            return new VariableExpression(match.Value);
                    }
                }
            }

            throw new ArgumentOutOfRangeException(nameof(input), "the input conversion method is undefined");
        }

        public abstract object Result();
    }
}
