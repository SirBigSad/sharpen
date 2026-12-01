using System.Text;

namespace Sharpen.Core.Execution;

/// <summary>Routes a program's <c>Console.Write</c> calls into its <see cref="RunSession"/>.</summary>
internal sealed class SessionWriter(RunSession session, OutputKind kind) : TextWriter
{
    public override Encoding Encoding => Encoding.UTF8;

    public override void Write(char value) => Forward(value.ToString());

    public override void Write(string? value) => Forward(value);

    public override void Write(char[] buffer, int index, int count) => Forward(new string(buffer, index, count));

    public override void Write(ReadOnlySpan<char> buffer) => Forward(new string(buffer));

    private void Forward(string? text)
    {
        // Writing is where most runaway loops spend their time, so it's a natural place to honour Stop.
        session.StopToken.ThrowIfCancellationRequested();
        if (text is not null)
        {
            session.Append(text, kind);
        }
    }
}

/// <summary>Feeds a program's <c>Console.ReadLine</c> calls from the input box in the app.</summary>
internal sealed class SessionReader(RunSession session) : TextReader
{
    private string? _pending;
    private int _position;

    public override string? ReadLine()
    {
        if (_pending is not null && _position < _pending.Length)
        {
            var rest = _pending[_position..].TrimEnd('\n');
            _pending = null;
            return rest;
        }

        _pending = null;
        return session.ReadLine();
    }

    public override int Peek() => Fill() ? _pending![_position] : -1;

    public override int Read() => Fill() ? _pending![_position++] : -1;

    private bool Fill()
    {
        if (_pending is not null && _position < _pending.Length)
        {
            return true;
        }

        var line = session.ReadLine();
        if (line is null)
        {
            _pending = null;
            return false;
        }

        _pending = line + "\n";
        _position = 0;
        return true;
    }
}
