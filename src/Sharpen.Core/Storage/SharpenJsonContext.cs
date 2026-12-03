using System.Text.Json.Serialization;
using Sharpen.Core.Execution;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;
using Sharpen.Core.Sync;

namespace Sharpen.Core.Storage;

/// <summary>Compile-time JSON serialization for everything Sharpen saves or loads: fast, and no reflection.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    WriteIndented = true,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(CodeProject))]
[JsonSerializable(typeof(CurriculumMap))]
[JsonSerializable(typeof(ProgressData))]
[JsonSerializable(typeof(BackupData))]
[JsonSerializable(typeof(SyncState))]
[JsonSerializable(typeof(PlayManifest))]
[JsonSerializable(typeof(EngineSnapshot))]
internal sealed partial class SharpenJsonContext : JsonSerializerContext
{
}
