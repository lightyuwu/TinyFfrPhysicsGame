using System.Numerics;
using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Environment.Input;
using Egodystonic.TinyFFR.World;
using Hexa.NET.ImGui;
using TinyFfrPhysicsGame.Base;
using TinyFfrPhysicsGame.Extensions;
using TinyFfrPhysicsGame.Physics;

namespace TinyFfrPhysicsGame;

public class GameProcess : BaseGameProcess, IDisposable
{
    private FreeFlyingCameraController _cameraController = null!;
    
    private PhysicsProcess _physics = new PhysicsProcess();

    private FixedBody _floor;
    private FixedBody _wall;

    private List<RigidBody> _cubes = new();
    
    public override void Initialize(GameWindow window)
    {
        _cameraController = window.Camera.CreateController<FreeFlyingCameraController>();
        _cameraController.WorldForward = Direction.Forward; 
        _cameraController.WorldUp = Direction.Up;
        
        // Initialize Floor
        _floor = FixedBody.CreateBox(
            new Vector3(0, -3, 5),
            new Vector3(80, 1, 80),
            Quaternion.Identity,
            _physics,
            window
        );
        _wall = FixedBody.CreateBox(
            new Vector3(0, 1, 15),
            new Vector3(20, 8, 1),
            Quaternion.Identity,
            _physics,
            window
        );
        
    }

    public override void Update(GameWindow window, float deltaTime)
    {
        // Camera Movement
        var input = window.Input.InputRetriever.KeyboardAndMouse;
        
        _cameraController.AdjustViaCommonControls(input, deltaTime, window.GetCursorLock(), 5f);
        _cameraController.Progress(deltaTime);
        
        if (window.Input.WasKeyPressed(KeyboardOrMouseKey.Escape))
        {
            window.SetCursorLock(!window.GetCursorLock());
        }

        if (window.Input.WasKeyPressed(KeyboardOrMouseKey.P))
        {
            var newCube = RigidBody.CreateBox(
                window.Camera.Position.ToVector3(),
                new Vector3(1, 1, 1),
                3,
                Quaternion.Identity,
                _physics,
                window
            );
            _cubes.Add(newCube);
        }
        
        // Physics
        _physics.Step(deltaTime);
        _floor.Update();
        _wall.Update();
        foreach (var cube in _cubes)
        {
            cube.Update();
        }
    }

    public override void EarlyRender(GameWindow window, float deltaTime)
    {
        
    }

    private int _xAmount, _yAmount, _zAmount;
    
    public override void RenderImGui(GameWindow window, float deltaTime)
    {
        // Inside your render loop (between ImGui.NewFrame() and ImGui.Render()):
        ImDrawListPtr drawList = ImGui.GetForegroundDrawList();

        Vector2 position = new Vector2(20, 20);
        uint color = ImGui.GetColorU32(new Vector4(1.0f, 1.0f, 0.0f, 1.0f)); // Yellow (RGBA)

        // Allocation-free UTF-8 string literal (recommended for per-frame rendering)
        drawList.AddText(new Vector2(20, 45), 0xFFFFFFFF, $"DT: {deltaTime}; FPS: {1/deltaTime}; Cubes: {_cubes.Count}");
        
        ImGui.Begin("Cube Spawner 9001");
        ImGui.SliderInt("Amount X", ref _xAmount, 1, 20);
        ImGui.SliderInt("Amount Y", ref _yAmount, 1, 20);
        ImGui.SliderInt("Amount Z", ref _zAmount, 1, 20);
        if (ImGui.Button("Spawn"))
        {
            for (int x = -_xAmount; x <= _xAmount; x++)
            {
                for (int y = 0; y <= _yAmount; y++)
                {
                    for (int z = -_zAmount; z <= _zAmount; z++)
                    {
                        var newCube = RigidBody.CreateBox(
                            window.Camera.Position.ToVector3() + new Vector3(x,y,z),
                            new Vector3(1, 1, 1),
                            10,
                            Quaternion.Identity,
                            _physics,
                            window
                        );
                        _cubes.Add(newCube);
                    }
                }
            }
        }
        ImGui.End();
    }
    
    public void Dispose()
    {
        _cameraController.Dispose();
    }
}