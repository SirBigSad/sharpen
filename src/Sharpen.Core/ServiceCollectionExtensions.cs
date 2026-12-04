using Microsoft.Extensions.DependencyInjection;
using Sharpen.Core.Compilation;
using Sharpen.Core.Diagnostics;
using Sharpen.Core.Editing;
using Sharpen.Core.Execution;
using Sharpen.Core.Learning;
using Sharpen.Core.Packages;
using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;
using Sharpen.Core.Storage;
using Sharpen.Core.Sync;

namespace Sharpen.Core;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers Sharpen's engine. <paramref name="dataDirectory"/> is where projects and progress are saved.</summary>
    public static IServiceCollection AddSharpenCore(this IServiceCollection services, string dataDirectory)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IReferenceProvider, EmbeddedReferenceProvider>();
        services.AddSingleton<FrameworkAssemblies>();
        services.AddSingleton<CompilationFactory>();
        services.AddSingleton<ICSharpCompiler, CSharpCompiler>();
        services.AddSingleton<CompletionEngine>();
        services.AddSingleton<ParameterHints>();
        services.AddSingleton<QuickFixes>();
        services.AddSingleton<DefinitionFinder>();
        services.AddSingleton<Renamer>();
        services.AddSingleton<CodeFormatter>();
        services.AddSingleton<GameExporter>();
        services.AddSingleton<IProgramRunner, ProgramRunner>();
        services.AddSingleton<ErrorExplainer>();
        services.AddSingleton<IProjectStore>(_ => new JsonProjectStore(Path.Combine(dataDirectory, "projects")));
        services.AddSingleton(_ => new ProgramFolders(Path.Combine(dataDirectory, "program-files")));
        services.AddSingleton<IPackageFeed>(_ => new NuGetFeed(new HttpClient { Timeout = TimeSpan.FromMinutes(2) }));
        services.AddSingleton(_ => new PackageCache(Path.Combine(dataDirectory, "packages"), RuntimeIds.Current));
        services.AddSingleton(provider => new PackageRestorer(
            provider.GetRequiredService<IPackageFeed>(),
            provider.GetRequiredService<PackageCache>(),
            provider.GetRequiredService<FrameworkAssemblies>(),
            RuntimeIds.Current));
        services.AddSingleton<IProgressStore>(_ => new JsonProgressStore(Path.Combine(dataDirectory, "progress.json")));
        services.AddSingleton(_ => new CurriculumCatalog());
        services.AddSingleton<ILessonLibrary>(_ => new LessonLibrary());
        services.AddSingleton(provider => new CourseGlossary(provider.GetRequiredService<ILessonLibrary>()));
        services.AddSingleton<ProgressService>();
        services.AddSingleton<ExerciseChecker>();
        services.AddSingleton<BackupService>();
        services.AddSingleton<ISyncStateStore>(_ => new JsonSyncStateStore(Path.Combine(dataDirectory, "sync-state.json")));
        services.AddSingleton<SyncEngine>();
        return services;
    }
}
