using System.Text;

namespace Newsletter.Ai.Abstractions;

public sealed class AiRequestBuilder
{
    private readonly StringBuilder _instructions = new();
    private readonly StringBuilder _input = new();
    private int _maxOutputTokens = 512;
    private float _temperature = 0.2f;

    public AiRequestBuilder Instruct(string instruction)
    {
        _instructions.AppendLine(instruction);
        return this;
    }

    public AiRequestBuilder WithSection(string title, string content)
    {
        _input.Append("## ").AppendLine(title).AppendLine(content.Trim()).AppendLine();
        return this;
    }

    public AiRequestBuilder WithMaxOutputTokens(int maxOutputTokens)
    {
        _maxOutputTokens = maxOutputTokens;
        return this;
    }

    public AiRequestBuilder WithTemperature(float temperature)
    {
        _temperature = temperature;
        return this;
    }

    public AiRequest Build() =>
        new(_instructions.ToString().Trim(), _input.ToString().Trim(), _maxOutputTokens, _temperature);
}
