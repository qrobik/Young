using YoungGeneral.Anylizers.Alphabet;
using YoungGeneral.Utility;

namespace YoungGeneral.Anylizers;

public class YoungSymbolicCodeAnalyzer
{
    private AnylisisInfo _info = new AnylisisInfo();

    private int _line = 0;
    private int _lexemeIndex = 0;

    public AnylisisInfo Analysis(Lexeme[] lexemes)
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
            LexemeLine parseLine = new LexemeLine(lexemes, _lexemeIndex, newLineIndex);
            _info.CodeUnits.Add(CodeUnitParser.Parse(parseLine, _line));

            _lexemeIndex += parseLine.Length;
            _line++;
        }

        _info.AnylisisTime = timer.GetTimeFromStart();

        return _info;
    }
}