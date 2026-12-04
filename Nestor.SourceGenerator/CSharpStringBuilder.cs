using System.Text;

namespace Nestor.SourceGenerator;

public sealed class CSharpStringBuilder
{
    private readonly StringBuilder _stringBuilder = new();
    private readonly int _indentSize;
    private int _currentindent;

    public CSharpStringBuilder(int indentSize)
    {
        _indentSize = indentSize;
    }

    public void AppendLine(string line)
    {
        var normalizeLine = line.Trim();

        if (normalizeLine.Contains('}'))
        {
            _currentindent--;
        }

        _stringBuilder.AppendLine($"{GetCurrentIndent()}{normalizeLine}");

        if (normalizeLine.Contains('{'))
        {
            _currentindent++;
        }
    }

    public void AppendLine()
    {
        _stringBuilder.AppendLine();
    }

    public override string ToString()
    {
        return _stringBuilder.ToString();
    }

    private string GetCurrentIndent()
    {
        if (_currentindent == 0)
        {
            return string.Empty;
        }

        var count = _indentSize * _currentindent;

        return new(' ', count < 0 ? 0 : count);
    }
}
