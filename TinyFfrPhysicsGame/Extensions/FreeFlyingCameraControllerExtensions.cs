using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Environment.Input;
using Egodystonic.TinyFFR.World;

namespace TinyFfrPhysicsGame.Extensions;

public static class FreeFlyingCameraControllerExtensions
{
    public static void AdjustViaCommonControls(this FreeFlyingCameraController cThis,
        ILatestKeyboardAndMouseInputRetriever input,
        float deltaTime,
        bool isCursorLocked,
        float speed
        )
    {
        if (isCursorLocked)
        {
            cThis.AdjustPitchViaMouseCursor(input, 1f);
            cThis.AdjustYawViaMouseCursor(input, 1f);
        }
        
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.W, Orientation.Forward, speed);
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.S, Orientation.Backward, speed);
        
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.A, Orientation.Left, speed);
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.D, Orientation.Right, speed);
        
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.Space, Orientation.Up, speed);
        cThis.AdjustPositionViaKeyPress(input, deltaTime, KeyboardOrMouseKey.LeftControl, Orientation.Down, speed);

    }
}