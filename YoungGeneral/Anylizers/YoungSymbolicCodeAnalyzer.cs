using System.Text;
using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Utility;

namespace YoungGeneral.Anylizers;

public class YoungSymbolicCodeAnalyzer : YoungCodeAnalyzer
{
    private AnylisisInfo _info = new AnylisisInfo();

    private int _line = 0;
    private int _lexemeIndex = 0;

    public override AnylisisInfo Analysis(Lexeme[] lexemes)
    {
        TimeTimer timer = TimeTimer.StartTimer();

        while (_lexemeIndex < lexemes.Length)
        {
            int newLineIndex = _lexemeIndex;
            for (int i = _lexemeIndex; i < lexemes.Length; i++)
            {
                if (lexemes[i].Type == LexemeType.NewLine)
                {
                    newLineIndex = i;
                    break;
                }
            }
            Lexeme[] parseLine = lexemes[_lexemeIndex..newLineIndex];
            _info.CodeUnits.Add(ToCodeUnit(parseLine));

            _lexemeIndex += parseLine.Length + 1;
            _line++;
        }

        _info.AnylisisTime = timer.GetTimeFromStart();

        return _info;
    }

    private CodeUnit ToCodeUnit(Lexeme[] line)
    {
        return CodeUnitParser.Parse(line, _line);
    }
}