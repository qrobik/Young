namespace YoungGeneral;

public struct CodePosition
{
    public int LinePosition;
    public int InLinePosition;
    public int SymbolPosition;

    public CodePosition(int symbol)
    {
        SymbolPosition = symbol;
    }

    public CodePosition(int linePosition, int inLinePosition)
    {
        LinePosition = linePosition;
        InLinePosition = inLinePosition;
    }

    public override string ToString()
    {
        return $"Line: {LinePosition}, Column: {InLinePosition}";
    }
}