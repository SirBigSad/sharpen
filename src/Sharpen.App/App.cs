using System.Diagnostics;
using Sharpen.Core.Compilation;

namespace Sharpen.App;

public sealed class App : Application
{
    public App(ICSharpCompiler compiler)
    {
        // Load the compiler in the background so the first tap on Run is quick.
        _ = Task.Run(() =>
        {
            try
            {
                compiler.WarmUp();
            }
            catch (Exception exception)
            {
                Debug.WriteLine($"Compiler warm-up failed: {exception}");
            }
        });
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage()) { Title = "Sharpen" };
}
