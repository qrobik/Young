using System.Text;
using YoungGeneral.Utility;

namespace YoungGeneral.Anylizers;

public class YoungSymbolicCodeAnalyzer : YoungCodeAnalyzer
{

    private AnylisisInfo _info = new AnylisisInfo();

    private string _cleanedCode = null!;

    private int _line = 0;
    private int _symbol = 0;

    public override AnylisisInfo Analysis(string sourceCode)
    {
        TimeTimer timer = TimeTimer.StartTimer();

        _cleanedCode = RemoveSpace(sourceCode);

        int spacesCount = sourceCode.Length - _cleanedCode.Length;

        while (_symbol < _cleanedCode.Length)
        {
            string parseLine = _cleanedCode.Substring(_symbol, _cleanedCode.IndexOf('\n', _symbol) - _symbol);
            _info.CodeUnits.Add(ToCodeUnit(parseLine));

            _symbol += parseLine.Length + 1;
            _line++;
        }

        _info.AnylisisTime = timer.GetTimeFromStart();

        return _info;
    }

    private CodeUnit ToCodeUnit(string str)
    {
        return CodeUnitParser.Parse(str, _line);
    }

    private static string RemoveSpace(string code)
    {
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < code.Length; i++)
        {
            if (code[i] == '"')
            {
                do
                {
                    sb.Append(code[i]);
                    i++;
                } while (i < code.Length && code[i] != '"');

                sb.Append(code[i]);
            }
            else if (code[i] != ' ')
            {
                sb.Append(code[i]);
            }
        }

        return sb.ToString();
    }
}