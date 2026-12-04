using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Sharpen.App.Components.Shared;

/// <summary>
/// What the map maker's two canvases share: an svg that mapmaker.js listens to, telling the map maker what was
/// pressed, and a second svg on top for its previews. Each canvas draws its own picture.
/// </summary>
public abstract class MapCanvasBase : ComponentBase, IAsyncDisposable
{
    private bool _attached;
    private string? _tool;

    [Parameter, EditorRequired] public DotNetObjectReference<MapMakerView> Gestures { get; set; } = default!;

    [Inject] protected IJSRuntime JS { get; set; } = default!;

    protected ElementReference Svg { get; set; }

    protected ElementReference Overlay { get; set; }

    /// <summary>The tool in use, as mapmaker.js names it.</summary>
    protected virtual string ToolKey => MapTool.Select.Key;

    /// <summary>Shows the whole map again after zooming and panning.</summary>
    public ValueTask FitAsync() => JS.InvokeVoidAsync("Sharpen.mapMaker.fit", Svg);

    public async ValueTask DisposeAsync()
    {
        if (!_attached)
        {
            return;
        }

        try
        {
            await JS.InvokeVoidAsync("Sharpen.mapMaker.detach", Svg);
        }
        catch (JSDisconnectedException)
        {
            // The page has gone, and the listeners with it.
        }

        GC.SuppressFinalize(this);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await JS.InvokeVoidAsync("Sharpen.mapMaker.attach", Svg, Overlay, Gestures);
            _attached = true;
        }

        if (_tool != ToolKey)
        {
            _tool = ToolKey;
            await JS.InvokeVoidAsync("Sharpen.mapMaker.setTool", Svg, _tool);
        }
    }
}
