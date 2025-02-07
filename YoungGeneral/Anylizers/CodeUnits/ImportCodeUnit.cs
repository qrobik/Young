namespace YoungGeneral.Anylizers.CodeUnits;

public class ImportCodeUnit : CodeUnit
{
    public readonly IEnumerable<string> FileNames;

    public ImportCodeUnit(IEnumerable<string> fileNames, int defLine) : base(defLine)
    {
        FileNames = fileNames;
    }
}
