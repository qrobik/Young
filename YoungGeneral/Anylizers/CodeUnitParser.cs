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

        public static CodeUnit Parse(Lexeme[] lexemes, int line)
        {
            foreach (var item in Enum.GetValues<CodeUnitPattern>())
            {
                
            }

            throw new InvalidCastException("Couldn't parse given lexemes in codeunit");
        }

        private static CodeUnit MatchToCodeUnit(GroupCollection groups, CodeUnitPattern pattern, int line)
        {
            return pattern switch
            {
                CodeUnitPattern.VariableDeclaration => new CreateVariableCodeUnit(groups["name"].Value, groups["value"].Value, groups["type"].Value, line),
                CodeUnitPattern.MethodCall => new CallMethodCodeUnit(groups["path"].Value, groups["params"].Value, line),
                CodeUnitPattern.VariableValueSetting => new SetVariableCodeUnit(groups["name"].Value, groups["value"].Value, line),
                CodeUnitPattern.Import => new ImportCodeUnit(groups["lib"].Captures.Select((capture) => capture.Value), line),
                _ => throw new ArgumentOutOfRangeException(nameof(pattern), "the pattern conversion method is not defined."),
            };
        }
    }
}
