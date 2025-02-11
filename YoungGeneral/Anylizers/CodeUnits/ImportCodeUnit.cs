using YoungGeneral.Anylizers.Alphabet;

namespace YoungGeneral.Anylizers.CodeUnits;

public class ImportCodeUnit : CodeUnit
{
    public readonly IEnumerable<string> FileNames;

    public ImportCodeUnit(LexemeLine line, int defLine) : base(defLine)
    {

    }
}
