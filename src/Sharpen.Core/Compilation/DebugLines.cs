using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace Sharpen.Core.Compilation;

/// <summary>
/// Which file and line each method's instructions came from, read from the symbols (a portable PDB) the compiler writes
/// for a run under the debugger. It's how the call stack says which line every method on it has reached.
/// </summary>
public sealed class DebugLines
{
    private readonly IReadOnlyDictionary<int, Mark[]> _methods;

    private DebugLines(IReadOnlyDictionary<int, Mark[]> methods) => _methods = methods;

    /// <summary>For a program built to just run, which has no symbols.</summary>
    public static DebugLines None { get; } = new(new Dictionary<int, Mark[]>());

    /// <summary>The file and line an instruction came from: the last place a statement starts at or before it.</summary>
    /// <param name="methodToken">The method's metadata token, as <c>MethodBase.MetadataToken</c> gives it.</param>
    /// <param name="offset">How far into the method's instructions, as <c>StackFrame.GetILOffset</c> gives it.</param>
    public (string FileName, int Line)? At(int methodToken, int offset)
    {
        if (offset < 0 || !_methods.TryGetValue(methodToken, out var marks))
        {
            return null;
        }

        Mark? found = null;
        foreach (var mark in marks)
        {
            if (mark.Offset > offset)
            {
                break;
            }

            found = mark;
        }

        return found is { } at ? (at.FileName, at.Line) : null;
    }

    internal static DebugLines Read(Stream pdb)
    {
        using var provider = MetadataReaderProvider.FromPortablePdbStream(pdb, MetadataStreamOptions.PrefetchMetadata);
        var reader = provider.GetMetadataReader();
        var documents = new Dictionary<DocumentHandle, string>();
        var methods = new Dictionary<int, Mark[]>();
        foreach (var handle in reader.MethodDebugInformation)
        {
            var marks = reader.GetMethodDebugInformation(handle).GetSequencePoints()
                .Where(point => !point.IsHidden)
                .Select(point => new Mark(point.Offset, DocumentName(point.Document), point.StartLine))
                .OrderBy(mark => mark.Offset)
                .ToArray();
            if (marks.Length > 0)
            {
                methods[MetadataTokens.GetToken(handle.ToDefinitionHandle())] = marks;
            }
        }

        return new DebugLines(methods);

        string DocumentName(DocumentHandle document)
        {
            if (!documents.TryGetValue(document, out var name))
            {
                documents[document] = name = reader.GetString(reader.GetDocument(document).Name);
            }

            return name;
        }
    }

    /// <summary>Where a statement's instructions start, and the line it's on.</summary>
    private readonly record struct Mark(int Offset, string FileName, int Line);
}
