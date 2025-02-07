using System.Text.RegularExpressions;
using YoungGeneral.Anylizers.CodeUnits;

namespace YoungGeneral.Anylizers
{
    public class CodeUnitParser
    {
        public enum CodeUnitPattern
        {
            VariableDeclaration,
            VariableValueSetting,
            MethodCall,
            Import
        }

        private static Dictionary<CodeUnitPattern, string> _patterns = new Dictionary<CodeUnitPattern, string>
        {
            { CodeUnitPattern.VariableValueSetting, @"(?<name>\p{L}+)=(?<value>.*)" },
            { CodeUnitPattern.MethodCall , @"((?<path>\p{L}+)(\.)?)+\((?<params>.*)\)" },
            { CodeUnitPattern.VariableDeclaration ,@"(?<name>\p{L}+)=(?<value>.*):(?<type>.*)" },
            { CodeUnitPattern.Import, @"<<('(?<lib>[^,]+)'[\s,]*?)+>>" }
        };

        public static CodeUnit Parse(string str, int line)
        {
            for (int i = 0; i < _patterns.Count; i++)
            {
                CodeUnitPattern pattern = (CodeUnitPattern)i;

                Match match = Regex.Match(str, _patterns[pattern]);
                if (match.Success)
                {
                    return MatchToCodeUnit(match.Groups, pattern, line);
                }
            }

            return null!;
        }

        private static CodeUnit MatchToCodeUnit(GroupCollection groups, CodeUnitPattern pattern, int line)
        {
            CodeUnit codeUnit = null!;

            switch (pattern)
            {
                case CodeUnitPattern.VariableDeclaration: 
                    codeUnit = new CreateVariableCodeUnit(groups["name"].Value, groups["value"].Value, groups["type"].Value, line); 
                    break;

                case CodeUnitPattern.MethodCall:
                    codeUnit = new CallMethodCodeUnit(groups["path"].Value, groups["params"].Value, line);
                    break;

                case CodeUnitPattern.VariableValueSetting:
                    codeUnit = new SetVariableCodeUnit(groups["name"].Value, groups["value"].Value, line);
                    break;

                case CodeUnitPattern.Import:
                    codeUnit = new ImportCodeUnit(groups["lib"].Captures.Select((capture) => capture.Value), line);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(pattern), "the pattern conversion method is not defined.");
            }

            return codeUnit;
        }
    }
}
