using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Assets.Meshes;
using Egodystonic.TinyFFR.DearImGui;
using Egodystonic.TinyFFR.Environment;
using Egodystonic.TinyFFR.Environment.Local;
using Egodystonic.TinyFFR.Factory.Local;
using Egodystonic.TinyFFR.Rendering;
using Egodystonic.TinyFFR.World;

namespace TinyFfrPhysicsGame.Base;

public sealed class GameWindow : IDisposable
{
    private readonly LocalTinyFfrFactory _factory;
    private readonly Window _window;

    public Scene Scene { get; }
    
    public Camera Camera { get; }
    public Renderer SceneRenderer { get; }

    private readonly ImGuiScene _imGuiScene;
    private readonly Renderer _imGuiRenderer;

    private readonly ApplicationLoop _appLoop;
    private readonly RendererCompositor _compositor;
    
    public IMeshBuilder MeshBuilder { get; }
    public IObjectBuilder ObjectBuilder { get; }

    public InputHelper Input { get; }
    
    public GameWindow(int width, int height, string title, bool vSync)
    {
        _factory = new LocalTinyFfrFactory(
            rendererBuilderConfig: new RendererBuilderConfig() { EnableVSync = vSync }
            );

        var display = _factory.DisplayDiscoverer.Primary 
            ?? throw new ApplicationException("No valid Display is connected!"); // If null, throw.
        
        _window = _factory.WindowBuilder.CreateWindow(display,
            title: title,
            size: (width, height)
        );
        
        // Set up the Scene & its renderer
        Scene = _factory.SceneBuilder.CreateScene();
        Camera = _factory.CameraBuilder.CreateCamera(new Location(0, 0, 0));
        SceneRenderer = _factory.RendererBuilder.CreateRenderer(Scene, Camera, _window);
        
        // Set up the ImGui Scene and its renderer Separately
        _imGuiScene = _factory.SceneBuilder.CreateImGuiScene(_factory);
        _imGuiRenderer = _factory.RendererBuilder.CreateRenderer(_imGuiScene, _window);
        
        // Set up mesh and Object building
        MeshBuilder = _factory.MeshBuilder;
        ObjectBuilder = _factory.ObjectBuilder;
        
        // Set up the Application Loop
        _appLoop = _factory.ApplicationLoopBuilder.CreateLoop();
        Input = new InputHelper(_appLoop);
        
        // Initialize the Compositor
        _compositor = _factory.RendererBuilder.CreateCompositor(_window);
        _compositor.Add(SceneRenderer, RenderCompositionType.Standard);
        _compositor.Add(_imGuiRenderer, RenderCompositionType.RetainPreviousScenes);
    }

    public void SetCursorLock(bool lockCursor)
    {
        _window.LockCursor = lockCursor;
    }

    public bool GetCursorLock()
    {
        return _window.LockCursor;
    }

    public void Run(BaseGameProcess process)
    {
        process.Initialize(this);

        while (!_appLoop.Input.UserQuitRequested)
        {
            var deltaTime = _appLoop.IterateOnce().AsDeltaTime();
            process.Update(this, deltaTime);
            
            process.EarlyRender(this, deltaTime);
            
            // Render ImGui
            _imGuiScene.BeginFrame(deltaTime, _appLoop, _window, _imGuiRenderer);

            process.RenderImGui(this, deltaTime);
            
            _imGuiScene.EndFrame();
            
            process.LateRender(this, deltaTime);
            
            _compositor.RenderAll();
        }
    }
    public void Dispose()
    {
        // We Dispose in reverse order, even though this likely doesn't matter.
        _compositor.Dispose();
        
        Input.Dispose();
        _appLoop.Dispose();
        
        _imGuiRenderer.Dispose();
        _imGuiScene.Dispose();
        
        SceneRenderer.Dispose();
        Camera.Dispose();
        Scene.Dispose();
        
        _window.Dispose();
        
        _factory.Dispose();
    }
}