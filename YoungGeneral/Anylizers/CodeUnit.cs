namespace YoungGeneral.Anylizers;

public abstract class CodeUnit
{
    public readonly int DefLine;

    public CodeUnit(int defLine)
    {
        DefLine = defLine;
    }

    internal virtual void Interpret() { }
}