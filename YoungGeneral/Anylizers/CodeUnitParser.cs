using System.Text.RegularExpressions;
using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Anylizers.CodeUnits;

namespace YoungGeneral.Anylizers
{
    public static class CodeUnitParser
    {
        public enum CodeUnitPattern
        {
            VariableDeclaration,
            VariableValueSetting,
            MethodCall,
            Import
        }

        public static CodeUnit Parse(LexemeLine line, int lineIndex)
        {
            foreach (var item in Enum.GetValues<CodeUnitPattern>())
            {
                
            }

            throw new InvalidCastException("Couldn't parse given lexemes in codeunit");
        }

        private static CodeUnit MatchToCodeUnit(LexemeLine line, CodeUnitPattern pattern, int lineIndex)
        {
            return pattern switch
            {
                CodeUnitPattern.VariableDeclaration => new CreateVariableCodeUnit(line, lineIndex),
                CodeUnitPattern.MethodCall => new CallMethodCodeUnit(line, lineIndex),
                CodeUnitPattern.VariableValueSetting => new SetVariableCodeUnit(line, lineIndex),
                CodeUnitPattern.Import => new ImportCodeUnit(line, lineIndex),

                _ => throw new ArgumentOutOfRangeException(nameof(pattern), "the pattern conversion method is not defined."),
            };
        }
    }
}
