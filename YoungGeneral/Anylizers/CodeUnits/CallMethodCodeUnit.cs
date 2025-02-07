namespace YoungGeneral.Anylizers.CodeUnits;

public class CallMethodCodeUnit : CodeUnit
{
    public readonly string Path;
    public readonly string Params;

    public CallMethodCodeUnit(string path, string @params, int defLine) : base(defLine)
    {
        Path = path;
        Params = @params;
    }

    internal override void Interpret()
    {
        
    }
}